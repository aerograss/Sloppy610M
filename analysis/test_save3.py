"""Save lighting and leave the device alone for 1s (no read-back after save)."""
import ctypes, ctypes.wintypes as w
import aw610m as a
import time

m = a.Mouse()
m.set_led(1, 35, 0, [0xFF0000], 0x11)
m.set_led(1, 35, 0, [0x00FF00], 0x12)
pkt = bytearray(65)
pkt[1:9] = bytes([0x40, 0x60, 7, 0, m.pid & 0xFF, m.pid >> 8, 0, 1])
cb = (ctypes.c_ubyte * 65).from_buffer(pkt)
written = w.DWORD(0)
a.kernel32.WriteFile(m.w, cb, 65, ctypes.byref(written), None)
print('save written, %d bytes, sleeping 1s' % written.value)
time.sleep(1.0)
m.close()
