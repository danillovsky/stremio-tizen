# Samsung TVs (preview)

The Samsung build is a preview, and it has not been run on a Samsung TV yet. How to install it is in the [README](../README.md). The package ID is `DvStremio1` and the app ID is `DvStremio1.StremioOrigin`, so it can sit beside Origin's own package.

## Build

GitHub builds the package on every push to `main` (`.github/workflows/tizen.yml`); the file is in the run's artifacts. By hand, run `bash packaging/tizen/pack.sh --clean`: it writes `Stremio-Tizen.tpk` and its `.sha256` to `dist/` (or `$OUT`). `packaging/tizen/RELEASE_VERSION` is the version people see.

You need Bash on Linux or WSL with Zig 0.17.0, CMake, Ninja, pkg-config, Python 3, `shasum`, `unzip` and the .NET 8 SDK (`DOTNET` if it is not on PATH). `TIZEN_SYSROOT` (default `$ORIGIN_BUILD/tizen/sysroot`) must point at an ARM soft-float sysroot with EGL, GLES2, curl and PulseAudio headers, an ARM `usr/lib/libGLESv2.so` and the PulseAudio pkg-config files. Put the [SDL 2.30.12](https://www.libsdl.org/release/SDL2-2.30.12.tar.gz) and [zlib 1.3.1](https://zlib.net/fossils/zlib-1.3.1.tar.gz) tarballs in `$ORIGIN_BUILD/src` (default `~/origin-build/src`); the build checks both hashes.

`pack.sh` builds the native library, the pinned torrent engine and four .NET hosts (Tizen 4 to 5.5, 6.0, 6.5, and 7 or later), and checks that the TPK holds the engine it built. At start-up a small picker chooses the host for the TV's Tizen version. The .NET SDK signs the package with its development certificate, which Apps2Samsung replaces on install.

## Checks on a TV

None of these has been run yet. When someone runs them, record the TV model, Tizen and firmware versions, the Apps2Samsung version, the build commit and the TPK's SHA-256.

| Check | Passes when |
| --- | --- |
| Install and cold start | It installs in Developer Mode and opens from Apps after the TV is switched off at the wall and on again. |
| Remote and sign-in | The arrows, OK and Back work. Sign-in reaches Home, and the session is still there after reopening the app. |
| Direct MP4 and HLS | Both test clips play with sound and moving picture, and seeking in the MP4 works. |
| Subtitles | The SRT on the MP4 and the embedded track on the torrent change at the right times. |
| Leave and come back | Going to the TV's Home during playback and back to Origin resumes at the same point, and the remote still works. |
| Update over an older build | A test build with a lower `VERSION` (such as `2.99.0`), the same package ID and the same signing profile keeps its settings and sign-in when the new TPK is installed over it. |
| Torrent play, seek and stop | The picture starts before the whole file has arrived, seeking both ways works, and after stopping, the torrent's files in the engine's logged cache folder are gone and peer traffic stops. |

For test media, run `bash tests/tizen/serve.sh <LAN IPv4>` on a Linux machine the TV can reach on TCP 8765 and 6881 (from WSL, make sure those ports are reachable from the TV). It needs FFmpeg with libx264 and the Python libtorrent module. Add the local addon URL it prints and open the **Origin TV tests** catalog. The addon serves a generated test pattern with a tone as MP4 and HLS, with subtitles, and seeds the same clip as a torrent at a limited rate. The seeder's byte counts and Origin's playback log show when the picture started and when the torrent was removed.
