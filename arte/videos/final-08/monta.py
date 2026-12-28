#!/usr/bin/env python3
"""Monta o final 8, Sem RH (o e-mail em branco), no AniCraft. 1280x720, 24 quadros/s, 720 quadros (30 s), sem som.
Rode por refaz.sh. O resultado editavel e final-08.anicraft; mexer no tempo = mudar os numeros abaixo (e os de som.py)."""
import math, os, random, sys, tempfile
AQUI = os.path.dirname(os.path.abspath(__file__)); ARTE = os.path.dirname(os.path.dirname(AQUI))
sys.path.insert(0, ARTE + '/ferramentas')
from anicraft import Cena
from partes import recorta
from pecas import PAL, larg
# A o fogo come o e-mail, B sem luz, C plantao, D foto, E a pagina e o chefe, F sala de crise, G da Lua, H o verso, I a padaria, J da Lua
N = 720; A0, B0, C0, D0, E0, F0, G0, H0, I0, J0 = 0, 56, 116, 164, 202, 284, 336, 384, 456, 664
c = Cena(AQUI + '/final-08.anicraft', 1280, 720, 24, N)
P = AQUI + '/pecas/'; P7, P6 = (f'{ARTE}/videos/final-0{n}/pecas/' for n in (7, 6)); T = tempfile.mkdtemp() + '/'
for n in 'cen_email cena_papel tarja_branco cen_crise cen_fila'.split(): c.lib(n, P + n + '.svg')
for n in 'cursor carimbo circulo holofote impressora'.split(): c.lib(n, P7 + n + '.svg')
for n in 'ala plantao sala_chefe'.split(): c.lib(n, f'{ARTE}/cenario/{n}.svg')
c.lib('cen_espaco', P6 + 'cen_espaco.svg'); c.lib('foto1', AQUI + '/foto1-ruim.jpg')
TZ, MI, GE = (f'{ARTE}/personagens/{n}.svg' for n in ('toezim', 'minino', 'seu-geraldao')); GX, C7 = P7 + 'geraldao_extras.svg', P7 + 'conta_extras.svg'
def parte(nome, arq, grupos, pivo, sem=(), troca=()):
    recorta(arq, grupos, pivo, T + nome + '.svg', sem); s = open(T + nome + '.svg').read()
    for a, b in troca: s = s.replace(a, b)
    open(T + nome + '.svg', 'w').write(s); c.lib(nome, T + nome + '.svg')
for n in 'fogo_a fogo_b fogo_c tz_ante tz_bracinho ge_boca_o pao'.split(): parte(n, C7, [n], (0, 0))
for n in 'terra_globo globo_pup balcao fi_corpo fi_cab fi_nariz fi_olhos_a fi_olhos_c fi_sorriso fi_o ge_sorriso'.split(): parte(n, P6 + 'extras.svg', [n], (0, 0))
for n in ("""vazio leg_chuveiro leg_40 leg_senha leg_filmando leg_objetivo bal_chuveiro bal_guerra bal_67 bal_67b rad_branco rad_senha h1758 h1759 h1800 preto fio_luz escuro claridade olho_g olho_t olho_m pup_g pup_t pup_m pagina paginona
mesa varre gn_corpo gn_cab gn_boca gn_boca_f gn_boca_o gn_braco lua nave astro astro_pup luneta ticket_lua ticket_68 globo_folha globo_senha globo_boca globo_o folha_frente folha_verso cafe painel br_g br_t tr_g cb_g cb_t moeda25 plim ondas""".split()
    + [p[0] for p in PAL[1:]] + [f'let{i}' for i in range(7)] + [f'{a}{k}' for a in ('num', 'tela') for k in (66, 67, 68)] + [f'cri{i}{b}' for i in range(4) for b in 'ab'] + [f'{a}{i}' for a in ('cb', 'cf', 'br', 'tr') for i in range(10)]): parte(n, P + 'extras.svg', [n], (0, 0))
cab, t0 = (312, 390), (308, 700)
parte('tz_pernas', TZ, ['pernas'], t0); parte('tz_corpo', TZ, ['corpo'], t0); parte('tz_album', TZ, ['braco_D'], (250, 500))
parte('tz_cabeca', TZ, ['cabeca'], cab, ['bone', 'olhos', 'sobrancelhas', 'boca']); parte('tz_bone', TZ, ['bone'], (312, 180))
parte('tz_olhos', TZ, ['olhos', 'sobrancelhas'], (314, 230)); parte('tz_boca', TZ, ['boca'], (314, 350))
mc, m0 = (258, 430), (258, 630)
parte('mi_pernas', MI, ['pernas'], m0); parte('mi_corpo', MI, ['corpo', 'cracha'], m0); parte('mi_braco_D', MI, ['braco_D'], (196, 470)); parte('mi_braco_E', MI, ['braco_E'], (322, 470))
parte('mi_cabeca', MI, ['cabeca'], mc, ['fogo', 'boca']); parte('mi_boca', MI, ['boca'], (258, 384)); parte('mi_fogo', MI, ['fogo'], (262, 178))
gc, g0 = (382, 380), (380, 720); ROSTO = ['boca', 'olhos', 'sobrancelhas', 'bigode', 'nariz', 'suor']
parte('g_corpo', GE, ['corpo'], g0); parte('g_pernas', GE, ['pernas'], g0); parte('g_braco', GE, ['braco_D'], (172, 436)); parte('g_cab', GE, ['cabeca'], gc, ROSTO)
PALIDO = (('#f3b48d', '#fff6e0'), ('#d98463', '#d9d6cf'), ('#d8232a', '#a8a39f'))
parte('g_cab_p', GE, ['cabeca'], gc, ROSTO, PALIDO); parte('g_nariz', GE, ['nariz'], (380, 240)); parte('g_nariz_p', GE, ['nariz'], (380, 240), troca=PALIDO)
parte('g_olhos', GE, ['olhos'], (380, 200)); parte('g_sobr', GE, ['sobrancelhas'], (380, 160)); parte('g_boca', GE, ['boca'], (382, 340)); parte('g_bigode', GE, ['bigode'], (381, 310))
for k, p in dict(olhos_marejados=(380, 200), olhos_nervosos=(380, 200), pupilas=(380, 200), sobrancelhas_choro=(380, 160), boca_tremida=(382, 340), gota=(250, 116)).items(): parte('g_' + k, GX, [k], p)

