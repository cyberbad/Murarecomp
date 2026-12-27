#pragma once
#include <stdlib.h>
#include <string.h>

// The GLFW thread changes the selection. The renderer reads it on each atlas bind.
extern _Atomic int murapad, mura_mode;
enum { M_AUTO, M_XBOX, M_PS, M_WII };
static inline int mura_parse_mode(const char *s) {
  if(s && !strcmp(s,"ps"))return M_PS;
  if(s && !strcmp(s,"xbox"))return M_XBOX;
  if(s && !strcmp(s,"wii"))return M_WII;
  return M_AUTO;
}
static inline void mura_cycle(void) {
  mura_mode=(mura_mode+1)%4;
}
static inline int style(void) {
  int mode=mura_mode, detected=murapad;
  if(mode!=M_AUTO)return mode==M_WII?0:mode;
  if(detected)return detected==M_WII?0:detected;
  const char *fallback=getenv("RECOMPLAUNCHER_PAD");
  if(fallback && !strcmp(fallback,"playstation"))return M_PS;
  if(fallback && !strcmp(fallback,"xbox"))return M_XBOX;
  return 0;
}
