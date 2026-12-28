#!/usr/bin/env python3
"""Vídeo "TremOS ligando": 1920x1080, 60 quadros/s, 360 quadros (6 s). Três sistemas brigam pela tela e viram um só, torto.
A trombada é no quadro 266 (4,43 s). Mexer no tempo = mudar os números abaixo e rodar refaz.sh. Editável: tremos.anicraft."""
import json, os, sys
AQUI = os.path.dirname(os.path.abspath(__file__)); ARTE = os.path.dirname(AQUI)
sys.path.insert(0, ARTE + '/ferramentas')
from anicraft import Cena
N, TROMBA = 360, 266
U, T, Q = 26, 80, 126                                # quando cada um entra
c = Cena(AQUI + '/tremos.anicraft', 1920, 1080, 60, N)
for p in ('marcas', 'pecas-tremos'):
    for f in sorted(os.listdir(f'{AQUI}/{p}')):
        if f.endswith('.svg'): c.lib(f[:-4], f'{AQUI}/{p}/{f}')
K = c.camada
K('fundo', 'escuro', 0, N, [(0, dict(x=960, y=540), None)])
K('luzinha', 'luzinha', 12, U+12, [(12, dict(x=960, y=540, sx=.2, sy=.2, a=0), 'QuadOut'), (17, dict(sx=1.25, sy=1.25, a=100), 'QuadInOut'), (22, dict(sx=1, sy=1), None)])

# ---------------------------------------------------------------- os painéis: (centro x, largura) de cada um ao longo da briga
CHEIO, MEIO, TERCO = 1, .5, 1/3
def painel(nome, entra, chaves): K('painel_' + nome, 'painel_' + nome, entra, TROMBA+1, [(q, dict(x=x, y=y, sx=s, sy=1), cv) for q, x, y, s, cv in chaves])
F1, F2, F3 = 236, 246, 256                           # empurrões: um alarga, os outros devolvem, todos trombam
def grupo(n, ini, ch): K('g_' + n, 'nulo', ini, TROMBA+2, ch)
B1, B2 = .95, 1.32
grupo('uaindows', U, [(U, dict(x=960, y=560, sx=B2, sy=B2), None), (T, {}, 'QuadOut'), (T+10, dict(x=480, sx=1.1, sy=1.1), None), (Q+4, {}, 'SineInOut'), (Q+26, dict(x=320, sx=B1, sy=B1), None),
    (F1, {}, 'QuadOut'), (F1+5, dict(x=235, sx=.72, sy=1.02, r=-3), None), (F2, {}, 'QuadOut'), (F2+5, dict(x=400, sx=1.08, sy=1.02, r=5), None), (F3, {}, 'QuadIn'), (TROMBA, dict(x=860, sx=.8, sy=1.15, r=14), None)])
grupo('trenux', T, [(T, dict(x=2700, y=560, sx=1.1, sy=1.1), 'QuadOut'), (T+10, dict(x=1440), None), (Q+4, {}, 'SineInOut'), (Q+26, dict(x=1600, sx=B1, sy=B1), None),
    (F1, {}, 'QuadOut'), (F1+5, dict(x=1685, sx=.72, sy=1.02, r=3), None), (F2, {}, 'QuadOut'), (F2+5, dict(x=1520, sx=1.08, sy=1.02, r=-5), None), (F3, {}, 'QuadIn'), (TROMBA, dict(x=1060, sx=.8, sy=1.15, r=-14), None)])
grupo('queijintosh', Q, [(Q, dict(x=960, y=560, sx=B1, sy=B1), None), (F1, {}, 'QuadOut'), (F1+5, dict(sx=1.2, sy=1.0), None), (F2, {}, 'QuadOut'), (F2+5, dict(sx=.62, sy=1.12), None), (F3, {}, 'QuadIn'), (TROMBA, dict(sx=.3, sy=1.3), None)])
painel('trenux', T, [(T, 2880, 540, 1, 'QuadOut'), (T+10, 1440, 540, .52, 'QuadOut'), (T+14, 1440, 540, .5, None), (Q+4, 1440, 540, .5, 'SineInOut'), (Q+26, 1600, 540, 1/3, None),
    (F1, 1600, 540, 1/3, 'QuadOut'), (F1+5, 1685, 540, .245, None), (F2, 1685, 540, .245, 'QuadOut'), (F2+5, 1535, 540, .401, None), (F3, 1535, 540, .401, 'QuadIn'), (TROMBA, 1440, 540, .5, None)])
