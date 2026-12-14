//! Sloppy610M — standalone controller for the Alienware 610M mouse.
// On Windows the app is a GUI program: no console window is created.
#![cfg_attr(windows, windows_subsystem = "windows")]

/// User-facing version label for release builds.
const APP_VERSION: &str = "1.0";

#[cfg(windows)]
mod backend_windows;
#[cfg(target_os = "macos")]
mod backend_macos;
#[cfg(target_os = "linux")]
mod backend_linux;
#[cfg(not(any(windows, target_os = "macos", target_os = "linux")))]
mod backend_stub;

mod device;

#[cfg(windows)]
use backend_windows::WindowsMouse as Mouse;
#[cfg(target_os = "macos")]
use backend_macos::MacMouse as Mouse;
#[cfg(target_os = "linux")]
use backend_linux::LinuxMouse as Mouse;
#[cfg(not(any(windows, target_os = "macos", target_os = "linux")))]
use backend_stub::StubMouse as Mouse;

use device::{
    function_index, function_value, hex_color, parse_hex_color, parse_macro, Action,
    BatteryState, BUTTON_NAMES, DeviceInfo, FUNCTION_NAMES, LightState, MediaAction, MouseBackend,
    SaveFlags, PIDS, REAL_BUTTONS, VID,
};
use std::time::{Duration, Instant};
use eframe::egui;
use eframe::{get_value, set_value};
use serde::{Deserialize, Serialize};

/// Force the native title bar to match the egui theme. winit normally does
/// this, but at startup it runs while the window is still hidden, so Windows
/// ignores it and leaves a light bar with light (invisible) text in dark mode.
#[cfg(windows)]
fn apply_native_window_theme(frame: &eframe::Frame, dark: bool) {
    use raw_window_handle::{HasWindowHandle, RawWindowHandle};
    use windows::core::PCWSTR;
    use windows::Win32::Foundation::HWND;
    use windows::Win32::Graphics::Dwm::{DwmSetWindowAttribute, DWMWA_USE_IMMERSIVE_DARK_MODE};
    use windows::Win32::Graphics::Gdi::{
        RedrawWindow, RDW_FRAME, RDW_INVALIDATE, RDW_UPDATENOW,
    };
    use windows::Win32::UI::Controls::SetWindowTheme;

    let Ok(handle) = frame.window_handle() else {
        return;
    };
    let RawWindowHandle::Win32(win) = handle.as_raw() else {
        return;
    };
    let hwnd = HWND(win.hwnd.get() as *mut std::ffi::c_void);
    unsafe {
        let value: i32 = i32::from(dark);
        let _ = DwmSetWindowAttribute(
            hwnd,
            DWMWA_USE_IMMERSIVE_DARK_MODE,
            &value as *const i32 as *const _,
            std::mem::size_of::<i32>() as u32,
        );
        let theme = if dark {
            windows::core::w!("DarkMode_Explorer")
        } else {
            PCWSTR::null()
        };
        let _ = SetWindowTheme(hwnd, theme, PCWSTR::null());
        let _ = RedrawWindow(
            Some(hwnd),
            None,
            None,
            RDW_INVALIDATE | RDW_FRAME | RDW_UPDATENOW,
        );
    }
}

/// Settings stored on disk so they can be re-applied on Connect. With AWCC
/// removed, the mouse retains lighting, bindings and macros across a replug;
/// auto-reapply is kept as a convenience rather than a necessity.
#[derive(Clone, Serialize, Deserialize)]
struct SavedConfig {
    logo: String,
    bar: String,
    brightness: u8,
    mode: usize,
    media_buttons: [usize; 3],
    reapply_on_connect: bool,
    button_bindings: [u8; 11], // 0xFF = leave at firmware default
}

impl Default for SavedConfig {
    fn default() -> Self {
        Self {
            logo: "0000FF".into(),
            bar: "FF0000".into(),
            brightness: 100,
            mode: 1,
            media_buttons: [3, 4, 8],
            reapply_on_connect: true,
            button_bindings: [0xFF; 11],
        }
    }
}

#[derive(Clone, Copy, PartialEq, Eq)]
enum ThemeChoice {
    System,
    Light,
    Dark,
}

impl ThemeChoice {
    fn as_str(self) -> &'static str {
        match self {
            ThemeChoice::System => "system",
            ThemeChoice::Light => "light",
            ThemeChoice::Dark => "dark",
        }
    }
    fn from_str(s: &str) -> Self {
        match s {
            "light" => ThemeChoice::Light,
            "dark" => ThemeChoice::Dark,
            _ => ThemeChoice::System,
        }
    }
    fn preference(self) -> egui::ThemePreference {
        match self {
            ThemeChoice::System => egui::ThemePreference::System,
            ThemeChoice::Light => egui::ThemePreference::Light,
            ThemeChoice::Dark => egui::ThemePreference::Dark,
        }
    }
}

/// The two Catppuccin flavours used by the UI: Latte for light mode, Frappé
/// for dark mode. Alienware green is layered on top as the accent colour.
#[derive(Clone, Copy)]
struct Palette {
    text: egui::Color32,
    subtext0: egui::Color32,
    subtext1: egui::Color32,
    overlay0: egui::Color32,
    surface0: egui::Color32,
    surface1: egui::Color32,
    surface2: egui::Color32,
    base: egui::Color32,
    mantle: egui::Color32,
    crust: egui::Color32,
    green: egui::Color32,
    red: egui::Color32,
    yellow: egui::Color32,
}

