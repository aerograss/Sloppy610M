import sys
sys.path.insert(0, r'C:\Users\Aero\Documents\alienware\analysis')
from aw610m import Mouse

m = Mouse()
try:
    before, _ = m.info()
    print('before :', before['dpi_levels'], 'active', before['current_dpi_level'])

    test = [800, 1600, 2400, 3200, 4000]
    m.set_dpi(0, test)
    after, raw = m.info()
    print('written:', test)
    print('after  :', after['dpi_levels'], 'active', after['current_dpi_level'])
    print('raw    :', ' '.join('%02X' % b for b in raw[:24]))

    m.set_dpi(before['current_dpi_level'], before['dpi_levels'])
    restored, _ = m.info()
    print('restore:', restored['dpi_levels'], 'active', restored['current_dpi_level'])
finally:
    m.close()
