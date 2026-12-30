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
 static class Program {
  [STAThread] static void Main() {
   ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
   ServicePointManager.Expect100Continue=false;
   Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false);
   Application.Run(new Studio());
  }
 }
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

 sealed class Studio:Form {
  static Color Bg {get{return Design.Bg;}} static Color Card {get{return Design.Surface;}} static Color Ink {get{return Design.Ink;}} static Color Muted {get{return Design.Muted;}} static Color Accent {get{return Design.Accent;}}
  readonly Api api=new Api();
  readonly PageDeck tabs=new PageDeck();
  readonly List<NavButton> navigation=new List<NavButton>();
  readonly Label homeConnection=new Label(),homeVault=new Label(),homeAccount=new Label(),homeFinger=new Label(),homeDetail=new Label();
  readonly TextBox searchAccounts=new TextBox(); readonly Label accountCount=new Label();
  List<Dictionary<string,object>> accountData=new List<Dictionary<string,object>>(); int fingerCount=-1;
  readonly Label transportBadge=new Label(), vaultBadge=new Label(), pageTitle=new Label(), firmwareLabel=new Label();
  string connectedFirmware="";
  Button createButton; string verifiedTransport="";
  readonly Label status=new Label(), wifiStatus=new Label(), serialStatus=new Label();
  readonly TextBox fp=new TextBox(), master=new TextBox(), log=new TextBox();
  readonly ComboBox ports=new ComboBox(), managePorts=new ComboBox();
  readonly ListView accounts=new ListView(), fingers=new ListView(), keys=new ListView();
  readonly Label pinState=new Label(), fingerState=new Label(), keyPage=new Label(), bootState=new Label();
  readonly TextBox bootTitle=new TextBox(), bootSub=new TextBox();
  readonly ComboBox theme=new ComboBox(), logo=new ComboBox();
  readonly Panel accentColor=new Panel(), bgColor=new Panel();
  readonly Panel tftPreview=new Panel();
  readonly ComboBox previewScreen=new ComboBox();
  readonly FlowLayoutPanel themeGallery=new FlowLayoutPanel();
  static readonly string[] ThemeNames={"Cyan đêm","Ngọc lục bảo","Vàng hổ phách","Hồng tím","Tím lavender","Cam hoàng hôn","Đỏ san hô","Xanh mint","Bạc titan","Trắng đen","Xanh chanh","Xanh đại dương","Tự chọn màu","Phantom Origin","Cyber Security","Minimal Dark","Minimal Light","Midnight Blue","Luxury Gold","Cyberpunk","Terminal Hacker","Military Tactical","Ocean Glass","Retro Pixel","Pure OLED","Crimson Guard","Arctic Security","Material UI","Amber Vault","Neon Matrix","Royal Purple","Industrial","Monochrome Pro"};
  static readonly int[] ThemeAccent={0x3e7f,0x4f4f,0xfda8,0xf81f,0x7bff,0xfd45,0xfacc,0x47fb,0xbdf7,0xffff,0x97e0,0x05ff,0,0xb22c,0x07b1,0xef7d,0x2124,0x655f,0xd5ad,0xeabf,0x7fe8,0xbe53,0x671d,0xfe6e,0xffff,0xfa8a,0x2352,0xbddf,0xfda7,0x07f9,0xbcbf,0xf528,0x2124};
  static readonly int[] ThemeBackground={0x0864,0x0924,0x2103,0x2008,0x1009,0x2803,0x2808,0x0928,0x1084,0x0000,0x1122,0x084b,0,0x1041,0x0081,0x10a2,0xf7be,0x08a5,0x1081,0x1845,0x0841,0x2123,0x0167,0x2106,0x0000,0x2041,0xef9f,0x1905,0x20c1,0x00a3,0x1885,0x2145,0xdefb};
  string logoImage="";
  bool busy=false, exists=false, statusKnown=false, keyUnlocked=false, bootLoaded=false;
  int revision, keyRevision, page=0;
  SerialPort serial;
  readonly Timer timer=new Timer();
  static string S(Dictionary<string,object> d,string k){return d.ContainsKey(k)?Convert.ToString(d[k]):"";}
  static int N(Dictionary<string,object> d,string k){return d.ContainsKey(k)?Convert.ToInt32(d[k]):0;}
  static bool B(Dictionary<string,object> d,string k){return d.ContainsKey(k)&&Convert.ToBoolean(d[k]);}
  static Dictionary<string,object> D(params object[] args){var d=new Dictionary<string,object>();for(int i=0;i<args.Length;i+=2)d[(string)args[i]]=args[i+1];return d;}
  static IEnumerable<Dictionary<string,object>> Items(Dictionary<string,object> d){if(d.ContainsKey("items"))foreach(object x in (IEnumerable)d["items"])yield return (Dictionary<string,object>)x;}
  Label LabelOf(string t,int size=11, bool bold=false){return new Label{Text=t,AutoSize=true,ForeColor=Ink,Font=Design.FontAt(size,bold),Margin=new Padding(0,5,0,5)};}
  Button Btn(string t,Action a,bool primary=false){
   bool danger=t=="Xóa"||t=="Tắt PIN AutoType";
   var b=new FluentButton{Primary=primary,Danger=danger,Text=t,AutoSize=true,MinimumSize=new Size(94,38),FlatStyle=FlatStyle.Flat,BackColor=primary?Accent:danger?Design.DangerBg:Design.Surface,ForeColor=primary?Design.DarkInk:danger?Design.Error:Ink,Font=Design.FontAt(10.5f,true),Margin=new Padding(0,4,8,4),Padding=new Padding(12,0,12,0),Cursor=Cursors.Hand};
   b.FlatAppearance.BorderColor=primary?Accent:Design.Border;b.FlatAppearance.MouseOverBackColor=Design.Selected;b.FlatAppearance.MouseDownBackColor=Design.Selected;
   b.Click+=(sender,e)=>{try{a();}catch(Exception ex){Report(ex.Message,true);}};return b;
  }
  FlowLayoutPanel Row(params Control[] c){var f=new FlowLayoutPanel{AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,WrapContents=true,Margin=new Padding(0,1,0,1),Padding=new Padding(0),Tag="row"};f.Controls.AddRange(c);return f;}
  void Style(TextBox t,int w=350,bool secret=false){t.Width=w;t.BackColor=Design.Elevated;t.ForeColor=Ink;t.BorderStyle=BorderStyle.FixedSingle;t.UseSystemPasswordChar=secret;t.Font=Design.FontAt(11);t.Margin=new Padding(0,4,8,5);t.MinimumSize=new Size(0,30);}
  void ComboStyle(ComboBox c){c.BackColor=Design.Elevated;c.ForeColor=Ink;c.FlatStyle=FlatStyle.Flat;c.Font=Design.FontAt(11);c.Margin=new Padding(0,8,8,5);}
  void ListStyle(ListView l,params string[] names){
   l.Height=275;l.View=View.Details;l.FullRowSelect=true;l.MultiSelect=false;l.HideSelection=false;l.BackColor=Card;l.ForeColor=Ink;l.BorderStyle=BorderStyle.FixedSingle;l.Font=Design.FontAt(11);l.OwnerDraw=true;l.Tag="stretch";l.Margin=new Padding(0,10,0,10);Design.Buffered(l);
   foreach(var n in names)l.Columns.Add(n,200);
   l.DrawColumnHeader+=(sender,e)=>{using(var b=new SolidBrush(Design.Elevated))e.Graphics.FillRectangle(b,e.Bounds);using(var font=Design.FontAt(10,true))TextRenderer.DrawText(e.Graphics,e.Header.Text,font,Rectangle.Inflate(e.Bounds,-9,0),Muted,TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix);};
   l.DrawItem+=(sender,e)=>{};
   l.DrawSubItem+=(sender,e)=>{Color bg=e.Item.Selected?Design.Selected:e.ItemIndex%2==0?Card:Design.Elevated;using(var b=new SolidBrush(bg))e.Graphics.FillRectangle(b,e.Bounds);TextRenderer.DrawText(e.Graphics,e.SubItem.Text,l.Font,Rectangle.Inflate(e.Bounds,-9,0),Ink,TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix);};
   var rowSize=new ImageList{ImageSize=new Size(1,29),ColorDepth=ColorDepth.Depth32Bit};l.SmallImageList=rowSize;l.Disposed+=(sender,e)=>rowSize.Dispose();
   l.Resize+=(sender,e)=>{if(l.Columns.Count>0&&l.ClientSize.Width>50){int w=Math.Max(40,(l.ClientSize.Width-24)/l.Columns.Count);foreach(ColumnHeader h in l.Columns)h.Width=w;}};
  }
  FlowLayoutPanel Section(string title,string desc){
   var c=new FluentCard{AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,FlowDirection=FlowDirection.TopDown,WrapContents=false,BackColor=Card,Padding=new Padding(17,13,17,13),Margin=new Padding(0,8,0,6),Tag="section"};
   c.Controls.Add(LabelOf(title,14,true));if(desc!=""){var note=LabelOf(desc,10);note.ForeColor=Muted;note.Tag="muted";c.Controls.Add(note);}return c;
  }
  void FitFlow(FlowLayoutPanel f,int width){
   width=Math.Max(200,width);f.SuspendLayout();
   foreach(Control c in f.Controls){
    if(c is Label){c.MaximumSize=new Size(width,0);}
    else if(c is ListView||Equals(c.Tag,"stretch")){c.Width=width;}
    else if(c is FlowLayoutPanel){
     var inner=(FlowLayoutPanel)c;inner.MinimumSize=System.Drawing.Size.Empty;inner.MaximumSize=new Size(width,0);inner.Width=width;
     if(Equals(inner.Tag,"section")){int available=Math.Max(180,width-inner.Padding.Horizontal);inner.MinimumSize=new Size(width,0);FitFlow(inner,available);}
     else if(Equals(inner.Tag,"pair")){
      int per=width>=630?(width-14)/2:width;
      foreach(Control part in inner.Controls){var card=part as FlowLayoutPanel;if(card==null)continue;card.MinimumSize=System.Drawing.Size.Empty;card.MaximumSize=new Size(per,0);card.Width=per;card.MinimumSize=new Size(per,0);card.Margin=new Padding(0,4,width>=630?7:0,4);FitFlow(card,Math.Max(180,per-card.Padding.Horizontal));}
     }
     else if(Equals(inner.Tag,"row")){foreach(Control field in inner.Controls){if(field is TextBox){if(field==fp)field.Width=Math.Max(200,width-140);else if(field==master)field.Width=Math.Max(220,Math.Min(480,width-220));else field.Width=Math.Max(100,Math.Min(450,width-16));}}}
    }else if(c is TextBox){c.Width=Math.Min(450,width);}
   }
   f.ResumeLayout(true);
  }
  FlowLayoutPanel Page(string title,string description){
   var panel=new Panel{BackColor=Bg};var f=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true,Padding=new Padding(25,17,25,24)};
   Design.Buffered(f);var desc=LabelOf(description,11);desc.ForeColor=Muted;desc.Tag="muted";f.Controls.Add(desc);
   panel.Controls.Add(f);tabs.AddPage(panel);
   Action fit=()=>{FitFlow(f,Math.Max(240,f.ClientSize.Width-f.Padding.Horizontal-24));};
   f.SizeChanged+=(sender,e)=>fit();f.VisibleChanged+=(sender,e)=>{if(f.Visible)fit();};return f;
  }
  FlowLayoutPanel Pair(params Control[] c){var p=Row(c);p.Tag="pair";p.Margin=new Padding(0);return p;}
  void ThemeTree(Control c){
   if(c==accentColor||c==bgColor||c==fill368||c==track368)return;
   if(c is NavButton){c.BackColor=Design.Sidebar;c.ForeColor=Ink;}
   else if(c is FluentButton){var b=(FluentButton)c;b.BackColor=b.Primary?Accent:b.Danger?Design.DangerBg:Card;b.ForeColor=b.Primary?Design.DarkInk:b.Danger?Design.Error:Ink;}
   else if(c is TextBox||c is ComboBox||c is ListView){c.BackColor=c is ListView?Card:Design.Elevated;c.ForeColor=Ink;}
   else if(c is Label){c.ForeColor=Equals(c.Tag,"muted")?Muted:Ink;if(c==transportBadge||c==vaultBadge||c==status)c.BackColor=Card;else if(c.Parent!=null)c.BackColor=c.Parent.BackColor;}
   else if(c is Panel||c is Form){c.BackColor=Equals(c.Tag,"sidebar")?Design.Sidebar:c is FluentCard||Equals(c.Tag,"surface")?Card:c.Parent!=null&&!(c.Parent is Form)?c.Parent.BackColor:Bg;c.ForeColor=Ink;}
   foreach(Control child in c.Controls)ThemeTree(child);c.Invalidate();
  }
  void ToggleTheme(){if(busy)return;Design.Dark=!Design.Dark;ThemeTree(this);UpdateChrome();Report(Design.Dark?"Đã chuyển giao diện tối.":"Đã chuyển giao diện sáng.");}
  void UpdateChrome(){
   firmwareLabel.Text=statusKnown?(connectedFirmware==""?"FW: chưa báo version":"FW: "+connectedFirmware):"FW: chưa kết nối";
   transportBadge.Text=statusKnown?verifiedTransport:"Chưa xác minh";transportBadge.ForeColor=statusKnown?Design.Success:Muted;
   vaultBadge.Text=api.Token!=""?"Kho đã mở":"Kho đang khóa";vaultBadge.ForeColor=api.Token!=""?Design.Success:Muted;
   homeConnection.Text=statusKnown?verifiedTransport:"Chưa kết nối";
   homeVault.Text=api.Token!=""?"Đã mở":"Đang khóa";
   homeAccount.Text=api.Token!=""?accountData.Count.ToString():"—";
   homeFinger.Text=api.Token!=""&&fingerCount>=0?fingerCount.ToString():"—";
   homeDetail.Text=statusKnown?"Đã xác minh chứng chỉ trong lần kết nối gần nhất.":"Chọn Kết nối để xác minh thiết bị bằng USB hoặc Wi-Fi.";
   if(createButton!=null)createButton.Enabled=!busy&&statusKnown&&!exists&&api.Token=="";
  }
  void Report(string msg,bool error=false){status.Text=msg;status.ForeColor=error?Design.Error:Design.Success;UpdateChrome();}
  void Require(){if(api.Token=="")throw new Exception("Mở kho qua USB hoặc Wi-Fi ở mục Kết nối.");}
  async void Work(Func<Task> action){if(busy)return;busy=true;tabs.Enabled=false;UseWaitCursor=true;Report("Đang xử lý…");status.ForeColor=Muted;try{await action();}catch(Exception ex){if(api.Token=="")ClearViews();Report(ex.Message,true);}finally{busy=false;tabs.Enabled=true;UseWaitCursor=false;UpdateChrome();}}
  Task<Dictionary<string,object>> Call(string endpoint,Dictionary<string,object> body=null){return Task.Run(()=>api.Call(endpoint,body));}
  void ClearViews(){sceneData=null;fxSupported=false;ledChoice.SelectedIndex=-1;accountData.Clear();fingerCount=-1;searchAccounts.Clear();accountCount.Text="Chưa mở kho";accounts.Items.Clear();fingers.Items.Clear();keys.Items.Clear();keyUnlocked=false;bootLoaded=false;quickLoaded=false;qFavorite.Items.Clear();qRows.Controls.Clear();qIds.Clear();qModeFields.Clear();pinState.Text="Chưa mở kho";fingerState.Text="Chưa mở kho";bootTitle.Clear();bootSub.Clear();logoImage="";bootState.Text="Chưa tải cấu hình";if(theme.Items.Count>0)theme.SelectedIndex=0;if(logo.Items.Count>0)logo.SelectedIndex=0;tftPreview.Invalidate();wifiStatus.Text="Kho đang khóa";}
  bool Confirm(string s){return MessageBox.Show(this,s,"Xác nhận",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)==DialogResult.Yes;}
  public Studio(){
   Icon=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
   Text="PrivateKey Studio 3.2.7 • Portable";StartPosition=FormStartPosition.CenterScreen;AutoScaleMode=AutoScaleMode.Dpi;AutoScaleDimensions=new SizeF(96,96);Size=new Size(1320,850);MinimumSize=new Size(940,650);BackColor=Bg;ForeColor=Ink;Font=Design.FontAt(10.5f);
   Design.Buffered(this);
   var sidebar=new Panel{Dock=DockStyle.Left,Width=228,BackColor=Design.Sidebar,Tag="sidebar"};
   var brand=new Panel{Dock=DockStyle.Top,Height=109,Padding=new Padding(18,18,12,0),BackColor=Design.Sidebar,Tag="sidebar"};
   var mark=new PictureBox{Image=Icon==null?null:Icon.ToBitmap(),SizeMode=PictureBoxSizeMode.Zoom,Location=new Point(18,21),Size=new Size(36,36)};brand.Controls.Add(mark);var name=LabelOf("PrivateKey",18,true);name.Location=new Point(60,17);brand.Controls.Add(name);
   var sub=LabelOf("Studio 3.2.7 Portable",9);sub.ForeColor=Muted;sub.Tag="muted";sub.Location=new Point(62,49);brand.Controls.Add(sub);
   var credit=LabelOf("© Nguyễn Duy Khánh",9);credit.Location=new Point(18,76);credit.ForeColor=Muted;credit.Tag="muted";brand.Controls.Add(credit);
   var navPanel=new Panel{AutoScroll=true,Dock=DockStyle.Fill,BackColor=Design.Sidebar,Tag="sidebar",Padding=new Padding(0,4,0,0)};
   string[] names={"Tổng quan","Kết nối","Tài khoản","Vân tay & PIN","Passkey","Khởi động TFT","USB / COM","Khôi phục","Truy cập nhanh"};
   string[] icons={"home","connect","vault","finger","key","screen","usb","recovery","key"};
   for(int i=0;i<names.Length;i++){int index=i;var n=new NavButton(names[i],icons[i]);n.Click+=(sender,e)=>{if(!busy)tabs.SelectedIndex=index;};navigation.Add(n);}
   for(int i=navigation.Count-1;i>=0;i--)navPanel.Controls.Add(navigation[i]);
   var sideFooter=new Panel{Dock=DockStyle.Bottom,Height=128,Padding=new Padding(18,8,12,8),BackColor=Design.Sidebar,Tag="sidebar"};
   var toggle=Btn("Sáng / Tối",ToggleTheme);toggle.Location=new Point(15,8);toggle.Width=192;sideFooter.Controls.Add(toggle);var local=LabelOf("ESP32-S3  •  Portable",10,true);local.ForeColor=Muted;local.Tag="muted";local.Location=new Point(18,57);sideFooter.Controls.Add(local);
   firmwareLabel.Text="FW: chưa kết nối";firmwareLabel.AutoSize=true;firmwareLabel.Font=Design.FontAt(10);firmwareLabel.ForeColor=Muted;firmwareLabel.Tag="muted";firmwareLabel.Location=new Point(18,82);sideFooter.Controls.Add(firmwareLabel);
   sidebar.Controls.Add(navPanel);sidebar.Controls.Add(sideFooter);sidebar.Controls.Add(brand);
   var body=new Panel{Dock=DockStyle.Fill,BackColor=Bg};
   var header=new Panel{Dock=DockStyle.Top,Height=81,BackColor=Bg,Padding=new Padding(25,12,24,8)};
   pageTitle.Font=Design.FontAt(24,true);pageTitle.ForeColor=Ink;pageTitle.AutoSize=true;pageTitle.Location=new Point(25,16);header.Controls.Add(pageTitle);
   var badges=new FlowLayoutPanel{Dock=DockStyle.Right,FlowDirection=FlowDirection.LeftToRight,WrapContents=false,AutoSize=true,Padding=new Padding(0,11,0,0)};
   foreach(Label badge in new[]{transportBadge,vaultBadge}){badge.AutoSize=true;badge.BackColor=Card;badge.ForeColor=Muted;badge.Font=Design.FontAt(10,true);badge.Padding=new Padding(10,8,10,8);badge.Margin=new Padding(6,0,0,0);badges.Controls.Add(badge);}header.Controls.Add(badges);
   status.Dock=DockStyle.Bottom;status.Height=45;status.Padding=new Padding(23,8,12,0);status.BackColor=Card;status.Font=Design.FontAt(10.5f);status.Text="Sẵn sàng. Chưa kết nối thiết bị.";status.ForeColor=Muted;status.AutoEllipsis=true;
   tabs.Dock=DockStyle.Fill;tabs.BackColor=Bg;body.Controls.Add(tabs);body.Controls.Add(status);body.Controls.Add(header);Controls.Add(body);Controls.Add(sidebar);
   tabs.Changed+=(sender,e)=>{int index=tabs.SelectedIndex;pageTitle.Text=names[index];for(int i=0;i<navigation.Count;i++){navigation[i].Active=i==index;navigation[i].Invalidate();}try{if(index==1&&api.Wire==null)RefreshManagePorts();if(index==6&&serial==null)RefreshPorts();if(index==8&&!busy&&api.Token!=""&&!quickLoaded)Work(async()=>{await LoadQuick();Report("Đã tải 13 phím tắt.");});}catch(Exception ex){Report("Không quét được COM: "+ex.Message,true);}};
   MakeOverview();MakeConnection();MakeAccounts();MakeFingers();MakePasskeys();MakeBoot();MakeSerial();MakeRecovery();MakeQuick();
   Shown+=(sender,e)=>{foreach(Control panel in tabs.Controls){if(panel.Controls.Count>0&&panel.Controls[0] is FlowLayoutPanel){var flow=(FlowLayoutPanel)panel.Controls[0];if(flow.Visible)FitFlow(flow,Math.Max(240,flow.ClientSize.Width-flow.Padding.Horizontal-24));}}};
   ThemeTree(this);UpdateChrome();
   timer.Interval=150;timer.Tick+=(sender,e)=>Poll();timer.Start();
   FormClosing+=(sender,e)=>{if(busy){e.Cancel=true;Report("Chờ tác vụ hoàn tất trước khi đóng.",true);return;}if(api.Token!=""&&!Confirm("Đóng Studio? Hãy khóa kho từ mục Kết nối trước khi thoát. Phiên còn lại sẽ hết hạn theo firmware.")){e.Cancel=true;return;}CloseSerial();if(api.Wire!=null){api.Wire.Dispose();api.Wire=null;}api.Token="";master.Clear();};
  }
  FlowLayoutPanel Metric(string label,Label value,string desc){var c=Section(label,"");value.AutoSize=true;value.Font=Design.FontAt(21,true);value.ForeColor=Ink;c.Controls.Add(value);var note=LabelOf(desc,10);note.Tag="muted";note.ForeColor=Muted;c.Controls.Add(note);return c;}
  void MakeOverview(){
   var f=Page("Tổng quan","Quản lý khóa bảo mật cá nhân từ một nơi.");
   var hero=Section("PrivateKey S3","Thiết bị ESP32-S3 · Hỗ trợ firmware 3.6.9");
   homeDetail.AutoSize=true;homeDetail.Font=Design.FontAt(11);homeDetail.Tag="muted";hero.Controls.Add(homeDetail);
   hero.Controls.Add(Row(Btn("Kết nối thiết bị",()=>tabs.SelectedIndex=1,true),Btn("Chẩn đoán COM",()=>tabs.SelectedIndex=6)));f.Controls.Add(hero);
   f.Controls.Add(Pair(Metric("Kết nối",homeConnection,"USB / COM hoặc Wi-Fi"),Metric("Kho bảo mật",homeVault,"Phiên quản trị trong RAM")));
   f.Controls.Add(Pair(Metric("Tài khoản",homeAccount,"Số mục đã tải trong phiên"),Metric("Vân tay",homeFinger,"Tải danh sách ở mục Vân tay & PIN")));
   var actions=Section("Thao tác nhanh","");actions.Controls.Add(Row(Btn("Quản lý tài khoản",()=>tabs.SelectedIndex=2),Btn("Vân tay & PIN",()=>tabs.SelectedIndex=3),Btn("Passkey",()=>tabs.SelectedIndex=4),Btn("Giao diện TFT",()=>tabs.SelectedIndex=5)));f.Controls.Add(actions);
   var safe=Section("Bảo mật & khôi phục","Studio không lưu Master, PIN hoặc mật khẩu tài khoản xuống ổ đĩa.");safe.Controls.Add(Row(Btn("Kiểm thử Security Key",()=>Process.Start("https://webauthn.io/")),Btn("Hướng dẫn khôi phục",()=>tabs.SelectedIndex=7)));f.Controls.Add(safe);
  }
  void MakeConnection(){
   var f=Page("Kết nối","Chọn USB/COM hoặc Wi-Fi, xác minh chứng chỉ, sau đó mở kho bằng Master hiện tại.");
   var cert=Section("Chứng chỉ thiết bị","SHA-256 từ dashboard_fingerprint.txt của đúng gói firmware đã nạp.");f.Controls.Add(cert);
   Style(fp,680);fp.Font=new Font("Consolas",10);cert.Controls.Add(Row(fp,Btn("Chọn tệp",()=>{using(var d=new OpenFileDialog{Filter="Tệp văn bản|*.txt|Tất cả|*.*"})if(d.ShowDialog()==DialogResult.OK){var m=Regex.Match(File.ReadAllText(d.FileName),@"(?im)^[ \t]*([A-Fa-f0-9]{64}|(?:[A-Fa-f0-9]{2}:){31}[A-Fa-f0-9]{2})[ \t\r]*$");if(!m.Success)throw new Exception("Không tìm thấy SHA-256 trong tệp.");fp.Text=m.Groups[1].Value;}})));
   var usb=Section("USB / COM","TFT → Quản lý USB → quét vân tay chính. Chọn cổng UART CH343.");
   managePorts.DropDownStyle=ComboBoxStyle.DropDownList;managePorts.Width=130;ComboStyle(managePorts);RefreshManagePorts();
   usb.Controls.Add(Row(managePorts,Btn("Quét COM",RefreshManagePorts),Btn("Kết nối USB",()=>Work(async()=>{
    if(api.Token!="")throw new Exception("Khóa kho trước khi đổi kết nối.");
    if(managePorts.SelectedItem==null)throw new Exception("Chọn COM của CH343.");
    CloseSerial();if(api.Wire!=null){api.Wire.Dispose();api.Wire=null;}
    api.Pin=Regex.Replace(fp.Text.Trim(),@"[:\s-]","").ToUpperInvariant();statusKnown=false;bootLoaded=false;verifiedTransport="";
    if(!Regex.IsMatch(api.Pin,@"\A[0-9A-F]{64}\z"))throw new Exception("Cần SHA-256 chứng chỉ đúng gói đã nạp.");
    try{api.Wire=new Wired(managePorts.Text);var r=await Call("/api/status");exists=B(r,"exists");connectedFirmware=r.ContainsKey("firmware")?S(r,"firmware"):"";statusKnown=true;verifiedTransport="USB • "+managePorts.Text;wifiStatus.Text="USB TLS • "+managePorts.Text+(exists?" • Kho hiện có":" • Chưa có kho");Report(wifiStatus.Text);}
    catch{if(api.Wire!=null){api.Wire.Dispose();api.Wire=null;}throw;}
   }),true),Btn("Ngắt USB",()=>Work(async()=>{
    if(api.Wire==null)return;
    try{if(api.Token!="")await Call("/api/logout",D());}
    finally{api.Token="";api.Wire.Dispose();api.Wire=null;statusKnown=false;verifiedTransport="";ClearViews();}
    Report("Đã ngắt USB.");
   }))));
   var wifi=Section("Wi-Fi / HTTPS","Chỉ dùng khi TFT đang ở Quản lý Wi-Fi và PC đã kết nối AP của ESP32.");
   wifi.Controls.Add(Row(Btn("Kết nối Wi-Fi",()=>Work(async()=>{if(api.Token!="")throw new Exception("Khóa kho trước khi đổi kết nối.");if(api.Wire!=null){api.Wire.Dispose();api.Wire=null;}api.Pin=Regex.Replace(fp.Text.Trim(),@"[:\s-]","").ToUpperInvariant();statusKnown=false;bootLoaded=false;verifiedTransport="";var r=await Call("/api/status");exists=B(r,"exists");connectedFirmware=r.ContainsKey("firmware")?S(r,"firmware"):"";statusKnown=true;verifiedTransport="Wi-Fi • HTTPS";wifiStatus.Text=exists?"Đã xác minh HTTPS • Kho hiện có":"Đã xác minh HTTPS • Chưa có kho (không tự tạo)";Report(wifiStatus.Text);}),true),Btn("Mở Dashboard",()=>Process.Start(Api.BaseUrl))));
   f.Controls.Add(Pair(usb,wifi));
   var vault=Section("Mở kho bảo mật","Master hiện tại khác PIN AutoType 6 số và PIN FIDO.");f.Controls.Add(vault);
   wifiStatus.AutoSize=true;wifiStatus.ForeColor=Muted;wifiStatus.Tag="muted";wifiStatus.Text="Chưa kết nối";vault.Controls.Add(wifiStatus);
   Style(master,380,true);vault.Controls.Add(LabelOf("Mật khẩu Master hiện tại",10,true));
   vault.Controls.Add(Row(master,Btn("Mở kho",()=>Work(async()=>{if(!statusKnown||!exists)throw new Exception("Kết nối thiết bị và dùng kho hiện có.");if(api.Token!="")throw new Exception("Kho đã mở.");string m=master.Text;master.Clear();try{var r=await Call("/api/unlock",D("master",m,"create",false));api.Token=S(r,"token");if(api.Token=="")throw new Exception("Thiếu mã phiên.");wifiStatus.Text="Kho đã mở • Phiên lưu trong RAM";await RefreshAccounts();Report("Đã mở kho hiện có.");}finally{m=null;}}),true),Btn("Khóa kho",()=>Work(async()=>{try{if(api.Token!="")await Call("/api/logout",D());}finally{api.Token="";ClearViews();master.Clear();}Report("Đã khóa kho.");}))));
   createButton=Btn("Khởi tạo kho trống",()=>CreateVault());createButton.Enabled=false;
   vault.Controls.Add(Row(createButton,Btn("Chẩn đoán COM",()=>tabs.SelectedIndex=6),Btn("Kiểm thử Security Key",()=>Process.Start("https://webauthn.io/"))));
  }
  void CreateVault(){
   if(!statusKnown||exists||api.Token!="")throw new Exception("Chỉ cho phép tạo khi đã xác minh thiết bị không có kho.");
   if(!Confirm("Thiết bị báo chưa có kho. Không chọn nếu đang cần khôi phục kho cũ. Tạo kho mới?"))return;
   var a=Prompt("Khởi tạo kho trống",new[]{"Master mới (14–96 byte)","Nhập lại Master"},new[]{"",""},new[]{true,true});if(a==null)return;
   int n=Encoding.UTF8.GetByteCount(a[0]);if(n<14||n>96||a[0]!=a[1]){Array.Clear(a,0,a.Length);throw new Exception("Master không hợp lệ hoặc không khớp.");}
   Work(async()=>{try{var st=await Call("/api/status");if(B(st,"exists"))throw new Exception("Kho hiện có, hủy khởi tạo.");var r=await Call("/api/unlock",D("master",a[0],"create",true));api.Token=S(r,"token");exists=true;wifiStatus.Text="Kho mới đã mở";await RefreshAccounts();Report("Đã tạo kho mới.");}finally{Array.Clear(a,0,a.Length);}});
  }
  void RefreshList(ListView list,IEnumerable<Dictionary<string,object>> data,params string[] cols){list.Items.Clear();foreach(var d in data){var i=new ListViewItem(cols.Select(k=>S(d,k)).ToArray());i.Tag=d;list.Items.Add(i);}}
  Dictionary<string,object> Selected(ListView l){if(l.SelectedItems.Count!=1)throw new Exception("Chọn một mục trước.");return (Dictionary<string,object>)l.SelectedItems[0].Tag;}
  async Task RefreshAccounts(){Require();quickLoaded=false;var r=await Call("/api/list");revision=N(r,"revision");accountData=Items(r).ToList();FilterAccounts();}
  void FilterAccounts(){string q=searchAccounts.Text.Trim();var results=accountData.Where(d=>new[]{"name","site","user"}.Any(k=>S(d,k).IndexOf(q,StringComparison.CurrentCultureIgnoreCase)>=0)).ToList();RefreshList(accounts,results,"name","site","user");accountCount.Text=api.Token==""?"Chưa mở kho":results.Count+" / "+accountData.Count+" tài khoản";UpdateChrome();}
  void MakeAccounts(){
   var f=Page("Tài khoản","Quản lý kho hiện có. Studio không đọc lại mật khẩu; thao tác tự gõ chỉ thực hiện trên TFT.");
   var card=Section("Danh sách tài khoản","Tìm theo tên, website hoặc tên đăng nhập.");f.Controls.Add(card);Style(searchAccounts,380);searchAccounts.TextChanged+=(sender,e)=>FilterAccounts();accountCount.AutoSize=true;accountCount.Tag="muted";card.Controls.Add(Row(searchAccounts,Btn("Xóa tìm kiếm",()=>searchAccounts.Clear()),accountCount));ListStyle(accounts,"Tên tài khoản","Website","Tên đăng nhập");card.Controls.Add(accounts);
   card.Controls.Add(Row(Btn("Làm mới",()=>Work(async()=>{await RefreshAccounts();Report("Đã tải tài khoản.");})),Btn("Thêm",()=>EditAccount(null),true),Btn("Sửa",()=>EditAccount(Selected(accounts))),Btn("Xóa",()=>{var d=Selected(accounts);if(Confirm("Xóa tài khoản "+S(d,"name")+"?"))Work(async()=>{Require();await Call("/api/delete",D("id",N(d,"id"),"revision",revision));await RefreshAccounts();Report("Đã xóa tài khoản.");});})));
  }
  void EditAccount(Dictionary<string,object> d){
   Require();var values=Prompt("Tài khoản",new[]{"Tên hiển thị","Website","Tên đăng nhập","Mật khẩu (để trống khi giữ mật khẩu cũ)"},new[]{d==null?"":S(d,"name"),d==null?"":S(d,"site"),d==null?"":S(d,"user"),""},new[]{false,false,false,true});
   if(values==null)return;if(values[0].Trim()==""||values[2]==""||(d==null&&values[3]==""))throw new Exception("Nhập tên, tên đăng nhập và mật khẩu cho tài khoản mới.");
   Work(async()=>{try{await Call("/api/save",D("id",d==null?-1:N(d,"id"),"revision",revision,"name",values[0].Normalize(),"site",values[1],"user",values[2],"password",values[3]));await RefreshAccounts();Report("Đã lưu trên ESP32.");}finally{Array.Clear(values,0,values.Length);}});
  }
  string[] Prompt(string title,string[] labels,string[] defaults,bool[] secrets){
   using(var dlg=new Form{Text=title,StartPosition=FormStartPosition.CenterParent,Width=620,Height=150+labels.Length*78,BackColor=Bg,ForeColor=Ink,FormBorderStyle=FormBorderStyle.FixedDialog,MinimizeBox=false,MaximizeBox=false,AutoScaleMode=AutoScaleMode.Dpi,AutoScaleDimensions=new SizeF(96,96),Font=Design.FontAt(11)}){
    var f=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,Padding=new Padding(16),AutoScroll=true};dlg.Controls.Add(f);
    var edits=new TextBox[labels.Length];for(int j=0;j<labels.Length;j++){f.Controls.Add(LabelOf(labels[j]));edits[j]=new TextBox{Text=defaults[j]};Style(edits[j],530,secrets[j]);f.Controls.Add(edits[j]);}
    var ok=Btn("Xác nhận",()=>{},true);ok.DialogResult=DialogResult.OK;var cancel=Btn("Hủy",()=>{});cancel.DialogResult=DialogResult.Cancel;f.Controls.Add(Row(ok,cancel));dlg.AcceptButton=ok;dlg.CancelButton=cancel;
    var answer=dlg.ShowDialog(this)==DialogResult.OK?edits.Select(x=>x.Text).ToArray():null;foreach(var t in edits)t.Clear();return answer;
   }
  }
  Dictionary<string,object> sceneData;
  readonly ComboBox ledScene=new ComboBox(),ledChoice=new ComboBox(),ledFX=new ComboBox(),ledEnd=new ComboBox();
  readonly NumericUpDown ledPeriod=new NumericUpDown{Minimum=0,Maximum=100,Width=85},ledCycles=new NumericUpDown{Minimum=0,Maximum=255,Width=85};
  bool fxSupported;
  void UpdateLights(){
   bool manual=fxSupported&&ledChoice.SelectedIndex>=2;
   ledFX.Enabled=manual;
   ledEnd.Enabled=manual&&ledFX.SelectedIndex==1;
   ledPeriod.Enabled=ledCycles.Enabled=manual&&ledFX.SelectedIndex>0;
  }
  void ReadScene(){
   int i=ledScene.SelectedIndex;
   if(i<0||ledChoice.Items.Count==0)return;
   ledChoice.Items[0]=i==0?"Tự động theo cảm biến":"Theo bình thường";
   string k="scene"+i;
   var item=sceneData!=null&&sceneData.ContainsKey(k)?sceneData[k] as Dictionary<string,object>:null;
   fxSupported=item!=null;
   ledChoice.SelectedIndex=fxSupported?N(item,"led"):-1;
   ledFX.SelectedIndex=fxSupported?N(item,"effect"):0;
   ledEnd.SelectedIndex=fxSupported?N(item,"endColor"):0;
   ledPeriod.Value=fxSupported?N(item,"period"):0;
   ledCycles.Value=fxSupported?N(item,"cycles"):0;
   UpdateLights();
  }
  async Task RefreshFingers(){Require();var r=await Call("/api/fingers");sceneData=r;ReadScene();
   var data=Items(r).ToList();fingerCount=data.Count;foreach(var d in data)d["role"]=N(d,"id")==N(r,"primary")?"Chính":"Phụ";RefreshList(fingers,data,"id","name","role");fingerState.Text=data.Count+"/"+S(r,"limit")+" mẫu — chỉ mẫu chính xác thực các chức năng quan trọng.";}
  void MakeFingers(){
   var f=Page("Vân tay & PIN","Dùng PIN AutoType 6 số hiện tại và xác nhận chủ sở hữu trực tiếp trên TFT. Không tự đặt lại PIN.");
   var fc=Section("Mẫu sinh trắc học","ZW111 · Mẫu chính và mẫu phụ");f.Controls.Add(fc);ListStyle(fingers,"ID","Tên","Vai trò");fingers.Height=220;fc.Controls.Add(fingers);fingerState.AutoSize=true;fingerState.ForeColor=Muted;fingerState.Tag="muted";fc.Controls.Add(fingerState);
   fc.Controls.Add(Row(Btn("Làm mới",()=>Work(async()=>{await RefreshFingers();Report("Đã tải mẫu vân tay.");})),Btn("Thêm",()=>FingerOp("add",null),true),Btn("Kiểm tra",()=>FingerOp("test",null)),Btn("Đổi tên",()=>FingerOp("rename",Selected(fingers))),Btn("Đặt làm chính",()=>FingerOp("primary",Selected(fingers)))));
   var light=Section("Đèn ZW111","Firmware 3.6.9 · Đọc cấu hình trước khi đổi. Khi chuyển chế độ tự động / thủ công, ngắt và cấp lại nguồn cảm biến.");
   f.Controls.Add(light);
   QuickCombo(ledChoice,new[]{"Tự động theo cảm biến","Tắt","Xanh dương","Xanh lá","Xanh ngọc","Đỏ","Tím","Vàng","Trắng"});
   ledChoice.SelectedIndex=-1;
   var preview=new PictureBox{Width=42,Height=42,Margin=new Padding(4,4,10,4)};
   Color[] swatches={Color.Gray,Color.Black,Color.DodgerBlue,Color.LimeGreen,Color.Cyan,Color.Red,Color.Magenta,Color.Gold,Color.White};
   preview.Paint+=(sender,e)=>{
     int idx=ledChoice.SelectedIndex;
     e.Graphics.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
     using(var pen=new Pen(idx<0?Color.Gray:swatches[idx],5)){
       if(idx<=0)pen.DashStyle=System.Drawing.Drawing2D.DashStyle.Dot;
       e.Graphics.DrawEllipse(pen,6,6,preview.Width-13,preview.Height-13);
     }
   };
   QuickCombo(ledFX,new[]{"Sáng liên tục","Thở","Nhấp nháy","Sáng dần","Tắt dần"});
   QuickCombo(ledEnd,new[]{"Cùng màu","Xanh dương","Xanh lá","Xanh ngọc","Đỏ","Tím","Vàng","Trắng"});
   ledChoice.SelectedIndexChanged+=(sender,e)=>{UpdateLights();preview.Invalidate();};
   ledFX.SelectedIndexChanged+=(sender,e)=>UpdateLights();
   QuickCombo(ledScene,new[]{"Bình thường","Chờ quét","Quét thành công","Quét thất bại"});
   ledScene.SelectedIndexChanged+=(sender,e)=>ReadScene();
   light.Controls.Add(Row(LabelOf("Trạng thái"),ledScene));
   light.Controls.Add(LabelOf("Lưu từng trạng thái trước khi chuyển. Kết quả hiện khoảng 1 giây.",10));
   light.Controls.Add(Row(preview,ledChoice,Btn("Đọc cấu hình",()=>Work(async()=>{await RefreshFingers();Report(fxSupported?"Đã đọc cấu hình đèn.":"Chỉnh hiệu ứng cần firmware 3.6.9.");}))));
   light.Controls.Add(Row(LabelOf("Hiệu ứng"),ledFX));
   light.Controls.Add(Row(LabelOf("Màu cuối khi thở"),ledEnd));
   light.Controls.Add(Row(LabelOf("Chu kỳ × 0,1 giây"),ledPeriod,LabelOf("Số lần lặp"),ledCycles));
   light.Controls.Add(LabelOf("Chu kỳ 0 dùng tốc độ mặc định. Số lần 0 lặp liên tục.",10));
   light.Controls.Add(Row(Btn("Lưu đèn ZW111",()=>{
     int choice=ledChoice.SelectedIndex;
     if(!fxSupported||choice<0)throw new Exception("Đọc cấu hình trên firmware 3.6.9 rồi chọn màu.");
     if(ledScene.SelectedIndex>0&&(!sceneData.ContainsKey("scene0")||N((Dictionary<string,object>)sceneData["scene0"],"led")==0))throw new Exception("Hãy lưu Bình thường ở chế độ Tắt hoặc một màu trước.");
     FingerOp("light",D("id",choice,"scene",ledScene.SelectedIndex,"effect",ledFX.SelectedIndex,"endColor",ledEnd.SelectedIndex,"period",(int)ledPeriod.Value,"cycles",(int)ledCycles.Value));
   },true)));
   UpdateLights();
   var pc=Section("PIN AutoType","PIN 6 số riêng với PIN FIDO.");f.Controls.Add(pc);pinState.AutoSize=true;pinState.ForeColor=Ink;pc.Controls.Add(pinState);
   pc.Controls.Add(Row(Btn("Trạng thái PIN",()=>Work(async()=>{await RefreshPin();Report("Đã đọc trạng thái PIN.");})),Btn("Đặt PIN mới",()=>ChangePin()),Btn("Tắt PIN AutoType",()=>DisablePin())));
  }
  async Task RefreshPin(){Require();var r=await Call("/api/local-pin/status");pinState.Text=B(r,"storage_error")?"Lỗi lưu trữ PIN":B(r,"configured")?"PIN đã đặt • Còn "+S(r,"remaining")+" lượt thử":"Chưa đặt PIN";}
  void DisablePin(){
   Require();if(!Confirm("Chủ động tắt PIN AutoType? Kho không bị xóa nhưng AutoType cần thiết lập PIN mới. Không thay đổi PIN FIDO."))return;
   var a=Prompt("Tắt PIN AutoType",new[]{"Master hiện tại"},new[]{""},new[]{true});if(a==null)return;
   Work(async()=>{try{await Call("/api/local-pin/disable",D("master",a[0]));await RefreshPin();Report("Đã tắt PIN AutoType.");}finally{Array.Clear(a,0,a.Length);}});
  }
  void ChangePin(){
   Require();if(!Confirm("Chỉ đổi PIN AutoType nếu thực sự cần. PIN FIDO, dữ liệu kho và mẫu vân tay không được chủ động xóa. Tiếp tục?"))return;
   var a=Prompt("Đổi PIN AutoType",new[]{"Master hiện tại","PIN mới 6 số","Nhập lại PIN mới"},new[]{"","",""},new[]{true,true,true});if(a==null)return;
   if(!Regex.IsMatch(a[1],@"\A[0-9]{6}\z")||a[1]!=a[2])throw new Exception("PIN phải đủ 6 số và trùng nhau.");
   Work(async()=>{try{await Call("/api/local-pin/set",D("master",a[0],"pin",a[1],"confirm",a[2],"acceptRisk",true));await RefreshPin();Report("Đã đổi PIN AutoType.");}finally{Array.Clear(a,0,a.Length);}});
  }
  void FingerOp(string op,Dictionary<string,object> d){
   Require();bool naming=op=="add"||op=="rename";
   var a=Prompt(op=="light"?"Lưu đèn ZW111":"Xác thực vân tay – "+op,naming?new[]{"Tên vân tay","PIN AutoType hiện tại"}:new[]{"PIN AutoType hiện tại"},naming?new[]{d==null?"":S(d,"name"),""}:new[]{""},naming?new[]{false,true}:new[]{true});
   if(a==null)return;string p=a[a.Length-1],name=naming?a[0].Trim().Normalize():"";Array.Clear(a,0,a.Length);
   if(!Regex.IsMatch(p,@"\A[0-9]{6}\z")||(naming&&(name==""||Encoding.UTF8.GetByteCount(name)>32)))throw new Exception("PIN 6 số; tên tối đa 32 byte UTF-8.");
   if(!Confirm("Giữ OK trên TFT, quét vân tay chính hiện tại, sau đó làm theo TFT. UP để hủy khi quét."))return;
   Work(async()=>{try{var body=D("op",op,"id",d==null?-1:N(d,"id"),"name",name,"pin",p);
    if(op=="light")foreach(string field in new[]{"scene","effect","endColor","period","cycles"})body[field]=N(d,field);
    var r=await Call("/api/fingers",body);await RefreshFingers();Report(op=="light"?(B(r,"power_cycle")?"Đã lưu chế độ. Ngắt hẳn nguồn ZW111, cấp lại rồi mở chức năng vân tay.":"Đã lưu cấu hình đèn. Kiểm tra màu trên ZW111."):op=="test"?"Quét thành công, ID: "+S(r,"id"):"Đã lưu thay đổi vân tay.");}finally{p=null;}});
  }
  async Task RefreshKeys(){Require();if(!keyUnlocked)throw new Exception("Mở quản lý Passkey bằng PIN FIDO.");var r=await Call("/api/passkeys/list",D("page",page));keyRevision=N(r,"revision");RefreshList(keys,Items(r),"slot","rp","display");keyPage.Text="Trang "+(page+1)+"/16";}
  void MakePasskeys(){
   var f=Page("Passkey","Quản lý credential lưu trên thiết bị. Không phải tất cả credential FIDO đều có trong danh sách resident.");
   var card=Section("Kho Passkey","Credential resident");f.Controls.Add(card);
   ListStyle(keys,"Slot","Dịch vụ","Tên");card.Controls.Add(keys);keyPage.AutoSize=true;keyPage.ForeColor=Ink;card.Controls.Add(keyPage);
   card.Controls.Add(Row(Btn("Mở bằng PIN FIDO",()=>{Require();var a=Prompt("PIN Security Key",new[]{"PIN FIDO hiện tại"},new[]{""},new[]{true});if(a==null)return;Work(async()=>{try{keyUnlocked=false;keys.Items.Clear();await Call("/api/passkeys/unlock",D("pin",a[0]));keyUnlocked=true;page=0;await RefreshKeys();Report("Đã mở danh sách Passkey.");}finally{Array.Clear(a,0,a.Length);}});},true),Btn("Trang trước",()=>Work(async()=>{if(page>0)page--;await RefreshKeys();Report("Đã tải.");})),Btn("Trang sau",()=>Work(async()=>{if(page<15)page++;await RefreshKeys();Report("Đã tải.");})),Btn("Xóa",()=>{var d=Selected(keys);if(Confirm("Xóa Passkey "+S(d,"rp")+"? Hãy có phương thức đăng nhập dự phòng."))Work(async()=>{Require();await Call("/api/passkeys/delete",D("slot",N(d,"slot"),"revision",keyRevision,"confirm",true));await RefreshKeys();Report("Đã xóa Passkey.");});})));
   card.Controls.Add(Row(Btn("Windows Security Key",()=>Process.Start("ms-settings:signinoptions")),Btn("WebAuthn.io",()=>Process.Start("https://webauthn.io/"))));
  }
  static int RGB(Color c){return ((c.R>>3)<<11)|((c.G>>2)<<5)|(c.B>>3);}
  static Color FromRGB(int v){return Color.FromArgb(((v>>11)&31)*255/31,((v>>5)&63)*255/63,(v&31)*255/31);}
  readonly TextBox alias368=new TextBox{MaxLength=15};
  readonly NumericUpDown duration368=new NumericUpDown{Minimum=0,Maximum=15,Value=5,Width=64};
  readonly CheckBox test368=new CheckBox{Text="Thử 3 màu RGB",AutoSize=true,Checked=true};
  readonly CheckBox auto368=new CheckBox{Text="Tự phối màu đối lập",AutoSize=true,Checked=true};
  readonly Panel fill368=new Panel{Width=40,Height=29},track368=new Panel{Width=40,Height=29};
  static int Luma368(int n){Color c=FromRGB(n);return (299*c.R+587*c.G+114*c.B)/1000;}
  bool SyncBar(){
   int a=RGB(fill368.BackColor),b=RGB(track368.BackColor);
   if(auto368.Checked){
    b=65535^a;
    if(Math.Abs(Luma368(a)-Luma368(b))<80)b=Luma368(a)>=128?0:65535;
    track368.BackColor=FromRGB(b);
   }
   tftPreview.Invalidate();
   return Math.Abs(Luma368(a)-Luma368(b))>=80;
  }
  void ChooseBar(Panel panel){
   using(var dialog=new ColorDialog{Color=panel.BackColor,FullOpen=true}){
    if(dialog.ShowDialog()!=DialogResult.OK)return;
    if(panel==track368)auto368.Checked=false;
    panel.BackColor=FromRGB(RGB(dialog.Color));
    if(!SyncBar())Report("Hai màu thanh tiến trình quá gần nhau. Chọn lại hoặc bật tự phối.");
   }
  }
  void MakeBoot(){
   var f=Page("Khởi động TFT","Tùy chỉnh tiêu đề, màu sắc và logo. Chỉ ghi khi bấm Lưu.");
   var card=Section("Thiết lập màn hình","ST7735 · Logo và màu khởi động");
   Style(bootTitle,450);Style(bootSub,450);bootTitle.MaxLength=18;bootSub.MaxLength=20;
   theme.DropDownStyle=ComboBoxStyle.DropDownList;logo.DropDownStyle=ComboBoxStyle.DropDownList;theme.Width=190;logo.Width=190;ComboStyle(theme);ComboStyle(logo);theme.Items.AddRange(ThemeNames.Cast<object>().ToArray());logo.Items.AddRange(new object[]{"Khóa","Chìa khóa","Vân tay","Wi-Fi","Chủ sở hữu","Dấu xác nhận","Ảnh của tôi"});theme.SelectedIndex=0;logo.SelectedIndex=0;
   card.Controls.Add(Row(Btn("Tải cấu hình",()=>Work(async()=>{Require();SetBoot(await Call("/api/startup"));Report("Đã tải cấu hình TFT.");}),true)));
   Style(alias368,360);
   card.Controls.Add(LabelOf("Tên thiết bị · BLE, Wi-Fi, USB và TFT"));
   card.Controls.Add(alias368);
   card.Controls.Add(LabelOf("Tối đa 15 ký tự A-Z, a-z, 0-9, dấu cách, - và _. Để trống để về mặc định.",9));
   card.Controls.Add(Row(test368,LabelOf("Logo (0–15 giây)"),duration368));
   card.Controls.Add(auto368);
   card.Controls.Add(Row(Btn("Đã chạy",()=>ChooseBar(fill368)),fill368,Btn("Còn lại",()=>ChooseBar(track368)),track368));
   fill368.BackColor=FromRGB(0x3e7f);auto368.CheckedChanged+=(sender,e)=>SyncBar();SyncBar();
   card.Controls.Add(LabelOf("Tiêu đề (18 ký tự)"));card.Controls.Add(bootTitle);card.Controls.Add(LabelOf("Dòng phụ (20 ký tự)"));card.Controls.Add(bootSub);
   card.Controls.Add(Row(LabelOf("Phối màu"),theme,LabelOf("Logo"),logo));
   accentColor.Size=new Size(48,38);bgColor.Size=new Size(48,38);
   card.Controls.Add(Row(Btn("Màu nhấn",()=>PickColor(accentColor)),accentColor,Btn("Màu nền",()=>PickColor(bgColor)),bgColor,Btn("Chọn ảnh logo",()=>ChooseLogo())));
   var gallery=Section("Theme Gallery · 33 phối màu","Chọn một mẫu để áp dụng bảng màu cho giao diện TFT.");
   themeGallery.AutoSize=true;themeGallery.WrapContents=true;themeGallery.FlowDirection=FlowDirection.LeftToRight;themeGallery.Width=620;themeGallery.Margin=new Padding(0,5,0,5);themeGallery.Tag="stretch";
   for(int ti=0;ti<ThemeNames.Length;ti++){int index=ti;var tile=new Panel{Width=132,Height=48,BackColor=Design.Surface,BorderStyle=BorderStyle.FixedSingle,Margin=new Padding(3),Cursor=Cursors.Hand};var swatch=new Panel{Location=new Point(7,8),Size=new Size(26,26),BackColor=FromRGB(ThemeAccent[index])};var swatchBg=new Panel{Location=new Point(17,18),Size=new Size(16,16),BackColor=FromRGB(ThemeBackground[index]),BorderStyle=BorderStyle.FixedSingle};var name=new Label{Text=ThemeNames[index],Location=new Point(40,5),Size=new Size(87,36),TextAlign=ContentAlignment.MiddleLeft,Font=Design.FontAt(8.5f,true),ForeColor=Ink};tile.Controls.Add(swatch);tile.Controls.Add(swatchBg);tile.Controls.Add(name);tile.Click+=(sender,e)=>theme.SelectedIndex=index;foreach(Control child in tile.Controls)child.Click+=(sender,e)=>theme.SelectedIndex=index;themeGallery.Controls.Add(tile);}
   gallery.Controls.Add(themeGallery);card.Controls.Add(gallery);
   var preview=Section("Xem trước TFT","Mô phỏng 128×160; màn hình phụ là preview, không ghi layout riêng vào firmware.");
   previewScreen.DropDownStyle=ComboBoxStyle.DropDownList;previewScreen.Width=170;ComboStyle(previewScreen);previewScreen.Items.AddRange(new object[]{"Khởi động","Trang chủ","Xác thực vân tay","Nhập PIN","Passkey","Cài đặt"});previewScreen.SelectedIndex=0;preview.Controls.Add(Row(LabelOf("Màn hình"),previewScreen));
   tftPreview.Size=new Size(190,238);tftPreview.MinimumSize=new Size(190,238);tftPreview.Margin=new Padding(4,8,4,8);tftPreview.BackColor=Color.FromArgb(17,22,30);Design.Buffered(tftPreview);tftPreview.Paint+=(sender,e)=>PaintTft(e.Graphics);
   preview.Controls.Add(tftPreview);
   // Use an explicit two-column layout: FlowLayoutPanel Pair could collapse the
   // second card on some DPI/portable builds, leaving the preview area blank.
   var bootLayout=new TableLayoutPanel{ColumnCount=2,RowCount=1,AutoSize=false,Margin=new Padding(0,4,0,4),Padding=new Padding(0),BackColor=Bg,Width=900,Height=760};
   bootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,55F));
   bootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,45F));
   bootLayout.RowStyles.Add(new RowStyle(SizeType.Percent,100F));
   card.Dock=DockStyle.Fill;preview.Dock=DockStyle.Fill;
   preview.AutoSize=false;preview.Height=370;preview.MinimumSize=new Size(280,350);
   bootLayout.Controls.Add(card,0,0);bootLayout.Controls.Add(preview,1,0);
   f.Controls.Add(bootLayout);
   Action resizeBootLayout=()=>{int available=Math.Max(560,f.ClientSize.Width-f.Padding.Horizontal-24);bootLayout.Width=available;bootLayout.Height=Math.Max(520,card.PreferredSize.Height);};
   f.SizeChanged+=(sender,e)=>resizeBootLayout();
   f.VisibleChanged+=(sender,e)=>{if(f.Visible)resizeBootLayout();};
   resizeBootLayout();
   bootTitle.TextChanged+=(sender,e)=>tftPreview.Invalidate();bootSub.TextChanged+=(sender,e)=>tftPreview.Invalidate();
   previewScreen.SelectedIndexChanged+=(sender,e)=>tftPreview.Invalidate();UpdateThemeGallery();
   theme.SelectedIndexChanged+=(sender,e)=>{int index=theme.SelectedIndex;if(index>=0&&index<33&&index!=12){accentColor.BackColor=FromRGB(ThemeAccent[index]);bgColor.BackColor=FromRGB(ThemeBackground[index]);}UpdateThemeGallery();tftPreview.Invalidate();};
   logo.SelectedIndexChanged+=(sender,e)=>tftPreview.Invalidate();accentColor.BackColorChanged+=(sender,e)=>tftPreview.Invalidate();bgColor.BackColorChanged+=(sender,e)=>tftPreview.Invalidate();
   accentColor.BackColor=FromRGB(0x3e7f);bgColor.BackColor=FromRGB(0x0864);
   bootState.AutoSize=true;bootState.ForeColor=Muted;bootState.Tag="muted";bootState.Text="Chưa tải cấu hình";card.Controls.Add(bootState);
   card.Controls.Add(Row(Btn("Lưu cấu hình",()=>{Require();if(!bootLoaded)throw new Exception("Tải cấu hình hiện có trước khi lưu.");if(bootTitle.Text.Trim()==""||(logo.SelectedIndex==6&&logoImage==""))throw new Exception("Thiếu tiêu đề hoặc ảnh logo.");if(!Regex.IsMatch(alias368.Text.Trim(),@"^[A-Za-z0-9 _-]{0,15}$"))throw new Exception("Tên thiết bị chỉ dùng chữ không dấu, số, khoảng trắng, - hoặc _.");if(!SyncBar())throw new Exception("Hai màu quá gần nhau. Bật tự phối màu đối lập.");if(!Confirm("Lưu giao diện cho lần khởi động sau?"))return;var d=D("device",alias368.Text.Trim(),"rgb",test368.Checked?1:0,"seconds",(int)duration368.Value,"automatic",auto368.Checked?1:0,"fill",RGB(fill368.BackColor),"track",RGB(track368.BackColor),"title",bootTitle.Text.Normalize(),"subtitle",bootSub.Text.Normalize(),"theme",(int)theme.SelectedIndex,"logo",(int)logo.SelectedIndex,"accent",RGB(accentColor.BackColor),"bg",RGB(bgColor.BackColor),"image",logo.SelectedIndex==6?logoImage:"");Work(async()=>{SetBoot(await Call("/api/startup",d));Report("Đã lưu cấu hình TFT.");});},true),Btn("Xem Dashboard Wi-Fi",()=>Process.Start(Api.BaseUrl))));
  }
  void UpdateThemeGallery(){for(int i=0;i<themeGallery.Controls.Count;i++){var tile=themeGallery.Controls[i];tile.BackColor=i==theme.SelectedIndex?Design.Selected:Design.Surface;}}
  void PaintMiniText(Graphics g,string value,Rectangle r,Color color,float size=8,bool bold=false){using(var font=Design.FontAt(size,bold))TextRenderer.DrawText(g,value,font,r,color,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix);}
  void PaintTft(Graphics g){
   g.Clear(Card);g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;int w=tftPreview.Width,h=tftPreview.Height;
   using(var path=Design.Rounded(new Rectangle(1,1,w-3,h-3),12))using(var b=new SolidBrush(Color.FromArgb(17,22,30)))g.FillPath(b,path);
   var screen=new Rectangle(9,9,w-18,h-18);Color bg=bgColor.BackColor,ac=accentColor.BackColor,fg=bg.GetBrightness()>.55f?Color.Black:Color.White;using(var b=new SolidBrush(bg))g.FillRectangle(b,screen);
   int mode=Math.Max(0,previewScreen.SelectedIndex);
   if(mode==0){var icon=new Rectangle(w/2-25,28,50,50);if(logo.SelectedIndex==6&&logoImage!=""){try{byte[] bytes=Convert.FromBase64String(logoImage);if(bytes.Length==1152)using(var bmp=new Bitmap(24,24)){for(int y=0;y<24;y++)for(int x=0;x<24;x++){int off=(y*24+x)*2,v=bytes[off]*256+bytes[off+1];bmp.SetPixel(x,y,v==1?bg:FromRGB(v));}g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;g.DrawImage(bmp,icon);}}catch{}}else using(var pen=new Pen(ac,1.3f)){string[] glyphs={"vault","key","finger","connect","home","recovery"};int k=logo.SelectedIndex;NavButton.DrawGlyph(g,pen,icon,glyphs[k>=0&&k<glyphs.Length?k:0]);}PaintMiniText(g,bootTitle.Text,new Rectangle(10,85,w-20,38),fg,11,true);PaintMiniText(g,bootSub.Text,new Rectangle(10,128,w-20,30),fg,9);using(var pen=new Pen(ac))g.DrawRectangle(pen,20,h-37,w-40,8);using(var b=new SolidBrush(track368.BackColor))g.FillRectangle(b,22,h-35,w-44,5);using(var b=new SolidBrush(fill368.BackColor))g.FillRectangle(b,22,h-35,(int)((w-44)*.7),5);
   }else{PaintMiniText(g,alias368.Text.Trim()==""?"PRIVATEKEY S3":alias368.Text,new Rectangle(12,12,w-24,18),fg,8,true);using(var pen=new Pen(ac,1.4f))g.DrawLine(pen,14,34,w-14,34);
    if(mode==1){PaintMiniText(g,"Xin chào",new Rectangle(12,43,w-24,20),fg,10,true);PaintMiniText(g,"Thiết bị đã sẵn sàng",new Rectangle(12,67,w-24,18),fg);using(var b=new SolidBrush(Color.FromArgb(35,ac)))g.FillRectangle(b,new Rectangle(18,94,w-36,34));PaintMiniText(g,"Security Key",new Rectangle(20,99,w-40,23),ac,9,true);PaintMiniText(g,"USB  •  BLE",new Rectangle(12,137,w-24,15),fg,7);}
    else if(mode==2){using(var pen=new Pen(ac,2))g.DrawEllipse(pen,w/2-19,43,38,38);PaintMiniText(g,"Đặt ngón tay",new Rectangle(12,88,w-24,22),fg,10,true);PaintMiniText(g,"Đang chờ cảm biến",new Rectangle(12,113,w-24,18),fg);}
    else if(mode==3){PaintMiniText(g,"Nhập mã PIN",new Rectangle(12,43,w-24,20),fg,10,true);for(int k=0;k<6;k++)using(var pen=new Pen(ac,1.5f))g.DrawEllipse(pen,w/2-48+k*16,82,8,8);PaintMiniText(g,"OK  xác nhận",new Rectangle(12,112,w-24,20),fg);}
    else if(mode==4){PaintMiniText(g,"PASSKEY",new Rectangle(12,45,w-24,22),ac,12,true);PaintMiniText(g,"Xác thực WebAuthn",new Rectangle(12,76,w-24,20),fg);PaintMiniText(g,"Kết nối USB",new Rectangle(12,101,w-24,20),fg);}
    else{string[] rows={"Kết nối","Tài khoản","Vân tay & PIN","Passkey","Cài đặt"};for(int k=0;k<rows.Length;k++){using(var b=new SolidBrush(k==4?Color.FromArgb(40,ac):Color.FromArgb(18,fg)))g.FillRectangle(b,new Rectangle(15,43+k*20,w-30,17));PaintMiniText(g,rows[k],new Rectangle(18,43+k*20,w-36,17),k==4?ac:fg,7);}}
   }PaintMiniText(g,"© Nguyễn Duy Khánh",new Rectangle(10,h-25,w-20,16),fg,7);
  }
  readonly ComboBox[] qKeys=Enumerable.Range(0,13).Select(i=>new ComboBox()).ToArray();
  readonly ComboBox qFavorite=new ComboBox();
  readonly FlowLayoutPanel qRows=new FlowLayoutPanel{AutoSize=true,FlowDirection=FlowDirection.TopDown,WrapContents=false,Tag="section"};
  readonly Dictionary<int,ComboBox> qModeFields=new Dictionary<int,ComboBox>();
  readonly List<int> qIds=new List<int>();
  bool quickLoaded=false;int qRevision;
  static readonly string[] QAction={"Ở lại menu","Security Key","AutoType","Tài khoản yêu thích","Quản lý Wi-Fi","Quản lý USB/COM","Không dùng"};
  static readonly string[] QMode={"User → Enter → Pass","Chỉ username","Chỉ password","Enter + OK Pass","Auto Login (Enter cuối)","Chọn trên TFT"};
  void QuickCombo(ComboBox c,string[] values){ComboStyle(c);c.DropDownStyle=ComboBoxStyle.DropDownList;c.Width=280;c.Items.Clear();c.Items.AddRange(values);c.SelectedIndex=0;}
  async Task LoadQuick(){
   Require();quickLoaded=false;await RefreshAccounts();var d=await Call("/api/quick");
   qRevision=N(d,"revision");if(qRevision!=revision)throw new Exception("Danh sách đã đổi. Tải lại.");
   int[] ks=((IEnumerable)d["keys"]).Cast<object>().Select(x=>Convert.ToInt32(x)).ToArray(),ms=((IEnumerable)d["modes"]).Cast<object>().Select(x=>Convert.ToInt32(x)).ToArray();
   if(ks.Length!=13||ms.Length!=16)throw new Exception("Firmware chưa hỗ trợ 13 phím tắt. Hãy nạp bản 3.6.9 và kết nối lại; chưa ghi dữ liệu.");
   if(ks.Any(x=>x<0||x>=QAction.Length)||ms.Any(x=>x<0||x>=QMode.Length))throw new Exception("Giá trị cấu hình không hợp lệ");
   for(int i=0;i<13;i++)qKeys[i].SelectedIndex=ks[i];
   qIds.Clear();qIds.Add(16);qFavorite.Items.Clear();qFavorite.Items.Add("Chưa chọn (mở AutoType)");
   qRows.Controls.Clear();qModeFields.Clear();
   foreach(var a in accountData){int id=N(a,"id");if(id<0||id>=16)continue;string name=S(a,"name")+" · "+S(a,"site");qIds.Add(id);qFavorite.Items.Add(name);var c=new ComboBox();QuickCombo(c,QMode);c.SelectedIndex=ms[id];qModeFields[id]=c;qRows.Controls.Add(LabelOf(name));qRows.Controls.Add(c);}
   qFavorite.SelectedIndex=Math.Max(0,qIds.IndexOf(N(d,"favorite")));quickLoaded=true;
  }
  void MakeQuick(){
   var f=Page("Truy cập nhanh","UP/DOWN chọn, OK mở. Phím tắt chỉ tại menu chính • 13 thao tác.");
   var c=Section("Cấu hình phím tắt","Yêu cầu firmware 3.6.9. Nhấn 2–3 lần (280 ms mỗi khoảng), giữ 1,5 giây hoặc nhấn đồng thời 2–3 nút rồi nhả.");
   c.Controls.Add(Row(Btn("Tải cấu hình",()=>Work(async()=>{await LoadQuick();Report("Đã tải phím tắt.");}),true),Btn("Lưu phím tắt",()=>{Require();if(!quickLoaded||qFavorite.SelectedIndex<0)throw new Exception("Tải cấu hình trước.");if(!Confirm("Lưu phím tắt? Xác thực PIN và vân tay vẫn bắt buộc."))return;int[] modes=Enumerable.Repeat(5,16).ToArray();foreach(var a in qModeFields)modes[a.Key]=a.Value.SelectedIndex;var payload=D("revision",qRevision,"keys",qKeys.Select(k=>k.SelectedIndex).ToArray(),"startup",0,"favorite",qIds[qFavorite.SelectedIndex],"modes",modes);quickLoaded=false;Work(async()=>{await Call("/api/quick",payload);await LoadQuick();Report("Đã lưu phím tắt. Thoát chế độ quản trị để dùng.");});},true)));
   f.Controls.Add(c);
   var ble=Section("Bluetooth AutoType","TFT → Bluetooth → Thử bàn phím để gõ demo123. Chọn Nhập BLE để dùng tài khoản.");
   var peers=new ComboBox();ComboStyle(peers);peers.DropDownStyle=ComboBoxStyle.DropDownList;peers.Width=280;
   var bleState=LabelOf("Chưa tải danh sách Bluetooth.");
   Func<Task> loadBle=async()=>{Require();var d=await Call("/api/ble");peers.Items.Clear();foreach(var x in (IEnumerable)d["items"])peers.Items.Add(Convert.ToString(x));if(peers.Items.Count>0)peers.SelectedIndex=0;bleState.Text=peers.Items.Count+"/"+N(d,"capacity")+" thiết bị đã lưu";};
   ble.Controls.Add(Row(peers,Btn("Tải Bluetooth",()=>Work(async()=>{await loadBle();Report("Đã tải Bluetooth.");})),Btn("Quên thiết bị",()=>{Require();if(peers.SelectedItem==null)throw new Exception("Chọn thiết bị trước.");var addr=Convert.ToString(peers.SelectedItem);if(!Confirm("Quên "+addr+"? Giữ OK trên TFT rồi quét vân tay."))return;Work(async()=>{Report("Giữ OK và xác thực vân tay trên TFT.");await Call("/api/ble",D("address",addr));await loadBle();Report("Đã xóa ghép nối.");});})));
   ble.Controls.Add(bleState);f.Controls.Add(ble);
   string[] labels={"UP × 2","DOWN × 2","OK × 2","Giữ UP","Giữ DOWN","Giữ OK","UP + DOWN","UP + OK","DOWN + OK","UP × 3","DOWN × 3","OK × 3","UP + DOWN + OK"};
   string[] groups={"Nhấn đúp","Nhấn ba lần","Nhấn giữ","Tổ hợp nút"};
   int[][] indexes={new[]{0,1,2},new[]{9,10,11},new[]{3,4,5},new[]{6,7,8,12}};
   for(int g=0;g<groups.Length;g++){
    var group=Section(groups[g],"");
    foreach(int i in indexes[g]){QuickCombo(qKeys[i],QAction);qKeys[i].Width=260;var label=LabelOf(labels[i],10,true);label.AutoSize=false;label.Size=new Size(150,30);group.Controls.Add(Row(label,qKeys[i]));}
    f.Controls.Add(group);
   }
   var acc=Section("Tài khoản yêu thích","Sửa hoặc xóa tài khoản sẽ bỏ gán. Tải cấu hình trước khi lưu.");
   QuickCombo(qFavorite,new[]{"Chưa tải"});acc.Controls.Add(qFavorite);
   acc.Controls.Add(LabelOf("Chế độ nhập từng tài khoản"));acc.Controls.Add(qRows);f.Controls.Add(acc);
  }
  void SetBoot(Dictionary<string,object> d){
   bootLoaded=false;
   if(!d.ContainsKey("device"))throw new Exception("Cần firmware 3.6.9 để tùy chỉnh khởi động.");
   alias368.Text=S(d,"device");duration368.Value=N(d,"seconds");test368.Checked=N(d,"rgb")==1;
   fill368.BackColor=FromRGB(N(d,"fill"));track368.BackColor=FromRGB(N(d,"track"));auto368.Checked=N(d,"automatic")==1;SyncBar();
   bootLoaded=true;bootTitle.Text=S(d,"title");bootSub.Text=S(d,"subtitle");theme.SelectedIndex=N(d,"theme");logo.SelectedIndex=N(d,"logo");accentColor.BackColor=FromRGB(N(d,"accent"));bgColor.BackColor=FromRGB(N(d,"bg"));logoImage=S(d,"image");bootState.Text="Cấu hình hiện tại • Logo "+logo.SelectedIndex;}
  void PickColor(Panel p){using(var d=new ColorDialog{Color=p.BackColor,FullOpen=true})if(d.ShowDialog()==DialogResult.OK){p.BackColor=d.Color;theme.SelectedIndex=12;}}
  void ChooseLogo(){using(var d=new OpenFileDialog{Filter="Ảnh PNG/JPG|*.png;*.jpg;*.jpeg"})if(d.ShowDialog()==DialogResult.OK){if(new FileInfo(d.FileName).Length>5*1024*1024)throw new Exception("Ảnh tối đa 5 MB.");using(var src=Image.FromFile(d.FileName))using(var dst=new Bitmap(24,24)){using(var g=Graphics.FromImage(dst)){g.Clear(Color.Transparent);g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;float k=Math.Min(24f/src.Width,24f/src.Height);g.DrawImage(src,(24-src.Width*k)/2,(24-src.Height*k)/2,src.Width*k,src.Height*k);}var data=new byte[1152];for(int y=0;y<24;y++)for(int x=0;x<24;x++){var c=dst.GetPixel(x,y);int v=c.A<128?1:RGB(c);if(c.A>=128&&v==1)v=0;int i=(y*24+x)*2;data[i]=(byte)(v>>8);data[i+1]=(byte)v;}logoImage=Convert.ToBase64String(data);logo.SelectedIndex=6;bootState.Text="Ảnh đã chuyển RGB565 24×24; chưa lưu." ;}}}
  void MakeSerial(){
   var f=Page("USB / COM","Monitor UART 115200 chỉ đọc log. Không mở cùng lúc với USB quản trị.");
   var card=Section("UART Monitor","115200 baud · Chỉ đọc log");f.Controls.Add(card);
   ports.DropDownStyle=ComboBoxStyle.DropDownList;ports.Width=140;ComboStyle(ports);RefreshPorts();
   card.Controls.Add(Row(ports,Btn("Quét COM",RefreshPorts),Btn("Mở COM",OpenSerial,true),Btn("Đóng COM",CloseSerial),Btn("Device Manager",()=>Process.Start("devmgmt.msc"))));
   serialStatus.AutoSize=true;serialStatus.ForeColor=Muted;serialStatus.Tag="muted";serialStatus.Text="Chưa mở COM";card.Controls.Add(serialStatus);
   Style(log,820);log.Tag="stretch";log.Height=350;log.Multiline=true;log.ReadOnly=true;log.ScrollBars=ScrollBars.Both;log.WordWrap=false;log.Font=new Font("Consolas",10);log.MaxLength=160000;card.Controls.Add(log);
   card.Controls.Add(Row(Btn("Xóa log hiển thị",()=>log.Clear()),Btn("Sao lưu log",()=>{if(!Confirm("Log có thể chứa thông tin thiết bị. Lưu riêng tư?"))return;using(var d=new SaveFileDialog{Filter="Text|*.txt",FileName="PrivateKey_UART.log.txt"})if(d.ShowDialog()==DialogResult.OK)File.WriteAllText(d.FileName,log.Text,Encoding.UTF8);}),Btn("Sao chép log",()=>{if(log.TextLength>0)Clipboard.SetText(log.Text);})));
   card.Controls.Add(LabelOf("Đọc App version, CPU, ZW111, lỗi SPI. Nhấn RESET vật lý nếu muốn đọc log khởi động."));
  }
  string PreferredPort(){try{using(var q=new System.Management.ManagementObjectSearcher("SELECT Name FROM Win32_PnPEntity WHERE Name LIKE '%CH343%' OR Name LIKE '%CH910%'"))using(var results=q.Get()){foreach(System.Management.ManagementObject o in results){using(o){var m=Regex.Match(Convert.ToString(o["Name"]),@"\bCOM[0-9]+\b");if(m.Success)return m.Value;}}}}catch{}return "";}
  void RefreshManagePorts(){string old=managePorts.Text;managePorts.Items.Clear();managePorts.Items.AddRange(SerialPort.GetPortNames().OrderBy(x=>x).Cast<object>().ToArray());if(managePorts.Items.Contains(old))managePorts.SelectedItem=old;else if(managePorts.Items.Count>0){string preferred=PreferredPort();managePorts.SelectedIndex=managePorts.Items.Contains(preferred)?managePorts.Items.IndexOf(preferred):0;}}
  void RefreshPorts(){string old=ports.Text;ports.Items.Clear();ports.Items.AddRange(SerialPort.GetPortNames().OrderBy(x=>x).Cast<object>().ToArray());if(ports.Items.Contains(old))ports.SelectedItem=old;else if(ports.Items.Count>0){string preferred=PreferredPort();ports.SelectedIndex=ports.Items.Contains(preferred)?ports.Items.IndexOf(preferred):0;}}
  void OpenSerial(){if(api.Wire!=null)throw new Exception("Ngắt USB quản trị trước khi mở monitor.");if(serial!=null&&serial.IsOpen)return;if(ports.SelectedItem==null)throw new Exception("Chưa có cổng COM.");var s=new SerialPort(ports.Text,115200,Parity.None,8,StopBits.One){DtrEnable=false,RtsEnable=false,Handshake=Handshake.None,Encoding=Encoding.UTF8};try{s.Open();serial=s;serialStatus.Text="Đang đọc "+s.PortName+" • 115200";Report("Đã mở COM. Chờ log.");}catch{s.Dispose();throw;}}
  void CloseSerial(){if(serial!=null){try{serial.Close();}catch{}serial.Dispose();serial=null;}serialStatus.Text="COM đã đóng";}
  void Poll(){if(serial==null)return;try{string t=serial.ReadExisting();if(t.Length==0)return;if(log.TextLength+t.Length>145000)log.Text=log.Text.Substring(log.TextLength/2);log.AppendText(t);var ver=Regex.Matches(log.Text,@"App version:\s*([^\r\n]+)");if(ver.Count>0)serialStatus.Text=serial.PortName+" • Firmware "+ver[ver.Count-1].Groups[1].Value.Trim()+" • 115200";}catch{CloseSerial();Report("COM đã ngắt hoặc bị lỗi.",true);}}
  void MakeRecovery(){
   var f=Page("Khôi phục","Không có lệnh xóa flash, PIN hay mẫu vân tay tự động. Ưu tiên sao lưu, chỉ nạp gói firmware đúng bo.");
   var card=Section("Trung tâm khôi phục","Bảo toàn dữ liệu hiện tại");f.Controls.Add(card);
   card.Controls.Add(LabelOf("1. Mất kết nối",15,true));card.Controls.Add(LabelOf("Đóng COM → rút cáp → cắm cổng UART CH343 → quét COM. Kiểm tra log trước khi nạp."));
   card.Controls.Add(LabelOf("2. Sao lưu / nạp firmware",15,true));card.Controls.Add(LabelOf("Chọn FLASH_WINDOWS.bat trong gói firmware đã build, không phải gói Source. Công cụ cũ kiểm tra checksum và có chế độ backup."));
   card.Controls.Add(Row(Btn("Mở bộ nạp firmware",()=>{using(var d=new OpenFileDialog{Filter="Bộ nạp FLASH_WINDOWS.bat|FLASH_WINDOWS.bat",CheckFileExists=true})if(d.ShowDialog()==DialogResult.OK){if(!String.Equals(Path.GetFileName(d.FileName),"FLASH_WINDOWS.bat",StringComparison.OrdinalIgnoreCase)||!File.Exists(Path.Combine(Path.GetDirectoryName(d.FileName),"flash_windows.py")))throw new Exception("Chọn bộ nạp gốc trong gói firmware đã build.");if(!Confirm("Chỉ chạy gói firmware do bạn tin cậy. Chọn chế độ sao lưu hoặc nâng cấp bảo toàn dữ liệu trong công cụ. Studio sẽ đóng COM. Tiếp tục?"))return;if(api.Wire!=null)throw new Exception("Ngắt USB quản trị và thoát chế độ USB trên TFT trước khi nạp.");CloseSerial();Process.Start(new ProcessStartInfo(d.FileName){WorkingDirectory=Path.GetDirectoryName(d.FileName),UseShellExecute=true});}},true)));
   card.Controls.Add(LabelOf("3. PIN bị khóa",15,true));card.Controls.Add(LabelOf("AutoType: dùng Master hiện tại và chức năng Đặt PIN mới ở mục Vân tay & PIN. FIDO PIN: không reset tự động; dùng phương thức đăng nhập dự phòng trước."));
   card.Controls.Add(LabelOf("Không khôi phục được Master đã quên bằng ứng dụng. Quản trị UART cần firmware 3.6.9. Nếu cổng bị khóa, thoát Quản lý USB trên TFT trước khi nạp."));
  }
 }
}
