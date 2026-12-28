#!/usr/bin/env python3
"""Traz de arte/interface/pecas/ as peças da atualização do sistema e escreve o USS com as margens das fatias. Só lê arte/.
    python3 jogo/Ferramentas/copia_arte_da_atualizacao.py [pasta arte]"""
import json, os, sys
from PIL import Image
AQUI = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ARTE = sys.argv[1] if len(sys.argv) > 1 else os.path.dirname(AQUI) + '/arte'
O = ARTE + '/interface/pecas'; D = json.load(open(O + '/pecas.json')); FOLHAS = {}
JOGO = AQUI + '/Assets/SegueEmAnexo/Jogo/Caos/Atualizacao'; DEMO = AQUI + '/Assets/Prototipos/Atualizacao'
TRES = ('uaindows', 'queijintosh', 'trenux')

def corta(nome):
    p = D['pecas'][nome]; f = p['folha']
    if f not in FOLHAS: FOLHAS[f] = Image.open(f"{O}/{D['folhas'][f]['arquivo']}").convert('RGBA')
    return p, FOLHAS[f].crop((p['x'], p['y'], p['x'] + p['largura'], p['y'] + p['altura']))

USOS = [('.at-balao', 'balao_vai_atualizar'), ('.at-selo--recusada', 'selo_recusada'), ('.at-selo--aceita', 'selo_aceita'), ('.at-chave', 'chave_perdida'),
        ('.at-enfeite', 'queijintosh_enfeite'), ('.at-etiqueta', 'queijintosh_preco'), ('.at-sinal', 'trenux_sinal'),
        ('.at-colchete--esquerda', 'trenux_colchete_esq'), ('.at-colchete--direita', 'trenux_colchete_dir')]
for s in TRES:
    trilho, cheio = (f'{s}_trilho', f'{s}_cheio') if s != 'trenux' else ('trenux_letra_vazia', 'trenux_letra_cheia')
    USOS += [(f'.at--{s} .at-moldura', f'{s}_janela'), (f'.at--{s} .at-nome', f'{s}_nome'), (f'.at--{s} .at-marca', f'{s}_marca'), (f'.at--{s} .at-trilho', trilho),
             (f'.at--{s} .at-cheio', cheio), (f'.at--{s} .at-puxador', f'{s}_puxador'), (f'.at--{s} .at-campo', f'{s}_campo_foco'), (f'.at--{s} .at-bolinha', f'{s}_bolinha')]

def interface():
    destino = JOGO + '/Arte/Interface'; os.makedirs(destino, exist_ok=True)
    uss = ['/* Gerado por Ferramentas/copia_arte_da_atualizacao.py, a partir de arte/interface/pecas/pecas.json. Não edite. */']
    for seletor, nome in USOS:
        p, im = corta(nome); im.save(f'{destino}/{nome}.png', optimize=True)
        regra = f'    background-image: url("Arte/Interface/{nome}.png");\n'
        if 'fatias' in p:
            m = p['fatias']; regra += ''.join(f'    -unity-slice-{u}: {m[k]};\n' for u, k in (('left', 'esquerda'), ('top', 'cima'), ('right', 'direita'), ('bottom', 'baixo'))) + '    -unity-slice-scale: 1px;\n'
        elif 'repete' in p: regra += f"    background-repeat: repeat-x;\n    background-size: {p['largura']}px {p['altura']}px;\n"
        else: regra += f"    width: {p['largura']}px;\n    height: {p['altura']}px;\n"
        uss.append(f'{seletor} {{\n{regra}}}')
    open(JOGO + '/PecasDaAtualizacao.uss', 'w').write('\n\n'.join(uss) + '\n')

def mesa_de_mentira():
    """A área de trabalho da demonstração: a montagem de provas/tela.png, sem o que a demonstração desenha por cima."""
    os.makedirs(DEMO + '/Arte', exist_ok=True)
    mesa = Image.open(O + '/provas/tela.png').convert('RGB'); papel = corta('papel_de_parede')[1].convert('RGB')
    mesa.paste(papel.crop((652, 716, 806, 868)), (652, 716))               # a mão com a calculadora
    mesa.paste(Image.new('RGB', (890, 366), mesa.getpixel((700, 520))), (340, 248))   # o corpo do e-mail
    mesa.paste(Image.new('RGB', (618, 490), 'white'), (1276, 122))         # as falas do chat
    mesa.save(DEMO + '/Arte/mesa.png', optimize=True)
    for nome in ('travamento_trilho', 'calculadora_normal', 'calculadora_mao', 'fogo_faixa_0', 'fogo_faixa_1', 'fogo_faixa_2', 'fogo_faixa_3', 'fogo_faixa_4', 'fogo_faixa_5', 'fogo_faixa_6', 'fogo_faixa_7'):
        p, im = corta(nome); im.save(f'{DEMO}/Arte/{nome}.png', optimize=True)

if __name__ == '__main__': interface(); mesa_de_mentira()
