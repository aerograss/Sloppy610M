"""C0 01 with different payload first bytes."""
import aw610m as a
m = a.Mouse()
for v in range(0, 8):
    try:
        r = m.send(0xC0, 0x01, 1 if v else 0, [0, v])
        print('v=%d -> %s' % (v, a.hexdump(r[:45])))
    except Exception as e:
        print('v=%d -> %s' % (v, e))
m.close()