def K(nome, sym, ini, fim, chaves, pai=None):
    q = [k[0] for k in chaves]
    if q[0] != ini or q != sorted(set(q)) or q[-1] >= fim or fim > N: raise SystemExit(f'{nome}: chaves {q} nao cabem em {ini}..{fim-1}')
    return c.camada(nome, sym, ini, fim, chaves, pai)
def rel(p, pai): return dict(x=p[0] - pai[0], y=p[1] - pai[1])
FIXAS = []
def legenda(nome, sym, ini, fim, x=640, y=62, de=-70): K(nome, sym, ini, fim, [(ini, dict(x=x, y=de), 'BackOut'), (ini+6, dict(y=y), None)]); FIXAS.append(nome)
def vai(ini, fim, passo, a, b, k='x', curva='SineInOut'): return [(q, {k: (a, b)[i % 2]}, curva) for i, q in enumerate(range(ini, fim, passo))]

# ---- personagens: as mesmas montagens dos finais 6 e 10
def braco_tz(nome, ini, fim, poses, pai):       # (ombro, cotovelo); 0 = pendurado, negativo = para a direita e para cima
    K(nome, 'tz_bracinho', ini, fim, [(q, dict(x=76, y=-188, r=p[0]), 'QuadInOut' if i < len(poses)-1 else None) for i, (q, p) in enumerate(poses)], pai)
    K(nome + '_ante', 'tz_ante', ini, fim, [(q, dict(x=0, y=125, r=p[1]), 'QuadInOut' if i < len(poses)-1 else None) for i, (q, p) in enumerate(poses)], nome)
def toezim(p, ini, fim, x, y, s, corpo, cabeca, olhos, boca):
    K(p + 'pernas', 'tz_pernas', ini, fim, [(ini, dict(x=x, y=y, sx=s, sy=s), 'SineInOut')] )
    K(p + 'corpo', 'tz_corpo', ini, fim, [(ini, dict(x=x, y=y, sx=s, sy=s), 'SineInOut')] + corpo)
    K(p + 'album', 'tz_album', ini, fim, [(ini, rel((250, 500), t0), None)], p + 'corpo')
    K(p + 'cab', 'tz_cabeca', ini, fim, [(ini, dict(**rel(cab, t0), r=cabeca[0]), 'SineInOut')] + cabeca[1:], p + 'corpo')
    if boca: K(p + 'boca', boca[0], ini, fim, [(ini, rel((314, 350), cab), None)] + boca[1:], p + 'cab')
    K(p + 'olhos', olhos[0], ini, fim, [(ini, rel((314, 230), cab), None)] + olhos[1:], p + 'cab'); K(p + 'bone', 'tz_bone', ini, fim, [(ini, dict(x=0, y=-210), None)], p + 'cab')
def minino(p, ini, fim, x, y, s, corpo, cabeca, boca, apaga=None, bracos=True):
    K(p + 'pernas', 'mi_pernas', ini, fim, [(ini, dict(x=x, y=y, sx=s, sy=s), 'SineInOut')] + corpo)
    K(p + 'corpo', 'mi_corpo', ini, fim, [(ini, dict(x=x, y=y, sx=s, sy=s), 'SineInOut')] + corpo)
    if bracos: K(p + 'braco_D', 'mi_braco_D', ini, fim, [(ini, rel((196, 470), m0), None)], p + 'corpo')
    K(p + 'cab', 'mi_cabeca', ini, fim, [(ini, dict(**rel(mc, m0), r=cabeca[0]), 'SineInOut')] + cabeca[1:], p + 'corpo')
    ff = apaga or fim
    K(p + 'fogo', 'mi_fogo', ini, ff, [(q, dict(x=4, y=-252, sx=(1, .94, 1.05)[i % 3], sy=(1, 1.12, .92, 1.06)[i % 4], r=(-4, 4, 1)[i % 3]), 'SineInOut') for i, q in enumerate(range(ini, ff - (8 if apaga else 0), 5))] + ([(ff-1, dict(sx=.35, sy=.04), None)] if apaga else []), p + 'cab')
    if boca: K(p + 'boca', boca[0], ini, fim, [(ini, dict(x=0, y=-46), None)] + boca[1:], p + 'cab')
def fiota(p, x, ini, fim, corpo, cabeca, olhos, bochechas, boca):
    s = .75; K(p + 'corpo', 'fi_corpo', ini, fim, [(ini, dict(x=x, y=453, sx=s, sy=s), 'SineInOut')] + corpo)
    K(p + 'cab', 'fi_cab', ini, fim, [(ini, dict(x=0, y=-136, r=0), 'SineInOut')] + cabeca, p + 'corpo'); H = p + 'cab'
    if boca: K(p + 'boca', boca[0][1]['sym'], boca[0][0], fim, [(q, {k: v for k, v in d.items() if i or k != 'sym'}, k2) for i, (q, d, k2) in enumerate(boca)], H)
    if bochechas: K(p + 'boch', 'boch_media', bochechas[0], bochechas[1], bochechas[2], H)
    K(p + 'olhos', olhos[0], ini, fim, [(ini, {}, None)] + olhos[1:], H); K(p + 'nariz', 'fi_nariz', ini, fim, [(ini, {}, None)], H)
