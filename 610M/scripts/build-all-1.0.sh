#!/bin/sh
# Release build of Sloppy610M 1.0 for all four desktop targets.
# Produces console-free GUI binaries in dist/ with release names.
set -eu

cd "$(dirname "$0")/.."
ROOT="$PWD"
DIST="$ROOT/dist"
CROSS="$ROOT/scripts/cross"
# mingw-w64 build scripts look for these tools by name; Zig provides them.
export PATH="$CROSS:$PATH"
mkdir -p "$DIST"

echo "==> macOS Intel (x86_64)"
cargo build --release --target x86_64-apple-darwin
cp target/x86_64-apple-darwin/release/sloppy610m \
   "$DIST/Sloppy610M-macOS-x86_64-1.0"

echo "==> macOS Apple Silicon (arm64)"
rustup target add aarch64-apple-darwin
MACOSX_DEPLOYMENT_TARGET=11.0 cargo build --release --target aarch64-apple-darwin
cp target/aarch64-apple-darwin/release/sloppy610m \
   "$DIST/Sloppy610M-macOS-arm64-1.0"

echo "==> Windows x64 (GUI subsystem, no console)"
rustup target add x86_64-pc-windows-gnu
if [ -n "${MINGW_BIN:-}" ]; then
    # Real mingw-w64 is required to resolve every Windows import library.
    export PATH="$MINGW_BIN:$PATH"
    WIN_LINKER="$MINGW_BIN/x86_64-w64-mingw32-gcc"
else
    # Zig shims are a fallback (dlltool/ar); linking may still need mingw-w64.
    export PATH="$CROSS:$PATH"
    WIN_LINKER="$CROSS/zig-cc-windows"
fi
CARGO_TARGET_X86_64_PC_WINDOWS_GNU_LINKER="$WIN_LINKER" \
    cargo build --release --target x86_64-pc-windows-gnu
cp target/x86_64-pc-windows-gnu/release/sloppy610m.exe \
   "$DIST/Sloppy610M-Windows-x86_64-1.0.exe"

echo "==> Linux x64"
rustup target add x86_64-unknown-linux-gnu
CARGO_TARGET_X86_64_UNKNOWN_LINUX_GNU_LINKER="$ROOT/scripts/cross/zig-cc-linux" \
    cargo build --release --target x86_64-unknown-linux-gnu
cp target/x86_64-unknown-linux-gnu/release/sloppy610m \
   "$DIST/Sloppy610M-Linux-x86_64-1.0"

echo "==> Built binaries:"
ls -lh "$DIST"
