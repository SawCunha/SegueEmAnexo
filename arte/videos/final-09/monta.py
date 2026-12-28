#!/usr/bin/env python3
"""Monta o final 9, Sem RH (o e-mail perfeito), no AniCraft. 1280x720, 24 quadros/s, 720 quadros (30 s), sem som.
Rode por refaz.sh. O resultado editavel e final-09.anicraft; mexer no tempo = mudar os numeros abaixo (e os de som.py)."""
import math, os, sys, tempfile
AQUI = os.path.dirname(os.path.abspath(__file__)); ARTE = os.path.dirname(os.path.dirname(AQUI))
sys.path.insert(0, ARTE + '/ferramentas')
from anicraft import Cena
from partes import recorta
from pecas import VIRG, CASAS, NS, NF
# A o e-mail perfeito, B plantao, C as virgulas, D puxa a camera, E a mesa vazia, F a setinha, G as casas, H o chefe fecha o notebook
N = 720; A0, B0, C0, D0, E0, F0, G0, H0 = 0, 60, 106, 210, 262, 376, 520, 624
c = Cena(AQUI + '/final-09.anicraft', 1280, 720, 24, N)
P = AQUI + '/pecas/'; P7 = f'{ARTE}/videos/final-07/pecas/'; T = tempfile.mkdtemp() + '/'
for n in 'cen_email cena_anexo tarja_robo cen_conta cen_tela cen_casas'.split(): c.lib(n, P + n + '.svg')
for n in 'cursor carimbo holofote'.split(): c.lib(n, P7 + n + '.svg')
for n in 'plantao sala_chefe'.split(): c.lib(n, f'{ARTE}/cenario/{n}.svg')
c.lib('foto1', AQUI + '/foto1-ruim.jpg'); GE = f'{ARTE}/personagens/seu-geraldao.svg'; GX = P7 + 'geraldao_extras.svg'
def parte(nome, arq, grupos, pivo, sem=(), troca=()):
    recorta(arq, grupos, pivo, T + nome + '.svg', sem); s = open(T + nome + '.svg').read()
    for a, b in troca: s = s.replace(a, b)
    open(T + nome + '.svg', 'w').write(s); c.lib(nome, T + nome + '.svg')
for n in ("""leg_virg leg_mesa leg_vazia leg_cursor bal_puxa bal_licenca h1759 h1800 anexo bt_enviar bt_enviado marca bancada ea_corpo ea_cab eb_corpo eb_cab e_pup e_boca lupa ea_mao mesa luz_tela noitinha hud_ala hud_zoom linhas ampulheta""".split()
    + [f'{a}{i}' for a, m in (('n', 8), ('vara', 7), ('pega', 6), ('fecha', NF), ('seta', NS), ('mor', 4)) for i in range(m)]): parte(n, P + 'extras.svg', [n], (0, 0))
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

# ------------------------------------------------ A: o e-mail inteiro. Anexa, envia, e fica tudo quieto
PEGA, SOLTA, CLICA = 4, 20, 34
K('A_tela', 'cen_email', A0, B0, [(0, dict(x=640, y=360), None)])
K('A_hora', 'h1759', A0, B0, [(0, dict(x=1116, y=81), None), (CLICA+6, dict(sym='h1800'), None)])
K('A_botao', 'bt_enviar', A0, B0, [(0, dict(x=1060, y=568), None), (CLICA, dict(sx=.94, sy=.92), None), (CLICA+3, dict(sx=1, sy=1), None), (CLICA+6, dict(sym='bt_enviado'), None)])
K('A_anexo', 'anexo', A0, B0, [(0, dict(x=975, y=494, r=0), None), (PEGA, dict(r=-3), 'SineInOut'), (SOLTA-3, dict(x=350, y=560), 'QuadOut'), (SOLTA, dict(x=342, y=568, r=0), None)])
K('A_cursor', 'cursor', A0, B0, [(0, dict(x=1080, y=536, sx=1.15, sy=1.15), 'QuadOut'), (PEGA, dict(x=1035, y=498), 'SineInOut'), (SOLTA-3, dict(x=410, y=564), 'QuadOut'), (SOLTA, dict(x=402, y=572), None), (SOLTA+3, {}, 'QuadInOut'), (CLICA-2, dict(x=1080, y=572), None), (CLICA, dict(sx=1, sy=1), None), (CLICA+3, dict(sx=1.15, sy=1.15), 'SineInOut'), (CLICA+14, dict(x=1150, y=618), None)])