const LATTE: Palette = Palette {
    text: egui::hex_color!("#4c4f69"),
    subtext0: egui::hex_color!("#6c6f85"),
    subtext1: egui::hex_color!("#5c5f77"),
    overlay0: egui::hex_color!("#9ca0b0"),
    surface0: egui::hex_color!("#ccd0da"),
    surface1: egui::hex_color!("#bcc0cc"),
    surface2: egui::hex_color!("#acb0be"),
    base: egui::hex_color!("#eff1f5"),
    mantle: egui::hex_color!("#e6e9ef"),
    crust: egui::hex_color!("#dce0e8"),
    green: egui::hex_color!("#40a02b"),
    red: egui::hex_color!("#d20f39"),
    yellow: egui::hex_color!("#df8e1d"),
};

const FRAPPE: Palette = Palette {
    text: egui::hex_color!("#c6d0f5"),
    subtext0: egui::hex_color!("#a5adce"),
    subtext1: egui::hex_color!("#b5bfe2"),
    overlay0: egui::hex_color!("#737994"),
    surface0: egui::hex_color!("#414559"),
    surface1: egui::hex_color!("#51576d"),
    surface2: egui::hex_color!("#626880"),
    base: egui::hex_color!("#303446"),
    mantle: egui::hex_color!("#292c3c"),
    crust: egui::hex_color!("#232634"),
    green: egui::hex_color!("#a6d189"),
    red: egui::hex_color!("#ea999c"),
    yellow: egui::hex_color!("#e9c562"),
};

/// Alienware's signature green, used for selections, hover/active states and
/// links in both light and dark mode.
const ACCENT: egui::Color32 = egui::hex_color!("#8CC63F");

fn accent_alpha(alpha: u8) -> egui::Color32 {
    egui::Color32::from_rgba_unmultiplied(ACCENT.r(), ACCENT.g(), ACCENT.b(), alpha)
}

/// Build a complete egui `Visuals` set for one Catppuccin flavour.
fn catppuccin_visuals(p: Palette, dark: bool) -> egui::Visuals {
    let mut v = if dark {
        egui::Visuals::dark()
    } else {
        egui::Visuals::light()
    };
    v.dark_mode = dark;
    v.override_text_color = Some(p.text);
    v.weak_text_color = Some(p.subtext0);
    // Lime on off-white is hard to read, so light mode uses Catppuccin's own
    // green for link text while the Alienware green still drives accents.
    v.hyperlink_color = if dark { ACCENT } else { p.green };
    v.warn_fg_color = p.yellow;
    v.error_fg_color = p.red;
    v.window_fill = p.base;
    v.panel_fill = p.mantle;
    v.faint_bg_color = p.surface0;
    v.extreme_bg_color = p.crust;
    v.text_edit_bg_color = Some(p.base);
    v.window_stroke = egui::Stroke::new(1.0, p.surface2);
    v.window_corner_radius = egui::CornerRadius::same(8);
    v.selection.bg_fill = accent_alpha(70);
    v.selection.stroke = egui::Stroke::new(1.0, ACCENT);

    let rounding = egui::CornerRadius::same(6);
    v.widgets.noninteractive.bg_fill = p.surface0;
    v.widgets.noninteractive.weak_bg_fill = p.surface0;
    v.widgets.noninteractive.bg_stroke = egui::Stroke::new(1.0, p.surface2);
    v.widgets.noninteractive.fg_stroke = egui::Stroke::new(1.0, p.subtext1);
    v.widgets.noninteractive.corner_radius = rounding;

    v.widgets.inactive.bg_fill = p.surface1;
    v.widgets.inactive.weak_bg_fill = p.surface0;
    v.widgets.inactive.bg_stroke = egui::Stroke::new(1.0, p.overlay0);
    v.widgets.inactive.fg_stroke = egui::Stroke::new(1.0, p.text);
    v.widgets.inactive.corner_radius = rounding;

    v.widgets.hovered.bg_fill = p.surface2;
    v.widgets.hovered.weak_bg_fill = p.surface1;
    v.widgets.hovered.bg_stroke = egui::Stroke::new(1.0, accent_alpha(200));
    v.widgets.hovered.fg_stroke = egui::Stroke::new(1.0, p.text);
    v.widgets.hovered.corner_radius = rounding;

    v.widgets.active.bg_fill = accent_alpha(90);
    v.widgets.active.weak_bg_fill = accent_alpha(60);
    v.widgets.active.bg_stroke = egui::Stroke::new(1.0, ACCENT);
    v.widgets.active.fg_stroke = egui::Stroke::new(1.0, p.text);
    v.widgets.active.corner_radius = rounding;

    v.widgets.open.bg_fill = p.surface2;
    v.widgets.open.weak_bg_fill = p.surface1;
    v.widgets.open.bg_stroke = egui::Stroke::new(1.0, ACCENT);
    v.widgets.open.fg_stroke = egui::Stroke::new(1.0, p.text);
    v.widgets.open.corner_radius = rounding;
    v
}

