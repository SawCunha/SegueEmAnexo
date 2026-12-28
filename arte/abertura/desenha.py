#!/usr/bin/env python3
"""Desenha as peças do vídeo do logo em pecas/*.svg: fundo, janela, letras, clipe em várias poses, rastros e vultos.
Todo SVG tem a origem (0,0) no meio: é o ponto por onde a peça gira no AniCraft. Rode por refaz.sh."""
import math, os, re, sys
AQUI = os.path.dirname(os.path.abspath(__file__)); ARTE = os.path.dirname(AQUI)
sys.path.insert(0, ARTE + '/ferramentas')
from monta_svg import comp
from partes import _acha
PC = AQUI + '/pecas/'; os.makedirs(PC, exist_ok=True)


def grava(nome, corpo, w, h, defs=''):
    s = f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="{-w/2:g} {-h/2:g} {w} {h}" width="{w}" height="{h}">{"<defs>"+defs+"</defs>" if defs else ""}{corpo}</svg>\n'
    open(PC + nome + '.svg', 'w').write(comp(s))
def P(pts, fecha=True): return 'M' + ' L'.join(f'{x:.1f} {y:.1f}' for x, y in pts) + (' Z' if fecha else '')


# ---------------------------------------------------------------- área de trabalho: a mesma da tela do jogo, sem ícone nem texto
PAPEL = '''<rect x="-60" y="-60" width="2040" height="1200" fill="url(#ceu)"/><circle cx="1130" cy="640" r="330" fill="@amarelo" fill-opacity=".35"/>
<path d="M-60 700 Q240 540 520 690 Q800 520 1120 700 Q1420 560 1980 720 V1140 H-60 Z" fill="url(#mor)"/><path d="M-60 860 Q400 740 900 880 Q1400 760 1980 890 V1140 H-60 Z" fill="@carpetes"/>
<rect x="-60" y="-60" width="2040" height="1200" fill="@noite" fill-opacity=".42"/>'''
CEU = '''<linearGradient id="ceu" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="@roxo"/><stop offset=".55" stop-color="@magenta"/><stop offset="1" stop-color="@laranja"/></linearGradient>
<linearGradient id="mor" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="@carpete"/><stop offset="1" stop-color="@noite"/></linearGradient>'''
grava('fundo', f'<g transform="translate(-960 -540)">{PAPEL}</g>', 2040, 1200, CEU)
grava('barra', '<g transform="translate(-960 -540)"><rect x="-60" y="1008" width="2040" height="140" fill="@linha"/><rect x="-60" y="1008" width="2040" height="4" fill="@amarelo"/></g>', 2040, 1300)
grava('nulo', '<rect x="-1" y="-1" width="2" height="2" fill="@noite" fill-opacity="0.01"/>', 4, 4)
grava('preto', '<rect x="-1020" y="-600" width="2040" height="1200" fill="@linha"/>', 2040, 1200)

