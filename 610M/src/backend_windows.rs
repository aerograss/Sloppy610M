//! Windows HID backend using pure-Rust `windows` bindings (no C toolchain needed).

use crate::device::{
    Action, BatteryState, DeviceInfo, LightState, MediaAction, MouseBackend, SaveFlags,
};
use std::time::Duration;
use windows::core::PCWSTR;
use windows::Win32::Devices::DeviceAndDriverInstallation::{
    SetupDiDestroyDeviceInfoList, SetupDiEnumDeviceInterfaces, SetupDiGetClassDevsW,
    SetupDiGetDeviceInterfaceDetailW, SP_DEVICE_INTERFACE_DATA, DIGCF_DEVICEINTERFACE,
    DIGCF_PRESENT,
};
use windows::Win32::Devices::HumanInterfaceDevice::{
    HidD_FreePreparsedData, HidD_GetAttributes, HidD_GetHidGuid, HidD_GetPreparsedData,
    HidP_GetCaps, HIDD_ATTRIBUTES, HIDP_CAPS, PHIDP_PREPARSED_DATA,
};
use windows::Win32::Foundation::{
    CloseHandle, GetLastError, HANDLE, INVALID_HANDLE_VALUE, ERROR_IO_PENDING,
    WAIT_OBJECT_0, GENERIC_READ, GENERIC_WRITE,
};
use windows::Win32::Storage::FileSystem::{
    CreateFileW, ReadFile, WriteFile, FILE_FLAG_OVERLAPPED, FILE_SHARE_READ, FILE_SHARE_WRITE,
    FILE_ATTRIBUTE_NORMAL, OPEN_EXISTING,
};
use windows::Win32::System::IO::{
    CancelIoEx, GetOverlappedResult, OVERLAPPED,
};
use windows::Win32::System::Threading::{CreateEventW, WaitForSingleObject};

const REPORT_LEN: usize = 65;

pub struct WindowsMouse {
    write: HANDLE,
    read: HANDLE,
    /// The PID actually connected to (wired mouse or wireless dongle); the
    /// `40 60` save command must carry this PID, not a hardcoded one.
    pid: u16,
}

impl Drop for WindowsMouse {
    fn drop(&mut self) {
        unsafe {
            let _ = CloseHandle(self.write);
            let _ = CloseHandle(self.read);
        }
    }
}

unsafe fn hid_paths() -> Result<Vec<Vec<u16>>, String> {
    let guid = HidD_GetHidGuid();
    let h = SetupDiGetClassDevsW(
        Some(&guid),
        PCWSTR::null(),
        None,
        DIGCF_PRESENT | DIGCF_DEVICEINTERFACE,
    )
    .map_err(|e| format!("HID enumeration failed: {e}"))?;
    let mut result = Vec::new();
    let mut i = 0u32;
    loop {
        let mut iface = SP_DEVICE_INTERFACE_DATA::default();
        iface.cbSize = std::mem::size_of::<SP_DEVICE_INTERFACE_DATA>() as u32;
        if SetupDiEnumDeviceInterfaces(h, None, &guid, i, &mut iface).is_err() {
            break;
        }
        i += 1;
        let mut needed = 0u32;
        let _ = SetupDiGetDeviceInterfaceDetailW(h, &iface, None, 0, Some(&mut needed), None);
        if needed == 0 {
            continue;
        }
        let mut buf = vec![0u8; needed as usize];
        let cb = if std::mem::size_of::<usize>() == 8 { 8u32 } else { 5u32 };
        buf[..4].copy_from_slice(&cb.to_le_bytes());
        if SetupDiGetDeviceInterfaceDetailW(
            h,
            &iface,
            Some(buf.as_mut_ptr() as *mut _),
            needed,
            Some(&mut needed),
            None,
        )
        .is_err()
        {
            continue;
        }
        let chars = (needed as usize).saturating_sub(4) / 2;
        let mut path: Vec<u16> = (0..chars)
            .map(|k| u16::from_le_bytes([buf[4 + k * 2], buf[5 + k * 2]]))
            .take_while(|c| *c != 0)
            .collect();
        // CreateFileW/PCWSTR needs a NUL terminator; without it we read past
        // the buffer, which worked by accident for some paths but failed with
        // ERROR_PATH_NOT_FOUND for the wireless dongle interface.
        path.push(0);
        result.push(path);
    }
    let _ = SetupDiDestroyDeviceInfoList(h);
    Ok(result)
}

unsafe fn open_path(path: &[u16], overlapped: bool) -> windows::core::Result<HANDLE> {
    let flags = if overlapped {
        FILE_FLAG_OVERLAPPED
    } else {
        FILE_ATTRIBUTE_NORMAL
    };
    CreateFileW(
        PCWSTR(path.as_ptr()),
        (GENERIC_READ | GENERIC_WRITE).0,
        FILE_SHARE_READ | FILE_SHARE_WRITE,
        None,
        OPEN_EXISTING,
        flags,
        None,
    )
}

