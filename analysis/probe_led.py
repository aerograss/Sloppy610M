"""Probe which LED subcommands the 610M accepts (read-only-ish, no save)."""
import sys, time
import aw610m

m = aw610m.Mouse()
orig = m._read_overlapped
m._read_overlapped = lambda timeout=500: orig(80)

subs = [int(x, 16) for x in sys.argv[1:]] or list(range(0x0D, 0x20))
skip = {0x06, 0x60, 0x62}  # DPI write / save / factory reset
for sub in subs:
    if sub in skip:
        continue
    try:
        r = m.send(0x40, sub, 12, [0, 1, 35, 0, 0, 0, 255, 0xFF, 0, 0, 0, 0, 0])
        print('sub=%02X  reply=%s  %s' % (
            sub, aw610m.hexdump(r[:10]),
            'ERROR code=%d' % r[7] if r[6] == 0xFA else 'OK'))
    except Exception as e:
        print('sub=%02X  %s' % (sub, e))
m.close()
