//! Linux HID backend using the kernel's hidraw interface directly.
//!
//! No system `hidapi`, `libudev` or `pkg-config` is needed: devices are found
//! through sysfs (`/sys/class/hidraw/hidrawN/device`) and exchanged with via
//! `/dev/hidrawN`. The vendor interface of the 610M has usage page `0xFF00`,
//! usage `1` and a single 64-byte report with no report ID, unlike Windows
//! (which prepends a 0 report ID byte) — so on the wire the 65-byte packet
//! built by the shared protocol is sent as its last 64 bytes and replies are
//! read into `buf[1..]` to restore the layout `device.rs` expects.

use crate::device::{
    Action, BatteryState, DeviceInfo, LightState, MediaAction, MouseBackend, SaveFlags,
};
use std::fs::{self, File, OpenOptions};
use std::io;
use std::os::fd::{AsRawFd, RawFd};
use std::os::unix::fs::OpenOptionsExt;
use std::time::Duration;

const REPORT_LEN: usize = 65;
const SYS_HIDRAW: &str = "/sys/class/hidraw";

pub struct LinuxMouse {
    fd: File,
    /// The PID actually opened (wired mouse or wireless dongle). The `40 60`
    /// save command must carry this PID, not a hardcoded one.
    pid: u16,
    /// Whether the report descriptor declares numbered reports. The 610M's
    /// vendor interface does not, so writes omit the leading 0 report ID byte.
    numbered: bool,
}

/// One sysfs-discovered HID raw device that matches the requested VID/PID.
struct Candidate {
    node: String,
    pid: u16,
    numbered: bool,
    vendor: bool,
}

/// True when the descriptor starts with `Usage Page (0xFF00), Usage (1)`, the
/// vendor-defined interface the mouse answers commands on. Other interfaces of
/// the same USB device (boot mouse, keyboard, consumer control) are also
/// enumerated but tried last, exactly like the macOS backend.
fn is_vendor_interface(desc: &[u8]) -> bool {
    desc.starts_with(&[0x06, 0x00, 0xFF, 0x09, 0x01])
}

/// Scan a HID report descriptor's short items for a Report ID (global tag 8).
fn descriptor_numbered(desc: &[u8]) -> bool {
    let mut i = 0;
    while i < desc.len() {
        let prefix = desc[i];
        let size = match prefix & 0x03 {
            0 => 0,
            1 => 1,
            2 => 2,
            _ => 4,
        };
        if prefix & 0xFC == 0x84 {
            return true;
        }
        i += 1 + size;
    }
    false
}

/// Enumerate `/sys/class/hidraw/hidrawN` and keep devices whose HID_ID matches.
fn enumerate(vid: u16, pids: &[u16]) -> Vec<Candidate> {
    let mut out = Vec::new();
    let entries = match fs::read_dir(SYS_HIDRAW) {
        Ok(e) => e,
        Err(_) => return out,
    };
    for entry in entries.flatten() {
        let name = entry.file_name().to_string_lossy().into_owned();
        if !name.starts_with("hidraw") {
            continue;
        }
        let sysdir = entry.path();
        let uevent = fs::read_to_string(sysdir.join("device/uevent")).unwrap_or_default();
        let mut dev_vid = 0u16;
        let mut dev_pid = 0u16;
        for line in uevent.lines() {
            if let Some(id) = line.strip_prefix("HID_ID=") {
                let fields: Vec<&str> = id.split(':').collect();
                if fields.len() == 3 {
                    if let Ok(v) = u32::from_str_radix(fields[1], 16) {
                        dev_vid = v as u16;
                    }
                    if let Ok(p) = u32::from_str_radix(fields[2], 16) {
                        dev_pid = p as u16;
                    }
                }
            }
        }
        if dev_vid != vid || !pids.contains(&dev_pid) {
            continue;
        }
        let desc = fs::read(sysdir.join("device/report_descriptor")).unwrap_or_default();
        out.push(Candidate {
            node: format!("/dev/{name}"),
            pid: dev_pid,
            numbered: descriptor_numbered(&desc),
            vendor: is_vendor_interface(&desc),
        });
    }
    // Vendor interface first; the other interfaces share the same VID/PID but
    // do not understand the protocol.
    out.sort_by_key(|c| if c.vendor { 0 } else { 1 });
    out
}

/// Wait until the fd has data, with a timeout in milliseconds.
fn wait_readable(fd: RawFd, timeout_ms: i32) -> io::Result<bool> {
    let mut pfd = libc::pollfd {
        fd,
        events: libc::POLLIN,
        revents: 0,
    };
    loop {
        let rc = unsafe { libc::poll(&mut pfd, 1, timeout_ms) };
        if rc < 0 && io::Error::last_os_error().raw_os_error() == Some(libc::EINTR) {
            continue;
        }
        if rc < 0 {
            return Err(io::Error::last_os_error());
        }
        if pfd.revents & (libc::POLLERR | libc::POLLHUP | libc::POLLNVAL) != 0 {
            return Err(io::Error::new(io::ErrorKind::Other, "hidraw device error"));
        }
        return Ok(rc > 0 && pfd.revents & libc::POLLIN != 0);
    }
}

