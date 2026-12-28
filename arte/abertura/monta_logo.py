#!/usr/bin/env python3
"""Vídeo do logo "o anexo que faltava": 1920x1080, 60 quadros/s, 216 quadros (3,6 s). A batida é no quadro 108 (1,8 s).
Mexer no tempo = mudar os números abaixo e rodar refaz.sh. O resultado editável é logo.anicraft."""
import json, math, os, sys
AQUI = os.path.dirname(os.path.abspath(__file__)); ARTE = os.path.dirname(AQUI)
sys.path.insert(0, ARTE + '/ferramentas')
from anicraft import Cena
from desenha import IDA, VOLTA, espinha
N, BATE = 216, 108
c = Cena(AQUI + '/logo.anicraft', 1920, 1080, 60, N)
for f in sorted(os.listdir(AQUI + '/pecas')): c.lib(f[:-4], AQUI + '/pecas/' + f)
K = c.camada

K('fundo', 'fundo', 0, N, [(0, dict(x=960, y=540), None)])
# ---------------- vultos: sobem por trás da barra, piscam, seguem o logo com os olhos e somem
for nome, x, y, esc, q, dx, dy in (('mimosa', 1610, 985, .74, 160, -66, -106), ('cadeira', 262, 962, .72, 154, 0, -150), ('toezim', 770, 1046, .66, 166, 2, -159)):
    sobe = [(q, dict(x=x, y=y+430, sx=esc, sy=esc*1.12), 'QuadOut'), (q+9, dict(y=y-26, sx=esc*.95, sy=esc*1.08), 'QuadInOut'), (q+16, dict(y=y, sx=esc*1.03, sy=esc*.96), 'QuadInOut'), (q+22, dict(sx=esc, sy=esc), None),
            (193, {}, 'QuadIn'), (196, dict(y=y+16, sy=esc*.95), 'QuadIn'), (206, dict(y=y+440, sy=esc*1.1), None)]
    K('vulto_' + nome, 'vulto_' + nome, q, 207, sobe)
    K('olhos_' + nome, 'olhos_' + nome, q, 207, [(q, dict(x=dx, y=dy), None), (q+24, {}, 'Linear'), (q+26, dict(sy=.1), 'Linear'), (q+28, dict(sy=1), 'QuadOut'), (min(q+34, 192), dict(y=dy-6), None)], 'vulto_' + nome)

# ---------------- o que voa do buraco: x reto, y com peso
def voa(nome, sym, q0, x0, y0, vx, vy, g, giro, esc, balanco=0, passo=5):
    ch, q = [], q0
    while q < N:
        t = q - q0; x = x0 + vx*t + balanco*math.sin(t/7); y = y0 + vy*t + g*t*t/2; e = esc*min(1, .35 + t/12)
        ch.append((q, dict(x=x, y=y, sx=e, sy=e, r=giro*t + (balanco*.4*math.sin(t/6) if balanco else 0)), 'Linear'))
        if y > 1300 or x < -200 or x > 2120: break
        q += passo
    K(nome, sym, q0, min(q0 + passo*(len(ch)-1) + 1, N), ch[:-1] + [(ch[-1][0], ch[-1][1], None)])
ox, oy = 960, 590
voa('voa_papel1', 'papel1', BATE+2, ox-80, oy, -15, -20, .62, -3.4, 1.05, 24)
voa('voa_papel2', 'papel2', BATE+3, ox+110, oy, 16, -22, .66, 4.2, 1.05, 20)
voa('voa_papel3', 'papel3', BATE+2, ox+40, oy, 5, -27, .74, 8, .9)
voa('voa_papel4', 'papel1', BATE+6, ox-40, oy, -7, -25, .66, 5, .8, 30)
voa('voa_papel5', 'papel2', BATE+9, ox+60, oy, 21, -14, .6, -6, .8, 16)
voa('voa_papel6', 'papel3', BATE+7, ox-60, oy, -21, -13, .62, -9, .8)

