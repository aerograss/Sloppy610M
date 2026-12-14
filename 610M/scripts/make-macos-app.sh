#!/bin/sh
# Wrap the two macOS release binaries into double-clickable .app bundles.
# Also clears quarantine and applies an ad-hoc signature so Finder opens them.
set -eu

cd "$(dirname "$0")/.."
DIST="$PWD/dist"
TMP="${TMPDIR:-/tmp}"

for arch in x86_64 arm64; do
    bin="$DIST/Sloppy610M-macOS-$arch-1.0"
    app="$DIST/Sloppy610M-macOS-$arch-1.0.app"
    if [ ! -f "$bin" ]; then
        echo "missing binary: $bin" >&2
        exit 1
    fi
    if [ "$arch" = arm64 ]; then min_os=11.0; else min_os=10.12; fi

    mkdir -p "$app/Contents/MacOS"
    cp "$bin" "$app/Contents/MacOS/Sloppy610M"
    chmod +x "$app/Contents/MacOS/Sloppy610M"

    cat > "$app/Contents/Info.plist" <<EOF
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
    <key>CFBundleDisplayName</key><string>Sloppy610M 1.0</string>
    <key>CFBundleExecutable</key><string>Sloppy610M</string>
    <key>CFBundleIdentifier</key><string>com.aerograss.sloppy610m</string>
    <key>CFBundleName</key><string>Sloppy610M</string>
    <key>CFBundlePackageType</key><string>APPL</string>
    <key>CFBundleShortVersionString</key><string>1.0</string>
    <key>CFBundleVersion</key><string>1.0.0</string>
    <key>LSMinimumSystemVersion</key><string>$min_os</string>
    <key>NSHighResolutionCapable</key><true/>
</dict>
</plist>
EOF

    codesign --force --sign - "$app"
    xattr -dr com.apple.quarantine "$app" "$bin" 2>/dev/null || true
    echo "built $app"
done
