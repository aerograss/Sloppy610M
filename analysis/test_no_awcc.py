"""Persistence experiment after AWCC was uninstalled.

Theory: AWCC (its FX subagent) was resetting settings saved in the mouse, so
writes appeared volatile. With AWCC gone, a 40 60 save may finally survive a
replug.

Usage:
    python analysis/test_no_awcc.py write   # program distinctive state + save
    python analysis/test_no_awcc.py read    # dump live state (compare across replug)

DPI is included as a control: it was already known to survive a replug.
"""
import sys
sys.path.insert(0, 'analysis')
from aw610m import Mouse, hexdump

END = [1, 0, 0, 0, 0, 0]
# button id doubles as the macro slot, exactly as AWCC does it
MEDIA = [(4, 0xCD, 'Play/Pause'), (5, 0xB5, 'Next'), (9, 0xB6, 'Prev')]


def ok(r):
    return 'ERR' if r[6] == 0xFA else 'OK'


def open_mouse():
    """Open the mouse in either wired (4E9D) or wireless-dongle (4EC0) mode."""
    for pid in (0x4E9D, 0x4EC0):
        try:
            return Mouse(pid=pid)
        except RuntimeError:
            continue
    raise RuntimeError('no 610M found (tried 4E9D wired and 4EC0 dongle)')


def dump(m, label):
    info, raw = m.info()
    zones, _ = m.get_lighting()
    buttons, _ = m.get_buttons()
    print('===== %s =====' % label)
    print('interface: %04X:%04X' % (m.vid, m.pid))
    print('firmware=%s  profile=%d  active_dpi=%d  dpi=%s  lod=%d' % (
        info['fw'], info['profile'], info['current_dpi_level'] + 1,
        info['dpi_levels'], info['lod']))
    for i, z in enumerate(zones):
        print('zone%d: mode=%d brightness=%d rgb=%s' % (
            i, z['mode'], z['brightness'], z['rgb']))
    print('buttons: ' + ' '.join('%02X' % b[2] for b in buttons[:11]))
    for slot, _, name in MEDIA:
        r = m.send(0xC0, 0x1F + slot, 0, [0])
        print('slot %d (%-10s): %s' % (slot, name, hexdump(r[5:17])))


def write(m):
    dump(m, 'BEFORE write')
    print()
    print('set_profile(1):', ok(m.set_profile(1)))

    # Distinctive lighting: logo RED, bars GREEN, static, full wire brightness.
    for zone, colour, name in [(0x11, 0xFF0000, 'logo red'),
                               (0x12, 0x00FF00, 'bars green')]:
        r = m.set_led(1, 100, 0, [colour], zone)
        print('%s (%02X): %s' % (name, zone, ok(r)))

    # DPI control: distinctive values, active slot 3 (index 2).
    print('set_dpi:', ok(m.set_dpi(2, [800, 1600, 2400, 3200, 4000])))

    # AWCC's exact macro sequence: profile selected, slot == button id.
    for button, code, name in MEDIA:
        m.write_macro(button, [[2, code, 0, 0, 0, 0], END])
        print('button %d -> slot %d (%s): %s' % (
            button, button, name, ok(m.set_button(button, button))))
        print('  save_buttons(slot=%d): %s' % (button, ok(m.save_buttons(button))))

    # Commit everything at once: profile + lighting + buttons + macro data.
    r = m.save_profile(profile_function=True, lighting_function=True,
                       button_define_function=True, macro_key_data=10,
                       macro_key_name=10)
    print('combined save (flags 1,1,1,10,10):', ok(r))
    # Also do a profile-only save, as AWCC does after a DPI change.
    print('profile-only save:', ok(m.save_profile(profile_function=True)))
    print()
    dump(m, 'AFTER write (immediate)')


def main():
    m = open_mouse()
    try:
        if len(sys.argv) > 1 and sys.argv[1] == 'write':
            write(m)
        else:
            dump(m, 'CURRENT state')
    finally:
        m.close()


if __name__ == '__main__':
    main()
