#!/usr/bin/env python3
"""Desenha as pecas novas do final 8 em SVG (pecas/*.svg). Cores so da paleta. Rode por refaz.sh.
extras.svg: cada grupo com id e uma peca, com o pivo na propria origem. Personagens e o resto vem de arte/personagens e de final-07/pecas."""
import math, os, random, sys
from PIL import ImageFont
AQUI = os.path.dirname(os.path.abspath(__file__)); ARTE = os.path.dirname(os.path.dirname(AQUI)); os.chdir(AQUI)
sys.path.insert(0, ARTE + '/ferramentas')
from monta_svg import comp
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
P['vazio'] = '<rect x="-1" y="-1" width="2" height="2" fill="@linha" fill-opacity=".01"/>'
leg('leg_chuveiro', 'O PRÉDIO NÃO TEM CHUVEIRO.'); leg('leg_40', 'ENCAMINHADA 40 VEZES'); leg('leg_senha', 'ERA A SENHA DA PADARIA. O PÃO ESTÁ PRONTO.', 50); leg('leg_filmando', 'ESTAVA TODO MUNDO FILMANDO.', 44); leg('leg_objetivo', '“ENFIM ALGUÉM OBJETIVO.”', 58, '@amarelo')
def balao(ls, tam, w, h, rabo): return f'<path d="{rabo}" fill="@papel" {S}/><rect x="{-w/2}" y="{-h/2}" width="{w}" height="{h}" rx="{min(h/2, 46)}" fill="@papel" {S}/><path d="{rabo}" fill="@papel"/>' + ''.join(txt(0, (i - (len(ls)-1)/2)*tam*1.06 + tam*.35, l, tam) for i, l in enumerate(ls))
P['bal_chuveiro'] = balao(('DESLIGA O', 'CHUVEIRO!'), 66, 370, 176, 'M-10 70 L30 142 L70 66 Z')
P['bal_guerra'] = balao(('É GUERRA!',), 74, 390, 130, 'M60 50 L120 122 L130 46 Z')
P['bal_67'] = balao(('67!',), 84, 210, 124, 'M50 40 L132 74 L84 6 Z'); P['bal_67b'] = balao(('67?',), 84, 210, 124, 'M50 40 L132 74 L84 6 Z')
def radio(t, tam, w):     # fala de radio: canto reto e raio no lugar do rabo
    return f'<path d="M-60 50 L-96 104 L-70 100 L-112 160 L-22 90 L-48 92 L-4 50 Z" fill="@papel" {S}/><rect x="{-w/2}" y="-62" width="{w}" height="124" rx="10" fill="@papel" {S}/><path d="M-60 50 L-4 50 L-10 58 H-62 Z" fill="@papel"/>' + txt(0, tam*.35, t, tam)
P['rad_branco'] = radio('CONTINUA BRANCO.', 66, 610); P['rad_senha'] = radio('QUE SENHA QUE TÁ?', 66, 630)

# ---------------------------------------------------------------- A: o e-mail que queima
svg('cen_email', f'<rect width="1280" height="720" fill="@carpete"/><path d="M0 660 H1280 V720 H0 Z" fill="@carpetes"/><rect x="50" y="36" width="1180" height="604" rx="22" fill="@papel" {S}/><path d="M54 122 V58 Q54 40 72 40 H1208 Q1226 40 1226 58 V122 Z" fill="@creme"/><path d="M50 122 H1230" stroke="@linha" stroke-width="7"/>'
    + ''.join(f'<circle cx="{92+i*40}" cy="81" r="14" fill="{c}" stroke="@linha" stroke-width="5"/>' for i, c in enumerate(('@laranja', '@amarelo', '@verde', '@azul', '@roxo')))
    + f'<text x="310" y="98" {F} font-size="46" fill="@linha">Segue em anexo</text>', titulo='O e-mail')
LINHAS = (('Prezado', 'doutor', 'Geraldão,', 'segue'), ('em', 'anexo', 'o', 'relatório', 'dos', 'trem,'), ('conforme', 'o', 'senhor', 'pediu.'), ('Aguardo', 'o', 'seu', 'ok.'))
PAL = []      # (peca, x, y) de cada palavra; monta.py usa a mesma conta
for l, ls in enumerate(LINHAS):
    x = 96
    for i, t in enumerate(ls):
        w = larg(t, 72); k = f'pal{l}{i}'; PAL.append((k, x + w/2, 226 + l*112)); x += w + 24
        if (l, i) != (0, 0): P[k] = txt(0, 0, t, 72)
