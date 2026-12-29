#!/usr/bin/env python3
"""Desenha as peças das interrupções leves e as grava em Resources/Interrupcoes, com medidas e pivôs em pecas.json. Só lê arte/.
    python3 jogo/Ferramentas/arte_das_interrupcoes.py [pasta do projeto, com arte/]
A Mimosa e o Zé saem dos originais deles; o resto nasce aqui, em SVG, com as cores de arte/paleta.gpl. Precisa de vectorcraft-cli e python3-pil.
As medidas são em unidades da tela de 1920x1080; a imagem tem o dobro, para telas maiores."""
import json, os, re, subprocess, sys, tempfile
from concurrent.futures import ThreadPoolExecutor
from PIL import Image
sys.dont_write_bytecode = True
JOGO = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
RAIZ = os.path.abspath(sys.argv[1]) if len(sys.argv) > 1 else os.path.dirname(JOGO)
ARTE = RAIZ + '/arte'; REC = JOGO + '/Assets/SegueEmAnexo/Resources/Interrupcoes'; T = tempfile.mkdtemp()
sys.path.insert(0, ARTE + '/ferramentas')
from partes import recorta
DOBRO = 2
L, PAPEL, CREME, CINZAC, CINZA, CINZAE, NOITE, AZUL, AZULC, VERDE, VERDEE, AMARELO, LARANJA, ROXO, BRANCO = (
    '#2a1726', '#fff6e0', '#f3e2b8', '#d9d6cf', '#a8a39f', '#5e5a66', '#26304f', '#3f78b5', '#9cc9e3', '#3f9a4e', '#27663b', '#ffc928', '#f58a2b', '#7a4b96', '#ffffff')
TRACO = f'stroke="{L}" stroke-width="4" stroke-linejoin="round" stroke-linecap="round"'

def converte(svg, lado, nome, pivo_no_meio=True):
    """O desenho é feito em volta de (0, 0), que vira o pivô."""
    png = f'{T}/{nome}.png'
    r = subprocess.run(['vectorcraft-cli', 'convert', svg, png, '--width', str(lado), '--background', 'transparent'], capture_output=True, text=True)
    if r.returncode or '"warnings":[]' not in r.stdout: raise SystemExit(f'{nome}: {r.stdout} {r.stderr}')
    return Image.open(png).convert('RGBA')

def corta(im, nome):
    """Tira a sobra, deixa os lados em múltiplos de 4, que a compressão pede, e guarda o pivô."""
    cx = im.getbbox(); x0, y0 = max(cx[0] - 2, 0), max(cx[1] - 2, 0); im2 = im.crop((x0, y0, cx[2] + 2, cx[3] + 2))
    w, h = im2.size; q = Image.new('RGBA', (w + -w % 4, h + -h % 4)); q.paste(im2, (0, 0)); q.save(f'{REC}/{nome}.png', optimize=True)
    return nome, dict(largura=q.width / DOBRO, altura=q.height / DOBRO, pivo=[(im.width / 2 - x0) / DOBRO, (im.height / 2 - y0) / DOBRO])

