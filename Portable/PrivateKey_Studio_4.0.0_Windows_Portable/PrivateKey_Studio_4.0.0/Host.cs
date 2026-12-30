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
  static string key,host;
  static bool connected;
  static long lastSeen, lastAction;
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
  static void Send(Stream s,string mime,byte[] b){
   var head=Encoding.ASCII.GetBytes("HTTP/1.1 200 OK\r\nConnection: close\r\nCache-Control: no-store\r\nReferrer-Policy: no-referrer\r\nX-Content-Type-Options: nosniff\r\nContent-Security-Policy: default-src 'none'; frame-ancestors 'none'; base-uri 'none'; form-action 'none'; script-src 'self' 'unsafe-inline'; style-src 'self' 'unsafe-inline'; img-src 'self' data: blob:; font-src data:; connect-src 'self'\r\nContent-Type: "+mime+"\r\nContent-Length: "+b.Length+"\r\n\r\n");
   s.Write(head,0,head.Length);s.Write(b,0,b.Length);
  }
  static void Serve(object client){
   using(var tcp=(System.Net.Sockets.TcpClient)client)try{
    tcp.ReceiveTimeout=5000;tcp.SendTimeout=8000;
    var stream=tcp.GetStream();var buf=new byte[16384];int n=0;
    while(n<buf.Length){
     int next=stream.ReadByte();if(next<0)return;buf[n++]=(byte)next;
     if(n>=4&&buf[n-4]==13&&buf[n-3]==10&&buf[n-2]==13&&buf[n-1]==10)break;
    }
    if(n>=buf.Length)return;
    var lines=Encoding.ASCII.GetString(buf,0,n).Split(new[]{"\r\n"},StringSplitOptions.RemoveEmptyEntries);
    var req=lines[0].Split(' ');
    var headers=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
    foreach(string line in lines.Skip(1)){int at=line.IndexOf(':');headers.Add(line.Substring(0,at),line.Substring(at+1).Trim());}
    if(headers["Host"]!=host||headers.ContainsKey("Transfer-Encoding"))return;
    string path=req[1];
    if(req[0]=="GET"){
     string file=path=="/"?"index.html":path.Substring(1);
     if(!Regex.IsMatch(file,@"\A[a-z]+\.(js|css|html|ico)\z"))return;
     using(var res=typeof(Program).Assembly.GetManifestResourceStream("ui."+file)){
      if(res==null)return;
      using(var ms=new MemoryStream()){res.CopyTo(ms);Send(stream,file.EndsWith(".js")?"application/javascript; charset=utf-8":file.EndsWith(".css")?"text/css; charset=utf-8":file.EndsWith(".ico")?"image/x-icon":"text/html; charset=utf-8",ms.ToArray());}
     }
     return;
    }
    if(req[0]!="POST"||headers["Origin"]!="http://"+host||headers["X-Studio"]!=key||headers["Content-Type"]!="application/json")return;
    int count=int.Parse(headers["Content-Length"]);if(count<0||count>8192)return;
    for(int i=0;i<count;){int len=stream.Read(buf,i,count-i);if(len<1)return;i+=len;}
    string reply;
    lock(gate){
     lastSeen=DateTime.UtcNow.Ticks;
     try{reply=json.Serialize(Command(path,Encoding.UTF8.GetString(buf,0,count)));}
     catch(Exception ex){reply=json.Serialize(new{ok=false,error=ex.Message,connected=connected,unlocked=api.Token!=""});}
     finally{Array.Clear(buf,0,buf.Length);lastSeen=DateTime.UtcNow.Ticks;}
    }
    Send(stream,"application/json; charset=utf-8",Encoding.UTF8.GetBytes(reply));
   }catch(Exception){}
  }
  [STAThread] static void Main(){
   try{
    ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
    ServicePointManager.Expect100Continue=false;
    var b=new byte[32];using(var rng=RandomNumberGenerator.Create())rng.GetBytes(b);
    key=BitConverter.ToString(b).Replace("-","");
    var server=new System.Net.Sockets.TcpListener(IPAddress.Loopback,0);
    server.Start();host=server.LocalEndpoint.ToString();
    string url="http://"+host+"/#"+key;
    var edge=new[]{Environment.SpecialFolder.ProgramFilesX86,Environment.SpecialFolder.ProgramFiles}.Select(f=>Path.Combine(Environment.GetFolderPath(f),@"Microsoft\Edge\Application\msedge.exe")).FirstOrDefault(File.Exists);
    lastSeen=lastAction=DateTime.UtcNow.Ticks;
    if(edge!=null)Process.Start(edge,"--app="+url);else Process.Start(url);
    try{
     for(;;){
      if(server.Pending())System.Threading.ThreadPool.QueueUserWorkItem(Serve,server.AcceptTcpClient());
      else System.Threading.Thread.Sleep(25);
      if(System.Threading.Monitor.TryEnter(gate)){
       try{
        if(DateTime.UtcNow.Ticks-lastSeen>TimeSpan.FromSeconds(95).Ticks)break;
        if(api.Token!=""&&DateTime.UtcNow.Ticks-lastAction>TimeSpan.FromMinutes(5).Ticks)try{CloseLink();}catch{}
       }finally{System.Threading.Monitor.Exit(gate);}
      }
     }
    }finally{server.Stop();try{CloseLink();}catch{}}
   }catch(Exception e){MessageBox.Show(e.Message,"PrivateKey Studio 4.0");}
  }
 }
}
