#!/usr/bin/env python3
"""Desenha as pecas novas do final 6 em SVG (pecas/*.svg). Cores so da paleta. Rode por refaz.sh.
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
    w = larg(t, tam) + 72; P[nome] = f'<rect x="{-w/2:.0f}" y="-42" width="{w:.0f}" height="84" rx="10" fill="@linha"/>' + txt(0, 19, t, tam, cor)
for a in (('leg_dossie', '400 PÁGINAS. A MESMA FOTO EM TODAS.'), ('leg_prova', 'PROVA Nº 1 (E 2 A 400)'), ('leg_planta', 'ELE ESTÁ EM HORÁRIO DE PLANTA.'), ('leg_oxi', 'FIM DE SEMANA SEM OXIGÊNIO.'),
          ('leg_plant', 'UM PLANTONISTA.'), ('leg_bolha', 'UMA BOLHA.', 60, '@amarelo'), ('leg_fiota', 'DONA FIOTA RESPIRA.'),
          ('leg_seg', 'NA SEGUNDA, TEM UMA SAMAMBAIA NA CADEIRA DELE.', 45), ('leg_bem', 'ELA ESTÁ INDO BEM.', 60, '@amarelo')): leg(*a)

# ---------------------------------------------------------------- folhas de samambaia
def fronde(a0, a1, L, w, n=11, x=0, y=0, c1='@verde', c2='@verdee', t=12):
    """uma folha: sai de (x, y) no angulo a0 (0 = para cima, positivo = direita) e vai curvando ate a1"""
    up, dn, eixo = '', '', f'M{x:.0f} {y:.0f}'; p = L/n
    for i in range(1, n + 1):
        u = i/n; a = math.radians(a0 + (a1 - a0)*u); x += p*math.sin(a); y -= p*math.cos(a); eixo += f' L{x:.0f} {y:.0f}'
        if i < 2: continue
        l = w*(math.sin(math.pi*(.16 + .8*u))**.8); e = p*.6
        for lado in (-1, 1):
            b = a + lado*math.radians(76 - 26*u); dx, dy = math.sin(b), -math.cos(b); nx, ny = -dy*e, dx*e
            q = f'M{x:.0f} {y:.0f} Q{x+dx*l*.45+nx:.0f} {y+dy*l*.45+ny:.0f} {x+dx*l:.0f} {y+dy*l:.0f} Q{x+dx*l*.45-nx:.0f} {y+dy*l*.45-ny:.0f} {x:.0f} {y:.0f} Z '
            if lado*(1 if a1 >= a0 else -1) < 0: up += q
            else: dn += q
    return (f'<path d="{up}{dn}" fill="@linha" stroke="@linha" stroke-width="{t}" stroke-linejoin="round" stroke-linecap="round"/><path d="{dn}" fill="{c2}"/><path d="{up}" fill="{c1}" stroke="{c1}" stroke-width="2"/>'
            f'<path d="{eixo}" fill="none" stroke="@linha" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>')
P['tufo_tras'] = ''.join(fronde(a, b, L, 46, n=14, x=a*.6) for a, b, L in ((-50, -135, 290), (50, 135, 290), (-28, -100, 310), (28, 100, 310), (-10, -48, 300), (12, 44, 310)))
P['tufo_frente'] = ''.join(fronde(a, b, L, 46, x=x) for a, b, L, x in ((-60, -150, 210, -50), (60, 150, 210, 50), (-30, -120, 170, -26), (32, 122, 170, 26), (2, 14, 170, 0)))
P['juba'] = ''.join(fronde(a, b, L, 60, n=16) for a, b, L in ((-84, -150, 400), (84, 150, 400), (-62, -132, 440), (62, 132, 440), (-40, -104, 460), (40, 104, 460), (-14, -62, 430), (15, 60, 440)))
P['gola'] = ''.join(fronde(a, b, L, 58, n=11, x=x) for a, b, L, x in ((-58, -160, 300, -190), (58, 160, 300, 190), (-20, -120, 210, -230), (20, 120, 210, 230), (-50, 10, 150, -120), (50, -10, 150, 120)))
P['folha_braco'] = fronde(-70, -112, 290, 46)
P['folhinha'] = f'<path d="M0 0 V-34" {S}/><path d="M0 -30 C-10 -64 -44 -66 -52 -58 C-48 -34 -22 -24 0 -30 Z M0 -34 C6 -74 40 -84 52 -74 C50 -46 26 -30 0 -34 Z" fill="@verde" {S}/>'
# ---------------------------------------------------------------- vasos e caras de planta
P['vaso'] = f'<path d="M-118 -170 L118 -170 L92 0 L-92 0 Z" fill="@laranja" {S}/><path d="M64 -166 L114 -166 L89 -4 L44 -4 Z" fill="@linha" fill-opacity=".2"/><rect x="-138" y="-214" width="276" height="50" rx="10" fill="@laranja" {S}/><path d="M-116 -196 H40" stroke="@papel" stroke-opacity=".5" stroke-width="8" stroke-linecap="round"/>'
def olhos(px, py, lid): return (f'<g stroke="@linha" stroke-width="7"><circle cx="-38" cy="-112" r="28" fill="@branco"/><circle cx="38" cy="-112" r="28" fill="@branco"/></g><circle cx="{-38+px}" cy="{-112+py}" r="10" fill="@linha"/><circle cx="{38+px}" cy="{-112+py}" r="10" fill="@linha"/>' + lid)
P['pl_calma'] = olhos(0, 4, f'<path d="M-68 -114 C-64 -148 -12 -148 -8 -114 Z M8 -114 C12 -148 64 -148 68 -114 Z" fill="@verde" stroke="@linha" stroke-width="7" stroke-linejoin="round"/>') + f'<path d="M-22 -48 H22" {S}/>'
P['pl_lado'] = olhos(-15, 2, f'<path d="M-66 -120 C-58 -146 -18 -146 -10 -120 Z M10 -120 C18 -146 58 -146 66 -120 Z" fill="@verde" stroke="@linha" stroke-width="7" stroke-linejoin="round"/>') + f'<path d="M-26 -46 Q-4 -56 18 -44" fill="none" {S}/>'
P['pl_brava'] = olhos(0, 0, f'<path d="M-74 -148 L-14 -124 M74 -148 L14 -124" stroke="@linha" stroke-width="15" stroke-linecap="round"/>') + f'<path d="M-32 -58 Q0 -76 32 -58 Q30 -26 0 -26 Q-30 -26 -32 -58 Z" fill="@vinho" {S}/>'
P['pl_brava_b'] = olhos(0, 0, f'<path d="M-74 -148 L-14 -124 M74 -148 L14 -124" stroke="@linha" stroke-width="15" stroke-linecap="round"/>') + f'<path d="M-28 -44 Q0 -60 28 -44" fill="none" {S}/>'
P['pl_oculos'] = f'<path d="M-78 -132 H-6 Q-8 -88 -42 -88 Q-74 -88 -78 -132 Z M78 -132 H6 Q8 -88 42 -88 Q74 -88 78 -132 Z M-10 -130 H10" fill="@linha" {S}/><path d="M-62 -120 L-44 -102 M22 -120 L40 -102" stroke="@azulc" stroke-width="7" stroke-linecap="round"/><path d="M-28 -56 Q0 -30 28 -56" fill="none" {S}/>'
P['vaso_ge'] = (f'<path d="M-268 0 L268 0 L212 240 L-212 240 Z" fill="@laranja" {S}/><path d="M160 6 L262 6 L208 236 L126 236 Z" fill="@linha" fill-opacity=".2"/><rect x="-312" y="-46" width="624" height="66" rx="14" fill="@laranja" {S}/><path d="M-282 -22 H60" stroke="@papel" stroke-opacity=".5" stroke-width="10" stroke-linecap="round"/>'
    f'<rect x="-168" y="58" width="336" height="112" rx="10" fill="@papel" stroke="@linha" stroke-width="7"/>' + txt(0, 104, 'GERALDO FOLHAGEM', cabe('GERALDO FOLHAGEM', 38, 306)) + txt(0, 146, 'recepção', 36, '@verdee'))
P['terra'] = '<path d="M-300 -30 Q-200 -70 0 -62 Q200 -70 300 -30 Z" fill="@escuras" stroke="@linha" stroke-width="8" stroke-linejoin="round"/>'
P['sombra'] = '<ellipse rx="150" ry="14" fill="@linha" fill-opacity=".22"/>'
P['selo_plantao'] = f'<rect x="-150" y="-36" width="300" height="72" rx="10" fill="@noite" stroke="@linha" stroke-width="8"/>' + txt(0, 17, 'DE PLANTÃO', 50, '@amarelo')

def grupo(s, gid): i = s.index(f'<g id="{gid}"'); return s[i:len(s) - len(tira(s, gid)) + i]
G0 = open(ARTE + '/personagens/seu-geraldao.svg').read()
P['ge_busto'] = f'<defs><clipPath id="busto"><rect x="0" y="300" width="760" height="284"/></clipPath>{G0[G0.index("<clipPath id=" + chr(34) + "g_corpo"):G0.index("<clipPath id=" + chr(34) + "g_cab")]}</defs>' + g('translate(-380 -581)', f'<g clip-path="url(#busto)">{tira(grupo(G0, "corpo"), "cracha")}</g>')
# ---------------------------------------------------------------- caras do Geraldao em horario de planta
P['ge_vago'] = '<g stroke="@linha" stroke-width="7"><ellipse cx="-46" cy="0" rx="36" ry="38" fill="@branco"/><ellipse cx="42" cy="0" rx="33" ry="36" fill="@branco"/></g><circle cx="-46" cy="2" r="9" fill="@linha"/><circle cx="42" cy="2" r="9" fill="@linha"/><path d="M-82 -14 C-74 -48 -18 -48 -10 -14 Z M9 -14 C17 -46 68 -46 75 -14 Z" fill="@claras" stroke="@linha" stroke-width="7" stroke-linejoin="round"/>'
P['ge_sobr_reta'] = f'<path d="M-92 -6 Q-50 -26 -10 -8 L-10 12 Q-50 0 -92 14 Z M92 -6 Q50 -26 10 -8 L10 12 Q50 0 92 14 Z" fill="@cinzae" stroke="@linha" stroke-width="7" stroke-linejoin="round"/>'
P['ge_reta'] = f'<path d="M-32 0 H34" {S}/>'
P['ge_forca'] = '<g fill="none" stroke="@linha" stroke-width="14" stroke-linecap="round" stroke-linejoin="round"><path d="M-80 -24 L-22 4 L-78 30 M78 -24 L20 4 L76 30"/><path d="M-100 -34 l-16 -12 M-104 0 h-18 M98 -34 l16 -12 M102 0 h18" stroke-width="7"/></g>'
P['ge_dentes'] = f'<path d="M-62 -18 Q0 -34 64 -18 Q72 10 58 32 Q0 44 -56 32 Q-70 10 -62 -18 Z" fill="@papel" stroke="@linha" stroke-width="8" stroke-linejoin="round"/><path d="M-62 6 Q0 -2 66 6 M-34 -24 V34 M-2 -28 V38 M32 -24 V34" fill="none" stroke="@linha" stroke-width="5"/>'
P['ge_sorriso'] = f'<path d="M-58 -20 Q0 -8 60 -20 Q52 34 0 34 Q-50 34 -58 -20 Z" fill="@vinho" stroke="@linha" stroke-width="8" stroke-linejoin="round"/><path d="M-50 -16 Q0 -4 52 -16 L48 -2 Q0 8 -46 -2 Z" fill="@papel" stroke="@linha" stroke-width="5"/>'
P['ge_fechado'] = '<g fill="none" stroke="@linha" stroke-width="13" stroke-linecap="round"><path d="M-82 10 Q-46 -34 -10 8 M10 8 Q44 -34 78 10"/></g>'
P['bolha'] = f'<circle r="58" fill="@azulc" fill-opacity=".62" stroke="@linha" stroke-width="8"/><path d="M-36 -18 Q-28 -38 -8 -42" fill="none" stroke="@branco" stroke-width="10" stroke-linecap="round"/><text x="-10" y="20" text-anchor="middle" {F} font-size="58" fill="@linha">O</text><text x="20" y="32" text-anchor="middle" {F} font-size="32" fill="@linha">2</text>'
P['ploc'] = ''.join(f'<path d="M{62*math.cos(a):.0f} {62*math.sin(a):.0f} L{96*math.cos(a):.0f} {96*math.sin(a):.0f}" stroke="@linha" stroke-width="10" stroke-linecap="round"/>' for a in (i*math.pi/4 for i in range(8)))
faixa = ('<path d="M232 384 C250 366 270 358 292 352 C370 440 470 520 604 590 L586 644 C440 586 320 500 232 384 Z" fill="@amarelo" stroke="@linha" stroke-width="8" stroke-linejoin="round"/><path d="M250 384 C340 494 456 574 590 626 M288 366 C370 450 470 530 594 594" fill="none" stroke="@verdee" stroke-width="5"/>'
    f'<g fill="@linha" {F} font-size="48"><text transform="translate(322 456) rotate(41)">HE</text><text transform="translate(370 497) rotate(36)">RÓ</text><text transform="translate(424 535) rotate(31)">I</text></g>')
P['faixa_heroi'] = g('translate(-380 -720)', faixa)

# ---------------------------------------------------------------- A: a festa
P['banner'] = '<path d="M-262 -62 L-300 -92 M262 -62 L300 -92" stroke="@linha" stroke-width="7"/>' + f'<path d="M-270 -66 Q0 -46 270 -66 L264 58 Q0 80 -264 58 Z" fill="@amarelo" {S}/>' + txt(0, 30, 'ACABOU A 6X1!', cabe('ACABOU A 6X1!', 84, 480))
P['balao'] = f'<path d="M-236 -6 C-240 -92 -110 -112 0 -110 C130 -112 240 -88 238 -4 C236 72 124 94 6 92 C-30 92 -60 90 -86 84 L-196 150 L-150 66 C-210 46 -236 24 -236 -6 Z" fill="@papel" {S}/>' + txt(0, -20, 'Dois dias?', 60) + txt(0, 44, 'Fazendo o quê?', cabe('Fazendo o quê?', 60, 390))
for i, c in enumerate(('@amarelo', '@magenta', '@verde', '@azul')): P[f'conf{i}'] = f'<rect x="-13" y="-8" width="26" height="16" rx="3" fill="{c}" stroke="@linha" stroke-width="4"/>'
t = 'CÂMERA DA ALA · SEXTA, 18h00'; w = larg(t, 36)
svg('visor_06', f'<g fill="none" stroke="@papel" stroke-width="7" stroke-linecap="round"><path d="M-600 -270 L-600 -324 L-546 -324 M600 -270 L600 -324 L546 -324 M-600 270 L-600 324 L-546 324 M600 270 L600 324 L546 324"/></g><rect x="-584" y="-318" width="{w+80:.0f}" height="54" rx="8" fill="@linha" fill-opacity=".82"/><text x="-566" y="-279" {F} font-size="36" fill="@papel">{t}</text><circle cx="{-584+w+50:.0f}" cy="-291" r="12" fill="@perigo"/>', '-640 -360 1280 720', 'Moldura da camera')

# ---------------------------------------------------------------- B: a pista, terra no sapato
def torrao(x, y, e): return f'<path transform="translate({x} {y}) scale({e})" d="M-26 6 Q-30 -14 -8 -18 Q14 -26 24 -6 Q34 12 8 16 Q-16 20 -26 6 Z" fill="@escuras" stroke="@linha" stroke-width="6"/>'
SAP = (f'<path d="M-190 92 C-206 10 -168 -20 -150 -78 L-28 -84 C-20 -30 40 -10 110 6 C176 22 196 50 192 92 Z" fill="@cinzae" {S}/><path d="M-200 92 H198 V118 H-200 Z" fill="@linha" {S}/><path d="M-150 -78 C-120 -60 -56 -62 -28 -84" fill="none" {S}/><path d="M-10 -46 L22 -66 M22 -28 L52 -50 M56 -14 L84 -34" stroke="@papel" stroke-width="9" stroke-linecap="round"/><path d="M-166 60 C-172 30 -160 6 -146 -14" fill="none" stroke="@cinza" stroke-width="9" stroke-linecap="round"/>'
    + torrao(-120, 104, 1.5) + torrao(-40, 112, 1.2) + torrao(60, 106, 1.6) + torrao(150, 104, 1.3) + torrao(120, 46, 1.1) + g('translate(122 34) scale(1.15)', P['folhinha']))
svg('cena_sapato', '<defs><clipPath id="cc"><rect x="-380" y="-250" width="760" height="500"/></clipPath></defs><rect x="-380" y="-250" width="760" height="500" fill="@carpete" stroke="@papel" stroke-width="16"/><g clip-path="url(#cc)"><path d="M-380 -250 H380 V-130 H-380 Z" fill="@paredes"/><path d="M-380 -130 H380 V-106 H-380 Z" fill="@carpetes"/><path d="M-300 -106 L-360 250 M-60 -106 L-80 250 M180 -106 L240 250" stroke="@carpetes" stroke-width="5"/>'
    '<ellipse cx="0" cy="44" rx="290" ry="130" fill="@papel" fill-opacity=".16"/>' + ''.join(torrao(x, y, e) for x, y, e in ((-330, -70, .7), (-290, -40, .8), (-300, 10, .9), (290, -66, .8), (320, -20, .7))) + '<path d="M-226 150 C-246 40 -200 0 -186 -86 Q-180 -112 -150 -112 L-20 -116 Q8 -112 12 -84 C40 -46 80 -36 96 -34 Q92 -96 140 -98 Q210 -96 196 -40 C230 0 236 80 226 150 Z" transform="translate(-8 14)" fill="none" stroke="@branco" stroke-width="11" stroke-dasharray="44 14 26 12" stroke-linecap="round"/>' + g('translate(-10 10)', SAP)
    + f'<g stroke="@linha" stroke-width="7" stroke-linejoin="round"><path d="M260 96 L294 12 L328 96 Z M-338 66 L-308 -8 L-278 66 Z" fill="@amarelo"/></g>{txt(294, 86, "1", 40)}{txt(-308, 58, "2", 36)}'
    f'<g transform="rotate(-6)"><path d="M-420 176 L420 176 L420 222 L-420 222 Z" fill="@amarelo" stroke="@linha" stroke-width="7"/><text x="-350" y="212" {F} font-size="35" fill="@linha">NÃO MEXE, SÔ   ·   NÃO MEXE, SÔ   ·   NÃO MEXE, SÔ</text></g></g>', '-400 -270 800 540', 'A pista: terra e um broto no sapato')
def tarja(nome, tit, sub):
    s = open(ARTE + '/cenario/tarja_plantao.svg').read(); tam = min(76, 1190/larg(tit, 1))
    s = s.replace('font-size="76"', f'font-size="{tam:.0f}"').replace('QUEM MATOU A IMPRESSORA?', tit).replace('TODOS SÃO SUSPEITOS. O TONER ESTÁ FORAGIDO.', sub); open(f'pecas/{nome}.svg', 'w').write(s)
tarja('tarja_vida', 'O CHEFE TEM OUTRA VIDA', 'TODA SEGUNDA, ELE VOLTA COM TERRA NO SAPATO.')
tarja('tarja_5x2', 'PLANTAS ADOTAM O 5X2', 'SÁBADO E DOMINGO, NÃO TEM OXIGÊNIO.')

# ---------------------------------------------------------------- C: o dossie
P['pasta'] = f'<path d="M-330 -270 H-120 L-90 -232 H330 V280 H-330 Z" fill="@madeira" {S}/><path d="M-300 -206 H300 V252 H-300 Z" fill="@madeiras" fill-opacity=".5"/>' + txt(-252, -230, 'O CHEFE', 30, '@papel')
P['pag'] = (f'<path d="M-250 -230 H250 V236 H-250 Z" fill="@papel" {S}/><path d="M-214 150 H60 M-214 182 H130 M-214 212 H-20" stroke="@cinza" stroke-width="9"/>'
    f'<rect x="-214" y="-196" width="428" height="316" fill="@creme" stroke="@linha" stroke-width="7"/><path d="M-210 60 H210 V116 H-210 Z" fill="@paredes"/>'
    + g('translate(0 40) scale(.5)', P['juba']) + g('translate(0 52) scale(.44)', P['gola']) + g('translate(0 56) scale(.36)', f'<path d="M-268 0 L268 0 L230 170 L-230 170 Z" fill="@laranja" {S}/><rect x="-312" y="-46" width="624" height="66" rx="14" fill="@laranja" {S}/>')
    + '<path d="M0 -150 L20 -92 L70 -132 L52 -72 L118 -74 L64 -36 L112 4 L46 -4 L40 58 L0 10 L-40 58 L-46 -4 L-112 4 L-64 -36 L-118 -74 L-52 -72 L-70 -132 L-20 -92 Z" fill="@branco"/><circle cy="-42" r="62" fill="@branco"/><path d="M-170 -230 V-176 a14 14 0 0 0 28 0 V-250 a22 22 0 0 0 -44 0 V-190" fill="none" stroke="@cinzae" stroke-width="8" stroke-linecap="round"/>')
for i, k in enumerate((1, 2, 3, 57, 212, 399, 400)): P[f'num{i}'] = txt(0, 0, f'PÁG. {k}', 54, '@linha')

# ---------------------------------------------------------------- D, E, F: a recepcao da concorrente
RECEP = ('<rect width="1280" height="720" fill="@creme"/><path d="M0 0 H70 V430 H0 Z M160 0 H250 V430 H160 Z M340 0 H430 V430 H340 Z M520 0 H610 V430 H520 Z M700 0 H790 V430 H700 Z M880 0 H970 V430 H880 Z M1060 0 H1150 V430 H1060 Z M1240 0 H1280 V430 H1240 Z" fill="@papel"/>'
    '<path d="M0 430 H1280 V580 H0 Z" fill="@claras"/><path d="M0 430 H1280" stroke="@media" stroke-width="14"/><path d="M0 580 H1280 V720 H0 Z" fill="@medias"/><path d="M0 580 H1280" stroke="@escura" stroke-width="12"/><path d="M150 590 L60 720 M470 590 L430 720 M810 590 L850 720 M1130 590 L1220 720" stroke="@escura" stroke-width="5" stroke-opacity=".6"/>')
LETREIRO = f'<rect x="-250" y="-54" width="500" height="108" rx="14" fill="@roxo" {SC}/>' + txt(0, 25, 'TREM MIÓ LTDA.', cabe('TREM MIÓ LTDA.', 76, 440), '@papel')
svg('cen_recepcao', RECEP + g('translate(1066 104) scale(.8)', LETREIRO), titulo='Recepcao da Trem Mio Ltda.')
svg('cen_parede', '<rect x="-740" y="-420" width="1480" height="840" fill="@creme"/>' + ''.join(f'<path d="M{x} -420 H{x+130} V420 H{x} Z" fill="@papel"/>' for x in range(-740, 740, 262)), '-740 -420 1480 840', 'A mesma parede, de perto')
def mini(): return g('translate(0 60) scale(.36)', P['juba']) + g('translate(0 143) scale(.36)', P['ge_busto'].replace('"busto"', '"busto2"').replace('#busto)', '#busto2)').replace('g_corpo', 'g_corpo2')) + g('translate(-137 -66) scale(.36)', '[[usar personagens/seu-geraldao.svg | scale(1) | sem sombra_chao pernas braco_D braco_E corpo suor olhos sobrancelhas boca]]') + g('translate(0 6) scale(.36)', P['ge_vago']) + g('translate(0 -12) scale(.36)', P['ge_sobr_reta']) + g('translate(0 56) scale(.36)', P['ge_reta']) + g('translate(0 98) scale(.4)', P['gola'])
P['quadro_mes'] = (f'<rect x="-236" y="-262" width="472" height="524" rx="10" fill="@madeira" {S}/><rect x="-210" y="-236" width="420" height="472" fill="@papel" stroke="@linha" stroke-width="6"/>' + txt(0, -186, 'SAMAMBAIA DO MÊS', cabe('SAMAMBAIA DO MÊS', 50, 384), '@verdee')
    + '<rect x="-184" y="-164" width="368" height="300" fill="@azulc" stroke="@linha" stroke-width="6"/><defs><clipPath id="qm"><rect x="-181" y="-161" width="362" height="294"/></clipPath></defs><g clip-path="url(#qm)">' + g('translate(0 -26) scale(1.22)', mini()) + '</g><path d="M-184 108 H184 V140 H-184 Z" fill="@linha" fill-opacity="0"/><rect x="-206" y="140" width="412" height="92" fill="@papel"/><path d="M-184 136 H184" stroke="@linha" stroke-width="6"/>' + txt(0, 204, 'GERALDO FOLHAGEM', cabe('GERALDO FOLHAGEM', 49, 384)))
P['regador'] = f'<g {S}><path d="M60 -30 C120 -60 130 40 62 40" fill="none" stroke-width="30"/><path d="M60 -30 C120 -60 130 40 62 40" fill="none" stroke="@azul" stroke-width="14"/><path d="M-60 20 L-150 -40 L-138 -62 L-50 -20 Z" fill="@azul"/><path d="M-168 -30 L-128 -84 L-112 -72 L-150 -16 Z" fill="@azulc"/><path d="M-66 -56 H66 L74 70 H-74 Z" fill="@azul"/><path d="M-66 -56 Q0 -86 66 -56" fill="@azulc"/></g><path d="M-44 -30 L-50 44" stroke="@azulc" stroke-width="9" stroke-linecap="round"/>'
P['pingo'] = '<path d="M0 -26 C16 -4 20 12 6 20 C-10 24 -20 12 -14 -4 Z" fill="@azulc" stroke="@linha" stroke-width="6" stroke-linejoin="round"/>'

# ---------------------------------------------------------------- G: a assembleia das plantas
svg('cen_praca', '<rect width="1280" height="720" fill="@azulc"/><g fill="@branco" fill-opacity=".8"><ellipse cx="220" cy="110" rx="90" ry="24"/><ellipse cx="260" cy="92" rx="50" ry="26"/><ellipse cx="1010" cy="80" rx="100" ry="24"/><ellipse cx="970" cy="62" rx="54" ry="26"/></g><path d="M0 330 Q300 210 640 310 T1280 270 V480 H0 Z" fill="@parede"/><path d="M0 420 Q400 350 800 410 T1280 390 V720 H0 Z" fill="@paredes"/>', titulo='A praca')
def placa(ls, tam, w, h): return f'<path d="M0 0 V190" stroke="@linha" stroke-width="24" stroke-linecap="round"/><path d="M0 0 V190" stroke="@madeira" stroke-width="11" stroke-linecap="round"/><rect x="{-w/2}" y="{-h/2}" width="{w}" height="{h}" rx="8" fill="@papel" {S}/>' + ''.join(txt(0, (i - (len(ls)-1)/2)*tam*1.02 + tam*.35, l, tam) for i, l in enumerate(ls))
P['placa_folga'] = placa(('E A NOSSA', 'FOLGA?'), 74, 372, 184); P['placa_52'] = placa(('5X2', 'JÁ!'), 74, 200, 176); P['placa_foto'] = placa(('FOTOSSÍNTESE', 'CANSA'), 50, 340, 134)
P['arvore'] = (tubo('M0 0 L0 -150', 50, '@madeiras') + f'<path d="M-120 -150 C-190 -180 -170 -270 -100 -270 C-90 -350 30 -370 60 -300 C140 -320 180 -220 120 -180 C100 -130 -60 -120 -120 -150 Z" fill="@verdee" {S}/>'
    + g('translate(0 -120) scale(.8)', P['pl_oculos']) + tubo('M24 -110 L74 -70 L92 -66', 12, '@madeiras') + f'<path d="M78 -66 V-78 H110 V-66" fill="none" {S}/><rect x="54" y="-66" width="80" height="58" rx="8" fill="@magenta" {S}/>')
P['arv_perna'] = tubo('M0 0 L0 50', 16, '@madeiras') + f'<path d="M-16 66 H40 Q44 46 14 46 H-14 Z" fill="@madeiras" stroke="@linha" stroke-width="7" stroke-linejoin="round"/>'

# ---------------------------------------------------------------- H, I: a padaria e a Dona Fiota
AW = ''.join(f'<path d="M{560+i*62} 84 L{530+i*68} 160 Q{564+i*68} 196 {598+i*68} 160 L{622+i*62} 84 Z" fill="{("@vinho", "@papel")[i % 2]}"/>' for i in range(10))
def pao(x, y, e=1): return f'<path transform="translate({x} {y}) scale({e})" d="M-50 0 C-54 -44 54 -44 50 0 Z" fill="@madeira" stroke="@cinzae" stroke-width="6"/>'
svg('cen_padaria', '<rect width="1280" height="720" fill="@azulc"/><path d="M0 400 Q200 300 480 380 V600 H0 Z" fill="@parede"/><g fill="@branco" fill-opacity=".8"><ellipse cx="180" cy="230" rx="80" ry="20"/><ellipse cx="210" cy="214" rx="46" ry="22"/></g>'
    f'<g {SC}><rect x="470" y="-20" width="830" height="640" fill="@creme"/><rect x="560" y="104" width="640" height="406" fill="@carpetes"/><path d="M572 262 H1190" stroke="@cinzae" stroke-width="12"/>' + ''.join(pao(x, 254, .8) for x in (640, 730, 1070, 1150)) + f'{AW}</g>'
    + '<path d="M0 600 H1280 V720 H0 Z" fill="@cinzac"/><path d="M0 600 H1280 M0 650 H1280 M200 600 L150 720 M520 600 V720 M860 600 L880 720 M1160 600 L1220 720" stroke="@cinza" stroke-width="6"/>', titulo='A Padaria da Dona Fiota, sem o balcao')
P['balcao'] = f'<path d="M-340 0 H340 V46 H-340 Z" fill="@madeira" {SC}/><path d="M-320 46 H320 V150 H-320 Z" fill="@madeiras" {SC}/>' + txt(0, 116, 'PADARIA DA DONA FIOTA', 54, '@papel')
def gomo(x, y, a, e=1): return f'<ellipse cx="{x:.0f}" cy="{y:.0f}" rx="{37*e:.0f}" ry="{23*e:.0f}" transform="rotate({a:.0f} {x:.0f} {y:.0f})" fill="@cinzac" stroke="@linha" stroke-width="8"/><path d="M{x-14*e:.0f} {y-6*e:.0f} h{20*e:.0f}" transform="rotate({a:.0f} {x:.0f} {y:.0f})" stroke="@cinza" stroke-width="5" stroke-linecap="round"/>'
rosca = ''
for fila, (r, y0, n, e) in enumerate(((60, -302, 5, .95), (92, -258, 7, 1.05), (116, -214, 7, 1.1))):
    for i in range(n):
        u = -1 + 2*i/(n-1); rosca += gomo(u*r, y0 - 34*(1-u*u), (38 if (i+fila) % 2 else -38), e)
P['fi_cab'] = (tubo('M0 0 L0 -40', 44, '@medias') + f'<path d="M-122 -120 C-134 -220 -70 -256 0 -256 C70 -256 134 -220 122 -120 C120 -80 -120 -80 -122 -120 Z" fill="@cinzac" {S}/>'
    f'<path d="M-104 -150 C-104 -216 -60 -232 0 -232 C60 -232 104 -216 104 -150 C104 -70 60 -26 0 -26 C-60 -26 -104 -70 -104 -150 Z" fill="@media" {S}/><path d="M60 -222 C96 -180 90 -80 24 -32 C70 -36 100 -84 99 -150 C99 -190 84 -214 60 -222 Z" fill="@medias" fill-opacity=".7"/>'
    f'<path d="M-104 -160 C-90 -220 -40 -226 0 -208 C40 -226 90 -220 104 -160 C112 -230 60 -254 0 -254 C-60 -254 -112 -230 -104 -160 Z" fill="@cinzac" {S}/>' + rosca + '<circle cx="-112" cy="-92" r="13" fill="@amarelo" stroke="@linha" stroke-width="6"/><circle cx="112" cy="-92" r="13" fill="@amarelo" stroke="@linha" stroke-width="6"/>')
P['fi_nariz'] = f'<path d="M-6 -132 C-22 -108 -18 -96 0 -96 C18 -96 22 -108 8 -132" fill="@media" stroke="@linha" stroke-width="7" stroke-linecap="round" stroke-linejoin="round"/>'
OCU = '<g fill="none" stroke="@vinho" stroke-width="10"><circle cx="-44" cy="-146" r="36"/><circle cx="44" cy="-146" r="36"/><path d="M-9 -150 Q0 -158 9 -150"/></g>'
P['fi_olhos_a'] = '<circle cx="-44" cy="-146" r="34" fill="@branco"/><circle cx="44" cy="-146" r="34" fill="@branco"/><circle cx="-44" cy="-142" r="9" fill="@linha"/><circle cx="44" cy="-142" r="9" fill="@linha"/>' + OCU + f'<path d="M-74 -198 Q-46 -218 -18 -202 M74 -198 Q46 -218 18 -202" fill="none" {S}/>'
P['fi_olhos_c'] = P['fi_olhos_a'].replace('cx="-44" cy="-142"', 'cx="-62" cy="-146"').replace('cx="44" cy="-142"', 'cx="26" cy="-146"')
P['fi_olhos_b'] = f'<circle cx="-44" cy="-146" r="34" fill="@media"/><circle cx="44" cy="-146" r="34" fill="@media"/><path d="M-64 -140 Q-44 -164 -24 -140 M24 -140 Q44 -164 64 -140" fill="none" {S}/>' + OCU
P['fi_sorriso'] = f'<path d="M-44 -78 Q0 -66 44 -78 Q36 -38 0 -38 Q-36 -38 -44 -78 Z" fill="@vinho" {S}/><path d="M-34 -72 Q0 -62 34 -72 L30 -62 Q0 -54 -30 -62 Z" fill="@papel"/>'
P['fi_o'] = f'<ellipse cy="-62" rx="24" ry="27" fill="@vinho" {S}/>'
def boch(c, s): return ''.join(f'<ellipse cx="{k*62}" rx="54" ry="50" fill="{c}" stroke="@linha" stroke-width="8"/><ellipse cx="{k*68}" cy="8" rx="28" ry="20" fill="@perigo" fill-opacity=".32"/><path d="M{k*82-14} -30 q14 -10 26 4" fill="none" stroke="@papel" stroke-opacity=".6" stroke-width="8" stroke-linecap="round"/>' for k in (-1, 1)) + f'<rect x="-30" y="-40" width="60" height="80" fill="{c}"/><path d="M-14 -8 q14 12 28 0 M-14 14 q14 -12 28 0" fill="none" stroke="@linha" stroke-width="8" stroke-linecap="round"/>'
P['boch_clara'] = boch('@clara', '@claras'); P['boch_media'] = boch('@media', '@medias')
P['fi_corpo'] = (f'<path d="M-150 60 C-160 -60 -120 -128 -60 -140 H60 C120 -128 160 -60 150 60 Z" fill="@magenta" {S}/><path d="M-74 60 L-66 -96 Q0 -74 66 -96 L74 60 Z" fill="@papel" {S}/><path d="M-60 -140 Q-64 -110 -66 -96 M60 -140 Q64 -110 66 -96" fill="none" stroke="@linha" stroke-width="22"/><path d="M-60 -140 Q-64 -110 -66 -96 M60 -140 Q64 -110 66 -96" fill="none" stroke="@papel" stroke-width="9"/><path d="M-60 -140 Q0 -104 60 -140 Q0 -120 -60 -140 Z" fill="@medias" {S}/>'
    + '<g fill="@papel" fill-opacity=".9"><circle cx="-112" cy="-60" r="8"/><circle cx="-128" cy="0" r="8"/><circle cx="112" cy="-60" r="8"/><circle cx="128" cy="0" r="8"/></g>' + ''.join(tubo(f'M{k*122} -82 C{k*176} -40 {k*176} 0 {k*104} 28', 40, '@magenta') + f'<ellipse cx="{k*78}" cy="34" rx="34" ry="24" fill="@media" {S}/><path d="M{k*62} 26 v18 M{k*78} 24 v22" stroke="@linha" stroke-width="5" stroke-linecap="round"/>' for k in (-1, 1)))
P['relogio'] = f'<circle r="58" fill="@papel" {SC}/><path d="M0 0 V-38 M0 0 V30" stroke="@linha" stroke-width="10" stroke-linecap="round"/><path d="M0 -48 v6 M0 48 v-6 M-48 0 h6 M48 0 h-6" stroke="@cinzae" stroke-width="6"/>'

# ---------------------------------------------------------------- H1: o mundo
r = random.Random(4)
svg('cen_espaco', '<rect width="1280" height="720" fill="@noite"/>' + ''.join(f'<circle cx="{r.randint(0, 1280)}" cy="{r.randint(0, 720)}" r="{r.choice((3, 3, 4, 6))}" fill="@papel" fill-opacity="{r.choice((.4, .7, .9))}"/>' for _ in range(70)), titulo='O espaco')
P['terra_globo'] = (f'<defs><clipPath id="tg"><circle r="236"/></clipPath></defs><circle r="236" fill="@azul" {S}/><g clip-path="url(#tg)"><path d="M-250 -120 C-200 -200 -120 -240 -60 -190 C-40 -150 -110 -140 -120 -100 C-150 -60 -200 -90 -250 -60 Z M60 -240 C130 -230 230 -170 250 -90 C210 -70 170 -120 120 -120 C70 -130 40 -190 60 -240 Z M-160 130 C-110 100 -60 130 -70 180 C-90 230 -150 220 -180 190 Z M120 130 C180 110 230 130 220 190 C180 230 120 210 120 130 Z" fill="@verde" stroke="@linha" stroke-width="6"/><path d="M110 -230 C200 -100 180 100 60 236 L250 236 V-236 Z" fill="@linha" fill-opacity=".25"/></g>'
    '<g stroke="@linha" stroke-width="8"><circle cx="-62" cy="-50" r="48" fill="@branco"/><circle cx="62" cy="-50" r="48" fill="@branco"/></g><path d="M-118 -120 Q-70 -146 -24 -124 M118 -120 Q70 -146 24 -124" fill="none" stroke="@linha" stroke-width="14" stroke-linecap="round"/>')
P['globo_pup'] = '<circle cx="-62" r="14" fill="@linha"/><circle cx="62" r="14" fill="@linha"/>'
P['boch_globo'] = g('scale(1.45)', boch('@azul', '@noite'))
P['lua'] = (f'<circle r="150" fill="@cinzac" {S}/><circle cx="-70" cy="20" r="24" fill="@cinza"/><circle cx="50" cy="70" r="32" fill="@cinza"/><circle cx="-10" cy="104" r="14" fill="@cinza"/>'
    f'<path d="M96 -120 V-420" stroke="@linha" stroke-width="16" stroke-linecap="round"/><g transform="translate(0 -96)"><path d="M-34 -304 Q96 -420 226 -304 Q194 -322 160 -302 Q128 -322 96 -302 Q64 -322 32 -302 Q0 -322 -34 -304 Z" fill="@magenta" {S}/><path d="M60 -308 Q70 -350 96 -364 Q122 -350 132 -308 Q114 -318 96 -302 Q78 -318 60 -308 Z" fill="@amarelo" {S}/></g>'
    + g('translate(-34 -134) scale(.55)', g('translate(0 -206)', P['tufo_tras']) + P['vaso'] + g('translate(0 -206) scale(.9)', P['tufo_frente']) + P['pl_oculos']))

# ---------------------------------------------------------------- J: segunda-feira
P['cad_chefe'] = f'<path d="M-150 0 C-176 -160 -168 -330 -120 -356 Q0 -388 120 -356 C168 -330 176 -160 150 0 Z" fill="@vinho" {S}/><path d="M-110 -40 C-126 -170 -122 -290 -92 -314 Q0 -336 92 -314 C122 -290 126 -170 110 -40" fill="none" stroke="@linha" stroke-opacity=".5" stroke-width="7"/>'
P['mesa_chefe'] = f'<path d="M-400 0 H400 V52 H-400 Z" fill="@madeira" {S}/><path d="M-370 52 H370 V260 H-370 Z" fill="@madeiras" {S}/><path d="M-370 52 H370 V76 H-370 Z" fill="@linha" fill-opacity=".25"/>'
P['gravata'] = f'<path d="M-22 -12 L22 -12 L30 58 L0 84 L-30 58 Z" fill="@verdee" stroke="@linha" stroke-width="7" stroke-linejoin="round"/><path d="M-26 -34 H26 L16 -8 H-16 Z" fill="@verde" stroke="@linha" stroke-width="7" stroke-linejoin="round"/><path d="M-22 26 L26 16" stroke="@amarelo" stroke-width="8"/>'
P['crachadr'] = f'<rect x="-46" y="-32" width="92" height="64" rx="8" fill="@papel" stroke="@linha" stroke-width="6"/>' + txt(0, 4, 'DRA.*', 32, '@vinho') + txt(0, 24, '*também não', cabe('*também não', 15, 78))
P['carimbinho'] = f'<path d="M-14 -70 H14 V-20 H-14 Z" fill="@madeira" {S}/><circle cy="-80" r="22" fill="@madeira" {S}/><rect x="-44" y="-24" width="88" height="28" rx="6" fill="@vinho" {S}/>'
P['folha_mesa'] = f'<path d="M-92 0 L-72 -26 H72 L92 0 Z" fill="@papel" stroke="@linha" stroke-width="7" stroke-linejoin="round"/>'
P['pilha'] = ''.join(f'<path d="M{-84+(i*7) % 11} {-i*13} h168 v-13 h-168 Z" fill="@papel" stroke="@linha" stroke-width="5" stroke-linejoin="round"/>' for i in range(9))
P['graf'] = f'<rect x="-190" y="-130" width="380" height="260" rx="8" fill="@papel" {SC}/>' + txt(0, -78, 'VENDAS', 50, '@linha') + '<path d="M-156 -56 V94 H160" fill="none" stroke="@cinzae" stroke-width="8" stroke-linecap="round" stroke-linejoin="round"/>'
P['graf_zero'] = '<path d="M-150 80 H70" stroke="@azul" stroke-width="13" stroke-linecap="round"/>'
P['graf_sobe'] = '<path d="M0 0 L26 -24 L44 -12 L84 -112" fill="none" stroke="@verde" stroke-width="15" stroke-linecap="round" stroke-linejoin="round"/><path d="M58 -108 L94 -134 L106 -92 Z" fill="@verde" stroke="@verde" stroke-width="6" stroke-linejoin="round"/>'

# ---------------------------------------------------------------- folha unica das pecas, em grade
o = ''; col = 8; cel = 1000
for i, (k, d) in enumerate(P.items()): o += f'<g transform="translate({cel*(i % col)+cel//2} {cel*(i//col)+cel//2})"><g id="{k}">{d}</g></g>\n'
svg('extras', '\n' + o, f'0 0 {cel*col} {cel*((len(P)-1)//col+1)}', 'Pecas novas do final 6. Cada grupo com id e uma peca, com o pivo na propria origem')

# ---------------------------------------------------------------- a foto, limpa (foto_ruim.py suja)
gt = 'translate(356 60) scale(.86)'
foto = RECEP + g('translate(250 130) rotate(-2) scale(.9)', LETREIRO) + g('translate(684 340) scale(.86)', P['juba']) + g('translate(684 560) scale(.86)', P['ge_busto']) + f'[[usar personagens/seu-geraldao.svg | {gt} | sem sombra_chao pernas braco_D braco_E corpo suor olhos sobrancelhas boca]]' + g('translate(684 232) scale(.86)', P['ge_vago']) + g('translate(684 186) scale(.86)', P['ge_sobr_reta']) + g('translate(684 352) scale(.86)', P['ge_reta'])
# olhos ficam atras do nariz: cola o nariz de novo por cima
foto += f'<g transform="{gt}" {S}>{grupo(G0, "bigode")}{grupo(G0, "nariz")}</g>' + g('translate(684 560) scale(.86)', P['vaso_ge']) + g('translate(684 540) scale(.86)', P['gola'])
svg('foto1', foto, titulo='A foto, limpa: o chefe no vaso')