K('linhas_trenux', 'linhas', T, 180, [(T, dict(x=-40, y=700), 'Linear'), (179, dict(y=-460), None)], 'g_trenux')
painel('uaindows', U, [(U, -960, 540, 1, 'QuadOut'), (U+10, 985, 540, 1, 'QuadOut'), (U+14, 960, 540, 1, None), (T, 960, 540, 1, 'QuadOut'), (T+10, 480, 540, .5, None), (Q+4, 480, 540, .5, 'SineInOut'), (Q+26, 320, 540, 1/3, None),
    (F1, 320, 540, 1/3, 'QuadOut'), (F1+5, 235, 540, .245, None), (F2, 235, 540, .245, 'QuadOut'), (F2+5, 385, 540, .401, None), (F3, 385, 540, .401, 'QuadIn'), (TROMBA, 480, 540, .5, None)])
painel('queijintosh', Q, [(Q, 960, -600, .28, 'SineInOut'), (Q+26, 960, 540, 1/3, None),
    (F1, 960, 540, 1/3, 'QuadOut'), (F1+5, 960, 540, .51, None), (F2, 960, 540, .51, 'QuadOut'), (F2+5, 960, 540, .198, None), (F3, 960, 540, .198, 'QuadIn'), (TROMBA, 960, 540, .02, None)])

# ---------------------------------------------------------------- o conteúdo de cada um pende de uma peça invisível
def salta(n, sym, q, x, y, pai, esc=1, fim=TROMBA+2, r=0):
    K(n, sym, q, fim, [(q, dict(x=x, y=y, sx=esc*.2, sy=esc*.2, r=r-8), 'QuadOut'), (q+5, dict(sx=esc*1.14, sy=esc*1.14, r=r+3), 'QuadInOut'), (q+10, dict(sx=esc*.96, sy=esc*.97, r=r), 'QuadInOut'), (q+14, dict(sx=esc, sy=esc), None)], pai)
YM, YN, YB = -230, 0, 140
IG = [(184+4*k, .12 + .88*min(1, v)) for k, v in enumerate((0, .1, .16, .32, .36, .52, .6, .66, .82, .9, 1))]   # os três carregam IGUAL, no mesmo quadro
def barra(n, q, fase, y=YB):
    pai = 'g_' + n; salta('barra_' + n, 'barra', q, 0, y, pai)
    K('cheio_' + n, 'cheio', q+8, TROMBA+2, [(q+8, dict(x=-180, y=y, sx=.02, sy=1), 'Linear')] + [(a, dict(sx=v), 'QuadOut') for a, v in fase + IG[:-1]] + [(IG[-1][0], dict(sx=IG[-1][1]), None)], pai)
