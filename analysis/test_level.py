import sys
sys.path.insert(0, r'C:\Users\Aero\Documents\alienware\analysis')
from aw610m import Mouse

m = Mouse()
try:
    before, _ = m.info()
    print('before :', before['dpi_levels'], 'active', before['current_dpi_level'])

    m.set_dpi(2, [800, 1600, 2400, 3200, 4000])
    mid, _ = m.info()
    print('level=2:', mid['dpi_levels'], 'active', mid['current_dpi_level'])

    r = m.save_profile(True)
    print('save reply:', ' '.join('%02X' % b for b in r[:10]))
    saved, _ = m.info()
    print('saved  :', saved['dpi_levels'], 'active', saved['current_dpi_level'])

    m.set_dpi(before['current_dpi_level'], before['dpi_levels'])
    m.save_profile(True)
    end, _ = m.info()
    print('restore:', end['dpi_levels'], 'active', end['current_dpi_level'])
finally:
    m.close()
