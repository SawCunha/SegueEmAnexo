#!/usr/bin/env python3
"""Prévia dos quatro avisos: 1920x1080, 60 quadros/s, 1200 quadros (20 s). No jogo quem faz isto é a interface, com as peças de avisos/;
os números daqui (mola, boca, piscada, saída) servem de medida para ela. Editável: avisos.anicraft."""
import json, os, sys
AQUI = os.path.dirname(os.path.abspath(__file__)); ARTE = os.path.dirname(AQUI)
sys.path.insert(0, ARTE + '/ferramentas')
from anicraft import Cena
from desenha_avisos import ORDEM
AV = json.load(open(AQUI + '/avisos.json')); N = AV[-1]['tempo'][1]*60
c = Cena(AQUI + '/avisos.anicraft', 1920, 1080, 60, N); K = c.camada
c.lib('nulo', AQUI + '/pecas/nulo.svg'); c.lib('preto', AQUI + '/pecas/preto.svg')
for n in ('fundo', 'placa'): c.lib(n, f'{AQUI}/avisos/{n}.svg')
for q in ORDEM:
    for f in os.listdir(f'{AQUI}/avisos/{q}'):
        if f.endswith('.svg'): c.lib(f'{q}_{f[:-4]}', f'{AQUI}/avisos/{q}/{f}')