# ---------------------------------------------------------------- janela de e-mail: reta, e torta depois da pancada
def bolinhas(x, y, dy=0): return ''.join(f'<circle cx="{x+k*46}" cy="{y+k*dy:.1f}" r="17" fill="{c}" stroke-width="6"/>' for k, c in enumerate(('@magenta', '@amarelo', '@verde', '@roxo', '@azul')))
grava('janela', f'''<g stroke="@linha" stroke-width="11" stroke-linejoin="round"><rect x="-578" y="-282" width="1180" height="560" rx="36" fill="@linha" fill-opacity=".45" stroke="none"/>
<rect x="-590" y="-300" width="1180" height="560" rx="36" fill="@papel"/><path d="M-590 -224 V-264 Q-590 -300 -554 -300 H554 Q590 -300 590 -264 V-224 Z" fill="@azulc"/>{bolinhas(-536, -262)}</g>''', 1400, 800)
FORA = [(-596, -250), (-560, -296), (540, -334), (590, -300), (604, 180), (566, 226), (420, 214), (372, 300), (300, 206), (214, 268), (120, 190), (20, 288), (-90, 200), (-190, 276), (-280, 204), (-372, 262), (-430, 220), (-560, 246), (-606, 206)]
BURACO = [(-250, 60), (-150, 96), (-120, -4), (-40, 74), (30, -22), (84, 70), (190, 14), (180, 104), (300, 96), (214, 150), (262, 330), (-240, 330), (-190, 160), (-300, 130)]
grava('janela_torta', f'''<g stroke="@linha" stroke-width="11" stroke-linejoin="round"><path d="{P([(x+14, y+20) for x, y in FORA])}" fill="@linha" fill-opacity=".45" stroke="none"/>
<path d="{P(FORA)}" fill="@papel"/><path d="M-596 -250 L-560 -296 L540 -334 L590 -300 L594 -256 L60 -236 L20 -246 L-20 -228 L-598 -214 Z" fill="@azulc"/>{bolinhas(-532, -256, -1.6)}
<g clip-path="url(#j)"><path d="{P(BURACO)}" fill="@linha"/><path d="M-250 60 L-330 20 L-350 40 M190 14 L250 -34 L300 -20 L330 -50 M300 96 L390 70 L420 90 M-300 130 L-420 120 L-450 150" fill="none" stroke-width="7"/></g></g>''', 1400, 800, f'<clipPath id="j"><path d="{P(FORA)}"/></clipPath>')
grava('vaga', '<rect x="-300" y="-88" width="600" height="176" rx="20" fill="@creme" fill-opacity=".6" stroke="@cinza" stroke-width="9" stroke-dasharray="30 20"/>', 640, 220)
grava('vaga_acesa', '<rect x="-300" y="-88" width="600" height="176" rx="20" fill="@creme" stroke="@azul" stroke-width="12" stroke-dasharray="30 20"/>', 640, 220)
grava('caret', '<rect x="-6" y="-86" width="12" height="172" rx="4" fill="@azul"/>', 40, 200)

# ---------------------------------------------------------------- letra da repartição: SEGUE EM, quadrada, de carimbo (altura 150)
REP = dict(
    S=(100, [(18,0),(82,0),(100,18),(100,48),(66,48),(66,34),(34,34),(34,58),(82,58),(100,76),(100,132),(82,150),(18,150),(0,132),(0,102),(34,102),(34,116),(66,116),(66,92),(18,92),(0,74),(0,18)]),
    E=(96, [(0,0),(96,0),(96,48),(70,48),(70,34),(46,34),(46,58),(78,58),(78,92),(46,92),(46,116),(70,116),(70,102),(96,102),(96,150),(0,150),(0,118),(12,118),(12,32),(0,32)]),
    G=(108, [(18,0),(82,0),(100,18),(100,50),(66,50),(66,34),(34,34),(34,116),(66,116),(66,98),(54,98),(54,68),(108,68),(108,98),(100,98),(100,132),(82,150),(18,150),(0,132),(0,18)]),
    U=(116, [(0,0),(43,0),(43,116),(73,116),(73,0),(116,0),(116,30),(107,30),(107,132),(89,150),(27,150),(9,132),(9,30),(0,30)]),
    M=(142, [(0,0),(48,0),(71,64),(94,0),(142,0),(142,32),(132,32),(132,118),(142,118),(142,150),(88,150),(88,118),(98,118),(98,74),(80,122),(62,122),(44,74),(44,118),(54,118),(54,150),(0,150),(0,118),(10,118),(10,32),(0,32)]))
for l, (w, pts) in REP.items():
    grava('rep_' + l, f'<path d="{P([(x-w/2, y-75) for x, y in pts])}" fill="@noite" stroke="@noite" stroke-width="7" stroke-linejoin="round"/>', 200, 200)

# ---------------------------------------------------------------- letra do anexo: enorme, cada uma de um jeito (altura 300). Fora, miolo vazado
def oval(cx, cy, rx, ry, e=2.0, giro=0, n=44):
    r = []
    for k in range(n):
        a = 2*math.pi*k/n; c, s = math.cos(a), math.sin(a)
        x, y = rx*math.copysign(abs(c)**(2/e), c), ry*math.copysign(abs(s)**(2/e), s); g = math.radians(giro)
        r.append((cx + x*math.cos(g) - y*math.sin(g), cy + x*math.sin(g) + y*math.cos(g)))
    return r
