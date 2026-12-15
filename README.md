# Sloppy610M - Alienware 610M Mouse
> [!WARNING]
 This repo is 100% AI Slop. There are no guarantees.

This project was made to avoid installing AWCC which steals over a gigabyte of your storage space just to configure one mouse. This weights just over 20 MB and never runs in the background.

It also adds support for media control for buttons (it is missing in AWCC).

## Supported platforms
| Platform | Minimum / supported versions | Architecture | HID backend | Support status |
|---|---|---|---|---|
| Windows | Windows 10 or newer | x86_64 | `backend_windows.rs` - raw Win32 HID (`windows` crate) | Fully functional |
| macOS (Intel) | macOS 10.12 Sierra or newer | x86_64 | `backend_macos.rs` - `hidapi` / IOHIDManager | Fully functional |
| macOS (Apple Silicon) | macOS 11.0 Big Sur or newer | arm64 (aarch64) | `backend_macos.rs` | Cross-compiles; <strong>NOT TESTED</strong> |
| Linux | Any modern kernel with `CONFIG_HIDRAW` + `hid-generic` (2.6.18+, practically 4.x+); glibc ≥ 2.17; X11 or Wayland | x86_64 | `backend_linux.rs` — kernel hidraw (`/dev/hidraw`) with sysfs discovery | Built and tested on Ubuntu 26.10; Fully functional; <strong>requires a one-time udev rule for hidraw access</strong> |

