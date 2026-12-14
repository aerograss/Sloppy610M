# Linux support: versions, dependencies and installation

This file describes what is **tested**, what is **theoretically supported**, and
what you need to install on common distributions. The Linux backend lives in
`src/backend_linux.rs` and talks to the mouse through the kernel hidraw
interface; the GUI uses eframe/egui with both X11 and Wayland enabled.

## Tested configuration

| Item | Tested here |
|---|---|
| Distribution | Ubuntu 26.10 (x86_64) |
| Kernel | Linux 7.3.0-generic (`CONFIG_HIDRAW`, `hid-generic`) |
| libc | glibc 2.44 |
| Rust | stable 1.97.1 |
| Mouse | Wired Alienware 610M, USB `0461:4E9D`, vendor interface `/dev/hidrawN` |
| Windowing | X11 available; both X11 and Wayland features compiled in |

Verified on that machine: `cargo check --all-targets`, `cargo build --release`,
`cargo run --example linux_probe` (real info/lighting/button reads and a
write command), and launching the GUI binary.

## Theoretical support (not all combinations tested)

| Area | Supported / minimum | Notes |
|---|---|---|
| Kernel | Any modern Linux kernel with `CONFIG_HIDRAW` and `hid-generic` (hidraw exists since 2.6.18; in practice 4.x+) | The backend only needs `/dev/hidrawN` and sysfs; no custom driver or kernel module. |
| libc | glibc ≥ 2.17 for Rust's GNU targets | This is Rust's own floor for `x86_64-unknown-linux-gnu` / `aarch64-unknown-linux-gnu`. |
| Distributions | Ubuntu 18.04+, Debian 9+, Linux Mint, Pop!_OS, Arch/Manjaro (rolling), Fedora 30+, openSUSE Leap/Tumbleweed, Void, Gentoo | Any distro that can install a current stable Rust and has X11 or Wayland client libraries. Older distros may need Rust via `rustup`. |
| Architectures | x86_64 (tested); aarch64/arm64, armv7, riscv64, ppc64le theoretically | The hidraw/sysfs code is architecture-neutral; it depends on Rust std and the GUI stack being available for the target. |
| musl / static | Theoretical, untested | `x86_64-unknown-linux-musl` would require a matching GUI/windowing stack; the official instructions use the GNU target. |
| Windowing | X11 and Wayland | `eframe`'s `x11`/`wayland` features are enabled on Linux only. A graphical session is required for the GUI. |
| Headless | Backend only | Without a display the GUI cannot start, but `linux_probe` still exercises the mouse. |
| Mouse variants | Wired `4E9D` tested; dongle `4EC0` implemented | The same protocol and PID-based save logic are used; dongle battery reporting is expected to work but was not tested on Linux. |
| Privileges | No sudo at runtime | A one-time udev rule (or `chmod`) gives the user access to `/dev/hidrawN`. |

## Required dependencies

### Build-time

- **Rust stable + Cargo** (tested 1.97.1; use a current stable release).
- **No system `hidapi`, `libudev`, `pkg-config`, X11/Wayland development headers
  or kernel headers are needed.** The tested build worked without any of them.
  A C compiler (`gcc`/`clang`) is harmless and may be requested by a graphics
  crate's build script on some systems, so the distro commands below include
  `build-essential` / `base-devel`.
- Crate dependencies are resolved by Cargo: `libc` is used only for `poll(2)`
  and `O_NONBLOCK`/`O_CLOEXEC`.

### Run-time

`ldd` on the built binary shows only libc, libm and libgcc_s because the window
system libraries are loaded on demand (`dlopen`). A normal desktop install
already has them; on a minimal/server install add:

- X11 clients: `libX11.so.6`, `libXcursor.so.1`, `libXrandr.so.2`, `libXi.so.6`
- Wayland clients: `libwayland-client.so.0`, `libwayland-cursor.so.0`,
  `libxkbcommon.so.0`
- OpenGL/EGL driver (Mesa or proprietary): `libGL.so.1`, `libEGL.so.1`
- Device access: universal udev rule for `0461:4E9D` / `0461:4EC0` (see below).
  A one-off `chmod` is only valid until the device is replugged.

## Install instructions by distribution

Install the universal rule after any distro commands. It matches both the
wired mouse and the dongle by the HID parent's `id/vendor`/`id/product`, so the
`hidrawN` number does not matter:

```sh
sudo cp scripts/99-sloppy610m.rules /etc/udev/rules.d/
sudo udevadm control --reload-rules
sudo udevadm trigger --subsystem-match=hidraw   # or just replug the mouse
# verify: stat -c '%a %U:%G %n' /dev/hidraw*   -> 0666
```

Do **not** rely on `sudo chmod a+rw /dev/hidraw*` as a permanent fix: it only
changes the nodes that exist at that moment. Switching between the USB cable
and the dongle (or any replug) creates fresh `0600` nodes and access is lost —
this is the most common reason the dongle appears to "not work" after the wired
mouse worked.

### Ubuntu / Debian / Linux Mint / Pop!_OS

```sh
sudo apt update
sudo apt install rustc cargo build-essential
# runtime libraries (usually already installed on desktop systems):
sudo apt install libx11-6 libxcursor1 libxrandr2 libxi6 \
                 libwayland-client0 libwayland-cursor0 libxkbcommon0 \
                 libgl1 libegl1
cd 610M && cargo run --release
```

If `apt` provides an older Rust than the dependencies require, install current
stable with `rustup`: `curl --proto '=https' --tlsv1.2 -sSf https://sh.rustup.rs | sh`.

### Arch Linux / Manjaro / EndeavourOS

```sh
sudo pacman -S rust base-devel libx11 libxcursor libxrandr libxi \
               wayland libxkbcommon mesa
cd 610M && cargo run --release
```

Arch is rolling release, so its Rust is normally new enough. For the hidraw
rule, Arch uses systemd/udev exactly as above.

### Fedora

```sh
sudo dnf install rust cargo gcc libX11 libXcursor libXrandr libXi \
                 wayland libxkbcommon mesa-libGL mesa-libEGL
cd 610M && cargo run --release
```

### openSUSE (Leap / Tumbleweed)

```sh
sudo zypper install rust cargo gcc libX11-6 libXcursor1 libXrandr2 libXi6 \
                      libwayland-client0 libxkbcommon0 Mesa-libGL1
cd 610M && cargo run --release
```

Leap may ship an older Rust; use `rustup` there if needed.

### Void / Gentoo

Install a current `rust`/`cargo`, X11 or Wayland client libraries, `mesa`, and
enable udev. Gentoo: `emerge dev-lang/rust media-libs/mesa x11-libs/libX11`
(or Wayland equivalents). The udev rule path above is the standard one.

### Alpine / musl (experimental)

```sh
sudo apk add rust cargo build-base mesa-dri-gallium
# no systemd: add the udev rule manually via eudev, or use chmod
```

This is not tested; a musl target may need extra tuning for the GUI stack.

### NixOS

Add the rule via `services.udev.extraRules` and install `rustc`/`cargo` plus
X11/Wayland/Mesa in your environment (e.g. through `nix-shell -p rustc cargo
xorg.libX11 wayland mesa`). Not tested.

## Verify the installation

```sh
cd 610M
cargo check --all-targets
cargo run --example linux_probe    # reads real device data
cargo run --release                # launches the GUI
```

If `linux_probe` reports a permission error on `/dev/hidrawN`, the udev rule
has not been applied yet — replug the mouse or run the one-off `chmod` above.
