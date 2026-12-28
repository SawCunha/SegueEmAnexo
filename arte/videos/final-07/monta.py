#!/usr/bin/env python3
"""Monta o final 7 "Quem matou a impressora?" no AniCraft. 1280x720, 24 quadros/s, 718 quadros (29,9 s), sem som.
Rode por refaz.sh. O resultado editavel e final-07.anicraft; mexer no tempo = mudar os numeros abaixo."""
import os, sys, tempfile, math, random
AQUI = os.path.dirname(os.path.abspath(__file__)); ARTE = os.path.dirname(os.path.dirname(AQUI))
sys.path.insert(0, ARTE + '/ferramentas')
from anicraft import Cena
from partes import recorta
# Inicio de cada plano: A crime, B plantao, C convite, D0 foto 1, D1 foto 2, E chefe, F0 viuvo, F1 mundo, G enterro, H caminhao
N = 718; A0, B0, C0, D0, D1, E0, F0, F1, G0, H0 = 0, 108, 154, 208, 260, 310, 390, 442, 496, 626
c = Cena(AQUI + '/final-07.anicraft', 1280, 720, 24, N)
P = AQUI + '/pecas/'; T = tempfile.mkdtemp() + '/'
for n in 'impressora imp_olhos imp_susto imp_morta painel_ciano painel_pulso painel_reto calculadora cursor impacto fumaca pagina bip mesinha visor carimbo holofote convite circulo legenda1 legenda2 imp_felizes ze cenario_copa cenario_mundo cenario_enterro cenario_estrada'.split(): c.lib(n, P + n + '.svg')
for n in 'ala corredor plantao tarja_plantao mesa_escura sala_chefe'.split(): c.lib(n, f'{ARTE}/cenario/{n}.svg')
for n in ('foto1', 'foto2'): c.lib(n, f'{AQUI}/{n}-ruim.jpg')
TZ, TX = ARTE + '/personagens/toezim.svg', P + 'toezim_extras.svg'
GE, GX = ARTE + '/personagens/seu-geraldao.svg', P + 'geraldao_extras.svg'
def parte(nome, arq, grupos, pivo, sem=()): recorta(arq, grupos, pivo, T + nome + '.svg', sem); c.lib(nome, T + nome + '.svg')
CX = P + 'conta_extras.svg'     # pecas novas: cada grupo ja tem o pivo na origem
EXTRAS = '''fogo_a fogo_b fogo_c tz_ante tz_bracinho boca_lambe lingua lasanha mo_corpo mo_triste mo_nao mo_feliz coroa caixa caixa_fundo pao bandeja
ge_braco ge_mao ge_susto ge_boca_o sanfona crrrec atolou cam_atras cam_frente roda toner leg_viuvo leg_mundo leg_religa leg_magenta leg_silencio'''.split()
for n in EXTRAS + [f'mundo{i}{k}' for i in range(1, 7) for k in 'ab'] + [f'seg{i}' for i in range(8)]: parte(n, CX, [n], (0, 0))
cab, omb = (312, 390), (374, 500)
parte('tz_pernas', TZ, ['pernas'], (308, 700)); parte('tz_corpo', TZ, ['corpo'], (308, 700)); parte('tz_album', TZ, ['braco_D'], (250, 500))
parte('tz_cabeca', TZ, ['cabeca'], cab, ['bone', 'olhos', 'sobrancelhas', 'boca']); parte('tz_bone', TZ, ['bone'], (312, 180))
parte('tz_olhos', TZ, ['olhos', 'sobrancelhas'], (314, 230)); parte('tz_boca', TZ, ['boca'], (314, 350))
parte('tz_braco', TZ, ['braco_E'], omb)
parte('tz_cabelo', TX, ['cabelo_amassado'], cab); parte('tz_olhos_t', TX, ['olhos_tristes'], (314, 230)); parte('tz_boca_t', TX, ['boca_triste'], (314, 350))
gc = (382, 380)
parte('g_pernas', GE, ['pernas'], (380, 720)); parte('g_corpo', GE, ['corpo'], (380, 720)); parte('g_corpo_s', GE, ['corpo'], (380, 720), ['cracha']); parte('g_braco', GE, ['braco_D'], (172, 436))
parte('g_cab', GE, ['cabeca'], gc, ['boca', 'olhos', 'sobrancelhas', 'bigode', 'nariz', 'suor'])
parte('g_olhos', GE, ['olhos'], (380, 200)); parte('g_sobr', GE, ['sobrancelhas'], (380, 160)); parte('g_boca', GE, ['boca'], (382, 340))
parte('g_bigode', GE, ['bigode'], (381, 310)); parte('g_nariz', GE, ['nariz'], (380, 240))
for k, p in dict(olhos_choro=(380, 200), olhos_marejados=(380, 200), olhos_nervosos=(380, 200), pupilas=(380, 200), sobrancelhas_choro=(380, 160), boca_choro=(382, 340), boca_tremida=(382, 340), jato_a=(310, 214), jato_b=(450, 214), gota=(250, 116), faixa=(380, 720)).items(): parte('g_' + k, GX, [k], p)
def K(nome, sym, ini, fim, chaves, pai=None):
    q = [k[0] for k in chaves]      # chave fora do plano ou repetida estraga a camada sem avisar: melhor parar aqui
    if q[0] != ini or q != sorted(set(q)) or q[-1] >= fim or fim > N: raise SystemExit(f'{nome}: chaves {q} nao cabem em {ini}..{fim-1}')
    return c.camada(nome, sym, ini, fim, chaves, pai)
def rel(p, pai): return dict(x=p[0] - pai[0], y=p[1] - pai[1])
# Braco articulado do Toezim: (angulo do ombro, angulo do cotovelo). 0 = pendurado; negativo = para a direita e para cima
OMB, L1, L2 = (384, 512), 125, 135
SUSTO, BAIXO, ALTO, PEITO, SEGURA = (-54, -120), (-35, 55), (-167, -3), (-49, 132), (-55, -132)
def mao(p, estica=1):   # onde a mao esta, nas coordenadas do personagem
    a, b = math.radians(p[0]), math.radians(p[0] + p[1])
    return OMB[0] - estica*(L1*math.sin(a) + L2*math.sin(b)), OMB[1] + estica*(L1*math.cos(a) + L2*math.cos(b))
def caminho(q0, q1, p0, p1, passo=2):   # poses de 2 em 2 quadros, com aceleracao e freio: o que a mao segura acompanha sem escorregar
    n = (q1 - q0)//passo
    for i in range(n + 1):
        u = i/n; u = u*u*(3 - 2*u); yield q0 + i*passo, u, (p0[0] + (p1[0]-p0[0])*u, p0[1] + (p1[1]-p0[1])*u)
