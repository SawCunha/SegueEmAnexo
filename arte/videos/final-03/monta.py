#!/usr/bin/env python3
"""Monta o final 3 "O audio vazado", Sem RH, no AniCraft. 1280x720, 24 quadros/s, 718 quadros (29,9 s), sem som.
Rode por refaz.sh. O resultado editavel e final-03.anicraft; mexer no tempo = mudar os numeros abaixo (e os de som.py)."""
import math, os, random, sys, tempfile
AQUI = os.path.dirname(os.path.abspath(__file__)); ARTE = os.path.dirname(os.path.dirname(AQUI))
sys.path.insert(0, ARTE + '/ferramentas')
from anicraft import Cena
from partes import recorta
# A Enter gruda, B plantao, C interrogatorio, D0 peritos, D1 foto, E cara do chefe, F debate, G eleito, H posse, I ketchup na testa
N = 718; A0, B0, C0, D0, D1, E0, F0, G0, H0, I0 = 0, 98, 146, 204, 256, 308, 378, 482, 538, 636
c = Cena(AQUI + '/final-03.anicraft', 1280, 720, 24, N)
P = AQUI + '/pecas/'; T = tempfile.mkdtemp() + '/'
for n in 'cen_tela quadro_audio tarja_vitima tarja_eleito cen_interro cen_lab cen_debate quadro_votos cen_posse'.split(): c.lib(n, P + n + '.svg')
P7 = os.path.dirname(AQUI) + '/final-07/pecas/'      # pecas do modelo, usadas sem copia
for n in 'cursor impacto holofote carimbo circulo'.split(): c.lib(n, P7 + n + '.svg')
for n in 'plantao sala_chefe'.split(): c.lib(n, f'{ARTE}/cenario/{n}.svg')
c.lib('foto1', AQUI + '/foto1-ruim.jpg')
MI, GE, GX, EX = ARTE + '/personagens/minino.svg', ARTE + '/personagens/seu-geraldao.svg', P7 + 'geraldao_extras.svg', P + 'extras.svg'
def parte(nome, arq, grupos, pivo, sem=(), troca=None):
    recorta(arq, grupos, pivo, T + nome + '.svg', sem)
    if troca:
        s = troca(open(T + nome + '.svg').read()); open(T + nome + '.svg', 'w').write(s)
    c.lib(nome, T + nome + '.svg')
import re
for n in re.findall(r'<g id="(\w+)"', open(EX).read()): parte(n, EX, [n], (0, 0))
mc, m0 = (258, 430), (258, 630)
parte('mi_pernas', MI, ['pernas'], m0); parte('mi_corpo', MI, ['corpo', 'cracha'], m0); parte('mi_braco_D', MI, ['braco_D'], (196, 470)); parte('mi_braco_E', MI, ['braco_E'], (322, 470))
parte('mi_cabeca', MI, ['cabeca'], mc, ['fogo']); parte('mi_fogo', MI, ['fogo'], (262, 178))
gc, g0 = (382, 380), (380, 720); SEM = ['boca', 'olhos', 'sobrancelhas', 'bigode', 'nariz', 'suor']
parte('g_corpo', GE, ['corpo'], g0); parte('g_braco', GE, ['braco_D'], (172, 436)); parte('g_cab', GE, ['cabeca'], gc, SEM); parte('g_pernas', GE, ['pernas'], g0)
parte('g_olhos', GE, ['olhos'], (380, 200)); parte('g_sobr', GE, ['sobrancelhas'], (380, 160)); parte('g_boca', GE, ['boca'], (382, 340))
parte('g_bigode', GE, ['bigode'], (381, 310)); parte('g_nariz', GE, ['nariz'], (380, 240))
for k, p in dict(olhos_nervosos=(380, 200), pupilas=(380, 200), sobrancelhas_choro=(380, 160), boca_choro=(382, 340), boca_tremida=(382, 340), gota=(250, 116)).items(): parte('g_' + k, GX, [k], p)
# o interrogatorio e so uma sombra na parede: uma cor chapada, sem rosto
def vulto(s): return re.sub(r'#[0-9a-f]{6}', '#2a1726', re.sub(r'<text.*?</text>', '', s))
parte('v_corpo', GE, ['corpo'], g0, ['cracha'], vulto); parte('v_cab', GE, ['cabeca'], gc, ['olhos', 'suor', 'boca', 'sobrancelhas'], vulto)
for n in ('ge_sup', 'ge_ante', 'ge_junta', 'ge_punho'): parte('v' + n[2:], EX, [n], (0, 0), (), vulto)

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
def legenda(nome, sym, ini, fim, x=640, y=62): K(nome, sym, ini, fim, [(ini, dict(x=x, y=-70), 'BackOut'), (ini+6, dict(y=y), None)])
def treme(ini, fim, passo, chaves, curva='SineInOut'):      # repete uma lista de estados; o ultimo fica parado
    qs = list(range(ini, fim, passo)); return [(q, chaves[i % len(chaves)], curva if i < len(qs) - 1 else None) for i, q in enumerate(qs)]

