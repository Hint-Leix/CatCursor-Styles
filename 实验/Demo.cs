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
class Demo {
 const int W=1280,H=720,Fps=60,N=348;
 const float Z=2.7f;
 static Assembly a;
 static Type T(string n){return a.GetType(n,true);}
 static object Read(object o,string n){return o.GetType().GetField(n).GetValue(o);}
 static void Put(object o,string n,object v){o.GetType().GetField(n).SetValue(o,v);}
 static object Make(string t,params object[] b){return Activator.CreateInstance(T(t),b);}
 static Color C(string hex){return ColorTranslator.FromHtml("#"+hex);}
 static string[] ink={"292838","F7EAD9","293653"},pap={"F2E9DE","282737","E3EFF5"},accent={"CA3A52","FAB56E","4662A2"};
 static string[] sub={"金瞳  /  红领结","白手套  /  绿项圈","蓝眼睛  /  蓬松尾巴"};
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
   var save=g.Save();g.TranslateTransform(77+i*1,79);g.RotateTransform(-16);
   g.FillEllipse(b,-14,-4,28,20);g.FillEllipse(b,-18,-13,8,11);g.FillEllipse(b,-9,-21,9,13);g.FillEllipse(b,2,-21,9,13);g.FillEllipse(b,12,-13,8,11);g.Restore(save);
  }
 }
 static void Setup(Graphics g){g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;g.PixelOffsetMode=PixelOffsetMode.HighQuality;}
 static Bitmap Board(int id,string name){
  var b=new Bitmap(W,H,PixelFormat.Format32bppRgb);
  var col=C(ink[id]);var pop=C(accent[id]);
  using(var g=Graphics.FromImage(b)){
   Setup(g);g.Clear(C(pap[id]));
   for(int x=32;x<W;x+=32)for(int y=156;y<595;y+=32)Dot(g,Color.FromArgb(31,col),x,y,1.25f);
   Paw(g,0,pop); Words(g,name,112,72,49,true,col);
   Words(g,sub[id],252,82,23,false,Color.FromArgb(214,col));
   Words(g,"0"+(id+1)+"    /    03",1224,76,23,true,col,true,"Segoe UI");
   using(var p=new Pen(Color.FromArgb(55,col),1.5f)){g.DrawLine(p,60,602,1220,602);}
   Words(g,"CAT CURSOR   /   WINDOWS  1.4",1222,647,19,true,Color.FromArgb(194,col),true,"Segoe UI");
   Words(g,"模拟鼠标轨迹",890,648,20,false,Color.FromArgb(194,col),true);
  }return b;
 }
 static double Step(double t,double start,double end){
  var u=Math.Min(1,Math.Max(0,(t-start)/(end-start)));return .5-.5*Math.Cos(Math.PI*u);
 }
 static object Input(int id,int tick,out double x,out double y,out string caption,out double pulse) {
  var m=Make("MouseSample");double t=tick/60.0;
  x=0; y=505;caption="";pulse=1;
  if(id==0){
   double u=Step(t,.52,1.78),v=Step(t,3.91,5.11);
   x=322+662*u-615*v;y=507-58*Math.Sin(u*Math.PI)+37*Math.Sin(v*Math.PI*2);
   caption=t<.52?"停下坐好":t<2?"向右追赶":t<2.63?"左键拍左爪":t<3.27?"右键拍右爪":t<3.91?"中键拍双爪":"掉头追赶";
   int[] tt={120,158,196};string[] side={"left","right","other"};
   for(int j=0;j<3;j++){
    if(tick==tt[j])Put(m,side[j]+"Clicks",1);
    if(tick>=tt[j]&&tick<tt[j]+8)Put(m,side[j],true);
    if(tick>=tt[j]&&tick<tt[j]+26)pulse=(tick-tt[j])/26.0;
   }
  }else if(id==1){
   x=899-427*Step(t,.55,1.58);y=505;
   if(tick>=110&&tick<139)Put(m,"scroll",4.0);
   if(tick>=180&&tick<240)x+=58*Math.Sin((t-3)*Math.PI*6);
   caption=t<.55?"停下坐好":t<1.82?"向左追赶":t<3?"滚轮打滚":t<4?"轻晃鼠标":"转身打呼噜";
  }else {
   x=576+387*Step(t,4.55,5.2); y=510;
   caption=t<4.55?"闲置后玩毛线球":"鼠标一动，继续追赶";
  }
  Put(m,"p",Make("P2",x/Z,-y/Z));return m;
 }
 static void Main(string[] args) {
  Environment.SetEnvironmentVariable("CATCURSOR_DIR",Path.GetFullPath("Profile"));
  a=Assembly.LoadFrom(Path.GetFullPath("App/Cat Cursor.exe"));
  var model=Make("Model");var pets=(IList)Read(model,"custom");
  if(pets.Count<3)throw new Exception("Three profiles required.");
  Directory.CreateDirectory("frames");
  var live=T("Still").GetMethod("Live");
  var step=T("Follower").GetMethod("step");
  var pix=new byte[W*H*4]; var states=new HashSet<string>();
  var ff=new ProcessStartInfo("ffmpeg.exe","-loglevel error -n -f rawvideo -pix_fmt bgra -s 1280x720 -r 60 -i pipe:0 -an -c:v libx264 -preset veryfast -threads 4 -crf 16 -movflags +faststart -pix_fmt yuv420p preview.mp4");
  ff.UseShellExecute=false;ff.CreateNoWindow=true;ff.RedirectStandardInput=true;
  using(var enc=Process.Start(ff))
  using(var frame=new Bitmap(W,H,PixelFormat.Format32bppRgb))
  using(var surface=(IDisposable)Make("Surface",(int)(240*Z)+1,(int)(220*Z)+1)) {
   var cat=(Bitmap)Read(surface,"bmp");
   for(int i=0;i<3;i++){
    var follow=Make("Follower");Put(follow,"size",1.0);
    var anim=Read(follow,"anim");var pet=pets[i];
    if(i==2)Put(follow,"toy",Enum.Parse(T("Plaything"),"yarn"));
    int start=i==2?-690:-440;var pop=C(accent[i]);
    using(var background=Board(i,(string)Read(pet,"name"))){
     string prev="";
     for(int n=start;n<N;n++){
      double x,y,pulse;string caption;
      object input=Input(i,n,out x,out y,out caption,out pulse);
      if(n==start)T("Follower").GetMethod("jump").Invoke(follow,new object[]{Read(input,"p")});
      step.Invoke(follow,new object[]{1.0/60,input});
      if(n<0)continue;
      string action=Read(anim,"act").ToString();states.Add(action);
      if(prev!=action){Console.WriteLine("{0} {1} {2}",i,n,action);prev=action;}
      object pos=Read(follow,"pos");
      double left=((double)Read(pos,"x")-120)*Z, bottom=(-(double)Read(pos,"y")+58)*Z;
      int lx=(int)Math.Floor(left),by=(int)Math.Ceiling(bottom);
      live.Invoke(null,new object[]{surface,anim,pet,Z,(float)((lx-left)/Z),(float)((bottom-by)/Z),false});
      using(var g=Graphics.FromImage(frame)){
       Setup(g);g.DrawImageUnscaled(background,0,0);
       g.DrawImageUnscaled(cat,lx,by-cat.Height);
       if(pulse<1)using(var p=new Pen(Color.FromArgb((int)(240*(1-pulse)),pop),4)){
        float r=16+40*(float)pulse;g.DrawEllipse(p,(float)x-r,(float)y-r,2*r,2*r);
       }
       Dot(g,Color.White,(float)x,(float)y,12);Dot(g,Color.FromArgb(53,53,59),(float)x,(float)y,8.4f);
       Dot(g,pop,69,647,8);Words(g,caption,94,646,29,true,C(ink[i]));
       using(var line=new Pen(pop,5)){g.DrawLine(line,60,602,60+1160*(n+1)/N,602);}
      }
      if(n==7 || n==75 || n==131 || n==199 || n==256 || n==327)frame.Save("frames/scene"+i+"-"+n+".png",ImageFormat.Png);
      var data=frame.LockBits(new Rectangle(0,0,W,H),ImageLockMode.ReadOnly,PixelFormat.Format32bppRgb);
      Marshal.Copy(data.Scan0,pix,0,pix.Length);frame.UnlockBits(data);enc.StandardInput.BaseStream.Write(pix,0,pix.Length);
     }
    }
   }
   enc.StandardInput.BaseStream.Close();enc.WaitForExit();Console.WriteLine("Encoder "+enc.ExitCode);
   if(enc.ExitCode!=0)Environment.ExitCode=2;
  }
  foreach(string key in new[]{"sit","walk","run","leftPaw","rightPaw","bothPaws","roll","purr","play"})
    if(!states.Contains(key)){Console.WriteLine("Missing "+key);Environment.ExitCode=3;}
 }
}
