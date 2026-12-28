"""Recorta grupos nomeados de um SVG de personagem e poe o pivo em (0,0), pronto para virar simbolo no AniCraft."""
import re
def _fim(s, i):
    d = 0
    for m in re.finditer(r'<g\b[^>]*?(/?)>|</g>', s[i:]):
        if m.group(0) == '</g>': d -= 1
        elif not m.group(1): d += 1
        if d == 0: return i + m.end()
    raise ValueError('grupo sem fim')
def _acha(s, gid):
    m = re.search(rf'<(g|path|circle)\b[^>]*\bid="{gid}"', s)
    if not m: raise KeyError(gid)
    i = m.start()
    return i, (_fim(s, i) if m.group(1) == 'g' else s.index('/>', i) + 2)
def _pai(s, i):
    """atributos de traco herdados do grupo de fora"""
    pilha = []
    for m in re.finditer(r'<g\b([^>]*?)(/?)>|</g>', s[:i]):
        if m.group(0) == '</g>': pilha.pop()
        elif not m.group(2): pilha.append(m.group(1))
    at = {}
    for p in pilha:
        for k, v in re.findall(r'\b(stroke[\w-]*|fill)="([^"]*)"', p): at[k] = v
    return ' '.join(f'{k}="{v}"' for k, v in at.items())
def recorta(origem, grupos, pivo, saida, sem=(), raio=900):
    s = open(origem).read(); defs = re.search(r'<defs>.*?</defs>', s, re.S)
    corpo = ''
    for g in grupos:
        i, f = _acha(s, g); t = s[i:f]
        for x in sem:
            try: a, b = _acha(t, x)
            except KeyError: continue
            t = t[:a] + t[b:]
        corpo += f'<g {_pai(s, i)}>{t}</g>'
    open(saida, 'w').write(f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="{-raio} {-raio} {2*raio} {2*raio}" width="{2*raio}" height="{2*raio}">'
        f'{defs.group(0) if defs else ""}<g transform="translate({-pivo[0]} {-pivo[1]})">{corpo}</g></svg>')
