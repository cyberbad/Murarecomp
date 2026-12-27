#include <assert.h>
#include <stdlib.h>
#include <string.h>
#include "../recomp/runtime/muramasa.h"
_Atomic int murapad,mura_mode;
static unsigned char pixels[512*512*4];
static void check_face(int x,int y,const unsigned char *expected) {
  for(int j=0;j<7;j++)for(int i=0;i<5;i++){
    int offset=4*((y-7+2*j)*256+x-5+2*i);
    assert(pixels[offset+3]==255);
    assert((pixels[offset]==255)==!!(expected[j]&(16>>i)));
  }
}
int main(void){
  mura_mode=mura_parse_mode("auto");
  murapad=M_XBOX; assert(style()==1);
  murapad=M_PS; assert(style()==2);
  mura_cycle(); assert(style()==1);
  mura_cycle(); assert(style()==2);
  murapad=M_XBOX; assert(style()==2);
  mura_cycle(); assert(style()==0);
  mura_cycle(); assert(style()==1);
  assert(mura_parse_mode("ps")==M_PS && mura_parse_mode("wii")==M_WII);
  const unsigned char B[]={30,17,17,30,17,17,30},circle[]={14,17,17,17,17,17,14};
  for(int pad=1;pad<=2;pad++){
    memset(pixels,123,sizeof pixels);
    prompts(pixels,1,pad);
    check_face(60,12,pad==1?B:circle);
    check_face(36,12,pad==1?B:circle);
    for(int y=69;y<79;y++)for(int x=146;x<156;x++)
      assert(pixels[4*(256*y+x)+3]==0);
    assert(pixels[4*(256*70+145)]==123);
    assert(pixels[256*128*4]==123);
    prompts(pixels,2,pad);
    assert(pixels[256*256*4]==123);
    prompts(pixels,3,pad);
  }
  puts("Xbox and PlayStation prompt checks passed");
}
