#!/usr/bin/env python3
"""Monta o final 4, Sem RH, "O pop-up do estreito", no AniCraft. 1280x720, 24 quadros/s, 712 quadros (29,7 s), sem som.
Rode por refaz.sh. O resultado editavel e final-04.anicraft; mexer no tempo = mudar os numeros abaixo (e os de som.py)."""
import os, sys, tempfile, math
AQUI = os.path.dirname(os.path.abspath(__file__)); ARTE = os.path.dirname(os.path.dirname(AQUI)); F7 = ARTE + '/videos/final-07/pecas/'
sys.path.insert(0, ARTE + '/ferramentas')
from anicraft import Cena
from partes import recorta
# A sala do chefe, B plantao, C0 satelite, C1 foto da corrente, D anuncio, E cara do chefe, F os dois lados, G chaveiro, H devolucao
N = 712; A0, B0, C0, C1, D0, E0, F0, G0, H0 = 0, 108, 154, 190, 246, 312, 382, 458, 596
c = Cena(AQUI + '/final-04.anicraft', 1280, 720, 24, N)
P = AQUI + '/pecas/'; T = tempfile.mkdtemp() + '/'
for n in 'cen_rua cen_sala visor mapa tarja_plantao cen_sat hud_sat anuncio cen_estreito cen_chaveiro balcao'.split(): c.lib(n, P + n + '.svg')
for n in 'cursor impacto fumaca carimbo holofote circulo'.split(): c.lib(n, F7 + n + '.svg')      # as mesmas do final 7
for n in 'plantao mesa_escura sala_chefe'.split(): c.lib(n, f'{ARTE}/cenario/{n}.svg')
c.lib('foto1', AQUI + '/foto1-ruim.jpg')
GE, GX, MI = ARTE + '/personagens/seu-geraldao.svg', F7 + 'geraldao_extras.svg', ARTE + '/personagens/mimosa.svg'
def parte(nome, arq, grupos, pivo, sem=()): recorta(arq, grupos, pivo, T + nome + '.svg', sem); c.lib(nome, T + nome + '.svg')
import re
for n in re.findall(r'<g id="(\w+)"', open(P + 'extras.svg').read()): parte(n, P + 'extras.svg', [n], (0, 0))
for n in ('ge_susto', 'ge_boca_o'): parte(n, F7 + 'conta_extras.svg', [n], (0, 0))
gc, g0 = (382, 380), (380, 720)
parte('g_pernas', GE, ['pernas'], g0); parte('g_corpo', GE, ['corpo'], g0); parte('g_braco', GE, ['braco_D'], (172, 436))
parte('g_cab', GE, ['cabeca'], gc, ['boca', 'olhos', 'sobrancelhas', 'bigode', 'nariz', 'suor'])
parte('g_olhos', GE, ['olhos'], (380, 200)); parte('g_sobr', GE, ['sobrancelhas'], (380, 160)); parte('g_boca', GE, ['boca'], (382, 340))
parte('g_bigode', GE, ['bigode'], (381, 310)); parte('g_nariz', GE, ['nariz'], (380, 240))
for k, p in dict(olhos_nervosos=(380, 200), pupilas=(380, 200), sobrancelhas_choro=(380, 160), boca_tremida=(382, 340), gota=(250, 116)).items(): parte('g_' + k, GX, [k], p)
MB = (560, 740); parte('mi_atras', MI, ['rabo'], (862, 300)); parte('mi_corpo', MI, ['pernas_tras', 'ubere', 'corpo', 'pernas_frente'], MB); parte('mi_cab', MI, ['cabeca'], (320, 340))
parte('mi_toda', MI, ['rabo', 'pernas_tras', 'ubere', 'corpo', 'pernas_frente', 'cabeca'], MB)
def K(nome, sym, ini, fim, chaves, pai=None):
    q = [k[0] for k in chaves]      # chave fora do plano ou repetida estraga a camada sem avisar: melhor parar aqui
    if q[0] != ini or q != sorted(set(q)) or q[-1] >= fim or fim > N: raise SystemExit(f'{nome}: chaves {q} nao cabem em {ini}..{fim-1}')
    return c.camada(nome, sym, ini, fim, chaves, pai)
def rel(p, pai): return dict(x=p[0] - pai[0], y=p[1] - pai[1])
def desce(nome, sym, ini, fim, x=640, y=62): K(nome, sym, ini, fim, [(ini, dict(x=x, y=-70), 'BackOut'), (ini+6, dict(y=y), None)])

# ---- Seu Geraldao. Bracos: a mao vai a um ponto (coordenadas do desenho dele) e o ombro e o cotovelo se ajeitam
L1, L2 = 118, 132; OMB = dict(D=(190, 442), E=(566, 442))    # D = lado esquerdo da tela
def junta(lado, alvo):
    dx, dy = alvo[0] - OMB[lado][0], alvo[1] - OMB[lado][1]; d = max(40, math.hypot(dx, dy)); est = max(1, d/(L1+L2-2)); d = min(d, L1+L2-2); s = 1 if lado == 'D' else -1
    fi = math.degrees(math.atan2(-dx, dy)); a = math.degrees(math.acos((L1*L1 + d*d - L2*L2)/(2*L1*d))); b = 180 - math.degrees(math.acos((L1*L1 + L2*L2 - d*d)/(2*L1*L2)))
    return fi + s*a, -s*b, est
