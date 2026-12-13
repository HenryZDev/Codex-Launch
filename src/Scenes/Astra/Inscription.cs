using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace CodexLaunch {
 // An original pointed-pen alphabet for the two clauses of the verse.
 // Each path follows the pen, including its return strokes and pen lifts.
 internal sealed class Inscription {
  sealed class Stroke {
   internal Point[] left,right,spine;
   internal double start,length;
   internal Geometry ink;
   internal Point PointAt(double f){
    double p=f*(spine.Length-1);
    int i=Math.Min(spine.Length-2,(int)p);
    return spine[i]+(spine[i+1]-spine[i])*(p-i);
   }
   internal Geometry Trace(double f){
    int last=(int)((spine.Length-1)*f);
    var shape=new StreamGeometry();
    using(var pen=shape.Open()){
     pen.BeginFigure(left[0],true,true);
     for(int i=1;i<=last;i++)pen.LineTo(left[i],true,false);
     pen.LineTo(PointAt(f),true,false);
     for(int i=last;i>=0;i--)pen.LineTo(right[i],true,false);
    }
    shape.Freeze();return shape;
   }
  }
  readonly List<Stroke> strokes=new List<Stroke>();
  double length,x;
  internal readonly double Width;
  internal Inscription(string words){
   foreach(char ch in words){Letter(ch);x+=.82;}
   Width=x;
  }
  static Point Slant(Point p,double x){return new Point(p.X-.57*p.Y+x,p.Y);}
  void Path(string spec,double weight=1){
   var curve=PathGeometry.CreateFromGeometry(Geometry.Parse(spec));
   double dist=0;
   var flat=curve.GetFlattenedPathGeometry(.05,ToleranceType.Absolute).Figures[0];
   Point last=flat.StartPoint;
   foreach(PathSegment seg in flat.Segments){
    var poly=seg as PolyLineSegment;
    if(poly!=null){foreach(Point p in poly.Points){dist+=(p-last).Length;last=p;}}
    else{Point p=((LineSegment)seg).Point;dist+=(p-last).Length;last=p;}
   }
   int count=Math.Max(8,(int)Math.Ceiling(dist*2));
   var s=new Stroke{left=new Point[count+1],right=new Point[count+1],spine=new Point[count+1],start=length,length=dist};
   for(int i=0;i<=count;i++){
    Point p,d;
    curve.GetPointAtFractionLength(i/(double)count,out p,out d);
    Point pos=Slant(p,x);
    Vector tangent=new Vector(d.X-.57*d.Y,d.Y);
    tangent.Normalize();
    // Downstrokes open the nib. Upstrokes and the ends taper to hairlines.
    double pressure=Math.Max(0,d.Y-.27*d.X);
    double taper=Math.Min(1,Math.Min(i,count-i)*.25);
    double width=(.31+.72*Math.Pow(pressure,1.35))*weight*(.4+.6*taper);
    Vector nib=new Vector(-tangent.Y,tangent.X)*width;
    s.spine[i]=pos;s.left[i]=pos+nib;s.right[i]=pos-nib;
   }
   s.ink=s.Trace(1);
   strokes.Add(s);length+=dist+1;
  }
  void Oval(){
   Path("M6,-11.6 C2,-11.2 .9,-7.2 .9,-4 C.9,3 9.2,.9 9.2,-7 Q9.2,-12 6,-11.6");
  }
  void Letter(char c){
   switch(c){
    case 'W':
     Path("M-3,-6 C-15,-2 -21,-27 -6,-27 C1,-27 2,-21 4,.2",1.06);
     Path("M4,.2 C9,-6 12,-15 14,-24",.95);
     Path("M14,-24 C15,-16 18,-5 19,.2",1.01);
     Path("M19,.2 C24,-10 22,-30 32,-28 Q34,-28 34,-26",.9);x+=29;break;
    case 'h':
     Path("M3,-23 C-.8,-23 0,-12 0,.1",.98);
     Path("M0,-.2 C2,-8 4,-12 7,-12 C12,-12 5,0 10,0 Q12,0 14,-4");x+=13;break;
    case 'e':
     Path("M1,-5.7 C10,-6 9,-12 6,-12 C1,-12 -2,.1 5,.1 Q9,.1 11,-4");x+=10.4;break;
    case 'r':
     Path("M.4,-11.6 L.4,-.1",1.04);
     Path("M.4,-.2 C1,-6 4,-12 7,-12 Q9,-12 8.6,-10");x+=9.9;break;
    case 's':
     Path("M7.4,-9.6 C7.4,-14 1.2,-12 1.4,-8.7 C1.5,-6.2 7,-5.1 7,-2.8 C7,1 -.5,1.6 -.2,-2.6");x+=9.4;break;
    case 't':
     Path("M1,-18 C1,-10 -1,0 2.8,0 Q5,0 7,-4");Path("M-2,-11.5 L6,-11.5",1.1);x+=7.6;break;
    case 'a':
     Path("M9,-10 C6,-15 1,-10 1,-4 Q1,5 8.8,-7");
     Path("M9,-11.7 C8.6,-6.4 7.8,4.9 13,-3.3");x+=12.6;break;
    case 'c':
     Path("M8.8,-9.4 C8.8,-15 1,-11.9 1,-5.4 C1,2.6 8,.9 11,-4");x+=10.6;break;
    case 'o':Oval();x+=11.6;break;
    case 'n':
     Path("M.6,-11.6 L.6,-.1");Path("M.6,-.1 C1,-4 5,-12 7.4,-12 C12,-12 5.2,.1 10.1,.1 Q12,.1 14,-3.5");x+=13.6;break;
    case 'v':
     Path("M-.3,-11.8 C2,-11.8 1.3,1.3 5,0 C9,-1.7 11,-9 8.6,-12");x+=11.6;break;
    case 'g':
     Path("M9,-10 C6,-15 1,-10 1,-4 Q1,5 8.8,-7");
     Path("M9,-11.5 C8,-4 12,13 3,13 C-6,13 -.7,1.5 6,1 Q11,.4 15,2",.97);x+=13.4;break;
    case 'w':
     Path("M0,-11.7 Q-.5,1.3 3,0 Q6,-1.4 7,-11.5");
     Path("M7,-11.5 C6.7,8 16,0 14,-12");x+=17.1;break;
    case 'i':
     Path("M1,-11.6 C.4,-5.4 -.8,5.6 6,-3.4");
     Path("M1.9,-19.2 Q.8,-18.5 1.5,-17.1",1.49);x+=6.7;break;
    case 'd':
     Path("M9,-10 C5.7,-15 1,-10 1,-4 Q1,5 9,-7");
     Path("M10,-25 C9,-14 5.9,6.6 14,-3.6");x+=13.5;break;
    case 'm':
     Path("M.5,-11.6 L.5,-.1");
     Path("M.5,-.1 C2,-6 4,-12 6.7,-12 Q9,-12 8,-.1");
     Path("M8,-.1 C10,-8 12,-12 14.5,-12 C19,-12 12,0 17,0 Q19,0 21,-3.4");x+=20.4;break;
    case 'b':
     Path("M8,-24.5 Q8,-26 6,-26 C0,-27 0,-8 0,-1");
     Path("M0,-1 C2,-9 5,-12 7.8,-12 C13,-12 8,4 1,-.8");x+=11.6;break;
    case ',':x+=1;Path("M.6,-1 Q3,0 -.6,4.1",1.26);x+=3;break;
    case '.':x+=1.2;Path("M2,-2.3 Q.9,-1.5 1.4,-.1",1.5);x+=3;break;
    case ' ':x+=9;length+=7;break;
    default:throw new ArgumentException("Missing lettering for "+c);
   }
  }
  internal Point Draw(DrawingContext dc,Brush ink,double progress){
   double time=length*progress; Point tip=new Point();
   foreach(Stroke s in strokes){
    if(time<s.start)break;
    double f=Math.Min(1,(time-s.start)/s.length);
    dc.DrawGeometry(ink,null,f>=1?s.ink:s.Trace(f));
    tip=s.PointAt(f);
   }
   return tip;
  }
 }
}
