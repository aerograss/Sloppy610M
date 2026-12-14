//! macOS HID backend built on `hidapi` (IOKit / IOHIDManager underneath).
//!
//! The protocol is identical to the Windows backend: 65-byte vendor reports on
//! usage page 0xFF00, usage 1. hidapi's `write` takes the report ID as byte 0
//! (0 for this device) followed by the 64 payload bytes, which IOKit sends as
//! one 65-byte report. IOKit strips that leading ID byte on input, so replies
//! are read into `buf[1..]` to restore the 65-byte layout `device.rs` expects.

use crate::device::{
    Action, BatteryState, DeviceInfo, LightState, MediaAction, MouseBackend, SaveFlags,
};
use hidapi::{DeviceInfo as HidInfo, HidApi, HidDevice};
use std::time::Duration;

const REPORT_LEN: usize = 65;

pub struct MacMouse {
    dev: HidDevice,
    /// The PID actually opened (wired mouse or wireless dongle). The `40 60`
    /// save command must carry this PID, not a hardcoded one.
    pid: u16,
}

/// Open the first interface that answers the device-info query. hidapi lists
/// every HID interface of a device, so we try the vendor-defined one first and
/// fall back to any other interface under the same VID/PID.
fn connect_once(vid: u16, pids: &[u16]) -> Result<MacMouse, String> {
    let api = HidApi::new().map_err(|e| format!("hidapi init failed: {e}"))?;

    let mut candidates: Vec<&HidInfo> = api
        .device_list()
        .filter(|d| d.vendor_id() == vid && pids.contains(&d.product_id()))
        .collect();
    // Vendor interface (page 0xFF00, usage 1) first; a mouse can also expose
    // generic mouse/keyboard consumer-control interfaces under the same VID/PID.
    candidates.sort_by_key(|d| {
        if d.usage_page() == 0xFF00 && d.usage() == 1 {
            0
        } else {
            1
        }
    });

    let mut diag: Vec<String> = Vec::new();
    for info in candidates {
        diag.push(format!(
            "{} page={:04X} usage={:04X} iface={} path={}",
            info.path().to_string_lossy(),
            info.usage_page(),
            info.usage(),
            info.interface_number(),
            info.product_string().unwrap_or("?"),
        ));
        let dev = match info.open_device(&api) {
            Ok(d) => d,
            Err(e) => {
                diag.push(format!("  open failed: {e}"));
                continue;
            }
        };
        let mouse = MacMouse {
            dev,
            pid: info.product_id(),
        };
        // Probe with the same command the GUI sends on Connect, so a matching
        // VID/PID that isn't the vendor interface doesn't get accepted.
        if mouse.send(0xC0, 0x00, 4, &[0, 24, 37, 81, 50]).is_ok() {
            return Ok(mouse);
        }
        diag.push("  no reply to C0/00".to_string());
    }

    let msg = format!(
        "no responding vendor HID interface for {vid:04X} pids={pids:?} [{}]",
        diag.join(" | ")
    );
    let _ = std::fs::write(std::env::temp_dir().join("610m_diag_macos.txt"), &msg);
    Err(msg)
}

impl MacMouse {
    fn send(&self, cmd: u8, sub: u8, len: u8, payload: &[u8]) -> Result<[u8; REPORT_LEN], String> {
        let mut pkt = [0u8; REPORT_LEN];
        pkt[1] = cmd;
        pkt[2] = sub;
        pkt[3] = len;
        let n = payload.len().min(REPORT_LEN - 4);
        pkt[4..4 + n].copy_from_slice(&payload[..n]);

        let written = self
            .dev
            .write(&pkt)
            .map_err(|e| format!("hid_write: {e}"))?;
        if written != REPORT_LEN {
            return Err(format!("short write: {written}"));
        }

        // hidapi strips the leading report-ID byte on read: IOKit hands us a
        // 64-byte report with the command at index 0, whereas the Windows
        // backend sees 65 bytes with a 0 report ID at index 0. Read into
        // buf[1..] so the reply has the exact layout device.rs expects.
        // Ignore anything that isn't the reply we're waiting for (e.g. a late
        // reply to a previous command).
        for _ in 0..12 {
            let mut buf = [0u8; REPORT_LEN];
            match self.dev.read_timeout(&mut buf[1..], 200) {
                Ok(n) if n == REPORT_LEN - 1 && buf[1] == cmd && buf[2] == sub => {
                    return Ok(buf)
                }
                Ok(_) => continue,
                Err(e) => return Err(format!("hid_read_timeout: {e}")),
            }
        }
        Err(format!("no reply for {cmd:02X}/{sub:02X}"))
    }

    fn send_ok(&self, cmd: u8, sub: u8, len: u8, payload: &[u8]) -> Result<(), String> {
        let r = self.send(cmd, sub, len, payload)?;
        if r[6] == 0xFA {
            Err(format!("device error code {}", r[7]))
        } else {
            Ok(())
        }
    }
}

impl MouseBackend for MacMouse {
    fn connect(vid: u16, pids: &[u16]) -> Result<Self, String> {
        // HID enumeration can briefly return an incomplete device list right
        // after a replug, so retry before giving up. Try every PID: the wired
        // mouse and wireless dongle expose the same interface under different
        // USB product IDs.
        let mut errors = Vec::new();
        for &pid in pids {
            for attempt in 0..4 {
                match connect_once(vid, &[pid]) {
                    Ok(m) => return Ok(m),
                    Err(e) => {
                        if attempt == 3 {
                            errors.push(e);
                        }
                        if attempt < 3 {
                            std::thread::sleep(Duration::from_millis(250));
                        }
                    }
                }
            }
        }
        Err(errors.join(" | "))
    }

