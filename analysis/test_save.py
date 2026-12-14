"""Mirror AWCC's SetAnimation sequence: profile -> colors -> lighting save."""
import aw610m as a

m = a.Mouse()
def show(tag, r):
    print('%-28s %s %s' % (tag, a.hexdump(r[:12]),
                           'ERR=%d' % r[7] if r[6] == 0xFA else 'OK'))

show('set profile 1', m.send(0x40, 0x03, 1, [0, 1]))
show('logo red', m.set_led(1, 35, 0, [0xFF0000], 0x11))
show('bottom green', m.set_led(1, 35, 0, [0x00FF00], 0x12))
show('save lighting only', m.save_profile(profile_function=False, lighting_function=True))
print('readback:', a.hexdump(m.send(0xC0, 0x01, 0, [0])[:45]))
m.close()