# ------------------------------------------------ A: a figurinha gruda no Enter; o audio vai para o Brasil
HIT = 34; TX, TY = 1068, 566
K('A_tela', 'cen_tela', A0, B0, [(0, dict(x=640, y=360), None)])
K('A_janela', 'janela', A0, B0, [(0, dict(x=560, y=226), None), (HIT+24, {}, 'QuadOut'), (HIT+27, dict(sx=1.05, sy=1.05), 'QuadInOut'), (HIT+32, dict(sx=1, sy=1), None)]); J = 'A_janela'
K('A_titulo', 'titulo0', A0, B0, [(0, {}, None), (HIT, dict(sym='titulo1'), None)], J)
K('A_dest', 'dest0', A0, B0, [(0, {}, None), (HIT+6, dict(sym='dest1', y=6), 'QuadOut'), (HIT+9, dict(y=0), None), (HIT+14, dict(sym='dest2', y=6), 'QuadOut'), (HIT+17, dict(y=0), None), (HIT+24, dict(sym='dest3', sx=1.3, sy=1.3, x=0, y=-20), 'QuadIn'), (HIT+29, dict(sx=1, sy=1, y=6), None)], J)
K('A_tecla', 'tecla', A0, B0, [(0, dict(x=TX, y=TY), None), (HIT, dict(sym='tecla_presa'), None), (HIT+2, dict(sy=.95, y=TY+4), 'QuadOut'), (HIT+5, dict(sy=1, y=TY), None)])
puxa = [(HIT+40, HIT+48, HIT+52), ]
K('A_goma', 'goma', HIT+41, HIT+53, [(HIT+41, dict(x=TX+4, y=TY+34, sx=1.3, sy=.2), 'QuadOut'), (HIT+49, dict(sx=.9, sy=1.9, x=TX-6), 'QuadIn'), (HIT+52, dict(sx=1.4, sy=.1), None)])
K('A_fig', 'figurinha', A0, B0, [(0, dict(x=90, y=560, sx=.9, sy=.9, r=-10), 'SineInOut'), (12, dict(x=330, y=470, r=6), 'SineInOut'), (18, dict(x=340, y=462, r=2), 'QuadInOut'), (25, dict(x=200, y=520, r=-34, sx=.95, sy=.85), 'QuadIn'),
    (30, dict(x=700, y=330, r=200, sx=1, sy=.8), 'Linear'), (HIT, dict(x=TX, y=TY-4, r=372, sx=1.25, sy=.7), 'QuadOut'), (HIT+4, dict(sx=.92, sy=1.02), 'QuadInOut'), (HIT+8, dict(sx=1, sy=.94), None),
    (HIT+41, {}, 'QuadOut'), (HIT+49, dict(x=TX-10, y=TY-216, r=364, sx=.86, sy=1.12), 'QuadIn'), (HIT+52, dict(x=TX, y=TY-4, r=372, sx=1.16, sy=.8), 'QuadOut'), (HIT+57, dict(sx=1, sy=.94), None)])
K('A_impacto', 'impacto', HIT, HIT+7, [(HIT, dict(x=TX, y=TY-40, sx=.9, sy=.9), 'BackOut'), (HIT+3, dict(sx=1.5, sy=1.5, r=14), 'QuadIn'), (HIT+6, dict(sx=.3, sy=.3, r=30), None)])
K('A_cursor', 'cursor', A0, B0, [(0, dict(x=106, y=580, sx=1.2, sy=1.2), 'SineInOut'), (12, dict(x=346, y=490), 'SineInOut'), (18, dict(x=356, y=482), 'QuadInOut'), (25, dict(x=216, y=540), 'QuadIn'), (30, dict(x=640, y=376), 'QuadOut'), (36, dict(x=760, y=350), 'SineInOut'), (46, dict(x=800, y=470), None), (HIT+30, {}, 'QuadInOut'), (HIT+40, dict(x=TX+10, y=TY+10), 'QuadOut'), (HIT+49, dict(x=TX, y=TY-200), 'QuadOut'), (HIT+54, dict(x=TX-60, y=TY-270, r=-16), 'SineInOut'), (HIT+62, dict(x=TX-40, y=TY-250, r=0), None)])
o = random.Random(3)
for i in range(16):
    q = HIT + 26 + i*2; a = i*2.4; f = min(q+17, B0)
    if f - q > 4: K(f'A_env{i+1:02d}', 'envelope', q, f, [(q, dict(x=560+o.uniform(-260, 260), y=240, sx=.4, sy=.4, r=o.uniform(-20, 20)), 'QuadOut'), (f-1, dict(x=600 + 900*math.cos(a), y=250 + 560*math.sin(a), sx=2, sy=2, r=o.uniform(-50, 50)), None)])
K('A_relogio', 'relogio', A0, B0, [(0, dict(x=1120, y=84), None)])