def braco(nome, ini, fim, poses, pai):   # poses: (quadro, (ombro, cotovelo), estica)
    K(nome, 'tz_bracinho', ini, fim, [(q, dict(**rel(OMB, (308, 700)), r=p[0], sy=e), 'Linear') for q, p, e in poses[:-1]] + [(poses[-1][0], dict(r=poses[-1][1][0], sy=poses[-1][2]), None)], pai)
    K(nome + '_ante', 'tz_ante', ini, fim, [(q, dict(x=0, y=L1, r=p[1]), 'Linear') for q, p, e in poses[:-1]] + [(poses[-1][0], dict(r=poses[-1][1][1]), None)], nome)

# ------------------------------------------------ PLANO A: o crime (animado)
K('A_ala', 'ala', A0, B0, [(A0, dict(x=640, y=360), None)])
K('A_mesinha', 'mesinha', A0, B0, [(A0, dict(x=730, y=520), None), (40, dict(y=526), 'QuadOut'), (46, dict(y=520), None)])
ix, iy = 730, 518
K('A_impressora', 'impressora', A0, B0, [
    (0, dict(x=ix, y=iy), 'SineInOut'), (12, dict(sy=1.03, sx=.99), 'SineInOut'), (24, dict(sy=1, sx=1), 'SineInOut'), (34, dict(sx=1, sy=1), None),
    (36, dict(sx=1.04, sy=.95, r=2), None),                                              # ve a calculadora
    (40, dict(x=ix-34, y=iy, sx=1.2, sy=.74, r=-7), 'QuadOut'),                          # pancada
    (44, dict(x=ix-46, y=iy-44, sx=.88, sy=1.18, r=-15), 'QuadIn'),                      # sai da mesa
    (49, dict(x=ix-22, y=iy, sx=1.14, sy=.84, r=4), 'QuadOut'), (53, dict(sx=.95, sy=1.07, r=-3), 'QuadInOut'), (57, dict(sx=1, sy=1, r=0), None),
    (62, dict(sx=1.05, sy=.93), 'QuadOut'), (65, dict(sx=.98, sy=1.03), 'QuadIn'), (68, dict(sx=1.05, sy=.93), 'QuadOut'), (71, dict(sx=.98, sy=1.03), 'QuadIn'), (74, dict(sx=1.06, sy=.92), 'QuadOut'), (78, dict(sx=1, sy=1), 'SineInOut'),
    (94, dict(sx=1.03, sy=.95), 'QuadInOut'), (104, dict(sx=1.08, sy=.86, r=1.5), None)])  # murcha
I = 'A_impressora'
K('A_imp_olhos', 'imp_olhos', A0, B0, [(0, {}, None), (31, dict(sym='imp_susto'), None), (46, dict(sym='imp_morta'), None)], I)
K('A_painel', 'painel_ciano', A0, B0, [(0, dict(x=110, y=-129), None), (46, dict(sym='painel_pulso', sx=.9), 'SineInOut'), (54, dict(sx=1.1), 'SineInOut'), (62, dict(sx=.9), 'SineInOut'), (70, dict(sx=1.1), 'SineInOut'), (78, dict(sx=.7, sy=.6), None), (84, dict(sym='painel_reto', sx=1, sy=1), None)], I)
def fogo(nome, ini, fim, x, y, e, fase):   # tres desenhos em ordem que nao se repete, inclinando para lados diferentes
    ordem = 'abcbacbcacabcab'; ch = [(ini, dict(x=x, y=y, sx=.1, sy=.1), 'BackOut')]
    for i, q in enumerate(range(ini + 5, fim - 8, 4)):
        j = (i + fase) % 15; ch.append((q, dict(sym='fogo_' + ordem[j], sx=e*(1, .9, 1.08, .95)[j % 4], sy=e*(1, 1.22, .86, 1.12, .94)[j % 5], r=(-5, 3, 7, -2, 5, -7)[j % 6]), 'SineInOut'))
    K(nome, 'fogo_a', ini, fim, ch + [(fim - 7, dict(sx=e*.8, sy=e*.45, r=0), 'QuadIn'), (fim - 1, dict(sx=e*.3, sy=.04), None)], I)
fogo('A_fogo1', 48, 104, -78, -186, .62, 0); fogo('A_fogo2', 53, 100, 14, -190, .4, 4); fogo('A_fogo3', 60, 94, 96, -192, .28, 9)
K('A_pagina_sai', 'pagina', 62, 78, [(62, dict(x=-4, y=-44, sx=.94, sy=.06), 'QuadOut'), (65, dict(sy=.3), None), (68, dict(sy=.3), 'QuadOut'), (71, dict(sy=.62), None), (74, dict(sy=.62), 'QuadOut'), (77, dict(sy=1), None)], I)
K('A_pagina_cai', 'pagina', 78, B0, [(78, dict(x=ix-26, y=iy-44, sx=.94, r=0), 'QuadIn'), (84, dict(x=ix-70, y=iy+10, r=26), 'SineInOut'), (92, dict(x=ix-10, y=iy+66, r=-24), 'SineInOut'), (100, dict(x=ix-96, y=iy+100, r=16, sy=.7), 'QuadOut'), (104, dict(x=ix-110, y=iy+104, r=8, sy=.5), None)])
for n, (q, x, s) in enumerate([(43, 40, .6), (48, -60, .8), (56, 90, .55), (100, -60, .5)]):
    f = min(q + 26, B0)
    K(f'A_fumaca{n+1}', 'fumaca', q, f, [(q, dict(x=ix+x, y=iy-190, sx=s*.4, sy=s*.4, a=95), 'QuadOut'), (min(q+12, f-2), dict(x=ix+x+18, y=iy-270, sx=s, sy=s, r=20, a=80), 'Linear'), (f-1, dict(x=ix+x-6, y=iy-(350 if f-q > 20 else 290), sx=s*1.3, sy=s*1.3, r=50, a=0), None)])
# Toezim: corpo, album, cabeca, bone, braco
s, tx, ty = .66, 236, 556
K('A_tz_pernas', 'tz_pernas', A0, B0, [(0, dict(x=tx, y=ty, sx=s, sy=s), None), (40, {}, 'QuadOut'), (44, dict(y=ty-14), 'QuadIn'), (49, dict(y=ty), None)])
K('A_tz_corpo', 'tz_corpo', A0, B0, [(0, dict(x=tx, y=ty, sx=s, sy=s), 'SineInOut'), (18, dict(sy=s*1.015), 'SineInOut'), (36, dict(sy=s), None),
    (40, dict(sx=s*1.08, sy=s*.9), 'QuadOut'), (44, dict(y=ty-14, sx=s*.95, sy=s*1.05, r=-5), 'QuadIn'), (49, dict(y=ty, sx=s*1.05, sy=s*.94, r=-3), 'QuadOut'), (54, dict(sx=s, sy=s, r=-2), 'SineInOut'), (84, dict(r=0), 'SineInOut'), (100, dict(sy=s*.96, r=2), None)])
