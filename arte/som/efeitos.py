#!/usr/bin/env python3
"""Efeitos da partida, da atualização e da interface. Cada som é uma função curta. Para mudar um timbre, mude aqui e rode refaz.sh.
Os timbres-base (tecla, tec, póim, vento, pancada, ploc, sino, piano, harpa, sanfona, apito) são os mesmos de arte/abertura/som.py."""
from nucleo import *
S = {}            # nome -> (onda, família, laço)
def g(nome, x, fam, laco=False): S[nome] = (x, fam, laco)

# ---------------------------------------------------------------- timbres-base, iguais aos da abertura
sino = lambda f, tau, seg: tom(seg, f, cai(tau), ((1, 1), (2.76, .28), (5.4, .1)))
piano = lambda m, seg=1.2, tau=.35: tom(seg, nota(m), cai(tau, .004), ((1, 1), (2, .35), (3, .12), (4.02, .08)))
harpa = lambda m, seg=1.1, tau=.32: tom(seg, nota(m), cai(tau, .003), ((1, 1), (2, .5), (3, .25), (4, .1)))
def sanf(m, seg): return sum(tom(seg, nota(m)*d, porta(seg, .03, .05), tuple((h, a/h**1.28) for h in range(1, 10))) for d, a in ((1, .9), (1.007, .55)))
quad = lambda m, seg: tom(seg, nota(m), porta(seg, .005, .015), ((1, 1), (3, .3), (5, .15), (7, .07)))
def apito(seg, cai_tom=0): return sum(tom(seg, lambda t, m=m: nota(m)*(.97+.03*np.minimum(1, t/.06))*2**(-cai_tom*t/seg/12), porta(seg, .04, .09), ((1, 1), (2, .3), (3, .15))) for m in (69, 72, 76))*.6 + ruido(seg, porta(seg, .04, .09), 900, 3500)*.35
vento = lambda seg, a, b: ruido(seg, arco(seg, 1.4), lambda t: a*.5+(b-a)*.5*t/seg, lambda t: a+(b-a)*t/seg)
def ploc(f, sobe=1.6, seg=.13): return soma((0, tom(seg, lambda t: f*(1+sobe*np.minimum(1, t/.045)), cai(.03, .003), ((1, 1), (2, .18))), 1), (0, ruido(.014, cai(.003), 500, 3000), .5))
def pousa(f, seg=.12): return soma((0, tom(seg, lambda t: f*(1-.35*np.minimum(1, t/.06)), cai(.028)), 1), (0, ruido(.04, cai(.008), 200, 1500), .8))
def pancada(seg=.45, f0=130, f1=46): return soma((0, tom(seg, lambda t: f1+(f0-f1)*np.exp(-t/.045), cai(.13, .003), ((1, 1), (2, .3), (3, .12))), 1), (0, ruido(.16, cai(.03), 250, 2600), 1.1))
def tec(f=1250): return soma((0, tom(.09, f, cai(.014), ((1, 1), (2.7, .5))), 1), (0, ruido(.02, cai(.004), 1500, 7000), .9))
def tecla(f, mole=1.): return soma((0, ruido(.035, cai(.006*mole), 700, 4600), 1.4), (0, tom(.06, f*.32, cai(.013*mole)), .55), (.028+.004*mole, ruido(.022, cai(.004), 1300, 5200), .5))
def papel(seg=.12, lo=900, hi=3800): return ruido(seg, lambda t: arco(seg)(t)*(.45+.55*np.abs(np.sin(TAU*33*t+2*np.sin(TAU*7*t)))), lo, hi)
def carimbo(): return soma((0, pancada(.3, 110, 60), 1), (.0, papel(.05), .8), (.11, papel(.05, 700, 2500), .25))
def rangido(seg, f0, f1, tremor=38): return boca(seg, lambda t: f0+(f1-f0)*t/seg+f0*.05*np.sin(TAU*tremor*t), arco(seg, .7), ((f0*4, 420, 1), (f0*8, 700, .5)))
caixa = lambda: soma((0, sino(1900, .05, .2), .7), (.07, sino(2480, .22, .7), 1), (.07, sino(3100, .16, .6), .5), (0, ruido(.05, cai(.012), 900, 4000), .7))
bumbo = lambda f=62, seg=.7: tom(seg, lambda t: f*(1+.5*np.exp(-t/.03)), cai(.2, .004), ((1, 1), (2, .45), (3, .15)))
def acorde(ms, inst, passo=0., gan=1.): return soma(*((i*passo, inst(m), gan) for i, m in enumerate(ms)))

