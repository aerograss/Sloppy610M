//! Non-Windows placeholder. Replace with hidapi / IOHIDManager / libusb backends.

use crate::device::{
    Action, BatteryState, DeviceInfo, LightState, MediaAction, MouseBackend, SaveFlags,
};

pub struct StubMouse;

const MSG: &str = "This backend is not implemented yet (Windows is supported first).";

impl MouseBackend for StubMouse {
    fn connect(_vid: u16, _pids: &[u16]) -> Result<Self, String> {
        Err(MSG.into())
    }
    fn info(&self) -> Result<DeviceInfo, String> { Err(MSG.into()) }
    fn battery(&self) -> Result<BatteryState, String> { Err(MSG.into()) }
    fn lighting(&self) -> Result<[LightState; 3], String> { Err(MSG.into()) }
    fn buttons(&self) -> Result<[u8; 30], String> { Err(MSG.into()) }
    fn macro_slot(&self, _slot: u8) -> Result<Vec<Action>, String> { Err(MSG.into()) }
    fn set_led(&self, _zone: u8, _mode: u8, _brightness: u8, _colors: &[[u8; 3]]) -> Result<(), String> { Err(MSG.into()) }
    fn set_button(&self, _id: u8, _function: u8, _repeat: u8) -> Result<(), String> { Err(MSG.into()) }
    fn write_macro(&self, _slot: u8, _actions: &[Action]) -> Result<(), String> { Err(MSG.into()) }
    fn set_media(&self, _button_id: u8, _action: MediaAction) -> Result<(), String> { Err(MSG.into()) }
    fn set_dpi(&self, _level: u8, _values: [u16; 5]) -> Result<(), String> { Err(MSG.into()) }
    fn set_profile(&self, _profile: u8) -> Result<(), String> { Err(MSG.into()) }
    fn save(&self, _flags: SaveFlags) -> Result<(), String> { Err(MSG.into()) }
}
