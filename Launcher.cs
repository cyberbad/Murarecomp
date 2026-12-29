using System;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Markup;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Globalization;
using System.Reflection;
using System.Collections.Generic;
class Launcher {
 static string root=AppDomain.CurrentDomain.BaseDirectory;
 static string data,ini;
 static Window window;
 static bool busy;
 static T Get<T>(string n) where T:class {return (T)window.FindName(n);}
 static string[] names={"Scale","Pad","Sync","Screen","Lang"};
 static string[] keys={"scale","icons","present","screen","language"};
 static string[][] values={new[]{"1","1.5","2","3","4"},new[]{"auto","xbox","ps","wii"},new[]{"fifo","mailbox","immediate"},new[]{"auto","window","fullscreen"},new[]{"auto","en","de","fr","es","it"}};
 static Dictionary<string,string> strings=new Dictionary<string,string>();
 static string T(string key){return strings[key];}
 static string[][] Localize(string code){
  strings.Clear();
  using(var reader=new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("Strings.txt"))){
   string[] langs=reader.ReadLine().Split('|');
   int col=Math.Max(1,Array.IndexOf(langs,code));
   string row;
   while((row=reader.ReadLine())!=null){
    if(row.Length==0)continue;
    var fields=row.Split('|');
    if(fields.Length!=langs.Length)throw new InvalidDataException(fields[0]);
    strings.Add(fields[0],fields[col]);
   }
  }
  foreach(string n in names){
   Get<TextBlock>(n+"Title").Text=T(n);
   System.Windows.Automation.AutomationProperties.SetName(Get<ComboBox>(n),T(n));
  }
  foreach(string n in new[]{"Tip","Keys"})Get<TextBlock>(n).Text=T(n);
  foreach(string n in new[]{"Play","Choose","Folder"})Get<Button>(n).Content=(n=="Play"?"▶   ":"")+T(n);
  string[] games={T("Auto"),"English","Deutsch","Français","Español","Italiano"};
  int selected=Array.IndexOf(values[4],code);
  games[0]+=" · "+games[Math.Max(1,selected)];
  return new[]{
    new[]{"1×   640 × 456",((code=="en"||code=="ja")?"1.5":"1,5")+"×   960 × 684","2×   1 280 × 912","3×   1 920 × 1 368","4×   2 560 × 1 824"},
    new[]{T("Auto"),"Xbox","PlayStation","Wii"},
    new[]{T("Vertical"),T("Mailbox"),T("Now")},
    new[]{T("Auto")+" · Big Picture",T("Window"),T("Full")},games};
 }
 static string Disc(){
  try{
   var dir=Path.Combine(data,"game");
   var stamp=Path.Combine(dir,"build.txt");
   if(!File.Exists(stamp))return "";
   var fields=File.ReadAllText(stamp).Trim().Split(' ');
   long size;
   if(fields.Length!=3||!long.TryParse(fields[2],out size)||size<=0)return "";
   foreach(var id in new[]{"RSFP99","RSFE7U","RSFJ99"}){
    if(fields[0]!=id.ToLowerInvariant()+"-win64-1")continue;
    var file=new FileInfo(Path.Combine(dir,id+".wrd"));
    if(file.Exists&&file.Length==size)return id;
   }
  }catch(IOException){}catch(UnauthorizedAccessException){}
  return "";
 }
 static bool Ready(){return Disc()!="";}
 static void ShowState(string title,string note,bool ok){
  Get<TextBlock>("State").Text=title;
  Get<TextBlock>("Note").Text=note;
  Get<System.Windows.Shapes.Ellipse>("Dot").Fill=ok?Brushes.MediumAquamarine:Brushes.SandyBrown;
 }
 static void Refresh(){
  string id=Disc();
  bool ok=id!="";
  bool fixedLanguage=id=="RSFE7U"||id=="RSFJ99";
  Get<TextBlock>("Edition").Text="Wii    /    "+(ok?(id=="RSFP99"?"EU":id=="RSFE7U"?"US":"JP")+"    /    "+id:"EU   ·   US   ·   JP");
  Get<ComboBox>("Lang").Visibility=fixedLanguage?Visibility.Collapsed:Visibility.Visible;
  var lang=Get<TextBlock>("FixedLang");
  lang.Visibility=fixedLanguage?Visibility.Visible:Visibility.Collapsed;
  lang.Text=id=="RSFJ99"?"日本語":"English";
  Get<Button>("Play").IsEnabled=ok&&!busy;
  Get<Button>("Choose").IsEnabled=!busy;
  Get<Grid>("Options").IsEnabled=!busy;
  Get<ProgressBar>("Progress").Visibility=Visibility.Collapsed;
  ShowState(ok?T("Ready"):T("First"),ok?T("Hint"):T("Drop"),ok);
 }
 static void Save(){
  Directory.CreateDirectory(data);
  var lines=new List<string>();
  if(File.Exists(ini))foreach(string line in File.ReadAllLines(ini)){
    if(Array.IndexOf(keys,line.Split('=')[0].Trim())<0)lines.Add(line);
  }
  for(int i=0;i<keys.Length;i++)lines.Add(keys[i]+" = "+values[i][Get<ComboBox>(names[i]).SelectedIndex]);
  File.WriteAllLines(ini,lines,new UTF8Encoding(false));
 }
 static void Progress(string line){
  if(line==null||!line.StartsWith("progress "))return;
  string[] parts=line.Split(new[]{' '},3);
  double n;
  if(parts.Length!=3||!double.TryParse(parts[1],NumberStyles.Float,CultureInfo.InvariantCulture,out n))return;
  window.Dispatcher.BeginInvoke(new Action(delegate{
   if(!busy)return;
   Get<ProgressBar>("Progress").Value=n;
   ShowState(T("Preparing")+"   "+Math.Round(n*100)+" %",T(n<.1?"Unpack":n<.22?"Read":n<.3?"Translate":n<.92?"Compile":"Pack"),false);
  }));
 }
 static int Run(string path){
  bool setup=path!=null;
  var si=new ProcessStartInfo(Path.Combine(root,"wii-recomp.exe"),(setup?"--prepare":"--play")+" --data \""+data+"\""+(setup?" \"--game="+path+"\"":"")){
    WorkingDirectory=root,UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=setup};
  using(var p=new Process{StartInfo=si}){
   if(setup)p.OutputDataReceived+=(s,e)=>Progress(e.Data);
   p.Start();if(setup)p.BeginOutputReadLine();p.WaitForExit();return p.ExitCode;
  }
 }
 static async void Start(string path){
  if(busy)return;
  bool setup=path!=null;
  if(setup&&(!File.Exists(path)||!path.EndsWith(".rvz",StringComparison.OrdinalIgnoreCase))){
    ShowState(T("Invalid"),T("Region"),false);return;
  }
  if(setup&&Ready()&&MessageBox.Show(window,T("Replace"),"Murarecomp",MessageBoxButton.YesNo,MessageBoxImage.Question)!=MessageBoxResult.Yes)return;
  string error=null;
  try{
   Save();busy=true;Refresh();
   if(setup){
    ShowState(T("Verify"),T("Wait"),false);
    var bar=Get<ProgressBar>("Progress");bar.Value=0;bar.Visibility=Visibility.Visible;
   }else window.Hide();
   int code=await Task.Run(()=>Run(path));
   if(code!=0)error=setup&&code==2?T("Region"):T("Log")+" · "+(setup?@"logs\setup.log":@"logs\run.log");
  }catch(Exception e){error=e.Message;}
  finally{
   busy=false;Refresh();if(!window.IsVisible){window.Show();window.Activate();}
   if(error!=null)ShowState(T("Error"),error,false);
  }
 }
 static void Init(string[] args){
  data=Path.GetFullPath(args.Length==2&&args[0]=="--data"?args[1]:Environment.GetEnvironmentVariable("RECOMPLAUNCHER_DATA")??Path.Combine(root,"recompdata"));
  ini=Path.Combine(data,"muramasa.ini");
  using(var st=Assembly.GetExecutingAssembly().GetManifestResourceStream("Launcher.xaml"))window=(Window)XamlReader.Load(st);
  var labels=Localize(CultureInfo.CurrentUICulture.TwoLetterISOLanguageName);
  window.MaxHeight=SystemParameters.WorkArea.Height;
  window.MaxWidth=SystemParameters.WorkArea.Width;
  Get<Image>("Banner").Source=new BitmapImage(new Uri(Path.Combine(root,"assets/banner.png")));
  window.Icon=BitmapFrame.Create(new Uri(Path.Combine(root,"assets/logo.png")));
  string[] lines=File.Exists(ini)?File.ReadAllLines(ini):new string[0];
  for(int i=0;i<keys.Length;i++){
   ComboBox c=Get<ComboBox>(names[i]);c.ItemsSource=labels[i];c.SelectedIndex=i==0?2:0;
   foreach(string line in lines){
    var a=line.Split('=');
    if(a.Length==2&&a[0].Trim()==keys[i]){
     int j=Array.IndexOf(values[i],a[1].Trim());if(j>=0)c.SelectedIndex=j;
    }
   }
  }
  Get<Button>("Choose").Click+=delegate{
   var f=new Microsoft.Win32.OpenFileDialog{Filter="Wii EU / US / JP (*.rvz)|*.rvz",Title=T("Choose")};
   if(f.ShowDialog(window)==true)Start(f.FileName);
  };
  Get<Button>("Folder").Click+=delegate{try{Directory.CreateDirectory(data);Process.Start("explorer.exe","\""+data+"\"");}catch(Exception e){ShowState(T("FolderError"),e.Message,false);}};
  Get<Button>("Play").Click+=delegate{Start(null);};
  window.Drop+=(s,e)=>{var files=e.Data.GetData(DataFormats.FileDrop) as string[];if(files!=null&&files.Length==1)Start(files[0]);};
  window.Closing+=(s,e)=>{if(busy)e.Cancel=true;};
  Refresh();
 }
 [STAThread]static int Main(string[] args){
  try{var app=new Application();Init(args);return app.Run(window);}
  catch(Exception e){MessageBox.Show(e.Message,"Murarecomp");return 1;}
 }
}