def daqui(nome, corpo, raio=220):
    svg = f'{T}/{nome}.svg'
    open(svg, 'w').write(f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="{-raio} {-raio} {2*raio} {2*raio}" width="{2*raio}" height="{2*raio}"><g {TRACO}>{corpo}</g></svg>')
    return corta(converte(svg, 2 * raio * DOBRO, nome), nome)

def de_arte(nome, arquivo, grupos, sem, pivo, escala, raio=900):
    svg = f'{T}/{nome}.svg'; recorta(arquivo, grupos, pivo, svg, sem, raio)
    return corta(converte(svg, round(2 * raio * escala * DOBRO), nome), nome)

# ---------------------------------------------------------------- Mimosa de lado, com as pernas soltas
MIMOSA, CAMERA, K = ARTE + '/personagens/mimosa.svg', ARTE + '/camera/originais/mimosa-camera.svg', 0.33
def perna(nome, cor, casco):
    s = 9 * K; risca = f'<path d="M0 {160*K} v{26*K}" stroke-width="{6*K}"/>' if casco else ''
    return nome, (f'<path d="M{-33*K} {-40*K} V{150*K} H{33*K} V{-40*K} Z" fill="{cor}" stroke="none"/><path d="M{-33*K} {8*K} V{150*K} H{33*K} V{8*K}" fill="none" stroke-width="{s}"/>'
                  f'<path d="M{-36*K} {148*K} H{36*K} L{42*K} {192*K} H{-42*K} Z" fill="{CINZAE}" stroke-width="{s}"/>{risca}')

# ---------------------------------------------------------------- objetos
def papel(w, h, cor, linhas, dobra=16):
    x, y = -w / 2, -h / 2
    s = f'<path d="M{x} {y} H{-x-dobra} L{-x} {y+dobra} V{-y} H{x} Z" fill="{cor}"/><path d="M{-x-dobra} {y} V{y+dobra} H{-x}" fill="{CINZAC}"/>'
    return s + ''.join(f'<path d="M{x+12} {y+18+i*13} h{(w-24)*k}" stroke="{CINZA}" stroke-width="4"/>' for i, k in enumerate(linhas))

DESENHOS = dict([
    perna('mimosa_perna', PAPEL, True), perna('mimosa_perna_de_tras', CINZAC, False),
    ('telefone_base', f'<path d="M-66 44 C-64 6 -44 -22 -30 -26 H30 C44 -22 64 6 66 44 Z" fill="{AZUL}"/><path d="M-66 44 C-65 30 -62 20 -58 12 C-20 30 30 30 60 16 C64 24 65 34 66 44 Z" fill="{L}" fill-opacity=".18" stroke="none"/>'
                      f'<path d="M-72 44 H72 V56 H-72 Z" fill="{CINZAE}"/><circle cx="0" cy="10" r="25" fill="{PAPEL}"/><circle cx="0" cy="10" r="8" fill="{AMARELO}"/>'
                      + ''.join(f'<circle cx="{x}" cy="{y}" r="2.6" fill="{L}" stroke="none"/>' for x, y in ((0, -8), (13, -3), (18, 10), (13, 23), (0, 28), (-13, 23), (-18, 10), (-13, -3)))
                      + f'<path d="M-40 -26 V-36 M40 -26 V-36" stroke-width="12"/>'),
    ('telefone_fone', f'<path d="M-74 14 C-78 -12 -58 -26 -34 -26 H34 C58 -26 78 -12 74 14 C74 22 34 22 34 14 C34 2 28 -4 18 -4 H-18 C-28 -4 -34 2 -34 14 C-34 22 -74 22 -74 14 Z" fill="{AZUL}"/><path d="M-56 -8 C-50 -16 -40 -18 -30 -18 H10" fill="none" stroke="{AZULC}" stroke-width="5"/>'),
    ('telefone_toque', ''.join(f'<path d="M{s*92} -34 C{s*106} -20 {s*106} 6 {s*92} 20 M{s*112} -48 C{s*132} -26 {s*132} 12 {s*112} 34" fill="none" stroke="{L}" stroke-width="13"/><path d="M{s*92} -34 C{s*106} -20 {s*106} 6 {s*92} 20 M{s*112} -48 C{s*132} -26 {s*132} 12 {s*112} 34" fill="none" stroke="{AMARELO}" stroke-width="6"/>' for s in (-1, 1))),
    ('aviao', f'<path d="M-78 4 L66 -44 L-8 20 Z" fill="{CINZAC}"/><path d="M66 -44 L-78 4 L-34 14 Z" fill="{BRANCO}"/><path d="M66 -44 L-34 14 L-28 46 L-8 20 Z" fill="{AZULC}"/><path d="M66 -44 L-8 20 L38 40 Z" fill="{PAPEL}"/><path d="M8 12 L34 22 M20 2 L42 10" stroke="{CINZA}"/>'),
    ('bola', f'<path d="M-30 -14 L-12 -32 L14 -30 L32 -12 L30 14 L12 32 L-16 30 L-34 10 Z" fill="{BRANCO}"/><path d="M-34 10 L-16 30 L12 32 L30 14 C10 22 -16 22 -34 10 Z" fill="{AZULC}" stroke="none"/>'
             f'<path d="M-30 -14 L-6 -8 L14 -30 M-6 -8 L-12 14 L12 32 M-12 14 L-34 10 M-6 -8 L18 4 L32 -12 M18 4 L12 32" fill="none" stroke-width="3"/><path d="M-30 -14 L-12 -32 L14 -30 L32 -12 L30 14 L12 32 L-16 30 L-34 10 Z" fill="none"/>'),
    ('folha_1', papel(72, 92, PAPEL, (.55, 1, .9, 1, .4))),
    ('folha_2', papel(62, 62, AZULC, (.5, .9, .7), 12).replace(f'stroke="{CINZA}"', f'stroke="{AZUL}"')),
    ('folha_3', f'<path d="M-24 -52 H24 V44 l-8 8 l-8 -8 l-8 8 l-8 -8 l-8 8 l-8 -8 Z" fill="{BRANCO}"/>' + ''.join(f'<path d="M-14 {-38+i*13} h{w}" stroke="{CINZA}"/>' for i, w in enumerate((28, 18, 28, 22, 28, 12)))),
    ('vento', ''.join(f'<path d="M-190 {y} C-90 {y-14} 10 {y+14} {x} {y} C{x+44} {y-6} {x+50} {y-40} {x+22} {y-42} C{x+4} {y-42} {x} {y-24} {x+14} {y-18}" fill="none" stroke="{c}" stroke-width="{e}"/>' for c, e in ((L, 11), (PAPEL, 5)) for y, x in ((0, 110), (30, 40)))),
    ('espirro', f'<path d="M96 -6 L18 -46 L26 -24 L-44 -40 L-20 -16 L-92 -4 L-24 10 L-52 40 L18 20 L14 42 Z" fill="{AZULC}"/><path d="M70 -4 L8 -22 L14 -10 L-34 -6 L14 8 L8 22 Z" fill="{BRANCO}" stroke="none"/>'
                + ''.join(f'<circle cx="{x}" cy="{y}" r="{r}" fill="{AZULC}"/>' for x, y, r in ((-84, -40, 8), (-104, 24, 6), (-72, 48, 5), (-60, -62, 5)))),
    ('gota', f'<path d="M0 -24 C10 -8 16 0 16 10 A16 16 0 0 1 -16 10 C-16 0 -10 -8 0 -24 Z" fill="{AZULC}"/><path d="M-7 8 a8 8 0 0 0 6 9" fill="none" stroke="{BRANCO}"/>'),
    ('derrapada', ''.join(f'<path d="M{x} 0 C{x-6} -18 {x+6} -34 {x} -56" fill="none" stroke="{c}" stroke-width="{e}"/>' for c, e in ((L, 13), (PAPEL, 6)) for x in (-24, 0, 24))),
    ('balao_ponta', f'<path d="M-12 -15 L20 0 L-12 15" fill="{PAPEL}"/>'),
    # O elevador fica na sala da câmera, em unidades da cena: o pivô é o meio do chão da porta. Objeto de cenário, contorno cinza.
    ('elevador_vao', f'<g stroke="{CINZAE}"><path d="M-74 0 V-266 H74 V0 Z" fill="{CINZA}"/><path d="M-60 0 V-250 H60 V0 Z" fill="{L}"/><path d="M-44 0 V-226 H44 V0 Z" fill="{NOITE}" stroke="none"/><path d="M-60 0 L-44 -26 H44 L60 0 Z" fill="{CINZAE}" stroke="none"/><path d="M-44 -110 H44" stroke="{CINZA}" stroke-width="6"/>'
                     f'<path d="M-30 -226 L-44 -26 H44 L30 -226 Z" fill="{AMARELO}" fill-opacity=".22" stroke="none"/></g>'),
    ('elevador_folha', f'<g stroke="{CINZAE}"><path d="M0 0 V-250 H60 V0 Z" fill="{CINZAC}"/><path d="M10 -236 V-14" stroke="{BRANCO}" stroke-width="5"/><path d="M60 0 V-250 H52 V0 Z" fill="{CINZA}" stroke="none"/></g>'),
    ('elevador_placa', f'<path d="M-38 -17 H38 V17 H-38 Z" fill="{L}" stroke="{CINZAE}"/><path d="M-22 8 L-12 -8 L-2 8 Z M2 -8 L12 8 L22 -8 Z" fill="{CINZAE}" stroke="none"/>'),
    ('elevador_luz', f'<path d="M-38 -17 H38 V17 H-38 Z" fill="{L}" stroke="{AMARELO}" stroke-width="5"/><path d="M-22 8 L-12 -8 L-2 8 Z" fill="{AMARELO}" stroke="none"/><path d="M2 -8 L12 8 L22 -8 Z" fill="{CINZAE}" stroke="none"/><path d="M-56 -10 l-14 -5 M-56 8 l-14 5 M56 -10 l14 -5 M56 8 l14 5" stroke="{AMARELO}" stroke-width="6"/>'),
])

# O Zé já existe em peças grandes, nos avisos da abertura: aqui só encolhe.
def ze():
    d = json.load(open(ARTE.replace('/arte', '/jogo') + '/Assets/SegueEmAnexo/Resources/Avisos/pecas.json')); z = d['ze']; k = 0.48; saida = []
    for p in z['pecas']:
        if p['nome'] in ('corpo', 'microfone', 'boca_1'): continue
        im = Image.open(f"{JOGO}/Assets/SegueEmAnexo/Resources/Avisos/ze/{p['nome']}.png").convert('RGBA'); f = k * DOBRO / z['escala']
        w, h = round(im.width * f), round(im.height * f); W, H = w + -w % 4, h + -h % 4
        q = Image.new('RGBA', (W, H)); q.paste(im.resize((w, h), Image.LANCZOS), (0, 0)); q.save(f"{REC}/ze_{p['nome']}.png", optimize=True)
        saida.append(('ze_' + p['nome'], dict(largura=W / DOBRO, altura=H / DOBRO, pivo=[round(-p['x'] * k, 2), round(-p['y'] * k, 2)])))      # todas com o pivô entre os pés
    return saida

if __name__ == '__main__':
    os.makedirs(REC, exist_ok=True)
    for velho in os.listdir(REC):
        if velho.endswith('.png'): os.remove(f'{REC}/{velho}')
    p, c = MIMOSA, CAMERA
    tarefas = [lambda n=n, s=s: daqui(n, s, 300 if n.startswith('elevador') else 220) for n, s in DESENHOS.items()] + [lambda a=a: de_arte(a[0], *a[1:], K) for a in (
        ('mimosa_corpo', p, ['ubere', 'corpo'], (), (560, 590)), ('mimosa_rabo', p, ['rabo'], (), (862, 300)), ('mimosa_cabeca', p, ['cabeca'], ('olhos', 'boca', 'samambaia'), (320, 340)),
        ('mimosa_olhos', c, ['olhos_base'], (), (254, 236)), ('mimosa_olhos_fechados', c, ['olhos_fechados'], (), (254, 236)), ('mimosa_pupilas', c, ['pupilas'], (), (254, 248)),
        ('mimosa_boca', c, ['boca_parado'], (), (250, 418)), ('mimosa_boca_muuu', c, ['boca_muuu'], (), (250, 418)), ('mimosa_samambaia', p, ['samambaia'], (), (196, 420)))]
    with ThreadPoolExecutor(3) as ex: lista = dict(ex.map(lambda t: t(), tarefas))
    lista.update(ze())
    json.dump(dict(sorted(lista.items())), open(REC + '/pecas.json', 'w'), indent=1); print(len(lista), 'peças')