/// Apply Catppuccin to both of egui's built-in styles once, so switching
/// themes (including following the system theme) only changes the preference.
fn apply_catppuccin(ctx: &egui::Context) {
    ctx.style_mut_of(egui::Theme::Light, |s| {
        s.visuals = catppuccin_visuals(LATTE, false)
    });
    ctx.style_mut_of(egui::Theme::Dark, |s| {
        s.visuals = catppuccin_visuals(FRAPPE, true)
    });
}

#[derive(Clone, Copy, PartialEq, Eq)]
enum Tab {
    Info,
    Lighting,
    Dpi,
    Buttons,
    Persistence,
    About,
}

struct Sloppy610M {
    mouse: Option<Mouse>,
    status: String,
    /// Full diagnostic text from the last failed Connect, shown in a popup.
    connect_error: Option<String>,
    show_error: bool,
    battery: Option<BatteryState>,
    last_battery_check: Instant,
    theme: ThemeChoice,
    /// eframe only shows the native window after the first frame, so the
    /// automatic title-bar theme sync happens while it is hidden. Re-assert
    /// the theme for the first couple of visible frames, and again whenever
    /// the user changes it so the native title bar follows on macOS/Linux too.
    theme_sync_frames: u8,
    last_native_theme: Option<bool>,
    tab: Tab,
    /// Browser-style tab history: `history[history_index]` is the current tab.
    history: Vec<Tab>,
    history_index: usize,

    info: DeviceInfo,
    lights: [LightState; 3],
    logo: String,
    bar: String,
    brightness: u8,
    mode: usize,

    dpi: [u16; 5],
    active_dpi: usize,

    buttons: [u8; 30],
    selected_button: usize,
    macro_slot: u8,
    macro_text: String,
    macro_preview: Vec<Action>,
    media_buttons: [usize; 3], // Play/Pause, Next, Prev -> BUTTON_NAMES index
    reapply_on_connect: bool,
    button_bindings: [u8; 11], // desired button map, 0xFF = firmware default
    button_functions: [usize; 11], // selected dropdown index per button, persists across frames
}

// Modes 6 (colour wave) and 7 (default blue) are defined in AlienFX APIv7 but
// the 610M firmware rejects them with device error code 4 — not exposed here.
const MODES: [&str; 6] = [
    "Off", "Static colour", "Breathing", "Morph (2 colours)",
    "Spectrum", "Pulse",
];

impl Sloppy610M {
    fn new(cc: &eframe::CreationContext<'_>) -> Self {
        let theme = cc
            .storage
            .and_then(|s| get_value::<String>(s, "610m.theme"))
            .map(|s| ThemeChoice::from_str(&s))
            .unwrap_or(ThemeChoice::System);
        apply_catppuccin(&cc.egui_ctx);
        cc.egui_ctx.set_theme(theme.preference());
        let cfg = cc
            .storage
            .and_then(|s| get_value::<SavedConfig>(s, "610m.config"))
            .unwrap_or_default();
        Self {
            mouse: None,
            status: "Not connected".to_string(),
            connect_error: None,
            show_error: false,
            battery: None,
            last_battery_check: Instant::now(),
            theme,
            theme_sync_frames: 2,
            last_native_theme: None,
            tab: Tab::Lighting,
            history: vec![Tab::Lighting],
            history_index: 0,
            info: DeviceInfo::default(),
            lights: [LightState::default(); 3],
            logo: cfg.logo,
            bar: cfg.bar,
            brightness: cfg.brightness,
            mode: cfg.mode.min(MODES.len() - 1),
            dpi: [1000, 2000, 3000, 4000, 5000],
            active_dpi: 0,
            buttons: [0xFF; 30],
            selected_button: 3,
            macro_slot: 1,
            macro_text: "a".to_string(),
            macro_preview: Vec::new(),
            media_buttons: cfg.media_buttons.map(|i| {
                if REAL_BUTTONS.contains(&i) { i } else { 3 }
            }),
            reapply_on_connect: cfg.reapply_on_connect,
            button_bindings: cfg.button_bindings,
            button_functions: cfg.button_bindings.map(function_index),
        }
    }

    /// Switch to a tab, recording it in the history like a website does.
    fn navigate(&mut self, tab: Tab) {
        if self.tab == tab {
            return;
        }
        // A new navigation after going back discards the forward entries.
        self.history.truncate(self.history_index + 1);
        self.history.push(tab);
        self.history_index += 1;
        self.set_tab(tab);
    }

    fn set_tab(&mut self, tab: Tab) {
        self.tab = tab;
        // These tabs read straight from the mouse, so refresh on entry.
        if tab == Tab::Info || tab == Tab::Buttons {
            self.refresh();
        }
    }

    fn go_back(&mut self) {
        if self.history_index > 0 {
            self.history_index -= 1;
            let tab = self.history[self.history_index];
            self.set_tab(tab);
        }
    }

    fn go_forward(&mut self) {
        if self.history_index + 1 < self.history.len() {
            self.history_index += 1;
            let tab = self.history[self.history_index];
            self.set_tab(tab);
        }
    }