for i, t in enumerate('Prezado'): P[f'let{i}'] = txt(0, 0, t, 72)
def relogio(t): w = 190; return f'<rect x="{-w/2}" y="-36" width="{w}" height="72" rx="10" fill="@linha"/>' + txt(0, 19, t, 54, '@amarelo')
P['h1758'] = relogio('17h58'); P['h1759'] = relogio('17h59'); P['h1800'] = relogio('18h00')
P['cinzas'] = '<path d="M-34 0 Q-20 -14 0 -9 Q20 -16 34 0 Z" fill="@cinzae"/>'
P['preto'] = '<rect x="-660" y="-380" width="1320" height="760" fill="@linha"/>'; P['fio_luz'] = '<rect x="-640" y="-5" width="1280" height="10" rx="5" fill="@papel"/>'

# ---------------------------------------------------------------- B: no escuro
P['escuro'] = '<rect x="-660" y="-380" width="1320" height="760" fill="@noite" fill-opacity=".93"/>'
P['claridade'] = ''.join(f'<circle r="{r}" fill="@laranja" fill-opacity=".045"/>' for r in range(90, 271, 20))
def par(d, r): return f'<g stroke="@linha" stroke-width="7"><circle cx="{-d}" r="{r}" fill="@branco"/><circle cx="{d}" r="{r}" fill="@branco"/></g>'
P['olho_g'] = par(44, 36); P['olho_t'] = par(38, 32); P['olho_m'] = par(54, 40)
def pup(d, r): return f'<circle cx="{-d}" r="{r}" fill="@linha"/><circle cx="{d}" r="{r}" fill="@linha"/>'
P['pup_g'] = pup(44, 11); P['pup_t'] = pup(38, 11); P['pup_m'] = pup(54, 20)
P['pagina'] = f'<path d="M-76 -100 H76 V100 H-76 Z" fill="@branco" {S}/>'

# ---------------------------------------------------------------- C: plantao. O papel em branco, interditado
def fita(y, a): return f'<g transform="rotate({a})"><path d="M-430 {y} H430 V{y+46} H-430 Z" fill="@amarelo" stroke="@linha" stroke-width="7"/><text x="-400" y="{y+36}" {F} font-size="35" fill="@linha">NÃO MEXE, SÔ   ·   NÃO MEXE, SÔ   ·   NÃO MEXE, SÔ</text></g>'
svg('cena_papel', '<defs><clipPath id="cc"><rect x="-380" y="-250" width="760" height="500"/></clipPath></defs><rect x="-380" y="-250" width="760" height="500" fill="@carpetes" stroke="@papel" stroke-width="16"/><g clip-path="url(#cc)"><path d="M-380 90 H380 V250 H-380 Z" fill="@noite"/><path d="M-120 -260 H120 L330 190 H-330 Z" fill="@papel" fill-opacity=".16"/><ellipse cy="172" rx="290" ry="40" fill="@papel" fill-opacity=".2"/>'
    f'<g transform="rotate(4)"><path d="M-128 -166 H128 V178 H-128 Z" fill="@branco" {S}/><path d="M-154 -192 H154 V204 H-154 Z" fill="none" stroke="@papel" stroke-width="10" stroke-dasharray="40 14 24 12" stroke-linecap="round"/></g>'
    + f'<g {S}><path d="M250 176 L284 92 L318 176 Z M-318 176 L-284 92 L-250 176 Z" fill="@amarelo"/></g>' + txt(284, 166, '1', 42) + txt(-284, 166, '2', 42) + fita(196, -4) + '</g>', '-400 -270 800 540', 'A pagina em branco')
