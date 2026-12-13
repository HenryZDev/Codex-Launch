using System;
using System.Reflection;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace CodexLaunch {
 // The host and the preview use this same clock-driven, fixed-size composition.
 internal sealed partial class AnimationView {
  const double Tau=2*Math.PI;
  // Logical coordinates in the 960 x 600 opening. Keep both anchors fixed
  // throughout the reveal, even if the native host changes size.
  const double StarY=230,StarScale=1.17,VerseBaseline=430,VerseScale=1.38;
  // Hold the spiral through the comma. Give the pen a short lead on
  // the inward sweep, then finish the rays and the verse together.
  const double FirstStroke=.22,Comma=1.70,Resume=2.10,Gather=2.23,Core=2.88,StarOpen=3.18;
  static readonly Point Origin=new Point();
  internal static readonly SolidColorBrush Backdrop=Solid(6,10,18);
  #if !VIOLET_WHITE
  static readonly SolidColorBrush Ivory=Solid(250,254,255),Accent=Solid(180,223,255),Ice=Solid(219,201,255);
  static readonly Brush Bloom=Light(72,174,255),Blue=Light(137,103,248),White=Light(208,241,255);
  static readonly Brush Pearl=Ramp(0xfaffff,0xd7f2ff,0x68a2f9);
  static readonly Brush Shadow=Ramp(0xcbeaff,0x81b3ff,0x504b9a);
  static readonly Pen Thread=Stroke(148,205,255,124,.65),Fine=Stroke(187,218,255,83,.52);
  static readonly Pen Silver=Stroke(195,163,255,105,.63),Tick=Stroke(181,222,255,183,.64);
  static readonly Brush Answer=Solid(182,222,255);
  #else
  static readonly SolidColorBrush Ivory=Solid(255,253,255),Accent=Solid(216,191,255),Ice=Solid(179,210,255);
  static readonly Brush Bloom=Light(175,106,255),Blue=Light(97,115,255),White=Light(245,225,255);
  static readonly Brush Pearl=Ramp(0xfffaff,0xeaddff,0xa072ef);
  static readonly Brush Shadow=Ramp(0xe4caff,0xb586ff,0x61449c);
  static readonly Pen Thread=Stroke(205,167,255,124,.65),Fine=Stroke(223,193,255,83,.52);
  static readonly Pen Silver=Stroke(160,203,255,105,.63),Tick=Stroke(220,192,255,183,.64);
  static readonly Brush Answer=Solid(221,199,255);
  #endif
  static readonly Geometry Glint=Shape("M0,-1 Q.048,-.062 .74,0 Q.048,.062 0,1 Q-.048,.062 -.74,0 Q-.048,-.062 0,-1Z");
  static readonly Geometry HalfRay=Shape("M0,-1 C.034,-.48 .077,-.25 .155,-.155 L0,0 Z");
  static readonly Geometry OtherHalf=Shape("M0,-1 C-.034,-.48 -.077,-.25 -.155,-.155 L0,0 Z");
  static readonly Geometry Lens=Shape("M-1,0 Q-.07,-.018 0,-1 Q.07,-.018 1,0 Q.07,.018 0,1 Q-.07,.018 -1,0Z");
  static readonly BitmapSource Sky=LoadSky();
  readonly Brush[,] dust=new Brush[2,65];
  readonly Pen[,] tails=new Pen[2,32];
  readonly Constellation cluster=new Constellation();
  readonly DrawingGroup instrument=Instrument();
  static double Sq(double x){return x*x;}
  static double Step(double t,double a,double b){return Ease((t-a)/(b-a));}
  static double Pulse(double t,double c,double width){return Math.Exp(-Sq((t-c)/width));}
  static T Freeze<T>(T value) where T:Freezable {value.Freeze();return value;}
  static SolidColorBrush Solid(byte r,byte g,byte b){return Freeze(new SolidColorBrush(Color.FromRgb(r,g,b)));}
  static Pen Stroke(byte r,byte g,byte b,byte a,double w){
   return Freeze(new Pen(new SolidColorBrush(Color.FromArgb(a,r,g,b)),w));
  }
  static Geometry Shape(string path){return Freeze(Geometry.Parse(path));}
  static Color Rgb(int n){return Color.FromRgb((byte)(n>>16),(byte)(n>>8),(byte)n);}
  static Brush Ramp(int a,int b,int c){
   var brush=new LinearGradientBrush(Rgb(a),Rgb(c),75);
   brush.GradientStops.Add(new GradientStop(Rgb(b),.52));return Freeze(brush);
  }
  static Brush Light(byte r,byte g,byte b) {
   var brush=new RadialGradientBrush();
   var offsets=new[]{0,.07,.17,.33,.64,1};
   var alpha=new byte[]{255,204,120,54,13,0};
   for(int i=0;i<offsets.Length;i++)
    brush.GradientStops.Add(new GradientStop(Color.FromArgb(alpha[i],r,g,b),offsets[i]));
   return Freeze(brush);
  }
  static BitmapSource LoadSky(){
   using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("Starlight.png")){
    return Freeze(BitmapFrame.Create(stream,BitmapCreateOptions.PreservePixelFormat,BitmapCacheOption.OnLoad));
   }
  }
  internal AnimationView(){
   IsHitTestVisible=false;
   Color a=Accent.Color,b=Ice.Color;
   for(int i=0;i<=64;i++){
    byte alpha=(byte)Math.Round(i*255.0/64);
    dust[0,i]=Freeze(new SolidColorBrush(Color.FromArgb(alpha,b.R,b.G,b.B)));
    dust[1,i]=Freeze(new SolidColorBrush(Color.FromArgb(alpha,a.R,a.G,a.B)));
    if(i<32){
     tails[0,i]=Stroke(b.R,b.G,b.B,(byte)(i*6),.42+.92*i/31);
     tails[1,i]=Stroke(a.R,a.G,a.B,(byte)(i*6),.42+.92*i/31);
    }
   }
  }
  readonly Inscription opening=new Inscription("Where stars converge,");
  readonly Inscription ending=new Inscription("wisdom is born.");
  static void Stamp(DrawingContext dc,Geometry g,Brush brush,Point p,double w,double h){
   dc.PushTransform(new MatrixTransform(w,0,0,h,p.X,p.Y));
   dc.DrawGeometry(brush,null,g);dc.Pop();
  }
  static void Glow(DrawingContext dc,Brush b,Point p,double w,double h,double alpha){
   if(alpha<.002)return;
   dc.PushOpacity(Clamp(alpha));dc.DrawEllipse(b,null,p,w,h);dc.Pop();
  }
  static void Spark(DrawingContext dc,Point p,double r,bool primary){
   if(r<.04)return;
   var c=primary?Bloom:Blue;
   dc.DrawEllipse(c,null,p,r*5.2,r*5.2);
   dc.DrawEllipse(primary?White:Blue,null,p,r*2.7,r*2.7);
   Stamp(dc,Glint,primary?Accent:Ice,p,r*2.9,r*3.1);
   dc.DrawEllipse(Ivory,null,p,r*.68,r*.68);
  }
  static Point Polar(double angle,double radius){return new Point(Math.Cos(angle)*radius,Math.Sin(angle)*radius);}
  static DrawingGroup Instrument(){
   var group=new DrawingGroup();
   using(var dc=group.Open()){
    dc.DrawEllipse(null,Fine,Origin,81.5,81.5);
    dc.DrawEllipse(null,Thread,Origin,77,77);
    for(int k=0;k<120;k++){
     double a=Tau*k/120;
     dc.DrawLine(k%5==0?Tick:Fine,Polar(a,81.5),Polar(a,k%15==0?89:k%5==0?85:83));
     if(k%15==0)dc.DrawEllipse(Accent,null,Polar(a,77),1.25,1.25);
    }
   }
   return Freeze(group);
  }
  void Firmament(DrawingContext dc,double t){
   double arrival=Step(t,0,Core);
   double k=1+.035*(1-arrival);
   dc.PushOpacity(.32+.45*Step(t,.52,Core));
   // The embedded sky's focal point is at (480,203). Allow room for
   // the lower star while keeping the transparent border inside the host.
   dc.DrawImage(Sky,new Rect(-480*k,-203*k*.92,960*k,600*k*.92));dc.Pop();
   // Slow parallax near the distant clouds. Edges remain transparent when
   // the artwork is moved to the fixed-size handoff window.
   for(int i=0;i<145;i++){
    double u=i*2.399963,drift=t*(.22+.023*(i%9));
    double x0=(i*317)%829-414,y0=(i*149)%477-171;
    if(Math.Abs(x0)<340&&y0>138&&y0<232)continue;
    double x=x0*k+3*Math.Sin(u+drift);
    double y=y0*k+2*Math.Cos(u*3+drift*.7);
    double flash=.5+.5*Math.Sin(i*41.7+drift*4.8);
    double r=(.39+(i%7)*.109)*(.55+.45*flash);
    var p=new Point(x,y);
    if(i%11==0)Spark(dc,p,r*1.35,i%3==0);
    else dc.DrawEllipse(dust[i%2,(int)(16+43*flash)],null,p,r,r);
   }
  }
  static Point Orbit(double angle,double r,double incline,double depth){
   double x=r*Math.Cos(angle),y=r*depth*Math.Sin(angle);
   return new Point(x*Math.Cos(incline)-y*Math.Sin(incline),x*Math.Sin(incline)+y*Math.Cos(incline));
  }
  void Orbits(DrawingContext dc,double t){
   double form=Step(t,Gather+.25,StarOpen+.15);
   if(form<=0)return;
   dc.PushOpacity(.38*form);
   for(int j=0;j<3;j++){
    double tilt=-.21+.047*(j-1)+.022*Math.Sin(t*.42+j);
    double r=(145+46*j)*(1+.4*(1-form));
    double depth=.27-.035*j+.014*Math.Cos(t*.65+j);
    dc.PushTransform(new RotateTransform(tilt*360/Tau));
    dc.DrawEllipse(null,j==1?Thread:j==0?Silver:Fine,Origin,r,r*depth);
    dc.Pop();
    for(int i=0;i<2;i++){
     double a=(j-1)*1.13+i*Math.PI+t*(.51-.097*j)+1.62*form;
     Point p=Orbit(a,r,tilt,depth);
     Point last=p;
     for(int s=1;s<=26;s++){
      Point q=Orbit(a-s*.019,r,tilt,depth);
      dc.DrawLine(tails[(i+j)%2,(int)(29*Sq(1-s/27.0))],last,q);
      last=q;
     }
     Spark(dc,p,(1.76+.57*Math.Sin(a)+.11*j)*(.94+.1*Math.Sin(t*2.9+j)),(i+j)%2==1);
    }
   }
   dc.Pop();
   dc.PushOpacity(.32*Step(t,Core,StarOpen+.23));
   dc.PushTransform(new RotateTransform(-21*(1-form)+2.5*Math.Sin(t*.27)));
   dc.DrawDrawing(instrument);
   dc.Pop();dc.Pop();
  }
  static void Rays(DrawingContext dc,int count,double h,Brush light,Brush shade,double aspect){
   for(int i=0;i<count;i++){
    dc.PushTransform(new RotateTransform(i*360.0/count));
    dc.PushTransform(new ScaleTransform(h*aspect,h));
    dc.DrawGeometry(light,null,HalfRay);dc.DrawGeometry(shade,null,OtherHalf);dc.Pop();dc.Pop();
   }
  }
  static void NorthStar(DrawingContext dc,double t){
   double ignition=.71*Pulse(t,Core+.075,.19),form=Step(t,Core,StarOpen);
   double breath=.5+.5*Math.Sin(t*1.41-.8);
   double glow=.14+.36*form+.07*breath;
   Glow(dc,Blue,Origin,193,144,.18+glow*.52);
   Glow(dc,Bloom,Origin,144,133,.18+glow*.6+ignition*.4);
   if(form>0){
    double size=.20+.80*form;
    dc.PushTransform(new ScaleTransform(size,size));
    dc.PushOpacity(.56*form);
    dc.PushTransform(new RotateTransform(45));
    Rays(dc,4,51,Accent,Shadow,1.08);dc.Pop();
    Rays(dc,4,79,Pearl,Shadow,1);
    dc.Pop();dc.Pop();
   }
   // The light opens out gently and recedes to an ivory core.
   double seed=1.15+3.45*Step(t,.19,Core)+2.1*form;
   dc.DrawEllipse(Bloom,null,Origin,seed*6,seed*6);
   dc.DrawEllipse(White,null,Origin,seed*3.5,seed*3.5);
   Stamp(dc,Glint,Ivory,Origin,seed*2.7,seed*3.3);
   Glow(dc,White,Origin,56+131*ignition,7+9*ignition,.29+ignition*.33);
   Glow(dc,White,Origin,42+92*ignition,44+78*ignition,glow+ignition);
   dc.PushOpacity(.58+.12*breath+ignition*.28);
   Stamp(dc,Lens,Ivory,Origin,48+114*ignition,2+1.6*ignition);
   dc.Pop();
   if(ignition>.002){
    Glow(dc,Bloom,Origin,180,158,.4*ignition);
    Glow(dc,White,Origin,89,80,.51*ignition);
    Glow(dc,White,Origin,238,8,.35*ignition);
   }
  }
  void Write(DrawingContext dc,Inscription text,Brush brush,double x,double f){
   if(f<=0)return;
   dc.PushTransform(new TranslateTransform(x,0));
   Point nib=text.Draw(dc,brush,f);
   if(f<1){
    Glow(dc,White,nib,7,7,.54*Step(f,0,.04)*(1-Step(f,.93,1)));
   }
   dc.Pop();
  }
  // Ease the nib into and out of each clause, keeping a steady pace between
  // the two short ramps. Fully eased progress would rush the middle words.
  static double PenProgress(double t,double start,double end){
   double f=Clamp((t-start)/(end-start));
   const double ramp=.075;
   if(f<ramp)return f*f/(2*ramp*(1-ramp));
   if(f>1-ramp)return 1-Sq(1-f)/(2*ramp*(1-ramp));
   return (f-ramp*.5)/(1-ramp);
  }
  void Script(DrawingContext dc,double t){
   // The capital W extends to the left of its advance width.
   double start=-(opening.Width+ending.Width+12)/2+4;
   Write(dc,opening,Ivory,start,PenProgress(t,FirstStroke,Comma));
   Write(dc,ending,Answer,start+opening.Width+12,PenProgress(t,Resume,StarOpen));
  }
  protected override void OnRender(DrawingContext dc){
   base.OnRender(dc);
   double width=ActualWidth,height=ActualHeight;
   if(width<=0||height<=0)return;
   if(!TransparentBackground)dc.DrawRectangle(Backdrop,null,new Rect(0,0,width,height));
   if(referenceWidth==0){referenceWidth=width;referenceHeight=height;}
   double scale=Math.Min(referenceWidth/960,referenceHeight/600);
   double t=ReducedMotion?4.6:Seconds;
   dc.PushOpacity(1-Ease(Reveal));
   dc.PushTransform(new TranslateTransform(width/2,height/2));
   dc.PushTransform(new ScaleTransform(scale,scale));
   dc.PushTransform(new TranslateTransform(0,StarY-300));
   Firmament(dc,t);
   dc.PushTransform(new ScaleTransform(StarScale,StarScale));
   Orbits(dc,t);NorthStar(dc,t);cluster.Paint(dc,t);
   dc.Pop();dc.Pop();
   dc.PushTransform(new MatrixTransform(VerseScale,0,0,VerseScale,0,VerseBaseline-300));
   Script(dc,t);dc.Pop();
   dc.Pop();dc.Pop();dc.Pop();
  }
 }
}
