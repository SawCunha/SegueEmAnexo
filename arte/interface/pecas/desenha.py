#!/usr/bin/env python3
"""Desenha as peças da interface: escreve svg/<folha>.svg e pecas.json. Cores só da paleta (@nome).
Medidas em px de 1920x1080. Cada peça tem origem no canto de cima, à esquerda."""
import json, math, os, re, sys
from PIL import Image
sys.dont_write_bytecode = True
AQUI = os.path.dirname(os.path.abspath(__file__)); ARTE = os.path.dirname(os.path.dirname(AQUI))
sys.path.insert(0, ARTE + '/ferramentas')
from monta_svg import P, tira
cor = lambda s: re.sub(r'@([a-z]+)', lambda m: '#' + P[m.group(1)], s)
J = 'stroke-linejoin="round" stroke-linecap="round"'
LARG, VAO = 2048, 6
folhas, seqs = {}, {}
uid = iter(range(10**6))

def peca(folha, nome, w, h, svg, pivo=None, fatias=None, area=None, **mais):
    """fatias e area: (esquerda, cima, direita, baixo), em px a partir de cada borda."""
    d = dict(w=w, h=h, svg=svg, pivo=pivo or (w / 2, h / 2), fatias=fatias, area=area, mais=mais)
    assert nome not in folhas.setdefault(folha, {}), nome
    folhas[folha][nome] = d

def r(x, y, w, h, rx=0, f='none', s=None, sw=4, extra=''):
    return f'<rect x="{x:g}" y="{y:g}" width="{w:g}" height="{h:g}" rx="{rx:g}" fill="{f}"' + (f' stroke="{s}" stroke-width="{sw:g}" stroke-linejoin="round"' if s else '') + f' {extra}/>'
def p(d, f='none', s=None, sw=4, extra=''):
    return f'<path d="{d}" fill="{f}"' + (f' stroke="{s}" stroke-width="{sw:g}" {J}' if s else '') + f' {extra}/>'
def c(x, y, a, f='none', s=None, sw=3):
    return f'<circle cx="{x:g}" cy="{y:g}" r="{a:g}" fill="{f}"' + (f' stroke="{s}" stroke-width="{sw:g}"' if s else '') + '/>'
def g(t, s, extra=''): return f'<g transform="{t}" {extra}>{s}</g>'
def topo(x, y, w, h, a):
    """Faixa com só os cantos de cima redondos."""
    return f'M{x} {y+h} V{y+a} Q{x} {y} {x+a} {y} H{x+w-a} Q{x+w} {y} {x+w} {y+a} V{y+h} Z'
def cantos(x, y, w, h, n=22):
    """Estado em foco: linha clara em volta e quatro cantos grossos. Lê-se pela forma, não só pela cor."""
    d = (f'M{x} {y+n} V{y} H{x+n} M{x+w-n} {y} H{x+w} V{y+n} M{x+w} {y+h-n} V{y+h} H{x+w-n} M{x+n} {y+h} H{x} V{y+h-n}')
    return p(d, s='@linha', sw=10) + p(d, s='@amarelo', sw=5)

# ---------------------------------------------------------------- ícones
CEL = 160
def le(caminho, sem=()):
    s = open(ARTE + '/' + caminho).read()
    s = re.sub(r'<title>.*?</title>', '', s[s.index('>', s.index('<svg')) + 1:s.rindex('</svg>')], flags=re.S)
    for i in sem: s = tira(s, i)
    n = next(uid)                                   # ids não podem se repetir dentro da folha
    return re.sub(r'\bid="(\w+)"', rf'id="\1_{n}"', re.sub(r'url\(#(\w+)\)', rf'url(#\1_{n})', s))
def chapa(s, tinta):
    """A silhueta do desenho em uma cor só."""
    s = re.sub(r' (fill|stroke)-opacity="[^"]*"', '', cor(s)); s = re.sub(r'#[0-9a-f]{6}', cor(tinta), s)
    n = next(uid); return re.sub(r'url\(#(\w+)\)', rf'url(#\1_{n})', re.sub(r'\bid="(\w+)"', rf'id="\1_{n}"', s))
CLARAS = 'amarelo azulc creme papel branco cinzac parede'.split()
def cinza(s):
    mapa = {P[k]: P['cinzac'] if k in CLARAS else P['cinza'] for k in P}; mapa[P['linha']] = P['cinzae']
    n = next(uid); s = re.sub(r'#([0-9a-f]{6})', lambda m: '#' + mapa[m.group(1)], cor(s))
    return re.sub(r'url\(#(\w+)\)', rf'url(#\1_{n})', re.sub(r'\bid="(\w+)"', rf'id="\1_{n}"', s))
def chama(x, y, e, fase=0):
    return g(f'translate({x} {y}) scale({e})', lingua_dupla(fase))
def lingua_dupla(f):
    return ''.join(chamas([(-17, 40, 62, f), (15, 44, 88, f + 2.4), (37, 26, 46, f + 4.1)]))

def curva(x, w, h, inc, k):
    """Uma língua de fogo: base reta, barriga de um lado e ponta em S."""
    b, tx, ty = w / 2 * k, x + inc * (.4 + .6 * k), -h * k
    return (f'M{x-b:.1f} 0 C{x-b*1.5:.1f} {ty*.34:.1f} {x-b*.35:.1f} {ty*.56:.1f} {tx:.1f} {ty:.1f} '
            f'C{tx+b*.25:.1f} {ty*.72:.1f} {x+b*1.6:.1f} {ty*.5:.1f} {x+b:.1f} 0 Z')
def chamas(ls, t=0):
    """ls: (x, largura, altura, fase). A soma das alturas não muda: a chama dança, não pisca."""
    v = [(x, w, h * (1 + .17 * math.sin(t + f)), 9 * math.sin(t + f + 1.3) * w / 44) for x, w, h, f in ls]
    d = lambda k: ' '.join(curva(*a, k) for a in v)
    return [p(d(1), '@linha', '@linha', 7), p(d(1), '@perigo'), p(d(.66), '@laranja'), p(d(.36), '@amarelo')]

E5 = f'stroke="@linha" stroke-width="5" {J}'
PAG = lambda f='@papel': f'<path d="M-30 -40 H14 L32 -22 V40 H-30 Z" fill="{f}" {E5}/><path d="M14 -40 V-22 H32" fill="@cinzac" {E5}/>'
desenhos = {}      # nome: (svg, estados)
I = 'interface/icones/'
def cena(arq, e, dy=0, sem=()): return g(f'translate(0 {dy}) scale({e})', le(I + arq + '.svg', sem))
OBJ = 'normal mao chamas indisponivel'.split(); ALVO = 'normal chamas indisponivel'.split(); ITEM = 'normal mao'.split()
for n in 'antivirus cooler clipe carimbo mudo cafe cookie calculadora previsao samambaia player sache temperatura planilha'.split():
    desenhos[n] = (cena(n, {'calculadora': .95, 'carimbo': .95, 'cafe': .95}.get(n, .86)), OBJ)
s = cena('cadeira7', .96, 2, ['sombra_chao'])      # é escura e fina: ganha um fio claro em volta para não sumir no fundo
desenhos['cadeira_7'] = (''.join(g(f'translate({2.6*math.cos(a*math.pi/4):.2f} {2.6*math.sin(a*math.pi/4):.2f})', chapa(s, '@papel')) for a in range(8)) + s, OBJ)
for n, a, e, dy in [('gravador', 'gravador', .82, 0), ('planilha_2', 'planilha2', .86, 0), ('teclado', 'teclado', 1, 0),
                    ('impressora', 'impressora', 1.42, 4), ('estreito', 'estreito', 1.04, 0), ('ze', 'ze', .95, 0)]:
    desenhos[n] = (cena(a, e, dy), ALVO)
