#!/usr/bin/env python3
"""Monta o final 1, Sem RH, no AniCraft. 1280x720, 24 quadros/s, 718 quadros (29,9 s), sem som.
Rode por refaz.sh. O resultado editavel e final-01.anicraft; mexer no tempo = mudar os numeros abaixo (e os de som.py)."""
import math, os, random, sys, tempfile
AQUI = os.path.dirname(os.path.abspath(__file__)); ARTE = os.path.dirname(os.path.dirname(AQUI))
sys.path.insert(0, ARTE + '/ferramentas')
from anicraft import Cena
from partes import recorta
# A laje, B telefonema, C plantao, D0 borrao, D1 dedao, D2 bacalhau, E recibos, F couve, G azeitona, H Portugal
N = 718; A0, B0, C0, D0, D1, D2, E0, F0, G0, H0 = 0, 98, 154, 206, 232, 258, 340, 424, 516, 606
c = Cena(AQUI + '/final-01.anicraft', 1280, 720, 24, N)
P = AQUI + '/pecas/'; T = tempfile.mkdtemp() + '/'
for n in 'cen_laje visor_laje cena_crime tarja_plantao_1 cen_cofre cen_tribuna sombra_tribuna cursor impacto fumaca holofote carimbo circulo'.split(): c.lib(n, P + n + '.svg')
for n in 'plantao mesa_escura sala_chefe'.split(): c.lib(n, f'{ARTE}/cenario/{n}.svg')
for n in ('foto1', 'foto2', 'foto3'): c.lib(n, f'{AQUI}/{n}-ruim.jpg')
TZ, TX, MI = ARTE + '/personagens/toezim.svg', P + 'toezim_extras.svg', ARTE + '/personagens/minino.svg'
GE, GX, C7, EX = ARTE + '/personagens/seu-geraldao.svg', P + 'geraldao_extras.svg', P + 'conta_07.svg', P + 'extras.svg'
def parte(nome, arq, grupos, pivo, sem=(), troca=()):
    recorta(arq, grupos, pivo, T + nome + '.svg', sem)
    if troca:
        s = open(T + nome + '.svg').read()
        for a, b in troca: s = s.replace(a, b)
        open(T + nome + '.svg', 'w').write(s)
    c.lib(nome, T + nome + '.svg')
AMARELA = (('#9cc9e3', '#ffc928'), ('#3f78b5', '#f58a2b'))       # camisa de torcida: a mesma roupa, em amarelo
for n in 'fogo_a fogo_b fogo_c tz_ante ge_susto ge_boca_o'.split(): parte(n, C7, [n], (0, 0))
parte('tz_bracinho', C7, ['tz_bracinho'], (0, 0), troca=AMARELA)
for n in '''leg_f1 leg_f2 leg_f3 leg_2002 leg_final leg_azeitona faixa_hexa tv goleiro bola grelha freezer bacalhau aviso_zip balao_abriu celular ge_sup ge_ante ge_junta ge_palma ge_dedos
recibo_fr recibo_be recibo_mini croissant eliminou ordem mesa_f prato garfo escorredor panela colher torcida_a torcida_b parapeito placar gol0 gol1 garcom azeitona vidro balao_port
ge_mast_a ge_mast_b ge_parou ge_bochecha ge_gostoso'''.split(): parte(n, EX, [n], (0, 0))
cab, t0 = (312, 390), (308, 700)
parte('tz_pernas', TZ, ['pernas'], t0); parte('tz_corpo', TZ, ['corpo'], t0, troca=AMARELA); parte('tz_album', TZ, ['braco_D'], (250, 500), troca=AMARELA)
parte('tz_cabeca', TZ, ['cabeca'], cab, ['bone', 'olhos', 'sobrancelhas', 'boca']); parte('tz_bone', TZ, ['bone'], (312, 180))
parte('tz_olhos', TZ, ['olhos', 'sobrancelhas'], (314, 230)); parte('tz_boca', TZ, ['boca'], (314, 350))
parte('tz_olhos_t', TX, ['olhos_tristes'], (314, 230)); parte('tz_boca_t', TX, ['boca_triste'], (314, 350))
mc, m0 = (258, 430), (258, 630)
parte('mi_pernas', MI, ['pernas'], m0); parte('mi_corpo', MI, ['corpo', 'cracha'], m0); parte('mi_braco_D', MI, ['braco_D'], (196, 470)); parte('mi_braco_E', MI, ['braco_E'], (322, 470))
parte('mi_cabeca', MI, ['cabeca'], mc, ['fogo', 'boca']); parte('mi_boca', MI, ['boca'], (258, 384)); parte('mi_fogo', MI, ['fogo'], (262, 178))
gc, g0 = (382, 380), (380, 720)
parte('g_corpo', GE, ['corpo'], g0); parte('g_corpo_s', GE, ['corpo'], g0, ['cracha']); parte('g_braco', GE, ['braco_D'], (172, 436))
parte('g_cab', GE, ['cabeca'], gc, ['boca', 'olhos', 'sobrancelhas', 'bigode', 'nariz', 'suor'])
parte('g_olhos', GE, ['olhos'], (380, 200)); parte('g_sobr', GE, ['sobrancelhas'], (380, 160)); parte('g_boca', GE, ['boca'], (382, 340))
parte('g_bigode', GE, ['bigode'], (381, 310)); parte('g_nariz', GE, ['nariz'], (380, 240))
for k, p in dict(olhos_marejados=(380, 200), olhos_nervosos=(380, 200), pupilas=(380, 200), sobrancelhas_choro=(380, 160), boca_choro=(382, 340), boca_tremida=(382, 340), jato_a=(310, 214), jato_b=(450, 214), gota=(250, 116)).items(): parte('g_' + k, GX, [k], p)

def K(nome, sym, ini, fim, chaves, pai=None):
    q = [k[0] for k in chaves]
    if q[0] != ini or q != sorted(set(q)) or q[-1] >= fim or fim > N: raise SystemExit(f'{nome}: chaves {q} nao cabem em {ini}..{fim-1}')
    return c.camada(nome, sym, ini, fim, chaves, pai)
def rel(p, pai): return dict(x=p[0] - pai[0], y=p[1] - pai[1])
def suave(u): return u*u*(3 - 2*u)
# ---- braco do Toezim, como no final 7: (ombro, cotovelo); 0 = pendurado, negativo = para a direita e para cima
def braco_tz(nome, ini, fim, poses, pai):
    K(nome, 'tz_bracinho', ini, fim, [(q, dict(x=76, y=-188, r=p[0]), 'QuadInOut' if i < len(poses)-1 else None) for i, (q, p) in enumerate(poses)], pai)
    K(nome + '_ante', 'tz_ante', ini, fim, [(q, dict(x=0, y=125, r=p[1]), 'QuadInOut' if i < len(poses)-1 else None) for i, (q, p) in enumerate(poses)], nome)
