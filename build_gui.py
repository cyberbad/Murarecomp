from pathlib import Path
import os,subprocess,sys
def build_gui(out):
    framework=Path(os.environ['SystemRoot'])/'Microsoft.NET/Framework64/v4.0.30319'
    refs=['WindowsBase','PresentationCore','PresentationFramework']
    subprocess.run([framework/'csc.exe','/nologo','/target:winexe','/platform:x64','/codepage:65001','/r:System.Xaml.dll',
        *['/r:'+str(framework/'WPF'/(n+'.dll')) for n in refs],
        '/resource:Strings.txt,Strings.txt','/resource:Launcher.xaml,Launcher.xaml','/out:'+str(Path(out).resolve()/'Murarecomp.exe'),'Launcher.cs'],
        cwd=Path(__file__).resolve().parent,check=True)
if __name__=='__main__':build_gui(sys.argv[1])