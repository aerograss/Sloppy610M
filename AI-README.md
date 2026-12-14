# Sloppy610M

Standalone controller for the Alienware 610M gaming mouse. It talks to the
mouse's vendor HID interface directly, without Alienware Command Center, and
can set lighting, DPI slots, button bindings, keystroke macros and media keys.
Settings are stored in the mouse itself.

## Repository layout

| Path | Contents |
|---|---|
| `610M/` | Rust GUI application (eframe/egui) and all platform backends |
| `610M/README.md` | Build/run instructions, platform table, macOS deployment target, Apple Silicon build |
| `610M/PORTING.md` | Backend architecture and step-by-step guide for adding platforms |
| `analysis/` | Reverse-engineering notes, Python ctypes CLI, probe/test scripts, decompiled C# sources and device metadata |
| `analysis/README.md` | Full HID protocol reference (packets, commands, persistence findings) |
| `docs/awcc-backup/` | Text inventory of the pre-uninstall AWCC backup (see `MANIFEST.md`) |
| `MANIFEST.md` | What is included here, what was deliberately excluded, and why |
| `CONTRIBUTING.md` | How to build, test and add a backend |
| `LICENSE` | MIT license |

## Quick start

```sh
cd 610M
cargo run --release
```

Requirements: stable Rust. On macOS install the Xcode Command Line Tools
(`xcode-select --install`); on Windows install the Visual Studio build tools.
No Homebrew, system `hidapi`, drivers or AWCC installation are needed.

Click **Connect** — the app auto-detects the wired mouse (`0461:4E9D`) and the
wireless dongle (`0461:4EC0`). Battery status is only available over the dongle;
over USB the GUI shows "asleep/plugged in", which is expected.

## Platform support

| Platform | Backend | Status |
|---|---|---|
| Windows | `windows` crate / Win32 HID | Fully functional (original target) |
| macOS (Intel) | `hidapi` / IOHIDManager | Built and tested with a USB-wired 610M |
| macOS (Apple Silicon) | same backend | Cross-compiles; runtime test needs Apple Silicon hardware |
| Linux (x86_64) | `backend_linux.rs` (direct `/dev/hidraw`) | Built and tested with a USB-wired 610M; needs hidraw permissions |
| Other | `backend_stub.rs` | Placeholder returning "not implemented" |

Theoretical minimum macOS versions: **10.12 Sierra** on Intel and **11.0 Big
Sur** on Apple Silicon (Rust toolchain floors; see `610M/README.md`). To build
an Apple Silicon binary:

```sh
./610M/scripts/build-apple-silicon.sh
```

## Contributing

See `CONTRIBUTING.md` and `610M/PORTING.md`. In particular, new platforms only
need a `MouseBackend` implementation — the GUI and protocol helpers are shared.

## License

MIT — see `LICENSE`. The decompiled C# in `analysis/src/` is derived from
Alienware/Dell binaries and is included for protocol documentation only; those
binaries are not redistributed here.