salta('marca_uaindows', 'uaindows', U+10, 0, YM, 'g_uaindows')
salta('nome_uaindows', 'nome-uaindows', U+15, 0, YN, 'g_uaindows')
barra('uaindows', U+20, [(U+31, .55), (U+36, .99), (T+2, .99), (T+8, .3), (T+20, .7), (Q, .7), (Q+6, .4)])
K('marca_trenux', 'trenux', T, TROMBA+2, [(T, dict(x=640, y=YM), 'QuadOut'), (T+15, dict(x=-34, r=-3), 'QuadInOut'), (T+21, dict(x=6, r=1.5), 'QuadInOut'), (T+26, dict(x=0, r=0), None)], 'g_trenux')
K('nome_trenux', 'nome-trenux', T+12, TROMBA+2, [(T+12, dict(x=0, y=YN), None)], 'g_trenux')
barra('trenux', T+18, [(T+30, .2), (T+38, .45), (Q+14, .45), (Q+24, .8)])
# o do meio: a mesma barrinha, com luz de vitrine, pedestal, cordão e preço
G = 'g_queijintosh'; q = Q+14
K('luz', 'luz', q+12, TROMBA+2, [(q+12, dict(x=0, y=-40, a=0), 'SineInOut'), (q+24, dict(a=100), None)], G)
K('pedestal', 'pedestal', q-10, TROMBA+2, [(q-10, dict(x=0, y=900), 'QuadOut'), (q+14, dict(y=YB+80-8), 'SineInOut'), (q+20, dict(y=YB+80), None)], G)
K('marca_queijintosh', 'queijintosh', q, TROMBA+2, [(q, dict(x=0, y=YM-520), 'SineInOut'), (q+22, dict(y=YM+6), 'SineInOut'), (q+30, dict(y=YM), None)], G)
K('nome_queijintosh', 'nome-queijintosh', q+14, TROMBA+2, [(q+14, dict(x=0, y=YN, a=0), 'SineInOut'), (q+28, dict(a=100), None)], G)
K('barra_queijintosh', 'barra', q-4, TROMBA+2, [(q-4, dict(x=0, y=YB-460), 'SineInOut'), (q+18, dict(y=YB), None)], G)
K('cheio_queijintosh', 'cheio', q+22, TROMBA+2, [(q+22, dict(x=-180, y=YB, sx=.02), 'SineInOut')] + [(a, dict(sx=v), 'QuadOut') for a, v in IG[:-1]] + [(IG[-1][0], dict(sx=IG[-1][1]), None)], G)
P0 = 170
def preco(n, qd, x, y, amp, e=1):
    K('preco_' + n, 'preco_' + n, qd, TROMBA+2, [(qd, dict(x=x, y=y-30, sx=.5, sy=.3, r=-amp), 'QuadOut'), (qd+5, dict(y=y, sx=e*1.05, sy=e*1.1, r=amp), 'SineInOut'), (qd+15, dict(sx=e, sy=e, r=-amp*.7), 'SineInOut'), (qd+26, dict(r=amp*.45), 'SineInOut'), (qd+38, dict(r=-amp*.25), 'SineInOut'), (qd+50, dict(r=0), None)], 'g_' + n)
preco('queijintosh', P0, 0, YB+40, 7); preco('uaindows', P0+8, 110, YB+20, 12, 1.25); preco('trenux', P0+12, -110, YB+20, 12, 1.25)
for k, (x, y, qd, e) in enumerate(((190, YM-70, P0-8, 1), (-196, YM+40, P0+4, .7), (205, YB+70, P0+16, .8))):
    K(f'brilho{k+1}', 'brilho', qd, qd+22, [(qd, dict(x=x, y=y, sx=.05, sy=.05, r=0), 'QuadOut'), (qd+8, dict(sx=e, sy=e, r=25), 'QuadIn'), (qd+21, dict(sx=.05, sy=.05, r=60), None)], G)

# ---------------------------------------------------------------- trombada: nuvem, e dela sai o TremOS
K('poeira', 'poeira', TROMBA-3, TROMBA+27, [(TROMBA-3, dict(x=960, y=520, sx=.3, sy=.3), 'QuadOut'), (TROMBA+3, dict(sx=1.1, sy=1.0, r=5), 'QuadInOut'), (TROMBA+9, dict(sx=1.0, sy=1.08, r=-4), 'QuadInOut'), (TROMBA+15, dict(sx=1.08, sy=.98, r=4, a=100), 'QuadIn'), (TROMBA+26, dict(sx=1.4, sy=1.2, r=8, a=0), None)])
for k, (dx, dy, e) in enumerate(((-560, -240, .9), (590, -200, .8), (-500, 260, .7), (540, 280, .9), (0, -400, .7))):
    K(f'estrela{k+1}', 'estrela', TROMBA+1, TROMBA+17, [(TROMBA+1, dict(x=960+dx*.5, y=520+dy*.5, sx=.2, sy=.2), 'QuadOut'), (TROMBA+9, dict(x=960+dx, y=520+dy, sx=e, sy=e, r=30), 'QuadIn'), (TROMBA+16, dict(x=960+dx*1.15, y=520+dy*1.15, sx=.1, sy=.1, r=60), None)])
