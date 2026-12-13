using System;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace CodexLaunch {
 internal sealed partial class AnimationView:FrameworkElement {
  internal double Seconds,Reveal;
  internal bool ReducedMotion;
  internal bool TransparentBackground;
  double referenceWidth,referenceHeight;
  internal static double Clamp(double value){return Math.Max(0,Math.Min(1,value));}
  internal static double Ease(double value){value=Clamp(value);return value*value*(3-2*value);}
 }
 // Keep the animated composition on a surface which never resizes. Native
 // host resizing can otherwise present an intermediate retained frame before
 // WPF has re-centered its drawing. Move this surface as a whole instead.
 internal sealed class ArtworkWindow:Window,IDisposable {
  readonly int width,height;
  IntPtr handle;
  bool closed;
  internal ArtworkWindow(Window owner,AnimationView view,PixelRect opening) {
   width=opening.Width;height=opening.Height;
   Owner=owner;WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;
   AllowsTransparency=true;Background=Brushes.Transparent;ShowInTaskbar=false;
   ShowActivated=false;Focusable=false;IsHitTestVisible=false;
   WindowStartupLocation=WindowStartupLocation.Manual;
   Width=owner.ActualWidth;Height=owner.ActualHeight;
   view.TransparentBackground=true;Content=view;
   SourceInitialized+=delegate {handle=new WindowInteropHelper(this).Handle;Native.MakeInputTransparent(handle);Native.Position(handle,opening);};
   Closed+=delegate {closed=true;};
  }
  internal void Move(PixelRect background) {
   var bounds=new PixelRect(background.Left+(background.Width-width)/2,background.Top+(background.Height-height)/2,width,height);
   PixelRect current=Native.ClientBounds(handle);
   if(current.Left!=bounds.Left||current.Top!=bounds.Top)Native.Position(handle,bounds);
  }
  internal void SetCover(bool cover){if(!closed&&Topmost!=cover)Topmost=cover;}
  public void Dispose(){if(!closed)Close();}
 }
}
