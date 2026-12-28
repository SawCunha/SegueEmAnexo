#!/usr/bin/env python3
"""Desenha as marcas inventadas (marcas/*.svg) e as peças do vídeo "TremOS ligando" (pecas-tremos/*.svg).
Os nomes e preços vêm de nomes.json: troque lá e rode refaz.sh. O texto sai em marcas/nome-*.svg, já em curvas."""
import json, os, re, subprocess, tempfile
import desenha
from desenha import AQUI, P, comp, pontas, bolinhas
NOMES = json.load(open(AQUI + '/nomes.json')); MA = AQUI + '/marcas/'; PT = AQUI + '/pecas-tremos/'
for d in (MA, PT): os.makedirs(d, exist_ok=True)
def svg(corpo, w, h, defs=''): return comp(f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="{-w/2:g} {-h/2:g} {w} {h}" width="{w}" height="{h}">{"<defs>"+defs+"</defs>" if defs else ""}{corpo}</svg>\n')
def grava(cam, corpo, w, h, defs=''): open(cam, 'w').write(svg(corpo, w, h, defs))
T = tempfile.mkdtemp()
def texto(cam, corpo, w, h):
    """texto editável só aqui: o arquivo gravado já é curva e não depende de fonte instalada"""
    t = T + '/t.svg'; open(t, 'w').write(svg(corpo, w, h)); r = subprocess.run(['vectorcraft-cli', 'convert', t, cam, '--outline-text'], capture_output=True, text=True)
    if r.returncode: raise SystemExit(r.stderr or r.stdout)
def adesivo(cam, corpo, w, h, defs='', borda=24):
    """contorno claro em volta de tudo, como o do logo, para a marca aparecer em qualquer fundo"""
    so = re.sub(r'<g clip-path.*?</g>', '', corpo); so = re.sub(r'fill="@\w+"', 'fill="@papel"', so); so = re.sub(r'stroke="@\w+"', 'stroke="@papel"', so); so = re.sub(r' (fill|stroke)-opacity="[^"]*"| clip-path="[^"]*"', '', so)
    so = re.sub(r'stroke-width="([\d.]+)"', lambda m: f'stroke-width="{float(m.group(1))+borda:g}"', so)
    grava(cam, f'<g>{so}</g>{corpo}', w, h, defs)

# ---------------------------------------------------------------- as três marcas
JAN = '''<g stroke="@linha" stroke-width="10" stroke-linejoin="round" stroke-linecap="round">
<path d="M-78 96 V-70 Q-78 -128 0 -128 Q78 -128 78 -70 V96 Z" fill="@noite"/><g clip-path="url(#vao)" stroke="none"><path d="M-80 -140 H80 V100 H-80 Z" fill="@azulc"/><circle cx="24" cy="-18" r="40" fill="@amarelo"/><path d="M-90 40 Q-40 -8 14 34 Q50 10 90 36 V110 H-90 Z" fill="@verde"/></g>
<path d="M-78 96 V-70 Q-78 -128 0 -128 Q78 -128 78 -70 V96 Z" fill="none"/>
<path d="M-84 -92 L-158 -122 L-164 84 L-84 98 Z" fill="@azul"/><path d="M-102 -74 L-144 -90 L-148 -14 L-102 -6 Z M-102 18 L-148 10 L-150 66 L-102 74 Z" fill="@noite" stroke-width="7"/>
<path d="M84 -92 L150 -134 L168 66 L84 98 Z" fill="@azul"/><path d="M102 -80 L138 -102 L146 -22 L102 -8 Z M102 16 L148 0 L152 54 L102 74 Z" fill="@noite" stroke-width="7"/>
<path d="M-98 98 H98 V128 H-98 Z" fill="@madeira"/><path d="M-56 98 q-4 -26 -18 -30 M-20 98 v-32 M22 98 q4 -26 16 -28 M56 98 q2 -20 14 -26" fill="none" stroke="@verdee" stroke-width="9"/>
<g fill="@magenta" stroke-width="7"><circle cx="-76" cy="62" r="15"/><circle cx="-20" cy="54" r="16"/><circle cx="40" cy="62" r="15"/><circle cx="74" cy="66" r="13"/></g></g>'''
adesivo(MA + 'uaindows.svg', JAN, 420, 340, '<clipPath id="vao"><path d="M-78 96 V-70 Q-78 -128 0 -128 Q78 -128 78 -70 V96 Z"/></clipPath>')
QUEIJO = '''<path d="M-84 22 V62 C-84 96 84 96 84 62 V22 Z" fill="@creme"/><ellipse cx="0" cy="22" rx="84" ry="30" fill="@papel"/><path d="M0 22 L34 49 V84 L0 60 Z" fill="@creme"/><path d="M0 22 L78 33 V72 Q58 82 34 86 V49 Z" fill="@amarelo" stroke="none" fill-opacity="0"/>
<circle cx="-46" cy="62" r="6" fill="@cinza" stroke="none"/><circle cx="-14" cy="70" r="5" fill="@cinza" stroke="none"/><circle cx="58" cy="60" r="6" fill="@cinza" stroke="none"/>'''
RED = '''<g stroke="@linha" stroke-width="10" stroke-linejoin="round" stroke-linecap="round"><path d="M-122 94 H122 L136 130 H-136 Z" fill="@amarelo"/><path d="M-122 94 H122" fill="none"/>
<path d="M-116 92 V-22 C-116 -120 116 -120 116 -22 V92 Z" fill="@noite"/>''' + QUEIJO + '''
<path d="M-116 92 V-22 C-116 -120 116 -120 116 -22 V92 Z" fill="@azulc" fill-opacity=".22"/><path d="M-90 60 V-18 Q-84 -58 -48 -74" fill="none" stroke="@branco" stroke-width="10"/><path d="M-26 -80 l8 -2" fill="none" stroke="@branco" stroke-width="10"/>
<path d="M-24 -96 L-34 -132 L-14 -118 L0 -142 L14 -118 L34 -132 L24 -96 Z" fill="@amarelo" stroke-width="8"/><path d="M-60 113 H60" fill="none" stroke="@laranja" stroke-width="8"/></g>'''
adesivo(MA + 'queijintosh.svg', RED, 420, 340)
TREM = '''<g stroke="@linha" stroke-width="10" stroke-linejoin="round" stroke-linecap="round"><path d="M-150 -96 H-34 V60 H-150 Z" fill="@verde"/><path d="M-164 -118 H-18 V-92 H-164 Z" fill="@verdee"/><rect x="-124" y="-66" width="62" height="56" rx="8" fill="@creme"/>
<path d="M-34 -40 H94 Q122 -40 122 -8 V60 H-34 Z" fill="@laranja"/><path d="M4 -36 V56 M52 -36 V56" fill="none" stroke-width="7"/><path d="M62 -44 L54 -96 H104 L96 -44 Z" fill="@verdee"/><path d="M-6 -44 q0 -28 20 -28 q20 0 20 28 Z" fill="@amarelo"/>
<circle cx="122" cy="8" r="17" fill="@amarelo"/><path d="M-160 56 H128 L166 104 H112 L104 82 H-160 Z" fill="@vinho"/>
<g fill="@cinzae"><circle cx="-112" cy="92" r="36"/><circle cx="-24" cy="92" r="36"/><circle cx="62" cy="100" r="27"/></g><path d="M-112 92 H-24" fill="none" stroke-width="14"/><g fill="@amarelo" stroke-width="7"><circle cx="-112" cy="92" r="11"/><circle cx="-24" cy="92" r="11"/><circle cx="62" cy="100" r="8"/></g></g>'''
adesivo(MA + 'trenux.svg', TREM, 420, 340)
# a marca do TremOS: o trem, uma folha da janela pendurada, o queijo na chaminé, tudo preso com fita
JUNTO = '<g transform="translate(-6 34)">' + TREM + '</g>' + '''<g transform="translate(-150 6) rotate(16)" stroke="@linha" stroke-width="10" stroke-linejoin="round"><path d="M-34 -84 L38 -92 L42 84 L-30 92 Z" fill="@azul"/><path d="M-16 -64 L22 -68 L24 -8 L-15 -3 Z M-14 18 L24 14 L26 62 L-12 66 Z" fill="@noite" stroke-width="7"/></g>
<g transform="translate(76 -98) rotate(-9) scale(.92)" stroke="@linha" stroke-width="10" stroke-linejoin="round">''' + QUEIJO + '''</g><g transform="translate(62 -86) rotate(-10)" stroke="@linha" stroke-width="8" stroke-linejoin="round"><path d="M-24 -4 L-34 -40 L-14 -26 L0 -50 L14 -26 L34 -40 L24 -4 Z" fill="@amarelo"/></g>
<g stroke="@linha" stroke-width="6" stroke-linejoin="round" fill="@creme"><path d="M-150 -70 L-70 -44 L-78 -18 L-158 -44 Z"/><path d="M46 -34 L118 -48 L124 -24 L52 -10 Z"/></g>'''
adesivo(MA + 'tremos.svg', JUNTO, 520, 420)

# ---------------------------------------------------------------- nomes: cada sistema com a sua letra
ESTILO = dict(uaindows='font-family="IBM Plex Sans Condensed" font-weight="bold" font-size="104" fill="@papel"', queijintosh='font-family="Lato" font-weight="400" font-size="92" letter-spacing="5" fill="@amarelo"',
              trenux='font-family="IBM Plex Mono" font-weight="bold" font-size="92" fill="@verde"')
for k, e in ESTILO.items(): texto(MA + f'nome-{k}.svg', f'<text x="0" y="34" text-anchor="middle" {e}>{NOMES[k]}</text>', 760, 160)
# TremOS: cada letra vem de um dos três, presa com fita
DE = ['trenux', 'trenux', 'queijintosh', 'uaindows', 'queijintosh', 'uaindows']; COR = dict(trenux='@verde', queijintosh='@amarelo', uaindows='@azulc')
FON = dict(uaindows='font-family="IBM Plex Sans Condensed" font-weight="bold"', queijintosh='font-family="Lato" font-weight="900"', trenux='font-family="IBM Plex Mono" font-weight="bold"')
for i, l in enumerate(NOMES['tremos']):
    d = DE[i % 6]; b = f'text-anchor="middle" x="0" y="84" font-size="250" {FON[d]} stroke-linejoin="round"'
    texto(MA + f'nome-tremos-{i+1}.svg', f'<text {b} fill="@papel" stroke="@papel" stroke-width="46">{l}</text><text {b} fill="@linha" stroke="@linha" stroke-width="24">{l}</text><text {b} fill="{COR[d]}">{l}</text>', 340, 380)

# ---------------------------------------------------------------- peças do vídeo
def peca(n, corpo, w, h, defs=''): grava(PT + n + '.svg', corpo, w, h, defs)
peca('escuro', '<rect x="-1020" y="-600" width="2040" height="1200" fill="@linha"/>', 2040, 1200)
peca('nulo', '<rect x="-1" y="-1" width="2" height="2" fill="@linha" fill-opacity=".01"/>', 4, 4)
peca('luzinha', '<circle r="26" fill="@verde" fill-opacity=".25"/><circle r="11" fill="@verde"/>', 80, 80)
borda = '<path d="M-960 -600 V600 M960 -600 V600" stroke="@linha" stroke-width="16"/>'
# painel de cada um: 1920 de largura, encolhe só no x
quad = ''.join(f'<rect x="{x}" y="{y}" width="150" height="150" fill="@verdee" fill-opacity="{o}"/>' for x, y, o in ((-900, -480, .5), (-740, -480, .3), (-900, -320, .3), (740, 330, .5), (580, 330, .3), (740, 170, .3), (-900, 330, .3), (740, -480, .25)))
peca('painel_uaindows', f'<rect x="-960" y="-600" width="1920" height="1200" fill="@carpetes"/>{quad.replace("@verdee", "@carpete")}{borda}', 1940, 1200)
peca('painel_trenux', f'<rect x="-960" y="-600" width="1920" height="1200" fill="@linha"/>{borda.replace("@linha", "@verdee")}', 1940, 1200)
peca('painel_queijintosh', '<rect x="-960" y="-600" width="1920" height="1200" fill="@vinho"/><rect x="-960" y="-600" width="1920" height="1200" fill="@linha" fill-opacity=".45"/>' + ''.join(f'<path d="M{x} -600 V600" stroke="@linha" stroke-opacity=".35" stroke-width="60"/>' for x in range(-900, 961, 240)) + borda.replace('@linha', '@amarelo'), 1940, 1200)
peca('luz', '<path d="M-60 -600 L60 -600 L330 420 L-330 420 Z" fill="@papel" fill-opacity=".13"/><path d="M-34 -600 L34 -600 L220 420 L-220 420 Z" fill="@papel" fill-opacity=".13"/><ellipse cx="0" cy="420" rx="330" ry="46" fill="@papel" fill-opacity=".16"/>', 800, 1240)
import random; s = random.Random(4); lin = ''
for y in range(-900, 900, 44):
    x = -520
    for _ in range(s.randint(2, 5)):
        w = s.choice((40, 70, 110, 160)); lin += f'<rect x="{x}" y="{y}" width="{w}" height="14" rx="4" fill="@verde" fill-opacity=".28"/>'; x += w + 20
peca('linhas', lin, 1200, 1900)
# a mesma barrinha para os três: é a piada
peca('barra', '<rect x="-190" y="-22" width="380" height="44" rx="12" fill="@linha" stroke="@papel" stroke-width="7"/>', 420, 80)
peca('cheio', '<rect x="0" y="-13" width="360" height="26" rx="6" fill="@amarelo"/>', 760, 60)          # a origem é a ponta esquerda
peca('pedestal', '''<g stroke="@linha" stroke-width="10" stroke-linejoin="round"><path d="M-250 -34 Q-250 -58 -226 -58 H226 Q250 -58 250 -34 V-10 H-250 Z" fill="@magenta"/><path d="M-250 -10 l14 20 l14 -20 l14 20 l14 -20 M250 -10 l-14 20 l-14 -20 l-14 20 l-14 -20" fill="none" stroke="@amarelo" stroke-width="7"/>
<path d="M-216 -6 H216 V26 H-216 Z" fill="@papel"/><path d="M-160 26 H160 L148 300 H-148 Z" fill="@creme"/><path d="M-100 40 V300 M-50 40 V300 M0 40 V300 M50 40 V300 M100 40 V300" stroke="@cinza" stroke-width="9"/><path d="M92 26 H160 L148 300 H96 Z" fill="@linha" fill-opacity=".16" stroke="none"/></g>''', 560, 640)
peca('cordao', '<g stroke-linejoin="round" stroke-linecap="round" fill="none"><path d="M-210 60 V-6 M210 60 V-6" stroke="@amarelo" stroke-width="14"/><path d="M-210 0 Q0 60 210 0" stroke="@linha" stroke-width="22"/><path d="M-210 0 Q0 60 210 0" stroke="@magenta" stroke-width="10"/></g>', 520, 200)
def etiqueta(n, w, chique):
    cor, h = ('@amarelo', 104) if chique else ('@papel', 68)
    f = f'font-family="{"Lato" if chique else "IBM Plex Sans Condensed"}" font-weight="{900 if chique else "bold"}" font-size="{68 if chique else 42}"'
    laco = '<path d="M0 0 V34" stroke="@linha" stroke-width="7"/>'
    corpo = f'''<g stroke="@linha" stroke-width="8" stroke-linejoin="round"><path d="M0 0 L0 30" fill="none" stroke-width="7"/><path d="M{-w/2} 46 L{-w/2+22} 26 H{w/2-22} L{w/2} 46 V{26+h} H{-w/2} Z" fill="{cor}"/><circle cx="0" cy="36" r="5" fill="@linha" stroke="none"/></g>
<text x="0" y="{26+h*.82:.0f}" text-anchor="middle" {f} fill="@linha">{NOMES["preco_"+n]}</text>'''
    texto(PT + f'preco_{n}.svg', corpo, 440, 280)
etiqueta('uaindows', 160, False); etiqueta('trenux', 150, False); etiqueta('queijintosh', 370, True)
peca('brilho', '<path d="M0 -60 Q6 -6 60 0 Q6 6 0 60 Q-6 6 -60 0 Q-6 -6 0 -60 Z" fill="@papel" stroke="@linha" stroke-width="6" stroke-linejoin="round"/>', 140, 140)
peca('poeira', ''.join(f'<circle cx="{x}" cy="{y}" r="{r}" fill="@linha"/>' for x, y, r in NUV) + ''.join(f'<circle cx="{x}" cy="{y}" r="{r-11}" fill="@cinza"/>' for x, y, r in NUV) if (NUV := ((-330, 20, 130), (-190, -110, 150), (10, -150, 170), (210, -100, 150), (340, 30, 130), (200, 130, 140), (0, 150, 160), (-200, 130, 140), (0, 0, 220))) else '', 1100, 800)
peca('estrela', f'<path d="{P(pontas(11, 80, 150))}" fill="@amarelo" stroke="@linha" stroke-width="10" stroke-linejoin="round"/>', 420, 420)
peca('fita', '<path d="M-62 -18 L58 -24 L64 16 L-56 24 Z" fill="@creme" stroke="@linha" stroke-width="7" stroke-linejoin="round"/>', 160, 80)
for k, c in enumerate(('@azulc', '@amarelo', '@verde')):                         # a barra final: três pedaços emendados
    peca(f'pedaco{k+1}', f'<rect x="-92" y="-22" width="184" height="44" rx="6" fill="@linha" stroke="@papel" stroke-width="7"/><rect x="-80" y="-12" width="160" height="24" rx="3" fill="{c}"/>', 220, 80)
print(len(os.listdir(MA)), 'marcas e nomes;', len(os.listdir(PT)), 'peças do ligar')
