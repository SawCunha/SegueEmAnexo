#!/usr/bin/env python3
"""Monta o final 10, Sem RH ("Muuu"), no AniCraft. 1280x720, 24 quadros/s, 720 quadros (30 s), sem som.
Rode por refaz.sh. O resultado editavel e final-10.anicraft; mexer no tempo = mudar os numeros abaixo (e os de som.py)."""
import math, os, random, sys, tempfile
AQUI = os.path.dirname(os.path.abspath(__file__)); ARTE = os.path.dirname(os.path.dirname(AQUI))
sys.path.insert(0, ARTE + '/ferramentas')
from anicraft import Cena
from partes import recorta
# A lambida, B tranca a porta, C plantao, D foto, E auditoria, F alto da escada, G descida, H Minas fecha, I o mundo, J o pasto
N = 720; A0, B0, C0, D0, E0, F0, G0, H0, I0, J0 = 0, 58, 114, 160, 200, 256, 356, 488, 580, 632
c = Cena(AQUI + '/final-10.anicraft', 1280, 720, 24, N)
P = AQUI + '/pecas/'; P7, P4, P6 = (f'{ARTE}/videos/final-0{n}/pecas/' for n in (7, 4, 6)); T = tempfile.mkdtemp() + '/'
for n in 'cen_email cena_caixa tarja_vazou cen_topo cen_predio cen_minas cen_pasto'.split(): c.lib(n, P + n + '.svg')
for n in 'cursor carimbo circulo holofote fumaca'.split(): c.lib(n, P7 + n + '.svg')
for n in 'plantao mesa_escura sala_chefe'.split(): c.lib(n, f'{ARTE}/cenario/{n}.svg')
c.lib('cen_espaco', P6 + 'cen_espaco.svg'); c.lib('foto1', AQUI + '/foto1-ruim.jpg')
TZ, GE, GX, C7 = ARTE + '/personagens/toezim.svg', ARTE + '/personagens/seu-geraldao.svg', P7 + 'geraldao_extras.svg', P7 + 'conta_extras.svg'
def parte(nome, arq, grupos, pivo, sem=(), troca=()):
    recorta(arq, grupos, pivo, T + nome + '.svg', sem); s = open(T + nome + '.svg').read()
    for a, b in troca: s = s.replace(a, b)
    open(T + nome + '.svg', 'w').write(s); c.lib(nome, T + nome + '.svg')
for n in 'tz_ante tz_bracinho ge_boca_o ge_susto lingua'.split(): parte(n, C7, [n], (0, 0))
for n in 'gb_sup gb_cot gb_punho gb_aberta'.split(): parte(n, P4 + 'extras.svg', [n], (0, 0))
for n in 'terra_globo globo_pup fi_corpo fi_cab fi_nariz fi_olhos_a fi_olhos_c fi_sorriso fi_o ge_fechado ge_sorriso'.split(): parte(n, P6 + 'extras.svg', [n], (0, 0))
for n in ('''leg_40 leg_leite leg_demissao leg_19 leg_20 leg_00 leg_produz vazio mm_rabo mm_corpo mm_pata mm_pescoco mm_face mm_sino mm_samb mm_medalha mm_olhos mm_pup mm_palp mm_pisca mm_boca mm_boca_b
let_m let_u bt_enviar bt_enviado baba porta_a porta_b trinco ferrolho bal_muuu bal_desce auditoria copo quadro esqui gate_m gate_a medalha neve0 neve1 neve2 placar ouro fachada porta_rolo fechado prato queijo pao ploc
calco prateleira balde alca ge_sino''' + ''.join(f' tempo{i}' for i in range(14))).split(): parte(n, P + 'extras.svg', [n], (0, 0))
cab, t0 = (312, 390), (308, 700)
parte('tz_pernas', TZ, ['pernas'], t0); parte('tz_corpo', TZ, ['corpo'], t0); parte('tz_album', TZ, ['braco_D'], (250, 500))
parte('tz_cabeca', TZ, ['cabeca'], cab, ['bone', 'olhos', 'sobrancelhas', 'boca']); parte('tz_bone', TZ, ['bone'], (312, 180))
parte('tz_olhos', TZ, ['olhos', 'sobrancelhas'], (314, 230)); parte('tz_boca', TZ, ['boca'], (314, 350)); parte('tz_todo', TZ, ['pernas', 'corpo', 'braco_D', 'cabeca'], t0)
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

