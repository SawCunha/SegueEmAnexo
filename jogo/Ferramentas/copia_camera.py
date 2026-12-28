#!/usr/bin/env python3
"""Traz as peças da câmera da ala para o jogo. Só lê arte/camera/. Rode de novo quando a arte mudar:
    python3 jogo/Ferramentas/copia_camera.py [pasta do projeto, com arte/]
Deixa cada peça com lados múltiplos de 4, que a compressão pede: a sobra é transparente e fica à direita e embaixo, então o pivô não muda.
As poses do jogo ficam em Resources/Dados/camera.json. No fim, avisa se alguma ficou diferente da arte."""
import json, os, sys
from PIL import Image
JOGO = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
RAIZ = sys.argv[1] if len(sys.argv) > 1 else os.path.dirname(JOGO)
CAM = RAIZ + '/arte/camera'; REC = JOGO + '/Assets/SegueEmAnexo/Resources'
doc = json.load(open(CAM + '/pecas.json'))
saida = dict(cena=doc['cena'], pecas={}, elenco=doc['elenco'])
for quem, pecas in doc['pecas'].items():
    os.makedirs(f'{REC}/Ala/{quem}', exist_ok=True); saida['pecas'][quem] = {}
    for nome, p in pecas.items():
        im = Image.open(f"{CAM}/{p['arquivo']}").convert('RGBA'); w, h = im.size; W, H = w + -w % 4, h + -h % 4
        quadro = Image.new('RGBA', (W, H)); quadro.paste(im, (0, 0)); quadro.save(f'{REC}/Ala/{quem}/{nome}.png', optimize=True)
        saida['pecas'][quem][nome] = dict(tamanho=[W, H], pivo=p['pivo'], **({'pos': p['pos']} if 'pos' in p else {}))
with open(REC + '/Ala/pecas.json', 'w') as f: json.dump(saida, f, ensure_ascii=False, indent=1)

jogo = json.load(open(REC + '/Dados/camera.json'))['poses'] if os.path.exists(REC + '/Dados/camera.json') else {}
for quem, poses in json.load(open(CAM + '/poses.json'))['poses'].items():
    for nome, p in poses.items():
        q = jogo.get(quem, {}).get(nome, {})
        olhar = q.get('olhar') or q.get('direcao')
        if olhar != p['olhar'] or q.get('pecas', {}) != p['pecas'] or q.get('giros', {}) != p['giros']: print(f'pose diferente da arte: {quem} {nome}')
