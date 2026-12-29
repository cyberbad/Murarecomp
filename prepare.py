"""Windowless preparation of a local Muramasa disc. No network access."""
import argparse, hashlib, os, re, shutil, subprocess, sys, zipfile, traceback
from pathlib import Path


ROOT = Path(__file__).resolve().parent
DOLS = {"RSFP99":"c810d650f9a78dcc6a37eb6128b786fe51ed8e1eeea1c1cb4f0cd02089fcb212",
        "RSFE7U":"561954898defb636247fab0f333c642445ec46a6fe5490df864588c17c28fea0",
        "RSFJ99":"3d794cf8b9c0aa0e7e10307ebf88e11557f22c5c6f2c2eca60986939462b0c9a"}

def progress(n, message):
    print(f"progress {n} {message}",flush=True)

class Wrong(Exception): pass

def sha(path):
    with path.open('rb') as f:
        return hashlib.file_digest(f,'sha256').hexdigest()

def prepare(data, game, log):
    game_dir = data/'game'
    game_dir.mkdir(exist_ok=True)
    formats = ('.rvz','.iso','.gcz','.wbfs')
    index = game_dir/'format.txt'
    ext = Path(game).suffix.lower() if game else (index.read_text().strip() if index.exists() else '.rvz')
    if ext not in formats: raise Wrong("Choose an RVZ, ISO, GCZ or WBFS disc.")
    source = game_dir/('source'+ext)
    stamp = game_dir/'build.txt'
    scratch = data/'cache'/'build-mura'
    if scratch.is_symlink() or scratch.is_junction():
        raise ValueError("Invalid working folder")
    if scratch.exists():
        shutil.rmtree(scratch)
    image = Path(game).resolve() if game else source
    if not image.is_file():
        raise Wrong("Choose your Muramasa RVZ (RSFP99, RSFE7U, RSFJ99).")
    with image.open('rb') as f:
        b=f.read(96)
    if ext=='.rvz' and b[:4]!=b'RVZ\1':
        raise Wrong("Invalid RVZ.")
    hint=(b[88:94] if ext=='.rvz' else b[:6] if ext=='.iso' else None)
    if hint is not None and hint not in [x.encode() for x in DOLS]:
        raise Wrong("Expected RSFP99, RSFE7U or RSFJ99.")
    digest=sha(image)
    if source.is_file() and stamp.is_file():
        for region in DOLS:
            wrd=game_dir/(region+'.wrd')
            if wrd.is_file() and stamp.read_text().split()==[region.lower()+'-win64-1',digest,str(wrd.stat().st_size)] and (image==source or sha(source)==digest):
                progress(1,"Already built")
                return
    if shutil.disk_usage(data).free < 4500000000:
        raise OSError("Free at least 5 GB on the game drive.")
    progress(0.02,"Preparing local tools")
    scratch.mkdir(parents=True)
    with zipfile.ZipFile(ROOT/'tools.zip') as z:
        z.extractall(scratch)
    env=os.environ.copy()
    env.update(MSYS2_ROOT=str(scratch),TEMP=str(scratch),TMP=str(scratch),PYTHONUTF8='1',
        PYTHONNOUSERSITE='1',PYTHONDONTWRITEBYTECODE='1',MURAMASA_PRELINKED='1',
        PATH=str(scratch/'clang64/bin')+os.pathsep+os.environ['SystemRoot']+'\\System32')
    progress(0.10,"Extracting disc")
    if image!=source:
        shutil.copyfile(image,scratch/source.name)
        image=scratch/source.name
    disc=scratch/'disc'
    rc=subprocess.call([scratch/'dolphin/DolphinTool.exe','extract','-g','-q','-i',image,'-o',disc],
        cwd=scratch,env=env,stdout=log,stderr=log)
    if rc or not (disc/'DATA/sys/main.dol').is_file():
        raise Wrong("Could not read the disc. Check the original disc image.")
    region=(disc/'DATA/sys/boot.bin').read_bytes()[:6].decode('ascii','replace')
    if region not in DOLS or (hint is not None and hint!=region.encode()) or sha(disc/'DATA/sys/main.dol')!=DOLS[region]:
        raise Wrong("Unsupported Muramasa disc revision.")
    print("Disc:",region,file=log)
    key=region.lower()+'-win64-1 '+digest
    wrd=game_dir/(region+'.wrd')
    progress(0.22,"Translating PowerPC code")
    cmd=[sys.executable,'-s','-B','-u','recomp/tools/add_game.py',str(disc/'DATA'),'--jobs',str(min(6,os.cpu_count() or 2))]
    with subprocess.Popen(cmd,cwd=scratch,env=env,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,
                          text=True,encoding='utf-8',errors='replace') as p:
        for line in p.stdout:
            log.write(line)
            m=re.match(r'\[(\d+)/(\d+)\]',line)
            if m:
                i,n=map(int,m.groups())
                progress(round(.30+.60*i/n,3),f"Compiling {i}/{n}")
            if '== pack' in line:
                progress(.92,'Packing Windows game')
    if p.returncode:
        raise RuntimeError("Compilation failed. See logs/setup.log.")
    result=scratch/'games'/wrd.name
    size=result.stat().st_size
    if not size: raise RuntimeError("Empty disc")
    stamp.unlink(missing_ok=True)
    if image!=source: image.replace(source)
    index.write_text(ext)
    result.replace(wrd)
    (scratch/'build.txt').write_text(f'{key} {size}\n')
    (scratch/'build.txt').replace(stamp)
    shutil.rmtree(scratch,ignore_errors=True)
    progress(1,"Ready to play")

def main():
    parser=argparse.ArgumentParser()
    parser.add_argument('--game')
    parser.add_argument('--data',default=os.getenv('RECOMPLAUNCHER_DATA',ROOT/'recompdata'))
    args=parser.parse_args()
    data=Path(args.data).resolve()
    (data/'logs').mkdir(parents=True,exist_ok=True)
    with (data/'logs/setup.log').open('w',encoding='utf-8',buffering=1) as log:
        try:
            prepare(data,args.game,log)
        except Wrong as e:
            print("wrong-input game",e,flush=True)
            return 2
        except Exception as e:
            traceback.print_exc(file=log)
            print("Preparation failed:",e,flush=True)
            return 1
    return 0
if __name__=='__main__': sys.exit(main())
