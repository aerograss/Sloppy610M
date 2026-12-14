"""Program media macros using AWCC's exact sequence, then read back.

AWCC's SetMacroKey does:
  1. SetCurrentProfileNumber(Profile_1)
  2. WriteMacroData(slot == button id, actions)
  3. SetButton(button, slot)
  4. SaveMacroDataToMemory(buttondefined=true, slot)
and later persists profile data with SetDeviceInformation(bProfileFunction=true).
"""
import sys
sys.path.insert(0, 'analysis')
from aw610m import Mouse, hexdump

END = [1, 0, 0, 0, 0, 0]
# button id is also the macro slot, exactly as AWCC does it
MEDIA = [(4, 0xCD, 'Play/Pause'), (5, 0xB5, 'Next'), (9, 0xB6, 'Prev')]


def show(m, label):
    info, raw = m.info()
    r = m.send(0xC0, 0x02, 0, [0])
    print('%s: profile=%d buttons=%s' %
          (label, info['profile'], ' '.join('%02X' % b for b in r[5:15])))


def main():
    m = Mouse()
    try:
        show(m, 'before')

        # 1. select Profile_1 (AWCC always does this before writing macros)
        r = m.set_profile(1)
        print('set_profile(1):', hexdump(r[:8]))

        for button, code, name in MEDIA:
            slot = button
            m.write_macro(slot, [[2, code, 0, 0, 0, 0], END])
            r = m.set_button(button, slot)
            print('button %d -> slot %d (%s): %s' %
                  (button, slot, name, 'ERR' if r[6] == 0xFA else 'OK'))
            r = m.save_buttons(slot)
            print('  save(slot=%d): %s' % (slot, 'ERR' if r[6] == 0xFA else 'OK'))

        # 2. persist profile data as AWCC does after DPI changes
        r = m.save_profile(profile_function=True)
        print('save_profile:', 'ERR' if r[6] == 0xFA else 'OK')

        show(m, 'after ')

        for button, _, name in MEDIA:
            r = m.send(0xC0, 0x1F + button, 0, [0])
            print('slot %d (%s): %s' % (button, name, hexdump(r[5:17])))
    finally:
        m.close()


if __name__ == '__main__':
    main()