# ------------------------------------------------ B: plantao, com os mesmos tempos do final 7
def estudio(p, ini, fim, quadro, tarja):
    K(p + 'estudio', 'plantao', ini, fim, [(ini, dict(x=640, y=360, sx=1.05, sy=1.05), None)])
    K(p + 'quadro', quadro, ini, fim, [(ini, dict(x=436, y=268, sx=.9, sy=.9, r=-1), 'Linear'), (fim-1, dict(sx=.97, sy=.97), None)])
estudio('B_', B0, C0, 'quadro_audio', None)
s = .84
geraldao('B_g_', B0, C0, 1030, 760, s, treme(B0+8, C0, 8, [dict(sy=s*1.012), dict(sy=s)]), [0] + treme(B0+6, C0, 12, [dict(r=-2), dict(r=2)]), ['g_olhos_nervosos'], ['g_sobrancelhas_choro', (B0+24, dict(y=-228), None)],
    ['g_boca_tremida'] + treme(B0+3, C0, 3, [dict(x=2, y=-34), dict(x=-2, y=-34)], None))
for n, x, sx in (('D', -208, 1), ('E', 208, -1)): K('B_g_braco_' + n, 'g_braco', B0, C0, [(B0, dict(x=x, y=-284, sx=sx), None)], 'B_g_corpo')
K('B_g_pupilas', 'g_pupilas', B0, C0, [(B0, dict(x=-16, y=-180), None), (B0+12, {}, 'QuadInOut'), (B0+16, dict(x=13), None), (B0+26, dict(sx=.8, sy=.8), 'QuadInOut'), (B0+30, dict(x=-17), None), (B0+40, {}, 'QuadInOut'), (B0+44, dict(x=8), None)], 'B_g_cab')
K('B_g_nariz2', 'g_nariz', B0, C0, [(B0, rel((380, 240), gc), None)], 'B_g_cab')
for n, (q, x, y) in enumerate([(0, -120, -250), (12, 128, -260), (24, -132, -230), (34, 118, -240)]):
    f = min(B0+q+18, C0); K(f'B_suor{n+1}', 'g_gota', B0+q, f, [(B0+q, dict(x=x, y=y, sx=.2, sy=.2), 'BackOut'), (B0+q+5, dict(sx=.9, sy=.9), 'QuadIn'), (f-1, dict(y=y+190, sx=.8, sy=1.1), None)], 'B_g_cab')
def holofote(p, ini, fim): K(p + 'holofote', 'holofote', ini, fim, [(ini, dict(x=560, y=-60, r=34), 'SineInOut'), (ini+26, dict(r=-34), 'SineInOut'), (fim-1, dict(r=20), None)])
def bate(nome, sym, q, fim, x, y, e, r): K(nome, sym, q-5, fim, [(q-5, dict(x=x, y=y, sx=e*2.2, sy=e*2.2, r=r+9, a=0), 'QuadIn'), (q, dict(sx=e*.92, sy=e*.92, r=r-1, a=100), 'QuadOut'), (q+3, dict(sx=e*1.06, sy=e*1.06, r=r+1), 'QuadInOut'), (q+6, dict(sx=e, sy=e, r=r), None)])
holofote('B_', B0, C0); bate('B_carimbo', 'carimbo', B0+25, C0, 470, 330, .86, -11)
K('B_tarja', 'tarja_vitima', B0, C0, [(B0, dict(x=640, y=860), 'BackOut'), (B0+9, dict(y=612), None)])

# ------------------------------------------------ C: o que o Brasil imagina
q = C0; T1, T2 = q+10, q+32       # os dois murros na mesa
K('C_sala', 'cen_interro', C0, D0, [(q, dict(x=640, y=360), None)])
K('C_lampada', 'lampada', C0, D0, [(q, dict(x=640, y=-40, r=8), 'SineInOut')] + treme(q+14, D0, 14, [dict(r=-9), dict(r=9)]))
s = .86; gx, gy = 500, 800
cor = lambda z: [(z-6, dict(sy=s*1.05, y=gy-10), 'QuadIn'), (z, dict(sy=s*.95, y=gy+8), 'QuadOut'), (z+5, dict(sy=s, y=gy), None)]
K('C_v_corpo', 'v_corpo', C0, D0, [(q, dict(x=gx, y=gy, sx=s, sy=s), None)] + cor(T1) + cor(T2)); G = 'C_v_corpo'
K('C_v_cab', 'v_cab', C0, D0, [(q, dict(**rel(gc, g0), r=0), 'SineInOut')] + [k for z in (T1, T2) for k in ((z-6, dict(r=-9), 'QuadIn'), (z, dict(r=8), 'QuadOut'), (z+6, dict(r=3), 'SineInOut'))] + [(D0-4, dict(r=6), None)], G)
K('C_mesa', 'mesa_i', C0, D0, [(q, dict(x=500, y=540, sx=.95), None)] + [k for z in (T1, T2) for k in ((z, dict(y=546, sy=.94), 'QuadOut'), (z+4, dict(y=540, sy=1), None))])
def braco_v(p, lado):
    d = 1 if lado == 'D' else -1; omb = (172, 440) if lado == 'D' else (590, 440); meio = 380
    alto, baixo = (meio - d*270, 250), (meio - d*190, 470)
    ch = []
    for z, m in ((q, baixo), (T1-6, alto), (T1, baixo), (T1+8, baixo), (T2-6, alto), (T2, baixo), (D0-1, baixo)):
        a, b, e = angulos(omb, m, d); 
        if ch:
            while a - ch[-1][1] > 180: a -= 360
            while a - ch[-1][1] < -180: a += 360
        ch.append((z, a, b, e))
    cu = lambda i: None if i == len(ch)-1 else ('QuadIn' if i in (1, 4) else 'QuadOut')
    K(p, 'v_sup', C0, D0, [(z, dict(**rel(omb, g0), r=a, sy=e), cu(i)) for i, (z, a, b, e) in enumerate(ch)], G)
    K(p + '_ante', 'v_ante', C0, D0, [(z, dict(x=0, y=L1, r=b), cu(i)) for i, (z, a, b, e) in enumerate(ch)], p)
    K(p + '_mao', 'v_punho', C0, D0, [(q, dict(x=0, y=L2), None)], p + '_ante')
