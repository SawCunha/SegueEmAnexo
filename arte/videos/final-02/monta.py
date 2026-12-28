#!/usr/bin/env python3
"""Monta o final 2, Sem RH ("A planilha do Banco"), no AniCraft. 1280x720, 24 quadros/s, 720 quadros (30 s), sem som.
Rode por refaz.sh. O resultado editavel e final-02.anicraft; mexer no tempo = mudar os numeros abaixo (e os de som.py)."""
import math, os, random, sys, tempfile
AQUI = os.path.dirname(os.path.abspath(__file__)); ARTE = os.path.dirname(os.path.dirname(AQUI))
sys.path.insert(0, ARTE + '/ferramentas')
from anicraft import Cena
from partes import recorta
# A caixa vazio, B plantao, C o cerco, D foto, E plantao, F o banco enche, G o lastro, H a ultima sacola e a quebra, I a cara do chefe
N = 720; A0, B0, C0, D0, E0, F0, G0, H0, I0 = 0, 76, 122, 210, 262, 318, 420, 470, 606
c = Cena(AQUI + '/final-02.anicraft', 1280, 720, 24, N)
P = AQUI + '/pecas/'; P7, P3, P4, P5, P6 = (f'{ARTE}/videos/final-0{n}/pecas/' for n in (7, 3, 4, 5, 6)); T = tempfile.mkdtemp() + '/'
for n in 'cen_praca cen_noite cen_lastro cena_ilha cena_seguro tarja_conta tarja_seguro tarja_quebra'.split(): c.lib(n, P + n + '.svg')
for n in 'cursor carimbo circulo holofote fumaca impacto'.split(): c.lib(n, P7 + n + '.svg')
for n in 'plantao sala_chefe'.split(): c.lib(n, f'{ARTE}/cenario/{n}.svg')
c.lib('foto1', AQUI + '/foto1-ruim.jpg')
GE, GX, C7 = ARTE + '/personagens/seu-geraldao.svg', P7 + 'geraldao_extras.svg', P7 + 'conta_extras.svg'
def parte(nome, arq, grupos, pivo, sem=(), troca=()):
    recorta(arq, grupos, pivo, T + nome + '.svg', sem); s = open(T + nome + '.svg').read()
    for a, b in troca: s = s.replace(a, b)
    open(T + nome + '.svg', 'w').write(s); c.lib(nome, T + nome + '.svg')
for arq, ns in ((C7, 'ge_boca_o ge_susto'), (P3 + 'extras.svg', 'povo1 povo2'), (P4 + 'extras.svg', 'gb_sup gb_cot gb_punho gb_aberta brilho'), (P5 + 'extras.svg', 'guarda1 guarda2 gu_perna aponta_azul puf'), (P6 + 'extras.svg', 'ge_sorriso ge_fechado')):
    for n in ns.split(): parte(n, arq, [n], (0, 0))
for n in ('''vazio leg_pracinha leg_janeiro leg_lastro leg_12 tijolo banco_tn banco_fn meio_e meio_d lasca nota sacola_n sacola12 pomba pomba_z pomba_v poca cofre cofre_porta mari_a mari_b bal_uai fita selo
    heli helice rabeta vaca painel linha_e linha_d laje tijolao racha farelo ve_corpo ve_pe ve_cab ve_olhos ve_cima ve_pisca ve_boca ve_braco ploc tijolo_d''' + ''.join(f' banco_t{i} banco_f{i} linha{i} val{i}' for i in range(5)) + ''.join(f' sacola{i}' for i in range(4))).split(): parte(n, P + 'extras.svg', [n], (0, 0))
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

# ---- Seu Geraldao. Bracos: a mao vai a um ponto (coordenadas do desenho dele); mesma conta do final 4
L1, L2 = 118, 132; OMB = dict(D=(190, 442), E=(566, 442))
def junta(lado, alvo):
    dx, dy = alvo[0] - OMB[lado][0], alvo[1] - OMB[lado][1]; d = max(40, math.hypot(dx, dy)); est = max(1, d/(L1+L2-2)); d = min(d, L1+L2-2); s = 1 if lado == 'D' else -1
    fi = math.degrees(math.atan2(-dx, dy)); a = math.degrees(math.acos((L1*L1 + d*d - L2*L2)/(2*L1*d))); b = 180 - math.degrees(math.acos((L1*L1 + L2*L2 - d*d)/(2*L1*L2)))
    return fi + s*a, -s*b, est