ZIPER = ''.join(f'<path d="M{-9 if i%2 else -1} {-40+i*8} h8" stroke="@linha" stroke-width="5"/>' for i in range(1, 7))
pecas_email = {
 'zip': PAG('@amarelo') + ZIPER + r(-9, 14, 16, 18, 4, '@papel', '@linha', 4),
 'aba_oculta': f'<g {E5}><path d="M-38 -26 H38 V22 H-38 Z" fill="@papel"/><path d="M-38 -10 H38 M-38 6 H38 M-12 -26 V22 M13 -26 V22" stroke-width="4"/><path d="M-26 22 H18 L10 40 H-18 Z" fill="@roxo"/></g>' + p('M-14 31 H6', s='@papel', sw=4),
 'audio': f'<g {E5}><rect x="-42" y="-26" width="84" height="52" rx="24" fill="@parede"/><path d="M-28 -12 L-10 0 L-28 12 Z" fill="@linha"/></g>' + p('M2 -6 V6 M11 -13 V13 M20 -8 V8 M29 -4 V4', s='@linha', sw=5),
 'popup': f'<g {E5}><rect x="-42" y="-32" width="84" height="64" rx="4" fill="@branco"/><path d="M-42 -32 H42 V-14 H-42 Z" fill="@vinho"/><path d="M-34 24 V-4 C-26 4 -20 10 -26 24 Z M34 24 V-4 C26 4 18 10 24 24 Z" fill="@verde"/><path d="M-8 14 H10 L6 22 H-4 Z" fill="@laranja" stroke-width="4"/><path d="M1 12 V-4" stroke-width="4"/></g>' + p('M28 -26 l6 6 M34 -26 l-6 6', s='@papel', sw=3),
 'encomenda': f'<g {E5}><path d="M-36 -16 H36 V34 H-36 Z" fill="@madeira"/><path d="M-36 -16 L-26 -34 H26 L36 -16 Z" fill="@creme"/><path d="M-9 -34 V0 H9 V-34" fill="@papel" stroke-width="4"/><path d="M12 12 L20 4 L28 12 L20 26 Z" fill="@azulc" stroke-width="4"/></g>',
 'cracha': f'<g {E5}><path d="M-12 -44 L0 -26 L12 -44" fill="none" stroke="@roxo" stroke-width="7"/><rect x="-28" y="-28" width="56" height="68" rx="8" fill="@papel"/><circle cy="0" r="14" fill="@parede"/><path d="M0 12 V-2 M0 4 C-10 4 -12 -4 -11 -8 C-4 -8 0 -4 0 4 M0 0 C8 0 11 -6 10 -11 C4 -11 0 -8 0 0" fill="@verde" stroke-width="3"/><path d="M-16 24 H16 M-10 32 H10" stroke-width="4"/></g>',
 'pagina': PAG('@branco') + p('M-18 -22 H2 M-18 -10 H18', s='@cinzae', sw=4) + p('M0 32 C-26 14 -14 -2 0 10 C14 -2 26 14 0 32 Z', '@magenta', '@linha', 4),
 'relatorio_pdf': PAG() + p('M-18 -20 H0 M-18 -8 H18 M-18 4 H18', s='@cinzae', sw=4) + r(-20, 14, 40, 16, 3, '@azul', '@linha', 4),
 'lambida': p('M-40 6 C-24 -14 -8 22 8 2 C20 -12 30 10 40 -4 L36 22 C22 34 12 10 0 26 C-12 38 -26 14 -36 26 Z', '@azulc', '@linha', 5) + p('M-26 8 q8 -4 12 4 M6 10 q8 -8 14 0', s='@branco', sw=5) + p('M-20 -20 V-34 M-20 -20 C-20 -14 -8 -14 -8 -20 V-34 M8 -20 V-34 M8 -20 C8 -14 20 -14 20 -20 V-34', s='@papel', sw=11) + p('M-20 -20 V-34 M-20 -20 C-20 -14 -8 -14 -8 -20 V-34 M8 -20 V-34 M8 -20 C8 -14 20 -14 20 -20 V-34', s='@linha', sw=5),
}
for n, s in pecas_email.items(): desenhos['item_' + n] = (s, ITEM)
desenhos['pasta_nao_e_nada'] = (f'<g {E5}><path d="M-42 -28 H-10 L-2 -18 H42 V32 H-42 Z" fill="@madeira"/><path d="M-42 -8 H42 V32 H-42 Z" fill="@amarelo"/><path d="M-20 12 H20" stroke-width="7"/></g>', ['normal', 'mao'])
AMPULHETA = c(0, 0, 21, '@papel', '@linha', 4) + p('M-9 -12 H9 M-9 12 H9 M-7 -12 C-7 -3 7 3 7 12 M7 -12 C7 -3 -7 3 -7 12', s='@linha', sw=4) + p('M-4 10 L0 5 L4 10 Z', '@laranja', '@laranja', 2)
for n, (s, estados) in desenhos.items():
    s = cor(s)
    for e in estados:
        if e == 'normal': x = s
        elif e == 'mao':
            n1, n2 = next(uid), next(uid); pose = 'translate(0 -4) rotate(10) scale(1.12)'
            x = (f'<defs><g id="s{n1}">{chapa(s, "@linha")}</g><g id="h{n2}">{chapa(s, "@papel")}</g></defs>'
                 f'<g opacity=".45"><use href="#s{n1}" transform="translate(9 12) {pose}"/></g>'
                 + ''.join(f'<use href="#h{n2}" transform="translate({5*math.cos(a*math.pi/8):.2f} {5*math.sin(a*math.pi/8):.2f}) {pose}"/>' for a in range(16)) + g(pose, s))
        elif e == 'chamas':
            grande = n == 'impressora'; b = 46 if grande else 40
            L = 46 if grande else 27                # labareda atrás, por cima do topo; na frente, só os cantos: o objeto continua legível
            x = ''.join(chama(k * L * .9, -2 if grande else -4, .6 + .1 * (k == 0), 1 + k) for k in (-1, 0, 1)) + s + g('', chapa(s, '@linha'), 'opacity=".34"') + chama(-L - 4, b + 2, .4, 1) + chama(L + 4, b + 2, .46, 3)
        else: x = cinza(s) + g('translate(31 31)' if n != 'impressora' else 'translate(52 36)', AMPULHETA)
        peca('icones', f'{n}_{e}', CEL, CEL, g(f'translate({CEL/2:g} {CEL/2:g})', x))
peca('icones', 'vaga_vazia', CEL, CEL, r(36, 38, 88, 84, 10, 'none', '@papel', 3, 'stroke-dasharray="7 7"'))

# ---------------------------------------------------------------- janelas
FE, FC, FD, FB = 10, 10, 20, 22           # folga de cada lado: sombra dura e cantos do foco
def janela(folha, nome, w, h, corpo, raio, fatias, area, sombra=.45, focos=(0, 1), **mais):
    for f in focos:
        s = r(FE + 10, FC + 12, w, h, raio, '@linha', extra=f'fill-opacity="{sombra}"') if sombra else ''
        s += g(f'translate({FE} {FC})', corpo)
        if f: s += cantos(5, 5, w + 10, h + 10)
        a, b, d, e = fatias
        peca(folha, nome + ('_foco' if f else ''), w + FE + FD, h + FC + FB, s,
             fatias=(a + FE, b + FC, d + FD, e + FB), area=(area[0] + FE, area[1] + FC, area[2] + FD, area[3] + FB), folga=(FE, FC, FD, FB), **mais)
W, H = 130, 160
email = r(0, 0, W, H, 26, '@papel', '@linha') + p(topo(0, 0, W, 62, 26), '@azulc', '@linha')
janela('janelas', 'janela_email', W, H, email, 26, (34, 66, 34, 34), (6, 64, 6, 6), barra=62)
chat = r(0, 0, W, H, 0, '@branco') + r(2, H - 36, W - 4, 34, 0, '@cinzac') + r(0, 0, W, 54, 0, '@azul', '@linha') + r(0, 0, W, H, 0, 'none', '@linha')
janela('janelas', 'janela_chat', W, H, chat, 0, (30, 60, 30, 40), (2, 56, 2, 38), barra=54, rodape=34)
cam = r(0, 0, W, H, 8, '@cinza', '@linha') + p('M5 5 H125', s='@cinzac', sw=3) + r(6, 42, W - 12, H - 48, 0, '@noite', '@linha')
janela('janelas', 'janela_camera', W, H, cam, 8, (30, 48, 30, 30), (8, 44, 8, 8), barra=42)
def imp():
    s = r(0, 0, W, H, 10, '@branco', '@perigo', 9) + r(0, 0, W, 50, 6, '@perigo') + r(4, 50, W - 8, 7, 0, '@linha')
    s += p(f'M{W-32} {H-6} L{W-6} {H-32} H{W-32} Z', '@cinzac', '@cinza', 3)
    return s + c(W - 58, 26, 7, '@magenta', '@linha', 3) + c(W - 38, 26, 7, '@amarelo', '@linha', 3) + c(W - 18, 26, 7, 'none', '@papel', 3)