    fn info(&self) -> Result<DeviceInfo, String> {
        let r = self.send(0xC0, 0x00, 4, &[0, 24, 37, 81, 50])?;
        let mut dpi = [0u16; 5];
        for (i, d) in dpi.iter_mut().enumerate() {
            *d = r[15 + i] as u16 * 100;
        }
        Ok(DeviceInfo {
            firmware: format!("{}.{}.{}.{}", r[5], r[6], r[7], r[8]),
            pid: u16::from_le_bytes([r[9], r[10]]),
            profile: r[11],
            report_rate: r[12],
            lod: r[20],
            active_dpi: r[14],
            dpi,
        })
    }

    fn battery(&self) -> Result<BatteryState, String> {
        // AWCC's GetRFBatteryStatus: C0 0A with two zero payload bytes.
        // Only the dongle answers; a wired mouse times out, which the GUI
        // treats as "battery unknown" rather than an error.
        let r = self.send(0xC0, 0x0A, 0, &[0, 0])?;
        let mut level = r[11];
        if r[6] <= 10 && level > r[6] {
            level = r[6];
        }
        Ok(BatteryState {
            connected: r[5] == 1,
            level,
            charging: r[7] == 1,
            critical: r[8] == 1,
        })
    }

    fn lighting(&self) -> Result<[LightState; 3], String> {
        let r = self.send(0xC0, 0x01, 0, &[0])?;
        let mut out = [LightState::default(); 3];
        for (i, z) in out.iter_mut().enumerate() {
            let o = 5 + i * 12;
            *z = LightState {
                mode: r[o],
                brightness: r[o + 1],
                rgb: [r[o + 3], r[o + 4], r[o + 5]],
            };
        }
        Ok(out)
    }

    fn buttons(&self) -> Result<[u8; 30], String> {
        let r = self.send(0xC0, 0x02, 0, &[0])?;
        let mut out = [0u8; 30];
        out.copy_from_slice(&r[5..35]);
        Ok(out)
    }

    fn macro_slot(&self, slot: u8) -> Result<Vec<Action>, String> {
        let r = self.send(0xC0, 0x20 + slot.saturating_sub(1), 4, &[0])?;
        let mut out = Vec::new();
        for i in 0..10 {
            let o = 5 + i * 6;
            let a = [r[o], r[o + 1], r[o + 2], r[o + 3], r[o + 4], r[o + 5]];
            if a.iter().all(|b| *b == 0) && i > 0 {
                break;
            }
            out.push(a);
        }
        Ok(out)
    }

    fn set_led(&self, zone: u8, mode: u8, brightness: u8, colors: &[[u8; 3]]) -> Result<(), String> {
        let mut p = vec![0u8, mode, brightness, 0];
        for c in colors.iter().take(3) {
            p.extend_from_slice(c);
        }
        p.resize(13, 0);
        self.send_ok(0x40, zone, 12, &p)
    }

    fn set_button(&self, id: u8, function: u8, repeat: u8) -> Result<(), String> {
        self.send_ok(0x40, 0x1A, 7, &[0, id, function, 0, repeat, 0, 0, 0])
    }

    fn write_macro(&self, slot: u8, actions: &[Action]) -> Result<(), String> {
        let count = actions.len();
        let size = count * 6;
        let mut flat = vec![
            count as u8,
            0,
            size as u8,
            (size >> 8) as u8,
            (size >> 16) as u8,
            (size >> 24) as u8,
        ];
        for a in actions {
            flat.extend_from_slice(a);
        }
        flat.resize(600, 0);
        for page in 0..10 {
            let chunk = &flat[page * 60..(page + 1) * 60];
            if chunk.iter().all(|b| *b == 0) {
                break;
            }
            let mut payload = vec![page as u8];
            payload.extend_from_slice(chunk);
            self.send_ok(0x40, 0x20 + slot.saturating_sub(1), 60, &payload)?;
        }
        Ok(())
    }

    fn set_media(&self, button_id: u8, action: MediaAction) -> Result<(), String> {
        // Slots 8/9/10 are reserved for the three media actions. A consumer
        // action is [type=2, low, high, -, delayLo, delayHi] with the 16-bit
        // HID usage stored little-endian; an all-zero action terminates it.
        let slot = match action {
            MediaAction::PlayPause => 8,
            MediaAction::Next => 9,
            MediaAction::Prev => 10,
        };
        let press: Action = [2, action.code(), 0, 0, 0, 0];
        let end: Action = [1, 0, 0, 0, 0, 0];
        self.write_macro(slot, &[press, end])?;
        self.set_button(button_id, slot, 0)?;
        self.save(SaveFlags {
            buttons: true,
            macro_data: slot,
            ..Default::default()
        })
    }

    fn set_dpi(&self, level: u8, values: [u16; 5]) -> Result<(), String> {
        let vals: Vec<u8> = values.iter().map(|d| (d / 100).min(255) as u8).collect();
        let mut p = vec![0, level, 1];
        p.extend_from_slice(&vals);
        self.send_ok(0x40, 0x06, 7, &p)
    }

    fn set_profile(&self, profile: u8) -> Result<(), String> {
        self.send_ok(0x40, 0x03, 1, &[0, profile])
    }

    fn save(&self, flags: SaveFlags) -> Result<(), String> {
        self.send_ok(
            0x40,
            0x60,
            7,
            &[
                0,
                (self.pid & 0xFF) as u8,
                (self.pid >> 8) as u8,
                flags.profile as u8,
                flags.lighting as u8,
                flags.buttons as u8,
                flags.macro_data,
                flags.macro_name,
            ],
        )
    }
}