## Download
See the [releases](https://github.com/aerograss/Sloppy610M/releases) tab.

Additionally, <strong>Linux users need to execute these commands</strong> for the connection to work:
```
wget 'https://github.com/aerograss/Sloppy610M/blob/main/610M/scripts/99-sloppy610m.rules'
sudo cp 99-sloppy610m.rules /etc/udev/rules.d/
sudo udevadm control --reload-rules
sudo udevadm trigger --subsystem-match=hidraw   # or just replug the mouse
```

## Preview
Battery status only works over the wireless dongle (mouse limitation).
<img width="100%" alt="Lighting" title="Lighting" src="https://github.com/user-attachments/assets/5555cf9f-0442-4767-bde5-7a75b705256b" />
<img width="49%" alt="DPI" title="DPI" src="https://github.com/user-attachments/assets/0355729a-ff52-4fad-a9d3-5481dd11a6a8" />
<img width="49%" alt="Buttons" title="Buttons" src="https://github.com/user-attachments/assets/eea8d0b4-8833-465c-92c1-a31958b1858b" />
<img width="49%" alt="Persistence" title="Persistence" src="https://github.com/user-attachments/assets/33f1f0f4-d208-4744-b88d-39f32e7b5ac9" />
<img width="49%" alt="Device info" title="Device info" src="https://github.com/user-attachments/assets/aaa60778-5162-4eaf-8e0b-ded34481ffb4" />

# Build

Sloppy610M is a Rust application (eframe/egui). All platforms build from the same
source; only the HID backend changes. You do **not** need Alienware Command Center,
a vendor driver, `hidapi`, `libudev`, `pkg-config` or a C toolchain (except Xcode
Command Line Tools on macOS, and the Visual Studio build tools on Windows).

## Windows

**Supported:** Windows 10 or newer, x86_64.

### Prerequisites

1. [Install Rust](https://rustup.rs/) (stable toolchain).
2. Install the **Visual Studio Build Tools** with the *Desktop development with
   C++* workload (the MSVC linker is required by Rust on Windows).

### Build from source

```powershell
cd 610M
cargo build --release
```

The executable is `610M\target\release\sloppy610m.exe`. It is built with the GUI
subsystem, so it can be double-clicked without opening a terminal. To build and
run in one step:

```powershell
cd 610M
cargo run --release
```

### Notes

- The provided release binary (`Sloppy610M-Windows-x86_64-1.0.exe`) is built for
  `x86_64-pc-windows-gnu` with a real mingw-w64 toolchain; it has no console
  window. Building locally with the default MSVC target also has no console.
- If a connection fails, click **Details** in the header for the full HID
  diagnostics. No AWCC components need to be installed or running.

---

## macOS

**Supported:** macOS 10.12 Sierra or newer on Intel (x86_64); macOS 11.0 Big Sur
or newer on Apple Silicon (arm64). The minimums come from the Rust/windowing
toolchain, not from the mouse protocol.

### Prerequisites

1. [Install Rust](https://rustup.rs/) (stable toolchain).
2. Install the Xcode Command Line Tools:

   ```sh
   xcode-select --install
   ```

No Homebrew, system `hidapi` or extra drivers are needed — `hidapi` is compiled
from source by Cargo.

### Build from source (native architecture)

```sh
cd 610M
cargo build --release
```

The executable is `610M/target/release/sloppy610m`. Run it with `./target/release/sloppy610m`
or simply `cargo run --release`.

To make the binary load on the oldest supported Intel macOS version, set the
deployment target **before** building (otherwise `cc-rs` uses the build host's
SDK deployment target):

```sh
cd 610M
MACOSX_DEPLOYMENT_TARGET=10.12 cargo build --release   # Intel
```

### Apple Silicon build (from an Intel or Apple Silicon Mac)

```sh
cd 610M
./scripts/build-apple-silicon.sh
```

This adds the `aarch64-apple-darwin` target and builds with
`MACOSX_DEPLOYMENT_TARGET=11.0`. The result is
`610M/target/aarch64-apple-darwin/release/sloppy610m`. Cross-compilation works
from an Intel Mac, but running it requires Apple Silicon hardware.

### Double-clickable app bundle (optional)

The release macOS binaries have no filename extension by design and can be run
from a terminal. To wrap the binaries in `dist/` into `.app` bundles that open
from Finder (ad-hoc signed, with quarantine cleared):

```sh
cd 610M
./scripts/make-macos-app.sh
```

This produces `dist/Sloppy610M-macOS-x86_64-1.0.app` and
`dist/Sloppy610M-macOS-arm64-1.0.app`, with the correct `LSMinimumSystemVersion`
(10.12 / 11.0).

---

## Linux

**Supported:** any modern kernel with `CONFIG_HIDRAW` and `hid-generic` (hidraw
has existed since 2.6.18; in practice 4.x+), glibc 2.17 or newer, and an X11 or
Wayland graphical session. Tested on Ubuntu 26.10 (x86_64, kernel 7.3.0, glibc
2.44). Architectures other than x86_64 (aarch64, armv7, riscv64, ppc64le) should
work but are not tested.

### Prerequisites

A current stable Rust toolchain via [rustup](https://rustup.rs/) is enough to
**build**: no `hidapi`, `libudev`, `pkg-config`, X11/Wayland development headers
or kernel headers are required. A C compiler may be requested by a graphics
crate's build script on some systems, so the distro commands below include it.

Install Rust and a compiler (examples):

```sh
# Ubuntu / Debian / Linux Mint / Pop!_OS
sudo apt update
sudo apt install rustc cargo build-essential

# Arch Linux / Manjaro / EndeavourOS
sudo pacman -S rust base-devel

# Fedora
sudo dnf install rust cargo gcc
```

If your distro's Rust is too old for the dependencies, install current stable
with rustup: `curl --proto '=https' --tlsv1.2 -sSf https://sh.rustup.rs | sh`.

### Grant device access (one time)

By default `/dev/hidrawN` is owned by `root:root` with mode `0600`. Install the
included universal udev rule — it matches both the wired mouse and the dongle by
HID parent VID/PID, so it works regardless of which `hidrawN` number the kernel
assigns. Run these commands from the `610M` directory (the rule is at
`610M/scripts/99-sloppy610m.rules`):

```sh
sudo cp scripts/99-sloppy610m.rules /etc/udev/rules.d/
sudo udevadm control --reload-rules
sudo udevadm trigger --subsystem-match=hidraw   # or just replug the mouse
```

Verify: `stat -c '%a %U:%G %n' /dev/hidraw*` should show `0666`. A one-off
`sudo chmod a+rw /dev/hidraw*` works only for a quick test — replugging or
switching between the cable and the dongle creates new `0600` nodes and access
is lost again.

At runtime a normal desktop install already has the needed window-system
libraries. On a minimal/server install add X11 clients (`libX11.so.6`,
`libXcursor.so.1`, `libXrandr.so.2`, `libXi.so.6`) or Wayland clients
(`libwayland-client.so.0`, `libwayland-cursor.so.0`, `libxkbcommon.so.0`), plus
an OpenGL/EGL driver (`libGL.so.1`, `libEGL.so.1`).

### Build from source

```sh
cd 610M
cargo build --release
```

The executable is `610M/target/release/sloppy610m`. Run it with
`./target/release/sloppy610m` or `cargo run --release`. A graphical session is
required for the GUI.

### Verify

```sh
cd 610M
cargo check --all-targets
cargo run --example linux_probe    # reads real device data from the mouse
cargo run --release                # launches the GUI
```

Full distribution-specific notes (Ubuntu, Debian, Arch, Fedora, openSUSE, Void,
Gentoo, Alpine/musl, NixOS) are in [`610M/LINUX.md`](610M/LINUX.md).
