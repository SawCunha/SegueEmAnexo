#!/usr/bin/env python3
"""Monta o final 6, Sem RH (a vida dupla), no AniCraft. 1280x720, 24 quadros/s, 718 quadros (29,9 s), sem som.
Rode por refaz.sh. O resultado editavel e final-06.anicraft; mexer no tempo = mudar os numeros abaixo (e os de som.py)."""
import math, os, random, sys, tempfile
AQUI = os.path.dirname(os.path.abspath(__file__)); ARTE = os.path.dirname(os.path.dirname(AQUI))
sys.path.insert(0, ARTE + '/ferramentas')
from anicraft import Cena
from partes import recorta
# A festa, B plantao, C dossie, D foto, E recepcao, F cara do chefe, G plantas, H0 sem ar, H1 o mundo, I plantonista, J segunda
N = 718; A0, B0, C0, D0, E0, F0, G0, H0, H1, I0, J0 = 0, 96, 150, 210, 254, 304, 378, 436, 484, 516, 630
c = Cena(AQUI + '/final-06.anicraft', 1280, 720, 24, N)
P = AQUI + '/pecas/'; P7 = ARTE + '/videos/final-07/pecas/'; T = tempfile.mkdtemp() + '/'
for n in 'visor_06 cena_sapato tarja_vida tarja_5x2 cen_recepcao cen_parede cen_praca cen_padaria cen_espaco'.split(): c.lib(n, P + n + '.svg')
for n in 'cursor carimbo circulo holofote fumaca impressora imp_felizes imp_susto painel_ciano'.split(): c.lib(n, P7 + n + '.svg')
for n in 'ala plantao mesa_escura sala_chefe'.split(): c.lib(n, f'{ARTE}/cenario/{n}.svg')
c.lib('foto1', AQUI + '/foto1-ruim.jpg')
TZ, TX, MI, GE = (ARTE + '/personagens/toezim.svg', P7 + 'toezim_extras.svg', ARTE + '/personagens/minino.svg', ARTE + '/personagens/seu-geraldao.svg')
GX, C7, EX = P7 + 'geraldao_extras.svg', P7 + 'conta_extras.svg', P + 'extras.svg'
def parte(nome, arq, grupos, pivo, sem=(), troca=()):
    recorta(arq, grupos, pivo, T + nome + '.svg', sem); s = open(T + nome + '.svg').read()
    for a, b in troca: s = s.replace(a, b)
    open(T + nome + '.svg', 'w').write(s); c.lib(nome, T + nome + '.svg')
for n in 'tz_ante tz_bracinho ge_boca_o ge_susto'.split(): parte(n, C7, [n], (0, 0))
for n in '''leg_dossie leg_prova leg_planta leg_oxi leg_plant leg_bolha leg_fiota leg_seg leg_bem tufo_tras tufo_frente juba gola folha_braco folhinha vaso sombra pl_calma pl_lado pl_brava pl_brava_b
vaso_ge terra selo_plantao ge_busto ge_vago ge_sobr_reta ge_reta ge_forca ge_dentes ge_sorriso ge_fechado bolha ploc faixa_heroi banner balao conf0 conf1 conf2 conf3 pasta pag num0 num1 num2 num3 num4 num5 num6
quadro_mes regador pingo placa_folga placa_52 placa_foto arvore arv_perna balcao fi_cab fi_nariz fi_olhos_a fi_olhos_b fi_olhos_c fi_sorriso fi_o boch_clara boch_media fi_corpo relogio terra_globo globo_pup boch_globo lua
cad_chefe mesa_chefe gravata crachadr carimbinho folha_mesa pilha graf graf_zero graf_sobe'''.split(): parte(n, EX, [n], (0, 0))
cab, t0 = (312, 390), (308, 700)
parte('tz_pernas', TZ, ['pernas'], t0); parte('tz_corpo', TZ, ['corpo'], t0); parte('tz_album', TZ, ['braco_D'], (250, 500))
parte('tz_cabeca', TZ, ['cabeca'], cab, ['bone', 'olhos', 'sobrancelhas', 'boca']); parte('tz_bone', TZ, ['bone'], (312, 180))
parte('tz_olhos', TZ, ['olhos', 'sobrancelhas'], (314, 230)); parte('tz_boca', TZ, ['boca'], (314, 350))
mc, m0 = (258, 430), (258, 630)
parte('mi_pernas', MI, ['pernas'], m0); parte('mi_corpo', MI, ['corpo', 'cracha'], m0); parte('mi_braco_D', MI, ['braco_D'], (196, 470)); parte('mi_braco_E', MI, ['braco_E'], (322, 470))
parte('mi_cabeca', MI, ['cabeca'], mc, ['fogo', 'boca']); parte('mi_boca', MI, ['boca'], (258, 384)); parte('mi_fogo', MI, ['fogo'], (262, 178))
gc, g0 = (382, 380), (380, 720); ROSTO = ['boca', 'olhos', 'sobrancelhas', 'bigode', 'nariz', 'suor']
parte('g_corpo', GE, ['corpo'], g0); parte('g_corpo_s', GE, ['corpo'], g0, ['cracha']); parte('g_pernas', GE, ['pernas'], g0); parte('g_braco', GE, ['braco_D'], (172, 436)); parte('g_cab', GE, ['cabeca'], gc, ROSTO)
PALIDO = (('#f3b48d', '#fff6e0'), ('#d98463', '#d9d6cf'), ('#d8232a', '#a8a39f')); VERDE = (('#f3b48d', '#3f9a4e'), ('#d98463', '#27663b'), ('#d8232a', '#27663b'))
parte('g_cab_p', GE, ['cabeca'], gc, ROSTO, PALIDO); parte('g_cab_v', GE, ['cabeca'], gc, ROSTO, VERDE)
parte('g_nariz', GE, ['nariz'], (380, 240)); parte('g_nariz_p', GE, ['nariz'], (380, 240), troca=PALIDO); parte('g_nariz_v', GE, ['nariz'], (380, 240), troca=VERDE)
parte('g_olhos', GE, ['olhos'], (380, 200)); parte('g_sobr', GE, ['sobrancelhas'], (380, 160)); parte('g_boca', GE, ['boca'], (382, 340)); parte('g_bigode', GE, ['bigode'], (381, 310))
for k, p in dict(olhos_marejados=(380, 200), olhos_nervosos=(380, 200), pupilas=(380, 200), sobrancelhas_choro=(380, 160), boca_tremida=(382, 340), gota=(250, 116)).items(): parte('g_' + k, GX, [k], p)

def K(nome, sym, ini, fim, chaves, pai=None):
    q = [k[0] for k in chaves]
    if q[0] != ini or q != sorted(set(q)) or q[-1] >= fim or fim > N: raise SystemExit(f'{nome}: chaves {q} nao cabem em {ini}..{fim-1}')
    return c.camada(nome, sym, ini, fim, chaves, pai)