# ---- Mimosa. Raiz nos cascos. A cara nunca muda: so mastiga, olha e pisca. gira = chaves da cabeca
MB, MC = (560, 746), (320, 340)
def mimosa(p, ini, fim, raiz, cabeca=(), pup=(), masca=(), pisca=(), rabo=None, medalha=None, pata=(), sino=(), samb=True, esqui=None):
    """raiz: chaves completas (x, y, sx, sy, r). masca: (de, ate) em que mastiga. medalha: quadro em que ela troca o sino pela medalha"""
    K(p, 'vazio', ini, fim, raiz)
    if esqui: K(p + '_esqui', 'esqui', esqui[0][0], fim, esqui, p)
    K(p + '_rabo', 'mm_rabo', ini, fim, [(ini, dict(**rel((862, 300), MB), r=0), 'SineInOut')] + (rabo or vai(ini+10, fim, 14, -7, 5, 'r')), p)
    K(p + '_corpo', 'mm_corpo', ini, fim, [(ini, {}, None)], p)
    K(p + '_pata', 'mm_pata', ini, fim, [(ini, dict(**rel((378, 566), MB), r=0), None)] + list(pata), p)
    K(p + '_cab', 'mm_pescoco', ini, fim, [(ini, dict(**rel(MC, MB), r=0), None)] + list(cabeca) if not (cabeca and cabeca[0][0] == ini) else [(ini, dict(**rel(MC, MB), **cabeca[0][1]), cabeca[0][2])] + list(cabeca[1:]), p); H = p + '_cab'
    s0 = 'mm_medalha' if medalha == ini else 'mm_sino'
    K(p + '_sino', s0, ini, fim, [(ini, dict(**rel((312, 456), MC), r=0), None)] + list(sino) + ([(medalha, dict(sym='mm_medalha', r=14), 'QuadOut'), (medalha+4, dict(r=-9), 'QuadInOut'), (medalha+8, dict(r=0), None)] if medalha and medalha != ini else []), H)
    K(p + '_face', 'mm_face', ini, fim, [(ini, {}, None)], H)
    m = [(q, k) for a, b in masca for k, q in enumerate(range(a, b, 5))]
    K(p + '_boca', 'mm_boca', ini, fim, [(ini, dict(**rel((254, 418), MC)), None)] + [(q, dict(sym=('mm_boca_b', 'mm_boca')[k % 2], x=-66 + (-7, 7)[k % 2]), None) for q, k in m if q > ini], H)
    if samb: K(p + '_samb', 'mm_samb', ini, fim, [(ini, dict(**rel((196, 420), MC), r=0), 'SineInOut')] + [(q, dict(r=(-9, 7)[k % 2], x=-124 + (-5, 5)[k % 2]), 'SineInOut') for q, k in m if q > ini], H)
    e = rel((254, 238), MC); K(p + '_olhos', 'mm_olhos', ini, fim, [(ini, e, None)], H)
    K(p + '_pup', 'mm_pup', ini, fim, [(ini, e, None)] + [(q, dict(x=e['x']+dx, y=e['y']+dy), k) for q, dx, dy, k in pup], H)
    K(p + '_palp', 'mm_palp', ini, fim, [(ini, e, None)] + [(q, dict(sym=s), None) for t in pisca for q, s in ((t, 'mm_pisca'), (t+4, 'mm_palp'))], H)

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

# ------------------------------------------------ A: ela lambe o teclado virtual. O e-mail sai: muuu
K('A_tela', 'cen_email', A0, B0, [(0, dict(x=640, y=360), None)])
LAMBE = (10, 20, 30); LET = ((13, 'let_m', 165), (23, 'let_u', 345), (27, 'let_u', 500), (34, 'let_u', 655)); ENVIA = 42
for i, (q, l, x) in enumerate(LET): K(f'A_let{i}', l, q, B0, [(q, dict(x=x, y=262, sx=.4, sy=.4), 'BackOut'), (q+5, dict(sx=1, sy=1), None)])
K('A_botao', 'bt_enviar', A0, B0, [(0, dict(x=1090, y=66), None), (ENVIA, dict(sym='bt_enviado', x=1024, sx=.9, sy=.9), 'BackOut'), (ENVIA+4, dict(sx=1, sy=1), None)])
for i, q in enumerate(LAMBE): K(f'A_baba{i}', 'baba', q+3, B0, [(q+3, dict(x=900, y=(520, 604, 560)[i], sx=.1, sy=.9), 'QuadOut'), (q+7, dict(sx=(1.2, 1.5, 1.35)[i], sy=1), None)])
s = .92; mx, my = 1262, 826; r = [(0, dict(x=mx+420, y=my, sx=s, sy=s, r=0), 'SineInOut'), (5, dict(x=mx+170, y=my-14), 'SineInOut'), (10, dict(x=mx, y=my), None)]
cb = [(0, dict(r=0), None)] + [k for q in LAMBE for k in ((q-3, dict(r=6), 'QuadIn'), (q+2, dict(r=-9), 'QuadOut'), (q+6, dict(r=0), None))]
mimosa('A_mi', A0, B0, r, cb, pup=[(8, -10, 5, None), (ENVIA, 0, 0, None)], masca=[(42, 56)], pisca=[48], samb=False)
for i, q in enumerate(LAMBE): K(f'A_lingua{i}', 'lingua', q, q+9, [(q, dict(x=-66, y=84, sx=.6, sy=2, r=(186, 172, 180)[i]), 'QuadOut'), (q+4, dict(sx=(3.4, 4.2, 3.9)[i], sy=2.1, r=(176, 160, 168)[i]), 'QuadIn'), (q+8, dict(sx=.4, r=150), None)], 'A_mi_cab')
K('A_cursor', 'cursor', A0, B0, [(0, dict(x=560, y=360, sx=1.15, sy=1.15), 'SineInOut'), (8, dict(x=548, y=372), None), (14, {}, 'QuadOut'), (19, dict(x=300, y=330), None), (32, {}, 'QuadInOut'), (ENVIA-2, dict(x=1010, y=72), None), (ENVIA+3, {}, 'QuadInOut'), (ENVIA+9, dict(x=860, y=160), None)])

# ------------------------------------------------ B: Toezim le em voz alta; o chefe fica palido e tranca a porta
q = B0; K('B_sala', 'sala_chefe', B0, C0, [(q, dict(x=640, y=360), None)])
K('B_porta', 'porta_a', B0, C0, [(q, dict(x=1090, y=690), None)] + [(k, dict(sym=('porta_b', 'porta_a')[i % 2]), None) for i, k in enumerate(range(q+5, C0, 6))])
TRANCA = (q+26, q+33, q+40)
for i, k in enumerate(TRANCA):
    K(f'B_trinco{i}', 'trinco', B0, C0, [(q, dict(x=886, y=(330, 430, 590)[i], sx=.8, sy=.8), None)]); K(f'B_ferr{i}', 'ferrolho', B0, C0, [(q, dict(x=1012, y=(330, 430, 590)[i]), None), (k, {}, 'QuadOut'), (k+3, dict(x=932), None)])
