using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using CodexLaunch;

// Sample the actual WPF composition, including the transparent handoff surface.
static class AstraTests {
 const int W=960,H=600;
 static byte[] Frame(AnimationView view,double t,bool reduced=false,double reveal=0){
  view.ReducedMotion=reduced;view.Seconds=t;view.Reveal=reveal;
  view.InvalidateVisual();view.UpdateLayout();
  var target=new RenderTargetBitmap(W,H,96,96,PixelFormats.Pbgra32);
  target.Render(view);
  var pixels=new byte[W*H*4];
  target.CopyPixels(pixels,W*4,0);return pixels;
 }
 static int Count(byte[] image,int l,int top,int width,int height,int threshold,int channel=0){
  int count=0;
  for(int y=top;y<top+height;y++)for(int x=l;x<l+width;x++)
   if(image[4*(y*W+x)+channel]>=threshold)count++;
  return count;
 }
 static int Changed(byte[] a,byte[] b,int top,int bottom,int threshold){
  int different=0;
  for(int i=4*top*W;i<4*bottom*W;i+=4)
   if(Math.Abs(a[i]-b[i])>threshold)different++;
  return different;
 }
 static void Check(bool ok,string name){
  if(!ok){Console.WriteLine("FAIL "+name);Environment.ExitCode=1;return;}
  Console.WriteLine("PASS "+name);
 }
 static int Ink(byte[] frame,int left=144,int right=816){
  return Count(frame,left,382,right-left,72,160);
 }
 static bool ClearEdges(byte[] frame){
  return Count(frame,0,0,W,1,1,3)==0 && Count(frame,0,H-1,W,1,1,3)==0 &&
   Count(frame,0,0,1,H,1,3)==0 && Count(frame,W-1,0,1,H,1,3)==0;
 }
 [STAThread] public static void Main(){
  var view=new AnimationView{Width=W,Height=H,TransparentBackground=true};
  view.Measure(new Size(W,H));view.Arrange(new Rect(0,0,W,H));
  var spiral=Frame(view,1.45);var full=Frame(view,3.65);
  var wait=Frame(view,60);var repeat=Frame(view,1.45);
  Check(Changed(spiral,repeat,0,H,0)==0,"Returning to the same animation time reproduces the same frame");
  // Use blue-channel brightness for the blue-white artwork. The sky has its own alpha.
  Check(Count(spiral,200,70,165,216,130)>Count(full,200,70,165,216,130)+100,"The opening spiral contracts into the star");
  var lead=Frame(view,.2);var comma=Frame(view,1.70);var pause=Frame(view,2.10);
  Check(Ink(lead)<10 && Ink(spiral)>500 && Ink(spiral)<Ink(comma) && Ink(full)>2500,
   "Stars lead the pen and the first clause writes on progressively");
  // The sky brightens under the antialiased edges. Compare stroke interiors
  // with the completed first clause, including the comma, through the pause.
  int lostInk=0;
  for(int y=382;y<454;y++)for(int x=144;x<535;x++){
   int i=(y*W+x)*4;
   if(full[i]>210 && (comma[i]<180 || pause[i]<180))lostInk++;
  }
  Check(lostInk==0 && Ink(comma,540)<10 && Ink(pause,540)<10 && Ink(full,540)>900 &&
   Count(pause,200,70,165,280,130)>Count(full,200,70,165,280,130)+500,
   "The wide spiral holds through the 0.40-second pause at the comma");
  var resume=Frame(view,2.23);var wisdom=Frame(view,2.68);
  Check(Ink(resume,540,585)>50 && Count(resume,200,70,165,280,130)>Count(full,200,70,165,280,130)+500,
   "The pen resumes before the spiral starts drawing inward");
  Check(Ink(wisdom,540,705)>300 && Ink(wisdom,712)<10 &&
   Count(wisdom,200,70,165,280,130)<Count(pause,200,70,165,280,130)-100,
   "The spiral contracts while wisdom is written");
  // Sample the upper tip away from the central flare.
  var born=Frame(view,2.88);var period=Frame(view,3.18);
  Check(Count(born,475,135,10,39,165)<8 && Count(period,475,135,10,39,165)>25 &&
   Ink(born,708)<Ink(period,708)-130,"The rays open through born and reach full span on the period");
  Check(Math.Abs(Ink(Frame(view,3.19))-Ink(full))<10 && Ink(Frame(view,2.7),540)<Ink(full,540)-120,
   "The final strokes finish before the default handoff");
  Check(Ink(full,144,200)>60 && Ink(full,760,816)>60 && Count(full,0,382,144,72,160)<10 &&
   Count(full,816,382,144,72,160)<10,"The verse spans the center of the compact window with clear margins");
  // Compare only the lettering area. Distant stars at the sides keep twinkling.
  int changedInk=0;
  for(int y=382;y<454;y++)for(int x=144;x<816;x++){
   int i=(y*W+x)*4;
   if(full[i]>155 && Math.Abs(full[i]-wait[i])>40)changedInk++;
  }
  Check(Changed(full,wait,70,340,30)>300 && changedInk<10,"Motion continues at one minute without replaying the verse");
  Check(ClearEdges(lead)&&ClearEdges(spiral)&&ClearEdges(full)&&ClearEdges(wait),"Artwork retains transparent edges through the opening and handoff");
  Check(Changed(Frame(view,0,true),Frame(view,45,true),0,H,0)==0 &&
   Changed(Frame(view,4.6),Frame(view,0,true),0,H,0)==0,"Reduced motion holds the finished scene from the first frame");
  Check(Count(Frame(view,5,false,1),0,0,W,H,1,3)==0,"The reveal clears all artwork");
 }
}
