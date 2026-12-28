#!/usr/bin/env python3
"""Acusa cor fora de paleta.gpl em qualquer SVG de arte/."""
import glob, os, re, sys
A = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ok = {'%02x%02x%02x' % tuple(int(v) for v in l.split()[:3]) for l in open(A+'/paleta.gpl') if re.match(r'\s*\d', l)}
fora = {f: s for f in glob.glob(A+'/**/*.svg', recursive=True) if (s := set(re.findall(r'#([0-9a-f]{6})\b', open(f).read().lower())) - ok)}
print(len(ok), 'cores na paleta;', fora or 'nenhuma cor fora'); sys.exit(bool(fora))
