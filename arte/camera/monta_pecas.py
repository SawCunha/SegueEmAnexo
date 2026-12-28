#!/usr/bin/env python3
"""Exporta as peças da câmera da ala. Lê os SVG de ../personagens e de originais/, grava pecas/<quem>/<peca>.png e pecas.json.
1 pixel do PNG = 1 unidade da cena de 1220x540 (o dobro da janela em 1920x1080). Rode por refaz.sh."""
import json, os, subprocess, sys, tempfile
from concurrent.futures import ThreadPoolExecutor
from PIL import Image
sys.dont_write_bytecode = True
AQUI = os.path.dirname(os.path.abspath(__file__)); ARTE = os.path.dirname(AQUI)
sys.path.insert(0, ARTE + '/ferramentas')
from partes import recorta
from elenco import CENA, ELENCO
MAX = 3                                                   # processos ao mesmo tempo
T = tempfile.mkdtemp()

def exporta(quem, nome, arq, grupos, sem, pivo, esc):
    raio = 1300 if quem == 'cena' else 900
    svg = f'{T}/{quem}-{nome}.svg'; bruto = svg[:-3] + 'png'
    recorta(arq, grupos, pivo, svg, sem, raio)
    lado = round(2 * raio * esc)
    r = subprocess.run(['vectorcraft-cli', 'convert', svg, bruto, '--width', str(lado), '--background', 'transparent'], capture_output=True, text=True)
    if r.returncode or '"warnings":[]' not in r.stdout: raise SystemExit(f'{quem}/{nome}: {r.stdout} {r.stderr}')
    im = Image.open(bruto).convert('RGBA'); cx = im.getbbox()
    if not cx: raise SystemExit(f'{quem}/{nome}: vazia')
    x0, y0, x1, y1 = max(cx[0]-2, 0), max(cx[1]-2, 0), min(cx[2]+2, lado), min(cx[3]+2, lado)
    os.makedirs(f'{AQUI}/pecas/{quem}', exist_ok=True)
    destino = f'pecas/{quem}/{nome}.png'
    im.crop((x0, y0, x1, y1)).save(f'{AQUI}/{destino}', optimize=True)
    return quem, nome, dict(arquivo=destino, tamanho=[x1-x0, y1-y0], pivo=[round(lado/2-x0, 1), round(lado/2-y0, 1)])

tarefas = [('cena', n, f'{AQUI}/originais/cena.svg', [n], (), p, 1) for n, p in CENA.items()]
for quem, e in ELENCO.items():
    fontes = dict(p=f'{ARTE}/personagens/{quem}.svg', c=f'{AQUI}/originais/{quem}-camera.svg')
    for lugar in e['lugares']:
        for var, (fonte, grupos, sem) in lugar['var'].items():
            tarefas.append((quem, var, fontes[fonte], grupos, sem, lugar['pivo'], e['escala']))
with ThreadPoolExecutor(MAX) as ex: feitas = list(ex.map(lambda t: exporta(*t), tarefas))

doc = dict(cena=[1220, 540], nota='pivo em pixels do PNG, a partir do canto de cima à esquerda; pos relativa ao pivo do pai, em unidades da cena', pecas={}, elenco={})
for quem, nome, d in feitas: doc['pecas'].setdefault(quem, {})[nome] = d
for quem, p in CENA.items(): doc['pecas']['cena'][quem]['pos'] = list(p)
for quem, e in ELENCO.items():
    piv = {l['nome']: l['pivo'] for l in e['lugares']}; k = e['escala']; doc['elenco'][quem] = dict(posicao=e['posicao'], ordem=[])
    for l in e['lugares']:
        pai = piv[l['pai']] if l['pai'] else e['pe']
        doc['elenco'][quem]['ordem'].append(dict(lugar=l['nome'], pai=l['pai'], pos=[round((l['pivo'][0]-pai[0])*k, 1), round((l['pivo'][1]-pai[1])*k, 1)], opcoes=list(l['var']), inicial=l['inicial']))
json.dump(doc, open(f'{AQUI}/pecas.json', 'w'), ensure_ascii=False, indent=1)
print(len(feitas), 'peças')
