# Contributing

## Build and test

Full user-facing build instructions are in [`BUILDING.md`](BUILDING.md). The
short version for contributors, per platform:

### Windows

Requirements: Windows 10+, stable Rust, and the Visual Studio Build Tools with
the *Desktop development with C++* workload (MSVC linker).

```powershell
cd 610M
cargo check --all-targets
cargo run --release
```

The executable is `610M\target\release\sloppy610m.exe` (GUI subsystem, no
console window).

### macOS

Requirements: stable Rust and the Xcode Command Line Tools
(`xcode-select --install`). No Homebrew or system `hidapi` is needed.

```sh
cd 610M
cargo check --all-targets
cargo run --release
```

To make the binary load on the oldest supported Intel macOS version, set the
deployment target before building:

```sh
MACOSX_DEPLOYMENT_TARGET=10.12 cargo build --release
```

An Apple Silicon binary can be built from either architecture:

```sh
./scripts/build-apple-silicon.sh
```

### Linux

Requirements: stable Rust, a kernel with `CONFIG_HIDRAW` and `hid-generic`, and
an X11 or Wayland session. No system `hidapi`, `libudev`, `pkg-config` or
X11/Wayland development headers are needed to build. Your user must be allowed
to open the mouse's hidraw node — install the universal udev rule once (run
from the `610M` directory):

```sh
sudo cp scripts/99-sloppy610m.rules /etc/udev/rules.d/
sudo udevadm control --reload-rules
sudo udevadm trigger --subsystem-match=hidraw   # or just replug the mouse
```

Then:

```sh
cd 610M
cargo check --all-targets
cargo run --release
```

A one-off `chmod` on `/dev/hidraw*` is only valid until the device is replugged;
see `610M/README.md#linux-device-access` and `610M/LINUX.md` for details and
distribution-specific packages.

### Cross-platform checks

Before sending changes, also check the platform you did not build on:

```sh
cargo check --target x86_64-pc-windows-gnu --all-targets
MACOSX_DEPLOYMENT_TARGET=11.0 cargo build --target aarch64-apple-darwin --all-targets
```

### Diagnostics

The HID diagnostics are useful when touching a backend:

```sh
cargo run --example hid_probe      # macOS
cargo run --example backend_probe  # macOS
cargo run --example linux_probe    # Linux
```

## Adding a platform backend

1. Create `610M/src/backend_<os>.rs` implementing the `MouseBackend` trait from
   `610M/src/device.rs`. `backend_stub.rs` is a compilable template.
2. Add the module and `use … as Mouse` under the right `#[cfg]` blocks in
   `610M/src/main.rs`; keep the stub as fallback.
3. Put the dependency in its own `[target.'cfg(...)'.dependencies]` section of
   `610M/Cargo.toml` so other platforms are unaffected.
4. Use the PID of the interface actually opened in the `40 60` save command
   (wired `4E9D` vs dongle `4EC0`).
5. Update `610M/PORTING.md` and the platform table in the root `README.md`.

The GUI and `device.rs` need no changes for a new backend.

## Protocol work

`analysis/README.md` is the authoritative protocol reference. The Python tool
`analysis/aw610m.py` is handy for testing raw commands; close the Rust GUI
first, because two readers on the same HID interface steal each other's replies.

When changing protocol code, keep it consistent across
`src/backend_windows.rs`, `src/backend_macos.rs` and the Python scripts.