# ---------------------------------------------------------------- partida: a mão
for i, (f, p) in enumerate(((1250, 330), (1130, 300), (1370, 360)), 1):
    g(f'pegar_{i}', soma((0, tec(f), .8), (.018, ploc(p, .7, .1), .7)), 'gesto')
    g(f'soltar_{i}', soma((0, pousa(p*.95), 1), (.004, papel(.07, 400, 1800), .5), (.05, tec(f*.55), .16)), 'gesto')
for i, (a, b, s, p) in enumerate(((650, 2500, .26, 205), (560, 2200, .29, 185), (760, 2800, .24, 228), (600, 2650, .27, 196)), 1):      # elástico que solta + vento
    g(f'arremessar_{i}', soma((0, tom(.2, lambda t: p+70*np.exp(-t/.03), lambda t: cai(.055)(t)*(1+.4*np.sin(TAU*27*t)), ((1, 1), (2, .6), (3, .3), (4, .2))), .55), (.01, vento(s, a, b), 1.5)), 'gesto')
for i, (f, r) in enumerate(((330, 17), (295, 15), (370, 19), (312, 21)), 1):
    g(f'quicar_{i}', soma((0, tom(.34, lambda t: f+f*.62*np.exp(-t/.045)+f*.27*np.exp(-t/.15)*np.sin(TAU*(r+15*t)*t), cai(.095, .003), ((1, 1), (2, .45), (3, .2))), 1), (0, ruido(.03, cai(.006), 300, 2500), .6)), 'impacto')
for i, (f0, f1, b) in enumerate(((130, 52, 1500), (118, 47, 1340), (142, 57, 1690)), 1):   # pancada, papel voando e um treco de metal que balança
    g(f'acertar_{i}', sala(soma((0, pancada(.45, f0, f1), 1), (.015, papel(.3, 700, 3300), .7), (.05, tom(.4, lambda t: b*(1+.02*np.sin(TAU*13*t)), lambda t: cai(.09, .004)(t)*(.6+.4*np.sin(TAU*13*t)), ((1, 1), (2.4, .3))), .13)), .16), 'impacto')
for i, m in enumerate((57, 55, 58), 1):                                       # escorrega meio tom e cai no carpete
    g(f'errar_{i}', soma((0, tom(.34, lambda t: nota(m)*2**(-(1+4*t/.34)*np.clip((t-.09)/.1, 0, 1)/12), porta(.34, .02, .16), tuple((h, 1/h**1.5) for h in range(1, 7))), .55), (.3, pousa(150, .16), 1), (.3, ruido(.12, cai(.03), 150, 900), .8)), 'impacto')
for i, (f, mo) in enumerate(((1500, 1), (1720, .9), (1380, 1.1), (1600, 1), (1810, .85), (1440, 1.2), (1660, .95), (1300, 1.25)), 1): g(f'tecla_{i}', tecla(f, mo), 'tecla')

# ---------------------------------------------------------------- partida: o caos
g('peca_encaixa', sala(soma((0, papel(.13), .5), (.12, tec(900), .8), (.2, tec(640), 1), (.2, pancada(.35, 105, 55), .7), (.3, acorde((50, 57, 62, 65), lambda m: sanf(m, .75)), .26), (.3, acorde((74, 81), lambda m: sino(nota(m), .22, .7), .07), .16)), .18), 'marco')
for i, ms in enumerate(((69, 74, 77), (67, 72, 77)), 1): g(f'caos_resolvido_{i}', sala(soma((0, vento(.2, 2600, 900), .7), *((.11+.075*j, piano(m, .6, .16), .8) for j, m in enumerate(ms)), (.11+.075*2, pousa(300), .5)), .15), 'marco')
g('alarme_1', sala(soma((0, sanf(57, .2), .7), (.27, sanf(56, .3), .7), (0, tec(700), .25), (.27, tec(660), .25)), .12), 'alarme')
def alarme2():                                                                # 3,2 s: quatro chamadas de dois toques e um motor preocupado
    x = np.zeros(int(3.2*SR)); t = np.arange(len(x))/SR
    for k in range(4):
        for d, m in ((0, 62), (.2, 61)): poe(x, .8*k+d, acorde((m, m-12), lambda q: sanf(q, .17)), .55)
        poe(x, .8*k, bumbo(70, .4), .8); poe(x, .8*k+.4, bumbo(62, .35), .5)
    return x + .07*np.sin(TAU*round(73*3.2)/3.2*t)*(1+.5*np.sin(TAU*10/3.2*t))