ANX = dict(
    A=(276, [(-4,2),(74,-298),(196,-312),(282,-8),(188,6),(174,-54),(102,-50),(88,8)], [(116,-122),(162,-126),(136,-222)]),
    N=(262, [(2,4),(-4,-290),(86,-306),(170,-164),(164,-296),(262,-304),(256,2),(178,8),(86,-142),(92,0)], None),
    E=(222, [(0,-4),(8,-306),(214,-298),(208,-214),(100,-222),(98,-192),(188,-196),(182,-112),(96,-114),(94,-82),(222,-92),(216,8)], None),
    X=(296, [(-6,0),(90,-154),(2,-292),(106,-310),(150,-226),(196,-314),(300,-292),(204,-148),(302,-2),(190,10),(144,-78),(98,8)], None),
    O=(286, oval(143, -150, 146, 158, 2.7, -6), oval(140, -148, 48, 72, 2.4, -14)))
VX, VY = 26, 30                                     # para onde vai a lateral da letra
def lateral(pts): return ''.join(f'<path d="{P([a, b, (b[0]+VX, b[1]+VY), (a[0]+VX, a[1]+VY)])}"/>' for a, b in zip(pts, pts[1:] + pts[:1]))
for l, (w, fora, dentro) in ANX.items():
    c = lambda pts: [(x-w/2, y+150) for x, y in pts]
    f, d = c(fora), c(dentro) if dentro else None
    cam = P(f) + (P(d) if d else '')
    todo = f'<path d="{P(f)}"/><path d="{P([(x+VX, y+VY) for x, y in f])}"/>{lateral(f)}'
    corpo = f'''<g fill="@papel" stroke="@papel" stroke-width="46" stroke-linejoin="round">{todo}</g>
<g fill="@linha" stroke="@linha" stroke-width="22" stroke-linejoin="round">{todo}</g><g fill="@vinho" stroke="@vinho" stroke-width="3" stroke-linejoin="round"><path d="{P([(x+VX, y+VY) for x, y in f])}"/>{lateral(f)}</g>
<path d="{cam}" fill-rule="evenodd" fill="@linha" stroke="@linha" stroke-width="22" stroke-linejoin="round"/><path d="{cam}" fill-rule="evenodd" fill="@amarelo"/>
<g clip-path="url(#l)"><path d="M-200 60 Q-60 34 40 64 T240 40 V200 H-200 Z" fill="@laranja"/></g>'''
    if d: corpo += f'<path d="{P(d)}" fill="@linha"/><g clip-path="url(#m)"><path d="{P([(x+VX, y+VY) for x, y in d])}" fill="@vinho"/></g>'
    clip = f'<clipPath id="l"><path clip-rule="evenodd" d="{cam}"/></clipPath>' + (f'<clipPath id="m"><path d="{P(d)}"/></clipPath>' if d else '')
    grava('anx_' + l, corpo, 460, 460, clip)

# ---------------------------------------------------------------- o clipe: arame que estica e dobra ao longo de uma espinha
def arame():
    def arco(cx, cy, r, a0, a1, n=14): return [(cx + r*math.cos(math.radians(a0+(a1-a0)*k/n)), cy + r*math.sin(math.radians(a0+(a1-a0)*k/n))) for k in range(n+1)]
    def reta(a, b, n=16): return [(a[0]+(b[0]-a[0])*k/n, a[1]+(b[1]-a[1])*k/n) for k in range(n+1)]
    fora = reta((-48, 66), (-48, 152)) + arco(0, 152, 48, 180, 0) + reta((48, 152), (48, 38)) + arco(11, 38, 37, 0, -90)
    dentro = arco(11, 38, 37, -90, -180) + reta((-26, 38), (-26, 142)) + arco(-2, 142, 24, 180, 0) + reta((22, 142), (22, 84))
    return fora, dentro
def espinha(p, t):
    (x0, y0), (x1, y1), (x2, y2) = p; u = 1-t
    x, y = u*u*x0+2*u*t*x1+t*t*x2, u*u*y0+2*u*t*y1+t*t*y2
    dx, dy = 2*u*(x1-x0)+2*t*(x2-x1), 2*u*(y1-y0)+2*t*(y2-y1); m = math.hypot(dx, dy) or 1
    return x, y, dx/m, dy/m
