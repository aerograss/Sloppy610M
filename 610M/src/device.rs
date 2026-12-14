//! Platform-independent view of the 610M HID protocol.
//!
//! The GUI talks only to the `MouseBackend` trait. The Windows implementation
//! lives in `backend_windows.rs`; macOS/Linux return a friendly "unsupported"
//! error until a backend is added (hidapi or IOHIDManager/libusb).

#[derive(Clone, Debug, Default)]
pub struct DeviceInfo {
    pub firmware: String,
    pub pid: u16,
    pub profile: u8,
    pub report_rate: u8,
    pub lod: u8,
    pub active_dpi: u8,
    pub dpi: [u16; 5],
}

#[derive(Clone, Copy, Debug, Default, PartialEq, Eq)]
pub struct LightState {
    pub mode: u8,
    pub brightness: u8,
    pub rgb: [u8; 3],
}

/// Wireless battery state from `C0 0A` (GetRFBatteryStatus). Only meaningful
/// when connected through the dongle; the wired mouse rejects the command.
#[derive(Clone, Copy, Debug, Default)]
pub struct BatteryState {
    pub connected: bool,
    pub level: u8,
    pub charging: bool,
    pub critical: bool,
}

#[derive(Clone, Copy, Debug, Default)]
pub struct SaveFlags {
    pub profile: bool,
    pub lighting: bool,
    pub buttons: bool,
    pub macro_data: u8,
    pub macro_name: u8,
}

/// One 6-byte macro action: [type, modifiers, key1, key2, delay_lo, delay_hi].
pub type Action = [u8; 6];

/// Media keys emitted as HID Consumer Control usages (type 2 macro actions).
#[derive(Clone, Copy, Debug, PartialEq, Eq)]
pub enum MediaAction {
    PlayPause,
    Next,
    Prev,
}

impl MediaAction {
    /// 16-bit HID Consumer Control usage, stored little-endian in the action.
    pub fn code(self) -> u8 {
        match self {
            MediaAction::PlayPause => 0xCD,
            MediaAction::Next => 0xB5,
            MediaAction::Prev => 0xB6,
        }
    }
    pub fn name(self) -> &'static str {
        match self {
            MediaAction::PlayPause => "Play/Pause",
            MediaAction::Next => "Next track",
            MediaAction::Prev => "Previous track",
        }
    }
}

pub trait MouseBackend {
    /// Try each PID in turn (wired mouse and wireless dongle share the protocol).
    fn connect(vid: u16, pids: &[u16]) -> Result<Self, String>
    where
        Self: Sized;

    fn info(&self) -> Result<DeviceInfo, String>;
    fn battery(&self) -> Result<BatteryState, String>;
    fn lighting(&self) -> Result<[LightState; 3], String>;
    fn buttons(&self) -> Result<[u8; 30], String>;
    #[allow(dead_code)]
    fn macro_slot(&self, slot: u8) -> Result<Vec<Action>, String>;

    /// zone: 0x10 = all, 0x11 = logo, 0x12 = top+bottom bars.
    fn set_led(&self, zone: u8, mode: u8, brightness: u8, colors: &[[u8; 3]])
        -> Result<(), String>;
    fn set_button(&self, id: u8, function: u8, repeat: u8) -> Result<(), String>;
    fn write_macro(&self, slot: u8, actions: &[Action]) -> Result<(), String>;
    fn set_media(&self, button_id: u8, action: MediaAction) -> Result<(), String>;
    fn set_dpi(&self, level: u8, values: [u16; 5]) -> Result<(), String>;
    #[allow(dead_code)]
    fn set_profile(&self, profile: u8) -> Result<(), String>;
    fn save(&self, flags: SaveFlags) -> Result<(), String>;
}

pub const VID: u16 = 0x0461;
/// Wired mode (USB directly into the mouse).
pub const PID: u16 = 0x4E9D;
/// Wireless mode (the USB dongle). Same HID protocol, different USB PID.
pub const PID_DONGLE: u16 = 0x4EC0;
pub const PIDS: [u16; 2] = [PID, PID_DONGLE];

// --- Shared helpers (no platform dependencies) ------------------------------

pub fn parse_hex_color(s: &str) -> Option<[u8; 3]> {
    let s = s.trim().trim_start_matches('#');
    if s.len() != 6 {
        return None;
    }
    let v = u32::from_str_radix(s, 16).ok()?;
    Some([(v >> 16) as u8, (v >> 8) as u8, v as u8])
}

pub fn hex_color(c: [u8; 3]) -> String {
    format!("{:02X}{:02X}{:02X}", c[0], c[1], c[2])
}