g('alarme_2', sala(alarme2(), .1, laco=True), 'alarme_laco', True)
def fogo(seg=9.6):
    n = int(seg*SR); t = np.arange(n)/SR; r = R.standard_normal
    b = faixa(r(n), 60, 260); b /= b.std(); m = faixa(r(n), 350, 1500); m /= m.std()
    ond = lambda ks, s: 1+s*sum(np.sin(TAU*k*t/seg+j*1.7) for j, k in enumerate(ks))/len(ks)       # voltas inteiras no laço
    x = .3*b*ond((3, 7, 13, 22), .8) + .1*m*ond((5, 11, 17, 29), 1.0)
    for d in R.uniform(0, seg, 95):
        f = R.uniform(900, 3600); tau = R.uniform(.002, .007); poe(x, d, ruido(.05, cai(tau, .0007), f*.6, f*1.5), .35*R.uniform(.25, 1)**2*4)
    for d in np.arange(12)*seg/12 + R.uniform(0, .5, 12): poe(x, d, pousa(R.uniform(140, 260), .1), R.uniform(.25, .6))
    return x
g('fogo', fogo(), 'laco', True)
def ventoinha(seg=6.):
    n = int(seg*SR); t = np.arange(n)/SR; a = faixa(R.standard_normal(n), 120, 750); a /= a.std(); c = faixa(R.standard_normal(n), 900, 2600); c /= c.std()
    w = 1+.14*np.sin(TAU*42*t/seg); x = (.2*a+.035*c)*w + w*sum(k*np.sin(TAU*117*h*t + h) for h, k in ((1, .12), (2, .07), (3, .035), (4, .015)))
    for k in range(12): poe(x, k*seg/12+.01*(k % 3), tec(420+30*(k % 2)), .1 if k % 4 else .2)                                 # um fio encostando na pá
    return x
g('ventoinha', ventoinha(), 'laco', True)
for i, f in enumerate((300, 350, 265, 400, 325, 440), 1): g(f'figurinha_{i}', soma((0, ruido(.05, cai(.009), 500+f, 3400), 1.1), (.004, ploc(f, .5, .1), .8), (.05, papel(.05, 1500, 4200), .22)), 'gesto')
g('aviso_1', sala(soma((0, tec(800), .4), (.01, sino(nota(76), .1, .4), .8), (.13, sino(nota(75), .2, .7), .8), (.13, sanf(51, .24), .22)), .14), 'marco')
g('aviso_2', sala(soma((0, tec(740), .4), (.01, sino(nota(74), .1, .4), .8), (.13, sino(nota(73), .2, .7), .8), (.13, sanf(49, .24), .22)), .14), 'marco')
g('puxao_comeca', sala(soma((0, tec(500), .8), (.02, tom(.4, lambda t: 95+190*t/.4+9*np.sin(TAU*24*t), porta(.4, .03, .1), ((1, 1), (2, .5), (3, .35), (5, .12))), .6), (.05, rangido(.34, 210, 330), .8), (.36, pousa(170), .7)), .1), 'marco')
def puxao(seg=3.):
    x = np.zeros(int(seg*SR)); t = np.arange(len(x))/SR; x += .16*sum(np.sin(TAU*round(f*seg)/seg*t+.35*np.sin(TAU*9*t/seg))*a for f, a in ((98, 1), (196, .5), (293, .25)))*(1+.5*np.sin(TAU*3*t/seg))
    for k, (f, h) in enumerate(((200, 290), (185, 250), (215, 330))): poe(x, k+.1, rangido(.55, f, h), .8); poe(x, k+.62, papel(.18, 400, 1700), .45); poe(x, k+.72, pousa(130), .5)
    return x
g('puxao_laco', puxao(), 'laco', True)
def dejavu():                                                                 # três notas; a fita engasga e as mesmas três voltam, cansadas
    fr = soma(*((.13*j, piano(m, .5, .16), .8) for j, m in enumerate((74, 77, 76))), (.39, piano(69, .5, .2), .8))[:int(.62*SR)]
    t = eixo(.62); pos = np.cumsum(1-.07*np.sin(TAU*3.2*t)-.09*t/.62)
    r = np.interp(pos, np.arange(len(fr)), fr); w = porta(.62, .002, .05)(t)
    return soma((0, fr*w, 1), (.6, vento(.16, 2600, 700), .8), (.6, papel(.14, 600, 2600), .35), (.72, r*w, .85), (0, ruido(1.4, porta(1.4, .1, .2), 2000, 5000), .06))
