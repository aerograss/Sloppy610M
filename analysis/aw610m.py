"""Talk to an Alienware 610M (VID 0461 / PID 4E9D) over raw HID, without AWCC.

Protocol recovered from AWCC's Gregor/Snow/Tyrion 610M communication plugin:
  - vendor HID interface: UsagePage 0xFF00, Usage 1, 65-byte output/input reports
  - WriteFile() an output report: [reportId=0, cmd, subcmd, length, payload...]
  - read back a 65-byte input report; AWCC matches on report[1]==cmd, report[2]==subcmd
  - report[6] == 250 means the device returned an error
"""
import ctypes, ctypes.wintypes as w, sys, argparse, time

kernel32 = ctypes.WinDLL('kernel32', use_last_error=True)
setupapi = ctypes.WinDLL('setupapi', use_last_error=True)
hid = ctypes.WinDLL('hid', use_last_error=True)

GUID = ctypes.c_ubyte * 16
INVALID_HANDLE = ctypes.c_void_p(-1).value

class SP_DEVICE_INTERFACE_DATA(ctypes.Structure):
    _fields_ = [('cbSize', w.DWORD), ('InterfaceClassGuid', GUID),
                ('Flags', w.DWORD), ('Reserved', ctypes.c_size_t)]

class HIDD_ATTRIBUTES(ctypes.Structure):
    _fields_ = [('Size', w.DWORD), ('VendorID', w.WORD), ('ProductID', w.WORD),
                ('VersionNumber', w.WORD)]

class HIDP_CAPS(ctypes.Structure):
    _fields_ = [('Usage', w.WORD), ('UsagePage', w.WORD),
                ('InputReportByteLength', w.WORD), ('OutputReportByteLength', w.WORD),
                ('FeatureReportByteLength', w.WORD), ('Reserved', w.WORD * 17),
                ('NumberLinkCollectionNodes', w.WORD), ('NumberInputButtonCaps', w.WORD),
                ('NumberInputValueCaps', w.WORD), ('NumberInputDataIndices', w.WORD),
                ('NumberOutputButtonCaps', w.WORD), ('NumberOutputValueCaps', w.WORD),
                ('NumberOutputDataIndices', w.WORD), ('NumberFeatureButtonCaps', w.WORD),
                ('NumberFeatureValueCaps', w.WORD), ('NumberFeatureDataIndices', w.WORD)]

class OVERLAPPED(ctypes.Structure):
    _fields_ = [('Internal', ctypes.c_size_t), ('InternalHigh', ctypes.c_size_t),
                ('Offset', w.DWORD), ('OffsetHigh', w.DWORD), ('hEvent', w.HANDLE)]

kernel32.CreateFileW.argtypes = [w.LPCWSTR, w.DWORD, w.DWORD, ctypes.c_void_p, w.DWORD, w.DWORD, ctypes.c_void_p]
kernel32.CreateFileW.restype = ctypes.c_void_p
kernel32.WriteFile.argtypes = [ctypes.c_void_p, ctypes.c_void_p, w.DWORD, ctypes.POINTER(w.DWORD), ctypes.c_void_p]
kernel32.ReadFile.argtypes = [ctypes.c_void_p, ctypes.c_void_p, w.DWORD, ctypes.POINTER(w.DWORD), ctypes.POINTER(OVERLAPPED)]
kernel32.CreateEventW.argtypes = [ctypes.c_void_p, w.BOOL, w.BOOL, w.LPCWSTR]
kernel32.CreateEventW.restype = ctypes.c_void_p
kernel32.WaitForSingleObject.argtypes = [ctypes.c_void_p, w.DWORD]
kernel32.GetOverlappedResult.argtypes = [ctypes.c_void_p, ctypes.POINTER(OVERLAPPED), ctypes.POINTER(w.DWORD), w.BOOL]
kernel32.CancelIoEx.argtypes = [ctypes.c_void_p, ctypes.POINTER(OVERLAPPED)]
setupapi.SetupDiGetClassDevsW.argtypes = [ctypes.POINTER(GUID), w.LPCWSTR, w.HWND, w.DWORD]
setupapi.SetupDiDestroyDeviceInfoList.argtypes = [ctypes.c_void_p]
setupapi.SetupDiGetClassDevsW.restype = ctypes.c_void_p
setupapi.SetupDiEnumDeviceInterfaces.argtypes = [ctypes.c_void_p, ctypes.c_void_p, ctypes.POINTER(GUID), w.DWORD, ctypes.POINTER(SP_DEVICE_INTERFACE_DATA)]
setupapi.SetupDiGetDeviceInterfaceDetailW.argtypes = [ctypes.c_void_p, ctypes.POINTER(SP_DEVICE_INTERFACE_DATA), ctypes.c_void_p, w.DWORD, ctypes.POINTER(w.DWORD), ctypes.c_void_p]
hid.HidD_GetHidGuid.argtypes = [ctypes.POINTER(GUID)]
hid.HidD_GetAttributes.argtypes = [ctypes.c_void_p, ctypes.POINTER(HIDD_ATTRIBUTES)]
hid.HidD_GetAttributes.restype = w.BOOL
hid.HidD_GetPreparsedData.argtypes = [ctypes.c_void_p, ctypes.POINTER(ctypes.c_void_p)]
hid.HidD_GetPreparsedData.restype = w.BOOL
hid.HidP_GetCaps.argtypes = [ctypes.c_void_p, ctypes.POINTER(HIDP_CAPS)]
hid.HidP_GetCaps.restype = ctypes.c_int

