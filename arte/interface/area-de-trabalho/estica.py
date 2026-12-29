"""Estica o desenho de uma peça em 9 fatias mexendo nas coordenadas, não na escala: o traço não engrossa e o SVG continua simples de editar.
Dá o mesmo que a Unity faz com o PNG, porque confere.py garante que o meio de cada peça não muda."""
import re
import xml.etree.ElementTree as ET
N = r'[-+]?(?:\d+\.?\d*|\.\d+)(?:e[-+]?\d+)?'
def mapa(W, w, a, c):
    """Coordenada velha para nova: a e c são as margens do começo e do fim."""
    k = (w - a - c) / (W - a - c)
    return lambda v: v if v <= a else v + w - W if v >= W - c else a + (v - a) * k
def caminho(d, fx, fy, ox, oy):
    """fx e fy valem na peça; ox e oy são a soma dos translate em volta."""
    X, Y = lambda v: fx(v + ox) - ox, lambda v: fy(v + oy) - oy; o = []; x = y = sx = sy = 0
    for cmd, resto in re.findall(r'([A-Za-z])([^A-Za-z]*)', d):
        v = [float(n) for n in re.findall(N, resto)]; C = cmd.upper(); rel = cmd.islower(); n = dict(M=2, L=2, H=1, V=1, Q=4, C=6, T=2, S=4, Z=0)[C]
        if C == 'Z': o.append('Z'); x, y = sx, sy; continue
        for i in range(0, len(v), n):
            p = v[i:i+n]
            if C == 'H': x = p[0] + x * rel; o.append(f'H{X(x):g}')
            elif C == 'V': y = p[0] + y * rel; o.append(f'V{Y(y):g}')
            else:
                p = [q + (x, y)[j % 2] * rel for j, q in enumerate(p)]; o.append(C + ' '.join(f'{(X, Y)[j % 2](q):g}' for j, q in enumerate(p))); x, y = p[-2:]
                if C == 'M' and i == 0: sx, sy = x, y
    return ' '.join(o)
def estica(svg, W, H, w, h, fatias):
    a, b, c, e = fatias; fx, fy = mapa(W, w, a, c), mapa(H, h, b, e)
    def anda(el, ox, oy):
        t = el.get('transform')
        if t:
            m = re.fullmatch(rf'\s*translate\(({N})[ ,]+({N})\)\s*', t); assert m, t
            nx, ny = float(m[1]), float(m[2]); ox += nx; oy += ny
        k = el.tag; num = lambda n, d=0: float(el.get(n, d))
        if k == 'rect':
            x0, y0, x1, y1 = num('x') + ox, num('y') + oy, num('x') + num('width') + ox, num('y') + num('height') + oy
            for n, v in (('x', fx(x0) - ox), ('y', fy(y0) - oy), ('width', fx(x1) - fx(x0)), ('height', fy(y1) - fy(y0))): el.set(n, f'{v:g}')
        elif k == 'path': el.set('d', caminho(el.get('d'), fx, fy, ox, oy))
        elif k == 'circle': el.set('cx', f"{fx(num('cx') + ox) - ox:g}"); el.set('cy', f"{fy(num('cy') + oy) - oy:g}")
        else: assert k in ('g', 'r'), k
        for f in el: anda(f, ox, oy)
    raiz = ET.fromstring(f'<r>{svg}</r>'); anda(raiz, 0, 0)
    return ''.join(ET.tostring(f, encoding='unicode') for f in raiz)
