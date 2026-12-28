#!/usr/bin/env python3
"""Desenha as pecas novas do final 10 em SVG (pecas/*.svg). Cores so da paleta. Rode por refaz.sh.
extras.svg: cada grupo com id e uma peca, com o pivo na propria origem. Personagens e o resto vem de arte/personagens e de final-07/pecas."""
import math, os, random, sys
from PIL import ImageFont
AQUI = os.path.dirname(os.path.abspath(__file__)); ARTE = os.path.dirname(os.path.dirname(AQUI)); os.chdir(AQUI)
sys.path.insert(0, ARTE + '/ferramentas')
from monta_svg import comp, tira
F = 'font-family="IBM Plex Sans Condensed" font-weight="bold"'
FT = '/usr/share/fonts/truetype/ibm-plex/IBMPlexSansCondensed-Bold.ttf'
S = 'stroke="@linha" stroke-width="9" stroke-linejoin="round" stroke-linecap="round"'
SC = 'stroke="@cinzae" stroke-width="7" stroke-linejoin="round" stroke-linecap="round"'
def larg(t, tam): return ImageFont.truetype(FT, 100).getlength(t) * tam / 100
def txt(x, y, t, tam, cor='@linha', extra=''): return f'<text x="{x}" y="{y}" text-anchor="middle" {F} font-size="{tam}" fill="{cor}" {extra}>{t}</text>'
def cabe(t, tam, w): return min(tam, int(w/larg(t, 1)))      # maior corpo que cabe na largura
def tubo(d, w, cor): return f'<path d="{d}" fill="none" stroke="@linha" stroke-width="{w+14}" stroke-linecap="round" stroke-linejoin="round"/><path d="{d}" fill="none" stroke="{cor}" stroke-width="{w}" stroke-linecap="round" stroke-linejoin="round"/>'
def g(t, d): return f'<g transform="{t}">{d}</g>'
def svg(nome, corpo, vb='0 0 1280 720', titulo=''):
    w, h = vb.split()[2:]
    open(f'pecas/{nome}.svg', 'w').write(comp(f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="{vb}" width="{w}" height="{h}"><title>{titulo}</title>{corpo}</svg>'))
P = {}
def leg(nome, t, tam=54, cor='@papel'):
    w = larg(t, tam) + 72; P[nome] = f'<rect x="{-w/2:.0f}" y="-42" width="{w:.0f}" height="84" rx="10" fill="@linha"/>' + txt(0, tam*.35, t, tam, cor)
for a in (('leg_40', 'ENCAMINHADA 40 VEZES'), ('leg_leite', 'ÚNICA RECEITA EM VINTE ANOS: LEITE.'), ('leg_demissao', '“MUUU” ERA O PEDIDO DE DEMISSÃO.'), ('leg_19', '19H: ACABA O QUEIJO.'), ('leg_20', '20H: MINAS FECHA AS PORTAS.'),
          ('leg_00', 'MEIA-NOITE: ERA MINAS QUE SEGURAVA TUDO.', 50), ('leg_produz', 'A PRIMEIRA COISA QUE ELE PRODUZ.', 54, '@amarelo')): leg(*a)
P['vazio'] = '<rect x="-1" y="-1" width="2" height="2" fill="@linha" fill-opacity=".01"/>'
def grupo(s, gid): i = s.index(f'<g id="{gid}"'); return s[i:len(s) - len(tira(s, gid)) + i]
def sem(s, *ids):
    for i in ids: s = tira(s, i)
    return s

# ---------------------------------------------------------------- Mimosa em pecas. A boca e reta: ela nunca sorri
M = open(ARTE + '/personagens/mimosa.svg').read(); MD = M[M.index('<defs>'):M.index('</defs>') + 7]; TR = '@linha'
def mm(nome, d, pv, w=10): P[nome] = MD + g(f'translate({-pv[0]} {-pv[1]})', f'<g stroke="{TR}" stroke-width="{w}" stroke-linejoin="round" stroke-linecap="round">{d}</g>')
MB, MC = (560, 746), (320, 340)
mm('mm_rabo', grupo(M, 'rabo'), (862, 300))
perna_d = '<g stroke-width="9"><path d="M792 540 L796 704 L860 704 L858 520 Z" fill="@papel" stroke="none"/><path d="M793 556 L796 704 L860 704 L860 510" fill="none"/><path d="M794 700 L862 700 L868 746 L788 746 Z" fill="@cinzae"/><path d="M828 712 l0 30" stroke-width="6"/></g>'
mm('mm_corpo', grupo(M, 'pernas_tras') + grupo(M, 'ubere') + grupo(M, 'corpo') + perna_d, MB)
mm('mm_pata', '<g stroke-width="9"><path d="M342 548 L342 704 L408 704 L414 548 Z" fill="@papel" stroke="none"/><path d="M344 570 L342 704 L408 704 L413 556" fill="none"/><path d="M340 700 L410 700 L416 746 L334 746 Z" fill="@cinzae"/><path d="M375 712 l0 30" stroke-width="6"/></g>', (378, 566), 9)
CB = grupo(M, 'cabeca'); NECK = '<path d="M330 260 C360 300 372 380 340 470 C320 490 290 490 280 470 L276 300 Z" fill="#fff6e0"/>'; assert NECK in CB
SAMB, SINO = grupo(CB, 'samambaia'), grupo(CB, 'sino')
FACE = sem(CB, 'samambaia', 'sino', 'olhos', 'boca').replace(NECK, '')
mm('mm_pescoco', NECK, MC); mm('mm_face', FACE, MC); mm('mm_sino', SINO, (312, 456)); mm('mm_samb', SAMB, (196, 420))
COLAR = '<path d="M244 456 C270 486 322 488 352 440" fill="none" stroke-width="26"/><path d="M244 456 C270 486 322 488 352 440" fill="none" stroke="@azul" stroke-width="13"/>'
OURO = '<circle cx="0" cy="0" r="46" fill="@amarelo" stroke-width="9"/><circle r="31" fill="none" stroke="@laranja" stroke-width="6"/><path d="M-8 -14 L4 -22 V20 M-10 20 H18" fill="none" stroke-width="9"/>'
mm('mm_medalha', COLAR + g('translate(304 526)', OURO), (312, 456))
mm('mm_olhos', '<ellipse cx="208" cy="234" rx="34" ry="32" fill="@branco" stroke-width="7"/><ellipse cx="300" cy="234" rx="34" ry="32" fill="@branco" stroke-width="7"/>', (254, 238))
mm('mm_pup', '<ellipse cx="208" cy="242" rx="13" ry="12" fill="@linha" stroke="none"/><ellipse cx="300" cy="242" rx="13" ry="12" fill="@linha" stroke="none"/>', (254, 238))
CIL = '<path d="M172 230 l-14 -8 M178 214 l-12 -12 M336 230 l14 -8 M330 214 l12 -12" fill="none" stroke-width="6"/>'
mm('mm_palp', '<path d="M173 234 C174 190 242 190 243 234 Z" fill="@cinzac" stroke-width="7"/><path d="M265 234 C266 190 334 190 335 234 Z" fill="@madeiras" stroke-width="7"/>' + CIL, (254, 238))
mm('mm_pisca', '<ellipse cx="208" cy="234" rx="34" ry="32" fill="@cinzac" stroke-width="7"/><ellipse cx="300" cy="234" rx="34" ry="32" fill="@madeiras" stroke-width="7"/><path d="M178 246 H238 M270 246 H330" stroke-width="7"/>' + CIL, (254, 238))
mm('mm_boca', '<path d="M190 418 H318" fill="none" stroke-width="9"/>', (254, 418)); mm('mm_boca_b', '<path d="M178 422 Q200 412 226 420 T306 416" fill="none" stroke-width="9"/>', (254, 418))
def cabeca(boca): return MD + sem(CB, 'boca', 'samambaia') + f'<g stroke="{TR}" stroke-width="9" stroke-linecap="round" stroke-linejoin="round">{boca}{SAMB}</g>'
MIM = MD + sem(M[M.index('</defs>') + 7:M.rindex('</svg>')], 'sombra_chao', 'boca') + f'<path d="M190 418 H318" stroke="{TR}" stroke-width="9" stroke-linecap="round"/>'

# ---------------------------------------------------------------- A: o e-mail e a lambida
teclas = ''
for l, (y, ks, x0) in enumerate(((474, 'QWERTYUIOP', 40), (556, 'ASDFGHJKLÇ', 74), (638, 'ZXCVBNM,.!', 108))):
    for i, k in enumerate(ks): teclas += f'<rect x="{x0+i*116}" y="{y}" width="104" height="70" rx="12" fill="@papel" stroke="@cinzae" stroke-width="7"/><path d="M{x0+i*116+12} {y+62} h80" stroke="@cinza" stroke-width="8"/><text x="{x0+i*116+52}" y="{y+47}" text-anchor="middle" {F} font-size="42" fill="@linha">{k}</text>'
svg('cen_email', '<rect width="1280" height="720" fill="@carpete"/><path d="M0 0 H1280 V24 H0 Z" fill="@carpetes"/>'
    f'<rect x="40" y="26" width="1200" height="404" rx="20" fill="@papel" {S}/><path d="M44 104 V46 Q44 30 60 30 H1220 Q1236 30 1236 46 V104 Z" fill="@creme"/><path d="M40 104 H1240" stroke="@linha" stroke-width="6"/>'
    + ''.join(f'<circle cx="{78+i*38}" cy="66" r="13" fill="{c}" stroke="@linha" stroke-width="5"/>' for i, c in enumerate(('@laranja', '@amarelo', '@verde', '@azul', '@roxo')))
    + f'<text x="290" y="82" {F} font-size="44" fill="@linha">Para: TODOS</text><path d="M0 446 H1280 V720 H0 Z" fill="@cinzac"/><path d="M0 446 H1280" stroke="@linha" stroke-width="9"/>{teclas}', titulo='O e-mail e o teclado virtual')
P['let_m'] = f'<text x="0" y="70" text-anchor="middle" {F} font-size="250" fill="@linha">m</text>'; P['let_u'] = P['let_m'].replace('>m<', '>u<')
P['bt_enviar'] = f'<rect x="-120" y="-34" width="240" height="68" rx="12" fill="@azul" stroke="@linha" stroke-width="7"/>' + txt(0, 15, 'ENVIAR', 42, '@papel')
P['bt_enviado'] = f'<rect x="-190" y="-34" width="380" height="68" rx="12" fill="@verdee" stroke="@linha" stroke-width="7"/>' + txt(0, 15, 'ENVIADO ÀS 18H00', 42, '@papel')
P['baba'] = '<path d="M0 -28 C-90 -50 -280 -40 -420 -26 C-452 -10 -446 26 -410 30 C-300 24 -250 44 -160 30 C-90 22 -20 40 4 22 Z" fill="@azulc" fill-opacity=".6"/><path d="M-390 -8 C-300 -22 -200 -18 -120 -14" fill="none" stroke="@branco" stroke-width="9" stroke-linecap="round"/>'

# ---------------------------------------------------------------- B: a porta. Ela esta do lado de fora, ouvindo
def porta(b): return (f'<rect x="-176" y="-600" width="352" height="604" fill="@madeira" {S}/><rect x="-148" y="-572" width="296" height="576" fill="@madeiras" {S}/><rect x="-104" y="-524" width="208" height="230" fill="@azulc" {S}/>'
    f'<defs><clipPath id="vd"><rect x="-99" y="-519" width="198" height="220"/></clipPath></defs><g clip-path="url(#vd)">{g("translate(-132 -556) scale(.52)", cabeca(b))}</g><path d="M-92 -330 L-40 -512 M-60 -312 L0 -512" stroke="@branco" stroke-opacity=".45" stroke-width="10"/><rect x="-104" y="-246" width="208" height="190" fill="none" stroke="@linha" stroke-opacity=".5" stroke-width="7"/>')
P['porta_a'] = porta('<path d="M190 418 H318" fill="none"/>'); P['porta_b'] = porta('<path d="M178 422 Q200 412 226 420 T306 416" fill="none"/>')
P['trinco'] = f'<rect x="-46" y="-30" width="92" height="60" rx="6" fill="@cinza" {S}/>'; P['ferrolho'] = f'<rect x="-70" y="-13" width="140" height="26" rx="6" fill="@cinzac" stroke="@linha" stroke-width="7"/><circle cx="24" cy="0" r="15" fill="@amarelo" stroke="@linha" stroke-width="6"/>'
def balao(ls, tam, w, h, rabo): return f'<path d="{rabo}" fill="@papel" {S}/><rect x="{-w/2}" y="{-h/2}" width="{w}" height="{h}" rx="{min(h/2, 46)}" fill="@papel" {S}/><path d="{rabo}" fill="@papel"/>' + ''.join(txt(0, (i - (len(ls)-1)/2)*tam*1.06 + tam*.35, l, tam) for i, l in enumerate(ls))
P['bal_muuu'] = balao(('MUUU.',), 92, 330, 140, 'M-90 60 L-150 130 L-30 62 Z')
P['bal_desce'] = balao(('VACA SOBE ESCADA.', 'NÃO DESCE.'), 52, 520, 154, 'M120 60 L216 124 L196 40 Z')

# ---------------------------------------------------------------- C: o plantao. A caixa que ninguem nunca abriu
def fita(y, a): return f'<g transform="rotate({a})"><path d="M-430 {y} H430 V{y+46} H-430 Z" fill="@amarelo" stroke="@linha" stroke-width="7"/><text x="-400" y="{y+36}" {F} font-size="35" fill="@linha">NÃO MEXE, SÔ   ·   NÃO MEXE, SÔ   ·   NÃO MEXE, SÔ</text></g>'
svg('cena_caixa', '<defs><clipPath id="cc"><rect x="-380" y="-250" width="760" height="500"/></clipPath></defs><rect x="-380" y="-250" width="760" height="500" fill="@carpetes" stroke="@papel" stroke-width="16"/><g clip-path="url(#cc)"><path d="M-380 90 H380 V250 H-380 Z" fill="@noite"/><path d="M-120 -260 H120 L330 190 H-330 Z" fill="@papel" fill-opacity=".16"/><ellipse cy="172" rx="290" ry="40" fill="@papel" fill-opacity=".2"/>'
    f'<path d="M-170 -96 H170 V166 H-170 Z" fill="@madeira" {S}/><path d="M-170 -96 L-214 -30 H-22 L0 -96 Z M170 -96 L214 -30 H22 L0 -96 Z" fill="@madeiras" {S}/><path d="M-26 -30 H26 V166 H-26 Z" fill="@creme" fill-opacity=".55"/>' + txt(0, 118, '?', 190, '@linha')
    + f'<g {S}><path d="M250 176 L284 92 L318 176 Z M-318 176 L-284 92 L-250 176 Z" fill="@amarelo"/></g>' + txt(284, 166, '1', 42) + txt(-284, 166, '2', 42) + fita(196, -4) + '</g>', '-400 -270 800 540', 'O que a Trem Bao vende')
s = open(ARTE + '/cenario/tarja_plantao.svg').read(); TIT = 'VAZOU O QUE A TREM BÃO VENDE'; assert 'QUEM MATOU A IMPRESSORA?' in s
open('pecas/tarja_vazou.svg', 'w').write(s.replace('font-size="76"', f'font-size="{min(76, 1190/larg(TIT, 1)):.0f}"').replace('QUEM MATOU A IMPRESSORA?', TIT).replace('TODOS SÃO SUSPEITOS. O TONER ESTÁ FORAGIDO.', 'NEM O VENDEDOR SABIA.'))

# ---------------------------------------------------------------- E: a auditoria
linhas = ''
for i, (a, b) in enumerate((('Consultoria', 'R$ 0'), ('Sinergia', 'R$ 0'), ('Vendas do Tõezim', 'R$ 0'), ('LEITE', 'R$ 4.812.907'))):
    y = -110 + i*92 + (14 if i == 3 else 0); f = 60 if i == 3 else 50
    linhas += f'<text x="-330" y="{y}" {F} font-size="{f}" fill="@linha">{a}</text><text x="330" y="{y}" text-anchor="end" {F} font-size="{f}" fill="{"@verdee" if i == 3 else "@cinzae"}">{b}</text><path d="M-330 {y+24} H330" stroke="@cinza" stroke-width="5"/>'
P['auditoria'] = f'<path d="M-380 -290 H380 V290 H-380 Z" fill="@papel" {S}/>' + txt(0, -216, 'AUDITORIA: 20 ANOS DE CONTAS', cabe('AUDITORIA: 20 ANOS DE CONTAS', 56, 680), '@vinho') + '<path d="M-340 -188 H340" stroke="@linha" stroke-width="7"/>' + linhas
P['copo'] = f'<path d="M-62 -160 H62 L50 0 H-50 Z" fill="@azulc" {S}/><path d="M-54 -96 H54 L46 -6 H-46 Z" fill="@branco"/><path d="M-62 -160 H62 L50 0 H-50 Z" fill="none" {S}/><path d="M-34 -140 L-28 -30" stroke="@branco" stroke-width="9" stroke-linecap="round"/>'

# ---------------------------------------------------------------- F e G: o quadro que vira esqui; a escada
def quadro(tr=''): return f'<g {tr}><rect x="-148" y="-64" width="296" height="128" rx="6" fill="@madeira" {S}/><rect x="-128" y="-46" width="256" height="92" fill="@papel" stroke="@linha" stroke-width="5"/>' + txt(0, -7, 'AQUI SOMOS', 38) + txt(0, 34, 'UMA FAMÍLIA', 38) + '</g>'
P['quadro'] = quadro()
P['esqui'] = '<path d="M-352 62 H290 V86 H-352 Z" fill="@madeiras" stroke="@linha" stroke-width="9" stroke-linejoin="round"/><path d="M290 62 L352 -62 V-40 L290 86 Z" fill="@madeiras" stroke="@linha" stroke-width="9" stroke-linejoin="round"/>' + quadro('transform="matrix(2.17 0 -.48 .97 0 0)"')
def degraus(x0, y0, x1, y1, n):     # so o contorno de cima, de (x0, y0) a (x1, y1)
    dx, dy = (x1-x0)/n, (y1-y0)/n; return ''.join(f' L{x0+dx*(i):.0f} {y0+dy*(i+1):.0f} L{x0+dx*(i+1):.0f} {y0+dy*(i+1):.0f}' for i in range(n))
def placa_andar(x, y, t, e=1): w = larg(t, 50) + 56; return g(f'translate({x} {y}) scale({e})', f'<rect x="{-w/2:.0f}" y="-42" width="{w:.0f}" height="84" rx="8" fill="@azul" {SC}/>' + txt(0, 18, t, 50, '@papel'))
svg('cen_topo', '<rect width="1280" height="720" fill="@parede"/><path d="M0 400 H1280 V720 H0 Z" fill="@paredes"/><path d="M0 400 H1280" stroke="@carpetes" stroke-opacity=".5" stroke-width="7"/>'
    f'<rect x="145" y="272" width="250" height="112" fill="@papel" fill-opacity=".7"/><circle cx="270" cy="262" r="7" fill="@cinzae"/>' + placa_andar(118, 150, '3º ANDAR', .8)
    + f'<path d="M1280 640 H330{degraus(330, 640, -45, 640+168, 6)} V900 H1280 Z" fill="@carpete" {SC}/><path d="M1280 656 H340" stroke="@carpetes" stroke-width="8"/>', titulo='O alto da escada')
XE, XD, Y0, DY = -600, 600, -1000, 540; YS = [Y0 + i*DY for i in range(4)]; BX = 1080
def lance(x0, y0, x1, y1):
    n = 18; d = 1 if x1 > x0 else -1
    pos = ''.join(f'<path d="M{x0+(x1-x0)*u:.0f} {y0+(y1-y0)*u:.0f} v-190" stroke="@cinzae" stroke-width="9"/>' for u in (.06, .28, .5, .72, .94))
    return pos + f'<path d="M{x0} {y0-190} L{x1} {y1-190}" stroke="@cinzae" stroke-width="26" stroke-linecap="round"/><path d="M{x0} {y0-190} L{x1} {y1-190}" stroke="@madeira" stroke-width="13" stroke-linecap="round"/>' + f'<path d="M{x0-d*8} {y0} L{x0} {y0}{degraus(x0, y0, x1, y1, n)} V{y1+58} L{x0-d*8} {y0+88} Z" fill="@cinzac" {SC}/><path d="M{x0} {y0+66} L{x1} {y1+38}" stroke="@cinza" stroke-width="16"/>'
def patamar(x0, x1, y): return f'<rect x="{min(x0, x1)}" y="{y}" width="{abs(x1-x0)}" height="58" fill="@cinzac" {SC}/><path d="M{min(x0, x1)+10} {y+42} h{abs(x1-x0)-20}" stroke="@cinza" stroke-width="14"/>'
def janela(x, y): return f'<g {SC}><rect x="{x-90}" y="{y-80}" width="180" height="150" fill="@azulc"/><path d="M{x-88} {y+40} Q{x-30} {y-10} {x+88} {y+34} V{y+66} H{x-88} Z" fill="@verde"/><path d="M{x} {y-80} V{y+70} M{x-104} {y+72} H{x+104}" stroke-width="10"/></g>'
def proibido(x, y, ls): return g(f'translate({x} {y})', f'<rect x="-150" y="-74" width="300" height="148" rx="10" fill="@amarelo" {SC}/>' + ''.join(txt(0, -10+i*56, l, 54) for i, l in enumerate(ls)))
muro = f'<rect x="{-BX}" y="-1700" width="{2*BX}" height="2322" fill="@parede"/>' + ''.join(f'<rect x="{x}" y="-1700" width="120" height="2322" fill="@paredes" fill-opacity=".45"/>' for x in range(-BX, BX, 240)) + ''.join(f'<path d="M{-BX} {y+29} H{BX}" stroke="@paredes" stroke-width="22"/>' for y in YS[:3])
svg('cen_predio', '<rect x="-2300" y="-1700" width="4600" height="3400" fill="@azulc"/><path d="M-2300 520 L-1960 470 Q-1600 330 -1080 440 V640 H-2300 Z" fill="@paredes"/><g fill="@branco" fill-opacity=".8"><ellipse cx="-1500" cy="180" rx="100" ry="26"/><ellipse cx="-1460" cy="160" rx="54" ry="28"/></g>' + muro
    + f'<path d="M{BX} -1720 V640 M{-BX} -1720 V200" stroke="@cinzae" stroke-width="40"/><path d="M{-BX-20} 200 h40" stroke="@cinzae" stroke-width="14"/>'
    + janela(-250, -1130) + janela(840, -90) + proibido(330, -560, ('PROIBIDO', 'ESQUIAR')) + proibido(-300, -30, ('PISO', 'MOLHADO')) + placa_andar(880, -1255, '3º ANDAR', 1.2) + placa_andar(-880, -850, '2º ANDAR', 1.2) + placa_andar(880, -330, '1º ANDAR', 1.2) + placa_andar(-880, 170, 'SAÍDA', 1.2)
    + lance(XD, YS[0], XE, YS[1]) + lance(XE, YS[1], XD, YS[2]) + lance(XD, YS[2], XE, YS[3]) + patamar(XD, BX-20, YS[0]) + patamar(-BX+20, XE, YS[1]) + patamar(XD, BX-20, YS[2])
    + f'<path d="M-2300 {YS[3]} H2300 V1700 H-2300 Z" fill="@cinzac"/><path d="M-2300 {YS[3]} H2300 M-2300 {YS[3]+56} H2300" stroke="@cinza" stroke-width="10"/>', '-2300 -1700 4600 3400', 'O predio em corte: tres andares de escada')
def rodo(x): return f'<path d="M{x} 0 V-300" stroke="@linha" stroke-width="22" stroke-linecap="round"/><path d="M{x} 0 V-300" stroke="@madeira" stroke-width="9" stroke-linecap="round"/><path d="M{x-34} -8 H{x+34}" stroke="@linha" stroke-width="22" stroke-linecap="round"/><path d="M{x-32} -8 H{x+32}" stroke="@cinza" stroke-width="8" stroke-linecap="round"/>'
def gate(c): return rodo(-52) + rodo(52) + f'<path d="M-52 -292 H52 V-172 Q26 -160 0 -172 T-52 -170 Z" fill="{c}" {S}/><path d="M-34 -262 H34 M-34 -234 H34" stroke="@papel" stroke-width="8" stroke-linecap="round"/>'
P['gate_m'], P['gate_a'] = gate('@magenta'), gate('@azul')
P['medalha'] = f'<path d="M-50 -170 L-8 -40 M50 -170 L8 -40" stroke="@linha" stroke-width="34"/><path d="M-50 -170 L-8 -40 M50 -170 L8 -40" stroke="@azul" stroke-width="18"/><g stroke="@linha">{OURO}</g>'
for i in range(3): P[f'neve{i}'] = f'<path d="M-26 -18 L22 -24 L28 16 L-20 22 Z" transform="rotate({i*40})" fill="@papel" stroke="@linha" stroke-width="6" stroke-linejoin="round"/><path d="M-12 -4 L14 -8 M-10 8 L10 5" transform="rotate({i*40})" stroke="@cinza" stroke-width="5"/>'
P['placar'] = f'<rect x="-330" y="-66" width="660" height="132" rx="14" fill="@noite" {S}/><path d="M-310 -46 H310" stroke="@papel" stroke-opacity=".3" stroke-width="6" stroke-linecap="round"/>' + txt(0, -4, 'SLALOM GIGANTE DE ESCADA', cabe('SLALOM GIGANTE DE ESCADA', 48, 600), '@papel')
for i in range(14): P[f'tempo{i}'] = txt(0, 50, f'00:{i*.41+.2:05.2f}'.replace('.', ','), 50, '@amarelo')
P['ouro'] = f'<rect x="-330" y="-86" width="660" height="172" rx="14" fill="@noite" {S}/>' + txt(0, -26, 'SLALOM GIGANTE DE ESCADA:', cabe('SLALOM GIGANTE DE ESCADA:', 48, 600), '@papel') + txt(0, 66, 'OURO.', 100, '@amarelo')

# ---------------------------------------------------------------- H: Minas e uma venda, e fecha
AW2 = f'<g {SC}>' + ''.join(f'<path d="M{190+i*90} 110 L{160+i*96} 196 Q{208+i*96} 236 {256+i*96} 196 L{280+i*90} 110 Z" fill="{("@verdee", "@papel")[i % 2]}"/>' for i in range(10)) + '</g>'
svg('cen_minas', '<rect width="1280" height="720" fill="@azulc"/><path d="M200 420 Q330 210 520 380 Q660 190 830 370 Q980 240 1120 400 V620 H200 Z" fill="@verde"/><path d="M200 470 Q420 350 640 450 T1120 420 V620 H200 Z" fill="@paredes"/><circle cx="940" cy="270" r="44" fill="@laranja"/>', titulo='Minas, por dentro da venda')
P['fachada'] = g('translate(-640 -360)', f'<path d="M0 0 H1280 V720 H0 Z M210 170 V560 H1070 V170 Z" fill-rule="evenodd" fill="@creme"/><path d="M210 170 V560 H1070 V170 Z" fill="none" {SC}/>{AW2}<path d="M160 556 H1120 V604 H160 Z" fill="@madeira" {SC}/><path d="M184 604 H1096 V730 H184 Z" fill="@madeiras" {SC}/>') + txt(0, 324, 'MINAS', 84, '@papel')
fr = ''.join(f'<path d="M-426 {y} H426" stroke="@cinza" stroke-width="7"/>' for y in range(-350, 0, 38))
P['porta_rolo'] = f'<rect x="-430" y="-384" width="860" height="384" fill="@cinzac" {SC}/>{fr}<path d="M-430 -14 H430" stroke="@cinzae" stroke-width="20"/>'
P['fechado'] = f'<path d="M-150 -90 L0 -150 L150 -90" fill="none" stroke="@linha" stroke-width="7"/><rect x="-250" y="-94" width="500" height="180" rx="12" fill="@papel" {S}/>' + txt(0, -8, 'FECHADO', 92, '@vinho') + txt(0, 56, 'até a vaca voltar', 50)
P['prato'] = f'<ellipse rx="110" ry="17" fill="@branco" {S}/>'
P['queijo'] = f'<path d="M-96 -6 V-70 Q0 -104 96 -70 V-6 Q0 26 -96 -6 Z" fill="@papel" {S}/><path d="M-96 -70 Q0 -36 96 -70 Q0 -104 -96 -70 Z" fill="@branco" {S}/><path d="M0 -52 L70 -58 M0 -52 L-4 8" stroke="@linha" stroke-width="6" stroke-linecap="round"/>'
P['pao'] = f'<path d="M-46 0 C-54 -50 -26 -62 0 -62 C28 -62 54 -48 46 0 Q0 14 -46 0 Z" fill="@amarelo" {S}/><path d="M-22 -40 q10 -8 20 -6 M12 -30 q8 0 14 6" stroke="@madeira" stroke-width="7" stroke-linecap="round" fill="none"/>'
P['ploc'] = ''.join(f'<path d="M{52*math.cos(a):.0f} {52*math.sin(a):.0f} L{88*math.cos(a):.0f} {88*math.sin(a):.0f}" stroke="@linha" stroke-width="10" stroke-linecap="round"/>' for a in (i*math.pi/4 for i in range(8)))

# ---------------------------------------------------------------- I: o calco do mundo
P['calco'] = f'<path d="M-170 -10 V-104 Q0 -150 170 -104 V-10 Q0 36 -170 -10 Z" fill="@papel" {S}/><path d="M-170 -104 Q0 -56 170 -104 Q0 -150 -170 -104 Z" fill="@branco" {S}/>' + txt(0, -8, 'MINAS', 70, '@verdee')
P['prateleira'] = f'<rect x="-700" y="0" width="1400" height="46" fill="@madeira" {S}/><rect x="-700" y="46" width="1400" height="200" fill="@madeiras"/>'

# ---------------------------------------------------------------- J: o pasto
cerca = ''.join(f'<path d="M{x} 330 V470" stroke="@cinzae" stroke-width="30" stroke-linecap="round"/><path d="M{x} 330 V470" stroke="@madeira" stroke-width="16" stroke-linecap="round"/>' for x in range(60, 1280, 230))
svg('cen_pasto', '<rect width="1280" height="720" fill="@azulc"/><g fill="@branco" fill-opacity=".8"><ellipse cx="640" cy="190" rx="100" ry="24"/><ellipse cx="600" cy="172" rx="54" ry="26"/></g><path d="M0 330 Q300 230 640 310 T1280 270 V480 H0 Z" fill="@parede"/><path d="M-10 366 H1290 M-10 426 H1290" stroke="@cinzae" stroke-width="28"/><path d="M-10 366 H1290 M-10 426 H1290" stroke="@madeira" stroke-width="14"/>' + cerca + '<path d="M0 470 Q400 430 800 462 T1280 450 V720 H0 Z" fill="@paredes"/>'
    + ''.join(f'<path d="M{x} {y} l-8 -24 M{x} {y} l2 -30 M{x} {y} l12 -22" stroke="@verde" stroke-width="7" stroke-linecap="round"/>' for x, y in ((90, 560), (620, 540), (1190, 600), (700, 690), (500, 600), (1010, 520))), titulo='O pasto')
P['balde'] = f'<path d="M-74 -118 L74 -118 L56 0 H-56 Z" fill="@cinzac" {S}/><path d="M26 -112 L68 -112 L52 -6 H18 Z" fill="@cinza"/><ellipse cy="-118" rx="74" ry="17" fill="@cinzae" {S}/><path d="M-66 -66 H66" stroke="@cinzae" stroke-width="7"/>'
P['alca'] = f'<path d="M-72 0 C-66 -92 66 -92 72 0" fill="none" stroke="@linha" stroke-width="17" stroke-linecap="round"/><path d="M-72 0 C-66 -92 66 -92 72 0" fill="none" stroke="@cinza" stroke-width="6" stroke-linecap="round"/>'
P['ge_sino'] = f'<path d="M-104 -26 Q0 40 104 -26" fill="none" stroke="@linha" stroke-width="34" stroke-linecap="round"/><path d="M-104 -26 Q0 40 104 -26" fill="none" stroke="@magenta" stroke-width="19" stroke-linecap="round"/>' + f'<g {S}><path d="M-30 26 C-30 2 30 2 30 26 L46 92 H-46 Z" fill="@amarelo"/><circle cy="104" r="14" fill="@madeiras"/></g>'

# ---------------------------------------------------------------- folha unica das pecas, em grade
o = ''; col = 8; cel = 1000
for i, (k, d) in enumerate(P.items()): o += f'<g transform="translate({cel*(i % col)+cel//2} {cel*(i//col)+cel//2})"><g id="{k}">{d}</g></g>\n'
svg('extras', '\n' + o, f'0 0 {cel*col} {cel*((len(P)-1)//col+1)}', 'Pecas novas do final 10. Cada grupo com id e uma peca, com o pivo na propria origem')

# ---------------------------------------------------------------- a foto, limpa (foto_ruim.py suja)
foto = '[[usar cenario/ala.svg | translate(0 0) | sem quadro ar]]' + g('translate(190 -4) scale(.84)', MIM) + g('translate(740 622) scale(1.1)', P['balde'] + '<ellipse cy="-118" rx="66" ry="13" fill="@branco"/>') + '<path d="M722 542 V594 M754 542 V594" stroke="@branco" stroke-width="10" stroke-linecap="round"/>'
svg('foto1', foto, titulo='A foto, limpa: a producao')