def bracog(nome, lado, ini, fim, alvos, pai, mao='gb_punho'):
    ch = []; M = [(alvos[0][0], mao)] + [(a[0], a[2]) for a in alvos if len(a) > 2]
    for (q0, p0, *_), (q1, p1, *_) in zip(alvos, alvos[1:]):
        n = max(1, (q1-q0)//2) if p0 != p1 else 1
        for i in range(n): u = i/n; u = u*u*(3-2*u); ch.append((round(q0 + (q1-q0)*i/n), (p0[0]+(p1[0]-p0[0])*u, p0[1]+(p1[1]-p0[1])*u)))
    ch.append(alvos[-1][:2]); J = []; ant = None
    for q, p in ch:
        a, b, e = junta(lado, p)
        if ant is not None: a += 360*round((ant - a)/360)
        ant = a; J.append((q, a, b, e))
    cur = lambda q: 'Linear' if q != J[-1][0] else None
    K(nome, 'gb_sup', ini, fim, [(q, dict(**rel(OMB[lado], g0), sy=e, r=a), cur(q)) for q, a, b, e in J], pai)
    K(nome + '_eixo', 'gb_cot', ini, fim, [(q, dict(x=0, y=L1, r=b), cur(q)) for q, a, b, e in J], nome)
    K(nome + '_ante', mao, ini, fim, [(q, dict(sym=m) if q != ini else {}, None) for q, m in M], nome + '_eixo'); K(nome + '_cot', 'gb_cot', ini, fim, [(ini, dict(x=0, y=L1), None)], nome)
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

# ------------------------------------------------ A: o caixa esta zerado. Sai uma mariposa
ABRE = 11; FALA = 18
K('A_sala', 'sala_chefe', A0, B0, [(0, dict(x=640, y=360), None)])
K('A_cofre', 'cofre', A0, B0, [(0, dict(x=310, y=686), None), (ABRE, dict(sx=1.02, sy=.98), 'QuadOut'), (ABRE+5, dict(sx=1, sy=1), None)])
K('A_porta', 'cofre_porta', A0, B0, [(0, dict(x=-182, y=0), None), (ABRE, {}, 'QuadIn'), (ABRE+4, dict(sx=.06), 'Linear'), (ABRE+7, dict(sx=-.44), 'QuadOut'), (ABRE+11, dict(sx=-.3), 'SineInOut'), (ABRE+16, dict(sx=-.36), None)], 'A_cofre')
gs = .8; GXA = 960; H = chefe('A_g', A0, B0, GXA, 716, gs, corpo=vai(FALA+2, 60, 8, gs*1.014, gs, 'sy'),
    cabeca=[(ABRE+2, dict(r=-4), 'SineInOut'), (FALA, dict(r=2), 'SineInOut')] + [(q, dict(r=(3, -2)[i % 2]), 'SineInOut') for i, q in enumerate(range(FALA+5, 56, 6))] + [(66, dict(r=0), None)],
    olhos=('g_olhos', (58, dict(sym='g_olhos_nervosos'), None)), pup=[(58, dict(x=-10, y=-186), None), (64, dict(x=-2, y=-168, sx=.7), None)], sobr=('g_sobr', -220, (58, dict(sym='g_sobrancelhas_choro', y=-228), None)),
    boca=('g_boca', -40, *[(q, dict(sy=(.5, 1)[i % 2]), None) for i, q in enumerate(range(FALA+2, 52, 3))], (58, dict(sym='g_boca_tremida', sy=1, y=-34), None)))
voo = [(ABRE+4, 330, 540, .3), (20, 380, 440, .8), (27, 470, 400, .8), (34, 540, 460, .8), (41, 640, 420, .8), (47, 740, 330, .8), (53, 850, 300, .8), (58, GXA, 344, .5)]
K('A_mari', 'mari_a', ABRE+4, B0, sorted([(q, dict(x=x, y=y, sx=s, sy=s, r=(-14, 14)[i % 2]), 'SineInOut' if i < 7 else None) for i, (q, x, y, s) in enumerate(voo)] + [(60, dict(r=0), None), (66, dict(sym='mari_b'), None), (69, dict(sym='mari_a'), None)], key=lambda k: k[0]))
K('A_balao', 'bal_uai', FALA, B0, [(FALA, dict(x=590, y=160, sx=.2, sy=.2), 'BackOut'), (FALA+6, dict(sx=1, sy=1), None)])
K('A_cursor', 'cursor', A0, B0, [(0, dict(x=560, y=300, sx=1.15, sy=1.15), 'QuadInOut'), (ABRE-2, dict(x=440, y=520), None), (ABRE, dict(sx=1, sy=1), None), (ABRE+2, dict(sx=1.15, sy=1.15), 'QuadInOut'), (ABRE+10, dict(x=300, y=600), None)])

# ------------------------------------------------ B: plantao (mesmos tempos do final 7)
K('B_estudio', 'plantao', B0, C0, [(B0, dict(x=640, y=360, sx=1.05, sy=1.05), None)]); K('B_cena', 'cena_ilha', B0, C0, [(B0, dict(x=436, y=268, sx=.9, sy=.9, r=-1), 'Linear'), (C0-1, dict(sx=.97, sy=.97), None)])
gs = .84; H = chefe('B_g', B0, C0, 1030, 760, gs, corpo=vai(B0+8, C0, 8, gs*1.012, gs, 'sy'), cabeca=[(B0+k, dict(r=r), 'SineInOut') for k, r in ((6, -2), (18, 2), (30, -2), (42, 2))], olhos=('g_olhos_nervosos',),
    pup=[(B0, dict(x=-16, y=-180), None), (B0+12, {}, 'QuadInOut'), (B0+16, dict(x=13), None), (B0+26, dict(sx=.8, sy=.8), 'QuadInOut'), (B0+30, dict(x=-17), None), (B0+40, {}, 'QuadInOut'), (B0+44, dict(x=8), None)], sobr=('g_sobrancelhas_choro', -224), boca=('g_boca_tremida', -34, *vai(B0+3, C0, 3, 2, -2, 'x', None)))
suor('B_', H, ((B0, -120), (B0+12, 128), (B0+24, -132), (B0+34, 118)), C0)
K('B_holofote', 'holofote', B0, C0, [(B0, dict(x=560, y=-60, r=34), 'SineInOut'), (B0+26, dict(r=-34), 'SineInOut'), (C0-1, dict(r=20), None)])
K('B_carimbo', 'carimbo', B0+20, C0, [(B0+20, dict(x=430, y=162, sx=2.3, sy=2.3, r=-3, a=0), 'QuadIn'), (B0+25, dict(sx=.98, sy=.98, r=-13, a=100), 'QuadOut'), (B0+28, dict(sx=1.12, sy=1.12, r=-11), 'QuadInOut'), (B0+31, dict(sx=1.06, sy=1.06, r=-12), None)])
K('B_tarja', 'tarja_conta', B0, C0, [(B0, dict(x=640, y=860), 'BackOut'), (B0+9, dict(y=612), None)]); FIXAS.append('B_tarja')

# ------------------------------------------------ C: o cerco. O holofote acha a vaca, depois o banco
q = C0; VACA, SAI, LUZ = q+14, q+28, q+36; CHAO = 560
K('C_fundo', 'cen_noite', C0, D0, [(q, dict(x=640, y=CHAO), None)])
BX, BS = 540, .8
def banco_c(nome, s, ini, fim, kx=BX): K(nome, s, ini, fim, [(ini, dict(x=kx, y=CHAO+30, sx=BS, sy=BS), None)])
banco_c('C_btn', 'banco_tn', C0, LUZ); K('C_sac_n', 'sacola_n', C0, LUZ, [(q, dict(x=BX, y=CHAO+30-126*BS, sx=1.05, sy=1.05), None)]); banco_c('C_bfn', 'banco_fn', C0, LUZ)
K('C_poca_v', 'poca', VACA, SAI, [(VACA, dict(x=1010, y=CHAO+40, sx=.58, sy=.66), None)]); K('C_vaca', 'vaca', VACA, SAI, [(VACA, dict(x=960, y=CHAO+44, sx=.42, sy=.42), None), (VACA+7, dict(sy=.41), None), (VACA+10, dict(sy=.42), None)])
K('C_poca', 'poca', LUZ, D0, [(LUZ, dict(x=BX, y=CHAO+34, sx=.8, sy=.8), 'BackOut'), (LUZ+4, dict(sx=.92, sy=.92), None)])
banco_c('C_bt', 'banco_t0', LUZ, D0); K('C_sac', 'sacola0', LUZ, D0, [(LUZ, dict(x=BX, y=CHAO+30-126*BS, sx=1.05, sy=1.05), None)]); K('C_pomba', 'pomba_z', LUZ, D0, [(LUZ, dict(x=BX-6, y=CHAO-190, sx=.62, sy=.62), None), (LUZ+10, dict(sym='pomba'), None), (LUZ+24, dict(sx=-.62), None), (LUZ+34, dict(sx=.62), None), (LUZ+40, dict(sym='pomba_z'), None)])
banco_c('C_bf', 'banco_f0', LUZ, D0); K('C_tij', 'tijolo', LUZ, D0, [(LUZ, dict(x=BX+286*BS, y=CHAO+30, sx=BS, sy=BS), None)])
K('C_heli', 'heli', C0, D0, [(q, dict(x=1010, y=150, sx=.82, sy=.82, r=-4), 'SineInOut'), (VACA, dict(x=900, y=164, r=-7), 'SineInOut'), (SAI, dict(x=880, y=156), 'SineInOut'), (LUZ, dict(x=760, y=166, r=-5), 'SineInOut'), (LUZ+16, dict(y=154, r=-3), 'SineInOut'), (LUZ+32, dict(y=166), 'SineInOut'), (D0-1, dict(y=158), None)])
K('C_feixe', 'holofote', C0, D0, [(q, dict(x=0, y=70, r=-72, sx=1.1, sy=.9), 'QuadInOut'), (q+7, dict(r=-58), 'QuadInOut'), (VACA, dict(r=-8, sx=1.5, sy=.6), None), (SAI, {}, 'QuadInOut'), (LUZ, dict(r=36, sx=1.9, sy=.68), 'BackOut'), (LUZ+5, dict(r=34), None)], 'C_heli')
K('C_helice', 'helice', C0, D0, [(k, dict(x=0, y=-100, sx=(1, .35, -.8, .15)[i % 4]), None) for i, k in enumerate(range(q, D0, 2))], 'C_heli'); K('C_rabeta', 'rabeta', C0, D0, [(k, dict(x=252, y=-56, r=70*i), None) for i, k in enumerate(range(q, D0, 3))], 'C_heli')
for i, (x, s, l) in enumerate(((150, 'guarda1', 1), (1175, 'guarda2', -1))):
    n = f'C_gu{i}'; y = 660; K(n, s, C0, D0, [(q, dict(x=x - l*50, y=y+12, sx=1.05*l, sy=.95), 'SineInOut'), (q+12+i*3, dict(x=x, sy=1.02), 'SineInOut'), (LUZ-2, dict(y=y+12, sy=1), 'QuadOut'), (LUZ+4, dict(y=y-34, sy=1.1), 'QuadIn'), (LUZ+9, dict(y=y+12, sy=.94), 'QuadOut'), (LUZ+13, dict(sy=1.02), None)])
    for j in (-26, 26): K(f'{n}_p{j}', 'gu_perna', C0, D0, [(q, dict(x=j, y=2), None)], n)
K('C_fita', 'fita', C0, D0, [(q, dict(x=640, y=694, r=-1), 'SineInOut'), (q+40, dict(y=690, r=.6), 'SineInOut'), (D0-1, dict(y=695, r=-.6), None)])
legenda('C_leg', 'leg_pracinha', LUZ+2, D0, x=400)

# ------------------------------------------------ D: a foto pessima
K('D_foto', 'foto1', D0, E0, [(D0, dict(x=640, y=360, sx=1.02, sy=1.02), 'Linear'), (E0-1, dict(sx=1.07, sy=1.07), None)])
K('D_circulo', 'circulo', D0+10, E0, [(D0+10, dict(x=815, y=478, sx=2.6, sy=2.4, r=-20), 'QuadIn'), (D0+14, dict(sx=.92, sy=.88, r=4), 'BackOut'), (D0+18, dict(sx=1.0, sy=.95, r=3), None)])
legenda('D_leg', 'leg_janeiro', D0+1, E0, y=660, de=790)

# ------------------------------------------------ E: o plantao muda de ideia
K('E_estudio', 'plantao', E0, F0, [(E0, dict(x=640, y=360, sx=1.05, sy=1.05), None)]); K('E_cena', 'cena_seguro', E0, F0, [(E0, dict(x=436, y=268, sx=.9, sy=.9, r=-1), 'Linear'), (F0-1, dict(sx=.97, sy=.97), None)])
K('E_selo', 'selo', E0+18, F0, [(E0+18, dict(x=690, y=180, sx=2.4, sy=2.4, r=-30, a=0), 'QuadIn'), (E0+23, dict(sx=.98, sy=.98, r=10, a=100), 'BackOut'), (E0+28, dict(sx=1.1, sy=1.1, r=6), None)])
gs = .84; H = chefe('E_g', E0, F0, 1030, 760, gs, corpo=[(E0+20, dict(sy=gs*.96), 'QuadInOut'), (E0+28, dict(sx=gs*1.05, sy=gs*1.05), None)], cabeca=[(E0+20, dict(r=4), 'QuadInOut'), (E0+28, dict(r=-6), None)], olhos=('g_olhos', (E0+24, dict(sym='ge_fechado'), None)), boca=('ge_sorriso', -34))
K('E_brilho', 'brilho', E0+30, E0+42, [(E0+30, dict(x=-4, y=-30, sx=.2, sy=.2), 'BackOut'), (E0+35, dict(sx=1.2, sy=1.2, r=30), 'QuadIn'), (E0+41, dict(sx=.1, sy=.1, r=70), None)], H)
K('E_tarja', 'tarja_seguro', E0, F0, [(E0, dict(x=640, y=860), 'BackOut'), (E0+7, dict(y=612), None)]); FIXAS.append('E_tarja')

# ------------------------------------------------ a pilha: 34 sacolas em 7 fileiras, em cima do assento
FIL = (5, 6, 5, 6, 5, 4, 3); BB = (0, 12, 26, 40, 54); sorte = random.Random(12); PILHA = []
for l, n in enumerate(FIL):
    xs = [(i - (n-1)/2)*(108 if n < 6 else 101) for i in range(n)]
    if l == 0: xs = [0, -108, 108, -216, 216]
    else: sorte.shuffle(xs)
    for x in xs: PILHA.append((x + sorte.uniform(-5, 5), -128 - 68*l, sorte.uniform(-6, 6), sorte.randrange(4)))
def cede(x, est): return BB[est]*(1 - (x/330)**2)      # quanto o assento baixou debaixo dela
def painel(p, ini, fim, mundo, estagios):
    K(p, 'painel', ini, fim, [(ini, dict(x=578, y=10), None)], mundo)
    K(p + 'val', 'val0', ini, fim, [(k, dict(sym=f'val{i}'), None) for i, k in enumerate(estagios)] if len(estagios) > 1 else [(ini, dict(sym='val3'), None)], p)

# ------------------------------------------------ F: o pais inteiro deposita. A camera abre, o banco cede
q = F0; CAI = [q+8] + [q + 14 + round(74*(i/33)**.6) for i in range(1, 34)]; ESTG = [F0] + [CAI[i] for i in (6, 14, 22, 29)]
K('F_m', 'vazio', F0, G0, [(q, dict(x=640, y=590, sx=1.3, sy=1.3), None), (q+22, {}, 'SineInOut'), (q+82, dict(y=606, sx=.78, sy=.78), None)])
K('F_fundo', 'cen_praca', F0, G0, [(q, {}, None)], 'F_m')
painel('F_pn', F0, G0, 'F_m', [F0, CAI[8], CAI[18], CAI[28]]); K('F_linha', 'linha0', F0, G0, [(k, dict(x=578, y=10, sym=f'linha{i}'), None) for i, k in enumerate([F0] + [CAI[i] for i in (6, 13, 20, 28)])], 'F_m')
def estagios(pref): return [(k, dict(sym=f'{pref}{i}'), None) for i, k in enumerate(ESTG)]
K('F_bt', 'banco_t0', F0, G0, estagios('banco_t'), 'F_m')
for i, (x, y, r, s) in enumerate(PILHA):
    t = CAI[i]; e0 = max(j for j, k in enumerate(ESTG) if k <= t); y0 = y + cede(x, e0)
    if i == 0: ch = [(q, dict(x=x, y=y, r=0), None)]
    else:
        a = t - 11; xa = x*1.5 + sorte.uniform(-160, 160)
        ch = [(a, dict(x=xa, y=260, r=r+sorte.uniform(-150, 150), sx=1, sy=1), 'QuadOut'), (t-4, dict(x=(xa+x*2)/3, y=y0-170, r=r+20), 'QuadIn'), (t, dict(x=x, y=y0, r=r, sx=1.16, sy=.8), 'QuadOut'), (t+4, dict(sx=1, sy=1), None)]
    ch = {k[0]: k for k in ch}
    for j, k in enumerate(ESTG):
        if k > t:
            k2 = max(k, t+5); ch[k2] = (k2, dict(y=y + cede(x, j) + 5), 'QuadOut'); ch[k2+2] = (k2+2, dict(y=y + cede(x, j)), None)
    ks = sorted(k for k in ch if k < G0); K(f'F_s{i}', f'sacola{s if i else 0}', ks[0], G0, [ch[k] for k in ks], 'F_m')
K('F_pomba', 'pomba_z', F0, CAI[1]+16, [(q, dict(x=0, y=-236, sx=.7, sy=.7), None), (CAI[1]-6, dict(sym='pomba'), None)] + [(CAI[1]+k, dict(sym=('pomba_v', 'pomba')[(k//2) % 2], x=6*k*1.6, y=-250 - k*19), 'Linear') for k in range(0, 16, 2)][:-1] + [(CAI[1]+15, dict(x=180, y=-580), None)], 'F_m')
K('F_bf', 'banco_f0', F0, G0, estagios('banco_f'), 'F_m'); K('F_tij', 'tijolo', F0, G0, [(q, dict(x=286, y=0), None)] + [z for k in ESTG[1:] for z in ((k, dict(sx=1.06, sy=.95), 'QuadOut'), (k+3, dict(sx=1, sy=1), None))], 'F_m')
def pul(y, f): return [(k, dict(y=y - (16 if i % 2 == 0 else 0)), 'SineInOut') for i, k in enumerate(range(q+16+f, G0-1, 5))]
K('F_povo1', 'povo1', F0, G0, [(q, dict(x=700, y=880), 'QuadOut'), (q+14, dict(y=722), 'SineInOut')] + pul(722, 0)); K('F_povo2', 'povo2', F0, G0, [(q, dict(x=600, y=960, sx=1.12, sy=1.12), 'QuadOut'), (q+16, dict(y=766), 'SineInOut')] + pul(766, 3))

# ------------------------------------------------ G: o economista examina o lastro
q = G0; TOCA = (q+17, q+23); CEDE = q+29
K('G_fundo', 'cen_lastro', G0, H0, [(q, dict(x=640, y=360), None)])
for i, x in enumerate((60, 262, 470, 676)): K(f'G_s{i}', f'sacola{(1, 0, 2, 3)[i]}', G0, H0, [(q, dict(x=x, y=(222, 246, 238, 210)[i], sx=2.1, sy=2.1, r=(-3, 2, -2, 4)[i]), None), (CEDE, dict(y=(222, 246, 238, 210)[i]+12), None)])
K('G_tij', 'tijolao', G0, H0, [(q, dict(x=650, y=594), None)] + [z for t in TOCA for z in ((t, dict(r=-1.5), 'QuadOut'), (t+3, dict(r=0), None))] + [(CEDE, dict(sx=1.05, sy=.95), 'QuadOut'), (CEDE+4, dict(sx=1, sy=.97), None)] + [(k, dict(x=650 + (3 if i % 2 else -3)), None) for i, k in enumerate(range(CEDE+6, CEDE+14, 2))] + [(CEDE+14, dict(x=650), None)])
K('G_racha', 'racha', CEDE, H0, [(CEDE, dict(x=632, y=590, sy=.2), 'QuadOut'), (CEDE+4, dict(sy=.97), None)])
K('G_laje', 'laje', G0, H0, [(q, dict(x=690, y=214, r=0), None), (CEDE, dict(y=226, r=-1), None)])
K('G_mao', 'aponta_azul', G0, H0, [(q, dict(x=1420, y=440, sx=-1.35, sy=1.35), 'QuadInOut'), (TOCA[0]-6, dict(x=850), 'QuadIn'), (TOCA[0], dict(x=768), 'QuadOut'), (TOCA[0]+3, dict(x=820), 'QuadIn'), (TOCA[1], dict(x=768), 'QuadOut'), (TOCA[1]+3, dict(x=820), None), (CEDE+4, {}, 'QuadIn'), (CEDE+16, dict(x=1440), None)])
for i, x in enumerate((610, 700, 640, 560, 742, 590)): a = (TOCA[0]+1, TOCA[1]+1, CEDE+1, CEDE+2, CEDE+3, CEDE+7)[i]; K(f'G_far{i}', 'farelo', a, a+13, [(a, dict(x=x, y=278, sx=1.5, sy=1.5), 'QuadIn'), (a+12, dict(y=584, r=200), None)])
legenda('G_leg', 'leg_lastro', G0+1, H0, y=664, de=790)

# ------------------------------------------------ a velhinha, em pecas
def velha(p, ini, fim, raiz, cabeca=(), olhos=(), braco=(), passos=(), saco=None):
    K(p, 'vazio', ini, fim, raiz)
    for l, x in ((0, -30), (1, 26)): K(f'{p}_pe{l}', 've_pe', ini, fim, [(ini, dict(x=x, y=0), 'SineInOut' if passos else None)] + [(k, dict(x=x + d, y=-h), 'SineInOut') for k, d, h in (passos[l] if passos else ())], p)
    K(p + '_corpo', 've_corpo', ini, fim, [(ini, {}, None)], p); H = p + '_cab'
    K(H, 've_cab', ini, fim, [(ini, dict(x=0, y=-138, r=0), 'SineInOut')] + list(cabeca), p); K(p + '_ol', 've_olhos', ini, fim, [(ini, {}, None)] + [(k, dict(sym=s), None) for k, s in olhos], H); K(p + '_bo', 've_boca', ini, fim, [(ini, {}, None)], H)
    b = [(ini, dict(x=26, y=-122, r=-24), None)] + list(braco)
    if saco: K(p + '_br', 'vazio', ini, fim, b, p); K(p + '_saco', 'sacola12', ini, saco, [(ini, dict(x=0, y=190, sx=.72, sy=.72), None)], p + '_br'); K(p + '_br2', 've_braco', ini, fim, [(ini, {}, None)], p + '_br')
    else: K(p + '_br', 've_braco', ini, fim, b, p)

# ------------------------------------------------ H: silencio. A ultima sacola. Quebra tudo no mesmo quadro
q = H0; CHEGA, JOGA, POUSA, QUEBRA = q+40, q+52, q+66, q+82; MX, MY, MS = 640, 606, .74
K('H_m', 'vazio', H0, I0, [(q, dict(x=MX, y=MY, sx=MS, sy=MS), None)])
K('H_fundo', 'cen_praca', H0, I0, [(q, {}, None)], 'H_m')
K('H_pn', 'painel', H0, I0, [(q, dict(x=578, y=10), None), (QUEBRA, dict(r=0), 'QuadOut'), (QUEBRA+3, dict(r=3), 'QuadInOut'), (QUEBRA+9, dict(r=-1.5), 'QuadInOut'), (QUEBRA+14, dict(r=0), None)], 'H_m')
K('H_val', 'val3', H0, I0, [(q, {}, None), (QUEBRA, dict(sym='val4'), None)], 'H_pn'); K('H_linha', 'linha4', H0, I0, [(q, {}, None), (QUEBRA, dict(sym='linha_e'), None)], 'H_pn')
K('H_bt', 'banco_t4', H0, QUEBRA, [(q, {}, None)], 'H_m')
for i, (x, y, r, s) in enumerate(PILHA):
    y1 = y + cede(x, 4); t = QUEBRA; ch = [(q, dict(x=x, y=y1, r=r), None), (POUSA, dict(y=y1+4), 'QuadOut'), (POUSA+3, dict(y=y1), None)]
    # cai solta: sobe um tico, abre para os lados, quica uma vez. Livra o tijolo (x 286) e a velhinha (x -540)
    alt = (y + 128)/-68; vx = (x/300)*12 + sorte.uniform(-6, 6); v0 = -4 - alt*2.2 - sorte.uniform(0, 6); ch_y = sorte.uniform(6, 66); xf = x + vx*20
    if 190 < xf < 390: xf = 186 if xf < 286 else 400
    xf = max(-400, min(880, xf)); pos = lambda k: y1 + v0*k + 1.7*k*k; tq = next(k for k in range(2, 60) if pos(k) >= ch_y); g_ = sorte.uniform(-90, 90)
    for k in range(3, tq, 3): ch.append((t+k, dict(x=x+(xf-x)*k/(tq+6), y=pos(k), r=r+g_*k/tq), 'Linear'))
    ch = [k for k in ch if k[0] < t] + [(t, dict(y=y1), 'Linear')] + [k for k in ch if k[0] > t]
    ch += [(t+tq, dict(x=x+(xf-x)*tq/(tq+6), y=ch_y, r=g_*.3, sx=1.15, sy=.82), 'QuadOut'), (t+tq+4, dict(x=xf, y=ch_y-22, sx=1, sy=1, r=g_*.2), 'QuadIn'), (t+tq+8, dict(y=ch_y, r=g_*.16), None)]
    K(f'H_s{i}', f'sacola{s if i else 0}', H0, I0, ch, 'H_m')
TOPO = min(y + cede(x, 4) for x, y, r, s in PILHA) - 84
px, py = 178, 606; LX, LY = (px-MX)/MS, 0
K('H_bf', 'banco_f4', H0, QUEBRA, [(q, {}, None)], 'H_m')
for l, n, x, r in ((-1, 'meio_e', -286, 23), (1, 'meio_d', 250, -23)): K(f'H_{n}', n, QUEBRA, I0, [(QUEBRA, dict(x=x, y=0, r=r*.35), 'QuadIn'), (QUEBRA+4, dict(r=r*1.12, x=x+l*26), 'QuadOut'), (QUEBRA+8, dict(r=r*.9), 'QuadIn'), (QUEBRA+11, dict(r=r), None)], 'H_m')
K('H_tij', 'tijolo', H0, I0, [(q, dict(x=286, y=0), None), (QUEBRA, {}, 'QuadOut'), (QUEBRA+4, dict(r=9), 'SineInOut'), (QUEBRA+10, dict(r=-7), 'SineInOut'), (QUEBRA+16, dict(r=4), 'SineInOut'), (QUEBRA+22, dict(r=0), None)], 'H_m')
K('H_linha_d', 'linha_d', QUEBRA, I0, [(QUEBRA, dict(x=690, y=-352, r=12), 'QuadIn'), (QUEBRA+13, dict(x=696, y=24, r=74), 'QuadOut'), (QUEBRA+17, dict(y=-10, r=88), 'QuadIn'), (QUEBRA+21, dict(y=34, r=104), None)], 'H_m')
for i in range(8):
    vx, vy = sorte.uniform(-22, 22), sorte.uniform(-26, -12); K(f'H_lasca{i}', 'lasca', QUEBRA, QUEBRA+24, [(QUEBRA+k, dict(x=vx*k, y=-120+vy*k+1.7*k*k, r=vx*3*k), 'Linear') for k in range(0, 21, 4)] + [(QUEBRA+23, dict(y=1400), None)], 'H_m')
for i, (x, y, e, d) in enumerate(((0, -60, 1.5, 0), (-230, -30, 1.1, 2), (230, -30, 1.1, 2), (0, -330, 1.2, 1))): K(f'H_puf{i}', 'puf', QUEBRA+d, QUEBRA+20, [(QUEBRA+d, dict(x=x, y=y, sx=e*.4, sy=e*.4), 'BackOut'), (QUEBRA+d+5, dict(sx=e, sy=e, r=8), 'QuadIn'), (QUEBRA+19, dict(y=y-90, sx=e*1.4, sy=e*1.3, r=20, a=0), None)], 'H_m')
K('H_imp', 'impacto', QUEBRA, QUEBRA+7, [(QUEBRA, dict(x=0, y=-110, sx=1.2, sy=1.2), 'BackOut'), (QUEBRA+3, dict(sx=2.4, sy=2.4, r=14), 'QuadIn'), (QUEBRA+6, dict(sx=.4, sy=.4, r=30), None)], 'H_m')
for i in range(12):
    a = QUEBRA + 3 + i % 4; x0 = -560 + i*92; n = 9
    K(f'H_nota{i}', 'nota', a, I0, [(a, dict(x=x0*.4, y=-300, sx=.9, sy=.9), 'QuadOut'), (a+8, dict(x=x0*.8, y=-520 - 50*((i*3) % 5), r=90), 'SineInOut')] + [(a+8+j*6 + (i % 2), dict(x=x0 + (34 if j % 2 else -34), y=(-500 - 50*((i*3) % 5))*(1 - j/6), r=(-28, 28)[j % 2], sy=(.5, .9)[j % 2]), 'SineInOut') for j in range(1, 6)] + [(a+46, dict(y=30 + 9*(i % 5), r=10), None)] , 'H_m')
passo = [q + 8*k for k in range(6)]
raiz = [(q, dict(x=-90, y=py, sx=1.02, sy=1.02, r=0), 'Linear')] + [(k, dict(x=-90 + (px+90)*(k-q)/40, r=(2.5, -2.5)[i % 2]), 'Linear') for i, k in enumerate(passo[1:5])] + [(CHEGA, dict(x=px, r=0), None), (JOGA-6, {}, 'QuadOut'), (JOGA-2, dict(sy=.96, r=-5), 'QuadIn'), (JOGA+2, dict(sy=1.05, r=5), 'QuadOut'), (JOGA+7, dict(sy=1.02, r=0), None), (QUEBRA, dict(y=py), 'QuadOut'), (QUEBRA+4, dict(y=py-26), 'QuadIn'), (QUEBRA+8, dict(y=py), None)]
pes = [[(k+4, (14, -14)[(i+l) % 2], (14, 0)[(i+l) % 2]) for i, k in enumerate(passo[:5])] + [(CHEGA+4, 0, 0), (CHEGA+5, 0, 0)] for l in (0, 1)]
velha('H_v', H0, I0, raiz, cabeca=[(CHEGA, {}, 'SineInOut'), (CHEGA+6, dict(r=-14), None), (JOGA+10, {}, 'SineInOut'), (JOGA+15, dict(r=-10), None), (QUEBRA+26, {}, 'SineInOut'), (QUEBRA+34, dict(r=4), None)],
    olhos=[(CHEGA+3, 've_cima'), (POUSA+8, 've_pisca'), (POUSA+12, 've_cima'), (QUEBRA+16, 've_pisca'), (QUEBRA+20, 've_olhos'), (QUEBRA+40, 've_pisca'), (QUEBRA+44, 've_olhos')], braco=[(JOGA-7, {}, 'QuadInOut'), (JOGA-3, dict(r=38), 'QuadIn'), (JOGA+1, dict(r=-112), 'QuadOut'), (JOGA+5, dict(r=-128), None), (POUSA+2, {}, 'QuadInOut'), (POUSA+9, dict(r=-24), None)], passos=pes, saco=JOGA)
sx0, sy0, sx1, sy1 = px+130, py-170, MX, MY + TOPO*MS
fl = POUSA - JOGA; K('H_s12', 'sacola12', JOGA, I0, [(JOGA+k, dict(x=sx0+(sx1-sx0)*k/fl, y=sy0+(sy1-sy0)*k/fl - 95*4*(k/fl)*(1-k/fl), sx=.72, sy=.72, r=-60+60*k/fl), 'Linear') for k in range(0, fl, 2)] + [(POUSA, dict(x=sx1, y=sy1, r=0, sx=.84, sy=.58), 'QuadOut'), (POUSA+4, dict(sx=.72, sy=.72), None),
    (QUEBRA+2, {}, 'QuadIn'), (QUEBRA+18, dict(x=sx1+8, y=MY+34, r=-14, sx=.84, sy=.6), 'QuadOut'), (QUEBRA+23, dict(y=MY-14, sx=.72, sy=.72), 'QuadIn'), (QUEBRA+28, dict(y=MY+36, r=0), None)])
K('H_ploc', 'ploc', POUSA, POUSA+7, [(POUSA, dict(x=sx1, y=sy1-36, sx=.6, sy=.6), 'QuadOut'), (POUSA+6, dict(sx=1.05, sy=1.05), None)])
legenda('H_leg', 'leg_12', q+22, QUEBRA, x=298, y=58)

# ------------------------------------------------ I: a cara do chefe. Ele segura o tijolo. A velhinha deposita de novo
q = I0; VEM, POE = q+34, q+58
K('I_m', 'vazio', I0, N, [(q, dict(x=700, y=520, sx=.9, sy=.9), None)]); K('I_fundo', 'cen_praca', I0, N, [(q, {}, None)], 'I_m')
K('I_me', 'meio_e', I0, N, [(q, dict(x=-330, y=0, r=23), None)], 'I_m'); K('I_md', 'meio_d', I0, N, [(q, dict(x=330, y=0, r=-23), None)], 'I_m')
for i, (x, y, s) in enumerate(((-250, 20, 0), (260, 16, 1), (420, 30, 2), (-430, 24, 3), (520, 10, 0))): K(f'I_s{i}', f'sacola{s}', I0, N, [(q, dict(x=x, y=y, r=(-20, 14, -8, 10, 24)[i]), None)], 'I_m')
gs = .8; GI, GY = 700, 556; CO = (380, 566)
H = chefe('I_g', I0, N, GI, GY, gs, corpo=[(q+10, dict(sy=gs*.985), 'SineInOut'), (q+22, dict(sy=gs), 'SineInOut'), (POE, dict(sy=gs), 'QuadOut'), (POE+3, dict(sy=gs*.965), 'QuadOut'), (POE+9, dict(sy=gs), None)],
    cabeca=[(q+12, {}, 'SineInOut'), (q+18, dict(r=5), None), (VEM+6, {}, 'SineInOut'), (VEM+12, dict(r=-4), None), (POE+6, {}, 'SineInOut'), (POE+12, dict(r=0), None)], olhos=('g_olhos_nervosos',), pup=[(q, dict(x=-2, y=-180), None), (q+12, dict(x=-2, y=-166), None), (q+28, dict(x=-2, y=-180), None), (VEM+8, dict(x=-16, y=-172), None), (POE+4, dict(x=-2, y=-166), None), (POE+20, dict(x=-2, y=-180), None)],
    sobr=('g_sobrancelhas_choro', -226), boca=('g_boca_tremida', -34, *vai(q+6, q+30, 3, 2, -2, 'x', None), (q+30, dict(x=0), None)), pend='')
ty = GY + (CO[1]-g0[1])*gs
K('I_tij', 'tijolo_d', I0, N, [(q, dict(x=GI, y=ty, sx=1.08, sy=1.08), None), (POE, {}, 'QuadOut'), (POE+3, dict(y=ty+10), 'QuadOut'), (POE+9, dict(y=ty), None)])
d = 118; alvo = lambda sx: [(q, (CO[0]+sx*d, CO[1]-12)), (POE, (CO[0]+sx*d, CO[1]-12)), (POE+3, (CO[0]+sx*d, CO[1]+0)), (POE+9, (CO[0]+sx*d, CO[1]-12))]
bracog('I_bD', 'D', I0, N, alvo(-1), 'I_g'); bracog('I_bE', 'E', I0, N, alvo(1), 'I_g')
suor('I_', H, ((q+8, -126), (q+24, 128), (POE+12, -126)), N)
vs = 1.5; vx1, vy = 440, 640; bx, by = GI, ty - 54*1.0
K('I_s12', 'sacola12', POE, N, [(POE, dict(x=bx, y=by+4, sx=.8, sy=.62), 'QuadOut'), (POE+3, dict(y=by+10), 'QuadOut'), (POE+6, dict(sx=.72, sy=.74), 'QuadOut'), (POE+9, dict(y=by), None)])
K('I_ploc', 'ploc', POE, POE+7, [(POE, dict(x=bx, y=by-36, sx=.7, sy=.7), 'QuadOut'), (POE+6, dict(sx=1.15, sy=1.15), None)])
velha('I_v', VEM, N, [(VEM, dict(x=-140, y=vy, sx=vs, sy=vs, r=0), 'Linear')] + [(VEM+4*k, dict(x=-140+(vx1+140)*k/4, r=(3, -3)[k % 2]), 'Linear') for k in range(1, 4)] + [(VEM+16, dict(x=vx1, r=0), None), (POE+10, {}, 'SineInOut'), (POE+20, dict(x=vx1-180), None)],
    cabeca=[(POE+12, {}, 'SineInOut'), (POE+18, dict(r=6), None)], olhos=[(POE+22, 've_pisca'), (POE+26, 've_olhos')], braco=[(VEM+12, {}, 'QuadInOut'), (VEM+18, dict(r=-118), 'QuadInOut'), (POE, dict(r=-84), None), (POE+4, {}, 'QuadInOut'), (POE+12, dict(r=-20), None)], saco=POE)
K('I_tarja', 'tarja_quebra', I0, N, [(q, dict(x=640, y=860), 'BackOut'), (q+9, dict(y=612), None)]); FIXAS.append('I_tarja')

# ------------------------------------------------ camera
def pancada(q, f=5): return [(q, 101, 0, f), (q+2, 100, 0, -f*.5), (q+4, 100, 0, 0)]
c.camera(sorted([(0, 100, 0, 0), (B0+25, 103, 0, 7), (B0+27, 102, 0, -4), (B0+29, 100, 0, 0)] + pancada(CEDE, 6) + [(QUEBRA, 102, 0, 10), (QUEBRA+2, 101, 0, -8), (QUEBRA+4, 101, 0, 5), (QUEBRA+6, 100, 0, 0)]))
for n in FIXAS: c.a('layer.set_attached', layer=c.cam[n], attached=True)
print('camadas', len(c.cam), 'chaves', c.chaves)
c.salva()
