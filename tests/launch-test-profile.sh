#!/bin/sh
# Start Silksong through GE-Proton directly (no Steam launch-arguments dialog), BepInEx from the "test" profile.
G="$HOME/.local/share/Steam/steamapps/common/Hollow Knight Silksong"
export STEAM_COMPAT_DATA_PATH="$HOME/.local/share/Steam/steamapps/compatdata/1030300"
export STEAM_COMPAT_CLIENT_INSTALL_PATH="$HOME/.local/share/Steam"
export SteamAppId=1030300 SteamGameId=1030300
export WINEDLLOVERRIDES="winhttp=n,b"
# The profile's BepInEx, as the Windows path Proton sees (Z: is the Linux root).
PRELOADER="Z:$(printf '%s' "$HOME/.config/r2modmanPlus-local/HollowKnightSilksong/profiles/${PROFILE:-test}/BepInEx/core/BepInEx.Preloader.dll" | tr / '\\')"
LOG="${LOG:-${TMPDIR:-/tmp}/spool-test-proton.log}"
cd "$G"
exec "$HOME/.local/share/Steam/compatibilitytools.d/${PROTON:-GE-Proton11_11}/proton" run "$G/Hollow Knight Silksong.exe" \
  --doorstop-enable true --doorstop-target-assembly "$PRELOADER" \
  > "$LOG" 2>&1
