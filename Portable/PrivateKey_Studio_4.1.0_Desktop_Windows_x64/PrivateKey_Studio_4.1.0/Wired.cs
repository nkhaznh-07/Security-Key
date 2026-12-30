// PrivateKey S3 integrations and customizations © 2026 Nguyễn Duy Khánh. Original licenses retained.
using System;
using System.IO;
using System.IO.Ports;
using System.Net.Security;
using System.Security.Authentication;
using System.Text;
using System.Diagnostics;
using System.Collections.Generic;

namespace PrivateKeyStudio {
 // Framed UART carries TLS records only; no plaintext command interpreter.
 sealed class Wired : IDisposable {
  readonly SerialPort serial;
  const byte OPEN=1,ACK=2,DATA=3,CLOSE=4,ERROR=5;
  const int MAX=1024;
  public Wired(string port){
   serial=new SerialPort(port,115200,Parity.None,8,StopBits.One){DtrEnable=false,RtsEnable=false,Handshake=Handshake.None,ReadTimeout=1000,WriteTimeout=10000,ReadBufferSize=32768};
   try{serial.Open();serial.DiscardInBuffer();}catch{serial.Dispose();throw;}
  }
  static uint CRC(byte[] p,int off,int n){uint c=0xffffffff;for(int i=0;i<n;i++){c^=p[off+i];for(int b=0;b<8;b++)c=(c>>1)^((c&1)!=0?0xedb88320u:0u);}return ~c;}
  void Send(byte kind,byte[] p,int offset,int n){
   if(n<0||n>MAX)throw new IOException("Frame length");
   byte[] b=new byte[n+11];b[0]=80;b[1]=75;b[2]=51;b[3]=51;b[4]=kind;b[5]=(byte)(n>>8);b[6]=(byte)n;
   if(n>0)Buffer.BlockCopy(p,offset,b,7,n);
   uint c=CRC(b,4,n+3);for(int i=0;i<4;i++)b[7+n+i]=(byte)(c>>(24-8*i));serial.Write(b,0,b.Length);
  }
  byte ReadByte(Stopwatch watch,int limit){
   while(watch.ElapsedMilliseconds<limit){try{return (byte)serial.ReadByte();}catch(TimeoutException){}}
   throw new TimeoutException("COM không phản hồi. Kiểm tra chế độ Quản lý USB trên TFT.");
  }
  byte[] Receive(out byte kind,int wait){
   var watch=Stopwatch.StartNew();byte[] magic={80,75,51,51};int q=0;
   while(q<4){byte b=ReadByte(watch,wait);q=b==magic[q]?q+1:b==80?1:0;}
   byte[] h=new byte[3];for(int i=0;i<3;i++)h[i]=ReadByte(watch,wait);
   int n=(h[1]<<8)|h[2];if(n>MAX)throw new IOException("Frame quá dài");
   byte[] bdy=new byte[n+3];Buffer.BlockCopy(h,0,bdy,0,3);for(int i=0;i<n;i++)bdy[3+i]=ReadByte(watch,wait);
   uint crc=0;for(int i=0;i<4;i++)crc=(crc<<8)|ReadByte(watch,wait);
   if(crc!=CRC(bdy,0,bdy.Length))throw new IOException("Lỗi CRC trên COM.");
   kind=h[0];byte[] data=new byte[n];Buffer.BlockCopy(bdy,3,data,0,n);return data;
  }
  public string Request(string endpoint,byte[] body,string token,RemoteCertificateValidationCallback validate){
   // One fresh TLS session per HTTP request, preserving the existing RAM token.
   Send(CLOSE,null,0,0);serial.DiscardInBuffer();Send(OPEN,null,0,0);
   try{
    byte kind;byte[] p=Receive(out kind,5000);
    // Stale EOF from previous connection is harmless; no request is retried.
    if(kind==CLOSE)p=Receive(out kind,5000);
    if(kind!=ACK||p.Length!=0)throw new IOException("Không mở được đường TLS qua COM.");
    using(var tunnel=new Tunnel(this))
    using(var ssl=new SslStream(tunnel,false,validate)){
     ssl.AuthenticateAsClient("192.168.4.1",null,SslProtocols.Tls12,false);
     string h=(body==null?"GET ":"POST ")+endpoint+" HTTP/1.1\r\nHost: 192.168.4.1\r\nX-PK-Client: 1\r\nConnection: close\r\n";
     if(token!="")h+="X-PK-Token: "+token+"\r\n";
     if(body!=null)h+="Origin: https://192.168.4.1\r\nContent-Type: application/json\r\nContent-Length: "+body.Length+"\r\n";
     byte[] hdr=Encoding.ASCII.GetBytes(h+"\r\n");ssl.Write(hdr,0,hdr.Length);if(body!=null)ssl.Write(body,0,body.Length);ssl.Flush();
     return ReadHttp(ssl);
    }
   }finally{try{Send(CLOSE,null,0,0);}catch{}}
  }
  static string ReadHttp(Stream s){
   var header=new MemoryStream();int b;uint end=0;
   while(header.Length<8192&&(b=s.ReadByte())>=0){header.WriteByte((byte)b);end=(end<<8)|(byte)b;if(end==0x0d0a0d0a)break;}
   if(end!=0x0d0a0d0a)throw new IOException("HTTP header không hợp lệ.");
   string[] lines=Encoding.ASCII.GetString(header.ToArray()).Split(new[]{"\r\n"},StringSplitOptions.None);
   if(!lines[0].StartsWith("HTTP/1."))throw new IOException("HTTP status không hợp lệ.");
   int len=-1;bool chunked=false;
   foreach(string line in lines){if(line.StartsWith("Content-Length:",StringComparison.OrdinalIgnoreCase)){if(!int.TryParse(line.Substring(15).Trim(),out len))throw new IOException("Content-Length sai.");}if(line.StartsWith("Transfer-Encoding:",StringComparison.OrdinalIgnoreCase))chunked=true;}
   if(chunked||len<0||len>131072)throw new IOException("HTTP body ngoài giới hạn.");
   byte[] result=new byte[len];int pos=0;while(pos<len){int got=s.Read(result,pos,len-pos);if(got==0)throw new IOException("HTTP response thiếu.");pos+=got;}return Encoding.UTF8.GetString(result);
  }
  public void Dispose(){try{Send(CLOSE,null,0,0);}catch{}serial.Dispose();}
  sealed class Tunnel:Stream{
   readonly Wired w;byte[] pending=new byte[0];int pos;bool eof;
   public Tunnel(Wired owner){w=owner;}
   public override bool CanRead{get{return true;}}public override bool CanWrite{get{return true;}}public override bool CanSeek{get{return false;}}
   public override long Length{get{throw new NotSupportedException();}}public override long Position{get{throw new NotSupportedException();}set{throw new NotSupportedException();}}
   public override int Read(byte[] b,int off,int count){
    if(count==0)return 0;if(eof)return 0;
    if(pos==pending.Length){byte kind;pending=w.Receive(out kind,180000);pos=0;if(kind==CLOSE){eof=true;return 0;}if(kind!=DATA||pending.Length==0)throw new IOException("Đường COM bị ngắt.");}
    int n=Math.Min(count,pending.Length-pos);Buffer.BlockCopy(pending,pos,b,off,n);pos+=n;return n;
   }
   public override void Write(byte[] b,int off,int count){while(count>0){int n=Math.Min(count,MAX);w.Send(DATA,b,off,n);off+=n;count-=n;}}
   public override void Flush(){}public override long Seek(long o,SeekOrigin so){throw new NotSupportedException();}public override void SetLength(long n){throw new NotSupportedException();}
  }
 }
}
