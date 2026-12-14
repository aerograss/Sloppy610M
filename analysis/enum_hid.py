"""List every HID interface exposed by the 610M, with caps."""
import ctypes, ctypes.wintypes as w
import aw610m as a

guid = a.GUID(); a.hid.HidD_GetHidGuid(ctypes.byref(guid))
h = a.setupapi.SetupDiGetClassDevsW(ctypes.byref(guid), None, None, 0x12)
i = 0
while True:
    iface = a.SP_DEVICE_INTERFACE_DATA(); iface.cbSize = ctypes.sizeof(iface)
    if not a.setupapi.SetupDiEnumDeviceInterfaces(h, None, ctypes.byref(guid), i, ctypes.byref(iface)):
        break
    i += 1
    need = w.DWORD()
    a.setupapi.SetupDiGetDeviceInterfaceDetailW(h, ctypes.byref(iface), None, 0, ctypes.byref(need), None)
    buf = ctypes.create_string_buffer(need.value)
    detail = ctypes.cast(buf, ctypes.POINTER(a.SP_DEVICE_INTERFACE_DATA)).contents
    detail.cbSize = 8 if ctypes.sizeof(ctypes.c_void_p) == 8 else 5
    if not a.setupapi.SetupDiGetDeviceInterfaceDetailW(h, ctypes.byref(iface), buf, need.value, None, None):
        continue
    nchars = max(1, (need.value - 4) // 2)
    path = ''.join(c for c in ctypes.cast(ctypes.byref(buf, 4), ctypes.POINTER(w.WCHAR * nchars)).contents if c != '\x00')
    handle = a.kernel32.CreateFileW(path, 0xC0000000, 3, None, 3, 0, None)
    if handle == a.INVALID_HANDLE:
        continue
    try:
        attrs = a.HIDD_ATTRIBUTES(); attrs.Size = ctypes.sizeof(attrs)
        if not a.hid.HidD_GetAttributes(handle, ctypes.byref(attrs)):
            continue
        if (attrs.VendorID, attrs.ProductID) != (0x0461, 0x4E9D):
            continue
        ppd = ctypes.c_void_p(); caps = a.HIDP_CAPS()
        if a.hid.HidD_GetPreparsedData(handle, ctypes.byref(ppd)):
            a.hid.HidP_GetCaps(ppd, ctypes.byref(caps))
            a.hid.HidD_FreePreparsedData(ppd)
        print('%s\n  VID=%04X PID=%04X usage=%04X/%04X in=%d out=%d feat=%d' % (
            path, attrs.VendorID, attrs.ProductID, caps.UsagePage, caps.Usage,
            caps.InputReportByteLength, caps.OutputReportByteLength, caps.FeatureReportByteLength))
    finally:
        a.kernel32.CloseHandle(handle)
a.setupapi.SetupDiDestroyDeviceInfoList(h)