s = open(ARTE + '/cenario/tarja_plantao.svg').read(); TIT = 'E-MAIL EM BRANCO: O QUE ELE QUER DIZER?'; assert 'QUEM MATOU A IMPRESSORA?' in s
open('pecas/tarja_branco.svg', 'w').write(s.replace('font-size="76"', f'font-size="{min(76, 1190/larg(TIT, 1)):.0f}"').replace('QUEM MATOU A IMPRESSORA?', TIT).replace('TODOS SÃO SUSPEITOS. O TONER ESTÁ FORAGIDO.', 'ESPECIALISTAS JÁ LERAM DUAS VEZES.'))

# ---------------------------------------------------------------- E: a pagina na cara do chefe
def dedos(k): return ''.join(f'<rect x="{k*470-46}" y="{-330+i*46}" width="92" height="46" rx="23" fill="@clara" {S}/>' for i in range(4))
P['paginona'] = f'<path d="M-470 -400 H470 V420 H-470 Z" fill="@branco" {S}/>' + dedos(-1) + dedos(1)

# ---------------------------------------------------------------- F: a sala de crise. General de pijama nao: so quepe grande demais
def maq(x): return f'<g transform="translate({x} 0)"><rect x="0" y="120" width="170" height="430" rx="10" fill="@cinza" {SC}/><rect x="22" y="146" width="126" height="96" rx="6" fill="@noite" {SC}/><rect x="62" y="158" width="46" height="70" fill="@branco"/>' + ''.join(f'<circle cx="{40+(i%4)*30}" cy="{282+(i//4)*34}" r="9" fill="{("@verde", "@amarelo", "@azul", "@laranja")[(i*3+x//100)%4]}"/>' for i in range(12)) + '<path d="M26 408 H144 M26 440 H144 M26 472 H144 M26 504 H144" stroke="@cinzae" stroke-width="8"/></g>'
svg('cen_crise', '<rect width="1280" height="720" fill="@carpetes"/><path d="M0 540 H1280 V720 H0 Z" fill="@noite"/>' + maq(20) + maq(204) + maq(1090)
    + f'<rect x="400" y="60" width="560" height="380" rx="16" fill="@cinzae" {S}/><rect x="426" y="86" width="508" height="328" fill="@noite"/><path d="M600 110 H760 V310 H600 Z" fill="@branco"/>' + txt(680, 392, '100% BRANCO', 78, '@amarelo')
    + ''.join(f'<path d="{d}" fill="none" stroke="@verde" stroke-width="9"/>' for d in ('M580 150 V94 H636', 'M724 94 H780 V150', 'M580 270 V326 H636', 'M724 326 H780 V270')), titulo='Supercomputadores olhando para nada')
P['mesa'] = f'<path d="M-700 0 H700 V56 H-700 Z" fill="@madeira" {S}/><path d="M-680 56 H680 V260 H-680 Z" fill="@madeiras" {S}/>'
P['varre'] = '<path d="M-84 0 H84" stroke="@verde" stroke-width="10" stroke-linecap="round"/>'
P['gn_corpo'] = (f'<path d="M-170 40 C-180 -90 -120 -150 -60 -160 H60 C120 -150 180 -90 170 40 Z" fill="@roxo" {S}/><path d="M-40 -160 L0 -100 L40 -160 Z" fill="@papel" {S}/><path d="M0 -100 V40" {S}/>'
    f'<path d="M-176 -96 Q-140 -160 -84 -156 L-96 -116 Z M176 -96 Q140 -160 84 -156 L96 -116 Z" fill="@amarelo" {S}/>' + ''.join(f'<g transform="translate({48+(i%3)*36} {-66+(i//3)*48})"><path d="M-10 -20 H10 V0 H-10 Z" fill="{("@magenta", "@azul", "@verde")[i%3]}" stroke="@linha" stroke-width="5"/><path d="M-17 14 C-19 -4 19 -4 17 14 Z" fill="@madeira" stroke="@linha" stroke-width="5"/></g>' for i in range(6)))