janela('janelas', 'janela_impressora', W, H, imp(), 10, (30, 60, 70, 36), (8, 60, 8, 8), sombra=.6, barra=50)
def grav():
    s = r(0, 0, W, H, 12, '@cinzac', '@linha') + p(topo(0, 0, W, 50, 12), '@cinzae', '@linha') + p('M14 6 H116', s='@cinza', sw=3)
    s += c(28, 26, 16, '@papel', '@linha', 3) + p('M12 26 A16 16 0 0 1 28 10 V20 A6 6 0 0 0 22 26 Z', '@azulc', '@linha', 2) + c(28, 26, 5, '@cinzae', '@linha', 2)
    return s + p(f'M4 {H-34} H{W-4}', s='@linha', sw=3) + p(f'M12 {H-23} H{W-12} M12 {H-13} H{W-12}', s='@cinza', sw=4)
janela('janelas', 'janela_gravador', W, H, grav(), 12, (50, 56, 30, 40), (4, 52, 4, 36), barra=50, rodape=34)
aviso = r(0, 0, W, H, 4, '@branco', '@perigo', 9) + r(-4, -4, W + 8, 54, 4, '@perigo') + r(-4, H - 16, W + 8, 16, 0, '@perigo')
janela('janelas', 'aviso_caos', W, H, aviso, 4, (30, 56, 30, 34), (8, 54, 8, 18), sombra=.6, barra=50)
serio = r(0, 0, W, H, 14, '@papel', '@linha') + p(topo(0, 0, W, 54, 14), '@noite', '@linha')
janela('janelas', 'aviso_serio', W, H, serio, 14, (30, 60, 30, 30), (6, 58, 6, 6), barra=54)
piada = r(0, 0, W, 90, 6, '@cinzac', '@cinza', 3)
janela('janelas', 'aviso_piada', W, 90, piada, 6, (16, 16, 16, 16), (8, 8, 8, 8), sombra=0, focos=(0,))
conq = r(0, 0, W, 96, 14, '@papel', '@linha') + p('M2 14 Q2 2 14 2 H22 V94 H14 Q2 94 2 82 Z', '@amarelo') + p('M22 2 V94', s='@linha', sw=3)
janela('janelas', 'aviso_conquista', W, 96, conq, 14, (34, 30, 24, 24), (30, 8, 10, 8), focos=(0,))
balao = p('M12 2 H118 Q128 2 128 12 V68 Q128 78 118 78 H50 L30 100 V78 H12 Q2 78 2 68 V12 Q2 2 12 2 Z', '@cinzac', '@cinzae', 4)
peca('janelas', 'balao_vai_atualizar', 130, 104, balao, pivo=(30, 100), fatias=(56, 16, 16, 40), area=(12, 10, 12, 34))
fala = r(2, 2, 76, 46, 12, '@papel', '@linha')
peca('janelas', 'balao_fala', 80, 50, fala, fatias=(16, 16, 16, 16), area=(12, 6, 12, 6))
peca('janelas', 'balao_fala_ponta', 40, 34, p('M8 2 L6 30 L32 2 Z', '@papel') + p('M8 5 L6 30 L32 5', s='@linha', sw=4, extra='style="stroke-linecap:butt"') + p('M10 0 L9.8 6 H28 L34 0 Z', '@papel'), pivo=(6, 30))
term = r(2, 2, 76, 76, 0, '@linha', '@cinzae', 4)
peca('janelas', 'terminal', 80, 80, g('', term, 'opacity=".9"'), fatias=(8, 8, 8, 8), area=(16, 12, 16, 12))
peca('janelas', 'triangulo_aviso', 80, 72, p('M40 6 L74 66 H6 Z', '@amarelo', '@linha', 5) + p('M40 26 V44', s='@linha', sw=8) + c(40, 56, 4.6, '@linha'), pivo=(40, 40))
for n, f in [('dos_outros', '@papel'), ('destaque', '@azulc'), ('do_chefe', '@creme')]:
    peca('janelas', 'bolha_' + n, 60, 60, r(2, 2, 56, 56, 4, f, '@linha', 3), fatias=(10, 10, 10, 10), area=(14, 8, 14, 8))
peca('janelas', 'campo_email', 64, 46, r(2, 2, 60, 42, 21, '@creme', '@linha', 3), fatias=(24, 22, 24, 22), area=(20, 6, 20, 6))
peca('janelas', 'linha_divisoria', 32, 4, r(0, 0, 32, 4, 0, '@cinzac'), fatias=(4, 0, 4, 0))
CORES5 = '@magenta @amarelo @verde @roxo @azul'.split()
peca('janelas', 'bolinhas_apagadas', 168, 32, ''.join(c(16 + 34 * i, 16, 9, f) for i, f in enumerate(CORES5)).join(['<g opacity=".42">', '</g>']))
peca('janelas', 'bolinhas_acesas', 168, 32, ''.join(c(16 + 34 * i, 16, 12, f, '@linha', 3) for i, f in enumerate(CORES5)))
def queimada(w):
    n = max(1, round(w / 80)); passo = w / n; d = 'M14 22'
    for i in range(n): d += f' q{passo*.25:.1f} -14 {passo*.5:.1f} -2 q{passo*.25:.1f} 11 {passo*.5:.1f} 0'
    d += ' l7 24 l-7 24'
    for i in range(n): d += f' q{-passo*.25:.1f} 11 {-passo*.5:.1f} 1 q{-passo*.25:.1f} -11 {-passo*.5:.1f} 1'
    return p(d + ' l-6 -24 Z', '@linha', '@laranja', 6)
for n, w in [('curta', 110), ('media', 230), ('longa', 350)]:
    peca('janelas', 'palavra_queimada_' + n, w + 32, 88, queimada(w))
peca('janelas', 'vaga_da_peca', 90, 60, r(4, 4, 82, 52, 6, '@creme', '@cinza', 3) + cantos(5, 5, 80, 50, 14), fatias=(26, 24, 26, 24), area=(12, 10, 12, 10))
# retratos do chat, dos mesmos personagens aprovados
for n, arq, x, y, e in [('toezim', 'toezim', -62.8, -50, .2), ('cidinha', 'cidinha', -51, -56.1, .17), ('seu_tiao', 'seu-tiao', -74.1, -38, .19),
                        ('minino', 'minino', -41.28, -48, .16), ('seu_geraldao', 'seu-geraldao', -72.58, -43.7, .19), ('ze', None, 0, 8, .27)]:
    s = le(f'personagens/{arq}.svg') if arq else re.search(r'<g transform="scale\(.22\)[^>]*>(.*)</g>', le(I + 'ze.svg'), re.S).group(1)
    i = next(uid)
    peca('janelas', 'retrato_' + n, 72, 72, f'<defs><clipPath id="r{i}"><circle cx="0" cy="0" r="33"/></clipPath></defs>' +
         g('translate(36 36)', c(0, 0, 33, '@parede') + f'<g clip-path="url(#r{i})">{g(f"translate({x} {y}) scale({e})", s)}</g>' + c(0, 0, 33, 'none', '@linha', 4)))

# ---------------------------------------------------------------- botões e Opções
def letra(f, e):
    """Cor do texto que se lê em cima daquele fundo."""
    return 'cinzae' if e == 'indisponivel' else 'branco' if f == '@azul' else 'papel' if f[1:] in 'noite verdee vinho linha cinzae'.split() else 'linha'
