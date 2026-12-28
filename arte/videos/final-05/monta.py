#!/usr/bin/env python3
"""Monta o final 5, Sem RH (a encomenda cravejada), no AniCraft. 1280x720, 24 quadros/s, 718 quadros (29,9 s), sem som.
Rode por refaz.sh. O resultado editavel e final-05.anicraft; mexer no tempo = mudar os numeros abaixo (e os de som.py)."""
import math, os, random, sys, tempfile
AQUI = os.path.dirname(os.path.abspath(__file__)); ARTE = os.path.dirname(os.path.dirname(AQUI))
sys.path.insert(0, ARTE + '/ferramentas')
from anicraft import Cena
from partes import recorta
# A novela, B telefonema, C plantao, D porta, E foto, F cara do chefe, G luto, H sentenca, I traido, J episodio 9.412
N = 718; A0, B0, C0, D0, E0, F0, G0, H0, I0, J0 = 0, 78, 148, 196, 264, 330, 420, 484, 538, 622
c = Cena(AQUI + '/final-05.anicraft', 1280, 720, 24, N)
P = AQUI + '/pecas/'; P7 = ARTE + '/videos/final-07/pecas/'; T = tempfile.mkdtemp() + '/'
for n in 'visor_05 cena_giz tarja_some tarja_luto cen_novela cen_porta porta_frente cen_luto'.split(): c.lib(n, P + n + '.svg')
for n in 'cursor carimbo circulo holofote fumaca impacto'.split(): c.lib(n, P7 + n + '.svg')
for n in 'ala plantao mesa_escura sala_chefe'.split(): c.lib(n, f'{ARTE}/cenario/{n}.svg')
c.lib('foto1', AQUI + '/foto1-ruim.jpg')
TZ, TX, GE = (ARTE + '/personagens/toezim.svg', P7 + 'toezim_extras.svg', ARTE + '/personagens/seu-geraldao.svg')
GX, C7, EX = P7 + 'geraldao_extras.svg', P7 + 'conta_extras.svg', P + 'extras.svg'
def parte(nome, arq, grupos, pivo, sem=()):
    recorta(arq, grupos, pivo, T + nome + '.svg', sem); c.lib(nome, T + nome + '.svg')
for n in 'tz_ante tz_bracinho ge_boca_o ge_susto lingua'.split(): parte(n, C7, [n], (0, 0))
for n in '''leg_porta leg_caixa leg_uai leg_traido leg_ep leg_atriz brilho cabinho mo_corpo mo_olhos mo_susto mo_triste mo_o mo_braco puf sobrou qi_corpo qi_olhos qi_olhos_d qi_choro qi_boca qi_chora qi_braco lenco
couve chuchu jilo coracao logo_novela parte2 balao fone guarda1 guarda2 gu_perna ariete quepe cao_perna cao_corpo cao_cab cao_choro cao_feliz cao_lingua aponta_noite aponta_azul pata ge_cheia ge_sorriso ge_fecha dente melado farelo
bandeira retrato mics sentenca colher mg_corpo mg_gola ge_tedio placar0 placar1 placar2 trofeu lagrima'''.split(): parte(n, EX, [n], (0, 0))
cab, t0 = (312, 390), (308, 700)
parte('tz_pernas', TZ, ['pernas'], t0); parte('tz_corpo', TZ, ['corpo'], t0); parte('tz_album', TZ, ['braco_D'], (250, 500))
parte('tz_cabeca', TZ, ['cabeca'], cab, ['bone', 'olhos', 'sobrancelhas', 'boca']); parte('tz_bone', TZ, ['bone'], (312, 180))
parte('tz_olhos', TZ, ['olhos', 'sobrancelhas'], (314, 230)); parte('tz_boca', TZ, ['boca'], (314, 350))
gc, g0 = (382, 380), (380, 720); ROSTO = ['boca', 'olhos', 'sobrancelhas', 'bigode', 'nariz', 'suor']
parte('g_corpo', GE, ['corpo'], g0); parte('g_pernas', GE, ['pernas'], g0); parte('g_braco', GE, ['braco_D'], (172, 436)); parte('g_cab', GE, ['cabeca'], gc, ROSTO)
parte('g_nariz', GE, ['nariz'], (380, 240)); parte('g_olhos', GE, ['olhos'], (380, 200)); parte('g_sobr', GE, ['sobrancelhas'], (380, 160)); parte('g_boca', GE, ['boca'], (382, 340)); parte('g_bigode', GE, ['bigode'], (381, 310))
for k, p in dict(olhos_marejados=(380, 200), olhos_nervosos=(380, 200), pupilas=(380, 200), sobrancelhas_choro=(380, 160), boca_tremida=(382, 340), gota=(250, 116)).items(): parte('g_' + k, GX, [k], p)

def K(nome, sym, ini, fim, chaves, pai=None):
    q = [k[0] for k in chaves]
    if q[0] != ini or q != sorted(set(q)) or q[-1] >= fim or fim > N: raise SystemExit(f'{nome}: chaves {q} nao cabem em {ini}..{fim-1}')
    return c.camada(nome, sym, ini, fim, chaves, pai)
