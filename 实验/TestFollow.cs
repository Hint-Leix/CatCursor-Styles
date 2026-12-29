using System;
class TestFollow {
 static void Test(bool tether,int fps,int speed) {
  var p=new Pursuit(); p.Reset(new V());
  double dt=1.0/fps;
  for(int n=-fps;n<=2*fps;n++){
   double t=n*dt;
   double x=speed*Math.Max(0,Math.Min(1,t));
   var target=new V(x,0,0);
   p.Observe(target,t+1);
   p.Follow(target,p.velocity,dt,false,false,false,tether);
   double lag=Math.Max(0,(target-p.center).Length-Pursuit.Radius);
   if(n==fps || n==fps+fps/10 || n==fps+fps/2 || n==2*fps)
    Console.WriteLine("{0} speed={1} Hz={2} t={3:f2} gap={4:f2} extra={5:f2}",tether?"classic":"pursue",speed,fps,t,(target-p.center).Length,lag);
  }
 }
 static void Main(){foreach(var f in new int[]{60,120})foreach(var speed in new int[]{400,1000,1500})foreach(var tether in new bool[]{false,true})Test(tether,f,speed);}
}
