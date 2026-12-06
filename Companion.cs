using System;
using System.IO;
using Path = System.IO.Path;
using System.Linq;
using System.Diagnostics;
using System.Management;
using System.Collections.Generic;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.Web.Script.Serialization;
using Forms = System.Windows.Forms;

namespace MajidPet {
 public sealed class Companion {
  static readonly string Local=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
  static readonly string Home=Path.Combine(Local,"MajidPet","Companion");
  static readonly string Ragna=Path.Combine(Local,"Ragna");
  static readonly JavaScriptSerializer Json=new JavaScriptSerializer();
  Window win; FrameworkElement avatar; TextBlock label; Border status;
  Forms.NotifyIcon tray; DispatcherTimer timer,motion;
  DateTime nextSettings=DateTime.MinValue,nextAgent=DateTime.MinValue,patUntil=DateTime.MinValue,nextBlink=DateTime.MinValue,blinkUntil=DateTime.MinValue;
  string pose="",agentEvent="idle";
  bool reduced=true,agentPresent=false,agentKnown=false,connected=false,connectionKnown=false;
  bool dragging=false,closing=false;
  Point down;
  Random rng=new Random();
  Stopwatch clock=Stopwatch.StartNew();
  static Dictionary<string,object> ReadJson(string p){try{return Json.Deserialize<Dictionary<string,object>>(File.ReadAllText(p));}catch{return new Dictionary<string,object>();}}
  static string Value(Dictionary<string,object> d,string key,string def=""){object v;return d.TryGetValue(key,out v)&&v!=null?Convert.ToString(v):def;}
  static SolidColorBrush Brush(string x){return new SolidColorBrush((Color)ColorConverter.ConvertFromString(x));}
  static FrameworkElement MakeAvatar(){
   string x="<Canvas xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\" Width=\"300\" Height=\"300\"><Canvas.Resources><SolidColorBrush x:Key=\"AvatarBodyBrush\" Color=\"#1466FF\"/></Canvas.Resources>"+File.ReadAllText(Path.Combine(Home,"avatar.xaml"))+"</Canvas></Canvas>";
   var doc=new System.Xml.XmlDocument(); doc.LoadXml(x); using(var reader=new System.Xml.XmlNodeReader(doc)){return (FrameworkElement)XamlReader.Load(reader);}
  }
  [STAThread] public static void Main(string[] args){
   if(args.Contains("--selftest")){try{var a=MakeAvatar();if(a.FindName("MajidHairTilt")==null)throw new Exception("Missing hair"); foreach(string state in new[]{"idle","working","warning","error","offline","approval_needed","connecting","success","deploying","pairing","petted"}){ApplyEarColor(a,state);var left=(SolidColorBrush)((Rectangle)a.FindName("MajidEarL")).Fill;var right=(SolidColorBrush)((Rectangle)a.FindName("MajidEarR")).Fill;if(left.Color!=right.Color||left.Color!=(Color)ColorConverter.ConvertFromString(EarColor(state)))throw new Exception("Ear palette failed: "+state);}}catch(Exception ex){File.WriteAllText(Path.Combine(Home,"selftest-error.txt"),ex.ToString());Environment.Exit(1);}return;}
   bool created;using(var mutex=new Mutex(true,"Local\\MajidPet.IndependentCompanion",out created)){
    if(!created)return;
    var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
    new Companion().Init();app.Run();
   }
  }
  void Init(){
   Directory.CreateDirectory(Home);
   avatar=MakeAvatar();
   var stack=new Grid();
   stack.RowDefinitions.Add(new RowDefinition{Height=new GridLength(132)});
   stack.RowDefinitions.Add(new RowDefinition{Height=new GridLength(22)});
   var art=new Viewbox{Child=avatar,Stretch=Stretch.Uniform,Cursor=Cursors.Hand};
   stack.Children.Add(art);
   label=new TextBlock{Text="Starting",FontSize=11,Foreground=Brush("#334155"),Margin=new Thickness(9,3,9,3),TextAlignment=TextAlignment.Center};
   status=new Border{Child=label,Background=Brush("#F8FAFC"),BorderBrush=Brush("#CBD5E1"),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(10),HorizontalAlignment=HorizontalAlignment.Center,Cursor=Cursors.Hand};
   Grid.SetRow(status,1);stack.Children.Add(status);
   win=new Window{Title="Majid Companion",Width=132,Height=154,WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,AllowsTransparency=true,Background=Brush("#00FFFFFF"),ShowInTaskbar=false,Topmost=true,ShowActivated=false,Content=stack};
   var work=SystemParameters.WorkArea;win.Left=work.Right-300;win.Top=work.Bottom-170;
   var pos=ReadJson(Path.Combine(Home,"position.json"));
   double x,y;
   if(double.TryParse(Value(pos,"x"),System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out x)&&double.TryParse(Value(pos,"y"),System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out y)){
    win.Left=Math.Max(work.Left,Math.Min(work.Right-win.Width,x));win.Top=Math.Max(work.Top,Math.Min(work.Bottom-win.Height,y));
   }
   art.MouseLeftButtonDown+=(s,e)=>{if(e.ClickCount==2){OpenOfficial();return;}down=e.GetPosition(art);dragging=false;art.CaptureMouse();};
   art.MouseMove+=(s,e)=>{if(art.IsMouseCaptured&&e.LeftButton==MouseButtonState.Pressed){Point q=e.GetPosition(art);if(Math.Abs(q.X-down.X)>5||Math.Abs(q.Y-down.Y)>5){dragging=true;art.ReleaseMouseCapture();try{win.DragMove();}catch{}SavePosition();}}};
   art.MouseLeftButtonUp+=(s,e)=>{if(art.IsMouseCaptured){art.ReleaseMouseCapture();if(!dragging){patUntil=DateTime.UtcNow.AddSeconds(2);RefreshPose();}}};
   status.MouseLeftButtonUp+=(s,e)=>OpenOfficial();
   var menu=new ContextMenu();
   var open=new MenuItem{Header="Open Ragna controls"};open.Click+=(s,e)=>OpenOfficial();menu.Items.Add(open);
   var hide=new MenuItem{Header="Hide Majid to tray"};hide.Click+=(s,e)=>win.Hide();menu.Items.Add(hide);
   var exit=new MenuItem{Header="Exit Majid only"};exit.Click+=(s,e)=>Exit();menu.Items.Add(exit);
   stack.ContextMenu=menu;
   var trayMenu=new Forms.ContextMenuStrip();
   trayMenu.Items.Add("Show Majid",null,(s,e)=>{win.Show();});
   trayMenu.Items.Add("Hide Majid",null,(s,e)=>win.Hide());
   trayMenu.Items.Add("Open Ragna controls",null,(s,e)=>OpenOfficial());
   trayMenu.Items.Add("Exit Majid only",null,(s,e)=>Exit());
   tray=new Forms.NotifyIcon{Icon=System.Drawing.SystemIcons.Application,Text="Majid Companion",Visible=true,ContextMenuStrip=trayMenu};
   tray.DoubleClick+=(s,e)=>{if(win.IsVisible)win.Hide();else win.Show();};
   win.Closing+=(s,e)=>{if(!closing){e.Cancel=true;win.Hide();}};
   timer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(1)};timer.Tick+=(s,e)=>{try{Tick();}catch{}};
   motion=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(85)};motion.Tick+=(s,e)=>{try{Animate();}catch{}};
   Tick();timer.Start();motion.Start();win.Show();
   File.WriteAllText(Path.Combine(Home,"ready.txt"),DateTime.UtcNow.ToString("o"));
  }
  void SavePosition(){try{var p=new Dictionary<string,double>{{"x",win.Left},{"y",win.Top}};File.WriteAllText(Path.Combine(Home,"position.json"),Json.Serialize(p));}catch{}}
  void OpenOfficial(){
   try{using(var signal=EventWaitHandle.OpenExisting("Local\\RagnaPet.Show")){signal.Set();}}
   catch{label.Text="Open Ragna from tray";}
  }
  void Exit(){closing=true;timer.Stop();motion.Stop();tray.Visible=false;tray.Dispose();win.Close();Application.Current.Shutdown();}
  void Tick(){
   DateTime now=DateTime.UtcNow;
   if(now>=nextSettings){
    nextSettings=now.AddSeconds(5);
    var s=ReadJson(Path.Combine(Ragna,"Pet","settings.json"));
    reduced=Value(s,"reducedMotion","True").Equals("True",StringComparison.OrdinalIgnoreCase)||!SystemParameters.ClientAreaAnimation;
   }
   if(now>=nextAgent){
    nextAgent=now.AddSeconds(15);
    try{
     using(var search=new ManagementObjectSearcher("SELECT CommandLine FROM Win32_Process WHERE Name='node.exe'")){
      using(var rows=search.Get()){
       agentPresent=false;
       foreach(ManagementObject row in rows){string cmd=Convert.ToString(row["CommandLine"]);if(cmd.IndexOf("ragna-agent.mjs",StringComparison.OrdinalIgnoreCase)>=0){agentPresent=true;break;}}
      }
     }
     agentKnown=true;
    }catch{agentKnown=false;}
   }
   ReadEvents(now);
   RefreshPose();
  }
  void ReadEvents(DateTime now){
   try{
    string file=Path.Combine(Ragna,"Agent","events.jsonl");
    using(var fs=new FileStream(file,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete)){
     long offset=Math.Max(0,fs.Length-65536);fs.Seek(offset,SeekOrigin.Begin);
     using(var reader=new StreamReader(fs)){
      if(offset>0)reader.ReadLine();
      string line;DateTime lastTime=DateTime.MinValue;string latest="idle";
      while((line=reader.ReadLine())!=null){
       try{
        var e=Json.Deserialize<Dictionary<string,object>>(line);DateTime t;
        if(!DateTime.TryParse(Value(e,"ts"),out t))continue;t=t.ToUniversalTime();
        string kind=Value(e,"type");
        if(kind=="connected"){connected=true;connectionKnown=true;}
        if(kind=="offline"||kind=="unlinked"){connected=false;connectionKnown=true;}
        string state=null;
        switch(kind){
         case "task_started":state="working";break;
         case "task_succeeded":state="success";break;
         case "task_failed":state="error";break;
         case "approval_needed":state="approval_needed";break;
         case "deploying":state="deploying";break;
         case "warning":state="warning";break;
         case "connecting":case "agent_started":state="connecting";break;
         case "pairing_started":state="pairing";break;
         case "connected":state="idle";break;
         case "offline":case "unlinked":state="offline";break;
        }
        if(state!=null&&t>=lastTime){lastTime=t;latest=state;}
       }catch{}
      }
      var age=now-lastTime;
      if(latest=="success"&&age.TotalSeconds>5)latest="idle";
      if(latest=="error"&&age.TotalSeconds>15)latest="idle";
      if(latest=="warning"&&age.TotalSeconds>15)latest="idle";
      if((latest=="working"||latest=="deploying"||latest=="approval_needed"||latest=="connecting"||latest=="pairing")&&age.TotalMinutes>30)latest="idle";
      agentEvent=latest;
     }
    }
   }catch{}
  }
  void RefreshPose(){
   string state=agentEvent;
   if(agentKnown&&!agentPresent)state="offline";
   else if(agentKnown&&agentPresent&&state=="idle"&&connectionKnown&&!connected)state="offline";
   if(DateTime.UtcNow<patUntil&&(state=="idle"||state=="success"))state="petted";
   if(state!=pose){pose=state;ApplyPose(state);}
   string text=state=="working"?"Working":state=="approval_needed"?"Approval needed":state=="deploying"?"Updating":state=="error"?"Error":state=="warning"?"Warning":state=="connecting"?"Connecting":state=="pairing"?"Pairing":state=="offline"?"Offline":state=="success"?"Done":state=="petted"?"Majid":agentKnown&&agentPresent?"Agent running":"Majid";
   if(label.Text!=text)label.Text=text; status.Visibility=state=="idle"?Visibility.Collapsed:Visibility.Visible;
  }
  T Named<T>(string n) where T:class{return avatar.FindName(n) as T;}
  // Match Ragna's current status-dot palette, not the general body accent.
  static string EarColor(string state){
   switch(state){
    case "error":case "offline":case "unlinked":return "#EF4444";
    case "warning":return "#F59E0B";
    case "pairing":case "approval_needed":return "#8B5CF6";
    case "success":return "#22C55E";
    case "deploying":return "#00B8F4";
    case "working":return "#1466FF";
    case "connecting":return "#06B6D4";
    case "petted":return "#EC4899";
    default:return "#157B50";
   }
  }
  static void ApplyEarColor(FrameworkElement a,string state){
   var left=a.FindName("MajidEarL") as Rectangle;
   var right=a.FindName("MajidEarR") as Rectangle;
   if(left==null||right==null)throw new InvalidOperationException("Missing ear status lights");
   left.Fill=right.Fill=Brush(EarColor(state));
  }
  void ApplyPose(string state){
   ApplyEarColor(avatar,state);
   var l=Named<Ellipse>("PupilL");var r=Named<Ellipse>("PupilR");
   var hl=Named<Ellipse>("MajidHighlightL");var hr=Named<Ellipse>("MajidHighlightR");
   var hair=Named<RotateTransform>("MajidHairTilt");var scale=Named<ScaleTransform>("MajidHairScale");
   var smoke=Named<Canvas>("MajidSmoke");var mouth=Named<System.Windows.Shapes.Path>("Mouth");var brows=Named<System.Windows.Shapes.Path>("MajidBrows");
   double h=34,rh=34,tilt=0,stretch=1;string color="#43D9FF",m="M136 172Q150 187 164 172",b="";
   switch(state){
    case "working":h=rh=19;tilt=-7;stretch=1.08;b="M103 123L130 128M172 128L199 123";m="M140 176Q150 173 160 176";break;
    case "deploying":h=rh=21;tilt=7;stretch=1.10;b="M103 123L130 128M172 128L199 123";break;
    case "connecting":case "pairing":h=rh=30;tilt=-11;stretch=1.02;m="M144 175Q150 169 156 175Q150 181 144 175Z";break;
    case "approval_needed":h=35;rh=22;tilt=12;stretch=.96;color="#C4B5FD";b="M102 116Q117 108 131 119M171 122L199 117";m="M138 177L162 177";break;
    case "warning":h=rh=29;tilt=-10;stretch=1.13;color="#FBBF24";b="M103 117L130 125M171 125L199 117";m="M141 179Q150 172 159 179";break;
    case "error":h=rh=17;tilt=14;stretch=1.17;color="#FB7185";b="M102 114L130 128M171 128L199 114";m="M136 181Q150 167 164 181";break;
    case "offline":h=rh=10;tilt=-15;stretch=.78;color="#64748B";b="M103 124L130 118M171 118L199 124";m="M138 179Q150 173 162 179";break;
    case "success":h=rh=37;tilt=5;stretch=1.09;color="#86EFAC";m="M134 170Q150 193 166 170";break;
    case "petted":h=rh=8;tilt=-5;stretch=1.08;m="M134 171Q150 191 166 171";break;
   }
   l.Height=h;r.Height=rh;Canvas.SetTop(l,145-h/2);Canvas.SetTop(r,145-rh/2);l.Fill=r.Fill=Brush(color);
   if(hl!=null)hl.Visibility=h>=25?Visibility.Visible:Visibility.Collapsed;
   if(hr!=null)hr.Visibility=rh>=25?Visibility.Visible:Visibility.Collapsed;
   mouth.Data=Geometry.Parse(m);mouth.Stroke=Brush(color);
   if(brows!=null){brows.Visibility=b.Length>0?Visibility.Visible:Visibility.Collapsed;if(b.Length>0){brows.Data=Geometry.Parse(b);brows.Stroke=Brush(color);}}
   scale.BeginAnimation(ScaleTransform.ScaleYProperty,null);hair.Angle=tilt;scale.ScaleY=stretch;
   if(smoke!=null)smoke.Visibility=state=="error"&&!reduced?Visibility.Visible:Visibility.Collapsed;
   if(!reduced&&(state=="success"||state=="petted"||state=="warning"||state=="error")){
    var a=new DoubleAnimation(stretch,1.24,new Duration(TimeSpan.FromMilliseconds(220))){AutoReverse=true,RepeatBehavior=new RepeatBehavior(2.0),FillBehavior=FillBehavior.Stop};
    scale.BeginAnimation(ScaleTransform.ScaleYProperty,a);
   }
  }
  void Animate(){
   if(!win.IsVisible)return;
   var gaze=Named<TranslateTransform>("AvatarGaze");var sway=Named<RotateTransform>("MajidHairSway");
   var eyes=Named<Canvas>("AvatarEyes");var blink=Named<System.Windows.Shapes.Path>("AvatarBlink");
   if(reduced){gaze.X=gaze.Y=sway.Angle=0;eyes.Visibility=Visibility.Visible;blink.Visibility=Visibility.Collapsed;return;}
   var p=Forms.Cursor.Position;var a=win.PointToScreen(new Point(win.ActualWidth/2,win.ActualHeight/2));
   gaze.X=Math.Max(-6,Math.Min(6,(p.X-a.X)/100));gaze.Y=Math.Max(-4,Math.Min(4,(p.Y-a.Y)/100));
   sway.Angle=Math.Sin(clock.Elapsed.TotalSeconds*(pose=="working"?4:1.6))*(pose=="working"?3:1.2);
   var now=DateTime.UtcNow;
   if(now>=nextBlink){blinkUntil=now.AddMilliseconds(140);nextBlink=now.AddMilliseconds(rng.Next(2800,6200));}
   bool closed=now<blinkUntil;eyes.Visibility=closed?Visibility.Collapsed:Visibility.Visible;blink.Visibility=closed?Visibility.Visible:Visibility.Collapsed;
  }
 }
}