for f in os.listdir(AQUI + '/avisos/textos-previa'): c.lib('txt_' + f[:-4], f'{AQUI}/avisos/textos-previa/{f}')
K('fundo', 'fundo', 0, N, [(0, dict(x=960, y=540), None)])
ESC = dict(cidinha=1.0, ze=1.5, minino=1.2, geraldao=1.1); PE = dict(cidinha=1012, ze=990, minino=1010, geraldao=1012)
MEIO = dict(cidinha=360, ze=1505, minino=370, geraldao=1500)
PLIM = 14                                            # a placa entra (e o som toca) 14 quadros depois do começo do aviso
FALA = [1, 2, 0, 2, 1, 3, 0, 1, 2, 1, 0, 3, 2, 1, 2, 0, 1, 3, 1]   # 19 trocas de 5 quadros: 1,6 s
for a in AV:
    q = a['quem']; i, f = a['tempo'][0]*60, a['tempo'][1]*60; e, x, y = ESC[q], MEIO[q], PE[q]; sai = f - 16
    corpo = [(i, dict(x=x, y=y+1150, sx=e*.94, sy=e*1.08), 'QuadOut'), (i+13, dict(y=y-46, sx=e*.95, sy=e*1.08), 'QuadInOut'), (i+20, dict(y=y+(14 if q == 'ze' else 0), sx=e*1.06, sy=e*.93), 'QuadInOut'), (i+27, dict(y=y, sx=e*.985, sy=e*1.02), 'QuadInOut'), (i+33, dict(sx=e, sy=e), 'SineInOut')]
    k, t = 0, i+63
    while t < sai - 34: corpo.append((t, dict(y=y - (26 if q == 'ze' and k % 2 == 0 else 0), sy=e*(1.012 if k % 2 == 0 else 1)), 'SineInOut')); t += 36; k += 1
    corpo += [(sai-6, dict(y=y, sx=e, sy=e), 'QuadInOut'), (sai, dict(sx=e*1.05, sy=e*.93), 'QuadIn'), (f-1, dict(y=y+1150, sx=e*.95, sy=e*1.06), None)]
    K(q, 'nulo', i, f, corpo)
    if q == 'ze': K('ze_sombra', 'ze_corpo', i+13, sai, [(i+13, dict(x=x, y=y, sx=.2, sy=.2), 'QuadOut'), (i+22, dict(sx=e, sy=e), None)])
    # a cabeça sobe e desce enquanto fala
    tala = [(i, dict(x=0, y=0), None), (i+13, {}, 'QuadOut'), (i+20, dict(y=9), 'QuadInOut'), (i+28, dict(y=0), None)]
    fala0 = i + 26
    for j in range(0, 19, 2): tala.append((fala0 + 5*j + 5, dict(y=(-7, 2)[j//2 % 2]), 'SineInOut'))
    tala += [(fala0+100, dict(y=0), None)]
    if q != 'cidinha': K(q + '_cab', 'nulo', i, f, tala, q)
    else: K(q + '_cab', 'nulo', i, f, tala, q)
    boca = [(i, dict(x=0, y=0, sym=f'{q}_boca_0'), None)] + [(fala0 + 5*j, dict(sym=f'{q}_boca_{b}'), None) for j, b in enumerate(FALA)] + [(fala0 + 5*len(FALA), dict(sym=f'{q}_boca_0'), None)]
    pisca = [(i, dict(x=0, y=0, sym=f'{q}_olhos'), None)]
    for t in range(i+140, sai-20, 118): pisca += [(t, dict(sym=f'{q}_olhos_fechados'), None), (t+7, dict(sym=f'{q}_olhos'), None)]
    for p in ORDEM[q]:
        if q == 'ze' and p == 'corpo': continue
        cab = p in ('atras', 'cabeca', 'olhos', 'oculos', 'boca_0', 'bigode', 'sobrancelhas', 'torrado', 'microfone'); s = f'{q}_{p}'
        ch = dict(olhos=pisca, boca_0=boca).get(p, [(i, dict(x=0, y=0), None)])
        if p.startswith('braco') and q == 'ze':      # acena: os dois braços sobem e descem trocados
            d = 1 if p == 'braco' else -1; ch = [(i, dict(x=0, y=0), 'SineInOut')] + [(t, dict(y=(-12, 8)[n % 2]*d), 'SineInOut') for n, t in enumerate(range(i+30, sai, 22))]
        K(s, s, i, f, ch, q + '_cab' if cab else q)
    if q == 'minino':                                # bolinhas de fumaça que sobem do cabelo e somem
        for n, t in enumerate(range(i+22, f-50, 20)):
            dx = (-34, 22, -8, 40)[n % 4]; lado = (-1, 1)[n % 2]
            K(f'fumaca{n+1}', 'minino_fumaca', t, t+66, [(t, dict(x=dx, y=-650, sx=.25, sy=.25, r=0, a=90), 'QuadOut'), (t+20, dict(x=dx+14*lado, y=-706, sx=.55, sy=.55, r=20), 'SineInOut'), (t+44, dict(x=dx-10*lado, y=-762, sx=.72, sy=.72, r=45, a=70), 'SineInOut'), (t+65, dict(x=dx+20*lado, y=-810, sx=.85, sy=.85, r=70, a=0), None)], q + '_cab')
    # a placa cai com mola; o texto vai junto
    px = 1270 if a['lado'] == 'E' else 604; p0 = i + PLIM
    pl = [(p0-10, dict(x=px, y=-420, r=3), 'QuadIn'), (p0, dict(y=520, sx=1.03, sy=.95, r=-1.6), 'QuadOut'), (p0+8, dict(y=478, sx=.99, sy=1.02, r=.9), 'QuadInOut'), (p0+16, dict(y=506, sx=1.006, sy=.992, r=-.4), 'QuadInOut'), (p0+24, dict(y=500, sx=1, sy=1, r=0), None), (sai-2, {}, 'QuadIn'), (f-1, dict(y=-420, r=-3), None)]
    K('placa_' + q, 'placa', p0-10, f, pl); K('texto_' + q, 'txt_' + q, p0-10, f, pl)
K('pular', 'txt_pular', 0, N, [(0, dict(x=1740, y=1036), None)])
K('escuro', 'preto', 0, 13, [(0, dict(x=960, y=540, a=100), 'SineOut'), (12, dict(a=0), None)])
K('escuro2', 'preto', N-12, N, [(N-12, dict(x=960, y=540, a=0), 'SineIn'), (N-1, dict(a=100), None)])
print('camadas', len(c.cam), 'chaves', c.chaves); c.salva()
