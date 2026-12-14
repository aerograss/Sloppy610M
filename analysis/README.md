# Alienware 610M — AWCC HID protocol (reverse engineered)

## License

Sloppy610M and the contents of this repository are free software licensed under
the [MIT License](../LICENSE).

## Device

| Item | Value |
|---|---|
| Mouse | Alienware 610M Wired/Wireless Gaming Mouse |
| USB ID | `VID_0461 / PID_4E9D` (wired mode) |
| AWCC interface | `\\?\hid#vid_0461&pid_4e9d&mi_02#...#{4d1e55b2-f16f-11cf-88cb-001111000030}` |
| HID usage | Page `0xFF00`, Usage `0x01` (vendor-defined) |
| Reports | 65-byte Input and Output reports, Report ID `0` |
| Firmware found | `1.3.9.57` |

AWCC finds this interface with `FindHidDeviceHandle(vid, pid, 65, 65, 1, 0xFF00)` and writes
an **Output report** with `WriteFile()`. It then reads 65-byte Input reports until one
matches the command/subcommand that was sent. The mouse is not controlled through Windows
mouse settings for these properties — it is direct HID.

### Wireless dongle

The same protocol runs over the wireless dongle, which enumerates as `VID_0461 /
PID_4EC0` (firmware `1.3.3.35`) instead of `PID_4E9D`. Its vendor HID interface
is `...&mi_02` with the same caps (`0xFF00/0x01`, 65-byte in/out), so only the
PID changes. Settings saved on the mouse are shared between wired and dongle
modes — a replug onto the dongle read back the same lighting, DPI, bindings and
macros. The Python tool selects it with `--pid 4ec0`; `test_no_awcc.py` and the
Rust GUI try both PIDs automatically. The `40 60` save command must carry the
PID of the interface actually in use (`C0 4E` for the dongle), not a fixed one.

## Where the logic lives

AWCC plugins (copied to `deps/`, decompiled to `src/`):

* `GregorDongle_VID_0461_PID_4EC0.dll` (also `Snow_VID_0461_PID_4E9E.dll`,
  `Tyrion_VID_0461_PID_4E9F.dll`) — all 610M variants share this code.
* `Alienware_Peripherals_Common.dll` — `HidHelper.WriteData()` / `ReadDataOverLapped()`.
* Source paths embedded in the binaries point to
  `.../FXCommunicationPlugins/Common/Mouse/Snow/MouseDevice.cs`.

## Packet format

65 bytes, zero-padded:

```
00  CMD  SUB  LEN  PAYLOAD... 00 00 ...
│   │    │    │    │
│   │    │    │    └─ command-specific data
│   │    │    └────── payload length (AWCC's convention; may be off by one)
│   │    └─────────── subcommand
│   └──────────────── command: 0x40 = set, 0xC0 = get
└──────────────────── HID report ID (0)
```

The reply mirrors `CMD`/`SUB`. `reply[6] == 0xFA` means the mouse reported an error.

### Commands observed

| CMD | SUB | Purpose | Payload |
|---|---|---|---|
| `C0` | `00` | GetDeviceInformation | `00 18 25 51 32` |
| `40` | `03` | SetCurrentProfileNumber | `00 <profile>` (0=default, 1..5) |
| `40` | `04` | SetReportRate | `00 <rate 0..3>` |
| `40` | `06` | **SetDpi** | `00 <activeSlot> 01 <d1> <d2> <d3> <d4> <d5>` |
| `40` | `07` | SetLODLevel | `00 <lod>` (UI value x 2) |
| `40` | `10` | SetLEDAnimation (all zones) | `00 <mode> <brightness> <lightId> <r1><g1><b1> <r2><g2><b2> <r3><g3><b3>` |
| `40` | `11` | SetLEDAnimation — **logo** | same payload |
| `40` | `12` | SetLEDAnimation — **top+bottom bars** | same payload |
| `40` | `1A` | SetButton | `00 <button> <function> 00 <repeat> <keyType> <key1> <key2>` |
| `40` | `20`–`29` | WriteMacroData (slot 1..10) | `[page, 10 x 6-byte key actions]` (see below) |
| `40` | `60` | Save/commit to mouse memory | `00 <pidLo> <pidHi> <profile> <lighting> <buttons> <macroData> <macroName>` |
| `C0` | `01` | **Get lighting state** | payload `00`; reply has three 12-byte records at offsets 5, 17, 29 |
| `C0` | `02` | **Get button map** | payload `00`; reply[5..34] = 30 button bytes |
| `C0` | `09` | GetRFConnectionStatus | payload `00`; reply[5] == `0xCC` means RF connected |
| `C0` | `0A` | **GetRFBatteryStatus** (wireless only) | payload `00 00`; reply[5]=RF connected, [6]=level clamp, [7]=charging, [8]=critical, [11]=battery % |
| `C0` | `20`–`29` | GetMacroSlotData | payload `00`; reads back a macro page |