    fn call<T>(&mut self, f: impl FnOnce(&Mouse) -> Result<T, String>) -> Option<T> {
        match &self.mouse {
            Some(m) => match f(m) {
                Ok(v) => Some(v),
                Err(e) => {
                    self.status = format!("Error: {e}");
                    None
                }
            },
            None => {
                self.status = "Connect the mouse first".to_string();
                None
            }
        }
    }

    fn refresh(&mut self) {
        if let Some(info) = self.call(MouseBackend::info) {
            self.dpi = info.dpi;
            self.active_dpi = info.active_dpi as usize;
            self.info = info;
        }
        if let Some(l) = self.call(MouseBackend::lighting) {
            // Do not overwrite the user's chosen colours here: refresh() runs
            // after reapply() on connect, so keep the saved preferences.
            self.lights = l;
        }
        if let Some(b) = self.call(MouseBackend::buttons) {
            self.buttons = b;
            for (i, v) in b.iter().take(11).enumerate() {
                self.button_functions[i] = function_index(*v);
            }
        }
        if self.mouse.is_some() {
            self.status = "Connected".to_string();
        }
        self.read_battery();
    }

    /// Battery is only available through the dongle; a failure (e.g. the wired
    /// mouse rejecting C0 0A) simply leaves it unknown without changing status.
    fn read_battery(&mut self) {
        self.last_battery_check = Instant::now();
        if let Some(m) = &self.mouse {
            self.battery = m.battery().ok();
        } else {
            self.battery = None;
        }
    }

    fn connect(&mut self) {
        match Mouse::connect(VID, &PIDS) {
            Ok(m) => {
                self.mouse = Some(m);
                self.status = "Connected".to_string();
                self.connect_error = None;
                self.show_error = false;
                self.last_battery_check = Instant::now();
                // Re-apply before refresh: refresh reads colours back from the
                // mouse and would otherwise clobber the stored preferences
                // with the factory values the firmware loads on replug.
                if self.reapply_on_connect {
                    self.reapply();
                    // The firmware needs a moment to settle after the macro
                    // writes; reading straight away yields zeroed replies.
                    std::thread::sleep(Duration::from_millis(200));
                }
                self.refresh();
            }
            Err(e) => {
                // Keep the header short; the full HID enumeration diagnostics
                // go into a popup opened with the Details button.
                self.status = "Connect failed".to_string();
                self.connect_error = Some(e);
                self.show_error = true;
            }
        }
    }

    /// Re-apply everything the firmware forgets on replug: lighting, the
    /// button->slot bindings for media keys, and any user button remaps. The
    /// macro contents themselves survive in the mouse's flash.
    fn reapply(&mut self) {
        let logo = match parse_hex_color(&self.logo) {
            Some(c) => c,
            None => return,
        };
        let bar = match parse_hex_color(&self.bar) {
            Some(c) => c,
            None => return,
        };
        // "Off" must send zero brightness and black: the firmware renders
        // white at any non-zero brightness in that mode.
        let (mode, br, logo, bar) = if self.mode == 0 {
            (0u8, 0u8, [0u8; 3], [0u8; 3])
        } else {
            (self.mode as u8, self.brightness, logo, bar)
        };
        let mb = self.media_buttons;
        let bindings = self.button_bindings;
        let ok = self
            .call(|m| {
                m.set_led(0x11, mode, br, &[logo])?;
                m.set_led(0x12, mode, br, &[bar])?;
                m.set_media((mb[0] + 1) as u8, MediaAction::PlayPause)?;
                m.set_media((mb[1] + 1) as u8, MediaAction::Next)?;
                m.set_media((mb[2] + 1) as u8, MediaAction::Prev)?;
                for (i, value) in bindings.iter().enumerate() {
                    if *value != 0xFF {
                        m.set_button((i + 1) as u8, *value, 0)?;
                    }
                }
                m.save(SaveFlags {
                    buttons: true,
                    ..Default::default()
                })
            })
            .is_some();
        if ok {
            self.status = "Settings re-applied after replug".to_string();
        }
    }

    fn apply_lighting(&mut self) {
        let logo = parse_hex_color(&self.logo);
        let bar = parse_hex_color(&self.bar);
        let (logo, bar) = match (logo, bar) {
            (Some(a), Some(b)) => (a, b),
            _ => {
                self.status = "Colours must be 6-digit hex (RRGGBB)".to_string();
                return;
            }
        };
        // "Off" must send zero brightness and black: the firmware renders
        // white at any non-zero brightness in that mode.
        let (mode, br, logo, bar) = if self.mode == 0 {
            (0u8, 0u8, [0u8; 3], [0u8; 3])
        } else {
            (self.mode as u8, self.brightness, logo, bar)
        };
        if self
            .call(|m| {
                m.set_led(0x11, mode, br, &[logo])?;
                m.set_led(0x12, mode, br, &[bar])?;
                // 40 60 commits the live lighting to device memory. Without
                // this the colours stay in RAM only and revert on replug,
                // unlike the Python test_no_awcc.py sequence that persists.
                m.save(SaveFlags {
                    profile: true,
                    lighting: true,
                    buttons: true,
                    macro_data: 10,
                    macro_name: 10,
                })
            })
            .is_some()
        {
            self.status = "Colours applied and saved to mouse".to_string();
        }
    }