P['gn_cab'] = (f'<path d="M-84 -150 C-92 -50 -96 10 -58 36 Q0 62 58 36 C96 10 92 -50 84 -150 Z" fill="@clara" {S}/><path d="M30 -140 C70 -90 70 0 24 46 Q84 40 88 -40 L84 -140 Z" fill="@claras" fill-opacity=".6"/><path d="M-20 -84 C-40 -46 -34 -30 0 -30 C34 -30 40 -46 20 -84" fill="@claras" stroke="@linha" stroke-width="7"/>'
    f'<path d="M-130 -124 Q0 -70 130 -124 L112 -160 H-112 Z" fill="@linha" {S}/><path d="M-116 -150 C-190 -230 -150 -290 0 -290 C150 -290 190 -230 116 -150 Q0 -184 -116 -150 Z" fill="@roxo" {S}/><path d="M-116 -150 Q0 -184 116 -150 L112 -120 Q0 -154 -112 -120 Z" fill="@amarelo" {S}/>' + g('translate(0 -218) scale(1.1)', f'<path d="M-40 18 C-44 -26 44 -26 40 18 Z" fill="@madeira" {S}/><path d="M-16 -4 l8 -10 M6 -8 l8 -8" stroke="@papel" stroke-width="7" stroke-linecap="round"/>'))
P['gn_boca'] = f'<path d="M-36 -8 Q0 -20 36 -8 Q40 30 0 32 Q-40 30 -36 -8 Z" fill="@vinho" {S}/><path d="M-28 -4 Q0 -14 28 -4 L26 6 H-26 Z" fill="@papel"/>'
P['gn_boca_f'] = f'<path d="M-34 10 Q0 -10 34 10" fill="none" {S}/>'; P['gn_boca_o'] = f'<ellipse rx="17" ry="20" fill="@vinho" {S}/>'
P['gn_braco'] = tubo('M0 0 C-40 30 -60 60 -62 104', 46, '@roxo') + f'<rect x="-98" y="92" width="74" height="62" rx="26" fill="@clara" {S}/><path d="M-76 130 v20 M-58 130 v22" stroke="@linha" stroke-width="6" stroke-linecap="round"/>'

# ---------------------------------------------------------------- G e J: a Lua
P['lua'] = f'<circle r="330" fill="@cinzac" {S}/>' + ''.join(f'<circle cx="{x}" cy="{y}" r="{r}" fill="@cinza"/>' for x, y, r in ((-120, -210, 40), (60, -240, 26), (170, -150, 52), (-10, -120, 34), (-230, -80, 30)))
P['nave'] = (f'<path d="M-60 -150 V-206" {S}/><circle cx="-60" cy="-216" r="15" fill="@amarelo" {S}/><path d="M-196 120 C-196 0 -110 -150 0 -150 C110 -150 196 0 196 120 Z" fill="@papel" {S}/><path d="M120 -86 C170 -30 196 50 196 120 H110 C120 40 130 -30 120 -86 Z" fill="@linha" fill-opacity=".16"/><path d="M-212 120 H212 L180 168 H-180 Z" fill="@laranja" {S}/><circle r="112" cy="0" fill="@noite" {S}/>')
P['astro'] = f'<circle cy="4" r="84" fill="@papel" {S}/><rect x="-62" y="-44" width="124" height="88" rx="40" fill="@azulc" {S}/><circle cx="-24" cy="-2" r="20" fill="@branco" stroke="@linha" stroke-width="6"/><circle cx="24" cy="-2" r="20" fill="@branco" stroke="@linha" stroke-width="6"/>'
P['astro_pup'] = '<circle cx="-24" r="8" fill="@linha"/><circle cx="24" r="8" fill="@linha"/>'
P['luneta'] = f'<g transform="rotate(-8)"><path d="M-10 -22 H92 V22 H-10 Z" fill="@cinzae" {S}/><path d="M92 -34 H178 V34 H92 Z" fill="@azul" {S}/></g><circle cx="30" cy="30" r="26" fill="@papel" {S}/>'
def senha(t, w=250, h=150, tam=100, topo='SENHA'): return f'<path d="M{-w/2} {-h/2} H{w/2} V{h/2} L{w/2-w/12} {h/2-12} ' + ' '.join(f'L{w/2-w/12*i} {h/2-(12 if i%2 else 0)}' for i in range(2, 12)) + f' L{-w/2} {h/2} Z" fill="@papel" {S}/>' + txt(0, -h/2+38, topo, 32, '@vinho') + txt(0, h/2-26, t, tam)
P['ticket_lua'] = senha('8.000.000.012', 390, 140, 50) + f'<circle cx="-196" cy="40" r="27" fill="@papel" {S}/>'
P['ticket_67'] = senha('67'); P['ticket_68'] = senha('68', 170, 132, 88)
def luvas(w): return ''.join(f'<circle cx="{k*w}" cy="6" r="30" fill="@papel" {S}/>' for k in (-1, 1))
P['globo_folha'] = f'<path d="M-130 -84 H130 V96 H-130 Z" fill="@branco" {S}/>' + luvas(134)
P['globo_senha'] = senha('67', 230, 150, 104) + luvas(118)
P['globo_boca'] = f'<path d="M-30 6 Q0 -14 30 6" fill="none" stroke="@linha" stroke-width="12" stroke-linecap="round"/>'
P['globo_o'] = '<ellipse rx="20" ry="22" fill="@vinho" stroke="@linha" stroke-width="9"/>'