braco_v('C_v_bD', 'D'); braco_v('C_v_bE', 'E')
K('C_cadeira', 'cadeira_i', C0, D0, [(q, dict(x=960, y=650, sx=1.2, sy=1.2), None)] + [k for z in (T1, T2) for k in ((z+1, dict(y=638, r=2), 'QuadIn'), (z+5, dict(y=650, r=0), None))])
K('C_player', 'player', C0, D0, [(q, dict(x=640, y=652), None)])
K('C_onda', 'onda0', C0, D0, [(q, dict(x=-70, y=0), None)] + treme(q+4, q+26, 3, [dict(sym='onda1'), dict(sym='onda2')], None) + [(q+26, dict(sym='onda0'), None)] + treme(q+29, D0-2, 3, [dict(sym='onda2'), dict(sym='onda1')], None), 'C_player')
K('C_fala', 'leg_fala', C0, D0, [(q, dict(x=640, y=-70), 'BackOut'), (q+5, dict(y=66), None)])

# ------------------------------------------------ D0: peritos limpam o som, com esponja
q = D0; X0 = 740
K('D_lab', 'cen_lab', D0, D1, [(q, dict(x=640, y=360), None)])
K('D_som', 'som_limpo', D0, D1, [(q, dict(x=X0, y=350), None), (q+44, {}, 'QuadOut'), (q+47, dict(sy=1.1), 'QuadInOut'), (q+51, dict(sy=1), None)])
passa = [q + 5 + round(i*4.6) for i in range(8)]
for i, z in enumerate(passa):
    x = X0 - 364 + 104*i
    K(f'D_sujo{i+1}', f'sujo{i}', D0, z+6, [(q, dict(x=x, y=350), None), (z, {}, 'QuadIn'), (z+5, dict(sx=.2, sy=.1), None)])
    K(f'D_espuma{i+1}', 'espuma', z, min(z+16, D1), [(z, dict(x=x, y=350, sx=.4, sy=.4), 'BackOut'), (z+5, dict(sx=1.25, sy=1.25), 'QuadIn'), (min(z+15, D1-1), dict(y=470, sx=.5, sy=.4, a=40), None)])