    fn apply_dpi(&mut self, save: bool) {
        let vals = self.dpi;
        let level = self.active_dpi as u8;
        if self
            .call(|m| {
                m.set_dpi(level, vals)?;
                if save {
                    m.save(SaveFlags {
                        profile: true,
                        ..Default::default()
                    })?;
                }
                Ok(())
            })
            .is_some()
        {
            self.status = if save {
                "DPI applied and saved".to_string()
            } else {
                "DPI applied".to_string()
            };
        }
    }

    fn apply_button(&mut self) {
        let id = (self.selected_button + 1) as u8;
        let idx = self.button_functions[self.selected_button];
        let value = function_value(idx, self.macro_slot);
        let macro_data = if idx == 2 { self.macro_slot } else { 0 };
        if self
            .call(|m| {
                m.set_button(id, value, 0)?;
                m.save(SaveFlags {
                    buttons: true,
                    macro_data,
                    ..Default::default()
                })
            })
            .is_some()
        {
            self.button_bindings[self.selected_button] = value;
            self.status = format!("Button {} set to {}", id, FUNCTION_NAMES[idx]);
        }
    }

    fn record_macro(&mut self) {
        self.macro_preview = match parse_macro(&self.macro_text) {
            Ok(a) => a,
            Err(e) => {
                self.status = e;
                return;
            }
        };
        let actions = self.macro_preview.clone();
        let slot = self.macro_slot;
        let id = (self.selected_button + 1) as u8;
        if self
            .call(|m| {
                m.write_macro(slot, &actions)?;
                m.set_button(id, slot, 0)?;
                m.save(SaveFlags {
                    buttons: true,
                    macro_data: slot,
                    ..Default::default()
                })
            })
            .is_some()
        {
            self.button_bindings[self.selected_button] = slot;
            self.status = format!(
                "Macro written to slot {slot} and bound to button {id} ({} actions)",
                actions.len()
            );
        }
    }

    fn set_media(&mut self, button: u8, action: MediaAction) {
        if self.call(|m| m.set_media(button, action)).is_some() {
            self.status = format!("Button {} -> {}", button, action.name());
        }
    }
}