DPI values on the wire are **DPI / 100** (rounded to the nearest 100). Example: 800 DPI
is byte `0x08`. Valid slider range is 100–12000 in steps of 100. `activeSlot` is 0-based
(0..4), corresponding to DPI slots 1..5.

### Battery (wireless dongle)

`C0 0A` is answered over the dongle (`4EC0`); the wired mouse rejects it. This
is AWCC's `MouseDevice.GetRFBatteryStatus`:

* `reply[5] == 1` — RF link up
* `reply[7] == 1` — charging
* `reply[8] == 1` — battery critical
* `reply[11]` — charge percentage (clamped to `reply[6]` when that byte is ≤ 10)

Live example: `00 C0 0A 04 00 01 64 00 00 FD 02 64 ...` → RF connected,
100 % charge, not charging. The Rust GUI shows a **Battery** row in Device info,
updated on Connect/refresh and every 20 seconds; when the command is unavailable
it simply shows "not available" without disturbing the status line.

When the wireless mouse goes to sleep after inactivity, the dongle drops the RF
link and `C0 00`/`C0 0A` answer with zeroed payloads (the battery command returns
`FA 0D`). Moving the mouse restores normal replies immediately. The GUI shows
this state as **"asleep (RF link down)"** rather than a misleading "0%".

### GetDeviceInformation reply layout

Starting at `reply[5]`:

| Offset | Field |
|---|---|
| `5..8` | Firmware version bytes |
| `9..10` | Product ID (little endian, e.g. `9D 4E` = 0x4E9D) |
| `11` | Current profile |
| `12` | Report rate |
| `13` | Sensor snap |
| `14` | Active DPI slot (0..4) |
| `15..19` | DPI slots 1..5, each x100 |
| `20` | LOD setting |

Example reply: `00 C0 00 19 00 01 03 09 39 9D 4E 01 00 00 00 24 24 24 24 24 06`
→ firmware 1.3.9.57, active slot 0, five slots at 3600 DPI, LOD 6.

AWCC follows `SetDpi` with `SetDeviceInformation(..., bProfileFunction=true)`, i.e.
command `40 60`, to persist the change in mouse memory. We verified DPI values survived
an unplug/replug after sending that command.

## Custom colours (lighting)

The mouse has **two independently controllable light points**:

| Subcommand | Physical zone |
|---|---|
| `40 11` | Alienware **logo** |
| `40 12` | **top and bottom light bars** (they always share a colour) |
| `40 10` | "master" — writes both zones at once |

The AW620M firmware also defines `40 13` (scroll bar) but the 610M rejects it
(error `0xFA`, code `0x02`). The remaining subcommands `0x0D`–`0x0F`, `0x13`–`0x1F`
are rejected; `0x20`–`0x3F` are macro slots, not LEDs.

`SetLEDAnimation` payload (13 bytes after the 4-byte header, LEN = 12):

```
00 <mode> <brightness> <lightId> <r1><g1><b1> <r2><g2><b2> <r3><g3><b3>
```

* **mode**: `0` off, `1` static colour, `2` breathing, `3` morph (2 colours),
  `4` spectrum, `5` pulse. (`6` colour wave and `7` default blue are defined by
  AlienFX APIv7 but the 610M rejects both with `FA`, code `4`.) In mode `0` the
  firmware renders white at any non-zero brightness, so turning a zone off
  requires brightness `0` and black.
* **brightness**: `0..100` on the wire (`0x64` = full). AWCC's UI computes
  `35 * ui_brightness / 100`, so its brightest setting is only `35`; the factory
  profile uses `100`.
* **lightId**: byte 7. The open-source `alienfx-tools` V7 SDK documents this as
  the light ID (`0` = "Mouse Light", `1` = "Mouse Logo"), but the 610M firmware
  **ignores it** — zone selection is done by the subcommand (`0x10`/`0x11`/`0x12`).
* **colours**: RRGGBB; only the first is used in static mode, the second in morph.

`C0 01` reads the live state back: three 12-byte records at offsets `5`, `17`, `29`
(master, logo, bars), each `[mode, brightness, lightId, r, g, b, ...]`.

### Persistence

`40 60` with the lighting flag (`00 <pidLo> <pidHi> 00 01 00 00 00`) commits
custom colours to the mouse. **After AWCC was uninstalled, lighting survives a
physical unplug/replug.** Verified 2026-12-13 with `test_no_awcc.py write`:
logo `FF0000`, bars `00FF00`, brightness `100`, DPI `[800, 1600, 2400, 3200,
4000]`, active slot 3, and three media macros — all read back byte-for-byte
identical after a replug (the Plug-and-Play log confirms the device removal).