def rel(p, pai): return dict(x=p[0] - pai[0], y=p[1] - pai[1])
FIXAS = []
def legenda(nome, sym, ini, fim, x=640, y=62, de=-70): K(nome, sym, ini, fim, [(ini, dict(x=x, y=de), 'BackOut'), (ini+6, dict(y=y), None)]); FIXAS.append(nome)
def tarja(nome, sym, ini, fim): K(nome, sym, ini, fim, [(ini, dict(x=640, y=860), 'BackOut'), (ini+9, dict(y=612), None)]); FIXAS.append(nome)
def vai(ini, fim, passo, a, b, k='x', curva='SineInOut'): return [(q, {k: (a, b)[i % 2]}, curva) for i, q in enumerate(range(ini, fim, passo))]
def braco_tz(nome, ini, fim, poses, pai):       # (ombro, cotovelo); 0 = pendurado, negativo = para a direita e para cima
    K(nome, 'tz_bracinho', ini, fim, [(q, dict(x=76, y=-188, r=p[0]), 'QuadInOut' if i < len(poses)-1 else None) for i, (q, p) in enumerate(poses)], pai)
    K(nome + '_ante', 'tz_ante', ini, fim, [(q, dict(x=0, y=125, r=p[1]), 'QuadInOut' if i < len(poses)-1 else None) for i, (q, p) in enumerate(poses)], nome)
def toezim(p, ini, fim, x, y, s, corpo, cabeca, olhos, boca):
    K(p + 'pernas', 'tz_pernas', ini, fim, [(ini, dict(x=x, y=y, sx=s, sy=s), None)])
    K(p + 'corpo', 'tz_corpo', ini, fim, [(ini, dict(x=x, y=y, sx=s, sy=s), 'SineInOut')] + corpo)
    K(p + 'album', 'tz_album', ini, fim, [(ini, rel((250, 500), t0), None)], p + 'corpo')
    K(p + 'cab', 'tz_cabeca', ini, fim, [(ini, dict(**rel(cab, t0), r=cabeca[0]), 'SineInOut')] + cabeca[1:], p + 'corpo')
    K(p + 'boca', 'tz_boca', ini, fim, [(ini, dict(**rel((314, 350), cab), sx=.7, sy=.5), None)] + boca, p + 'cab')
    K(p + 'olhos', 'tz_olhos', ini, fim, [(ini, rel((314, 230), cab), None)] + olhos, p + 'cab'); K(p + 'bone', 'tz_bone', ini, fim, [(ini, dict(x=0, y=-210), None)], p + 'cab')
def chefe(p, ini, fim, x, y, s, olhos, sobr, boca, raiz=(), cabeca=(), bigode=(), pup=None, morango=False, r0=0):
    """o chefe inteiro; olhos, sobr e boca: (peca, dy, chaves). morango=True veste a fantasia"""
    corpo, alto = ('mg_corpo', -346) if morango else ('g_corpo', -340)
    if not morango: K(p + 'pernas', 'g_pernas', ini, fim, [(ini, dict(x=x, y=y, sx=s, sy=s), None)])
    G = p + 'corpo'; K(G, corpo, ini, fim, [(ini, dict(x=x, y=y, sx=s, sy=s), 'SineInOut' if raiz else None)] + list(raiz))
    if not morango: K(p + 'bD', 'g_braco', ini, fim, [(ini, rel((172, 436), g0), None)], G); K(p + 'bE', 'g_braco', ini, fim, [(ini, dict(x=208, y=-284, sx=-1), None)], G)
    H = p + 'cab'; K(H, 'g_cab', ini, fim, [(ini, dict(x=2, y=alto, r=r0), 'SineInOut' if cabeca else None)] + list(cabeca), G)
    K(p + 'olhos', olhos[0], ini, fim, [(ini, dict(x=-2, y=-180), None)] + list(olhos[1:]), H)
    if pup: K(p + 'pup', 'g_pupilas', pup[0][0], fim, pup, H)
    K(p + 'sobr', sobr[0], ini, fim, [(ini, dict(x=-2, y=sobr[1]), None)] + list(sobr[2:]), H)
    K(p + 'boca', boca[0], ini, fim, [(ini, dict(x=0, y=boca[1]), None)] + list(boca[2:]), H)
    K(p + 'bigode', 'g_bigode', ini, fim, [(ini, rel((381, 310), gc), None)] + list(bigode), H); K(p + 'nariz', 'g_nariz', ini, fim, [(ini, rel((380, 240), gc), None)], H)
    if morango: K(p + 'gola', 'mg_gola', ini, fim, [(ini, dict(x=0, y=-304), None)], G); K(p + 'cabinho', 'cabinho', ini, fim, [(ini, dict(x=0, y=-308, sx=1.35, sy=1.25), None)], H)
    return H
def quiabo(p, ini, fim, x, y, s, olhos, boca, raiz=(), sx=1):
    K(p, 'qi_corpo', ini, fim, [(ini, dict(x=x, y=y, sx=s*sx, sy=s, r=0), 'SineInOut')] + list(raiz))
    K(p + '_olhos', olhos[0], ini, fim, [(ini, {}, None)] + list(olhos[1:]), p); K(p + '_boca', boca[0], ini, fim, [(ini, {}, None)] + list(boca[1:]), p)
