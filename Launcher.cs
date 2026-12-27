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
 static string[] names={"Scale","Pad","Sync","Screen"};
 static string[] keys={"scale","icons","present","screen"};
 static string[][] values={new[]{"1","2","3","4"},new[]{"auto","xbox","ps","wii"},new[]{"fifo","mailbox","immediate"},new[]{"auto","window","fullscreen"}};
 static string[][] labels={new[]{"1×   Originale","2×   1 280 × 912","3×   1 920 × 1 368","4×   2 560 × 1 824"},new[]{"Détection automatique","Xbox","PlayStation","Wii d’origine"},new[]{"Verticale","Faible latence (Mailbox)","Immédiate"},new[]{"Auto · plein écran en Big Picture","Fenêtre","Plein écran"}};
 static bool Ready(){return File.Exists(Path.Combine(data,@"game\build.txt")) && File.Exists(Path.Combine(data,@"game\RSFP99.wrd"));}
 static void ShowState(string title,string note,bool ok){
  Get<TextBlock>("State").Text=title;
  Get<TextBlock>("Note").Text=note;
  Get<System.Windows.Shapes.Ellipse>("Dot").Fill=ok?Brushes.MediumAquamarine:Brushes.SandyBrown;
 }
 static void Refresh(){
  bool ok=Ready();
  Get<Button>("Play").IsEnabled=ok&&!busy;
  Get<Button>("Choose").IsEnabled=!busy;
  Get<Grid>("Options").IsEnabled=!busy;
  Get<ProgressBar>("Progress").Visibility=Visibility.Collapsed;
  ShowState(ok?"Jeu prêt":"Première installation",ok?"Examiner et valider avec B sur Xbox ou ○ sur PlayStation.":"Glisse ta copie RVZ européenne ici ou clique sur « Choisir un RVZ ». Prévois 5 Go libres.",ok);
 }
 static void Save(){
  Directory.CreateDirectory(data);
  var lines=new List<string>();
  if(File.Exists(ini))foreach(string line in File.ReadAllLines(ini)){
    if(Array.IndexOf(keys,line.Split('=')[0].Trim())<0)lines.Add(line);
  }
  for(int i=0;i<4;i++)lines.Add(keys[i]+" = "+values[i][Get<ComboBox>(names[i]).SelectedIndex]);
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
   ShowState("Préparation   "+Math.Round(n*100)+" %",n<.1?"Décompression des outils…":n<.22?"Lecture du disque européen…":n<.3?"Traduction du code PowerPC…":n<.92?"Compilation du jeu…":"Assemblage de la version Windows…",false);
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
    ShowState("Fichier incompatible","Sélectionne un fichier RVZ européen (RSFP99).",false);return;
  }
  if(setup&&Ready()&&MessageBox.Show(window,"Remplacer la compilation actuelle avec ce RVZ ? Les sauvegardes seront conservées.","Murarecomp",MessageBoxButton.YesNo,MessageBoxImage.Question)!=MessageBoxResult.Yes)return;
  string error=null;
  try{
   Save();busy=true;Refresh();
   if(setup){
    ShowState("Vérification du disque","Garde la fenêtre ouverte pendant la compilation.",false);
    var bar=Get<ProgressBar>("Progress");bar.Value=0;bar.Visibility=Visibility.Visible;
   }else window.Hide();
   int code=await Task.Run(()=>Run(path));
   if(code!=0)error=setup?(code==2?"Vérifie que ton RVZ correspond à la version européenne RSFP99.":"Consulte logs\\setup.log dans le dossier du jeu."):"Consulte logs\\run.log dans le dossier du jeu.";
  }catch(Exception e){error=e.Message;}
  finally{
   busy=false;Refresh();if(!window.IsVisible){window.Show();window.Activate();}
   if(error!=null)ShowState("Échec du lancement",error,false);
  }
 }
 static void Init(string[] args){
  data=Path.GetFullPath(args.Length==2&&args[0]=="--data"?args[1]:Environment.GetEnvironmentVariable("RECOMPLAUNCHER_DATA")??Path.Combine(root,"recompdata"));
  ini=Path.Combine(data,"muramasa.ini");
  using(var st=Assembly.GetExecutingAssembly().GetManifestResourceStream("Launcher.xaml"))window=(Window)XamlReader.Load(st);
  window.MaxHeight=SystemParameters.WorkArea.Height;
  window.MaxWidth=SystemParameters.WorkArea.Width;
  Get<Image>("Banner").Source=new BitmapImage(new Uri(Path.Combine(root,"assets/banner.png")));
  window.Icon=BitmapFrame.Create(new Uri(Path.Combine(root,"assets/logo.png")));
  string[] lines=File.Exists(ini)?File.ReadAllLines(ini):new string[0];
  for(int i=0;i<4;i++){
   ComboBox c=Get<ComboBox>(names[i]);c.ItemsSource=labels[i];c.SelectedIndex=i==0?2:0;
   foreach(string line in lines){
    var a=line.Split('=');
    if(a.Length==2&&a[0].Trim()==keys[i]){
     int j=Array.IndexOf(values[i],a[1].Trim());if(j>=0)c.SelectedIndex=j;
    }
   }
  }
  Get<Button>("Choose").Click+=delegate{
   var f=new Microsoft.Win32.OpenFileDialog{Filter="Disque européen Wii (*.rvz)|*.rvz",Title="Choisir ta copie de Muramasa"};
   if(f.ShowDialog(window)==true)Start(f.FileName);
  };
  Get<Button>("Folder").Click+=delegate{try{Directory.CreateDirectory(data);Process.Start("explorer.exe","\""+data+"\"");}catch(Exception e){ShowState("Dossier inaccessible",e.Message,false);}};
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