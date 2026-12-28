#!/usr/bin/env python3
"""Som da abertura. Cada barulho é calculado aqui (onda pura e ruído, sem gravação de ninguém) e entra na sessão do SoundCraft (cópia em som/Audio Files);
o SoundCraft (soundcraft-cli) põe cada um no tempo, mistura, dá sala e segura o pico. As sessões som/*.scraft abrem nele.
Os tempos são quadros a 60 por segundo, os mesmos de monta_logo.py e monta_tremos.py."""
import json, math, os, random, shutil, subprocess, sys, wave
from array import array
from desenha import AQUI
SR = 48000; TAU = 2*math.pi; SOM = AQUI + '/som/'; TIM = SOM + 'timbres/'
for d in (TIM, SOM + 'Audio Files'): shutil.rmtree(d, ignore_errors=True)
for f in ('logo', 'plim', 'tremos'):
    if os.path.exists(SOM + f + '.scraft'): os.remove(SOM + f + '.scraft')
os.makedirs(TIM)
R = random.Random(2026)
E = math.exp
def tom(seg, f, env, harm=((1, 1),)):
    """f(t) em Hz, env(t) de 0 a 1, harm = (múltiplo, força)"""
    n, fase, r = int(seg*SR), 0.0, []
    for i in range(n):
        t = i/SR; fase += TAU*f(t)/SR; r.append(env(t)*sum(a*math.sin(fase*m) for m, a in harm))
    return r
def ruido(seg, env, grave, agudo):
    """ruído entre dois filtros simples; grave(t) e agudo(t) em Hz"""
    lo = hi = lo2 = 0.0; r = []
    for i in range(int(seg*SR)):
        t = i/SR; x = R.uniform(-1, 1); a = 1 - E(-TAU*agudo(t)/SR); b = 1 - E(-TAU*grave(t)/SR)
        lo += a*(x-lo); lo2 += a*(lo-lo2); hi += b*(lo2-hi); r.append(env(t)*(lo2-hi))
    return r
def soma(*xs):
    r = [0.0]*max(int(d*SR)+len(x) for d, x, _ in xs)
    for d, x, g in xs:
        o = int(d*SR)
        for i, v in enumerate(x): r[o+i] += v*g
    return r
k = lambda v: (lambda t: v)
cai = lambda tau, sobe=.002: (lambda t: min(1, t/sobe)*E(-t/tau))
arco = lambda seg, p=1: (lambda t: max(0, math.sin(math.pi*min(1, t/seg)))**p)
nota = lambda m: 440*2**((m-69)/12)
def formante(x, fs):
    """boca de vaca: ressonâncias que andam no tempo"""
    r = [0.0]*len(x)
    for f, q, g in fs:
        y1 = y2 = 0.0
        for i, v in enumerate(x):
            w = TAU*f(i/SR)/SR; p = E(-w/(2*q)); y = v*(1-p) + 2*p*math.cos(w)*y1 - p*p*y2; y2, y1 = y1, y; r[i] += g*y
    return r
FEITO = {}
def guarda(nome, x, pico=.8):
    m = max(abs(v) for v in x) or 1; n = len(x); f = min(n, int(.006*SR)); g = pico/m
    a = array('h', (int(32767*g*v*min(1, i/48)*min(1, (n-1-i)/f)) for i, v in enumerate(x)))    # começo e fim em zero: sem estalo
    w = wave.open(TIM + nome + '.wav', 'wb'); w.setnchannels(1); w.setsampwidth(2); w.setframerate(SR); w.writeframes(a.tobytes()); w.close(); FEITO[nome] = n/SR

# ---------------------------------------------------------------- timbres
for j, f in enumerate((1500, 1720, 1380, 1600, 1810)):                            # teclas
    guarda(f'tecla{j}', soma((0, ruido(.03, cai(.006), k(900), k(5000)), 1), (0, tom(.05, k(f*.32), cai(.012)), .5), (.028, ruido(.02, cai(.004), k(1500), k(6000)), .35)))
