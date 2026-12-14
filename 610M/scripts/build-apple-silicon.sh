#!/bin/sh
# Build a universal-independent Apple Silicon (arm64) macOS binary.
# Works on both Intel and Apple Silicon Macs with the Xcode Command Line Tools.
set -eu

cd "$(dirname "$0")/.."

rustup target add aarch64-apple-darwin
MACOSX_DEPLOYMENT_TARGET=11.0 cargo build --release --target aarch64-apple-darwin

printf '\nBuilt: %s\n' "$PWD/target/aarch64-apple-darwin/release/sloppy610m"