def chefe(p, ini, fim, x, y, s, corpo=(), cabeca=(), olhos=('g_olhos',), pup=None, sobr=('g_sobr', -220), boca=('g_boca', -40), bigode=(), palido=None, pend='DE', antes=None):
    """corpo: chaves a mais; olhos, sobr e boca: (peca, altura, chaves a mais...)"""
    K(p + 'pernas', 'g_pernas', ini, fim, [(ini, dict(x=x, y=y, sx=s, sy=s), None)]); K(p, 'g_corpo', ini, fim, [(ini, dict(x=x, y=y, sx=s, sy=s), 'SineInOut')] + list(corpo))
    if 'D' in pend: K(p + 'bD', 'g_braco', ini, fim, [(ini, rel((172, 436), g0), None)], p)
    if 'E' in pend: K(p + 'bE', 'g_braco', ini, fim, [(ini, dict(x=208, y=-284, sx=-1), None)], p)
    if antes: antes(p)
    H = p + 'cab'; K(H, 'g_cab', ini, fim, [(ini, dict(**rel(gc, g0), r=0), 'SineInOut')] + list(cabeca), p)
    if palido: K(p + 'cab_p', 'g_cab_p', ini, fim, [(ini, dict(a=0), None), (palido[0], dict(a=0), 'Linear'), (palido[1], dict(a=100), None)] if palido[0] > ini else [(ini, {}, None)], H)
    K(p + 'olhos', olhos[0], ini, fim, [(ini, dict(x=-2, y=-180), None)] + list(olhos[1:]), H)
    if pup: K(p + 'pup', 'g_pupilas', pup[0][0], fim, pup, H)
    K(p + 'sobr', sobr[0], ini, fim, [(ini, dict(x=-2, y=sobr[1]), None)] + list(sobr[2:]), H); K(p + 'boca', boca[0], ini, fim, [(ini, dict(x=0, y=boca[1]), None)] + list(boca[2:]), H)
    K(p + 'bigode', 'g_bigode', ini, fim, [(ini, rel((381, 310), gc), None)] + list(bigode), H); K(p + 'nariz', 'g_nariz', ini, fim, [(ini, rel((380, 240), gc), None)], H)
    if palido: K(p + 'nariz_p', 'g_nariz_p', ini, fim, [(ini, dict(**rel((380, 240), gc), a=0), None), (palido[0], dict(a=0), 'Linear'), (palido[1], dict(a=100), None)] if palido[0] > ini else [(ini, rel((380, 240), gc), None)], H)
    return H
def suor(p, H, lst, fim, e=.9):
    for i, (q, x) in enumerate(lst): K(f'{p}suor{i}', 'g_gota', q, min(q+18, fim), [(q, dict(x=x, y=-245, sx=.2, sy=.2), 'BackOut'), (q+5, dict(sx=e, sy=e), 'QuadIn'), (min(q+17, fim-1), dict(y=-60), None)], H)

