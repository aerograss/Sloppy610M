"""Find valid length/payload shapes for subs that returned error code 3."""
import aw610m as a

m = a.Mouse()
orig = m._read_overlapped
m._read_overlapped = lambda timeout=500: orig(70)
for sub in [0x50, 0x61, 0x6E, 0x70, 0x71, 0x72, 0xAE]:
    print('--- sub %02X ---' % sub)
    for n in range(0, 17):
        p = [0] * max(n, 1)
        try:
            r = m.send(0x40, sub, n, p)
            if r[6] != 0xFA:
                print('  len=%02d OK  %s' % (n, a.hexdump(r[:14])))
        except Exception:
            pass
m.close()