def rel(p, pai): return dict(x=p[0] - pai[0], y=p[1] - pai[1])
def legenda(nome, sym, ini, fim, x=640, y=62, de=-70): K(nome, sym, ini, fim, [(ini, dict(x=x, y=de), 'BackOut'), (ini+6, dict(y=y), None)]); FIXAS.append(nome)
def vai(ini, fim, passo, a, b, k='x', curva='SineInOut'): return [(q, {k: (a, b)[i % 2]}, curva) for i, q in enumerate(range(ini, fim, passo))]
FIXAS = []
def braco_tz(nome, ini, fim, poses, pai):       # (ombro, cotovelo); 0 = pendurado, negativo = para a direita e para cima
    K(nome, 'tz_bracinho', ini, fim, [(q, dict(x=76, y=-188, r=p[0]), 'QuadInOut' if i < len(poses)-1 else None) for i, (q, p) in enumerate(poses)], pai)
    K(nome + '_ante', 'tz_ante', ini, fim, [(q, dict(x=0, y=125, r=p[1]), 'QuadInOut' if i < len(poses)-1 else None) for i, (q, p) in enumerate(poses)], nome)
def toezim(p, ini, fim, x, y, s, corpo, cabeca, olhos, boca):
    K(p + 'pernas', 'tz_pernas', ini, fim, [(ini, dict(x=x, y=y, sx=s, sy=s), 'SineInOut')] + [(a, dict(y=d['y']), k) for a, d, k in corpo if 'y' in d])
    K(p + 'corpo', 'tz_corpo', ini, fim, [(ini, dict(x=x, y=y, sx=s, sy=s), 'SineInOut')] + corpo)
    K(p + 'album', 'tz_album', ini, fim, [(ini, rel((250, 500), t0), None)], p + 'corpo')
    K(p + 'cab', 'tz_cabeca', ini, fim, [(ini, dict(**rel(cab, t0), r=cabeca[0]), 'SineInOut')] + cabeca[1:], p + 'corpo')
    if boca: K(p + 'boca', boca[0], ini, fim, [(ini, rel((314, 350), cab), None)] + boca[1:], p + 'cab')
    K(p + 'olhos', olhos[0], ini, fim, [(ini, rel((314, 230), cab), None)] + olhos[1:], p + 'cab'); K(p + 'bone', 'tz_bone', ini, fim, [(ini, dict(x=0, y=-210), None)], p + 'cab')
def minino(p, ini, fim, x, y, s, corpo, cabeca, boca, apaga=None, bracos=True):
    K(p + 'pernas', 'mi_pernas', ini, fim, [(ini, dict(x=x, y=y, sx=s, sy=s), 'SineInOut')] + [(a, dict(y=d['y']), k) for a, d, k in corpo if 'y' in d])
    K(p + 'corpo', 'mi_corpo', ini, fim, [(ini, dict(x=x, y=y, sx=s, sy=s), 'SineInOut')] + corpo)
    if bracos: K(p + 'braco_D', 'mi_braco_D', ini, fim, [(ini, rel((196, 470), m0), None)], p + 'corpo')
    K(p + 'cab', 'mi_cabeca', ini, fim, [(ini, dict(**rel(mc, m0), r=cabeca[0]), 'SineInOut')] + cabeca[1:], p + 'corpo')
    ff = apaga or fim
    K(p + 'fogo', 'mi_fogo', ini, ff, [(q, dict(x=4, y=-252, sx=(1, .94, 1.05)[i % 3], sy=(1, 1.12, .92, 1.06)[i % 4], r=(-4, 4, 1)[i % 3]), 'SineInOut') for i, q in enumerate(range(ini, ff - (8 if apaga else 0), 5))] + ([(ff-1, dict(sx=.35, sy=.04), None)] if apaga else []), p + 'cab')
    if boca: K(p + 'boca', boca[0], ini, fim, [(ini, dict(x=0, y=-46), None)] + boca[1:], p + 'cab')
def planta(p, ini, fim, x, y, s, cara, pulos=(), fase=0, cam=True):
    """samambaia no vaso: (x, y) e o pe do vaso. cara: (sym, trocas...)"""
    K(p, 'sombra', ini, fim, [(ini, dict(x=x, y=y, sx=s, sy=s), None)] + list(pulos))
    K(p + '_tras', 'tufo_tras', ini, fim, [(ini, dict(x=0, y=-206, r=-2 if fase else 2), 'SineInOut')] + vai(ini+12-fase, fim, 14, 3, -3, 'r'), p)
    K(p + '_vaso', 'vaso', ini, fim, [(ini, {}, None)], p); K(p + '_cara', cara[0], ini, fim, [(ini, {}, None)] + list(cara[1:]), p)
    K(p + '_frente', 'tufo_frente', ini, fim, [(ini, dict(x=0, y=-206, r=0), 'SineInOut')] + vai(ini+9+fase, fim, 13, -3, 3, 'r'), p)
def vasoge(p, ini, fim, x, y, s, raiz=(), cabeca=(), olhos=('ge_vago',), sobr=('ge_sobr_reta',), boca=('ge_reta',), juba=None, verde=None, broto=None):
    """o chefe no vaso: (x, y) e a borda do vaso; nada mexe se nao pedir. verde: chaves de transparencia"""
    K(p, 'terra', ini, fim, [(ini, dict(x=x, y=y, sx=s, sy=s), None)] + list(raiz))
    K(p + '_juba', 'juba', ini, fim, [(ini, dict(x=2, y=-256, r=0), 'SineInOut')] + (juba or vai(ini+14, fim, 16, 1.2, -1.2, 'r')), p)
    K(p + '_busto', 'ge_busto', ini, fim, [(ini, {}, None)], p)
    K(p + '_cab', 'g_cab', ini, fim, [(ini, dict(x=2, y=-201), None)] + list(cabeca), p); H = p + '_cab'
    if verde: K(p + '_cab_v', 'g_cab_v', ini, fim, verde, H)
    K(p + '_olhos', olhos[0], ini, fim, [(ini, dict(x=-2, y=-180), None)] + list(olhos[1:]), H); K(p + '_sobr', sobr[0], ini, fim, [(ini, dict(x=-2, y=-234), None)] + list(sobr[1:]), H)
    K(p + '_boca', boca[0], ini, fim, [(ini, dict(x=0, y=-40), None)] + list(boca[1:]), H); K(p + '_bigode', 'g_bigode', ini, fim, [(ini, rel((381, 310), gc), None)], H)
    K(p + '_nariz', 'g_nariz', ini, fim, [(ini, rel((380, 240), gc), None)], H)
    if verde: K(p + '_nariz_v', 'g_nariz_v', ini, fim, [(q, dict(**rel((380, 240), gc), **d), k) for q, d, k in verde], H)
    if broto: K(p + '_broto', 'folhinha', broto[0][0], fim, broto, H)
    K(p + '_vaso', 'vaso_ge', ini, fim, [(ini, {}, None)], p)
    K(p + '_gola', 'gola', ini, fim, [(ini, dict(x=0, y=-24, r=0), 'SineInOut')] + vai(ini+10, fim, 15, 1, -1, 'r'), p)