/// HID usage IDs used by the mouse macro engine (AWCC's VK -> HID table).
pub fn key_code(name: &str) -> Option<u8> {
    let n = name.to_ascii_lowercase();
    let table = [
        ("a", 4u8), ("b", 5), ("c", 6), ("d", 7), ("e", 8), ("f", 9),
        ("g", 10), ("h", 11), ("i", 12), ("j", 13), ("k", 14), ("l", 15),
        ("m", 16), ("n", 17), ("o", 18), ("p", 19), ("q", 20), ("r", 21),
        ("s", 22), ("t", 23), ("u", 24), ("v", 25), ("w", 26), ("x", 27),
        ("y", 28), ("z", 29), ("1", 30), ("2", 31), ("3", 32), ("4", 33),
        ("5", 34), ("6", 35), ("7", 36), ("8", 37), ("9", 38), ("0", 39),
        ("enter", 40), ("esc", 41), ("backspace", 42), ("tab", 43),
        ("space", 44), ("-", 45), ("=", 46), ("[", 47), ("]", 48),
        ("\\", 49), (";", 51), ("'", 52), ("`", 53), (",", 54), (".", 55),
        ("/", 56), ("f1", 58), ("f2", 59), ("f3", 60), ("f4", 61),
        ("f5", 62), ("f6", 63), ("f7", 64), ("f8", 65), ("f9", 66),
        ("f10", 67), ("f11", 68), ("f12", 69),
    ];
    table.iter().find(|(k, _)| *k == n).map(|(_, v)| *v)
}

/// Modifier bit for a chord component, if it is a modifier.
pub fn modifier_bit(name: &str) -> Option<u8> {
    match name.to_ascii_lowercase().as_str() {
        "ctrl" | "lctrl" => Some(1),
        "shift" | "lshift" => Some(2),
        "alt" | "lalt" => Some(4),
        "win" | "lwin" => Some(8),
        "rctrl" => Some(0x10),
        "rshift" => Some(0x20),
        "ralt" => Some(0x40),
        "rwin" => Some(0x80),
        _ => None,
    }
}

/// Build macro actions from e.g. "ctrl+a hello delay:100".
pub fn parse_macro(spec: &str) -> Result<Vec<Action>, String> {
    let mut toks: Vec<String> = Vec::new();
    for tok in spec.split_whitespace() {
        if tok.starts_with("delay:") || tok.contains('+') || key_code(tok).is_some()
            || modifier_bit(tok).is_some()
        {
            toks.push(tok.to_string());
        } else {
            toks.extend(tok.chars().map(|c| c.to_string()));
        }
    }
    let mut actions = Vec::new();
    for tok in toks {
        if let Some(ms) = tok.strip_prefix("delay:") {
            let ms: u16 = ms.parse().map_err(|_| "bad delay".to_string())?;
            actions.push([1, 0, 0, 0, ms as u8, (ms >> 8) as u8]);
            continue;
        }
        let mut mask = 0u8;
        let mut keys = Vec::new();
        for part in tok.split('+') {
            if let Some(b) = modifier_bit(part) {
                mask |= b;
            } else if let Some(k) = key_code(part) {
                keys.push(k);
            } else {
                return Err(format!("unknown key {:?}", part));
            }
        }
        for k in keys {
            actions.push([1, mask, k, 0, 0, 0]); // key down
            actions.push([1, mask, 0, 0, 0, 0]); // key up
        }
        if mask != 0 {
            actions.push([1, 0, 0, 0, 0, 0]); // release modifiers
        }
    }
    actions.push([1, 0, 0, 0, 0, 0]); // end
    Ok(actions)
}

pub const BUTTON_NAMES: [&str; 11] = [
    "Left", "Right", "Middle (Wheel)", "Side Bottom", "Side Top",
    "Extra 1", "Extra 2", "Extra 3", "DPI up", "DPI down", "Fn1 left",
];

/// Indices into `BUTTON_NAMES` for the buttons that physically exist on the
/// 610M. The other entries are left in the device's button map but are not
/// shown in the UI (the firmware defines them, the mouse has no switches).
pub const REAL_BUTTONS: [usize; 7] = [0, 1, 2, 3, 4, 8, 9];

pub const FUNCTION_NAMES: [&str; 12] = [
    "Default", "Disabled", "Macro slot", "Redefined key", "Change profile",
    "DPI up", "DPI down", "Sniper", "Fn1", "Fn2", "—", "—",
];

/// Map a function byte to an index in FUNCTION_NAMES (for a combo box).
pub fn function_index(v: u8) -> usize {
    match v {
        255 => 0,
        0 => 1,
        1..=10 => 2,
        64 => 3,
        65 => 4,
        66 => 5,
        67 => 6,
        68 => 7,
        69 => 8,
        70 => 9,
        _ => 0,
    }
}

pub fn function_value(idx: usize, slot: u8) -> u8 {
    match idx {
        0 => 255,
        1 => 0,
        2 => slot.max(1).min(10),
        3 => 64,
        4 => 65,
        5 => 66,
        6 => 67,
        7 => 68,
        8 => 69,
        9 => 70,
        _ => 255,
    }
}
