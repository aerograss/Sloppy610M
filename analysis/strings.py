import sys, re, os

def extract(data, minlen=4):
    out = []
    # UTF-8 / ASCII metadata strings
    for m in re.finditer(rb'[\x20-\x7e]{%d,}' % minlen, data):
        out.append(m.group().decode('ascii', 'replace'))
    # UTF-16LE user strings
    for m in re.finditer(rb'(?:[\x20-\x7e]\x00){%d,}' % minlen, data):
        out.append(m.group().decode('utf-16le', 'replace'))
    return out

for path in sys.argv[1:]:
    print('\n===== %s =====' % os.path.basename(path))
    data = open(path, 'rb').read()
    seen = set()
    for s in extract(data):
        if s in seen:
            continue
        seen.add(s)
        print(s)