def fiota(p, ini, fim, corpo, cabeca, olhos, bochechas, boca):
    s = .75; K(p + 'corpo', 'fi_corpo', ini, fim, [(ini, dict(x=880, y=478, sx=s, sy=s), 'SineInOut')] + corpo)
    K(p + 'cab', 'fi_cab', ini, fim, [(ini, dict(x=0, y=-136, r=0), 'SineInOut')] + cabeca, p + 'corpo'); H = p + 'cab'
    if boca: K(p + 'boca', boca[0][1]['sym'], boca[0][0], fim, [(q, {k: v for k, v in d.items() if i or k != 'sym'}, k2) for i, (q, d, k2) in enumerate(boca)], H)
    if bochechas: K(p + 'boch', 'boch_media', bochechas[0], bochechas[1], bochechas[2], H)
    K(p + 'olhos', olhos[0], ini, fim, [(ini, {}, None)] + olhos[1:], H); K(p + 'nariz', 'fi_nariz', ini, fim, [(ini, {}, None)], H)
    K(p + 'balcao', 'balcao', ini, fim, [(ini, dict(x=880, y=505), None)])

# ------------------------------------------------ A: acabou a 6x1. A ala dança; so o chefe fica palido
PAROU = 44
K('A_ala', 'ala', A0, B0, [(0, dict(x=640, y=360), None)])
K('A_banner', 'banner', A0, B0, [(0, dict(x=590, y=192, sx=.92, sy=.92, r=-2), 'SineInOut'), (12, dict(r=1), 'SineInOut'), (24, dict(r=-2), 'SineInOut'), (36, dict(r=1), 'SineInOut'), (PAROU, dict(r=0), None)])
gx, gy, gs = 905, 684, .7
K('A_g_pernas', 'g_pernas', A0, B0, [(0, dict(x=gx, y=gy, sx=gs, sy=gs), None)])
K('A_g', 'g_corpo', A0, B0, [(0, dict(x=gx, y=gy, sx=gs, sy=gs), 'SineInOut'), (12, dict(sy=gs*1.012), 'SineInOut'), (24, dict(sy=gs), None), (28, dict(sy=gs*.97), 'QuadOut'), (34, dict(sy=gs*1.02), 'SineInOut'), (PAROU, dict(sy=gs), None)]); G = 'A_g'
K('A_g_bD', 'g_braco', A0, B0, [(0, rel((172, 436), g0), None)], G); K('A_g_bE', 'g_braco', A0, B0, [(0, dict(x=208, y=-284, sx=-1), None)], G)
fala = [46, 49, 52, 55, 60, 63, 66, 69]
K('A_g_cab', 'g_cab', A0, B0, [(0, dict(**rel(gc, g0), r=0), 'SineInOut'), (14, dict(r=-3), 'SineInOut'), (26, dict(r=0), None), (30, dict(r=5), 'QuadOut'), (35, dict(r=-2), 'SineInOut'), (PAROU, dict(r=0), None)] + [(q, dict(r=(-2, 2)[i % 2]), 'SineInOut') for i, q in enumerate(fala)] + [(74, dict(r=0), None)], G); GH = 'A_g_cab'
K('A_g_cab_p', 'g_cab_p', A0, B0, [(0, dict(a=0), None), (26, dict(a=0), 'Linear'), (42, dict(a=100), None)], GH)
K('A_g_olhos', 'g_olhos', A0, B0, [(0, rel((380, 200), gc), None), (28, dict(sym='g_olhos_nervosos'), None)], GH)
K('A_g_pup', 'g_pupilas', 28, B0, [(28, dict(x=-2, y=-180), None), (36, dict(x=-14), None), (72, dict(x=12), None), (80, dict(x=-14), None), (87, dict(x=-2), None)], GH)
K('A_g_sobr', 'g_sobr', A0, B0, [(0, rel((380, 160), gc), None), (28, dict(sym='g_sobrancelhas_choro', y=-232), 'QuadOut'), (34, dict(y=-222), None)], GH)
K('A_g_boca', 'g_boca', A0, B0, [(0, rel((382, 340), gc), None), (28, dict(sym='g_boca_tremida', y=-34), None)] + [(q, dict(sym=('g_boca', 'ge_boca_o')[i % 2], y=(-40, -34)[i % 2], sx=(1, .7)[i % 2], sy=(1, .6)[i % 2]), None) for i, q in enumerate(fala)] + [(72, dict(sym='g_boca_tremida', sx=1, sy=1, y=-34), None)], GH)
K('A_g_bigode', 'g_bigode', A0, B0, [(0, rel((381, 310), gc), None)] + [(q, dict(r=(-2, 2)[i % 2]), None) for i, q in enumerate(fala)] + [(72, dict(r=0), None)], GH)
K('A_g_nariz', 'g_nariz', A0, B0, [(0, rel((380, 240), gc), None)], GH); K('A_g_nariz_p', 'g_nariz_p', A0, B0, [(0, dict(**rel((380, 240), gc), a=0), None), (26, dict(a=0), 'Linear'), (42, dict(a=100), None)], GH)
for i, (q, x) in enumerate(((36, -126), (58, 128), (76, -126))): K(f'A_suor{i}', 'g_gota', q, min(q+18, B0), [(q, dict(x=x, y=-240, sx=.2, sy=.2), 'BackOut'), (q+5, dict(sx=.9, sy=.9), 'QuadIn'), (q+17, dict(y=-60), None)], GH)
s, y = .66, 560; hop = [(6, dict(y=y-26, r=-5), 'QuadIn'), (11, dict(y=y, r=0), 'QuadOut'), (17, dict(y=y-26, r=5), 'QuadIn'), (22, dict(y=y, r=0), 'QuadOut'), (28, dict(y=y-26, r=-5), 'QuadIn'), (33, dict(y=y, r=0), 'QuadOut'), (39, dict(y=y-26, r=5), 'QuadIn'), (PAROU, dict(y=y, r=0, sy=s*.95), 'QuadOut'), (PAROU+5, dict(sy=s), None)]
toezim('A_tz_', A0, B0, 165, y, s, hop, [6, (11, dict(r=-7), 'SineInOut'), (22, dict(r=7), 'SineInOut'), (33, dict(r=-7), 'SineInOut'), (PAROU, dict(r=0), 'QuadOut'), (PAROU+6, dict(r=7), None)], ['tz_olhos', (PAROU, dict(sx=1.15, sy=1.2), None)],
    ['tz_boca', (6, dict(sy=.7), None), (11, dict(sy=1.1), None), (17, dict(sy=.7), None), (22, dict(sy=1.1), None), (28, dict(sy=.7), None), (33, dict(sy=1.1), None), (PAROU, dict(sx=.6, sy=.7), None)])