def pula_dentro(ini, x, y, s, de): return [(ini, dict(x=x + de, y=y, sx=s, sy=s, r=0), 'BackOut'), (ini+7, dict(x=x), 'SineInOut')]
def coracoes(p, ini, x, y, n=3, passo=5):
    for i in range(n): K(f'{p}{i}', 'coracao', ini+i*passo, ini+i*passo+16, [(ini+i*passo, dict(x=x+(0, 34, -30)[i % 3], y=y, sx=.2, sy=.2), 'BackOut'), (ini+i*passo+5, dict(sx=.95, sy=.95, r=(-10, 12, -6)[i % 3]), 'Linear'), (ini+i*passo+15, dict(y=y-90, a=0), None)])

# ------------------------------------------------ A: a novela. Traida em plena varanda, ela some
COUVE, PUF = A0 + 14, A0 + 42
K('A_fundo', 'cen_novela', A0, B0, [(0, dict(x=640, y=360), None)])
quiabo('A_qi', A0, B0, 900, 620, .98, ['qi_olhos', (COUVE, dict(sym='qi_olhos_d'), None), (PUF+2, dict(sym='qi_olhos'), None)], ['qi_boca'],
    [(COUVE-2, dict(r=0), 'QuadOut'), (COUVE+6, dict(r=6), 'SineInOut'), (COUVE+18, dict(r=3), 'SineInOut'), (PUF, dict(r=6), 'QuadOut'), (PUF+5, dict(r=-3), None)])
K('A_couve', 'couve', COUVE, B0, pula_dentro(COUVE, 1080, 640, 1, 330) + [(COUVE+14, dict(r=-9), 'SineInOut'), (COUVE+24, dict(r=-4), 'SineInOut'), (PUF, dict(r=-9), 'QuadOut'), (PUF+5, dict(r=2), None)])
coracoes('A_cor', COUVE+7, 990, 262)
mx, my, ms = 400, 610, 1.36
K('A_mo', 'mo_corpo', A0, PUF+3, [(0, dict(x=mx, y=my, sx=ms, sy=ms, r=-3), 'SineInOut'), (10, dict(r=3), 'SineInOut'), (COUVE+4, dict(r=-2), 'QuadOut'), (COUVE+9, dict(r=5, sy=ms*1.06), 'QuadInOut'), (COUVE+13, dict(sy=ms), 'SineInOut'), (PUF-6, dict(r=0), 'QuadIn'), (PUF+2, dict(sx=ms*.8, sy=ms*.8), None)])
K('A_mo_olhos', 'mo_olhos', A0, PUF+3, [(0, {}, None), (COUVE+6, dict(sym='mo_susto'), None), (COUVE+20, dict(sym='mo_olhos'), None)], 'A_mo')
K('A_mo_boca', 'mo_triste', A0, PUF+3, [(0, {}, None), (COUVE+6, dict(sym='mo_o'), None), (COUVE+20, dict(sym='mo_triste'), None)] + vai(COUVE+22, PUF, 2, 2, -2, 'x', None), 'A_mo')
K('A_mo_br', 'mo_braco', A0, PUF+3, [(0, dict(x=-120, y=-150, r=30), 'SineInOut'), (COUVE+6, {}, 'BackOut'), (COUVE+12, dict(r=60), None)], 'A_mo')
K('A_mo_br2', 'mo_braco', A0, PUF+3, [(0, dict(x=120, y=-150, sx=-1, r=-150), 'QuadInOut'), (COUVE+6, {}, 'BackOut'), (COUVE+12, dict(r=-24), None)], 'A_mo')
for i, (q, x) in enumerate(((2, -66), (9, 66), (COUVE+20, -66), (COUVE+22, 66))): K(f'A_lag{i}', 'lagrima', q, min(q+13, PUF+1), [(q, dict(x=x, y=-140, sx=.3, sy=.3), 'BackOut'), (q+4, dict(sx=.7, sy=.7), 'QuadIn'), (min(q+12, PUF), dict(y=-20), None)], 'A_mo')
K('A_sobrou', 'sobrou', PUF+2, B0, [(PUF+2, dict(x=mx, y=my, sx=ms, sy=ms), None)])
K('A_puf', 'puf', PUF-2, PUF+15, [(PUF-2, dict(x=mx, y=my-190, sx=.3, sy=.3), 'BackOut'), (PUF+4, dict(sx=1.6, sy=1.6, r=8), 'QuadIn'), (PUF+14, dict(sx=2, sy=1.9, r=20, a=0), None)])
K('A_logo', 'logo_novela', A0, B0, [(0, dict(x=250, y=92, sx=.8, sy=.8, r=-2), None)]); FIXAS.append('A_logo')
K('A_parte2', 'parte2', PUF+10, B0, [(PUF+10, dict(x=672, y=96, sx=.2, sy=.2), 'BackOut'), (PUF+17, dict(sx=.8, sy=.8), 'SineInOut'), (PUF+26, dict(sx=.84, sy=.84), 'SineInOut'), (B0-1, dict(sx=.8, sy=.8), None)]); FIXAS.append('A_parte2')