def botao(folha, nome, fundo, sobre, fundo_ap, a, borda='@linha', h=64, w=72, estados='normal sobre apertado foco indisponivel'.split()):
    for e in estados:
        X, Y = 10, 10
        if e == 'normal': s = r(X, Y, w, h, a, fundo, borda)
        elif e == 'sobre': s = r(X, Y, w, h, a, '@linha', '@linha') + r(X, Y - 5, w, h, a, sobre, borda)
        elif e == 'apertado': s = r(X, Y, w, h, a, fundo_ap, '@linha', 7)
        elif e == 'foco': s = r(X, Y, w, h, a, fundo, borda) + cantos(5, 5, w + 10, h + 10, 16)
        else: s = r(X, Y, w, h, a, '@cinzac', '@cinza', 3) + p(f'M{X+max(12,a*.7):g} {Y+h-9} H{X+w-max(12,a*.7):g}', s='@cinza', sw=3)
        m = max(a, 16) + 10
        peca(folha, f'{nome}_{e}', w + 20, h + 20, s, fatias=(m, m, m, m + 5),
             area=(X + 12, Y + 6, X + 12, Y + 6), folga=(10, 10, 10, 10), texto=letra({'normal': fundo, 'foco': fundo, 'sobre': sobre, 'apertado': fundo_ap}.get(e, '@cinzac'), e))
botao('controles', 'botao_email', '@azul', '@azulc', '@noite', 24)
botao('controles', 'botao_neutro', '@papel', '@branco', '@creme', 10)
botao('controles', 'botao_principal', '@verdee', '@parede', '@linha', 10)
botao('controles', 'botao_apagar', '@vinho', '@clara', '@linha', 10)
def bjan(nome, w, h, fundo, sobre, desenho, tinta='@papel', cel=None, raio=0, sw=4):
    cw, ch = cel or (w, h)
    for e in ('normal', 'sobre', 'apertado'):
        x, y = (cw - w) / 2, (ch - h) / 2
        t = '@linha' if e == 'sobre' else tinta
        s = r(x + 1.5, y + 1.5, w - 3, h - 3, raio, {'normal': fundo, 'sobre': sobre, 'apertado': '@linha'}[e], '@linha', 3)
        dy = 2 if e == 'apertado' else 0
        s += g(f'translate({cw/2:g} {ch/2+dy:g})' + (' scale(1.18)' if e == 'sobre' else ''), p(desenho, 'none', '@papel' if e == 'apertado' else t, sw))
        peca('controles', f'{nome}_{e}', cw, ch, s)
bjan('chat_minimizar', 54, 54, '@azul', '@azulc', 'M-11 0 H11'); bjan('chat_maximizar', 54, 54, '@azul', '@azulc', 'M-10 -10 H10 V10 H-10 Z')
bjan('chat_fechar', 54, 54, '@vinho', '@clara', 'M-10 -10 L10 10 M10 -10 L-10 10')
bjan('camera_fechar', 30, 28, '@cinzac', '@branco', 'M-6 -6 L6 6 M6 -6 L-6 6', '@linha', (48, 48), 4)
bjan('gravador_ejetar', 48, 48, '@papel', '@azulc', 'M-10 3 L0 -9 L10 3 Z M-10 10 H10', '@linha', None, 6)
bjan('gravador_gravar', 48, 48, '@papel', '@azulc', 'M0 0 h.1', '@linha', None, 6, 20)
bjan('gravador_parar', 48, 48, '@papel', '@azulc', 'M-8 -8 H8 V8 H-8 Z', '@linha', None, 6, 5)
bjan('aviso_fechar', 48, 48, '@papel', '@amarelo', 'M-8 -8 L8 8 M8 -8 L-8 8', '@linha', None, 6, 5)
for n, d in [('cima', 'M-10 5 L0 -6 L10 5'), ('baixo', 'M-10 -5 L0 6 L10 -5'), ('esquerda', 'M5 -10 L-6 0 L5 10'), ('direita', 'M-5 -10 L6 0 L-5 10')]:
    bjan('seta_' + n, 48, 48, '@papel', '@amarelo', d, '@linha', None, 6, 6)
for n, f, dy in [('ativa', '@papel', 0), ('normal', '@cinza', 8), ('sobre', '@cinzac', 4)]:
    s = p(f'M3 64 V{15+dy} Q3 {3+dy} 15 {3+dy} H75 Q87 {3+dy} 87 {15+dy} V64' + ('' if n == 'ativa' else ' Z'), f, '@linha')
    if n == 'ativa': s += p('M16 12 H74', s='@azul', sw=6)
    peca('controles', 'aba_' + n, 90, 66, s, fatias=(18, 26, 18, 8), area=(14, 14, 14, 4))
peca('controles', 'deslizante_trilho', 48, 20, r(2, 2, 44, 16, 8, '@cinzac', '@linha', 4), fatias=(12, 9, 12, 9))
peca('controles', 'deslizante_cheio', 48, 20, r(2, 2, 44, 16, 8, '@azul', '@linha', 4), fatias=(12, 9, 12, 9))
for e in ('normal', 'sobre', 'foco'):
    s = r(17, 9, 22, 38, 7, '@amarelo' if e != 'normal' else '@papel', '@linha', 4 if e == 'normal' else 6) + p('M28 20 V36', s='@linha', sw=4)
    peca('controles', 'deslizante_botao_' + e, 56, 56, s + (cantos(6, 5, 44, 46, 10) if e == 'foco' else ''))
for e in ('ligado', 'desligado'):
    for f in (0, 1):
        on = e == 'ligado'
        s = r(12, 12, 92, 44, 22, '@verdee' if on else '@cinza', '@linha') + c(82 if on else 34, 34, 17, '@papel', '@linha', 4)
        s += p('M74 34 l6 7 l11 -14', s='@linha', sw=5) + p('M36 26 V42', s='@papel', sw=6) if on else p('M28 28 l12 12 M40 28 l-12 12', s='@linha', sw=5) + c(80, 34, 8, 'none', '@linha', 5)
        peca('controles', f'chave_{e}' + ('_foco' if f else ''), 116, 68, s + (cantos(6, 6, 104, 56, 14) if f else ''))
for e, f, b in [('normal', '@branco', 4), ('sobre', '@papel', 7), ('indisponivel', '@cinzac', 3)]:
    tinta = '@linha' if e != 'indisponivel' else '@cinza'
    peca('controles', 'lista_' + e, 120, 62, r(5, 5, 110, 52, 6, f, tinta, b) + p('M72 7 V55', s=tinta, sw=3), fatias=(16, 22, 54, 22), area=(18, 8, 56, 8))
peca('controles', 'lista_seta', 28, 20, p('M4 4 L14 15 L24 4', s='@linha', sw=6)); peca('controles', 'lista_seta_indisponivel', 28, 20, p('M4 4 L14 15 L24 4', s='@cinza', sw=6))
peca('controles', 'lista_aberta', 60, 60, r(3, 3, 54, 54, 6, '@branco', '@linha', 4), fatias=(14, 14, 14, 14), area=(6, 6, 6, 6))
peca('controles', 'linha_escolhida', 60, 52, r(0, 0, 60, 52, 4, '@azulc') + r(0, 0, 8, 52, 0, '@azul'), fatias=(30, 24, 8, 24), area=(34, 6, 8, 6))
peca('controles', 'marca_da_linha', 18, 26, p('M5 5 L13 13 L5 21', s='@linha', sw=5))
peca('controles', 'rolagem_trilho', 24, 48, r(2, 2, 20, 44, 6, '@cinzac', '@linha', 3), fatias=(10, 12, 10, 12))
peca('controles', 'rolagem_puxador', 24, 48, r(2, 2, 20, 44, 6, '@azul', '@linha', 3) + '', fatias=(10, 12, 10, 12))
peca('controles', 'caixa_de_grupo', 60, 60, r(2, 2, 56, 56, 8, '@creme', '@cinza', 3), fatias=(14, 14, 14, 14), area=(14, 12, 14, 12))
peca('controles', 'foco', 64, 64, cantos(6, 6, 52, 52, 16), fatias=(28, 28, 28, 28), area=(10, 10, 10, 10))