# ---------------------------------------------------------------- H: a folha e o verso dela
P['folha_frente'] = f'<path d="M-250 -190 H250 V190 H-250 Z" fill="@branco" {S}/>'
P['folha_verso'] = f'<path d="M-250 -190 H250 V190 H-250 Z" fill="@papel" {S}/><path d="M-226 -166 H226 V166 H-226 Z" fill="none" stroke="@vinho" stroke-width="6" stroke-dasharray="18 12"/>' + txt(0, -112, 'PADARIA DA DONA FIOTA · SENHA', cabe('PADARIA DA DONA FIOTA · SENHA', 48, 410), '@vinho') + txt(0, 136, '67', 290)
P['cafe'] = f'<path d="M-96 0 H96 L80 20 H-80 Z" fill="@cinza" {S}/>' + ''.join(f'<path d="M{x-24} -54 H{x+24} L{x+18} -4 H{x-18} Z" fill="@papel" {S}/><path d="M{x-20} -46 H{x+20}" stroke="@escuras" stroke-width="10"/>' for x in (-46, 30))
CORK = (('@escuras', '@linha', '@amarelo'), ('@clara', '@laranja', '@azul'), ('@media', '@escuras', '@magenta'), ('@claras', '@madeiras', '@verde'))
def crianca(i, b):
    p, c, r = CORK[i]; cab_ = ('<path d="M-82 -84 C-90 -170 90 -170 82 -84 C60 -112 -60 -112 -82 -84 Z" fill="%s" %s/><circle cx="-78" cy="-138" r="32" fill="%s" %s/><circle cx="78" cy="-138" r="32" fill="%s" %s/>' % (c, S, c, S, c, S) if i % 2 == 0 else f'<path d="M-86 -80 C-100 -176 -30 -150 -20 -186 C20 -150 100 -176 86 -80 C40 -124 -50 -116 -86 -80 Z" fill="{c}" {S}/>')
    boca = f'<path d="M-40 -42 Q0 -30 40 -42 Q36 {8 if b else -10} 0 {10 if b else -8} Q-36 {8 if b else -10} -40 -42 Z" fill="@vinho" {S}/><path d="M-30 -36 Q0 -26 30 -36 L26 -26 H-26 Z" fill="@papel"/>'
    return f'<path d="M-90 120 C-96 40 -50 20 0 20 C50 20 96 40 90 120 Z" fill="{r}" {S}/><ellipse cy="-54" rx="84" ry="80" fill="{p}" {S}/>{cab_}<path d="M-54 -62 Q-34 -92 -14 -62 M14 -62 Q34 -92 54 -62" fill="none" {S}/>' + boca
for i in range(4): P[f'cri{i}a'] = crianca(i, 0); P[f'cri{i}b'] = crianca(i, 1)

# ---------------------------------------------------------------- I: a padaria, o painel e oito bilhoes de costas
AW = ''.join(f'<path d="M{590+i*60} 40 L{562+i*66} 112 Q{595+i*66} 146 {628+i*66} 112 L{650+i*60} 40 Z" fill="{("@vinho", "@papel")[i % 2]}"/>' for i in range(10))
def paozim(x, y, e=1): return f'<path transform="translate({x} {y}) scale({e})" d="M-50 0 C-54 -44 54 -44 50 0 Z" fill="@madeira" stroke="@cinzae" stroke-width="6"/>'
svg('cen_fila', f'<rect width="1280" height="720" fill="@creme"/><g {SC}><rect x="580" y="60" width="640" height="420" fill="@carpetes"/><path d="M592 206 H1210" stroke="@cinzae" stroke-width="12"/>' + ''.join(paozim(x, 198, .8) for x in (650, 730, 1070, 1150)) + f'{AW}</g><path d="M0 560 H1280 V720 H0 Z" fill="@cinzac"/>'
    f'<path d="M150 0 V60 M430 0 V60" stroke="@cinzae" stroke-width="14"/>', titulo='A padaria, com o painel')