s, y = .68, 580; K('B_tz_pernas', 'tz_pernas', B0, C0, [(q, dict(x=170, y=y, sx=s, sy=s), None)]); K('B_tz', 'tz_corpo', B0, C0, [(q, dict(x=170, y=y, sx=s, sy=s), 'SineInOut'), (q+4, dict(sy=s*1.03), 'SineInOut'), (q+16, dict(sy=s*.99), 'SineInOut'), (q+24, dict(sy=s), None)])
K('B_tz_alb', 'tz_album', B0, C0, [(q, rel((250, 500), t0), None)], 'B_tz')
K('B_tz_br', 'tz_bracinho', B0, C0, [(q, dict(x=76, y=-188, r=-40), None)], 'B_tz'); K('B_tz_ante', 'tz_ante', B0, C0, [(q, dict(x=0, y=125, r=-80), 'SineInOut'), (q+10, dict(r=-92), 'SineInOut'), (q+20, dict(r=-80), None)], 'B_tz_br')
K('B_tz_cab', 'tz_cabeca', B0, C0, [(q, dict(**rel(cab, t0), r=0), 'SineInOut'), (q+4, dict(r=-9), 'SineInOut'), (q+18, dict(r=-6), 'SineInOut'), (q+24, dict(r=2), None)], 'B_tz')
K('B_tz_boca', 'ge_boca_o', B0, C0, [(q, dict(x=2, y=-42, sx=.5, sy=.4), None), (q+4, dict(sx=.6, sy=.8), None), (q+20, dict(sym='tz_boca', y=-40, sx=1, sy=1), None)], 'B_tz_cab')
K('B_tz_olhos', 'tz_olhos', B0, C0, [(q, rel((314, 230), cab), None)], 'B_tz_cab'); K('B_tz_bone', 'tz_bone', B0, C0, [(q, dict(x=0, y=-210), None)], 'B_tz_cab')
gs = .74; H = chefe('B_g', B0, C0, 690, 700, gs, corpo=[(q+14, dict(sy=gs*.97), 'QuadOut'), (q+20, dict(sy=gs), None)] + [k for t in TRANCA for k in ((t-2, dict(x=690, r=0), 'QuadIn'), (t+1, dict(x=700, r=2), 'QuadOut'))] + [(TRANCA[2]+6, dict(x=690, r=0), None)],
    cabeca=[(q+10, dict(r=-3), 'QuadOut'), (q+16, dict(r=4), None)], olhos=('g_olhos', (q+10, dict(sym='g_olhos_nervosos'), None)), pup=[(q+10, dict(x=-16, y=-180), None), (q+22, dict(x=12), None), (q+44, dict(x=-14), None), (q+50, dict(x=12), None)],
    sobr=('g_sobr', -220, (q+10, dict(sym='g_sobrancelhas_choro', y=-228), None)), boca=('g_boca', -40, (q+10, dict(sym='g_boca_tremida', y=-34), None)), palido=(q+10, q+24), pend='D')
bracog('B_br', 'E', B0, C0, [(q, (520, 640)), (q+16, (520, 640)), (q+24, (690, 400)), (TRANCA[0], (690, 400)), (TRANCA[0]+2, (672, 230)), (TRANCA[0]+4, (690, 380)), (TRANCA[1], (672, 360)), (TRANCA[1]+4, (690, 450)), (TRANCA[2], (672, 570))], 'B_g')
suor('B_', H, ((q+20, -126), (q+34, 126), (q+44, -128)), C0)
K('B_balao', 'bal_muuu', B0+3, C0, [(q+3, dict(x=430, y=112, sx=.2, sy=.2), 'BackOut'), (q+9, dict(sx=1, sy=1), None), (q+20, {}, 'SineInOut'), (q+21, {}, None)])

# ------------------------------------------------ C: plantao (mesmos tempos do final 7)
K('C_estudio', 'plantao', C0, D0, [(C0, dict(x=640, y=360, sx=1.05, sy=1.05), None)]); K('C_cena', 'cena_caixa', C0, D0, [(C0, dict(x=436, y=268, sx=.9, sy=.9, r=-1), 'Linear'), (D0-1, dict(sx=.97, sy=.97), None)])
gs = .84; H = chefe('C_g', C0, D0, 1030, 760, gs, corpo=vai(C0+8, D0, 8, gs*1.012, gs, 'sy'), cabeca=[(C0+k, dict(r=r), 'SineInOut') for k, r in ((6, -2), (18, 2), (30, -2), (42, 2))], olhos=('g_olhos_nervosos',),
    pup=[(C0, dict(x=-16, y=-180), None), (C0+12, {}, 'QuadInOut'), (C0+16, dict(x=13), None), (C0+26, dict(sx=.8, sy=.8), 'QuadInOut'), (C0+30, dict(x=-17), None), (C0+40, {}, 'QuadInOut'), (C0+44, dict(x=8), None)], sobr=('g_sobrancelhas_choro', -224), boca=('g_boca_tremida', -34, *vai(C0+3, D0, 3, 2, -2, 'x', None)))