B = 'A_tz_corpo'; b0 = (308, 700); h = rel(cab, b0)
K('A_tz_album', 'tz_album', A0, B0, [(0, rel((250, 500), b0), 'SineInOut'), (40, dict(r=8), 'QuadOut'), (46, dict(r=-10), 'QuadInOut'), (54, dict(r=0), None)], B)
K('A_tz_cabeca', 'tz_cabeca', A0, B0, [(0, dict(**h, r=0), 'SineInOut'), (12, dict(r=4), 'SineInOut'), (26, dict(r=-2), 'QuadOut'), (32, dict(r=5), None), (40, dict(r=-12, sy=.92), 'QuadOut'), (45, dict(r=-9, sy=1.08), 'QuadInOut'), (52, dict(r=2, sy=1), 'SineInOut'), (84, dict(r=0), 'SineInOut'), (100, dict(r=11, y=h['y']+8), None)], B)
H = 'A_tz_cabeca'
K('A_tz_cabelo', 'tz_cabelo', 82, B0, [(82, {}, None)], H)
K('A_tz_boca', 'tz_boca', A0, B0, [(0, dict(**rel((314, 350), cab), sy=1), 'SineInOut'), (5, dict(sy=.6), 'SineInOut'), (10, dict(sy=1), 'SineInOut'), (15, dict(sy=.6), 'SineInOut'), (20, dict(sy=1), None), (40, dict(sy=1.2, sx=.7), 'QuadOut'), (46, dict(sy=1.05, sx=.8), None), (58, dict(sym='tz_boca_t', sx=1, sy=1), None)], H)
K('A_tz_olhos', 'tz_olhos', A0, B0, [(0, rel((314, 230), cab), None), (40, dict(sx=1.22, sy=1.3), 'QuadOut'), (48, dict(sx=1.12, sy=1.15), None), (58, dict(sym='tz_olhos_t', sx=1, sy=1), None)], H)
bx, by = 312-308, 180-700
pose = [(48, SUSTO, 1), (54, (-40, -40), 1), (60, BAIXO, 1), (62, (-33, 48), 1), (64, BAIXO, 1)] + [(q, p, 1 + .08*u) for q, u, p in caminho(66, 78, BAIXO, ALTO)]
tira = []; m0 = mao(ALTO, 1.08)
for q, u, p in caminho(82, 98, ALTO, PEITO):       # o bone vai na mao, do alto ate o peito
    e = 1.08 - .08*u; m = mao(p, e); pose.append((q, p, e))
    tira.append((q, dict(x=m[0] + (312-m0[0])*(1-u) + 4*u - 308, y=m[1] + (180-m0[1])*(1-u) + 20*u - 700, r=26*math.sin(math.pi*u) - 14*u, sx=1 - .18*u, sy=1 - .18*u), 'Linear' if q < 98 else None))
K('A_tz_bone', 'tz_bone', A0, B0, [(0, dict(x=bx, y=by, r=0), 'SineInOut'), (12, dict(x=bx+14, r=4), 'SineInOut'), (26, dict(x=bx-8, r=-2), 'QuadOut'), (32, dict(x=bx+16, r=5), None),
    (40, dict(x=bx-34, y=by+16, r=-10), 'QuadOut'), (44, dict(x=bx-30, y=by-48, r=-20), 'QuadIn'), (50, dict(x=bx, y=by+4, r=3), 'QuadOut'), (53, dict(x=bx, y=by, r=0), None),
    (72, dict(), None)] + tira, B)
K('A_tz_braco', 'tz_braco', A0, 48, [(0, dict(**rel(omb, b0), r=0), 'SineInOut'), (8, dict(r=-7), 'SineInOut'), (16, dict(r=5), 'SineInOut'), (24, dict(r=-7), 'SineInOut'), (32, dict(r=3), None), (40, dict(r=24), 'QuadOut'), (47, dict(r=-8), None)], B)
braco('A_tz_braco2', 48, B0, pose, B)
# cursor (o jogador) e a calculadora
K('A_calculadora', 'calculadora', 6, 62, [(6, dict(x=1330, y=560, sx=.74, sy=.74, r=8), 'QuadOut'), (16, dict(x=1060, y=400, r=-6), 'SineInOut'), (20, dict(x=1052, y=396, r=-6), 'QuadInOut'),
    (30, dict(x=1196, y=486, r=30, sx=.7, sy=.78), 'SineOut'), (34, dict(x=1206, y=492, r=34), 'QuadIn'), (37, dict(x=1040, y=404, r=-20, sx=.96, sy=.6), 'Linear'),
    (40, dict(x=872, y=372, r=-60, sx=.56, sy=.88), 'QuadOut'), (43, dict(x=930, y=250, r=-190, sx=.74, sy=.74), 'SineOut'), (49, dict(x=1010, y=170, r=-420), 'SineIn'), (55, dict(x=1086, y=360, r=-640), 'Linear'), (61, dict(x=1150, y=800, r=-860), None)])
K('A_cursor', 'cursor', 6, 84, [(6, dict(x=1350, y=590, sx=1.15, sy=1.15), 'QuadOut'), (16, dict(x=1080, y=430), 'SineInOut'), (20, dict(x=1072, y=426), 'QuadInOut'), (30, dict(x=1216, y=516), 'SineOut'), (34, dict(x=1226, y=522), 'QuadIn'), (37, dict(x=1060, y=434), 'QuadOut'), (42, dict(x=1010, y=412), 'SineInOut'), (50, dict(x=1024, y=418), None), (62, dict(), 'QuadIn'), (83, dict(x=1400, y=640), None)])
K('A_impacto', 'impacto', 40, 47, [(40, dict(x=850, y=372, sx=.7, sy=.7), 'BackOut'), (43, dict(sx=1.25, sy=1.25, r=14), 'QuadIn'), (46, dict(sx=.3, sy=.3, r=30), None)])
K('A_bip', 'bip', 84, B0, [(84, dict(x=780, y=196, sx=.1, sy=.7, r=-3), 'BackOut'), (90, dict(sx=1, sy=1), 'Linear'), (102, dict(sx=1.12, sy=1), 'QuadIn'), (107, dict(sx=1.2, sy=.12), None)])
K('A_visor', 'visor', A0, B0, [(0, dict(x=640, y=360), None)])