guarda('tec', soma((0, tom(.09, k(1250), cai(.014), ((1, 1), (2.7, .5))), 1), (0, ruido(.02, cai(.004), k(1500), k(7000)), .8)))
guarda('elastico', soma((0, tom(.32, lambda t: 170 + 700*t*t*3 + 14*math.sin(TAU*31*t), lambda t: min(1, t/.05)*(.35+.65*t/.32), ((1, 1), (2, .5), (3, .35), (5, .12))), 1), (0, ruido(.32, lambda t: .3*abs(math.sin(TAU*(9+30*t)*t)), k(600), k(2600)), .8)))
guarda('solta', soma((0, tom(.3, lambda t: 210 + 60*E(-t/.03), lambda t: cai(.08)(t)*(1+.4*math.sin(TAU*27*t)), ((1, 1), (2, .6), (3, .3), (4, .2))), 1)))
def vento(seg, a, b): return ruido(seg, arco(seg, 1.4), lambda t: a*.5+(b-a)*.5*t/seg, lambda t: a+(b-a)*t/seg)
guarda('vento_vai', vento(.17, 700, 2600)); guarda('vento_volta', vento(.12, 2600, 900)); guarda('vento_longo', vento(.36, 500, 1700)); guarda('chega', vento(.3, 350, 1100))
guarda('poim', tom(.42, lambda t: 330 + 210*E(-t/.05) + 95*E(-t/.18)*math.sin(TAU*(17+16*t)*t), cai(.13, .004), ((1, 1), (2, .45), (3, .2))))
def pancada(seg=.6, f0=130, f1=46): return soma((0, tom(seg, lambda t: f1 + (f0-f1)*E(-t/.045), cai(.16, .003), ((1, 1), (2, .25))), 1), (0, ruido(.16, cai(.035, .002), k(250), k(2600)), 1.3), (.012, tom(.12, lambda t: 240-500*t, cai(.03)), .45))
guarda('pancada', pancada()); guarda('trombada', soma((0, pancada(.7, 120, 42), 1), (.03, ruido(.4, lambda t: cai(.12)(t)*(.5+.5*abs(math.sin(TAU*19*t))), k(300), k(3000)), .7), (.09, pancada(.4, 150, 60), .4)))
guarda('rasga', ruido(.28, lambda t: cai(.09)(t)*(.4+.6*(R.random() > .35)), k(900), k(3800)))
for j, m in enumerate((55, 58, 62, 65, 70, 74)):                                   # um "ploc" por letra, cada vez mais agudo
    f = nota(m); guarda(f'ploc{j}', soma((0, tom(.13, lambda t, f=f: f*(1+1.6*min(1, t/.045)), cai(.03, .003), ((1, 1), (2, .18))), 1), (0, ruido(.012, cai(.003), k(500), k(3000)), .25)))
    guarda(f'pousa{j}', soma((0, tom(.12, lambda t, f=f: f*.5*(1-.35*min(1, t/.06)), cai(.028)), 1), (0, ruido(.03, cai(.007), k(200), k(1500)), .4)))