# ---------------- o conjunto do logo: tudo pende desta peça invisível
LX, LY = 960, 480; FX, FY, FE = 542, 268, .625       # posição e tamanho finais: as mesmas do menu
tecla = [30, 34, 38, 42, 46, 53, 57]                  # um quadro por letra; o vão de 46 a 53 é o espaço
base = [(0, dict(x=LX, y=LY+900, sx=.96, sy=1.06), 'QuadOut'), (15, dict(y=LY-24, sx=.99, sy=1.03), 'QuadInOut'), (22, dict(y=LY+5, sx=1.012, sy=.985), 'QuadInOut'), (28, dict(y=LY, sx=1, sy=1), None)]
base += [(q + d, dict(y=LY + v), None) for q in tecla for d, v in ((0, 3), (2, 0))]
base += [(62, dict(y=LY, r=0), None), (BATE, dict(y=LY+30, sx=1.07, sy=.86, r=1.5), 'Linear'), (BATE+3, dict(y=LY+38, sx=1.09, sy=.84, r=2), 'QuadOut'), (BATE+9, dict(y=LY-34, sx=.95, sy=1.08, r=-4), 'QuadInOut'),
         (BATE+16, dict(y=LY-6, sx=1.02, sy=.97, r=-1.4), 'QuadInOut'), (BATE+24, dict(y=LY-22, sx=.985, sy=1.0, r=-2.6), 'SineInOut'), (BATE+48, dict(y=LY-34, sx=.95, sy=.95, r=-2), 'SineInOut'),
         (188, dict(y=LY-34, sx=.95, sy=.95, r=-2), 'QuadInOut'), (194, dict(x=LX+26, y=LY-10, sx=.99, sy=.89, r=1.5), 'QuadIn'), (199, dict(x=LX-190, y=LY-150, sx=.84, sy=.76, r=-6), 'QuadOut'),
         (205, dict(x=FX-22, y=FY-16, sx=FE*.95, sy=FE*1.06, r=-3.5), 'QuadInOut'), (209, dict(x=FX+4, y=FY+4, sx=FE*1.02, sy=FE*.975, r=-1.5), 'QuadInOut'), (213, dict(x=FX, y=FY, sx=FE, sy=FE, r=-2), None)]
K('logo', 'nulo', 0, N, base)
K('janela', 'janela', 0, N, [(0, dict(x=0, y=0), None), (BATE, dict(sym='janela_torta'), None)], 'logo')
VAGA = 118
K('vaga', 'vaga', 0, BATE, [(0, dict(x=0, y=VAGA), None), (64, dict(sym='vaga_acesa', sx=1, sy=1), 'QuadOut'), (69, dict(sx=1.05, sy=1.08), 'QuadInOut'), (76, dict(sx=1, sy=1), None), (78, dict(sym='vaga'), None)], 'logo')

# ---------------- SEGUE EM: uma tecla por letra
larg = dict(S=100, E=96, G=108, U=116, M=142); texto = 'SEGUE EM'; ESC, VAO = 1.05, 21
tot = sum(larg.get(l, 46) for l in texto) + VAO*(len(texto)-1); x = -tot/2; pos = []
for l in texto:
    w = larg.get(l, 46); pos.append((l, (x + w/2)*ESC, (x + w + VAO/2)*ESC)); x += w + VAO
YR = -112; tortas = (-4, 3, -2, 5, -3, 4, -4); subidas = (6, -8, 4, -6, 8, -8, 5)
caret = [(28, dict(x=-tot/2*ESC-14, y=YR), None)]; n = 0
for l, px, fim in pos:
    if l == ' ': caret.append((49, dict(x=fim), None)); continue
    q = tecla[n]; caret.append((q, dict(x=fim), None)); h = BATE + 3 + n*2; r, s = tortas[n], subidas[n]
    K(f'seg{n+1}_{l}', 'rep_' + l, q, N, [(q, dict(x=px, y=YR-10, sx=ESC*1.18, sy=ESC*1.18), 'QuadOut'), (q+2, dict(y=YR+4, sx=ESC*1.04, sy=ESC*.9), 'QuadInOut'), (q+5, dict(y=YR, sx=ESC, sy=ESC), None),
        (BATE, dict(y=YR+8, sx=ESC*1.05, sy=ESC*.8), None), (h, {}, 'QuadOut'), (h+7, dict(y=YR-46, sx=ESC*.94, sy=ESC*1.14, r=-r*2.2), 'QuadIn'), (h+14, dict(y=YR+s+6, sx=ESC*1.08, sy=ESC*.88, r=r*1.4), 'QuadInOut'), (h+20, dict(y=YR+s, sx=ESC, sy=ESC, r=r), None)], 'logo')
    n += 1
caret += [(q, dict(a=a), None) for q, a in ((64, 0), (76, 100), (90, 0))]
K('caret', 'caret', 28, 100, caret, 'logo')

# ---------------- ANEXO: sai do buraco, uma letra de cada vez, e cai em cima da janela
SAI = [112, 117, 122, 127, 132]; YA = 176
final = dict(A=(-528, 6, -7), N=(-272, -12, 4), E=(-42, 8, -5), X=(206, -8, 6), O=(490, 4, -6))
def letra(l, q, pai='logo'):
    px, dy, r = final[l]; py = YA + dy; bx = px*.12
    K('anx_' + l, 'anx_' + l, q, N, [(q, dict(x=bx, y=150, sx=.12, sy=.16, r=-r*8), 'QuadOut'), (q+3, dict(x=bx + (px-bx)*.45, y=-20, sx=.62, sy=1.0, r=-r*4), 'QuadOut'), (q+8, dict(x=px*1.0, y=py-170, sx=1.1, sy=1.3, r=-r*1.6), 'QuadIn'),
        (q+13, dict(x=px, y=py+20, sx=1.22, sy=.74, r=r*1.5), 'QuadOut'), (q+18, dict(y=py-26, sx=.93, sy=1.12, r=r*.6), 'QuadInOut'), (q+23, dict(y=py+4, sx=1.03, sy=.96, r=r*1.1), 'QuadInOut'), (q+28, dict(x=px, y=py, sx=1, sy=1, r=r), None)], pai)
