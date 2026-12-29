#!/usr/bin/env python3
"""Faz os sons das interrupções leves com os timbres de arte/som, grava os OGG em Resources/Sons/Partida e junta as linhas em Dados/sons.json.
Só lê arte/. Rode depois de copia_som_e_finais.py, que reescreve o sons.json. Precisa de ffmpeg e de um Python com numpy, como o do Blender:
    /snap/blender/current/*/python/bin/python3.* jogo/Ferramentas/sons_das_interrupcoes.py [pasta do projeto, com arte/]
No fim, mede cada um, e para com erro se o pico ou o volume sair da regra da família."""
import json, os, sys, tempfile
sys.dont_write_bytecode = True; os.environ.setdefault('RASCUNHO', tempfile.mkdtemp())
JOGO = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
RAIZ = os.path.abspath(sys.argv[1]) if len(sys.argv) > 1 else os.path.dirname(JOGO)
sys.path.insert(0, RAIZ + '/arte/som')
import nucleo
from efeitos import *
nucleo.SAI = SAI = JOGO + '/Assets/SegueEmAnexo/Resources/Sons/Partida/'; LISTA = JOGO + '/Assets/SegueEmAnexo/Resources/Dados/sons.json'
nucleo.R = R                                             # o mesmo sorteio, já andado pelos efeitos: o resultado se repete
N = {}
def novo(nome, x, fam, familia, volume, uso): N[nome] = (x, fam, familia, volume, uso)