braco_tz('A_tz_br', A0, B0, [(0, (-150, -20)), (6, (-172, -5)), (11, (-140, -40)), (17, (-172, -5)), (22, (-140, -40)), (28, (-172, -5)), (33, (-140, -40)), (39, (-172, -5)), (PAROU, (-150, -20)), (PAROU+30, (-150, -20)), (PAROU+40, (-35, 40))], 'A_tz_corpo')
s, y = .64, 640; hop = [(3, dict(y=y), 'QuadOut'), (9, dict(y=y-34), 'QuadIn'), (14, dict(y=y), 'QuadOut'), (20, dict(y=y-34), 'QuadIn'), (25, dict(y=y), 'QuadOut'), (31, dict(y=y-34), 'QuadIn'), (36, dict(y=y), 'QuadOut'), (41, dict(y=y-14), 'QuadIn'), (PAROU, dict(y=y), None)]
minino('A_mi_', A0, B0, 455, y, s, hop, [-6, (9, dict(r=6), 'SineInOut'), (20, dict(r=-6), 'SineInOut'), (31, dict(r=6), 'SineInOut'), (PAROU, dict(r=-2), 'QuadOut'), (PAROU+6, dict(r=5), None)], ['ge_boca_o', (1, dict(sx=.8, sy=.5), None), (PAROU, dict(sx=.45, sy=.35), None)], bracos=False)
K('A_imp', 'impressora', A0, B0, [(0, dict(x=0, y=30, sx=.68, sy=.68, r=0), 'SineInOut')] + vai(9, PAROU, 11, 4, -4, 'r') + [(PAROU, dict(r=0), None)], 'A_mi_corpo')
K('A_imp_o', 'imp_felizes', A0, B0, [(0, {}, None), (PAROU, dict(sym='imp_susto'), None)], 'A_imp'); K('A_imp_p', 'painel_ciano', A0, B0, [(0, dict(x=110, y=-129), None)], 'A_imp')
K('A_mi_bD', 'mi_braco_D', A0, B0, [(0, dict(x=-66, y=-160, r=-6), None)], 'A_mi_corpo'); K('A_mi_bE', 'mi_braco_D', A0, B0, [(0, dict(x=66, y=-160, r=6, sx=-1), None)], 'A_mi_corpo')
sorte = random.Random(6)
for i in range(16):
    x, ini, fim_ = 40 + 78*i + sorte.randint(-20, 20), sorte.randint(0, 26), None; v = sorte.uniform(7.5, 9.5); fim_ = min(B0, ini + int(780/v)); d = sorte.choice((-1, 1))
    K(f'A_conf{i}', f'conf{i % 4}', ini, fim_, [(ini, dict(x=x, y=-20, r=0), 'Linear'), ((ini+fim_)//2, dict(x=x+30*d, y=-20+v*((ini+fim_)//2-ini), r=260*d, sy=.5), 'Linear'), (fim_-1, dict(x=x-10*d, y=-20+v*(fim_-1-ini), r=520*d, sy=1), None)])
K('A_balao', 'balao', PAROU+1, B0, [(PAROU+1, dict(x=1035, y=118, sx=.2, sy=.2), 'BackOut'), (PAROU+7, dict(sx=.94, sy=.94), None)])
K('A_visor', 'visor_06', A0, B0, [(0, dict(x=640, y=360), None)]); FIXAS.append('A_visor')

# ------------------------------------------------ B: plantao (mesmos tempos do final 7). A pista e a terra no sapato
K('B_estudio', 'plantao', B0, C0, [(B0, dict(x=640, y=360, sx=1.05, sy=1.05), None)])
K('B_cena', 'cena_sapato', B0, C0, [(B0, dict(x=436, y=268, sx=.9, sy=.9, r=-1), 'Linear'), (C0-1, dict(sx=.97, sy=.97), None)])
gs = .84; K('B_g', 'g_corpo', B0, C0, [(B0, dict(x=1030, y=760, sx=gs, sy=gs), 'SineInOut')] + vai(B0+8, C0, 8, gs*1.012, gs, 'sy')); G = 'B_g'
K('B_g_bD', 'g_braco', B0, C0, [(B0, rel((172, 436), g0), None)], G); K('B_g_bE', 'g_braco', B0, C0, [(B0, dict(x=208, y=-284, sx=-1), None)], G)
K('B_g_cab', 'g_cab', B0, C0, [(B0, dict(**rel(gc, g0), r=0), None)] + [(B0+q, dict(r=r), 'SineInOut') for q, r in ((6, -2), (18, 2), (30, -2), (42, 2))], G); GH = 'B_g_cab'
K('B_g_olhos', 'g_olhos_nervosos', B0, C0, [(B0, rel((380, 200), gc), None)], GH)
K('B_g_pup', 'g_pupilas', B0, C0, [(B0, dict(x=-16, y=-180), None), (B0+12, {}, 'QuadInOut'), (B0+16, dict(x=13), None), (B0+26, dict(sx=.8, sy=.8), 'QuadInOut'), (B0+30, dict(x=-17), None), (B0+40, {}, 'QuadInOut'), (B0+44, dict(x=8), None)], GH)
K('B_g_sobr', 'g_sobrancelhas_choro', B0, C0, [(B0, dict(x=-2, y=-220), 'SineInOut'), (B0+24, dict(y=-228), None)], GH)
K('B_g_boca', 'g_boca_tremida', B0, C0, [(B0, dict(x=0, y=-34), None)] + vai(B0+3, C0, 3, 2, -2, 'x', None), GH)
K('B_g_bigode', 'g_bigode', B0, C0, [(B0, rel((381, 310), gc), None)], GH); K('B_g_nariz', 'g_nariz', B0, C0, [(B0, rel((380, 240), gc), None)], GH)
for n, (q, x, y) in enumerate([(0, -120, -250), (12, 128, -260), (24, -132, -230), (34, 118, -240)]):
    K(f'B_suor{n+1}', 'g_gota', B0+q, B0+q+18, [(B0+q, dict(x=x, y=y, sx=.2, sy=.2), 'BackOut'), (B0+q+5, dict(sx=.9, sy=.9), 'QuadIn'), (B0+q+17, dict(y=y+190, sx=.8, sy=1.1), None)], GH)
K('B_holofote', 'holofote', B0, C0, [(B0, dict(x=560, y=-60, r=34), 'SineInOut'), (B0+26, dict(r=-34), 'SineInOut'), (C0-1, dict(r=20), None)])
K('B_carimbo', 'carimbo', B0+20, C0, [(B0+20, dict(x=430, y=162, sx=2.3, sy=2.3, r=-3, a=0), 'QuadIn'), (B0+25, dict(sx=.98, sy=.98, r=-13, a=100), 'QuadOut'), (B0+28, dict(sx=1.12, sy=1.12, r=-11), 'QuadInOut'), (B0+31, dict(sx=1.06, sy=1.06, r=-12), None)])
def tarja(nome, sym, ini, fim): K(nome, sym, ini, fim, [(ini, dict(x=640, y=860), 'BackOut'), (ini+9, dict(y=612), None)]); FIXAS.append(nome)
tarja('B_tarja', 'tarja_vida', B0, C0)

# ------------------------------------------------ C: 400 paginas, a mesma foto
K('C_mesa', 'mesa_escura', C0, D0, [(C0, dict(x=640, y=360, sx=1.06, sy=1.06), None)])
K('C_pasta', 'pasta', C0, D0, [(C0, dict(x=640, y=396, sx=1.12, sy=1.12, r=-1), None)])
FOLHAS = (0, 9, 15, 20, 24, 28, 32)
for i, d in enumerate(FOLHAS):
    q = C0 + d; x, y, r = 640 + (0, 14, -16, 20, -8, 12, 0)[i], 408 + (0, -6, 8, 4, -8, 6, 2)[i], (-3, 4, -5, 6, -2, 3, -1.5)[i]
    ch = [(q, dict(x=x, y=y, sx=1.06, sy=1.06, r=r), None)] if not d else [(q, dict(x=x+420, y=y-420, sx=1.3, sy=1.3, r=r+40), 'QuadOut'), (q+4, dict(x=x, y=y, sx=1.03, sy=1.03, r=r), 'BackOut'), (q+6, dict(sx=1.06, sy=1.06), None)]
    K(f'C_pag{i}', 'pag', q, D0, ch); K(f'C_num{i}', f'num{i}', q, D0, [(q, dict(x=138, y=206, sx=.86, sy=.86), None)], f'C_pag{i}')
legenda('C_legenda', 'leg_dossie', C0+4, D0)

# ------------------------------------------------ D: a foto pessima. O detetive circula a planta errada: e ele
K('D_foto', 'foto1', D0, E0, [(D0, dict(x=640, y=360, sx=1.02, sy=1.02), None), (D0+13, {}, 'QuadInOut'), (D0+19, dict(x=626, y=378, sx=1.24, sy=1.24, r=-1), None)])
K('D_circulo', 'circulo', D0+20, E0, [(D0+20, dict(x=670, y=330, sx=2.4, sy=2.4, r=-20), 'QuadIn'), (D0+24, dict(sx=1.36, sy=1.2, r=4), 'BackOut'), (D0+28, dict(sx=1.44, sy=1.26, r=3), None)])
legenda('D_legenda', 'leg_prova', D0, E0)

# ------------------------------------------------ E: a recepcao da concorrente. Ele ja foi planta do mes
K('E_fundo', 'cen_recepcao', E0, F0, [(E0, dict(x=640, y=360), None)])
K('E_quadro', 'quadro_mes', E0, F0, [(E0, dict(x=262, y=322, sx=1, sy=1, r=-1.5), None)])
vasoge('E_ge', E0, F0, 756, 546, .6)
planta('E_pl', E0, F0, 1130, 690, .66, ['pl_calma', (E0+20, dict(sym='pl_lado'), None)])

# ------------------------------------------------ F: a cara do chefe. Nenhuma. O jogador rega; ele nem pisca
K('F_fundo', 'cen_parede', F0, G0, [(F0, dict(x=640, y=360), None)])
REGA, PLIM = F0 + 30, F0 + 58
vasoge('F_ge', F0, G0, 640, 778, 1.2, broto=[(PLIM, dict(x=36, y=-316, sx=.1, sy=.1), 'BackOut'), (PLIM+7, dict(sx=1.25, sy=1.25), None)])
K('F_regador', 'regador', F0+16, F0+62, [(F0+16, dict(x=1420, y=-20, sx=1.15, sy=1.15, r=0), 'QuadOut'), (REGA-4, dict(x=880, y=66, r=0), 'QuadInOut'), (REGA, dict(r=-32), None), (F0+50, dict(r=-32), 'QuadInOut'), (F0+54, dict(r=0), 'QuadIn'), (F0+61, dict(x=1460, y=-60), None)])
K('F_cursor', 'cursor', F0+16, F0+62, [(F0+16, dict(x=1510, y=-10, sx=1.15, sy=1.15), 'QuadOut'), (REGA-4, dict(x=970, y=76), 'QuadInOut'), (REGA, dict(x=965, y=26), None), (F0+50, {}, 'QuadInOut'), (F0+54, dict(x=970, y=76), 'QuadIn'), (F0+61, dict(x=1550, y=-50), None)])
for i in range(11):
    q = REGA + 1 + round(i*1.7); x = 694 + (0, 14, -12)[i % 3]
    K(f'F_agua{i}', 'pingo', q, q+7, [(q, dict(x=x, y=112, sx=.7, sy=.7), 'QuadIn'), (q+3, dict(x=x-6, y=182, sx=.8, sy=.9), 'QuadOut'), (q+6, dict(x=x+(70, -120, 110, -60)[i % 4], y=206+(i*17) % 40, sx=.5, sy=.5), None)])
for i, (q, x) in enumerate(((F0+40, 502), (F0+46, 782), (F0+53, 502), (F0+64, 782))): K(f'F_pinga{i}', 'pingo', q, q+10, [(q, dict(x=x, y=520, sx=.2, sy=.2), 'BackOut'), (q+4, dict(sx=1, sy=1), 'QuadIn'), (q+9, dict(y=700), None)])
legenda('F_legenda', 'leg_planta', F0+4, G0, y=662, de=800)

# ------------------------------------------------ G: as samambaias de verdade perguntam: e a nossa folga?
K('G_fundo', 'cen_praca', G0, H0, [(G0, dict(x=640, y=360), None)])
ax = lambda q: -60 + 1180*(q - G0)/(H0 - G0)
for lado, dx in ((0, -24), (1, 24)): K(f'G_perna{lado}', 'arv_perna', G0, H0, [(q, dict(x=ax(q)+dx, y=428, r=(28, -28)[(i+lado) % 2]), 'Linear') for i, q in enumerate(range(G0, H0, 6))])
K('G_arvore', 'arvore', G0, H0, [(q, dict(x=ax(q), y=(436, 426)[i % 2], r=(-3, 3)[(i//2) % 2]), 'Linear') for i, q in enumerate(range(G0, H0, 3))])
BATE = G0 + 25
for i, (x, y, s, placa, py, f) in enumerate(((272, 540, .52, 'placa_52', 150, 0), (1012, 540, .52, 'placa_foto', 164, 5), (640, 556, .62, 'placa_folga', 146, 3))):
    pulos = [(BATE-9, {}, 'QuadOut'), (BATE-4, dict(y=y-46), 'QuadIn'), (BATE, dict(y=y, sy=s*.88, sx=s*1.06), 'QuadOut'), (BATE+4, dict(sy=s, sx=s), None)] if i == 2 else [(G0+10+f, {}, 'QuadOut'), (G0+15+f, dict(y=y-20), 'QuadIn'), (G0+20+f, dict(y=y), None), (G0+36+f, {}, 'QuadOut'), (G0+41+f, dict(y=y-20), 'QuadIn'), (G0+46+f, dict(y=y), None)]
    K(f'G_placa{i}', placa, G0, H0, [(G0, dict(x=x, y=py+60, r=-3), 'QuadOut'), (G0+6+i, dict(y=py, r=3), 'SineInOut')] + ([(BATE-4, dict(y=py-46, r=-4), 'QuadIn'), (BATE, dict(y=py+12, r=2), 'QuadOut'), (BATE+4, dict(y=py, r=0), None)] if i == 2 else vai(G0+15+i, H0, 9, -4, 4, 'r')))
    falas = [(G0+4+f+7*k, dict(sym=('pl_brava', 'pl_brava_b')[k % 2]), None) for k in range(6)]
    planta(f'G_pl{i}', G0, H0, x, y, s, ['pl_brava_b'] + falas, pulos, f)
tarja('G_tarja', 'tarja_5x2', G0, H0)

# ------------------------------------------------ H0: sexta, 18h. A humanidade prende a respiracao; o fogo do Minino apaga
def padaria(p, ini, fim): K(p + 'fundo', 'cen_padaria', ini, fim, [(ini, dict(x=640, y=360), None)]); K(p + 'relogio', 'relogio', ini, fim, [(ini, dict(x=514, y=214, sx=.62, sy=.62), None)])
padaria('H_', H0, H1); PUFF = H0 + 9; APAGA = H0 + 26
def incha(ini, fim, x, y, e, pop=PUFF):   # as bochechas estufam e vao crescendo
    return [(pop, dict(x=x, y=y, sx=e*.5, sy=e*.5), 'BackOut'), (pop+4, dict(sx=e, sy=e), 'Linear')] + [(q, dict(sx=e*(1 + .012*(q-pop)) * (1, .97)[i % 2], sy=e*(1 + .012*(q-pop))*(.97, 1)[i % 2]), 'Linear') for i, q in enumerate(range(pop+8, fim, 4))]
fiota('H_fi_', H0, H1, [(PUFF-2, dict(sy=.79), 'QuadOut'), (PUFF+3, dict(sy=.75), None)], [(PUFF-2, dict(r=-4, y=-144), 'QuadOut'), (PUFF+3, dict(r=2, y=-136), 'SineInOut')] + vai(PUFF+12, H1, 5, -2, 2, 'r'), ['fi_olhos_a', (H0+30, dict(sym='fi_olhos_c'), None)], (PUFF, H1, incha(PUFF, H1, 0, -72, .92)), [(H0, dict(sym='fi_o'), None)])
s, y = .66, 560; toezim('H_tz_', H0, H1, 150, y, s, [(PUFF-2, dict(sy=s*1.05), 'QuadOut'), (PUFF+3, dict(sy=s*.98), None)], [0, (PUFF-2, dict(r=-9), 'QuadOut'), (PUFF+3, dict(r=3), 'SineInOut')] + vai(PUFF+10, H1, 4, -2, 3, 'r'), ['tz_olhos', (PUFF, dict(sx=1.15, sy=1.2), None)], ['tz_boca', (H0+3, dict(sx=.6, sy=1), None)])
K('H_tz_boch', 'boch_clara', PUFF, H1, incha(PUFF, H1, 2, -56, .78), 'H_tz_cab'); braco_tz('H_tz_br', H0, H1, [(H0, (-35, 55)), (PUFF-2, (-60, 20)), (PUFF+3, (-20, 25))], 'H_tz_corpo')
s, y = .66, 640; minino('H_mi_', H0, H1, 385, y, s, [(PUFF, dict(sy=s*1.05), 'QuadOut'), (PUFF+5, dict(sy=s*.98), None)], [0, (PUFF, dict(r=8), 'QuadOut'), (PUFF+5, dict(r=-3), 'SineInOut')] + vai(PUFF+11, H1, 4, 2, -3, 'r'), ['ge_boca_o', (H0+2, dict(sx=.6, sy=.6), None)], apaga=APAGA)
K('H_mi_bE', 'mi_braco_D', H0, H1, [(H0, dict(x=64, y=-160, sx=-1), None)], 'H_mi_corpo'); K('H_mi_boch', 'boch_clara', PUFF+1, H1, incha(PUFF, H1, 0, -46, 1, PUFF+1), 'H_mi_cab')
K('H_fumaca', 'fumaca', APAGA-2, H1, [(APAGA-2, dict(x=386, y=346, sx=.3, sy=.3, a=95), 'QuadOut'), (APAGA+9, dict(x=398, y=282, sx=.8, sy=.8, r=20, a=85), 'Linear'), (H1-1, dict(x=384, y=200, sx=1.1, sy=1.1, r=50, a=0), None)])
legenda('H_legenda', 'leg_oxi', H0, H1)
# ------------------------------------------------ H1: o mundo tambem segura. A folga das plantas e na Lua
K('W_fundo', 'cen_espaco', H1, I0, [(H1, dict(x=640, y=360, sx=1.04, sy=1.04), None)])
K('W_lua', 'lua', H1, I0, [(H1, dict(x=1060, y=606, sx=.86, sy=.86, r=-2), 'SineInOut'), (H1+15, dict(r=2), 'SineInOut'), (I0-1, dict(r=-1), None)])
K('W_globo', 'terra_globo', H1, I0, [(H1, dict(x=480, y=420, sx=1, sy=1), 'Linear')] + [(q, dict(x=480+(-4, 4)[i % 2], sx=1+.004*i, sy=1+.004*i, r=(-1.5, 1.5)[i % 2]), 'Linear') for i, q in enumerate(range(H1+4, I0, 3))])
K('W_boch', 'boch_globo', H1, I0, [(H1, dict(x=0, y=70), 'Linear')] + [(q, dict(sx=1+.02*i, sy=1+.02*i), 'Linear') for i, q in enumerate(range(H1+4, I0, 4))], 'W_globo')
K('W_pup', 'globo_pup', H1, I0, [(H1, dict(x=0, y=-48), None), (H1+12, {}, 'QuadInOut'), (H1+16, dict(x=20, y=-40), None)], 'W_globo')
K('W_legenda', 'leg_oxi', H1, I0, [(H1, dict(x=640, y=62), None)]); FIXAS.append('W_legenda')

# ------------------------------------------------ I: um plantonista, uma bolha, Dona Fiota
q = I0; POP, INALA = q + 46, q + 78
padaria('I_', I0, J0)
fiota('I_fi_', I0, J0, [(q+20, dict(sy=.74), 'SineInOut'), (INALA-6, dict(sy=.75), 'QuadOut'), (INALA+3, dict(sy=.82, y=474), 'SineInOut'), (INALA+13, dict(sy=.7, y=484), 'SineInOut'), (INALA+22, dict(sy=.75, y=478), None)],
    vai(q+4, POP, 4, -2, 2, 'r') + [(POP+2, dict(r=-6), 'SineInOut'), (INALA-6, dict(r=-10), 'QuadOut'), (INALA+3, dict(r=-4, y=-146), 'SineInOut'), (INALA+13, dict(r=5, y=-130), 'SineInOut'), (INALA+22, dict(r=2, y=-136), None)],
    ['fi_olhos_a', (POP, dict(sym='fi_olhos_c'), None), (INALA+3, dict(sym='fi_olhos_b'), None)], (I0, INALA-4, [(q, dict(x=0, y=-72, sx=1.25, sy=1.25), 'Linear')] + [(k, dict(sx=(1.3, 1.25)[i % 2], sy=(1.24, 1.3)[i % 2]), 'Linear') for i, k in enumerate(range(q+4, INALA-5, 4))]),
    [(INALA-4, dict(sym='fi_o'), 'QuadOut'), (INALA, dict(sx=1.4, sy=1.3), 'QuadOut'), (INALA+4, dict(sx=.6, sy=.6), None), (INALA+8, dict(sym='fi_sorriso', sx=1, sy=1), None)])
treme = [(k, dict(x=276 + (-1, 1)[i % 2]*(1.5 + 5*i/20), sy=.64*(1 + .05*i/20)), 'Linear') for i, k in enumerate(range(q+4, POP-3, 2))]
vasoge('I_ge', I0, J0, 276, 540, .64, raiz=treme + [(POP-2, dict(x=276, sy=.6, sx=.67), 'QuadOut'), (POP+2, dict(sy=.68, sx=.62), 'QuadInOut'), (POP+8, dict(sy=.64, sx=.64), None)] + [(POP+18, {}, 'SineInOut'), (POP+27, dict(sy=.625), 'SineInOut'), (POP+36, dict(sy=.645), 'SineInOut'), (POP+45, dict(sy=.63), 'SineInOut'), (POP+54, dict(sy=.64), None)],
    cabeca=[(q+3, {}, 'Linear'), (POP-4, dict(sx=1.1, sy=1.02), 'QuadIn'), (POP, dict(sx=1, sy=1.06, r=-3), 'QuadInOut'), (POP+6, dict(sx=1, sy=1, r=0), None)],
    olhos=('ge_vago', (q+3, dict(sym='ge_forca'), None), (POP, dict(sym='ge_susto', sx=.95, sy=.95), None), (POP+14, dict(sym='ge_fechado', sx=1, sy=1), None)), sobr=('ge_sobr_reta', (q+3, dict(sym='g_sobr', y=-212), None), (POP, dict(sym='g_sobrancelhas_choro', y=-240), None)),
    boca=('ge_reta', (q+3, dict(sym='ge_dentes', y=-34), None), (POP, dict(sym='ge_boca_o', sx=.9, sy=.7, y=-30), None), (POP+14, dict(sym='ge_sorriso', sx=1, sy=1, y=-34), None)),
    juba=[(q+4, dict(r=0), 'Linear')] + [(k, dict(r=(-2, 2)[i % 2], sx=1+.01*i, sy=1+.01*i), 'Linear') for i, k in enumerate(range(q+7, POP-3, 3))] + [(POP-2, dict(sx=.9, sy=.9, r=0), 'BackOut'), (POP+5, dict(sx=1, sy=1), 'SineInOut'), (POP+30, dict(r=2), 'SineInOut'), (J0-1, dict(r=-1), None)],
    verde=[(I0, dict(a=0), None), (q+5, dict(a=0), 'Linear'), (POP-6, dict(a=80), None), (POP+12, dict(a=80), 'Linear'), (J0-6, dict(a=25), None)], broto=[(I0, dict(x=36, y=-316, sx=1.25, sy=1.25), None)])
K('I_selo', 'selo_plantao', I0, J0, [(I0, dict(x=0, y=114, sx=1.2, sy=1.5, r=-3), None)], 'I_ge')
bx, by = 300, 172; mx, my = 850, 300; voo = []
for i in range(0, 13):
    u = i/12; e = u*u*(3-2*u); voo.append((POP + 2 + round(u*(INALA-4-POP-2)), dict(x=bx+(mx-bx)*e, y=by+(my-by)*e**1.6 + 10*math.sin(u*9), sx=1+.05*math.sin(u*14), sy=1-.05*math.sin(u*14)), 'Linear'))
K('I_bolha', 'bolha', q+30, INALA+2, [(q+30, dict(x=bx, y=by+34, sx=.08, sy=.08), 'SineInOut'), (POP-6, dict(y=by+20, sx=.45, sy=.45), 'QuadIn')] + voo + [(INALA+1, dict(x=mx+16, y=my+6, sx=.12, sy=.12), None)])
K('I_ploc', 'ploc', POP, POP+7, [(POP, dict(x=bx, y=by, sx=.6, sy=.6), 'QuadOut'), (POP+6, dict(sx=1.3, sy=1.3), None)])
for i, (k, x) in enumerate(((q+12, -126), (q+20, 128), (q+28, -130), (q+34, 124))): K(f'I_suor{i}', 'g_gota', k, k+13, [(k, dict(x=x, y=-240, sx=.3, sy=.3), 'BackOut'), (k+4, dict(sx=1.2, sy=1.2), 'QuadIn'), (k+12, dict(x=x*1.5, y=-60), None)], 'I_ge_cab')
def frase(nome, sym, ini, fim): K(nome, sym, ini, fim, [(ini, dict(x=640, y=-70), 'BackOut'), (ini+5, dict(y=62), None)]); FIXAS.append(nome)
frase('I_leg1', 'leg_plant', q+1, POP); frase('I_leg2', 'leg_bolha', POP, INALA); frase('I_leg3', 'leg_fiota', INALA, J0)

# ------------------------------------------------ J: segunda-feira. O heroi volta, e a cadeira tem dona
q = J0; CARIMBA, VIU = (q+12, q+30), q+24
K('J_sala', 'sala_chefe', J0, N, [(q, dict(x=640, y=360), None)])
K('J_graf', 'graf', J0, N, [(q, dict(x=880, y=244, sx=.86, sy=.86), None)]); K('J_graf0', 'graf_zero', J0, N, [(q, {}, None)], 'J_graf')
K('J_graf1', 'graf_sobe', CARIMBA[1]+1, N, [(CARIMBA[1]+1, dict(x=68, y=78, sx=.1, sy=.1), 'BackOut'), (CARIMBA[1]+8, dict(sx=1.15, sy=1.15), None)], 'J_graf')
K('J_cadeira', 'cad_chefe', J0, N, [(q, dict(x=520, y=500, sx=1.36, sy=1, r=0), 'SineInOut'), (q+18, dict(r=1), 'SineInOut'), (q+36, dict(r=0), None)])
planta('J_pl', J0, N, 520, 462, .74, ['pl_calma', (q+40, dict(sym='pl_lado', sx=-1), None)])
K('J_gravata', 'gravata', J0, N, [(q, dict(x=0, y=2, sx=.9, sy=.8), None)], 'J_pl')
K('J_mesa', 'mesa_chefe', J0, N, [(q, dict(x=520, y=496, sx=.9, sy=.9), None)])
K('J_cracha', 'crachadr', J0, N, [(q, dict(x=300, y=478, sx=1.05, sy=1.05, r=-2), None)])
K('J_pilha', 'pilha', J0, N, [(q, dict(x=405, y=498, sx=.62, sy=.62), None)]); K('J_folha', 'folha_mesa', J0, N, [(q, dict(x=740, y=522, sx=.95, sy=.95), None)])
import importlib.util
def ponta(a0, a1, L, n=11):     # onde termina a fronde (mesma conta de pecas.py)
    x = y = 0
    for i in range(1, n+1): a = math.radians(a0 + (a1-a0)*i/n); x += L/n*math.sin(a); y -= L/n*math.cos(a)
    return x, y
px, py = ponta(-70, -112, 290); ALTO, CHAO = 2, 36
def bra(q0, q1, *ks): return ks
br = [(q, dict(x=566, y=318, sx=-.86, sy=.86, r=ALTO), None)]
for t in CARIMBA: br += [(t-5, {}, 'QuadOut'), (t-3, dict(r=ALTO-10), 'QuadIn'), (t, dict(r=CHAO), None), (t+3, {}, 'QuadOut'), (t+8, dict(r=ALTO), None)]
br[-1] = (br[-1][0], dict(r=ALTO), 'SineInOut'); br.append((q+48, dict(r=CHAO), None))
K('J_braco', 'folha_braco', J0, N, br)
K('J_carimbo', 'carimbinho', J0, N, [(a, dict(**(dict(x=px, y=py+30, sx=-1.1, sy=1.1) if a == q else {}), r=d['r']) if 'r' in d else {}, k) for a, d, k in br], 'J_braco')
gs = .72; gx, gy = 1120, 690
anda = [(q, dict(x=1420, y=gy, sx=gs, sy=gs, r=0), 'QuadInOut'), (q+4, dict(x=1340, y=gy-10, r=-3), 'QuadInOut'), (q+8, dict(x=1260, y=gy, r=2), 'QuadInOut'), (q+12, dict(x=1185, y=gy-10, r=-3), 'QuadInOut'), (q+16, dict(x=gx, y=gy, r=0), None)]
K('J_g_pernas', 'g_pernas', J0, N, anda)
K('J_g', 'g_corpo_s', J0, N, anda + [(VIU, dict(sy=gs*1.03), 'QuadOut'), (VIU+5, dict(sy=gs), None), (q+36, {}, 'SineInOut'), (q+50, dict(sy=gs*.96), None)]); G = 'J_g'
K('J_faixa', 'faixa_heroi', J0, N, [(q, {}, None)], G); K('J_g_bD', 'g_braco', J0, N, [(q, rel((172, 436), g0), None)], G); K('J_g_bE', 'g_braco', J0, N, [(q, dict(x=208, y=-284, sx=-1), None)], G)
K('J_g_cab', 'g_cab', J0, N, [(q, dict(**rel(gc, g0), r=4), 'SineInOut'), (q+8, dict(r=-3), 'SineInOut'), (q+16, dict(r=3), None), (VIU, dict(r=-6), 'QuadOut'), (VIU+5, dict(r=-3), None), (q+36, {}, 'SineInOut'), (q+50, dict(r=-8), None)], G); GH = 'J_g_cab'
K('J_g_olhos', 'ge_fechado', J0, N, [(q, dict(x=-2, y=-180), None), (VIU-4, dict(sym='ge_susto', sx=.95, sy=.95), None), (q+42, dict(sym='g_olhos_marejados', sx=1, sy=1), None)], GH)
K('J_g_sobr', 'g_sobrancelhas_choro', J0, N, [(q, dict(x=-2, y=-232), None), (VIU-4, dict(y=-246), None), (q+42, dict(y=-222), None)], GH)
K('J_g_boca', 'ge_sorriso', J0, N, [(q, dict(x=0, y=-34), None), (VIU, dict(sx=.5, sy=.8), None), (q+34, dict(sym='g_boca_tremida', sx=1, sy=1), None)], GH)
K('J_g_bigode', 'g_bigode', J0, N, [(q, rel((381, 310), gc), None)], GH); K('J_g_nariz', 'g_nariz', J0, N, [(q, rel((380, 240), gc), None)], GH); K('J_broto', 'folhinha', J0, N, [(q, dict(x=36, y=-316, sx=1.25, sy=1.25, r=0), None), (q+36, {}, 'SineInOut'), (q+50, dict(r=48), None)], GH)
legenda('J_leg1', 'leg_seg', q+1, N); legenda('J_leg2', 'leg_bem', q+46, N, x=520, y=650, de=800)

# ------------------------------------------------ camera
c.camera([(0, 100, 0, 0), (B0+25, 103, 0, 7), (B0+27, 102, 0, -4), (B0+29, 100, 0, 0), (F0, 100, 0, 0)] + [(F0 + i*6, 100 + 7*u, 0, -12*u) for i, u in ((i, i/12) for i in range(1, 13))]
    + [(G0, 100, 0, 0), (BATE, 102, 0, 6), (BATE+2, 101, 0, -3), (BATE+4, 100, 0, 0)] + [(CARIMBA[1], 101, 0, 4), (CARIMBA[1]+2, 100, 0, 0)])
for n in FIXAS: c.a('layer.set_attached', layer=c.cam[n], attached=True)
print('camadas', len(c.cam), 'chaves', c.chaves)
c.salva()
