// Offline deterministic sky for the native scene. The glints and orbital
// particles that move during playback are separate from this distant layer.
using System;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

static class Starlight {
 const int W=1920,H=1200;
 const double Pi=Math.PI;
 static readonly Random rng=new Random(630);
 static readonly double[] lattice=new double[256*256];
 static readonly float[] rgb=new float[W*H*3];
 static double R(){return rng.NextDouble();}
 static double Gauss(){return Math.Sqrt(-2*Math.Log(1-R()))*Math.Cos(2*Pi*R());}
 static double Sq(double x){return x*x;}
 static double Smooth(double x){x=Math.Min(1,Math.Max(0,x));return x*x*(3-2*x);}
 static double Mix(double x,double y,double k){return x+(y-x)*k;}
 static double Noise(double x,double y){
  int ix=(int)Math.Floor(x),iy=(int)Math.Floor(y);
  double u=Smooth(x-ix),v=Smooth(y-iy);
  int a=(iy&255)<<8,b=((iy+1)&255)<<8,l=ix&255,r=(ix+1)&255;
  return Mix(Mix(lattice[a+l],lattice[a+r],u),Mix(lattice[b+l],lattice[b+r],u),v);
 }
 static double Clouds(double x,double y,int levels) {
  double v=0,a=.66;
  for(int k=0;k<levels;k++){
   v+=Noise(x,y)*a;
   double nx=x*1.76+y*1.26+67;
   y=y*1.76-x*1.26+37;x=nx;a*=.62;
  }
  return v;
 }
 static void Put(int index,double r,double g,double b){
  rgb[index]+=(float)r;rgb[index+1]+=(float)g;rgb[index+2]+=(float)b;
 }
 static void Grain(double x,double y,double radius,double lum,double warm){
  double px=960+x*2,py=406+y*2;
  int reach=(int)(radius*2.7+1);
  double inv=.5/(radius*radius);
  for(int j=Math.Max(0,(int)py-reach);j<=Math.Min(H-1,(int)py+reach);j++){
   for(int i=Math.Max(0,(int)px-reach);i<=Math.Min(W-1,(int)px+reach);i++){
    double q=(Sq(i-px)+Sq(j-py))*inv;
    if(q>4)continue;
    double l=lum*Math.Exp(-q);
    Put((j*W+i)*3,l*(.47+.53*warm),l*(.71+.1*warm),l*(1-.49*warm));
   }
  }
 }
 static void Nebula(int j){
  for(int i=0;i<W;i++){
   double x=(i-960)*.5,y=(j-406)*.5;
   // Two interleaved streams of gas and an irregular dust lane.
   double v=y+x*.214, u=x-v*.15;
   double d=Sq(u/358)+Sq(v/155);
   double h=Clouds(u/94,v/67,4),w=v+30*h+13*Math.Sin(u*.025);
   double f=Clouds(u/43+1.6*h,w/16,7),g=Clouds(u/83,w/45+f*.42,6);
   double t=w+12*f+13*g;
   double spine=Math.Exp(-Sq(t/21)),broad=Math.Exp(-Sq(w/62));
   double lane=1-.86*Math.Exp(-Sq((t-4)/8))*Smooth((g+.5)*2);
   double vapor=(.36+broad*1.27+spine*1.9)*Math.Exp(-d*1.3)*lane*
                Math.Pow(Math.Max(0,.62+.67*g+.56*f),2);
   double fog=Math.Exp(-d*1.14)*(.82+h*.38);
   double a=Smooth((u+100)/375);
   double v1=11.2*vapor+4.4*fog;
   double v2=8*fog+1.6*vapor;
   double shade=1-.8*Math.Exp(-Sq(x/210))*Smooth((y-60)/85);
   double core=16*Math.Exp(-Sq(x/98)-Sq(y/91));
   Put((j*W+i)*3,shade*((.42+a*1.64)*v1+.42*v2)+core*.25,
                shade*((.98+a*.38)*v1+.92*v2)+core*.82,
                shade*((2.05-a*1.18)*v1+1.96*v2)+core*1.55);
  }
 }
 static byte Byte(double c){return (byte)Math.Min(255,Math.Max(0,c));}
 [STAThread] public static void Main(string[] args){
  for(int n=0;n<lattice.Length;n++)lattice[n]=2*R()-1;
  System.Threading.Tasks.Parallel.For(0,H,Nebula);
  for(int k=0;k<10800;k++){
   double x=R()*960-480,y=R()*600-203;
   double b=Math.Pow(R(),6),r=.33+.52*R()+.34*b,warm=Math.Pow(R(),2);
   double l=(9+134*b)*(.38+.62*R())*(1-.84*Smooth((y-20)/135)*Math.Exp(-Sq(x/250)));
   Grain(x,y,r,l,warm);
   if(b>.74)Grain(x,y,r*3.1,l*.075,warm);
  }
  for(int k=0;k<30800;k++){
   double x=Gauss()*178,y=-.214*x+Gauss()*(9+54*R())+11*Math.Sin(x*.024);
   double warm=Smooth((x+120)/315)*.54+.46*R();
   Grain(x,y,.29+R()*.53,(7+Math.Pow(R(),8)*96)*(.44+.56*R()),warm);
  }
  // Inclined belts of star dust. All orbits share the live scene's origin.
  for(int k=0;k<21800;k++){
   double a=2*Pi*R(),q=R(),r=120+q*140+Gauss()*23;
   double x=r*Math.Cos(a),y=r*.207*Math.Sin(a)+Gauss()*(2+10*R());
   double u=.977*x+.21*y,v=.977*y-.21*x;
   double l=(9+Math.Pow(R(),8)*96)*(.54+.46*Math.Cos(a*2+.57));
   Grain(u,v,.31+R()*.43,l,.35+.65*R());
  }
  byte[] pixels=new byte[W*H*4];
  for(int j=0;j<H;j++)for(int i=0;i<W;i++){
   double x=(i-960)*.5,y=(j-406)*.5;
   // Allow for the initial zoom and a DPI-adjusted client area. Keep clear
   // padding even if a borderless artwork window crops a few logical pixels.
   double edge=Smooth((454-Math.Abs(x))/83)*Smooth((278-Math.Abs(y-97))/66);
   double noise=(R()+R()-1)*2.1;
   int p=(j*W+i)*4,s=(j*W+i)*3;
   // Alpha reaches zero before the compact artwork bounds, even after it
   // separates from the expanding host. The host supplies the midnight base.
   pixels[p]=Byte(18+rgb[s+2]+noise);
   pixels[p+1]=Byte(10+rgb[s+1]+noise);
   pixels[p+2]=Byte(6+rgb[s]+noise);
   pixels[p+3]=Byte(255*edge+.5);
  }
  var image=BitmapSource.Create(W,H,192,192,PixelFormats.Bgra32,null,pixels,W*4);
  var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(image));
  using(var stream=File.Create(args[0]))encoder.Save(stream);
 }
}