impl eframe::App for Sloppy610M {
    fn ui(&mut self, ui: &mut egui::Ui, _frame: &mut eframe::Frame) {
        ui.ctx().set_theme(self.theme.preference());

        // The native window is hidden during the first frame, so the automatic
        // theme sync can be missed. Re-assert it once the window is visible,
        // and whenever the theme changes, so the native title bar follows the
        // egui theme (winit maps SetTheme to the NSWindow appearance on macOS).
        // On Windows, SetTheme alone is ignored at startup, hence the extra
        // Win32 helper below.
        let dark = ui.ctx().theme() == egui::Theme::Dark;
        let sync_theme = self.theme_sync_frames > 0 || self.last_native_theme != Some(dark);
        if sync_theme {
            let system_theme = if dark {
                egui::SystemTheme::Dark
            } else {
                egui::SystemTheme::Light
            };
            ui.ctx()
                .send_viewport_cmd(egui::ViewportCommand::SetTheme(system_theme));
            #[cfg(windows)]
            apply_native_window_theme(_frame, dark);
            self.last_native_theme = Some(dark);
        }
        if self.theme_sync_frames > 0 {
            self.theme_sync_frames -= 1;
        }

        // Browser-style history shortcuts (Alt+Left / Alt+Right).
        let (back, forward) = ui.input(|i| {
            (
                i.modifiers.alt && i.key_pressed(egui::Key::ArrowLeft),
                i.modifiers.alt && i.key_pressed(egui::Key::ArrowRight),
            )
        });
        if back {
            self.go_back();
        }
        if forward {
            self.go_forward();
        }

        egui::Panel::top("header").show(ui, |ui| {
            ui.horizontal(|ui| {
                ui.heading("Sloppy610M");
                ui.separator();
                let can_back = self.history_index > 0;
                if ui
                    .add_enabled(can_back, egui::Button::new("←"))
                    .on_hover_text("Back (Alt+←)")
                    .clicked()
                {
                    self.go_back();
                }
                let can_forward = self.history_index + 1 < self.history.len();
                if ui
                    .add_enabled(can_forward, egui::Button::new("→"))
                    .on_hover_text("Forward (Alt+→)")
                    .clicked()
                {
                    self.go_forward();
                }
                ui.separator();
                let palette = if ui.ctx().theme() == egui::Theme::Dark {
                    FRAPPE
                } else {
                    LATTE
                };
                let dot = if self.mouse.is_some() {
                    palette.green
                } else {
                    palette.red
                };
                ui.label(egui::RichText::new("●").color(dot));
                ui.label(&self.status);
                if let Some(b) = self.battery {
                    let text = if b.connected {
                        format!("Battery {}%", b.level)
                    } else {
                        "Battery asleep/plugged in".to_string()
                    };
                    ui.label(text);
                }
                if self.connect_error.is_some() && ui.button("Details").clicked() {
                    self.show_error = true;
                }
                ui.with_layout(egui::Layout::right_to_left(egui::Align::Center), |ui| {
                    egui::ComboBox::from_label("Theme")
                        .selected_text(match self.theme {
                            ThemeChoice::System => "System",
                            ThemeChoice::Light => "Light",
                            ThemeChoice::Dark => "Dark",
                        })
                        .show_ui(ui, |ui| {
                            ui.selectable_value(&mut self.theme, ThemeChoice::System, "System");
                            ui.selectable_value(&mut self.theme, ThemeChoice::Light, "Light");
                            ui.selectable_value(&mut self.theme, ThemeChoice::Dark, "Dark");
                        });
                    if ui.button("Refresh").clicked() {
                        self.refresh();
                    }
                    if ui.button("Connect").clicked() {
                        self.connect();
                    }
                });
            });
        });

        // The nav panel is resizable and its scroll area fills the panel, so
        // it grows with the window instead of staying at a fixed width.
        egui::Panel::left("nav")
            .resizable(true)
            .default_size(190.0)
            .min_size(140.0)
            .show(ui, |ui| {
                egui::ScrollArea::vertical()
                    .auto_shrink([false, false])
                    .show(ui, |ui| {
                        for (tab, label, icon) in [
                            (Tab::Lighting, "Lighting", "◉"),
                            (Tab::Dpi, "DPI", "◎"),
                            (Tab::Buttons, "Buttons", "⌘"),
                            (Tab::Persistence, "Persistence", "◈"),
                            (Tab::Info, "Device info", "ⓘ"),
                            (Tab::About, "About", "?"),
                        ] {
                            let selected = self.tab == tab;
                            if ui
                                .selectable_label(selected, format!("{icon}  {label}"))
                                .clicked()
                            {
                                self.navigate(tab);
                            }
                        }
                    });
            });

        egui::CentralPanel::default().show(ui, |ui| {
            // Fill the panel on both axes so the content and its scroll bar
            // follow the window when it is resized.
            egui::ScrollArea::both()
                .auto_shrink([false, false])
                .show(ui, |ui| {
                    ui.heading(match self.tab {
                        Tab::Lighting => "Custom colours",
                        Tab::Dpi => "DPI settings",
                        Tab::Buttons => "Button actions & macros",
                        Tab::Persistence => "Persistence",
                        Tab::Info => "Device information",
                        Tab::About => "About Sloppy610M",
                    });
                    ui.add_space(8.0);
                    match self.tab {
                        Tab::Lighting => self.ui_lighting(ui),
                        Tab::Dpi => self.ui_dpi(ui),
                        Tab::Buttons => self.ui_buttons(ui),
                        Tab::Persistence => self.ui_persistence(ui),
                        Tab::Info => self.ui_info(ui),
                        Tab::About => self.ui_about(ui),
                    }
                });
        });

        // Periodic battery refresh (the mouse reports charge over the dongle).
        if self.last_battery_check.elapsed() >= Duration::from_secs(20) {
            self.read_battery();
        }

        if self.show_error {
            let mut open = true;
            let mut close_clicked = false;
            egui::Window::new("Connection error")
                .open(&mut open)
                .collapsible(false)
                .resizable(true)
                .min_width(480.0)
                .show(ui.ctx(), |ui| {
                    ui.label("Could not open the mouse's vendor HID interface. Full diagnostic:");
                    ui.add_space(6.0);
                    egui::ScrollArea::both().max_height(200.0).show(ui, |ui| {
                        if let Some(err) = &self.connect_error {
                            ui.label(err);
                        }
                    });
                    ui.add_space(6.0);
                    if ui.button("Close").clicked() {
                        close_clicked = true;
                    }
                });
            self.show_error = open && !close_clicked;
        }
    }

    fn save(&mut self, storage: &mut dyn eframe::Storage) {
        set_value(storage, "610m.theme", &self.theme.as_str().to_string());
        set_value(
            storage,
            "610m.config",
            &SavedConfig {
                logo: self.logo.clone(),
                bar: self.bar.clone(),
                brightness: self.brightness,
                mode: self.mode,
                media_buttons: self.media_buttons,
                reapply_on_connect: self.reapply_on_connect,
                button_bindings: self.button_bindings,
            },
        );
    }
}

impl Sloppy610M {
    fn ui_info(&mut self, ui: &mut egui::Ui) {
        egui::Grid::new("info").striped(true).show(ui, |ui| {
            let i = &self.info;
            ui.label("Firmware"); ui.label(&i.firmware); ui.end_row();
            ui.label("Product ID"); ui.label(format!("{:04X}", i.pid)); ui.end_row();
            ui.label("Profile"); ui.label(i.profile.to_string()); ui.end_row();
            ui.label("Report rate"); ui.label(i.report_rate.to_string()); ui.end_row();
            ui.label("LOD"); ui.label(i.lod.to_string()); ui.end_row();
            ui.label("Active DPI slot"); ui.label((i.active_dpi + 1).to_string()); ui.end_row();
            for (n, d) in i.dpi.iter().enumerate() {
                ui.label(format!("DPI slot {}", n + 1)); ui.label(d.to_string()); ui.end_row();
            }
            match self.battery {
                Some(b) => {
                    // A sleeping mouse drops the RF link and answers with zeroed
                    // data; don't present that as a 0% charge.
                    let text = if !b.connected {
                        "asleep/plugged in (RF link down)".to_string()
                    } else {
                        let mut t = format!("{}%", b.level);
                        if b.charging {
                            t.push_str("  (charging)");
                        }
                        if b.critical {
                            t.push_str("  (critical)");
                        }
                        t
                    };
                    ui.label("Battery"); ui.label(text); ui.end_row();
                }
                None => {
                    ui.label("Battery"); ui.label("not available"); ui.end_row();
                }
            }
        });
        if ui.button("Read from mouse").clicked() {
            self.refresh();
        }
    }