# ---------------------------------------------------------------- atualização
def janela_at(nome, w, h, corpo, fatias, area, sombra=.5): janela('atualizacao', nome, w, h, corpo, 4, fatias, area, sombra, (0,))
u = r(0, 0, 180, 200, 6, '@madeira', '@linha') + r(16, 16, 148, 160, 0, '@papel', '@linha', 4) + r(18, 18, 144, 56, 0, '@azulc') + p('M18 75 H162', s='@linha', sw=4)
u += p('M2 2 L16 16 M178 2 L164 16', s='@linha', sw=4) + p('M8 9 H172', s='@creme', sw=3, extra='stroke-opacity=".6"') + r(-4, 178, 188, 24, 4, '@madeiras', '@linha') + c(9, 90, 4, '@amarelo', '@linha', 2) + c(171, 90, 4, '@amarelo', '@linha', 2)
janela_at('uaindows_janela', 180, 200, u, (30, 98, 30, 40), (22, 78, 22, 30))
def queijo():
    s = r(0, 0, 180, 200, 0, '@branco', '@linha', 2.5) + r(14, 14, 152, 172, 0, 'none', '@madeira', 2) + r(20, 20, 140, 160, 0, 'none', '@madeira', 1.5)
    for x, y, a in [(0, 0, 0), (180, 0, 90), (180, 200, 180), (0, 200, 270)]:
        s += g(f'translate({x} {y}) rotate({a})', p('M8 8 H46 A38 38 0 0 1 8 46 Z', '@branco') + p('M14 14 H44 A30 30 0 0 1 14 44 Z', '@amarelo', '@madeiras', 2.5) + c(24, 24, 4, '@branco', '@madeiras', 2) + c(33, 20, 2.4, '@branco', '@madeiras', 1.6) + c(20, 34, 2.4, '@branco', '@madeiras', 1.6))
    return s
janela_at('queijintosh_janela', 180, 200, queijo(), (54, 54, 54, 54), (56, 40, 56, 40), .3)
t = r(0, 0, 180, 200, 0, '@linha', '@verde', 5) + r(9, 9, 162, 182, 0, 'none', '@verde', 2) + r(9, 9, 162, 46, 0, '@verdee', '@verde', 2) + p('M24 178 H156 M24 184 H156', s='@parede', sw=2)
for x in (4, 176):
    for y in (4, 196): t += r(x - 11, y - 11, 22, 22, 0, '@linha', '@verde', 3) + p(f'M{x-6} {y} h12 M{x} {y-6} v12', s='@parede', sw=3)
janela_at('trenux_janela', 180, 200, t, (30, 60, 30, 34), (26, 62, 26, 32), .5)
A = 'atualizacao'
peca(A, 'uaindows_trilho', 64, 44, r(3, 3, 58, 38, 4, '@creme', '@linha', 5) + p('M6 37 H58', s='@madeira', sw=5), fatias=(12, 12, 12, 12), area=(6, 6, 6, 9))
peca(A, 'uaindows_cheio', 40, 29, r(0, 0, 40, 29, 0, '@verde') + r(0, 0, 40, 8, 0, '@parede') + r(36, 0, 4, 29, 0, '@linha'), fatias=(4, 10, 6, 10))
peca(A, 'uaindows_puxador', 52, 64, r(8, 5, 36, 54, 6, '@madeira', '@linha', 5) + p('M20 20 V44 M32 20 V44', s='@linha', sw=4))
peca(A, 'queijintosh_trilho', 64, 16, r(0, 6, 64, 4, 0, '@cinzac') + r(0, 3, 3, 10, 0, '@madeiras') + r(61, 3, 3, 10, 0, '@madeiras'), fatias=(6, 7, 6, 7), area=(3, 5, 3, 5))
peca(A, 'queijintosh_cheio', 32, 6, r(0, 0, 32, 6, 0, '@madeiras'), fatias=(4, 0, 4, 0))
peca(A, 'queijintosh_puxador', 60, 60, p('M8 42 L46 14 Q54 24 54 42 Z', '@amarelo', '@linha', 3) + p('M8 42 V50 H54 V42', '@amarelo', '@linha', 3) + c(38, 32, 4, '@branco', '@linha', 2) + c(26, 46, 2.6, '@branco', '@linha', 2) + p('M30 6 l3 5 M20 10 l4 4 M42 4 l0 5', s='@madeiras', sw=2.5))
MONO = f'stroke="@parede" stroke-width="4" fill="none" stroke-linecap="square"'
peca(A, 'trenux_colchete_esq', 20, 40, f'<path d="M16 6 H6 V34 H16" {MONO}/>'); peca(A, 'trenux_colchete_dir', 20, 40, f'<path d="M4 6 H14 V34 H4" {MONO}/>')
peca(A, 'trenux_letra_cheia', 20, 40, f'<path d="M7 10 V30 M13 10 V30 M3 16 H17 M3 24 H17" stroke="@parede" stroke-width="3" fill="none"/>', repete='horizontal')
peca(A, 'trenux_letra_vazia', 20, 40, r(8, 24, 4, 4, 0, '@cinza'), repete='horizontal')
peca(A, 'trenux_puxador', 44, 60, r(6, 6, 32, 48, 0, '@linha', '@parede', 4) + p('M15 22 L10 30 L15 38 M29 22 L34 30 L29 38 M22 16 V44', s='@parede', sw=4))
def campo(nome, base):
    for e in ('normal', 'foco'):
        peca(A, f'{nome}_campo_{e}', 160, 84, g('translate(10 10)', base) + (cantos(5, 5, 150, 74, 14) if e == 'foco' else ''), fatias=(32, 30, 32, 30), area=(26, 16, 56, 16), folga=(10, 10, 10, 10))
campo('uaindows', r(0, 0, 140, 64, 4, '@creme', '@linha', 5) + p('M5 5 H135', s='@madeira', sw=5))
campo('queijintosh', r(0, 0, 140, 64, 0, '@branco') + p('M0 54 H140', s='@madeiras', sw=2) + p('M0 60 H140', s='@madeira', sw=1.5) + p('M0 46 V60 M140 46 V60', s='@madeiras', sw=2))
campo('trenux', r(0, 0, 140, 64, 0, '@linha', '@verde', 4))
peca(A, 'trenux_sinal', 20, 28, p('M6 6 L14 14 L6 22', s='@parede', sw=4))
SELO = c(22, 22, 20, '@papel') + c(22, 22, 17, '{}', '@linha', 3)
peca(A, 'selo_recusada', 44, 44, SELO.format('@vinho') + p('M15 15 l14 14 M29 15 l-14 14', s='@papel', sw=5)); peca(A, 'selo_aceita', 44, 44, SELO.format('@verdee') + p('M14 22 l6 7 l11 -14', s='@papel', sw=5))
peca(A, 'uaindows_bolinha', 28, 28, c(14, 14, 10, '@linha')); 
peca(A, 'queijintosh_bolinha', 28, 28, c(14, 14, 10, '@amarelo', '@madeiras', 2.5) + c(11, 11, 2.4, '@branco', '@madeiras', 1.4) + c(17, 17, 1.8, '@branco', '@madeiras', 1.4))
peca(A, 'trenux_bolinha', 28, 28, p('M14 5 V23 M6 9.5 L22 18.5 M22 9.5 L6 18.5', s='@parede', sw=4))
sem_halo = lambda s: s[s.index('<g stroke="#2a1726"'):]
for n in ('uaindows', 'queijintosh', 'trenux'):
    peca(A, n + '_marca', 150, 124, g('translate(75 62) scale(.35)', sem_halo(le(f'abertura/marcas/{n}.svg')) if n == 'queijintosh' else le(f'abertura/marcas/{n}.svg')))
    s = open(f'{ARTE}/abertura/marcas/nome-{n}.svg').read(); vb = [float(v) for v in re.search(r'viewBox="([^"]+)"', s).group(1).split()]
    im = Image.open(f'{ARTE}/abertura/marcas/nome-{n}.png').convert('RGBA'); x0, _, x1, _ = im.getbbox(); k = vb[2] / im.width
    vb[0] += x0 * k - 4; vb[2] = (x1 - x0) * k + 8; e = 52 / vb[3]
    peca(A, n + '_nome', math.ceil(vb[2] * e), 52, g(f'scale({e:.4f}) translate({-vb[0]} {-vb[1]})', chapa(le(f'abertura/marcas/nome-{n}.svg'), dict(uaindows='@linha', queijintosh='@madeiras', trenux='@papel')[n])))