def bracog(nome, lado, ini, fim, alvos, pai=None, mao='gb_punho', solto=None):
    """alvos: (quadro, (x, y)[, mao]); solto=(x, y, escala) desenha fora do corpo (para ficar atras dele)"""
    ch = []; M = [(alvos[0][0], mao)] + [(a[0], a[2]) for a in alvos if len(a) > 2]
    for (q0, p0, *_), (q1, p1, *_) in zip(alvos, alvos[1:]):
        n = max(1, (q1-q0)//2) if p0 != p1 else 1
        for i in range(n):
            u = i/n; u = u*u*(3-2*u); ch.append((round(q0 + (q1-q0)*i/n), (p0[0]+(p1[0]-p0[0])*u, p0[1]+(p1[1]-p0[1])*u)))
    ch.append(alvos[-1][:2]); J = []; ant = None
    for q, p in ch:
        a, b, e = junta(lado, p)
        if ant is not None: a += 360*round((ant - a)/360)
        ant = a; J.append((q, a, b, e))
    x0, y0, s = (OMB[lado][0]-g0[0], OMB[lado][1]-g0[1], 1) if not solto else (solto[0] + (OMB[lado][0]-g0[0])*solto[2], solto[1] + (OMB[lado][1]-g0[1])*solto[2], solto[2])
    cur = lambda q: 'Linear' if q != J[-1][0] else None
    K(nome, 'gb_sup', ini, fim, [(q, dict(x=x0, y=y0, sx=s, sy=s*e, r=a), cur(q)) for q, a, b, e in J], pai)
    K(nome + '_eixo', 'gb_cot', ini, fim, [(q, dict(x=0, y=L1, r=b), cur(q)) for q, a, b, e in J], nome)
    K(nome + '_ante', mao, ini, fim, [(q, dict(sym=m) if m != mao or q != ini else {}, None) for q, m in M], nome + '_eixo')
    K(nome + '_cot', 'gb_cot', ini, fim, [(ini, dict(x=0, y=L1), None)], nome)
def chefe(p, ini, fim, x, y, s, corpo=(), cabeca=(), olhos='g_olhos', ko=(), sobr='g_sobr', ks=(), boca='g_boca', kb=(), bigode=(), nariz=(), pernas=True):
    """monta corpo e rosto. Cada k* e uma lista de chaves a mais; a chave inicial ja vem pronta"""
    if pernas: K(p + 'pernas', 'g_pernas', ini, fim, [(ini, dict(x=x, y=y, sx=s, sy=s), None)])
    K(p + 'corpo', 'g_corpo', ini, fim, [(ini, dict(x=x, y=y, sx=s, sy=s), 'SineInOut')] + list(corpo))
    K(p + 'cabeca', 'g_cab', ini, fim, [(ini, dict(**rel(gc, g0), r=0), 'SineInOut')] + list(cabeca), p + 'corpo'); H = p + 'cabeca'
    K(p + 'olhos', olhos, ini, fim, [(ini, rel((380, 200), gc), None)] + list(ko), H)
    return H, dict(sobr=(sobr, ks), boca=(boca, kb), bigode=bigode, nariz=nariz)
def rosto(p, ini, fim, H, d):      # o que fica por cima dos olhos
    K(p + 'sobr', d['sobr'][0], ini, fim, [(ini, dict(x=-2, y=-220), None)] + list(d['sobr'][1]), H)
    K(p + 'boca', d['boca'][0], ini, fim, [(ini, dict(x=0, y=-40), None)] + list(d['boca'][1]), H)
    K(p + 'bigode', 'g_bigode', ini, fim, [(ini, dict(x=-1, y=-70), None)] + list(d['bigode']), H)
    K(p + 'nariz', 'g_nariz', ini, fim, [(ini, dict(x=-2, y=-140), None)] + list(d['nariz']), H)
def fala(ini, fim, abre='g_boca', fecha='g_boca_tremida', passo=4): return [(q, dict(sym=(abre, fecha)[i % 2], y=(-40, -34)[i % 2]), None) for i, q in enumerate(range(ini, fim, passo))]

# ------------------------------------------------ PLANO A: a gasolina muda tres vezes; ele esconde o carne
FLAG = 46                              # o cursor chega e ele percebe
K('A_rua', 'cen_rua', A0, B0, [(0, dict(x=640, y=360), None)])
PR = (12, 25, 37)
K('A_preco', 'preco1', A0, B0, [(0, dict(x=250, y=235), None)] + [k for i, q in enumerate(PR) for k in ((q-3, {}, 'QuadIn'), (q, dict(sy=.06), None), (q+1, dict(sym=f'preco{i+2}', sy=.06), 'BackOut'), (q+5, dict(sy=1), None))])
K('A_mimosa', 'mi_toda', 44, B0, [(44, dict(x=640, y=474, sx=.24, sy=.24), 'Linear')] + [(44+6*i, dict(x=640-34*i, y=474-4*(i % 2), r=(0, 1.5)[i % 2]), 'Linear') for i in range(1, 10)] + [(B0-1, dict(x=316, y=474, r=0), None)])
K('A_sala', 'cen_sala', A0, B0, [(0, dict(x=640, y=360), None)])
ax, ay, s = 1000, 620, .72
# o carne que escapa por tras dele
K('A_rolo', 'carne_rolo', FLAG+10, B0, [(FLAG+10, dict(x=1120, y=640, sx=.2, sy=.92), 'QuadOut'), (FLAG+24, dict(sx=.76), 'SineInOut'), (FLAG+30, dict(sx=.72), None), (FLAG+34, {}, 'QuadOut'), (FLAG+44, dict(sx=.96), 'SineInOut'), (FLAG+50, dict(sx=.93), None)])
bracog('A_bat', 'D', FLAG+4, B0, [(FLAG+4, (250, 560)), (B0-1, (250, 560))], solto=(ax, ay, s))
H, d = chefe('A_', A0, B0, ax, ay, s,
    [(14, dict(sy=s*1.015), 'SineInOut'), (28, dict(sy=s), 'SineInOut'), (FLAG-2, dict(sy=s*1.01), None), (FLAG, dict(sy=s*.93, sx=s*1.04), 'QuadOut'), (FLAG+4, dict(sy=s*1.05, sx=s*.97), 'QuadInOut'), (FLAG+9, dict(sy=s, sx=s), 'SineInOut')] + [(FLAG+9+12*i, dict(sy=s*(1, 1.015)[i % 2]), 'SineInOut') for i in range(1, 5)],
    [(10, dict(r=-7), 'SineInOut'), (24, dict(r=-4), 'SineInOut'), (38, dict(r=-8), None), (FLAG, dict(r=-10, sy=.94), 'QuadOut'), (FLAG+4, dict(r=5, sy=1.06), 'QuadInOut'), (FLAG+9, dict(r=0, sy=1), 'SineInOut')] + [(FLAG+15+8*i, dict(r=(-3, 3)[i % 2]), 'SineInOut') for i in range(6)],
    ko=[(FLAG, dict(sym='ge_susto'), None), (FLAG+12, dict(sym='g_olhos_nervosos'), None)],
    ks=[(FLAG, dict(sym='g_sobrancelhas_choro', y=-244), 'QuadOut'), (FLAG+12, dict(y=-226), None)],
    boca='g_boca', kb=[(FLAG, dict(sym='ge_boca_o', y=-30, sx=.8, sy=.7), None), (FLAG+10, dict(sym='g_boca', y=-40, sx=1, sy=1), None)] + [(q, dict(sx=(1, .8)[i % 2], sy=(1, .55)[i % 2]), None) for i, q in enumerate(range(FLAG+13, FLAG+40, 3))] + [(FLAG+42, dict(sym='g_boca_tremida', y=-34, sx=1, sy=1), None)],
    bigode=[(FLAG, dict(y=-80), 'QuadOut'), (FLAG+8, dict(y=-70), None)] + [(q, dict(r=(2, -2)[i % 2]), None) for i, q in enumerate(range(FLAG+13, FLAG+40, 3))] + [(FLAG+42, dict(r=0), None)])
K('A_pupilas', 'g_pupilas', FLAG+12, B0, [(FLAG+12, dict(x=-14, y=-180), None), (FLAG+24, {}, 'QuadInOut'), (FLAG+27, dict(x=8, y=-170), None), (FLAG+34, {}, 'QuadInOut'), (FLAG+37, dict(x=-14, y=-180), None)], H)
rosto('A_', A0, B0, H, d)
for n, (q, x, y) in enumerate(((FLAG+14, -120, -250), (FLAG+28, 128, -250), (FLAG+42, -126, -240))): K(f'A_suor{n+1}', 'g_gota', q, min(q+18, B0), [(q, dict(x=x, y=y, sx=.2, sy=.2), 'BackOut'), (q+5, dict(sx=1, sy=1), 'QuadIn'), (min(q+17, B0-1), dict(y=y+190, sy=1.2), None)], H)
al = [(0, (300, 560)), (10, (296, 540)), (24, (302, 552)), (38, (294, 542)), (FLAG, (300, 520)), (FLAG+3, (240, 540))]
pt = lambda p: dict(x=p[0]-g0[0], y=p[1]-g0[1])
K('A_pende', 'carne_pende', 0, FLAG+4, [(q, dict(**pt(p), **e), k) for (q, p), e, k in zip(al, (dict(sy=.12), dict(sy=.3), dict(sy=1.02, r=3), dict(sy=1, r=-3), dict(sy=1, r=4), dict(sy=.6, r=30)), ('QuadIn', 'QuadOut', 'SineInOut', 'QuadOut', 'QuadIn', None))], 'A_corpo')
K('A_capa', 'carne_capa', 0, FLAG+4, [(q, dict(**pt(p), r=r), 'SineInOut' if q < FLAG+3 else None) for (q, p), r in zip(al, (-4, 0, -4, 0, -10, 30))], 'A_corpo')
bracog('A_bad', 'D', 0, FLAG+4, [(q, (p[0]-104, p[1]-40)) for q, p in al], 'A_corpo')
K('A_bae', 'g_braco', A0, B0, [(0, dict(x=208, y=-284, sx=-1), None)], 'A_corpo')
K('A_cursor', 'cursor', FLAG-14, B0, [(FLAG-14, dict(x=560, y=790, sx=1.15, sy=1.15), 'QuadOut'), (FLAG-2, dict(x=700, y=470), 'SineInOut'), (FLAG+10, dict(x=694, y=478), 'SineInOut'), (FLAG+34, dict(x=700, y=500), None), (FLAG+38, {}, 'QuadInOut'), (FLAG+50, dict(x=706, y=590), None)])
K('A_balao', 'bal_mar', FLAG+13, B0, [(FLAG+13, dict(x=876, y=300, sx=.2, sy=.2), 'BackOut'), (FLAG+18, dict(sx=1, sy=1), None)])
K('A_visor', 'visor', A0, B0, [(0, dict(x=640, y=360), None)])

# ------------------------------------------------ PLANO B: plantao, igual ao do final 7, com o mapa no quadro
K('B_estudio', 'plantao', B0, C0, [(B0, dict(x=640, y=360, sx=1.05, sy=1.05), None)])
K('B_mapa', 'mapa', B0, C0, [(B0, dict(x=436, y=268, sx=.9, sy=.9, r=-1), 'Linear'), (C0-1, dict(sx=.97, sy=.97), None)])
gs = .84; gx, gy = 1030, 760
K('B_g_corpo', 'g_corpo', B0, C0, [(B0, dict(x=gx, y=gy, sx=gs, sy=gs), 'SineInOut')] + [(B0+q, dict(sy=gs*(1.012 if i % 2 == 0 else 1)), 'SineInOut') for i, q in enumerate(range(8, C0-B0, 8))])
G = 'B_g_corpo'
K('B_g_braco_D', 'g_braco', B0, C0, [(B0, rel((172, 436), g0), None)], G); K('B_g_braco_E', 'g_braco', B0, C0, [(B0, dict(x=208, y=-284, sx=-1), None)], G)
K('B_g_cabeca', 'g_cab', B0, C0, [(B0, dict(**rel(gc, g0), r=0), None)] + [(B0+q, dict(r=r), 'SineInOut') for q, r in ((6, -2), (18, 2), (30, -2), (42, 2))], G); GH = 'B_g_cabeca'
K('B_g_olhos', 'g_olhos_nervosos', B0, C0, [(B0, rel((380, 200), gc), None)], GH)
K('B_g_pupilas', 'g_pupilas', B0, C0, [(B0, dict(x=-2-14, y=-180), None), (B0+12, {}, 'QuadInOut'), (B0+16, dict(x=-2+15), None), (B0+26, dict(sx=.8, sy=.8), 'QuadInOut'), (B0+30, dict(x=-2-15), None), (B0+40, {}, 'QuadInOut'), (B0+44, dict(x=8), None)], GH)
K('B_g_sobr', 'g_sobrancelhas_choro', B0, C0, [(B0, dict(x=-2, y=-220), 'SineInOut'), (B0+24, dict(y=-228), None)], GH)
K('B_g_boca', 'g_boca_tremida', B0, C0, [(B0, dict(x=0, y=-34), None)] + [(B0+q, dict(x=(-2, 2)[(q//3) % 2]), None) for q in range(3, C0-B0, 3)], GH)
K('B_g_bigode', 'g_bigode', B0, C0, [(B0, rel((381, 310), gc), None)], GH); K('B_g_nariz', 'g_nariz', B0, C0, [(B0, rel((380, 240), gc), None)], GH)
for n, (q, x, y) in enumerate([(0, -120, -250), (12, 128, -260), (24, -132, -230), (34, 118, -240)]):
    K(f'B_suor{n+1}', 'g_gota', B0+q, min(B0+q+18, C0), [(B0+q, dict(x=x, y=y, sx=.2, sy=.2), 'BackOut'), (B0+q+5, dict(sx=.9, sy=.9), 'QuadIn'), (min(B0+q+17, C0-1), dict(y=y+190, sx=.8, sy=1.1), None)], GH)
K('B_holofote', 'holofote', B0, C0, [(B0, dict(x=560, y=-60, r=34), 'SineInOut'), (B0+26, dict(r=-34), 'SineInOut'), (C0-1, dict(r=20), None)])
K('B_carimbo', 'carimbo', B0+20, C0, [(B0+20, dict(x=430, y=262, sx=2.3, sy=2.3, r=-3, a=0), 'QuadIn'), (B0+25, dict(sx=.98, sy=.98, r=-13, a=100), 'QuadOut'), (B0+28, dict(sx=1.12, sy=1.12, r=-11), 'QuadInOut'), (B0+31, dict(sx=1.06, sy=1.06, r=-12), None)])
K('B_tarja', 'tarja_plantao', B0, C0, [(B0, dict(x=640, y=860), 'BackOut'), (B0+9, dict(y=612), None)])

# ------------------------------------------------ PLANO C: o satelite chega perto em tres trancos; a foto
Z = (0, 10, 21); zs = (1, 2.6, 7.5)
K('C_sat', 'cen_sat', C0, C1, [(C0, dict(x=640, y=360, sx=1, sy=1), None), (C0+Z[1], {}, 'QuadIn'), (C0+Z[1]+4, dict(sx=zs[1]*1.06, sy=zs[1]*1.06), 'QuadOut'), (C0+Z[1]+7, dict(sx=zs[1], sy=zs[1]), None), (C0+Z[2], {}, 'QuadIn'), (C0+Z[2]+4, dict(sx=zs[2]*1.05, sy=zs[2]*1.05), 'QuadOut'), (C0+Z[2]+7, dict(sx=zs[2], sy=zs[2]), None)])
for i, (x, y) in enumerate(((0, 72), (-34, 150), (36, 158), (-88, 232), (-20, 240), (52, 236), (-120, 312), (-40, 318), (40, 316), (112, 310))):
    K(f'C_navio{i+1}', 'cima_' + 'abc'[i % 3], C0, C1, [(C0, dict(x=x, y=y, sx=.52, sy=.52, r=-90 + (i % 3 - 1)*4), 'SineInOut'), (C0+12, dict(y=y-3), 'SineInOut'), (C0+24, dict(y=y), None)], 'C_sat')
K('C_hud', 'hud_sat', C0, C1, [(C0, dict(x=640, y=360), None), (C0+Z[1], {}, 'QuadOut'), (C0+Z[1]+4, dict(sx=.96, sy=.96), 'QuadOut'), (C0+Z[1]+7, dict(sx=1, sy=1), None), (C0+Z[2], {}, 'QuadOut'), (C0+Z[2]+4, dict(sx=.96, sy=.96), 'QuadOut'), (C0+Z[2]+7, dict(sx=1, sy=1), None)])
K('C_zoom', 'zoom1', C0, C1, [(C0, dict(x=56, y=70), None), (C0+Z[1], dict(sym='zoom2'), None), (C0+Z[2], dict(sym='zoom3'), None)])
K('C_foto', 'foto1', C1, D0, [(C1, dict(x=640, y=360, sx=1.02, sy=1.02), 'Linear'), (D0-1, dict(sx=1.06, sy=1.06), None)])
K('C_papelao', 'papelao', C1, D0, [(C1, dict(x=640, y=500, r=14), 'SineInOut'), (C1+8, dict(r=-9), 'SineInOut'), (C1+16, dict(r=5), 'SineInOut'), (C1+24, dict(r=-3), 'SineInOut'), (C1+32, dict(r=-1.5), None)])

# ------------------------------------------------ PLANO D: o anuncio
K('D_mesa', 'mesa_escura', D0, E0, [(D0, dict(x=640, y=360, sx=1.06, sy=1.06), None)])
K('D_anuncio', 'anuncio', D0, E0, [(D0, dict(x=760, y=170, sx=1.45, sy=1.45, r=14), 'QuadIn'), (D0+5, dict(x=640, y=408, sx=.93, sy=.93, r=-4), 'QuadOut'), (D0+8, dict(sx=.96, sy=.96, r=-1.5), 'QuadInOut'), (D0+11, dict(sx=.94, sy=.94, r=-2), None)])
K('D_circulo', 'circulo', D0+22, E0, [(D0+22, dict(x=512, y=277, sx=2.6, sy=1.3, r=-14), 'QuadIn'), (D0+26, dict(sx=1.66, sy=.36, r=0), 'BackOut'), (D0+30, dict(sx=1.74, sy=.41, r=-2), None)])
desce('D_legenda', 'leg_quitinete', D0+20, E0, y=52)

# ------------------------------------------------ PLANO E: a cara de quem deixou o ferro ligado
K('E_sala', 'sala_chefe', E0, F0, [(E0, dict(x=640, y=360), None)])
K('E_tabua', 'tabua', E0, F0, [(E0, dict(x=170, y=560, sx=.95, sy=.95), None)]); K('E_ferro', 'ferro', E0, F0, [(E0, dict(x=166, y=536), None)])
for n in range(9):
    q = E0 + 2 + n*7; f = min(q+26, F0); k = .35 + .09*n
    if f - q > 8: K(f'E_fumaca{n+1}', 'fumaca', q, f, [(q, dict(x=150 + (n % 3)*26, y=510, sx=k*.3, sy=k*.3, a=90), 'QuadOut'), (q+(f-q)//2, dict(y=400, sx=k, sy=k, r=20, a=80), 'Linear'), (f-1, dict(x=170 + (n % 3)*30, y=300 if f-q > 20 else 360, sx=k*1.4, sy=k*1.4, r=50, a=0 if f-q > 20 else 40), None)])
es = 1.15; ex, ey = 660, 400 + 340*1.15; CAI = E0 + 26          # CAI = quadro em que a ficha cai
H, d = chefe('E_', E0, F0, ex, ey, es, [(E0+18, {}, 'QuadInOut'), (CAI, dict(sy=es*.985), 'QuadOut'), (CAI+5, dict(sy=es*1.03, sx=es*.985), 'SineInOut'), (CAI+12, dict(sy=es*1.02), None)],
    [(E0+18, {}, 'QuadInOut'), (CAI, dict(sy=.97), 'QuadOut'), (CAI+5, dict(sy=1.05), 'SineInOut'), (CAI+12, dict(sy=1.03), None), (CAI+30, {}, 'SineInOut'), (CAI+38, dict(r=-3), None)],
    ko=[(E0+10, {}, 'QuadIn'), (E0+12, dict(sy=.1), 'QuadOut'), (E0+14, dict(sy=1), None), (CAI, dict(sym='g_olhos_nervosos', sx=.95, sy=.8), 'BackOut'), (CAI+6, dict(sx=1.14, sy=1.2), None)],
    ks=[(CAI, dict(sym='g_sobrancelhas_choro', y=-212), 'BackOut'), (CAI+6, dict(y=-246), None)],
    kb=[(CAI, dict(sym='g_boca_tremida', y=-34, sx=.8), None), (CAI+18, dict(sx=.62), None), (CAI+30, dict(sx=.8), None)],
    bigode=[(CAI, {}, 'QuadOut'), (CAI+6, dict(y=-64, sy=1.06), None)], nariz=[(CAI, {}, 'QuadOut'), (CAI+6, dict(y=-144), None)], pernas=False)
K('E_pupilas', 'g_pupilas', CAI, F0, [(CAI, dict(x=-2, y=-180), None), (CAI+18, {}, 'QuadInOut'), (CAI+22, dict(x=-20, y=-172), None), (CAI+34, {}, 'QuadOut'), (CAI+37, dict(x=-2, y=-180, sx=.75, sy=.75), None)], H)
rosto('E_', E0, F0, H, d)
K('E_gota', 'g_gota', CAI+10, CAI+40, [(CAI+10, dict(x=-116, y=-240, sx=.2, sy=.2), 'BackOut'), (CAI+15, dict(sx=1, sy=1), 'SineIn'), (CAI+39, dict(x=-150, y=-60, sy=1.2), None)], H)
K('E_braco_D', 'g_braco', E0, F0, [(E0, rel((172, 436), g0), None)], 'E_corpo'); K('E_braco_E', 'g_braco', E0, F0, [(E0, dict(x=208, y=-284, sx=-1), None)], 'E_corpo')

# ------------------------------------------------ PLANO F: a chave ficou do outro lado
K('F_mar', 'cen_estreito', F0, G0, [(F0, dict(x=640, y=360), None)])
for i, (n, x, y, e) in enumerate((('navio_b', 1130, 372, .42), ('navio_a', 960, 380, .5), ('navio_c', 716, 456, .62))): K(f'F_navio{i+1}', n, F0, G0, [(F0, dict(x=x, y=y, sx=-e, sy=e, r=1), 'SineInOut')] + [(F0+k*18+i*4, dict(y=y+(6 if k % 2 else 0), r=(-1.5, 1.5)[k % 2]), 'SineInOut') for k in range(1, 4)] + [(G0-1, dict(y=y), None)])
K('F_poste_E', 'poste', F0, G0, [(F0, dict(x=506, y=590, sx=.9, sy=.7), None)]); K('F_poste_D', 'poste', F0, G0, [(F0, dict(x=890, y=590, sx=1.1, sy=1.45), None)])
K('F_corrente', 'corrente', F0, G0, [(F0, dict(x=694, y=508, sx=1.06), None)]); K('F_cadeado', 'cadeado', F0, G0, [(F0, dict(x=694, y=574, sx=.44, sy=.44), 'SineInOut'), (F0+36, dict(r=4), 'SineInOut'), (G0-1, dict(r=-3), None)]); K('F_papelzinho', 'papelzinho', F0, G0, [(F0, dict(x=694, y=606), None)])
VE, EST = F0 + 22, F0 + 40            # ve a chave; estica o braco
K('F_etiqueta', 'etiqueta', F0, G0, [(F0, dict(x=930, y=440, sx=1.1, sy=1.1), None)])
K('F_chave', 'chave', F0, G0, [(F0, dict(x=890, y=410, sx=.95, sy=.95), 'SineInOut'), (F0+18, dict(r=5), 'SineInOut'), (F0+36, dict(r=-4), 'SineInOut'), (F0+54, dict(r=4), 'SineInOut'), (G0-1, dict(r=0), None)])
for q in (VE-4, VE+16, VE+36): K(f'F_brilho{q}', 'brilho', q, min(q+10, G0), [(q, dict(x=868, y=392, sx=.1, sy=.1), 'BackOut'), (q+5, dict(sx=1, sy=1, r=30), 'QuadIn'), (min(q+9, G0-1), dict(sx=.1, sy=.1, r=60), None)])
fx, fy, s = 316, 560, .61
H, d = chefe('F_', F0, G0, fx, fy, s, [(F0+4, dict(r=-2), 'SineInOut'), (F0+10, dict(r=2), 'SineInOut'), (F0+16, dict(r=-2), 'SineInOut'), (VE, dict(r=0), 'QuadOut'), (VE+4, dict(sy=s*1.05), 'QuadInOut'), (VE+9, dict(sy=s), None), (EST-6, {}, 'QuadInOut'), (EST+6, dict(r=11, sx=s*1.03), 'SineInOut')] + [(EST+10+4*i, dict(r=(13, 11)[i % 2]), 'SineInOut') for i in range(6)],
    [(F0+4, dict(r=-6), 'SineInOut'), (F0+10, dict(r=6), 'SineInOut'), (F0+16, dict(r=-6), 'SineInOut'), (VE, dict(r=0), None), (EST-6, {}, 'QuadInOut'), (EST+6, dict(r=-4), None)],
    olhos='g_olhos_nervosos', ko=[(VE, dict(sym='ge_susto'), None), (EST, dict(sym='g_olhos_nervosos'), None)],
    sobr='g_sobrancelhas_choro', ks=[(VE, dict(y=-246), None), (EST, dict(sym='g_sobr', y=-214), None)], boca='g_boca_tremida', kb=[(VE, dict(sym='ge_boca_o', y=-28, sx=.8, sy=.8), None), (EST, dict(sym='g_boca', y=-40, sx=.9, sy=.6), None)])
K('F_pup1', 'g_pupilas', F0, VE, [(F0, dict(x=-14, y=-166), 'QuadInOut'), (F0+8, dict(x=10), 'QuadInOut'), (F0+16, dict(x=-14), None)], H); K('F_pup2', 'g_pupilas', EST, G0, [(EST, dict(x=16, y=-180), None)], H)
rosto('F_', F0, G0, H, d)
K('F_palito', 'palito', F0, G0, [(F0, dict(x=30, y=-34, r=-10), None)] + [(F0+4*i, dict(r=(14, -10)[i % 2]), 'SineInOut') for i in range(1, 5)] + [(VE, dict(r=30), None)], H)
pD, pE = (180, 660), (580, 660); bate = lambda p, k: (p[0] + k, p[1] - 70)
bracog('F_bd', 'D', F0, G0, [(F0, pD), (F0+4, bate(pD, -20)), (F0+8, pD), (F0+12, bate(pD, -20)), (F0+16, pD), (VE, pD), (EST, pD), (EST+8, (110, 560)), (G0-1, (110, 560))], 'F_corpo')
bracog('F_be', 'E', F0, G0, [(F0, bate(pE, 20)), (F0+4, pE), (F0+8, bate(pE, 20)), (F0+12, pE), (F0+16, bate(pE, 20)), (VE, bate(pE, 20)), (EST-6, (600, 600), 'gb_aberta'), (EST+4, (838, 340))] + [(EST+8+4*i, ((872, 316), (842, 338))[i % 2]) for i in range(7)], 'F_corpo')
desce('F_legenda', 'leg_chave', VE, G0)

# ------------------------------------------------ PLANO G: o chaveiro cobra 80; o mundo junta 74
q = G0; NAO = q + 92
K('G_fundo', 'cen_chaveiro', G0, H0, [(q, dict(x=640, y=360), None)])
cx, cy = 1005, 490
K('G_ch_corpo', 'ch_corpo', G0, H0, [(q, dict(x=cx, y=cy-78, sx=.72, sy=.72), 'SineInOut')] + [(q+16*i, dict(sy=.72*(1.02, 1)[i % 2]), 'SineInOut') for i in range(1, 9)])
K('G_ch_cab', 'ch_cab', G0, H0, [(q, dict(x=0, y=-60, r=0, sx=.86, sy=.86), None), (q+18, {}, 'SineInOut'), (q+26, dict(r=-4), None), (NAO-8, {}, 'QuadInOut'), (NAO-2, dict(r=4), 'QuadInOut')] + [(NAO+3+5*i, dict(x=(-9, 9)[i % 2], r=(-7, 7)[i % 2]), 'QuadInOut') for i in range(4)] + [(NAO+24, dict(x=0, r=0), None)], 'G_ch_corpo')
K('G_ch_olhos', 'ch_olhos', G0, H0, [(q, dict(x=0, y=-132), None), (NAO, dict(sym='ch_fechado'), None), (NAO+26, dict(sym='ch_olhos'), None)], 'G_ch_cab')
K('G_ch_boca', 'ch_boca', G0, H0, [(q, dict(x=0, y=-44), None)] + [(NAO+3*i, dict(sym=('ch_fala', 'ch_boca')[i % 2]), None) for i in range(6)], 'G_ch_cab')
K('G_balcao', 'balcao', G0, H0, [(q, dict(x=640, y=360), None)])
ms = .58; mx, my = 350, 672; CAEM = (28, 40, 52, 64, 78)
sente = [k for i, d0 in enumerate(CAEM) for k in ((q+d0+3, dict(sy=ms*.95), 'QuadOut'), (q+d0+7, dict(sy=ms), None))]
K('G_mi_corpo', 'mi_corpo', G0, H0, [(q, dict(x=mx, y=my, sx=ms, sy=ms), None)] + sente)
K('G_mi_rabo', 'mi_atras', G0, H0, [(q, rel((862, 300), MB), 'SineInOut')] + [(q+14*i, dict(r=(12, -6)[i % 2]), 'SineInOut') for i in range(1, 9)], 'G_mi_corpo')
K('G_fenda', 'fenda', G0, H0, [(q, dict(x=60, y=-478), None)], 'G_mi_corpo')
K('G_mi_cab', 'mi_cab', G0, H0, [(q, rel((320, 340), MB), 'SineInOut')] + [(q+20*i, dict(r=(3, -2)[i % 2]), 'SineInOut') for i in range(1, 7)], 'G_mi_corpo')
K('G_placa', 'placa_vaca', G0, H0, [(q, dict(x=430, y=440, sx=.98, sy=.98), None)])
vs = (12, 31, 58, 73, 74)
K('G_valor', 'v0', G0, H0, [(q, dict(x=430, y=544), None)] + [k for v, d0 in zip(vs, CAEM) for k in ((q+d0+4, dict(sym=f'v{v}', sx=1.18, sy=1.18), 'QuadOut'), (q+d0+8, dict(sx=1, sy=1), None))])
sx0, sy0 = mx + 60*ms, my - 478*ms
for i, (m, d0) in enumerate(zip('abcde', CAEM)):
    a = q + d0; lento = i == 4; ini = a - (14 if lento else 9); f = a + 12
    ch = [(ini, dict(x=sx0 + (i-2)*70, y=-60, sx=.8, sy=.8, r=(8, -6, 4, -8, 5)[i]), 'QuadOut'), (a-3, dict(x=sx0, y=sy0-(96 if lento else 80), r=0), None)]
    if lento: ch = [ch[0], (a-7, dict(x=sx0, y=sy0-110, r=0), None), (a-5, dict(y=sy0-86), None), (a-3, dict(y=sy0-104), None)]
    K(f'G_moeda{i+1}', 'moeda', ini, a+4, [(k, {**v, 'y': v['y'] + 14, 'r': 0, **({'sx': .8, 'sy': .8} if 'sx' in v else {})} if 'y' in v else v, z) for k, v, z in ch] + [(a, dict(x=sx0), 'QuadIn'), (a+3, dict(y=sy0-6, sx=.7, sy=.2), None)])
    K(f'G_mao{i+1}', 'mao_' + m, ini, f, ch + [(a+1, {}, 'QuadIn'), (f-1, dict(y=-80, r=(8, -6, 4, -8, 5)[i]), None)])
K('G_leg1', 'leg_80', q, q+38, [(q, dict(x=640, y=-70), 'BackOut'), (q+6, dict(y=62), None), (q+33, {}, 'QuadIn'), (q+37, dict(y=-70), None)])
desce('G_leg2', 'leg_74', q+38, H0)
K('G_balao', 'bal_desc', NAO, H0, [(NAO, dict(x=884, y=344, sx=.2, sy=.2), 'BackOut'), (NAO+5, dict(sx=1, sy=1), None)])

# ------------------------------------------------ PLANO H: vendeu, e o comprador devolveu
q = H0; CX = q + 24; LE = q + 40
K('H_sala', 'sala_chefe', H0, N, [(q, dict(x=640, y=360), None)])
hx, hy, s = 300, 640, .8
H, d = chefe('H_', H0, N, hx, hy, s, [(q+6, dict(r=-2), 'SineInOut'), (q+12, dict(r=2), 'SineInOut'), (q+18, dict(r=-1), None), (CX, dict(r=0), 'QuadOut'), (CX+4, dict(y=hy-22, sy=s*1.05), 'QuadIn'), (CX+8, dict(y=hy, sy=s*.96), 'QuadOut'), (CX+12, dict(sy=s), None)],
    [(q+6, dict(r=6), 'SineInOut'), (q+12, dict(r=-6), 'SineInOut'), (q+18, dict(r=4), None), (CX, dict(r=0), 'QuadOut'), (CX+4, dict(r=-6), 'QuadInOut'), (CX+10, dict(r=0), None), (LE, {}, 'QuadInOut'), (LE+6, dict(r=7), None), (LE+32, {}, 'QuadInOut'), (LE+38, dict(r=0), None)],
    olhos='g_olhos', ko=[(CX, dict(sym='ge_susto'), None), (LE, dict(sym='g_olhos_nervosos'), None), (LE+34, dict(sym='g_olhos'), None)],
    ks=[(CX, dict(sym='g_sobrancelhas_choro', y=-244), None), (LE, dict(y=-222), None), (LE+34, dict(sym='g_sobr', y=-214), None)],
    kb=[(q+4, dict(sy=.5), None), (q+8, dict(sy=1), None), (q+12, dict(sy=.5), None), (q+16, dict(sy=1), None), (CX, dict(sym='ge_boca_o', y=-28, sx=.7, sy=.7), None), (LE, dict(sym='g_boca_tremida', y=-34, sx=1, sy=1), None)], pernas=False)
K('H_pupilas', 'g_pupilas', LE, LE+34, [(LE, dict(x=16, y=-168), None), (LE+10, {}, 'QuadInOut'), (LE+13, dict(x=8), None), (LE+18, {}, 'QuadInOut'), (LE+21, dict(x=18), None)], H)
rosto('H_', H0, N, H, d)
K('H_braco_D', 'g_braco', H0, N, [(q, rel((172, 436), g0), None)], 'H_corpo'); K('H_braco_E', 'g_braco', H0, N, [(q, dict(x=208, y=-284, sx=-1), None)], 'H_corpo')
K('H_mesa', 'mesa_chefe', H0, N, [(q, dict(x=640, y=606), None)])
bx, by, b = 850, 602, 1.0
queda = [(q+12, dict(x=bx, y=-60, sx=b, sy=b, r=-6), 'QuadIn'), (CX, dict(y=by, sy=b*.86, sx=b*1.06, r=0), 'QuadOut'), (CX+4, dict(y=by-16, sy=b*1.05, sx=b*.98, r=1.5), 'QuadIn'), (CX+8, dict(y=by, sy=b*.97, sx=b, r=0), 'QuadOut'), (CX+11, dict(sy=b), None)]
K('H_cx', 'cx_atras', q+12, N, queda)
K('H_mar', 'cx_mar', q+12, N, [(q+12, {}, None), (CX, {}, 'QuadOut'), (CX+4, dict(y=-22, r=3), 'QuadInOut'), (CX+9, dict(y=0, r=-3), 'SineInOut'), (CX+16, dict(r=2), 'SineInOut'), (CX+24, dict(r=0), None)], 'H_cx')
BUZ = LE + 30
K('H_navio', 'navio_d', q+12, N, [(q+12, dict(x=0, y=-268, sx=.44, sy=.44), None), (CX, {}, 'QuadOut'), (CX+5, dict(y=-330, r=-14), 'QuadIn'), (CX+10, dict(y=-262, r=8), 'SineInOut'), (CX+17, dict(y=-272, r=-5), 'SineInOut'), (CX+25, dict(y=-268, r=0), None), (BUZ, {}, 'QuadOut'), (BUZ+3, dict(sx=.48, sy=.4), 'QuadInOut'), (BUZ+8, dict(sx=.44, sy=.44), None)], 'H_cx')
K('H_terra', 'cx_terra', q+12, N, [(q+12, {}, None)], 'H_cx')
K('H_frente', 'cx_frente', q+12, N, [(q+12, {}, None)], 'H_cx')
K('H_papel', 'devolucao', q+12, N, [(q+12, dict(x=0, y=-78, r=-2), None), (CX, {}, 'QuadOut'), (CX+4, dict(r=4), 'QuadInOut'), (CX+9, dict(r=-2), None)], 'H_cx')
for n, x in enumerate((-90, 0, 90)): K(f'H_pingo{n+1}', 'g_gota', CX, CX+16, [(CX, dict(x=bx+x, y=by-270, sx=1, sy=1), 'QuadOut'), (CX+6, dict(x=bx+x*1.8, y=by-390), 'QuadIn'), (CX+15, dict(x=bx+x*3, y=by-60), None)])
K('H_bip', 'bipbip', BUZ, BUZ+22, [(BUZ, dict(x=bx-20, y=by-348, sx=.2, sy=.2), 'BackOut'), (BUZ+4, dict(sx=.9, sy=.9), None), (BUZ+18, {}, 'QuadIn'), (BUZ+21, dict(sx=.2, sy=.1), None)])
K('H_legenda', 'leg_semana', H0, LE+14, [(q, dict(x=640, y=-70), 'BackOut'), (q+6, dict(y=62), None), (LE+9, {}, 'QuadIn'), (LE+13, dict(y=-70), None)])

# ------------------------------------------------ camera
c.camera([(0, 100, 0, 0), (B0+25, 103, 0, 7), (B0+27, 102, 0, -4), (B0+29, 100, 0, 0), (E0, 100, 0, 0)] + [(E0+i*7, 100 + 9*u, 0, -24*u) for i, u in ((i, i/9) for i in range(1, 10))] + [(F0-1, 109, 0, -24), (F0, 100, 0, 0), (H0, 100, 0, 0), (CX, 103, 5, 6), (CX+2, 103, -4, -5), (CX+4, 102, 2, 2), (CX+6, 100, 0, 0)]
    + [(LE+14+i, 100 + 19*u, 94*u, 40*u) for i, u in ((i, (i/18)**2*(3-2*i/18)) for i in range(19))])
for n in ('A_visor', 'B_tarja', 'D_legenda', 'F_legenda', 'G_leg1', 'G_leg2', 'H_legenda'): c.a('layer.set_attached', layer=c.cam[n], attached=True)
print('camadas', len(c.cam), 'chaves', c.chaves)
c.salva()
