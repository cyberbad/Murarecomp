"""Build the portable Windows release from source and a local dependency kit."""
import sys,os,shutil,zipfile,subprocess
from pathlib import Path
src=Path(__file__).resolve().parent
kit,build,out=map(lambda s:Path(s).resolve(),sys.argv[1:4])
if build.exists() or out.exists():raise SystemExit("Use two new, empty paths")
build.mkdir(parents=True)
out.mkdir(parents=True)
from build_gui import build_gui
build_gui(out)
for parent in [build,out]:
    shutil.copytree(kit/'py',parent/'py')
shutil.copytree(src/'recomp',build/'recomp',ignore=shutil.ignore_patterns('__pycache__','*.pyc','build','build-*'))
base=build/'recomp/build'
(base/'obj').mkdir(parents=True)
os.environ.update(MSYS2_ROOT=str(kit),PATH=str(kit/'clang64/bin')+os.pathsep+os.environ['SystemRoot']+'\\System32',PYTHONDONTWRITEBYTECODE='1')
subprocess.run([sys.executable,build/'recomp/translate/build_file.py',base],check=True)
subprocess.run(['ninja','-j','6','wii-recomp.exe'],cwd=base,check=True)
shutil.copy2(base/'wii-recomp.exe',out)
for f in (kit/'play').glob('*.dll'):shutil.copy2(f,out)
for name in ['prepare.py','LICENSE','CREDITS.md','README.md','README.fr.md','BUILD.md','recomplauncher.json']:
    shutil.copy2(src/name,out)
shutil.copytree(src/'assets',out/'assets')
shutil.copytree(src/'notices',out/'notices')
shutil.copy2(src/'SOURCES.md',out/'SOURCES.md')
shutil.copytree(kit/'clang64/share/licenses',out/'licenses/msys2')
shutil.copytree(kit/'dolphin/Licenses',out/'licenses/dolphin')
shutil.copy2(kit/'dolphin/COPYING',out/'licenses/Dolphin-COPYING')
with zipfile.ZipFile(out/'tools.zip','w',zipfile.ZIP_DEFLATED,compresslevel=2) as z:
    for root,dirs in [(kit,['clang64','dolphin']),(build,['recomp/runtime','recomp/translate','recomp/tools'])]:
        for d in dirs:
            for f in (root/d).rglob('*'):
                if f.is_file() and '__pycache__' not in f.parts:z.write(f,f.relative_to(root))
    z.write(base/'libconsole.a','recomp/build/libconsole.a')
with zipfile.ZipFile(Path(str(out)+'.zip'),'w',zipfile.ZIP_DEFLATED,compresslevel=3) as z:
    for f in out.rglob('*'):
        if f.is_file():z.write(f,f.relative_to(out),compress_type=zipfile.ZIP_STORED if f.suffix=='.zip' else zipfile.ZIP_DEFLATED)

