using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace CodexLaunch {
 internal sealed partial class AnimationView {
  // Seed the scene once. A particle keeps its depth, brightness and destination
  // throughout the shot. Projection uses elapsed time so a delayed frame, a
  // pause or a slow launch cannot put the stars out of sync with the lettering.
  sealed class Constellation {
   const int StarCount=6144, BeltCount=1152;
   struct Star {
    public double azimuth,radius,height,phase,speed,delay;
    public double x,y,z,luminosity,size;
    public int tint;
   }
   readonly Star[] stars=new Star[StarCount+BeltCount];
   readonly Random rng=new Random(6303);
   // Draw all the pinpoints on a single transparent surface at 2x resolution.
   // This also keeps a preview fade from rasterizing thousands of WPF shapes.
   const int W=1856,H=720,Cx=W/2,Cy=384;
   static readonly Rect Area=new Rect(-Cx/2,-Cy/2,W/2,H/2);
   readonly WriteableBitmap surface=new WriteableBitmap(W,H,96,96,PixelFormats.Pbgra32,null);
   readonly uint[] pixels=new uint[W*H];
   readonly uint[][] light=new uint[7][];
   readonly double[] falloff=new double[1025];
   double paintedTime=-1;
   double Next(){return rng.NextDouble();}
   double Normal(){return Math.Sqrt(-2*Math.Log(1-Next()))*Math.Cos(Next()*Tau);}

   internal Constellation(){
    Color[] colors={Ivory.Color,Accent.Color,Ice.Color,Color.FromRgb(255,230,210),
     HaloColor(White),HaloColor(Bloom),HaloColor(Blue)};
    for(int k=0;k<colors.Length;k++){
     var c=colors[k];
     light[k]=new uint[256];
     for(int i=0;i<256;i++)
      light[k][i]=(uint)((i<<24)|((c.R*i/255)<<16)|((c.G*i/255)<<8)|(c.B*i/255));
    }
    // Sample the scene's glow once, indexed by squared screen distance.
    var stops=((RadialGradientBrush)White).GradientStops;
    for(int i=0,j=1;i<=1024;i++){
     double d=Math.Sqrt(i/1024.0);
     while(d>stops[j].Offset)j++;
     var a=stops[j-1];var b=stops[j];
     falloff[i]=a.Color.A+(b.Color.A-a.Color.A)*(d-a.Offset)/(b.Offset-a.Offset);
    }
    for(int i=0;i<stars.Length;i++)stars[i]=Seed(i);
   }
   static Color HaloColor(Brush b){return ((RadialGradientBrush)b).GradientStops[0].Color;}
   Star Seed(int i){
    var s=new Star();
    double depth=Next(),magnitude=Next();
    s.phase=Tau*Next();
    s.size=.31+.28*Next()+1.21*Math.Pow(magnitude,13);
    s.luminosity=.31+.55*Next()+.3*magnitude;
    s.speed=.6+.7*Next();
    s.delay=Next()*.23;
    double hue=Next();
    s.tint=hue<.39?0:hue<.76?1:hue<.952?2:3;
    s.radius=20+432*Math.Pow(depth,.69);
    s.height=Normal()*80;
    // The spiral opens into eight spokes. Sample both the curved edge and
    // the interior of each spoke, leaving narrow dark gaps between facets.
    int ray=i%8;
    double angle=ray*Tau/8;
    bool major=ray%2==0;
    double u=Next();
    double width=(major?16.5:9.6)*Math.Pow(1-u,2.32);
    double r=(major?81:53)*u;
    double side=(Next()<.5?1:-1)*width*(Next()<.34?1:Math.Pow(Next(),.85));
    double fuzz=(.27+1.25*Next())*(Next()<.09?4:1);
    s.x=r*Math.Cos(angle)-side*Math.Sin(angle)+Normal()*fuzz;
    s.y=r*Math.Sin(angle)+side*Math.Cos(angle)+Normal()*fuzz;
    s.z=Normal()*(1+width*.29);
    s.azimuth=angle;
    if(i>=StarCount){
     // An outer population stays in orbit through even a very slow launch.
     s.azimuth=Next()*Tau;
     s.radius=106+Next()*161;
     s.z=Normal()*5;
     s.speed=1940/Math.Pow(s.radius,1.5);
    }
    return s;
   }

   // The front of the disk tips toward the camera. Its projected depth
   // gradually flattens as the individual lights take their final places.
   static Point Project(ref Star s,double t,bool belt,out double zoom,out double settle){
    if(!belt && t>=StarOpen){
     // Skip the spiral math once this star is home, including long waits.
     settle=1;
     zoom=720/(720-s.z);
     double phase=s.phase+t*s.speed;
     return new Point((s.x+.28*Math.Sin(phase))*zoom,(s.y+.26*Math.Cos(phase))*zoom);
    }
    double p=Step(t,.02+s.delay*.5,Core+.10+s.delay);
    double angle=s.azimuth;
    double radius=s.radius;
    double x,y,z;
    if(belt){
     double a=angle+s.speed*(1.04*p+.27*t);
     x=radius*Math.Cos(a);
     z=radius*Math.Sin(a);
     y=z*(.226+.025*Math.Sin(t*.34+s.radius*.05))+s.z+(1-p)*s.height;
     double turn=-.214+.024*Math.Sin(.48*t);
     double u=x*Math.Cos(turn)-y*Math.Sin(turn);
     y=x*Math.Sin(turn)+y*Math.Cos(turn);x=u;
     x*=1+.76*(1-p);z*=.51;
     settle=p;
    }else{
     // The differential rotation gathers the field into two spiral arms.
     // Fan each arm out to four destinations as the disk turns face-on.
     double focus=Step(t,.01+s.delay*.3,Comma-.30+s.delay*.46);
     double split=Step(t,Gather+s.delay*.38,Core);
     double end=Step(t,Gather+s.delay*.62,Core-(.23-s.delay)*.32);
     double offset=angle%Math.PI-1.18;
     double spread=(s.phase-Math.PI)*(1-.959*focus);
     double spiral=(s.radius/452)*5.55;
     double a=angle-(offset+spiral-2.7)*(1-split)-2.36*(1-p)+spread+(s.speed-1)*.32;
     radius*=1-.50*focus;
     x=radius*Math.Cos(a);
     z=radius*Math.Sin(a);
     // Keep the near arm above the pen by tipping the disk as it gathers.
     y=z*(.46+.15*p-.086*focus)+s.height*(1-.95*focus);
     z*=.53;
     double turn=-.28-.11*(1-p);
     double u=x*Math.Cos(turn)-y*Math.Sin(turn);
     y=x*Math.Sin(turn)+y*Math.Cos(turn);x=u;
     // Close the spiral before opening the rays. The same particles carry
     // through the flare, with no cut or reset at either timing cue.
     double open=Step(t,Core,StarOpen);
     double span=.20+.80*open;
     double twist=-.71*(1-end)-.12*(1-open);
     double tx=span*(s.x*Math.Cos(twist)-s.y*Math.Sin(twist));
     double ty=span*(s.x*Math.Sin(twist)+s.y*Math.Cos(twist));
     double drift=.28*Math.Sin(s.phase+t*s.speed);
     x=x*(1-end)+(tx+drift)*end;
     y=y*(1-end)+(ty+.26*Math.Cos(s.phase+t*s.speed))*end;
     z=z*(1-end)+s.z*end;
     settle=end;
    }
    zoom=720/(720-z);
    return new Point(x*zoom,y*zoom);
   }
   // Source-over in premultiplied BGRA, multiplying two channels at a time.
   void Blend(int index,uint[] ramp,int alpha){
    if(alpha<=0)return;
    uint dst=pixels[index],inv=(uint)(256-alpha);
    const uint mask=0x00ff00ff;
    pixels[index]=ramp[alpha]+((((dst&mask)*inv)>>8)&mask)+((((dst>>8)&mask)*inv)&0xff00ff00);
   }
   void Dot(Point p,double radius,double opacity,int tint,bool halo){
    double x=Cx+2*p.X-.5,y=Cy+2*p.Y-.5,r=2*radius;
    double edge=halo?r:r+.5;
    int left=Math.Max(0,(int)Math.Ceiling(x-edge)),right=Math.Min(W-1,(int)(x+edge));
    int top=Math.Max(0,(int)Math.Ceiling(y-edge)),bottom=Math.Min(H-1,(int)(y+edge));
    uint[] ramp=light[tint];
    double scale=1024/(r*r);
    double alpha=255*opacity*Math.Min(1,2*r);
    for(int j=top;j<=bottom;j++){
     double dy2=(j-y)*(j-y);
     int row=j*W;
     for(int i=left;i<=right;i++){
      double d2=(i-x)*(i-x)+dy2;
      if(halo){
       int k=(int)(d2*scale);
       if(k<1024)Blend(row+i,ramp,(int)(opacity*falloff[k]));
      }else if(d2<edge*edge){
       Blend(row+i,ramp,(int)(alpha*Math.Min(1,edge-Math.Sqrt(d2))));
      }
     }
    }
   }
   internal void Paint(DrawingContext dc,double t){
    if(t!=paintedTime){
     Array.Clear(pixels,0,pixels.Length);
     PaintStars(t);
     surface.WritePixels(new Int32Rect(0,0,W,H),pixels,W*4,0);
     paintedTime=t;
    }
    dc.DrawImage(surface,Area);
   }
   void PaintStars(double t){
    double quiet=Step(t,Core+.22,3.56),lit=Step(t,-.23,.54);
    // Fade the disk before it reaches either the frame or the handwriting.
    double side=460/StarScale,top=(StarY-18)/StarScale;
    double bottom=(VerseBaseline-StarY-35*VerseScale)/StarScale;
    for(int i=0;i<stars.Length;i++){
     bool belt=i>=StarCount;
     double zoom,settle;
     Point p=Project(ref stars[i],t,belt,out zoom,out settle);
     double edge=Ease((side-Math.Abs(p.X))/68)*Ease((top+p.Y)/40)*Ease((bottom-p.Y)/37);
     if(edge<=0)continue;
     Star s=stars[i];
     double pulse=.83+.17*Math.Sin(s.phase+t*s.speed*2);
     double size=s.size*zoom*(belt?.87:1.18-.54*settle);
     double brightness=lit*s.luminosity*edge*pulse*Math.Min(1.3,zoom);
     if(!belt)brightness*=1-.43*quiet;
     else brightness*=.42+.5*settle;
     if(brightness<1.0/255)continue;
     if(size>.95){
      double flare=(size-.95)*12;
      Dot(p,flare,Clamp(brightness*.57),s.tint==3?4:s.tint+4,true);
      if(size>1.45)Dot(p,size*2.7,Clamp(brightness*.6),4,true);
     }
     Dot(p,size,Clamp(brightness),s.tint,false);
    }
   }
  }
 }
}
