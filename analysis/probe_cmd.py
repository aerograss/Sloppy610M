"""Probe command bytes (sub=0x10) with an LED-shaped payload."""
import aw610m as a

m = a.Mouse()
orig = m._read_overlapped
m._read_overlapped = lambda timeout=500: orig(80)
p = [0, 1, 35, 0, 0xFF, 0, 0, 0, 0, 0, 0, 0, 0]
for cmd in list(range(0x00, 0x40)) + list(range(0x41, 0x80)):
    try:
        r = m.send(cmd, 0x10, 12, p)
        if r[6] != 0xFA or r[1] != cmd or r[2] != 0x10:
            print('cmd=%02X -> %s %s' % (
                cmd, a.hexdump(r[:12]),
                'ERR=%d' % r[7] if r[6] == 0xFA else 'OK'))
    except Exception as e:
        print('cmd=%02X -> %s' % (cmd, e))
m.close()
