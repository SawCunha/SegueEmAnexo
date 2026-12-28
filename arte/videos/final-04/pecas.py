#!/usr/bin/env python3
"""Desenha as pecas novas do final 4 em SVG (pecas/*.svg). Cores so da paleta. Rode por refaz.sh.
extras.svg: cada grupo com id e uma peca, com o pivo na propria origem."""
import math, os, random, re, sys
from PIL import ImageFont
AQUI = os.path.dirname(os.path.abspath(__file__)); ARTE = os.path.dirname(os.path.dirname(AQUI)); os.chdir(AQUI); os.makedirs('pecas', exist_ok=True)
sys.path.insert(0, ARTE + '/ferramentas')
from monta_svg import comp
F = 'font-family="IBM Plex Sans Condensed" font-weight="bold"'
FT = '/usr/share/fonts/truetype/ibm-plex/IBMPlexSansCondensed-Bold.ttf'
S = 'stroke="@linha" stroke-width="9" stroke-linejoin="round" stroke-linecap="round"'
def larg(t, tam): return ImageFont.truetype(FT, 100).getlength(t) * tam / 100
def txt(x, y, t, tam, cor='@linha', extra='', anc='middle'): return f'<text x="{x}" y="{y}" text-anchor="{anc}" {F} font-size="{tam}" fill="{cor}" {extra}>{t}</text>'
def unico(t):   # atributo repetido na mesma marca: vale o ultimo (o S vem antes e o ajuste depois)
    def limpa(m):
        at = re.findall(r'([\w:-]+)="([^"]*)"', m.group(2)); d = {}
        for k, v in at: d[k] = v
        return m.group(0) if len(d) == len(at) else f'<{m.group(1)} ' + ' '.join(f'{k}="{v}"' for k, v in d.items()) + (m.group(3) or '') + '>'
    return re.sub(r'<(\w+)\s([^<>]*?)(/?)>', limpa, t)