peca(A, 'queijintosh_enfeite', 240, 32, p('M6 16 H92 M148 16 H234', s='@madeira', sw=2) + p('M104 22 L128 8 Q136 14 136 22 Z', '@amarelo', '@madeiras', 2.5) + c(126, 17, 2, '@branco', '@madeiras', 1.4) + ''.join(p(f'M{x} 11 l5 5 l-5 5 l-5 -5 Z', '@madeira') for x in (92, 148)))
peca(A, 'queijintosh_preco', 150, 70, p('M4 8 Q18 30 34 35', s='@madeiras', sw=2.5) + p('M42 14 H128 Q136 14 136 22 V48 Q136 56 128 56 H42 L24 35 Z', '@linha', '@madeira', 3) + c(40, 35, 5, '@branco', '@madeira', 2), fatias=(56, 34, 26, 34), area=(52, 18, 20, 18))
peca(A, 'chave_perdida', 72, 72, c(24, 26, 14, 'none', '@linha', 14) + c(24, 26, 14, 'none', '@amarelo', 7) + p('M34 36 L56 58 M48 50 L54 44', s='@linha', sw=14) + p('M34 36 L56 58 M48 50 L54 44', s='@amarelo', sw=7) + p('M46 12 C46 4 60 4 60 13 C60 19 53 18 53 25', s='@linha', sw=5) + c(53, 33, 3, '@linha'))

# ---------------------------------------------------------------- barra de tarefas, doca, medidores
B = 'barra'
peca(B, 'barra_tarefas', 32, 72, r(0, 0, 32, 72, 0, '@linha') + r(0, 0, 32, 4, 0, '@amarelo'), fatias=(4, 8, 4, 8))
peca(B, 'barra_menu', 32, 40, g('', r(0, 0, 32, 40, 0, '@linha'), 'opacity=".72"'), fatias=(4, 4, 4, 4))
peca(B, 'doca', 100, 100, r(2, 2, 96, 96, 34, '@papel', extra='fill-opacity=".34"') + r(2, 2, 96, 96, 34, 'none', '@papel', 3, 'stroke-opacity=".7"'), fatias=(40, 40, 40, 40), area=(30, 6, 30, 6))
for e in ('normal', 'sobre', 'apertado', 'foco'):
    s = r(6, 6, 48, 48, 8, {'normal': '@verdee', 'foco': '@verdee', 'sobre': '@parede', 'apertado': '@linha'}[e], '@papel', 3 if e != 'sobre' else 5)
    s += cantos(5, 5, 50, 50, 12) if e == 'foco' else ''
    peca(B, 'comecar_' + e, 60, 60, s, fatias=(23, 23, 23, 23), area=(12, 8, 12, 8))
    s = s.replace('@verdee', '@cinzae') + (p('M23 20 V40 M37 20 V40', s='@papel' if e != 'sobre' else '@linha', sw=7))
    peca(B, 'pausa_' + e, 60, 60, s)
peca(B, 'comecar_enfeite', 60, 60, r(6, 6, 48, 48, 8, '@verdee', extra='fill-opacity=".75"'), fatias=(20, 20, 20, 20), area=(12, 8, 12, 8))
peca(B, 'trenzinho', 48, 40, g('translate(26 21)', f'<g stroke="@linha" stroke-width="3" fill="@papel" {J}><rect x="-20" y="-6" width="34" height="14"/><rect x="0" y="-16" width="14" height="12"/><path d="M-16 -6 v-10 h8 v10"/><circle cx="-11" cy="12" r="5"/><circle cx="6" cy="12" r="5"/></g>'))
peca(B, 'travamento_trilho', 48, 44, r(2, 2, 44, 40, 8, '@noite', '@papel', 3), fatias=(12, 12, 12, 12), area=(6, 6, 6, 6))
def cheio(nome, f, listra):
    # a listra de cima aumenta com o perigo: lê-se sem cor
    peca(B, 'travamento_cheio_' + nome, 32, 32, r(0, 0, 32, 32, 5, f) + ''.join(r(0, y, 32, 4, 0, '@linha') for y in listra), fatias=(8, 0, 8, 0))
cheio('normal', '@laranja', []); cheio('alto', '@laranja', [22]); cheio('critico', '@perigo', [6, 22])
peca(B, 'travamento_marca', 4, 32, r(0, 0, 4, 32, 0, '@papel', extra='fill-opacity=".55"'))
peca(B, 'travamento_marca_60', 14, 12, p('M1 1 H13 L7 11 Z', '@amarelo', '@linha', 2), pivo=(7, 12)); peca(B, 'travamento_marca_85', 20, 18, p('M10 2 L18 16 H2 Z', '@amarelo', '@linha', 2.5) + p('M10 7 V11', s='@linha', sw=2.5), pivo=(10, 18))
TELA = r(3, 3, 46, 34, 6, '@papel', '@linha', 4) + p('M26 38 V44 M16 45 H36', s='@papel', sw=5)
OLHO = c(18, 16, 3, '@linha') + c(34, 16, 3, '@linha')
for n, s in {'bem': OLHO + p('M18 24 Q26 32 34 24', s='@linha', sw=4),
             'suando': OLHO + p('M20 27 H32', s='@linha', sw=4) + p('M44 4 C38 14 40 18 45 18 C50 18 51 12 44 4 Z', '@azulc', '@linha', 2.5),
             'mal': p('M13 12 L21 17 M39 12 L31 17', s='@linha', sw=4) + p('M16 28 q4 -6 7 0 q4 6 7 0 q3 -6 7 0', s='@linha', sw=4),
             'travado': p('M14 12 l8 8 M22 12 l-8 8 M30 12 l8 8 M38 12 l-8 8 M19 29 H33', s='@linha', sw=4)}.items():
    peca(B, 'travamento_cara_' + n, 54, 50, TELA + s)
for n, h, f in [('frio', 4, '@azulc'), ('normal', 13, '@laranja'), ('quente', 25, '@perigo')]:
    s = p('M20 12 C20 3 34 3 34 12 V32 C44 41 38 52 27 52 C16 52 10 41 20 32 Z', '@linha', '@papel', 3.5) + c(27, 42, 7, f) + r(24, 40 - h, 6, h, 2, f)
    s += '' if n == 'normal' else p('M46 8 v12 M41 11 l10 6 M51 11 l-10 6', s='@papel', sw=2.5) if n == 'frio' else p('M43 20 q-4 -5 0 -9 q4 -5 0 -9 M51 20 q-4 -5 0 -9 q4 -5 0 -9', s='@papel', sw=3)
    peca(B, 'termometro_' + n, 58, 56, s)
for n, k, f in [('cheia', 4, '@verde'), ('meia', 2, '@amarelo'), ('baixa', 1, '@amarelo'), ('critica', 0, '@perigo'), ('derramada', 0, '@madeira')]:
    s = r(4, 8, 58, 30, 5, 'none', '@papel', 4) + p('M67 17 V29', s='@papel', sw=6) + ''.join(r(10 + 12 * i, 14, 9, 18, 1, f) for i in range(k))
    if n == 'critica': s += r(10, 14, 4, 18, 1, f) + p('M34 14 V24', s='@papel', sw=5) + c(34, 31, 2.8, '@papel')
    if n == 'derramada': s += p('M8 22 q8 -6 14 0 t14 0 t14 0 t8 0 V34 H8 Z', '@madeira') + p('M26 38 v6 M44 38 v9', s='@madeira', sw=5)
    peca(B, 'bateria_' + n, 74, 50, s)
peca(B, 'bateria_carregando', 74, 50, r(4, 8, 58, 30, 5, 'none', '@papel', 4) + p('M67 17 V29', s='@papel', sw=6) + p('M36 11 L24 25 H33 L29 35 L42 21 H33 Z', '@amarelo'))
for e in ('normal', 'alvo', 'curto'):
    s = r(6, 6, 68, 48, 8, '@noite' if e != 'curto' else '@cinzae', '@amarelo' if e != 'curto' else '@papel', 3)
    if e == 'alvo': s += cantos(5, 5, 70, 50, 12)
    if e == 'curto': s += p('M17 8 L11 19 H19 L13 31 M66 28 L60 40 H68 L62 52', s='@linha', sw=9) + p('M17 8 L11 19 H19 L13 31 M66 28 L60 40 H68 L62 52', s='@amarelo', sw=4)
    peca(B, 'relogio_' + e, 80, 60, s, fatias=(24, 24, 24, 24) if e != 'curto' else (26, 34, 28, 25), area=(16, 10, 16, 10))