ERROR_IO_PENDING = 997
WAIT_OBJECT_0 = 0

def find_device(vid, pid):
    guid = GUID(); hid.HidD_GetHidGuid(ctypes.byref(guid))
    h = setupapi.SetupDiGetClassDevsW(ctypes.byref(guid), None, None, 0x12)
    if h == INVALID_HANDLE:
        raise RuntimeError('HID enumeration failed')
    try:
        i = 0
        while True:
            iface = SP_DEVICE_INTERFACE_DATA(); iface.cbSize = ctypes.sizeof(iface)
            if not setupapi.SetupDiEnumDeviceInterfaces(h, None, ctypes.byref(guid), i, ctypes.byref(iface)):
                break
            i += 1
            need = w.DWORD()
            setupapi.SetupDiGetDeviceInterfaceDetailW(h, ctypes.byref(iface), None, 0, ctypes.byref(need), None)
            buf = ctypes.create_string_buffer(need.value)
            detail = ctypes.cast(buf, ctypes.POINTER(SP_DEVICE_INTERFACE_DATA)).contents
            detail.cbSize = 8 if ctypes.sizeof(ctypes.c_void_p) == 8 else 5
            if not setupapi.SetupDiGetDeviceInterfaceDetailW(h, ctypes.byref(iface), buf, need.value, None, None):
                continue
            nchars = max(1, (need.value - 4) // 2)
            wbuf = ctypes.cast(ctypes.byref(buf, 4), ctypes.POINTER(w.WCHAR * nchars)).contents
            path = ''.join(ch for ch in wbuf if ch != '\x00')
            handle = kernel32.CreateFileW(path, 0xC0000000, 3, None, 3, 0, None)
            if handle == INVALID_HANDLE:
                continue
            try:
                attrs = HIDD_ATTRIBUTES(); attrs.Size = ctypes.sizeof(attrs)
                if not hid.HidD_GetAttributes(handle, ctypes.byref(attrs)):
                    continue
                if (attrs.VendorID, attrs.ProductID) != (vid, pid):
                    if '--debug' in sys.argv:
                        print('skip %04X:%04X' % (attrs.VendorID, attrs.ProductID))
                    continue
                ppd = ctypes.c_void_p(); caps = HIDP_CAPS()
                if not hid.HidD_GetPreparsedData(handle, ctypes.byref(ppd)):
                    if '--debug' in sys.argv:
                        print('preparsed failed')
                    continue
                hid.HidP_GetCaps(ppd, ctypes.byref(caps))
                hid.HidD_FreePreparsedData(ppd)
                if '--debug' in sys.argv:
                    print('candidate %s caps=%04X/%04X in=%d out=%d' %
                          (path, caps.UsagePage, caps.Usage, caps.InputReportByteLength,
                           caps.OutputReportByteLength))
                if (caps.UsagePage, caps.Usage, caps.OutputReportByteLength) == (0xFF00, 1, 65):
                    return path
            finally:
                kernel32.CloseHandle(handle)
    finally:
        setupapi.SetupDiDestroyDeviceInfoList(h)
    raise RuntimeError('No matching vendor HID interface for VID=%04X PID=%04X' % (vid, pid))

class Mouse:
    def __init__(self, vid=0x0461, pid=0x4E9D):
        self.vid, self.pid = vid, pid
        self.path = find_device(vid, pid)
        self.w = kernel32.CreateFileW(self.path, 0xC0000000, 3, None, 3, 0, None)
        self.r = kernel32.CreateFileW(self.path, 0xC0000000, 3, None, 3, 0x40000000, None)
        if self.w == INVALID_HANDLE or self.r == INVALID_HANDLE:
            raise RuntimeError('Could not open HID device')

    def close(self):
        for h in (self.w, self.r):
            if h != INVALID_HANDLE:
                kernel32.CloseHandle(h)

    def _read_overlapped(self, timeout=500):
        buf = ctypes.create_string_buffer(65)
        ov = OVERLAPPED()
        ov.hEvent = kernel32.CreateEventW(None, 1, 0, None)
        try:
            read = w.DWORD(0)
            ok = kernel32.ReadFile(self.r, buf, 65, ctypes.byref(read), ctypes.byref(ov))
            if not ok and ctypes.get_last_error() != ERROR_IO_PENDING:
                return None
            if not ok:
                if kernel32.WaitForSingleObject(ov.hEvent, timeout) != WAIT_OBJECT_0:
                    kernel32.CancelIoEx(self.r, ctypes.byref(ov))
                    return None
            if not kernel32.GetOverlappedResult(self.r, ctypes.byref(ov), ctypes.byref(read), 0):
                return None
            if read.value < 65:
                return None
            return bytearray(buf.raw[:65])
        finally:
            kernel32.CloseHandle(ov.hEvent)

    def send(self, command, subcommand, length, payload, want_reply=True):
        packet = bytearray(65)
        packet[0] = 0                 # report ID
        packet[1] = command
        packet[2] = subcommand
        packet[3] = length
        packet[4:4+len(payload)] = payload
        written = w.DWORD(0)
        cbuf = (ctypes.c_ubyte * 65).from_buffer(packet)
        if not kernel32.WriteFile(self.w, cbuf, 65, ctypes.byref(written), None) or written.value != 65:
            raise RuntimeError('WriteFile failed: %d' % ctypes.get_last_error())
        if not want_reply:
            return packet
        for _ in range(8):
            time.sleep(0.007)
            reply = self._read_overlapped(500)
            if reply is None:
                continue
            if reply[1] == command and reply[2] == subcommand:
                return reply
        raise RuntimeError('No matching reply for cmd=%02X/%02X' % (command, subcommand))

    def get_buttons(self):
        # C0 02: reply[5..34] holds 30 bytes, one per button:
        #   0xFF = default, 0 = disabled, 41 = macro (value = slot 1..10),
        #   64 = redefined key, 65 = profile, 66/67 = DPI up/down, 68 = sniper.
        r = self.send(0xC0, 0x02, 0, [0])
        names = ['left', 'right', 'wheel', 'side1', 'side2',
                 'extra1', 'extra2', 'extra3', 'dpi_up', 'dpi_down', 'fn1']
        funcs = {0: 'disabled', 41: 'macro', 64: 'key', 65: 'profile',
                 66: 'dpi_up', 67: 'dpi_down', 68: 'sniper', 69: 'fn1',
                 70: 'fn2', 255: 'default'}
        out = []
        for i, v in enumerate(r[5:35], 1):
            out.append((i, names[i-1] if i < len(names) else '?%d' % i,
                        v, funcs.get(v, 'slot%d' % v if 1 <= v <= 10 else '%02X' % v)))
        return out, bytes(r)

    def get_lighting(self):
        # C0 01: three 12-byte records starting at byte 5:
        #   [mode, brightness, light, r, g, b, ...]
        # Record 0 is the combined/all zone; records 1 and 2 are the
        # logo (0x11) and bottom/side (0x12) zones.
        r = self.send(0xC0, 0x01, 0, [0])
        zones = []
        for off in (5, 17, 29):
            zones.append({'mode': r[off], 'brightness': r[off+1],
                          'light': r[off+2],
                          'rgb': '#%02X%02X%02X' % (r[off+3], r[off+4], r[off+5])})
        return zones, bytes(r)

    def info(self):
        # C0 00, magic 18 25 51 32
        r = self.send(0xC0, 0x00, 4, [0, 24, 37, 81, 50])
        fields = {
            'fw': '.'.join(str(x) for x in r[5:9]),
            'product_id': '%02X %02X' % (r[9], r[10]),
            'profile': r[11], 'report_rate': r[12], 'sensor_snap': r[13],
            'current_dpi_level': r[14],
            'dpi_levels': [r[15+i]*100 for i in range(5)],
            'lod': r[20],
        }
        return fields, bytes(r)

    def set_dpi(self, level, dpi_values):
        # 40 06, length 7, payload 00 level 01 d1 d2 d3 d4 d5 (DPI/100)
        vals = [int(round(d/100.0)) & 0xFF for d in dpi_values]
        return self.send(0x40, 0x06, 7, [0, level, 1] + vals)

    def set_profile(self, profile):
        return self.send(0x40, 0x03, 1, [0, profile])

    def set_report_rate(self, rate):
        return self.send(0x40, 0x04, 1, [0, rate])

    def set_lod(self, lod):
        return self.send(0x40, 0x07, 1, [0, lod])

    # HID usage IDs used by the mouse's macro engine (AWCC's VK->HID table).
    KEY_CODES = {
        'a': 4, 'b': 5, 'c': 6, 'd': 7, 'e': 8, 'f': 9, 'g': 10, 'h': 11,
        'i': 12, 'j': 13, 'k': 14, 'l': 15, 'm': 16, 'n': 17, 'o': 18,
        'p': 19, 'q': 20, 'r': 21, 's': 22, 't': 23, 'u': 24, 'v': 25,
        'w': 26, 'x': 27, 'y': 28, 'z': 29,
        '1': 30, '2': 31, '3': 32, '4': 33, '5': 34,
        '6': 35, '7': 36, '8': 37, '9': 38, '0': 39,
        'enter': 40, 'esc': 41, 'backspace': 42, 'tab': 43, 'space': 44,
        '-': 45, '=': 46, '[': 47, ']': 48, '\\': 49, ';': 51,
        "'": 52, '`': 53, ',': 54, '.': 55, '/': 56,
        'f1': 58, 'f2': 59, 'f3': 60, 'f4': 61, 'f5': 62, 'f6': 63,
        'f7': 64, 'f8': 65, 'f9': 66, 'f10': 67, 'f11': 68, 'f12': 69,
        'ctrl': 224, 'shift': 225, 'alt': 226, 'win': 227,
        'rctrl': 228, 'rshift': 229, 'ralt': 230, 'rwin': 231,
    }
    MOD_BITS = {'lctrl': 1, 'lshift': 2, 'lalt': 4, 'lwin': 8,
                'rctrl': 0x10, 'rshift': 0x20, 'ralt': 0x40, 'rwin': 0x80,
                'ctrl': 1, 'shift': 2, 'alt': 4, 'win': 8}

    def write_macro(self, slot, actions):
        # Write a macro into slot 1..10. Each action is 6 bytes:
        #   [type, modifiers, key1, key2, delayLo, delayHi]
        # type 1 = keyboard. Pages go to subcommand 0x20 + slot - 1.
        count = len(actions)
        size = count * 6
        header = [count, 0, size & 0xFF, (size >> 8) & 0xFF,
                  (size >> 16) & 0xFF, (size >> 24) & 0xFF]
        flat = header + [b for a in actions for b in a]
        flat += [0] * (600 - len(flat))   # up to 10 pages of 10 actions
        replies = []
        for page in range(10):
            chunk = flat[page*60:(page+1)*60]
            if not any(chunk):
                break
            replies.append(self.send(0x40, 0x20 + slot - 1, 60, [page] + chunk))
        return replies

    def set_button(self, button, function, repeat=0, key_type=0, key1=0, key2=0):
        # 40 1A: [0, buttonId, function, 0, repeat, keyType, key1, key2]
        # buttonId: 1=left 2=right 3=wheel 4/5=side 6/7/8=extra 9=dpi_up 10=dpi_down
        # function: 0=disabled 41=macro(slot) 64=redefined key 65=profile
        #           66/67=dpi up/down 68=sniper 255=default
        return self.send(0x40, 0x1A, 7, [0, button, function, 0,
                                        repeat, key_type, key1, key2])

    def save_buttons(self, slot=0):
        # 40 60 with the "buttons defined" flag; slot is the macro slot used.
        return self.send(0x40, 0x60, 7, [0, self.pid & 0xFF, self.pid >> 8,
                                        0, 0, 1, slot, slot])

    def save_profile(self, profile_function=True, lighting_function=False,
                     button_define_function=False, macro_key_data=0, macro_key_name=0):
        # 40 60: commit settings to device memory.
        # Payload flags (byte 7..11) select what to persist:
        #   [0, pidLo, pidHi, profile, lighting, buttons, macroData, macroName]
        return self.send(0x40, 0x60, 7,
                         [0, self.pid & 0xFF, self.pid >> 8,
                          int(profile_function), int(lighting_function),
                          int(button_define_function), macro_key_data, macro_key_name])

    def set_led(self, mode, brightness, light=0, colors=(), zone=0x10, save=False):
        # 40 <zone> length=12, payload: 00 mode brightness lightID r1g1b1 r2g2b2 r3g3b3
        # byte 7 is the light ID (0 = "Mouse Light", 1 = "Mouse Logo" on the 610M).
        # AWCC mistakenly sends tempo there and always uses 0, which is why it can
        # only control one zone. Subcommand 0x10 is the generic AlienFX APIv7
        # "control" command; 0x11/0x12 are additional per-zone commands on this FW.
        # Brightness on the wire is 0..35 (AWCC computes 35 * ui_brightness / 100).
        # Modes: 0 off, 1 color, 2 breathing, 3 morph (2 colors), 4 spectrum,
        # 5 pulse, 6 color wave, 7 default blue.
        cols = []
        for c in colors[:3]:
            c = c & 0xFFFFFF
            cols += [(c >> 16) & 0xFF, (c >> 8) & 0xFF, c & 0xFF]
        cols += [0] * (9 - len(cols))
        r = self.send(0x40, zone, 12, [0, mode, brightness, light] + cols)
        if save and r[6] != 0xFA:
            self.save_profile(profile_function=False, lighting_function=True)
        return r

def parse_macro(spec, mouse):
    """Turn 'a ctrl+v enter delay:100' into 6-byte macro actions."""
    actions = []
    toks = []
    for tok in spec.split():
        if tok.startswith('delay:') or '+' in tok or tok.lower() in mouse.KEY_CODES \
           or tok.lower() in mouse.MOD_BITS:
            toks.append(tok)
        else:
            toks.extend(tok)   # e.g. "hello" -> h e l l o
    for tok in toks:
        if tok.startswith('delay:'):
            ms = int(tok.split(':', 1)[1])
            actions.append([1, 0, 0, 0, ms & 0xFF, (ms >> 8) & 0xFF])
            continue
        mods = []          # modifiers pressed for this chord
        keys = []
        for part in tok.split('+'):
            p = part.lower()
            if p in mouse.MOD_BITS:
                mods.append(mouse.MOD_BITS[p])
            elif p in mouse.KEY_CODES:
                keys.append(mouse.KEY_CODES[p])
            else:
                raise ValueError('unknown key %r' % part)
        # The firmware applies modifier bits carried on the key action itself;
        # separate modifier-only actions are reinterpreted as plain key presses.
        mask = 0
        for bit in mods:
            mask |= bit
        for code in keys:
            actions.append([1, mask, code, 0, 0, 0])
            actions.append([1, mask, 0, 0, 0, 0])
        if mods:
            actions.append([1, 0, 0, 0, 0, 0])   # release modifiers
    actions.append([1, 0, 0, 0, 0, 0])   # end
    return actions


def hexdump(b):
    return ' '.join('%02X' % x for x in b)

def main():
    ap = argparse.ArgumentParser(description=__doc__)
    ap.add_argument('--vid', type=lambda s: int(s, 16), default=0x0461)
    ap.add_argument('--pid', type=lambda s: int(s, 16), default=0x4E9D)
    ap.add_argument('--debug', action='store_true')
    sub = ap.add_subparsers(dest='action', required=True)
    sub.add_parser('info', help='read current mouse settings')
    p = sub.add_parser('dpi', help='set DPI slots (actual DPI values)')
    p.add_argument('level', type=int, help='active slot 0-4')
    p.add_argument('values', type=int, nargs=5, help='DPI for slots 1-5')
    p.add_argument('--save', action='store_true', help='commit to mouse memory')
    sub.add_parser('save', help='commit current settings to mouse memory')
    p = sub.add_parser('led', help='set LED animation / colours')
    p.add_argument('mode', type=int, help='0=off 1=color 2=breathing 3=morph 4=spectrum 5=pulse 6=wave 7=blue')
    p.add_argument('brightness', type=int, help='0..35 (wire value)')
    p.add_argument('light', type=int, help='light ID: 0=Mouse Light, 1=Mouse Logo')
    p.add_argument('colors', nargs='*', help='1-3 RGB hex colours, e.g. FF0000 0000FF')
    p.add_argument('--zone', type=lambda s: int(s, 16), default=0x10,
                   help='LED subcommand (default 10; 11/12 = extra zones)')
    p.add_argument('--save', action='store_true', help='persist lighting settings')
    p = sub.add_parser('color', help='set a static colour (shorthand for "led 1 35 0 RRGGBB")')
    p.add_argument('color', help='RGB hex colour, e.g. FF0000')
    p.add_argument('--brightness', type=int, default=35, help='0..100 on the wire (100 = full)')
    p.add_argument('--light', type=int, default=0, help='light ID (ignored by this firmware)')
    p.add_argument('--zone', type=lambda s: int(s, 16), default=0x10)
    p.add_argument('--save', action='store_true')
    p = sub.add_parser('lights', help='set logo and bar colours at once')
    p.add_argument('logo', help='logo colour (RRGGBB), zone 0x11')
    p.add_argument('bar', help='top+bottom bar colour (RRGGBB), zone 0x12')
    p.add_argument('--brightness', type=int, default=35, help='0..100 on the wire (100 = full)')
    p.add_argument('--save', action='store_true', help='try to persist to mouse memory (see README)')
    sub.add_parser('lighting', help='read back LED zone state')
    sub.add_parser('buttons', help='read back the button/function map (C0 02)')
    p = sub.add_parser('button', help='remap a button')
    p.add_argument('id', type=int, help='1=left 2=right 3=wheel 4/5=side 9/10=dpi up/down')
    p.add_argument('function', type=lambda s: int(s, 0),
                   help='0=disabled 41=macro 64=key 65=profile 66/67=dpi 68=sniper 255=default')
    p.add_argument('--repeat', type=int, default=0)
    p.add_argument('--type', type=int, default=0, help='redefined key type')
    p.add_argument('--key1', type=lambda s: int(s, 0), default=0)
    p.add_argument('--key2', type=lambda s: int(s, 0), default=0)
    p.add_argument('--save', action='store_true')
    p = sub.add_parser('macro', help='record a keystroke macro onto a button')
    p.add_argument('button', type=int, help='button ID (4/5=side, 9/10=dpi)')
    p.add_argument('keys', nargs='+', help='keys, e.g. a  or  ctrl+a enter')
    p.add_argument('--slot', type=int, default=1, help='macro slot 1..10')
    p.add_argument('--repeat', type=int, default=0, help='0=once 224=while held 225=toggle')
    p.add_argument('--save', action='store_true')
    p = sub.add_parser('raw', help='send a custom 65-byte report')
    p.add_argument('hex', help='hex bytes, starting with report ID')
    args = ap.parse_args()

    m = Mouse(args.vid, args.pid)
    try:
        print('Device path:', m.path)
        if args.action == 'info':
            fields, raw = m.info()
            for k, v in fields.items():
                print('%-20s %s' % (k, v))
            print('raw reply:', hexdump(raw))
        elif args.action == 'dpi':
            m.set_dpi(args.level, args.values)
            if args.save:
                m.save_profile(True)
                print('saved to device memory')
            print('DPI command sent; reading back...')
            fields, raw = m.info()
            print('dpi_levels:', fields['dpi_levels'], 'active:', fields['current_dpi_level'])
            print('raw reply:', hexdump(raw))
        elif args.action == 'save':
            r = m.save_profile(True)
            print('save reply:', hexdump(r))
        elif args.action in ('led', 'color'):
            if args.action == 'color':
                mode, brightness, light, colors = 1, args.brightness, args.light, [args.color]
            else:
                mode, brightness, light, colors = args.mode, args.brightness, args.light, args.colors
            cols = [int(c.replace('#', ''), 16) for c in colors]
            print('sending: mode=%d brightness=%d light=%d zone=%02X colors=%s' %
                  (mode, brightness, light, args.zone,
                   ' '.join('%06X' % c for c in cols)))
            r = m.set_led(mode, brightness, light, cols, args.zone, args.save)
            print('reply:', hexdump(r))
        elif args.action == 'lights':
            for zone, hx in ((0x11, args.logo), (0x12, args.bar)):
                c = int(hx.replace('#', ''), 16)
                r = m.set_led(1, args.brightness, 0, [c], zone, False)
                print('zone %02X -> %s' % (zone, 'error %d' % r[7] if r[6] == 0xFA else 'OK'))
            if args.save:
                m.save_profile(profile_function=False, lighting_function=True)
                print('save command sent (V7 firmware does not retain lighting)')
        elif args.action == 'lighting':
            zones, raw = m.get_lighting()
            for i, z in enumerate(zones):
                print('zone %d: mode=%d brightness=%d light=%d color=%s' %
                      (i, z['mode'], z['brightness'], z['light'], z['rgb']))
            print('raw reply:', hexdump(raw))
        elif args.action == 'buttons':
            rows, raw = m.get_buttons()
            for idx, name, val, desc in rows:
                if val:
                    print('%2d %-9s %02X %s' % (idx, name, val, desc))
            print('raw reply:', hexdump(raw))
        elif args.action == 'button':
            r = m.set_button(args.id, args.function, args.repeat, args.type,
                             args.key1, args.key2)
            print('set button %d -> %d: %s' %
                  (args.id, args.function,
                   'error %d' % r[7] if r[6] == 0xFA else 'OK'))
            if args.save:
                r = m.save_buttons()
                print('save: %s' % ('error %d' % r[7] if r[6] == 0xFA else 'OK'))
        elif args.action == 'macro':
            actions = parse_macro(' '.join(args.keys), m)
            pages = m.write_macro(args.slot, actions)
            print('wrote %d actions into slot %d (%d page(s))' %
                  (len(actions), args.slot, len(pages)))
            r = m.set_button(args.button, args.slot, args.repeat)
            print('bind button %d -> slot %d: %s' %
                  (args.button, args.slot,
                   'error %d' % r[7] if r[6] == 0xFA else 'OK'))
            if args.save:
                r = m.save_buttons(args.slot)
                print('save: %s' % ('error %d' % r[7] if r[6] == 0xFA else 'OK'))
        elif args.action == 'raw':
            data = bytearray(bytes.fromhex(args.hex.replace(' ', '')))
            if len(data) > 65:
                raise ValueError('too long')
            pkt = bytearray(65); pkt[:len(data)] = data
            written = w.DWORD(0)
            cbuf = (ctypes.c_ubyte * 65).from_buffer(pkt)
            kernel32.WriteFile(m.w, cbuf, 65, ctypes.byref(written), None)
            print('sent:', hexdump(pkt))
    finally:
        m.close()

if __name__ == '__main__':
    main()
