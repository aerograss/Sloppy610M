# Sloppy610M

Standalone controller for the Alienware 610M mouse — direct vendor HID control
without Alienware Command Center. Lighting, DPI, button bindings and keystroke
macros are stored in the mouse itself.

## Build and run

Requirements:

- Rust (stable toolchain)
- macOS: Xcode Command Line Tools (`xcode-select --install`). No Homebrew or
  system `hidapi` is needed.
- Windows: Visual Studio build tools (MSVC).

```sh
cd 610M
cargo run --release
```

Click **Connect**; the app auto-detects the wired mouse (`0461:4E9D`) and the
wireless dongle (`0461:4EC0`).

## Platform support

| Platform | Backend | Status |
|---|---|---|
| Windows | `backend_windows.rs` (`windows` crate, raw Win32 HID) | Fully functional (original target) |
| macOS (Intel) | `backend_macos.rs` (`hidapi` / IOHIDManager) | Built and tested with a USB-wired 610M |
| macOS (Apple Silicon) | same backend | Cross-compiles; needs Apple Silicon hardware for runtime testing |
| Other | `backend_stub.rs` | Placeholder returning "not implemented" |

Battery status is only reported through the dongle. Over USB the GUI shows
"Battery asleep/plugged in"; this is expected, not an error.

## Minimum macOS version

The theoretical floor is set by the toolchain and windowing stack, not by the
mouse protocol:

- **Intel (x86_64): macOS 10.12 Sierra.** Rust's `x86_64-apple-darwin` target
  requires 10.12; `winit` requires 10.11, so Rust is the binding constraint.
- **Apple Silicon (aarch64): macOS 11.0 Big Sur** — the hardware/Rust floor.

IOKit's `IOHIDManager` (used by `hidapi`) is available well before these
versions, and the OpenGL context used by `eframe`'s `glow` backend is not a
higher constraint.

Because `hidapi` is C code compiled by `cc-rs`, which otherwise defaults to
the build host's SDK deployment target, set `MACOSX_DEPLOYMENT_TARGET` when you
want the binary to actually load on the oldest supported OS:

```sh
MACOSX_DEPLOYMENT_TARGET=10.12 cargo build --release   # Intel
```

## Building for Apple Silicon

The `hidapi` dependency is selected by `target_os = "macos"`, so it works for
both macOS architectures without Cargo changes. From either an Intel or an
Apple Silicon Mac:

```sh
./scripts/build-apple-silicon.sh
```

The script runs `rustup target add aarch64-apple-darwin` and then
`MACOSX_DEPLOYMENT_TARGET=11.0 cargo build --release --target aarch64-apple-darwin`.
The binary will be at `target/aarch64-apple-darwin/release/sloppy610m`.
Cross-compilation from this Intel Mac has been verified; running it requires
Apple Silicon hardware, which was not available for testing here.

## Diagnostics

Two macOS-only examples are included:

```sh
cargo run --example hid_probe      # list HID interfaces, probe C0 00
cargo run --example backend_probe  # connect + read info/lighting/buttons
```

The Windows code path is unaffected; verify it with:

```sh
rustup target add x86_64-pc-windows-gnu
cargo check --target x86_64-pc-windows-gnu --all-targets
```

See `PORTING.md` for the backend architecture and notes on adding other
platforms.
