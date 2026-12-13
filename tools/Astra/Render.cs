using System;
using System.IO;
using System.Diagnostics;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using CodexLaunch;

// Render the native artwork off screen, independently of display refresh rate.
// A movie uses the splash's own reveal curve over the midnight background.
static class Render {
 [STAThread] public static void Main(string[] args){
  string dest=Path.GetFullPath(args[0]);
  int w=int.Parse(args[1]),h=w*5/8;double dpi=w*.1;
  bool movie=dest.EndsWith(".mp4",StringComparison.OrdinalIgnoreCase);
  var view=new AnimationView{Width=960,Height=600,ReducedMotion=false};
  view.Measure(new Size(960,600));view.Arrange(new Rect(0,0,960,600));
  var frame=new RenderTargetBitmap(w,h,dpi,dpi,PixelFormats.Pbgra32);
  var pixels=new byte[w*h*4];
  Process ff=null;
  if(movie){
   ff=Process.Start(new ProcessStartInfo("ffmpeg.exe",
    "-loglevel error -y -f rawvideo -pix_fmt bgra -s "+w+"x"+h+" -r 60 -i pipe:0 -an -c:v libx264 -preset fast -crf 13 -pix_fmt yuv420p -vf scale=out_color_matrix=bt709:out_range=tv -colorspace bt709 -color_trc bt709 -color_primaries bt709 -movflags +faststart \""+dest+"\"")
    {UseShellExecute=false,CreateNoWindow=true,RedirectStandardInput=true});
  }
  try{
   int count=movie?480:1;
   for(int f=0;f<count;f++){
    double t=movie?f/60.0:Double.Parse(args[2],CultureInfo.InvariantCulture);
    view.Seconds=t;view.Reveal=movie?AnimationView.Clamp((t-6.85)/1.05):0;
    view.InvalidateVisual();view.UpdateLayout();frame.Clear();frame.Render(view);
    if(movie){
     frame.CopyPixels(pixels,w*4,0);ff.StandardInput.BaseStream.Write(pixels,0,pixels.Length);
    }else{
     var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(frame));
     using(var stream=File.Create(dest))encoder.Save(stream);
    }
   }
  }finally{
   if(ff!=null){ff.StandardInput.Close();ff.WaitForExit();int code=ff.ExitCode;ff.Dispose();if(code!=0)throw new Exception("FFmpeg exit "+code);}
  }
 }
}