ex = [(z, dict(x=X0 - 364 + 104*i, y=(250, 450)[i % 2], r=(-14, 14)[i % 2]), 'QuadInOut') for i, z in enumerate(passa)]
ms = .74; my = 640
K('D_mi_pernas', 'mi_pernas', D0, D1, [(q, dict(x=190, y=my, sx=ms, sy=ms), None)])
K('D_mi_corpo', 'mi_corpo', D0, D1, [(q, dict(x=190, y=my, sx=ms, sy=ms), 'SineInOut')] + treme(q+5, D1-8, 5, [dict(r=5, sy=ms*.98), dict(r=1, sy=ms*1.02)]))
K('D_mi_bD', 'mi_braco_D', D0, D1, [(q, rel((196, 470), m0), None)], 'D_mi_corpo')
K('D_mi_cab', 'mi_cabeca', D0, D1, [(q, dict(**rel(mc, m0), r=4), 'SineInOut')] + treme(q+5, D1-8, 5, [dict(r=-3), dict(r=5)]), 'D_mi_corpo')
K('D_mi_fogo', 'mi_fogo', D0, D1, [(q, dict(x=4, y=-252), 'SineInOut')] + treme(q+5, D1, 5, [dict(sy=1.12, r=-4), dict(sy=.92, r=4), dict(sy=1.05, r=0)]), 'D_mi_cab')
K('D_mi_bE', 'mi_braco_E', D0, D1, [(q, dict(**rel((322, 470), m0), r=20), 'SineInOut')] + treme(q+5, D1-8, 5, [dict(r=34), dict(r=14)]), 'D_mi_corpo')
K('D_balde', 'balde', D0, D1, [(q, dict(x=360, y=690, sx=.95, sy=.95), None)])
K('D_esponja', 'esponja', D0, D1, [(q, dict(x=330, y=440, r=-10, sx=1.2, sy=1.2), 'QuadInOut')] + ex + [(q+45, dict(x=1200, y=560, r=10), None)])
K('D_cursor', 'cursor', D0, D1, [(z, dict(x=k['x']+24, y=k['y']+14, sx=1.2, sy=1.2), cu) for z, k, cu in [(q, dict(x=330, y=440), 'QuadInOut')] + ex + [(q+45, dict(x=1200, y=560), None)]])
for i, (x, y, z) in enumerate(((470, 180, 42), (1010, 150, 45), (820, 560, 47))): K(f'D_brilho{i+1}', 'brilho', q+z, D1, [(q+z, dict(x=x, y=y, sx=.1, sy=.1), 'BackOut'), (q+z+4, dict(sx=1.1, sy=1.1), None)])
K('D_leg', 'leg_peritos', D0, D1, [(q, dict(x=640, y=-40), 'BackOut'), (q+4, dict(y=62), None)])
# ------------------------------------------------ D1: a prova
q = D1
K('D_foto', 'foto1', D1, E0, [(q, dict(x=640, y=360, sx=1.02, sy=1.02), None), (q+14, {}, 'QuadInOut'), (q+20, dict(x=636, y=330, sx=1.18, sy=1.18, r=-1), None)])
K('D_circulo', 'circulo', D1+20, E0, [(q+20, dict(x=640, y=520, sx=1.9, sy=1.9, r=-20), 'QuadIn'), (q+24, dict(sx=.82, sy=.92, r=4), 'BackOut'), (q+28, dict(sx=.88, sy=.98, r=3), None)])
K('D_leg2', 'leg_sache', D1, E0, [(q, dict(x=640, y=-40), 'BackOut'), (q+4, dict(y=62), None)])

# ------------------------------------------------ E: a cara do chefe. Puxa duas vezes; o sache nao cede
q = E0; X1, X2, OLHA = q+8, q+24, q+38
K('E_sala', 'sala_chefe', E0, F0, [(q, dict(x=640, y=360), None)])
s = 1.12; ey = 826
pux = lambda z, a, b: [(z, a, 'QuadOut'), (z+7, b, None)]
geraldao('E_g_', E0, F0, 640, ey, s, [k for z in (X1, X2) for k in ((z, dict(sy=s), 'QuadOut'), (z+7, dict(sy=s*1.03), 'QuadIn'), (z+10, dict(sy=s*.97), 'QuadOut'), (z+14, dict(sy=s), None))],
    [0] + [k for z, r in ((X1, -5), (X2, 5)) for k in ((z, dict(r=0), 'QuadOut'), (z+7, dict(r=r, y=-352), 'QuadIn'), (z+10, dict(r=-r*.6, y=-334), 'QuadOut'), (z+14, dict(r=0, y=-340), None))],
    ['g_olhos', (X1, dict(sym='ge_forca'), None), (X1+10, dict(sym='g_olhos'), None), (X2, dict(sym='ge_forca'), None), (X2+10, dict(sym='ge_vazio'), None), (OLHA+17, dict(sym='ge_pisca'), None), (OLHA+20, dict(sym='ge_vazio'), None)],
    ['g_sobr', (X2+10, dict(sym='g_sobrancelhas_choro', y=-222), None)], ['ge_mordida'])
puxa = [(q, 0)] + [k for z in (X1, X2) for k in ((z, 0), (z+7, 1), (z+10, -.15), (z+14, 0))] + [(F0-1, 0)]
K('E_sache', 'sache', E0, F0, [(z, dict(x=0, y=62 + 26*u, sx=.98 - .12*u, sy=1 + .34*u), None if i == len(puxa)-1 else ('QuadOut' if u == 0 else 'QuadIn')) for i, (z, u) in enumerate(puxa)], 'E_g_cab')
K('E_dentes', 'ge_dentes', E0, F0, [(q, dict(x=0, y=-38), None)], 'E_g_cab')
K('E_bigode2', 'g_bigode', E0, F0, [(q, rel((381, 310), gc), None)] + [(X1, {}, None), (X1+10, dict(r=3), None), (X1+14, dict(r=0), None), (X2+10, dict(r=-3), None), (X2+14, dict(r=0), None)], 'E_g_cab')
K('E_nariz2', 'g_nariz', E0, F0, [(q, rel((380, 240), gc), None)], 'E_g_cab')
for lado, d in (('D', 1), ('E', -1)):
    braco_ge('E_b' + lado, E0, F0, [(z, (380 - d*70, 530 + 46*u), 0) for z, u in puxa], 'E_g_corpo', lado, d)