# ------------------------------------------------ B: plantao (mesmos tempos do final 7)
K('B_estudio', 'plantao', B0, C0, [(B0, dict(x=640, y=360, sx=1.05, sy=1.05), None)]); K('B_cena', 'cena_anexo', B0, C0, [(B0, dict(x=436, y=268, sx=.9, sy=.9, r=-1), 'Linear'), (C0-1, dict(sx=.97, sy=.97), None)])
gs = .84; H = chefe('B_g', B0, C0, 1030, 760, gs, corpo=vai(B0+8, C0, 8, gs*1.012, gs, 'sy'), cabeca=[(B0+k, dict(r=r), 'SineInOut') for k, r in ((6, -2), (18, 2), (30, -2), (42, 2))], olhos=('g_olhos_nervosos',),
    pup=[(B0, dict(x=-16, y=-180), None), (B0+12, {}, 'QuadInOut'), (B0+16, dict(x=13), None), (B0+26, dict(sx=.8, sy=.8), 'QuadInOut'), (B0+30, dict(x=-17), None), (B0+40, {}, 'QuadInOut'), (B0+44, dict(x=8), None)], sobr=('g_sobrancelhas_choro', -224), boca=('g_boca_tremida', -34, *vai(B0+3, C0, 3, 2, -2, 'x', None)))
suor('B_', H, ((B0, -120), (B0+12, 128), (B0+24, -132), (B0+34, 118)), C0)
K('B_holofote', 'holofote', B0, C0, [(B0, dict(x=560, y=-60, r=34), 'SineInOut'), (B0+26, dict(r=-34), 'SineInOut'), (C0-1, dict(r=20), None)])
K('B_carimbo', 'carimbo', B0+20, C0, [(B0+20, dict(x=430, y=162, sx=2.3, sy=2.3, r=-3, a=0), 'QuadIn'), (B0+25, dict(sx=.98, sy=.98, r=-13, a=100), 'QuadOut'), (B0+28, dict(sx=1.12, sy=1.12, r=-11), 'QuadInOut'), (B0+31, dict(sx=1.06, sy=1.06, r=-12), None)])
K('B_tarja', 'tarja_robo', B0, C0, [(B0, dict(x=640, y=860), 'BackOut'), (B0+9, dict(y=612), None)]); FIXAS.append('B_tarja')

