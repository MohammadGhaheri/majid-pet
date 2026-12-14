using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using System.Globalization;
using System.Threading;
using Forms=System.Windows.Forms;

// Afto: independent procedural 2.5D WPF character.
public class AftoArt : FrameworkElement {
 public string Pose="idle"; public double T,DragAngle,SceneTime; public bool Reduced,Pause,Intense,HookHand,PegLeg; public int Outcome; public double VoiceMouth;
 double sword,work,think,search,joy,anger,sleep,fish,hold,blink,blinkAt=3.1,eyeX,eyeY;
 public AftoArt(){Width=300;Height=300;IsHitTestVisible=false;}
 static double Mix(double a,double b,double w){return a+(b-a)*w;}
 static Color C(string s){return (Color)ColorConverter.ConvertFromString(s);}
 static Brush B(string s){return new SolidColorBrush(C(s));}
 static Brush G(string a,string b){return new LinearGradientBrush(C(a),C(b),new Point(.15,0),new Point(.85,1));}
 static Brush R(string a,string b){return new RadialGradientBrush(C(a),C(b)){GradientOrigin=new Point(.28,.2),Center=new Point(.45,.45),RadiusX=.8,RadiusY=.8};}
 static Pen P(string s,double w){return new Pen(B(s),w){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round,LineJoin=PenLineJoin.Round};}
 static void E(DrawingContext d,double x,double y,double rx,double ry,Brush b,Pen p=null){d.DrawEllipse(b,p,new Point(x,y),rx,ry);}
 static void Path(DrawingContext d,string s,Brush b,Pen p=null){d.DrawGeometry(b,p,Geometry.Parse(s));}
 static void L(DrawingContext d,double x,double y,double xx,double yy,Pen p){d.DrawLine(p,new Point(x,y),new Point(xx,yy));}
 static void Rot(DrawingContext d,double a,double x,double y){d.PushTransform(new RotateTransform(a,x,y));}
 static void Rect(DrawingContext d,double x,double y,double w,double h,Brush b,Pen p=null,double r=4){d.DrawRoundedRectangle(b,p,new Rect(x,y,w,h),r,r);}
 static void Txt(DrawingContext d,string s,double x,double y,double n,string c){d.DrawText(new FormattedText(s,CultureInfo.InvariantCulture,FlowDirection.LeftToRight,new Typeface("Segoe UI"),n,B(c),1.0),new Point(x,y));}
 public void Step(double t){T=t; double a=Reduced?1:.14;sword=Mix(sword,Pose=="sword"?1:0,a);work=Mix(work,Pose=="work"||Pose=="helm"?1:0,a);think=Mix(think,Pose=="think"?1:0,a);search=Mix(search,Pose=="search"?1:0,a);joy=Mix(joy,Pose=="happy"||Pose=="treasure"||Outcome==1?1:0,a);anger=Mix(anger,Pose=="error"||Outcome==-1?1:0,a);sleep=Mix(sleep,Pose=="sleep"?1:0,a);fish=Mix(fish,Pose=="fish"?1:0,a);hold=Mix(hold,Pose=="hold"?1:0,a);if(t>blinkAt+.15)blinkAt=t+3.1+Math.Sin(t)*.75;blink=Reduced?0:Math.Max(0,1-Math.Abs(t-blinkAt)/.13);InvalidateVisual();}
 public void Gaze(double x,double y){eyeX=Mix(eyeX,Math.Max(-3,Math.Min(3,x)),.18);eyeY=Mix(eyeY,Math.Max(-2,Math.Min(2,y)),.18);}
 static void Gold(DrawingContext d,double x,double y,double r){E(d,x,y,r,r,R("#FFE9A0","#9C5C20"),P("#6B411D",1));E(d,x,y,r*.58,r*.58,null,P("#F1C16C",.8));}
 static void Paw(DrawingContext d,double x,double y){E(d,x,y,10,9,R("#51474A","#161419"),P("#111014",1));for(int i=0;i<3;i++)L(d,x-5+i*5,y+4,x-5+i*5,y+7,P("#776B6B",.7));}
 void Grip(DrawingContext d,double x,double y,bool hook){if(!hook){Paw(d,x,y);return;}Rect(d,x-10,y-9,20,13,G("#D7AD72","#754829"),P("#392A20",1.3),3);E(d,x,y+3,7,5,G("#D9DDE0","#70777E"),P("#343A40",1));d.PushTransform(new TranslateTransform(x,y+5));Path(d,"M 0,0 C 13,0 13,19 1,20 Q -9,20 -9,11",null,P("#363C45",7));Path(d,"M 0,0 C 13,0 13,19 1,20 Q -9,20 -9,11",null,P("#CCD3D7",4));d.Pop();}
 void Arm(DrawingContext d,double x,double y,double ex,double ey,double hx,double hy,bool hook=false){L(d,x,y,ex,ey,P("#46372C",25));L(d,x,y,ex,ey,P("#DBC4A0",22));L(d,x,y,ex,ey,P("#F2DEBA",9));L(d,ex,ey,hx,hy,P("#342B26",20));L(d,ex,ey,hx,hy,P("#BCA381",17));Grip(d,hx,hy,hook);}
 void Cutlass(DrawingContext d,double x,double y,double angle,bool drawn){
 d.PushTransform(new TranslateTransform(x,y));Rot(d,angle,0,0);
 if(drawn){
 Path(d,"M -5,-11 L -7,-63 Q -8,-91 16,-112 Q 12,-84 6,-65 L 6,-11 Z",G("#F4F7FA","#778B9B"),P("#35414A",1.5));
 Path(d,"M -2,-14 L -3,-64 Q -3,-87 12,-103",null,P("#FFFFFF",1.5));
 }else{
 Path(d,"M -7,-12 L -9,-58 Q -9,-73 7,-86 Q 6,-69 5,-54 L 6,-12 Z",G("#72503A","#322321"),P("#2A1D1A",1.5));
 Path(d,"M -7,-18 L 6,-18 M -8,-55 L 5,-55 M 2,-80 L 7,-86",null,P("#C99A54",3));
 }
 Rect(d,-5,-11,10,26,G("#825534","#34231F"),P("#31231D",1),3);
 for(int i=0;i<4;i++)L(d,-4,-5+i*5,4,-2+i*5,P("#AA7953",1));
 Path(d,"M -14,-12 Q 1,-18 13,-12 L 12,-7 Q 0,-10 -13,-7 Z",G("#FFE3A0","#9D6528"),P("#62401C",1.2));
 Path(d,"M 11,-10 Q 24,5 9,15 L 3,16",null,P("#6E431F",5));
 Path(d,"M 11,-10 Q 24,5 9,15 L 3,16",null,P("#E2B565",2.5));Gold(d,0,16,5);
 d.Pop();d.Pop();
 }
 void Boot(DrawingContext d,double x,double y,double a){Rot(d,a,x,y);Path(d,"M 0,0 L 27,0 L 25,20 Q 36,23 37,32 Q 19,38 -4,33 Q -10,29 0,22 Z",G("#78503B","#241B1B"),P("#191619",1.5));Rect(d,2,10,24,7,G("#563623","#332520"));Rect(d,12,10,9,7,null,P("#D9AC60",1.4),1);d.Pop();}
 void Foot(DrawingContext d,double x,double y,double a){d.PushTransform(new TranslateTransform(x,y));Boot(d,0,0,a);d.Pop();}
 protected override void OnRender(DrawingContext d){base.OnRender(d);DrawFrame(d);}
 public void DrawFrame(DrawingContext d){
 double s=Reduced?0:Math.Sin(T*4), slow=Reduced?0:Math.Sin(T*1.65), move=Reduced||Pause?0:Math.Sin(SceneTime*(Intense?5:3));
 double lift=joy*Math.Abs(s)*5+hold*9; E(d,150,282,70-hold*15,7,B("#30000000"));
 if(sleep>.01){d.PushOpacity(sleep);L(d,40,204,40,280,P("#79513A",5));L(d,263,204,263,280,P("#79513A",5));Path(d,"M 40,213 Q 150,293 263,213 Q 245,281 150,280 Q 61,280 40,213 Z",G("#D6B38B","#80543A"),P("#5D402C",2));d.Pop();}
 d.PushTransform(new TranslateTransform(sleep*4,-lift+sleep*49));d.PushTransform(new ScaleTransform(1-sleep*.34,1-sleep*.34,150,150));Rot(d,slow*1.2+hold*DragAngle-sleep*65+joy*s*4,150,150);
 // Articulated fluffy tail behind the body.
 Rot(d,slow*9+joy*s*10,205,223);
 Path(d,"M 193,232 C 237,242 263,216 244,194 Q 240,173 260,175 C 295,179 293,224 269,246 Q 238,273 192,249 Z",G("#514449","#151319"),P("#161419",2));
 Path(d,"M 217,240 Q 270,231 264,200 M 230,248 Q 276,229 274,207",null,P("#635354",1.8));d.Pop();
 // trousers and separate boots.
 Path(d,"M 111,212 Q 150,205 191,212 L 202,245 Q 191,264 164,260 L 150,240 L 139,260 Q 113,266 100,246 Z",G("#63504A","#292228"),P("#20191C",2));
 Path(d,"M 112,222 Q 106,238 118,249 M 181,222 Q 190,234 182,250 M 149,220 L 150,239",null,P("#88706A",1.5));
 Foot(d,108,248,hold*13+joy*s*6);if(PegLeg){d.PushTransform(new TranslateTransform(160,248));Rot(d,-hold*13-joy*s*6,13,0);Rect(d,0,-1,27,9,G("#9B7346","#50331F"),P("#38251B",1.3),2);Path(d,"M 6,7 L 21,7 L 17,32 Q 13,36 9,32 Z",G("#D6A36B","#654026"),P("#4A2F20",1.3));Path(d,"M 11,10 L 13,29 M 17,12 L 15,28",null,P("#94633B",.9));Rect(d,8,29,10,5,G("#C5C6C7","#54585D"),P("#45474A",1),1);d.Pop();d.Pop();}else Foot(d,160,248,-hold*13-joy*s*6);
 // cream sleeves and weathered vest.
 double hx=Mix(107,121,work),hy=Mix(219,219,work); double rx=Mix(194,181,work),ry=Mix(219,219,work);
 hx=Mix(hx,130,think);hy=Mix(hy,181,think);rx=Mix(rx,208,search);ry=Mix(ry,125,search);rx=Mix(rx,239,sword);ry=Mix(ry,170,sword);
 hx=Mix(hx,133,fish);hy=Mix(hy,175,fish);hy+=hold*11;ry+=hold*11;hx-=joy*11;rx+=joy*11;hy-=joy*16;ry-=joy*16;
 Arm(d,112,169,94-joy*8,199,hx,hy+work*move*4,HookHand);Arm(d,190,169,207+joy*8+search*13+sword*17,194-search*47-sword*12,rx,ry-work*move*4);
 Path(d,"M 111,157 Q 150,144 190,157 Q 203,182 191,224 Q 150,239 109,224 Q 98,185 111,157 Z",G("#F6E4BD","#B99A70"),P("#5B4432",2));
 Path(d,"M 111,158 L 135,163 L 142,225 Q 125,235 109,225 Q 101,194 111,158 Z M 190,158 L 165,163 L 156,225 Q 175,235 191,225 Q 201,194 190,158 Z",G("#B78149","#52351F"),P("#422A20",2));
 Path(d,"M 117,163 Q 109,200 119,222 M 183,163 Q 191,199 181,222",null,P("#D6A261",2));
 for(int i=0;i<3;i++)Gold(d,134,182+i*13,3.8);
 Path(d,"M 137,159 L 150,175 L 163,159",null,P("#65452D",2));E(d,150,178,9,11,R("#8EBAC5","#334E76"),P("#CEA35F",2));Gold(d,143,187,2.2);Gold(d,157,187,2.2);
 Path(d,"M 107,218 Q 150,211 193,218 L 191,229 Q 150,225 109,231 Z",G("#D13C40","#731A28"),P("#6E2530",1));
 Path(d,"M 155,224 Q 163,246 158,257 L 176,249 Q 166,236 169,225 Z",G("#E65855","#8F2530"),P("#74252E",1.3));
 Rect(d,105,225,91,9,G("#5E3D29","#2E2420"),P("#271B18",1.5));Rect(d,145,223,20,13,null,P("#E4B66B",3),2);
 // Belt cutlass: a fitted sheath, with the hilt fading out as the sword is drawn.
 if(sword<.99){d.PushOpacity(1-sword);d.PushTransform(new ScaleTransform(.66,.66,193,226));Cutlass(d,193,226,139,false);d.Pop();d.Pop();}
 // head as independent layered 2.5D assembly.
 Rot(d,slow*2+think*6+anger*s*3+joy*s*7+hold*9,150,110);
 Rot(d,-slow*3,84,66);Path(d,"M 75,85 Q 57,53 68,19 Q 98,25 111,55 Z",G("#54454A","#141219"),P("#17141A",2));Path(d,"M 76,60 Q 71,43 74,32 Q 90,41 99,58 Z",G("#775758","#32282F"));d.Pop();
 Rot(d,slow*3,218,66);Path(d,"M 191,55 Q 207,28 235,20 Q 244,56 226,85 Z",G("#57494B","#141219"),P("#17141A",2));Path(d,"M 207,57 Q 221,38 229,33 Q 233,48 225,61 Z",G("#775758","#32282F"));d.Pop();
 // Shaggy mane silhouette.
 Path(d,"M 81,54 Q 146,25 219,54 Q 242,71 240,109 L 251,126 L 238,129 L 250,151 L 234,149 L 239,176 L 224,165 L 225,191 L 207,177 L 195,197 L 184,183 L 168,202 L 153,187 L 140,201 L 124,184 L 109,198 L 98,179 L 81,188 L 85,169 L 66,181 L 72,155 L 56,160 L 65,137 L 50,139 L 66,111 Q 58,74 81,54 Z",R("#55494D","#17151B"),P("#151319",2));
 E(d,150,111,76,61,R("#51464B","#1C1920"));
 // Soft layered fur highlights following contour.
 for(int i=0;i<7;i++){double y=95+i*10;Path(d,string.Format(CultureInfo.InvariantCulture,"M {0},{1} Q {2},{3} {4},{5} M {6},{1} Q {7},{3} {8},{5}",72+i*2,y,63+i*2,y+20,80+i*3,y+34,230-i*2,240-i*2,220-i*3),null,P(i%2==0?"#625359":"#3E343B",1.5));}
 // red bandana and separately swinging knot.
 Path(d,"M 69,62 Q 144,25 232,57 L 236,79 Q 150,53 67,84 Z",G("#F76B66","#A0162A"),P("#7A1725",1.7));
 Path(d,"M 74,65 Q 150,42 225,62 M 74,74 Q 147,50 227,71",null,P("#FF8C7A",2));
 Rot(d,slow*6+hold*9,77,73);Path(d,"M 74,67 Q 48,65 50,83 L 38,135 Q 56,134 68,107 L 68,144 Q 82,130 81,87 Z",G("#E94F4D","#8C1D31"),P("#6F1728",1.5));E(d,75,76,12,10,R("#F67666","#A72031"));d.Pop();
 // Single visible yellow-green eye, subtle gaze and blink.
 double open=1-Math.Max(blink,sleep*.98);double eh=Math.Max(1,13*open-anger*4);
 if(open>.12){E(d,181,106,23,eh,R("#EAF3A2","#A5A63A"),P("#18151A",2));E(d,180+eyeX,106+eyeY,8.5,Math.Max(1,eh*.92),B("#18151C"));E(d,176+eyeX,102+eyeY,2.8,Math.Min(2.8,eh),B("#FFF8CE"));}else Path(d,"M 160,106 Q 181,116 202,106",null,P("#B3AD67",2));
 // eye patch and leather strap.
 Path(d,"M 74,100 Q 120,80 156,91 L 224,83",null,P("#805C45",7));
 Path(d,"M 95,91 Q 123,80 148,96 Q 147,122 124,134 Q 105,136 91,117 Z",G("#C68C4C","#764322"),P("#4A2E21",2));
 Path(d,"M 99,96 Q 123,88 142,98 Q 140,120 122,128 Q 106,129 97,115",null,P("#DDB071",1));
 // angry expressive brow, nose, cheeks and whiskers.
 Rot(d,-anger*10+joy*6,181,91);Path(d,"M 151,87 Q 173,92 205,81 L 203,95 Q 174,103 156,96 Z",G("#3D343B","#151419"),P("#17141A",1));d.Pop();
 Path(d,"M 142,116 Q 150,112 158,116 Q 160,121 153,124 L 150,128 L 147,124 Q 140,121 142,116 Z",R("#FFAE78","#A94430"),P("#632E29",1));
 E(d,132,137,19,12,R("#4E4148","#252027"));E(d,168,137,19,12,R("#4E4148","#252027"));
 for(int i=0;i<3;i++){double y=132+i*6;L(d,131,y,76-i*4,y-8+i*8,P("#897677",1.1));L(d,169,y,225+i*4,y-8+i*8,P("#897677",1.1));}
 double mouth=Math.Max(VoiceMouth*13,joy*(8+4*Math.Abs(s))+anger*5+fish*4);
 if(mouth>1.5){E(d,150,151,15,Math.Max(3,mouth),B("#140F17"),P("#6B4E50",1));if(joy>.3){E(d,150,154+mouth*.25,8,Math.Max(1,mouth*.3),B("#A75B61"));Path(d,"M 140,145 L 145,153 L 149,145 Z M 151,145 L 156,153 L 160,145 Z",B("#E7D5B6"));}}else Path(d,"M 137,151 Q 150,144 163,151",null,P("#A38B81",2));
 // mustache tufts and beard.
 Path(d,"M 147,131 Q 122,126 110,143 Q 125,145 139,140 M 153,131 Q 177,126 190,143 Q 175,145 161,140",null,P("#4F4349",5));
 Path(d,"M 111,156 Q 121,177 133,182 M 138,162 L 145,185 M 162,162 L 155,185 M 188,156 Q 179,178 168,183",null,P("#67545A",2));
 d.Pop();
 // Animated props follow the active scene; paws are drawn over grips.
 if(work>.02){d.PushOpacity(work);Rot(d,move*17,150,220);E(d,150,220,38,38,null,P("#543725",10));E(d,150,220,38,38,null,P("#B77C49",6));for(int i=0;i<8;i++){double a=i*Math.PI/4;L(d,150+10*Math.Cos(a),220+10*Math.Sin(a),150+47*Math.Cos(a),220+47*Math.Sin(a),P("#AD7447",6));}Gold(d,150,220,12);d.Pop();Grip(d,hx,hy+work*move*4,HookHand);Paw(d,rx,ry-work*move*4);d.Pop();}
 if(think>.02){d.PushOpacity(think);Path(d,"M 91,195 Q 150,182 209,195 L 202,241 Q 150,232 98,241 Z",G("#F9DDA4","#C69455"),P("#69462C",2));Path(d,"M 112,215 Q 140,199 157,219 Q 173,232 189,206",null,P("#976A42",2));L(d,180,204,191,215,P("#B43E3D",3));L(d,191,204,180,215,P("#B43E3D",3));Grip(d,107,208,HookHand);Paw(d,194,208);d.Pop();}
 if(search>.02){
 d.PushOpacity(search);
 // Forward-facing lens, centered on the uncovered eye, moving with the head.
 double hxLens=181,hyLens=106;
 Rot(d,slow*2+think*6+anger*s*3+joy*s*7+hold*9,150,110);
 d.PushTransform(new ScaleTransform(.70+.30*search,.70+.30*search,hxLens,hyLens));
 // Visible telescoping barrel behind the circular objective.
 Rect(d,194,95,28,23,G("#F6D28C","#805020"),P("#62401F",1.8),6);
 Rect(d,211,97,8,19,G("#E4AF53","#865022"),P("#70431E",1.4),3);
 E(d,hxLens,hyLens,31,31,R("#FBE097","#99601F"),P("#4A2D1A",2.4));
 E(d,hxLens,hyLens,28,28,null,P("#FFDA77",1.6));
 E(d,hxLens,hyLens,25,25,R("#455C5D","#18272D"),P("#57391F",2));
 d.PushClip(new EllipseGeometry(new Point(hxLens,hyLens),23,23));
 // The iris and pupil are optically enlarged; gaze and blink share the real eye state.
 E(d,hxLens,hyLens,24,24,R("#C9DDD0","#466064"));
 if(open>.12){
 E(d,hxLens,hyLens+1,22.5,Math.Max(1,21*open),R("#F6F5A7","#A4A63C"),P("#403D27",1.5));
 E(d,hxLens+eyeX*1.65,hyLens+eyeY*1.65+1,12.5,Math.Max(1,20*open),R("#344832","#10161B"));
 E(d,hxLens+eyeX*1.65-4,hyLens+eyeY*1.65-7,3.8,Math.Min(3.8,21*open),B("#FDFBE5"));
 }else{Path(d,"M 161,107 Q 181,120 201,107",null,P("#C9CC83",2.6));}
 Path(d,"M 155,92 Q 179,103 207,85 L 207,98 Q 182,109 155,103 Z",G("#514449","#211C23"),P("#211C23",1));
 // Glass sheen and curved reflection stay independent of the pupil.
 E(d,hxLens-11,hyLens-14,6,3,B("#D9FFFFFF"));
 E(d,hxLens-17,hyLens-7,2.4,2.4,B("#BFFFFFFF"));
 Path(d,"M 164,120 Q 180,134 198,119",null,P("#709AB0",1.4));
 d.Pop();
 // Paw on the lower-right rim, not over the eye.
 Paw(d,209,127);
 d.Pop();d.Pop();d.Pop();
 }
 if(sword>.02){d.PushOpacity(sword);Cutlass(d,rx,ry,10+move*7,true);Paw(d,rx,ry);d.Pop();}
 if(fish>.02){d.PushOpacity(fish);Rot(d,move*4,135,182);Path(d,"M 102,182 Q 126,160 151,181 Q 126,202 102,182 L 85,169 L 85,195 Z",G("#B7DBD2","#51868C"),P("#335F66",1.5));E(d,143,179,2.5,2.5,B("#152C35"));Grip(d,133,190,HookHand);d.Pop();d.Pop();}
 if(joy>.1){d.PushOpacity(joy);for(int i=0;i<5;i++){double a=i*1.7+(Reduced?0:T*.6);Gold(d,150+Math.Cos(a)*105,110+Math.Sin(a)*38,5+i%2);}d.Pop();}
 d.Pop();d.Pop();d.Pop();
 if(sleep>.1){d.PushOpacity(sleep);Txt(d,"z Z",226,80+slow*4,23,"#E5C58A");d.Pop();}
 if(anger>.1){d.PushOpacity(anger);Txt(d,"!",249,47,30,"#EF5B54");d.Pop();}
 }
}
public class AftoCompanion {
 System.Drawing.Icon petIcon;
 [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool DestroyIcon(IntPtr hIcon);
 static System.Drawing.Icon MakePetIcon(){
  var a=new AftoArt();a.Reduced=true;a.Pose="idle";a.Step(0);a.Measure(new Size(300,300));a.Arrange(new Rect(0,0,300,300));a.UpdateLayout();
  var im=new RenderTargetBitmap(600,600,192,192,PixelFormats.Pbgra32);var visual=new DrawingVisual();using(var dc=visual.RenderOpen()){a.DrawFrame(dc);}im.Render(visual);
  var crop=new CroppedBitmap(im,new Int32Rect(100,30,400,365));var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(crop));
  using(var stream=new MemoryStream()){png.Save(stream);stream.Position=0;using(var src=new System.Drawing.Bitmap(stream))using(var bmp=new System.Drawing.Bitmap(32,32,System.Drawing.Imaging.PixelFormat.Format32bppArgb)){
   using(var g=System.Drawing.Graphics.FromImage(bmp)){g.Clear(System.Drawing.Color.Transparent);g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;g.DrawImage(src,new System.Drawing.Rectangle(0,0,32,32));}
   IntPtr handle=bmp.GetHicon();try{using(var borrowed=System.Drawing.Icon.FromHandle(handle)){return (System.Drawing.Icon)borrowed.Clone();}}finally{DestroyIcon(handle);}
  }}
 }
 static void ExportGallery(string dir){Directory.CreateDirectory(dir);foreach(string pose in new[]{"idle","helm","think","search","sleep","happy","work","hold","fish","treasure","error","sword"}){var a=new AftoArt();a.Pose=pose; a.HookHand=dir.EndsWith("accessories");a.PegLeg=a.HookHand;a.Reduced=true;a.Measure(new Size(300,300));a.Arrange(new Rect(0,0,300,300));for(int i=0;i<80;i++){a.SceneTime=i*.033;a.Step(i*.033);}a.UpdateLayout();var b=new RenderTargetBitmap(600,600,192,192,PixelFormats.Pbgra32);var visual=new DrawingVisual();using(var dc=visual.RenderOpen()){a.DrawFrame(dc);}b.Render(visual);var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(b));using(var f=File.Create(Path.Combine(dir,pose+".png")))enc.Save(f);}}
 static string Home=AppDomain.CurrentDomain.BaseDirectory;
 readonly string[] voiceFiles={"afto-laugh-001.wav","afto-laugh-002.wav","afto-reaction-001.wav","afto-catchphrase-001.wav"};
 readonly string[] voiceTitles={"خنده افتو ۱","خنده افتو ۲","بابا خشن وحشی...","من نفهمیدم چیم..."};
 readonly double[] voiceSeconds={2.64,1.20,8.5,9};
 MediaPlayer voice; bool voiceEnabled=true,autoVoice=true,voiceActive=false; double voiceStart=0,voiceUntil=0,nextVoice=150; double[] envelope=new double[0]; int lastLaugh=-1;
 static string VoicePath(string name){return Path.Combine(Home,"audio-v05",name);}
 static double[] VoiceEnvelope(string path){
  using(var f=File.OpenRead(path))using(var b=new BinaryReader(f)){
   if(new string(b.ReadChars(4))!="RIFF")throw new Exception("Invalid WAV");b.ReadInt32();if(new string(b.ReadChars(4))!="WAVE")throw new Exception("Invalid WAV");
   int rate=0,channels=0,bits=0,fmt=0;byte[] data=null;
   while(f.Position+8<=f.Length){string tag=new string(b.ReadChars(4));int len=b.ReadInt32();if(len<0||f.Position+len>f.Length)throw new Exception("Invalid WAV chunk");long end=f.Position+len;if(tag=="fmt "&&len>=16){fmt=b.ReadInt16();channels=b.ReadInt16();rate=b.ReadInt32();b.ReadInt32();b.ReadInt16();bits=b.ReadInt16();}else if(tag=="data"){data=b.ReadBytes(len);}f.Position=Math.Min(f.Length,end+(len%2));}
   if(data==null||rate<=0||channels<=0||bits!=16||fmt!=1)throw new Exception("Expected PCM 16-bit WAV");
   int frames=Math.Max(1,rate/30)*channels*2;var values=new System.Collections.Generic.List<double>();
   for(int i=0;i<data.Length;i+=frames){double sum=0;int n=0;for(int j=i;j+1<Math.Min(i+frames,data.Length);j+=2){double a=BitConverter.ToInt16(data,j)/32768.0;sum+=a*a;n++;}if(n>0)values.Add(Math.Min(1,Math.Sqrt(sum/n)*4.5));}return values.ToArray();
  }
 }
 void StopVoice(){if(voice!=null){try{voice.Stop();voice.Close();}catch{}voice=null;}voiceActive=false;art.VoiceMouth=0;envelope=new double[0];}
 void PlayVoice(int index,bool manual){
  if(index<0||index>=voiceFiles.Length||!voiceEnabled||(!manual&&(working||voiceActive||!w.IsVisible||art.Pose=="sleep"||clock.Elapsed.TotalSeconds<nextVoice)))return;
  try{StopVoice();string path=VoicePath(voiceFiles[index]);envelope=VoiceEnvelope(path);voice=new MediaPlayer();voice.Volume=.65;voice.MediaEnded+=(s,e)=>{if(Object.ReferenceEquals(s,voice))StopVoice();};voice.MediaFailed+=(s,e)=>{if(Object.ReferenceEquals(s,voice))StopVoice();};voice.Open(new Uri(path));voice.Play();voiceStart=clock.Elapsed.TotalSeconds;voiceUntil=voiceStart+voiceSeconds[index]+2;voiceActive=true;nextVoice=voiceStart+random.Next(240,420);if(!working){Play("happy",(int)Math.Ceiling(voiceSeconds[index]));label.Text=voiceTitles[index];}}catch{StopVoice();}
 }
 void Laugh(bool manual){int n=lastLaugh==0?1:0;lastLaugh=n;PlayVoice(n,manual);}
 void UpdateVoice(double t){if(voiceActive&&(!w.IsVisible||t>voiceUntil)){StopVoice();}if(voiceActive){try{int pos=(int)(voice.Position.TotalSeconds*30);art.VoiceMouth=pos>=0&&pos<envelope.Length?envelope[pos]:0;}catch{art.VoiceMouth=0;}}if(voiceEnabled&&autoVoice&&auto&&!working&&!voiceActive&&w.IsVisible&&art.Pose=="idle"&&videoWindow==null&&bubble.Visibility!=Visibility.Visible&&t>nextVoice){PlayVoice(random.Next(4)==0?2:random.Next(2),false);nextVoice=t+random.Next(240,420);}}
 Window w,videoWindow; AftoArt art; TextBlock label; Viewbox petBox; Button bubble; bool small=false,showVideos=false; double nextVideo=35,videoUntil=0; DispatcherTimer timer; Forms.NotifyIcon tray; System.Diagnostics.Stopwatch clock=System.Diagnostics.Stopwatch.StartNew(); Random random=new Random(); double next=12,until=0; bool auto=true,closing=false; string last=""; double poll=0; bool working=false; string activeTask="",activity="helm",prevActivity="";double activityStart=0,sceneStart=0; bool preview=false; readonly string[] activities={"helm","think","search"};
 [STAThread] public static void Main(string[] args){try{System.Windows.Media.RenderOptions.ProcessRenderMode=System.Windows.Interop.RenderMode.SoftwareOnly;if(args.Contains("--gallery")){int index=Array.IndexOf(args,"--gallery");if(index+1>=args.Length)throw new ArgumentException("Gallery directory required");ExportGallery(args[index+1]);return;}if(args.Contains("--selftest")){foreach(string name in new[]{"afto-laugh-001.wav","afto-laugh-002.wav","afto-reaction-001.wav","afto-catchphrase-001.wav"}){var path=VoicePath(name);using(var player=new System.Media.SoundPlayer(path)){player.Load();}if(VoiceEnvelope(path).Length<10)throw new Exception("Invalid audio envelope "+name);}using(var icon=MakePetIcon()){using(var b=icon.ToBitmap()){int visible=0;for(int y=0;y<32;y++)for(int x=0;x<32;x++)if(b.GetPixel(x,y).A>100)visible++;if(visible<50)throw new Exception("Invalid tray icon");}}var a=new AftoArt();a.Measure(new Size(300,300));a.Arrange(new Rect(0,0,300,300));foreach(string s in new[]{"idle","helm","think","search","sleep","happy","work","hold","fish","treasure","error","sword"}){a.Pose=s;for(int i=0;i<180;i++){a.SceneTime=i*.035;a.Outcome=i<100?0:i<145?1:-1;a.Step(i*.035);if(i%10==0){a.HookHand=(i/10)%2==1;a.PegLeg=(i/20)%2==1;var b=new RenderTargetBitmap(300,300,96,96,PixelFormats.Pbgra32);var visual=new DrawingVisual();using(var dc=visual.RenderOpen()){a.DrawFrame(dc);}b.Render(visual);}}}File.WriteAllText(Path.Combine(Home,"selftest.txt"),"PASS: 12 procedural poses; normal, success and failure frames; hook and peg combinations; tray icon; 4 original WAVs decoded and envelopes validated");return;}bool own;using(var m=new Mutex(true,"Local\\AftoPet.IndependentCompanion",out own)){if(!own)return;var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};new AftoCompanion().Run();app.Run();}}catch(Exception e){File.WriteAllText(Path.Combine(Home,"selftest-error.txt"),e.ToString());Environment.Exit(1);}}
 void Run(){art=new AftoArt();var root=new StackPanel();petBox=new Viewbox{Child=art,Width=180,Height=180,Cursor=Cursors.Hand};var box=petBox;var surface=new Border{Child=box,Background=new SolidColorBrush(Color.FromArgb(1,0,0,0))};bubble=new Button{Content="☁  ▶",FontSize=18,FontWeight=FontWeights.Bold,Foreground=Brushes.DarkSlateGray,Background=Brushes.WhiteSmoke,BorderBrush=Brushes.Goldenrod,BorderThickness=new Thickness(1.5),Width=80,Height=32,HorizontalAlignment=HorizontalAlignment.Center,ToolTip="ویدئوهای افتو",Visibility=Visibility.Hidden,Cursor=Cursors.Hand};bubble.Click+=(s,e)=>OpenVideos();root.Children.Add(new Border{Height=38,Child=bubble});root.Children.Add(surface);label=new TextBlock{Text="افتو",FontSize=13,Foreground=Brushes.Goldenrod,Background=Brushes.Transparent,TextAlignment=TextAlignment.Center,HorizontalAlignment=HorizontalAlignment.Center};root.Children.Add(label);w=new Window{Title="Afto Companion",Width=190,Height=241,WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,AllowsTransparency=true,Background=Brushes.Transparent,ShowInTaskbar=false,Topmost=true,ShowActivated=false,Content=root};var area=SystemParameters.WorkArea;w.Left=area.Right-410;w.Top=area.Bottom-253;try{var p=File.ReadAllText(Path.Combine(Home,"position.txt")).Split(',');w.Left=Math.Max(area.Left,Math.Min(area.Right-w.Width,double.Parse(p[0],CultureInfo.InvariantCulture)));w.Top=Math.Max(area.Top,Math.Min(area.Bottom-w.Height,double.Parse(p[1],CultureInfo.InvariantCulture)));}catch{}
 LoadPrefs();ApplySize(false);
 Point down=new Point();bool pressed=false;surface.MouseLeftButtonDown+=(s,e)=>{down=e.GetPosition(surface);pressed=true;surface.CaptureMouse();};surface.MouseMove+=(s,e)=>{if(pressed&&e.LeftButton==MouseButtonState.Pressed&&(e.GetPosition(surface)-down).Length>5){pressed=false;surface.ReleaseMouseCapture();Play("hold",0);art.DragAngle=-13;try{w.DragMove();}catch{}art.DragAngle=0;Save();Play("happy",2);}};surface.MouseLeftButtonUp+=(s,e)=>{if(pressed){pressed=false;surface.ReleaseMouseCapture();Play("happy",3);if(autoVoice&&!working)Laugh(false);}};
 var menu=new ContextMenu();var sizes=new MenuItem{Header="اندازه"};var largeItem=new MenuItem{Header="بزرگ",IsCheckable=true,IsChecked=!small};var smallItem=new MenuItem{Header="کوچک",IsCheckable=true,IsChecked=small};largeItem.Click+=(s,e)=>{small=false;largeItem.IsChecked=true;smallItem.IsChecked=false;ApplySize(true);SavePrefs();};smallItem.Click+=(s,e)=>{small=true;smallItem.IsChecked=true;largeItem.IsChecked=false;ApplySize(true);SavePrefs();};sizes.Items.Add(largeItem);sizes.Items.Add(smallItem);menu.Items.Add(sizes);
 var options=new MenuItem{Header="ظاهر اختیاری"};var hook=new MenuItem{Header="دست قلابی",IsCheckable=true,IsChecked=art.HookHand};hook.Click+=(s,e)=>{art.HookHand=hook.IsChecked;SavePrefs();art.InvalidateVisual();};var peg=new MenuItem{Header="پای مصنوعی چوبی",IsCheckable=true,IsChecked=art.PegLeg};peg.Click+=(s,e)=>{art.PegLeg=peg.IsChecked;SavePrefs();art.InvalidateVisual();};options.Items.Add(hook);options.Items.Add(peg);menu.Items.Add(options);var audioMenu=new MenuItem{Header="صدای افتو 🔊"};var soundToggle=new MenuItem{Header="فعال بودن صدا",IsCheckable=true,IsChecked=voiceEnabled};soundToggle.Click+=(s,e)=>{voiceEnabled=soundToggle.IsChecked;if(!voiceEnabled)StopVoice();SavePrefs();};audioMenu.Items.Add(soundToggle);var autoSound=new MenuItem{Header="صدای خودکار گهگاه",IsCheckable=true,IsChecked=autoVoice};autoSound.Click+=(s,e)=>{autoVoice=autoSound.IsChecked;nextVoice=clock.Elapsed.TotalSeconds+150;SavePrefs();};audioMenu.Items.Add(autoSound);audioMenu.Items.Add(new Separator());for(int i=0;i<voiceTitles.Length;i++){int index=i;AddSub(audioMenu,"▶ "+voiceTitles[index],()=>PlayVoice(index,true));}AddSub(audioMenu,"توقف صدا",StopVoice);menu.Items.Add(audioMenu);var vb=new MenuItem{Header="ابر ویدئوی خودکار",IsCheckable=true,IsChecked=showVideos};vb.Click+=(s,e)=>{showVideos=false;SavePrefs();if(!showVideos)bubble.Visibility=Visibility.Hidden;else nextVideo=clock.Elapsed.TotalSeconds+5;};vb.IsEnabled=false;menu.Items.Add(new Separator());Add(menu,"هدایت کشتی",()=>Play("helm",12));Add(menu,"نقشه گنج",()=>Play("think",12));Add(menu,"دوربین دریایی",()=>Play("search",12));Add(menu,"ماهی خوردن",()=>Play("fish",8));Add(menu,"شمشیر ناخدا",()=>Play("sword",9));Add(menu,"گنج!",()=>Play("treasure",8));Add(menu,"عصبانیت",()=>Play("error",5));Add(menu,"خواب",()=>Play("sleep",20));Add(menu,"بیدار شو",()=>Play("idle",0));var toggle=new MenuItem{Header="حرکت‌های خودکار",IsCheckable=true,IsChecked=true};toggle.Click+=(s,e)=>auto=toggle.IsChecked;menu.Items.Add(toggle);Add(menu,"پنهان کردن",()=>w.Hide());Add(menu,"خروج",Exit);root.ContextMenu=menu;var tm=new Forms.ContextMenuStrip();tm.Items.Add("Show Afto",null,(s,e)=>w.Show());tm.Items.Add("Hide Afto",null,(s,e)=>w.Hide());tm.Items.Add("Laugh",null,(s,e)=>Laugh(true));tm.Items.Add("Stop voice",null,(s,e)=>StopVoice());tm.Items.Add("Exit Afto",null,(s,e)=>Exit());petIcon=MakePetIcon();tray=new Forms.NotifyIcon{Icon=petIcon,Text="Afto 0.5 Preview",Visible=true,ContextMenuStrip=tm};tray.DoubleClick+=(s,e)=>{if(w.IsVisible)w.Hide();else w.Show();};w.Closing+=(s,e)=>{if(!closing){e.Cancel=true;w.Hide();}};timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(33)};timer.Tick+=(s,e)=>Tick();w.Show();timer.Start();File.WriteAllText(Path.Combine(Home,"ready.txt"),DateTime.UtcNow.ToString("o"));File.WriteAllText(Path.Combine(Home,"ready-pid.txt"),System.Diagnostics.Process.GetCurrentProcess().Id.ToString(CultureInfo.InvariantCulture));}
 void LoadPrefs(){try{var p=File.ReadAllText(Path.Combine(Home,"afto-prefs.txt")).Split(',');if(p.Length>=4){small=p[0]=="1";art.HookHand=p[1]=="1";art.PegLeg=p[2]=="1";showVideos=false;if(p.Length>=6){voiceEnabled=p[4]=="1";autoVoice=p[5]=="1";}}}catch{}}
 void SavePrefs(){try{File.WriteAllText(Path.Combine(Home,"afto-prefs.txt"),(small?"1":"0")+","+(art.HookHand?"1":"0")+","+(art.PegLeg?"1":"0")+","+(showVideos?"1":"0")+","+(voiceEnabled?"1":"0")+","+(autoVoice?"1":"0"));}catch{}}
 void ApplySize(bool keepFeet){double bottom=w.Top+w.Height,right=w.Left+w.Width;double size=small?132:180;petBox.Width=size;petBox.Height=size;w.Width=size+10;w.Height=size+61;label.FontSize=small?11:13;var a=SystemParameters.WorkArea;if(keepFeet){w.Top=bottom-w.Height;w.Left=right-w.Width;}w.Top=Math.Max(a.Top,Math.Min(a.Bottom-w.Height,w.Top));w.Left=Math.Max(a.Left,Math.Min(a.Right-w.Width,w.Left));if(keepFeet)Save();}
 static readonly string[,] Clips={
 {"معرفی افتو — قسمت اول","https://t.me/filmnetofficial/9182","فیلم‌نت"},
 {"افتو، دزد دریایی — قسمت دوم","https://www.youtube.com/watch?v=8FDzKqmt82U","YouTube"},
 {"افتو، افتو — قسمت ششم","https://t.me/filmnetofficial/9438","فیلم‌نت"},
 {"جرئت یا حقیقت — قسمت ۱۰.۵","https://t.me/filmnetofficial/9596","فیلم‌نت"},
 {"ویدئوی معرفی عروسک افتو","https://namnak.com/karnaval-rambod-javan-doll.p108137","نمناک"}
 };
 void OpenVideos(){if(!showVideos)return;bubble.Visibility=Visibility.Hidden;videoUntil=0;nextVideo=clock.Elapsed.TotalSeconds+random.Next(240,420);if(videoWindow!=null){videoWindow.Activate();return;}var panel=new StackPanel{Margin=new Thickness(18),FlowDirection=FlowDirection.RightToLeft};panel.Children.Add(new TextBlock{Text="ویدئوهای افتو",FontSize=21,FontWeight=FontWeights.Bold,Foreground=Brushes.DarkSlateGray,Margin=new Thickness(0,0,0,12)});panel.Children.Add(new TextBlock{Text="برای پخش، روی ویدئو کلیک کن.",Margin=new Thickness(0,0,0,10)});for(int i=0;i<Clips.GetLength(0);i++){string url=Clips[i,1];var btn=new Button{Content="▶  "+Clips[i,0]+"  |  "+Clips[i,2],Padding=new Thickness(8),Margin=new Thickness(0,4,0,4),HorizontalContentAlignment=HorizontalAlignment.Right};btn.Click+=(s,e)=>{try{System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url){UseShellExecute=true});}catch{MessageBox.Show("مرورگر باز نشد.");}};panel.Children.Add(btn);}videoWindow=new Window{Title="ویدئوهای افتو",Width=390,SizeToContent=SizeToContent.Height,WindowStartupLocation=WindowStartupLocation.CenterScreen,ResizeMode=ResizeMode.NoResize,Content=panel,ShowInTaskbar=true};videoWindow.Closed+=(s,e)=>videoWindow=null;videoWindow.Show();videoWindow.Activate();}
 void AddSub(MenuItem m,string title,Action a){var x=new MenuItem{Header=title};x.Click+=(s,e)=>a();m.Items.Add(x);}void Add(ContextMenu m,string title,Action a){var x=new MenuItem{Header=title};x.Click+=(s,e)=>a();m.Items.Add(x);}void Save(){File.WriteAllText(Path.Combine(Home,"position.txt"),w.Left.ToString(CultureInfo.InvariantCulture)+","+w.Top.ToString(CultureInfo.InvariantCulture));}void Exit(){closing=true;StopVoice();timer.Stop();if(videoWindow!=null)videoWindow.Close();SavePrefs();tray.Dispose();if(petIcon!=null)petIcon.Dispose();Save();w.Close();Application.Current.Shutdown();}
 string ActivityLabel(string p){return p=="helm"?"سکان دست ناخداست":p=="think"?"نقشه را بررسی می‌کنم":p=="search"?"جست‌وجوی گنج":p=="sword"?"شمشیر ناخدا!":p=="fish"?"ماهی!":p=="sleep"?"خواب ناخدا":p=="treasure"?"غنیمت!":p=="error"?"کشتی به گل نشست!":"افتو";}
 void Play(string p,int seconds){art.Pose=p;art.Outcome=0;art.Pause=false;sceneStart=clock.Elapsed.TotalSeconds;until=seconds>0?sceneStart+seconds:0;preview=seconds>0;next=sceneStart+seconds+random.Next(14,30);label.Text=p=="happy"?"درود، ملوان!":ActivityLabel(p);}
 void Begin(string task){if(working&&activeTask==task)return;activeTask=task;StopVoice();working=true;var pool=activities.Where(x=>x!=prevActivity).ToArray();activity=pool[random.Next(pool.Length)];prevActivity=activity;activityStart=clock.Elapsed.TotalSeconds;Play(activity,0);}
 void Finish(bool ok){working=false;Play(activity,0);art.Outcome=ok?1:-1;label.Text=ok?"غنیمت با ناخداست!":"کشتی به گل نشست!";until=clock.Elapsed.TotalSeconds+4;}
 void Tick(){double t=clock.Elapsed.TotalSeconds;UpdateVoice(t);if(bubble.Visibility==Visibility.Visible&&(!showVideos||working||art.Pose!="idle"||t>videoUntil)){bubble.Visibility=Visibility.Hidden;nextVideo=t+random.Next(240,420);}if(showVideos&&!working&&art.Pose=="idle"&&videoWindow==null&&t>nextVideo&&bubble.Visibility!=Visibility.Visible){bubble.Visibility=Visibility.Visible;videoUntil=t+16;}if(t>poll){poll=t+.8;Poll();}if(until>0&&t>until)Play(working?activity:"idle",0);if(auto&&!working&&art.Pose=="idle"&&t>next&&bubble.Visibility!=Visibility.Visible){var choices=new[]{"fish","treasure","sleep","sword"};Play(choices[random.Next(choices.Length)],random.Next(7,12));}art.SceneTime=Math.Max(0,t-sceneStart);art.Intense=working&&t-activityStart>8;try{var cursor=Forms.Cursor.Position;var p=w.PointFromScreen(new Point(cursor.X,cursor.Y));art.Gaze((p.X-w.Width/2)*.035,(p.Y-65)*.025);}catch{}art.Step(t);}
 static string Field(System.Collections.Generic.Dictionary<string,object> d,string key){object v;return d.TryGetValue(key,out v)?Convert.ToString(v):"";}
 void Poll(){try{var baseDir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Ragna");try{var settings=File.ReadAllText(Path.Combine(baseDir,"Pet","settings.json"));art.Reduced=!SystemParameters.ClientAreaAnimation||System.Text.RegularExpressions.Regex.IsMatch(settings,@"\x22reducedMotion\x22\s*:\s*true",System.Text.RegularExpressions.RegexOptions.IgnoreCase);}catch{art.Reduced=!SystemParameters.ClientAreaAnimation;}
 var ser=new System.Web.Script.Serialization.JavaScriptSerializer();
 var open=new System.Collections.Generic.Dictionary<string,DateTime>();var terminal=new System.Collections.Generic.Dictionary<string,string>();string latest=null;
 using(var f=new FileStream(Path.Combine(baseDir,"Agent","events.jsonl"),FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete)){f.Seek(Math.Max(0,f.Length-256000),SeekOrigin.Begin);using(var r=new StreamReader(f)){if(f.Position>0)r.ReadLine();string l;while((l=r.ReadLine())!=null){try{var j=ser.Deserialize<System.Collections.Generic.Dictionary<string,object>>(l);string type=Field(j,"type"),task=Field(j,"taskId");DateTime stamp;if(!DateTime.TryParse(Field(j,"ts"),out stamp))continue;stamp=stamp.ToUniversalTime();if(task==""||stamp<DateTime.UtcNow.AddHours(-2))continue;if(type=="task_started"){open[task]=stamp;terminal.Remove(task);}else if(type=="task_succeeded"||type=="task_failed"){open.Remove(task);terminal[task]=type;}else continue;latest=l;}catch{}}}}
 if(latest==null)return;last=latest; if(!working&&art.Outcome!=0&&clock.Elapsed.TotalSeconds<until)return;
 if(working&&open.ContainsKey(activeTask))return;
 if(working&&terminal.ContainsKey(activeTask)){Finish(terminal[activeTask]=="task_succeeded");return;}
 if(open.Count>0){string candidate=open.OrderByDescending(x=>x.Value).First().Key;Begin(candidate);return;}
 if(working){working=false;Play("idle",0);}
 }catch{}}
}
