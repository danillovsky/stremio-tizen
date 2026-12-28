/* Samsung TV capabilities and the host's SDL bridge. */
#ifndef SB_TARGET_H
#define SB_TARGET_H
#define SB_TPK 1
#define SB_PKG_KIND "_tizen.tpk"
#define SB_FORK_REPO "danillovsky/stremio-tizen"
#define SB_FORK_ASSET "Stremio-Tizen.tpk"
#define SB_FORK_NAME "Stremio for Samsung TV"
#define SB_FORK_STORE "tizen"
#define SB_TV_UX 1 /* the screens made for the Apple TV build, moved with the Samsung remote's arrows */
#define SB_DL_SUFFIX ".so"
#define SB_MANUAL_UPDATE 1
#define SB_GL_ES 1
#define SB_HAS_USB 0
#define SB_HAS_CAST 0
#define SB_HAS_DTS 0
#define SB_CACHE_MB 80
#define SB_IMG_BUDGET_MB 40
#define SB_TEX_COMPRESS 1
#define SB_VTX_CLIENT_ARRAYS 1
#define SB_BEST_ON_BY_DEFAULT 1 /* Play starts the film by itself, no list first, until switched off */
#define SB_BEST_RANK_DEFAULT "lang" /* ... the wanted language before anything else (dubbed, else subtitled) */
#define SB_PREF_RES_DEFAULT "1080" /* ... in 1080p, then lower; the player's Quality button goes up to 4K */
#define SB_PREF_RES_SOFT 1 /* ... and above that only when nothing else has the language */
#include "host_bridge.h"
#endif
