"""Probe C0 (get) subcommands for useful replies."""
import aw610m as a

m = a.Mouse()
orig = m._read_overlapped
m._read_overlapped = lambda timeout=500: orig(80)
for sub in range(0x00, 0x40):
    try:
        r = m.send(0xC0, sub, 0, [0])
        if r[6] == 0xFA:
            continue
        nz = [(i, x) for i, x in enumerate(r) if x]
        print('sub=%02X -> %s  nonzero=%s' % (
            sub, a.hexdump(r[:20]), nz[:20]))
    except Exception as e:
        pass
m.close()