for l, q in zip('ANE', SAI): letra(l, q)

# ---------------- o clipe pendurado: a volta de fora passa por trás do X, a de dentro pela frente
hx, hy = 236, 276; q0 = SAI[3] + 6
bal = [(q0, dict(x=hx-60, y=hy-330, sx=.8, sy=1.2, r=-150), 'QuadIn'), (q0+8, dict(x=hx, y=hy, sx=1.4, sy=1.12, r=-70), 'QuadOut')]
for k, q in enumerate(range(q0+18, 186, 12)): bal.append((q, dict(sx=1.25, sy=1.29, r=(52, -38, 27, -19, 13, -9, 6)[k % 7]), 'SineInOut'))
bal += [(188, dict(r=4, sy=1.25), 'SineInOut'), (195, dict(r=-10), 'QuadInOut'), (202, dict(r=46), 'SineInOut'), (208, dict(r=-9), 'SineInOut'), (213, dict(r=5), None)]
K('clipe_tras', 'clipe_tonto_tras', q0, N, bal, 'logo')
letra('X', SAI[3])
letra('O', SAI[4])
K('clipe_frente', 'clipe_tonto_frente', q0, N, bal, 'logo')

K('barra', 'barra', 0, N, [(0, dict(x=960, y=540), None)])
# ---------------- o arremesso
PX, PY = 530, 1004; E = 1.32
puxa = [(72 + 2*k, dict(sym=f'clipe_puxa{k}'), None) for k in range(1, 9)] + [(89, dict(x=PX-5, y=PY+2), None), (91, dict(x=PX+4, y=PY), None)]
K('clipe_parado', 'clipe_serio', 0, 92, [(0, dict(x=PX, y=PY, sx=E, sy=E), None), (30, {}, 'SineInOut'), (46, dict(sy=E*1.03), 'SineInOut'), (60, dict(sy=E), None), (66, dict(sym='clipe_pego'), 'QuadOut'), (69, dict(sym='clipe_serio', sy=E*1.08, sx=E*.95), None), (72, dict(sy=E, sx=E), None)] + puxa)
mao = [(54, dict(x=60, y=1130, sx=1.25, sy=1.25), 'QuadOut'), (65, dict(x=PX+2, y=PY-262), None), (66, dict(y=PY-228), None), (69, dict(y=PY-280), None), (72, dict(y=PY-262), None)]
mao += [(72 + 2*k, dict(x=PX - (335*E+34)*k/8, y=PY + (-200 + 96*k/8)*E - 10), None) for k in range(1, 9)] + [(89, dict(x=PX-335*E-34-5), None), (91, dict(x=PX-335*E-34+4), None)]
K('rastro_ida', 'rastro_ida0', 92, 103, [(92, dict(x=960, y=540), None), (94, dict(sym='rastro_ida1'), None), (96, dict(sym='rastro_ida2'), None), (98, dict(sym='rastro_ida3'), None), (100, dict(sym='rastro_ida4', a=70), None)])
K('rastro_volta', 'rastro_volta0', 103, 108, [(103, dict(x=960, y=540), None), (105, dict(sym='rastro_volta1'), None), (107, dict(sym='rastro_volta2'), None)])
def em(b, t): return espinha(b, t)
ida = []
for q in range(92, 99):
    t = (q - 91.4)/7.6; x, y, tx, ty = em(IDA, t); s = ('clipe_jato', 'clipe_jato', 'clipe_gira', 'clipe_gira2', 'clipe_gira', 'clipe_gira2', 'clipe_jato')[q-92]
    ida.append((q, dict(sym=s, x=x, y=y, sx=E, sy=E, r=math.degrees(math.atan2(ty, tx)) if 'jato' in s else -80*(q-94)), None))
borda = [(99, dict(sym='clipe_borda', x=1862, y=332, sx=E*.55, sy=E*1.35, r=0), 'QuadOut'), (102, dict(sx=E*.42, sy=E*1.5, x=1872), None)]
volta = []
for q in range(103, 108):
    t = ((q - 101.8)/6.2)**1.15; x, y, tx, ty = em(VOLTA, t); s = ('clipe_jato', 'clipe_gira', 'clipe_gira2', 'clipe_jato', 'clipe_jato')[q-103]
    volta.append((q, dict(sym=s, x=x, y=y, sx=E*(1.1 if 'jato' in s else 1), sy=E, r=math.degrees(math.atan2(ty, tx)) if 'jato' in s else 70*(q-103)), None))