# ------------------------------------------------ PLANO B: plantao
K('B_estudio', 'plantao', B0, C0, [(B0, dict(x=640, y=360, sx=1.05, sy=1.05), None)])
K('B_corredor', 'corredor', B0, C0, [(B0, dict(x=436, y=268, sx=.9, sy=.9, r=-1), 'Linear'), (C0-1, dict(sx=.97, sy=.97), None)])
gs = .84; gx, gy = 1030, 760
K('B_g_corpo', 'g_corpo', B0, C0, [(B0, dict(x=gx, y=gy, sx=gs, sy=gs), 'SineInOut')] + [(B0+q, dict(sy=gs*(1.012 if i % 2 == 0 else 1)), 'SineInOut') for i, q in enumerate(range(8, C0-B0, 8))])
G = 'B_g_corpo'; g0 = (380, 720)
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

# ------------------------------------------------ PLANO C: a ultima pagina
K('C_mesa', 'mesa_escura', C0, D0, [(C0, dict(x=640, y=360, sx=1.06, sy=1.06), None)])
K('C_convite', 'convite', C0, D0, [(C0, dict(x=760, y=150, sx=1.5, sy=1.5, r=16), 'QuadIn'), (C0+5, dict(x=640, y=364, sx=.98, sy=.98, r=-5), 'QuadOut'), (C0+8, dict(sx=1.05, sy=1.05, r=-2.5), 'QuadInOut'), (C0+11, dict(sx=1.02, sy=1.02, r=-3), 'Linear'), (D0-1, dict(sx=1.07, sy=1.07), None)])
# ------------------------------------------------ PLANO D: as provas (fotos pessimas)
K('D_foto1', 'foto1', D0, D1, [(D0, dict(x=640, y=360, sx=1.02, sy=1.02), None), (D0+14, dict(), 'QuadOut'), (D0+18, dict(x=620, y=340, sx=1.14, sy=1.14, r=1.5), None)])
K('D_legenda1', 'legenda1', D0, D1, [(D0, dict(x=640, y=-70), 'BackOut'), (D0+6, dict(y=62), None)])
K('D_foto2', 'foto2', D1, E0, [(D1, dict(x=640, y=360, sx=1.02, sy=1.02), None), (D1+16, dict(), 'QuadInOut'), (D1+22, dict(x=640, y=352, sx=1.3, sy=1.3, r=-1), None)])
K('D_circulo', 'circulo', D1+24, E0, [(D1+24, dict(x=652, y=372, sx=2.1, sy=2.3, r=-20), 'QuadIn'), (D1+28, dict(sx=1.12, sy=1.46, r=4), 'BackOut'), (D1+32, dict(sx=1.18, sy=1.54, r=3), None)])
K('D_legenda2', 'legenda2', D1, E0, [(D1, dict(x=640, y=-70), 'BackOut'), (D1+6, dict(y=62), None)])

# ------------------------------------------------ PLANO E: a cara do chefe
K('E_sala', 'sala_chefe', E0, F0, [(E0, dict(x=640, y=360), None)])
es = 1.15; ex, ey = 640, 400 + 340*1.15; CH = E0 + 30      # CH = quadro em que ele desaba
corpo = [(E0, dict(x=ex, y=ey, sx=es, sy=es), None), (E0+16, {}, 'SineInOut'), (CH-8, dict(sy=es*1.015), 'QuadInOut'), (CH-2, dict(sy=es*1.06, sx=es*.97), 'QuadIn'), (CH, dict(sy=es*.93, sx=es*1.05), 'QuadOut')]
cabe = [(E0, dict(**rel(gc, g0), r=0), None), (E0+16, {}, 'SineInOut'), (CH-8, dict(r=2), 'QuadInOut'), (CH-2, dict(r=-7, sy=1.05), 'QuadIn'), (CH, dict(r=5, sy=.92), 'QuadOut')]
q = CH + 4; k = 0
while q < F0 - 10:       # solucos: sobe rapido, desce em dois trancos
    r = (-5, 4)[k % 2]
    corpo += [(q, dict(sy=es*1.04, sx=es*.98), 'QuadIn'), (q+3, dict(sy=es*.96, sx=es*1.03), 'QuadOut'), (q+6, dict(sy=es*1.0, sx=es), 'QuadIn'), (q+8, dict(sy=es*.96, sx=es*1.03), 'QuadOut')]
    cabe += [(q, dict(r=r, sy=1.05), 'QuadIn'), (q+3, dict(r=r*.3, sy=.95), 'QuadOut'), (q+6, dict(r=-r*.4, sy=1.02), 'QuadIn'), (q+8, dict(r=-r*.6, sy=.96), 'QuadOut')]
    q += 12; k += 1
corpo.append((F0-1, dict(sy=es, sx=es), None)); cabe.append((F0-1, dict(r=0, sy=1), None))
K('E_corpo', 'g_corpo_s', E0, F0, corpo); G = 'E_corpo'
K('E_faixa', 'g_faixa', E0, F0, [(E0, {}, None)], G)
K('E_braco_D', 'g_braco', E0, F0, [(E0, rel((172, 436), g0), None)], G); K('E_braco_E', 'g_braco', E0, F0, [(E0, dict(x=208, y=-284, sx=-1), None)], G)
K('E_cabeca', 'g_cab', E0, F0, cabe, G); GH = 'E_cabeca'
K('E_olhos', 'g_olhos', E0, F0, [(E0, rel((380, 200), gc), None), (E0+16, dict(sym='g_olhos_marejados'), 'SineInOut'), (CH-2, dict(sx=1.08, sy=1.12), None), (CH, dict(sym='g_olhos_choro', sx=1, sy=1), None)], GH)
K('E_sobr', 'g_sobr', E0, F0, [(E0, rel((380, 160), gc), None), (E0+16, dict(sym='g_sobrancelhas_choro', y=-214), 'SineInOut'), (CH-2, dict(y=-236), 'QuadIn'), (CH, dict(y=-222), None)], GH)
tre = [(E0+16+3*i, dict(sym='g_boca_tremida', x=(-3, 3)[i % 2], y=-34, sx=1+.02*i), None) for i in range(5)]
bocas = [(CH, dict(sym='g_boca_choro', x=0, y=-40, sx=.9, sy=.8), 'BackOut')] + [(q, dict(sx=(1.05, .95)[i % 2], sy=(1.04, .86)[i % 2]), 'SineInOut') for i, q in enumerate(range(CH+4, F0-2, 5))]
K('E_boca', 'g_boca', E0, F0, [(E0, rel((382, 340), gc), None)] + tre + bocas, GH)
K('E_bigode', 'g_bigode', E0, F0, [(E0, dict(x=-1, y=-70), None)] + [(E0+16+3*i, dict(r=(-1.5, 1.5)[i % 2]), None) for i in range(5)] + [(q, dict(y=-76, r=(-4, 4)[i % 2]), 'SineInOut') for i, q in enumerate(range(CH, F0-2, 4))], GH)
K('E_nariz', 'g_nariz', E0, F0, [(E0, dict(x=-2, y=-140), None), (E0+16, {}, 'SineInOut'), (CH, dict(sx=1.12, sy=1.1), None)], GH)
for lado, x in (('a', -72), ('b', 68)):
    K('E_jato_' + lado, 'g_jato_' + lado, CH, F0, [(CH, dict(x=x, y=-166, sx=.1, sy=.1), 'BackOut')] + [(q, dict(sx=(1.05, .9)[i % 2], sy=(.92, 1.1)[i % 2], r=(3, -3)[i % 2]), 'SineInOut') for i, q in enumerate(range(CH+4, F0, 4))], GH)
