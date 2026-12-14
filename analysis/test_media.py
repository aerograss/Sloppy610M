"""Program the 610M's side buttons to media controls and read them back.

Consumer actions use the firmware's KeyActionData layout:
    [type=2, low, high, 0, delayLo, delayHi]
where low/high are the 16-bit HID Consumer Control usage (little-endian).

HID usages (page 0x0C):
    Play/Pause 0xCD   Next 0xB5   Previous 0xB6
"""
import sys
sys.path.insert(0, 'analysis')
from aw610m import Mouse, hexdump

END = [1, 0, 0, 0, 0, 0]
MACROS = {
    8: ('Play/Pause', [2, 0xCD, 0x00, 0, 0, 0]),
    9: ('Next track', [2, 0xB5, 0x00, 0, 0, 0]),
    10: ('Prev track', [2, 0xB6, 0x00, 0, 0, 0]),
}
# button: 4 = side 1, 5 = side 2, 9 = DPI up (top)
BINDINGS = {4: 8, 5: 9, 9: 10}


def main():
    m = Mouse()
    try:
        r = m.send(0xC0, 0x02, 0, [0])
        print('button map before:', ' '.join('%02X' % b for b in r[5:35]))

        for slot, (name, action) in MACROS.items():
            pages = m.write_macro(slot, [action, END])
            print('slot %d (%s): %d page(s), reply %s' %
                  (slot, name, len(pages), hexdump(pages[-1])))

        for button, slot in BINDINGS.items():
            r = m.set_button(button, slot)
            print('bind button %d -> slot %d: %s' %
                  (button, slot, 'ERR %d' % r[7] if r[6] == 0xFA else 'OK'))

        r = m.send(0xC0, 0x02, 0, [0])
        print('button map after: ', ' '.join('%02X' % b for b in r[5:35]))

        for slot in MACROS:
            r = m.send(0xC0, 0x1F + slot, 0, [0])
            print('read slot %d: %s' % (slot, hexdump(r[5:17])))
    finally:
        m.close()


if __name__ == '__main__':
    main()
