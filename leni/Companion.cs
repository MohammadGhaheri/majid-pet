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

// Original procedural 2.5D vector puppet; no raster sprites.
public class LeniArt:FrameworkElement {
 public string Pose="idle"; public double T; public bool Reduced; public double DragAngle;
 Color outfit=C("#EC73A6"),bowColor=C("#F06BA4");
 static Color Blend(Color a,Color b,double w){return Color.FromRgb((byte)Math.Round(Mix(a.R,b.R,w)),(byte)Math.Round(Mix(a.G,b.G,w)),(byte)Math.Round(Mix(a.B,b.B,w)));}
 string Shade(Color c,double amount){return (amount>=0?Blend(c,Colors.White,amount):Blend(c,Color.FromRgb(75,35,75),-amount)).ToString();}
 string Cloth(double a){return Shade(outfit,a);} string Bow(double a){return Shade(bowColor,a);}
 public int Outcome; public double SceneTime; public bool Pause; public bool Intense;
 double story,craft,basket; double dance,ice,cello,dress,sleep,happy,work,hold; double blinkAt=3.5,blink;
 public LeniArt(){Width=300;Height=300;IsHitTestVisible=false;}
 static double Mix(double a,double b,double w){return a+(b-a)*w;}
 public void Step(double t){T=t;string main="#EC73A6",clip="#F06BA4";switch(Pose){case "happy":main="#F2B84A";clip="#F8CA48";break;case "dance":main="#EA65AC";clip="#A76CE1";break;case "ice":main="#72CEB7";clip="#F5A8C7";break;case "cello":main="#A984D9";clip="#9361C8";break;case "dress":main="#EE79AC";clip="#65BDF0";break;case "work":case "story":main="#65A6DE";clip="#4F9BDB";break;case "craft":main="#67CDB2";clip="#F5BA58";break;case "basket":main="#ED835F";clip="#EAAC4C";break;case "sleep":main="#B2A6E5";clip="#9CCDEF";break;case "hold":main="#F3B278";clip="#F2A44A";break;}if(Outcome==1){clip="#65C889";}else if(Outcome==-1){clip="#DB747E";}outfit=Blend(outfit,C(main),.14);bowColor=Blend(bowColor,C(clip),.14);story=Mix(story,Pose=="story"?1:0,.15);craft=Mix(craft,Pose=="craft"?1:0,.15);basket=Mix(basket,Pose=="basket"?1:0,.15);dance=Mix(dance,Pose=="dance"?1:0,.15);ice=Mix(ice,Pose=="ice"?1:0,.15);cello=Mix(cello,Pose=="cello"?1:0,.15);dress=Mix(dress,Pose=="dress"?1:0,.15);sleep=Mix(sleep,Pose=="sleep"?1:0,.12);happy=Mix(happy,Pose=="happy"?1:0,.2);work=Mix(work,Pose=="work"?1:0,.15);hold=Mix(hold,Pose=="hold"?1:0,.2); if(t>blinkAt+.19)blinkAt=t+3.2+Math.Sin(t)*.9; blink=Math.Max(0,1-Math.Abs(t-blinkAt)/.12);InvalidateVisual();}
 static Color C(string x){return (Color)ColorConverter.ConvertFromString(x);}
 static SolidColorBrush B(string x){return new SolidColorBrush(C(x));}
 static Brush G(string a,string b){return new LinearGradientBrush(C(a),C(b),new Point(.2,0),new Point(.85,1));}
 static Brush R(string a,string b){return new RadialGradientBrush(C(a),C(b)){GradientOrigin=new Point(.3,.25),Center=new Point(.45,.45),RadiusX=.8,RadiusY=.8};}
 static Pen P(string c,double width){return new Pen(B(c),width){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round,LineJoin=PenLineJoin.Round};}
 static void E(DrawingContext d,double x,double y,double rx,double ry,Brush b,Pen p=null){d.DrawEllipse(b,p,new Point(x,y),rx,ry);}
 static void Path(DrawingContext d,string data,Brush b,Pen p=null){d.DrawGeometry(b,p,Geometry.Parse(data));}
 static void Line(DrawingContext d,double x,double y,double x2,double y2,Pen p){d.DrawLine(p,new Point(x,y),new Point(x2,y2));}
 static void Text(DrawingContext d,string s,double x,double y,double n,string c){d.DrawText(new FormattedText(s,CultureInfo.InvariantCulture,FlowDirection.LeftToRight,new Typeface("Segoe UI"),n,B(c),1.0),new Point(x,y));}
 static void Rot(DrawingContext d,double a,double x,double y){d.PushTransform(new RotateTransform(a,x,y));}
 static void Star(DrawingContext d,double x,double y,double r,string color){var g=new StreamGeometry();using(var c=g.Open()){for(int i=0;i<10;i++){double a=-Math.PI/2+i*Math.PI/5,rr=i%2==0?r:r*.43;Point p=new Point(x+rr*Math.Cos(a),y+rr*Math.Sin(a));if(i==0)c.BeginFigure(p,true,true);else c.LineTo(p,true,false);}}d.DrawGeometry(B(color),null,g);}
 protected override void OnRender(DrawingContext d){base.OnRender(d);double s=Reduced?0:Math.Sin(T*5.8),slow=Reduced?0:Math.Sin(T*2.1); double lift=dance*7*Math.Abs(s)+happy*4*Math.Abs(s); double lean=dance*s*7-sleep*68+hold*DragAngle;double desk=Math.Max(story,craft), seated=Math.Max(cello,desk);double sit=seated*26; E(d,150,274,55-lift+sleep*60,6,B("#200C1830"));if(sleep>.01){d.PushOpacity(sleep);DrawBeanbag(d);d.Pop();}d.PushTransform(new TranslateTransform(sleep*28-basket*25,-lift+sit*.35+sleep*3));d.PushTransform(new ScaleTransform(1-sleep*.14,1-sleep*.14,150,213));Rot(d,lean,150,213);
 if(seated>.015){d.PushOpacity(seated);Line(d,117,220,110,263,P("#774D3F",6));Line(d,183,220,190,263,P("#774D3F",6));Line(d,120,249,181,249,P("#946351",4));d.DrawRoundedRectangle(G("#FBAACB","#B84E7C"),P("#8D4267",1.3),new Rect(106,211,88,13),5,5);d.Pop();}
 // Long wavy hair, articulated behind the head. 
 Rot(d,slow*3+dance*s*5,150,62);Path(d,"M 110,59 C 86,55 75,85 83,116 C 92,145 63,158 78,183 C 88,199 70,210 91,219 C 109,223 118,201 108,184 C 101,170 122,150 115,132 L 184,132 C 177,155 204,170 193,188 C 179,214 211,231 224,208 C 239,186 216,173 225,151 C 241,119 216,105 220,80 C 213,55 190,49 150,47 Z",G("#E8B36B","#87512C"),P("#754425",2));Path(d,"M 98,83 C 84,123 113,131 91,165 C 79,188 108,196 94,210 M 205,75 C 224,110 198,134 211,159 C 228,184 194,193 213,209",null,P("#F9D38C",3));Path(d,"M 91,99 C 91,124 99,132 94,150 M 217,100 C 210,121 214,131 216,142",null,P("#B9773B",2));d.Pop();
 Rot(d,-10+slow*4+dance*s*12+hold*12,183,63);d.PushOpacity(0);Path(d,"M 176,48 C 207,18 245,41 237,77 C 234,96 220,105 231,126 C 241,146 221,162 207,145 C 193,129 202,114 188,100 C 170,87 162,67 176,48 Z",G("#E1A050","#885025"),P("#875025",1.6));Path(d,"M 200,45 C 223,43 229,66 215,88 C 208,101 220,120 215,134",null,P("#F5CA83",3));d.Pop();d.Pop();
 // Legs, socks, shoes; separate hip rotations.
 d.PushOpacity(1-seated);Leg(d,132,212,-4+dance*s*26+hold*13+sleep*9,true);Leg(d,166,212,4-dance*s*26-hold*13+sleep*16,false);d.Pop();
 if(seated>.015){d.PushOpacity(seated);SeatedLeg(d,132,212,-1);SeatedLeg(d,168,212,1);d.Pop();}
 // Torso and skirt are dimensional vector shapes.
 Path(d,"M 126,143 Q 150,133 174,143 L 176,192 Q 150,200 124,192 Z",G(Cloth(0.87),Cloth(0.66)),P(Cloth(-0.35),1.6));Path(d,"M 126,143 Q 116,150 121,184 L 136,183 L 136,146 Z M 174,143 Q 184,150 179,184 L 164,183 L 164,146 Z",G(Cloth(0.3),Cloth(-0.22)),P(Cloth(-0.32),1.4));Path(d,"M 150,151 Q 130,140 137,156 Q 140,163 150,155 Q 161,164 165,156 Q 171,140 150,151 Z",G(Cloth(0.38),Cloth(-0.24)),P(Cloth(-0.36),1));E(d,150,154,3,4,B("#F9CA77"));
 double spread=dress*30,edgeY=222-dress*12;double leftEdge=96-spread,rightEdge=204+spread;double skirtAngle=dress*s*5+dance*s*4;
 Rot(d,skirtAngle,150,190);
 d.PushOpacity(1-basket);DrawSkirt(d,leftEdge,rightEdge,edgeY,Math.Max(dress,dance*.95));d.Pop();if(basket>.01){d.PushOpacity(basket);Path(d,"M 125,187 L 175,187 L 181,220 L 154,220 L 150,207 L 146,220 L 119,220 Z",G(Cloth(.25),Cloth(-.25)),P(Cloth(-.4),1.5));Line(d,127,190,173,190,P("#FFF5EA",4));Line(d,124,201,122,216,P("#FFFFFF",2));Line(d,176,201,178,216,P("#FFFFFF",2));d.Pop();}
 d.Pop();
 double reach=Reduced?0.9:(0.5+0.5*Math.Sin(T*2.7));reach=reach*reach*(3-2*reach);double lick=ice*reach;double hx=Mix(121,137,reach),hy=Mix(174,151,reach); // hand and cone share one anchor
 // Arms with individual shoulder/elbow joint angles.
 d.PushOpacity((1-ice)*(1-cello)*(1-dress)*(1-desk)*(1-basket));Arm(d,119,151,true,-12+dance*(50+s*20)+happy*28+hold*62-sleep*12,-8+work*20-sleep*20);d.Pop();d.PushOpacity((1-cello)*(1-dress)*(1-desk)*(1-basket));Arm(d,181,151,false,12-dance*(52-s*20)-happy*26-hold*62+sleep*14,8-work*20+sleep*30);d.Pop();
 if(dress>.015){d.PushOpacity(dress);var sw=new RotateTransform(skirtAngle,150,190);Point lh=sw.Transform(new Point(leftEdge+4,edgeY-4)),rh=sw.Transform(new Point(rightEdge-4,edgeY-4));JointArm(d,119,151,108-dress*16,178,lh.X,lh.Y);JointArm(d,181,151,192+dress*16,178,rh.X,rh.Y);E(d,lh.X,lh.Y,6,6,G("#FFE9D2","#E0A286"),P("#C18A6D",.8));E(d,rh.X,rh.Y,6,6,G("#FFE9D2","#E0A286"),P("#C18A6D",.8));d.Pop();}
 // Neck, hair cap and face. Head, facial features and fringe rotate together.
 E(d,150,141,12,14,G("#FFE6D0","#D99071"));Rot(d,slow*2+dance*s*4+sleep*10+ice*7+hold*9,150,120);
 Path(d,"M 101,100 C 91,56 117,34 151,36 C 188,33 208,61 204,99 L 198,128 Q 184,148 150,143 Q 110,145 101,100 Z",G("#E9B369","#8F552E"),P("#86532F",1.5));E(d,105,103,10,12,G("#FFE6CF","#D79378"));E(d,195,103,10,12,G("#FFE6CF","#D79378"));E(d,150,96,42,49,R("#FFF4E6","#E6A987"),P("#B97556",1.2));
 Path(d,"M 106,91 C 99,54 123,39 149,39 C 174,36 198,53 196,87 Q 183,72 173,60 Q 160,83 125,86 Q 116,93 106,91 Z",G("#F2C37F","#A36232"),P("#97572D",1.4));Path(d,"M 110,72 Q 120,45 151,45 Q 135,61 120,70 M 158,46 Q 181,47 191,70",null,P("#FBE0A4",3));
 // Bow and clips.
 Rot(d,12+slow*2,184,52);Path(d,"M 183,51 C 146,12 145,53 177,57 L 164,72 L 183,63 L 198,75 L 191,58 C 231,55 220,15 188,49 Z",G(Bow(0.48),Bow(-0.22)),P(Bow(-0.35),1.5));E(d,185,53,6,7,G(Bow(0.6),Bow(-0.2)),P(Bow(-0.4),1));d.Pop();Line(d,111,78,122,75,P(Bow(0.12),3));Line(d,112,83,123,80,P(Bow(0.12),3));
 // Eyebrows, eyes with independent blink and eyelids, blush, mouth.
 double shut=Math.Max(blink,sleep*.99);double eyeH=10*(1-shut)+.8;Path(d,"M 122,88 Q 130,84 139,88 M 161,88 Q 170,84 178,88",null,P("#9B633D",2));foreach(int x in new[]{130,170}){if(shut>.87){Path(d,"M "+(x-8)+",101 Q "+x+",106 "+(x+8)+",101",null,P("#613D35",2));}else{E(d,x,101,10,eyeH,B("#FFF9F4"),P("#65463B",1.3));E(d,x+ice*(-2),102,7,Math.Max(1,eyeH-1),R("#B17A45","#563023"));E(d,x-2,98,2.8,Math.Max(.8,2.5*(1-shut)),B("#FFFFFF"));E(d,x+3,105,1.3,1.3,B("#FFF5CF"));Line(d,x-8,96,x-12,92,P("#65463B",1.6));}}
 E(d,119,115,8,3.7,B("#60E98191"));E(d,181,115,8,3.7,B("#60E98191"));Path(d,"M 148,110 Q 153,111 151,114",null,P("#CD9074",1.2));if(sleep>.5){E(d,150,125,3,4,B("#A75D60"));}else if(lick>.72){E(d,150,125,5,4,B("#7F3A48"));E(d,145,126,5,2.4,B("#F68F9D"));}else if(dance+happy+ice>.35){Path(d,"M 141,121 Q 150,126 159,121 Q 157,133 150,134 Q 143,132 141,121 Z",B("#7F3A48"));E(d,150,131,4,2,B("#F68F9D"));}else{Path(d,"M 142,123 Q 150,130 158,123",null,P("#A84B59",2));}d.Pop();
 // Cello: seated posture, fingerboard and bow hand constrained to the instrument.
 if(cello>.015){d.PushOpacity(cello);double ct=SceneTime*(Intense?1.45:1);double stroke=Reduced||Pause||Outcome!=0?0:Math.Sin(ct*2.35);double fing=Reduced||Pause||Outcome!=0?0:Math.Sin(ct*3.1)*3;var tilt=new RotateTransform(15,150,231);Point grip=tilt.Transform(new Point(150,151+fing));Point contact=tilt.Transform(new Point(150,211));double bx=contact.X-50+stroke*22,by=contact.Y+4-stroke*1.5;
 JointArm(d,119,151,95,183,bx,by);JointArm(d,181,151,191,173,grip.X,grip.Y);
 d.PushTransform(tilt);
 Path(d,"M 143,181 C 121,172 114,187 126,200 L 133,205 C 120,211 109,213 110,230 C 111,247 127,254 150,254 C 173,254 189,247 190,230 C 191,213 180,211 167,205 L 174,200 C 186,187 179,172 157,181 Z",G("#F8B36D","#9F4927"),P("#663921",2));
 Path(d,"M 143,185 C 126,179 122,188 132,199 M 120,226 Q 120,245 148,248 M 180,226 Q 180,245 154,248",null,P("#F5C185",1.4));
 Path(d,"M 146,132 L 154,132 L 157,209 L 143,209 Z",G("#634331","#322620"),P("#4A3226",.8));Path(d,"M 146,136 L 144,125 C 136,123 136,114 144,112 C 153,108 162,115 158,123 L 155,136 Z",G("#98613E","#53301E"),P("#563320",1));for(int i=0;i<4;i++){double yy=120+i*4;Line(d,145,yy,156,yy,P("#4D2B21",1.5));E(d,i%2==0?141:159,yy,3.8,2.4,G("#80513A","#41271D"),P("#41271D",.6));}
 Path(d,"M 136,218 Q 150,213 164,218 L 163,221 Q 150,217 137,221 Z",G("#FFD79A","#BA8548"));Path(d,"M 145,235 L 155,235 L 160,249 L 140,249 Z",G("#634331","#322620"));
 for(int i=0;i<4;i++)Line(d,147+i*2,133,147+i*2,241,P("#F5E2C4",.65));
 Path(d,"M 135,203 Q 127,209 132,219 M 165,203 Q 173,209 168,219",null,P("#613321",1.8));Line(d,150,254,150,265,P("#755948",2));d.Pop();
 // Bow hair crosses the four strings at a fixed contact point; frog and hand travel together.
 double slope=-.055;double tipX=bx+113,tipY=by+slope*113;Line(d,bx-5,by-3,tipX,tipY-3,P("#79462C",2.4));Line(d,bx,by,tipX,tipY,P("#FFF0D7",1.3));Line(d,tipX,tipY-3,tipX,tipY,P("#79462C",1.3));d.DrawRoundedRectangle(B("#49332B"),null,new Rect(bx-5,by-4,9,5),1,1);
 E(d,bx,by,6,5,G("#FFE9D2","#E0A286"),P("#C18A6D",.8));Line(d,bx-3,by-1,bx+2,by-1,P("#C18A6D",.7));
 E(d,grip.X+3,grip.Y,5,7,G("#FFE9D2","#E0A286"),P("#C18A6D",.8));for(int i=0;i<3;i++)Line(d,grip.X-3,grip.Y-4+i*3,grip.X+3,grip.Y-3+i*3,P("#E5AA8C",1.7));d.Pop();}


 if(story>.015){d.PushOpacity(story);DrawDesk(d,false);d.Pop();}
 if(craft>.015){d.PushOpacity(craft);DrawDesk(d,true);d.Pop();}
 if(basket>.015){d.PushOpacity(basket);DrawBasket(d);d.Pop();}
 // Render the reaching arm in front of the torso and cone in front of the face.
 if(ice>.015){d.PushOpacity(ice);double ex=Mix(109,108,reach),ey=Mix(187,178,reach);
 Line(d,119,153,ex,ey,P(Cloth(-0.35),17));Line(d,119,153,ex,ey,P(Cloth(0.25),14));Line(d,ex,ey,hx,hy,P("#C18A6D",12));Line(d,ex,ey,hx,hy,P("#F7C5A7",10));
 d.PushTransform(new TranslateTransform(hx,hy));Path(d,"M -10,-19 L 10,-19 L 0,10 Z",G("#F9CD8C","#B97638"),P("#AF763D",1));Path(d,"M -7,-13 L 5,-3 M -3,-17 L 7,-8 M 7,-15 L -3,-5",null,P("#CF9656",.8));E(d,0,-23,10.5,10,R("#FFF0F4","#E87DA5"),P("#D36C98",.8));E(d,3,-32,2.6,2.6,B("#E94C75"));E(d,-1,0,6.5,5.5,G("#FFE9D2","#E0A286"),P("#C18A6D",.8));Line(d,-3,-1,2,-1,P("#CA9477",.7));d.Pop();d.Pop();}
 d.Pop();d.Pop();d.Pop();
 if(sleep>.1){d.PushOpacity(sleep);Path(d,"M 30,125 Q 16,118 25,108 Q 21,96 35,94 Q 40,81 54,88 Q 67,81 76,93 Q 90,93 90,106 Q 97,119 82,125 Q 58,131 30,125 Z",G("#FFFFFF","#E9E0FB"),P("#BFA8DE",1));E(d,55,137,5,4,B("#F2E9FC"),P("#BFA8DE",.7));E(d,64,145,3,2.5,B("#F2E9FC"));Text(d,"z Z",42,96+slow*2,16,"#9D75C5");Star(d,76,108,5,"#F5CB6D");d.Pop();}if(dance+cello>.1){d.PushOpacity(Math.Min(1,dance+cello));Text(d,"♫",226,95+slow*7,26,"#E86FA7");d.Pop();}if(happy>.1){d.PushOpacity(happy);Star(d,219,56,11,"#F7C85A");d.Pop();}if(Outcome==1){Star(d,240,45,9,"#F7C85A");Star(d,258,58,5,"#7BCB9A");}if(Outcome==-1){Text(d,"…",225,65,21,"#D87884");}
 }
 void Hand(DrawingContext d,double x,double y){E(d,x,y,6,5,G("#FFE9D2","#E0A286"),P("#C18A6D",.8));}
 void DrawDesk(DrawingContext d,bool beads){
 double t=SceneTime*(Intense?1.5:1),wave=Reduced||Pause||Outcome!=0?0:Math.Sin(t*5);
 double hx=beads?135+wave*8:143+wave*10,hy=beads?191+wave*3:194+Math.Sin(wave*2)*2;
 Line(d,85,210,79,267,P("#8E6C78",7));Line(d,216,210,222,267,P("#8E6C78",7));
 d.DrawRoundedRectangle(G("#F5C7A8","#CC8E80"),P("#AA7776",1.3),new Rect(71,197,158,20),6,6);
 Path(d,"M 71,197 L 86,184 L 216,184 L 229,197 Z",G("#FFE3CF","#EFB8A6"),P("#AA7776",1));
 if(!beads){
 Path(d,"M 104,189 Q 129,181 150,188 Q 171,181 194,189 L 198,207 Q 172,201 150,208 Q 128,202 100,207 Z",G("#FFFFFF","#F1E9E1"),P("#A69AB6",1));
 Line(d,150,188,150,207,P("#B8A7B9",1));
 for(int i=0;i<4;i++){Line(d,112,192+i*3,143-i%2*4,193+i*3,P("#9E9BC0",.85));if(Outcome==1||i<(int)(t/3)%5)Line(d,156,193+i*3,184-i%2*4,192+i*3,P("#A0A3C6",.85));}
 JointArm(d,119,151,102,178,hx,hy);JointArm(d,181,151,197,180,180,196);Hand(d,180,196);
 Line(d,hx-7,hy-19,hx+3,hy+7,P("#E3A743",4));Line(d,hx+3,hy+7,hx+4,hy+10,P("#57463E",1.5));Hand(d,hx,hy);
 if(Outcome==1){d.DrawRoundedRectangle(G("#D5C9FF","#A48DD8"),P("#8C75BD",1),new Rect(182,161,29,39),3,3);Star(d,196,177,7,"#F9D477");}
 else if(!Reduced&&!Pause&&Math.Sin(t*.7)>.88){E(d,87,152,8,10,G("#FFF6B7","#F3CF62"));Line(d,84,163,90,163,P("#C0A765",2));}
 }else{
 d.DrawRoundedRectangle(G("#F5E9FF","#DAC9F1"),P("#AD94C9",1),new Rect(101,187,94,20),4,4);
 string[] colors={"#EE7AA7","#F4BD5B","#69C5AF","#83A9E9","#B48CDA","#F48C75"};
 for(int i=0;i<6;i++)E(d,110+i*14,201,4,4,G("#FFFFFF",colors[i]),P(colors[i],.8));
 double kx=Outcome==1?181:155,ky=Outcome==1?165:192;
 E(d,kx,ky-9,6,6,null,P("#B9A38A",2));Line(d,kx,ky-3,kx,ky+12,P("#B9A38A",1.5));
 int count=Outcome==1?6:2+(int)(t/2)%5;for(int i=0;i<count;i++)E(d,kx,ky+i*3,4,3.8,G("#FFFFFF",colors[i]),P(colors[i],.8));
 Star(d,kx,ky+count*3+4,6,"#F4BE59");
 JointArm(d,119,151,105,177,hx,hy);JointArm(d,181,151,199,177,kx,ky-8);Hand(d,hx,hy);Hand(d,kx,ky-8);
 E(d,hx+2,hy+1,3,3,B(colors[(int)(t/2)%colors.Length]));
 }
 }
 void DrawBasket(DrawingContext d){
 double t=SceneTime*(Intense?1.4:1),phase=Reduced||Pause?0.25:t%1.0;
 double bx=203,by=198+Math.Abs(Math.Sin(phase*Math.PI))*51;
 double handY=Math.Min(199,by-13),handX=201;
 Line(d,278,117,278,264,P("#8196A3",5));d.DrawRoundedRectangle(B("#EDF7FF"),P("#829EAD",1.5),new Rect(252,89,35,34),3,3);d.DrawRectangle(null,P("#E08E70",1.2),new Rect(258,102,16,13));E(d,254,123,15,4,null,P("#D86448",3));
 for(int i=0;i<5;i++)Line(d,240+i*7,125,247+i*3.5,145,P("#E6D8D0",1));Line(d,247,145,261,145,P("#E6D8D0",1));
 if(Outcome==1){double u=Math.Max(0,Math.Min(1,Reduced?1:SceneTime/1.5));bx=Mix(192,254,u);by=Mix(158,123,u)-74*4*u*(1-u);if(!Reduced&&SceneTime>1.5)by=123+Math.Min(108,(SceneTime-1.5)*90);handX=197;handY=153;}
 if(Outcome==-1){bx=203;by=211;handY=198;}
 JointArm(d,181,151,201,172,handX,handY);JointArm(d,119,151,108,178,120,194);Hand(d,handX,handY);Hand(d,120,194);
 E(d,bx,by,13,13,R("#FFC079","#D86F2C"),P("#8E4B2D",1.3));Line(d,bx-12,by,bx+12,by,P("#874524",1.2));Line(d,bx,by-12,bx,by+12,P("#874524",1.2));
 var f=CultureInfo.InvariantCulture;Path(d,string.Format(f,"M {0},{1} Q {2},{3} {0},{4} M {5},{1} Q {6},{3} {5},{4}",bx-6,by-11,bx-1,by,by+11,bx+6,bx+1),null,P("#874524",1.1));
 }
 void DrawBeanbag(DrawingContext d){
 // Inflatable lounge: rounded, segmented vinyl and a softly sunken seat.
 E(d,151,267,119,10,B("#260D1830"));
 Path(d,"M 27,233 C 22,210 27,192 35,174 C 28,151 41,133 57,130 C 83,121 99,137 107,157 C 125,187 136,198 164,203 C 191,207 225,190 247,204 C 271,218 279,248 260,263 C 243,278 61,278 40,263 C 30,256 26,244 27,233 Z",G("#E8D8FF","#9B77D5"),P("#8565BC",1.7));
 Path(d,"M 39,174 C 37,151 48,141 63,143 C 84,145 87,175 107,193 C 126,211 142,215 166,218 C 194,221 227,204 247,217 Q 263,227 260,241 C 237,229 208,244 164,242 C 115,242 70,231 42,244 Q 28,228 39,174 Z",G("#F7EFFF","#C3A6EF"),P("#AF8DDD",1.3));
 Path(d,"M 50,148 Q 33,177 53,210 M 67,153 Q 65,186 92,208 M 112,204 Q 99,229 111,247 M 151,217 Q 141,237 151,253 M 192,216 Q 183,236 194,251 M 232,215 Q 222,236 232,248",null,P("#BCA0E4",1.6));
 Path(d,"M 30,242 C 64,228 112,253 164,252 C 216,251 246,234 266,245 Q 270,265 245,269 L 60,269 Q 33,266 30,242 Z",G("#D6BDF7","#A580DA"),P("#946CCB",1.3));
 Path(d,"M 42,248 Q 87,254 124,260 Q 189,267 250,250",null,P("#F4E9FF",2.4));
 E(d,253,256,5,3,G("#DBC6F9","#8F6AC4"),P("#8F6AC4",.7));
 }
 void DrawSkirt(DrawingContext d,double l,double r,double y,double rainbow){
 double sag=16;Func<double,double> hem=u=>y+sag*4*u*(1-u);Func<double,double> hx=u=>Mix(l,r,u);
 var fmt=CultureInfo.InvariantCulture;
 Path(d,string.Format(fmt,"M 124,188 Q 150,180 176,188 L {0},{1} Q 150,{2} {3},{1} Z",r,y,y+2*sag,l),G(Cloth(.38),Cloth(-.25)),P(Cloth(-.37),1.5));
 if(rainbow>.01){d.PushOpacity(rainbow);string[] colors={"#EF5B9B","#FFAA61","#FFE36B","#A5DA79","#65D6DF","#74A8ED","#AD79DF"};for(int i=0;i<colors.Length;i++){double a=i/(double)colors.Length,b=(i+1)/(double)colors.Length,m=(a+b)/2;Color c=C(colors[i]);double ctrl=2*hem(m)-.5*(hem(a)+hem(b));Path(d,string.Format(fmt,"M {0},{1} L {2},{3} L {4},{5} Q {6},{7} {8},{9} Z",Mix(124,176,a),188-4*Math.Sin(Math.PI*a),Mix(124,176,b),188-4*Math.Sin(Math.PI*b),hx(b),hem(b),hx(m),ctrl,hx(a),hem(a)),G(Shade(c,.32),Shade(c,-.10)),P(Shade(c,-.23),.9));}d.Pop();}
 Path(d,string.Format(fmt,"M {0},{1} Q 150,{2} {3},{1} L {4},{5} Q 150,{6} {7},{5} Z",l,y-2,y+2*sag-2,r,r+3,y+5,y+2*sag+8,l-3),G("#FFF4FA","#F4B6D3"),P(Cloth(-.13),1));
 Path(d,string.Format(fmt,"M {0},{1} Q 150,{2} {3},{1}",l,y+1,y+2*sag+2,r),null,P("#FFFFFF",1.3));
 Path(d,"M 125,190 Q 150,198 175,190",null,P("#FFD379",5));Path(d,"M 150,194 Q 135,183 139,197 Q 142,202 150,196 Q 158,202 161,197 Q 165,183 150,194 Z",G("#FFE9A0","#EFA941"),P("#D99B3E",1));E(d,150,194,3,4,B("#F9CA77"));
 }
 void JointArm(DrawingContext d,double sx,double sy,double ex,double ey,double hx,double hy){Line(d,sx,sy,ex,ey,P(Cloth(-0.35),16));Line(d,sx,sy,ex,ey,P(Cloth(0.25),13));Line(d,ex,ey,hx,hy,P("#C18A6D",11));Line(d,ex,ey,hx,hy,P("#F7C5A7",9));}
 static void SeatedLeg(DrawingContext d,double x,double y,int sign){double kx=x+sign*24,ky=228,fx=kx+sign*3;Line(d,x,y,kx,ky,P("#C98A73",16));Line(d,x,y,kx,ky,P("#F9C6A7",13));Line(d,kx,ky,fx,251,P("#C98A73",13));Line(d,kx,ky,fx,251,P("#FFE9D7",11));Line(d,kx+sign,239,fx,252,P("#FFF9FC",12));Line(d,kx-5,240,kx+5,240,P("#EF84AC",2));E(d,fx+sign*4,257,14,7,G("#FF9FC4","#C54C80"),P("#AD4772",1));Line(d,fx-8,259,fx+8,259,P("#FFF4F8",2));}
 static void Leg(DrawingContext d,double x,double y,double a,bool left){Rot(d,a,x,y);Path(d,string.Format(CultureInfo.InvariantCulture,"M {0},{1} Q {2},{3} {4},{5} L {6},{7} Q {8},{9} {10},{11} Z",x-9,y,x,y+16,x+7,y+21,x+6,y+42,x-2,y+48,x-8,y+43),G("#FFE8D6","#E4A485"),P("#C98A73",1));d.DrawRoundedRectangle(G("#FFFDFD","#EACDDD"),null,new Rect(x-8,y+25,15,21),4,4);Line(d,x-7,y+29,x+6,y+29,P("#EF84AC",2));E(d,x+(left?-5:5),y+47,14,7,G("#FF9FC4","#C54C80"),P("#AD4772",1));Line(d,x-10,y+49,x+10,y+49,P("#FFF4F8",3));d.Pop();}
 void Arm(DrawingContext d,double x,double y,bool left,double a,double elbow){Rot(d,a,x,y);d.DrawRoundedRectangle(G(Cloth(0.46),Cloth(-0.23)),P(Cloth(-0.35),1),new Rect(x-9,y-2,18,27),8,8);Rot(d,elbow,x,y+23);d.DrawRoundedRectangle(G("#FFE9D2","#DDA085"),P("#C18A6D",.8),new Rect(x-6,y+19,12,24),5,5);E(d,x,y+43,7,8,G("#FFE9D2","#E0A286"));d.Pop();d.Pop();}
}
public class LeniCompanion {
 System.Drawing.Icon petIcon;
 [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool DestroyIcon(IntPtr hIcon);
 static System.Drawing.Icon MakePetIcon(){
  var a=new LeniArt();a.Reduced=true;a.Pose="idle";a.Step(0);a.Measure(new Size(300,300));a.Arrange(new Rect(0,0,300,300));a.UpdateLayout();
  var im=new RenderTargetBitmap(600,600,192,192,PixelFormats.Pbgra32);im.Render(a);
  var crop=new CroppedBitmap(im,new Int32Rect(132,45,336,336));var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(crop));
  using(var stream=new MemoryStream()){png.Save(stream);stream.Position=0;using(var src=new System.Drawing.Bitmap(stream))using(var bmp=new System.Drawing.Bitmap(32,32,System.Drawing.Imaging.PixelFormat.Format32bppArgb)){
   using(var g=System.Drawing.Graphics.FromImage(bmp)){g.Clear(System.Drawing.Color.Transparent);g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;g.DrawImage(src,new System.Drawing.Rectangle(0,0,32,32));}
   IntPtr handle=bmp.GetHicon();try{using(var borrowed=System.Drawing.Icon.FromHandle(handle)){return (System.Drawing.Icon)borrowed.Clone();}}finally{DestroyIcon(handle);}
  }}
 }
 static void ExportGallery(string dir){Directory.CreateDirectory(dir);foreach(string pose in new[]{"idle","dance","ice","cello","dress","sleep","happy","work","hold","story","craft","basket"}){var a=new LeniArt();a.Pose=pose;a.Reduced=true;a.Measure(new Size(300,300));a.Arrange(new Rect(0,0,300,300));for(int i=0;i<80;i++){a.SceneTime=i*.033;a.Step(i*.033);}a.UpdateLayout();var b=new RenderTargetBitmap(600,600,192,192,PixelFormats.Pbgra32);b.Render(a);var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(b));using(var f=File.Create(Path.Combine(dir,pose+".png")))enc.Save(f);}}
 static string Home=AppDomain.CurrentDomain.BaseDirectory; Window w; LeniArt art; TextBlock label; DispatcherTimer timer; Forms.NotifyIcon tray; System.Diagnostics.Stopwatch clock=System.Diagnostics.Stopwatch.StartNew(); Random random=new Random(); double next=12,until=0; bool auto=true,closing=false; string last=""; double poll=0; bool working=false; string activeTask="",activity="story",prevActivity="";double activityStart=0,sceneStart=0; bool preview=false; readonly string[] activities={"story","cello","craft","basket"};
 [STAThread] public static void Main(string[] args){try{if(args.Contains("--gallery")){int index=Array.IndexOf(args,"--gallery");if(index+1>=args.Length)throw new ArgumentException("Gallery directory required");ExportGallery(args[index+1]);return;}if(args.Contains("--selftest")){using(var icon=MakePetIcon()){using(var b=icon.ToBitmap()){int visible=0;for(int y=0;y<32;y++)for(int x=0;x<32;x++)if(b.GetPixel(x,y).A>100)visible++;if(visible<50)throw new Exception("Invalid tray icon");}}var a=new LeniArt();a.Measure(new Size(300,300));a.Arrange(new Rect(0,0,300,300));foreach(string s in new[]{"idle","dance","ice","cello","dress","sleep","happy","work","hold","story","craft","basket"}){a.Pose=s;for(int i=0;i<180;i++){a.SceneTime=i*.035;a.Outcome=i<100?0:i<145?1:-1;a.Step(i*.035);if(i%10==0){var b=new RenderTargetBitmap(300,300,96,96,PixelFormats.Pbgra32);b.Render(a);}}}File.WriteAllText(Path.Combine(Home,"selftest.txt"),"PASS: 12 procedural poses; normal, success and failure frames; tray icon");return;}bool own;using(var m=new Mutex(true,"Local\\LeniPet.IndependentCompanion",out own)){if(!own)return;var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};new LeniCompanion().Run();app.Run();}}catch(Exception e){File.WriteAllText(Path.Combine(Home,"selftest-error.txt"),e.ToString());Environment.Exit(1);}}
 void Run(){art=new LeniArt();var root=new StackPanel();var box=new Viewbox{Child=art,Width=180,Height=180,Cursor=Cursors.Hand};var surface=new Border{Child=box,Background=new SolidColorBrush(Color.FromArgb(1,0,0,0))};root.Children.Add(surface);label=new TextBlock{Text="لنی",FontSize=13,Foreground=Brushes.DeepPink,Background=Brushes.LavenderBlush,TextAlignment=TextAlignment.Center,HorizontalAlignment=HorizontalAlignment.Center};root.Children.Add(label);w=new Window{Title="Leni Companion",Width=190,Height=203,WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,AllowsTransparency=true,Background=Brushes.Transparent,ShowInTaskbar=false,Topmost=true,ShowActivated=false,Content=root};var area=SystemParameters.WorkArea;w.Left=area.Right-410;w.Top=area.Bottom-215;try{var p=File.ReadAllText(Path.Combine(Home,"position.txt")).Split(',');w.Left=Math.Max(area.Left,Math.Min(area.Right-w.Width,double.Parse(p[0],CultureInfo.InvariantCulture)));w.Top=Math.Max(area.Top,Math.Min(area.Bottom-w.Height,double.Parse(p[1],CultureInfo.InvariantCulture)));}catch{}
 Point down=new Point();bool pressed=false;surface.MouseLeftButtonDown+=(s,e)=>{down=e.GetPosition(surface);pressed=true;surface.CaptureMouse();};surface.MouseMove+=(s,e)=>{if(pressed&&e.LeftButton==MouseButtonState.Pressed&&(e.GetPosition(surface)-down).Length>5){pressed=false;surface.ReleaseMouseCapture();Play("hold",0);art.DragAngle=-13;try{w.DragMove();}catch{}art.DragAngle=0;Save();Play("happy",2);}};surface.MouseLeftButtonUp+=(s,e)=>{if(pressed){pressed=false;surface.ReleaseMouseCapture();Play("happy",3);}};
 var menu=new ContextMenu();Add(menu,"رقص",()=>Play("dance",10));Add(menu,"بستنی خوردن",()=>Play("ice",8));Add(menu,"ویولنسل",()=>Play("cello",12));Add(menu,"داستان‌نویسی",()=>Play("story",18));Add(menu,"ساخت جاسوئیچی",()=>Play("craft",18));Add(menu,"بسکتبال",()=>Play("basket",18));Add(menu,"دامن رنگین‌کمانی",()=>Play("dress",10));Add(menu,"خواب",()=>Play("sleep",20));Add(menu,"بیدار شو",()=>Play("idle",0));var toggle=new MenuItem{Header="حرکت‌های خودکار",IsCheckable=true,IsChecked=true};toggle.Click+=(s,e)=>auto=toggle.IsChecked;menu.Items.Add(toggle);Add(menu,"پنهان کردن",()=>w.Hide());Add(menu,"خروج",Exit);root.ContextMenu=menu;var tm=new Forms.ContextMenuStrip();tm.Items.Add("Show Leni",null,(s,e)=>w.Show());tm.Items.Add("Hide Leni",null,(s,e)=>w.Hide());tm.Items.Add("Exit Leni",null,(s,e)=>Exit());petIcon=MakePetIcon();tray=new Forms.NotifyIcon{Icon=petIcon,Text="Leni Cartoon 2.14",Visible=true,ContextMenuStrip=tm};tray.DoubleClick+=(s,e)=>{if(w.IsVisible)w.Hide();else w.Show();};w.Closing+=(s,e)=>{if(!closing){e.Cancel=true;w.Hide();}};timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(33)};timer.Tick+=(s,e)=>Tick();w.Show();timer.Start();File.WriteAllText(Path.Combine(Home,"ready.txt"),DateTime.UtcNow.ToString("o"));File.WriteAllText(Path.Combine(Home,"ready-pid.txt"),System.Diagnostics.Process.GetCurrentProcess().Id.ToString(CultureInfo.InvariantCulture));}
 void Add(ContextMenu m,string title,Action a){var x=new MenuItem{Header=title};x.Click+=(s,e)=>a();m.Items.Add(x);}void Save(){File.WriteAllText(Path.Combine(Home,"position.txt"),w.Left.ToString(CultureInfo.InvariantCulture)+","+w.Top.ToString(CultureInfo.InvariantCulture));}void Exit(){closing=true;timer.Stop();tray.Dispose();if(petIcon!=null)petIcon.Dispose();Save();w.Close();Application.Current.Shutdown();}
 string ActivityLabel(string p){return p=="story"?"داستان‌نویسی":p=="cello"?"تمرین ویولنسل":p=="craft"?"ساخت جاسوئیچی":p=="basket"?"تمرین بسکتبال":"لنی";}
 void Play(string p,int seconds){art.Pose=p;art.Outcome=0;art.Pause=false;sceneStart=clock.Elapsed.TotalSeconds;until=seconds>0?sceneStart+seconds:0;preview=seconds>0;next=sceneStart+seconds+random.Next(14,30);label.Text=p=="dance"?"وقت رقص!":p=="ice"?"بستنی خوشمزه!":p=="dress"?"دامن رنگی":p=="sleep"?"شب بخیر":p=="happy"?"سلام دوست من!":p=="work"?"دارم کمک می‌کنم":ActivityLabel(p);}
 void Begin(string task){if(working&&activeTask==task)return;activeTask=task;working=true;var pool=activities.Where(x=>x!=prevActivity).ToArray();activity=pool[random.Next(pool.Length)];prevActivity=activity;activityStart=clock.Elapsed.TotalSeconds;Play(activity,0);}
 void Finish(bool ok){working=false;Play(activity,0);art.Outcome=ok?1:-1;label.Text=ok?"آفرین! "+ActivityLabel(activity):"دوباره تلاش می‌کنیم";until=clock.Elapsed.TotalSeconds+4;}
 void Tick(){double t=clock.Elapsed.TotalSeconds;if(t>poll){poll=t+.8;Poll();}if(until>0&&t>until)Play(working?activity:"idle",0);if(auto&&!working&&art.Pose=="idle"&&t>next){var choices=new[]{"dance","ice","cello","dress","sleep"};Play(choices[random.Next(choices.Length)],random.Next(7,12));}art.SceneTime=Math.Max(0,t-sceneStart);art.Intense=working&&t-activityStart>8;art.Step(t);}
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