sino = lambda f, tau, seg: tom(seg, k(f), cai(tau, .002), ((1, 1), (2.76, .28), (5.4, .1)))
guarda('tlim', soma((0, sino(2100, .09, .35), 1), (.05, sino(2520, .07, .3), .5)))
guarda('susto', soma((0, tom(.16, lambda t: 300+900*t, cai(.05, .004), ((1, 1), (3, .2))), 1)))
src = tom(.62, lambda t: (128 + 34*math.sin(math.pi*min(1, t/.5)) - 22*max(0, t-.4))*(1+.012*math.sin(TAU*6*t)), lambda t: min(1, t/.07)*min(1, (.62-t)/.16), tuple((h, 1/h) for h in range(1, 19)))
abre = lambda t: math.sin(math.pi*min(1, t/.55))
guarda('muu', formante(src, ((lambda t: 260+230*abre(t), 5, 1), (lambda t: 640+260*abre(t), 7, .55), (k(2300), 9, .08))))
# instrumentos: piano de brinquedo, sanfona, harpa, apito e bipe
piano = lambda m, seg=1.6, tau=.45: tom(seg, k(nota(m)), cai(tau, .004), ((1, 1), (2, .35), (3, .12), (4.02, .08)))
def acorde(ms, seg, tau, inst=piano, passo=.012): return soma(*((i*passo, inst(m, seg, tau), 1) for i, m in enumerate(ms)))
guarda('acorde_final', soma((0, acorde((48, 55, 64, 67, 71, 74), 1.9, .55), 1), (0, tom(.5, k(nota(36)), cai(.18, .006), ((1, 1), (2, .4))), 1.2), (.19, sino(nota(91), .28, .9), .22), (.27, sino(nota(95), .3, .9), .2)))
sanf = lambda m, seg, _=0: soma((0, tom(seg, k(nota(m)), lambda t: min(1, t/.03)*min(1, (seg-t)/.05), tuple((h, .9/h**1.25) for h in range(1, 10))), 1), (0, tom(seg, k(nota(m)*1.007), lambda t: min(1, t/.03)*min(1, (seg-t)/.05), tuple((h, .7/h**1.3) for h in range(1, 10))), .8))
guarda('uaindows', soma((0, sanf(62, .16), .8), (.15, sanf(66, .16), .8), (.30, sanf(69, .16), .8), (.45, soma((0, sanf(74, .5), 1), (0, sanf(69, .5), .7), (0, sanf(62, .5), .6)), 1)))
harpa = lambda m, seg=1.1, tau=.32: tom(seg, k(nota(m)), cai(tau, .003), ((1, 1), (2, .5), (3, .25), (4, .1)))
guarda('queijintosh', soma(*((i*.055, harpa(m), .8) for i, m in enumerate((60, 64, 67, 71, 74, 76, 79, 83))), (.5, sino(nota(96), .4, 1.2), .5), (.5, acorde((60, 67, 76, 83), 1.3, .5, harpa, 0), .5)))
apito = lambda seg: soma(*((0, tom(seg, lambda t, m=m: nota(m)*(.97+.03*min(1, t/.06)), lambda t: min(1, t/.04)*min(1, (seg-t)/.09), ((1, 1), (2, .3), (3, .15))), .6) for m in (69, 72, 76)), (0, ruido(seg, lambda t: .5*min(1, t/.04)*min(1, (seg-t)/.09), k(900), k(3500)), .7))
quad = lambda m, seg: tom(seg, k(nota(m)), lambda t: min(1, t/.004)*min(1, (seg-t)/.012), ((1, 1), (3, .33), (5, .2), (7, .12)))
guarda('trenux', soma((0, apito(.13), 1), (.18, apito(.34), 1), (.56, quad(76, .06), .5), (.64, quad(76, .06), .5), (.72, quad(83, .13), .5)))
guarda('briga', soma((0, sanf(65, .26), .6), (.06, soma(*((i*.03, harpa(m, .6, .2), .6) for i, m in enumerate((84, 80, 77, 72, 68)))), 1), (.17, apito(.26), .9), (.17, quad(78, .05), .4), (.25, quad(73, .05), .4), (.3, sanf(63, .2), .6)))
guarda('clique', soma((0, ruido(.02, cai(.004), k(700), k(5000)), 1), (0, tom(.06, k(190), cai(.015)), .8), (.07, ruido(.015, cai(.003), k(1200), k(6000)), .4)))
guarda('ventoinha', soma((0, ruido(6, lambda t: min(1, t/1.2)*min(1, (6-t)/.6), k(90), lambda t: 300+500*min(1, t/1.5)), 1), (0, tom(6, lambda t: 60+58*min(1, t/1.4), lambda t: min(1, t/1.2)*min(1, (6-t)/.6)*(1+.15*math.sin(TAU*7*t)), ((1, .05), (2, .03), (3, .015))), 1)))
guarda('tique', tom(.05, k(980), cai(.011), ((1, 1), (2, .3)))); guarda('pronto', soma((0, tom(.25, k(nota(81)), cai(.07)), 1)))
guarda('caixa', soma((0, sino(1900, .05, .2), .7), (.07, sino(2480, .22, .7), 1), (.07, sino(3100, .16, .6), .5), (0, ruido(.05, cai(.012), k(900), k(4000)), .5)))
guarda('etiqueta', soma((0, tom(.07, k(720), cai(.012), ((1, 1), (2.4, .4))), 1), (.05, tom(.05, k(610), cai(.01)), .5)))
guarda('fita', ruido(.12, lambda t: arco(.12)(t)*(.5+.5*(math.sin(TAU*95*t) > 0)), k(1200), k(4200)))
guarda('range', tom(.13, lambda t: 420-900*t+30*math.sin(TAU*40*t), arco(.13), ((1, 1), (2, .5), (3, .4))))
guarda('tremos', soma((0, sanf(60, .55), .5), (0, acorde((60, 64, 67, 72), 1.4, .45, harpa), .6), (0, quad(72, .1), .25), (.12, quad(76, .1), .25), (0, tom(.5, k(nota(36)), cai(.2, .006), ((1, 1), (2, .4))), .9)))
guarda('desafina', tom(.42, lambda t: nota(67)*2**(-(3*min(1, t/.35))/12)*(1+.01*math.sin(TAU*9*t)), lambda t: min(1, t/.02)*min(1, (.42-t)/.2), tuple((h, 1/h**1.3) for h in range(1, 8))))
guarda('plim', soma((0, sino(nota(83), .11, .5), .8), (.09, sino(nota(88), .24, .85), 1), (0, tom(.05, k(nota(71)), cai(.02)), .3)))