# ------------------------------------------------ B: o telefonema. O chefe ouve a palavra recheio
q = B0; RECH = B0 + 40
K('B_ala', 'ala', B0, C0, [(q, dict(x=640, y=360), None)])
chefe('B_g_', B0, C0, 1010, 690, .68, ['g_olhos_nervosos'], ['g_sobr', -220, (RECH, dict(sym='g_sobrancelhas_choro', y=-244), 'QuadOut'), (RECH+5, dict(y=-236), None)], ['g_boca', -40, (RECH, dict(sym='ge_boca_o', sx=.8, sy=.6), None), (RECH+10, dict(sym='ge_sorriso', sx=.9, sy=.9, y=-36), None)],
    raiz=[(RECH-2, dict(sy=.665), 'QuadOut'), (RECH+4, dict(sy=.7), 'SineInOut'), (RECH+10, dict(sy=.68), None)], cabeca=[(q+14, dict(r=-7), 'SineInOut'), (RECH-3, dict(r=-9), 'QuadOut'), (RECH+4, dict(r=2), 'SineInOut'), (RECH+14, dict(r=-7), None)], pup=[(q, dict(x=12, y=-180), None), (q+10, {}, 'QuadInOut'), (q+14, dict(x=-18), None), (RECH, dict(sx=1.25, sy=1.25), None)])
K('B_g_ling', 'lingua', RECH+12, C0, [(RECH+12, dict(x=24, y=-22, sx=.1, sy=.7, r=12), 'QuadOut'), (RECH+17, dict(sx=.8), 'SineInOut'), (RECH+22, dict(r=-14), 'SineInOut'), (C0-2, dict(r=8), None)], 'B_g_cab')
fala = list(range(q+4, q+56, 4))
toezim('B_tz_', B0, C0, 330, 545, .74, [(q+16, dict(sy=.75), 'SineInOut'), (q+34, dict(sy=.735), 'SineInOut'), (q+52, dict(sy=.745), None)], [4, (q+14, dict(r=9), 'SineInOut'), (q+30, dict(r=5), 'SineInOut'), (q+48, dict(r=10), None)],
    [(q+58, dict(sx=1.12, sy=1.15), None)], [(k, dict(sx=(.75, .55)[i % 2], sy=(.75, .35)[i % 2]), None) for i, k in enumerate(fala)] + [(q+58, dict(sx=.5, sy=.4), None)])
braco_tz('B_tz_br', B0, C0, [(q, (-48, -112)), (q+30, (-52, -108)), (q+60, (-47, -113))], 'B_tz_corpo')
K('B_fone', 'fone', B0, C0, [(q, dict(x=2, y=128, r=168, sx=1.15, sy=1.15), None)], 'B_tz_br_ante')
K('B_balao', 'balao', q+2, C0, [(q+2, dict(x=800, y=126, sx=.2, sy=.2), 'BackOut'), (q+8, dict(sx=.98, sy=.98), None)])
K('B_visor', 'visor_05', B0, C0, [(q, dict(x=640, y=360), None)]); FIXAS.append('B_visor')

# ------------------------------------------------ C: plantao (mesmos tempos do final 7)
q = C0
K('C_estudio', 'plantao', C0, D0, [(q, dict(x=640, y=360, sx=1.05, sy=1.05), None)])
K('C_cena', 'cena_giz', C0, D0, [(q, dict(x=436, y=268, sx=.9, sy=.9, r=-1), 'Linear'), (D0-1, dict(sx=.97, sy=.97), None)])
chefe('C_g_', C0, D0, 1030, 760, .84, ['g_olhos_nervosos'], ['g_sobrancelhas_choro', -220], ['g_boca_tremida', -34] + vai(q+3, D0, 3, 2, -2, 'x', None), raiz=vai(q+8, D0, 8, .85, .84, 'sy'), cabeca=vai(q+6, D0, 12, -2, 2, 'r'),
    pup=[(q, dict(x=-16, y=-180), None), (q+12, {}, 'QuadInOut'), (q+16, dict(x=13), None), (q+26, dict(sx=.8, sy=.8), 'QuadInOut'), (q+30, dict(x=-17), None), (q+40, {}, 'QuadInOut'), (q+44, dict(x=8), None)])
for i, (k, x, y) in enumerate([(0, -120, -250), (12, 128, -260), (24, -132, -230), (30, 118, -240)]): K(f'C_suor{i}', 'g_gota', q+k, q+k+18, [(q+k, dict(x=x, y=y, sx=.2, sy=.2), 'BackOut'), (q+k+5, dict(sx=.9, sy=.9), 'QuadIn'), (q+k+17, dict(y=y+190, sx=.8, sy=1.1), None)], 'C_g_cab')
K('C_holofote', 'holofote', C0, D0, [(q, dict(x=560, y=-60, r=34), 'SineInOut'), (q+26, dict(r=-34), 'SineInOut'), (D0-1, dict(r=20), None)])
K('C_carimbo', 'carimbo', q+20, D0, [(q+20, dict(x=430, y=162, sx=2.3, sy=2.3, r=-3, a=0), 'QuadIn'), (q+25, dict(sx=.98, sy=.98, r=-13, a=100), 'QuadOut'), (q+28, dict(sx=1.12, sy=1.12, r=-11), 'QuadInOut'), (q+31, dict(sx=1.06, sy=1.06, r=-12), None)])
tarja('C_tarja', 'tarja_some', C0, D0)