# ------------------------------------------------ C: sete virgulas, uma por uma
q = C0; CONTA = [q+7+6*i for i in range(7)]; LEG = CONTA[-1]+5
K('C_fundo', 'cen_conta', C0, D0, [(q, dict(x=640, y=360), None)])
K('C_n', 'n0', C0, D0, [(q, dict(x=1115, y=196), None)] + [k for i, t in enumerate(CONTA) for k in ((t, dict(sym=f'n{i+1}', sx=1.14, sy=1.14), 'QuadOut'), (t+4, dict(sx=1, sy=1), None))])
for i, (t, v) in enumerate(zip(CONTA, VIRG)): K(f'C_m{i}', 'marca', t, D0, [(t, dict(x=v[0], y=v[1]+2, sx=1.7, sy=1.7), 'QuadOut'), (t+3, dict(sx=1, sy=1), None)])
def especialista(p, x, y, s, corpo, cab, boca_y, quando):
    K(p + 'corpo', corpo, C0, D0, [(q, dict(x=x, y=y, sx=s, sy=s), None)])
    giro = [(t, dict(r=(-3 if VIRG[i][0] < x else 3)), None if i < 6 else 'SineInOut') for i, t in enumerate(CONTA)]
    K(p + 'cab', cab, C0, D0, [(q, dict(x=0, y=-8, r=0), None)] + giro + [(LEG+4, dict(r=0), 'SineInOut'), (LEG+10, dict(y=8), 'SineInOut'), (LEG+16, dict(y=-8), 'SineInOut'), (LEG+22, dict(y=6), 'SineInOut'), (LEG+28, dict(y=-8), None)], p + 'corpo')
    pp = []
    for i, t in enumerate(CONTA): dx, dy = VIRG[i][0]-x, VIRG[i][1]-y; d = math.hypot(dx, dy); pp.append((t-1, dict(x=13*dx/d, y=13*dy/d), None))
    K(p + 'pup', 'e_pup', C0, D0, [(q, dict(x=0, y=-12), None)] + pp + [(LEG+4, dict(x=0, y=0), None)], p + 'cab')
    if boca_y is not None: K(p + 'boca', 'e_boca', C0, D0, [(q, dict(x=0, y=boca_y, sy=.3), None)] + [k for t in quando for k in ((t, dict(sy=1), None), (t+3, dict(sy=.3), None))], p + 'cab')
especialista('C_ea_', 230, 572, .76, 'ea_corpo', 'ea_cab', None, ())
especialista('C_eb_', 860, 572, .76, 'eb_corpo', 'eb_cab', None, ())
K('C_lupa', 'lupa', C0, D0, [(q, dict(x=700, y=500, sx=.8, sy=.8, r=-6), 'SineInOut')] + [(t, dict(x=690 + 14*(-1)**i, y=500 - 5*(i % 3), r=-8 + 3*(i % 3)), 'SineInOut') for i, t in enumerate(CONTA)] + [(LEG+6, dict(x=700, y=506, r=-4), None)])
K('C_vara', 'vara0', C0+3, LEG+4, [(C0+3, dict(x=0, y=0), None)] + [(t-1, dict(sym=f'vara{i}'), None) for i, t in enumerate(CONTA) if i])
K('C_mao', 'ea_mao', C0, D0, [(q, dict(x=350, y=560, sx=.82, sy=.82), None), (LEG+4, {}, 'QuadIn'), (LEG+10, dict(y=700), None)])
K('C_banc', 'bancada', C0, D0, [(q, dict(x=640, y=600), None)])
legenda('C_leg', 'leg_virg', LEG, D0, y=662, de=800)

# ------------------------------------------------ D e H: o chefe e o notebook
GSC, GX_, GY_, MESA_Y = .9, 640, 760, 636
def sala(p, ini, fim, noite):
    K(p + 'sala', 'sala_chefe', ini, fim, [(ini, dict(x=640, y=360), None)])
    if noite: K(p + 'noite', 'noitinha', ini, fim, [(ini, dict(x=640, y=360), None)])
q = D0; sala('D_', D0, E0, False)
H = chefe('D_g', D0, E0, GX_, GY_, GSC, corpo=[(q+4, dict(sy=GSC*1.03), 'QuadOut'), (q+10, dict(sy=GSC), None)], cabeca=[(q+3, dict(r=-4), 'QuadInOut')] + [(q+7+5*i, dict(r=(3, -3)[i % 2]), 'SineInOut') for i in range(4)] + [(q+30, dict(r=0), None)],
    boca=('g_boca', -40, *[(q+4+3*i, dict(sy=(.5, 1)[i % 2]), None) for i in range(7)]), pend='')
K('D_mesa', 'mesa', D0, E0, [(q, dict(x=640, y=MESA_Y), None)]); K('D_note', 'pega0', D0, E0, [(q, dict(x=640, y=MESA_Y), None)])
K('D_balao', 'bal_puxa', D0, E0, [(q, dict(x=300, y=230, sx=.3, sy=.3), 'BackOut'), (q+5, dict(sx=1.05, sy=1.05), None)])

