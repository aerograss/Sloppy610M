# Repository manifest

This folder is the upload-ready copy of the Sloppy610M project. Everything in
it is plain source, documentation or small text data; no build artifacts or
third-party binaries are included.

## Included

| Path | Source | Notes |
|---|---|---|
| `LICENSE`, `610M/LICENSE` | original `LICENSE` / `610M/LICENSE` | identical MIT text |
| `610M/Cargo.toml`, `Cargo.lock` | updated | Windows/macOS/Linux deps are target-gated; Linux adds `libc` plus eframe `x11`/`wayland` features |
| `610M/src/*.rs` | original + updated | GUI, device protocol, Windows/macOS/Linux/stub backends |
| `610M/examples/*.rs` | original + updated | macOS HID/backend diagnostics and Linux `linux_probe` |
| `610M/scripts/build-apple-silicon.sh` | added | arm64 release build helper |
| `610M/scripts/99-sloppy610m.rules` | added | udev rule giving users access to the mouse's hidraw node |
| `610M/README.md`, `610M/PORTING.md` | updated | build, platform support, porting guide |
| `610M/LINUX.md` | added | tested/theoretical Linux versions, dependencies, per-distro install instructions |
| `analysis/README.md` | updated | complete HID protocol reference; macOS status corrected |
| `analysis/*.py` | original | standalone `aw610m.py` CLI plus probe/test scripts |
| `analysis/metadata/*.json` | original | Snow/Tyrion/Gregor device metadata |
| `analysis/src/**/*.cs` | original | ILSpy-decompiled AWCC plugin sources (protocol reference) |
| `docs/awcc-backup/*.txt`, `MANIFEST.md` | original | inventory of the pre-uninstall AWCC backup |

## Deliberately excluded

These files remain in the original workspace (`~/Documents/OpenCode/alienware`)
but are not suitable for a public GitHub repository:

| Excluded | Reason | How to recover |
|---|---|---|
| `610M/target/` (11 GB) | Rust build artifacts, `.pdb` files, object files | `cargo build` regenerates them |
| `AWCC-backup/` (1.7 GB) | Mostly proprietary Dell/Alienware DLLs and MSI installers (some single files >100 MB, exceeding GitHub's file limit) | Original pre-uninstall copy is kept locally; `docs/awcc-backup/MANIFEST.md` lists original paths |
| `analysis/deps/*.dll` (2 MB) | Proprietary AWCC DLLs | Re-copy from an AWCC installation; the decompiled sources in `analysis/src/` are included |
| `analysis/ilspy/`, `ilspycmd*/`, `*.zip`, `*.nupkg` (~110 MB) | Third-party ILSpy tooling, not project source | Re-download ILSpy if you need to redo decompilation |
| `__pycache__/`, `.DS_Store` | Generated caches / macOS metadata | Regenerated automatically |
| `AWCC-backup/Registry/*.reg` | Machine-specific registry exports, not needed for the protocol work | Present in the local backup |

## Verification

- `610M`: `cargo check --all-targets` on macOS, Windows
  (`x86_64-pc-windows-gnu`) and x86_64 Linux all clean.
- Apple Silicon: `./610M/scripts/build-apple-silicon.sh` produced an arm64
  Mach-O release binary.
- Runtime: wired `0461:4E9D` mouse connected from the GUI on Intel macOS, and
  via `linux_probe` on x86_64 Linux; info, lighting and button reads returned
  valid data.
