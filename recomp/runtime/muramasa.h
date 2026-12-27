#include <stdio.h>
extern _Atomic int murapad;
static int style(void){
 const char *s=getenv("MURAMASA_PAD");
 if(s && !strcmp(s,"ps"))return 2;
 if(s && !strcmp(s,"xbox"))return 1;
 if(s && !strcmp(s,"wii"))return 0;
 const char *fallback=getenv("RECOMPLAUNCHER_PAD");
 if(!murapad && fallback && !strcmp(fallback,"playstation"))return 2;
 if(!murapad && fallback && !strcmp(fallback,"xbox"))return 1;
 return murapad;
}
static unsigned identify(const unsigned char *src){
 unsigned h=2166136261u;
 for(int i=0;i<32768;i++) h=(h^src[i])*16777619u;
 return h;
}
// Seven rows of five pixels, indexed by physical position.
static const unsigned char glyph[][7]={
 {30,17,17,30,17,17,30},{14,17,17,31,17,17,17},{17,17,10,4,4,4,4},{17,17,10,4,10,17,17},
 {14,17,17,17,17,17,14},{17,17,10,4,10,17,17},{4,4,10,10,17,17,31},{31,17,17,17,17,17,31},
 {16,16,16,16,16,16,31},{31,4,4,4,4,4,4},{4,12,4,4,4,4,14},{14,17,1,2,4,8,31},
 {31,0,0,31,0,0,31},{30,18,23,21,29,5,7},{30,17,17,30,20,18,17},{15,16,16,14,1,1,30}
};
static void icon(unsigned char *dst,int cx,int cy,int r,int a,int b,int mono){
 int scale=r>=20?4:2;
 for(int y=-r;y<r;y++)for(int x=-r;x<r;x++){
  unsigned char *p=dst+4*((cy+y)*(mono==2?512:256)+cx+x);
  int d=(2*x+1)*(2*x+1)+(2*y+1)*(2*y+1);
  if(d>4*r*r){memset(p,0,4);continue;}
  int u=x+(b<0?5*scale/2:6),v=y+7*scale/2;
  if(b>=0 && u>=5)u=u==5?-1:u-1;
  int k=b>=0 && u>=5?b:a;
  int col=b<0?u/scale:u%5;
  int ink=u>=0 && u<5*scale && v>=0 && v<7*scale && (glyph[k][v/scale]&(16>>col));
  int border=mono?3:1; int edge=d>4*(r-border)*(r-border);
  int val=ink?255:edge?185:24;
  p[0]=p[1]=p[2]=mono?255:val;
  p[3]=mono?(ink||edge?255:0):255;
 }
}

static void prompts(unsigned char *dst,int kind,int pad){
 static int logged;
 if(!(logged&(1<<kind))){fprintf(stderr,"Muramasa: atlas %d pad=%d\n",kind,pad);logged|=1<<kind;}
 int a=pad==2?4:0;
 if(kind==3){
  icon(dst,138,400,22,a,-1,2);icon(dst,345,487,22,a,-1,2);return;
 }
 if(kind==2){
  icon(dst,173,126,22,a,-1,1);icon(dst,165,191,22,a,-1,1);return;
 }
 // Only remove the separate pressed-state lettering for replaced keys.
 static const int overlays[][4]={
 {152,1,161,13},{163,1,172,11},{131,25,141,38},{153,25,162,35},
 {119,47,131,59},{135,69,144,82},{146,69,156,79},{133,89,142,102},{134,109,143,121},
 {121,1,137,10},{133,47,143,59},{155,47,163,58},{158,69,166,80},{145,109,162,121}
 };
 for(unsigned k=0;k<sizeof overlays/sizeof *overlays;k++){
  const int *r=overlays[k];
  for(int y=r[1];y<r[3];y++)memset(dst+4*(256*y+r[0]),0,4*(r[2]-r[0]));
 }
 icon(dst,60,12,12,a,-1,0);icon(dst,60,36,12,a+1,-1,0);
 icon(dst,84,12,12,a+2,-1,0);icon(dst,84,36,12,a+3,-1,0);
 icon(dst,36,12,12,a,-1,0);icon(dst,36,80,10,a+1,-1,0);
 icon(dst,11,59,10,12,-1,0);icon(dst,35,59,10,13,-1,0);
 icon(dst,107,98,10,8,pad==2?10:0,0);icon(dst,59,100,10,14,pad==2?10:0,0);
 icon(dst,108,78,10,8,pad==2?11:9,0);icon(dst,12,102,10,14,pad==2?11:9,0);
}