for e, f, o in [('normal', '@linha', .78), ('escolhida', '@amarelo', 1)]:
    peca(B, 'etiqueta_icone_' + e, 32, 28, g('', r(0, 0, 32, 28, 6, f), f'opacity="{o}"') + (r(1.5, 1.5, 29, 25, 5, 'none', '@linha', 3) if e != 'normal' else ''), fatias=(8, 8, 8, 8), area=(8, 0, 8, 0))

# ---------------------------------------------------------------- cursores: o pivô é a ponta que clica
SETA = 'M0 0 L0 58 L14 45 L25 68 L37 62 L27 40 L46 38 Z'
def cursor(nome, s, pv=(20, 10), cel=80): peca('cursores', 'cursor_' + nome, cel, cel, s, pivo=pv)
seta = lambda f='@branco', e=.8: g(f'translate(20 10) scale({e})', p(SETA, f, '@linha', 7))
cursor('seta', seta()); cursor('seta_apertada', g('translate(20 10) scale(.72)', p(SETA, '@amarelo', '@linha', 8)))
def tubos(ds, w=11, f='@branco'): return ''.join(p(d, s='@linha', sw=w + 8) for d in ds) + ''.join(p(d, s=f, sw=w) for d in ds)
palma = 'M28 46 H50 V60 Q39 68 30 60 Z'
MAO = p(palma, '@linha', '@linha', 18)      # contorno da palma, por baixo dos dedos
aberta = MAO + tubos(['M28 46 V22', 'M40 44 V16', 'M52 46 V22', 'M24 52 L14 40']) + p(palma, '@branco', '@branco', 10) + p('M34 44 V34 M46 44 V34', s='@linha', sw=3)
fechada = MAO + tubos(['M28 42 V36', 'M40 42 V33', 'M52 42 V36', 'M24 50 L20 44']) + p(palma, '@branco', '@branco', 10) + p('M34 42 V34 M46 42 V34', s='@linha', sw=3) + p('M10 24 l6 6 M40 12 v8 M70 24 l-6 6', s='@papel', sw=9) + p('M10 24 l6 6 M40 12 v8 M70 24 l-6 6', s='@linha', sw=4)
cursor('mao_aberta', aberta, (40, 40)); cursor('mao_fechada', fechada, (40, 44))
cursor('texto', p('M30 14 Q40 14 40 22 Q40 14 50 14 M40 22 V58 M30 66 Q40 66 40 58 Q40 66 50 66', s='@branco', sw=12) + p('M30 14 Q40 14 40 22 Q40 14 50 14 M40 22 V58 M30 66 Q40 66 40 58 Q40 66 50 66', s='@linha', sw=5), (40, 40))
cursor('espera', p('M22 12 H58 M22 68 H58', s='@linha', sw=9) + p('M26 14 H54 C54 34 44 36 44 40 C44 44 54 46 54 66 H26 C26 46 36 44 36 40 C36 36 26 34 26 14 Z', '@branco', '@linha', 5) + p('M31 62 Q40 48 49 62 Z M34 26 H46 L40 34 Z', '@amarelo', '@amarelo', 2), (40, 40))
cursor('nao_pode', seta() + c(56, 56, 15, '@branco', '@linha', 5) + p('M46 66 L66 46', s='@vinho', sw=7), (20, 10))
cursor('do_chefe', seta('@amarelo') + p('M50 46 L62 46 L59 53 L65 70 L56 77 L47 70 L53 53 Z', '@vinho', '@linha', 4))
RISCO = 'M12 14 L36 30 M8 44 H28 M14 74 L36 58'
peca('cursores', 'riscos_de_arremesso', 44, 88, p(RISCO, s='@linha', sw=12) + p(RISCO, s='@papel', sw=7), pivo=(44, 44))

# ---------------------------------------------------------------- álbum e medalhas
AL = 'album'
def moldura(nome, s, **k): peca(AL, 'moldura_' + nome, 160, 160, s, fatias=(44, 44, 44, 44), area=(24, 24, 24, 24), **k)
anel = lambda a, b, f, x=0, y=0, w=160, h=160: p(f'M{x+a} {y+a} H{w-a} V{h-a} H{x+a} Z M{x+b} {y+b} V{h-b} H{w-b} V{y+b} Z', f, extra='fill-rule="evenodd"')
moldura('vazia', r(4, 4, 152, 152, 4, 'none', '@cinza', 4) + r(14, 14, 132, 132, 0, '@cinzac', '@cinza', 3))
moldura('sem_rh', anel(2, 26, '@madeira') + r(3, 3, 154, 154, 2, 'none', '@linha', 5) + r(24, 24, 112, 112, 0, 'none', '@linha', 4) + r(13, 13, 134, 134, 0, 'none', '@madeiras', 4)
        + p('M3 3 L24 24 M157 3 L136 24 M3 157 L24 136 M157 157 L136 136', s='@linha', sw=4))
def clipe_canto(x, y, a): return g(f'translate({x} {y}) rotate({a})', p('M0 0 H38 L0 38 Z', '@amarelo', '@linha', 4) + c(11, 11, 4, '@linha'))
moldura('com_rh', anel(2, 26, '@papel') + r(3, 3, 154, 154, 2, 'none', '@linha', 5) + r(24, 24, 112, 112, 0, 'none', '@linha', 4) + r(13, 13, 134, 134, 0, 'none', '@roxo', 7)
        + clipe_canto(3, 3, 0) + clipe_canto(157, 3, 90) + clipe_canto(157, 157, 180) + clipe_canto(3, 157, 270))
moldura('extra', anel(2, 26, '@noite') + r(3, 3, 154, 154, 2, 'none', '@linha', 5) + r(24, 24, 112, 112, 0, 'none', '@amarelo', 4) + r(10, 10, 140, 140, 0, 'none', '@amarelo', 3)
        + ''.join(c(x, y, 10, '@amarelo', '@linha', 4) for x in (17, 143) for y in (17, 143)))
peca(AL, 'etiqueta_nova', 108, 52, p('M4 10 H92 L104 26 L92 42 H4 L14 26 Z', '@amarelo', '@linha', 5), area=(20, 10, 18, 10))
peca(AL, 'interrogacao', 60, 80, p('M14 24 C14 4 46 4 46 24 C46 38 30 36 30 52', s='@cinzae', sw=11) + c(30, 70, 6.5, '@cinzae'))
peca(AL, 'pista', 64, 64, c(26, 26, 17, '@papel', '@linha', 6) + p('M40 40 L56 56', s='@linha', sw=12) + p('M41 41 L55 55', s='@amarelo', sw=5))
peca(AL, 'visto', 48, 48, c(24, 24, 20, '@verdee', '@linha', 4) + p('M14 24 l7 8 l13 -16', s='@papel', sw=6))
peca(AL, 'assistir', 64, 64, c(32, 32, 27, '@papel', '@linha', 5) + p('M25 19 L46 32 L25 45 Z', '@linha', '@linha', 3))
peca(AL, 'cadeado', 48, 56, p('M13 26 V17 C13 3 35 3 35 17 V26', s='@linha', sw=7) + r(5, 25, 38, 27, 6, '@cinza', '@linha', 5) + p('M24 35 V42', s='@linha', sw=5))
def poli(n, R, k=1, rot=-90, cx=64, cy=62):
    m = n if k == 1 else 2 * n
    return 'M' + ' L'.join(f'{cx+(R if i%2==0 or k==1 else R*k)*math.cos(math.radians(rot+360*i/m)):.1f} {cy+(R if i%2==0 or k==1 else R*k)*math.sin(math.radians(rot+360*i/m)):.1f}' for i in range(m)) + ' Z'
