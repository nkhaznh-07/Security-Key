// PrivateKey S3 integrations and customizations © 2026 Nguyễn Duy Khánh. Original licenses retained.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PrivateKeyStudio {
 // Native controls; no browser, network assets, or additional runtime.
 static class Design {
  public static bool Dark=false;
  public static Color Bg {get{return Dark?Color.FromArgb(24,26,31):Color.FromArgb(243,246,250);}}
  public static Color Surface {get{return Dark?Color.FromArgb(33,36,43):Color.White;}}
  public static Color Sidebar {get{return Dark?Color.FromArgb(28,30,36):Color.FromArgb(234,239,247);}}
  public static Color Elevated {get{return Dark?Color.FromArgb(45,49,58):Color.FromArgb(247,249,252);}}
  public static Color Ink {get{return Dark?Color.FromArgb(241,244,249):Color.FromArgb(25,37,55);}}
  public static Color Muted {get{return Dark?Color.FromArgb(170,183,201):Color.FromArgb(83,101,125);}}
  public static Color Accent {get{return Dark?Color.FromArgb(137,185,255):Color.FromArgb(0,90,190);}}
  public static Color Border {get{return Dark?Color.FromArgb(65,72,86):Color.FromArgb(216,225,237);}}
  public static Color DarkInk {get{return Dark?Color.FromArgb(12,28,51):Color.White;}}
  public static Color Selected {get{return Dark?Color.FromArgb(44,64,95):Color.FromArgb(219,234,255);}}
  public static Color Success {get{return Dark?Color.FromArgb(112,224,168):Color.FromArgb(16,111,68);}}
  public static Color Error {get{return Dark?Color.FromArgb(255,165,173):Color.FromArgb(173,35,45);}}
  public static Color DangerBg {get{return Dark?Color.FromArgb(66,38,45):Color.FromArgb(255,239,239);}}
  public static Font FontAt(float size,bool bold=false){return new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Point);}
  public static void Buffered(Control c){try{typeof(Control).GetProperty("DoubleBuffered",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(c,true,null);}catch{}}
  public static GraphicsPath Rounded(Rectangle r,int radius){var p=new GraphicsPath();int d=Math.Max(2,Math.Min(radius*2,Math.Min(r.Width,r.Height)));p.AddArc(r.X,r.Y,d,d,180,90);p.AddArc(r.Right-d,r.Y,d,d,270,90);p.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);p.AddArc(r.X,r.Bottom-d,d,d,90,90);p.CloseFigure();return p;}
 }
 sealed class NavButton:Button {
  public bool Active;
  public string Glyph;
  public NavButton(string text,string glyph){Text=text;Glyph=glyph;FlatStyle=FlatStyle.Flat;FlatAppearance.BorderSize=0;BackColor=Design.Surface;ForeColor=Design.Ink;Font=Design.FontAt(10.5f);Height=48;Dock=DockStyle.Top;Cursor=Cursors.Hand;TextAlign=ContentAlignment.MiddleLeft;TabStop=true;SetStyle(ControlStyles.UserPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.AllPaintingInWmPaint,true);}
  protected override void OnPaint(PaintEventArgs e){
   var g=e.Graphics;g.Clear(Design.Sidebar);g.SmoothingMode=SmoothingMode.AntiAlias;
   float scale=Height/48f;int pad=(int)(9*scale),top=(int)(4*scale);var r=new Rectangle(pad,top,Math.Max(1,Width-2*pad),Math.Max(1,Height-2*top));
   bool hover=ClientRectangle.Contains(PointToClient(System.Windows.Forms.Cursor.Position));
   using(var path=Design.Rounded(r,8))using(var brush=new SolidBrush(Active?Design.Selected:hover?Design.Elevated:Design.Sidebar))g.FillPath(brush,path);
   if(Active)using(var brush=new SolidBrush(Design.Accent))g.FillRectangle(brush,pad,(int)(12*scale),Math.Max(2,(int)(3*scale)),Math.Max(2,Height-(int)(24*scale)));
   Color fg=Enabled?(Active?Design.Accent:Design.Ink):Design.Muted;
   using(var pen=new Pen(fg,1.7f)){pen.StartCap=LineCap.Round;pen.EndCap=LineCap.Round;DrawGlyph(g,pen,new Rectangle((int)(21*scale),(Height-(int)(18*scale))/2,(int)(18*scale),(int)(18*scale)),Glyph);}
   TextRenderer.DrawText(g,Text,Font,new Rectangle((int)(52*scale),0,Math.Max(1,Width-(int)(63*scale)),Height),fg,TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix);
   if(Focused&&ShowFocusCues)ControlPaint.DrawFocusRectangle(g,new Rectangle(13,7,Width-26,Height-14));
  }
  protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);Invalidate();}
  protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);Invalidate();}
  internal static void DrawGlyph(Graphics g,Pen p,Rectangle r,string key){
   var state=g.Save();g.TranslateTransform(r.X,r.Y);g.ScaleTransform(r.Width/18f,r.Height/18f);
   switch(key){
    case "home":g.DrawLines(p,new[]{new Point(1,8),new Point(9,1),new Point(17,8)});g.DrawRectangle(p,4,8,10,9);g.DrawRectangle(p,8,12,3,5);break;
    case "connect":g.DrawArc(p,1,2,16,13,210,120);g.DrawArc(p,4,6,10,9,210,120);g.DrawArc(p,7,10,4,4,210,120);g.DrawEllipse(p,8,15,2,2);break;
    case "vault":g.DrawRectangle(p,2,5,14,11);g.DrawArc(p,5,0,8,10,180,180);g.DrawLine(p,9,10,9,13);break;
    case "finger":g.DrawArc(p,2,1,14,15,180,195);g.DrawArc(p,5,4,8,12,180,190);g.DrawArc(p,7,7,4,9,180,180);g.DrawLine(p,4,11,3,16);break;
    case "key":g.DrawEllipse(p,1,1,9,9);g.DrawLine(p,8,8,17,17);g.DrawLine(p,12,12,15,9);g.DrawLine(p,15,15,17,13);break;
    case "screen":g.DrawRectangle(p,1,2,16,11);g.DrawLine(p,9,13,9,16);g.DrawLine(p,5,16,13,16);break;
    case "usb":g.DrawLine(p,9,16,9,2);g.DrawLines(p,new[]{new Point(6,5),new Point(9,2),new Point(12,5)});g.DrawLines(p,new[]{new Point(9,11),new Point(4,8),new Point(4,5)});g.DrawLines(p,new[]{new Point(9,13),new Point(14,10),new Point(14,7)});g.DrawEllipse(p,2,2,4,4);g.DrawRectangle(p,12,4,4,3);break;
    default:g.DrawArc(p,2,2,14,14,-55,300);g.DrawLines(p,new[]{new Point(11,1),new Point(16,2),new Point(16,7)});break;
   }g.Restore(state);
  }
 }
 sealed class FluentButton:Button {
  public bool Primary, Danger;
  bool hover, down;
  public FluentButton(){SetStyle(ControlStyles.UserPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.AllPaintingInWmPaint,true);}
  protected override void OnPaint(PaintEventArgs e){
   var g=e.Graphics;g.Clear(Parent==null?Design.Surface:Parent.BackColor);g.SmoothingMode=SmoothingMode.AntiAlias;
   var r=new Rectangle(0,0,Math.Max(2,Width-1),Math.Max(2,Height-1));
   Color fill=Primary?Design.Accent:Danger?Design.DangerBg:Design.Surface;
   if(!Enabled)fill=Design.Elevated;else if(hover||down)fill=Primary?ControlPaint.Dark(Design.Accent,down ? 0.18f : 0.07f):Design.Selected;
   using(var path=Design.Rounded(r,7))using(var b=new SolidBrush(fill))using(var p=new Pen(Primary&&Enabled?fill:Design.Border)){g.FillPath(b,path);g.DrawPath(p,path);}
   TextRenderer.DrawText(g,Text,Font,r,!Enabled?Design.Muted:Primary?Design.DarkInk:Danger?Design.Error:Design.Ink,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix);
   if(Focused&&ShowFocusCues)ControlPaint.DrawFocusRectangle(g,Rectangle.Inflate(r,-3,-3));
  }
  protected override void OnMouseEnter(EventArgs e){hover=true;Invalidate();base.OnMouseEnter(e);}
  protected override void OnMouseLeave(EventArgs e){hover=false;down=false;Invalidate();base.OnMouseLeave(e);}
  protected override void OnMouseDown(MouseEventArgs e){down=true;Invalidate();base.OnMouseDown(e);}
  protected override void OnMouseUp(MouseEventArgs e){down=false;Invalidate();base.OnMouseUp(e);}
  protected override void OnEnabledChanged(EventArgs e){base.OnEnabledChanged(e);Invalidate();}
 }
 sealed class FluentCard:FlowLayoutPanel {
  public FluentCard(){Design.Buffered(this);SetStyle(ControlStyles.ResizeRedraw,true);}
  protected override void OnPaintBackground(PaintEventArgs e){
   var g=e.Graphics;g.Clear(Parent==null?Design.Bg:Parent.BackColor);g.SmoothingMode=SmoothingMode.AntiAlias;
   if(Width<3||Height<3)return;
   using(var path=Design.Rounded(new Rectangle(0,0,Width-1,Height-1),10))using(var b=new SolidBrush(Design.Surface))using(var p=new Pen(Design.Border)){g.FillPath(b,path);g.DrawPath(p,path);}
  }
 }
 sealed class BrandMark:Control {
  protected override void OnPaint(PaintEventArgs e){var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;g.Clear(Parent==null?Design.Sidebar:Parent.BackColor);using(var path=Design.Rounded(new Rectangle(0,0,Width-1,Height-1),9))using(var b=new SolidBrush(Design.Accent)){g.FillPath(b,path);}using(var pen=new Pen(Design.DarkInk,1.8f)){NavButton.DrawGlyph(g,pen,new Rectangle(Width/4,Height/4,Width/2,Height/2),"vault");}}
 }
 sealed class PageDeck:Panel {
  readonly List<Panel> pages=new List<Panel>();int selected=-1;
  public event EventHandler Changed;
  public int SelectedIndex {get{return selected;}set{if(value<0||value>=pages.Count||value==selected)return;SuspendLayout();if(selected>=0)pages[selected].Hide();selected=value;pages[value].Show();pages[value].BringToFront();ResumeLayout();if(Changed!=null)Changed(this,EventArgs.Empty);}}
  public void AddPage(Panel p){p.Dock=DockStyle.Fill;p.Visible=false;pages.Add(p);Controls.Add(p);if(selected<0)SelectedIndex=0;}
 }
}