# ---- braco do Geraldao: diz-se onde a mao vai (coordenadas do personagem), e a conta acha ombro e cotovelo.
L1, L2 = 122, 136
def angulos(ombro, m, dobra):
    dx, dy = m[0] - ombro[0], m[1] - ombro[1]; d = math.hypot(dx, dy); e = max(1, d/(L1 + L2 - 4)); d = min(d, L1 + L2 - 4)
    t = math.degrees(math.atan2(-dx, dy)); a = math.degrees(math.acos((L1*L1 + d*d - L2*L2)/(2*L1*d))); b = math.degrees(math.acos((L1*L1 + L2*L2 - d*d)/(2*L1*L2)))
    return t - dobra*a, dobra*(180 - b), e
def braco_ge(p, ini, fim, poses, pai, lado, dobra, objeto=None, desloca=(0, 0), some=None, ini_obj=None):
    """poses: (quadro, (x, y) da mao, angulo do objeto na tela). lado: 'E' = direita da tela. A interpolacao e feita aqui, de 2 em 2 quadros."""
    ombro = (590, 440) if lado == 'E' else (172, 440); am = []
    for (q0, m0_, r0), (q1, m1, r1) in zip(poses, poses[1:]):
        if (m0_, r0) == (m1, r1): am.append((q0, m0_, r0)); continue
        n = max(1, (q1 - q0)//2)
        for i in range(n):
            u = suave(i/n); am.append((q0 + round(i*(q1 - q0)/n), (m0_[0]+(m1[0]-m0_[0])*u, m0_[1]+(m1[1]-m0_[1])*u), r0+(r1-r0)*u))
    am.append(poses[-1]); ch = [(q, *angulos(ombro, m, dobra), r) for q, m, r in am]
    for i in range(1, len(ch)):                 # sem salto de 360 graus
        a = ch[i][1]
        while a - ch[i-1][1] > 180: a -= 360
        while a - ch[i-1][1] < -180: a += 360
        ch[i] = (ch[i][0], a, *ch[i][2:])
    liga = lambda i, L: 'Linear' if i < len(L) - 1 else None
    K(p, 'ge_sup', ini, fim, [(q, dict(**rel(ombro, g0), r=a, sy=e), liga(i, ch)) for i, (q, a, b, e, r) in enumerate(ch)], pai)
    if objeto: K(p + '_palma', 'ge_palma', ini, fim, [(q, dict(x=L1*0 - L2*math.sin(math.radians(b)), y=L1 + L2*math.cos(math.radians(b)), r=b), liga(i, ch)) for i, (q, a, b, e, r) in enumerate(ch)], p)
    K(p + '_ante', 'ge_ante', ini, fim, [(q, dict(x=0, y=L1, r=b), liga(i, ch)) for i, (q, a, b, e, r) in enumerate(ch)], p)
    K(p + '_junta', 'ge_junta', ini, fim, [(ini, {}, None)], p)
    if objeto:
        i0, f0 = ini_obj or ini, some or fim; co = [k for k in ch if i0 <= k[0] < f0]; L = []
        for i, (q, a, b, e, r) in enumerate(co):
            g = math.radians(-(a + b)); x, y = desloca[0]*math.cos(math.radians(r)) - desloca[1]*math.sin(math.radians(r)), desloca[0]*math.sin(math.radians(r)) + desloca[1]*math.cos(math.radians(r))
            L.append((q, dict(x=x*math.cos(g) - y*math.sin(g), y=L2 + x*math.sin(g) + y*math.cos(g), r=r - a - b), liga(i, co)))
        K(p + '_objeto', objeto, i0, f0, L, p + '_ante')
    K(p + '_dedos', 'ge_dedos', ini, fim, [(ini, dict(x=0, y=L2, r=90 if lado == 'E' else -90), None)], p + '_ante')
def geraldao(p, ini, fim, x, y, s, corpo, cabeca, olhos, sobr, boca, bigode=(), nariz=(), corpo_sym='g_corpo'):
    """cada lista: chaves depois da primeira; olhos e boca comecam com (sym, dict)"""
    K(p + 'corpo', corpo_sym, ini, fim, [(ini, dict(x=x, y=y, sx=s, sy=s), 'SineInOut' if corpo else None)] + corpo)
    K(p + 'cab', 'g_cab', ini, fim, [(ini, dict(**rel(gc, g0), r=cabeca[0]), 'SineInOut' if cabeca[1:] else None)] + cabeca[1:], p + 'corpo'); H = p + 'cab'
    K(p + 'olhos', olhos[0], ini, fim, [(ini, dict(rel((380, 200), gc)), None)] + olhos[1:], H)
    K(p + 'sobr', sobr[0], ini, fim, [(ini, dict(x=-2, y=-220), None)] + sobr[1:], H)
    K(p + 'boca', boca[0], ini, fim, [(ini, dict(x=0, y=-38), None)] + boca[1:], H)
    K(p + 'bigode', 'g_bigode', ini, fim, [(ini, rel((381, 310), gc), None)] + list(bigode), H)
    K(p + 'nariz', 'g_nariz', ini, fim, [(ini, rel((380, 240), gc), None)] + list(nariz), H)
def toezim(p, ini, fim, x, y, s, corpo, cabeca, olhos, boca, pernas=True, bone=True, album=True):
    if pernas: K(p + 'pernas', 'tz_pernas', ini, fim, [(ini, dict(x=x, y=y, sx=s, sy=s), None)] + [(a, dict(y=d['y']), k) for a, d, k in corpo if 'y' in d])
    K(p + 'corpo', 'tz_corpo', ini, fim, [(ini, dict(x=x, y=y, sx=s, sy=s), 'SineInOut' if corpo else None)] + corpo)
    if album: K(p + 'album', 'tz_album', ini, fim, [(ini, rel((250, 500), t0), None)], p + 'corpo')
    K(p + 'cab', 'tz_cabeca', ini, fim, [(ini, dict(**rel(cab, t0), r=cabeca[0]), 'SineInOut' if cabeca[1:] else None)] + cabeca[1:], p + 'corpo')
    K(p + 'boca', boca[0], ini, fim, [(ini, rel((314, 350), cab), None)] + boca[1:], p + 'cab')
    K(p + 'olhos', olhos[0], ini, fim, [(ini, rel((314, 230), cab), None)] + olhos[1:], p + 'cab')
    if bone: K(p + 'bone', 'tz_bone', ini, fim, [(ini, dict(x=0, y=-210), None)], p + 'cab')
def minino(p, ini, fim, x, y, s, corpo, cabeca, boca, bE=(), chapeu=False):
    K(p + 'pernas', 'mi_pernas', ini, fim, [(ini, dict(x=x, y=y, sx=s, sy=s), None)] + [(a, dict(y=d['y']), k) for a, d, k in corpo if 'y' in d])
    K(p + 'corpo', 'mi_corpo', ini, fim, [(ini, dict(x=x, y=y, sx=s, sy=s), 'SineInOut' if corpo else None)] + corpo)
    K(p + 'braco_D', 'mi_braco_D', ini, fim, [(ini, rel((196, 470), m0), None)], p + 'corpo')
    K(p + 'cab', 'mi_cabeca', ini, fim, [(ini, dict(**rel(mc, m0), r=cabeca[0]), 'SineInOut' if cabeca[1:] else None)] + cabeca[1:], p + 'corpo')
    fogo_ch = [(q, dict(x=4, y=-252, sx=(1, .94, 1.05)[i % 3], sy=(1, 1.12, .92, 1.06)[i % 4], r=(-4, 4, 1)[i % 3]), 'SineInOut') for i, q in enumerate(range(ini, fim, 5))]
    K(p + 'fogo', 'mi_fogo', ini, fim, fogo_ch, p + 'cab')
    K(p + 'boca', boca[0], ini, fim, [(ini, dict(x=0, y=-46, sx=1, sy=1), None)] + boca[1:], p + 'cab')
    if chapeu: K(p + 'panela', 'panela', ini, fim, [(q, dict(x=2, y=-(214 + (0, 12)[i % 2]), r=(-5, 4)[i % 2], sx=1.12, sy=1.05), 'SineInOut') for i, q in enumerate(range(ini, fim, 7))], p + 'cab')
    K(p + 'braco_E', 'mi_braco_E', ini, fim, [(ini, dict(**rel((322, 470), m0), r=0), 'SineInOut' if bE else None)] + list(bE), p + 'corpo')
def jatos(p, ini, fim, x1, x2, y, s, pai):
    for lado, x in (('a', x1), ('b', x2)):
        K(p + 'jato_' + lado, 'g_jato_' + lado, ini, fim, [(ini, dict(x=x, y=y, sx=.1, sy=.1), 'BackOut')] + [(q, dict(sx=s*(1.05, .9)[i % 2], sy=s*(.92, 1.1)[i % 2], r=(3, -3)[i % 2]), 'SineInOut') for i, q in enumerate(range(ini+4, fim, 4))], pai)
def legenda(nome, sym, ini, fim, x=640, y=62): K(nome, sym, ini, fim, [(ini, dict(x=x, y=-70), 'BackOut'), (ini+6, dict(y=y), None)])

# ------------------------------------------------ A: churrasco do hexa. O penalti sai da TV e cai na brasa
CHUTE, CAI = 24, 44
K('A_laje', 'cen_laje', A0, B0, [(0, dict(x=640, y=360), None)])
K('A_faixa', 'faixa_hexa', A0, B0, [(0, dict(x=605, y=118, r=2), 'SineInOut'), (22, dict(r=-1), 'SineInOut'), (CAI+10, dict(r=2), 'QuadIn'), (CAI+18, dict(r=90), 'QuadOut'), (CAI+24, dict(r=66), 'QuadInOut'), (CAI+30, dict(r=83), 'QuadInOut'), (CAI+36, dict(r=77), None)])
K('A_rabo', 'bacalhau', CAI+24, B0, [(CAI+24, dict(x=850, y=498, sx=.5, sy=.5, r=-90), 'BackOut'), (CAI+31, dict(y=458), 'SineInOut'), (CAI+37, dict(r=-82), 'SineInOut'), (CAI+43, dict(r=-97), 'SineInOut'), (CAI+49, dict(r=-88), None)])
K('A_freezer', 'freezer', A0, B0, [(0, dict(x=846, y=606, sx=.72, sy=.76), None)])
K('A_tv', 'tv', A0, B0, [(0, dict(x=1106, y=676, sx=1.02, sy=1.02), None), (CHUTE+3, dict(sy=1.02), None), (CHUTE+5, dict(sy=1.08, sx=.98), 'QuadOut'), (CHUTE+10, dict(sy=1.02, sx=1.02), None)])
K('A_goleiro', 'goleiro', A0, B0, [(0, dict(x=1070, y=424, sx=1, sy=1), 'SineInOut'), (8, dict(x=1060), 'SineInOut'), (16, dict(x=1080), 'SineInOut'), (CHUTE, dict(x=1070), 'QuadOut'), (CHUTE+5, dict(x=1020, y=418, r=-70), 'QuadIn'), (CHUTE+9, dict(y=428, r=-90), None)])
s = .62
toezim('A_tz_', A0, B0, 160, 562, s, [(6, dict(y=548), 'QuadIn'), (11, dict(y=562), 'QuadOut'), (16, dict(y=548), 'QuadIn'), (21, dict(y=562), None), (CAI, {}, 'QuadOut'), (CAI+4, dict(y=536, sy=s*1.06), 'QuadIn'), (CAI+9, dict(y=562, sy=s*.94), 'QuadOut'), (CAI+13, dict(sy=s), 'SineInOut'), (CAI+30, dict(sy=s*.96, r=3), None)],
    [4, (11, dict(r=-4), 'SineInOut'), (22, dict(r=5), 'QuadOut'), (CHUTE+10, dict(r=-10), 'SineInOut'), (CAI, dict(r=8), 'QuadOut'), (CAI+5, dict(r=-6, sy=1.06), 'QuadInOut'), (CAI+12, dict(r=2, sy=1), 'SineInOut'), (CAI+30, dict(r=12), 'SineInOut'), (B0-1, dict(r=8), None)],
    ['tz_olhos', (CHUTE+6, dict(sx=1.1, sy=1.15), None), (CAI, dict(sx=1.22, sy=1.28), None), (CAI+18, dict(sym='tz_olhos_t', sx=1, sy=1), None)],
    ['tz_boca', (CAI, dict(sx=.75, sy=1.2), None), (CAI+18, dict(sym='tz_boca_t', sx=1, sy=1), None)])
braco_tz('A_tz_braco', A0, B0, [(0, (-150, -20)), (6, (-165, -5)), (11, (-140, -35)), (16, (-165, -5)), (22, (-150, -20)), (CAI, (-150, -20)), (CAI+6, (-58, -118)), (CAI+20, (-55, -120)), (CAI+30, (-20, 25))], 'A_tz_corpo')
s = .68
minino('A_mi_', A0, B0, 385, 618, s, [(4, dict(y=606), 'QuadIn'), (9, dict(y=618), 'QuadOut'), (14, dict(y=606), 'QuadIn'), (19, dict(y=618), None), (CAI+2, {}, 'QuadOut'), (CAI+6, dict(y=590), 'QuadIn'), (CAI+11, dict(y=618), None)],
    [-4, (10, dict(r=4), 'SineInOut'), (22, dict(r=-3), 'QuadOut'), (CHUTE+10, dict(r=-9), 'SineInOut'), (CAI, dict(r=5), 'QuadOut'), (CAI+6, dict(r=-4), 'SineInOut'), (CAI+20, dict(r=4), 'SineInOut'), (CAI+28, dict(r=-4), 'SineInOut'), (CAI+36, dict(r=4), 'SineInOut'), (CAI+44, dict(r=-4), 'SineInOut'), (B0-1, dict(r=2), None)],
    ['ge_boca_o', (1, dict(sx=.62, sy=.42), None), (CAI, dict(sx=.7, sy=.75), None), (CAI+18, dict(sym='g_boca_choro', sx=.62, sy=.55, y=-46), None)] + [], bE=[(6, dict(r=-12), 'SineInOut'), (12, dict(r=6), 'SineInOut'), (18, dict(r=-12), 'SineInOut'), (24, dict(r=0), None), (CAI+18, {}, 'QuadInOut'), (CAI+26, dict(r=34), None)])
jatos('A_mi_', CAI+20, B0, -66, 66, -112, .74, 'A_mi_cab')
gx, gy = 640, 696
K('A_grelha', 'grelha', A0, B0, [(0, dict(x=gx, y=gy), None), (CAI, dict(sy=.86, sx=1.08), 'QuadOut'), (CAI+5, dict(sy=1.06, sx=.97), 'QuadInOut'), (CAI+10, dict(sy=1, sx=1), None)])
for j, (x, e) in enumerate(((-64, .42), (16, .52), (84, .36))):
    o = 'abcbacbcacabcab'; K(f'A_fogo{j+1}', 'fogo_a', A0, CAI+6, [(q, dict(sym='fogo_' + o[(i+4*j) % 15], x=gx+x, y=gy-196, sx=e, sy=e*(1, 1.2, .88)[i % 3], r=(-5, 4, 6)[i % 3]), 'SineInOut') for i, q in enumerate(range(0, CAI-3, 4))] + [(CAI, dict(sx=e*1.5, sy=e*.3), 'QuadIn'), (CAI+5, dict(sx=e*.3, sy=.03), None)])
K('A_bola', 'bola', A0, B0, [(0, dict(x=1070, y=512, sx=.24, sy=.24), None), (CHUTE, {}, 'QuadOut'), (CHUTE+5, dict(x=1052, y=300, sx=.5, sy=.5, r=-120), 'QuadOut'), (CHUTE+10, dict(x=880, y=112, sx=.85, sy=.85, r=-260), 'QuadIn'), (CAI-1, dict(x=gx+20, y=gy-250, sx=.94, sy=1.12, r=-420), 'Linear'),
    (CAI, dict(x=gx, y=gy-216, sx=1.18, sy=.82, r=-430), 'QuadOut'), (CAI+5, dict(y=gy-262, sx=.96, sy=1.05, r=-450), 'QuadIn'), (CAI+10, dict(y=gy-222, sx=1.06, sy=.94, r=-462), 'QuadOut'), (CAI+13, dict(sx=1, sy=1), None)])
K('A_impacto', 'impacto', CAI, CAI+7, [(CAI, dict(x=gx, y=gy-190, sx=.7, sy=.7), 'BackOut'), (CAI+3, dict(sx=1.25, sy=1.25, r=14), 'QuadIn'), (CAI+6, dict(sx=.3, sy=.3, r=30), None)])
for i, (q, x, e) in enumerate(((CAI+3, -70, .8), (CAI+6, 70, .7), (CAI+16, 0, .7), (CAI+30, 40, .55))):
    f = min(q + 26, B0); K(f'A_fumaca{i+1}', 'fumaca', q, f, [(q, dict(x=gx+x, y=gy-215, sx=e*.4, sy=e*.4, a=95), 'QuadOut'), (q+12, dict(x=gx+x*1.4+14, y=gy-300, sx=e, sy=e, r=20, a=80), 'Linear'), (f-1, dict(x=gx+x*1.4, y=gy-390, sx=e*1.3, sy=e*1.3, r=50, a=0), None)])
K('A_visor', 'visor_laje', A0, B0, [(0, dict(x=640, y=360), None)])

# ------------------------------------------------ B: ele liga na hora, com a voz fina
q = B0; FALA = q + 16
K('B_sala', 'sala_chefe', B0, C0, [(q, dict(x=640, y=360), None)])
s = .95; tremula = [(q+i, dict(sy=s*(1.012 if (i//4) % 2 else 1)), 'SineInOut') for i in range(4, C0-B0, 4)]
geraldao('B_g_', B0, C0, 560, 842, s, tremula, [-3, (FALA-4, dict(r=4), 'QuadOut'), (FALA+2, dict(r=-7, sy=1.05), 'SineInOut'), (FALA+16, dict(r=-3, sy=1), 'SineInOut'), (C0-1, dict(r=2), None)],
    ['g_olhos_nervosos'], ['g_sobrancelhas_choro', (FALA, dict(y=-236), None)],
    ['g_boca_tremida', (FALA, dict(sym='ge_boca_o', sx=.5, sy=.4, y=-32), None), (FALA+4, dict(sx=.32, sy=.6), None), (FALA+8, dict(sx=.6, sy=.35), None), (FALA+12, dict(sx=.36, sy=.62), None), (FALA+16, dict(sym='g_boca_tremida', sx=1, sy=1, y=-34), None)] + [(z, dict(x=(-2, 2)[(z//3) % 2]), None) for z in range(FALA+19, C0, 3)])
K('B_g_pupilas', 'g_pupilas', B0, C0, [(q, dict(x=12, y=-180), None), (q+8, {}, 'QuadInOut'), (q+11, dict(x=-18), None), (FALA, {}, 'QuadInOut'), (FALA+2, dict(x=10, sx=.8, sy=.8), None), (FALA+20, {}, 'QuadInOut'), (FALA+23, dict(x=-18), None), (FALA+30, {}, 'QuadInOut'), (FALA+33, dict(x=12), None)], 'B_g_cab')
K('B_g_nariz2', 'g_nariz', B0, C0, [(q, rel((380, 240), gc), None)], 'B_g_cab')
K('B_g_braco', 'g_braco', B0, C0, [(q, dict(x=208, y=-284, sx=-1), None)], 'B_g_corpo')
braco_ge('B_tel', B0, C0, [(q, (176, 268), -8), (FALA-2, (176, 268), -8), (FALA+4, (180, 262), -14), (C0-1, (178, 266), -9)], 'B_g_corpo', 'D', 1, 'celular', (22, -22))
for n, (d, x, y) in enumerate(((2, 128, -260), (20, -100, -290), (34, 132, -240))):
    f = min(q+d+18, C0); K(f'B_suor{n+1}', 'g_gota', q+d, f, [(q+d, dict(x=x, y=y, sx=.2, sy=.2), 'BackOut'), (q+d+5, dict(sx=.9, sy=.9), 'QuadIn'), (f-1, dict(y=y+180, sy=1.1), None)], 'B_g_cab')
K('B_balao', 'balao_abriu', FALA, C0, [(FALA, dict(x=950, y=300, sx=.2, sy=.2, r=-10), 'BackOut'), (FALA+5, dict(x=984, y=262, sx=1.12, sy=1.12, r=0), None)] + [(FALA+7+3*i, dict(r=(-1.5, 1.5)[i % 2]), None) for i in range(4)] + [(FALA+20, dict(r=0), None)])
legenda('B_zip', 'aviso_zip', B0, C0, y=66)

# ------------------------------------------------ C: plantao (a mesma montagem do final 7)
K('C_estudio', 'plantao', C0, D0, [(C0, dict(x=640, y=360, sx=1.05, sy=1.05), None)])
K('C_cena', 'cena_crime', C0, D0, [(C0, dict(x=436, y=268, sx=.9, sy=.9, r=-1), 'Linear'), (D0-1, dict(sx=.97, sy=.97), None)])
s = .84
geraldao('C_g_', C0, D0, 1030, 760, s, [(C0+z, dict(sy=s*(1.012 if (z//8) % 2 else 1)), 'SineInOut') for z in range(8, D0-C0, 8)], [0] + [(C0+z, dict(r=r), 'SineInOut') for z, r in ((6, -2), (18, 2), (30, -2), (42, 2))],
    ['g_olhos_nervosos'], ['g_sobrancelhas_choro'], ['g_boca_tremida'] + [(C0+z, dict(x=(-2, 2)[(z//3) % 2], y=-34), None) for z in range(3, D0-C0, 3)])
K('C_g_braco_D', 'g_braco', C0, D0, [(C0, rel((172, 436), g0), None)], 'C_g_corpo'); K('C_g_braco_E', 'g_braco', C0, D0, [(C0, dict(x=208, y=-284, sx=-1), None)], 'C_g_corpo')
K('C_g_pupilas', 'g_pupilas', C0, D0, [(C0, dict(x=-16, y=-180), None), (C0+12, {}, 'QuadInOut'), (C0+16, dict(x=13), None), (C0+26, dict(sx=.8, sy=.8), 'QuadInOut'), (C0+30, dict(x=-17), None), (C0+42, {}, 'QuadInOut'), (C0+46, dict(x=8), None)], 'C_g_cab')
K('C_g_nariz2', 'g_nariz', C0, D0, [(C0, rel((380, 240), gc), None)], 'C_g_cab')
for n, (d, x, y) in enumerate(((0, -120, -250), (12, 128, -260), (24, -132, -230), (34, 118, -240))):
    K(f'C_suor{n+1}', 'g_gota', C0+d, C0+d+18, [(C0+d, dict(x=x, y=y, sx=.2, sy=.2), 'BackOut'), (C0+d+5, dict(sx=.9, sy=.9), 'QuadIn'), (C0+d+17, dict(y=y+190, sx=.8, sy=1.1), None)], 'C_g_cab')
K('C_holofote', 'holofote', C0, D0, [(C0, dict(x=560, y=-60, r=34), 'SineInOut'), (C0+26, dict(r=-34), 'SineInOut'), (D0-1, dict(r=20), None)])
K('C_carimbo', 'carimbo', C0+20, D0, [(C0+20, dict(x=430, y=262, sx=2.3, sy=2.3, r=-3, a=0), 'QuadIn'), (C0+25, dict(sx=.98, sy=.98, r=-13, a=100), 'QuadOut'), (C0+28, dict(sx=1.12, sy=1.12, r=-11), 'QuadInOut'), (C0+31, dict(sx=1.06, sy=1.06, r=-12), None)])
K('C_tarja', 'tarja_plantao_1', C0, D0, [(C0, dict(x=640, y=860), 'BackOut'), (C0+9, dict(y=612), None)])

# ------------------------------------------------ D: borrao, dedao e a prova
K('D_foto1', 'foto1', D0, D1, [(D0, dict(x=640, y=360, sx=1.02, sy=1.02), None)]); legenda('D_leg1', 'leg_f1', D0, D1)
K('D_foto2', 'foto2', D1, D2, [(D1, dict(x=640, y=360, sx=1.02, sy=1.02), None)]); legenda('D_leg2', 'leg_f2', D1, D2)
K('D_foto3', 'foto3', D2, E0, [(D2, dict(x=640, y=360, sx=1.02, sy=1.02), None), (D2+22, {}, 'QuadInOut'), (D2+30, dict(x=418, y=470, sx=1.35, sy=1.35), None)])
K('D_circulo', 'circulo', D2+34, E0, [(D2+34, dict(x=902, y=540, sx=2.8, sy=1.2, r=-10), 'QuadIn'), (D2+38, dict(sx=1.95, sy=.58, r=-1), 'BackOut'), (D2+42, dict(sx=2.04, sy=.63, r=-2), None)])
legenda('D_leg3', 'leg_f3', D2+30, E0)

# ------------------------------------------------ E: os recibos
q = E0
K('E_mesa', 'mesa_escura', E0, F0, [(q, dict(x=640, y=360, sx=1.06, sy=1.06), None)])
sorte = random.Random(4)
for i in range(16):         # desde 2002: a pilha cresce por baixo dos dois
    a = q + 36 + round(i*1.7); x = 70 + (i*5 % 16)*76 + sorte.uniform(-16, 16); y = (240, 420, 600)[i % 3] + sorte.uniform(-20, 20); r = sorte.uniform(-28, 28)
    K(f'E_mini{i+1:02d}', 'recibo_mini', a, F0, [(a, dict(x=x, y=y-330, sx=1.3, sy=1.3, r=r+30), 'QuadIn'), (a+5, dict(x=x, y=y, sx=1.02, sy=.96, r=r), 'QuadOut'), (a+8, dict(sx=1, sy=1), None)])
for nome, sym, a, x, r in (('E_fr', 'recibo_fr', q, 398, -5), ('E_be', 'recibo_be', q+13, 880, 4)):
    K(nome, sym, a, F0, [(a, dict(x=x+60, y=170, sx=1.45, sy=1.45, r=r+18), 'QuadIn'), (a+5, dict(x=x, y=410, sx=.92, sy=.92, r=r-2), 'QuadOut'), (a+8, dict(sx=.99, sy=.99, r=r+1), 'QuadInOut'), (a+11, dict(sx=.96, sy=.96, r=r), None)])
    K(nome + '_carimbo', 'eliminou', a+15, F0, [(a+15, dict(x=x+100, y=655, sx=1.9, sy=1.9, r=2, a=0), 'QuadIn'), (a+19, dict(sx=.9, sy=.9, r=-12, a=100), 'QuadOut'), (a+22, dict(sx=1, sy=1, r=-10), None)])
legenda('E_leg', 'leg_2002', q+24, F0)

# ------------------------------------------------ F: segredo de Estado. So couve; o croissant (o cursor tenta) leva colherada
q = F0; TAPA = q + 44
K('F_cofre', 'cen_cofre', F0, G0, [(q, dict(x=640, y=360), None)])
K('F_ordem', 'ordem', F0, G0, [(q, dict(x=196, y=300, sx=.98, sy=.98, r=-3), None)])
s = .72; minino('F_mi_', F0, G0, 1104, 632, s, [(z, dict(sy=s*(.985, 1)[(i % 2)]), 'SineInOut') for i, z in enumerate(range(q+12, G0, 12))], [0, (TAPA-14, dict(r=0), 'QuadOut'), (TAPA-8, dict(r=-8), None), (TAPA+4, {}, 'QuadOut'), (TAPA+12, dict(r=-14), 'SineInOut'), (TAPA+26, dict(r=0), None)], ['mi_boca'], chapeu=True)
K('F_mi_colher', 'colher', F0, G0, [(q, dict(x=122, y=-62, r=6, sx=1, sy=1), None)], 'F_mi_braco_E')
s = .8
geraldao('F_g_', F0, G0, 800, 812, s, [(q+20, dict(sy=s*1.01), 'SineInOut'), (TAPA, dict(sy=s*1.03), 'QuadOut'), (TAPA+6, dict(sy=s*.95), 'SineInOut'), (TAPA+18, dict(sy=s*.97), None)],
    [4, (q+12, dict(r=5), 'QuadInOut'), (q+26, dict(r=-9), None), (TAPA, dict(r=-9), 'QuadOut'), (TAPA+4, dict(r=6, sy=.96), 'SineInOut'), (TAPA+16, dict(r=3, sy=1), 'SineInOut'), (G0-1, dict(r=5), None)],
    ['g_olhos', (q+20, dict(sym='g_olhos_marejados', sx=1.05, sy=1.08), None), (TAPA, dict(sym='ge_susto', sx=1, sy=1), None), (TAPA+10, dict(sym='g_olhos_marejados'), None)],
    ['g_sobrancelhas_choro', (q+20, dict(y=-238), None), (TAPA+10, dict(y=-218), None)],
    ['ge_parou', (q+24, dict(sym='ge_boca_o', sx=.8, sy=.6, y=-30), None), (TAPA-6, dict(sx=.95, sy=.85, y=-24), None), (TAPA+6, dict(sym='g_boca_tremida', sx=1, sy=1, y=-34), None), (TAPA+26, dict(sym='ge_boca_o', sx=.8, sy=.7, y=-28), None)] + [(TAPA+32+4*i, dict(sym=('ge_mast_a', 'ge_mast_b')[i % 2], sx=1, sy=1, y=-34), None) for i in range(4)],
    [(TAPA+32+4*i, dict(r=(3, -3)[i % 2]), 'SineInOut') for i in range(4)])
K('F_g_braco_D', 'g_braco', F0, G0, [(q, rel((172, 436), g0), None)], 'F_g_corpo')
K('F_mesa', 'mesa_f', F0, G0, [(q, dict(x=800, y=628, sx=1.02, sy=1.02), None)])
K('F_prato', 'prato', F0, G0, [(q, dict(x=780, y=616, sx=.86, sy=.86), None), (TAPA, dict(y=610), 'QuadIn'), (TAPA+4, dict(y=616), None)])
braco_ge('F_garfo', F0, G0, [(q, (560, 442), 10), (TAPA+12, (560, 442), 10), (TAPA+26, (462, 408), -42), (TAPA+31, (462, 408), -42), (TAPA+40, (560, 442), 10)], 'F_g_corpo', 'E', -1, 'garfo', (0, -10))
s = .62
toezim('F_tz_', F0, G0, 446, 604, s, [(q+20, dict(sy=s*1.01), 'SineInOut'), (TAPA-6, dict(r=-5), 'QuadIn'), (TAPA, dict(r=5), 'QuadOut'), (TAPA+12, dict(r=0), None)],
    [0, (q+18, dict(r=0), 'QuadOut'), (q+26, dict(r=10), 'QuadInOut'), (TAPA-6, dict(r=-4), 'QuadIn'), (TAPA, dict(r=8), 'SineInOut'), (TAPA+14, dict(r=-2), None)], ['tz_olhos', (TAPA-6, dict(sx=1.08, sy=.8), None), (TAPA+14, dict(sx=1, sy=1), None)], ['tz_boca', (q+20, dict(sx=.6, sy=.5), None), (TAPA, dict(sx=1.05, sy=1.1), None), (TAPA+14, dict(sx=1, sy=.75), None)], bone=False, album=False)
K('F_tz_escorredor', 'escorredor', F0, G0, [(q, dict(x=2, y=-196, sx=.92, sy=.92, r=-3), None), (TAPA, dict(y=-196), 'QuadOut'), (TAPA+4, dict(y=-222, r=8), 'QuadIn'), (TAPA+9, dict(y=-194, r=-3), None)], 'F_tz_cab')
braco_tz('F_tz_braco', F0, G0, [(q, (-40, -128)), (q+30, (-40, -128)), (TAPA-5, (-165, -30)), (TAPA, (-75, -40)), (TAPA+5, (-95, -62)), (TAPA+18, (-40, -128))], 'F_tz_corpo')
K('F_tz_colher', 'colher', F0, G0, [(q, dict(x=0, y=132, r=180, sx=1, sy=.86), None)], 'F_tz_braco_ante')
K('F_croissant', 'croissant', q+12, TAPA+12, [(q+12, dict(x=640, y=-70, sx=.68, sy=.68, r=-8), 'QuadOut'), (q+28, dict(x=612, y=430, r=6), 'SineInOut'), (TAPA-3, dict(x=624, y=440, r=0), None), (TAPA, dict(x=640, y=432, sx=.5, sy=.8, r=20), 'QuadOut'), (TAPA+11, dict(x=930, y=-120, sx=.8, sy=.8, r=400), None)])
K('F_cursor', 'cursor', q+12, TAPA+20, [(q+12, dict(x=668, y=-50, sx=1.15, sy=1.15), 'QuadOut'), (q+28, dict(x=632, y=446), 'SineInOut'), (TAPA-3, dict(x=644, y=456), None), (TAPA, {}, 'QuadOut'), (TAPA+6, dict(x=640, y=560, r=-16), 'QuadIn'), (TAPA+19, dict(x=600, y=780, r=-30), None)])
K('F_impacto', 'impacto', TAPA, TAPA+7, [(TAPA, dict(x=632, y=432, sx=.5, sy=.5), 'BackOut'), (TAPA+3, dict(sx=.95, sy=.95, r=14), 'QuadIn'), (TAPA+6, dict(sx=.3, sy=.3, r=30), None)])

# ------------------------------------------------ G: a final. Uma azeitona
q = G0; PEGA, BOCA = q + 44, q + 62
K('G_fundo', 'cen_tribuna', G0, H0, [(q, dict(x=640, y=360), None)])
K('G_torcida', 'torcida_a', G0, H0, [(q+5*i, dict(x=640, y=(270, 260)[i % 2]), 'SineInOut') for i in range((PEGA+4-q)//5 + 1)] + [(PEGA+6, dict(sym='torcida_b', y=270), None)])
K('G_sombra', 'sombra_tribuna', G0, H0, [(q, dict(x=640, y=360), None)])
s = .6; toezim('G_tz_', G0, H0, 330, 668, s, [(q+6, dict(sy=s*1.03), 'SineInOut'), (q+12, dict(sy=s), 'SineInOut'), (q+18, dict(sy=s*1.03), 'SineInOut'), (q+24, dict(sy=s), None), (PEGA+6, {}, 'QuadOut'), (PEGA+10, dict(sy=s*1.07), 'QuadIn'), (PEGA+14, dict(sy=s), None)],
    [-4, (q+12, dict(r=5), 'SineInOut'), (q+24, dict(r=-5), 'SineInOut'), (q+36, dict(r=4), None), (PEGA+5, {}, 'QuadOut'), (PEGA+10, dict(r=9), None)], ['tz_olhos', (PEGA+6, dict(sx=1.25, sy=1.3), None)], ['tz_boca', (PEGA+6, dict(sym='tz_boca_t'), None)], pernas=False)
braco_tz('G_tz_braco', G0, H0, [(q, (-150, -20)), (q+6, (-168, -4)), (q+12, (-145, -30)), (q+18, (-168, -4)), (q+24, (-145, -30)), (q+30, (-168, -4)), (q+36, (-150, -20)), (PEGA+7, (-150, -20)), (PEGA+14, (-88, -6))], 'G_tz_corpo')
s = .82
geraldao('G_g_', G0, H0, 730, 800, s, [(q+16, dict(sy=s*1.012), 'SineInOut'), (q+32, dict(sy=s), None)], [-3, (q+14, dict(r=-5), 'SineInOut'), (q+26, dict(r=-2), 'QuadInOut'), (q+34, dict(r=7), None), (PEGA+4, {}, 'QuadInOut'), (BOCA, dict(r=2), None), (BOCA+4, dict(sy=.96), 'SineInOut'), (BOCA+10, dict(sy=1), None)],
    ['g_olhos', (q+32, dict(sym='g_olhos_marejados', sx=1.05, sy=1.05), None), (BOCA+4, dict(sym='ge_gostoso', sx=1, sy=1), None)], ['g_sobr', (q+32, dict(sym='g_sobrancelhas_choro', y=-236), None), (BOCA+4, dict(y=-226), None)],
    ['g_boca', (q+32, dict(sym='ge_boca_o', sx=.6, sy=.5, y=-30), None), (BOCA-5, dict(sx=.95, sy=.85, y=-24), None)] + [(BOCA+4+5*i, dict(sym=('ge_mast_a', 'ge_mast_b')[i % 2], sx=1, sy=1, y=-34), None) for i in range(5)],
    [(BOCA+4+5*i, dict(r=(3, -3)[i % 2]), 'SineInOut') for i in range(5)])
K('G_g_braco_D', 'g_braco', G0, H0, [(q, rel((172, 436), g0), None)], 'G_g_corpo')
K('G_parapeito', 'parapeito', G0, H0, [(q, dict(x=640, y=622), None)])
ax, ay = 1012, 468          # onde a azeitona espera
bandeja = [(q+14, dict(x=1500, y=520), 'QuadOut'), (q+32, dict(x=ax+50, y=ay+118), 'SineInOut'), (PEGA, dict(x=ax+46), None), (BOCA, {}, 'QuadIn'), (BOCA+20, dict(x=1520, y=540), None)]
K('G_garcom', 'garcom', q+14, H0, bandeja)
K('G_azeitona', 'azeitona', q+14, PEGA, [(q+14, dict(x=1450, y=ay-46, sx=1.05, sy=1.05), 'QuadOut'), (q+32, dict(x=ax, y=ay+2), None)])
loc = lambda x, y: ((x - 730)/s + 380, (y - 800)/s + 720)
braco_ge('G_braco', G0, H0, [(q, (560, 590), 0), (q+30, (560, 590), 0), (PEGA, loc(ax, ay), 0), (PEGA+4, loc(ax, ay), 0), (BOCA, (478, 332), 62), (BOCA+3, (478, 332), 62), (BOCA+16, (560, 590), 0)], 'G_g_corpo', 'E', -1, 'azeitona', (0, 0), some=BOCA+3, ini_obj=PEGA)
K('G_placar', 'placar', G0, H0, [(q, dict(x=262, y=196, sx=.84, sy=.84), None)]); K('G_gol', 'gol0', G0, H0, [(q, dict(x=28, y=-13), None)], 'G_placar')
K('G_leg1', 'leg_final', G0, PEGA, [(q, dict(x=640, y=-70), 'BackOut'), (q+6, dict(y=62), None), (PEGA-5, {}, 'QuadIn'), (PEGA-1, dict(y=-70), None)])
legenda('G_leg2', 'leg_azeitona', PEGA, H0)

# ------------------------------------------------ H: mastiga, le o vidro, para. Tarde demais
q = H0; LE, PARA, GOL = q + 28, q + 54, q + 76
K('H_fundo', 'cen_tribuna', H0, N, [(q, dict(x=640, y=360), None)])
K('H_torcida', 'torcida_b', H0, N, [(q, dict(x=640, y=250, sx=1.3, sy=1.3), None)])
K('H_sombra', 'sombra_tribuna', H0, N, [(q, dict(x=640, y=360), None)])
s = 1.1; mast = list(range(q+4, LE, 4))
geraldao('H_g_', H0, N, 670, 846, s, [(z, dict(sy=s*(.99, 1.005)[i % 2]), 'SineInOut') for i, z in enumerate(mast)] + [(PARA, dict(sy=s), None)],
    [2] + [(z, dict(r=(-3, 3)[i % 2], sy=(.98, 1.01)[i % 2]), 'SineInOut') for i, z in enumerate(mast)] + [(LE, dict(r=-7, sy=1), None), (PARA-2, {}, 'QuadOut'), (PARA+3, dict(r=0), None)],
    ['ge_gostoso', (q+22, dict(sym='g_olhos_nervosos'), None), (PARA, dict(sym='ge_susto', sx=1.04, sy=1.04), None)], ['g_sobrancelhas_choro', (q+22, dict(y=-222), None), (PARA, dict(y=-250), None)],
    ['ge_mast_a'] + [(z, dict(sym=('ge_mast_b', 'ge_mast_a')[i % 2], y=-34), None) for i, z in enumerate(mast)] + [(LE+3*i, dict(sym=('g_boca', 'ge_mast_a', 'ge_boca_o', 'ge_mast_b')[i % 4], sx=(1, 1, .6, 1)[i % 4], sy=(.8, 1, .45, 1)[i % 4], y=-34), None) for i in range(1, 7)] + [(LE+22, dict(sym='ge_mast_a', sx=1, sy=1), None), (PARA, dict(sym='ge_parou', y=-32), None)],
    [(z, dict(r=(4, -4)[i % 2]), 'SineInOut') for i, z in enumerate(mast)] + [(LE, dict(r=0), None)])
K('H_g_bochecha', 'ge_bochecha', H0, N, [(q, dict(x=-128, y=-46, sx=1.2, sy=1.2), 'SineInOut')] + [(z, dict(sx=(.8, 1.25)[i % 2], sy=(.8, 1.25)[i % 2]), 'SineInOut') for i, z in enumerate(mast)] + [(LE, dict(sx=1.25, sy=1.25), None)], 'H_g_cab')
K('H_g_bigode2', 'g_bigode', H0, N, [(q, rel((381, 310), gc), None)] + [(z, dict(r=(4, -4)[i % 2]), 'SineInOut') for i, z in enumerate(mast)] + [(LE, dict(r=0), None)], 'H_g_cab')
K('H_g_pupilas', 'g_pupilas', q+22, PARA, [(q+22, dict(x=-20, y=-168), None)] + [(LE+6*i, dict(x=(-22, -12)[i % 2]), None) for i in range(4)], 'H_g_cab')
K('H_g_nariz2', 'g_nariz', H0, N, [(q, rel((380, 240), gc), None)], 'H_g_cab')
K('H_g_braco_E', 'g_braco', H0, N, [(q, dict(x=208, y=-284, sx=-1), None)], 'H_g_corpo')
braco_ge('H_vidro', H0, N, [(q, (70, 690), 14), (q+8, (70, 690), 14), (q+24, (88, 474), -5), (N-1, (88, 474), -5)], 'H_g_corpo', 'D', 1, 'vidro', (-104, -24))
K('H_suor', 'g_gota', PARA+4, GOL-2, [(PARA+4, dict(x=136, y=-262, sx=.2, sy=.2), 'BackOut'), (PARA+9, dict(sx=1, sy=1), 'QuadIn'), (GOL-3, dict(y=-60, sy=1.15), None)], 'H_g_cab')
K('H_balao', 'balao_port', LE, N, [(LE, dict(x=330, y=260, sx=.2, sy=.2, r=8), 'BackOut'), (LE+5, dict(x=262, y=170, sx=1, sy=1, r=-2), None)])
K('H_placar', 'placar', H0, N, [(q, dict(x=1024, y=106, sx=.84, sy=.84), None), (GOL, dict(sx=.84), 'QuadOut'), (GOL+3, dict(sx=1.02, sy=1.02), 'QuadInOut'), (GOL+8, dict(x=1012, y=110, sx=.93, sy=.93), None)])
K('H_gol', 'gol0', H0, N, [(q, dict(x=28, y=-13), None), (GOL-3, {}, 'QuadIn'), (GOL, dict(sym='gol1', sy=.05), 'BackOut'), (GOL+5, dict(sy=1), None)], 'H_placar')

# ------------------------------------------------ camera
def tranco(q, f=1): return [(q, 103, 7*f, 4*f), (q+2, 103, -6*f, -4*f), (q+4, 101, 3*f, 2*f), (q+6, 100, 0, 0)]
c.camera([(0, 100, 0, 0)] + tranco(CAI) + [(C0+25, 103, 0, 7), (C0+27, 102, 0, -4), (C0+29, 100, 0, 0)] + tranco(E0+5, .6) + tranco(E0+18, .6) + tranco(TAPA, .8)
    + [(PARA+2*i, 100 + 9*suave(i/10), 10*suave(i/10), -20*suave(i/10)) for i in range(11)])
for n in 'A_visor B_zip C_tarja D_leg1 D_leg2 D_leg3 E_leg G_leg1 G_leg2 H_balao H_placar H_gol'.split(): c.a('layer.set_attached', layer=c.cam[n], attached=True)
print('camadas', len(c.cam), 'chaves', c.chaves)
c.salva()