    fn ui_lighting(&mut self, ui: &mut egui::Ui) {
        ui.label("Two independent light points. Colours apply immediately and are saved to the mouse.");
        ui.label("Hex codes are six hexadecimal digits in RRGGBB order, e.g. FF0000 for red.");
        ui.add_space(6.0);

        egui::Grid::new("lights").show(ui, |ui| {
            ui.strong("Light point");
            ui.strong("Colour");
            ui.strong("Hex code (RRGGBB)");
            ui.end_row();

            ui.label("Alienware logo");
            let mut logo = parse_hex_color(&self.logo).unwrap_or([0, 0, 0]);
            if ui.color_edit_button_srgb(&mut logo).changed() {
                self.logo = hex_color(logo);
            }
            ui.add(
                egui::TextEdit::singleline(&mut self.logo)
                    .desired_width(120.0)
                    .hint_text("RRGGBB"),
            )
            .on_hover_text("Hexadecimal colour code: RRGGBB, e.g. FF0000");
            ui.end_row();

            ui.label("Top + bottom bars");
            let mut bar = parse_hex_color(&self.bar).unwrap_or([0, 0, 0]);
            if ui.color_edit_button_srgb(&mut bar).changed() {
                self.bar = hex_color(bar);
            }
            ui.add(
                egui::TextEdit::singleline(&mut self.bar)
                    .desired_width(120.0)
                    .hint_text("RRGGBB"),
            )
            .on_hover_text("Hexadecimal colour code: RRGGBB, e.g. FF0000");
            ui.end_row();
        });

        if self.mode != 0 {
            ui.add_space(6.0);
            ui.horizontal(|ui| {
                ui.label("Brightness");
                ui.add(egui::Slider::new(&mut self.brightness, 0..=100).suffix("%"));
            });
        }
        ui.horizontal(|ui| {
            ui.label("Effect");
            egui::ComboBox::from_id_salt("mode")
                .selected_text(MODES[self.mode])
                .show_ui(ui, |ui| {
                    for (i, name) in MODES.iter().enumerate() {
                        ui.selectable_value(&mut self.mode, i, *name);
                    }
                });
        });
        ui.add_space(8.0);
        if ui.button("Apply colours").clicked() {
            self.apply_lighting();
        }
        if ui.button("Read back").clicked() {
            if let Some(l) = self.call(MouseBackend::lighting) {
                self.lights = l;
                self.status = format!(
                    "Logo {}, bars {}",
                    hex_color(l[1].rgb),
                    hex_color(l[2].rgb)
                );
            }
        }
        ui.add_space(8.0);
        ui.label(format!(
            "Live state: logo {} (mode {}, brightness {}), bars {} (mode {}, brightness {})",
            hex_color(self.lights[1].rgb), self.lights[1].mode, self.lights[1].brightness,
            hex_color(self.lights[2].rgb), self.lights[2].mode, self.lights[2].brightness,
        ));
    }

    fn ui_dpi(&mut self, ui: &mut egui::Ui) {
        ui.label("DPI values are stored in the mouse and survive replugs.");
        ui.add_space(6.0);
        egui::Grid::new("dpi").show(ui, |ui| {
            for (i, d) in self.dpi.iter_mut().enumerate() {
                ui.label(format!("Slot {}", i + 1));
                ui.add(
                    egui::DragValue::new(d)
                        .range(100..=12000)
                        .speed(100)
                        .suffix(" DPI"),
                );
                ui.radio_value(&mut self.active_dpi, i, "Active");
                ui.end_row();
            }
        });
        ui.add_space(8.0);
        ui.horizontal(|ui| {
            if ui.button("Apply DPI").clicked() {
                self.apply_dpi(false);
            }
            if ui.button("Apply + save").clicked() {
                self.apply_dpi(true);
            }
        });
    }

