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
- Linux: no extra system libraries are needed — the backend uses `/dev/hidraw`
  directly. Your user must be allowed to open the mouse's hidraw node (see
  [Linux device access](#linux-device-access) below).

```sh
cd 610M
cargo run --release
```

Click **Connect**; the app auto-detects the wired mouse (`0461:4E9D`) and the
wireless dongle (`0461:4EC0`).

## Release 1.0 binaries

`./scripts/build-all-1.0.sh` builds every release target and writes the renamed,
console-free GUI binaries to `dist/`:

| File | Target |
|---|---|
| `Sloppy610M-Windows-x86_64-1.0.exe` | x86_64-pc-windows-gnu (GUI subsystem, no terminal) |
| `Sloppy610M-macOS-x86_64-1.0` | x86_64-apple-darwin (Intel) |
| `Sloppy610M-macOS-arm64-1.0` | aarch64-apple-darwin (Apple Silicon) |
| `Sloppy610M-Linux-x86_64-1.0` | x86_64-unknown-linux-gnu |

Linux cross-compilation uses the Zig linker wrapper in `scripts/cross/`
(`ziglang` 0.14.1, installed with `pip install --user ziglang==0.14.1`). The
Windows build needs a real mingw-w64 toolchain (macOS-hosted xPack build), set
via `MINGW_BIN=/path/to/mingw/bin ./scripts/build-all-1.0.sh`; Zig provides
`dlltool`/`ar` shims as a fallback but cannot resolve all mingw import
libraries. The macOS binaries need no extra tooling beyond the Xcode Command
Line Tools.

For double-click launching from Finder, run `./scripts/make-macos-app.sh` after
building; it wraps the bare executables into ad-hoc signed, quarantine-cleared
`.app` bundles. The executables themselves have no extension by design — they
can always be run from a terminal with `./Sloppy610M-macOS-x86_64-1.0`.

## Platform support

| Platform | Backend | Status |
|---|---|---|
| Windows | `backend_windows.rs` (`windows` crate, raw Win32 HID) | Fully functional (original target) |
| macOS (Intel) | `backend_macos.rs` (`hidapi` / IOHIDManager) | Built and tested with a USB-wired 610M |
| macOS (Apple Silicon) | same backend | Cross-compiles; needs Apple Silicon hardware for runtime testing |
| Linux | `backend_linux.rs` (kernel hidraw via `/dev/hidraw`, sysfs discovery) | Built and tested with a USB-wired 610M; requires hidraw permissions |
| Other | `backend_stub.rs` | Placeholder returning "not implemented" |

Battery status is only reported through the dongle. Over USB the GUI shows
"Battery asleep/plugged in"; this is expected, not an error.

## Linux device access

By default `/dev/hidrawN` is owned by `root:root` with mode `0600`, so a normal
user cannot send vendor reports. Install the included **universal** udev rule
once — it covers both the wired mouse (`0461:4E9D`) and the USB dongle
(`0461:4EC0`), and works no matter which `hidrawN` number the kernel assigns:

```sh
sudo cp scripts/99-sloppy610m.rules /etc/udev/rules.d/
sudo udevadm control --reload-rules
sudo udevadm trigger --subsystem-match=hidraw   # or just replug the mouse
```

Verify it applied with `stat -c '%a %U:%G %n' /dev/hidraw*` (expect `0666`).
The rule matches the HID parent's `id/vendor`/`id/product`, so it applies to
all interfaces of either device, and adds `uaccess` for logind-based systems.

**Important:** a one-off `sudo chmod a+rw /dev/hidraw*` only affects the nodes
that exist at that moment. Unplugging or switching between the cable and the
dongle creates new nodes with the default `0600` mode, so access is lost again.
That is why the dongle can fail even after the wired mouse worked. Install the
udev rule for a permanent fix; use `chmod` only for a quick test.

No `libudev`, `pkg-config`, `hidapi` or kernel headers are required to build.
`eframe`'s `x11`/`wayland` features are enabled only on Linux, since the
project turns off eframe's default features to keep other platforms lean.
See [LINUX.md](LINUX.md) for tested vs. theoretical Linux versions and
dependency installation on Ubuntu, Arch, Fedora and other distributions.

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

Platform-specific examples are included (they compile on every target and
print a short notice when run on the wrong OS):

```sh
cargo run --example hid_probe      # macOS: list HID interfaces, probe C0 00
cargo run --example backend_probe  # macOS: connect + read info/lighting/buttons
cargo run --example linux_probe    # Linux: enumerate hidraw + connect/read
```

The Windows code path is unaffected; verify it with:

```sh
rustup target add x86_64-pc-windows-gnu
cargo check --target x86_64-pc-windows-gnu --all-targets
```

See `PORTING.md` for the backend architecture and notes on adding other
platforms.