# ---------------------------------------------------------------- mistura no SoundCraft
def mistura(nome, seg, toques, sala=10, teto=-3.0, geral=-3):
    """toques: (timbre, quadro, dB, lado de -1 a 1). Uma pista por timbre"""
    pistas = list(dict.fromkeys(t for t, *_ in toques)); cmds = [('session.new', dict(name=nome, sample_rate=SR)),
        ('track.new', dict(rows=[dict(kind='audio', format='stereo', name=p) for p in pistas] + [dict(kind='master', format='stereo', name='Mestre')]))]
    db, lado = {}, {}
    for t, q, d, l in toques: db.setdefault(t, d); lado.setdefault(t, l); cmds.append(('file.import_audio', dict(path=TIM + t + '.wav', track=t, at=q*SR//60, new_tracks=False)))
    for p in pistas:
        cmds += [('mix.volume', dict(tracks=[p], db=db[p]))] + [('mix.pan', dict(tracks=[p], index=i, pan=max(-1, min(1, lado[p]+v)))) for i, v in ((0, -.5), (1, .5))]
    cmds += [('mix.insert', dict(track='Mestre', slot=0, plugin='room_reverb', params=dict(mix=sala, decay=.7, size=35, low_cut=200, damping=5000))), ('mix.volume', dict(tracks=['Mestre'], db=geral)),
             ('mix.insert', dict(track='Mestre', slot=1, plugin='maximizer', params=dict(threshold=0, ceiling=teto, release=80)))]
    rot = SOM + nome + '.txt'; open(rot, 'w').write('\n'.join(f'{c} {json.dumps(p)}' for c, p in cmds) + '\n')
    r = subprocess.run(['soundcraft-cli', 'script', rot, '--save', SOM + nome + '.scraft', '--bounce', SOM + nome + '.wav', '--start', '0', '--end', str(seg)], capture_output=True, text=True); os.remove(rot)
    if r.returncode: sys.exit(r.stdout[-600:] + r.stderr[-600:])
    print(nome, [l for l in r.stdout.splitlines() if 'peak' in l.lower() or 'lufs' in l.lower()][-1:])
SAI = [112, 117, 122, 127, 132]
mistura('logo', 5.4, [('chega', 1, -13, 0)] + [(f'tecla{j % 5}', q, -9, -.15) for j, q in enumerate((30, 34, 38, 42, 46, 49, 53, 57))] + [('tec', 66, -8, -.4), ('elastico', 71, -13, -.5), ('solta', 91, -11, -.4), ('vento_vai', 90, -9, 0), ('poim', 99, -7, .4), ('vento_volta', 101, -10, .2),
    ('pancada', 108, 0, 0), ('rasga', 109, -8, 0)] + [(f'ploc{j}', q+2, -11, (j-2)*.2) for j, q in enumerate(SAI)] + [(f'pousa{j}', q+13, -14, (j-2)*.2) for j, q in enumerate(SAI)] + [('tlim', 141, -13, .2), ('susto', 155, -19, 0),
    ('muu', 168, -13, .4), ('vento_longo', 190, -11, -.2), ('acorde_final', 205, -5, 0)])
mistura('plim', 1.4, [('plim', 0, -5, 0)], sala=8)
IG = [184 + 4*i for i in range(1, 11)]
mistura('tremos', 6.0, [('clique', 14, -7, 0), ('ventoinha', 16, -20, 0), ('chega', 24, -14, -.3), ('uaindows', 38, -8, -.4), ('trenux', 88, -8, .5), ('vento_longo', 128, -17, 0), ('queijintosh', 142, -6, 0), ('caixa', 170, -9, 0), ('etiqueta', 179, -12, 0), ('etiqueta', 183, -12, 0)]
    + [('tique', q, -13, 0) for q in IG] + [('pronto', 225, -9, 0), ('vento_vai', 234, -10, 0), ('briga', 236, -6, 0), ('vento_volta', 245, -10, 0), ('vento_vai', 256, -10, 0), ('trombada', 266, -1, 0)]
    + [(f'ploc{j}', 278 + 3*j, -11, (j-2.5)*.2) for j in range(6)] + [('tremos', 300, -6, 0), ('fita', 315, -13, -.1), ('fita', 318, -13, .1), ('range', 322, -13, .3), ('tec', 329, -10, .3), ('desafina', 329, -13, 0)])

for d in (TIM, SOM + 'Backups'): shutil.rmtree(d, ignore_errors=True)      # as sessões já guardam a cópia de cada barulho