def rosto(tipo):
    o = lambda x, y, r, ry=None: f'<ellipse cx="{x}" cy="{y}" rx="{r}" ry="{ry or r}" fill="@branco" stroke-width="7"/>'
    pup = lambda x, y, r: f'<circle cx="{x}" cy="{y}" r="{r}" fill="@linha" stroke="none"/>'
    if tipo == 'serio': return o(-25, 0, 26) + o(27, 0, 26) + pup(-17, 6, 8) + pup(33, 6, 8) + '<path d="M-52 -1 C-52 -34 2 -34 2 -1 Z M0 -1 C0 -34 54 -34 54 -1 Z" fill="@vinho" stroke-width="7"/><rect x="-19" y="42" width="44" height="15" rx="6" fill="@papel" stroke-width="6"/>'
    if tipo == 'susto': return o(-30, -4, 33, 37) + o(32, -6, 30, 34) + pup(-26, -4, 8) + pup(30, -6, 8) + '<ellipse cx="2" cy="56" rx="17" ry="20" fill="@vinho" stroke-width="7"/>'
    if tipo == 'aperto': return '<g fill="@branco" stroke-width="7"><circle cx="-28" cy="0" r="27"/><circle cx="28" cy="0" r="27"/></g><path d="M-42 -14 L-18 0 L-42 14 M42 -14 L18 0 L42 14" fill="none" stroke-width="9"/><path d="M-22 48 l11 -10 l11 10 l11 -10 l11 10" fill="none" stroke="@papel" stroke-width="20"/><path d="M-22 48 l11 -10 l11 10 l11 -10 l11 10" fill="none" stroke-width="8"/>'
    def esp(x, y, s, lado):
        pts = [(x + lado*(2+k*.95)*s*math.cos(k*.62), y + (2+k*.95)*s*math.sin(k*.62)) for k in range(22)]
        return f'<path d="{P(pts, False)}" fill="none" stroke-width="5.5"/>'
    return o(-29, -2, 32) + o(30, 0, 29) + esp(-29, -2, 1, 1) + esp(30, 0, .9, -1) + '<path d="M-20 46 Q-8 36 2 46 T26 44 Q24 66 2 64 Q-18 64 -20 46 Z" fill="@vinho" stroke-width="7"/><path d="M4 56 Q18 52 20 62 Q22 84 10 84 Q-2 82 4 56 Z" fill="@clara" stroke-width="6"/>'
def clipe(nome, p, cara, larg=1.0, fio=15, tr=.36, crosto=1.0, giro=None, partes=False, lado=900):
    fora, dentro = arame()
    def m(pts):
        r = []
        for x, y in pts:
            X, Y, tx, ty = espinha(p, y/200); r.append((X + ty*x*larg, Y - tx*x*larg))
        return r
    f, d = m(fora), m(dentro); fim = lambda q: f'stroke-linecap="round" stroke-linejoin="round" fill="none" d="{P(q, False)}"'
    def fios(q): return f'<path {fim(q)} stroke="@linha" stroke-width="{fio+15}"/><path {fim(q)} stroke="@magenta" stroke-width="{fio}"/>'
    X, Y, tx, ty = espinha(p, tr); g = giro if giro is not None else math.degrees(math.atan2(ty, tx)) - 90
    luz = f'<path {fim(m([(48, y) for y in range(60, 130, 6)]))} stroke="@papel" stroke-opacity=".65" stroke-width="{fio*.3:.1f}"/>'
    cr = f'<g transform="translate({X:.1f} {Y:.1f}) rotate({g:.1f}) scale({crosto})" stroke="@linha" stroke-linecap="round" stroke-linejoin="round">{rosto(cara)}</g>'
    if partes:                                      # a volta de fora passa por trás do X e a de dentro pela frente
        grava(nome + '_tras', fios(f) + luz, lado, lado); grava(nome + '_frente', fios(d) + cr, lado, lado)
    else: grava(nome, fios(f + d[1:]) + luz + cr, lado, lado)
