#!/usr/bin/env python3
"""Traz de arte/ o que o teste de desempenho usa: folhas, peças da câmera, sons em três cópias (uma por tipo de carga) e o vídeo.
    python3 prepara.py <raiz do projeto original>
Só lê arte/. A cópia do teste não precisa disto para compilar: os arquivos já estão nela."""
import json, os, shutil, sys
from PIL import Image
RAIZ = sys.argv[1]; ARTE = RAIZ + '/arte'
AQUI = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
LACOS = ['fogo', 'ventoinha', 'puxao_laco', 'alarme_2', 'feriado_ambiente', 'musica_menu', 'musica_fim',
         'musica_partida_1_expediente', 'musica_partida_2_acumulo', 'musica_partida_3_pane']
def pasta(p): os.makedirs(p, exist_ok=True); return p

linhas = []  # folha nome x y largura altura esquerda cima direita baixo (y a partir de cima)
pecas = json.load(open(ARTE + '/interface/pecas/pecas.json'))['pecas']
A = pasta(AQUI + '/Arte')
for folha in ('icones', 'janelas', 'barra', 'atualizacao'):
    shutil.copyfile(f'{ARTE}/interface/pecas/png/{folha}.png', f'{A}/{folha}.png')
    for nome, p in pecas.items():
        if p['folha'] == folha:
            f = p.get('fatias') or {}
            linhas.append(f"{folha} {nome} {p['x']} {p['y']} {p['largura']} {p['altura']} " + ' '.join(str(f.get(k, 0)) for k in ('esquerda', 'cima', 'direita', 'baixo')))
shutil.copyfile(ARTE + '/interface/pecas/png/fundo.png', A + '/fundo.png')

# A faixa de fogo vira uma textura só, com os oito quadros lado a lado.
im = Image.open(ARTE + '/interface/pecas/png/fogo.png').convert('RGBA'); faixa = Image.new('RGBA', (2048, 136))
for i in range(8):
    p = pecas[f'fogo_faixa_{i}']; faixa.paste(im.crop((p['x'], p['y'], p['x'] + 256, p['y'] + 136)), (i * 256, 0))
    linhas.append(f'fogo quadro_{i} {i * 256} 0 256 136 0 0 0 0')
faixa.save(A + '/fogo.png')

# Câmera: as mesmas peças em uma folha só e soltas, para comparar.
cam = json.load(open(ARTE + '/camera/pecas.json')); todas = []
for quem, ps in cam['pecas'].items():
    for nome, p in ps.items():
        if quem == 'cena' and nome in ('escuro', 'chamas_b', 'ceu_manha', 'ceu_noite', 'vao'): continue  # a cena do teste não usa, e não caberiam na folha
        todas.append((quem, nome, p, Image.open(f"{ARTE}/camera/{p['arquivo']}").convert('RGBA')))
folha = Image.new('RGBA', (2048, 2048)); x = y = alta = 0
for quem, nome, p, img in sorted(todas, key=lambda t: -t[3].height):
    w, h = img.size
    if x + w + 2 > 2048: x = 0; y += alta + 2; alta = 0
    folha.paste(img, (x, y)); linhas.append(f'camera {quem}/{nome} {x} {y} {w} {h} 0 0 0 0'); x += w + 2; alta = max(alta, h)
    img.save(f"{pasta(A + '/Soltas')}/{quem}__{nome}.png")
assert y + alta <= 2048, y + alta
folha.save(A + '/camera.png')
with open(A + '/recortes.txt', 'w') as s: s.write('\n'.join(linhas) + '\n')

# Elenco em texto: P quem x y | L lugar pai x y opção:pivoX:pivoY ... (a primeira é a inicial)
e = []
for nome in ('parede', 'ceu_tarde', 'janela', 'folhinha', 'buraco', 'quadro', 'tv', 'tv_jogo', 'ar', 'porta', 'sua_mesa', 'sua_caneca', 'luz_fogo', 'chamas_a'):
    p = cam['pecas']['cena'][nome]; e.append(f"C {nome} {p['pos'][0]} {p['pos'][1]} {p['pivo'][0]} {p['pivo'][1]}")
for quem, d in cam['elenco'].items():
    e.append(f"P {quem} {d['posicao'][0]} {d['posicao'][1]}")
    for l in d['ordem']:
        ops = sorted(l['opcoes'], key=lambda o: o != l['inicial'])
        e.append(f"L {l['lugar']} {l['pai'] or '-'} {l['pos'][0]} {l['pos'][1]} " + ' '.join(f"{o}:{cam['pecas'][quem][o]['pivo'][0]}:{cam['pecas'][quem][o]['pivo'][1]}" for o in ops))
open(A + '/elenco.txt', 'w').write('\n'.join(e) + '\n')

# Luz da lanterna: preto com um furo de borda macia.
import math
furo = Image.new('LA', (512, 512))
for j in range(512):
    for i in range(512):
        r = math.hypot(i - 255.5, j - 255.5) / 256
        t = min(1, max(0, (r - .62) / .33)); furo.putpixel((i, j), (0, round(238 * t * t * (3 - 2 * t))))
furo.convert('RGBA').save(A + '/furo.png')

for tipo in ('NaMemoria', 'Descomprimido', 'Fluxo'):
    for n in LACOS: shutil.copyfile(f'{ARTE}/som/para-unity/{n}.ogg', pasta(f'{AQUI}/Som/{tipo}') + f'/{n}.ogg')
for n in ('final-07.webm', 'final-07-som.ogg'): shutil.copyfile(f'{ARTE}/videos/final-07/para-unity/{n}', pasta(AQUI + '/Video') + '/' + n)
print(len(linhas), 'recortes; câmera até', y + alta)
