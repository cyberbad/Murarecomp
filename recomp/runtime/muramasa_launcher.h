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
extern int mura_windows_language(void);
static int mura_language;
static char *mura_disc;
static const char *mura_id;
static void mura_resolve_disc(void){
  char version[32]={0};
  FILE *fp=fopen("game/build.txt","r");
  if(fp){fscanf(fp,"%31s",version);fclose(fp);}
  if(!strcmp(version,"rsfp99-win64-1")){mura_id="RSFP99";mura_disc="game/RSFP99.wrd";}
  else if(!strcmp(version,"rsfe7u-win64-1")){mura_id="RSFE7U";mura_disc="game/RSFE7U.wrd";mura_language=1;}
  else if(!strcmp(version,"rsfj99-win64-1")){mura_id="RSFJ99";mura_disc="game/RSFJ99.wrd";mura_language=0;}
  else {fprintf(stderr,"Unknown or missing Murarecomp build.\n");exit(2);}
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
  int scale=2,half=0;
  mura_language=mura_windows_language();
  const char *mode=getenv("RECOMPLAUNCHER_MODE");
  int full=mode&&!strcmp(mode,"bigpicture");
  char pad[32]="auto",sync[32]="fifo";
  FILE *f=fopen("muramasa.ini","r");
  if(f){
    char line[256],k[32],v[32];
    while(fgets(line,sizeof line,f)){
      if(sscanf(line," %31[^ =\t] = %31s",k,v)!=2)continue;
      if(!strcmp(k,"scale")&&strlen(v)==1&&*v>='1'&&*v<='4'){scale=*v-'0';half=0;}
      if(!strcmp(k,"scale")&&!strcmp(v,"1.5")){scale=3;half=1;}
      if(!strcmp(k,"language")){
        const char *codes[]={"auto","en","de","fr","es","it"};
        for(int i=0;i<6;i++)if(!strcmp(v,codes[i]))mura_language=i?i:mura_windows_language();
      }
      if(!strcmp(k,"screen")&&!strcmp(v,"fullscreen"))full=1;
      if(!strcmp(k,"screen")&&!strcmp(v,"window"))full=0;
      if(!strcmp(k,"icons")&&(!strcmp(v,"ps")||!strcmp(v,"xbox")||!strcmp(v,"wii")))strcpy(pad,v);
      if(!strcmp(k,"present")&&(!strcmp(v,"mailbox")||!strcmp(v,"immediate")))strcpy(sync,v);
    }
    fclose(f);
  }
  mura_resolve_disc();
  extern int gx_scale_numerator,gx_scale_denominator;
  gx_scale_numerator=scale;gx_scale_denominator=half?2:1;
  setenv("WII_RECOMP_ATTACHMENT","classic",1);setenv("WII_RECOMP_REMOTES","simulated",1);
  mura_mode=mura_parse_mode(pad);setenv("WII_RECOMP_PRESENT",sync,1);
  setenv("WII_RECOMP_FULLSCREEN",full?"1":"0",1);
  setenv("MURA_CONTROLLER_EXIT","1",1);
  fprintf(stderr,"%s scale=%.1f language=%d fullscreen=%d icons=%s present=%s\n",mura_id,(double)scale/(half?2:1),mura_language,full,pad,sync);
}