suor('C_', H, ((C0, -120), (C0+12, 128), (C0+24, -132), (C0+34, 118)), D0)
K('C_holofote', 'holofote', C0, D0, [(C0, dict(x=560, y=-60, r=34), 'SineInOut'), (C0+26, dict(r=-34), 'SineInOut'), (D0-1, dict(r=20), None)])
K('C_carimbo', 'carimbo', C0+20, D0, [(C0+20, dict(x=430, y=162, sx=2.3, sy=2.3, r=-3, a=0), 'QuadIn'), (C0+25, dict(sx=.98, sy=.98, r=-13, a=100), 'QuadOut'), (C0+28, dict(sx=1.12, sy=1.12, r=-11), 'QuadInOut'), (C0+31, dict(sx=1.06, sy=1.06, r=-12), None)])
K('C_tarja', 'tarja_vazou', C0, D0, [(C0, dict(x=640, y=860), 'BackOut'), (C0+9, dict(y=612), None)]); FIXAS.append('C_tarja')

# ------------------------------------------------ D: a foto pessima
K('D_foto', 'foto1', D0, E0, [(D0, dict(x=640, y=360, sx=1.02, sy=1.02), 'Linear'), (E0-1, dict(sx=1.07, sy=1.07), None)])
K('D_circulo', 'circulo', D0+10, E0, [(D0+10, dict(x=790, y=520, sx=2.6, sy=2.4, r=-20), 'QuadIn'), (D0+14, dict(sx=1.0, sy=.9, r=4), 'BackOut'), (D0+18, dict(sx=1.08, sy=.96, r=3), None)])
legenda('D_legenda', 'leg_40', D0, E0, x=900)

# ------------------------------------------------ E: vinte anos de contas
K('E_mesa', 'mesa_escura', E0, F0, [(E0, dict(x=640, y=360, sx=1.06, sy=1.06), None)])
K('E_folha', 'auditoria', E0, F0, [(E0, dict(x=700, y=160, sx=1.4, sy=1.4, r=12), 'QuadIn'), (E0+5, dict(x=560, y=412, sx=.97, sy=.97, r=-3), 'QuadOut'), (E0+8, dict(sx=1.01, sy=1.01, r=-1), 'QuadInOut'), (E0+11, dict(sx=1, sy=1, r=-1.5), None)])
K('E_circ', 'circulo', E0+17, F0, [(E0+17, dict(x=560, y=574, sx=3, sy=1, r=-6), 'QuadIn'), (E0+21, dict(sx=2.28, sy=.36, r=-2), 'BackOut'), (E0+25, dict(sx=2.36, sy=.4, r=-1.5), None)])
K('E_copo', 'copo', E0+26, F0, [(E0+26, dict(x=1100, y=-60, sx=1.5, sy=1.5), 'QuadIn'), (E0+32, dict(y=640, sy=1.4, sx=1.58), 'QuadOut'), (E0+35, dict(sy=1.52, sx=1.48), 'QuadInOut'), (E0+38, dict(sx=1.5, sy=1.5), None)])
legenda('E_legenda', 'leg_leite', E0+3, F0, y=58)

# ------------------------------------------------ F: o alto da escada. Vaca sobe, nao desce. Ela olha a escada, olha o quadro
q = F0; ESCADA, OLHA, MORDE, ARRANCA, SOLTA, PULA, CAI, VAI = q+22, q+36, q+47, q+53, q+58, q+62, q+70, q+78
K('F_fundo', 'cen_topo', F0, G0, [(q, dict(x=640, y=360), None)])
gs = .62; H = chefe('F_g', F0, G0, 1108, 652, gs, corpo=vai(q+10, CAI, 12, gs*1.012, gs, 'sy') + [(CAI+1, dict(sy=gs*1.04), 'QuadOut'), (CAI+6, dict(sy=gs), None)],
    cabeca=[(q+k, dict(r=(-3, 3)[i % 2]), 'SineInOut') for i, k in enumerate(range(8, 44, 6))] + [(CAI, dict(r=0), 'QuadOut'), (CAI+5, dict(r=-6), None)],
    olhos=('ge_fechado', (OLHA+6, dict(sym='g_olhos'), None), (CAI, dict(sym='ge_susto', sx=.95, sy=.95), None)), sobr=('g_sobrancelhas_choro', -236, (OLHA+6, dict(sym='g_sobr', y=-222), None), (CAI, dict(sym='g_sobrancelhas_choro', y=-246), None)),
    boca=('ge_sorriso', -34, *[(q+k, dict(sy=(.55, 1)[i % 2]), None) for i, k in enumerate(range(9, 36, 4))], (OLHA+6, dict(sym='g_boca', sy=1, y=-40), None), (CAI, dict(sym='ge_boca_o', sx=.8, sy=.75, y=-30), None)))
suor('F_', H, ((CAI+4, -126), (CAI+14, 126)), G0)
s = .6; MX = 706; FY = 640
raiz = [(q, dict(x=MX, y=FY, sx=s, sy=s, r=0), None), (OLHA+4, {}, 'QuadInOut'), (MORDE-1, dict(x=MX-42), None), (ARRANCA-3, {}, 'QuadIn'), (ARRANCA, dict(x=MX+16, r=1.5), 'QuadOut'), (ARRANCA+5, dict(x=MX, r=0), None), (PULA-2, dict(sy=s*.94), 'QuadOut'), (PULA+3, dict(y=FY-112, sy=s*1.03), 'QuadIn'), (CAI-1, dict(y=FY-74, sy=s), 'QuadIn'), (CAI+1, dict(y=FY-82, sy=s*.95), 'QuadOut'), (CAI+5, dict(y=FY-78, sy=s), None),
    (VAI, {}, 'QuadIn'), (VAI+13, dict(x=430, y=FY-78, r=0), 'Linear'), (VAI+17, dict(x=330, y=FY-58, r=-14), 'Linear'), (G0-1, dict(x=235, y=FY-14, r=-24), None)]
