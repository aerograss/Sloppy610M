"""Dump a macro slot from the mouse (C0 20+slot, slot is 0-based here)."""
import sys
import aw610m as a

slot = int(sys.argv[1], 0) if len(sys.argv) > 1 else 0
m = a.Mouse()
r = m.send(0xC0, 0x20 + slot, 4, [0])
print(a.hexdump(r))
for i in range(5, 65, 6):
    print('%02d: %s' % (i, a.hexdump(r[i:i+6])))
m.close()
