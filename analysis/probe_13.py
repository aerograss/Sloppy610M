"""Try 0x13 with different length bytes / payload shapes."""
import aw610m as a

m = a.Mouse()
orig = m._read_overlapped
m._read_overlapped = lambda timeout=500: orig(100)

base = [0, 1, 35, 0, 0xFF, 0, 0, 0, 0, 0, 0, 0, 0]
for length in [0, 1, 3, 4, 7, 8, 11, 12, 13, 16, 60]:
    for first in [0, 1, 2]:
        p = list(base)
        p[0] = first
        try:
            r = m.send(0x40, 0x13, length, p)
            print('len=%02d first=%d -> %s %s' % (
                length, first, a.hexdump(r[:10]),
                'ERR=%d' % r[7] if r[6] == 0xFA else 'OK'))
        except Exception as e:
            print('len=%02d first=%d -> %s' % (length, first, e))
m.close()