# ------------------------------------------------ D: arrombam a porta aberta
q = D0; BATE = D0 + 21
K('D_fundo', 'cen_porta', D0, E0, [(q, dict(x=640, y=360), None)])
def corre(q0, q1, x0, x1, y, alto, passo=3): return [(k, dict(x=x0+(x1-x0)*(k-q0)/(q1-q0), y=y-(0, alto)[i % 2]), 'Linear') for i, k in enumerate(list(range(q0, q1, passo)) + [q1])]
def anda_perna(ini, fim, passo, r, lado): return [(k, dict(r=(r, -r)[(i+lado) % 2]), 'SineInOut') for i, k in enumerate(range(ini, fim, passo))]
for i, (dx, sym) in enumerate(((-230, 'guarda1'), (40, 'guarda2'))):
    n = f'D_gu{i}'; ch = corre(q, BATE, -260+dx, 1130+dx, 600, 14); ch[0][1].update(sx=1.12, sy=1.12)
    K(n, sym, D0, BATE+1, ch)
    for l, x in ((0, -26), (1, 26)): K(f'{n}_p{l}', 'gu_perna', D0, BATE+1, [(k, dict(x=x, y=2, r=d['r']), cv) for k, d, cv in anda_perna(D0, BATE, 3, 38, l)], n)
ch = corre(q, BATE, -300, 1090, 524, 10); ch[0][1].update(sx=1.05, sy=1.05); K('D_ariete', 'ariete', D0, BATE+1, ch)
K('D_frente', 'porta_frente', D0, E0, [(q, dict(x=640, y=360), None)])
K('D_puf', 'puf', BATE, BATE+20, [(BATE, dict(x=826, y=420, sx=.3, sy=.3), 'BackOut'), (BATE+5, dict(sx=1.15, sy=1.15, r=10), 'QuadIn'), (BATE+19, dict(y=360, sx=1.5, sy=1.4, r=24, a=0), None)])
K('D_quepe', 'quepe', BATE+1, E0, [(BATE+1, dict(x=826, y=420, r=0), 'QuadOut'), (BATE+8, dict(x=720, y=250, r=-200), 'QuadIn'), (BATE+16, dict(x=590, y=640, r=-360), 'QuadOut'), (BATE+20, dict(x=560, y=612, r=-374), 'QuadIn'), (BATE+24, dict(x=540, y=640, r=-360), None)])
CHEGA = BATE + 30; ch = corre(BATE+4, CHEGA, -200, 330, 612, 8, 4); ch[0][1].update(sx=1.15, sy=1.15); ch[-1] = (CHEGA, dict(x=330, y=612), None)
K('D_cao', 'cao_corpo', BATE+4, E0, ch)
for i, (x, l) in enumerate(((-78, 0), (-44, 1), (46, 1), (80, 0))): K(f'D_cao_p{i}', 'cao_perna', BATE+4, E0, [(k, dict(x=x, y=4, r=d['r']), cv) for k, d, cv in anda_perna(BATE+4, CHEGA, 4, 26, l)] + [(CHEGA+1, dict(r=0), None)], 'D_cao')
K('D_cao_cab', 'cao_cab', BATE+4, E0, [(BATE+4, dict(x=104, y=-78, r=0), 'SineInOut'), (BATE+12, dict(r=5), 'SineInOut'), (BATE+20, dict(r=-2), 'SineInOut'), (CHEGA, dict(r=0), 'QuadInOut'), (CHEGA+6, dict(r=-24), None)], 'D_cao')
legenda('D_leg', 'leg_porta', D0+2, E0)

# ------------------------------------------------ E: a foto pessima. A caixa; e, ao fundo, quem mastiga
q = E0; PAN, ROLA = E0 + 34, E0 + 46
K('E_foto', 'foto1', E0, F0, [(q, dict(x=880, y=250, sx=1.42, sy=1.42), None), (PAN, {}, 'QuadInOut'), (PAN+9, dict(x=412, y=478, sx=1.36, sy=1.36), None)])
K('E_circ', 'circulo', ROLA-3, F0, [(ROLA-3, dict(x=952, y=424, sx=2.6, sy=2.6, r=-20), 'QuadIn'), (ROLA+1, dict(sx=1.6, sy=1.5, r=4), 'BackOut'), (ROLA+5, dict(sx=1.7, sy=1.58, r=3), None)])
legenda('E_leg', 'leg_caixa', E0, F0)

