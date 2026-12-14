//! Temporary diagnostic: enumerate HID devices and probe the 610M vendor report.
//! macOS only; kept compiling on other targets so `cargo build --examples` works.
#![allow(dead_code)]
#[cfg(target_os = "macos")]
use hidapi::HidApi;

#[cfg(not(target_os = "macos"))]
fn main() {
    println!("hid_probe is a macOS-only diagnostic.");
}

#[cfg(target_os = "macos")]
fn main() {
    let api = HidApi::new().expect("hidapi init failed");
    println!("All HID devices:");
    for info in api.device_list() {
        println!(
            "  {:04X}:{:04X} page={:04X} usage={:04X} iface={} product={:?}",
            info.vendor_id(),
            info.product_id(),
            info.usage_page(),
            info.usage(),
            info.interface_number(),
            info.product_string(),
        );
    }

    println!("\nProbing Alienware 610M (0461:4E9D / 0461:4EC0) vendor interface:");
    for info in api
        .device_list()
        .filter(|d| d.vendor_id() == 0x0461 && (d.product_id() == 0x4E9D || d.product_id() == 0x4EC0))
    {
        println!(
            "  candidate {:04X}:{:04X} page={:04X} usage={:04X} iface={} path={}",
            info.vendor_id(),
            info.product_id(),
            info.usage_page(),
            info.usage(),
            info.interface_number(),
            info.path().to_string_lossy(),
        );
        if info.usage_page() != 0xFF00 || info.usage() != 1 {
            continue;
        }
        let dev = match info.open_device(&api) {
            Ok(d) => d,
            Err(e) => {
                println!("    open failed: {e}");
                continue;
            }
        };
        let mut pkt = [0u8; 65];
        pkt[1] = 0xC0;
        pkt[2] = 0x00;
        pkt[3] = 4;
        pkt[4..9].copy_from_slice(&[0, 24, 37, 81, 50]);
        println!("    write -> {:?}", dev.write(&pkt));
        for _ in 0..8 {
            let mut buf = [0u8; 65];
            match dev.read_timeout(&mut buf, 200) {
                Ok(n) if n > 0 => println!("    read {n}: {:02X?}", &buf[..n.min(24)]),
                Ok(_) => println!("    read: timeout"),
                Err(e) => println!("    read error: {e}"),
            }
        }
        break;
    }
}
