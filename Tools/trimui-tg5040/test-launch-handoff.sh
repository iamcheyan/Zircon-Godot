#!/bin/sh
# Run on a development host; no display, network connection or TG5040 required.
set -eu
here=$(CDPATH= cd "$(dirname "$0")" && pwd)
root=$(mktemp -d)
trap 'rm -rf "$root"' EXIT
app=$root/apps/Zircon
main=$root/trimui/app/MainUI
mkdir -p "$root/bin" "$(dirname "$main")" "$app/GodotClient" "$app/Debug/ServerCore" \
    "$app/Debug/Client/Data" "$app/Debug/Client/Map" "$app/Debug/Client/Sound" \
    "$app/Debug/Client/LegacyEI/Data" "$app/ClientData"
cp "$here/launch.sh" "$app/launch.sh"
touch "$app/Debug/ServerCore/Server.ini" "$app/Debug/Client/Data/System.db" "$app/ClientData/frame-formulas.json"
export TRACE="$root/trace" PJOS_BASEOSCTL=/bin/true ZIRCON_DISPLAY_MODE=fbdev ZIRCON_LAUNCH_LOG="$root/log"
export PATH="$root/bin:$PATH"
cat > "$root/bin/pidof" <<'EOF'
#!/bin/sh
[ "$1" = pocket-linux-kms ] && [ "${FRONTEND_RUNNING:-0}" = 1 ] || exit 1
printf '123\n'
EOF
printf '#!/bin/sh\nexit 0\n' > "$root/bin/nc"
cat > "$app/Debug/ServerCore/ServerCore" <<'EOF'
#!/bin/sh
printf 'server\n' >> "$TRACE"
exec sleep 60
EOF
cat > "$app/GodotClient/Mir2eiClient" <<'EOF'
#!/bin/sh
printf 'client\n' >> "$TRACE"
if [ "${HOLD_CLIENT:-0}" = 1 ]; then exec sleep 60; fi
exit "${CLIENT_EXIT:-0}"
EOF
cat > "$main" <<'EOF'
#!/bin/sh
"$1" &
child=$!
if [ "${HOLD_CLIENT:-0}" = 1 ]; then
    while ! grep -qx client "$TRACE" 2>/dev/null; do
        kill -0 "$child" 2>/dev/null || exit 1
        sleep 0.05
    done
    kill -TERM "$child"
fi
status=0
wait "$child" || status=$?
printf 'frontend resumed\n' >> "$TRACE"
exit "$status"
EOF
chmod +x "$root/bin/"* "$app/Debug/ServerCore/ServerCore" "$app/GodotClient/Mir2eiClient" "$main"

if "$app/launch.sh" > "$root/direct.log" 2>&1 || [ -e "$TRACE" ]; then
    echo 'FAIL: a direct launch must refuse fbdev before starting a process' >&2; exit 1
fi
grep -q 'pocketjs-native-launch zircon' "$root/direct.log"
echo 'PASS: direct fbdev invocation is blocked before starting anything'

if FRONTEND_RUNNING=1 "$main" "$app/launch.sh" > "$root/occupied.log" 2>&1; then
    echo 'FAIL: launch with PocketShell still running succeeded' >&2; exit 1
fi
grep -q 'PocketShell is still running' "$root/occupied.log"
[ "$(wc -l < "$TRACE")" -eq 1 ] && grep -qx 'frontend resumed' "$TRACE"
echo 'PASS: MainUI cannot start the game while PocketShell still owns the display'

for code in 0 7; do
    : > "$TRACE"
    result=0
    CLIENT_EXIT=$code "$main" "$app/launch.sh" > "$root/supervised.log" 2>&1 || result=$?
    [ "$result" -eq "$code" ]
    grep -qx client "$TRACE"
    [ "$(tail -n 1 "$TRACE")" = 'frontend resumed' ]
    grep -q 'stopping ServerCore' "$root/supervised.log"
done
echo 'PASS: MainUI resumes after normal exit or client error'

: > "$TRACE"
result=0
HOLD_CLIENT=1 "$main" "$app/launch.sh" > "$root/signal.log" 2>&1 || result=$?
[ "$result" -eq 143 ]
[ "$(tail -n 1 "$TRACE")" = 'frontend resumed' ]
grep -q 'stopping Mir2eiClient' "$root/signal.log"
grep -q 'stopping ServerCore' "$root/signal.log"
echo 'PASS: TERM stops owned client and server before returning to MainUI'
