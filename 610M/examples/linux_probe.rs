//! Linux diagnostic: enumerate matching hidraw devices, then connect through the
//! real backend and read info/lighting/buttons. Kept compiling on other targets
//! so `cargo build --examples` works everywhere.
#![allow(dead_code)]
#[cfg(target_os = "linux")]
#[path = "../src/device.rs"]
mod device;
#[cfg(target_os = "linux")]
#[path = "../src/backend_linux.rs"]
mod backend_linux;

#[cfg(target_os = "linux")]
fn main() {
    use backend_linux::LinuxMouse;
    use device::{MouseBackend, PIDS, VID};

    println!("Enumerating /sys/class/hidraw for {VID:04X} pids={PIDS:?}:");
    let entries = std::fs::read_dir("/sys/class/hidraw").unwrap();
    for e in entries.flatten() {
        let name = e.file_name().to_string_lossy().into_owned();
        if !name.starts_with("hidraw") {
            continue;
        }
        let sysdir = e.path();
        let uevent = std::fs::read_to_string(sysdir.join("device/uevent")).unwrap_or_default();
        let id = uevent
            .lines()
            .find(|l| l.starts_with("HID_ID="))
            .unwrap_or("HID_ID=?")
            .to_string();
        let desc = std::fs::read(sysdir.join("device/report_descriptor")).unwrap_or_default();
        let vendor = desc.starts_with(&[0x06, 0x00, 0xFF, 0x09, 0x01]);
        println!(
            "  /dev/{name}: {id} vendor_page_ff00_usage1={vendor} desc={:02X?}",
            &desc[..desc.len().min(8)]
        );
    }

    match LinuxMouse::connect(VID, &PIDS) {
        Ok(m) => {
            println!("connected");
            match m.info() {
                Ok(i) => println!(
                    "info: firmware={} pid={:04X} profile={} rate={} dpi={:?} active={}",
                    i.firmware, i.pid, i.profile, i.report_rate, i.dpi, i.active_dpi
                ),
                Err(e) => println!("info failed: {e}"),
            }
            match m.lighting() {
                Ok(l) => println!(
                    "lighting: {:?}",
                    l.map(|z| (z.mode, z.brightness, z.rgb))
                ),
                Err(e) => println!("lighting failed: {e}"),
            }
            match m.buttons() {
                Ok(b) => println!("buttons: {:?}", &b[..11]),
                Err(e) => println!("buttons failed: {e}"),
            }
            // Optional, state-preserving check of the write path.
            if std::env::args().any(|a| a == "--write-test") {
                if let Ok(info) = m.info() {
                    println!(
                        "set_profile(current={}) -> {:?}",
                        info.profile,
                        m.set_profile(info.profile)
                    );
                }
            }
        }
        Err(e) => println!("connect failed: {e}"),
    }
}

#[cfg(not(target_os = "linux"))]
fn main() {
    println!("linux_probe is a Linux-only diagnostic.");
}