# ------------------------------------------------ F: a cara do chefe. Boca cheia, cabinho verde, todo mundo apontando
q = F0; DEDO, ENGOLE, FALA, PLIM = F0 + 10, F0 + 28, F0 + 38, F0 + 72
K('F_sala', 'ala', F0, G0, [(q, dict(x=700, y=420, sx=1.5, sy=1.5), None)])
mast = [(q+3*i, dict(sx=(1.22, 1.32)[i % 2], sy=(1.26, 1.12)[i % 2], x=(-5, 5)[i % 2]), 'SineInOut') for i in range(1, 5)]
ff = [FALA + 3*i for i in range(9)]
chefe('F_g_', F0, G0, 640, 830, 1.06, ['ge_tedio', (DEDO+4, dict(sym='g_olhos_nervosos'), None)], ['g_sobr', -216, (DEDO+4, dict(sym='g_sobrancelhas_choro', y=-246), 'QuadOut'), (DEDO+9, dict(y=-236), None)],
    ['ge_cheia', -48, (q+1, dict(sx=1.32, sy=1.12), 'SineInOut')] + mast[:3] + [(DEDO+4, dict(x=0, sx=1.28, sy=1.2), None), (ENGOLE-3, {}, 'QuadIn'), (ENGOLE+1, dict(sym='ge_fecha', sx=1, sy=1, y=-34), None)] + [(k, dict(sym=('ge_boca_o', 'g_boca')[i % 2], sx=(.75, .95)[i % 2], sy=(.6, .8)[i % 2], y=(-32, -40)[i % 2]), None) for i, k in enumerate(ff)] + [(ff[-1]+3, dict(sym='ge_fecha', sx=1, sy=1, y=-34), None), (PLIM-3, dict(sym='ge_sorriso', y=-34), None)],
    raiz=[(ENGOLE-3, dict(sy=1.04), 'QuadOut'), (ENGOLE+2, dict(sy=1.08), 'QuadInOut'), (ENGOLE+7, dict(sy=1.06), None)], cabeca=[(q+5, dict(r=-2), 'SineInOut'), (DEDO, dict(r=2), 'QuadOut'), (DEDO+4, dict(r=0), None), (ENGOLE-3, dict(y=-340), 'QuadOut'), (ENGOLE+1, dict(y=-352), 'QuadInOut'), (ENGOLE+6, dict(y=-338), None)] + [(k, dict(r=(-2, 2)[i % 2]), 'SineInOut') for i, k in enumerate(ff)] + [(ff[-1]+3, dict(r=0), None), (PLIM-3, {}, 'BackOut'), (PLIM+3, dict(r=5), None)],
    bigode=[(k, dict(r=(-2, 2)[i % 2]), None) for i, k in enumerate(ff)] + [(ff[-1]+3, dict(r=0), None)], pup=[(DEDO+4, dict(x=-20, y=-180), None), (DEDO+11, {}, 'QuadInOut'), (DEDO+14, dict(x=17), None), (FALA-2, dict(x=-2), None), (PLIM-10, dict(x=-18), None), (PLIM-6, dict(x=14), None), (PLIM-3, dict(x=-2), None)])
K('F_melado', 'melado', F0, G0, [(q, dict(x=-36, y=-56), None)], 'F_g_cab')
K('F_cabinho', 'cabinho', F0, G0, [(q, dict(x=0, y=-306, r=-6), 'SineInOut'), (DEDO, dict(r=4), 'SineInOut'), (DEDO+6, dict(r=-4), None), (ENGOLE, {}, 'BackOut'), (ENGOLE+7, dict(r=6), 'SineInOut'), (FALA+12, dict(r=-4), 'SineInOut'), (FALA+26, dict(r=5), None)], 'F_g_cab')
K('F_dente', 'dente', PLIM-3, G0, [(PLIM-3, dict(x=32, y=-36, sx=1.15, sy=1.15), None)], 'F_g_cab')
K('F_brilho', 'brilho', PLIM, G0, [(PLIM, dict(x=46, y=-48, sx=.1, sy=.1, r=0), 'BackOut'), (PLIM+5, dict(sx=1.5, sy=1.5, r=25), 'QuadInOut'), (PLIM+11, dict(sx=.7, sy=.7, r=45), None)], 'F_g_cab')
for i, (sym, lado, x, y, r) in enumerate((('aponta_noite', 1, 372, 250, 8), ('aponta_azul', -1, 912, 230, -10), ('pata', 1, 356, 470, -6), ('aponta_noite', -1, 930, 440, 4))):
    k = DEDO + 3*i; K(f'F_dedo{i}', sym, k, G0, [(k, dict(x=x - lado*420, y=y+30, sx=lado, sy=1, r=r), 'BackOut'), (k+6, dict(x=x, y=y), 'SineInOut'), (k+22, dict(x=x - lado*10), 'SineInOut'), (k+40, dict(x=x), None)])
for i in range(7): K(f'F_far{i}', 'farelo', FALA+2*i, FALA+2*i+13, [(FALA+2*i, dict(x=640+(-20, 24, 0)[i % 3], y=440, sx=1.3, sy=1.3), 'QuadOut'), (FALA+2*i+5, dict(x=640+(-120, 140, -60, 80)[i % 4], y=430, r=90), 'QuadIn'), (FALA+2*i+12, dict(x=640+(-170, 200, -90, 120)[i % 4], y=740, r=220), None)])
legenda('F_leg', 'leg_uai', FALA-2, G0, y=650, de=800)