FOGO = ('fogo_a', 'fogo_b', 'fogo_c')
def chama(nome, ini, fim, x, y, s, pai=None): K(nome, FOGO[ini % 3], ini, fim, [(ini, dict(x=x, y=y, sx=s*.5, sy=s*.3), 'QuadOut'), (ini+2, dict(sx=s, sy=s), None)] + [(q, dict(sym=FOGO[(ini + (q-ini)//3) % 3], sy=s*(1.1, .92)[i % 2]), None) for i, q in enumerate(range(ini+4, fim, 3))], pai)

# ------------------------------------------------ A: o fogo come de tras para a frente. Sobra Prezado; depois, so o P; depois, nem luz
K('A_tela', 'cen_email', A0, B0, [(0, dict(x=640, y=360), None)])
K('A_hora', 'h1758', A0, B0, [(0, dict(x=1116, y=81), None), (38, dict(sym='h1759'), None)])
APAGA = 50; resto = PAL[1:][::-1]
for i, (k, x, y) in enumerate(resto): q = 3 + i; K('A_' + k, k, 0, q+3, [(0, dict(x=x, y=y), None)])
px = PAL[0][1] - larg('Prezado', 72)/2; LETRA = []
for i, l in enumerate('Prezado'): w = larg(l, 72); LETRA.append(px + w/2); px += w
for i, x in enumerate(LETRA): f_ = 28 + 2*(6-i) + 3 if i else APAGA; K(f'A_let{i}', f'let{i}', 0, f_, [(0, dict(x=x, y=226), None)] + ([(44, {}, 'SineInOut'), (47, dict(r=-10), None)] if i == 0 else []))
for i, (k, x, y) in enumerate(resto): q = 3 + i; chama('A_f' + k, q, q+8, x, y+16, .62)
for i in range(6, 0, -1): q = 28 + 2*(6-i); chama(f'A_fl{i}', q, q+(6 if i > 1 else 4), LETRA[i], 238, .4)
K('A_cursor', 'cursor', A0, APAGA, [(0, dict(x=980, y=560, sx=1.15, sy=1.15), 'QuadInOut'), (12, dict(x=620, y=420), 'QuadInOut'), (24, dict(x=430, y=250), None), (29, {}, 'QuadOut'), (42, dict(x=196, y=286), None)])
K('A_preto', 'preto', APAGA, B0, [(APAGA, dict(x=640, y=360), None)]); K('A_fio', 'fio_luz', APAGA, B0-1, [(APAGA, dict(x=640, y=360, sy=6), 'QuadOut'), (APAGA+2, dict(sy=1), 'QuadIn'), (APAGA+4, dict(sx=.02), None)])

# ------------------------------------------------ B: sem luz. So os olhos, e o fogo do Minino. A impressora solta uma pagina branca
q = B0; NAO, OLHAM, SAI = q+10, q+26, q+36
K('B_ala', 'ala', B0, C0, [(q, dict(x=640, y=360), None)])
chefe('B_g', B0, C0, 850, 684, .7)
toezim('B_tz_', B0, C0, 165, 560, .66, [], [0], ['tz_olhos'], ['tz_boca'])
minino('B_mi_', B0, C0, 455, 640, .64, [], [0], ['mi_boca'], apaga=B0+12)
K('B_escuro', 'escuro', B0, C0, [(q, dict(x=640, y=360), None)])
K('B_luz', 'claridade', B0, C0, [(q, dict(x=457, y=380, sx=1, sy=1), 'SineInOut')] + vai(q+8, C0, 10, 1.05, .98, 'sx'))
K('B_fogo', 'mi_fogo', B0, C0, [(k, dict(x=457, y=349, sx=.64*(1, .94, 1.05)[i % 3], sy=.64*(1, 1.12, .92, 1.06)[i % 4], r=(-4, 4, 1)[i % 3]), 'SineInOut') for i, k in enumerate(range(q, C0-4, 5))] + [(C0-2, {}, None)])
for n, x, y, d in (('g', 849, 320, 7), ('t', 169, 250, 7), ('m', 456, 440, 7)):
    pis = {'g': q+22, 't': q+16, 'm': q+44}[n]
    K(f'B_o{n}', f'olho_{n}', B0, C0, [(q, dict(x=x, y=y, sx=.66, sy=.66), None), (pis, dict(sy=.06), None), (pis+3, dict(sy=.66), None)])
    lado = {'g': -1, 't': 1, 'm': 0}[n]     # os dois olham para quem esta pegando fogo
    K(f'B_p{n}', f'pup_{n}', B0, C0, sorted([(q, dict(x=x, y=y+1, sx=.66, sy=.66), None), (pis, dict(sy=.02), None), (pis+3, dict(sy=.66), None), (OLHAM+1, dict(x=x+lado*13, y=y+(9 if n == 't' else 7) if lado else y-10), None), (SAI+4, dict(x=x+11, y=y-9), None)], key=lambda k: k[0]))
K('B_balao', 'bal_chuveiro', B0, C0, [(q, dict(x=800, y=112, sx=.3, sy=.3), 'BackOut'), (q+5, dict(sx=.96, sy=.96), None)])
K('B_pagina', 'pagina', SAI, C0, [(SAI, dict(x=1150, y=250, sx=.66, sy=.66), None)] + [(SAI+3*i, dict(y=250+22*i), None) for i in range(1, 5)] + [(SAI+15, dict(y=350, r=4), None)])
K('B_imp', 'impressora', B0, C0, [(q, dict(x=1156, y=226, sx=.6, sy=.6, a=0), None), (SAI-2, dict(a=100), None)] + [(SAI+i*3, dict(x=1156+(-3, 3)[i % 2]), None) for i in range(5)])
K('B_hora', 'h1759', B0, C0, [(q, dict(x=120, y=62, sx=.9, sy=.9), None), (SAI, dict(sym='h1800'), None)])
legenda('B_leg', 'leg_chuveiro', NAO, C0, y=652, de=800)

# ------------------------------------------------ C: plantao (mesmos tempos do final 7)
K('C_estudio', 'plantao', C0, D0, [(C0, dict(x=640, y=360, sx=1.05, sy=1.05), None)]); K('C_cena', 'cena_papel', C0, D0, [(C0, dict(x=436, y=268, sx=.9, sy=.9, r=-1), 'Linear'), (D0-1, dict(sx=.97, sy=.97), None)])
gs = .84; H = chefe('C_g', C0, D0, 1030, 760, gs, corpo=vai(C0+8, D0, 8, gs*1.012, gs, 'sy'), cabeca=[(C0+k, dict(r=r), 'SineInOut') for k, r in ((6, -2), (18, 2), (30, -2), (42, 2))], olhos=('g_olhos_nervosos',),
    pup=[(C0, dict(x=-16, y=-180), None), (C0+12, {}, 'QuadInOut'), (C0+16, dict(x=13), None), (C0+26, dict(sx=.8, sy=.8), 'QuadInOut'), (C0+30, dict(x=-17), None), (C0+40, {}, 'QuadInOut'), (C0+44, dict(x=8), None)], sobr=('g_sobrancelhas_choro', -224), boca=('g_boca_tremida', -34, *vai(C0+3, D0, 3, 2, -2, 'x', None)))
suor('C_', H, ((C0, -120), (C0+12, 128), (C0+24, -132), (C0+34, 118)), D0)
K('C_holofote', 'holofote', C0, D0, [(C0, dict(x=560, y=-60, r=34), 'SineInOut'), (C0+26, dict(r=-34), 'SineInOut'), (D0-1, dict(r=20), None)])
K('C_carimbo', 'carimbo', C0+20, D0, [(C0+20, dict(x=430, y=162, sx=2.3, sy=2.3, r=-3, a=0), 'QuadIn'), (C0+25, dict(sx=.98, sy=.98, r=-13, a=100), 'QuadOut'), (C0+28, dict(sx=1.12, sy=1.12, r=-11), 'QuadInOut'), (C0+31, dict(sx=1.06, sy=1.06, r=-12), None)])
K('C_tarja', 'tarja_branco', C0, D0, [(C0, dict(x=640, y=860), 'BackOut'), (C0+9, dict(y=612), None)]); FIXAS.append('C_tarja')

# ------------------------------------------------ D: a foto pessima. O circulo vermelho destaca o nada
K('D_foto', 'foto1', D0, E0, [(D0, dict(x=640, y=360, sx=1.02, sy=1.02), 'Linear'), (E0-1, dict(sx=1.07, sy=1.07), None)])
K('D_circulo', 'circulo', D0+8, E0, [(D0+8, dict(x=800, y=440, sx=2.4, sy=2.2, r=-20), 'QuadIn'), (D0+12, dict(sx=.76, sy=.7, r=4), 'BackOut'), (D0+16, dict(sx=.84, sy=.76, r=3), None)])
legenda('D_legenda', 'leg_40', D0, E0, x=900)

# ------------------------------------------------ E: silencio e papel. Atras do papel, o chefe emocionado
q = E0; AFASTA, DESCE, FALA = q+16, q+25, q+33
K('E_sala', 'sala_chefe', E0, F0, [(q, dict(x=640, y=360, sx=1.1, sy=1.1), None)])
FL = list(range(FALA+1, FALA+22, 3)); gs = 1.16
H = chefe('E_g', E0, F0, 640, 975, gs, corpo=vai(q+30, F0, 14, gs*1.012, gs, 'sy'), cabeca=[(DESCE, dict(r=0), 'SineInOut'), (FALA, dict(r=-3), 'SineInOut'), (FALA+14, dict(r=3), 'SineInOut'), (FALA+30, dict(r=-5), None)],
    olhos=('g_olhos_marejados',), sobr=('g_sobrancelhas_choro', -226), boca=('g_boca_tremida', -34, *[(k, dict(sym=('ge_boca_o', 'g_boca')[i % 2], sx=(.62, 1)[i % 2], sy=(.5, 1)[i % 2], y=(-32, -40)[i % 2]), None) for i, k in enumerate(FL)], (FL[-1]+4, dict(sym='ge_sorriso', sx=.9, sy=.8, y=-34), None)),
    bigode=[(k, dict(r=(-2, 2)[i % 2]), None) for i, k in enumerate(FL)] + [(FL[-1]+4, dict(r=0), None)], pend='')
for i, (k, x) in enumerate(((FALA+10, -62), (FALA+24, 60), (FALA+34, -60))): K(f'E_lag{i}', 'g_gota', k, min(k+18, F0), [(k, dict(x=x, y=-150, sx=.2, sy=.2), 'BackOut'), (k+5, dict(sx=1.05, sy=1.05), 'QuadIn'), (min(k+17, F0-1), dict(x=x*1.5, y=10), None)], H)
K('E_papel', 'paginona', E0, F0, [(q, dict(x=640, y=350, sx=1.62, sy=1.62), None), (AFASTA, {}, 'QuadInOut'), (DESCE, dict(sx=.86, sy=.86, y=400), 'QuadInOut'), (FALA, dict(y=962, sx=.8, sy=.8), 'QuadOut'), (FALA+4, dict(y=950), None), (FALA+26, {}, 'QuadInOut'), (FALA+34, dict(y=940, r=-2), None)])
legenda('E_leg', 'leg_objetivo', FALA, F0, y=58)

# ------------------------------------------------ F: supercomputadores e o general
def general(p, ini, fim, x, y, s, corpo=(), cabeca=(), boca=(), braco=()):
    K(p, 'gn_corpo', ini, fim, [(ini, dict(x=x, y=y, sx=s, sy=s), 'SineInOut')] + list(corpo)); K(p + 'cab', 'gn_cab', ini, fim, [(ini, dict(x=0, y=-176, r=0), 'SineInOut')] + list(cabeca), p)
    K(p + 'boca', 'gn_boca_f', ini, fim, [(ini, dict(x=0, y=2), None)] + list(boca), p + 'cab'); K(p + 'br', 'gn_braco', ini, fim, [(ini, dict(x=-138, y=-92, r=0), None)] + list(braco), p)
q = F0; SOCO = (q+6, q+22, q+38)
K('F_fundo', 'cen_crise', F0, G0, [(q, dict(x=640, y=360), None)])
K('F_varre', 'varre', F0, G0, [(q, dict(x=680, y=116), 'SineInOut'), (q+13, dict(y=304), 'SineInOut'), (q+26, dict(y=116), 'SineInOut'), (q+39, dict(y=304), 'SineInOut'), (G0-1, dict(y=116), None)])
bate = [k for t in SOCO for k in ((t-4, dict(r=0), 'QuadOut'), (t-1, dict(r=105), 'QuadIn'), (t+2, dict(r=6), 'QuadOut'), (t+5, dict(r=0), None))]
general('F_gn', F0, G0, 1066, 610, .86, [k for t in SOCO for k in ((t+2, dict(sy=.8), 'QuadOut'), (t+7, dict(sy=.86), None))], [k for t in SOCO for k in ((t-1, dict(r=-5), 'QuadIn'), (t+2, dict(r=6), 'QuadOut'), (t+8, dict(r=0), None))],
    [(q+k, dict(sym=('gn_boca', 'gn_boca_f')[i % 2]), None) for i, k in enumerate(range(3, 50, 4))], bate)
K('F_mesa', 'mesa', F0, G0, [(q, dict(x=640, y=606), None)])
K('F_cafe', 'cafe', F0, G0, [(q, dict(x=300, y=584), None)] + [k for t in SOCO for k in ((t+2, dict(y=584), 'QuadOut'), (t+5, dict(y=556, r=4), 'QuadIn'), (t+8, dict(y=584, r=0), None))])
K('F_balao', 'bal_guerra', q+2, G0, [(q+2, dict(x=960, y=92, sx=.3, sy=.3), 'BackOut'), (q+7, dict(sx=1, sy=1), None)])

# ------------------------------------------------ G e J: a nave em volta da Lua
def espaco(p, ini, fim):
    K(p + 'fundo', 'cen_espaco', ini, fim, [(ini, dict(x=640, y=360, sx=1.04, sy=1.04), None)]); K(p + 'lua', 'lua', ini, fim, [(ini, dict(x=230, y=880, r=0), 'Linear'), (fim-1, dict(r=-5), None)])
    K(p + 'nave', 'nave', ini, fim, [(ini, dict(x=290, y=350, sx=.86, sy=.86, r=-5), 'SineInOut')] + [(k, dict(y=(340, 352)[i % 2], r=(-2, -5)[i % 2]), 'SineInOut') for i, k in enumerate(range(ini+20, fim, 20))]); K(p + 'astro', 'astro', ini, fim, [(ini, {}, None)], p + 'nave')
q = G0; espaco('G_', G0, H0)
K('G_astrop', 'astro_pup', G0, H0, [(q, dict(x=6, y=-2), None)], 'G_astro'); K('G_luneta', 'luneta', G0, H0, [(q, dict(x=20, y=0, r=0), 'SineInOut'), (q+20, dict(r=-5), 'SineInOut'), (q+40, dict(r=1), None)], 'G_nave')
K('G_globo', 'terra_globo', G0, H0, [(q, dict(x=960, y=420, sx=.86, sy=.86, r=-3), 'SineInOut'), (q+24, dict(r=2), 'SineInOut'), (H0-1, dict(r=-2), None)])
K('G_pup', 'globo_pup', G0, H0, [(q, dict(x=0, y=-28), None), (q+20, dict(x=-14, y=-30), None), (q+32, dict(x=12, y=-30), None)], 'G_globo')
K('G_folha', 'globo_folha', G0, H0, [(q, dict(x=0, y=112, r=0), 'SineInOut'), (q+22, dict(r=-4), 'SineInOut'), (q+42, dict(r=3), None)], 'G_globo')
K('G_radio', 'rad_branco', G0, H0, [(q, dict(x=640, y=88, sx=.4, sy=.4), 'BackOut'), (q+4, dict(sx=1, sy=1), None)]); FIXAS.append('G_radio')

# ------------------------------------------------ H: o Minino, passando com o cafe, vira a folha
q = H0; CHEGA, VIRA, RI = q+10, q+15, q+24
K('H_fundo', 'cen_crise', H0, I0, [(q, dict(x=640, y=360), None)])
general('H_gn', H0, I0, 1100, 610, .8, [(VIRA+3, dict(sy=.84), 'QuadOut'), (VIRA+9, dict(sy=.8), None)], [(q+8, dict(r=-3), 'SineInOut'), (VIRA+3, dict(r=5), None), (RI+10, {}, 'SineInOut'), (RI+16, dict(r=-5), None), (RI+30, {}, 'SineInOut'), (RI+36, dict(r=3), None)], [(VIRA+3, dict(sym='gn_boca_o'), None)])
s = .74; y = 556; minino('H_mi_', H0, I0, 20, y, s, [(q+3, dict(x=80, y=y-14), 'SineInOut'), (q+6, dict(x=155, y=y), 'SineInOut'), (CHEGA, dict(x=230, y=y-6), 'SineInOut'), (VIRA+4, dict(y=y), None)], [0, (CHEGA, dict(r=-4), 'QuadIn'), (VIRA, dict(r=6), 'QuadOut'), (VIRA+8, dict(r=0), None)], ['mi_boca'], bracos=False)
K('H_mi_bD', 'mi_braco_D', H0, I0, [(q, dict(**rel((196, 470), m0), r=0), None)], 'H_mi_corpo'); K('H_cafe', 'cafe', H0, I0, [(q, dict(x=-80, y=168, sx=.95, sy=.95), None)], 'H_mi_bD')
K('H_folha', 'folha_frente', H0, I0, [(q, dict(x=648, y=330, sx=1, sy=1, r=-1), None), (CHEGA+2, {}, 'QuadIn'), (VIRA, dict(sx=.03, r=0), None), (VIRA+1, dict(sym='folha_verso'), 'QuadOut'), (VIRA+5, dict(sx=1.08, sy=1.05), 'QuadInOut'), (VIRA+9, dict(sx=1, sy=1, r=1), None)])
K('H_mi_bE', 'mi_braco_E', H0, I0, [(q, dict(**rel((322, 470), m0), r=-10), None), (CHEGA, {}, 'QuadIn'), (VIRA, dict(r=16), 'QuadOut'), (VIRA+8, dict(r=0), None)], 'H_mi_corpo')
K('H_mesa', 'mesa', H0, I0, [(q, dict(x=640, y=640), None)])
for i, x in enumerate((420, 574, 728, 882)):
    k0 = RI + (0, 4, 2, 6)[i]; yy = 668
    K(f'H_cri{i}', f'cri{i}a', k0, I0, [(k0, dict(x=x, y=yy+230, sx=.72, sy=.72, r=0), 'BackOut'), (k0+6, dict(y=yy), None)] + [(k, dict(sym=f'cri{i}' + 'ba'[j % 2], y=yy-(8, 0)[j % 2], r=(-5, 4)[(i+j//2) % 2]), None) for j, k in enumerate(range(k0+8, I0, 3))])
legenda('H_leg', 'leg_senha', VIRA+7, I0, y=58)

# ------------------------------------------------ I: a padaria. 66, todo mundo levanta o celular; 67, todo mundo filma; 68
q = I0; SOBE, B67, CADE, B68, OLHA, ABAIXA, ENTRA, PARA, TROCA, PAGA, VAI = (q+k for k in (24, 50, 80, 106, 116, 120, 118, 134, 141, 148, 162))
K('I_fundo', 'cen_fila', I0, J0, [(q, dict(x=640, y=360), None)])
fiota('I_fi_', 800, I0, J0, [(B67+2, dict(sy=.78), 'QuadOut'), (B67+8, dict(sy=.75), None), (B68, dict(sy=.72), 'QuadOut'), (B68+6, dict(sy=.75), None)],
    [(q+14, dict(r=-3), 'SineInOut'), (B67, dict(r=0), 'QuadOut'), (B67+4, dict(r=-5), 'SineInOut'), (B67+16, dict(r=0), None), (CADE, {}, 'SineInOut'), (CADE+6, dict(r=7), 'SineInOut'), (CADE+14, dict(r=-7), 'SineInOut'), (CADE+22, dict(r=0), None), (PARA, {}, 'SineInOut'), (PARA+6, dict(r=7), None), (VAI+8, {}, 'SineInOut'), (VAI+16, dict(r=0), None)],
    ['fi_olhos_a', (CADE, dict(sym='fi_olhos_c'), None), (CADE+12, dict(sym='fi_olhos_a'), None)], None,
    [(q, dict(sym='fi_sorriso'), None)] + [(B67+3+4*i, dict(sym=('fi_o', 'fi_sorriso')[i % 2]), None) for i in range(4)] + [(CADE, dict(sym='fi_o'), None), (PARA, dict(sym='fi_sorriso'), None)])
K('I_balcao', 'balcao', I0, J0, [(q, dict(x=900, y=480), None)])
K('I_painel', 'painel', I0, J0, [(q, dict(x=290, y=196), None)] + [k for t in (B67, B68) for k in ((t, dict(sx=1.06, sy=1.06), 'QuadOut'), (t+5, dict(sx=1, sy=1), None))])
K('I_num', 'num66', I0, J0, [(q, dict(x=290, y=196), None)] + [k for t, m in ((B67, 67), (B68, 68)) for k in ((t, dict(sym=f'num{m}', sx=1.12, sy=1.12), 'QuadOut'), (t+5, dict(sx=1, sy=1), None))])
for t in (B67, B68): K(f'I_ondas{t}', 'ondas', t, t+14, [(t, dict(x=520, y=150, sx=.5, sy=.5), 'QuadOut'), (t+6, dict(sx=1, sy=1), None)])
# atras: seis; na frente: cinco. O telefone fica entre a pessoa e o painel, com a tela virada para nos
GENTE = [('0', 60, 632, .62), ('1', 214, 628, .62), ('2', 372, 634, .62), ('3', 530, 628, .62), ('4', 690, 634, .62), ('5', 850, 630, .62), ('g', 130, 726, .82), ('6', 322, 736, .8), ('t', 500, 730, .82), ('7', 676, 738, .8), ('8', 850, 734, .8)]
sorte = random.Random(8)
for j, (i, x, y, s) in enumerate(GENTE):
    y -= 40
    at = sorte.randint(0, 9); bx = x + 104*s; by = y - 176*s; r0 = sorte.choice((-6, -3, 3, 6)); some = by + 480*s
    bal = [(k, dict(r=r0 + (3, -3)[n_ % 2]), 'SineInOut') for n_, k in enumerate(range(SOBE+at+14, ABAIXA-4, 12))]
    K(f'I_br{j}', f'br_{i}' if i in 'gt' else f'br{i}', SOBE+at, ABAIXA+at+9, [(SOBE+at, dict(x=bx, y=some, sx=s, sy=s, r=r0), 'BackOut'), (SOBE+at+8, dict(y=by), 'SineInOut')] + bal + [(ABAIXA+at, dict(y=by), 'QuadIn'), (ABAIXA+at+8, dict(y=some), None)])
    K(f'I_tela{j}', 'tela66', SOBE+at, ABAIXA+at+9, [(SOBE+at, dict(x=0, y=-88), None), (B67+2, dict(sym='tela67'), None), (B68+2, dict(sym='tela68'), None)], f'I_br{j}')
    pulo = [] if i == 'g' else [k for n_ in range(2) for k in ((B67+6+at//2+n_*12, dict(y=y), 'QuadOut'), (B67+11+at//2+n_*12, dict(y=y-12), 'QuadIn'), (B67+16+at//2+n_*12, dict(y=y), None))]
    K(f'I_tr{j}', 'tr_g' if i == 'g' else f'tr{"" if i != "t" else ""}{i if i != "t" else 6}', I0, J0, [(q, dict(x=x, y=y, sx=s, sy=s), None)] + pulo)
    vira = OLHA + 4 + at//2; cb = [(q, dict(x=0, y=0, r=(-3, 3)[j % 2]), 'SineInOut'), (q+12+at, dict(r=(3, -3)[j % 2]), 'SineInOut'), (SOBE+at, dict(r=0), None)]
    if i in 'gt': cb += [(vira, {}, 'QuadOut'), (vira+4, dict(r=9), None)]
    else: cb += [(vira, {}, 'QuadIn'), (vira+2, dict(sx=.72), None), (vira+3, dict(sym=f'cf{i}'), 'QuadOut'), (vira+6, dict(sx=1, r=5), None)]
    K(f'I_cb{j}', f'cb_{i}' if i in 'gt' else f'cb{i}', I0, J0, cb, f'I_tr{j}')
K('I_bal', 'bal_67', B67+3, B68, [(B67+3, dict(x=622, y=214, sx=.3, sy=.3), 'BackOut'), (B67+8, dict(sx=.86, sy=.86), None), (CADE, dict(sym='bal_67b', sx=.95, sy=.95), 'QuadOut'), (CADE+4, dict(sx=.86, sy=.86), None)])
# o Minino tem a 68
s = .64; y = 622; X = 1062; passo = [(ENTRA, dict(x=1420), 'Linear')]
anda = [(ENTRA+4, dict(x=1330, y=y-14), 'SineInOut'), (ENTRA+8, dict(x=1240, y=y), 'SineInOut'), (ENTRA+12, dict(x=1150, y=y-14), 'SineInOut'), (PARA, dict(x=X, y=y), None), (VAI, {}, 'SineInOut')] + [(VAI+4*(i+1), dict(x=X+84*(i+1), y=y-(14, 0)[i % 2]), 'SineInOut' if i < 6 else None) for i in range(7)]
K('I_mi_pernas', 'mi_pernas', ENTRA, J0, [(ENTRA, dict(x=1420, y=y, sx=s, sy=s), 'SineInOut')] + anda)
K('I_mi_corpo', 'mi_corpo', ENTRA, J0, [(ENTRA, dict(x=1420, y=y, sx=s, sy=s), 'SineInOut')] + anda)
K('I_mi_bD', 'mi_braco_D', ENTRA, J0, [(ENTRA, dict(**rel((196, 470), m0), r=0), None), (PARA, {}, 'QuadInOut'), (PARA+5, dict(r=48), None), (PAGA+8, {}, 'QuadInOut'), (PAGA+13, dict(r=70), None)], 'I_mi_corpo')
K('I_mi_cab', 'mi_cabeca', ENTRA, J0, [(ENTRA, dict(**rel(mc, m0), r=3), 'SineInOut'), (PARA, dict(r=-5), None), (VAI-2, {}, 'QuadInOut'), (VAI+4, dict(r=5), None)], 'I_mi_corpo')
K('I_mi_fogo', 'mi_fogo', ENTRA, J0, [(k, dict(x=4, y=-252, sx=(1, .94, 1.05)[i % 3], sy=(1, 1.12, .92, 1.06)[i % 4], r=(-4, 4, 1)[i % 3]), 'SineInOut' if k < J0-6 else None) for i, k in enumerate(range(ENTRA, J0-1, 5))], 'I_mi_cab')
K('I_mi_boca', 'mi_boca', ENTRA, J0, [(ENTRA, dict(x=0, y=-46), None), (TROCA+7, dict(sym='ge_sorriso', sx=.6, sy=.6, y=-40), None)], 'I_mi_cab')
K('I_mi_bE', 'mi_braco_E', ENTRA, J0, [(ENTRA, dict(**rel((322, 470), m0), r=0), None)], 'I_mi_corpo'); K('I_mi_senha', 'ticket_68', ENTRA, TROCA+6, [(ENTRA, dict(x=122, y=-150, r=6, sx=1.05, sy=1.05), None)], 'I_mi_bE')
def arco(nome, sym, t0_, t1_, p, r, s, alto, giro=0): m_ = (t0_+t1_)//2; K(nome, sym, t0_, t1_+1, [(t0_, dict(x=p[0], y=p[1], sx=s, sy=s, r=0), 'QuadOut'), (m_, dict(x=(p[0]+r[0])/2, y=min(p[1], r[1])-alto, r=giro/2), 'QuadIn'), (t1_, dict(x=r[0], y=r[1], r=giro), None)])
arco('I_pao', 'pao', TROCA, TROCA+7, (870, 484), (978, 500), 1.0, 14, 20); K('I_paom', 'pao', TROCA+8, J0, [(TROCA+8, dict(x=-88, y=150, r=-48, sx=1.5, sy=1.5), None), (PAGA+13, dict(r=-66), None)], 'I_mi_bD')
arco('I_moeda', 'moeda25', PAGA, PAGA+8, (985, 486), (905, 456), 1.0, 34, 360); K('I_moedaf', 'moeda25', PAGA+9, J0, [(PAGA+9, dict(x=905, y=462, sy=.9), None)]); K('I_plim', 'plim', PAGA+8, PAGA+15, [(PAGA+8, dict(x=905, y=456, sx=.6, sy=.6), 'QuadOut'), (PAGA+14, dict(sx=1.1, sy=1.1), None)])
legenda('I_leg', 'leg_filmando', B68+8, J0, x=900, y=50)

# ------------------------------------------------ J: da Lua, com a senha na mao
q = J0; MOSTRA = q+12; espaco('J_', J0, N)
K('J_astrop', 'astro_pup', J0, N, [(q, dict(x=6, y=-2), None), (MOSTRA+8, dict(x=4, y=5), None), (MOSTRA+16, dict(x=7, y=-2), None)], 'J_astro')
K('J_globo', 'terra_globo', J0, N, [(q, dict(x=960, y=420, sx=.86, sy=.86, r=0), 'SineInOut'), (MOSTRA+12, dict(r=5), None)])
K('J_pup', 'globo_pup', J0, N, [(q, dict(x=0, y=-28), None), (MOSTRA, dict(x=-16, y=-46), None), (MOSTRA+13, dict(x=15, y=-40), None)], 'J_globo')
K('J_boca', 'globo_boca', J0, N, [(q, dict(x=0, y=36), None)], 'J_globo'); K('J_senha', 'globo_senha', J0, N, [(q, dict(x=0, y=134, r=0), 'SineInOut'), (MOSTRA+12, dict(r=-4), None)], 'J_globo')
K('J_ticket', 'ticket_lua', MOSTRA, N, [(MOSTRA, dict(x=60, y=150, sx=.3, sy=.3, r=0), 'BackOut'), (MOSTRA+7, dict(x=150, y=140, sx=1, sy=1, r=-6), None)], 'J_nave')
K('J_radio', 'rad_senha', J0+2, N, [(q+2, dict(x=640, y=88, sx=.4, sy=.4), 'BackOut'), (q+7, dict(sx=1, sy=1), None)]); FIXAS.append('J_radio')

# ------------------------------------------------ camera
def pancada(q, f=5): return [(q, 101, 0, f), (q+2, 100, 0, -f*.5), (q+4, 100, 0, 0)]
c.camera(sorted([(0, 100, 0, 0), (C0+25, 103, 0, 7), (C0+27, 102, 0, -4), (C0+29, 100, 0, 0)] + [k for t in SOCO for k in pancada(t+2)] + pancada(B68, 6)))
for n in FIXAS: c.a('layer.set_attached', layer=c.cam[n], attached=True)
print('camadas', len(c.cam), 'chaves', c.chaves)
c.salva()