# ------------------------------------------------ E: a mesa, a caneca, a cadeira. Na tela, uma setinha se mexe sozinha
q = E0; TX, TY = 889, 268; ZE = 1.10
K('E_foto', 'foto1', E0, F0, [(q, dict(x=640, y=360), None)])
anda = [(0, -70, 24), (12, 30, -34), (22, 64, 10), (34, 64, 10), (48, -40, -20), (58, -74, 30), (70, -74, 30), (84, 20, 26), (96, 52, -30), (113, 40, 0)]
K('E_seta', 'seta0', E0, F0, [(q+t, dict(x=TX+x, y=TY+y, sx=.2, sy=.2), 'SineInOut' if i < len(anda)-1 else None) for i, (t, x, y) in enumerate(anda)])
K('E_linhas', 'linhas', E0, F0, [(q, dict(x=640, y=360), None)]); K('E_hud', 'hud_ala', E0, F0, [(q, dict(x=640, y=360), None)]); FIXAS.extend(('E_linhas', 'E_hud'))
legenda('E_leg1', 'leg_mesa', q+2, q+57, y=626, de=800); legenda('E_leg2', 'leg_vazia', q+59, F0, y=626, de=800)

# ------------------------------------------------ F: ela para. Vira devagar. Silencio
PARA_F, VIRA_F, FALA_F = F0+22, F0+44, F0+90
K('F_tela', 'cen_tela', F0, G0, [(F0, dict(x=640, y=360), None)])
K('F_seta', 'seta0', F0, G0, [(F0, dict(x=560, y=250, sx=.8, sy=.8), 'SineInOut'), (F0+9, dict(x=800, y=400), 'SineInOut'), (PARA_F, dict(x=640, y=290), None)]
    + [(VIRA_F+2*i, dict(sym=f'seta{i}', sx=.8+.32*i/(NS-1), sy=.8+.32*i/(NS-1)), None) for i in range(1, NS)])
K('F_linhas', 'linhas', F0, G0, [(F0, dict(x=640, y=360), None)]); K('F_hud', 'hud_zoom', F0, G0, [(F0, dict(x=640, y=360), None)])
K('F_leg', 'leg_cursor', FALA_F, G0, [(FALA_F, dict(x=640, y=622, a=0), 'Linear'), (FALA_F+7, dict(a=100), None)])