Earlier tests, while AWCC was installed, appeared to show lighting reverting to
the factory colour on replug. **AWCC was resetting the saved settings** — almost
certainly its FX subagent re-applying the AWCC/factory profile at startup. It was
not a firmware limitation and not an APIv7 `SaveLightsState()` no-op. The
successful commit used profile + lighting + button flags together:

```
40 60 07 00 <pidLo> <pidHi> 01 01 01 <macroData> <macroName>
```

plus a per-slot `save_buttons()` after each button binding, exactly as AWCC's
`SetMacroKey` does it (select profile → write macro → SetButton → save).

## Custom key actions (buttons and macros)

Button IDs (`SetButton` byte 5): `1` left, `2` right, `3` wheel, `4`/`5` side,
`6`/`7`/`8` extra, `9` DPI-up, `10` DPI-down, `11` Fn1-left.
Functions (`SetButton` byte 6): `0` disabled, `41` macro, `64` redefined key,
`65` profile, `66`/`67` DPI up/down, `68` sniper, `69`/`70` Fn keys, `255` default.
Function `68` (sniper) switches to DPI slot 1 **only while the button is held down**;
releasing returns to the previously active DPI.

`C0 02` reads the live map: one byte per button, `0xFF` = default, `0` = disabled,
`1..10` = macro slot, `42` (0x2A) = DPI up, etc.

A macro is stored in a numbered slot (1..10). `WriteMacroData` writes 65-byte pages
to subcommand `0x20 + slot - 1`:
```
00 40 <20+slot-1> 3C <page> <10 x 6-byte actions...>
```
Each action is `[type, modifiers, key1, key2, delayLo, delayHi]`; type `1` = keyboard,
`0` = mouse, `2` = consumer. Page 0 starts with a 6-byte header
`[count, 0, count*6 as LE32]`. HID key codes come from AWCC's VK->HID table
(`a`=4, `enter`=40, `space`=44, …). Modifier bits: `1` Ctrl, `2` Shift, `4` Alt,
`8` Win (plus `0x10`/`0x20`/`0x40`/`0x80` for right-hand keys) — **the modifier bit
must be set on the key action itself**; modifier-only actions are reinterpreted as
plain key presses by the firmware. Actions end with an all-zero action.

To bind a macro, `SetButton(button, slot)` (function = slot number), followed by
`40 60` with the button flag. AWCC always calls `40 03` (`SetCurrentProfileNumber`)
first, and uses the button ID as the macro slot number.

**Persistence detail (measured):** with AWCC installed, macro slot contents
survived a replug but the **button→slot map reset to all `0xFF`**, which is why
macros appeared to stop working. After AWCC was uninstalled, **both the slot
contents and the button→slot map persist** across a physical replug (verified
with buttons 4/5/9 bound to slots 4/5/9). The reset was caused by AWCC, not by
the firmware.

#### Media keys (play/pause, next, previous)

`KeyActionData` also supports a **Consumer Control** type (`type = 2`). The two
key bytes hold a 16-bit HID usage from page `0x0C`, little-endian:

| Action | Usage | Action bytes |
|---|---|---|
| Play/Pause | `0xCD` | `02 CD 00 00 00 00` |
| Next track | `0xB5` | `02 B5 00 00 00 00` |
| Previous track | `0xB6` | `02 B6 00 00 00 00` |

Write one into a macro slot (followed by the usual all-zero terminator), then
bind a button to that slot with `SetButton(button, slot)`. Verified live against
WACUP: side button 1 → play/pause, side button 2 → next track, DPI-up → previous
track. The Rust GUI exposes these under **Buttons → Media controls** and reserves
slots 8/9/10 for them; `test_media.py` does the same from Python, and
`test_no_awcc.py` demonstrates a full persistable programming sequence. With
AWCC gone, the bindings survive a replug.

## Standalone tool

`aw610m.py` uses only Python + ctypes (no AWCC DLLs, no drivers).

```powershell
python analysis\aw610m.py info
python analysis\aw610m.py dpi 0 800 1600 2400 3200 4000 --save
python analysis\aw610m.py save
python analysis\aw610m.py raw "00 40 04 01 00 02"

# custom colours: logo and bar are independent
python analysis\aw610m.py lights FF0000 00FF00 --brightness 100
python analysis\aw610m.py color 0000FF --zone 11 --brightness 100   # logo only
python analysis\aw610m.py lighting                                  # read back

# key actions
python analysis\aw610m.py buttons                                   # read button map
python analysis\aw610m.py button 4 66 --save                        # side #1 -> DPI up
python analysis\aw610m.py macro 4 "ctrl+a" --slot 1 --save          # side #1 -> Ctrl+A
python analysis\aw610m.py macro 9 "hello enter" --slot 2 --save     # top DPI button -> macro
python analysis\aw610m.py button 9 255 --save                       # restore default
```

