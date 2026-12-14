"""Try saving lighting into profile 2 and see if profile switching reloads it."""
import aw610m as a

m = a.Mouse()
def show(tag, r):
    print('%-30s %s %s' % (tag, a.hexdump(r[:12]),
                           'ERR=%d' % r[7] if r[6] == 0xFA else 'OK'))
def lighting(tag):
    print('%-30s %s' % (tag, a.hexdump(m.send(0xC0, 0x01, 0, [0])[:45])))

show('set profile 2', m.send(0x40, 0x03, 1, [0, 2]))
show('logo red', m.set_led(1, 35, 0, [0xFF0000], 0x11))
show('bottom green', m.set_led(1, 35, 0, [0x00FF00], 0x12))
lighting('before save')
show('save lighting only', m.save_profile(profile_function=False, lighting_function=True))
lighting('after save')
show('switch to profile 1', m.send(0x40, 0x03, 1, [0, 1]))
lighting('on profile 1')
show('switch back to profile 2', m.send(0x40, 0x03, 1, [0, 2]))
lighting('back on profile 2')
m.close()
