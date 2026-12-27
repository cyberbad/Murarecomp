from pathlib import Path
import shutil,sys,zipfile
w=Path(sys.argv[1]).resolve()
out=Path(sys.argv[2]).resolve()
def cp(f,name):
 dest=out/name
 dest.parent.mkdir(parents=True,exist_ok=True)
 shutil.copy2(f,dest)
def tree(root,name,skip=()):
 for f in root.rglob('*'):
  r=f.relative_to(root)
  if f.is_file() and not any(x in r.parts for x in ('__pycache__',*skip)):cp(f,Path(name)/r)
p=Path(sys.executable).parent
for n in ['python.exe','python312.dll','python3.dll','vcruntime140.dll','vcruntime140_1.dll','LICENSE.txt']:cp(p/n,'py/'+n)
tree(p/'DLLs','py/DLLs')
with zipfile.ZipFile(out/'py/python312.zip','w',zipfile.ZIP_DEFLATED) as z:
 for f in (p/'Lib').rglob('*.py'):
  r=f.relative_to(p/'Lib')
  if r.parts[0] not in ('site-packages','test','idlelib','tkinter','ensurepip'):z.write(f,str(r))
for n in ['DolphinTool.exe','portable.txt','COPYING']:cp(w/'Dolphin-x64'/n,'dolphin/'+n)
tree(w/'Dolphin-x64/Licenses','dolphin/Licenses')
c=w/'clang64'
for f in (c/'bin').iterdir():
 if f.name in ['clang.exe','ld.lld.exe','ninja.exe','ld.exe'] or (f.suffix=='.dll' and f.name!='libclang.dll'):cp(f,'clang64/bin/'+f.name)
tree(c/'include','clang64/include',('c++','clang','clang-c','lld','glslang'))
tree(c/'lib/clang','clang64/lib/clang')
tree(c/'share/licenses','clang64/share/licenses')
for f in (c/'lib').iterdir():
 if f.is_file() and not f.name.startswith(('libclang','libLLVM','liblld','libSPIRV','libglslang')):cp(f,'clang64/lib/'+f.name)
for f in (c/'bin').glob('*.dll'):
 if f.name in ['glfw3.dll','SDL3.dll','libshaderc_shared.dll','libc++.dll','libunwind.dll','libwinpthread-1.dll','libiconv-2.dll','libcharset-1.dll','libSPIRV-Tools.dll','libSPIRV-Tools-opt.dll','libSPIRV-Tools-shared.dll','glslang.dll','libglslang-default-resource-limits.dll','SPIRV.dll','zlib1.dll','libz-1.dll','libzstd.dll','libffi-8.dll','libSPIRV-Tools-diff.dll','libSPIRV-Tools-link.dll','libSPIRV-Tools-lint.dll','libSPIRV-Tools-reduce.dll','libzlibwapi.dll']: cp(f,'play/'+f.name)