n = 0
for q in range(CH+4, F0-14, 7):
    for sgn in (-1, 1):
        n += 1; dx = 190 + 40*(n % 3)
        K(f'E_pingo{n}', 'g_gota', q, q+14, [(q, dict(x=ex+sgn*dx*1.1, y=290, sx=1.1, sy=1.1, r=sgn*20), 'QuadIn'), (q+13, dict(x=ex+sgn*(dx*1.1+70), y=770, r=0), None)])

# ------------------------------------------------ PLANO F0: o viuvo nao esquenta mais nada (o cursor tenta)
K('F_copa', 'cenario_copa', F0, F1, [(F0, dict(x=640, y=360), None)])
q = F0; ms = 1.3; NAO = q + 22
K('F_micro', 'mo_corpo', q, F1, [(q, dict(x=560, y=530, sx=ms, sy=ms), 'SineInOut'), (q+10, dict(sy=ms*.97), 'SineInOut'), (NAO-3, dict(sx=ms*1.03, sy=ms*.93), 'QuadOut'),
    (NAO, dict(x=536, sx=ms*.96, sy=ms*1.06, r=-5), 'QuadInOut'), (NAO+3, dict(x=578, r=4), 'QuadInOut'), (NAO+6, dict(x=544, r=-3), 'QuadInOut'), (NAO+9, dict(x=560, sx=ms, sy=ms, r=0), None),
    (q+38, {}, 'SineInOut'), (q+46, dict(sy=ms*.96, r=2), None)])
K('F_cara', 'mo_triste', q, F1, [(q, {}, None), (NAO-2, dict(sym='mo_nao'), None), (q+40, dict(sym='mo_triste'), None)], 'F_micro')
K('F_lasanha', 'lasanha', q, q+42, [(q, dict(x=-60, y=250, sx=.95, sy=.95, r=-10), 'QuadOut'), (q+12, dict(x=170, y=400, r=4), 'SineInOut'), (NAO-2, dict(x=212, y=404, r=0), None), (NAO, dict(x=196, y=400, r=-14, sx=.8, sy=1.05), 'QuadOut'),
    (NAO+7, dict(x=70, y=230, r=-150, sx=.95, sy=.95), 'QuadIn'), (NAO+17, dict(x=-60, y=880, r=-330), None)])
