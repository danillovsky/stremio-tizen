#!/bin/bash
# installer/pack.sh <osx-arm64|osx-x64|win-x64> <Stremio-Tizen.tpk> <its version> <output folder>
# The installer with everything inside: the program, apps2samsung-cli (GPL-3.0, pinned by checksum) and the TV app.
set -euo pipefail
RID="$1"; TPK="$(cd "$(dirname "$2")" && pwd)/$(basename "$2")"; V="$3"; mkdir -p "$4"; OUT="$(cd "$4" && pwd)"
ROOT="$(cd "$(dirname "$0")/.." && pwd)"; W="$(mktemp -d)"; trap 'rm -rf "$W"' EXIT
CLI_V=3.3.1
case "$RID" in
  osx-arm64) A="osx-arm64.tar.gz"; SUM=f3a63efb340a66791108ca7ff5f968cbd28c24608c0b891f73fa853ab34d3a81;;
  osx-x64)   A="osx-x64.tar.gz";   SUM=80fb2a81a7ea8b6e577582aaf2cbaee82e8719dc8dd2ffa88cb679ddf45b5c8d;;
  win-x64)   A="win-x64.zip";      SUM=286fc1fcd3c82a3f39a0cff90c5699818300add981bbc44b77e2d1a04289b351;;
  *) echo "unknown system $RID" >&2; exit 1;;
esac
curl -fsSL --retry 3 -o "$W/cli" "https://github.com/Apps2Samsung/Apps2Samsung/releases/download/v$CLI_V/Apps2Samsung.Cli-v$CLI_V-$A"
if command -v sha256sum >/dev/null; then GOT="$(sha256sum "$W/cli" | cut -d' ' -f1)"; else GOT="$(shasum -a 256 "$W/cli" | cut -d' ' -f1)"; fi
[ "$GOT" = "$SUM" ] || { echo "apps2samsung-cli: wrong checksum" >&2; exit 1; }
mkdir -p "$W/tool" "$W/package"
# 7z: the Windows runner has no unzip
case "$A" in *.zip) 7z x -bso0 -o"$W/tool" "$W/cli";; *) tar -xzf "$W/cli" -C "$W/tool";; esac
BIN="$(find "$W/tool" -type f \( -name apps2samsung-cli -o -name apps2samsung-cli.exe \) | head -1)"
[ -n "$BIN" ] || { echo "apps2samsung-cli is not in its archive" >&2; find "$W/tool" >&2; exit 1; }
TOOL="$(dirname "$BIN")"
cp "$TPK" "$W/package/Stremio-Tizen.tpk"; echo "$V" > "$W/package/version.txt"
dotnet publish "$ROOT/installer/app/StremioInstaller.csproj" -c Release -r "$RID" --self-contained true \
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=none -o "$W/bin" -v quiet
if [ "$RID" = win-x64 ]; then
  D="$W/Instalador-Stremio-TV"; mkdir -p "$D"
  cp -R "$W/bin/." "$D/"; cp -R "$TOOL" "$D/tool"; cp -R "$W/package" "$D/package"; mv "$D/StremioInstaller.exe" "$D/Instalador Stremio TV.exe"
  cp "$ROOT/LICENSE" "$D/LICENSE.txt"; cp "$ROOT/installer/NOTICE.txt" "$D/"
  (cd "$W" && 7z a -tzip -bso0 "$OUT/Instalador-Stremio-TV-Windows.zip" Instalador-Stremio-TV)
else
  APP="$W/Instalador Stremio TV.app"; C="$APP/Contents"; mkdir -p "$C/MacOS" "$C/Resources"
  cp -R "$W/bin/." "$C/MacOS/"; cp -R "$TOOL" "$C/Resources/tool"; chmod +x "$C/Resources/tool/apps2samsung-cli"; cp -R "$W/package" "$C/Resources/package"
  cp "$ROOT/LICENSE" "$C/Resources/LICENSE.txt"; cp "$ROOT/installer/NOTICE.txt" "$C/Resources/"
  mkdir "$W/icon.iconset"; for s in 16 32 128 256 512; do sips -z $s $s "$ROOT/docs/samsung/icon.png" --out "$W/icon.iconset/icon_${s}x$s.png" >/dev/null; done
  iconutil -c icns -o "$C/Resources/icon.icns" "$W/icon.iconset"
  sed "s/@VERSION@/$V/" "$ROOT/installer/Info.plist" > "$C/Info.plist"; plutil -lint "$C/Info.plist" >/dev/null
  codesign --force --sign - "$C/Resources/tool/apps2samsung-cli"; codesign --force --deep --sign - "$APP"; codesign --verify --deep --strict "$APP"
  N=$([ "$RID" = osx-arm64 ] && echo Apple-Silicon || echo Intel)
  ditto -c -k --keepParent "$APP" "$OUT/Instalador-Stremio-TV-Mac-$N.zip"
fi
"$TOOL/$(basename "$BIN")" --version || [ "$RID" = osx-x64 ]
ls -la "$OUT"
