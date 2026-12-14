# AWCC backup (pre-uninstall)

Created 2026-12-13 before uninstalling Alienware Command Center. Everything here is a
verbatim copy from the live system; nothing has been modified. Original paths are listed
below so files can be restored or re-referenced.

## What was copied

| Folder in this backup | Original location | Contents |
|---|---|---|
| `ProgramFiles-Alienware/` | `C:\Program Files\Alienware` | Full tree: `AWCCPlugins` (all 60 FX plugin DLLs, XAML/XBF resources), `Alienware Command Center` (AWCC binaries, `Subsystems\FX`, subagents, locale resources), and `Downloaded Installations` (all MSI/exe installers, ~676 MB) |
| `ProgramFiles-Dell/` | `C:\Program Files\Dell` | `DTP`, `MyDell`, `Plugins`, `TechHub` (Dell framework DLLs referenced by AWCC) |
| `ProgramFiles-x86-Dell/` | `C:\Program Files (x86)\Dell` | `UpdateService` |
| `ProgramData-Alienware/` | `C:\ProgramData\Alienware` | `FXMetadata\AuthorizedDeviceInfo.json`, logs, onboarding config |
| `ProgramData-Dell/` | `C:\ProgramData\Dell` | `AWCC.SCSubAgent`, `orca`, `Plugins`, `CoreServices.Client`, etc. (all 16 files copied; a few empty protected directories could not be created — no data lost) |
| `ProgramData-Dell.UserMode/` | `C:\ProgramData\Dell.UserMode` | `AlienFXSubAgent SubAgent`, `AWCC.MainUI`, `AWCC.UCSubAgent` |
| `LocalAppData-Alienware/` | `C:\Users\Feliks\AppData\Local\Alienware` | `FX\FXRepository.db`, user/core settings, onboarding state |

## Registry / system metadata

* `Registry/*.reg` — exports of HKLM/HKCU `SOFTWARE\Alienware`, `SOFTWARE\Dell`, and all
  three Uninstall hives (so the exact uninstall entries are preserved).
  `HKLM\SOFTWARE\WOW6432Node\Dell` does not exist on this machine.
* `installed-programs.txt` — AWCC/Dell-related installed programs with versions,
  install locations and uninstall strings.
* `services.txt` — Alienware/Dell services.
* `scheduled-tasks.txt` — Alienware/Dell scheduled tasks.

## Already in the workspace (not duplicated here)

The reverse-engineering work already has its own copies:

* `analysis/deps/` — the 12 DLLs the decompilation was based on. Verified byte-identical
  (SHA-256) to the originals under `C:\Program Files\Alienware\AWCCPlugins` and
  `...\Subsystems\FX`.
* `analysis/src/` — decompiled C# from those DLLs (ILSpy).
* `analysis/metadata/` — device metadata JSON for Snow / Tyrion / Gregor variants.
* `analysis/ilspy*`, `ilspy*.zip`, `*.nupkg` — the ILSpy tooling used for decompilation.
* `analysis/README.md` — protocol notes and references.
* `610M/` — the standalone Rust GUI controller (does not depend on AWCC at runtime).

## Key files for future development

* `ProgramFiles-Alienware\AWCCPlugins\FXSubSystem\FXDevicePlugins\Dell.Gaming.Peripherals\` —
  `GregorDongle_VID_0461_PID_4EC0.dll` (610M dongle), `Snow_...4E9E.dll`, `Tyrion_...4E9F.dll`,
  `Alienware_Peripherals_Common.dll` (HID read/write), `Alienware_Peripherals_Metadata.dll`,
  `FX.Mouse.dll`, `FX.FEPlugin.Mouse.dll`, `PeripheralPluginFactory.dll`.
* `ProgramFiles-Alienware\Alienware Command Center\Subsystems\FX\` — `AWCC.FX.Core.dll`,
  `AWCC.Tools.dll` and the FX subagent binaries.
* `ProgramData-Alienware\Alienware Command Center\FXMetadata\AuthorizedDeviceInfo.json` —
  device/VXML metadata (54 KB).
* `LocalAppData-Alienware\Alienware Command Center\FX\FXRepository.db` — AWCC's FX database.

The MSI installers under `ProgramFiles-Alienware\Downloaded Installations\` can be used to
reinstall AWCC or extract further DLLs if needed.