K('E_suor', 'g_gota', OLHA+4, OLHA+26, [(OLHA+4, dict(x=-122, y=-250, sx=.2, sy=.2), 'BackOut'), (OLHA+9, dict(sx=1.1, sy=1.1), 'QuadIn'), (OLHA+25, dict(y=-40, sy=1.2), None)], 'E_g_cab')
K('E_leg', 'leg_pressao', E0+18, F0, [(q+18, dict(x=640, y=-70), 'BackOut'), (q+23, dict(y=62), None)])

# ------------------------------------------------ F: o debate
q = F0; S1, S2, PL = q+24, q+48, q+50
K('F_fundo', 'cen_debate', F0, G0, [(q, dict(x=640, y=360), None)])
def fala(nome, ini, fim, x, y, cara, ini2): K(nome, 'fala_b', F0, G0, [(F0, dict(x=0, y=y), None)] + treme(ini2, fim, 3, [dict(sym='fala_a'), dict(sym='fala_b')], None) + [(fim, dict(sym='fala_c'), None)], cara)
for nome, x, a, b in (('muro', 236, q+1, S1), ('cone', 1044, S1+2, S2)):
    K('F_' + nome, nome, F0, G0, [(q, dict(x=x, y=446, sx=.76, sy=.76), None)] + treme(a, b, 4, [dict(sy=.79, r=-3), dict(sy=.74, r=3)]) + [(b, dict(sy=.68, sx=.81, r=0), 'QuadOut'), (b+6, dict(sy=.74, sx=.77), None)])
    fala(f'F_{nome}_boca', a, b, 0, (-146, -160)[nome == 'cone'], 'F_' + nome, a)
K('F_sache', 'sache', F0, G0, [(q, dict(x=640, y=342, sx=1, sy=1), None)])
for n, x in (('m', 236), ('s', 640), ('o', 1044)): K('F_pulpito_' + n, 'pulpito_' + n, F0, G0, [(q, dict(x=x, y=462, sx=.94, sy=.94), None)]); K('F_micro_' + n, 'micro', F0, G0, [(q, dict(x=x + (92 if n != 'o' else -92), y=436, sx=(1, -1)[n == 'o']), None)])
K('F_balao_m', 'balao_m', F0+1, G0, [(q+1, dict(x=280, y=220, sx=.2, sy=.2), 'BackOut'), (q+6, dict(x=236, y=100, sx=.94, sy=.96), None)]); K('F_balao_o', 'balao_o', S1+2, G0, [(S1+2, dict(x=1000, y=220, sx=.2, sy=.2), 'BackOut'), (S1+7, dict(x=1000, y=100, sx=.94, sy=.94), None)])
bate('F_desm1', 'desmentido', S1, G0, 236, 104, .92, -8); bate('F_desm2', 'desmentido', S2, G0, 1000, 104, .92, 7)
K('F_foco', 'holofote', S2+4, G0, [(S2+4, dict(x=640, y=-120, sx=1.15, a=0), 'QuadOut'), (S2+10, dict(a=100), None)])
K('F_placar', 'placar', PL, G0, [(PL, dict(x=640, y=800), 'BackOut'), (PL+6, dict(y=650), None)])

# ------------------------------------------------ G: eleito. A mesma vinheta
estudio('G_', G0, H0, 'quadro_votos', None); q = G0; Q = 'G_quadro'
K('G_barra', 'barra', G0, H0, [(q, dict(x=0, y=176, sy=.02), None)] + [(q+2*i, dict(sy=.02 + .13*i + (.05 if i % 2 else 0)), 'QuadOut') for i in range(1, 7)] + [(q+17, dict(sy=.94), 'QuadOut'), (q+22, dict(sy=1.12), None)], Q)
bate('G_cem', 'cem', G0+25, H0, 436, 240, .9, -7)
K('G_sache', 'sache', G0, H0, [(q, dict(x=1040, y=340, sx=1.75, sy=1.75), None)]); K('G_faixa', 'faixa', G0+25, H0, [(q+25, dict(x=0, y=-60, sx=1, sy=.3), 'BackOut'), (q+30, dict(y=0, sy=1), None)], 'G_sache')
o = random.Random(8)
for i in range(22):
    z = q + 25 + i % 8; x = o.uniform(760, 1260); K(f'G_conf{i+1:02d}', f'conf{i % 4}', z, H0, [(z, dict(x=x, y=-30, sx=1.2, sy=1.2, r=0), 'Linear'), (H0-1, dict(x=x+o.uniform(-60, 60), y=o.uniform(120, 520), r=o.uniform(-300, 300)), None)])
holofote('G_', G0, H0); K('G_tarja', 'tarja_eleito', G0, H0, [(q, dict(x=640, y=860), 'BackOut'), (q+9, dict(y=612), None)])

