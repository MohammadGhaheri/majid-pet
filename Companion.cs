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
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.Web.Script.Serialization;
using Forms = System.Windows.Forms;

namespace MajidPet {
 public sealed class Companion {
  static readonly string Local=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
#if ESKANDAR
  const string CharacterName="Eskandar";
  static readonly bool IsEskandar=true;
#else
  const string CharacterName="Majid";
  static readonly bool IsEskandar=false;
#endif
  static string Home=Path.Combine(Local,CharacterName+"Pet","Companion");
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
  static FrameworkElement MakeAvatar(){return MakeAvatar(Path.Combine(Home,"avatar.xaml"));}
  static FrameworkElement MakeAvatar(string skinPath){
   string x="<Canvas xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\" Width=\"300\" Height=\"300\"><Canvas.Resources><SolidColorBrush x:Key=\"AvatarBodyBrush\" Color=\"#1466FF\"/></Canvas.Resources>"+File.ReadAllText(skinPath)+"</Canvas></Canvas>";
   var doc=new System.Xml.XmlDocument(); doc.LoadXml(x); using(var reader=new System.Xml.XmlNodeReader(doc)){return (FrameworkElement)XamlReader.Load(reader);}
  }
  // Offline gallery uses the same pose renderer as the live companion.
  static readonly string[] GalleryStates={"idle","working","success","approval_needed","warning","error","offline","connecting","deploying","pairing","petted"};
  static readonly string[] GalleryNames={"Online / idle","Working","Success","Approval needed","Warning","Error","Offline","Connecting","Updating","Pairing","Petted"};
  static void SavePng(BitmapSource image,string file){
   var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(image));
   using(var output=File.Create(file)){encoder.Save(output);}
  }
  static BitmapSource RenderAvatar(string skin,string state){
   var c=new Companion();
   c.avatar=MakeAvatar(skin);
   c.reduced=true;
   c.ApplyPose(state);
   // Show the optional smoke pose in the gallery, without playing animation.
   if(state=="error")c.Named<Canvas>("MajidSmoke").Visibility=Visibility.Visible;
   c.avatar.Measure(new Size(300,300));c.avatar.Arrange(new Rect(0,0,300,300));c.avatar.UpdateLayout();
   var image=new RenderTargetBitmap(600,600,192,192,PixelFormats.Pbgra32);
   image.Render(c.avatar);image.Freeze();return image;
  }
  static void DrawText(DrawingContext dc,string text,double x,double y,double size,string color,bool bold=false){
   var f=new FormattedText(text,System.Globalization.CultureInfo.InvariantCulture,FlowDirection.LeftToRight,
    new Typeface(new FontFamily("Segoe UI"),FontStyles.Normal,bold?FontWeights.SemiBold:FontWeights.Normal,FontStretches.Normal),
    size,Brush(color),1.0);
   dc.DrawText(f,new Point(x,y));
  }
  static void ExportGallery(string skin,string output){
   Directory.CreateDirectory(output);
   var images=new List<BitmapSource>();
   for(int i=0;i<GalleryStates.Length;i++){
    var image=RenderAvatar(skin,GalleryStates[i]);images.Add(image);
    SavePng(image,Path.Combine(output,GalleryStates[i]+".png"));
   }
   const int width=1280,height=1112,cardW=292,cardH=304;
   var visual=new DrawingVisual();
   using(var dc=visual.RenderOpen()){
    dc.DrawRectangle(Brush("#F1F5F9"),null,new Rect(0,0,width,height));
    DrawText(dc,CharacterName.ToUpperInvariant()+"  /  EXPRESSION ATLAS",32,24,16,"#C2410C",true);
    DrawText(dc,IsEskandar?"One character. Eleven moods.":"One robot. Eleven moods.",32,46,34,"#0F172A",true);
    DrawText(dc,IsEskandar?"Native WPF renders  |  Clothing color and accessories follow status":"Native WPF renders  |  Status lights follow the Ragna palette",34,96,16,"#475569");
    for(int i=0;i<12;i++){
     double x=32+(i%4)*308,y=140+(i/4)*320;
     dc.DrawRoundedRectangle(Brush("#FFFFFF"),new Pen(Brush("#DDE5EE"),1),new Rect(x,y,cardW,cardH),20,20);
     if(i<GalleryStates.Length){
      dc.DrawImage(images[i],new Rect(x+24,y+8,244,244));
      dc.DrawEllipse(Brush(EarColor(GalleryStates[i])),null,new Point(x+27,y+274),6,6);
      DrawText(dc,GalleryNames[i],x+42,y+259,20,"#0F172A",true);
      DrawText(dc,(i+1).ToString("00"),x+252,y+20,13,"#64748B");
     }else{
      DrawText(dc,"THE DETAILS",x+22,y+26,15,"#C2410C",true);
      DrawText(dc,IsEskandar?"Shirt shows status.":"Ears show status.",x+22,y+64,20,"#0F172A",true);
      DrawText(dc,IsEskandar?"Expressive moustache.":"Hair shows emotion.",x+22,y+96,20,"#0F172A",true);
      DrawText(dc,"Face reacts to events.",x+22,y+128,20,"#0F172A",true);
      DrawText(dc,"Idle has no status label.",x+22,y+180,15,"#475569");
      DrawText(dc,"Smoke is optional.",x+22,y+205,15,"#475569");
      DrawText(dc,"Independent companion",x+22,y+263,15,"#64748B");
     }
    }
   }
   var sheet=new RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);sheet.Render(visual);
   SavePng(sheet,Path.Combine(output,"expressions.png"));if(IsEskandar){SavePng(RenderAvatar(skin,"rest"),Path.Combine(output,"rest.png"));SavePng(RenderAvatar(skin,"sleep"),Path.Combine(output,"sleep.png"));}
  }

  static void ExportDancePreview(string output){
   double[] times={.25,.7,2.38,3.8,7.3,7.75};
   var visual=new DrawingVisual();
   using(var dc=visual.RenderOpen()){
    dc.DrawRectangle(Brush("#F1F5F9"),null,new Rect(0,0,960,760));
    DrawText(dc,CharacterName.ToUpperInvariant()+"  /  SHAPO 6/8",26,20,16,"#C2410C",true);
    DrawText(dc,"Baba Karam groove",26,42,32,"#0F172A",true);
    DrawText(dc,"Native animation frames   |   8 bars at 120 dotted-quarter BPM",28,88,15,"#475569");
    for(int i=0;i<times.Length;i++){
     var c=new Companion();c.avatar=MakeAvatar();c.ApplyPose("idle");
     c.Named<Canvas>("MajidShapo").Visibility=Visibility.Visible;c.DanceFrame(times[i]);
     c.avatar.Measure(new Size(300,300));c.avatar.Arrange(new Rect(0,0,300,300));c.avatar.UpdateLayout();
     var im=new RenderTargetBitmap(600,600,192,192,PixelFormats.Pbgra32);im.Render(c.avatar);
     double x=24+(i%3)*310,y=126+(i/3)*310;
     dc.DrawRoundedRectangle(Brush("#FFFFFF"),new Pen(Brush("#DDE5EE"),1),new Rect(x,y,292,294),18,18);
     dc.DrawImage(im,new Rect(x+15,y+2,262,262));
     DrawText(dc,"t = "+times[i].ToString("0.00",System.Globalization.CultureInfo.InvariantCulture)+" s",x+18,y+264,15,"#334155",true);
    }
   }
   var sheet=new RenderTargetBitmap(960,760,96,96,PixelFormats.Pbgra32);sheet.Render(visual);SavePng(sheet,output);
  }

  static void ExportEskandarMotion(string output){
   string[] names={"Standing to work","Work to rest","Sleep to standing","Occasional wave"};
   string[] from={"idle","working","sleep","idle"},to={"working","rest","idle","idle"};
   var visual=new DrawingVisual();
   using(var dc=visual.RenderOpen()){
    dc.DrawRectangle(Brush("#F1F5F9"),null,new Rect(0,0,1200,1100));
    DrawText(dc,"ESKANDAR / CONTINUOUS MOTION",25,16,24,"#0F172A",true);
    for(int row=0;row<4;row++){
     var c=new Companion();c.avatar=MakeAvatar();c.reduced=true;c.ApplyPose(from[row]);var a=c.CaptureEskandar();c.ApplyPose(to[row]);var b=c.CaptureEskandar();c.BeginEskandarTransition(a,b);
     DrawText(dc,names[row],25,55+row*260,15,"#334155",true);
     for(int col=0;col<5;col++){
      double t=col/4.0;
      if(row==3)c.EskandarWaveFrame(t*1.45);else c.RenderEskandarTransition(t);
      c.avatar.Measure(new Size(300,300));c.avatar.Arrange(new Rect(0,0,300,300));c.avatar.UpdateLayout();
      var im=new RenderTargetBitmap(600,600,192,192,PixelFormats.Pbgra32);im.Render(c.avatar);
      double x=20+col*236,y=79+row*260;
      dc.DrawRoundedRectangle(Brush("#FFFFFF"),null,new Rect(x,y,220,220),12,12);
      dc.DrawImage(im,new Rect(x,y,220,220));
     }
    }
   }
   var sheet=new RenderTargetBitmap(1200,1100,96,96,PixelFormats.Pbgra32);sheet.Render(visual);SavePng(sheet,output);
  }
  [STAThread] public static void Main(string[] args){
   if(!IsEskandar&&args.Length==2&&args[0]=="--pointer-preview"){try{ExportPointerPreview(args[1]);}catch(Exception ex){File.WriteAllText(Path.Combine(Home,"pointer-preview-error.txt"),ex.ToString());Environment.Exit(1);}return;}
   if(IsEskandar&&args.Length==2&&args[0]=="--motion-preview"){try{ExportEskandarMotion(args[1]);}catch(Exception ex){File.WriteAllText(Path.Combine(Home,"motion-preview-error.txt"),ex.ToString());Environment.Exit(1);}return;}
   if(!IsEskandar&&args.Length==2&&args[0]=="--drag-preview"){try{ExportDragPreview(args[1]);}catch(Exception ex){File.WriteAllText(Path.Combine(Home,"drag-preview-error.txt"),ex.ToString());Environment.Exit(1);}return;}
   if(!IsEskandar&&args.Length==2&&args[0]=="--transition-preview"){try{ExportTransitionPreview(args[1]);}catch(Exception ex){File.WriteAllText(Path.Combine(Home,"transition-preview-error.txt"),ex.ToString());Environment.Exit(1);}return;}
   if(!IsEskandar&&args.Length==2&&args[0]=="--pipe-preview"){try{ExportPipe(args[1]);}catch(Exception ex){File.WriteAllText(Path.Combine(Home,"pipe-preview-error.txt"),ex.ToString());Environment.Exit(1);}return;}
   if(!IsEskandar&&args.Length==2&&args[0]=="--hardwork-preview"){try{ExportHardWork(args[1]);}catch(Exception ex){File.WriteAllText(Path.Combine(Home,"hardwork-preview-error.txt"),ex.ToString());Environment.Exit(1);}return;}
   if(args.Length==2&&args[0]=="--dance-preview"){try{ExportDancePreview(args[1]);}catch(Exception ex){File.WriteAllText(Path.Combine(Home,"dance-preview-error.txt"),ex.ToString());Environment.Exit(1);}return;}
   if(args.Length==3&&args[0]=="--gallery"){try{ExportGallery(args[1],args[2]);}catch(Exception ex){File.WriteAllText(Path.Combine(args[2],"gallery-error.txt"),ex.ToString());Environment.Exit(1);}return;}
   if(args.Contains("--selftest")){try{if(args.Length==2&&args[0]=="--selftest")Home=Path.GetFullPath(args[1]);TestPetIcon();if(IsEskandar){TestEskandarScenes();TestEskandarWardrobe();TestEskandarTransitions();}else{TestDance();TestHardWork();TestPipe();TestVisualTransitions();TestDragReaction();TestPointerOverlay();}TestPersonality();var a=MakeAvatar();if(a.FindName("MajidHairTilt")==null)throw new Exception("Missing hair"); foreach(string state in new[]{"idle","working","warning","error","offline","approval_needed","connecting","success","deploying","pairing","petted"}){ApplyEarColor(a,state);var left=(SolidColorBrush)((Rectangle)a.FindName("MajidEarL")).Fill;var right=(SolidColorBrush)((Rectangle)a.FindName("MajidEarR")).Fill;if(left.Color!=right.Color||left.Color!=(Color)ColorConverter.ConvertFromString(EarColor(state)))throw new Exception("Ear palette failed: "+state);}}catch(Exception ex){File.WriteAllText(Path.Combine(Home,"selftest-error.txt"),ex.ToString());Environment.Exit(1);}return;}
   bool created;using(var mutex=new Mutex(true,"Local\\"+CharacterName+"Pet.IndependentCompanion",out created)){
    if(!created)return;
    var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
    new Companion().Init();app.Run();
   }
  }
  // Render the installed character itself, including its face, as a transparent tray icon.
  System.Drawing.Icon petIcon;
  [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool DestroyIcon(IntPtr hIcon);
  static System.Drawing.Icon CreatePetIcon(){
   var bitmap=RenderAvatar(Path.Combine(Home,"avatar.xaml"),"idle");
   var crop=new CroppedBitmap(bitmap,new Int32Rect(70,0,460,460));
   var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(crop));
   using(var stream=new MemoryStream()){
    png.Save(stream);stream.Position=0;
    using(var source=new System.Drawing.Bitmap(stream))
    using(var small=new System.Drawing.Bitmap(32,32,System.Drawing.Imaging.PixelFormat.Format32bppArgb)){
     using(var g=System.Drawing.Graphics.FromImage(small)){
      g.Clear(System.Drawing.Color.Transparent);g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
      g.DrawImage(source,new System.Drawing.Rectangle(0,0,32,32));
     }
     IntPtr handle=small.GetHicon();
     try{using(var borrowed=System.Drawing.Icon.FromHandle(handle)){return (System.Drawing.Icon)borrowed.Clone();}}
     finally{DestroyIcon(handle);}
    }
   }
  }
  static void TestPetIcon(){
   using(var ico=CreatePetIcon()){if(ico.Width!=32||ico.Height!=32)throw new Exception("Invalid tray icon");using(var b=ico.ToBitmap()){int visible=0;for(int y=0;y<32;y++)for(int x=0;x<32;x++)if(b.GetPixel(x,y).A>100)visible++;if(visible<50)throw new Exception("Empty tray icon");}}
  }
  bool AutoUpdateEnabled(){return !Value(ReadJson(Path.Combine(Home,"auto-update.json")),"enabled","True").Equals("False",StringComparison.OrdinalIgnoreCase);}
  void SetAutoUpdate(bool enabled){
   File.WriteAllText(Path.Combine(Home,"auto-update.json"),Json.Serialize(new Dictionary<string,bool>{{"enabled",enabled}}));
  }

  void Init(){
   Directory.CreateDirectory(Home);
   avatar=MakeAvatar();
   var stack=new Grid();
   stack.RowDefinitions.Add(new RowDefinition{Height=new GridLength(132)});
   stack.RowDefinitions.Add(new RowDefinition{Height=new GridLength(44)});
   var art=new Viewbox{Child=avatar,Width=132,Height=132,HorizontalAlignment=HorizontalAlignment.Center,Stretch=Stretch.Uniform,Cursor=Cursors.Hand};
   stack.Children.Add(art);
   label=new TextBlock{Text="Starting",FontSize=11,Foreground=Brush("#334155"),Margin=new Thickness(9,3,9,3),TextAlignment=TextAlignment.Center,TextWrapping=TextWrapping.Wrap,MaxWidth=200,FontFamily=new FontFamily("Segoe UI")};
   status=new Border{Child=label,Background=Brush("#F8FAFC"),BorderBrush=Brush("#CBD5E1"),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(10),HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Top,MaxWidth=218,Cursor=Cursors.Hand};
   Grid.SetRow(status,1);stack.Children.Add(status);
   win=new Window{Title=CharacterName+" Companion",Width=224,Height=176,WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,AllowsTransparency=true,Background=Brush("#00FFFFFF"),ShowInTaskbar=false,Topmost=true,ShowActivated=false,Content=stack};
   var work=SystemParameters.WorkArea;win.Left=work.Right-(IsEskandar?535:300);win.Top=work.Bottom-170;
   var pos=ReadJson(Path.Combine(Home,"position.json"));
   double x,y;
   if(double.TryParse(Value(pos,"x"),System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out x)&&double.TryParse(Value(pos,"y"),System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out y)){
    win.Left=Math.Max(work.Left,Math.Min(work.Right-win.Width,x));win.Top=Math.Max(work.Top,Math.Min(work.Bottom-win.Height,y));
   }
   if(IsEskandar){
   art.MouseLeftButtonDown+=(s,e)=>{if(e.ClickCount==2){OpenOfficial();return;}down=e.GetPosition(art);dragging=false;art.CaptureMouse();};
   art.MouseMove+=(s,e)=>{if(art.IsMouseCaptured&&e.LeftButton==MouseButtonState.Pressed){Point q=e.GetPosition(art);if(Math.Abs(q.X-down.X)>5||Math.Abs(q.Y-down.Y)>5){dragging=true;art.ReleaseMouseCapture();try{win.DragMove();}catch{}SavePosition();}}};
   art.MouseLeftButtonUp+=(s,e)=>{if(art.IsMouseCaptured){art.ReleaseMouseCapture();if(!dragging){patUntil=DateTime.UtcNow.AddSeconds(2);RefreshPose();}}};
   }else{
    art.MouseLeftButtonDown+=(sender,e)=>{
     if(e.ClickCount==2){if(art.IsMouseCaptured)art.ReleaseMouseCapture();OpenOfficial();return;}
     down=e.GetPosition(art);dragging=false;dragPointer=CursorDip();dragWindow=new Point(win.Left,win.Top);
     art.CaptureMouse();e.Handled=true;
    };
    art.MouseMove+=(sender,e)=>{
     if(!art.IsMouseCaptured||e.LeftButton!=MouseButtonState.Pressed)return;
     var q=CursorDip();
     if(!dragging&&(Math.Abs(q.X-dragPointer.X)>5||Math.Abs(q.Y-dragPointer.Y)>5)){dragging=true;BeginHold();}
     if(dragging&&held)MoveHeld();
    };
    art.MouseLeftButtonUp+=(sender,e)=>{
     if(!art.IsMouseCaptured)return;
     bool wasDrag=dragging;
     if(held)EndHold();
     art.ReleaseMouseCapture();dragging=false;
     if(!wasDrag){patUntil=DateTime.UtcNow.AddSeconds(2);RefreshPose();}
     e.Handled=true;
    };
    art.LostMouseCapture+=(sender,e)=>{if(held){EndHold();dragging=false;}};
   }
   status.MouseLeftButtonUp+=(s,e)=>OpenOfficial();
   SelectLanguage(Value(ReadJson(Path.Combine(Home,"language.json")),"language","fa"),false);
   danceEnabled=Value(ReadJson(Path.Combine(Home,"dance.json")),"enabled","True").Equals("True",StringComparison.OrdinalIgnoreCase);
   var menu=new ContextMenu();
   var open=new MenuItem{Header="Open Ragna controls"};open.Click+=(s,e)=>OpenOfficial();menu.Items.Add(open);
   var hide=new MenuItem{Header="Hide "+CharacterName+" to tray"};hide.Click+=(s,e)=>win.Hide();menu.Items.Add(hide);
   var exit=new MenuItem{Header="Exit "+CharacterName+" only"};exit.Click+=(s,e)=>Exit();menu.Items.Add(exit);
   var langMenu=new MenuItem{Header="Personality / Language"}; foreach(string lang in (IsEskandar?new[]{"fa","az","en"}:new[]{"fa","en"})){string selected=lang;var item=new MenuItem{Header=lang=="az"?"\u0622\u0630\u0631\u06cc \u062a\u0628\u0631\u06cc\u0632\u06cc":lang=="fa"?(IsEskandar?"\u0641\u0627\u0631\u0633\u06cc \u062e\u0648\u062f\u0645\u0627\u0646\u06cc":"\u0641\u0627\u0631\u0633\u06cc - \u062f\u0627\u0634 \u0645\u0634\u062a\u06cc"):"English"};item.Click+=(a,b)=>{SelectLanguage(selected,true);RefreshPose();};langMenu.Items.Add(item);} var reload=new MenuItem{Header="Reload personality"};reload.Click+=(a,b)=>{SelectLanguage(language,false);RefreshPose();};langMenu.Items.Add(reload);menu.Items.Add(langMenu);
   var danceMenu=new MenuItem{Header=IsEskandar?"Idle relaxation":"Idle dance",IsCheckable=true,IsChecked=danceEnabled};danceMenu.Click+=(a,b)=>SetDanceEnabled(danceMenu.IsChecked);menu.Items.Add(danceMenu);
   var previewDance=new MenuItem{Header=IsEskandar?"Relax now":"Dance now"};previewDance.Click+=(a,b)=>{if(IsEskandar){if(danceEnabled&&pose=="idle"){nextDance=DateTime.UtcNow;UpdateEskandarRest();}}else if(CanDance())StartDance(DateTime.UtcNow);};menu.Items.Add(previewDance);
   if(!IsEskandar){hardWorkEnabled=Value(ReadJson(Path.Combine(Home,"hardwork.json")),"enabled","True").Equals("True",StringComparison.OrdinalIgnoreCase);var hardMenu=new MenuItem{Header="Hard work animation",IsCheckable=true,IsChecked=hardWorkEnabled};hardMenu.Click+=(a,b)=>SetHardWorkEnabled(hardMenu.IsChecked);menu.Items.Add(hardMenu);}
   if(!IsEskandar){pipeEnabled=Value(ReadJson(Path.Combine(Home,"pipe.json")),"enabled","True").Equals("True",StringComparison.OrdinalIgnoreCase);var pipeMenu=new MenuItem{Header="Idle pipe break",IsCheckable=true,IsChecked=pipeEnabled};pipeMenu.Click+=(a,b)=>SetPipeEnabled(pipeMenu.IsChecked);menu.Items.Add(pipeMenu);var pipeNow=new MenuItem{Header="Pipe break now"};pipeNow.Click+=(a,b)=>{if(pose=="idle"){StopDance();StartPipe();}};menu.Items.Add(pipeNow);}
   stack.ContextMenu=menu;
   var trayMenu=new Forms.ContextMenuStrip();
   trayMenu.Items.Add("Show "+CharacterName,null,(s,e)=>{win.Show();});
   trayMenu.Items.Add("Hide "+CharacterName,null,(s,e)=>win.Hide());
   trayMenu.Items.Add("Open Ragna controls",null,(s,e)=>OpenOfficial());
   var autoUpdateItem=new Forms.ToolStripMenuItem("Automatic updates"){CheckOnClick=true,Checked=AutoUpdateEnabled()};autoUpdateItem.CheckedChanged+=(s,e)=>SetAutoUpdate(autoUpdateItem.Checked);trayMenu.Items.Add(autoUpdateItem);
   trayMenu.Items.Add("Exit "+CharacterName+" only",null,(s,e)=>Exit());
   try{petIcon=CreatePetIcon();}catch{}
   tray=new Forms.NotifyIcon{Icon=petIcon??System.Drawing.SystemIcons.Application,Text=CharacterName+" Companion",Visible=true,ContextMenuStrip=trayMenu};
   tray.DoubleClick+=(s,e)=>{if(win.IsVisible)win.Hide();else win.Show();};
   win.Closing+=(s,e)=>{if(!closing){e.Cancel=true;win.Hide();}};
   timer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(1)};timer.Tick+=(s,e)=>{try{Tick();}catch{}};
   motion=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(33)};motion.Tick+=(s,e)=>{try{Animate();}catch{}};
   Tick();timer.Start();motion.Start();win.Show();
   File.WriteAllText(Path.Combine(Home,"ready.txt"),DateTime.UtcNow.ToString("o"));File.WriteAllText(Path.Combine(Home,"ready-pid.txt"),Process.GetCurrentProcess().Id.ToString());
  }
  void SavePosition(){try{var p=new Dictionary<string,double>{{"x",win.Left},{"y",win.Top}};File.WriteAllText(Path.Combine(Home,"position.json"),Json.Serialize(p));}catch{}}
  void OpenOfficial(){
   try{using(var signal=EventWaitHandle.OpenExisting("Local\\RagnaPet.Show")){signal.Set();}}
   catch{label.Text=language=="fa"?"رگنا رو از Tray باز کن داش":"Open Ragna from tray";status.Visibility=Visibility.Visible;phraseState=null;}
  }
  void Exit(){closing=true;timer.Stop();motion.Stop();tray.Visible=false;tray.Dispose();if(petIcon!=null)petIcon.Dispose();win.Close();Application.Current.Shutdown();}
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
  string language="fa",phraseState=null;
  Dictionary<string,string[]> phrases=new Dictionary<string,string[]>();
  static readonly Dictionary<string,string> Fallback=new Dictionary<string,string>{
   {"idle",""},{"working","Working"},{"success","Done"},{"error","Error"},{"approval_needed","Approval needed"},{"warning","Warning"},{"offline","Offline"},{"connecting","Connecting"},{"deploying","Updating"},{"pairing","Pairing"},{"petted","Majid"},{"dance","Let's dance, boss!"}
  };
  static Dictionary<string,string[]> ReadPersonality(string path){
   var result=new Dictionary<string,string[]>();
   if(!File.Exists(path))return result;
   var info=new FileInfo(path);
   if(info.Length>65536)throw new InvalidDataException("Personality file is too large");
   var parsed=Json.Deserialize<Dictionary<string,string[]>>(File.ReadAllText(path,System.Text.Encoding.UTF8));
   if(parsed==null)return result;
   foreach(var state in Fallback.Keys){
    string[] entries;
    if(state=="idle"||!parsed.TryGetValue(state,out entries)||entries==null)continue;
    var valid=entries.Where(v=>!String.IsNullOrWhiteSpace(v)&&v.Length<=72&&!v.Any(ch=>Char.IsControl(ch))).Select(v=>v.Trim()).Distinct().Take(40).ToArray();
    if(valid.Length>0)result[state]=valid;
   }
   return result;
  }
  static Dictionary<string,string[]> LoadPack(string lang){
   var defaults=ReadPersonality(Path.Combine(Home,"personality."+lang+".default.json"));
   try{
    foreach(var item in ReadPersonality(Path.Combine(Home,"personality."+lang+".json")))defaults[item.Key]=item.Value;
   }catch{} // Invalid overrides fall back to shipped phrases.
   return defaults;
  }
  string ChoosePhrase(string state){
   if(state=="idle")return "";
   string[] choices;
   if(phrases.TryGetValue(state,out choices)&&choices.Length>0)return choices[rng.Next(choices.Length)];
   string fallback;return Fallback.TryGetValue(state,out fallback)?fallback:CharacterName;
  }
  void SelectLanguage(string lang,bool persist){
   if(lang!="fa"&&lang!="en"&&!(IsEskandar&&lang=="az"))lang="fa";
   language=lang;phrases=LoadPack(lang);phraseState=null;
   if(label!=null)label.FlowDirection=lang!="en"?FlowDirection.RightToLeft:FlowDirection.LeftToRight;
   if(persist)try{File.WriteAllText(Path.Combine(Home,"language.json"),Json.Serialize(new Dictionary<string,string>{{"language",lang}}));}catch{}
  }
  static void TestPersonality(){
   foreach(string lang in (IsEskandar?new[]{"fa","az","en"}:new[]{"fa","en"})){
    var c=new Companion();c.SelectLanguage(lang,false);
    foreach(string state in (IsEskandar?GalleryStates:GalleryStates.Concat(new[]{"dance"}))){
     if(state=="idle"){if(c.ChoosePhrase(state)!="")throw new Exception("Idle must be silent");continue;}
     string[] options;
     if(!c.phrases.TryGetValue(state,out options)||options.Length==0)throw new Exception("Missing personality phrase: "+lang+"/"+state);
     for(int i=0;i<20;i++)if(!options.Contains(c.ChoosePhrase(state)))throw new Exception("Invalid selected phrase");
    }
   }
  }

  void RefreshPose(){
   string state=agentEvent;
   if(agentKnown&&!agentPresent)state="offline";
   else if(agentKnown&&agentPresent&&state=="idle"&&connectionKnown&&!connected)state="offline";
   if(DateTime.UtcNow<patUntil&&(state=="idle"||state=="success"))state="petted";
   if(!IsEskandar&&DragReaction){
    if(state!=pose){
     workSince=state=="working"?clock.Elapsed.TotalSeconds:double.PositiveInfinity;pose=state;
     SetDragLabel(state);
     if(transitionActive){
      var color=(Color)ColorConverter.ConvertFromString(EarColor(state));
      transitionTo.Colors[0]=transitionTo.Colors[1]=color;
      transitionTo.Text=label.Text;transitionTo.TextOpacity=status.Visibility==Visibility.Visible?1:0;
     }else ApplyEarColor(avatar,state);
    }
    return;
   }
   VisualPose from=null;
   if(state!=pose){
    if(!IsEskandar&&pose!=""&&SystemParameters.ClientAreaAnimation)from=CaptureVisual();
    transitionActive=false;if(motion!=null)motion.Interval=TimeSpan.FromMilliseconds(33);
    StopDance();StopPipe();StopHardWork();
    if(!IsEskandar)ResetDanceTransforms();
    workSince=state=="working"?clock.Elapsed.TotalSeconds:double.PositiveInfinity;
    resting=sleeping=false;restStarted=DateTime.MaxValue;pose=state;ApplyPose(state);
    nextDance=state=="idle"?DateTime.UtcNow+FirstDance:DateTime.MaxValue;
    if(!IsEskandar)NormalizePoseTarget();
   }
   if(!dancing&&!transitionActive){if(phraseState!=state){phraseState=state;label.Text=ChoosePhrase(state);}status.Visibility=state=="idle"?Visibility.Collapsed:Visibility.Visible;}
   if(from!=null)BeginVisualTransition(from,state);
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
  // Eskandar rests instead of dancing. The same face rig is reused in all scenes.
  bool resting=false,sleeping=false; DateTime restStarted=DateTime.MaxValue; static readonly TimeSpan SleepDelay=TimeSpan.FromSeconds(90);
  // Eskandar communicates status through the entire garment; accessories
  // are intentionally restricted to particular poses.
  static string EskandarClothingColor(string state){
   switch(state){
    case "working":return "#0891B2";
    case "deploying":return "#0284C7";
    case "connecting":return "#06B6D4";
    case "approval_needed":case "pairing":return "#7C3AED";
    case "success":return "#22A447";
    case "warning":return "#F58220";
    case "error":return "#DC2626";
    case "offline":case "unlinked":return "#A63C47";
    case "petted":return "#DB498A";
    case "rest":case "sleep":return "#F4F0E5";
    default:return "#126CA9";
   }
  }
  static Color MixClothing(Color a,Color b,double t){
   return Color.FromRgb((byte)Math.Round(a.R+(b.R-a.R)*t),(byte)Math.Round(a.G+(b.G-a.G)*t),(byte)Math.Round(a.B+(b.B-a.B)*t));
  }
  void ApplyEskandarClothingTint(Color main){
   var light=MixClothing(main,Colors.White,.30);
   var dark=MixClothing(main,Colors.Black,.36);
   var shaded=new LinearGradientBrush(light,dark,new Point(0,0),new Point(1,1));
   shaded.GradientStops.Insert(1,new GradientStop(main,.46));shaded.Freeze();
   var outline=new SolidColorBrush(dark);outline.Freeze();
   foreach(string n in new[]{"EskandarShirtArmL","MajidRightArmShape","EskandarShirtBody","EskandarHomeShirt","EskandarWorkSleeves"}){
    var part=Named<System.Windows.Shapes.Path>(n);part.Fill=shaded;part.Stroke=outline;
   }
   Named<Rectangle>("EskandarWorkShirt").Fill=shaded;
   var collar=Named<System.Windows.Shapes.Path>("EskandarShirtCollar");collar.Fill=new SolidColorBrush(light);collar.Stroke=outline;
   Named<System.Windows.Shapes.Path>("EskandarShirtSeam").Stroke=outline;
  }
  void ApplyEskandarWardrobe(string state){
   if(!IsEskandar)return; ApplyEskandarClothingTint((Color)ColorConverter.ConvertFromString(EskandarClothingColor(state)));
   bool thinking=state=="approval_needed"||state=="pairing";
   bool glasses=thinking||state=="working"||state=="deploying"||state=="success";
   Named<Canvas>("EskandarBeret").Visibility=thinking?Visibility.Visible:Visibility.Collapsed;
   Named<Canvas>("EskandarGlasses").Visibility=glasses?Visibility.Visible:Visibility.Collapsed;
   Brush lenses=Brush(state=="success"?"#99202329":"#185A7790");
   Named<Ellipse>("EskandarLensL").Fill=lenses;Named<Ellipse>("EskandarLensR").Fill=lenses;
  }
  static void TestEskandarWardrobe(){
   var c=new Companion();c.avatar=MakeAvatar();c.reduced=true;
   foreach(string state in GalleryStates.Concat(new[]{"rest","sleep"})){
    c.ApplyPose(state);
    Color expected=(Color)ColorConverter.ConvertFromString(EskandarClothingColor(state));
    foreach(string part in new[]{"EskandarShirtBody","EskandarShirtArmL","MajidRightArmShape","EskandarHomeShirt","EskandarWorkSleeves","EskandarWorkShirt"}){
     var fill=c.Named<Shape>(part).Fill as LinearGradientBrush;
     if(fill==null||fill.GradientStops[1].Color!=expected)throw new Exception("Wardrobe color failed: "+state+"/"+part);
    }
    bool hat=state=="approval_needed"||state=="pairing";
    bool glasses=hat||state=="working"||state=="deploying"||state=="success";
    if((c.Named<Canvas>("EskandarBeret").Visibility==Visibility.Visible)!=hat||(c.Named<Canvas>("EskandarGlasses").Visibility==Visibility.Visible)!=glasses)throw new Exception("Accessory state failed: "+state);
    var lens=c.Named<Ellipse>("EskandarLensL").Fill as SolidColorBrush;
    if(lens==null||lens.Color.A!=(state=="success"?153:24))throw new Exception("Lens tint failed: "+state);
   }
  }
  // Continuous shared-head rig, articulated standing body, and moving furniture layers.
  // Capture the actual displayed frame so even an interrupted transition starts smoothly.
  static readonly string[] EskLayers={"EskandarStanding","EskandarWorkBack","EskandarLaptop","EskandarRestBack","EskandarRestLight","EskandarDream","EskandarBeret","EskandarGlasses","EskandarWaveHand"};
  static readonly string[] EskMoves={"EskandarHeadMove","EskandarBodyMove","EskandarChairMove","EskandarLaptopMove","EskandarSofaMove","EskandarBeretMove","EskandarGlassesMove"};
  static readonly string[] EskRotates={"EskandarHeadTilt","EskandarBodyTilt","MajidHairTilt","MajidDanceArmR","EskandarWaveHandTilt"};
  static readonly string[] EskScales={"EskandarHeadScale","EskandarBodyScale","MajidHairScale"};
  sealed class EskFrame {
   public double[] V; public Color Shirt,Lens; public bool Closed; public Geometry Mouth,Brows;
  }
  EskFrame eskFrom,eskTo; bool eskMoving=false; List<Point[]> eskMouthFrom,eskMouthTo,eskBrowFrom,eskBrowTo;
  double eskStart,eskDuration,nextWave=double.PositiveInfinity,waveStart=double.NaN;
  EskFrame CaptureEskandar(){
   var v=new List<double>();
   foreach(string n in EskLayers){var el=Named<FrameworkElement>(n);v.Add(el.Visibility==Visibility.Visible?el.Opacity:0);}
   foreach(string n in EskMoves){var t=Named<TranslateTransform>(n);v.Add(t.X);v.Add(t.Y);}
   foreach(string n in EskRotates)v.Add(Named<RotateTransform>(n).Angle);
   foreach(string n in EskScales){var t=Named<ScaleTransform>(n);v.Add(t.ScaleX);v.Add(t.ScaleY);}
   v.Add(Named<Ellipse>("PupilL").Height);v.Add(Named<Ellipse>("PupilR").Height);
   var shirt=(LinearGradientBrush)Named<Shape>("EskandarShirtBody").Fill;
   return new EskFrame{V=v.ToArray(),Shirt=shirt.GradientStops[1].Color,Lens=((SolidColorBrush)Named<Ellipse>("EskandarLensL").Fill).Color,Closed=Named<Canvas>("AvatarEyes").Visibility!=Visibility.Visible,Mouth=Named<System.Windows.Shapes.Path>("Mouth").Data.CloneCurrentValue(),Brows=Named<System.Windows.Shapes.Path>("MajidBrows").Data.CloneCurrentValue()};
  }
  static double EskLerp(double a,double b,double u){return a+(b-a)*u;}
  static Color EskBlend(Color a,Color b,double u){
   return Color.FromArgb((byte)Math.Round(EskLerp(a.A,b.A,u)),(byte)Math.Round(EskLerp(a.R,b.R,u)),(byte)Math.Round(EskLerp(a.G,b.G,u)),(byte)Math.Round(EskLerp(a.B,b.B,u)));
  }
  void RenderEskandarTransition(double progress){
   double u=Ease(progress);int i=0;
   Func<double> take=()=>{int k=i++;return EskLerp(eskFrom.V[k],eskTo.V[k],u);};
   foreach(string n in EskLayers){var el=Named<FrameworkElement>(n);double a=take();el.Opacity=a;el.Visibility=a>.001?Visibility.Visible:Visibility.Collapsed;}
   foreach(string n in EskMoves){var t=Named<TranslateTransform>(n);t.X=take();t.Y=take();}
   foreach(string n in EskRotates)Named<RotateTransform>(n).Angle=take();
   foreach(string n in EskScales){var t=Named<ScaleTransform>(n);t.ScaleX=take();t.ScaleY=take();}
   var l=Named<Ellipse>("PupilL");var r=Named<Ellipse>("PupilR");l.Height=take();r.Height=take();Canvas.SetTop(l,139-l.Height/2);Canvas.SetTop(r,139-r.Height/2);
   ApplyEskandarClothingTint(EskBlend(eskFrom.Shirt,eskTo.Shirt,u));
   var lens=new SolidColorBrush(EskBlend(eskFrom.Lens,eskTo.Lens,u));lens.Freeze();
   Named<Ellipse>("EskandarLensL").Fill=lens;Named<Ellipse>("EskandarLensR").Fill=lens;
   Named<System.Windows.Shapes.Path>("Mouth").Data=u<=0?eskFrom.Mouth:u>=1?eskTo.Mouth:Morph(eskMouthFrom,eskMouthTo,u); Named<System.Windows.Shapes.Path>("MajidBrows").Data=u<=0?eskFrom.Brows:u>=1?eskTo.Brows:Morph(eskBrowFrom,eskBrowTo,u); SetEskandarEyesClosed(u<.5?eskFrom.Closed:eskTo.Closed);
  }
  void BeginEskandarTransition(EskFrame from,EskFrame to){
   eskFrom=from;eskTo=to;eskStart=clock.Elapsed.TotalSeconds;eskMouthFrom=SampleGeometry(from.Mouth);eskMouthTo=SampleGeometry(to.Mouth);eskBrowFrom=SampleGeometry(from.Brows);eskBrowTo=SampleGeometry(to.Brows);
   // Larger posture changes are slower; expression-only changes stay responsive.
   bool posture=Math.Abs(from.V[0]-to.V[0])+.0+Math.Abs(from.V[1]-to.V[1])+Math.Abs(from.V[3]-to.V[3])>.1;
   eskDuration=posture?.62:.28;eskMoving=true;RenderEskandarTransition(0);
  }
  bool AdvanceEskandarTransition(){
   if(!eskMoving)return false;
   double t=(!SystemParameters.ClientAreaAnimation||!win.IsVisible)?1:(clock.Elapsed.TotalSeconds-eskStart)/eskDuration;
   RenderEskandarTransition(Math.Min(1,Math.Max(0,t)));
   if(t>=1){eskMoving=false;return false;}return true;
  }
  void ApplyEskandarPoseTarget(string state){
   // Reset scene endpoints, including layers hidden during this pose.
   foreach(string n in EskLayers)Named<FrameworkElement>(n).Opacity=1;
   bool work=state=="working"||state=="deploying",rest=state=="rest"||state=="sleep";
   var bs=Named<ScaleTransform>("EskandarBodyScale");bs.ScaleX=rest?.78:1;bs.ScaleY=rest?.65:work?.76:1;
   Named<RotateTransform>("EskandarBodyTilt").Angle=rest?52:work?8:0;
   var bm=Named<TranslateTransform>("EskandarBodyMove");bm.X=rest?42:0;bm.Y=rest?-5:work?5:0;
   Named<TranslateTransform>("EskandarChairMove").Y=work?0:30;
   Named<TranslateTransform>("EskandarLaptopMove").Y=work?0:38;
   Named<TranslateTransform>("EskandarSofaMove").Y=rest?0:32;
   bool hat=state=="approval_needed"||state=="pairing",glasses=hat||work||state=="success";
   Named<TranslateTransform>("EskandarBeretMove").Y=hat?0:-17;
   Named<TranslateTransform>("EskandarGlassesMove").Y=glasses?0:-10;
   Named<RotateTransform>("MajidDanceArmR").Angle=0;
   Named<RotateTransform>("EskandarWaveHandTilt").Angle=0;
   Named<System.Windows.Shapes.Path>("EskandarWaveHand").Visibility=Visibility.Collapsed;
  }
  void EskandarWaveFrame(double t){
   double raise=Ease(t/.35)*(1-Ease((t-1.10)/.35));
   double angle=raise*(-67+10*Math.Sin((t-.35)*Math.PI*5));
   Named<RotateTransform>("MajidDanceArmR").Angle=angle;
   Named<RotateTransform>("EskandarWaveHandTilt").Angle=angle;
   var hand=Named<System.Windows.Shapes.Path>("EskandarWaveHand");hand.Opacity=raise;hand.Visibility=raise>.01?Visibility.Visible:Visibility.Collapsed;
  }
  void UpdateEskandarWave(){
   double now=clock.Elapsed.TotalSeconds;
   bool can=SystemParameters.ClientAreaAnimation&&win.IsVisible&&!win.IsMouseCaptureWithin&&!resting&&!sleeping&&!eskMoving&&(pose=="idle"||pose=="approval_needed");
   if(!can){
    if(!double.IsNaN(waveStart)){EskandarWaveFrame(0);waveStart=double.NaN;}
    nextWave=double.PositiveInfinity;return;
   }
   if(double.IsPositiveInfinity(nextWave))nextWave=now+rng.Next(9,19);
   if(double.IsNaN(waveStart)&&now>=nextWave)waveStart=now;
   if(!double.IsNaN(waveStart)){
    double t=now-waveStart;EskandarWaveFrame(Math.Min(1.45,t));
    if(t>=1.45){waveStart=double.NaN;nextWave=now+rng.Next(18,33);}
   }
  }
  static void TestEskandarTransitions(){
   var c=new Companion();c.avatar=MakeAvatar();c.reduced=true;
   string[] states={"idle","working","rest","sleep","approval_needed","success","error"};
   foreach(string a in states)foreach(string b in states){
    c.ApplyPose(a);var from=c.CaptureEskandar();c.ApplyPose(b);var to=c.CaptureEskandar();
    c.BeginEskandarTransition(from,to);
    var initial=c.CaptureEskandar();
    for(int k=0;k<from.V.Length;k++)if(Math.Abs(from.V[k]-initial.V[k])>1e-6)throw new Exception("Initial jump "+a+"/"+b+"/"+k);
    c.RenderEskandarTransition(.5);var mid=c.CaptureEskandar();
    for(int k=0;k<from.V.Length;k++)if(Math.Abs(mid.V[k]-(from.V[k]+to.V[k])/2)>1e-6)throw new Exception("Midpoint failed "+k);
    c.ApplyPose("idle");var interrupt=c.CaptureEskandar();c.BeginEskandarTransition(mid,interrupt);
    var resumed=c.CaptureEskandar();
    for(int k=0;k<mid.V.Length;k++)if(Math.Abs(mid.V[k]-resumed.V[k])>1e-6)throw new Exception("Interrupt jump "+k);
    c.RenderEskandarTransition(1);c.eskMoving=false;
   }
   c.ApplyPose("idle");c.EskandarWaveFrame(.65);
   if(c.Named<RotateTransform>("MajidDanceArmR").Angle>-50||c.Named<System.Windows.Shapes.Path>("EskandarWaveHand").Visibility!=Visibility.Visible)throw new Exception("Wave not raised");
   c.EskandarWaveFrame(1.45);
   if(Math.Abs(c.Named<RotateTransform>("MajidDanceArmR").Angle)>1e-6||c.Named<System.Windows.Shapes.Path>("EskandarWaveHand").Visibility!=Visibility.Collapsed)throw new Exception("Wave reset failed");
  }

  void ApplyEskandarScene(string state){
   if(!IsEskandar)return;
   bool work=state=="working"||state=="deploying";
   bool sleep=state=="sleep"; bool rest=state=="rest"||sleep; Named<Canvas>("EskandarDream").Visibility=sleep?Visibility.Visible:Visibility.Collapsed; Named<TranslateTransform>("EskandarDreamFloat").Y=0;
   Named<Canvas>("EskandarStanding").Visibility=work||rest?Visibility.Collapsed:Visibility.Visible;
   Named<Canvas>("EskandarWorkBack").Visibility=work?Visibility.Visible:Visibility.Collapsed;
   Named<Canvas>("EskandarLaptop").Visibility=work?Visibility.Visible:Visibility.Collapsed;
   Named<Canvas>("EskandarRestBack").Visibility=rest?Visibility.Visible:Visibility.Collapsed;
   Named<Rectangle>("EskandarRestLight").Visibility=rest?Visibility.Visible:Visibility.Collapsed;
   Named<Rectangle>("EskandarLaptopLight").Fill=Brush(EarColor(state));
   var scale=Named<ScaleTransform>("EskandarHeadScale");
   scale.ScaleX=scale.ScaleY=rest?.62:work?.82:1;
   Named<RotateTransform>("EskandarHeadTilt").Angle=rest?25:0;
   var move=Named<TranslateTransform>("EskandarHeadMove");
   move.X=rest?60:0;move.Y=rest?43:work?20:0;
  }
  void SetEskandarEyesClosed(bool closed){
   if(!IsEskandar)return;
   var v=closed?Visibility.Collapsed:Visibility.Visible;
   Named<Canvas>("AvatarEyes").Visibility=v;
   Named<System.Windows.Shapes.Path>("EskandarEyeWhiteL").Visibility=v;
   Named<System.Windows.Shapes.Path>("EskandarEyeWhiteR").Visibility=v;
   Named<System.Windows.Shapes.Path>("AvatarBlink").Visibility=closed?Visibility.Visible:Visibility.Collapsed;
  }
  void UpdateEskandarRest(){
   if(!IsEskandar)return;
   var now=DateTime.UtcNow;
   if(!danceEnabled||pose!="idle"||!win.IsVisible||win.IsMouseCaptureWithin){
    if(resting||sleeping){resting=sleeping=false;restStarted=DateTime.MaxValue;ApplyPose(pose);}
    nextDance=DateTime.MaxValue;return;
   }
   if(nextDance==DateTime.MaxValue)nextDance=now+FirstDance;
   if(!resting&&now>=nextDance){resting=true;restStarted=now;ApplyPose("rest");} if(resting&&!sleeping&&now-restStarted>=SleepDelay){sleeping=true;ApplyPose("sleep");}
  }
  static void TestEskandarScenes(){
   if(!IsEskandar)return;
   var c=new Companion();c.avatar=MakeAvatar();c.reduced=true;
   c.ApplyPose("working");
   if(c.Named<Canvas>("EskandarLaptop").Visibility!=Visibility.Visible||c.Named<Canvas>("EskandarStanding").Visibility!=Visibility.Collapsed)throw new Exception("Work scene failed");
   c.ApplyPose("rest");
   if(c.Named<Canvas>("EskandarRestBack").Visibility!=Visibility.Visible||c.Named<Canvas>("EskandarLaptop").Visibility!=Visibility.Collapsed)throw new Exception("Rest scene failed");
   c.ApplyPose("sleep");if(c.Named<Canvas>("EskandarDream").Visibility!=Visibility.Visible||c.Named<Canvas>("AvatarEyes").Visibility!=Visibility.Collapsed||c.Named<System.Windows.Shapes.Path>("AvatarBlink").Visibility!=Visibility.Visible)throw new Exception("Sleep scene failed");
   c.ApplyPose("error");if(c.Named<Canvas>("EskandarDream").Visibility!=Visibility.Collapsed||c.Named<Canvas>("AvatarEyes").Visibility!=Visibility.Visible)throw new Exception("Wake failed");
   if(c.Named<Canvas>("EskandarRestBack").Visibility!=Visibility.Collapsed||c.Named<Canvas>("EskandarStanding").Visibility!=Visibility.Visible)throw new Exception("Rest interrupt failed");
  }
  void ApplyPose(string state){
   EskFrame before=null; if(IsEskandar&&win!=null&&win.IsVisible&&SystemParameters.ClientAreaAnimation)before=CaptureEskandar();
   ApplyEarColor(avatar,state);ApplyEskandarScene(state);ApplyEskandarWardrobe(state);if(IsEskandar){ApplyEskandarPoseTarget(state);waveStart=double.NaN;nextWave=double.PositiveInfinity;eskMoving=false;}
   var l=Named<Ellipse>("PupilL");var r=Named<Ellipse>("PupilR");
   var hl=Named<Ellipse>("MajidHighlightL");var hr=Named<Ellipse>("MajidHighlightR");
   var hair=Named<RotateTransform>("MajidHairTilt");var scale=Named<ScaleTransform>("MajidHairScale");
   var smoke=Named<Canvas>("MajidSmoke");var mouth=Named<System.Windows.Shapes.Path>("Mouth");var brows=Named<System.Windows.Shapes.Path>("MajidBrows");
   double h=34,rh=34,tilt=0,stretch=1;string color="#43D9FF",m="M136 172Q150 187 164 172",b="";
   switch(state){
    case "sleep":case "rest":h=rh=10;tilt=-3;stretch=.98;break;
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
   if(IsEskandar){color="#37251F";h=Math.Min(h,19);rh=Math.Min(rh,19);if(b.Length==0)b="M98 123Q114 106 133 119M166 119Q185 105 204 121";m="M136 184Q150 193 164 184";if(state=="error"||state=="offline")m="M138 191Q150 181 162 191";if(state=="approval_needed")b="M98 119Q114 100 134 114M166 124Q186 117 204 123";} l.Height=h;r.Height=rh;Canvas.SetTop(l,(IsEskandar?139:145)-h/2);Canvas.SetTop(r,(IsEskandar?139:145)-rh/2);l.Fill=r.Fill=Brush(color);
   if(hl!=null)hl.Visibility=h>=(IsEskandar?16:17)?Visibility.Visible:Visibility.Collapsed;
   if(hr!=null)hr.Visibility=rh>=(IsEskandar?16:17)?Visibility.Visible:Visibility.Collapsed;
   if(!IsEskandar)PositionEyeHighlights(0,0);
   mouth.Data=Geometry.Parse(m);mouth.Stroke=Brush(IsEskandar?"#7A3C34":color);
   if(brows!=null){brows.Visibility=b.Length>0?Visibility.Visible:Visibility.Collapsed;if(b.Length>0){brows.Data=Geometry.Parse(b);brows.Stroke=Brush(IsEskandar?"#33221B":color);}}
   if(IsEskandar)SetEskandarEyesClosed(state=="sleep");
   scale.BeginAnimation(ScaleTransform.ScaleYProperty,null);hair.Angle=tilt;scale.ScaleY=stretch;
   if(smoke!=null)smoke.Visibility=state=="error"&&!reduced?Visibility.Visible:Visibility.Collapsed;
   if(IsEskandar&&!reduced&&(state=="success"||state=="petted"||state=="warning"||state=="error")){
    var a=new DoubleAnimation(stretch,1.24,new Duration(TimeSpan.FromMilliseconds(220))){AutoReverse=true,RepeatBehavior=new RepeatBehavior(2.0),FillBehavior=FillBehavior.Stop};
    scale.BeginAnimation(ScaleTransform.ScaleYProperty,a);
   }
   if(before!=null)BeginEskandarTransition(before,CaptureEskandar());
  }
  // Silent idle dance. Independent of Ragna's reduced-motion preference,
  // but always respects the Windows accessibility animation switch.
  bool danceEnabled=true,dancing=false;
  DateTime nextDance=DateTime.MaxValue,danceStart;
  static readonly TimeSpan FirstDance=TimeSpan.FromSeconds(45),DanceLength=TimeSpan.FromSeconds(8),DanceBreak=TimeSpan.FromSeconds(90);
  bool CanDance(){return !IsEskandar&&!transitionActive&&danceEnabled&&SystemParameters.ClientAreaAnimation&&pose=="idle"&&win!=null&&win.IsVisible&&!win.IsMouseCaptureWithin;}
  void SetDanceEnabled(bool enabled){
   danceEnabled=enabled;
   try{File.WriteAllText(Path.Combine(Home,"dance.json"),Json.Serialize(new Dictionary<string,bool>{{"enabled",enabled}}));}catch{}
   StopDance();
   nextDance=enabled&&pose=="idle"?DateTime.UtcNow+FirstDance:DateTime.MaxValue;
  }
  void StartDance(DateTime now){
   if(!CanDance())return;StopPipe();
   dancing=true;danceStart=now;
   Named<Canvas>("MajidShapo").Visibility=Visibility.Visible;
   Named<Canvas>("AvatarEyes").Visibility=Visibility.Visible;
   Named<System.Windows.Shapes.Path>("AvatarBlink").Visibility=Visibility.Collapsed;
   label.Text=ChoosePhrase("dance");status.Visibility=Visibility.Visible;
   DanceFrame(0);
  }
  // Deliberate, smooth poses on the two main accents of each 6/8 bar.
  // No high-frequency oscillation on the subdivisions: they are implied by steps.
  static double Ease(double x){x=Math.Max(0,Math.Min(1,x));return x*x*(3-2*x);}
  // t, body lean, x shift, knee dip, left arm, right arm, shoulder, left foot, right foot, salute
  static readonly double[][] DanceKeys={
   new double[]{0,0,0,0,0,0,0,0,0,0},
   new double[]{.5,-4,-5,2,12,-10,0,0,0,1},
   new double[]{1,-4,-5,2,12,-10,0,0,0,1},
   new double[]{1.5,2,6,0,20,-28,-1,0,3,0},
   new double[]{2,3,8,2,28,-14,-2,0,0,0},
   new double[]{2.5,-3,-8,0,14,-28,2,3,0,0},
   new double[]{3,-3,-8,2,16,-25,2,0,0,0},
   new double[]{3.5,1,4,0,35,-32,0,0,2,0},
   new double[]{4,3,7,2,42,-42,-1,0,0,0},
   new double[]{4.5,-2,-6,0,28,-48,1,3,0,0},
   new double[]{5,-3,-7,2,42,-42,1,0,0,0},
   new double[]{5.5,2,6,0,22,-18,-1,0,3,0},
   new double[]{6,3,8,2,30,-15,-2,0,0,0},
   new double[]{6.5,-2,-5,0,18,-20,1,2,0,0},
   new double[]{7,-4,-5,2,12,-10,0,0,0,1},
   new double[]{7.5,-4,-5,2,12,-10,0,0,0,1},
   new double[]{8,0,0,0,0,0,0,0,0,0}
  };
  void DanceFrame(double t){
   t=Math.Max(0,Math.Min(8,t));
   int k=Math.Min(DanceKeys.Length-2,(int)(t*2));
   var a=DanceKeys[k];var b=DanceKeys[k+1];
   double u=Ease((t-a[0])/(b[0]-a[0]));
   var p=new double[10];
   for(int i=1;i<p.Length;i++)p[i]=a[i]+(b[i]-a[i])*u;
   double greeting=p[9];
   Named<RotateTransform>("MajidDanceBody").Angle=p[1];
   var bounce=Named<TranslateTransform>("MajidDanceBounce");
   bounce.X=p[2];bounce.Y=p[3];
   Named<RotateTransform>("MajidDanceArmL").Angle=p[4];
   Named<RotateTransform>("MajidDanceArmR").Angle=p[5];
   Named<TranslateTransform>("MajidShoulderL").Y=-p[6];
   Named<TranslateTransform>("MajidShoulderR").Y=p[6];
   // The original short arm rotates at its own shoulder. No replacement geometry,
   // scaling, crossfade or elongated arm is used for the greeting.
   Named<RotateTransform>("MajidDanceArmR").Angle=p[5]*(1-greeting)-112*greeting;
   var footL=Named<TranslateTransform>("MajidDanceFootL");
   var footR=Named<TranslateTransform>("MajidDanceFootR");
   footL.X=-p[7]*1.8;footL.Y=-p[7];
   footR.X=p[8]*1.8;footR.Y=-p[8];
   Named<RotateTransform>("MajidHairSway").Angle=p[1]*.22;
   // A gentle floating hat entrance and exit, independent of the short arms.
   double enter=Ease(t/.65),leave=Ease((t-7.35)/.65);
   double hatPresence=enter*(1-leave);
   Named<Canvas>("MajidShapo").Opacity=hatPresence;
   var arrival=Named<ScaleTransform>("MajidShapoArrival");
   arrival.ScaleX=arrival.ScaleY=.83+.17*hatPresence;
   var lift=Named<TranslateTransform>("MajidShapoLift");
   lift.X=-19*(1-enter)+19*leave;
   lift.Y=-28*(1-enter)-28*leave-greeting;
   Named<RotateTransform>("MajidShapoTilt").Angle=-7-p[1]*.35-4*greeting-13*(1-enter)+13*leave;
   var gaze=Named<TranslateTransform>("AvatarGaze");gaze.X=p[2]*.25;gaze.Y=greeting;
  }

  void ResetDanceTransforms(){
   foreach(string name in new[]{"MajidDanceBody","MajidDanceArmL","MajidDanceArmR","MajidHairSway","MajidShapoTilt"})Named<RotateTransform>(name).Angle=0;
   foreach(string name in new[]{"MajidDanceBounce","MajidShapoLift","MajidDanceFootL","MajidDanceFootR","AvatarGaze","MajidShoulderL","MajidShoulderR"}){
    var move=Named<TranslateTransform>(name);move.X=move.Y=0;
   }
   Named<System.Windows.Shapes.Path>("MajidRightArmShape").Opacity=1;
   Named<Canvas>("MajidShapo").Opacity=0;
   var arrival=Named<ScaleTransform>("MajidShapoArrival");arrival.ScaleX=arrival.ScaleY=1;
   Named<Canvas>("MajidShapo").Visibility=Visibility.Collapsed;
  }

  void StopDance(){
   if(!dancing)return;
   dancing=false;ResetDanceTransforms();phraseState=null;
   if(pose=="idle"){label.Text="";status.Visibility=Visibility.Collapsed;}
  }
  void UpdateDance(){
   var now=DateTime.UtcNow;
   if(!CanDance()){
    StopDance();
    if(pose!="idle"||!danceEnabled)nextDance=DateTime.MaxValue;
    else nextDance=now+FirstDance;
    return;
   }
   if(dancing){
    double t=(now-danceStart).TotalSeconds;
    if(t>=DanceLength.TotalSeconds){StopDance();nextDance=now+DanceBreak;}
    else DanceFrame(Math.Max(0,t));
   }else if(nextDance==DateTime.MaxValue)nextDance=now+FirstDance;
   else if(now>=nextDance)StartDance(now);
  }
  static void TestDance(){
   var c=new Companion();c.avatar=MakeAvatar(); if(c.Named<Canvas>("MajidShapo").Visibility!=Visibility.Collapsed)throw new Exception("Hat visible at rest"); c.Named<Canvas>("MajidShapo").Visibility=Visibility.Visible;
   double lastBody=0,lastX=0,lastShoulder=0; for(int i=0;i<=480;i++){c.DanceFrame(i/60.0);double body=c.Named<RotateTransform>("MajidDanceBody").Angle,x=c.Named<TranslateTransform>("MajidDanceBounce").X,shoulder=c.Named<TranslateTransform>("MajidShoulderL").Y;if(i>0&&(Math.Abs(body-lastBody)>.5||Math.Abs(x-lastX)>1||Math.Abs(shoulder-lastShoulder)>.3))throw new Exception("Jerky dance transition");lastBody=body;lastX=x;lastShoulder=shoulder;}
   c.DanceFrame(0);if(c.Named<Canvas>("MajidShapo").Opacity!=0)throw new Exception("Hat entrance starts visible");
   c.DanceFrame(.325);double entering=c.Named<Canvas>("MajidShapo").Opacity;if(entering<=0||entering>=1)throw new Exception("Hat entrance not interpolated");
   c.DanceFrame(.7);if(c.Named<Canvas>("MajidShapo").Opacity!=1||c.Named<RotateTransform>("MajidDanceArmR").Angle>-90)throw new Exception("Missing short-arm greeting");
   c.DanceFrame(7.675);double leaving=c.Named<Canvas>("MajidShapo").Opacity;if(leaving<=0||leaving>=1)throw new Exception("Hat exit not interpolated");
   c.DanceFrame(8);if(c.Named<Canvas>("MajidShapo").Opacity>1e-8)throw new Exception("Hat exit not transparent");
   c.DanceFrame(2.4);
   if(Math.Abs(c.Named<RotateTransform>("MajidDanceArmL").Angle)<.01)throw new Exception("Dance arm did not move");
   c.ResetDanceTransforms();
   if(c.Named<RotateTransform>("MajidDanceBody").Angle!=0||c.Named<TranslateTransform>("MajidDanceBounce").Y!=0||c.Named<RotateTransform>("MajidDanceArmL").Angle!=0||c.Named<RotateTransform>("MajidDanceArmR").Angle!=0)throw new Exception("Dance reset failed"); if(c.Named<Canvas>("MajidShapo").Visibility!=Visibility.Collapsed||c.Named<RotateTransform>("MajidShapoTilt").Angle!=0||c.Named<TranslateTransform>("MajidDanceFootL").Y!=0||c.Named<TranslateTransform>("MajidDanceFootR").Y!=0)throw new Exception("Hat or foot reset failed");
  }

  // Majid-only extended work animation; keep the original short arm geometry.
  bool hardWorkEnabled=true,hardWorking=false;
  double workSince=double.PositiveInfinity;
  static bool LongWork(string state,double elapsed){return state=="working"&&elapsed>=8;}
  void SetHardWorkEnabled(bool enabled){
   hardWorkEnabled=enabled;
   try{File.WriteAllText(Path.Combine(Home,"hardwork.json"),Json.Serialize(new Dictionary<string,bool>{{"enabled",enabled}}));}catch{}
   if(!enabled)StopHardWork();
  }
  void HardWorkFrame(double t,bool animate){
   var tool=Named<Canvas>("MajidWorkWrench");tool.Visibility=Visibility.Visible;tool.Opacity=animate?Ease(t/.18):1;
   double env=animate?Ease(t/.4):1;
   double phase=2*Math.PI*t/1.35;
   double step=animate?Math.Sin(phase)*env:0;
   double liftL=animate?Math.Pow(Math.Max(0,Math.Sin(phase)),2)*env:0;
   double liftR=animate?Math.Pow(Math.Max(0,-Math.Sin(phase)),2)*env:0;
   Named<RotateTransform>("MajidDanceBody").Angle=2.5*step;
   var body=Named<TranslateTransform>("MajidDanceBounce");body.X=6*step;body.Y=-2*(liftL+liftR);
   var l=Named<TranslateTransform>("MajidDanceFootL");l.X=-5*step;l.Y=-9*liftL;
   var r=Named<TranslateTransform>("MajidDanceFootR");r.X=5*step;r.Y=-9*liftR;
   Named<RotateTransform>("MajidDanceArmL").Angle=env*12*step;
   double grip=-18*env+3*step;
   Named<RotateTransform>("MajidDanceArmR").Angle=grip;
   Named<RotateTransform>("MajidWrenchArm").Angle=grip;
   Named<RotateTransform>("MajidHairSway").Angle=1.5*step;
   Named<Canvas>("AvatarEyes").Visibility=Visibility.Visible;
   Named<System.Windows.Shapes.Path>("AvatarBlink").Visibility=Visibility.Collapsed;
  }
  void StopHardWork(){
   if(IsEskandar||!hardWorking)return;
   hardWorking=false;ResetDanceTransforms();
   Named<Canvas>("MajidWorkWrench").Visibility=Visibility.Collapsed;
   Named<Canvas>("MajidWorkWrench").Opacity=0;
   Named<RotateTransform>("MajidWrenchArm").Angle=0;
  }
  bool UpdateHardWork(){
   if(IsEskandar)return false;
   double elapsed=clock.Elapsed.TotalSeconds-workSince;
   if(!hardWorkEnabled||!LongWork(pose,elapsed)||!win.IsVisible||win.IsMouseCaptureWithin){
    StopHardWork();return false;
   }
   hardWorking=true;
   HardWorkFrame(elapsed-8,SystemParameters.ClientAreaAnimation);
   return true;
  }
  static void TestHardWork(){
   if(LongWork("working",7.99)||!LongWork("working",8)||LongWork("idle",10)||LongWork("error",10))throw new Exception("Work threshold failed");
   var c=new Companion();c.avatar=MakeAvatar();c.ApplyPose("working");
   if(c.Named<Canvas>("MajidWorkWrench").Visibility!=Visibility.Collapsed)throw new Exception("Tool visible at rest");
   c.hardWorking=true;
   for(int i=0;i<240;i++){c.HardWorkFrame(i/60.0,true);if(c.Named<RotateTransform>("MajidWrenchArm").Angle!=c.Named<RotateTransform>("MajidDanceArmR").Angle)throw new Exception("Grip detached");}
   c.HardWorkFrame(.34,true);if(c.Named<TranslateTransform>("MajidDanceFootL").Y>=0)throw new Exception("Foot does not step");
   c.HardWorkFrame(1,false);if(c.Named<TranslateTransform>("MajidDanceFootL").Y!=0||c.Named<TranslateTransform>("MajidDanceFootR").Y!=0)throw new Exception("Reduced motion failed");
   c.StopHardWork();
   if(c.Named<Canvas>("MajidWorkWrench").Visibility!=Visibility.Collapsed||c.Named<RotateTransform>("MajidDanceArmR").Angle!=0)throw new Exception("Hard work cleanup failed");
  }
  static void ExportHardWork(string output){
   var c=new Companion();c.avatar=MakeAvatar();c.ApplyPose("working");
   var visual=new DrawingVisual();
   using(var dc=visual.RenderOpen()){
    dc.DrawRectangle(Brush("#F1F5F9"),null,new Rect(0,0,960,398));
    DrawText(dc,"MAJID / HARD WORKING",24,16,16,"#C2410C",true);
    DrawText(dc,"On the job",24,39,30,"#0F172A",true);
    double[] frames={.34,.68,1.02};
    for(int i=0;i<frames.Length;i++){
     c.HardWorkFrame(frames[i],true);
     c.avatar.Measure(new Size(300,300));c.avatar.Arrange(new Rect(0,0,300,300));c.avatar.UpdateLayout();
     var im=new RenderTargetBitmap(600,600,192,192,PixelFormats.Pbgra32);im.Render(c.avatar);
     double x=24+i*310;dc.DrawRoundedRectangle(Brush("#FFFFFF"),null,new Rect(x,90,292,290),16,16);
     dc.DrawImage(im,new Rect(x+10,92,272,272));
    }
   }
   var sheet=new RenderTargetBitmap(960,398,96,96,PixelFormats.Pbgra32);sheet.Render(visual);SavePng(sheet,output);
  }
  // Optional silent cartoon pipe break, only for Majid and only while idle.
  bool pipeEnabled=true,pipeActive=false;
  double pipeStart,nextPipe=double.PositiveInfinity;
  const double PipeDuration=12;
  bool CanPipe(){return !IsEskandar&&!transitionActive&&pipeEnabled&&pose=="idle"&&!dancing&&win!=null&&win.IsVisible&&!win.IsMouseCaptureWithin;}
  void SetPipeEnabled(bool enabled){
   pipeEnabled=enabled;
   try{File.WriteAllText(Path.Combine(Home,"pipe.json"),Json.Serialize(new Dictionary<string,bool>{{"enabled",enabled}}));}catch{}
   if(!enabled)StopPipe();
   nextPipe=enabled?clock.Elapsed.TotalSeconds+120:double.PositiveInfinity;
  }
  void StartPipe(){
   if(!CanPipe())return;
   pipeActive=true;pipeStart=clock.Elapsed.TotalSeconds;PipeFrame(0,SystemParameters.ClientAreaAnimation);
   label.Text="";status.Visibility=Visibility.Collapsed;
  }
  void PipeFrame(double t,bool animate){
   var pipe=Named<Canvas>("MajidPipe");
   double presence=animate?Ease(t/.65)*Ease((PipeDuration-t)/.65):1;
   pipe.Visibility=Visibility.Visible;pipe.Opacity=presence;
   var move=Named<TranslateTransform>("MajidPipeMove");move.X=0;move.Y=animate?8*(1-presence):0;
   var puff=Named<Canvas>("MajidPipePuffs");puff.Visibility=Visibility.Visible;
   double phase=(t%4)/4;
   // Maintain a visible plume even when reduced motion is requested.
   // Slow drift and a continuous opacity envelope avoid flicker.
   double breath=.5-.5*Math.Cos(2*Math.PI*phase);
   puff.Opacity=animate?(.74+.26*breath):.85;
   var rise=Named<TranslateTransform>("MajidPipePuffRise");
   rise.X=animate?3*Math.Sin(2*Math.PI*phase):0;
   rise.Y=animate?-9*breath:0;
   Named<Ellipse>("MajidPipeEmber").Opacity=animate?(.72+.28*breath):.9;
   Named<RotateTransform>("MajidHairSway").Angle=animate?Math.Sin(t*1.1)*.8:0;
   Named<Canvas>("AvatarEyes").Visibility=Visibility.Visible;
   Named<System.Windows.Shapes.Path>("AvatarBlink").Visibility=Visibility.Collapsed;
  }
  void StopPipe(){
   if(IsEskandar||!pipeActive)return;
   pipeActive=false;
   Named<Canvas>("MajidPipe").Visibility=Visibility.Collapsed;
   Named<Canvas>("MajidPipe").Opacity=0;
   Named<Canvas>("MajidPipePuffs").Opacity=0;
   Named<RotateTransform>("MajidHairSway").Angle=0;
   nextPipe=clock.Elapsed.TotalSeconds+150+rng.Next(0,91);
  }
  bool UpdatePipe(){
   if(IsEskandar)return false;
   double now=clock.Elapsed.TotalSeconds;
   if(!CanPipe()){StopPipe();if(pose!="idle")nextPipe=double.PositiveInfinity;return false;}
   if(pipeActive){
    if(now-pipeStart>=PipeDuration){StopPipe();return false;}
    PipeFrame(now-pipeStart,SystemParameters.ClientAreaAnimation);return true;
   }
   if(double.IsPositiveInfinity(nextPipe))nextPipe=now+120+rng.Next(0,61);
   else if(now>=nextPipe){StartPipe();return pipeActive;}
   return false;
  }
  static void TestPipe(){
   var c=new Companion();c.avatar=MakeAvatar();
   if(c.Named<Canvas>("MajidPipe").Visibility!=Visibility.Collapsed)throw new Exception("Pipe visible at rest");
   c.pipeActive=true;c.PipeFrame(.325,true);
   double opacity=c.Named<Canvas>("MajidPipe").Opacity;
   if(opacity<=0||opacity>=1)throw new Exception("Pipe entrance failed");
   c.PipeFrame(2,true);if(c.Named<Canvas>("MajidPipePuffs").Opacity<.95||c.Named<Ellipse>("MajidPipeEmber").Opacity<.95)throw new Exception("Smoke or ember visibility failed");
   c.PipeFrame(3,false);if(c.Named<Canvas>("MajidPipePuffs").Opacity<.8||c.Named<TranslateTransform>("MajidPipePuffRise").Y!=0||c.Named<TranslateTransform>("MajidPipePuffRise").X!=0)throw new Exception("Static smoke accessibility failed");
   c.PipeFrame(12,true);if(c.Named<Canvas>("MajidPipe").Opacity>1e-8)throw new Exception("Pipe exit failed");
   c.StopPipe();if(c.Named<Canvas>("MajidPipe").Visibility!=Visibility.Collapsed||c.pipeActive)throw new Exception("Pipe cleanup failed");
  }
  static void ExportPipe(string output){
   var c=new Companion();c.avatar=MakeAvatar();c.ApplyPose("idle");c.PipeFrame(2,true);
   c.avatar.Measure(new Size(300,300));c.avatar.Arrange(new Rect(0,0,300,300));c.avatar.UpdateLayout();
   var im=new RenderTargetBitmap(600,600,192,192,PixelFormats.Pbgra32);im.Render(c.avatar);SavePng(im,output);
  }
  // Majid visual transitions are local; Agent state changes immediately.
  static readonly string[] PoseColors={"MajidEarL","MajidEarR","PupilL","PupilR","Mouth","MajidBrows"};
  static readonly string[] PoseFades={"MajidHighlightL","MajidHighlightR","MajidBrows","MajidSmoke","MajidShapo","MajidPipe","MajidWorkWrench","MajidPipePuffs"};
  static readonly string[] PoseAngles={"MajidHairTilt","MajidHairSway","MajidDanceBody","MajidDanceArmL","MajidDanceArmR","MajidShapoTilt","MajidWrenchArm"};
  static readonly string[] PoseMoves={"MajidDanceBounce","MajidDanceFootL","MajidDanceFootR","MajidShoulderL","MajidShoulderR","AvatarGaze","MajidShapoLift","MajidPipeMove","MajidWrenchMove"};
  static readonly string[] PoseScales={"MajidHairScale","MajidShapoArrival"};
  sealed class VisualPose {
   public double[] Eyes=new double[4];
   public Color[] Colors=new Color[PoseColors.Length];
   public double[] Fades=new double[PoseFades.Length],Angles=new double[PoseAngles.Length];
   public double[] Moves=new double[PoseMoves.Length*2],Scales=new double[PoseScales.Length*2];
   public Geometry Mouth,Brows;
   public string Text="";
   public double TextOpacity;
  }
  VisualPose transitionFrom,transitionTo;
  double transitionAt,transitionSeconds;
  bool transitionActive=false;
  static double Blend(double a,double b,double k){return a+(b-a)*k;}
  static Color BlendColor(Color a,Color b,double k){
   return Color.FromArgb((byte)Math.Round(Blend(a.A,b.A,k)),(byte)Math.Round(Blend(a.R,b.R,k)),(byte)Math.Round(Blend(a.G,b.G,k)),(byte)Math.Round(Blend(a.B,b.B,k)));
  }
  VisualPose CaptureVisual(){
   var p=new VisualPose();
   var l=Named<Ellipse>("PupilL");var r=Named<Ellipse>("PupilR");
   p.Eyes[0]=l.Height;p.Eyes[1]=r.Height;p.Eyes[2]=Canvas.GetTop(l);p.Eyes[3]=Canvas.GetTop(r);
   for(int i=0;i<PoseColors.Length;i++){
    var s=Named<Shape>(PoseColors[i]);var brush=(SolidColorBrush)(s is System.Windows.Shapes.Path?s.Stroke:s.Fill);
    p.Colors[i]=brush.Color;
   }
   for(int i=0;i<PoseFades.Length;i++){var e=Named<FrameworkElement>(PoseFades[i]);p.Fades[i]=e.Visibility==Visibility.Visible?e.Opacity:0;}
   for(int i=0;i<PoseAngles.Length;i++)p.Angles[i]=Named<RotateTransform>(PoseAngles[i]).Angle;
   for(int i=0;i<PoseMoves.Length;i++){var v=Named<TranslateTransform>(PoseMoves[i]);p.Moves[i*2]=v.X;p.Moves[i*2+1]=v.Y;}
   for(int i=0;i<PoseScales.Length;i++){var v=Named<ScaleTransform>(PoseScales[i]);p.Scales[i*2]=v.ScaleX;p.Scales[i*2+1]=v.ScaleY;}
   p.Mouth=Named<System.Windows.Shapes.Path>("Mouth").Data.CloneCurrentValue();
   p.Brows=Named<System.Windows.Shapes.Path>("MajidBrows").Data.CloneCurrentValue();
   if(label!=null&&status!=null){p.Text=label.Text;p.TextOpacity=status.Visibility==Visibility.Visible?status.Opacity:0;}
   return p;
  }
  // Sample each open or closed path figure separately: no abrupt switch between smile,
  // flat mouth and round mouth, and no line joining the two eyebrows.
  static List<Point[]> SampleGeometry(Geometry source){
   var samples=new List<Point[]>();
   foreach(var f in PathGeometry.CreateFromGeometry(source).Figures){
    var g=new PathGeometry(new[]{f.CloneCurrentValue()});
    var points=new Point[17];
    for(int j=0;j<points.Length;j++){Point q,tangent;g.GetPointAtFractionLength(j/16.0,out q,out tangent);points[j]=q;}
    samples.Add(points);
   }
   return samples;
  }
  List<Point[]> mouthFrom,mouthTo,browFrom,browTo;
  static Geometry Morph(List<Point[]> a,List<Point[]> b,double k){
   if(a.Count==0||b.Count==0)return Geometry.Empty;
   var result=new StreamGeometry();
   using(var ctx=result.Open()){
    for(int i=0;i<Math.Max(a.Count,b.Count);i++){
     var x=a[Math.Min(i,a.Count-1)];var y=b[Math.Min(i,b.Count-1)];
     var points=new List<Point>();
     for(int j=0;j<x.Length;j++)points.Add(new Point(Blend(x[j].X,y[j].X,k),Blend(x[j].Y,y[j].Y,k)));
     ctx.BeginFigure(points[0],false,false);ctx.PolyLineTo(points.Skip(1).ToList(),true,false);
    }
   }
   result.Freeze();return result;
  }
  void NormalizePoseTarget(){
   // Clear temporary opacity from a possibly interrupted transition before capture.
   foreach(string n in new[]{"MajidHighlightL","MajidHighlightR","MajidBrows","MajidSmoke"}){
    var e=Named<FrameworkElement>(n);e.Opacity=n.StartsWith("MajidHighlight")?.9:1;
   }
   foreach(string n in new[]{"MajidShapo","MajidPipe","MajidWorkWrench"}){
    var e=Named<FrameworkElement>(n);e.Visibility=Visibility.Collapsed;e.Opacity=0;
   }
   Named<Canvas>("MajidPipePuffs").Opacity=0;
   if(status!=null)status.Opacity=1;
  }
  void BeginVisualTransition(VisualPose from,string target){
   NormalizePoseTarget();
   transitionFrom=from;transitionTo=CaptureVisual();
   transitionSeconds=target=="warning"||target=="error"?.14:target=="success"?.16:target=="idle"?.20:.18;
   transitionAt=clock.Elapsed.TotalSeconds;
   mouthFrom=SampleGeometry(from.Mouth);mouthTo=SampleGeometry(transitionTo.Mouth);
   browFrom=SampleGeometry(from.Brows);browTo=SampleGeometry(transitionTo.Brows);
   transitionActive=true;if(motion!=null)motion.Interval=TimeSpan.FromMilliseconds(16);RenderVisualTransition(0);
  }
  void RenderVisualTransition(double raw){
   var a=transitionFrom;var b=transitionTo;double k=Ease(raw);
   bool done=raw>=1;
   var l=Named<Ellipse>("PupilL");var r=Named<Ellipse>("PupilR");
   l.Height=Blend(a.Eyes[0],b.Eyes[0],k);r.Height=Blend(a.Eyes[1],b.Eyes[1],k);
   Canvas.SetTop(l,Blend(a.Eyes[2],b.Eyes[2],k));Canvas.SetTop(r,Blend(a.Eyes[3],b.Eyes[3],k));
   for(int i=0;i<PoseColors.Length;i++){
    var s=Named<Shape>(PoseColors[i]);var brush=new SolidColorBrush(BlendColor(a.Colors[i],b.Colors[i],k));
    if(s is System.Windows.Shapes.Path)s.Stroke=brush;else s.Fill=brush;
   }
   for(int i=0;i<PoseFades.Length;i++){
    var e=Named<FrameworkElement>(PoseFades[i]);double alpha=Blend(a.Fades[i],b.Fades[i],k);
    e.Opacity=alpha;e.Visibility=alpha>0.0001?Visibility.Visible:Visibility.Collapsed;
   }
   for(int i=0;i<PoseAngles.Length;i++)Named<RotateTransform>(PoseAngles[i]).Angle=Blend(a.Angles[i],b.Angles[i],k);
   for(int i=0;i<PoseMoves.Length;i++){var v=Named<TranslateTransform>(PoseMoves[i]);v.X=Blend(a.Moves[i*2],b.Moves[i*2],k);v.Y=Blend(a.Moves[i*2+1],b.Moves[i*2+1],k);}
   for(int i=0;i<PoseScales.Length;i++){var v=Named<ScaleTransform>(PoseScales[i]);v.ScaleX=Blend(a.Scales[i*2],b.Scales[i*2],k);v.ScaleY=Blend(a.Scales[i*2+1],b.Scales[i*2+1],k);}
   Named<System.Windows.Shapes.Path>("Mouth").Data=done?b.Mouth:raw<=0?a.Mouth:Morph(mouthFrom,mouthTo,k);
   Named<System.Windows.Shapes.Path>("MajidBrows").Data=done?b.Brows:raw<=0?a.Brows:Morph(browFrom,browTo,k);
   if(label!=null&&status!=null){
    double alpha;string text;
    if(a.Text==b.Text){alpha=Blend(a.TextOpacity,b.TextOpacity,k);text=b.Text;}
    else if(a.TextOpacity<=.001){alpha=b.TextOpacity*k;text=b.Text;}
    else if(b.TextOpacity<=.001){alpha=a.TextOpacity*(1-k);text=a.Text;}
    else if(raw<.5){alpha=a.TextOpacity*(1-Ease(raw*2));text=a.Text;}
    else {alpha=b.TextOpacity*Ease(raw*2-1);text=b.Text;}
    label.Text=done?b.Text:text;status.Opacity=alpha;
    status.Visibility=alpha>.001?Visibility.Visible:Visibility.Collapsed;
    if(done)status.Opacity=1;
   }
   if(done){transitionActive=false;if(motion!=null)motion.Interval=TimeSpan.FromMilliseconds(33);}
  }
  bool AdvanceVisualTransition(){
   if(!transitionActive)return false;
   double t=SystemParameters.ClientAreaAnimation?Math.Min(1,Math.Max(0,(clock.Elapsed.TotalSeconds-transitionAt)/transitionSeconds)):1;
   RenderVisualTransition(t);return transitionActive;
  }
  static void ExportTransitionPreview(string output){
   var visual=new DrawingVisual();
   using(var dc=visual.RenderOpen()){
    dc.DrawRectangle(Brush("#F1F5F9"),null,new Rect(0,0,1240,670));
    DrawText(dc,"MAJID / SMOOTH STATE TRANSITIONS",24,16,16,"#C2410C",true);
    DrawText(dc,"Fast, expressive and continuous",24,40,30,"#0F172A",true);
    string[] from={"idle","working"},to={"working","success"};
    double[] samples={0,.25,.5,.75,1};
    for(int row=0;row<2;row++){
     var c=new Companion();c.avatar=MakeAvatar();c.reduced=true;c.ApplyPose(from[row]);c.NormalizePoseTarget();var start=c.CaptureVisual();
     c.ApplyPose(to[row]);c.BeginVisualTransition(start,to[row]);
     for(int i=0;i<samples.Length;i++){
      c.RenderVisualTransition(samples[i]);c.avatar.Measure(new Size(300,300));c.avatar.Arrange(new Rect(0,0,300,300));c.avatar.UpdateLayout();
      var im=new RenderTargetBitmap(600,600,192,192,PixelFormats.Pbgra32);im.Render(c.avatar);
      double x=24+i*240,y=94+row*282;
      dc.DrawRoundedRectangle(Brush("#FFFFFF"),null,new Rect(x,y,224,266),16,16);
      dc.DrawImage(im,new Rect(x+4,y+2,216,216));
      string caption=i==0?from[row]:i==4?to[row]:Math.Round(samples[i]*c.transitionSeconds*1000)+" ms";
      DrawText(dc,caption,x+14,y+231,16,"#334155",true);
     }
    }
   }
   var sheet=new RenderTargetBitmap(1240,670,96,96,PixelFormats.Pbgra32);sheet.Render(visual);SavePng(sheet,output);
  }
  static void TestVisualTransitions(){
   var c=new Companion();c.avatar=MakeAvatar();c.reduced=true;c.label=new TextBlock();c.status=new Border();
   foreach(string from in GalleryStates)foreach(string to in GalleryStates){
    c.ApplyPose(from);c.NormalizePoseTarget();var start=c.CaptureVisual();
    c.ApplyPose(to);c.BeginVisualTransition(start,to);
    c.RenderVisualTransition(.5);var mid=c.CaptureVisual();
    if(Math.Abs(mid.Eyes[0]-(start.Eyes[0]+c.transitionTo.Eyes[0])/2)>1e-6)throw new Exception("Eye interpolation failed");
    if(mid.Colors[0]!=BlendColor(start.Colors[0],c.transitionTo.Colors[0],.5))throw new Exception("Color interpolation failed");
    // Interrupt from the currently displayed shape and ensure no first-frame jump.
    c.ApplyPose("idle");c.BeginVisualTransition(mid,"idle");
    var interrupted=c.CaptureVisual();
    if(interrupted.Colors[0]!=mid.Colors[0]||Math.Abs(interrupted.Angles[0]-mid.Angles[0])>1e-6||Math.Abs(interrupted.Eyes[0]-mid.Eyes[0])>1e-6)throw new Exception("Interrupted transition jumped");
    c.RenderVisualTransition(1);
    if(c.transitionActive||c.CaptureVisual().Colors[0]!=(Color)ColorConverter.ConvertFromString(EarColor("idle")))throw new Exception("Transition target failed");
   }
   c.PipeFrame(2,true);var pipe=c.CaptureVisual();c.ApplyPose("working");c.BeginVisualTransition(pipe,"working");c.RenderVisualTransition(.5);
   if(c.Named<Canvas>("MajidPipe").Opacity<=0||c.Named<Canvas>("MajidPipe").Opacity>=1)throw new Exception("Accessory fade failed");
   c.RenderVisualTransition(1);if(c.Named<Canvas>("MajidPipe").Visibility!=Visibility.Collapsed)throw new Exception("Accessory cleanup failed");
   c.HardWorkFrame(.7,true);var wrench=c.CaptureVisual();c.ApplyPose("success");c.BeginVisualTransition(wrench,"success");c.RenderVisualTransition(.5);
   if(c.Named<Canvas>("MajidWorkWrench").Opacity<=0||Math.Abs(c.Named<RotateTransform>("MajidWrenchArm").Angle-c.Named<RotateTransform>("MajidDanceArmR").Angle)>1e-6)throw new Exception("Wrench fade or grip failed");
   c.RenderVisualTransition(1);
   c.Named<Canvas>("MajidShapo").Visibility=Visibility.Visible;c.DanceFrame(1);var hat=c.CaptureVisual();c.ApplyPose("working");c.BeginVisualTransition(hat,"working");c.RenderVisualTransition(.5);
   if(c.Named<Canvas>("MajidShapo").Opacity<=0||c.Named<Canvas>("MajidShapo").Opacity>=1)throw new Exception("Hat interruption fade failed");
   c.RenderVisualTransition(1);
   c.label.Text="old";c.status.Visibility=Visibility.Visible;c.status.Opacity=1;var text=c.CaptureVisual();c.label.Text="new";c.BeginVisualTransition(text,"working");
   c.RenderVisualTransition(.25);if(c.label.Text!="old"||c.status.Opacity>=1)throw new Exception("Old label fade failed");
   c.RenderVisualTransition(.75);if(c.label.Text!="new"||c.status.Opacity<=0||c.status.Opacity>=1)throw new Exception("New label fade failed");
   c.RenderVisualTransition(1);
  }

  // Drag reactions are visual only: they never change the Agent state.
  bool held=false,landing=false;
  Point dragPointer,dragWindow,lastPointer;
  double dragVelocity=0,heldAt,landAt,landLean,landLeft,landRight,landY,landFootL,landFootR,landHair;
  double lastPointerAt,landPivot=210,landShadow=.18;
  bool DragReaction {get{return held||landing;}}
  Point CursorDip(){
   var p=Forms.Cursor.Position;var source=PresentationSource.FromVisual(win);
   return source!=null&&source.CompositionTarget!=null?source.CompositionTarget.TransformFromDevice.Transform(new Point(p.X,p.Y)):new Point(p.X,p.Y);
  }
  void SetDragLabel(string state){
   if(phraseState!=state){phraseState=state;label.Text=ChoosePhrase(state);}
   status.Opacity=1;status.Visibility=state=="idle"?Visibility.Collapsed:Visibility.Visible;
  }
  void BeginHold(){
   if(IsEskandar)return;
   var from=CaptureVisual();
   held=true;landing=false;transitionActive=false;
   StopDance();StopPipe();StopHardWork();ResetDanceTransforms();
   Named<Canvas>("MajidDizzy").Visibility=Visibility.Collapsed;
   ApplyPose("approval_needed");ApplyEarColor(avatar,pose);
   var l=Named<Ellipse>("PupilL");var r=Named<Ellipse>("PupilR");
   l.Height=r.Height=39;Canvas.SetTop(l,125.5);Canvas.SetTop(r,125.5);
   l.Fill=r.Fill=Brush("#80DFFF");
   Named<System.Windows.Shapes.Path>("Mouth").Data=Geometry.Parse("M142 177Q150 165 158 177Q150 185 142 177Z");
   var brows=Named<System.Windows.Shapes.Path>("MajidBrows");
   brows.Data=Geometry.Parse("M103 123Q117 111 131 115M171 115Q185 111 199 123");brows.Visibility=Visibility.Visible;
   Named<RotateTransform>("MajidHairTilt").Angle=-7;
   Named<ScaleTransform>("MajidHairScale").ScaleY=1.09;
   SetDragLabel(pose);
   if(SystemParameters.ClientAreaAnimation)BeginVisualTransition(from,"working");else NormalizePoseTarget();
   heldAt=clock.Elapsed.TotalSeconds;
   dragVelocity=0;lastPointer=CursorDip();lastPointerAt=heldAt;
  }
  void MoveHeld(){
   var p=CursorDip();double now=clock.Elapsed.TotalSeconds;
   double dt=Math.Max(.012,now-lastPointerAt);
   double vx=Math.Max(-900,Math.Min(900,(p.X-lastPointer.X)/dt));
   dragVelocity=.64*dragVelocity+.36*vx;lastPointer=p;lastPointerAt=now;
   win.Left=dragWindow.X+p.X-dragPointer.X;win.Top=dragWindow.Y+p.Y-dragPointer.Y;
  }
  void HeldFrame(double t,double velocity){
   double env=Ease(t/.24),lean=Math.Max(-11,Math.Min(11,-velocity*.016));
   double sway=Math.Sin(t*4.2)*1.8*env;
   var body=Named<RotateTransform>("MajidDanceBody");body.CenterY=210-135*env;body.Angle=env*lean+sway;
   Named<Ellipse>("MajidGroundShadow").Opacity=.18-.15*env;
   Named<RotateTransform>("MajidDanceArmL").Angle=env*(18-lean*.7);
   Named<RotateTransform>("MajidDanceArmR").Angle=env*(-18-lean*.7);
   Named<TranslateTransform>("MajidDanceFootL").Y=env*(2+1.5*Math.Sin(t*5));
   Named<TranslateTransform>("MajidDanceFootR").Y=env*(2-1.5*Math.Sin(t*5));
   Named<TranslateTransform>("MajidDanceBounce").Y=env*5;
   Named<RotateTransform>("MajidHairSway").Angle=env*lean*.35;
  }
  void EndHold(){
   if(!held)return;
   held=false;landing=true;landAt=clock.Elapsed.TotalSeconds;
   SavePosition();RecordLandingPose();
  }
  void RecordLandingPose(){
   landLean=Named<RotateTransform>("MajidDanceBody").Angle;landPivot=Named<RotateTransform>("MajidDanceBody").CenterY;landShadow=Named<Ellipse>("MajidGroundShadow").Opacity;
   landLeft=Named<RotateTransform>("MajidDanceArmL").Angle;
   landRight=Named<RotateTransform>("MajidDanceArmR").Angle;
   landY=Named<TranslateTransform>("MajidDanceBounce").Y;
   landFootL=Named<TranslateTransform>("MajidDanceFootL").Y;
   landFootR=Named<TranslateTransform>("MajidDanceFootR").Y;
   landHair=Named<RotateTransform>("MajidHairSway").Angle;
   if(motion!=null)motion.Interval=TimeSpan.FromMilliseconds(16);
  }
  void LandingFrame(double t){
   double settle=1-Ease(t/.95),impact=Ease(t/.11)*(1-Ease((t-.11)/.34));
   // Damped, two-direction balance correction. Zero at both endpoints.
   double wobble=Math.Sin(t*Math.PI*3.4)*Math.Exp(-3.3*t)*13*(1-Ease((t-.7)/.25));
   var body=Named<RotateTransform>("MajidDanceBody");body.CenterY=210+(landPivot-210)*settle;body.Angle=landLean*settle+wobble;
   Named<Ellipse>("MajidGroundShadow").Opacity=Blend(.18,landShadow,settle);
   Named<RotateTransform>("MajidDanceArmL").Angle=landLeft*settle+impact*14;
   Named<RotateTransform>("MajidDanceArmR").Angle=landRight*settle-impact*14;
   Named<TranslateTransform>("MajidDanceBounce").Y=landY*settle+impact*6;
   Named<TranslateTransform>("MajidDanceFootL").Y=landFootL*settle;
   Named<TranslateTransform>("MajidDanceFootR").Y=landFootR*settle;
   Named<RotateTransform>("MajidHairSway").Angle=landHair*settle-wobble*.5;
   var stars=Named<Canvas>("MajidDizzy");
   stars.Visibility=Visibility.Visible;stars.Opacity=Ease(t/.16)*(1-Ease((t-.50)/.4));
   Named<RotateTransform>("MajidDizzyOrbit").Angle=t*28;
   var gaze=Named<TranslateTransform>("AvatarGaze");gaze.X=Math.Sin(t*7)*4*settle;gaze.Y=Math.Sin(t*5)*2*settle;
  }
  void FinishDragReaction(){
   var from=CaptureVisual();held=landing=false;transitionActive=false;
   Named<Canvas>("MajidDizzy").Visibility=Visibility.Collapsed;Named<Canvas>("MajidDizzy").Opacity=0;
   Named<RotateTransform>("MajidDizzyOrbit").Angle=0;
   Named<RotateTransform>("MajidDanceBody").CenterY=210;Named<Ellipse>("MajidGroundShadow").Opacity=.18;
   ResetDanceTransforms();ApplyPose(pose);SetDragLabel(pose);
   if(SystemParameters.ClientAreaAnimation)BeginVisualTransition(from,pose);else{NormalizePoseTarget();if(motion!=null)motion.Interval=TimeSpan.FromMilliseconds(33);}
   if(pose=="idle"){nextDance=DateTime.UtcNow+FirstDance;nextPipe=clock.Elapsed.TotalSeconds+120;}
  }
  bool UpdateDragReaction(){
   if(IsEskandar||!DragReaction)return false;
   if(!win.IsVisible){FinishDragReaction();return false;}
   if(!SystemParameters.ClientAreaAnimation){
    if(landing){FinishDragReaction();return false;}return true;
   }
   if(held){
    if(AdvanceVisualTransition())return true;
    if(clock.Elapsed.TotalSeconds-lastPointerAt>.08)dragVelocity*=.82;
    HeldFrame(clock.Elapsed.TotalSeconds-heldAt,dragVelocity);return true;
   }
   if(transitionActive){if(AdvanceVisualTransition())return true;RecordLandingPose();landAt=clock.Elapsed.TotalSeconds;}
   double elapsed=clock.Elapsed.TotalSeconds-landAt;
   if(elapsed>=.95){FinishDragReaction();return true;}
   LandingFrame(elapsed);return true;
  }
  static void TestDragReaction(){
   var c=new Companion();c.avatar=MakeAvatar();c.ApplyPose("idle");
   c.HeldFrame(.4,400);
   if(c.Named<RotateTransform>("MajidDanceBody").Angle>=0||Math.Abs(c.Named<RotateTransform>("MajidDanceArmL").Angle)<1)throw new Exception("Hold reaction failed");
   c.landPivot=c.Named<RotateTransform>("MajidDanceBody").CenterY;c.landShadow=c.Named<Ellipse>("MajidGroundShadow").Opacity;c.landLean=c.Named<RotateTransform>("MajidDanceBody").Angle;c.landLeft=c.Named<RotateTransform>("MajidDanceArmL").Angle;c.landRight=c.Named<RotateTransform>("MajidDanceArmR").Angle;c.landY=c.Named<TranslateTransform>("MajidDanceBounce").Y;
   c.LandingFrame(0);if(Math.Abs(c.Named<RotateTransform>("MajidDanceBody").Angle-c.landLean)>1e-8)throw new Exception("Landing jump");
   c.LandingFrame(.3);if(c.Named<Canvas>("MajidDizzy").Opacity<.5)throw new Exception("Missing dizziness");
   c.LandingFrame(.95);if(Math.Abs(c.Named<RotateTransform>("MajidDanceBody").Angle)>1e-6||c.Named<Canvas>("MajidDizzy").Opacity>1e-6)throw new Exception("Landing did not settle"); if(Math.Abs(c.Named<RotateTransform>("MajidDanceBody").CenterY-210)>1e-6||Math.Abs(c.Named<Ellipse>("MajidGroundShadow").Opacity-.18)>1e-6)throw new Exception("Ground contact failed");
  }
  static void ExportDragPreview(string output){
   var visual=new DrawingVisual();
   using(var dc=visual.RenderOpen()){
    dc.DrawRectangle(Brush("#F1F5F9"),null,new Rect(0,0,1240,390));
    DrawText(dc,"MAJID / PICK UP & LAND",24,16,16,"#C2410C",true);
    DrawText(dc,"A little character, a little gravity",24,40,30,"#0F172A",true);
    string[] captions={"Held / left","Held / right","Landing / dizzy","Back to idle"};
    for(int i=0;i<4;i++){
     var c=new Companion();c.avatar=MakeAvatar();c.ApplyPose(i==3?"idle":"approval_needed");ApplyEarColor(c.avatar,"idle");
     if(i<3){
      var l=c.Named<Ellipse>("PupilL");var r=c.Named<Ellipse>("PupilR");l.Height=r.Height=39;Canvas.SetTop(l,125.5);Canvas.SetTop(r,125.5);l.Fill=r.Fill=Brush("#80DFFF");
      c.Named<System.Windows.Shapes.Path>("Mouth").Data=Geometry.Parse("M142 177Q150 165 158 177Q150 185 142 177Z");
      c.HeldFrame(.5,i==0?-450:450);
      if(i==2){c.landPivot=c.Named<RotateTransform>("MajidDanceBody").CenterY;c.landShadow=c.Named<Ellipse>("MajidGroundShadow").Opacity;c.landLean=-6;c.landLeft=18;c.landRight=-18;c.landY=5;c.LandingFrame(.3);}
     }
     c.avatar.Measure(new Size(300,300));c.avatar.Arrange(new Rect(0,0,300,300));c.avatar.UpdateLayout();
     var im=new RenderTargetBitmap(600,600,192,192,PixelFormats.Pbgra32);im.Render(c.avatar);
     double x=24+i*300;dc.DrawRoundedRectangle(Brush("#FFFFFF"),null,new Rect(x,90,284,280),16,16);
     dc.DrawImage(im,new Rect(x+24,94,236,236));DrawText(dc,captions[i],x+16,342,17,"#334155",true);
    }
   }
   var sheet=new RenderTargetBitmap(1240,390,96,96,PixelFormats.Pbgra32);sheet.Render(visual);SavePng(sheet,output);
  }

  // Independent pointer overlay. No Agent state, scene flag, scene clock or
  // base animation transform is changed here.
  const double MouseDizzyLength=1.05,MouseDizzyCooldown=2.5;
  double lookX,lookY,mouseSampleAt=-1,fastAt=-10,dizzyAt=-10;
  Point mouseSample;
  Vector fastDirection;
  int reversals;
  static double ClampLook(double v,double max){return Math.Max(-max,Math.Min(max,v));}
  void SampleMouseShake(Point p,double now){
   if(mouseSampleAt<0){mouseSample=p;mouseSampleAt=now;return;}
   double dt=now-mouseSampleAt;
   if(dt<.012)return;
   Vector delta=p-mouseSample;mouseSample=p;mouseSampleAt=now;
   if(dt>.25){reversals=0;fastAt=-10;return;}
   if(now-fastAt>.65)reversals=0;
   if(delta.Length<18||delta.Length/dt<1400)return;
   delta.Normalize();
   if(now-fastAt<=.65&&Vector.Multiply(delta,fastDirection)<-.35)reversals++;
   fastAt=now;fastDirection=delta;
   if(reversals>=2){
    if(now-dizzyAt>=MouseDizzyCooldown)dizzyAt=now;
    reversals=0;
   }
  }
  // Keep the cyan eye itself nearly stationary. The small white highlight
  // carries most of the gaze, constrained to remain inside its current eye.
  void PositionEyeHighlight(string pupilName,string highlightName,double x,double y){
   var pupil=Named<Ellipse>(pupilName);var h=Named<Ellipse>(highlightName);
   if(pupil==null||h==null)return;
   double rx=pupil.Width/2,ry=pupil.Height/2;
   if(rx<=0||ry<=0)return;
   h.Width=Math.Min(8,pupil.Height*.34);h.Height=Math.Min(10,pupil.Height*.36);
   double margin=.94-Math.Max(h.Width/(2*rx),h.Height/(2*ry));
   double dx=.88*ClampLook(x/8,1)-.10,dy=.85*ClampLook(y/5,1)-.20;
   double n=Math.Max(1,Math.Sqrt(dx*dx+dy*dy));
   Canvas.SetLeft(h,Canvas.GetLeft(pupil)+rx+rx*margin*dx/n-h.Width/2);
   Canvas.SetTop(h,Canvas.GetTop(pupil)+ry+ry*margin*dy/n-h.Height/2);
  }
  void PositionEyeHighlights(double x,double y){
   if(IsEskandar)return;
   PositionEyeHighlight("PupilL","MajidHighlightL",x,y);
   PositionEyeHighlight("PupilR","MajidHighlightR",x,y);
  }
  void ResetPointerOverlay(){
   if(IsEskandar)return;
   lookX=lookY=0;mouseSampleAt=-1;fastAt=-10;reversals=0;dizzyAt=-10;
   var look=Named<TranslateTransform>("MajidMouseLook");look.X=look.Y=0;PositionEyeHighlights(0,0);
   Named<RotateTransform>("MajidMouseHeadTilt").Angle=0;
   Named<RotateTransform>("MajidMouseStarsSpin").Angle=0;
   var stars=Named<Canvas>("MajidMouseStars");stars.Opacity=0;stars.Visibility=Visibility.Collapsed;
  }
  void PointerFrame(Point local,double dt,double now){
   double tx=ClampLook((local.X-150)/21,8),ty=ClampLook((local.Y-145)/26,5);
   double follow=1-Math.Exp(-Math.Max(0,Math.Min(.1,dt))/.065);
   lookX=Blend(lookX,tx,follow);lookY=Blend(lookY,ty,follow);
   double elapsed=now-dizzyAt;
   double env=elapsed>=0&&elapsed<MouseDizzyLength?Ease(elapsed/.13)*(1-Ease((elapsed-.42)/.63)):0;
   double wobble=env*5*Math.Sin(elapsed*2*Math.PI*2.15);
   var baseLook=Named<TranslateTransform>("AvatarGaze");
   var overlay=Named<TranslateTransform>("MajidMouseLook");
   // Compensate for scene gaze so the final pupil position remains bounded.
   double focusX=ClampLook(lookX+env*2.5*Math.Sin(elapsed*9),8);
   double focusY=ClampLook(lookY+env*1.7*Math.Cos(elapsed*8),5);
   overlay.X=focusX*.25-baseLook.X;
   overlay.Y=focusY*.24-baseLook.Y;
   PositionEyeHighlights(focusX,focusY);
   Named<RotateTransform>("MajidMouseHeadTilt").Angle=wobble;
   var stars=Named<Canvas>("MajidMouseStars");
   stars.Opacity=env*.93;stars.Visibility=env>.001?Visibility.Visible:Visibility.Collapsed;
   Named<RotateTransform>("MajidMouseStarsSpin").Angle=env>0?elapsed*26:0;
  }
  void UpdatePointerOverlay(){
   if(IsEskandar)return;
   // Drag and landing already have their own reactions. Honor the OS accessibility
   // switch; the explicitly requested pointer overlay is otherwise independent.
   if(win==null||!win.IsVisible||DragReaction||win.IsMouseCaptureWithin||!SystemParameters.ClientAreaAnimation){ResetPointerOverlay();return;}
   double now=clock.Elapsed.TotalSeconds;
   double dt=mouseSampleAt<0?.033:now-mouseSampleAt;
   var cursor=Forms.Cursor.Position;
   var local=avatar.PointFromScreen(new Point(cursor.X,cursor.Y));
   SampleMouseShake(CursorDip(),now);
   PointerFrame(local,dt,now);
  }
  static void TestPointerOverlay(){
   var c=new Companion();c.avatar=MakeAvatar();c.ApplyPose("working");c.pose="working";
   c.SampleMouseShake(new Point(0,0),0);
   c.SampleMouseShake(new Point(100,0),.04);
   if(c.dizzyAt>=0)throw new Exception("Single motion must not trigger dizziness");
   c.SampleMouseShake(new Point(0,0),.08);c.SampleMouseShake(new Point(100,0),.12);
   if(Math.Abs(c.dizzyAt-.12)>1e-8)throw new Exception("Mouse shake was not detected");
   double triggered=c.dizzyAt;
   c.SampleMouseShake(new Point(0,0),.16);c.SampleMouseShake(new Point(100,0),.20);
   if(c.dizzyAt!=triggered)throw new Exception("Mouse shake cooldown failed");
   c.ResetPointerOverlay();
   c.PointerFrame(new Point(500,145),.1,0);
   if(c.Named<TranslateTransform>("MajidMouseLook").X<=0)throw new Exception("Pointer gaze direction failed");
   for(int i=0;i<20;i++)c.PointerFrame(new Point(-500,145),.033,.033*i);
   if(c.Named<TranslateTransform>("MajidMouseLook").X>=0)throw new Exception("Pointer gaze reversal failed");
   c.dizzyAt=1;
   c.hardWorking=true;c.HardWorkFrame(.7,true);
   double arm=c.Named<RotateTransform>("MajidDanceArmR").Angle;
   double foot=c.Named<TranslateTransform>("MajidDanceFootL").Y;
   c.PointerFrame(new Point(500,-500),.033,1.3);
   if(c.pose!="working"||!c.hardWorking||c.Named<Canvas>("MajidWorkWrench").Visibility!=Visibility.Visible||c.Named<RotateTransform>("MajidDanceArmR").Angle!=arm||c.Named<TranslateTransform>("MajidDanceFootL").Y!=foot)throw new Exception("Work scene disturbed");
   if(c.Named<Canvas>("MajidMouseStars").Opacity<=0||Math.Abs(c.Named<RotateTransform>("MajidMouseHeadTilt").Angle)<.1)throw new Exception("Mouse dizziness missing");
   var gaze=c.Named<TranslateTransform>("AvatarGaze");var over=c.Named<TranslateTransform>("MajidMouseLook");
   if(Math.Abs(gaze.X+over.X)>2.0001||Math.Abs(gaze.Y+over.Y)>1.2001)throw new Exception("Gaze exceeded bounds");
   c.StopHardWork();c.pose="idle";c.ApplyPose("idle");c.dancing=true;c.Named<Canvas>("MajidShapo").Visibility=Visibility.Visible;c.DanceFrame(1);
   double hat=c.Named<Canvas>("MajidShapo").Opacity;double body=c.Named<RotateTransform>("MajidDanceBody").Angle;
   c.PointerFrame(new Point(500,145),.033,1.4);
   if(!c.dancing||c.Named<Canvas>("MajidShapo").Opacity!=hat||c.Named<RotateTransform>("MajidDanceBody").Angle!=body)throw new Exception("Dance disturbed");
   c.dancing=false;c.ResetDanceTransforms();c.pipeActive=true;c.PipeFrame(2,true);
   double ember=c.Named<Ellipse>("MajidPipeEmber").Opacity;
   c.PointerFrame(new Point(100,145),.033,1.5);
   if(!c.pipeActive||c.Named<Canvas>("MajidPipe").Visibility!=Visibility.Visible||c.Named<Ellipse>("MajidPipeEmber").Opacity!=ember)throw new Exception("Pipe disturbed");
   c.PointerFrame(new Point(150,145),.033,2.1);
   if(c.Named<Canvas>("MajidMouseStars").Visibility!=Visibility.Collapsed||c.Named<RotateTransform>("MajidMouseHeadTilt").Angle!=0)throw new Exception("Dizziness did not expire");
   c.ResetPointerOverlay();
   foreach(string state in GalleryStates){
    c.ApplyPose(state);
    c.PositionEyeHighlights(-8,-5);
    double left=Canvas.GetLeft(c.Named<Ellipse>("MajidHighlightL"));
    c.PositionEyeHighlights(8,5);
    if(Canvas.GetLeft(c.Named<Ellipse>("MajidHighlightL"))<=left)throw new Exception("Highlight gaze direction failed");
    foreach(double x in new[]{-8.0,0,8})foreach(double y in new[]{-5.0,0,5}){
     c.PositionEyeHighlights(x,y);
     foreach(string side in new[]{"L","R"}){
      var eye=c.Named<Ellipse>("Pupil"+side);var white=c.Named<Ellipse>("MajidHighlight"+side);
      double rx=eye.Width/2,ry=eye.Height/2;
      double dx=(Canvas.GetLeft(white)+white.Width/2-Canvas.GetLeft(eye)-rx)/rx;
      double dy=(Canvas.GetTop(white)+white.Height/2-Canvas.GetTop(eye)-ry)/ry;
      if(Math.Sqrt(dx*dx+dy*dy)+Math.Max(white.Width/(2*rx),white.Height/(2*ry))>1.00001)throw new Exception("Highlight escaped eye");
     }
    }
   }
   c.ResetPointerOverlay();
  }
  static void ExportPointerPreview(string output){
   var visual=new DrawingVisual();
   using(var dc=visual.RenderOpen()){
    dc.DrawRectangle(Brush("#F1F5F9"),null,new Rect(0,0,1240,390));
    DrawText(dc,"MAJID / POINTER REACTIONS",24,16,16,"#C2410C",true);
    DrawText(dc,"Eyes follow you. Work goes on.",24,40,30,"#0F172A",true);
    string[] captions={"Look left","Look right","Dizzy / working","Dizzy / pipe"};
    for(int i=0;i<4;i++){
     var c=new Companion();c.avatar=MakeAvatar();c.ApplyPose(i==2?"working":"idle");
     if(i==2)c.HardWorkFrame(.7,true);if(i==3)c.PipeFrame(2,true);
     if(i>=2)c.dizzyAt=0;
     for(int n=0;n<12;n++)c.PointerFrame(new Point(i==0?-180:480,145),.033,.3);
     c.avatar.Measure(new Size(300,300));c.avatar.Arrange(new Rect(0,0,300,300));c.avatar.UpdateLayout();
     var im=new RenderTargetBitmap(600,600,192,192,PixelFormats.Pbgra32);im.Render(c.avatar);
     double x=24+i*300;dc.DrawRoundedRectangle(Brush("#FFFFFF"),null,new Rect(x,90,284,280),16,16);
     dc.DrawImage(im,new Rect(x+24,94,236,236));DrawText(dc,captions[i],x+16,342,17,"#334155",true);
    }
   }
   var sheet=new RenderTargetBitmap(1240,390,96,96,PixelFormats.Pbgra32);sheet.Render(visual);SavePng(sheet,output);
  }

  void Animate(){AnimateBase();if(!IsEskandar)UpdatePointerOverlay();}
  void AnimateBase(){
   if(UpdateDragReaction())return;
   if(!IsEskandar&&AdvanceVisualTransition())return;
   if(IsEskandar){UpdateEskandarRest();if(AdvanceEskandarTransition())return;UpdateEskandarWave();}else{if(UpdatePipe())return;UpdateDance();} if(UpdateHardWork()||!win.IsVisible||dancing)return;
   var gaze=Named<TranslateTransform>("AvatarGaze");var sway=Named<RotateTransform>("MajidHairSway");
   var eyes=Named<Canvas>("AvatarEyes");var blink=Named<System.Windows.Shapes.Path>("AvatarBlink");
   if(resting){gaze.X=gaze.Y=sway.Angle=0;SetEskandarEyesClosed(sleeping);if(sleeping)Named<TranslateTransform>("EskandarDreamFloat").Y=reduced?0:Math.Sin(clock.Elapsed.TotalSeconds*1.1)*2.5;return;}
   if(reduced){gaze.X=gaze.Y=sway.Angle=0;eyes.Visibility=Visibility.Visible;blink.Visibility=Visibility.Collapsed;if(IsEskandar)SetEskandarEyesClosed(false);return;}
   var p=Forms.Cursor.Position;var a=win.PointToScreen(new Point(win.ActualWidth/2,win.ActualHeight/2));
   gaze.X=Math.Max(-6,Math.Min(6,(p.X-a.X)/100));gaze.Y=Math.Max(-4,Math.Min(4,(p.Y-a.Y)/100));
   sway.Angle=Math.Sin(clock.Elapsed.TotalSeconds*(pose=="working"?4:1.6))*(pose=="working"?3:1.2);
   var now=DateTime.UtcNow;
   if(now>=nextBlink){blinkUntil=now.AddMilliseconds(140);nextBlink=now.AddMilliseconds(rng.Next(2800,6200));}
   bool closed=now<blinkUntil;eyes.Visibility=closed?Visibility.Collapsed:Visibility.Visible;blink.Visibility=closed?Visibility.Visible:Visibility.Collapsed;if(IsEskandar)SetEskandarEyesClosed(closed);
  }
 }
}