# ------------------------------------------------ G: luto oficial. O quiabo da entrevista, abalado
q = G0; ESPIA = G0 + 36
K('G_fundo', 'cen_luto', G0, H0, [(q, dict(x=640, y=360), None)])
K('G_band', 'bandeira', G0, H0, [(q, dict(x=1122, y=130, sx=-1.05, sy=1.05), 'QuadOut'), (q+16, dict(y=250), 'SineInOut'), (q+30, dict(sx=-1), 'SineInOut'), (q+46, dict(sx=-1.06), None)])
K('G_retrato', 'retrato', G0, H0, [(q, dict(x=220, y=250, sx=.98, sy=.98, r=-1), None)])
quiabo('G_qi', G0, H0, 620, 640, 1.08, ['qi_choro', (ESPIA, dict(sym='qi_olhos_d'), None), (ESPIA+16, dict(sym='qi_choro'), None)], ['qi_chora', (ESPIA, dict(sym='qi_boca'), None), (ESPIA+16, dict(sym='qi_chora'), None)], [(k, dict(sy=(1.05, 1.08)[i % 2], r=(-3, 1)[i % 2]), 'SineInOut') for i, k in enumerate(range(q+5, ESPIA-2, 5))] + [(ESPIA, dict(sy=1.08, r=4), None), (ESPIA+14, {}, 'QuadInOut'), (ESPIA+18, dict(r=-3), 'SineInOut'), (H0-3, dict(r=1), None)])
K('G_couve', 'couve', G0, H0, [(q, dict(x=846, y=640, sx=1.05, sy=1.05, r=-6), 'SineInOut')] + vai(q+9, H0, 9, -2, -8, 'r'))
K('G_br', 'qi_braco', G0, H0, [(q, dict(x=-60, y=-190, sx=-1, r=140), 'SineInOut')] + vai(q+6, H0, 6, 130, 146, 'r'), 'G_qi')
K('G_lenco', 'lenco', G0, H0, [(q, dict(x=24, y=104, r=-120), None)], 'G_br')
for i, k in enumerate((q+3, q+11, q+19, q+27)): K(f'G_jorro{i}', 'lagrima', k, k+12, [(k, dict(x=(-60, 70)[i % 2], y=-280, sx=.4, sy=.4), 'QuadOut'), (k+4, dict(x=(-120, 130)[i % 2], y=-330, sx=.9, sy=.9), 'QuadIn'), (k+11, dict(x=(-170, 180)[i % 2], y=-60), None)], 'G_qi')
coracoes('G_cor', ESPIA+2, 750, 240, 2, 6)
K('G_mics', 'mics', G0, H0, [(q, dict(x=620, y=500, sx=1.1, sy=1.1), None)])
tarja('G_tarja', 'tarja_luto', G0, H0)

# ------------------------------------------------ H: a sentenca. O martelo e uma colher de pau
q = H0; TOC = (H0 + 8, H0 + 15)
K('H_mesa', 'mesa_escura', H0, I0, [(q, dict(x=640, y=360, sx=1.06, sy=1.06), None)])
K('H_papel', 'sentenca', H0, I0, [(q, dict(x=530, y=340, sx=1.12, sy=1.12, r=-2), None), (TOC[0], dict(y=334), None), (TOC[0]+2, dict(y=340), None), (TOC[1], dict(y=334), None), (TOC[1]+2, dict(y=340), None)])
K('H_colher', 'colher', H0, I0, [(q, dict(x=1280, y=566, sx=.8, sy=.8, r=72), 'QuadIn'), (TOC[0], dict(r=10), 'QuadOut'), (TOC[0]+4, dict(r=44), 'QuadIn'), (TOC[1], dict(r=10), 'QuadOut'), (TOC[1]+5, dict(r=16), None)])

# ------------------------------------------------ I: a pena. Traido a cada 90 segundos
q = I0; T1, T2, T3 = I0 + 6, I0 + 32, I0 + 58
K('I_fundo', 'cen_novela', I0, J0, [(q, dict(x=640, y=360), None)])
s = .76; H = chefe('I_g_', I0, J0, 350, 640, s, ['ge_tedio', (T1+4, dict(sym='ge_susto', sx=.95, sy=.95), None), (T1+18, dict(sym='ge_tedio', sx=1, sy=1), None)], ['g_sobr', -216, (T1+4, dict(sym='g_sobrancelhas_choro', y=-244), None), (T1+18, dict(sym='g_sobr', y=-216), None), (T2+6, dict(y=-226), None), (T2+16, dict(y=-216), None)],
    ['ge_fecha', -34, (T1+4, dict(sym='ge_boca_o', sx=.9, sy=.7), None), (T1+18, dict(sym='ge_fecha', sx=1, sy=1), None)],
    raiz=[(T1+2, dict(sy=s*.97), 'QuadOut'), (T1+7, dict(sy=s*1.04), 'SineInOut'), (T1+13, dict(sy=s), None), (T2+6, {}, 'SineInOut'), (T2+13, dict(sy=s*1.03), 'SineInOut'), (T2+22, dict(sy=s*.97), 'SineInOut'), (T3, dict(sy=s), None)],
    cabeca=[(T1+2, dict(r=0), 'QuadOut'), (T1+7, dict(r=7), 'SineInOut'), (T1+20, dict(r=0), None), (T2+6, {}, 'SineInOut'), (T2+13, dict(r=-4), 'SineInOut'), (T2+22, dict(r=5), 'SineInOut'), (T3+2, dict(r=0), None), (T3+8, {}, 'SineInOut'), (T3+18, dict(r=-6), None)], morango=True)
quiabo('I_qi', I0, J0, 800, 624, .94, ['qi_olhos_d'], ['qi_boca'], [(T1+4, dict(r=0), 'QuadOut'), (T1+10, dict(r=7), 'SineInOut'), (T2-4, dict(r=0), None), (T2+4, {}, 'QuadOut'), (T2+10, dict(r=7), 'SineInOut'), (T3-4, dict(r=0), None), (T3+4, {}, 'QuadOut'), (T3+10, dict(r=8), None)])
def amante(n, sym, t, x, y, s, fim, sai=True):
    K(n, sym, t, fim, pula_dentro(t, x, y, s, 420) + [(t+13, dict(r=-9), 'SineInOut'), (t+19, dict(r=-3), None)] + ([(fim-5, {}, 'QuadIn'), (fim-1, dict(x=x+440), None)] if sai else []))
