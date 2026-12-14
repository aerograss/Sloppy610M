"""Probe report IDs with the LED animation payload."""
import ctypes, ctypes.wintypes as w
import aw610m as a

m = a.Mouse()
ov = a.OVERLAPPED()
ov.hEvent = a.kernel32.CreateEventW(None, 1, 0, None)
for rid in range(0, 16):
    pkt = bytearray(65)
    pkt[0] = rid
    pkt[1] = 0x40; pkt[2] = 0x10; pkt[3] = 12
    pkt[4:17] = bytes([0, 1, 35, 0, 0xFF, 0, 0, 0, 0, 0, 0, 0, 0])
    written = w.DWORD(0)
    cb = (ctypes.c_ubyte * 65).from_buffer(pkt)
    ok = a.kernel32.WriteFile(m.w, cb, 65, ctypes.byref(written), None)
    if not ok:
        print('rid=%02X WriteFile err=%d' % (rid, ctypes.get_last_error()))
        continue
    try:
        r = m._read_overlapped(60)
        print('rid=%02X -> %s' % (rid, a.hexdump(r[:12]) if r else 'no reply'))
    except Exception as e:
        print('rid=%02X -> %s' % (rid, e))
a.kernel32.CloseHandle(ov.hEvent)
m.close()
