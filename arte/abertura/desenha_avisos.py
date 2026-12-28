#!/usr/bin/env python3
"""Desenha os quadros de aviso: avisos/<quem>/<peça>.svg, avisos/fundo.svg, avisos/placa.svg e os textos (só para a prévia).
As peças de uma mesma pessoa têm todas o mesmo tamanho: empilhadas no mesmo lugar, na ordem da lista ORDEM, montam a figura.
A origem (0,0) fica entre os pés. Os personagens de ../personagens são só lidos. Rode por refaz.sh."""
import json, math, os, re, subprocess, tempfile
from desenha import ARTE, AQUI, comp, defs
from desenha import grupo as _grupo
from partes import _acha, _pai
def grupo(s, gid, sem=()): return f'<g {_pai(s, _acha(s, gid)[0])}>{_grupo(s, gid, sem)}</g>'      # com o traço que a peça herdava no original
def meu(c): return f'<g stroke="@linha" stroke-width="9" stroke-linejoin="round" stroke-linecap="round">{c}</g>'
AV = AQUI + '/avisos/'; TXT = AQUI + '/avisos/textos-previa/'
for d in (AV, TXT): os.makedirs(d, exist_ok=True)
le = lambda f: open(f'{ARTE}/{f}').read()
def conjunto(quem, pe, w, h, pecas, d=''):
    """w e h: tamanho do quadro; pe: ponto entre os pés, em coordenadas do desenho original"""
    os.makedirs(AV + quem, exist_ok=True)
    for n, corpo in pecas.items():
        if 'id="' not in corpo[:200]: corpo = meu(corpo)              # peça desenhada aqui
        open(f'{AV}{quem}/{n}.svg', 'w').write(comp(f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="{-w/2:g} {-h/2:g} {w} {h}" width="{w}" height="{h}">{"<defs>"+d+"</defs>" if d else ""}<g transform="translate({-pe[0]} {-pe[1]})">{corpo}</g></svg>\n'))
def bocas(b0, x, y, e=1, dente=True):
    """fechada, meia, aberta e em O, no ponto (x, y)"""
    g = lambda c: f'<g transform="translate({x} {y}) scale({e})" stroke-width="7">{c}</g>'
    return dict(boca_0=b0,
        boca_1=g('<path d="M-32 -8 Q0 -2 32 -10 Q26 18 0 18 Q-26 18 -32 -8 Z" fill="@vinho"/>' + ('<path d="M-24 -5 Q0 -1 25 -6 L22 3 Q0 6 -20 3 Z" fill="@papel" stroke="none"/>' if dente else '')),
        boca_2=g('<path d="M-36 -14 Q0 -8 36 -16 Q36 34 0 34 Q-36 34 -36 -14 Z" fill="@vinho"/><path d="M-22 26 Q0 8 22 25 Q12 32 0 32 Q-14 32 -22 26 Z" fill="@magenta" stroke="none"/>' + ('<path d="M-30 -10 Q0 -5 30 -11 L27 0 Q0 4 -27 0 Z" fill="@papel" stroke="none"/>' if dente else '')),
        boca_3=g('<ellipse cx="0" cy="6" rx="16" ry="19" fill="@vinho"/>'))
tubo = lambda d, w, cor, e=14: f'<path d="{d}" fill="none" stroke="@linha" stroke-width="{w+e}"/><path d="{d}" fill="none" stroke="{cor}" stroke-width="{w}"/>'

# ---------------------------------------------------------------- Cidinha, com a prancheta
s = le('personagens/cidinha.svg')
conjunto('cidinha', (300, 905), 640, 1900, dict(
    atras=grupo(s, 'cabelo_tras'), corpo=''.join(grupo(s, g) for g in ('sombra_chao', 'pernas', 'corpo', 'braco_D', 'braco_E')), cabeca=grupo(s, 'cabeca', ('boca', 'olhos', 'oculos')),
    olhos=grupo(s, 'olhos'), olhos_fechados='<g stroke-width="7"><ellipse cx="256" cy="378" rx="27" ry="24" fill="@verde"/><ellipse cx="336" cy="376" rx="25" ry="23" fill="@verde"/><path d="M231 386 Q256 402 281 386 M313 384 Q336 400 359 384" fill="none"/></g>',
    oculos=grupo(s, 'oculos'), **bocas(grupo(s, 'boca'), 297, 442, .82)), defs(s))

# ---------------------------------------------------------------- Zé Eficiência, feliz. Uma das mãos tem seis dedos: é a piada do texto
def mao(x, y, n, giro, lado):
    d = ''
    for k in range(n):
        a = math.radians(giro - 90 + (k - (n-1)/2) * (150/(n)))
        d += f'M{x} {y} L{x+46*math.cos(a):.0f} {y+46*math.sin(a):.0f} '
    return f'<path d="{d}" fill="none" stroke="@linha" stroke-width="22"/><path d="{d}" fill="none" stroke="@cinza" stroke-width="9"/><circle cx="{x}" cy="{y}" r="23" fill="@cinza" stroke-width="8"/>'
s = le('videos/final-07/pecas/ze.svg'); ini = s.index('<g stroke='); m = s[ini:]
corpo_ze = re.search(r'<path d="M-84 40.*?(?=<rect x="-118")', m, re.S).group(0)
braco = lambda sx: tubo(f'M{74*sx} 74 C{140*sx} 66 {182*sx} 26 {186*sx} -36', 16, '@cinza')
conjunto('ze', (0, 330), 640, 1300, dict(
    corpo='<ellipse cx="0" cy="322" rx="92" ry="12" fill="@linha" fill-opacity=".22" stroke="none"/>',
    braco_seis=braco(-1) + mao(-186, -58, 6, -6, -1), braco=braco(1) + mao(186, -58, 4, 8, 1),
    tronco=corpo_ze,
    cabeca='<path d="M0 -166 L0 -204"/><circle cx="0" cy="-214" r="14" fill="@amarelo" stroke-width="7"/><path d="M-118 -60 l-14 0 M118 -60 l14 0" stroke-width="30"/><rect x="-118" y="-166" width="236" height="212" rx="84" fill="@laranja"/><path d="M-84 -146 Q-60 -156 -30 -157" fill="none" stroke="@papel" stroke-opacity=".7" stroke-width="8"/><rect x="-94" y="-140" width="188" height="150" rx="58" fill="@noite" stroke-width="7"/>',
    olhos='<path d="M-60 -76 Q-42 -108 -24 -76 M24 -76 Q42 -108 60 -76" fill="none" stroke="@amarelo" stroke-width="13"/>',
    olhos_fechados='<path d="M-60 -86 H-24 M24 -86 H60" fill="none" stroke="@amarelo" stroke-width="13"/>',
    boca_0='<path d="M-42 -42 Q0 -12 42 -42" fill="none" stroke="@amarelo" stroke-width="12"/>', boca_1='<path d="M-46 -46 Q0 -4 46 -46 Z" fill="@amarelo" stroke="@amarelo" stroke-width="6"/>',
    boca_2='<path d="M-50 -52 Q0 -46 50 -52 Q46 -4 0 -4 Q-46 -4 -50 -52 Z" fill="@amarelo" stroke="@amarelo" stroke-width="6"/><path d="M-24 -13 Q0 -28 24 -13 Q0 -2 -24 -13 Z" fill="@laranja" stroke="none"/>', boca_3='<ellipse cx="0" cy="-30" rx="16" ry="18" fill="@amarelo" stroke="none"/>',
    microfone='<path d="M130 -50 C130 10 100 24 74 18" fill="none" stroke-width="8"/><circle cx="70" cy="18" r="9" fill="@linha"/>')) 

# ---------------------------------------------------------------- Minino: o fogo apagou e o cabelo ainda solta fumaça
s = le('personagens/minino.svg')
TORRADO = '''<path d="M190 176 C184 150 176 140 186 116 C198 124 206 134 208 146 C210 118 206 96 224 76 C234 96 236 112 238 130 C246 108 246 84 264 62 C272 86 276 106 276 128 C284 112 288 98 302 88 C310 108 306 126 306 144 C314 134 320 126 334 124 C338 146 330 160 326 176 Z" fill="@cinzae"/>
<path d="M224 76 C234 96 236 112 238 130 L226 118 Z M264 62 C272 86 276 106 276 128 L264 104 Z M302 88 C310 108 306 126 306 144 L296 122 Z" fill="@linha" stroke="none"/><path d="M206 168 q6 -10 14 0 M252 166 q8 -14 18 0 M296 168 q6 -10 14 0" fill="none" stroke="@laranja" stroke-width="9"/>'''
conjunto('minino', (258, 726), 560, 1560, dict(
    corpo=''.join(grupo(s, g) for g in ('sombra_chao', 'pernas', 'corpo', 'cracha', 'braco_D', 'braco_E')), torrado=TORRADO, cabeca=grupo(s, 'cabeca', ('fogo', 'olhos', 'boca')),
    olhos=grupo(s, 'olhos'), olhos_fechados='<path d="M166 318 Q204 344 242 318 M276 318 Q314 344 352 318" fill="none" stroke-width="10"/>', **bocas(grupo(s, 'boca'), 259, 384, .82)), defs(s))
f = le('videos/final-07/pecas/fumaca.svg'); f = f[f.index('<path'):f.rindex('</svg>')]
open(AV + 'minino/fumaca.svg', 'w').write(f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="-90 -90 180 180" width="180" height="180">{f}</svg>\n')

# ---------------------------------------------------------------- Seu Geraldão, de braços cruzados: mãos novas, com quatro dedos
s = le('personagens/seu-geraldao.svg'); g = grupo(s, 'corpo', ('cracha',)); cr = grupo(s, 'cracha')
cr = re.sub(r'<path d="M560 470 L566 498"[^>]*/>', '', cr)
dedo = lambda d, w=25: tubo(d, w, '@clara')
ATRAS = tubo('M586 442 C632 486 662 540 640 580 C616 612 520 604 330 566', 76, '@noite') + '<path d="M650 500 Q664 536 656 562" fill="none" stroke="@azul" stroke-width="7" stroke-opacity=".7"/>'
FRENTE = tubo('M176 442 C128 486 96 546 122 590 C152 630 270 596 448 540', 76, '@noite') + '''<path d="M110 508 Q98 540 102 566" fill="none" stroke="@azul" stroke-width="7" stroke-opacity=".7"/><path d="M300 610 Q360 596 410 580" fill="none" stroke="@linha" stroke-width="6"/>
<path d="M440 496 L476 484 L502 560 L464 574 Z" fill="@papel" stroke-width="7"/>'''
# mão da frente, pousada no outro braço: palma e quatro dedos juntos; o polegar aponta para cima
MAO = dedo('M520 494 C534 478 544 466 546 450', 26) + '<path d="M482 494 C500 478 536 476 556 488 L560 552 C536 566 508 566 494 556 Z" fill="@clara" stroke-width="7"/>' + dedo('M546 500 L598 494') + dedo('M548 524 L606 522') + dedo('M544 548 L598 550') + '<path d="M536 486 L560 486 L560 560 L530 556 Z" fill="@clara" stroke="none"/><path d="M553 512 h14 M553 537 h14" stroke-width="6"/>'
# pontas dos dedos da outra mão, saindo de baixo da manga
PONTAS = ''.join(dedo(f'M{x} {y+34} L{x-6} {y}', 23) for x, y in ((212, 520), (242, 514), (272, 510)))
conjunto('geraldao', (381, 788), 800, 1660, dict(
    corpo=grupo(s, 'sombra_chao') + grupo(s, 'pernas') + g + f'<g transform="translate(-6 146)">{cr}</g>', bracos=meu(ATRAS + PONTAS + FRENTE + MAO), cabeca=grupo(s, 'cabeca', ('boca', 'olhos', 'sobrancelhas', 'bigode', 'nariz', 'suor')),
    olhos=grupo(s, 'olhos'), olhos_fechados='<g stroke-width="7"><ellipse cx="334" cy="198" rx="36" ry="38" fill="@claras"/><ellipse cx="422" cy="198" rx="33" ry="36" fill="@claras"/><path d="M300 208 Q334 232 368 208 M391 208 Q422 230 453 208" fill="none" stroke-width="8"/><path d="M306 240 Q334 254 362 242 M396 240 Q422 252 448 238" fill="none" stroke-width="5"/></g>',
    sobrancelhas=grupo(s, 'sobrancelhas'), **bocas(grupo(s, 'boca'), 383, 346, 1.2), bigode=grupo(s, 'bigode') + grupo(s, 'nariz')), defs(s))

ORDEM = dict(cidinha='atras corpo cabeca olhos oculos boca_0'.split(), ze='corpo braco_seis braco tronco cabeca olhos boca_0 microfone'.split(), minino='corpo torrado cabeca olhos boca_0'.split(), geraldao='corpo bracos cabeca olhos sobrancelhas boca_0 bigode'.split())

# ---------------------------------------------------------------- fundo e placa
def solta(cam, corpo, w, h): open(cam, 'w').write(comp(f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="{-w/2:g} {-h/2:g} {w} {h}" width="{w}" height="{h}">{corpo}</svg>\n'))
listras = ''.join(f'<rect x="{x}" y="-540" width="80" height="830" fill="@parede" fill-opacity=".3"/>' for x in range(-960, 960, 160))
solta(AV + 'fundo.svg', f'''<rect x="-960" y="-540" width="1920" height="1080" fill="@paredes"/>{listras}<rect x="-960" y="290" width="1920" height="250" fill="@carpete"/><rect x="-960" y="290" width="1920" height="250" fill="@carpetes" fill-opacity=".5"/>
<rect x="-960" y="262" width="1920" height="34" fill="@madeira"/><rect x="-960" y="288" width="1920" height="10" fill="@madeiras"/><g fill="@carpetes" fill-opacity=".6"><path d="M-960 380 H960 V386 H-960 Z M-960 470 H960 V478 H-960 Z"/></g>''', 1920, 1080)
# a placa é uma janela de e-mail: o "plim" é ela chegando. Estica em 9 fatias (margem de 100 px)
solta(AV + 'placa.svg', '''<g stroke="@linha" stroke-width="11" stroke-linejoin="round" stroke-linecap="round"><rect x="-486" y="-262" width="1000" height="560" rx="36" fill="@linha" fill-opacity=".35" stroke="none"/><rect x="-500" y="-280" width="1000" height="560" rx="36" fill="@papel"/>
<path d="M-500 -196 V-244 Q-500 -280 -464 -280 H464 Q500 -280 500 -244 V-196 Z" fill="@azulc"/><g stroke-width="7"><path d="M-464 -262 H-404 V-216 H-464 Z" fill="@papel"/><path d="M-464 -262 L-434 -236 L-404 -262" fill="none"/></g></g>''', 1060, 640)

# ---------------------------------------------------------------- textos: no jogo são da interface; aqui servem só à prévia
T = tempfile.mkdtemp()
def texto(nome, corpo, w, h):
    solta(T + '/t.svg', corpo, w, h); r = subprocess.run(['vectorcraft-cli', 'convert', T + '/t.svg', TXT + nome + '.svg', '--outline-text'], capture_output=True, text=True)
    if r.returncode: raise SystemExit(r.stderr or r.stdout)
for a in json.load(open(AQUI + '/avisos.json')):
    n = len(a['linhas']); corpo = f'<text x="-440" y="-70" font-family="IBM Plex Sans Condensed" font-weight="bold" font-size="75" fill="@linha">{a["titulo"]}</text>'
    for i, l in enumerate(a['linhas']):
        l = re.sub(r'\*(.+?)\*', r'<tspan font-weight="bold">\1</tspan>', l)
        corpo += f'<text x="-440" y="{34 + i*70}" font-family="Lato" font-weight="500" font-size="46" fill="@linha">{l}</text>'
    texto(a['quem'], corpo, 1060, 640)
texto('pular', '<text x="150" y="8" text-anchor="end" font-family="Lato" font-weight="bold" font-size="28" fill="@papel">Clique para pular</text>', 320, 60)
if __name__ == '__main__':
    for q, o in ORDEM.items(): print(q, len(os.listdir(AV + q)), 'peças')