impl WindowsMouse {
    fn read_reply(&self, timeout_ms: u32) -> Option<[u8; REPORT_LEN]> {
        unsafe {
            let ov_event = CreateEventW(None, true, false, None).ok()?;
            let mut ov: OVERLAPPED = std::mem::zeroed();
            ov.hEvent = ov_event;
            let mut buf = [0u8; REPORT_LEN];
            let mut read = 0u32;
            let res = ReadFile(
                self.read,
                Some(&mut buf[..]),
                Some(&mut read),
                Some(&mut ov),
            );
            if res.is_err() && GetLastError() != ERROR_IO_PENDING {
                let _ = CloseHandle(ov_event);
                return None;
            }
            if res.is_err() && WaitForSingleObject(ov_event, timeout_ms) != WAIT_OBJECT_0 {
                let _ = CancelIoEx(self.read, Some(&mut ov));
                let _ = CloseHandle(ov_event);
                return None;
            }
            let ok = GetOverlappedResult(self.read, &ov, &mut read, false);
            let _ = CloseHandle(ov_event);
            if ok.is_err() || read < REPORT_LEN as u32 {
                return None;
            }
            Some(buf)
        }
    }

    fn send(&self, cmd: u8, sub: u8, len: u8, payload: &[u8]) -> Result<[u8; REPORT_LEN], String> {
        let mut pkt = [0u8; REPORT_LEN];
        pkt[1] = cmd;
        pkt[2] = sub;
        pkt[3] = len;
        let n = payload.len().min(REPORT_LEN - 4);
        pkt[4..4 + n].copy_from_slice(&payload[..n]);
        unsafe {
            let mut written = 0u32;
            WriteFile(self.write, Some(&pkt[..]), Some(&mut written), None)
                .map_err(|e| format!("WriteFile: {e}"))?;
            if written as usize != REPORT_LEN {
                return Err("short write".into());
            }
        }
        for _ in 0..8 {
            std::thread::sleep(Duration::from_millis(7));
            if let Some(r) = self.read_reply(500) {
                if r[1] == cmd && r[2] == sub {
                    return Ok(r);
                }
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

unsafe fn connect_once(vid: u16, pid: u16) -> Result<WindowsMouse, String> {
    let mut diag: Vec<String> = Vec::new();
    for path in hid_paths()? {
        let name = String::from_utf16_lossy(&path);
        let Ok(probe) = open_path(&path, false) else {
            diag.push(format!("{}: open failed {}", name, GetLastError().0));
            continue; // other devices may be locked by their owners
        };
        let mut attrs = HIDD_ATTRIBUTES::default();
        attrs.Size = std::mem::size_of::<HIDD_ATTRIBUTES>() as u32;
        let ok = HidD_GetAttributes(probe, &mut attrs) != 0;
        let mut caps = HIDP_CAPS::default();
        let mut ppd = PHIDP_PREPARSED_DATA::default();
        if ok
            && attrs.VendorID == vid
            && attrs.ProductID == pid
            && HidD_GetPreparsedData(probe, &mut ppd) != 0
        {
            let _ = HidP_GetCaps(ppd, &mut caps);
            HidD_FreePreparsedData(ppd);
        }
        let _ = CloseHandle(probe);
        if !ok || attrs.VendorID != vid || attrs.ProductID != pid {
            diag.push(format!("{}: attrs {:04X}:{:04X}", name,
                              attrs.VendorID, attrs.ProductID));
            continue;
        }
        if caps.UsagePage != 0xFF00 || caps.Usage != 1 || caps.OutputReportByteLength != 65 {
            diag.push(format!("{}: caps page={:04X} usage={} out={}",
                              name, caps.UsagePage, caps.Usage,
                              caps.OutputReportByteLength));
            continue;
        }
        let write = open_path(&path, false)
            .map_err(|e| format!("write handle: {e}"))?;
        let read = open_path(&path, true)
            .map_err(|e| format!("read handle: {e}"))?;
        if write == INVALID_HANDLE_VALUE || read == INVALID_HANDLE_VALUE {
            let _ = CloseHandle(write);
            let _ = CloseHandle(read);
            return Err("could not open HID device".into());
        }
        return Ok(WindowsMouse { write, read, pid });
    }
    let msg = format!("no vendor HID interface for {vid:04X}:{pid:04X} [{}]",
                      diag.join(" | "));
    // Use the OS temp directory rather than a machine-specific absolute path.
    let _ = std::fs::write(std::env::temp_dir().join("610m_diag.txt"), &msg);
    Err(msg)
}

impl MouseBackend for WindowsMouse {
    fn connect(vid: u16, pids: &[u16]) -> Result<Self, String> {
        // HID enumeration can briefly return an incomplete device list (e.g.
        // right after a replug), so retry a few times before giving up.
        // Try every variant: the wired mouse and the wireless dongle expose
        // the same vendor HID interface under different PIDs.
        let mut errors = Vec::new();
        for &pid in pids {
            for attempt in 0..4 {
                match unsafe { connect_once(vid, pid) } {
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
        // Reply: [5]=RF connected, [6]=level (clamp), [7]=charging,
        //        [8]=critical, [11]=battery level percentage.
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
            count as u8, 0, size as u8, (size >> 8) as u8, (size >> 16) as u8,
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