P['painel'] = f'<rect x="-216" y="-140" width="432" height="280" rx="18" fill="@noite" {S}/>' + txt(0, -84, 'SENHA', 54, '@papel') + '<path d="M-190 -64 H190" stroke="@cinzae" stroke-width="6"/>'
for k in (66, 67, 68): P[f'num{k}'] = txt(0, 112, str(k), 220, '@amarelo'); P[f'tela{k}'] = f'<rect x="-46" y="-82" width="92" height="164" rx="6" fill="@noite"/><rect x="-40" y="-56" width="80" height="78" rx="6" fill="@linha"/>' + txt(0, 5, str(k), 68, '@amarelo') + '<circle cx="-26" cy="56" r="10" fill="@perigo"/><path d="M-6 56 H34" stroke="@papel" stroke-width="8" stroke-linecap="round"/>'
PELE = ('@media', '@clara', '@escura', '@claras', '@escuras', '@clara', '@medias', '@clara', '@escura', '@media')
CAB = ('@linha', '@laranja', '@linha', '@madeiras', '@cinzac', '@vaca', '@linha', '@amarelo', '@escuras', '@cinzae')
ROUPA = ('@magenta', '@azul', '@amarelo', '@verde', '@roxo', '@laranja', '@azulc', '@vinho', '@papel', '@verdee')
def braco(i): return tubo('M0 330 L0 40', 40, ROUPA[i]) + f'<rect x="-34" y="4" width="68" height="60" rx="24" fill="{PELE[i]}" {S}/><rect x="-58" y="-184" width="116" height="194" rx="16" fill="@cinzae" {S}/><path d="M-46 -8 h34 M46 -8 h-34" stroke="{PELE[i]}" stroke-width="22" stroke-linecap="round"/>'
def topo(i, frente):      # cabelo: o mesmo desenho de costas e de frente, so muda o quanto desce
    c = CAB[i]; k = i % 5
    if frente: base = f'<path d="M-92 -70 C-104 -190 104 -190 92 -70 C70 -118 -60 -124 -92 -70 Z" fill="{c}" {S}/>'
    else: base = f'<path d="M-92 -80 C-104 -190 104 -190 92 -80 C92 -20 60 6 0 6 C-60 6 -92 -20 -92 -80 Z" fill="{c}" {S}/>'
    if k == 0: base += f'<circle cy="-172" r="40" fill="{c}" {S}/>'
    if k == 1: base += ''.join(f'<path d="M{x*88} -80 q{x*60} 20 {x*34} 88" fill="none" stroke="@linha" stroke-width="40" stroke-linecap="round"/><path d="M{x*88} -80 q{x*60} 20 {x*34} 88" fill="none" stroke="{c}" stroke-width="24" stroke-linecap="round"/>' for x in (-1, 1))
    if k == 3: base += f'<path d="M-40 -152 L-30 -196 L-4 -160 L16 -200 L36 -154 Z" fill="{c}" {S}/>'
    return base
def cabeca(i, frente):
    p = PELE[i]; d = f'<circle cx="-92" cy="-70" r="20" fill="{p}" {S}/><circle cx="92" cy="-70" r="20" fill="{p}" {S}/><path d="M-92 -80 C-92 -170 92 -170 92 -80 C92 -10 56 26 0 26 C-56 26 -92 -10 -92 -80 Z" fill="{p}" {S}/>'
    if frente: d += f'<g stroke="@linha" stroke-width="7"><circle cx="-34" cy="-72" r="27" fill="@branco"/><circle cx="34" cy="-72" r="27" fill="@branco"/></g><circle cx="-24" cy="-74" r="10" fill="@linha"/><circle cx="44" cy="-74" r="10" fill="@linha"/><ellipse cy="-14" rx="{15 + i % 3 * 3}" ry="{17 + i % 2 * 4}" fill="@vinho" {S}/>'
    return d + topo(i, frente)