reto = lambda topo, pe: ((0, topo), (0, (topo+pe)/2), (0, pe))
clipe('clipe_serio', reto(-200, 0), 'serio')                                    # em pé: a origem é o pé
clipe('clipe_pego', reto(-172, 0), 'serio', larg=1.16)
for k in range(1, 9):                                                           # puxado para trás: o pé fica, a cabeça vai
    t = k/8; x, y = -335*t, -200 + 96*t
    clipe(f'clipe_puxa{k}', ((x, y), (-60*t - 40*math.sin(math.pi*t), -100 - 30*t), (0, 0)), 'serio' if k < 3 else 'susto', larg=1 - .30*t, fio=15 - 3*t, tr=.36 - .16*t, crosto=1 + .12*t, giro=-32*t, lado=1000)
clipe('clipe_jato', ((210, 0), (0, 26), (-210, 0)), 'susto', larg=.62, fio=12, tr=.2, crosto=1.02, giro=18)     # esticado no rumo do voo (para a direita)
clipe('clipe_gira', ((86, -96), (-120, 0), (86, 96)), 'susto', larg=.86, tr=.42, crosto=.95, giro=-10)
clipe('clipe_gira2', ((-86, -96), (120, 0), (-86, 96)), 'susto', larg=.86, tr=.42, crosto=.95, giro=10)
clipe('clipe_borda', ((0, -76), (0, 0), (0, 76)), 'aperto', larg=1.5, tr=.4, crosto=1.08)
clipe('clipe_chato', ((-150, 6), (0, -34), (150, 6)), 'aperto', larg=.82, fio=16, tr=.45, crosto=1.12, giro=-4)
clipe('clipe_tonto', reto(-14, 214), 'tonto', larg=1.06, tr=.56, giro=0, partes=True)

# ---------------------------------------------------------------- rastros do arremesso, em coordenadas da tela
IDA, VOLTA = ((250, 850), (980, -60), (1842, 330)), ((1842, 330), (1500, 120), (960, 566))
def rastro(nome, b, t0, t1, larg):
    e, d = [], []
    for k in range(25):
        u = k/24; x, y, tx, ty = espinha(b, t0+(t1-t0)*u); w = larg*u**.8
        e.append((x-960+ty*w, y-540-tx*w)); d.append((x-960-ty*w, y-540+tx*w))
    grava(nome, f'<path d="{P(e + d[::-1])}" fill="@papel" fill-opacity=".55"/>', 1920, 1080)
for k, (a, b) in enumerate(((0, .3), (.05, .55), (.25, .8), (.5, .97), (.75, .99))): rastro(f'rastro_ida{k}', IDA, a, b, 34)
for k, (a, b) in enumerate(((0, .4), (.15, .8), (.5, .99))): rastro(f'rastro_volta{k}', VOLTA, a, b, 40)
raio = lambda k, r1, r2: r1 if k % 2 else r2*(1 + .09*((k*7) % 5 - 2))
pontas = lambda n, r1, r2, fase=0: [(raio(k, r1, r2)*math.cos(math.pi*k/n+fase), raio(k, r1, r2)*math.sin(math.pi*k/n+fase)) for k in range(2*n)]
grava('estrela', f'<path d="{P(pontas(13, 210, 330))}" fill="@laranja" stroke="@linha" stroke-width="11" stroke-linejoin="round"/><path d="{P(pontas(13, 150, 240, .1))}" fill="@amarelo"/>', 900, 900)

