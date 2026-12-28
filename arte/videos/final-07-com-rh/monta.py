#!/usr/bin/env python3
"""Monta o final 7 Com RH no AniCraft. 1280x720, 24 quadros/s, 712 quadros (29,7 s), sem som.
Rode por refaz.sh. Usa pecas de ../final-07/pecas (nao apague de la) e as novas em pecas/rh_extras.svg."""
import os, sys, tempfile, math
AQUI = os.path.dirname(os.path.abspath(__file__)); ARTE = os.path.dirname(os.path.dirname(AQUI)); F7 = ARTE + '/videos/final-07'
sys.path.insert(0, ARTE + '/ferramentas')
from anicraft import Cena
from partes import recorta
# A crime, B plantao (igual ao modelo), C convite, D a filha, E chefe e o lenco, F licenca, G conversa com o Ze, H bilhete na copa
N = 712; A0, B0, C0, D0, E0, F0, G0, H0 = 0, 92, 138, 184, 232, 308, 420, 544
c = Cena(AQUI + '/final-07-com-rh.anicraft', 1280, 720, 24, N)
P = F7 + '/pecas/'; R = AQUI + '/pecas/'; T = tempfile.mkdtemp() + '/'
for n in 'impressora imp_olhos imp_susto imp_morta painel_ciano painel_pulso painel_reto calculadora cursor impacto fumaca pagina bip mesinha visor carimbo holofote convite circulo legenda2 cenario_copa'.split(): c.lib(n, P + n + '.svg')
for n in 'cenario_acolhimento cenario_conversa'.split(): c.lib(n, R + n + '.svg')
for n in 'ala corredor plantao tarja_plantao mesa_escura sala_chefe'.split(): c.lib(n, f'{ARTE}/cenario/{n}.svg')
c.lib('foto2', F7 + '/foto2-ruim.jpg')
GE, GX, CI = ARTE + '/personagens/seu-geraldao.svg', P + 'geraldao_extras.svg', ARTE + '/personagens/cidinha.svg'
def parte(nome, arq, grupos, pivo, sem=()): recorta(arq, grupos, pivo, T + nome + '.svg', sem); c.lib(nome, T + nome + '.svg')
for n in 'fogo_a fogo_b fogo_c mo_corpo ge_braco ge_mao'.split(): parte(n, P + 'conta_extras.svg', [n], (0, 0))
RX = '''ci_sup ci_ante ci_mao ci_olhos_lado ci_olhos_abertos ci_olhos_cansados ci_olhos_fechados ci_boca_fala ci_boca_reta ci_boca_doce form_azul licenca deferido reincidente
carimbo_tool cartao_toner bilhete bilhete_dobra mo_cara_triste mo_cara_relogio mo_cara_enjoo mo_cara_plim vis_luto vis_t48 vis_t47 vis_t46 vis_t45 vis_t3 vis_t2 vis_t1 vis_t0 vis_pronto
peixe peixe_rabo fedor plim prato guardanapo ze_corpo ze_braco_e ze_braco_d ze_feliz ze_atento ze_desvia caneca caneca_noiva grampeador gramp_noivo coracao braco_lenco braco_cola leg_foco balcao mesa_rh'''.split()
for n in RX: parte(n, R + 'rh_extras.svg', [n], (0, 0))
# Seu Geraldao, como no modelo
gc, g0 = (382, 380), (380, 720)
parte('g_corpo', GE, ['corpo'], g0); parte('g_corpo_s', GE, ['corpo'], g0, ['cracha']); parte('g_braco', GE, ['braco_D'], (172, 436))
parte('g_cab', GE, ['cabeca'], gc, ['boca', 'olhos', 'sobrancelhas', 'bigode', 'nariz', 'suor'])
parte('g_olhos', GE, ['olhos'], (380, 200)); parte('g_sobr', GE, ['sobrancelhas'], (380, 160)); parte('g_boca', GE, ['boca'], (382, 340))
parte('g_bigode', GE, ['bigode'], (381, 310)); parte('g_nariz', GE, ['nariz'], (380, 240))
for k, p in dict(olhos_choro=(380, 200), olhos_marejados=(380, 200), olhos_nervosos=(380, 200), pupilas=(380, 200), sobrancelhas_choro=(380, 160), boca_choro=(382, 340), boca_tremida=(382, 340), jato_a=(310, 214), jato_b=(450, 214), gota=(250, 116), faixa=(380, 720)).items(): parte('g_' + k, GX, [k], p)
# Cidinha: o desenho aprovado, em partes
c0, cc = (300, 800), (298, 486)
parte('ci_tras', CI, ['cabelo_tras'], cc); parte('ci_corpo', CI, ['pernas', 'corpo'], c0); parte('ci_prancheta', CI, ['braco_D'], (238, 540)); parte('ci_aceno', CI, ['braco_E'], (362, 540))
parte('ci_cabeca', CI, ['cabeca'], cc, ['olhos', 'oculos', 'boca']); parte('ci_olhos', CI, ['olhos'], (296, 380)); parte('ci_oculos', CI, ['oculos'], (296, 380)); parte('ci_boca', CI, ['boca'], (297, 444))
def K(nome, sym, ini, fim, chaves, pai=None):
    q = [k[0] for k in chaves]
    if q[0] != ini or q != sorted(set(q)) or q[-1] >= fim or fim > N: raise SystemExit(f'{nome}: chaves {q} nao cabem em {ini}..{fim-1}')
    return c.camada(nome, sym, ini, fim, chaves, pai)
def rel(p, pai): return dict(x=p[0] - pai[0], y=p[1] - pai[1])
S = 'SineInOut'
def cidinha(p, ini, fim, x, y, s, corpo=(), cabeca=(), olhos=(), boca=()):
    K(p + 'tras', 'ci_tras', ini, fim, [(ini, rel(cc, c0), None)] + list(cabeca))
    K(p + 'corpo', 'ci_corpo', ini, fim, [(ini, dict(x=x, y=y, sx=s, sy=s), None)] + list(corpo))
    c.a('layer.set_parent', layer=c.cam[p + 'tras'], parent=c.cam[p + 'corpo'], keep=False)
    K(p + 'prancheta', 'ci_prancheta', ini, fim, [(ini, rel((238, 540), c0), None)], p + 'corpo')
    K(p + 'cabeca', 'ci_cabeca', ini, fim, [(ini, rel(cc, c0), None)] + list(cabeca), p + 'corpo')
    K(p + 'boca', 'ci_boca', ini, fim, [(ini, rel((297, 444), cc), None)] + list(boca), p + 'cabeca')
    K(p + 'olhos', 'ci_olhos', ini, fim, [(ini, rel((296, 380), cc), None)] + list(olhos), p + 'cabeca')
    K(p + 'oculos', 'ci_oculos', ini, fim, [(ini, rel((296, 380), cc), None)], p + 'cabeca')