# ------------------------------------------------ G: em todas as casas, ao mesmo tempo. O computador lento chega depois, sem pressa
PARA_G, VIRA_G = G0+24, G0+38; LENTA = 9; CHEGA = G0+76
K('G_casas', 'cen_casas', G0, H0, [(G0, dict(x=640, y=360), None)])
for i, (x, y) in enumerate(CASAS):
    X, Y, s = x, y-86, .21; f1, f2 = 6.28*i*.37, 6.28*i*.61
    if i == LENTA:
        K(f'G_amp', 'ampulheta', G0, CHEGA, [(G0+k*18, dict(x=X, y=Y+4, r=180*(k % 2)), None) for k in range(4)])
        K(f'G_s{i}', 'seta0', CHEGA, H0, [(CHEGA, dict(x=X, y=Y, sx=s, sy=s), None)] + [(CHEGA+5+j, dict(sym=f'seta{2*j+1}', sx=s*(1+.3*j/9), sy=s*(1+.3*j/9)), None) for j in range(NS//2)]); continue
    pos = [(G0+6*k, dict(x=X+40*math.sin(f1+k*1.5), y=Y+18*math.sin(f2+k*1.9), sx=s, sy=s), 'SineInOut') for k in range(4)] + [(PARA_G, dict(x=X+(-14, 10, 0)[i % 3], y=Y), None)]
    K(f'G_s{i}', 'seta0', G0, H0, pos + [(VIRA_G+2*j, dict(sym=f'seta{min(NS-1, round(j*(NS-1)/14))}', sx=s*(1+.3*j/14), sy=s*(1+.3*j/14)), None) for j in range(1, 15)])
for m, (i, dx) in enumerate(((1, 66), (4, -64), (6, 66), (8, -62))):       # quem mora la. So a cabeca acompanha
    x, y = CASAS[i]; K(f'G_mor{m}', f'mor{m}', G0, H0, [(G0, dict(x=x+dx, y=y-44, sx=.86, sy=.86, r=0), None), (VIRA_G+20+3*m, {}, 'SineInOut'), (VIRA_G+30+3*m, dict(r=(9, -9)[dx > 0]), None)])

# ------------------------------------------------ H: com muita educacao
q = H0; PEDE, MAO, DESCE = q+7, q+24, q+34; FECHOU = DESCE + 2*(NF-1)
sala('H_', H0, N, True)
H = chefe('H_g', H0, N, GX_, GY_, GSC, cabeca=[(PEDE, dict(r=0), 'SineInOut'), (PEDE+7, dict(r=5), None), (MAO-6, {}, 'SineInOut'), (MAO, dict(r=0), None), (DESCE+4, dict(y=-340), 'SineInOut'), (FECHOU-3, dict(y=-322), 'SineInOut'), (FECHOU+7, dict(y=-340), None)],
    olhos=('g_olhos_nervosos',), pup=[(q, dict(x=-2, y=-164), None), (PEDE, dict(y=-172), None), (DESCE, dict(y=-162), None), (FECHOU+3, dict(y=-180), None), (FECHOU+7, dict(x=-18), None)],
    sobr=('g_sobrancelhas_choro', -224), boca=('g_boca_tremida', -34, *[(PEDE+3*i, dict(sym=('g_boca', 'g_boca_tremida')[i % 2], sy=(.55, 1)[i % 2], y=(-40, -34)[i % 2]), None) for i in range(6)]), pend='')
K('H_mesa', 'mesa', H0, N, [(q, dict(x=640, y=MESA_Y), None)])
K('H_luz', 'luz_tela', H0, FECHOU, [(q, dict(x=640, y=400, sx=1.1, sy=1.1), None), (DESCE, {}, 'QuadIn'), (FECHOU-1, dict(y=560, sx=.9, sy=.2), None)])
K('H_note', 'pega0', H0, N, [(q, dict(x=640, y=MESA_Y), None)] + [(MAO+2*(i-1), dict(sym=f'pega{i}'), None) for i in range(1, 6)] + [(DESCE+2*i, dict(sym=f'fecha{i}'), None) for i in range(NF)])
K('H_escuro', 'noitinha', FECHOU, N, [(FECHOU, dict(x=640, y=360, a=60), None)])
K('H_balao', 'bal_licenca', PEDE, N, [(PEDE, dict(x=300, y=200, sx=.3, sy=.3), 'BackOut'), (PEDE+6, dict(sx=.96, sy=.96), None)])

# ------------------------------------------------ camera: so aproxima da tela da mesa (E) e abre das casas (G)
cam = [(0, 100, 0, 0), (B0+25, 103, 0, 7), (B0+27, 102, 0, -4), (B0+29, 100, 0, 0)]
for k in range(60, F0-E0): t = (k-60)/(F0-E0-61); t = t*t; cam.append((E0+k, 100+26*t, 122*t, -40*t))
for k in range(0, 17): t = k/16; t = t*t*(3-2*t); cam.append((G0+k, 330-230*t, 0, 20*(1-t)))
cam.append((H0, 100, 0, 0)); cam.append((F0, 100, 0, 0)); c.camera(sorted(cam))
for n in FIXAS: c.a('layer.set_attached', layer=c.cam[n], attached=True)
print('camadas', len(c.cam), 'chaves', c.chaves)
c.salva()