g('deja_vu', sala(dejavu(), .2), 'marco')
for i, m in enumerate((67, 64, 70), 1):                                       # feriado: cai devagar, sozinho, com dois quiques
    f = float(nota(m)); g(f'icone_cai_{i}', sala(soma((0, tom(.42, lambda t: f*2**(-9*(t/.42)**2/12), porta(.42, .05, .12), ((1, 1), (2, .2))), .4), (.42, pousa(f*.6), 1), (.58, pousa(f*.68), .4), (.67, pousa(f*.72), .18)), .3, .5), 'gesto')

# ---------------------------------------------------------------- atualização do TremOS: três sistemas, três instrumentos
at = 'atualizacao'
# Uaindows: sanfona que manda, com carimbo
g('uaindows_inicio', sala(soma((0, carimbo(), .8), (.04, acorde((50, 57, 62), lambda m: sanf(m, .22)), .5), (.34, acorde((49, 57, 61), lambda m: sanf(m, .22)), .5), (.62, acorde((50, 57, 66), lambda m: sanf(m, .5)), .5), (.62, carimbo(), .6)), .12), at)
def uai_l():
    x = np.zeros(int(4*SR))
    for k in range(8): poe(x, k*.5, sanf((38, 45, 38, 45, 37, 45, 37, 45)[k]+12, .13), .6); poe(x, k*.5+.25, acorde(((62, 66), (61, 64))[k//4], lambda m: sanf(m, .09)), .28); poe(x, k*.5, tec(980), .16)
    poe(x, 3.25, tom(.3, lambda t: 420-420*t, porta(.3, .03, .1), ((1, 1), (2, .4), (3, .2))), .22)      # a porcentagem voltou atrás
    return x
g('uaindows_andamento', sala(uai_l(), .1, laco=True), 'atualizacao_laco', True)
for i, (a, b) in enumerate(((53, 52), (54, 52)), 1): g(f'uaindows_recusada_{i}', sala(soma((0, acorde((a, a+6), lambda m: sanf(m, .14)), .6), (.19, acorde((b, b+6), lambda m: sanf(m, .32)), .6), (.19, carimbo(), .7)), .1), at)
g('uaindows_aceita', sala(soma(*((d, acorde(ms, lambda m, s=s: sanf(m, s)), .42) for d, ms, s in ((0, (50, 57, 62), .13), (.17, (52, 57, 64), .13), (.34, (54, 57, 66), .13), (.51, (50, 57, 62, 69), .5))), (.51, carimbo(), 1)), .12), at)
# Queijintosh: harpa cara e muito silêncio
g('queijintosh_inicio', sala(soma(*((.09*i, harpa(m, .9), .6) for i, m in enumerate((57, 64, 69, 73, 76, 81))), (.6, sino(nota(88), .35, 1.), .3)), .4, .9), at)
def queijo_l():
    x = np.zeros(int(4*SR))
    for d, m in ((0, 69), (.5, 76), (1, 73), (2, 66), (2.5, 73), (3, 71)): poe(x, d, harpa(m, 1.2, .3), .6)
    for d in (1.5, 3.5): poe(x, d, sino(nota(88), .18, .7), .16)
    return x
g('queijintosh_andamento', sala(queijo_l(), .35, .8, laco=True), 'atualizacao_laco', True)
for i, (a, b) in enumerate(((81, 78), (80, 76)), 1): g(f'queijintosh_recusada_{i}', sala(soma((0, sino(nota(a), .12, .5), .7), (.17, sino(nota(b), .25, .9), .8), (.17, harpa(b-24, .6, .2), .5)), .35, .8), at)
g('queijintosh_aceita', sala(soma(*((.07*i, harpa(m, .9), .55) for i, m in enumerate((64, 69, 73, 76, 81))), (.42, caixa(), .75)), .3, .8), at)
# Trenux: apito de trem, fumaça e bipe
g('trenux_inicio', sala(soma((0, apito(.14), 1), (.2, apito(.36), 1), (.62, quad(64, .06), .35), (.7, quad(64, .06), .35), (.78, quad(71, .14), .35)), .15), at)
def trem_l():
    x = np.zeros(int(4*SR))
    for k in range(16): poe(x, k*.25, ruido(.14, cai(.035, .008), 250, 1500 if k % 4 else 2100), 1.1 if k % 4 == 0 else .6); poe(x, k*.25+.12, tec(520 if k % 2 else 470), .12)
    for k, m in enumerate((64, 64, 71, 64, 67, 64, 62, 64, 71, 71, 64)): poe(x, .5+k*.125+(1.5 if k > 5 else 0), quad(m, .05), .13)
    return x
g('trenux_andamento', sala(trem_l(), .12, laco=True), 'atualizacao_laco', True)
for i, m in enumerate((55, 57), 1): g(f'trenux_recusada_{i}', sala(soma((0, quad(m, .08), .35), (.13, quad(m, .08), .35), (.26, apito(.42, 5), .9)), .12), at)
g('trenux_aceita', sala(soma(*((.09*i, quad(m, .07), .3) for i, m in enumerate((64, 67, 71, 76))), (.4, apito(.12), 1), (.57, apito(.4), 1)), .15), at)
# 18h: relógio de ponto engole o cartão e o sino cansado bate seis; a última sai torta
g('hora_18h', sala(soma((0, papel(.16, 700, 2800), .5), (.16, tec(560), .8), (.2, pancada(.35, 115, 58), 1), *((.55+.43*k+.012*k*k, sino(float(nota(62))*(1 if k < 5 else .955), .3 if k < 5 else .6, 1. if k < 5 else 1.9), .62) for k in range(6)), (.55, bumbo(73, .5), .3), (.55+.43*5+.3, bumbo(70, .6), .4)), .3, .8), 'marco')

# ---------------------------------------------------------------- interface
for i, f in enumerate((980, 1080, 900), 1): g(f'ui_passar_{i}', tom(.045, f*.7, cai(.009, .003), ((1, 1), (2, .25))), 'ui_leve')
for i, f in enumerate((190, 215), 1): g(f'ui_clicar_{i}', soma((0, ruido(.025, cai(.004), 700, 5000), 1.1), (0, tom(.07, f, cai(.016), ((1, 1), (2, .4))), .9), (.06, ruido(.018, cai(.003), 1200, 5500), .5)), 'ui')
g('ui_voltar', soma((0, ruido(.025, cai(.004), 600, 3500), .9), (.01, tom(.13, lambda t: 420*2**(-7*np.minimum(1, t/.09)/12), cai(.035, .004), ((1, 1), (2, .25))), .9)), 'ui')
g('ui_erro', soma((0, sanf(46, .11), .6), (.15, sanf(45, .17), .6), (0, pousa(160), .7), (.15, pousa(140), .7)), 'ui')
# conquistas: o mesmo começo do tema (ré, fá, mi), cada vez mais solene
co = 'conquista'
g('conquista_comum', sala(soma((0, tec(900), .4), (.02, piano(74, .6, .18), .8), (.15, piano(77, .8, .28), .9)), .18), co)
g('conquista_incomum', sala(soma((0, tec(900), .4), (.02, piano(74, .6, .18), .8), (.15, piano(77, .6, .2), .8), (.28, piano(76, .5, .2), .7), (.42, piano(81, 1., .3), .9), (.42, piano(69, 1., .3), .5)), .2), co)
g('conquista_rara', sala(soma((0, carimbo(), .5), *((.02+.13*i, harpa(m, .8, .25), .7) for i, m in enumerate((74, 77, 76, 81))), (.56, acorde((50, 57, 62, 66), lambda m: sanf(m, .85)), .3), (.56, harpa(86, 1.2, .4), .7), (.56, bumbo(73, .6), .6)), .25, .6), co)
rufo = soma(*((.045*i, ruido(.05, cai(.014), 300, 2600), .25+.05*i) for i in range(12)))
g('conquista_muito_rara', sala(soma((0, rufo, .55), *((.55+d, acorde(ms, lambda m, s=s: sanf(m, s)), .3) for d, ms, s in ((0, (50, 57, 62), .2), (.27, (53, 57, 65), .2), (.54, (52, 57, 64), .2), (.81, (49, 57, 61, 64), .3), (1.2, (50, 57, 62, 66, 69), 1.3))), *((.55+d, bumbo(73, .5), .7) for d in (0, .54, 1.2)), *((1.75+.07*i, harpa(m, 1.2, .4), .42) for i, m in enumerate((74, 78, 81, 86, 90))), (2.45, tec(620), .4), (2.62, tec(560), .3)), .28, .7), co)
g('moldura_nova', sala(soma((0, tec(520), .9), (0, pancada(.2, 190, 120), .6), (.2, tec(560), 1), (.2, pancada(.2, 200, 125), .7), (.42, rangido(.2, 260, 210), .4), (.62, acorde((62, 69, 74, 78), lambda m: harpa(m, 1.4, .4), .05), .5), (.62, acorde((50, 57), lambda m: sanf(m, .8)), .22), (1.5, tec(430), .25)), .22, .5), co)

# ---------------------------------------------------------------- feriado: só a sala vazia. Não é música
def feriado(seg=48.):
    n = int(seg*SR); t = np.arange(n)/SR; o = []
    comum = faixa(R.standard_normal(n), 70, 320); comum /= comum.std()
    for c in range(2):
        r = faixa(R.standard_normal(n), 70, 320); r /= r.std(); ag = faixa(R.standard_normal(n), 700, 2400); ag /= ag.std()
        x = (.12*comum+.08*r+.014*ag)*(1+.16*np.sin(TAU*3*t/seg+c)+.1*np.sin(TAU*7*t/seg)) + .016*np.sin(TAU*120*t) + .006*np.sin(TAU*240*t+1)     # ar-condicionado e lâmpada
        for k in range(int(seg)): poe(x, k+.35, sala(soma((0, tom(.05, 820 if k % 2 else 760, cai(.009)), 1), (0, ruido(.02, cai(.004), 900, 3500), .6)), .5, .6), .075)       # relógio da parede
        for d, m in ((13.2, 1), (37.7, .7)): poe(x, d, sala(rangido(.4, 150, 128, 11), .8, .9), .04*m)                          # o prédio estala
        o.append(x)
    return np.stack(o)
g('feriado_ambiente', feriado(), 'ambiente', True)

# ---------------------------------------------------------------- volume por família (LUFS), igual para todos dela
ALVO = dict(gesto=-24, tecla=-25, impacto=-20, marco=-20, alarme=-22, alarme_laco=-23, laco=-25, atualizacao=-20, atualizacao_laco=-24, ui=-25, ui_leve=-29, conquista=-19, ambiente=-34)
def fecha(x, fam, laco):
    alvo = ALVO[fam]
    if laco: x = np.stack([faixa(c, 35, 16000) for c in _canais2(x)]); x = x[0] if len(x) == 1 else x
    else:
        n = len(x); x = faixa(np.pad(x, (0, SR//4)), 35, 16000)[:n]; e = np.nonzero(abs(x) > abs(x).max()*lin(-52))[0][-1]; x = x[:min(n, e+int(.02*SR))].copy()
        a, b = 48, min(len(x)//3, int(.03*SR)); x[:a] *= np.sin(np.linspace(0, np.pi/2, a))**2; x[-b:] *= np.cos(np.linspace(0, np.pi/2, b))**2; x = np.pad(x, (0, 240))      # silêncio no fim: o OGG curto perde os últimos 128 pontos
    for _ in range(6): x = segura(x*lin(alvo-volume(x, laco)), laco=laco)
    return x
def _canais2(x): return x[None] if x.ndim == 1 else x
if __name__ == '__main__':
    pronto = {n: fecha(*v) for n, v in S.items()}
    for n, x in pronto.items(): ogg(n, x, 4 if n == 'feriado_ambiente' else 5)
    # sessões: uma pista por família, um som depois do outro, com marcador de nome
    grupos = dict(partida=('gesto', 'tecla', 'impacto', 'marco', 'alarme', 'alarme_laco', 'laco', 'ambiente'), atualizacao=('atualizacao', 'atualizacao_laco'), interface=('ui_leve', 'ui', 'conquista'))
    os.makedirs(SES, exist_ok=True)
    for s, fams in grupos.items():
        c = [('session.new', dict(name=s, sample_rate=SR, bit_depth=16)), ('track.new', dict(rows=[dict(kind='audio', format='stereo', name=f) for f in fams] + [dict(kind='master', format='stereo', name='Mestre')]))]; em = SR//2
        for n, (_, f, _) in S.items():
            if f in fams: c += [('markers.add', dict(name=n, at=em)), ('file.import_audio', dict(path=RASC + n + '.wav', track=f, at=em, new_tracks=False))]; em += pronto[n].shape[-1] + SR//2
        sessao(c, SES + s + '.scraft')
    json.dump({n: dict(familia=v[1], laco=v[2]) for n, v in S.items()}, open(RASC + 'efeitos.json', 'w'))
    print(len(pronto), 'efeitos')