cab_f = [(q, dict(r=0), None), (ESCADA, {}, 'SineInOut'), (ESCADA+5, dict(r=-10), None), (OLHA, {}, 'SineInOut'), (OLHA+5, dict(r=12), None), (MORDE-4, {}, 'QuadInOut'), (MORDE, dict(r=24), None), (ARRANCA-3, {}, 'QuadIn'), (ARRANCA, dict(r=-4), 'QuadOut'), (SOLTA, dict(r=6), 'QuadInOut'), (SOLTA+3, dict(r=-12), 'SineInOut'), (CAI, dict(r=0), None), (VAI+13, {}, 'Linear'), (G0-1, dict(r=20), None)]
K('F_quadro', 'quadro', F0, CAI, [(q, dict(x=270, y=328, sx=.82, sy=.82, r=-3), None), (MORDE, {}, 'SineInOut'), (ARRANCA-2, dict(r=6), 'QuadOut'), (ARRANCA+1, dict(x=350, y=404, r=-22), 'SineInOut'), (SOLTA, dict(x=364, y=380, r=-10), 'QuadOut'), (SOLTA+4, dict(x=470, y=400, r=60, sx=1, sy=.8), 'QuadIn'), (CAI-3, dict(x=690, y=600, r=180, sx=1.3, sy=.5), None)])
mimosa('F_mi', F0, G0, raiz, cab_f, pup=[(ESCADA, -14, 8, None), (OLHA, -14, -3, None), (CAI+6, 0, 0, None)], masca=[(q+4, ESCADA), (CAI+4, G0)], pisca=[q+12, CAI+7], samb=True, esqui=[(CAI-3, dict(x=0, y=48, sx=.9, sy=.9), 'QuadOut'), (CAI+1, dict(sx=1, sy=1), None)])
K('F_balao', 'bal_desce', q+8, OLHA+10, [(q+8, dict(x=836, y=182, sx=.2, sy=.2), 'BackOut'), (q+14, dict(sx=1, sy=1), None)])
legenda('F_legenda', 'leg_demissao', F0, F0+50, y=52)
K('F_cursor', 'cursor', CAI+2, G0, [(CAI+2, dict(x=560, y=790, sx=1.1, sy=1.1), 'QuadInOut'), (VAI-4, dict(x=330, y=560), 'SineInOut'), (VAI+6, dict(x=200, y=520), None)])

# ------------------------------------------------ G: a descida. A camera segue a vaca; o predio e um desenho so
q = G0; XE, XD, Y0, DY = -600, 600, -1000, 540; S = .56; BRECA, MEDALHA = q+90, q+100
def traj(k):      # quadro -> (x, y no predio, inclinacao, lado: 1 = virada para a esquerda, onde ela fica na tela)
    ang = math.degrees(math.atan2(DY, XD-XE)); seg = [(0, 5, 760, XD, Y0, Y0, 1), (5, 31, XD, XE, Y0, Y0+DY, 1), (31, 39, XE, XE, Y0+DY, Y0+DY, 0), (39, 63, XE, XD, Y0+DY, Y0+2*DY, -1), (63, 70, XD, XD, Y0+2*DY, Y0+2*DY, 0), (70, 90, XD, XE, Y0+2*DY, Y0+3*DY, 1), (90, 100, XE, -1290, Y0+3*DY, Y0+3*DY, 1), (100, 200, -1290, -1290, Y0+3*DY, Y0+3*DY, 1)]
    for i, (a, b, x0, x1, y0, y1, l) in enumerate(seg):
        if k < b: break
    u = (k-a)/(b-a); lado = l
    if l == 0:    # curva no patamar: escorrega ate a parede e volta
        d = -1 if x0 < 0 else 1; x = x0 + d*230*math.sin(math.pi*u); y = y0; f = math.cos(math.pi*u)*(1 if d < 0 else -1); lado = f if abs(f) > .12 else .12*(1 if f >= 0 else -1); r = 0
    else:
        if i == 6: u = 1 - (1-u)**2.2
        x = x0 + (x1-x0)*u; y = y0 + (y1-y0)*u; r = 0 if y0 == y1 else (-ang if x1 < x0 else ang)
    return x, y, r, lado
chaves = [0] + list(range(2, 104, 2)); mundo, vaca, cabg = [], [], []
G_SWAY = [traj(k) for k in range(0, 124)]
def tela(k):     # a tela anda macia: media dos lados em volta
    v = [G_SWAY[max(0, min(123, j))][3] for j in range(k-7, k+8)]; return 640 + 130*sum(v)/len(v)