# ------------------------------------------------ H: a posse. So uma palavrinha
q = H0; PSIU, TREME, ABRE = q+34, q+50, q+70
K('H_fundo', 'cen_posse', H0, I0, [(q, dict(x=640, y=360), None)])
K('H_painel', 'painel', H0, I0, [(q, dict(x=160, y=310, sx=.95, sy=.95), None), (ABRE+8, {}, 'QuadOut'), (ABRE+12, dict(r=-5), 'QuadInOut'), (ABRE+17, dict(r=3), 'QuadInOut'), (ABRE+22, dict(r=0), None)])
K('H_pct', 'p100', H0, I0, [(q, {}, None), (ABRE+7, {}, 'QuadIn'), (ABRE+10, dict(sym='p0', sy=.05), 'BackOut'), (ABRE+15, dict(sy=1), None)], 'H_painel')
s = .74; gx, gy = 975, 610
K('H_g_pernas', 'g_pernas', H0, I0, [(q, dict(x=gx, y=gy, sx=s, sy=s), None)])
geraldao('H_g_', H0, I0, gx, gy, s, treme(q+8, ABRE, 8, [dict(sy=s*1.015), dict(sy=s)]) + [(ABRE+4, dict(sy=s*1.02, sx=s*.97, r=7), 'QuadOut'), (ABRE+11, dict(sy=s, sx=s, r=0), None)],
    [2, (q+10, dict(r=-4), 'SineInOut'), (q+24, dict(r=2), 'SineInOut'), (PSIU, dict(r=-3), None), (ABRE, {}, 'QuadOut'), (ABRE+4, dict(r=14), 'QuadOut'), (ABRE+12, dict(r=0), None)],
    ['g_olhos', (TREME+6, dict(sym='ge_susto'), None), (ABRE+4, dict(sym='ge_pisca'), None), (ABRE+16, dict(sym='ge_vazio'), None)], ['g_sobrancelhas_choro', (TREME+6, dict(y=-244), None), (ABRE+12, dict(y=-222), None)],
    ['g_boca', (TREME+6, dict(sym='ge_boca_o', y=-34, sx=.8, sy=.7), None), (ABRE+12, dict(sym='ge_reta', sx=1, sy=1, y=-28), None)])
K('H_g_nariz2', 'g_nariz', H0, I0, [(q, rel((380, 240), gc), None)], 'H_g_cab')
for n, x, sx in (('D', -208, 1), ('E', 208, -1)): K('H_g_braco_' + n, 'g_braco', H0, I0, [(q, dict(x=x, y=-284, sx=sx), None)], 'H_g_corpo')
K('H_mancha', 'mancha', ABRE+4, I0, [(ABRE+4, dict(x=-22, y=-266, sx=.3, sy=.3, r=-6), 'BackOut'), (ABRE+8, dict(sx=.95, sy=.82), None)], 'H_g_cab')
px, py = 470, 470
K('H_sache', 'sache', H0, I0, [(q, dict(x=px, y=py-128, sx=1.05, sy=1.05), None)] + treme(TREME, ABRE-4, 2, [dict(x=px-3, r=-2), dict(x=px+3, r=2)], None) + [(ABRE-4, dict(x=px, r=0, sx=1.2, sy=.92), 'QuadIn'), (ABRE, dict(sym='sache_aberto', sx=1.0, sy=1.35), 'QuadOut'), (ABRE+12, dict(sx=1.08, sy=.95, r=-3), None)])
K('H_faixa', 'faixa', H0, ABRE, [(q, {}, None)], 'H_sache')
K('H_jato', 'jato', ABRE, ABRE+14, [(ABRE, dict(x=px+58, y=py-122, sx=.1, sy=.6, r=-20), 'QuadOut'), (ABRE+4, dict(sx=1, sy=1.1), 'SineInOut'), (ABRE+7, dict(sx=.95, sy=.95), 'QuadIn'), (ABRE+13, dict(x=px+400, y=py-250, sx=.12, sy=.2), None)])
o = random.Random(5)
for i in range(9):
    a = o.uniform(-1.9, 1.2); x, y = 935, 220; r = o.uniform(110, 240)
    K(f'H_pingo{i+1}', 'pingo_k', ABRE+4, ABRE+18, [(ABRE+4, dict(x=x, y=y, sx=.5, sy=.5, r=90), 'QuadOut'), (ABRE+10, dict(x=x+r*math.cos(a), y=y+r*.7*math.sin(a), sx=1.2, sy=1.2, r=30), 'QuadIn'), (ABRE+17, dict(x=x+r*1.3*math.cos(a), y=760, r=0), None)])