# Braco dela: a mao vai ate um alvo (coordenadas do personagem); cotovelo para baixo e para fora
OMB, L1, L2 = (362, 546), 86, 104
def ik(alvo):
    dx, dy = alvo[0] - OMB[0], alvo[1] - OMB[1]; d = min(math.hypot(dx, dy), L1 + L2 - 1); d = max(d, abs(L1 - L2) + 4)
    base = math.degrees(math.atan2(-dx, dy)); a = math.degrees(math.acos((L1*L1 + d*d - L2*L2)/(2*L1*d))); b = math.degrees(math.acos((L1*L1 + L2*L2 - d*d)/(2*L1*L2)))
    return base + a, -(180 - b)
def alcanca(nome, ini, fim, alvos, pai, objeto=None):
    """alvos: (quadro, (x, y)). Entre dois alvos diferentes vai de 2 em 2 quadros, com aceleracao e freio.
    objeto: (simbolo, inicio, fim, deslocamento, escala, giro no mundo)"""
    poses = []
    for (q0, p0), (q1, p1) in zip(alvos, alvos[1:]):
        if p0 == p1: poses.append((q0, p0)); continue
        n = max(1, (q1 - q0)//2)
        for i in range(n):
            u = i/n; u = u*u*(3 - 2*u); poses.append((q0 + round(i*(q1 - q0)/n), (p0[0] + (p1[0]-p0[0])*u, p0[1] + (p1[1]-p0[1])*u)))
    poses.append(alvos[-1]); ang = [(q, *ik(p)) for q, p in poses]
    lin = lambda i: 'Linear' if i < len(ang) - 1 else None
    K(nome, 'ci_sup', ini, fim, [(q, dict(**rel(OMB, c0), r=a), lin(i)) for i, (q, a, b) in enumerate(ang)], pai)
    K(nome + '_ante', 'ci_ante', ini, fim, [(q, dict(x=0, y=L1, r=b), lin(i)) for i, (q, a, b) in enumerate(ang)], nome)
    if objeto:
        sym, oi, of, (ox, oy), e, giro = objeto; ch = []
        def em(q):
            for (q0, a0, b0), (q1, a1, b1) in zip(ang, ang[1:]):
                if q0 <= q <= q1: u = (q - q0)/(q1 - q0); return a0 + b0 + (a1 + b1 - a0 - b0)*u
            return ang[-1][1] + ang[-1][2]
        for q in sorted({oi} | {q for q, _, _ in ang if oi < q < of}):
            t = math.radians(-em(q)); vx, vy = ox*math.cos(t) - oy*math.sin(t), ox*math.sin(t) + oy*math.cos(t)
            ch.append((q, dict(x=vx, y=98 + vy, sx=e, sy=e, r=giro - em(q)), 'Linear'))
        ch[-1] = (*ch[-1][:2], None); K(nome + '_obj', sym, oi, of, ch, nome + '_ante')
    K(nome + '_mao', 'ci_mao', ini, fim, [(ini, dict(x=0, y=80), None)], nome + '_ante')

# ------------------------------------------------ PLANO A: o crime, com o RH na sala
K('A_ala', 'ala', A0, B0, [(A0, dict(x=640, y=360), None)])
K('A_mesinha', 'mesinha', A0, B0, [(A0, dict(x=730, y=520), None), (24, dict(y=526), 'QuadOut'), (30, dict(y=520), None)])
ix, iy = 730, 518; M = 16      # M: quanto este plano comeca adiantado em relacao ao modelo
K('A_impressora', 'impressora', A0, B0, [(0, dict(x=ix, y=iy, sy=1.02), S), (10, dict(sy=1), None), (20, dict(sx=1.04, sy=.95, r=2), None),
    (24, dict(x=ix-34, y=iy, sx=1.2, sy=.74, r=-7), 'QuadOut'), (28, dict(x=ix-46, y=iy-44, sx=.88, sy=1.18, r=-15), 'QuadIn'),
    (33, dict(x=ix-22, y=iy, sx=1.14, sy=.84, r=4), 'QuadOut'), (37, dict(sx=.95, sy=1.07, r=-3), 'QuadInOut'), (41, dict(sx=1, sy=1, r=0), None),
    (46, dict(sx=1.05, sy=.93), 'QuadOut'), (49, dict(sx=.98, sy=1.03), 'QuadIn'), (52, dict(sx=1.05, sy=.93), 'QuadOut'), (55, dict(sx=.98, sy=1.03), 'QuadIn'), (58, dict(sx=1.06, sy=.92), 'QuadOut'), (62, dict(sx=1, sy=1), S),
    (78, dict(sx=1.03, sy=.95), 'QuadInOut'), (88, dict(sx=1.08, sy=.86, r=1.5), None)])
I = 'A_impressora'
K('A_imp_olhos', 'imp_olhos', A0, B0, [(0, {}, None), (15, dict(sym='imp_susto'), None), (30, dict(sym='imp_morta'), None)], I)
K('A_painel', 'painel_ciano', A0, B0, [(0, dict(x=110, y=-129), None), (30, dict(sym='painel_pulso', sx=.9), S), (38, dict(sx=1.1), S), (46, dict(sx=.9), S), (54, dict(sx=1.1), S), (62, dict(sx=.7, sy=.6), None), (68, dict(sym='painel_reto', sx=1, sy=1), None)], I)
def fogo(nome, ini, fim, x, y, e, fase):
    ordem = 'abcbacbcacabcab'; ch = [(ini, dict(x=x, y=y, sx=.1, sy=.1), 'BackOut')]
    for i, q in enumerate(range(ini + 5, fim - 8, 4)):
        j = (i + fase) % 15; ch.append((q, dict(sym='fogo_' + ordem[j], sx=e*(1, .9, 1.08, .95)[j % 4], sy=e*(1, 1.22, .86, 1.12, .94)[j % 5], r=(-5, 3, 7, -2, 5, -7)[j % 6]), S))
    K(nome, 'fogo_a', ini, fim, ch + [(fim - 7, dict(sx=e*.8, sy=e*.45, r=0), 'QuadIn'), (fim - 1, dict(sx=e*.3, sy=.04), None)], I)
fogo('A_fogo1', 32, 88, -78, -186, .62, 0); fogo('A_fogo2', 37, 84, 14, -190, .4, 4); fogo('A_fogo3', 44, 78, 96, -192, .28, 9)
K('A_pagina_sai', 'pagina', 46, 62, [(46, dict(x=-4, y=-44, sx=.94, sy=.06), 'QuadOut'), (49, dict(sy=.3), None), (52, dict(sy=.3), 'QuadOut'), (55, dict(sy=.62), None), (58, dict(sy=.62), 'QuadOut'), (61, dict(sy=1), None)], I)
K('A_pagina_cai', 'pagina', 62, B0, [(62, dict(x=ix-26, y=iy-44, sx=.94, r=0), 'QuadIn'), (68, dict(x=ix-70, y=iy+10, r=26), S), (76, dict(x=ix-10, y=iy+66, r=-24), S), (84, dict(x=ix-96, y=iy+100, r=16, sy=.7), 'QuadOut'), (88, dict(x=ix-110, y=iy+104, r=8, sy=.5), None)])
for n, (q, x, s) in enumerate([(27, 40, .6), (32, -60, .8), (40, 90, .55)]):
    K(f'A_fumaca{n+1}', 'fumaca', q, q+26, [(q, dict(x=ix+x, y=iy-190, sx=s*.4, sy=s*.4, a=95), 'QuadOut'), (q+12, dict(x=ix+x+18, y=iy-270, sx=s, sy=s, r=20, a=80), 'Linear'), (q+25, dict(x=ix+x-6, y=iy-350, sx=s*1.3, sy=s*1.3, r=50, a=0), None)])
s, x, y = .66, 236, 624     # Cidinha nao se abala: pisca, sorri e tira o formulario azul da prancheta
cidinha('A_c_', A0, B0, x, y, s,
    [(24, dict(sx=s*1.03, sy=s*.96), 'QuadOut'), (28, dict(y=y-6, sx=s*.98, sy=s*1.03), 'QuadIn'), (33, dict(y=y, sx=s, sy=s), None), (46, {}, S), (58, dict(r=3), None)],
    [(8, dict(r=-3), S), (18, dict(r=3), None), (24, dict(r=-4), 'QuadOut'), (30, dict(r=2), S), (38, dict(r=0), None), (46, {}, S), (58, dict(r=5), S), (74, dict(r=2), S), (88, dict(r=6), None)],
    [(16, dict(sym='ci_olhos_lado'), None), (25, dict(sym='ci_olhos_abertos'), None), (34, dict(sym='ci_olhos_fechados'), None), (39, dict(sym='ci_olhos_lado'), None), (70, dict(sym='ci_olhos_fechados'), None), (74, dict(sym='ci_olhos_lado'), None)],
    [(25, dict(sym='ci_boca_reta'), None), (38, dict(sym='ci_boca_doce'), None), (58, dict(sym='ci_boca_fala', sy=1), S), (62, dict(sy=.6), S), (66, dict(sy=1), S), (70, dict(sy=.6), S), (74, dict(sy=1), None), (78, dict(sym='ci_boca', sy=1), None)])
K('A_c_aceno', 'ci_aceno', A0, 24, [(0, dict(**rel((362, 540), c0), r=0), S), (5, dict(r=-9), S), (11, dict(r=5), S), (17, dict(r=-7), S), (23, dict(r=0), None)], 'A_c_corpo')
alcanca('A_c_braco', 24, B0, [(24, (472, 480)), (28, (478, 470)), (38, (330, 640)), (44, (330, 640)), (56, (520, 470)), (60, (512, 480)), (74, (512, 480)), (80, (518, 470)), (86, (512, 480)), (91, (512, 480))], 'A_c_corpo', ('form_azul', 42, B0, (26, -92), 1.12, 6))
K('A_calculadora', 'calculadora', 0, 46, [(0, dict(x=1060, y=400, sx=.74, sy=.74, r=-6), S), (4, dict(x=1052, y=396), 'QuadInOut'),
    (14, dict(x=1196, y=486, r=30, sx=.7, sy=.78), 'SineOut'), (18, dict(x=1206, y=492, r=34), 'QuadIn'), (21, dict(x=1040, y=404, r=-20, sx=.96, sy=.6), 'Linear'),
    (24, dict(x=872, y=372, r=-60, sx=.56, sy=.88), 'QuadOut'), (27, dict(x=930, y=250, r=-190, sx=.74, sy=.74), 'SineOut'), (33, dict(x=1010, y=170, r=-420), 'SineIn'), (39, dict(x=1086, y=360, r=-640), 'Linear'), (45, dict(x=1150, y=800, r=-860), None)])
K('A_cursor', 'cursor', 0, 68, [(0, dict(x=1080, y=430, sx=1.15, sy=1.15), S), (4, dict(x=1072, y=426), 'QuadInOut'), (14, dict(x=1216, y=516), 'SineOut'), (18, dict(x=1226, y=522), 'QuadIn'), (21, dict(x=1060, y=434), 'QuadOut'), (26, dict(x=1010, y=412), S), (34, dict(x=1024, y=418), None), (46, dict(), 'QuadIn'), (67, dict(x=1400, y=640), None)])
K('A_impacto', 'impacto', 24, 31, [(24, dict(x=850, y=372, sx=.7, sy=.7), 'BackOut'), (27, dict(sx=1.25, sy=1.25, r=14), 'QuadIn'), (30, dict(sx=.3, sy=.3, r=30), None)])
K('A_bip', 'bip', 68, B0, [(68, dict(x=780, y=196, sx=.1, sy=.7, r=-3), 'BackOut'), (74, dict(sx=1, sy=1), 'Linear'), (86, dict(sx=1.12, sy=1), 'QuadIn'), (91, dict(sx=1.2, sy=.12), None)])
K('A_visor', 'visor', A0, B0, [(0, dict(x=640, y=360), None)])

# ------------------------------------------------ PLANO B: plantao, igual ao modelo
K('B_estudio', 'plantao', B0, C0, [(B0, dict(x=640, y=360, sx=1.05, sy=1.05), None)])
K('B_corredor', 'corredor', B0, C0, [(B0, dict(x=436, y=268, sx=.9, sy=.9, r=-1), 'Linear'), (C0-1, dict(sx=.97, sy=.97), None)])
gs = .84; gx, gy = 1030, 760
K('B_g_corpo', 'g_corpo', B0, C0, [(B0, dict(x=gx, y=gy, sx=gs, sy=gs), S)] + [(B0+q, dict(sy=gs*(1.012 if i % 2 == 0 else 1)), S) for i, q in enumerate(range(8, C0-B0, 8))])
G = 'B_g_corpo'
K('B_g_braco_D', 'g_braco', B0, C0, [(B0, rel((172, 436), g0), None)], G); K('B_g_braco_E', 'g_braco', B0, C0, [(B0, dict(x=208, y=-284, sx=-1), None)], G)
K('B_g_cabeca', 'g_cab', B0, C0, [(B0, dict(**rel(gc, g0), r=0), None)] + [(B0+q, dict(r=r), S) for q, r in ((6, -2), (18, 2), (30, -2), (42, 2))], G); GH = 'B_g_cabeca'
K('B_g_olhos', 'g_olhos_nervosos', B0, C0, [(B0, rel((380, 200), gc), None)], GH)
K('B_g_pupilas', 'g_pupilas', B0, C0, [(B0, dict(x=-2-14, y=-180), None), (B0+12, {}, 'QuadInOut'), (B0+16, dict(x=-2+15), None), (B0+26, dict(sx=.8, sy=.8), 'QuadInOut'), (B0+30, dict(x=-2-15), None), (B0+40, {}, 'QuadInOut'), (B0+44, dict(x=8), None)], GH)
K('B_g_sobr', 'g_sobrancelhas_choro', B0, C0, [(B0, dict(x=-2, y=-220), S), (B0+24, dict(y=-228), None)], GH)
K('B_g_boca', 'g_boca_tremida', B0, C0, [(B0, dict(x=0, y=-34), None)] + [(B0+q, dict(x=(-2, 2)[(q//3) % 2]), None) for q in range(3, C0-B0, 3)], GH)
K('B_g_bigode', 'g_bigode', B0, C0, [(B0, rel((381, 310), gc), None)], GH); K('B_g_nariz', 'g_nariz', B0, C0, [(B0, rel((380, 240), gc), None)], GH)
for n, (q, x, y) in enumerate([(0, -120, -250), (12, 128, -260), (24, -132, -230), (34, 118, -240)]):
    K(f'B_suor{n+1}', 'g_gota', B0+q, min(B0+q+18, C0), [(B0+q, dict(x=x, y=y, sx=.2, sy=.2), 'BackOut'), (B0+q+5, dict(sx=.9, sy=.9), 'QuadIn'), (min(B0+q+17, C0-1), dict(y=y+190, sx=.8, sy=1.1), None)], GH)
K('B_holofote', 'holofote', B0, C0, [(B0, dict(x=560, y=-60, r=34), S), (B0+26, dict(r=-34), S), (C0-1, dict(r=20), None)])
K('B_carimbo', 'carimbo', B0+20, C0, [(B0+20, dict(x=430, y=262, sx=2.3, sy=2.3, r=-3, a=0), 'QuadIn'), (B0+25, dict(sx=.98, sy=.98, r=-13, a=100), 'QuadOut'), (B0+28, dict(sx=1.12, sy=1.12, r=-11), 'QuadInOut'), (B0+31, dict(sx=1.06, sy=1.06, r=-12), None)])
K('B_tarja', 'tarja_plantao', B0, C0, [(B0, dict(x=640, y=860), 'BackOut'), (B0+9, dict(y=612), None)])

# ------------------------------------------------ PLANOS C e D: as provas, encurtadas
K('C_mesa', 'mesa_escura', C0, D0, [(C0, dict(x=640, y=360, sx=1.06, sy=1.06), None)])
K('C_convite', 'convite', C0, D0, [(C0, dict(x=760, y=150, sx=1.5, sy=1.5, r=16), 'QuadIn'), (C0+5, dict(x=640, y=364, sx=.98, sy=.98, r=-5), 'QuadOut'), (C0+8, dict(sx=1.05, sy=1.05, r=-2.5), 'QuadInOut'), (C0+11, dict(sx=1.02, sy=1.02, r=-3), 'Linear'), (D0-1, dict(sx=1.07, sy=1.07), None)])
K('D_foto2', 'foto2', D0, E0, [(D0, dict(x=640, y=360, sx=1.02, sy=1.02), None), (D0+16, dict(), 'QuadInOut'), (D0+22, dict(x=640, y=352, sx=1.3, sy=1.3, r=-1), None)])
K('D_circulo', 'circulo', D0+24, E0, [(D0+24, dict(x=652, y=372, sx=2.1, sy=2.3, r=-20), 'QuadIn'), (D0+28, dict(sx=1.12, sy=1.46, r=4), 'BackOut'), (D0+32, dict(sx=1.18, sy=1.54, r=3), None)])
K('D_legenda2', 'legenda2', D0, E0, [(D0, dict(x=640, y=-70), 'BackOut'), (D0+6, dict(y=62), None)])

# ------------------------------------------------ PLANO E: o padrinho desaba, e o RH oferece um lenco em duas vias
K('E_sala', 'sala_chefe', E0, F0, [(E0, dict(x=640, y=360), None)])
CH, LE = E0 + 22, E0 + 36      # CH: desaba; LE: o lenco chega
es = 1.0; ex, ey = 480, 400 + 340*es
corpo = [(E0, dict(x=ex, y=ey, sx=es, sy=es), None), (E0+10, {}, S), (CH-7, dict(sy=es*1.015), 'QuadInOut'), (CH-2, dict(sy=es*1.06, sx=es*.97), 'QuadIn'), (CH, dict(sy=es*.93, sx=es*1.05), 'QuadOut')]
cabe = [(E0, dict(**rel(gc, g0), r=0), None), (E0+10, {}, S), (CH-7, dict(r=2), 'QuadInOut'), (CH-2, dict(r=-7, sy=1.05), 'QuadIn'), (CH, dict(r=5, sy=.92), 'QuadOut')]
q = CH + 4; k = 0
while q < F0 - 10:
    r = (-5, 4)[k % 2]
    corpo += [(q, dict(sy=es*1.04, sx=es*.98), 'QuadIn'), (q+3, dict(sy=es*.96, sx=es*1.03), 'QuadOut'), (q+6, dict(sy=es*1.0, sx=es), 'QuadIn'), (q+8, dict(sy=es*.96, sx=es*1.03), 'QuadOut')]
    cabe += [(q, dict(r=r, sy=1.05), 'QuadIn'), (q+3, dict(r=r*.3, sy=.95), 'QuadOut'), (q+6, dict(r=-r*.4, sy=1.02), 'QuadIn'), (q+8, dict(r=-r*.6, sy=.96), 'QuadOut')]
    q += 12; k += 1
corpo.append((F0-1, dict(sy=es, sx=es), None)); cabe.append((F0-1, dict(r=0, sy=1), None))
K('E_corpo', 'g_corpo_s', E0, F0, corpo); G = 'E_corpo'
K('E_faixa', 'g_faixa', E0, F0, [(E0, {}, None)], G)
K('E_braco_D', 'g_braco', E0, F0, [(E0, rel((172, 436), g0), None)], G); K('E_braco_E', 'g_braco', E0, F0, [(E0, dict(x=208, y=-284, sx=-1), None)], G)
K('E_cabeca', 'g_cab', E0, F0, cabe, G); GH = 'E_cabeca'
K('E_olhos', 'g_olhos', E0, F0, [(E0, rel((380, 200), gc), None), (E0+10, dict(sym='g_olhos_marejados'), S), (CH-2, dict(sx=1.08, sy=1.12), None), (CH, dict(sym='g_olhos_choro', sx=1, sy=1), None)], GH)
K('E_sobr', 'g_sobr', E0, F0, [(E0, rel((380, 160), gc), None), (E0+10, dict(sym='g_sobrancelhas_choro', y=-214), S), (CH-2, dict(y=-236), 'QuadIn'), (CH, dict(y=-222), None)], GH)
tre = [(E0+10+3*i, dict(sym='g_boca_tremida', x=(-3, 3)[i % 2], y=-34, sx=1+.02*i), None) for i in range(4)]
K('E_boca', 'g_boca', E0, F0, [(E0, rel((382, 340), gc), None)] + tre + [(CH, dict(sym='g_boca_choro', x=0, y=-40, sx=.9, sy=.8), 'BackOut')] + [(q, dict(sx=(1.05, .95)[i % 2], sy=(1.04, .86)[i % 2]), S) for i, q in enumerate(range(CH+4, F0-2, 5))], GH)
K('E_bigode', 'g_bigode', E0, F0, [(E0, dict(x=-1, y=-70), None)] + [(q, dict(y=-76, r=(-4, 4)[i % 2]), S) for i, q in enumerate(range(CH, F0-2, 4))], GH)
K('E_nariz', 'g_nariz', E0, F0, [(E0, dict(x=-2, y=-140), None), (E0+10, {}, S), (CH, dict(sx=1.12, sy=1.1), None)], GH)
for lado, x in (('a', -72), ('b', 68)):
    K('E_jato_' + lado, 'g_jato_' + lado, CH, F0, [(CH, dict(x=x, y=-166, sx=.1, sy=.1), 'BackOut')] + [(q, dict(sx=(1.05, .9)[i % 2], sy=(.92, 1.1)[i % 2], r=(3, -3)[i % 2]), S) for i, q in enumerate(range(CH+4, F0, 4))], GH)
n = 0
for q in range(CH+4, F0-14, 7):
    for sgn in (-1, 1):
        n += 1; dx = 190 + 40*(n % 3); K(f'E_pingo{n}', 'g_gota', q, q+14, [(q, dict(x=ex+sgn*dx, y=310, r=sgn*20), 'QuadIn'), (q+13, dict(x=ex+sgn*(dx+60), y=770, r=0), None)])
K('E_lenco', 'braco_lenco', LE-10, F0, [(LE-10, dict(x=1500, y=470, sx=1.12, sy=1.12, r=4), 'QuadOut'), (LE, dict(x=962, y=430, r=-3), 'QuadInOut'), (LE+4, dict(x=980, r=0), None)] + [(q, dict(y=430+(-7, 5)[i % 2]), S) for i, q in enumerate(range(LE+10, F0-1, 9))])

# ------------------------------------------------ PLANO F: a licenca do viuvo, na sala de acolhimento (o elevador)
q = F0; PAP, CAR, REL = q + 14, q + 58, q + 66    # chega o papel; carimba; o relogio comeca
K('F_sala', 'cenario_acolhimento', F0, G0, [(q, dict(x=640, y=360), None)])
s, x, y = .74, 214, 676
cidinha('F_c_', F0, G0, x, y, s,
    [(q+8, dict(r=2), S), (q+22, dict(r=4), S), (CAR-14, dict(r=0), 'QuadOut'), (CAR-6, dict(r=-3), 'QuadIn'), (CAR, dict(r=7, sy=s*.97), 'QuadOut'), (CAR+6, dict(r=5, sy=s), S), (CAR+20, dict(r=0), S), (CAR+34, dict(sy=s*1.012), S), (G0-1, dict(sy=s), None)],
    [(q+4, dict(r=5), S), (q+18, dict(r=9), S), (q+32, dict(r=4), S), (CAR-6, dict(r=-4), 'QuadIn'), (CAR, dict(r=9), 'QuadOut'), (CAR+8, dict(r=3), S), (CAR+26, dict(r=8), S), (CAR+44, dict(r=4), None)],
    [(q+1, dict(sym='ci_olhos_lado'), None), (q+26, dict(sym='ci_olhos_fechados'), None), (q+30, dict(sym='ci_olhos_lado'), None), (CAR+16, dict(sym='ci_olhos_fechados'), None), (CAR+22, dict(sym='ci_olhos_lado'), None)],
    [(q+1+4*i, dict(sym='ci_boca_fala', sy=(1, .6)[i % 2]), S) for i in range(8)] + [(q+34, dict(sym='ci_boca', sy=1), None), (CAR-2, dict(sym='ci_boca_reta'), None), (CAR+10, dict(sym='ci_boca_doce'), None)])
K('F_mesa', 'mesa_rh', F0, G0, [(q, dict(x=640, y=360), None)])
K('F_micro', 'mo_corpo', F0, G0, [(q, dict(x=1000, y=596), S)] + [(q+6+7*i, dict(sy=(.96, 1.02)[i % 2], r=(-1, 1)[i % 2]), S) for i in range(7)] + [(CAR-1, dict(sy=1, r=0), None), (CAR, dict(y=584, sy=1.04), 'QuadIn'), (CAR+4, dict(y=596, sy=.97), 'QuadOut'), (CAR+8, dict(sy=1), None)] + [(REL+16*i+2, dict(sy=(1.015, 1)[i % 2]), S) for i in range(3)])
K('F_cara', 'mo_cara_triste', F0, G0, [(q, {}, None), (REL, dict(sym='mo_cara_relogio'), None)], 'F_micro')
K('F_visor', 'vis_luto', F0, G0, [(q, {}, None), (REL, dict(sym='vis_t48'), None), (REL+12, dict(sym='vis_t47'), None), (REL+24, dict(sym='vis_t46'), None), (REL+36, dict(sym='vis_t45'), None)], 'F_micro')
K('F_papel', 'licenca', PAP-6, G0, [(PAP-6, dict(x=560, y=940, sx=.98, sy=.98, r=-14), 'QuadOut'), (PAP+2, dict(x=600, y=410, r=4), 'QuadInOut'), (PAP+7, dict(x=596, y=422, r=1), None), (CAR, dict(y=430, sy=.95), 'QuadOut'), (CAR+4, dict(y=422, sy=.98), None)])
K('F_deferido', 'deferido', CAR, G0, [(CAR, dict(x=-78, y=146, sx=.92, sy=.92, r=-7), None)], 'F_papel')
AL = lambda px, py: ((px - x)/s + 300, (py - y)/s + 800)
rep, alto, bate = AL(330, 640), AL(410, 430), AL(446, 474)
alcanca('F_c_braco', F0, G0, [(q, rep), (CAR-14, rep), (CAR-6, alto), (CAR-3, alto), (CAR, bate), (CAR+7, bate), (CAR+16, rep), (G0-1, rep)], 'F_c_corpo', ('carimbo_tool', CAR-10, CAR+14, (0, 34), 1.35, 4))

# ------------------------------------------------ PLANO G: conversa seria com o Ze, sobre foco
q = G0; OI, VEU, REI = q + 44, q + 54, q + 94   # perde o foco; casa mais dois; carimbo
K('G_sala', 'cenario_conversa', G0, H0, [(q, dict(x=640, y=360), None)])
s, x, y = .74, 236, 716
cidinha('G_c_', G0, H0, x, y, s,
    [(q+12, dict(r=3), S), (q+26, dict(r=5), S), (q+40, dict(r=3), S), (q+66, dict(r=0), None), (REI-6, {}, 'QuadInOut'), (REI-2, dict(sy=s*1.03), 'QuadIn'), (REI, dict(sy=s*.97), 'QuadOut'), (REI+5, dict(sy=s), None)],
    [(q+8, dict(r=6), S), (q+18, dict(r=1), S), (q+28, dict(r=6), S), (q+40, dict(r=2), None), (VEU+8, {}, S), (VEU+18, dict(r=10), None), (REI-14, {}, S), (REI-4, dict(r=-2), None), (REI, dict(r=3), 'QuadOut'), (REI+6, dict(r=0), None)],
    [(q+1, dict(sym='ci_olhos_lado'), None), (q+22, dict(sym='ci_olhos_fechados'), None), (q+26, dict(sym='ci_olhos_lado'), None), (VEU+10, dict(sym='ci_olhos_abertos'), None), (VEU+22, dict(sym='ci_olhos_fechados'), None), (REI-6, dict(sym='ci_olhos_cansados'), None)],
    [(q+1+4*i, dict(sym='ci_boca_fala', sy=(1, .6)[i % 2]), S) for i in range(13)] + [(VEU+10, dict(sym='ci_boca_reta', sy=1), None), (REI+8, dict(sym='ci_boca'), None)])
zx, zy = 1010, 398
pul = [(q, dict(y=zy + (0, -26)[i % 2], r=(-4, 4)[(i//2) % 2]), S) for i, q in enumerate(range(VEU+4, REI-3, 5))]
K('G_z_corpo', 'ze_corpo', G0, H0, [(q, dict(x=zx, y=zy), S), (q+12, dict(r=-2), S), (q+18, dict(y=zy+10, r=-4), S), (q+24, dict(y=zy, r=-2), S), (q+30, dict(y=zy+10), S), (q+36, dict(y=zy), None), (OI, dict(r=0), S), (OI+6, dict(r=-7), None)] + pul + [(REI-1, dict(y=zy, r=0), None), (REI, dict(y=zy+22, sy=.9, sx=1.05), 'QuadOut'), (REI+5, dict(y=zy, sy=1.03, sx=1), S), (REI+9, dict(sy=1), None)])
ac = range(VEU+4, H0-22, 5)
K('G_z_be', 'ze_braco_e', G0, H0, [(q, dict(x=-74, y=74, r=-86), None), (OI+4, {}, 'QuadIn'), (VEU, dict(r=8), 'QuadOut')] + [(k, dict(r=(-10, 8)[i % 2]), S) for i, k in enumerate(ac)] + [(H0-21, dict(r=0), None)], 'G_z_corpo')
K('G_z_bd', 'ze_braco_d', G0, H0, [(q, dict(x=74, y=74, r=86), None), (OI+4, {}, 'QuadIn'), (VEU, dict(r=-8), 'QuadOut')] + [(k, dict(r=(10, -8)[i % 2]), S) for i, k in enumerate(ac)] + [(H0-21, dict(r=0), None)], 'G_z_corpo')
K('G_z_cara', 'ze_atento', G0, H0, [(q, {}, None), (OI, dict(sym='ze_desvia'), None), (VEU, dict(sym='ze_feliz'), None)], 'G_z_corpo')
K('G_mesa', 'mesa_rh', G0, H0, [(q, dict(x=640, y=374), None)])
ny = 612; junta = [(VEU+22, {}, 'QuadInOut')]
K('G_gramp', 'grampeador', G0, H0, [(q, dict(x=810, y=ny, sx=.8, sy=.8), None), (VEU+5, dict(sy=.62, sx=.88), 'QuadOut'), (VEU+9, dict(sy=.88, sx=.76), S), (VEU+13, dict(sy=.8, sx=.8), None), (VEU+15, {}, 'QuadInOut'), (VEU+22, dict(x=764, r=-3), 'QuadOut'), (VEU+26, dict(x=774, r=0), None)] + [(VEU+30+5*i, dict(r=(-4, 3)[i % 2]), S) for i in range(3)] + [(REI+6, dict(r=0), None)])
K('G_noivo', 'gramp_noivo', VEU+3, H0, [(VEU+3, dict(y=-130, a=100), 'QuadIn'), (VEU+5, dict(y=0), None)], 'G_gramp')
K('G_caneca', 'caneca', G0, H0, [(q, dict(x=530, y=ny, sx=.86, sy=.86), None), (VEU, dict(sy=.68, sx=.94), 'QuadOut'), (VEU+4, dict(sy=.94, sx=.82), S), (VEU+8, dict(sy=.86, sx=.86), None), (VEU+15, {}, 'QuadInOut'), (VEU+22, dict(x=588, r=4), 'QuadOut'), (VEU+26, dict(x=582, r=0), None)] + [(VEU+30+5*i, dict(r=(4, -3)[i % 2]), S) for i in range(3)] + [(REI+6, dict(r=0), None)])
K('G_noiva', 'caneca_noiva', VEU-2, H0, [(VEU-2, dict(y=-130), 'QuadIn'), (VEU, dict(y=0), None)], 'G_caneca')
K('G_coracao', 'coracao', VEU+22, H0, [(VEU+22, dict(x=664, y=440, sx=.1, sy=.1), 'BackOut'), (VEU+28, dict(sx=.9, sy=.9, y=420), S)] + [(VEU+34+6*i, dict(sx=(1, .86)[i % 2], sy=(1, .86)[i % 2], y=(412, 420)[i % 2]), S) for i in range(5)] + [(REI+22, dict(sx=.9, sy=.9), None)])
AL = lambda px, py: ((px - x)/s + 300, (py - y)/s + 800)
mostra, cai = AL(396, 500), AL(352, 640)
alcanca('G_c_braco', G0, H0, [(q, cai), (q+4, cai), (q+12, mostra), (q+18, AL(402, 490)), (q+24, mostra), (q+30, AL(402, 490)), (q+36, mostra), (VEU+12, mostra), (VEU+24, cai), (H0-1, cai)], 'G_c_corpo', ('cartao_toner', G0, H0, (26, -112), 1.2, 5))
K('G_carimbo', 'reincidente', REI-5, H0, [(REI-5, dict(x=1000, y=500, sx=2.1, sy=2.1, r=2, a=0), 'QuadIn'), (REI, dict(sx=.8, sy=.8, r=-9, a=100), 'QuadOut'), (REI+3, dict(sx=.94, sy=.94, r=-7), 'QuadInOut'), (REI+6, dict(sx=.88, sy=.88, r=-8), None)])
K('G_legenda', 'leg_foco', G0, H0, [(q, dict(x=640, y=-70), 'BackOut'), (q+6, dict(y=62), None)])

# ------------------------------------------------ PLANO H: o bilhete na copa
q = H0; DOB, RAB, PL = q + 56, q + 76, q + 112   # desdobra; aparece o rabo; plim
K('H_copa', 'cenario_copa', H0, N, [(q, dict(x=640, y=360), None)])
g, bx, by = .72, 1072, 606          # Seu Geraldao sobe de tras do balcao, de guardanapo e prato
sobe = [(PL-4, dict(x=bx, y=1130, sx=g, sy=g), 'QuadOut'), (PL+4, dict(y=by-16, sy=g*1.05), 'QuadInOut'), (PL+9, dict(y=by, sy=g), None), (PL+15, dict(sy=g*.95), 'QuadOut'), (PL+20, dict(sy=g), None)]
K('H_g_corpo', 'g_corpo_s', PL-4, N, sobe); G = 'H_g_corpo'
K('H_g_guardanapo', 'guardanapo', PL-4, N, [(PL-4, dict(x=0, y=-306, sx=1.15, sy=1.15), None)], G)
K('H_g_braco_D', 'g_braco', PL-4, N, [(PL-4, rel((172, 436), g0), None)], G)
K('H_g_cabeca', 'g_cab', PL-4, N, [(PL-4, dict(**rel(gc, g0), r=0), 'QuadOut'), (PL+4, dict(r=-7), S), (PL+14, dict(r=5), S), (PL+22, dict(r=2), None), (PL+30, {}, 'QuadOut'), (PL+33, dict(r=-3, sy=1.03), 'QuadIn'), (PL+37, dict(r=2, sy=1), None)], G); GH = 'H_g_cabeca'
K('H_g_olhos', 'g_olhos_marejados', PL-4, N, [(PL-4, rel((380, 200), gc), None)], GH)
K('H_g_sobr', 'g_sobrancelhas_choro', PL-4, N, [(PL-4, dict(x=-2, y=-220), None), (PL+2, dict(y=-238), None), (PL+16, dict(y=-222), None)], GH)
K('H_g_boca', 'g_boca', PL-4, N, [(PL-4, rel((382, 340), gc), None), (PL+16, dict(sym='g_boca_tremida', y=-34), None)] + [(PL+19+3*i, dict(x=(-2, 2)[i % 2]), None) for i in range(6)], GH)
K('H_g_bigode', 'g_bigode', PL-4, N, [(PL-4, rel((381, 310), gc), None)], GH); K('H_g_nariz', 'g_nariz', PL-4, N, [(PL-4, rel((380, 240), gc), None)], GH)
K('H_g_lagrima', 'g_gota', PL+22, PL+38, [(PL+22, dict(x=-60, y=-150, sx=.2, sy=.2), 'BackOut'), (PL+27, dict(sx=.9, sy=.9), 'QuadIn'), (PL+37, dict(y=40), None)], GH)
K('H_prato', 'prato', PL-4, N, [(PL-4, dict(x=52, y=-184, sx=1.5, sy=1.5), None)], G)
K('H_g_braco_E', 'ge_braco', PL-4, N, [(PL-4, dict(**rel((590, 440), g0), r=-4), None)], G)
K('H_g_mao', 'ge_mao', PL-4, N, [(PL-4, dict(x=-146, y=92, r=16), None)], 'H_g_braco_E')
K('H_balcao', 'balcao', H0, N, [(q, dict(x=640, y=360), None)])
ms = 1.2; mx, my = 690, 532
sol = [(k, dict(sy=ms*(.96, 1.02)[i % 2], r=(-1.2, 1.2)[i % 2]), S) for i, k in enumerate(range(q+8, RAB-8, 9))]
K('H_rabo', 'peixe_rabo', RAB, PL, [(RAB, dict(x=mx-220, y=my-62, sx=.1, sy=.6), 'BackOut'), (RAB+5, dict(x=mx-256, sx=1.35, sy=1.35), S)] + [(RAB+9+4*i, dict(r=(-14, 12)[i % 2]), S) for i in range(6)])
K('H_micro', 'mo_corpo', H0, N, [(q, dict(x=mx, y=my, sx=ms, sy=ms), S)] + sol + [(RAB-4, dict(sx=ms*1.05, sy=ms*.9, r=0), 'QuadIn'), (RAB, dict(sx=ms*.95, sy=ms*1.08, y=my-12), 'QuadOut'), (RAB+5, dict(sx=ms, sy=ms, y=my), None), (RAB+14, {}, S), (RAB+21, dict(sy=ms*.96), S), (RAB+28, dict(sy=ms), None), (PL-3, dict(sx=ms*1.07, sy=ms*.86), 'QuadOut'), (PL+1, dict(y=my-34, sx=ms*.94, sy=ms*1.1), 'QuadIn'), (PL+6, dict(y=my, sx=ms*1.05, sy=ms*.93), 'QuadOut'), (PL+11, dict(sx=ms, sy=ms), None)])
K('H_cara', 'mo_cara_triste', H0, N, [(q, {}, None), (RAB-4, dict(sym='mo_cara_enjoo'), None), (RAB+14, dict(sym='mo_cara_relogio'), None), (PL, dict(sym='mo_cara_plim'), None)], 'H_micro')
K('H_visor', 'vis_t3', H0, N, [(q, {}, None), (RAB+18, dict(sym='vis_t2'), None), (RAB+27, dict(sym='vis_t1'), None), (PL, dict(sym='vis_t0'), None), (PL+10, dict(sym='vis_pronto'), None)], 'H_micro')
K('H_fedor', 'fedor', RAB+6, PL, [(RAB+6, dict(x=mx-372, y=my-40, sx=.5, sy=.2, a=0), 'SineOut'), (RAB+12, dict(sx=1.15, sy=1.15, a=100), S)] + [(RAB+17+5*i, dict(sx=(-1.15, 1.15)[i % 2], y=my-46-3*i), None) for i in range(4)])
K('H_plim', 'plim', PL, PL+18, [(PL, dict(x=622, y=170, sx=.3, sy=.3, r=-8), 'BackOut'), (PL+4, dict(sx=1.05, sy=1.05, r=4), S), (PL+13, dict(sx=1, sy=1, r=2), 'QuadIn'), (PL+17, dict(sx=.3, sy=.1), None)])
K('H_peixe', 'peixe', PL, N, [(PL, dict(x=mx+10, y=my-250, sx=.7, sy=.45, r=60), 'QuadOut'), (PL+7, dict(x=mx+190, y=112, sx=1.05, sy=1.05, r=190), 'QuadIn'), (PL+15, dict(x=bx+32, y=by-184*g-44, sx=1.1, sy=.8, r=360), 'QuadOut'), (PL+19, dict(sx=1, sy=1.08), 'QuadInOut'), (PL+23, dict(sx=.98, sy=.98), None)])
K('H_bilhete', 'bilhete', H0+4, N, [(H0+4, dict(x=-260, y=150, r=-14), 'QuadOut'), (H0+12, dict(x=236, y=52, r=-2), None), (DOB, {}, 'QuadOut'), (DOB+4, dict(r=0), S), (DOB+10, dict(r=-2), None)])
K('H_dobra', 'bilhete_dobra', DOB, N, [(DOB, dict(x=0, y=178, sy=.04), 'BackOut'), (DOB+8, dict(sy=1), None)], 'H_bilhete')
K('H_braco', 'braco_cola', H0+4, H0+28, [(H0+4, dict(x=-300, y=200), 'QuadOut'), (H0+12, dict(x=300, y=88), None), (H0+14, dict(sx=1.06, sy=.94), 'QuadOut'), (H0+17, dict(sx=1, sy=1), None), (H0+20, {}, 'QuadIn'), (H0+27, dict(x=-300, y=260), None)])

# ------------------------------------------------ camera
c.camera([(0, 100, 0, 0), (24, 104, 9, 5), (26, 104, -8, -4), (28, 103, 5, 3), (30, 102, -2, 0), (32, 100, 0, 0), (B0+25, 103, 0, 7), (B0+27, 102, 0, -4), (B0+29, 100, 0, 0),
    (CAR, 102, 0, 6), (CAR+2, 102, 0, -4), (CAR+4, 100, 0, 0), (REI, 103, 0, 7), (REI+2, 102, 0, -4), (REI+4, 100, 0, 0), (PL, 102, 0, 5), (PL+2, 101, 0, -3), (PL+4, 100, 0, 0)])
for n in ('A_visor', 'B_tarja', 'D_legenda2', 'G_legenda'): c.a('layer.set_attached', layer=c.cam[n], attached=True)
print('camadas', len(c.cam), 'chaves', c.chaves)
c.salva()
