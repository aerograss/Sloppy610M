# Porting Sloppy610M to other platforms

## Current state

The platform code paths are separated, so the UI and protocol logic are portable:

| Area | Status |
|---|---|
| `src/device.rs` | Platform-independent. HID packet building/parsing, colours, DPI, macros and the `MouseBackend` trait. Uses only `std`. |
| `src/main.rs` | Platform-independent eframe/egui UI. Platform-specific code is limited to backend imports and native title-bar theme sync (a Win32 helper on Windows, `SetTheme` viewport command elsewhere). |
| `src/backend_windows.rs` | Windows-only. All `windows`-crate calls and `unsafe` HID handle code live here. |
| `src/backend_macos.rs` | macOS-only. Implements `MouseBackend` with the `hidapi` crate (IOKit/IOHIDManager underneath). |
| `src/backend_stub.rs` | Compiled only on other non-Windows, non-macOS targets. Implements the whole `MouseBackend` trait but returns a friendly "not implemented" error. |
| `Cargo.toml` | The Windows and macOS dependencies are behind their own `[target.'cfg(...)'.dependencies]` sections, so other targets are unaffected. |
| Settings | eframe's storage handles the per-OS location; no hardcoded Windows path. |
| eframe features | `glow`, `default_fonts`, `system_fonts`, `persistence`, `clipboard`, `links` are all cross-platform. |

## macOS

- Added in `Cargo.toml` under `[target.'cfg(target_os = "macos")'.dependencies]`:
  `hidapi` with the `macos-shared-device` feature. The crate compiles its
  vendored C source with the Xcode Command Line Tools, so **no Homebrew or
  system libhidapi is required**. Shared access (`kIOHIDOptionsTypeNone` rather
  than `kIOHIDOptionsTypeSeizeDevice`) keeps the mouse usable as a mouse.
- `backend_macos.rs` enumerates HID devices, prefers the vendor interface
  (page `0xFF00`, usage `1`) for VID `0x0461`, PIDs `0x4E9D` (wired) / `0x4EC0`
  (dongle), probes each candidate with `C0 00`, and then uses the same 65-byte
  report command/response logic as the Windows backend. `hidapi` takes the
  report ID as byte 0 of `write()`, matching the Windows packet layout, but
  IOKit strips it on input: replies arrive as 64 bytes with the command at
  index 0, so reads go into `buf[1..]` to restore the expected layout.
- Build/verify with `cargo check` and `cargo run`. Two diagnostics are kept:
  `examples/hid_probe.rs` lists HID interfaces and probes the vendor report;
  `examples/backend_probe.rs` exercises `MacMouse::connect/info/lighting/buttons`.
- Verified on this Intel Mac (USB wired mouse, `0461:4E9D`): `cargo check` clean,
  the vendor interface opens, and `info`, `lighting` and `buttons` return valid
  data. In the running GUI, clicking **Connect** shows "Connected" and reads
  live lighting/colours and device info from the mouse.
- Windows compatibility was re-checked with
  `cargo check --target x86_64-pc-windows-gnu --all-targets` (clean).

### Minimum macOS version

The floor comes from the toolchain/windowing stack, not the HID protocol:

- **Intel: macOS 10.12 Sierra.** Rust's `x86_64-apple-darwin` target requires
  10.12; `winit` requires 10.11, so Rust is the binding constraint.
- **Apple Silicon: macOS 11.0 Big Sur** (the hardware and Rust target floor).

`IOHIDManager` and the OpenGL context used by the `glow` backend are available
on older versions, so they do not raise this floor.

`hidapi` is C code built by `cc-rs`, which otherwise uses the SDK's default
deployment target (the build host's OS version). To produce a binary that
actually loads on the oldest supported OS, set it explicitly at build time:

```sh
MACOSX_DEPLOYMENT_TARGET=10.12 cargo build --release
```

### Apple Silicon builds

The `hidapi` dependency is gated on `target_os = "macos"`, not on CPU, so the
same backend builds for ARM with no Cargo changes:

```sh
./scripts/build-apple-silicon.sh
# equivalent to:
# rustup target add aarch64-apple-darwin
# MACOSX_DEPLOYMENT_TARGET=11.0 cargo build --release --target aarch64-apple-darwin
```

Output: `target/aarch64-apple-darwin/release/sloppy610m`. Cross-compilation from
Intel has been verified; running it requires Apple Silicon hardware, which was
not available here.

## What a port to another OS needs

1. Add a backend module implementing `MouseBackend` from `src/device.rs` (the
   only trait the GUI talks to). Linux can use the same `hidapi` crate with its
   default `linux-static-hidraw` backend; open the same VID/PID vendor
   interface and exchange 65-byte reports. Any HID API that can open a
   vendor-defined interface by VID/PID works — the protocol is not OS-specific.
2. In `src/main.rs`, extend the `cfg` blocks so the module is compiled and
   aliased as `Mouse`. Keep the fallback to `backend_stub`.
3. Add the dependency under its own `[target.'cfg(...)'.dependencies]` section.
4. Implement every `MouseBackend` method; `backend_stub.rs` is a compilable
   template. The save command (`40 60`) must use the PID of the interface
   actually in use (wired vs dongle), as `WindowsMouse::save` does.

No changes to `device.rs` or the UI are expected for a new backend.