K('H_pulpito', 'pulpito_p', H0, I0, [(q, dict(x=px, y=py), None)])
for i, x in enumerate((-96, 0, 96)): K(f'H_micro{i+1}', 'micro', H0, I0, [(q, dict(x=px+x, y=py-28, sx=(1, 1, -1)[i], sy=(1, .55, 1)[i]), None)])
K('H_vara', 'vara', q+12, ABRE+14, [(q+12, dict(x=60, y=720, r=20), 'BackOut'), (q+24, dict(x=70, y=560, r=-34), None), (TREME, {}, 'SineInOut'), (TREME+12, dict(x=92, y=552, r=-35), None), (ABRE, {}, 'QuadOut'), (ABRE+13, dict(x=20, y=800, r=10), None)])
pul = lambda y, f: [(z, dict(y=y - (0, 20)[(i+f) % 2]), 'SineInOut') for i, z in enumerate(range(q+5, PSIU-4, 5))] + [(PSIU, dict(y=y), None), (ABRE+4, {}, 'QuadOut'), (ABRE+8, dict(y=y-26), 'QuadIn'), (ABRE+14, dict(y=y+16), None)]
K('H_cartaz', 'cartaz', H0, I0, [(q, dict(x=690, y=560, sx=.76, sy=.76, r=-4), 'SineInOut')] + treme(q+5, PSIU, 5, [dict(y=540, r=5), dict(y=560, r=-4)]) + [(ABRE+6, {}, 'QuadIn'), (ABRE+16, dict(y=860, r=20), None)])
K('H_povo1', 'povo1', H0, I0, [(q, dict(x=660, y=650), 'SineInOut')] + pul(650, 0)); K('H_povo2', 'povo2', H0, I0, [(q, dict(x=620, y=700, sx=1.15, sy=1.15), 'SineInOut')] + pul(700, 1))
K('H_leg', 'leg_palavra', H0+6, ABRE+6, [(q+6, dict(x=540, y=-70), 'BackOut'), (q+11, dict(y=62), None)])

# ------------------------------------------------ I: a cara do chefe, com ketchup. Alguem aproveita a batata
q = I0; BAT, MOL = q+22, q+32
K('I_fundo', 'cen_posse', I0, N, [(q, dict(x=560, y=250, sx=1.7, sy=1.7), None)])
s = 1.15; ey = 800
geraldao('I_g_', I0, N, 640, ey, s, [], [0], ['ge_vazio', (q+12, dict(sym='ge_pisca'), None), (q+15, dict(sym='ge_vazio'), None), (MOL+20, dict(sym='ge_pisca'), None), (MOL+23, dict(sym='ge_vazio'), None)], ['g_sobrancelhas_choro'], ['ge_reta'])
K('I_nariz2', 'g_nariz', I0, N, [(q, rel((380, 240), gc), None)], 'I_g_cab')
for n, x, sx in (('D', -208, 1), ('E', 208, -1)): K('I_braco_' + n, 'g_braco', I0, N, [(q, dict(x=x, y=-284, sx=sx), None)], 'I_g_corpo')
K('I_escorre', 'escorre', I0, N, [(q, dict(x=0, y=-222, sx=1.05, sy=.3), 'Linear'), (q+30, dict(sy=1.25), None)], 'I_g_cab')
K('I_mancha', 'mancha', I0, N, [(q, dict(x=-22, y=-266, sx=.95, sy=.82, r=-6), None)], 'I_g_cab')
K('I_risco', 'risco', MOL+4, N, [(MOL+4, dict(x=-26, y=-274, sx=.2, sy=.9), 'Linear'), (MOL+9, dict(sx=.95), None)], 'I_g_cab')
K('I_batata', 'mao_batata', BAT, MOL+20, [(BAT, dict(x=-160, y=150, r=-6, sx=1.05, sy=1.05), 'QuadOut'), (MOL, dict(x=452, y=122, r=4), 'QuadInOut'), (MOL+4, dict(sym='mao_batata_suja', x=460, y=122, r=2), 'QuadInOut'), (MOL+9, dict(x=560, y=112, r=-6), 'SineInOut'), (MOL+12, dict(x=545, y=100), 'QuadIn'), (MOL+19, dict(x=-180, y=130, r=0), None)])

# ------------------------------------------------ camera
def tranco(q, f=1): return [(q, 103, 7*f, 4*f), (q+2, 103, -6*f, -4*f), (q+4, 101, 3*f, 2*f), (q+6, 100, 0, 0)]
vin = lambda b: [(b, 100, 0, 0), (b+25, 103, 0, 7), (b+27, 102, 0, -4), (b+29, 100, 0, 0)]
c.camera([(0, 100, 0, 0)] + tranco(HIT) + tranco(HIT+52, .5) + vin(B0) + [(C0, 100, 0, 0)] + tranco(T1, .8) + tranco(T2) + [(E0, 100, 0, 0)] + [(OLHA+3*i, 100 + 7*suave(i/10), 0, -28*suave(i/10)) for i in range(11)]
    + [(F0, 100, 0, 0)] + tranco(S1, .5) + tranco(S2, .5) + vin(G0) + [(H0, 100, 0, 0)] + tranco(ABRE+4) + [(I0, 100, 0, 0)])
for n in 'A_relogio B_tarja C_player C_onda C_fala D_leg D_leg2 E_leg F_placar G_tarja H_leg'.split(): c.a('layer.set_attached', layer=c.cam[n], attached=True)
print('camadas', len(c.cam), 'chaves', c.chaves)
c.salva()