impl LinuxMouse {
    /// Read one HID report and normalise it to the 65-byte layout device.rs
    /// uses. hidraw returns 64 bytes (no report ID) for the vendor interface,
    /// but 65 bytes with a leading ID when a descriptor declares one.
    fn read_report(&self, timeout_ms: i32) -> Result<[u8; REPORT_LEN], String> {
        if !wait_readable(self.fd.as_raw_fd(), timeout_ms)
            .map_err(|e| format!("poll: {e}"))?
        {
            return Err("timeout".into());
        }
        let mut raw = [0u8; REPORT_LEN + 2];
        let n = loop {
            let r = unsafe {
                libc::read(
                    self.fd.as_raw_fd(),
                    raw.as_mut_ptr().cast::<libc::c_void>(),
                    raw.len(),
                )
            };
            if r < 0 {
                match io::Error::last_os_error().raw_os_error() {
                    Some(libc::EINTR) => continue,
                    Some(libc::EAGAIN) => {
                        std::thread::sleep(Duration::from_millis(2));
                        continue;
                    }
                    _ => {}
                }
            }
            break r;
        };
        if n < 0 {
            return Err(format!("hidraw read: {}", io::Error::last_os_error()));
        }
        let n = n as usize;
        let mut buf = [0u8; REPORT_LEN];
        if n == REPORT_LEN {
            // Numbered report (or a kernel that keeps the leading 0 byte).
            buf.copy_from_slice(&raw[..REPORT_LEN]);
        } else if n == REPORT_LEN - 1 {
            buf[1..].copy_from_slice(&raw[..REPORT_LEN - 1]);
        } else {
            return Err(format!("unexpected report length {n}"));
        }
        Ok(buf)
    }

    fn send(&self, cmd: u8, sub: u8, len: u8, payload: &[u8]) -> Result<[u8; REPORT_LEN], String> {
        let mut pkt = [0u8; REPORT_LEN];
        pkt[1] = cmd;
        pkt[2] = sub;
        pkt[3] = len;
        let n = payload.len().min(REPORT_LEN - 4);
        pkt[4..4 + n].copy_from_slice(&payload[..n]);

        // The vendor interface has no numbered reports, so the leading report
        // ID byte (0) is not part of the HID report on Linux. Send the 64 real
        // bytes; numbered interfaces keep the full 65-byte buffer.
        let bytes: &[u8] = if self.numbered { &pkt } else { &pkt[1..] };
        let mut sent = 0;
        while sent < bytes.len() {
            let r = unsafe {
                libc::write(
                    self.fd.as_raw_fd(),
                    bytes[sent..].as_ptr().cast::<libc::c_void>(),
                    bytes.len() - sent,
                )
            };
            if r < 0 {
                match io::Error::last_os_error().raw_os_error() {
                    Some(libc::EINTR) => continue,
                    Some(libc::EAGAIN) => {
                        std::thread::sleep(Duration::from_millis(2));
                        continue;
                    }
                    _ => {}
                }
            }
            if r <= 0 {
                return Err(format!("hidraw write: {}", io::Error::last_os_error()));
            }
            sent += r as usize;
        }

        // Ignore stale/late reports and anything that isn't the reply to this
        // command (e.g. input reports from another interface).
        for _ in 0..12 {
            match self.read_report(200) {
                Ok(r) if r[1] == cmd && r[2] == sub => return Ok(r),
                Ok(_) => continue,
                Err(_) => continue,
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

/// Open the first interface that answers the device-info query.
fn connect_once(vid: u16, pids: &[u16]) -> Result<LinuxMouse, String> {
    let candidates = enumerate(vid, pids);
    let mut diag: Vec<String> = Vec::new();
    for c in candidates {
        let flags = libc::O_NONBLOCK | libc::O_CLOEXEC;
        let fd = match OpenOptions::new()
            .read(true)
            .write(true)
            .custom_flags(flags)
            .open(&c.node)
        {
            Ok(f) => f,
            Err(e) => {
                diag.push(format!("{}: open failed: {e}", c.node));
                if e.kind() == io::ErrorKind::PermissionDenied {
                    diag.push(
                        "hint: install scripts/99-sloppy610m.rules and replug, \
                         or run: sudo chmod a+rw /dev/hidraw*"
                            .into(),
                    );
                }
                continue;
            }
        };
        let mouse = LinuxMouse {
            fd,
            pid: c.pid,
            numbered: c.numbered,
        };
        if mouse.send(0xC0, 0x00, 4, &[0, 24, 37, 81, 50]).is_ok() {
            return Ok(mouse);
        }
        diag.push(format!("{}: no reply to C0/00", c.node));
    }
    let msg = format!(
        "no responding hidraw interface for {vid:04X} pids={pids:?} [{}]",
        diag.join(" | ")
    );
    let _ = std::fs::write(std::env::temp_dir().join("610m_diag_linux.txt"), &msg);
    Err(msg)
}

impl MouseBackend for LinuxMouse {
    fn connect(vid: u16, pids: &[u16]) -> Result<Self, String> {
        // HID enumeration can briefly return an incomplete device list right
        // after a replug, so retry before giving up. Try every PID: the wired
        // mouse and wireless dongle share the interface under different PIDs.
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