nome = json.load(open(AQUI + '/nomes.json'))['tremos']; larg = [150, 142, 142, 188, 196, 150]; esc = 1.25
xs, x = [], 0
for i in range(len(nome)): w = larg[i % 6]; w *= esc; xs.append(x + w/2); x += w
tortas, altos = (-7, 5, -4, 6, -6, 8), (4, -8, 10, -6, 6, -12)
K('marca_tremos', 'tremos', TROMBA+8, N, [(TROMBA+8, dict(x=960, y=520, sx=.2, sy=.2, r=-30), 'QuadOut'), (TROMBA+16, dict(y=215, sx=1.35, sy=1.5, r=9), 'QuadIn'), (TROMBA+22, dict(y=304, sx=1.45, sy=1.1, r=-7), 'QuadOut'), (TROMBA+28, dict(y=276, sx=1.24, sy=1.33, r=-2), 'QuadInOut'), (TROMBA+34, dict(y=286, sx=1.3, sy=1.28, r=-4), None)])
for i, l in enumerate(nome):
    qd = TROMBA+10 + i*3; px = 960 - x/2 + xs[i]; py = 640 + altos[i % 6]; r = tortas[i % 6]
    K(f'letra{i+1}_{l}', f'nome-tremos-{i+1}', qd, N, [(qd, dict(x=960+(px-960)*.3, y=560, sx=.25, sy=.25, r=-r*6), 'QuadOut'), (qd+6, dict(x=px, y=py-120, sx=esc*1.05, sy=esc*1.28, r=-r), 'QuadIn'), (qd+11, dict(y=py+16, sx=esc*1.2, sy=esc*.78, r=r*1.5), 'QuadOut'), (qd+16, dict(y=py-16, sx=esc*.95, sy=esc*1.08, r=r*.7), 'QuadInOut'), (qd+21, dict(y=py, sx=esc, sy=esc, r=r), None)])
qd = TROMBA+32
for i, (px, r, dy) in enumerate(((780, -3, 4), (962, 2, -5), (1142, 0, 0))):
    ch = [(qd+3*i, dict(x=px, y=1160, r=r*4), 'QuadOut'), (qd+3*i+8, dict(y=880+dy, r=r), 'QuadInOut'), (qd+3*i+12, dict(y=890+dy), None)]
    if i == 2: ch += [(qd+24, {}, 'QuadIn'), (qd+31, dict(x=1132, y=912, r=26), 'QuadOut'), (qd+36, dict(r=17), 'SineInOut'), (qd+42, dict(r=20), None)]     # o último pedaço despenca e fica pendurado
    K(f'pedaco{i+1}', f'pedaco{i+1}', qd+3*i, N, ch)
for i, (px, r) in enumerate(((871, 8), (1050, -14))): K(f'fita{i+1}', 'fita', qd+16+3*i, N, [(qd+16+3*i, dict(x=px, y=888, sx=1.6, sy=1.6, r=r+20), 'QuadIn'), (qd+20+3*i, dict(sx=.9, sy=.9, r=r), 'QuadOut'), (qd+23+3*i, dict(sx=1, sy=1), None)])
K('apaga', 'escuro', 346, N, [(346, dict(x=960, y=540, a=0), 'SineInOut'), (359, dict(a=100), None)])
c.camera([(0, 100, 0, 0), (F1, 100, 0, 0), (F1+3, 100, 5, 0), (F1+6, 100, 0, 0), (F2, 100, 0, 0), (F2+3, 100, -6, 0), (F2+6, 100, 0, 0), (TROMBA, 100, 4, 9), (TROMBA+3, 100, -6, -8), (TROMBA+6, 100, 6, 6), (TROMBA+9, 100, -4, -4), (TROMBA+12, 100, 2, 2), (TROMBA+16, 100, 0, 0)])
print('camadas', len(c.cam), 'chaves', c.chaves)
c.salva()