for k in chaves:
    x, y, r, l = traj(k); ultimo = k == chaves[-1]; tx = tela(k); ty = 470; desce_ = 5 <= k < 31 or 39 <= k < 63 or 70 <= k < 90
    t = (k-5)/26 if k < 31 else (k-39)/24 if k < 63 else (k-70)/20
    bal = math.sin(t*3*math.pi) if desce_ else 0          # slalom: 3 portoes por lance, alternando perto e longe
    rm = sum(traj(min(123, max(0, k+j)))[2] for j in (-1, 0, 1))/3; treme = (3 if (k//2) % 2 else -3) if desce_ else 0
    e = S*(1 + .07*bal); py = ty - 48 + 26*bal + treme
    mundo.append((q+k, dict(x=tx-x, y=ty-y), None if ultimo else 'Linear')); lx = l if abs(l) < 1 else (1 if l > 0 else -1)
    vaca.append((q+k, dict(x=tx, y=py, sx=e*lx, sy=e, r=rm + 5*bal*(1 if lx > 0 else -1)*-1), None if ultimo else 'Linear'))
    cabg.append((q+k, dict(r=-(rm + 5*bal*(1 if lx > 0 else -1)*-1)*(1 if lx > 0 else -1)*.95), None if ultimo else 'Linear'))
K('G_predio', 'cen_predio', G0, H0, mundo)
def portao(nome, t, perto, sym, lance, ini=G0, fim=H0):   # portao no degrau; vibra quando ela passa
    a, b, x0, x1 = ((5, 31, XD, XE), (39, 63, XE, XD), (70, 90, XD, XE))[lance]; x = x0 + (x1-x0)*t; y = Y0 + lance*DY + DY*t; k = q + round(a + (b-a)*t); d = -1 if x1 < x0 else 1
    base = dict(x=x, y=y + (46 if perto else -4), sx=1.1 if perto else .92, sy=1.1 if perto else .92)
    bal = [(k, 0, 'QuadOut'), (k+3, 14*d, 'QuadInOut'), (k+7, -8*d, 'QuadInOut'), (k+11, 0, None)]
    K(nome, sym, ini, fim, [(ini, dict(**base, r=0), None)] + [(a, dict(r=r), c_) for a, r, c_ in bal if ini < a < fim], 'G_predio')
VEZ = ((q, q+35), (q+35, q+66), (q+66, H0)); LUGAR = ((.22, .78), (.12, .72), (.26, .9)); COR = ('gate_m', 'gate_a', 'gate_m')
# os portoes de perto so ficam na frente dela no lance em que ela esta; nos outros, atras
for n in range(3): portao(f'G_longe{n}', .5, False, ('gate_a', 'gate_m', 'gate_a')[n], n)
for n in range(3):
    for i, t in enumerate(LUGAR[n]):
        if VEZ[n][0] > G0: portao(f'G_antes{n}{i}', t, True, COR[n], n, G0, VEZ[n][0])
        if VEZ[n][1] < H0: portao(f'G_depois{n}{i}', t, True, COR[n], n, VEZ[n][1], H0)
K('G_tz', 'tz_todo', G0, H0, [(q, dict(x=-960, y=Y0+DY+2, sx=.52, sy=.52), None)], 'G_predio')
esq = [(q, dict(x=0, y=48), None)] + [(q+k, dict(sx=-1 if traj(k)[3] < 0 else 1), None) for k in range(2, 104, 2) if (traj(k)[3] < 0) != (traj(k-2)[3] < 0)]
mimosa('G_mi', G0, H0, vaca, cabg, masca=[(q+3, MEDALHA-4), (MEDALHA+8, H0-3)], pisca=[q+50, MEDALHA+9], rabo=[(q+3, dict(r=-34), 'SineInOut')] + vai(q+8, BRECA, 6, -44, -26, 'r') + [(BRECA+4, dict(r=16), 'QuadInOut'), (BRECA+12, dict(r=0), None)], medalha=MEDALHA, esqui=esq,
    sino=[(k, dict(r=(24, 8)[i % 2]), 'SineInOut') for i, k in enumerate(range(q+4, BRECA, 6))] + [(BRECA+2, dict(r=-20), 'QuadInOut'), (BRECA+7, dict(r=0), None)])
for n in range(3):
    for i, t in enumerate(LUGAR[n]): portao(f'G_perto{n}{i}', t, True, COR[n], n, *VEZ[n])
sorte = random.Random(10)
for i in range(22):     # na freada, sobe uma neve de papel de escritorio
    k = BRECA + 1 + i//3; a = math.radians(sorte.uniform(100, 165)); v = sorte.uniform(15, 30); x0, y0 = tela(98) - 170, 470; f = min(H0, k+22); d = f-1-k
    pos = lambda t: dict(x=x0 + v*math.cos(a)*t, y=y0 - v*math.sin(a)*t + 1.15*t*t, r=sorte.uniform(-20, 20)*t)
    K(f'G_neve{i}', f'neve{i % 3}', k, f, [(k, dict(**pos(0), sx=.8, sy=.8), 'Linear')] + [(k+t, pos(t), 'Linear') for t in range(3, d-1, 3)] + [(f-1, pos(d), None)])
# o sino cai, a medalha chega na ponta do cursor
xs = tela(103); yp = 422; nx, ny = xs + (312-560)*S, yp - (746-456)*S
K('G_medalha', 'medalha', BRECA+2, MEDALHA, [(BRECA+2, dict(x=nx-260, y=-60, sx=.62, sy=.62, r=0), 'QuadOut'), (MEDALHA-1, dict(x=nx, y=ny+30, r=6), None)])
K('G_cursor', 'cursor', BRECA+2, H0, [(BRECA+2, dict(x=nx-280, y=-42, sx=1.15, sy=1.15), 'QuadOut'), (MEDALHA-1, dict(x=nx-14, y=ny+48), None), (MEDALHA+3, {}, 'QuadInOut'), (MEDALHA+11, dict(x=nx-300, y=ny-170), None)])
K('G_placar', 'placar', G0, BRECA+6, [(q, dict(x=330, y=640, sx=.86, sy=.86), None)]); FIXAS.append('G_placar')
K('G_tempo', 'tempo0', G0, BRECA+6, [(q, dict(x=330, y=640, sx=.86, sy=.86), None)] + [(q+7*i, dict(sym=f'tempo{i}'), None) for i in range(1, 14)]); FIXAS.append('G_tempo')
K('G_ouro', 'ouro', BRECA+6, H0, [(BRECA+6, dict(x=330, y=626, sx=.6, sy=.6), 'BackOut'), (BRECA+12, dict(sx=1, sy=1, x=370), None)]); FIXAS.append('G_ouro')

# ------------------------------------------------ H: sem ela, acaba o queijo; Minas e uma venda, e baixa a porta
q = H0; SOME, PAES, PORTA = q+14, (q+26, q+31, q+36), q+48
K('H_fundo', 'cen_minas', H0, I0, [(q, dict(x=640, y=360), None)])
K('H_fi', 'fi_corpo', H0, I0, [(q, dict(x=640, y=562, sx=.73, sy=.73), 'SineInOut'), (SOME, dict(sy=.71), 'QuadOut'), (SOME+4, dict(sy=.74), 'SineInOut'), (SOME+10, dict(sy=.73), None)]); K('H_fi_cab', 'fi_cab', H0, I0, [(q, dict(x=0, y=-136, r=0), 'SineInOut'), (SOME+1, dict(r=-7), None), (PAES[0], {}, 'QuadInOut'), (PAES[1], dict(r=7), None)], 'H_fi')
K('H_fi_boca', 'fi_sorriso', H0, I0, [(q, {}, None), (SOME+1, dict(sym='fi_o'), None)], 'H_fi_cab'); K('H_fi_olhos', 'fi_olhos_a', H0, I0, [(q, {}, None), (SOME-4, dict(sym='fi_olhos_c'), None), (PAES[0], dict(sym='fi_olhos_a'), None)], 'H_fi_cab'); K('H_fi_nariz', 'fi_nariz', H0, I0, [(q, {}, None)], 'H_fi_cab')
K('H_porta', 'porta_rolo', PORTA, I0, [(PORTA, dict(x=640, y=190), 'QuadIn'), (PORTA+6, dict(y=562), 'QuadOut'), (PORTA+9, dict(y=536), 'QuadIn'), (PORTA+12, dict(y=560), None)])
K('H_fechado', 'fechado', PORTA+7, I0, [(PORTA+7, dict(x=640, y=300, sx=.3, sy=.3, r=0), 'BackOut'), (PORTA+12, dict(y=400, sx=1, sy=1, r=7), 'SineInOut'), (PORTA+18, dict(r=-4), 'SineInOut'), (PORTA+24, dict(r=2), 'SineInOut'), (PORTA+30, dict(r=0), None)])
K('H_fachada', 'fachada', H0, I0, [(q, dict(x=640, y=360), None)])
K('H_prato1', 'prato', H0, I0, [(q, dict(x=360, y=552), None)]); K('H_prato2', 'prato', H0, I0, [(q, dict(x=920, y=552), None)])
K('H_queijo', 'queijo', H0, SOME+1, [(q, dict(x=360, y=546), None), (SOME-4, {}, 'QuadIn'), (SOME, dict(sx=.2, sy=.2, y=530), None)])
for i, (x, y) in enumerate(((876, 544), (964, 544), (920, 494))): K(f'H_pao{i}', 'pao', H0, PAES[2-i]+1, [(q, dict(x=x, y=y), None), (PAES[2-i]-3, {}, 'QuadIn'), (PAES[2-i], dict(sx=.2, sy=.2), None)])
for i, (k, x, y) in enumerate(((SOME, 360, 510), (PAES[0], 920, 470), (PAES[1], 964, 520), (PAES[2], 876, 520))): K(f'H_ploc{i}', 'ploc', k, k+6, [(k, dict(x=x, y=y, sx=.5, sy=.5), 'QuadOut'), (k+5, dict(sx=1.1, sy=1.1), None)])
legenda('H_leg1', 'leg_19', H0, PORTA-2); legenda('H_leg2', 'leg_20', PORTA-2, I0)

# ------------------------------------------------ I: meia-noite. O queijo era o calco do mundo
q = I0; TIRA, TOMBA = q+14, q+20
K('I_fundo', 'cen_espaco', I0, J0, [(q, dict(x=640, y=360, sx=1.04, sy=1.04), None)]); K('I_prat', 'prateleira', I0, J0, [(q, dict(x=640, y=610), None)])
K('I_calco', 'calco', I0, TIRA+9, [(q, dict(x=640, y=606, sx=.86, sy=.86, r=0), None), (TIRA-4, {}, 'QuadIn'), (TIRA, dict(x=670), 'Linear'), (TIRA+8, dict(x=1500, r=40), None)])
K('I_globo', 'terra_globo', I0, J0, [(q, dict(x=640, y=322, sx=.78, sy=.78, r=0), None), (TIRA+1, {}, 'QuadIn'), (TOMBA, dict(y=430, sy=.68, sx=.84), 'QuadOut'), (TOMBA+4, dict(y=420, sx=.77, sy=.79), 'QuadInOut'), (TOMBA+7, dict(y=424, sx=.78, sy=.78, r=0), 'QuadIn'), (J0-1, dict(x=130, r=-150), None)])
K('I_pup', 'globo_pup', I0, J0, [(q, dict(x=0, y=-48), None), (q+6, dict(y=-34), None), (TIRA, dict(x=16, y=-38), None), (TOMBA, dict(x=-16, y=-48), None)], 'I_globo')
legenda('I_leg', 'leg_00', I0, J0)

# ------------------------------------------------ J: o pasto. Ela aponta o balde; ele segura, e produz uma gota
q = J0; APONTA, PEGA, PINGA = q+10, q+26, q+45
K('J_fundo', 'cen_pasto', J0, N, [(q, dict(x=640, y=360), None)])
gs = .7; gx, gy = 330, 690; ALCA = (380, 520); bx, by = 552, 686     # alca, no desenho dele; balde, no chao
def balde_em(q0, q1): return [(q0, dict(x=bx, y=by, sx=.95, sy=.95, r=0), 'QuadInOut'), (q0+2, dict(x=bx-16, y=by-22, r=-6), 'SineInOut'), (q1, dict(x=gx, y=gy-3, r=0), None)]
H = chefe('J_g', J0, N, gx, gy, gs, corpo=[(q+8, dict(sy=gs*.985), 'SineInOut'), (q+18, dict(sy=gs), None), (PEGA-6, {}, 'QuadInOut'), (PEGA, dict(r=5), 'QuadInOut'), (PEGA+8, dict(r=0), None)],
    cabeca=[(q+8, dict(r=3), 'SineInOut'), (APONTA+4, dict(r=6), 'SineInOut'), (PEGA+8, dict(r=0), None), (PINGA+10, {}, 'SineInOut'), (PINGA+16, dict(r=4), None)], olhos=('g_olhos_nervosos', (PINGA+10, dict(sym='g_olhos_marejados'), None)), pup=None,
    sobr=('g_sobrancelhas_choro', -226), boca=('g_boca_tremida', -34, (PINGA+12, dict(sym='ge_sorriso', y=-34), None)), pend='', antes=lambda p: K('J_sino', 'ge_sino', J0, N, [(q, dict(x=2, y=-316, r=0), 'SineInOut'), (PEGA, dict(r=8), 'SineInOut'), (PEGA+8, dict(r=-8), 'SineInOut'), (PEGA+15, dict(r=3), 'SineInOut'), (PEGA+21, dict(r=0), None)], p))
K('J_pup', 'g_pupilas', J0, PINGA+10, [(q, dict(x=12, y=-182), None), (APONTA+3, dict(x=12, y=-172), None), (PEGA+8, dict(x=0, y=-168), None)], 'J_gcab')
raizj = [(q, dict(x=960, y=690, sx=.64, sy=.64, r=0), None)]
mimosa('J_mi', J0, N, raizj, [(q, dict(r=0), None), (APONTA, {}, 'SineInOut'), (APONTA+5, dict(r=-7), None), (PEGA+10, {}, 'SineInOut'), (PEGA+17, dict(r=0), None)], pup=[(APONTA, -14, 6, None), (PEGA+14, 0, 0, None)], masca=[(q+3, q+10), (PEGA+14, N-2)], pisca=[PINGA+17], medalha=J0,
    pata=[(APONTA, {}, 'BackOut'), (APONTA+6, dict(r=62), None), (PEGA+8, {}, 'QuadInOut'), (PEGA+14, dict(r=0), None)])
K('J_balde', 'balde', J0, N, [(q, dict(x=bx, y=by, sx=.95, sy=.95, r=0), None)] + balde_em(PEGA, PEGA+8)); K('J_alca', 'alca', J0, N, [(q, dict(x=0, y=-118), None), (PEGA+2, {}, 'QuadIn'), (PEGA+8, dict(sy=-.6), None)], 'J_balde')
bracog('J_bE', 'E', J0, N, [(q, (430, 560)), (PEGA-8, (430, 560)), (PEGA, (676, 540)), (PEGA+8, (478, 606))], 'J_g'); bracog('J_bD', 'D', J0, N, [(q, (330, 560)), (PEGA, (330, 560)), (PEGA+8, (282, 606))], 'J_g')
hx, hy = gx, gy - 340*gs
K('J_gota', 'g_gota', PINGA-12, PINGA+1, [(PINGA-12, dict(x=hx+98, y=hy-170, sx=.2, sy=.2), 'BackOut'), (PINGA-6, dict(sx=1.15, sy=1.15), 'QuadIn'), (PINGA-3, dict(x=hx+92, y=hy-60), 'Linear'), (PINGA, dict(x=hx+30, y=560), None)])
K('J_plic', 'ploc', PINGA, PINGA+8, [(PINGA, dict(x=gx+20, y=545, sx=.4, sy=.4), 'QuadOut'), (PINGA+7, dict(sx=1, sy=1), None)])
for i, (dx, dy) in enumerate(((-86, -40), (10, -92), (100, -46))): K(f'J_resp{i}', 'g_gota', PINGA+1, PINGA+12, [(PINGA+1, dict(x=gx+16, y=556, sx=.35, sy=.35), 'QuadOut'), (PINGA+6, dict(x=gx+16+dx*.7, y=556+dy, sx=.6, sy=.6), 'QuadIn'), (PINGA+11, dict(x=gx+16+dx, y=600, sx=.4, sy=.4), None)])
legenda('J_leg', 'leg_produz', PINGA-6, N)

# ------------------------------------------------ camera
def pancada(q, f=5): return [(q, 101, 0, f), (q+2, 100, 0, -f*.5), (q+4, 100, 0, 0)]
c.camera(sorted([(0, 100, 0, 0), (C0+25, 103, 0, 7), (C0+27, 102, 0, -4), (C0+29, 100, 0, 0)] + pancada(TRANCA[2]) + pancada(PORTA+6, 7) + pancada(TOMBA, 8)))
for n in FIXAS: c.a('layer.set_attached', layer=c.cam[n], attached=True)
print('camadas', len(c.cam), 'chaves', c.chaves)
c.salva()