amante('I_am1', 'couve', T1, 985, 640, .98, T2); amante('I_am2', 'chuchu', T2, 985, 640, 1.05, T3)
amante('I_am3', 'couve', T3, 1180, 612, .84, J0, False); amante('I_am4', 'chuchu', T3+3, 1080, 640, .84, J0, False); amante('I_am5', 'jilo', T3+6, 954, 652, .92, J0, False)
for i, t in enumerate((T1, T2, T3)): coracoes(f'I_cor{i}_', t+6, 890, 270, 3 if i < 2 else 2, 4)
for i, (a, b) in enumerate(((I0, T2), (T2, T3), (T3, J0))): K(f'I_plac{i}', f'placar{i}', a, b, [(a, dict(x=1130, y=190, sx=.86, sy=.86), None)] if not i else [(a, dict(x=1130, y=190, sx=.98, sy=.98), 'QuadOut'), (a+5, dict(sx=.86, sy=.86), None)]); FIXAS.append(f'I_plac{i}')
legenda('I_leg', 'leg_traido', I0, J0, x=820)

# ------------------------------------------------ J: episodio 9.412. Ele chora de verdade. E indicado a melhor atriz
q = J0; CHORA, IND, LAMBE = J0 + 12, J0 + 40, J0 + 54
K('J_fundo', 'cen_novela', J0, N, [(q, dict(x=560, y=430, sx=1.5, sy=1.5), None)])
chefe('J_g_', J0, N, 640, 900, 1.08, ['ge_tedio', (CHORA, dict(sym='g_olhos_marejados'), None), (LAMBE, dict(sym='ge_susto', sx=.95, sy=.95), None), (LAMBE+16, dict(sym='g_olhos_marejados', sx=1, sy=1), None)], ['g_sobr', -216, (CHORA, dict(sym='g_sobrancelhas_choro', y=-226), None), (LAMBE, dict(y=-246), None), (LAMBE+16, dict(y=-226), None)],
    ['ge_fecha', -34, (CHORA, dict(sym='g_boca_tremida'), None)] + vai(CHORA+3, LAMBE-2, 3, 3, -3, 'x', None) + [(LAMBE, dict(sym='ge_boca_o', x=0, sx=.6, sy=.5), None), (LAMBE+16, dict(sym='g_boca_tremida', sx=1, sy=1), None)],
    raiz=[(CHORA, dict(sy=1.08), 'SineInOut'), (CHORA+8, dict(sy=1.1), 'SineInOut'), (CHORA+15, dict(sy=1.08), None)], cabeca=[(CHORA-2, dict(r=0), 'SineInOut'), (CHORA+14, dict(r=-4), None), (LAMBE+2, {}, 'QuadOut'), (LAMBE+7, dict(r=6), 'SineInOut'), (LAMBE+18, dict(r=0), None)], morango=True)
for i, (k, x) in enumerate(((CHORA+6, -66), (CHORA+18, 62), (CHORA+28, -66))): K(f'J_lag{i}', 'lagrima', k, k+16, [(k, dict(x=x, y=-146, sx=.2, sy=.2), 'BackOut'), (k+5, dict(sx=1.1, sy=1.1), 'QuadIn'), (k+15, dict(x=x*1.5, y=-14), None)], 'J_g_cab')
K('J_cao', 'cao_feliz', LAMBE-8, N, [(LAMBE-8, dict(x=-160, y=520, sx=1.7, sy=1.7, r=0), 'QuadOut'), (LAMBE, dict(x=236, y=430, r=-8), 'SineInOut'), (LAMBE+4, dict(y=446, r=4), 'SineInOut'), (LAMBE+9, dict(y=390, r=-16), 'SineInOut'), (LAMBE+15, dict(x=214, y=440, r=0), None)])
K('J_ling', 'cao_lingua', LAMBE-1, N, [(LAMBE-1, dict(x=74, y=-4, sx=.2, sy=1, r=10), 'QuadOut'), (LAMBE+3, dict(sx=1.1, r=6), 'SineInOut'), (LAMBE+9, dict(r=-20), 'QuadIn'), (LAMBE+14, dict(sx=.45, r=24), None)], 'J_cao')
K('J_trofeu', 'trofeu', IND, N, [(IND, dict(x=1560, y=520, sx=1.12, sy=1.12, r=4), 'BackOut'), (IND+9, dict(x=1040, y=400, r=0), None)])
legenda('J_leg1', 'leg_ep', J0, N, y=56); legenda('J_leg2', 'leg_atriz', IND, N, y=652, de=800)

# ------------------------------------------------ camera
c.camera([(0, 100, 0, 0), (PUF, 102, 0, 6), (PUF+2, 101, 0, -4), (PUF+4, 100, 0, 0), (C0+25, 103, 0, 7), (C0+27, 102, 0, -4), (C0+29, 100, 0, 0), (BATE, 103, 0, 9), (BATE+2, 102, 0, -6), (BATE+4, 100, 0, 0), (F0, 100, 0, 0)]
    + [(F0+42 + i*3, 100 + 6*u, 0, -4*u) for i, u in ((i, i/9) for i in range(1, 10))] + [(G0, 100, 0, 0), (TOC[0], 102, 0, 6), (TOC[0]+2, 100, 0, 0), (TOC[1], 102, 0, 6), (TOC[1]+2, 100, 0, 0)])
for n in FIXAS: c.a('layer.set_attached', layer=c.cam[n], attached=True)
print('camadas', len(c.cam), 'chaves', c.chaves)
c.salva()
