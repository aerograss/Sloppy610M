"""Dump the Get-Lighting reply (C0 01)."""
import sys
import aw610m as a

m = a.Mouse()
r = m.send(0xC0, 0x01, 0, [0])
print(a.hexdump(r))
for i in range(0, 65, 12):
    print('%02d: %s' % (i, a.hexdump(r[i:i+12])))
m.close()