for i in range(10):
    P[f'cb{i}'] = cabeca(i, 0); P[f'cf{i}'] = cabeca(i, 1); P[f'br{i}'] = braco(i)
    P[f'tr{i}'] = f'<path d="M-150 260 C-156 90 -120 50 -44 40 V-10 H44 V40 C120 50 156 90 150 260 Z" fill="{ROUPA[i]}" {S}/><path d="M-44 40 Q0 66 44 40 V0 H-44 Z" fill="{PELE[i]}" {S}/>'
P['br_g'] = braco(1).replace(ROUPA[1], '@noite'); P['br_t'] = braco(1).replace(ROUPA[1], '@azulc')
P['tr_g'] = f'<path d="M-190 260 C-196 90 -150 40 -60 30 V-10 H60 V30 C150 40 196 90 190 260 Z" fill="@noite" {S}/>'
P['cb_g'] = f'<circle cx="-112" cy="-76" r="24" fill="@clara" {S}/><circle cx="112" cy="-76" r="24" fill="@clara" {S}/><path d="M-112 -80 C-108 -190 108 -190 112 -80 C112 0 70 30 0 30 C-70 30 -112 0 -112 -80 Z" fill="@clara" {S}/><path d="M-112 -84 C-90 -60 90 -60 112 -84 C112 -20 70 0 0 0 C-70 0 -112 -20 -112 -84 Z" fill="@cinzae" {S}/><path d="M-60 -150 C-20 -210 60 -200 84 -176 q10 14 22 0" fill="none" {S}/><path d="M-50 -130 q20 -20 50 -22" stroke="@papel" stroke-width="10" fill="none" stroke-linecap="round"/>'
P['cb_t'] = f'<circle cx="-96" cy="-66" r="24" fill="@clara" {S}/><circle cx="96" cy="-66" r="24" fill="@clara" {S}/><path d="M-80 -90 C-84 0 -40 24 0 24 C40 24 84 0 80 -90 Z" fill="@linha" {S}/><path d="M-92 -80 C-100 -200 100 -200 92 -80 Q0 -56 -92 -80 Z" fill="@laranja" {S}/><path d="M-34 -76 Q0 -116 34 -76" fill="@linha" {S}/><path d="M0 -168 V-112" {S}/><circle cy="-170" r="12" fill="@laranja" {S}/>'
P['moeda25'] = f'<circle r="34" fill="@amarelo" {S}/>' + txt(0, 14, '25', 40); P['plim'] = ''.join(f'<path d="M{46*math.cos(a):.0f} {46*math.sin(a):.0f} L{78*math.cos(a):.0f} {78*math.sin(a):.0f}" stroke="@linha" stroke-width="10" stroke-linecap="round"/>' for a in (i*math.pi/4 for i in range(8)))
P['ondas'] = f'<path d="M0 -40 Q30 0 0 40 M34 -66 Q80 0 34 66" fill="none" stroke="@laranja" stroke-width="13" stroke-linecap="round"/>'

# ---------------------------------------------------------------- folha unica das pecas, em grade
if __name__ == '__main__':
    o = ''; col = 10; cel = 1000
    for i, (k, d) in enumerate(P.items()): o += f'<g transform="translate({cel*(i % col)+cel//2} {cel*(i//col)+cel//2})"><g id="{k}">{d}</g></g>\n'
    svg('extras', '\n' + o, f'0 0 {cel*col} {cel*((len(P)-1)//col+1)}', 'Pecas novas do final 8. Cada grupo com id e uma peca, com o pivo na propria origem')
    # a foto, limpa (foto_ruim.py suja): Toezim mostra a prova
    foto = '[[usar cenario/ala.svg | translate(0 0) | sem ar]]' + '[[usar personagens/toezim.svg | translate(60 -40) scale(1) | sem sombra_chao braco_D braco_E]]' + g('translate(800 430) rotate(5) scale(.56)', P['paginona'].replace('H470 V420', 'H470 V420'))
    svg('foto1', foto, titulo='A foto, limpa: a pagina em branco')