novo('porta_abre', sala(soma((0, tec(700), .9), (.06, rangido(.42, 120, 190), .9), (.05, vento(.35, 300, 900), .3)), .2), 'gesto', 'mão', .8, 'Interrupção: a porta da ala abre')
novo('chefe_resmunga', sala(soma((0, sanf(43, .13), .7), (.19, sanf(38, .34), .8)), .15), 'gesto', 'mão', .7, 'Interrupção: Seu Geraldão olha e não gosta')
novo('porta_fecha', sala(soma((0, vento(.12, 900, 400), .4), (.12, pancada(.4, 120, 50), 1), (.13, tec(620), .6), (.24, tec(1500), .12), (.33, tec(1420), .08), (.41, tec(1360), .05)), .25), 'impacto', 'pancada', .7, 'Interrupção: a porta bate e o quadro balança')
novo('ze_aparece', soma(*((.075*i, ploc(f, .6, .11), .8) for i, f in enumerate((260, 340, 440, 560))), (0, vento(.3, 500, 2000), .4)), 'gesto', 'mão', .8, 'Interrupção: o Zé sobe da doca')
novo('ze_fala', soma(*((d, quad(m, s), .3) for d, m, s in ((0, 72, .06), (.1, 76, .05), (.19, 74, .08), (.33, 79, .05), (.42, 76, .05), (.55, 81, .12)))), 'gesto', 'mão', .7, 'Interrupção: o palpite do Zé')
novo('ze_some', soma((0, quad(84, .07), .3), (.12, tom(.26, lambda t: 760*2**(-26*t/.26/12), porta(.26, .01, .08), ((1, 1), (2, .3))), .7), (.12, vento(.24, 2200, 600), .5), (.4, pousa(210), 1)), 'gesto', 'mão', .8, 'Interrupção: o Zé mergulha na doca')
novo('mimosa_sino', sala(soma((0, sino(640, .07, .3), .9), (.004, sino(911, .04, .2), .5), (.26, sino(600, .06, .3), .55), (.264, sino(860, .04, .2), .3)), .15), 'gesto', 'mão', .7, 'Interrupção: o sino da Mimosa passando')
novo('mimosa_muuu', sala(boca(.95, lambda t: 118+34*np.sin(np.pi*np.minimum(1, t/.95))**.7+3*np.sin(TAU*5.5*t), porta(.95, .09, .3), ((lambda t: 260+240*np.minimum(1, t/.3), 170, 1), (lambda t: 640+260*np.minimum(1, t/.3), 200, .5))), .2), 'marco', 'marco', .7, 'Interrupção: a Mimosa muge no meio da tela')
novo('telefone_toca', soma(*((k/22, sino((1180, 1490)[k % 2], .055, .2), .5+.1*(k % 2)) for k in range(15)), (0, tec(500), .3)), 'marco', 'marco', .7, 'Interrupção: um toque do telefone; dura 0,75 s')
novo('telefone_desliga', soma((0, tec(900), .6), (.03, vento(.26, 700, 2200), .4), (.32, pancada(.3, 170, 80), 1), (.325, sino(1180, .12, .5), .22), (.33, sino(1490, .1, .4), .16)), 'impacto', 'pancada', .8, 'Interrupção: o fone salta e bate no gancho em 0,32 s')
novo('cadeira_gira', sala(soma((0, rangido(.3, 170, 120), .6), *((.12+d, vento(.26, 400, 1500), .7) for d in (0, .3, .62)), *((.15+d, rangido(.2, 230-30*i, 300-40*i), .5) for i, d in enumerate((0, .3, .62, 1.0))), (1.42, tec(480), .9), (1.42, pousa(150), .7)), .12), 'gesto', 'mão', .8, 'Interrupção: a cadeira 7 dá a volta')
novo('elevador_apita', sala(soma((0, sino(nota(81), .35, 1.), .8), (.28, sino(nota(77), .45, 1.3), .8)), .3, .6), 'marco', 'marco', .7, 'Interrupção: o elevador chegou')
novo('elevador_porta', sala(soma((0, tec(380), .6), (.05, ruido(.42, porta(.42, .08, .1), 250, 1300), .8), (.05, rangido(.38, 90, 105, 19), .35), (.47, pousa(130), .9)), .25), 'gesto', 'mão', .7, 'Interrupção: a porta do elevador, abrindo ou fechando')
novo('aviao_passa', soma((0, vento(.85, 420, 1700), 1), *((.1*k, papel(.07, 1800, 5200), .16) for k in range(1, 8))), 'gesto', 'mão', .6, 'Interrupção: o avião de papel dá um rasante')
novo('papel_amassa', soma((0, papel(.09, 1200, 5200), 1), (.07, papel(.1, 900, 4200), .9), (.13, papel(.07, 1500, 5600), .6), (.58, pousa(260), .9), (.58, papel(.05), .4), (.98, pousa(290), .5), (1.12, papel(.09, 600, 2400), .25)), 'gesto', 'mão', .9, 'Interrupção: o avião vira bola, cai e quica em 0,58 s')
def zumbe(seg): return tom(seg, lambda t: 120+0*t, lambda t: porta(seg, .01, .2)(t)*(.5+.5*(np.sin(TAU*13*t+3*np.sin(TAU*4*t)) > -.2)), ((1, 1), (2, .8), (3, .5), (5, .3), (8, .15)))
novo('luz_falha', sala(soma((0, tec(520), 1), (.02, zumbe(.55), .5), (1., tec(480), 1), (1.02, zumbe(.7), .45), (1.7, tec(700), .3)), .15), 'gesto', 'mão', .8, 'Interrupção: a luz da ala falha em 0 e em 1 s')
novo('terminal_escreve', soma(*((d, tecla(f, .8), .8) for d, f in zip((0, .1, .19, .33, .41, .5, .66, .75, .84, 1.02), (1500, 1720, 1380, 1600, 1810, 1440, 1660, 1300, 1550, 1200)))), 'tecla', 'tecla', .7, 'Interrupção: o terminal digita sozinho, 1,1 s')
novo('terminal_responde', soma((0, quad(71, .06), .3), (.1, quad(64, .13), .3)), 'gesto', 'mão', .6, 'Interrupção: a resposta do terminal')
novo('icone_escorrega', soma((0, rangido(.12, 420, 330), .4), (.08, tom(1.05, lambda t: 980*2**(-15*(t/1.05)**.8/12)*(1+.012*np.sin(TAU*6*t)), porta(1.05, .04, .2), ((1, 1), (2, .16))), .8)), 'gesto', 'mão', .8, 'Interrupção: o ícone desliza para baixo')
novo('icone_sobe', soma((0, tom(.85, lambda t: 420*2**(15*(t/.85)**1.4/12)*(1+.015*np.sin(TAU*9*t)), porta(.85, .05, .08), ((1, 1), (2, .16))), .7), (.86, tec(1250), .7), (.87, ploc(330, .7, .1), .7)), 'gesto', 'mão', .7, 'Interrupção: o ícone volta para casa')
novo('janela_espirra', sala(soma((0, vento(.2, 900, 2100), .35), (.26, vento(.3, 1100, 3300), .55), (.6, ruido(.24, cai(.06, .004), 900, 7000), 2.2), (.6, tom(.2, lambda t: 330-900*t, cai(.05), ((1, 1), (2, .5), (3, .3))), .7), *((.68+.06*k, sino(1900+90*k, .02, .08), .14/(k+1)) for k in range(5))), .12), 'impacto', 'pancada', .7, 'Interrupção: a janela toma fôlego e espirra em 0,6 s')
novo('vento_papeis', soma((0, ruido(3.7, lambda t: np.sin(np.pi*np.minimum(1, t/3.7))**.6*(.65+.35*np.sin(TAU*.8*t-1)), lambda t: 260+160*np.sin(TAU*.8*t-1), lambda t: 1500+800*np.sin(TAU*.8*t-1), 26), 1), *((float(d), papel(.13, 1400, 5000), float(g)) for d, g in zip(R.uniform(.35, 3.2, 14), R.uniform(.25, .6, 14)))), 'gesto', 'mão', .8, 'Interrupção: rajada com papéis, 3,7 s')
novo('papel_cola', soma((0, papel(.05, 700, 3600), 1), (0, pancada(.2, 180, 90), .8), (.4, papel(.5, 500, 1500), .22)), 'gesto', 'mão', .9, 'Interrupção: a folha bate no vidro e escorrega')

if __name__ == '__main__':
    dados = json.load(open(LISTA)); dados['sons'] = [s for s in dados['sons'] if s['nome'] not in N]; erros = []
    for nome, (x, fam, familia, volume_, uso) in N.items():
        ogg(nome, fecha(x, fam, False)); y = le(SAI + nome + '.ogg'); p, v = pico(y), volume(y)
        ponta = max(abs(y[0]), abs(y[-1]))
        if p > -3 or abs(v - ALVO[fam]) > .6 or ponta > .03: erros.append(nome)
        print(f'{nome:<20}{familia:<10}{len(y)/SR:>6.2f} s  pico {p:>6.1f} dB  {v:>6.1f} LUFS (família {ALVO[fam]})')
        dados['sons'].append(dict(nome=nome, grupo='Efeitos', familia=familia, uso=uso, volume=volume_, laco=False, variacoes=1, arquivos=[nome + '.ogg']))
    json.dump(dados, open(LISTA, 'w'), ensure_ascii=False, indent=1); print(len(N), 'sons; fora da regra:', erros or 'nenhum'); sys.exit(bool(erros))
