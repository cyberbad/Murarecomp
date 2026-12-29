using System;
using System.IO;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Reflection;
class Test {
 [STAThread] static void Main(string[] args){
 var app=new Application();
 var t=Assembly.LoadFrom(Path.GetFullPath(args[0])).GetType("Launcher");
 var flags=BindingFlags.NonPublic|BindingFlags.Static;
 t.GetField("root",flags).SetValue(null,Path.GetDirectoryName(Path.GetFullPath(args[0]))); string dir=Path.GetFullPath(args[1]);
 Directory.CreateDirectory(dir);
 string ini=Path.Combine(dir,"muramasa.ini");
 if(File.Exists(ini))throw new Exception("Test directory must be empty");
 foreach(string lang in "en-US fr-FR de-DE es-MX it-IT ja-JP pt-BR".Split(' ')){
 System.Threading.Thread.CurrentThread.CurrentUICulture=new CultureInfo(lang);
 t.GetMethod("Init",flags).Invoke(null,new object[]{new[]{"--data",dir}});
 var w=(Window)t.GetField("window",flags).GetValue(null);
 w.Measure(new Size(744,1000));w.Arrange(new Rect(w.DesiredSize));w.UpdateLayout();
 string title=((Button)w.FindName("Play")).Content.ToString();
 string auto=((ComboBox)w.FindName("Lang")).Text;
 Console.WriteLine(lang+" "+title+" "+auto+" "+w.DesiredSize);
 if(lang=="pt-BR"&&!title.Contains("Play"))throw new Exception("Fallback");
 var scale=(ComboBox)w.FindName("Scale");
 if(scale.SelectedIndex!=(lang=="en-US"?2:3))throw new Exception("Scale");
 scale.SelectedIndex=1;
 t.GetMethod("Save",flags).Invoke(null,null);
 if(!File.ReadAllText(ini).Contains("scale = 1.5"))throw new Exception("Save");
 File.WriteAllText(ini,"scale = 3\nicons = ps\n");
 w.Close();
 }
 }
}