    fn ui_buttons(&mut self, ui: &mut egui::Ui) {
        ui.label("Remap any button to a DPI function, or record a keystroke macro.");
        if ui.button("Read button map").clicked() {
            let _ = self.call(MouseBackend::buttons);
        }
        ui.add_space(6.0);

        egui::Grid::new("buttons").striped(true).show(ui, |ui| {
            ui.strong("Button"); ui.strong("Function"); ui.strong("Slot"); ui.strong("");
            ui.end_row();
            for i in REAL_BUTTONS {
                ui.label(BUTTON_NAMES[i]);
                // The selected index must live in App state, not in a local:
                // a local is rebuilt from the device every frame, so the
                // dropdown would snap back and never remember the choice.
                egui::ComboBox::from_id_salt(format!("fn{i}"))
                    .selected_text(FUNCTION_NAMES[self.button_functions[i]])
                    .show_ui(ui, |ui| {
                        for (n, name) in FUNCTION_NAMES.iter().enumerate().take(10) {
                            let item = ui.selectable_value(&mut self.button_functions[i], n, *name);
                            if n == 7 {
                                item.on_hover_text(
                                    "Only while the button is held down it switches to \
                                     DPI slot 1. Release to return to your current DPI.",
                                );
                            }
                        }
                    });
                ui.add(egui::DragValue::new(&mut self.macro_slot).range(1..=10));
                if ui.button("Set").clicked() {
                    self.selected_button = i;
                    self.apply_button();
                }
                ui.end_row();
            }
        });
        ui.add_space(4.0);
        ui.label("Sniper switches to DPI slot 1 only while the button is held down; releasing returns to your current DPI.");

        ui.add_space(12.0);
        ui.strong("Macro recorder");
        ui.horizontal(|ui| {
            ui.label("Target button");
            egui::ComboBox::from_id_salt("target")
                .selected_text(BUTTON_NAMES[self.selected_button])
                .show_ui(ui, |ui| {
                    for i in REAL_BUTTONS {
                        ui.selectable_value(&mut self.selected_button, i, BUTTON_NAMES[i]);
                    }
                });
            ui.label("Slot");
            ui.add(egui::DragValue::new(&mut self.macro_slot).range(1..=10));
        });
        ui.label("Keys: e.g. a, hello, ctrl+a, win+r, delay:100");
        ui.text_edit_singleline(&mut self.macro_text);
        if let Ok(a) = parse_macro(&self.macro_text) {
            self.macro_preview = a;
        }
        ui.label(format!("{} actions", self.macro_preview.len()));
        if ui.button("Record macro & bind to button").clicked() {
            self.record_macro();
        }
        ui.add_space(12.0);
        ui.strong("Media controls");
        ui.label("Bind a button to play/pause, next or previous track. Uses macro slots 8–10.");
        for (i, (name, action)) in [
            ("Play/Pause", MediaAction::PlayPause),
            ("Next track", MediaAction::Next),
            ("Previous track", MediaAction::Prev),
        ]
        .into_iter()
        .enumerate()
        {
            ui.horizontal(|ui| {
                ui.label(name);
                egui::ComboBox::from_id_salt(format!("media{i}"))
                    .selected_text(BUTTON_NAMES[self.media_buttons[i]])
                    .show_ui(ui, |ui| {
                        for n in REAL_BUTTONS {
                            ui.selectable_value(&mut self.media_buttons[i], n, BUTTON_NAMES[n]);
                        }
                    });
                if ui.button("Set").clicked() {
                    self.set_media((self.media_buttons[i] + 1) as u8, action);
                }
            });
        }
        ui.add_space(6.0);
        ui.label("Settings saved here are stored in the mouse.");
    }

    fn ui_persistence(&mut self, ui: &mut egui::Ui) {
        ui.label("Settings are saved to the mouse itself, so they stay after you unplug it.");
        ui.add_space(8.0);
        ui.checkbox(
            &mut self.reapply_on_connect,
            "Re-apply saved settings when connecting",
        );
        ui.label("The app can also re-send your saved colours and button bindings each time you connect.");
        ui.add_space(6.0);
        if ui.button("Reapply now").clicked() {
            self.reapply();
        }
    }

    fn ui_about(&mut self, ui: &mut egui::Ui) {
        ui.label("Sloppy610M — direct HID control of the Alienware 610M mouse, without Alienware Command Center.");
        ui.label(format!("Version {APP_VERSION}"));
        ui.add_space(6.0);
        ui.label("Protocol: 65-byte vendor HID reports (page 0xFF00, usage 1).");
        ui.label("• Lighting: subcommands 0x10 (all), 0x11 (logo), 0x12 (bars)");
        ui.label("• Buttons: 0x1A; macros: pages 0x20–0x29");
        ui.label("• DPI/profile: 0x06 / 0x60 — persisted in the mouse");
        ui.label("• Lighting and buttons persist in the mouse (once AWCC is gone)");
        ui.add_space(6.0);
        ui.hyperlink_to(
            "github.com/aerograss/Sloppy610M",
            "https://github.com/aerograss/Sloppy610M",
        );
        ui.label("Backend abstraction is in place for macOS and Linux support.");
        ui.label("Theme: Catppuccin Latte (light) / Frappé (dark) with an Alienware green accent.");
        ui.label("Use ← / → (or Alt+← / Alt+→) to move through the tabs like browser history.");
        ui.label("Free software licensed under MIT — see the LICENSE file.");
    }
}

fn main() -> eframe::Result<()> {
    let title = format!("Sloppy610M {APP_VERSION}");
    let options = eframe::NativeOptions {
        viewport: egui::ViewportBuilder::default()
            .with_title(title.clone())
            .with_inner_size([820.0, 620.0])
            .with_min_inner_size([640.0, 420.0]),
        ..Default::default()
    };
    eframe::run_native(
        &title,
        options,
        Box::new(|cc| Ok(Box::new(Sloppy610M::new(cc)))),
    )
}
