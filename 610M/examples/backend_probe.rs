//! Temporary end-to-end check of the macOS backend against the real mouse.
#![allow(dead_code)]
#[cfg(target_os = "macos")]
#[path = "../src/device.rs"]
mod device;
#[cfg(target_os = "macos")]
#[path = "../src/backend_macos.rs"]
mod backend_macos;

#[cfg(target_os = "macos")]
fn main() {
    use backend_macos::MacMouse;
    use device::{MouseBackend, VID, PIDS};

    match MacMouse::connect(VID, &PIDS) {
        Ok(m) => {
            println!("connected");
            match m.info() {
                Ok(i) => println!("info: firmware={} pid={:04X} dpi={:?} active={}",
                                 i.firmware, i.pid, i.dpi, i.active_dpi),
                Err(e) => println!("info failed: {e}"),
            }
            match m.lighting() {
                Ok(l) => println!("lighting: {:?}", l.map(|z| (z.mode, z.brightness, z.rgb))),
                Err(e) => println!("lighting failed: {e}"),
            }
            match m.buttons() {
                Ok(b) => println!("buttons: {:?}", &b[..11]),
                Err(e) => println!("buttons failed: {e}"),
            }
        }
        Err(e) => println!("connect failed: {e}"),
    }
}

#[cfg(not(target_os = "macos"))]
fn main() {
    println!("backend_probe is a macOS-only diagnostic.");
}