def medalha(raridade):
    if raridade == 'comum': return c(64, 62, 44, '@madeira', '@linha', 6) + c(64, 62, 34, '@papel', '@linha', 4)
    if raridade == 'incomum': return p('M40 84 L34 124 L50 112 L60 124 L64 96 L68 124 L78 112 L94 124 L88 84 Z', '@verdee', '@linha', 5) + p(poli(6, 50), '@verde', '@linha', 6) + c(64, 62, 34, '@papel', '@linha', 4)
    if raridade == 'rara': return p('M36 84 L26 124 L46 114 L58 126 L64 96 L70 126 L82 114 L102 124 L92 84 Z', '@noite', '@linha', 5) + p(poli(8, 58, .80), '@azul', '@linha', 6) + c(64, 62, 34, '@papel', '@linha', 4)
    s = p('M30 84 L16 120 L40 114 L56 126 L64 96 L72 126 L88 114 L112 120 L98 84 Z', '@magenta', '@linha', 5) + p(poli(14, 56, .86), '@roxo', '@linha', 6) + c(64, 62, 40, '@amarelo', '@linha', 4) + c(64, 62, 32, '@papel', '@linha', 4)
    return s + p('M40 24 L36 2 L52 12 L64 0 L76 12 L92 2 L88 24 Z', '@amarelo', '@linha', 5)
DESCE = 'translate(0 5)'          # espaço para a coroa
for n in ('comum', 'incomum', 'rara', 'muito_rara'):
    m = cor(medalha(n))
    peca(AL, 'medalha_' + n, 128, 136, g(DESCE, m), pivo=(64, 67), area=(36, 39, 36, 41)); peca(AL, f'medalha_{n}_apagada', 128, 136, g(DESCE, cinza(m) + c(64, 62, 32, '@cinzac')), pivo=(64, 67), area=(36, 39, 36, 41))
peca(AL, 'medalha_secreta', 128, 136, g(DESCE, c(64, 62, 44, '@linha', '@cinza', 5) + g('translate(43 32) scale(.72)', p('M14 24 C14 4 46 4 46 24 C46 38 30 36 30 52', s='@cinzac', sw=11) + c(30, 72, 7, '@cinzac'))), pivo=(64, 67))
peca(AL, 'andamento_trilho', 40, 24, r(2, 2, 36, 20, 6, '@cinzac', '@linha', 4), fatias=(10, 11, 10, 11), area=(4, 4, 4, 4)); peca(AL, 'andamento_cheio', 24, 16, r(0, 0, 24, 16, 3, '@verdee'), fatias=(5, 0, 5, 0))

# ---------------------------------------------------------------- fogo
Q = 8
def seq(nome, w, h, fps, f, pivo, **k):
    for q in range(Q): peca('fogo', f'{nome}_{q}', w, h, f(2 * math.pi * q / Q), pivo=pivo)
    seqs[nome] = dict(quadros=[f'{nome}_{q}' for q in range(Q)], fps=fps, repete=True, **k)
FX = [(16, 46, 66), (50, 40, 92), (84, 48, 58), (120, 44, 104), (156, 46, 70), (188, 40, 88), (224, 50, 60)]
def faixa(t):
    n = next(uid); ls = [(x + d, w, h, i * 2 * math.pi / len(FX) * 3) for d in (-256, 0, 256) for i, (x, w, h) in enumerate(FX) if -60 < x + d < 316]
    return f'<defs><clipPath id="f{n}"><rect x="0" y="0" width="256" height="136"/></clipPath></defs><g clip-path="url(#f{n})">' + g('translate(0 128)', ''.join(chamas(ls, t))) + r(-8, 126, 272, 10, 0, '@linha') + '</g>'
seq('fogo_faixa', 256, 136, 10, faixa, (128, 128), emenda='horizontal')
seq('fogo_solto', 100, 116, 10, lambda t: g('translate(46 108)', ''.join(chamas([(-17, 38, 58, 0), (13, 42, 84, 2.1), (33, 26, 44, 4.2)], t))), (46, 108))
seq('fogo_palavra', 60, 66, 10, lambda t: g('translate(28 60) scale(.52)', ''.join(chamas([(-17, 38, 58, 0), (13, 42, 84, 2.1), (33, 26, 44, 4.2)], t))), (28, 60))
def fumaca(t):
    s = ''
    for i in range(3):
        v = (t / (2 * math.pi) + i / 3) % 1; a = 20 * math.sin(math.pi * v) ** .7
        if a > 1: s += c(50 + 12 * math.sin(6.3 * v + i), 112 - 92 * v, a, '@cinza', '@cinzae', 3)
    return g('', s, 'opacity=".75"')
seq('fumaca', 100, 130, 8, fumaca, (50, 126))

# ---------------------------------------------------------------- papel de parede (o mesmo da tela-alvo)
peca('fundo', 'papel_de_parede', 1920, 1080, '''<defs><linearGradient id="ceu" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="@roxo"/><stop offset=".55" stop-color="@magenta"/><stop offset="1" stop-color="@laranja"/></linearGradient>
<linearGradient id="mor" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="@carpete"/><stop offset="1" stop-color="@noite"/></linearGradient></defs>
<rect width="1920" height="1080" fill="url(#ceu)"/><circle cx="1130" cy="640" r="330" fill="@amarelo" fill-opacity=".35"/><path d="M0 700 Q240 540 520 690 Q800 520 1120 700 Q1420 560 1920 720 V1080 H0 Z" fill="url(#mor)"/><path d="M0 860 Q400 740 900 880 Q1400 760 1920 890 V1080 H0 Z" fill="@carpetes"/><rect width="1920" height="1080" fill="@noite" fill-opacity=".42"/>''')

# ---------------------------------------------------------------- arruma nas folhas e escreve
def arruma(ps):
    grade = len({(d['w'], d['h']) for d in ps.values()}) == 1
    ordem = list(ps) if grade else sorted(ps, key=lambda n: (-ps[n]['h'], n))
    x = y = VAO; alto = larg = 0; pos = {}
    for n in ordem:
        w, h = ps[n]['w'], ps[n]['h']
        if x + w + VAO > LARG and x > VAO: x = VAO; y += alto + VAO; alto = 0
        pos[n] = (x, y); x += w + VAO; alto = max(alto, h); larg = max(larg, x)
    return pos, larg, y + alto + VAO
def quatro(v): return dict(zip(('esquerda', 'cima', 'direita', 'baixo'), v))
if __name__ == '__main__':
    os.makedirs(AQUI + '/svg', exist_ok=True); saida = {}; tam = {}
    for f, ps in folhas.items():
        if f == 'fundo': pos, w, h = {n: (0, 0) for n in ps}, 1920, 1080
        else: pos, w, h = arruma(ps)
        assert max(w, h) <= 2048, (f, w, h)
        corpo = '\n'.join(f'<g id="{n}" transform="translate({x} {y})">{cor(ps[n]["svg"])}</g>' for n, (x, y) in pos.items())
        open(f'{AQUI}/svg/{f}.svg', 'w').write(f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {w} {h}" width="{w}" height="{h}"><title>Segue em Anexo, interface: {f}</title>\n{corpo}\n</svg>\n')
        tam[f] = dict(arquivo=f'png/{f}.png', origem=f'svg/{f}.svg', tamanho=[w, h])
        for n, d in ps.items():
            o = dict(folha=f, x=pos[n][0], y=pos[n][1], largura=d['w'], altura=d['h'], pivo=[round(v, 2) for v in d['pivo']])
            if d['fatias']: o['fatias'] = quatro(d['fatias']); assert d['fatias'][0] + d['fatias'][2] < d['w'] and d['fatias'][1] + d['fatias'][3] < d['h'], n
            if d['area']: o['area'] = quatro(d['area'])
            for k, v in d['mais'].items():
                if v is not None: o[k] = quatro(v) if k == 'folga' else v
            assert n not in saida, n; saida[n] = o
    L = ['{', ' "nota": "px de 1920x1080; x, y e pivo a partir do canto de cima, à esquerda. fatias = margens que não esticam; area = onde vai o conteúdo; folga = sombra e foco em volta da janela.",',
         ' "folhas": ' + json.dumps(tam, ensure_ascii=False) + ',', ' "sequencias": ' + json.dumps(seqs, ensure_ascii=False) + ',', ' "pecas": {']
    L += [f'  "{n}": {json.dumps(o, ensure_ascii=False)}' + (',' if i < len(saida) - 1 else '') for i, (n, o) in enumerate(saida.items())] + [' }', '}']
    open(AQUI + '/pecas.json', 'w').write('\n'.join(L) + '\n')
    print(len(saida), 'peças em', len(tam), 'folhas:', {f: v['tamanho'] for f, v in tam.items()})