def svg(nome, corpo, vb='0 0 1280 720', titulo=''):
    w, h = vb.split()[2:]
    open(f'pecas/{nome}.svg', 'w').write(unico(comp(f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="{vb}" width="{w}" height="{h}"><title>{titulo}</title>{corpo}</svg>')))
P = {}                                        # nome: desenho
def leg(nome, t, tam=54, cor='@papel'):
    w = larg(t, tam) + 72; P[nome] = f'<rect x="{-w/2:.0f}" y="-42" width="{w:.0f}" height="84" rx="10" fill="@linha"/>' + txt(0, 19, t, tam, cor)
for a in (('leg_quitinete', 'ELE ACHOU QUE ERA UMA QUITINETE'), ('leg_chave', 'A CHAVE FICOU DO OUTRO LADO'), ('leg_80', 'O CHAVEIRO COBRA R$ 80'), ('leg_74', 'O MUNDO JUNTA R$ 74'),
          ('leg_semana', 'ELE VENDEU. UMA SEMANA DEPOIS...')): leg(*a)
def balao(nome, linhas, w, h, rabo, tam=52):  # o pivo e a ponta do rabo
    x, y = rabo; k = 1 if x > 0 else -1; yb = h/2 if y > 0 else -h/2; m = h/2 - 34
    t = ''.join(txt(-x, -y + (i - (len(linhas)-1)/2)*tam*1.08 + tam*.36, l, tam) for i, l in enumerate(linhas)); cx, cy = -x, -y
    P[nome] = (f'<g {S} fill="@papel"><path d="M{cx+k*(w/2-8)} {cy+min(m, 40)} L0 0 L{cx+k*(w/2-8)} {cy+min(m, 40)-46} Z"/><rect x="{cx-w/2}" y="{cy-h/2}" width="{w}" height="{h}" rx="34"/></g>'
        f'<path d="M{cx+k*(w/2-14)} {cy+min(m, 40)-6} L{cx+k*(w/2+16)} {cy+min(m, 40)-14} L{cx+k*(w/2-14)} {cy+min(m, 40)-38} Z" fill="@papel"/>' + t)
balao('bal_mar', ['PEQUENO, MAS', 'COM VISTA', 'PRO MAR.'], 322, 194, (192, 40), 46)
balao('bal_desc', ['NÃO FAÇO', 'DESCONTO.'], 310, 166, (200, 60))

# ---------------------------------------------------------------- agua, navio, corrente, cadeado
def onda(x0, x1, y, p=60, a=9): return f'M{x0} {y} ' + ' '.join(f'q{p/4:g} {-a} {p/2:g} 0 q{p/4:g} {a} {p/2:g} 0' for _ in range(int((x1-x0)/p)))
def corrente(x0, x1, y, barriga, n, e=1):
    o = ''
    for i in range(n):
        u = i/(n-1); x = x0 + (x1-x0)*u; yy = y + barriga*4*u*(1-u); r = math.degrees(math.atan2(barriga*4*(1-2*u), x1-x0))
        rx, ry = (26*e, 15*e) if i % 2 == 0 else (24*e, 7*e)
        o += f'<g transform="translate({x:.0f} {yy:.0f}) rotate({r:.0f})"><ellipse rx="{rx:.0f}" ry="{ry:.0f}" fill="none" stroke="@linha" stroke-width="{19*e:.0f}"/><ellipse rx="{rx:.0f}" ry="{ry:.0f}" fill="none" stroke="@cinza" stroke-width="{9*e:.0f}"/></g>'
    return o
CADEADO = (f'<g {S}><path d="M-34 -20 V-58 Q-34 -96 0 -96 Q34 -96 34 -58 V-20" fill="none" stroke="@linha" stroke-width="34"/><path d="M-34 -20 V-58 Q-34 -96 0 -96 Q34 -96 34 -58 V-20" fill="none" stroke="@cinzac" stroke-width="17"/>'
    '<rect x="-66" y="-34" width="132" height="108" rx="16" fill="@amarelo"/></g><path d="M44 -28 H52 Q62 -28 62 -18 V58 Q62 68 52 68 H30 Q46 40 44 -28 Z" fill="@laranja"/>'
    '<circle cx="0" cy="10" r="14" fill="@linha"/><path d="M-6 14 H6 L10 48 H-10 Z" fill="@linha"/>')
P['cadeado'] = CADEADO
P['corrente'] = corrente(-170, 170, 0, 34, 13, .62)
def cara(x, y, e, tipo, d=1):    # olhos de navio: bravo, sono, susto
    o = f'<g transform="translate({x} {y}) scale({e})"><g stroke="@linha" stroke-width="7" stroke-linejoin="round" stroke-linecap="round"><ellipse cx="-24" cy="0" rx="22" ry="24" fill="@branco"/><ellipse cx="24" cy="0" rx="22" ry="24" fill="@branco"/>'
    o += '<circle cx="-18" cy="4" r="6" fill="@linha"/><circle cx="26" cy="4" r="6" fill="@linha"/>'
    if tipo == 'bravo': o += '<path d="M-52 -34 L-4 -14 M52 -34 L4 -14" stroke-width="12"/><path d="M-20 46 Q0 32 20 46" fill="none"/>'
    if tipo == 'sono': o += '<path d="M-46 0 A22 24 0 0 1 -2 0 Z M2 0 A22 24 0 0 1 46 0 Z" fill="@cinza"/><path d="M-14 42 H14" fill="none"/>'
    if tipo == 'susto': o += '<ellipse cx="0" cy="46" rx="9" ry="11" fill="@vinho"/>'
    return o + '</g></g>'
def navio(cor, tipo):
    return (f'<g {S} stroke-width="8"><rect x="-128" y="-132" width="66" height="94" fill="@papel"/><path d="M-118 -132 V-170 H-86 V-132 Z" fill="{cor}"/><path d="M-116 -110 H-76 M-116 -84 H-76" stroke="@azul" stroke-width="13"/>'
        + ''.join(f'<rect x="{x}" y="-80" width="36" height="40" rx="5" fill="@cinzae"/><path d="M{x+2} -60 H{x+34}" stroke-width="5"/>' for x in (-46, -4, 38)) +
        f'<path d="M-156 -44 H86 L172 -62 Q164 6 118 46 H-128 Q-150 20 -156 -44 Z" fill="{cor}"/><path d="M-143 14 H144 Q134 32 118 46 H-128 Q-138 34 -143 14 Z" fill="@linha" fill-opacity=".35" stroke="none"/></g>' + cara(78, -14, .74, tipo))
for n, c, t in (('navio_a', '@laranja', 'bravo'), ('navio_b', '@azul', 'sono'), ('navio_c', '@vinho', 'bravo'), ('navio_d', '@laranja', 'susto')): P[n] = navio(c, t)
def frente(x, y, e, cor, tipo): return (f'<g transform="translate({x} {y}) scale({e})"><g {S}><path d="M-60 -150 V-230 H60 V-150 Z" fill="@papel"/><path d="M-44 -200 H44" stroke="@azul" stroke-width="16"/><path d="M-26 -230 V-276 H26 V-230 Z" fill="{cor}"/><path d="M-150 -150 Q0 -190 150 -150 Q130 60 60 170 H-60 Q-130 60 -150 -150 Z" fill="{cor}"/></g>{cara(0, -60, 1.5, tipo)}</g>')
# navio visto de cima, para o satelite
def cima(cor): return f'<g {S} stroke-width="6"><path d="M-58 -17 H34 Q56 -12 66 0 Q56 12 34 17 H-58 Z" fill="{cor}"/><rect x="-50" y="-11" width="24" height="22" fill="@papel" stroke-width="5"/></g>' + ''.join(f'<circle cx="{x}" cy="{y}" r="5.5" fill="@cinzae" stroke="@linha" stroke-width="3"/>' for x in (-12, 4, 20) for y in (-7, 7))
for n, c in (('cima_a', '@laranja'), ('cima_b', '@azulc'), ('cima_c', '@magenta')): P[n] = cima(c)

# ---------------------------------------------------------------- A: a sala ao lado, a rua e o carne
svg('cen_rua', '<rect width="1280" height="720" fill="@azulc"/><path d="M0 380 Q200 300 420 370 T900 340 V720 H0 Z" fill="@paredes"/><path d="M0 430 H700 V720 H0 Z" fill="@cinza"/><path d="M0 418 H700 V438 H0 Z" fill="@cinzac"/>'
    '<g stroke="@cinzae" stroke-width="7" stroke-linejoin="round"><path d="M236 260 H264 V470 H236 Z" fill="@cinza"/><rect x="92" y="120" width="316" height="176" rx="14" fill="@noite"/><path d="M92 176 V134 Q92 120 106 120 H394 Q408 120 408 134 V176 Z" fill="@verde"/></g>'
    + txt(250, 164, 'GASOLINA', 46, '@papel'), titulo='Rua da janela: a placa do posto')
for i, p in enumerate(('6,49', '7,99', '12,90', '39,90')): P[f'preco{i+1}'] = txt(0, 32, p, 100, '@amarelo')
J = (70, 104, 430, 356)                       # janela: x, y, largura, altura
svg('cen_sala', f'<path fill-rule="evenodd" d="M0 0 H1280 V600 H0 Z M{J[0]} {J[1]} V{J[1]+J[3]} H{J[0]+J[2]} V{J[1]} Z" fill="@carpete"/>'
    + ''.join(f'<path d="M{x} 0 H{x+80} V600 H{x} Z" fill="@carpetes" fill-opacity=".5"/>' for x in (530, 710, 890, 1070, 1250)) +
    f'<path d="M0 0 H50 V600 H0 Z" fill="@carpetes" fill-opacity=".5"/><g stroke="@carpetes" stroke-width="8" stroke-linejoin="round"><path fill-rule="evenodd" d="M{J[0]-22} {J[1]-22} H{J[0]+J[2]+22} V{J[1]+J[3]+22} H{J[0]-22} Z M{J[0]} {J[1]} V{J[1]+J[3]} H{J[0]+J[2]} V{J[1]} Z" fill="@madeira"/>'
    f'<path d="M{J[0]-40} {J[1]+J[3]+14} H{J[0]+J[2]+40} V{J[1]+J[3]+42} H{J[0]-40} Z" fill="@madeira"/></g>'
    '<path d="M0 596 H1280 V720 H0 Z" fill="@madeiras"/><path d="M0 588 H1280 V606 H0 Z" fill="@madeira"/><path d="M0 660 H1280" stroke="@linha" stroke-opacity=".25" stroke-width="6"/>'
    '<g stroke="@carpetes" stroke-width="7" stroke-linejoin="round"><g transform="rotate(4 1160 190)"><rect x="1080" y="120" width="170" height="130" fill="@madeira"/><rect x="1094" y="134" width="142" height="102" fill="@creme"/></g></g>'
    + f'<g transform="rotate(4 1160 190)">{txt(1165, 184, "DIPLOMA", 30, "@cinzae")}{txt(1165, 214, "(de outra pessoa)", 16, "@cinzae")}</g>', titulo='Sala do chefe com janela')
MOLD = open(ARTE + '/videos/final-07/pecas/visor.svg').read()
MOLD = MOLD.replace('CÂMERA DA ALA · SEXTA, 16h02', 'SALA DO CHEFE · SEXTA, 17h58'); open('pecas/visor.svg', 'w').write(MOLD)
def cupom(i, x, y, w=150, h=70, cor='@papel'): return f'<rect x="{x}" y="{y}" width="{w}" height="{h}" fill="{cor}" {S} stroke-width="6"/>' + txt(x+w/2, y+27, f'{i}/48', 23, '@cinzae') + txt(x+w/2, y+59, 'R$ 39,90', 32)
P['carne_pende'] = ''.join(cupom(i+1, -75 + (6 if i % 2 else -6), i*70, cor=('@papel', '@creme')[i % 2]) for i in range(5))
P['carne_capa'] = f'<rect x="-86" y="-104" width="172" height="110" rx="6" fill="@magenta" {S} stroke-width="7"/>' + txt(0, -50, 'CARNÊ', 46, '@papel') + txt(0, -14, '48 PARCELAS', 27, '@papel')
P['carne_rolo'] = ''.join(cupom(12-i, -i*150-150, (-5, 3)[i % 2], cor=('@papel', '@creme')[i % 2]) for i in range(5))
# braco articulado do chefe: ombro, cotovelo sem emenda, antebraco com a mao
L1, L2 = 118, 132
def tubo(d, w, c): return f'[[t {w} {c} {d}]]'
P['gb_sup'] = tubo(f'M0 0 L0 {L1}', 74, '@noite') + f'<path d="M22 14 V{L1-24}" stroke="@azul" stroke-width="7" stroke-opacity=".7" stroke-linecap="round" fill="none"/>'
ANTE = tubo(f'M0 0 L0 {L2-52}', 74, '@noite') + f'<path d="M-40 {L2-46} L40 {L2-46} L36 {L2-14} L-36 {L2-14} Z" fill="@papel" {S} stroke-width="7"/>'
P['gb_cot'] = '<circle r="37" fill="@noite"/>'
P['gb_punho'] = ANTE + f'<g {S} stroke-width="7"><path d="M-32 {L2-14} Q-44 {L2+34} -12 {L2+42} H14 Q42 {L2+36} 32 {L2-14} Z" fill="@clara"/><path d="M-14 {L2+18} V{L2+40} M6 {L2+18} V{L2+41}" fill="none" stroke-width="6"/></g>'
P['gb_aberta'] = ANTE + ''.join(tubo(d, 22, '@clara') for d in (f'M-22 {L2+16} L-36 {L2+62}', f'M0 {L2+20} L0 {L2+74}', f'M22 {L2+16} L34 {L2+62}', f'M28 {L2} L58 {L2+18}')) + f'<ellipse cx="0" cy="{L2+8}" rx="34" ry="29" fill="@clara" {S} stroke-width="7"/><path d="M-22 {L2+12} L-28 {L2+34} L28 {L2+34} L34 {L2+6} Z" fill="@clara"/>'

# ---------------------------------------------------------------- B: o mapa do plantao (mesmo tamanho do quadro do final 7) e a tarja
TERRA_E = 'M-380 -250 H-150 C-90 -190 -170 -140 -110 -90 C-60 -50 -96 -20 -52 6 C-90 40 -70 80 -130 120 C-90 180 -170 200 -150 250 H-380 Z'
TERRA_D = 'M380 -250 H130 C90 -200 170 -150 100 -96 C60 -60 80 -20 22 6 C70 30 60 90 120 116 C90 170 150 210 130 250 H380 Z'
def seta(x, y, r, e=1): return f'<path transform="translate({x} {y}) rotate({r}) scale({e})" d="M-90 -14 H10 V-38 L62 0 L10 38 V14 H-90 Z" fill="@perigo" stroke="@papel" stroke-width="7" stroke-linejoin="round"/>'
svg('mapa', f'<defs><clipPath id="m_c"><rect x="-380" y="-250" width="760" height="500"/></clipPath></defs><rect x="-380" y="-250" width="760" height="500" fill="@azul" stroke="@papel" stroke-width="16"/><g clip-path="url(#m_c)"><path d="{onda(-160,140,-200)} {onda(-90,100,-150)} {onda(-100,100,90)} {onda(-120,120,190)}" fill="none" stroke="@azulc" stroke-opacity=".6" stroke-width="6"/>'
    f'<g stroke="@linha" stroke-width="8" stroke-linejoin="round"><path d="{TERRA_E}" fill="@verde"/><path d="{TERRA_D}" fill="@verde"/></g>'
    + ''.join(f'<g transform="translate({x} {y}) rotate(-90) scale(.58)">{cima(c)}</g>' for x, y, c in ((-14, 66, '@laranja'), (-34, 138, '@azulc'), (14, 142, '@magenta'), (-50, 216, '@laranja'), (2, 218, '@azulc'), (50, 212, '@creme')))
    + seta(-214, -34, 12) + seta(188, -40, 168) + seta(-14, -150, 90, .8) + f'<circle cx="-15" cy="4" r="42" fill="@amarelo" stroke="@linha" stroke-width="8"/>{txt(-15, 26, "?", 68)}</g>', '-400 -270 800 540', 'Mapa com setas')
T = open(ARTE + '/cenario/tarja_plantao.svg').read().replace('QUEM MATOU A IMPRESSORA?', 'QUEM FECHOU O ESTREITO?').replace('TODOS SÃO SUSPEITOS. O TONER ESTÁ FORAGIDO.', 'O PETRÓLEO DO MUNDO ESTÁ NUMA FILA. SEM SENHA.')
open('pecas/tarja_plantao.svg', 'w').write(T)

# ---------------------------------------------------------------- C: satelite e a foto da corrente
r = random.Random(4)
SE = 'M-640 -360 H-250 C-150 -300 -280 -210 -170 -150 C-110 -110 -150 -60 -60 -34 Q-34 0 -58 34 C-150 60 -90 130 -190 170 C-140 260 -260 300 -230 360 H-640 Z'
SD = 'M640 -360 H230 C150 -290 270 -220 160 -150 C110 -110 130 -60 58 -34 Q36 0 60 34 C130 70 100 130 180 176 C150 250 240 300 210 360 H640 Z'
svg('cen_sat', f'<rect x="-640" y="-360" width="1280" height="720" fill="@azul"/><path d="{onda(-200,190,-290,80)} {onda(-130,150,-220,80)} {onda(-120,120,190,80)} {onda(-170,170,300,80)}" fill="none" stroke="@azulc" stroke-opacity=".6" stroke-width="5"/>'
    f'<g stroke="@creme" stroke-width="22" stroke-linejoin="round"><path d="{SE}" fill="@verde"/><path d="{SD}" fill="@verde"/></g>'
    + ''.join(f'<circle cx="{x}" cy="{y}" r="{r.randint(14, 30)}" fill="@verdee"/>' for x, y in [(-r.randint(250, 620), r.randint(-330, 330)) for _ in range(26)] + [(r.randint(250, 620), r.randint(-330, 330)) for _ in range(26)])
    + '<path d="M-640 -60 C-420 -40 -300 40 -90 6 M640 70 C420 40 300 -40 90 -4" fill="none" stroke="@creme" stroke-width="12"/>'
    + '<path d="M-52 0 Q0 7 52 0" fill="none" stroke="@linha" stroke-width="7"/><path d="M-52 0 Q0 7 52 0" fill="none" stroke="@cinzac" stroke-width="3" stroke-dasharray="4 2"/><rect x="-5" y="1" width="10" height="9" rx="1.5" fill="@amarelo" stroke="@linha" stroke-width="1.6"/><rect x="-13" y="13" width="26" height="15" fill="@madeira" stroke="@linha" stroke-width="1.6"/>', '-640 -360 1280 720', 'O estreito visto de cima')
svg('hud_sat', '<g fill="none" stroke="@papel" stroke-width="7" stroke-linecap="round"><path d="M-600 -270 V-324 H-546 M600 -270 V-324 H546 M-600 270 V324 H-546 M600 270 V324 H546 M-150 0 H-96 M150 0 H96 M0 -150 V-96 M0 150 V96"/><circle r="122" stroke-dasharray="26 18"/></g>', '-640 -360 1280 720', 'Mira do satelite')
for i, z in enumerate(('10x', '100x', '1000x')):
    t = f'SATÉLITE EMPRESTADO · ZOOM {z}'; P[f'zoom{i+1}'] = f'<rect x="0" y="-27" width="{larg(t, 36)+40:.0f}" height="54" rx="8" fill="@linha"/>' + txt(18, 13, t, 36, '@papel', anc='start')
PEDRA = 'fill="@cinza"'
svg('foto1', f'<rect width="1280" height="720" fill="@azulc"/><path d="M0 300 H1280 V720 H0 Z" fill="@azul"/><path d="{onda(20,1260,560,90,14)} {onda(60,1260,640,90,14)}" fill="none" stroke="@azulc" stroke-width="8"/>'
    + frente(330, 330, .92, '@azul', 'sono') + frente(960, 330, .92, '@vinho', 'bravo') + frente(645, 290, 1.12, '@laranja', 'bravo') +
    f'<g {S}><path d="M-20 720 V420 L60 380 L150 420 L210 520 L250 720 Z" {PEDRA}/><path d="M1300 720 V410 L1220 376 L1130 424 L1070 530 L1030 720 Z" {PEDRA}/><path d="M96 400 V250 H146 V420 Z" fill="@madeiras"/><path d="M1134 420 V250 H1184 V400 Z" fill="@madeiras"/></g>'
    + corrente(130, 1150, 300, 110, 25, 1.25) + f'<g transform="translate(640 446) scale(1.35)">{CADEADO}</g>', titulo='A prova: corrente, cadeado e fila')
P['papelao'] = (f'<path d="M-150 0 L0 -96 L150 0" fill="none" stroke="@creme" stroke-width="7"/><path d="M-270 -8 L-120 4 L10 -6 L140 6 L272 -4 L264 92 L276 186 L120 178 L0 190 L-140 180 L-274 188 L-264 84 Z" fill="@madeira" {S}/>'
    '<path d="M-250 160 H250 M-250 20 H250" stroke="@madeiras" stroke-width="6" stroke-dasharray="30 12"/><circle cx="206" cy="142" r="26" fill="@madeiras" fill-opacity=".6"/><circle cx="-226" cy="44" r="13" fill="@madeiras" fill-opacity=".6"/><circle cx="-150" cy="0" r="8" fill="@linha"/><circle cx="150" cy="0" r="8" fill="@linha"/>')
x = -larg('FUI ALMOÇAR', 80)/2 - 5
for k, ch in enumerate('FUI ALMOÇAR'):
    w = larg(ch, 80); P['papelao'] += (f'<g transform="translate({x+w/2:.0f} {120 + (-4, 5, 0, 0, 4, -5, 3, -3, 5, -2, 4)[k]}) rotate({(-5, 3, -2, 0, 4, -4, 3, -3, 4, -5, 4)[k]})">{txt(0, 0, ch, 80)}</g>' if ch != ' ' else ''); x += w + 1

# ---------------------------------------------------------------- D: o anuncio
svg('anuncio', f'<path d="M-420 -300 L410 -306 L420 290 C200 312 -100 284 -426 304 Z" fill="@papel" {S} stroke-width="10"/><path d="M-392 -218 H388" stroke="@linha" stroke-width="7"/>'
    + txt(0, -238, 'CLASSIFICADOS', 60) + txt(-130, -118, 'ESTREITO,', 104) + txt(-130, -2, 'BEM LOCALIZADO.', 64) + f'<rect x="-376" y="34" width="492" height="96" rx="8" fill="@amarelo" {S} stroke-width="7"/>' + txt(-130, 104, '48 x R$ 39,90', 70)
    + '<path d="M154 -196 V262 M-392 158 H140" stroke="@cinza" stroke-width="5"/>' + txt(-130, 212, 'Pequeno. Vista pro mar dos dois lados.', 31, '@cinzae') + txt(-130, 250, 'Não aceita navio como entrada.', 31, '@cinzae')
    + f'<g transform="translate(276 -92)"><g {S} stroke-width="7"><rect x="-96" y="-92" width="192" height="176" fill="@azul"/><path d="M-96 -92 H-40 Q-60 -40 -18 -6 Q-50 30 -40 84 H-96 Z M96 -92 H44 Q60 -40 18 -6 Q48 30 40 84 H96 Z" fill="@verde"/></g></g>'
    + txt(276, 52, 'ISTMO', 44, '@cinzae') + txt(276, 88, 'mobiliado', 32, '@cinzae') + '<path d="M176 112 H380" stroke="@cinza" stroke-width="5"/>' + txt(276, 160, 'MEIA ILHA', 44, '@cinzae') + txt(276, 196, 'aceito a outra', 32, '@cinzae') + txt(276, 230, 'metade', 32, '@cinzae'), '-460 -330 920 660', 'O anuncio')

# ---------------------------------------------------------------- E: o ferro ligado
P['tabua'] = (f'<g {S} stroke="@carpetes" stroke-width="8"><path d="M-90 20 L70 230 M90 20 L-70 230" fill="none" stroke="@cinza" stroke-width="16"/><path d="M-170 0 Q-190 -26 -150 -28 H160 Q184 -26 180 0 Q176 22 150 22 H-140 Q-164 20 -170 0 Z" fill="@azulc"/></g>'
    '<path d="M-60 -27 H120 L150 60 L96 44 L40 70 L-20 46 L-84 62 Z" fill="@papel" stroke="@carpetes" stroke-width="7" stroke-linejoin="round"/>')
P['ferro'] = f'<g {S} stroke-width="8"><path d="M-46 -62 C-40 -112 60 -112 64 -58" fill="none" stroke="@linha" stroke-width="26"/><path d="M-46 -62 C-40 -112 60 -112 64 -58" fill="none" stroke="@vinho" stroke-width="12"/><path d="M-96 -14 Q-70 -66 -10 -68 H76 L88 -14 Z" fill="@vinho"/><path d="M-108 0 L-96 -18 H90 V0 Z" fill="@cinzac"/></g><circle cx="52" cy="-40" r="10" fill="@amarelo" stroke="@linha" stroke-width="5"/>'

# ---------------------------------------------------------------- F: os dois lados do estreito
svg('cen_estreito', f'<rect width="1280" height="720" fill="@azulc"/><g fill="@branco" fill-opacity=".8"><path d="M170 190 q20 -44 66 -30 q36 -34 70 4 q44 0 40 34 H160 Z M980 160 q18 -36 56 -24 q30 -30 60 4 q36 0 34 28 H970 Z"/></g><path d="M0 330 H1280 V720 H0 Z" fill="@azul"/>'
    f'<path d="{onda(0,1280,372,80,8)} {onda(480,860,470,80,10)} {onda(500,860,560,80,12)} {onda(480,860,650,80,14)}" fill="none" stroke="@azulc" stroke-opacity=".7" stroke-width="7"/>'
    '<g stroke="@cinzae" stroke-width="8" stroke-linejoin="round"><path d="M-10 730 V600 H520 L548 634 L524 672 L548 730 Z" fill="@cinza"/><path d="M1290 730 V600 H846 L820 640 L846 680 L822 730 Z" fill="@cinza"/><path d="M-10 570 Q250 552 536 574 L548 606 Q520 624 500 606 Q470 632 440 606 Q400 628 360 606 Q200 624 -10 612 Z" fill="@verde"/><path d="M1290 570 Q1050 552 832 574 L820 606 Q850 624 870 606 Q900 632 930 606 Q970 628 1010 606 Q1150 624 1290 612 Z" fill="@verde"/></g>', titulo='O estreito de lado')
P['poste'] = f'<path d="M-20 0 V-150 Q0 -166 20 -150 V0 Z" fill="@madeira" {S} stroke-width="8"/>'
P['chave'] = f'<g {S} stroke-width="7"><path d="M-7 26 H9 V112 H36 V94 H22 V84 H36 V70 H9" fill="@amarelo"/><circle cx="0" cy="8" r="30" fill="@amarelo"/><circle cx="0" cy="4" r="11" fill="@azulc"/></g>'
P['etiqueta'] = f'<path d="M0 0 L30 -26 H176 V26 H30 Z" fill="@papel" {S} stroke-width="6"/>' + txt(104, 14, 'CHAVE', 42)
P['brilho'] = '<path d="M0 -40 L9 -9 L40 0 L9 9 L0 40 L-9 9 L-40 0 L-9 -9 Z" fill="@branco" stroke="@linha" stroke-width="5" stroke-linejoin="round"/>'
P['papelzinho'] = f'<path d="M-30 0 L0 -26 L30 0" fill="none" stroke="@linha" stroke-width="4"/><rect x="-62" y="0" width="124" height="52" fill="@madeira" {S} stroke-width="6"/>' + txt(0, 25, 'FUI', 23) + txt(0, 45, 'ALMOÇAR', 23)
P['palito'] = '<path d="M0 0 L54 14" stroke="@linha" stroke-width="13" stroke-linecap="round"/><path d="M0 0 L54 14" stroke="@creme" stroke-width="6" stroke-linecap="round"/>'

# ---------------------------------------------------------------- G: o chaveiro e a vaquinha
svg('cen_chaveiro', '<rect width="1280" height="720" fill="@parede"/><path d="M0 560 H1280 V720 H0 Z" fill="@cinzac"/><path d="M0 552 H1280 V570 H0 Z" fill="@cinza"/><path d="M0 400 H560 V552 H0 Z" fill="@paredes"/>'
    '<g stroke="@cinzae" stroke-width="8" stroke-linejoin="round"><rect x="770" y="190" width="470" height="430" fill="@azulc"/><rect x="800" y="250" width="410" height="250" fill="@carpetes"/>'
    '<path d="M750 190 H1260 L1236 116 H774 Z" fill="@laranja"/></g>' + txt(1005, 174, 'CHAVEIRO', 64, '@linha')
    + ''.join(f'<g transform="translate({x} 262) scale(.62)" stroke="@cinzae" stroke-width="7" stroke-linejoin="round"><path d="M-7 26 H9 V{b} H30 V{b-18} H9" fill="@cinza"/><circle cx="0" cy="8" r="26" fill="@cinza"/><circle cx="0" cy="4" r="9" fill="@carpetes"/></g>' for x, b in ((830, 96), (874, 112), (1146, 104), (1186, 92))), titulo='A banca do chaveiro')
svg('balcao', f'<g stroke="@linha" stroke-width="9" stroke-linejoin="round"><path d="M750 500 H1260 V536 H750 Z" fill="@madeira"/><path d="M774 536 H1236 V660 H774 Z" fill="@madeiras"/><rect x="860" y="548" width="290" height="96" rx="8" fill="@papel"/></g>' + txt(1005, 618, 'R$ 80', 74), titulo='Balcao')
P['ch_corpo'] = (f'<g {S}><path d="M-120 180 V20 Q-118 -46 -50 -52 H50 Q118 -46 120 20 V180 Z" fill="@creme"/><path d="M-74 180 V20 H74 V180 Z" fill="@azul"/><path d="M-74 24 L-60 -48 M74 24 L60 -48" stroke="@linha" stroke-width="30"/><path d="M-74 24 L-60 -48 M74 24 L60 -48" stroke="@azul" stroke-width="16"/></g>'
    + tubo('M-112 30 C-140 90 -100 118 40 96', 46, '@creme') + tubo('M112 30 C140 90 100 128 -40 104', 46, '@creme') +
    f'<g {S} stroke-width="7"><path d="M-36 82 Q-74 74 -80 100 Q-82 130 -36 128 Z" fill="@media"/><path d="M58 70 Q86 64 92 82 Q92 100 62 108 Z" fill="@media"/><path d="M-72 100 H-50 M-72 114 H-50" stroke-width="5"/></g>')
P['ch_cab'] = (f'<g {S}><path d="M-34 20 V-20 H34 V20 Z" fill="@medias"/><path d="M-86 -150 Q-112 -156 -112 -130 Q-110 -106 -84 -108 Z M86 -150 Q112 -156 112 -130 Q110 -106 84 -108 Z" fill="@media"/><path d="M-84 -196 H84 L88 -80 Q112 -20 60 4 Q0 24 -60 4 Q-112 -20 -88 -80 Z" fill="@media"/></g>'
    '<path d="M50 -190 H80 L84 -78 Q106 -22 58 0 Q30 10 10 10 Q74 -30 50 -190 Z" fill="@medias" fill-opacity=".7"/><path d="M-14 -34 Q0 -20 14 -34" fill="none" stroke="@linha" stroke-width="7" stroke-linecap="round"/>'
    f'<path d="M-24 -122 Q0 -84 24 -122" fill="@medias" {S} stroke-width="7"/><g fill="@linha" fill-opacity=".45">' + ''.join(f'<circle cx="{x}" cy="{y}" r="3.4"/>' for x, y in ((-60,-50),(-44,-34),(-66,-28),(-40,-10),(-18,-8),(4,-4),(24,-10),(44,-32),(62,-48),(66,-24),(46,-10))) + '</g>'
    f'<g {S}><path d="M-94 -186 Q-92 -272 0 -274 Q92 -272 94 -186 Z" fill="@azul"/><path d="M-100 -190 Q-40 -212 60 -204 Q132 -202 142 -176 Q60 -186 -100 -174 Z" fill="@noite"/></g><g transform="translate(-4 -240) scale(.42) rotate(90)" stroke="@linha" stroke-width="9" stroke-linejoin="round"><path d="M-7 26 H9 V92 H34 V74 H9" fill="@amarelo"/><circle cy="4" r="28" fill="@amarelo"/></g>')
P['ch_olhos'] = f'<g {S} stroke-width="7"><ellipse cx="-38" cy="0" rx="25" ry="26" fill="@branco"/><ellipse cx="38" cy="0" rx="25" ry="26" fill="@branco"/><circle cx="-46" cy="6" r="7" fill="@linha"/><circle cx="30" cy="6" r="7" fill="@linha"/><path d="M-63 0 A25 26 0 0 1 -13 0 Z M13 0 A25 26 0 0 1 63 0 Z" fill="@medias"/></g>'
P['ch_fechado'] = f'<g {S} stroke-width="8" fill="none"><path d="M-62 2 Q-38 18 -14 2 M14 2 Q38 18 62 2"/></g>'
P['ch_boca'] = f'<path d="M-34 4 Q0 -10 34 4" fill="none" {S} stroke-width="8"/>'
P['ch_fala'] = f'<path d="M-32 -8 Q0 -16 32 -8 Q28 22 0 22 Q-28 22 -32 -8 Z" fill="@vinho" {S} stroke-width="7"/>'
MIM = re.sub(r'<title>.*?</title>', '', open(ARTE + '/personagens/mimosa.svg').read(), flags=re.S); VB = [float(v) for v in re.search(r'viewBox="([^"]+)"', MIM).group(1).split()]
P['placa_vaca'] = f'<path d="M-90 0 L0 -70 L90 0" fill="none" stroke="@linha" stroke-width="7"/><rect x="-128" y="0" width="256" height="126" rx="12" fill="@papel" {S} stroke-width="8"/>' + txt(0, 34, 'VAQUINHA', 34, '@cinzae')
for v in (0, 12, 31, 58, 73, 74): P[f'v{v}'] = txt(0, 0, f'R$ {v}', 76, '@linha')
P['fenda'] = f'<path d="M-46 0 H46" stroke="@linha" stroke-width="17" stroke-linecap="round"/>'
P['moeda'] = f'<circle r="27" fill="@amarelo" {S} stroke-width="7"/><path d="M-6 -12 L4 -14 V14" fill="none" stroke="@madeiras" stroke-width="7"/>'
for n, c, p in (('mao_a', '@roxo', '@media'), ('mao_b', '@verdee', '@clara'), ('mao_c', '@laranja', '@escura'), ('mao_d', '@azul', '@claras'), ('mao_e', '@vinho', '@medias')):   # mangas de cores inventadas, sem bandeira
    P[n] = tubo('M0 -60 V-420', 76, c) + f'<path d="M-42 -76 H42 V-42 H-42 Z" fill="@papel" {S} stroke-width="7"/><circle cx="24" cy="-104" r="8" fill="@amarelo" stroke="@linha" stroke-width="5"/>' + tubo('M-20 -26 L-14 6', 20, p) + tubo('M20 -26 L14 6', 20, p) + f'<ellipse cy="-26" rx="35" ry="24" fill="{p}" {S} stroke-width="7"/>'

# ---------------------------------------------------------------- H: a devolucao
P['mesa_chefe'] = f'<path d="M-660 0 H660 V44 H-660 Z" fill="@madeira" {S}/><path d="M-660 44 H660 V260 H-660 Z" fill="@madeiras" {S}/><path d="M-560 90 H-200 M200 90 H560" stroke="@linha" stroke-opacity=".3" stroke-width="7"/>'
P['cx_atras'] = f'<path d="M-300 -200 L-250 -268 H250 L300 -200 Z" fill="@escuras" {S}/>'
P['cx_mar'] = f'<path d="M-222 -190 V-262 Q-180 -276 -140 -262 T-60 -262 T20 -262 T100 -262 T180 -262 T222 -262 V-190 Z" fill="@azul" {S} stroke-width="7"/>'
P['cx_terra'] = f'<g {S} stroke-width="7"><path d="M-246 -190 V-292 Q-196 -330 -140 -300 Q-104 -280 -112 -244 L-96 -190 Z" fill="@verde"/><path d="M246 -190 V-300 Q200 -334 146 -304 Q108 -284 116 -246 L100 -190 Z" fill="@verde"/><path d="M-190 -306 V-344 M196 -314 V-350" stroke-width="13"/><circle cx="-190" cy="-362" r="25" fill="@verdee"/><circle cx="196" cy="-368" r="25" fill="@verdee"/></g>'
P['cx_frente'] = f'<g {S}><path d="M-300 -200 L-360 -150 L-330 -120 L-300 -150 Z M300 -200 L360 -150 L330 -120 L300 -150 Z" fill="@madeiras"/><path d="M-300 -200 H300 V40 H-300 Z" fill="@madeira"/></g>'
P['devolucao'] = f'<path d="M-272 -104 L268 -108 L274 100 L-268 106 Z" fill="@papel" {S} stroke-width="8"/><path d="M-60 -124 H60 V-92 H-60 Z" fill="@creme" fill-opacity=".9" stroke="@cinza" stroke-width="4"/>' + txt(0, -48, 'DEVOLUÇÃO', 42, '@magenta') + txt(0, 12, 'Motivo:', 48) + txt(0, 76, 'ACHEI ESTREITO.', 66)
P['bipbip'] = f'<path d="M0 0 L22 -30" stroke="@linha" stroke-width="8"/>' + f'<rect x="-10" y="-86" width="150" height="60" rx="16" fill="@papel" {S} stroke-width="7"/>' + txt(65, -44, 'fom.', 42)

# folha com todas as pecas, em grade
o, x, y, alt = '', 0, 0, 0
for i, (n, d) in enumerate(P.items()): o += f'<g transform="translate({500 + i % 8 * 900} {500 + i//8 * 800})"><g id="{n}">{d}</g></g>\n'
svg('extras', o, f'0 0 7400 {800*(len(P)//8 + 1) + 200}', 'Pecas novas do final 4: o pivo de cada grupo e a propria origem')
sobra = [f for f in os.listdir('pecas') if re.search('@', open('pecas/' + f).read())]
print(len(P), 'pecas', 'cor sem nome em ' + str(sobra) if sobra else '')