K('F_cursor', 'cursor', q, F1, [(q, dict(x=-10, y=290, sx=1.15, sy=1.15), 'QuadOut'), (q+12, dict(x=220, y=440), 'SineInOut'), (NAO-2, dict(x=262, y=444), None), (NAO, {}, 'QuadOut'), (NAO+6, dict(x=130, y=520, r=-14), 'SineInOut'), (NAO+14, dict(x=170, y=600, r=0), 'Linear'), (F1-1, dict(x=160, y=612), None)])
K('F_impacto', 'impacto', NAO, NAO+7, [(NAO, dict(x=290, y=390, sx=.6, sy=.6), 'BackOut'), (NAO+3, dict(sx=1, sy=1, r=14), 'QuadIn'), (NAO+6, dict(sx=.3, sy=.3, r=30), None)])
K('F_legenda', 'leg_viuvo', q, F1, [(q, dict(x=640, y=-70), 'BackOut'), (q+6, dict(y=62), None)])
# ------------------------------------------------ PLANO F1: o mundo adere e lambe lasanha
K('F2_fundo', 'cenario_mundo', F1, G0, [(F1, dict(x=640, y=360), None)])
q = F1
for i in range(6):
    x, y, v = (660, 905, 1150)[i % 3], (366, 614)[i//3], q + 6 + (0, 9, 4, 14, 7, 18)[i]
    K(f'F2_micro{i+1}', f'mundo{i+1}a', q, G0, [(q, dict(x=x, y=y, sx=.56, sy=.56), None), (v-3, dict(sy=.5, sx=.6), 'QuadOut'), (v, dict(sym=f'mundo{i+1}b', y=y-16, sx=.54, sy=.62), 'QuadIn'), (v+4, dict(y=y, sx=.6, sy=.52), 'QuadOut'), (v+7, dict(sx=.56, sy=.56), None)])
def toezim(p, ini, fim, x, y, s, corpo, cabeca, olhos, boca, pernas=True):
    if pernas: K(p + 'pernas', 'tz_pernas', ini, fim, [(ini, dict(x=x, y=y, sx=s, sy=s), None)] + [(a, {k: w for k, w in d.items() if k == 'y'}, c) for a, d, c in corpo if 'y' in d])
    K(p + 'corpo', 'tz_corpo', ini, fim, [(ini, dict(x=x, y=y, sx=s, sy=s), 'SineInOut')] + corpo)
    K(p + 'cabeca', 'tz_cabeca', ini, fim, [(ini, dict(**rel(cab, (308, 700)), **cabeca[0][1]), cabeca[0][2])] + cabeca[1:], p + 'corpo')
    K(p + 'boca', boca[0][1]['sym'], ini, fim, [(ini, rel((314, 350), cab), None)] + boca[1:], p + 'cabeca')
    K(p + 'olhos', olhos[0][1]['sym'], ini, fim, [(ini, rel((314, 230), cab), None)] + olhos[1:], p + 'cabeca')
ts = .92; GRUDA = q + 26
toezim('F2_tz_', F1, G0, 236, 742, ts, [(q+10, dict(sy=ts*1.015), 'SineInOut'), (q+20, dict(sy=ts), None), (GRUDA+2, {}, 'QuadOut'), (GRUDA+8, dict(r=-5), None)],
    [(q, dict(r=7), 'SineInOut'), (q+7, dict(r=-3), 'SineInOut'), (q+13, dict(r=7), 'SineInOut'), (q+20, dict(r=-3), 'SineInOut'), (GRUDA, dict(r=6), 'QuadOut'), (GRUDA+7, dict(r=-11), None)] + [(GRUDA+9+2*i, dict(r=(-9, -12)[i % 2]), None) for i in range(7)],
    [(q, dict(sym='tz_olhos_t'), None), (GRUDA+4, dict(sym='tz_olhos', sx=1.15, sy=1.2), None)], [(q, dict(sym='boca_lambe'), None)], False)
K('F2_tz_bone', 'tz_bone', F1, G0, [(q, dict(x=0, y=-210), None)], 'F2_tz_cabeca')
braco('F2_tz_braco', F1, G0, [(q, SEGURA, 1), (q+10, (-53, -135), 1), (q+20, SEGURA, 1), (GRUDA+2, SEGURA, 1), (GRUDA+8, (-58, -127), 1), (G0-1, (-58, -127), 1)], 'F2_tz_corpo')
K('F2_lasanha', 'lasanha', F1, G0, [(q, dict(x=486-308, y=372-700, sx=.86, sy=.86, r=4), 'SineInOut'), (q+10, dict(y=368-700, r=1), 'SineInOut'), (q+20, dict(y=372-700, r=4), None), (GRUDA+2, {}, 'QuadOut'), (GRUDA+8, dict(x=492-308, r=-7), None)] + [(GRUDA+10+3*i, dict(r=(-5, -8)[i % 2]), None) for i in range(5)], 'F2_tz_corpo')
K('F2_lingua', 'lingua', F1, G0, [(q, dict(x=10, y=-40, sx=.72, r=14), 'SineInOut'), (q+7, dict(sx=.86, r=-12), 'SineInOut'), (q+13, dict(sx=.72, r=14), 'SineInOut'), (q+20, dict(sx=.86, r=-12), 'SineInOut'), (GRUDA, dict(sx=.8, r=4), 'QuadOut'), (GRUDA+7, dict(sx=1.28, sy=.74, r=16), None)] + [(GRUDA+9+2*i, dict(sx=(1.24, 1.3)[i % 2], r=(14, 17)[i % 2]), None) for i in range(7)], 'F2_tz_cabeca')
K('F2_legenda', 'leg_mundo', q, G0, [(q, dict(x=640, y=-70), 'BackOut'), (q+6, dict(y=62), None)])

# ------------------------------------------------ PLANO G: o enterro. Aos 0:40 ela atola: estava viva
q = G0; J = 58; A = q + J; pula = lambda y, d, a=26: [(A+d, dict(y=y), 'QuadOut'), (A+d+4, dict(y=y-a), 'QuadIn'), (A+d+9, dict(y=y), None)]
K('G_campo', 'cenario_enterro', G0, H0, [(q, dict(x=640, y=360), None)])
K('G_caixa_fundo', 'caixa_fundo', G0, H0, [(q, dict(x=628, y=654, sx=.86, sy=.86), None)])
def sacode(x, y, s): return [(A+i, dict(x=x+(-7, 7)[i//2 % 2], sx=s*(1.05, .96)[i//2 % 2], sy=s*(.9, 1.1)[i//2 % 2], r=(-3, 3)[i//2 % 2]), None) for i in range(0, 14, 2)] + [(A+14, dict(x=x, sx=s, sy=s, r=0), 'QuadOut')]
K('G_impressora', 'impressora', G0, H0, [(q, dict(x=628, y=622, sx=.86, sy=.86), None)] + sacode(628, 622, .86) + [(A+18, dict(sy=.94, sx=.83), 'QuadInOut'), (A+24, dict(sy=.86, sx=.86), 'SineInOut'), (A+40, dict(sy=.89), 'SineInOut'), (A+56, dict(sy=.86), None)]); I = 'G_impressora'
K('G_imp_olhos', 'imp_morta', G0, H0, [(q, {}, None), (A, dict(sym='imp_susto'), None), (A+18, dict(sym='imp_felizes'), None)], I)
K('G_painel', 'painel_reto', G0, H0, [(q, dict(x=110, y=-129), None), (A, dict(sym='atolou', sx=.98, sy=.98), None)], I)
K('G_papel', 'sanfona', A, H0, [(A, dict(x=-4, y=-198, sy=-.08), 'QuadOut'), (A+4, dict(sy=-.7), None), (A+7, {}, 'QuadOut'), (A+11, dict(sy=-1.05), 'QuadInOut'), (A+15, dict(sy=-.92), None)], I)
K('G_caixa', 'caixa', G0, H0, [(q, dict(x=628, y=654, sx=.86, sy=.86), None)] + [(A+i, dict(x=628+(-4, 4)[i//2 % 2], r=(-1, 1)[i//2 % 2]), None) for i in range(0, 12, 2)] + [(A+12, dict(x=628, r=0), None)])
K('G_coroa', 'coroa', G0, H0, [(q, dict(x=322, y=462, sx=.8, sy=.8), None), (A, {}, 'QuadOut'), (A+4, dict(r=5), 'QuadInOut'), (A+9, dict(r=-3), 'QuadInOut'), (A+14, dict(r=0), None)])
# o viuvo
K('G_micro', 'mo_corpo', G0, H0, [(q, dict(x=886, y=668, sx=.6, sy=.6), 'SineInOut'), (q+16, dict(sy=.57), 'SineInOut'), (q+32, dict(sy=.6), 'SineInOut'), (q+48, dict(sy=.57), None)] + [(A+3, dict(sy=.6), 'QuadOut')] + [(A+8, dict(y=628, sy=.66, sx=.56, r=-6), 'QuadIn'), (A+13, dict(y=668, sy=.54, sx=.64, r=0), 'QuadOut'), (A+17, dict(sy=.6, sx=.6), None), (A+26, {}, 'QuadOut'), (A+30, dict(y=636, r=5), 'QuadIn'), (A+34, dict(y=668, r=0), None), (A+42, {}, 'QuadOut'), (A+46, dict(y=640, r=-5), 'QuadIn'), (A+50, dict(y=668, r=0), None)])
K('G_micro_cara', 'mo_triste', G0, H0, [(q, {}, None), (A+5, dict(sym='mo_feliz'), None)], 'G_micro')
# Toezim, com o bone no peito
g = .56
toezim('G_tz_', G0, H0, 112, 538, g, [(q+24, dict(sy=g*.985), 'SineInOut'), (q+48, dict(sy=g), None)] + pula(538, 2) + [(A+26, {}, 'SineInOut'), (A+38, dict(sy=g*1.02), 'SineInOut'), (A+50, dict(sy=g), 'SineInOut'), (A+62, dict(sy=g*1.02), None)],
    [(q, dict(r=10), 'SineInOut'), (q+24, dict(r=7), 'SineInOut'), (q+48, dict(r=10), None), (A+2, {}, 'QuadOut'), (A+6, dict(r=-6, sy=1.06), 'QuadInOut'), (A+12, dict(r=0, sy=1), None), (A+26, {}, 'SineInOut'), (A+38, dict(r=6), 'SineInOut'), (A+52, dict(r=-2), 'SineInOut'), (A+66, dict(r=5), None)],
    [(q, dict(sym='tz_olhos_t'), None), (A+2, dict(sym='tz_olhos', sx=1.25, sy=1.3), None), (A+22, dict(sx=1.05, sy=1.05), None)], [(q, dict(sym='tz_boca_t'), None), (A+2, dict(sym='tz_boca', sx=.75, sy=1.25), None), (A+22, dict(sx=1, sy=1), None)])
K('G_tz_cabelo', 'tz_cabelo', G0, H0, [(q, {}, None)], 'G_tz_cabeca')
m = mao(PEITO); K('G_tz_bone', 'tz_bone', G0, H0, [(q, dict(x=m[0]+4-308, y=m[1]+20-700, r=-14, sx=.82, sy=.82), None)], 'G_tz_corpo')
K('G_tz_album', 'tz_album', G0, H0, [(q, rel((250, 500), (308, 700)), None)], 'G_tz_corpo')
braco('G_tz_braco', G0, H0, [(q, PEITO, 1), (A, PEITO, 1)], 'G_tz_corpo')
# Seu Geraldao: soluca e mastiga ao mesmo tempo
g = .57; y = 616
K('G_ge_pernas', 'g_pernas', G0, H0, [(q, dict(x=1172, y=y, sx=g, sy=g), None)] + pula(y, 3))
K('G_ge_corpo', 'g_corpo', G0, H0, [(q, dict(x=1172, y=y, sx=g, sy=g), None)] + [(q+6+i*8, dict(sy=g*(1.02, .985)[i % 2]), 'SineInOut') for i in range(6)] + [(A, dict(sy=g), None)] + pula(y, 3) + [(A+30, {}, 'SineInOut'), (A+40, dict(sy=g*1.025), 'SineInOut'), (A+50, dict(sy=g*.99), 'SineInOut'), (A+60, dict(sy=g*1.02), None)]); G = 'G_ge_corpo'
K('G_ge_braco_D', 'g_braco', G0, H0, [(q, rel((172, 436), g0), None)], G)
K('G_ge_cabeca', 'g_cab', G0, H0, [(q, dict(**rel(gc, g0), r=-3), 'SineInOut')] + [(q+6+i*8, dict(r=(4, -3)[i % 2]), 'SineInOut') for i in range(6)] + [(A+3, dict(r=-4, sy=1.05), 'QuadInOut'), (A+10, dict(r=0, sy=1), None), (A+30, {}, 'SineInOut'), (A+40, dict(r=-4), 'SineInOut'), (A+52, dict(r=3), 'SineInOut'), (A+64, dict(r=-3), None)], G); GH = 'G_ge_cabeca'
K('G_ge_olhos', 'g_olhos_choro', G0, H0, [(q, rel((380, 200), gc), None), (A+3, dict(sym='ge_susto'), None), (A+30, dict(sym='g_olhos_marejados'), None)], GH)
K('G_ge_sobr', 'g_sobrancelhas_choro', G0, H0, [(q, dict(x=-2, y=-220), None), (A+3, dict(y=-246), None), (A+30, dict(y=-226), None)], GH)
K('G_ge_boca', 'g_boca_tremida', G0, H0, [(q, dict(x=0, y=-34), None)] + [(q+4+i*4, dict(sym=('g_boca', 'g_boca_tremida')[i % 2], y=(-40, -34)[i % 2]), None) for i in range(13)] + [(A+3, dict(sym='ge_boca_o', y=-24), None), (A+30, dict(sym='g_boca', y=-40), None)], GH)
K('G_ge_bigode', 'g_bigode', G0, H0, [(q, rel((381, 310), gc), None)] + [(q+4+i*4, dict(r=(3, -3)[i % 2]), 'SineInOut') for i in range(12)] + [(A+3, dict(r=0, y=-84), None), (A+30, dict(y=-70), None)], GH)
K('G_ge_nariz', 'g_nariz', G0, H0, [(q, rel((380, 240), gc), None)], GH)
for lado, x in (('a', -72), ('b', 68)): K('G_jato_' + lado, 'g_jato_' + lado, G0, A+3, [(q, dict(x=x, y=-166, sx=.9, sy=.8), 'SineInOut')] + [(q+5*i, dict(sx=(.9, .78)[i % 2], sy=(.8, .92)[i % 2], r=(3, -3)[i % 2]), 'SineInOut') for i in range(1, 12)], GH)
K('G_ge_braco_E', 'ge_braco', G0, H0, [(q, rel((590, 440), g0), 'SineInOut')] + [(q+8+i*8, dict(r=(5, 0)[i % 2]), 'SineInOut') for i in range(6)] + [(A+3, dict(r=-4), None)], G)
K('G_pao', 'pao', G0, A+24, [(q, dict(x=-168, y=88, sx=.92, sy=.92, r=-12), None), (A+3, dict(x=-168, y=88), 'QuadOut'), (A+11, dict(x=-430, y=-230, r=-150), 'QuadIn'), (A+23, dict(x=-560, y=420, r=-330), None)], 'G_ge_braco_E')
K('G_ge_mao', 'ge_mao', G0, H0, [(q, dict(x=-146, y=92, r=16), None)], 'G_ge_braco_E')
K('G_bandeja', 'bandeja', G0, H0, [(q, dict(x=318, y=692, sx=.72, sy=.72), None)] + pula(692, 1, 12))
K('G_silencio', 'leg_silencio', G0, A+20, [(q, dict(x=640, y=66), None), (A+15, {}, 'QuadIn'), (A+19, dict(y=-80), None)])
K('G_seg', 'seg0', G0, A+20, [(q, dict(x=918, y=92), None)] + [(q+d, dict(sym=f'seg{i+1}'), None) for i, d in enumerate((10, 15, 20, 25, 30, 40, 52))] + [(A+15, {}, 'QuadIn'), (A+19, dict(y=-54), None)])
K('G_crrrec', 'crrrec', A, A+22, [(A, dict(x=628, y=212, sx=.3, sy=.3, r=-8), 'BackOut'), (A+4, dict(sx=.94, sy=.94, r=-4), None)] + [(A+6+2*i, dict(x=628+(-4, 4)[i % 2], r=(-5, -3)[i % 2]), None) for i in range(5)] + [(A+17, dict(x=628), 'QuadIn'), (A+21, dict(sx=.3, sy=.1), None)])
K('G_legenda', 'leg_religa', A+20, H0, [(A+20, dict(x=640, y=-70), 'BackOut'), (A+26, dict(y=62), None)])

# ------------------------------------------------ PLANO H: 1 bilhao de toners, todos magenta. Continua sem ciano
q = H0; PARA = q + 20
K('H_estrada', 'cenario_estrada', H0, N, [(q, dict(x=640, y=360), None)])
hs, hx, hy = 1.12, 330, 590
K('H_caixa_fundo', 'caixa_fundo', H0, N, [(q, dict(x=hx, y=hy+30, sx=hs, sy=hs), None)])
K('H_impressora', 'impressora', H0, N, [(q, dict(x=hx, y=hy, sx=hs, sy=hs), 'SineInOut'), (q+10, dict(sy=hs*1.03), 'SineInOut'), (PARA, dict(sy=hs), 'QuadOut'), (PARA+4, dict(y=hy-20, sy=hs*1.08), 'QuadIn'), (PARA+8, dict(y=hy, sy=hs*.95), 'QuadOut'), (PARA+12, dict(sy=hs), None)] + [(q+38+3*i, dict(sy=hs*(.96, 1.02)[i % 2], r=(-1.5, 1.5)[i % 2]), 'SineInOut') for i in range(8)] + [(q+62, dict(sy=hs, r=0), None)]); I = 'H_impressora'
K('H_papel', 'sanfona', H0, N, [(q, dict(x=-4, y=-198, sy=-.92), None)], I)
K('H_imp_olhos', 'imp_felizes', H0, N, [(q, {}, None), (q+34, dict(sym='imp_susto'), None), (q+61, dict(sym='imp_olhos'), None)], I)
K('H_painel', 'atolou', H0, N, [(q, dict(x=110, y=-129), None), (q+30, dict(sym='painel_ciano'), None), (q+62, dict(sx=1, sy=1), 'BackOut'), (q+66, dict(sx=1.1, sy=1.1), None)], I)
K('H_caixa', 'caixa', H0, N, [(q, dict(x=hx, y=hy+30, sx=hs, sy=hs), None)])
c1 = .76; tx1 = 930; ty1 = 668
cam = [(q, dict(x=1720, y=ty1, sx=c1, sy=c1, r=0), 'Linear'), (PARA-7, dict(x=1090, r=0), 'QuadOut'), (PARA, dict(x=tx1-16, r=-2.5), 'QuadInOut'), (PARA+5, dict(x=tx1, r=1), 'QuadInOut'), (PARA+9, dict(r=0), None)] + [(q+32+4*i, dict(sy=c1*(1.03, .98)[i % 2]), 'SineInOut') for i in range(7)] + [(q+62, dict(sy=c1), None)]
K('H_cam_atras', 'cam_atras', H0, N, cam)
K('H_ze', 'ze', H0, N, [(q, dict(x=-290, y=-212, sx=.56, sy=.56, r=-6), 'SineInOut')] + [(q+5*i, dict(r=(7, -7)[i % 2]), 'SineInOut') for i in range(1, 17)], 'H_cam_atras')
K('H_cam_frente', 'cam_frente', H0, N, [(q, {}, None)], 'H_cam_atras')
for i, x in enumerate((-300, 60, 440)): K(f'H_roda{i+1}', 'roda', H0, N, [(q, dict(x=x, y=-42, r=0), 'Linear'), (PARA-7, dict(r=-640), 'QuadOut'), (PARA, dict(r=-900), None)], 'H_cam_atras')
sorte = random.Random(7); alvo = []      # monte: de tras para a frente, sem tampar os olhos nem o visor
for fila, (y, x0, x1, n) in enumerate(((556, 60, 600, 7), (600, 20, 640, 8), (646, 30, 660, 8), (694, 10, 680, 9))):
    for i in range(n): alvo.append((x0 + (x1-x0)*i/(n-1) + sorte.uniform(-16, 16), y + sorte.uniform(-10, 10), sorte.uniform(-32, 32)))
for i, (x, y, r) in enumerate(alvo):
    s0 = q + 25 + round(i*.8); x0 = 850 + sorte.uniform(-30, 60); topo = 170 + sorte.uniform(-60, 60); gira = sorte.choice((-360, 360))
    K(f'H_toner{i+1:02d}', 'toner', s0, N, [(s0, dict(x=x0, y=380, sx=.6, sy=.6, r=r+gira), 'QuadOut'), (s0+4, dict(x=x0 + (x-x0)*.4, y=topo, sx=1, sy=1, r=r+gira*.5), 'QuadIn'), (s0+10, dict(x=x, y=y, sx=1.12, sy=.84, r=r), 'QuadOut'), (min(s0+13, N-1), dict(sx=1, sy=1), None)])
K('H_legenda', 'leg_magenta', q+44, N, [(q+44, dict(x=904, y=-70), 'BackOut'), (q+50, dict(y=70), None)])

# ------------------------------------------------ camera: tranco pequeno na pancada e aproximacao no chefe
c.camera([(0, 100, 0, 0), (40, 104, 9, 5), (42, 104, -8, -4), (44, 103, 5, 3), (46, 102, -2, 0), (48, 100, 0, 0), (B0+25, 103, 0, 7), (B0+27, 102, 0, -4),
    (B0+29, 100, 0, 0), (E0, 100, 0, 0)] + [(E0 + i*8, 100 + 8*u, 0, -22*u) for i, u in ((i, i/9) for i in range(1, 10))] + [(F0-1, 108, 0, -22), (F0, 100, 0, 0)]
    + [(G0+J, 100, 0, 0), (G0+J+2, 103, 7, 4), (G0+J+4, 103, -6, -4), (G0+J+6, 102, 4, 2), (G0+J+8, 100, 0, 0), (H0, 100, 0, 0), (H0+21, 102, -5, 3), (H0+23, 101, 4, -2), (H0+25, 100, 0, 0)]
    + [(H0+54+i, 100 + 34*u, -160*u, 62*u) for i, u in ((i, (i/14)**2*(3-2*i/14)) for i in range(15))])
for n in ('A_visor', 'B_tarja', 'D_legenda1', 'D_legenda2', 'F_legenda', 'F2_legenda', 'G_silencio', 'G_seg', 'G_legenda', 'H_legenda'): c.a('layer.set_attached', layer=c.cam[n], attached=True)
print('camadas', len(c.cam), 'chaves', c.chaves)
c.salva()
