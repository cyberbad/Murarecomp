#include "prompt_mode.h"
// Windows front end. Called only for --prepare, --play or the standalone no-argument entry.
#include <process.h>
#include <direct.h>
#include <errno.h>
static int mura_prepare(int argc,char **argv){
  const char *args[12]={"py\\python.exe","-I","-B","-X","utf8","-u","prepare.py"};
  if(argc>5)return 2;
  for(int i=2;i<argc;i++){
    if(strchr(argv[i],'"'))return 2;
    char *s=malloc(strlen(argv[i])+3);
    if(!s)return 1;
    sprintf(s,"\"%s\"",argv[i]);
    args[5+i]=s;
  }
  intptr_t rc=_spawnv(_P_WAIT,args[0],args);
  if(rc<0){perror("Cannot start py/python.exe");return 1;}
  return (int)rc;
}
static void mura_play(const char *dir){
  if(!dir||!*dir)dir="recompdata";
  _mkdir(dir);
  if(_chdir(dir)){perror(dir);exit(1);}
  _mkdir("cache");_mkdir("logs");
  remove("logs/previous.log");
  rename("logs/run.log","logs/previous.log");
  if(!freopen("logs/run.log","wb",stderr))exit(1);
  const char *paths[][2]={{"SAVES","saves"},{"SHADER_CACHE","cache/shaders"},{"CACHE","cache/native"},
    {"TITLE_DATA","cache/titles"},{"GAPS","logs/gaps.txt"},{"REMOTE_SLOTS","remotes.txt"},
    {"CONTROLLERS","controllers.ini"},{"CERTIFICATES","certificates"},{"MEMORY_CARD_A","saves/card.raw"}};
  for(unsigned i=0;i<sizeof paths/sizeof *paths;i++){
    char name[64];sprintf(name,"WII_RECOMP_%s",paths[i][0]);setenv(name,paths[i][1],1);
  }
  int scale=3;
  const char *mode=getenv("RECOMPLAUNCHER_MODE");
  int full=mode&&!strcmp(mode,"bigpicture");
  char pad[32]="auto",sync[32]="fifo";
  FILE *f=fopen("muramasa.ini","r");
  if(f){
    char line[256],k[32],v[32];
    while(fgets(line,sizeof line,f)){
      if(sscanf(line," %31[^ =\t] = %31s",k,v)!=2)continue;
      if(!strcmp(k,"scale")&&strlen(v)==1&&*v>='1'&&*v<='4')scale=*v-'0';
      if(!strcmp(k,"screen")&&!strcmp(v,"fullscreen"))full=1;
      if(!strcmp(k,"screen")&&!strcmp(v,"window"))full=0;
      if(!strcmp(k,"icons")&&(!strcmp(v,"ps")||!strcmp(v,"xbox")||!strcmp(v,"wii")))strcpy(pad,v);
      if(!strcmp(k,"present")&&(!strcmp(v,"mailbox")||!strcmp(v,"immediate")))strcpy(sync,v);
    }
    fclose(f);
  }
  extern int gx_scale_numerator,gx_scale_denominator;
  gx_scale_numerator=scale;gx_scale_denominator=1;
  setenv("WII_RECOMP_ATTACHMENT","classic",1);setenv("WII_RECOMP_REMOTES","simulated",1);
  mura_mode=mura_parse_mode(pad);setenv("WII_RECOMP_PRESENT",sync,1);
  setenv("WII_RECOMP_FULLSCREEN",full?"1":"0",1);
  setenv("MURA_CONTROLLER_EXIT","1",1);
  fprintf(stderr,"RSFP99 scale=%d fullscreen=%d icons=%s present=%s\n",scale,full,pad,sync);
}