Options `--vid` / `--pid` (hex) select another 610M variant, e.g. `4ec0`.

## Sloppy610M GUI app (`610M/`)

The standalone GUI controller is called **Sloppy610M**; it is built with eframe/egui and lives in `610M/`. On Windows
it opens the HID interface directly through the `windows` crate; on macOS it uses
`hidapi` (IOKit/IOHIDManager) with shared device access; on Linux it uses the
kernel hidraw interface (`/dev/hidrawN`) with sysfs discovery. **Connect
auto-detects both the wired mouse (`4E9D`) and the wireless dongle (`4EC0`)**
and uses the detected PID in save commands.

```powershell
cd 610M
cargo build
cargo run
```

The UI exposes everything above: two independent colour pickers (logo and
top+bottom bars) with off / static / breathing / morph / spectrum / pulse
effects, DPI slots, button remapping and a macro recorder. Only the seven
buttons that physically exist on the 610M are shown; the unused slots in the
firmware's button map are hidden.

The UI uses the Catppuccin palette (Latte in light mode, Frappé in dark mode)
with Alienware green as the accent colour, and the tab navigation has
browser-style Back/Forward buttons (Alt+← / Alt+→). The HID protocol and UI are
platform-independent; see `610M/PORTING.md` for the current platform support
and the steps needed to add another backend.

Settings are saved in `%APPDATA%\Sloppy610M\data\app.ron` and can optionally be
**re-applied on Connect** (toggle on the Persistence tab, which also has a
"Reapply now" button). This used to be necessary while AWCC was installed; it
is now only a convenience — the mouse retains lighting, bindings and macros on
its own across a replug.

Two Windows gotchas found while building it:

* Enumerating HID devices yields unrelated devices whose `CreateFile` fails with
  `Access is denied` (e.g. an Apple device). Those must be **skipped**, not
  propagated as errors, or the mouse is never reached.
* Device paths passed to `CreateFileW` as `PCWSTR` must be **NUL-terminated**.
  The path built from `SetupDiGetDeviceInterfaceDetailW` has no trailing zero;
  relying on spare buffer bytes worked for the wired interface by accident but
  failed with `ERROR_PATH_NOT_FOUND` for the dongle until a `0` was appended.

Also note: querying the mouse with Python while the Rust app holds the interface
open makes both readers steal each other's replies (empty/zero or `FA 0D`
responses). Close one before using the other.

A failed Connect no longer dumps the HID enumeration diagnostics into the header:
it shows a short "Connect failed" status and opens a **Connection error** window
containing the full text. A **Details** button in the header reopens that window.

## Verification performed

* Read device info directly while AWCC was running and while its FX subagent was stopped.
* Wrote `[800, 1600, 2400, 3200, 4000]` and read the exact values back.
* Changed active DPI slot to 3 (`activeSlot=2`) and read it back.
* Sent the save command; values survived an unplug/replug (re-verified with
  `[1000, 2000, 3000, 4000, 5000]`).
* Set the logo and bar to distinct colours and read them back with `C0 01`;
  confirmed visually that `0x11` controls only the logo and `0x12` controls both
  the top and bottom bars.
* While AWCC was installed, lighting appeared to be lost on replug (factory cyan
  returned) with both PID values and several save sequences. After uninstalling
  AWCC, lighting committed with `40 60` survived a physical replug unchanged.
* Button remap verified functionally: side button #1 -> DPI up made the DPI climb;
  side button #1 -> macro 'a' typed 'a'; multi-key 'ab' typed 'ab'; 'Ctrl+A'
  selected all; the top DPI-up button -> macro 'x' typed 'x'.
* With AWCC installed, a replug reset the button map to all `0xFF` while macro
  slots survived. With AWCC uninstalled, a physical replug preserved both the
  bindings (buttons 4/5/9 → slots 4/5/9) and the macro contents
  (`02 CD 00`, `02 B5 00`, `02 B6 00`).
* Current state (saved in the mouse, verified after replug 2026-12-13): logo RED
  `FF0000`, bars GREEN `00FF00`, brightness 100; DPI `[800, 1600, 2400, 3200,
  4000]`, active slot 3; side 1 → Play/Pause (slot 4), side 2 → Next track
  (slot 5), DPI-up → Previous track (slot 9), all other buttons default.
  `test_no_awcc.py read` reproduces this dump.

Note: mouse acceleration, button swap, tilt, double-click speed and scroll lines are
handled by AWCC through Windows `SystemParametersInfo`, not by HID commands to the mouse.