# ---------------------------------------------------------------- o que voa do buraco
grava('papel1', '<g stroke="@linha" stroke-width="8" stroke-linejoin="round" stroke-linecap="round"><path d="M-62 -78 Q0 -92 60 -76 L70 80 Q6 66 -56 84 Z" fill="@papel"/><path d="M-38 -46 Q0 -54 38 -46 M-36 -14 Q2 -22 42 -14 M-34 18 Q0 10 20 14" fill="none" stroke="@cinza" stroke-width="7"/></g>', 240, 240)
grava('papel2', '<g stroke="@linha" stroke-width="8" stroke-linejoin="round" stroke-linecap="round"><path d="M-66 -70 L36 -78 L66 -48 L62 78 L-60 74 Z" fill="@azulc"/><path d="M36 -78 L34 -46 L66 -48 Z" fill="@papel"/><path d="M-36 40 V6 M-10 40 V-20 M16 40 V-4" fill="none" stroke="@azul" stroke-width="13"/></g>', 240, 240)
grava('papel3', '<g stroke="@linha" stroke-width="8" stroke-linejoin="round"><path d="M-52 -20 L-20 -56 L26 -48 L58 -10 L44 38 L4 56 L-44 40 Z" fill="@papel"/><path d="M-20 -56 L-6 -8 L58 -10 M-6 -8 L-44 40 M-6 -8 L18 18 L4 56" fill="none" stroke-width="5"/></g>', 200, 200)
grava('pao', '<g stroke="@linha" stroke-width="10" stroke-linejoin="round" stroke-linecap="round"><path d="M-98 26 C-112 -40 -52 -86 6 -82 C66 -80 108 -34 98 28 C90 72 -86 74 -98 26 Z" fill="@amarelo"/><path d="M-94 34 C-60 48 60 48 95 32 C86 72 -82 72 -94 34 Z" fill="@laranja" stroke="none"/><path d="M-98 26 C-112 -40 -52 -86 6 -82 C66 -80 108 -34 98 28 C90 72 -86 74 -98 26 Z" fill="none"/><path d="M-46 -34 q18 -14 30 2 q14 14 26 -4 M20 6 q14 12 28 0 M-60 6 q12 8 20 2" fill="none" stroke="@madeira" stroke-width="8"/><ellipse cx="46" cy="-40" rx="10" ry="7" fill="@madeira" stroke="none"/><path d="M-66 -34 Q-46 -62 -14 -66" fill="none" stroke="@papel" stroke-width="9"/></g>', 300, 240)
mim = open(ARTE + '/personagens/mimosa.svg').read(); toe = open(ARTE + '/personagens/toezim.svg').read(); cad = open(ARTE + '/personagens/cadeira-7.svg').read()
def grupo(s, gid, sem=()):
    i, f = _acha(s, gid); t = s[i:f]
    for x in sem:
        a, b = _acha(t, x); t = t[:a] + t[b:]
    return t
def defs(s): m = re.search(r'<defs>(.*?)</defs>', s, re.S); return m.group(1) if m else ''
grava('figurinha', f'<g stroke="@linha" stroke-width="9" stroke-linejoin="round"><rect x="-82" y="-108" width="164" height="216" rx="14" fill="@papel"/><rect x="-66" y="-92" width="132" height="146" fill="@verde" stroke-width="6"/><rect x="-66" y="66" width="132" height="24" rx="6" fill="@magenta" stroke-width="6"/></g><g transform="translate(-68 -90) scale(.285)">{grupo(mim, "cabeca", ("samambaia", "sino"))}</g>', 280, 280, defs(mim))

# ---------------------------------------------------------------- vultos: silhueta escura, e os olhos à parte para piscar
def vulto(nome, s, partes, olhos, pivo, polhos, lado=1100):
    corpo = ''.join(grupo(s, g, sem) for g, sem in partes)
    corpo = re.sub(r'fill="#[0-9a-f]{6}"', 'fill="@linha"', corpo); corpo = re.sub(r'stroke="#[0-9a-f]{6}"', 'stroke="@linha"', corpo)
    corpo = re.sub(r' (fill|stroke)-opacity="[^"]*"', '', corpo)
    grava('vulto_' + nome, f'<g transform="translate({-pivo[0]} {-pivo[1]})"><g transform="translate(-5 -9)">{corpo.replace("@linha", "@roxo")}</g>{corpo}</g>', lado, lado, defs(s))
    grava('olhos_' + nome, f'<g transform="translate({-polhos[0]} {-polhos[1]})" stroke="@linha" stroke-width="7" stroke-linejoin="round" stroke-linecap="round">{grupo(s, olhos)}</g>', 500, 300)
vulto('cadeira', cad, (('encosto', ('numero', 'olhos', 'boca')), ('bracos', ())), 'olhos', (320, 420), (320, 270))
vulto('toezim', toe, (('cabeca', ('olhos', 'sobrancelhas', 'boca', 'nariz')),), 'olhos', (312, 390), (314, 231))
vulto('mimosa', mim, (('cabeca', ('olhos', 'boca', 'sino')),), 'olhos', (320, 340), (254, 234))
import shutil; shutil.copy(ARTE + '/videos/final-07/pecas/cursor.svg', PC + 'cursor_mao.svg')   # o jogador: sem rosto
if __name__ == '__main__': print(len(os.listdir(PC)), 'peças em', PC)