K('estrela_borda', 'estrela', 99, 104, [(99, dict(x=1900, y=332, sx=.3, sy=.45), 'QuadOut'), (103, dict(sx=.55, sy=.75, r=12), None)])
K('estrela', 'estrela', BATE, BATE+6, [(BATE, dict(x=960, y=622, sx=.8, sy=.5), 'QuadOut'), (BATE+3, dict(sx=1.02, sy=.66, r=6), 'QuadIn'), (BATE+5, dict(sx=.6, sy=.3, r=10), None)])
K('clipe_voa', 'clipe_jato', 92, SAI[0]+2, ida + borda + volta + [(BATE, dict(sym='clipe_chato', x=960, y=622, sx=E*1.45, sy=E*.72, r=4), 'QuadOut'), (BATE+3, dict(sx=E*1.55, sy=E*.6), None)])
K('cursor', 'cursor_mao', 54, 112, mao + [(92, dict(x=PX-335*E-34+30, y=PY-104*E-10, r=14), 'QuadOut'), (96, dict(x=PX-335*E-34+70, y=PY-104*E-34, r=-10), 'QuadInOut'), (100, dict(x=PX-335*E-34+46, y=PY-104*E, r=0), 'QuadIn'), (111, dict(x=-90, y=1130), None)])
c.cam['x'] = 0
voa('voa_figurinha', 'figurinha', BATE+6, ox+20, oy, 13, -27, .72, 6.5, 1.15)
voa('voa_pao', 'pao', BATE+5, ox-30, oy, -13, -28, .72, -5, 1.25)
K('escuro', 'preto', 0, 22, [(0, dict(x=960, y=540, a=100), 'SineInOut'), (21, dict(a=0), None)])

# ---------------- tremor: até 10 px, uma vez só, um terço de segundo
c.camera([(0, 100, 0, 0), (99, 100, 5, 0), (102, 100, -3, 0), (105, 100, 0, 0), (BATE, 100, 3, 10), (BATE+3, 100, -5, -9), (BATE+6, 100, 6, 7), (BATE+9, 100, -4, -5), (BATE+12, 100, 3, 3), (BATE+15, 100, -1, -2), (BATE+18, 100, 0, 0)])

# ---------------- logo parado, sem fundo: o mesmo do último quadro. Serve ao menu e a "Menos movimento"
import re
def solta(nome, x, y, s, r):
    t = open(f'{AQUI}/pecas/{nome}.svg').read(); t = t[t.index('>')+1:t.rindex('</svg>')]; k = f'{nome}{abs(int(x))}'
    t = re.sub(r'id="(\w+)"', rf'id="{k}_\1"', t); t = re.sub(r'url\(#(\w+)\)', rf'url(#{k}_\1)', t)
    return f'<g transform="translate({x:.1f} {y:.1f}) rotate({r}) scale({s})">{t}</g>'
todo = solta('janela_torta', 0, 0, 1, 0)
for (l, px, _), r, s in zip([p for p in pos if p[0] != ' '], tortas, subidas): todo += solta('rep_' + l, px, YR+s, ESC, r)
anx = lambda l: solta('anx_' + l, final[l][0], YA + final[l][1], 1, final[l][2])
todo += anx('A') + anx('N') + anx('E') + solta('clipe_tonto_tras', hx, hy, 1.25, 5) + anx('X') + anx('O') + solta('clipe_tonto_frente', hx+.4, hy, 1.25, 5)
open(AQUI + '/logo.svg', 'w').write(f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="-740 -380 1500 960" width="1500" height="960"><title>Segue em Anexo</title>{todo}</svg>\n')
json.dump(dict(x=FX, y=FY, escala=FE, giro=-2, nota='centro (0,0) de logo.svg na tela de 1920x1080, no ultimo quadro do video'), open(AQUI + '/logo-no-menu.json', 'w'), indent=1)
print('camadas', len(c.cam), 'chaves', c.chaves)
c.salva()

# ---------------- fundo do menu: a mesma área de trabalho do último quadro, sem o logo. Sai do AniCraft para a cor ser idêntica
if len(sys.argv) > 1:
    d = Cena(sys.argv[1], 1920, 1080, 60, 2)
    for f in ('fundo', 'barra'): d.lib(f, f'{AQUI}/pecas/{f}.svg'); d.camada(f, f, 0, 2, [(0, dict(x=960, y=540), None)])
    d.salva()
