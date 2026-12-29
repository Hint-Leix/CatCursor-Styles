using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Diagnostics;
class MidnightDemo {
 const int W=1280,H=720,Fps=60,N=1032;
 const float Z=2.72f;
 static Assembly a;
 static Type T(string n){return a.GetType(n,true);}
 static object Read(object o,string n){return o.GetType().GetField(n).GetValue(o);}
 static void Put(object o,string n,object v){o.GetType().GetField(n).SetValue(o,v);}
 static object Make(string t,params object[] b){return Activator.CreateInstance(T(t),b);}
 static Color C(string hex){return ColorTranslator.FromHtml("#"+hex);}
 static void Words(Graphics g,string s,float x,float y,int size,bool bold,Color color,bool right=false,string font="Microsoft YaHei UI"){
  using(var f=new Font(font,size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
  using(var b=new SolidBrush(color))
  using(var sf=new StringFormat()){
   sf.Alignment=right?StringAlignment.Far:StringAlignment.Near;sf.LineAlignment=StringAlignment.Center;
   g.DrawString(s,f,b,new PointF(x,y),sf);
  }
 }
 static void Dot(Graphics g,Color c,float x,float y,float rad){
  using(var b=new SolidBrush(c))g.FillEllipse(b,x-rad,y-rad,2*rad,2*rad);
 }
 static void Paw(Graphics g,int i,Color color) {
  using(var b=new SolidBrush(color)){
   var save=g.Save();g.TranslateTransform(58,662);g.RotateTransform(-16);
   g.FillEllipse(b,-14,-4,28,20);g.FillEllipse(b,-18,-13,8,11);g.FillEllipse(b,-9,-21,9,13);g.FillEllipse(b,2,-21,9,13);g.FillEllipse(b,12,-13,8,11);g.Restore(save);
  }
 }
 static void Setup(Graphics g){g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;g.PixelOffsetMode=PixelOffsetMode.HighQuality;}
 static double Ease(int n,int s,int e){
  var u=Math.Min(1,Math.Max(0,(n-s)/(double)(e-s)));return .5-.5*Math.Cos(Math.PI*u);
 }
 static object Input(int n,out double x,out double y){
  var m=Make("MouseSample");
  double a=Ease(n,32,99), b=Ease(n,103,158), c=Ease(n,258,378), d=Ease(n,383,418), e=Ease(n,910,935),f=Ease(n,980,1021);
  x=460+525*a-658*b+650*c-391*d-44*e+280*f;
  y=466-61*Math.Sin(Math.PI*a)-69*b-435*b*(1-b)+133*Math.Sin(Math.PI*c*.67)-43*d-290*d*(1-d)+28*e-37*f;
  if(n==166||n==246)Put(m,"leftClicks",1);
  if((n>=166&&n<174)||(n>=246&&n<382)) Put(m,"left",true);
  if(n==206) Put(m,"rightClicks",1);
  if(n>=206&&n<214) Put(m,"right",true);
  if(n>=433&&n<524)Put(m,"scroll",3.4);
  Put(m,"p",Make("P2",x/Z,-y/Z));return m;
 }
 static string Caption(int n){
  if(n<103) return "移动鼠标，黑猫追上来";
  if(n<166) return "反向移动，转身追赶";
  if(n<206) return "左键拍爪";
  if(n<246) return "右键换爪";
  if(n<382) return "按住左键拖选，前爪贴着圆点";
  if(n<433) return "松开鼠标，重新站起";
  if(n<550) return "滚动滚轮，蜷成一团打滚";
  if(n<682) return "静置约 6 秒，坐下等你";
  if(n<910) return "静置约 40 秒，趴下打盹";
  if(n<980) return "轻轻一动，醒来伸个懒腰";
  return "继续追赶";
 }
 static Bitmap Board(){
  var b=new Bitmap(W,H,PixelFormat.Format32bppRgb);
  using(var g=Graphics.FromImage(b)){
   Setup(g);g.Clear(C("FEFEFD"));
   using(var pen=new Pen(C("DFE3E9"),2)){
    for(int x=64;x<W;x+=288)g.DrawLine(pen,x,0,x,606);
    for(int y=30;y<606;y+=72)g.DrawLine(pen,0,y,1280,y);
   }
   using(var bg=new SolidBrush(C("161B26")))g.FillRectangle(bg,0,606,W,H-606);
   Paw(g,0,C("F5C457"));Words(g,"午夜",92,659,34,true,Color.White);
   using(var pen=new Pen(C("4B5364"),2)){g.DrawLine(pen,197,646,197,677);}
   Words(g,"CAT CURSOR    /    WINDOWS  1.4",1233,643,19,true,C("D1D8E6"),true,"Segoe UI");
   Words(g,"模拟输入   ·   已缩短静置等待",1233,677,19,false,C("ADB6C8"),true);
  }return b;
 }
 static void Cells(Graphics g,int n,double x,double y){
  if(n<166||n>=433)return;
  int x1=64,y1=390,x2=352,y2=462;
  if(n>=246){
   x2=Math.Max(352,64+288*((int)((x-64)/288)+1));y2=Math.Max(462,30+72*((int)((y-30)/72)+1));
   if(n>=382){x2=1216;y2=534;}
   using(var b=new SolidBrush(Color.FromArgb(21,43,97,220)))g.FillRectangle(b,x1,y1,x2-x1,y2-y1);
  }
  using(var p=new Pen(C("2561EA"),4))g.DrawRectangle(p,x1,y1,x2-x1,y2-y1);
  g.FillRectangle(Brushes.White,x2-8,y2-8,16,16);
  using(var fill=new SolidBrush(C("2561EA")))g.FillRectangle(fill,x2-6,y2-6,12,12);
 }
 static void Main(string[] args) {
  Environment.SetEnvironmentVariable("CATCURSOR_DIR",Path.GetFullPath("Midnight"));
  a=Assembly.LoadFrom(Path.GetFullPath("App/Cat Cursor.exe"));
  var model=Make("Model");var settings=Read(model,"set");
  var pet=T("Model").GetProperty("Current").GetValue(model,null);
  if((string)Read(pet,"id")!="midnight" || !(bool)Read(settings,"hidePointer") || !(bool)Read(settings,"showDot") || !(bool)Read(settings,"naps") || (string)Read(settings,"toy")!="none" || (double)Read(settings,"size")!=100 || (bool)Read(settings,"sounds"))throw new Exception("Check initial Midnight profile");
  Console.WriteLine("Midnight / dot / 100 / sleep / no toys / muted. Custom: "+((IList)Read(model,"custom")).Count);
  var live=T("Still").GetMethod("Live");
  var step=T("Follower").GetMethod("step");
  var pix=new byte[W*H*4]; var states=new HashSet<string>();
  var ff=new ProcessStartInfo("ffmpeg.exe","-loglevel error -n -f rawvideo -pix_fmt bgra -s 1280x720 -r 60 -i pipe:0 -an -c:v libx264 -preset veryfast -threads 4 -crf 16 -movflags +faststart -pix_fmt yuv420p midnight.mp4");
  ff.UseShellExecute=false;ff.CreateNoWindow=true;ff.RedirectStandardInput=true;
  using(var enc=Process.Start(ff))
  using(var frame=new Bitmap(W,H,PixelFormat.Format32bppRgb))
  using(var surface=(IDisposable)Make("Surface",(int)(240*Z)+1,(int)(220*Z)+1)) {
   var cat=(Bitmap)Read(surface,"bmp");
   {
    var follow=Make("Follower");Put(follow,"size",1.0);
    var anim=Read(follow,"anim");
    Put(follow,"toy",T("Toys").GetMethod("Read").Invoke(null,new object[]{Read(settings,"toy")}));
    Put(follow,"allowSleep",Read(settings,"naps"));
    const int start=-488;
    using(var background=Board()){
     string prev="";
     for(int n=start;n<N;n++){
      double x,y;
      object input=Input(n,out x,out y);
      if(n==start)T("Follower").GetMethod("jump").Invoke(follow,new object[]{Read(input,"p")});
      // Simulate idle frames between cuts using the app's own idle clock.
      double target=n==575?5.88:n==682?39.79:-1;
      while((double)Read(follow,"idle")<target)step.Invoke(follow,new object[]{1.0/60,input});
      step.Invoke(follow,new object[]{1.0/60,input});
      if(n<0)continue;
      string action=Read(anim,"act").ToString();states.Add(action);
      if(prev!=action){Console.WriteLine("frame={0}   idle={1:F2}    {2}",n,Read(follow,"idle"),action);prev=action;}
      object pos=Read(follow,"pos");
      double left=((double)Read(pos,"x")-120)*Z, bottom=(-(double)Read(pos,"y")+58)*Z;
      int lx=(int)Math.Floor(left),by=(int)Math.Ceiling(bottom);
      live.Invoke(null,new object[]{surface,anim,pet,Z,(float)((lx-left)/Z),(float)((bottom-by)/Z),false});
      using(var g=Graphics.FromImage(frame)){
       Setup(g);g.DrawImageUnscaled(background,0,0);
       Cells(g,n,x,y);
       g.DrawImageUnscaled(cat,lx,by-cat.Height);
       Dot(g,Color.White,(float)x,(float)y,4.5f*Z);
       Dot(g,Color.FromArgb(64,64,64),(float)x,(float)y,3*Z);
       Words(g,Caption(n),227,659,29,true,C("F1F5FA"));
       using(var line=new Pen(C("F5C457"),5)){g.DrawLine(line,0,606,W*(n+1)/N,606);}
      }
      var data=frame.LockBits(new Rectangle(0,0,W,H),ImageLockMode.ReadOnly,PixelFormat.Format32bppRgb);
      Marshal.Copy(data.Scan0,pix,0,pix.Length);frame.UnlockBits(data);enc.StandardInput.BaseStream.Write(pix,0,pix.Length);
     }
    }
   }
   enc.StandardInput.BaseStream.Close();enc.WaitForExit();Console.WriteLine("Encoder "+enc.ExitCode);
   if(enc.ExitCode!=0)Environment.ExitCode=2;
  }
  foreach(string key in new[]{"sit","walk","run","leftPaw","rightPaw","drag","roll","sleep","wake"})
    if(!states.Contains(key)){Console.WriteLine("Missing "+key);Environment.ExitCode=3;}
 }
}
