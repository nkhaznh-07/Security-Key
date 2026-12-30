// PrivateKey S3 integrations and customizations © 2026 Nguyễn Duy Khánh. Original licenses retained.
using System;
using System.Collections.Generic;
using System.Collections;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using System.Diagnostics;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace PrivateKeyStudio {
 sealed class Api {
  public const string BaseUrl="https://192.168.4.1";
  public string Pin="", Token="";
  public Wired Wire;
  readonly JavaScriptSerializer json=new JavaScriptSerializer();
  public Dictionary<string,object> Call(string endpoint, Dictionary<string,object> payload=null) {
   if(!Regex.IsMatch(Pin,@"\A[0-9A-F]{64}\z")) throw new Exception("Cần SHA-256 chứng chỉ từ gói firmware đã nạp.");
   string expected=Pin;
   string certError="";
   RemoteCertificateValidationCallback validate=(sender,cert,chain,errors)=>{
    if(cert==null){certError="Thiết bị không gửi chứng chỉ.";return false;}
    using(var c=new X509Certificate2(cert))using(var h=SHA256.Create()){
     string actual=BitConverter.ToString(h.ComputeHash(c.RawData)).Replace("-","");
     if(actual!=expected){certError="SHA-256 không khớp. Chọn dashboard_fingerprint.txt đúng gói firmware đã nạp.";return false;}
     if(DateTime.Now<c.NotBefore||DateTime.Now>c.NotAfter){certError="Chứng chỉ ngoài thời hạn. Kiểm tra ngày giờ Windows.";return false;}return true;
    }
   };
   if(Wire!=null){
    byte[] body=payload==null?null:Encoding.UTF8.GetBytes(json.Serialize(payload));
    try{if(body!=null&&body.Length>2048)throw new Exception("Yêu cầu quá lớn.");return Parse(Wire.Request(endpoint,body,Token,validate));}
    catch{if(certError!="")throw new Exception(certError);throw;}
    finally{if(body!=null)Array.Clear(body,0,body.Length);}
   }
   var req=(HttpWebRequest)WebRequest.Create(BaseUrl+endpoint);
   req.Proxy=null;req.AllowAutoRedirect=false;req.AllowWriteStreamBuffering=false;req.KeepAlive=false;req.Timeout=150000;req.ReadWriteTimeout=150000;req.ServerCertificateValidationCallback=validate;
   req.Headers["X-PK-Client"]="1";
   if(Token!="")req.Headers["X-PK-Token"]=Token;
   if(payload!=null){
    req.Method="POST"; req.ContentType="application/json"; req.Headers["Origin"]=BaseUrl;
    byte[] data=Encoding.UTF8.GetBytes(json.Serialize(payload));
    try{if(data.Length>2048)throw new Exception("Yêu cầu quá lớn.");req.ContentLength=data.Length;
    using(var stream=req.GetRequestStream())stream.Write(data,0,data.Length);}
    finally{Array.Clear(data,0,data.Length);}
   }
   HttpWebResponse resp;
   try{resp=(HttpWebResponse)req.GetResponse();}
   catch(WebException ex){resp=ex.Response as HttpWebResponse;if(resp==null&&certError!="")throw new Exception(certError);if(resp==null)throw new Exception("Không kết nối HTTPS. Kiểm tra AP, dấu SHA-256 và trạng thái TFT. "+ex.Status);}
   using(resp)using(var reader=new StreamReader(resp.GetResponseStream(),Encoding.UTF8)){
    string raw=reader.ReadToEnd();
    return Parse(raw);
   }
  }
  Dictionary<string,object> Parse(string raw){
   var result=json.Deserialize<Dictionary<string,object>>(raw);
   if(result==null||!result.ContainsKey("ok")||!Convert.ToBoolean(result["ok"])){
    string error=result!=null&&result.ContainsKey("error")?Convert.ToString(result["error"]):"Phản hồi không hợp lệ";
    if(error=="Vault locked"||error=="Session expired"||error=="Dashboard closed"||error=="Unlock vault first")Token="";
    throw new Exception("Thiết bị từ chối: "+error);
   }
   return result;
  }
 }

 // © 2026 Nguyễn Duy Khánh · local UI bridge
 static class Program {
  static readonly JavaScriptSerializer json=new JavaScriptSerializer();
  static readonly Api api=new Api();
  static readonly object gate=new object();
  static readonly string[] paths={"status","unlock","logout","list","save","delete","fingers","ble","skin","quick","startup","passkeys/list","passkeys/unlock","passkeys/delete","local-pin/status","local-pin/set","local-pin/disable"};
  const string Origin="https://studio.invalid/";
  static bool connected;
  static long lastAction;
  static string Str(Dictionary<string,object> d,string k){return d.ContainsKey(k)?Convert.ToString(d[k]):"";}
  static void CloseLink(){
   try{if(api.Token!="")api.Call("/api/logout",new Dictionary<string,object>());}
   finally{api.Token="";connected=false;api.Pin="";var old=api.Wire;api.Wire=null;if(old!=null)old.Dispose();}
  }
  static object Command(string path,string raw){
   if(path=="/ping")return new{ok=true,connected=connected,unlocked=api.Token!=""};
   lastAction=DateTime.UtcNow.Ticks;
   if(path=="/ports")return new{ok=true,ports=SerialPort.GetPortNames()};
   if(path=="/close"){CloseLink();return new{ok=true};}
   var data=raw=="null"?null:json.Deserialize<Dictionary<string,object>>(raw);
   if(path=="/connect"){
    if(connected)throw new Exception("Ngắt phiên cũ trước.");
    string port=Str(data,"port"),pin=Str(data,"pin");
    if(!Regex.IsMatch(pin,@"\A[0-9A-F]{64}\z"))throw new Exception("Sai SHA-256.");
    if(port!=""&&(!Regex.IsMatch(port,@"\ACOM[0-9]+\z")||!SerialPort.GetPortNames().Contains(port)))throw new Exception("Cổng COM không còn khả dụng.");
    try{
     api.Pin=pin;
     if(port!="")api.Wire=new Wired(port);
     var status=api.Call("/api/status");
     connected=true;return status;
    }catch{CloseLink();throw;}
   }
   if(!connected||!path.StartsWith("/api/",StringComparison.Ordinal)||!paths.Contains(path.Substring(5)))throw new Exception("Hãy kết nối lại.");
   if(api.Token==""&&path!="/api/unlock"&&path!="/api/status")throw new Exception("Hãy mở kho.");
   if(path=="/api/unlock"&&api.Token!="")throw new Exception("Kho đã mở.");
   Dictionary<string,object> result;
   try{result=api.Call(path,data);}finally{if(path=="/api/logout")api.Token="";}
   if(path=="/api/unlock"){
    api.Token=Str(result,"token");
    if(api.Token=="")throw new Exception("Thiếu phiên xác thực.");
    result.Remove("token");
   }
   return result;
  }
  static volatile bool closing;
  static string Dispatch(string message){
   lock(gate){
    if(closing)return null;
    var m=json.Deserialize<Dictionary<string,object>>(message);
    int id=Convert.ToInt32(m["id"]);
    string path=Str(m,"path"),raw=Str(m,"raw");
    object result;
    try{
     if(api.Token!=""&&DateTime.UtcNow.Ticks-lastAction>=TimeSpan.FromMinutes(5).Ticks)CloseLink();
     result=Command(path,raw);
    }catch(Exception ex){result=new{ok=false,error=ex.Message,connected=connected,unlocked=api.Token!=""};}
    finally{if(path!="/ping")lastAction=DateTime.UtcNow.Ticks;}
    return json.Serialize(new{id=id,result=result});
   }
  }
  static void Resources(CoreWebView2 core,CoreWebView2WebResourceRequestedEventArgs e){

   string url=e.Request.Uri;
   string file=url==Origin?"index.html":url.StartsWith(Origin,StringComparison.Ordinal)?url.Substring(Origin.Length):"";
   Stream asset=null;
   if(e.Request.Method=="GET"&&Regex.IsMatch(file,@"\A[a-z]+\.(js|css|html|ico)\z"))
    asset=typeof(Program).Assembly.GetManifestResourceStream("ui."+file);
   if(asset==null){e.Response=core.Environment.CreateWebResourceResponse(null,404,"Not Found","");return;}
   var bytes=new MemoryStream();using(asset)asset.CopyTo(bytes);bytes.Position=0;
   string mime=file.EndsWith(".js")?"application/javascript; charset=utf-8":file.EndsWith(".css")?"text/css; charset=utf-8":file.EndsWith(".ico")?"image/x-icon":"text/html; charset=utf-8";
   e.Response=core.Environment.CreateWebResourceResponse(bytes,200,"OK","Content-Type: "+mime+"\r\nCache-Control: no-store\r\nContent-Security-Policy: default-src 'none'; frame-ancestors 'none'; base-uri 'none'; form-action 'none'; script-src 'self' 'unsafe-inline'; style-src 'self' 'unsafe-inline'; img-src 'self' data: blob:; font-src data:; connect-src 'none'\r\nX-Content-Type-Options: nosniff");
  }
  static async Task Setup(Form form,WebView2 web){
   string data=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"PrivateKeyStudio","WebView41");
   var env=await CoreWebView2Environment.CreateAsync(null,data);
   if(closing)return;
   await web.EnsureCoreWebView2Async(env);
   if(closing)return;
   var core=web.CoreWebView2;
   var settings=core.Settings;
   settings.AreDevToolsEnabled=false;settings.AreDefaultContextMenusEnabled=false;
   settings.IsPasswordAutosaveEnabled=false;settings.IsGeneralAutofillEnabled=false;
   settings.IsStatusBarEnabled=false;settings.AreBrowserAcceleratorKeysEnabled=false;
   settings.AreHostObjectsAllowed=false;settings.IsWebMessageEnabled=true;
   core.AddWebResourceRequestedFilter("*",CoreWebView2WebResourceContext.All);
   core.WebResourceRequested+=(s,e)=>Resources(core,e);
   bool started=false;
   core.NavigationStarting+=(s,e)=>{if(started||e.Uri!=Origin)e.Cancel=true;else started=true;};
   core.NavigationCompleted+=(s,e)=>{if(!e.IsSuccess&&!closing)form.Text="Không tải được giao diện · "+e.WebErrorStatus;};
   core.NewWindowRequested+=(s,e)=>{
    e.Handled=true;
    if(e.Uri=="https://webauthn.io/")try{Process.Start(e.Uri);}catch(Exception err){MessageBox.Show(err.Message);}
   };
   core.PermissionRequested+=(s,e)=>{e.State=CoreWebView2PermissionState.Deny;};
   core.WebMessageReceived+=async (s,e)=>{
    if(closing||e.Source!=Origin||core.Source!=Origin)return;
    try{
     string msg=e.TryGetWebMessageAsString();
     if(msg==null||msg.Length>32768)return;
     string reply=await Task.Run(()=>Dispatch(msg));
     if(!closing&&reply!=null&&core.Source==Origin)core.PostWebMessageAsJson(reply);
    }catch(Exception err){if(!closing)MessageBox.Show(form,err.Message,"PrivateKey Studio");}
   };
   core.Navigate(Origin);
  }
  static void Run(){
   Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
   var form=new Form{Text="PrivateKey Studio 4.1  •  Desktop",StartPosition=FormStartPosition.CenterScreen,MinimumSize=new Size(880,590),WindowState=FormWindowState.Maximized,BackColor=Color.FromArgb(16,17,22)};
   form.Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
   var web=new WebView2{Dock=DockStyle.Fill,DefaultBackgroundColor=form.BackColor};
   form.Controls.Add(web);
   form.Shown+=async (s,e)=>{try{await Setup(form,web);}catch(Exception ex){if(!closing){MessageBox.Show(form,"Kiểm tra Microsoft Edge WebView2 Runtime và thư mục DLL.\n"+ex.Message,form.Text);form.Close();}}};
   bool done=false;
   form.FormClosing+=async (s,e)=>{
    if(done)return;
    e.Cancel=true;if(closing)return;
    if(MessageBox.Show(form,"Đóng Studio và kết thúc phiên? Hãy xuất mẫu TFT trước nếu cần giữ thay đổi chưa lưu.","PrivateKey Studio",MessageBoxButtons.OKCancel)!=DialogResult.OK)return;
    closing=true;form.Text="Đang đóng kết nối…";web.Enabled=false;
    await Task.Yield();
    bool ok=await Task.Run(()=>{lock(gate){try{CloseLink();return true;}catch{return false;}}});
    if(!ok)MessageBox.Show(form,"Chưa xác nhận khóa kho. Hãy thoát quản trị trên TFT.");
    done=true;form.Close();
   };
   Application.Run(form);
  }
  [STAThread] static void Main(){
   try{ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;ServicePointManager.Expect100Continue=false;Run();}
   catch(Exception ex){MessageBox.Show(ex.Message,"PrivateKey Studio Desktop");}
  }
 }
}
