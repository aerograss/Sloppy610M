import ctypes, ctypes.wintypes as w, sys

kernel32 = ctypes.WinDLL('kernel32', use_last_error=True)
setupapi = ctypes.WinDLL('setupapi', use_last_error=True)
hid = ctypes.WinDLL('hid', use_last_error=True)

GUID = ctypes.c_ubyte * 16
INVALID = ctypes.c_void_p(-1).value

class SP_DEVICE_INTERFACE_DATA(ctypes.Structure):
    _fields_ = [('cbSize', w.DWORD), ('InterfaceClassGuid', GUID),
                ('Flags', w.DWORD), ('Reserved', ctypes.c_size_t)]

class SP_DEVICE_INTERFACE_DETAIL_DATA_W(ctypes.Structure):
    _fields_ = [('cbSize', w.DWORD), ('DevicePath', w.WCHAR * 1)]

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

setupapi.SetupDiGetClassDevsW.argtypes = [ctypes.POINTER(GUID), w.LPCWSTR, w.HWND, w.DWORD]
setupapi.SetupDiGetClassDevsW.restype = ctypes.c_void_p
setupapi.SetupDiEnumDeviceInterfaces.argtypes = [ctypes.c_void_p, ctypes.c_void_p,
    ctypes.POINTER(GUID), w.DWORD, ctypes.POINTER(SP_DEVICE_INTERFACE_DATA)]
setupapi.SetupDiEnumDeviceInterfaces.restype = w.BOOL
setupapi.SetupDiGetDeviceInterfaceDetailW.argtypes = [ctypes.c_void_p,
    ctypes.POINTER(SP_DEVICE_INTERFACE_DATA), ctypes.c_void_p, w.DWORD,
    ctypes.POINTER(w.DWORD), ctypes.c_void_p]
setupapi.SetupDiGetDeviceInterfaceDetailW.restype = w.BOOL

kernel32.CreateFileW.argtypes = [w.LPCWSTR, w.DWORD, w.DWORD, ctypes.c_void_p, w.DWORD,
    w.DWORD, ctypes.c_void_p]
kernel32.CreateFileW.restype = ctypes.c_void_p
kernel32.CloseHandle.argtypes = [ctypes.c_void_p]

hid.HidD_GetHidGuid.argtypes = [ctypes.POINTER(GUID)]
hid.HidD_GetAttributes.argtypes = [ctypes.c_void_p, ctypes.POINTER(HIDD_ATTRIBUTES)]
hid.HidD_GetAttributes.restype = w.BOOL
hid.HidD_GetPreparsedData.argtypes = [ctypes.c_void_p, ctypes.POINTER(ctypes.c_void_p)]
hid.HidD_GetPreparsedData.restype = w.BOOL
hid.HidD_GetPreparsedData.argtypes = [ctypes.c_void_p, ctypes.POINTER(ctypes.c_void_p)]
hid.HidP_GetCaps.argtypes = [ctypes.c_void_p, ctypes.POINTER(HIDP_CAPS)]
hid.HidP_GetCaps.restype = ctypes.c_int

DIGCF_PRESENT = 0x2
DIGCF_DEVICEINTERFACE = 0x10

def main():
    guid = GUID()
    hid.HidD_GetHidGuid(ctypes.byref(guid))
    h = setupapi.SetupDiGetClassDevsW(ctypes.byref(guid), None, None,
                                      DIGCF_PRESENT | DIGCF_DEVICEINTERFACE)
    if h == INVALID:
        print('SetupDiGetClassDevs failed', ctypes.get_last_error())
        return
    i = 0
    while True:
        iface = SP_DEVICE_INTERFACE_DATA()
        iface.cbSize = ctypes.sizeof(iface)
        if not setupapi.SetupDiEnumDeviceInterfaces(h, None, ctypes.byref(guid), i,
                                                     ctypes.byref(iface)):
            break
        i += 1
        need = w.DWORD()
        setupapi.SetupDiGetDeviceInterfaceDetailW(h, ctypes.byref(iface), None, 0,
                                                  ctypes.byref(need), None)
        buf = ctypes.create_string_buffer(need.value)
        detail = ctypes.cast(buf, ctypes.POINTER(SP_DEVICE_INTERFACE_DETAIL_DATA_W)).contents
        detail.cbSize = (8 if ctypes.sizeof(ctypes.c_void_p) == 8 else 5)
        if not setupapi.SetupDiGetDeviceInterfaceDetailW(h, ctypes.byref(iface), buf,
                                                         need.value, None, None):
            continue
        # Read the WCHAR device path from the variable-sized detail buffer
        nchars = max(1, (need.value - 4) // 2)
        wbuf = ctypes.cast(ctypes.byref(buf, 4), ctypes.POINTER(w.WCHAR * nchars)).contents
        s = ''
        for ch in wbuf:
            if ch == '\x00':
                break
            s += ch
        handle = kernel32.CreateFileW(s, 0xC0000000, 3, None, 3, 0, None)
        if handle == INVALID:
            continue
        try:
            attrs = HIDD_ATTRIBUTES()
            attrs.Size = ctypes.sizeof(attrs)
            if not hid.HidD_GetAttributes(handle, ctypes.byref(attrs)):
                continue
            if (attrs.VendorID, attrs.ProductID) not in [(0x0461,0x4E9D),(0x0461,0x4EC0),
                                                         (0x0461,0x4E9E),(0x0461,0x4E9F),
                                                         (0x413C,0x302D)]:
                continue
            ppd = ctypes.c_void_p()
            caps = HIDP_CAPS()
            if hid.HidD_GetPreparsedData(handle, ctypes.byref(ppd)):
                hid.HidP_GetCaps(ppd, ctypes.byref(caps))
                hid.HidD_FreePreparsedData(ppd)
            print('VID=%04X PID=%04X' % (attrs.VendorID, attrs.ProductID))
            print('  path:', s)
            print('  UsagePage=%04X Usage=%04X In=%d Out=%d Feat=%d' %
                  (caps.UsagePage, caps.Usage, caps.InputReportByteLength,
                   caps.OutputReportByteLength, caps.FeatureReportByteLength))
        finally:
            kernel32.CloseHandle(handle)

if __name__ == '__main__':
    main()
