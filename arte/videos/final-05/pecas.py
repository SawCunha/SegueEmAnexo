#!/usr/bin/env python3
"""Desenha as pecas novas do final 5 em SVG (pecas/*.svg). Cores so da paleta. Rode por refaz.sh.
extras.svg: cada grupo com id e uma peca, com o pivo na propria origem. Personagens e o resto vem de arte/personagens e de final-07/pecas."""
import math, os, random, sys
from PIL import ImageFont
AQUI = os.path.dirname(os.path.abspath(__file__)); ARTE = os.path.dirname(os.path.dirname(AQUI)); os.chdir(AQUI)
sys.path.insert(0, ARTE + '/ferramentas')
from monta_svg import comp, tira
F = 'font-family="IBM Plex Sans Condensed" font-weight="bold"'
FT = '/usr/share/fonts/truetype/ibm-plex/IBMPlexSansCondensed-Bold.ttf'
S = 'stroke="@linha" stroke-width="9" stroke-linejoin="round" stroke-linecap="round"'
S7 = S.replace('"9"', '"7"'); SC = S7.replace('@linha', '@cinzae')
def larg(t, tam): return ImageFont.truetype(FT, 100).getlength(t) * tam / 100
def txt(x, y, t, tam, cor='@linha', extra=''): return f'<text x="{x}" y="{y}" text-anchor="middle" {F} font-size="{tam}" fill="{cor}" {extra}>{t}</text>'
def cabe(t, tam, w): return min(tam, int(w/larg(t, 1)))
def tubo(d, w, cor): return f'<path d="{d}" fill="none" stroke="@linha" stroke-width="{w+14}" stroke-linecap="round" stroke-linejoin="round"/><path d="{d}" fill="none" stroke="{cor}" stroke-width="{w}" stroke-linecap="round" stroke-linejoin="round"/>'
def g(t, d): return f'<g transform="{t}">{d}</g>'
def svg(nome, corpo, vb='0 0 1280 720', titulo=''):
    w, h = vb.split()[2:]
    open(f'pecas/{nome}.svg', 'w').write(comp(f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="{vb}" width="{w}" height="{h}"><title>{titulo}</title>{corpo}</svg>'))
P = {}
def leg(nome, t, tam=54, cor='@papel'):
    w = larg(t, tam) + 72; P[nome] = f'<rect x="{-w/2:.0f}" y="-42" width="{w:.0f}" height="84" rx="10" fill="@linha"/>' + txt(0, 19, t, tam, cor)
for a in (('leg_porta', 'A PORTA ARROMBADA ESTAVA ABERTA.'), ('leg_caixa', 'UMA CAIXA VAZIA. FARELO DE CARAMELO.'), ('leg_uai', '“UAI, EU ACHEI QUE ERA SOBREMESA.”', 54, '@amarelo'),
          ('leg_traido', 'TRAÍDO A CADA 90 SEGUNDOS.'), ('leg_ep', 'EPISÓDIO 9.412.'), ('leg_atriz', 'INDICADO A MELHOR ATRIZ.', 60, '@amarelo')): leg(*a)

# ---------------------------------------------------------------- morango: corpo, sementes, strass e cabinho
def semente(x, y, r=0, e=1): return f'<path transform="translate({x} {y}) rotate({r}) scale({e})" d="M0 -12 C8 -4 8 8 0 11 C-8 8 -8 -4 0 -12 Z" fill="@amarelo" stroke="@vinho" stroke-width="4"/>'
def strass(x, y, e=1): return f'<g transform="translate({x} {y}) scale({e})"><path d="M-15 -6 L-8 -14 H8 L15 -6 L0 15 Z" fill="@azulc" stroke="@linha" stroke-width="5" stroke-linejoin="round"/><path d="M-13 -5 H13 M-5 -5 L0 11 L5 -5" fill="none" stroke="@branco" stroke-width="3"/></g>'
def brilho(x, y, e=1, c='@branco'): return f'<path transform="translate({x} {y}) scale({e})" d="M0 -30 Q4 -4 30 0 Q4 4 0 30 Q-4 4 -30 0 Q-4 -4 0 -30 Z" fill="{c}" stroke="@linha" stroke-width="5" stroke-linejoin="round"/>'
P['brilho'] = brilho(0, 0)
P['cabinho'] = (f'<path d="M-6 -26 C-10 -58 6 -78 34 -88" fill="none" stroke="@linha" stroke-width="28" stroke-linecap="round"/><path d="M-6 -26 C-10 -58 6 -78 34 -88" fill="none" stroke="@verde" stroke-width="13" stroke-linecap="round"/>'
    f'<path d="M0 -34 C40 -46 98 -34 132 14 C98 4 76 6 62 14 C64 32 58 50 46 62 C38 38 24 26 6 22 C4 40 -6 56 -20 66 C-26 44 -30 32 -40 22 C-58 24 -76 34 -88 50 C-90 30 -88 16 -82 4 C-104 0 -122 8 -138 22 C-116 -30 -50 -48 0 -34 Z" fill="@verde" {S}/><path d="M12 -12 C50 -14 82 -8 104 0 M-18 -10 C-50 -12 -80 -10 -108 0" fill="none" stroke="@verdee" stroke-width="7" stroke-linecap="round"/>')
MO = 'M0 0 C-60 -4 -142 -112 -138 -196 C-134 -264 -62 -272 0 -250 C62 -272 134 -264 138 -196 C142 -112 60 -4 0 0 Z'
P['mo_corpo'] = (tubo('M-26 -8 V48', 14, '@verde') + tubo('M26 -8 V48', 14, '@verde') + f'<path d="M-62 62 C-62 42 -34 36 -14 46 V62 Z M62 62 C62 42 34 36 14 46 V62 Z" fill="@vinho" {S7}/>'
    f'<path d="{MO}" fill="@perigo" {S}/><path d="M92 -252 C124 -150 70 -50 4 -10 C70 -20 136 -120 132 -196 C130 -232 116 -248 92 -252 Z" fill="@vinho" fill-opacity=".6"/>'
    + ''.join(semente(*a) for a in ((-104, -204, 12), (-94, -132, -14), (-54, -72, -8), (0, -34), (48, -66, 12), (92, -124, 16), (108, -196, -10))) + strass(0, -78, .95) + strass(-60, -108, .75) + strass(64, -104, .75)
    + g('translate(0 -254) scale(1.04)', P['cabinho']))
P['mo_olhos'] = f'<g {S7}><ellipse cx="-42" cy="-178" rx="34" ry="38" fill="@branco"/><ellipse cx="42" cy="-178" rx="34" ry="38" fill="@branco"/></g><g fill="@linha"><circle cx="-34" cy="-170" r="18"/><circle cx="34" cy="-170" r="18"/></g><g fill="@branco"><circle cx="-40" cy="-178" r="7"/><circle cx="28" cy="-178" r="7"/><circle cx="-28" cy="-162" r="4"/><circle cx="40" cy="-162" r="4"/></g><path d="M-80 -214 Q-52 -240 -20 -228 M80 -214 Q52 -240 20 -228" fill="none" {S}/><path d="M-70 -150 Q-42 -132 -14 -150 M70 -150 Q42 -132 14 -150" fill="none" stroke="@azulc" stroke-width="9" stroke-linecap="round"/>'
P['mo_susto'] = f'<g {S7}><circle cx="-44" cy="-180" r="42" fill="@branco"/><circle cx="44" cy="-180" r="42" fill="@branco"/></g><g fill="@linha"><circle cx="-34" cy="-180" r="9"/><circle cx="54" cy="-180" r="9"/></g><path d="M-86 -232 Q-52 -256 -16 -240 M86 -232 Q52 -256 16 -240" fill="none" {S}/>'
P['mo_triste'] = f'<path d="M-22 -112 Q0 -132 22 -112" fill="none" {S}/>'
P['mo_o'] = f'<ellipse cy="-112" rx="17" ry="21" fill="@vinho" {S7}/>'
P['mo_braco'] = tubo('M0 0 C-30 -4 -44 -34 -30 -62', 13, '@perigo') + f'<ellipse cx="-24" cy="-76" rx="17" ry="20" fill="@verde" {S7}/>'
P['puf'] = ''.join(f'<circle cx="{x}" cy="{y}" r="{r}" fill="@papel" {S}/>' for x, y, r in ((-92, 10, 58), (92, 10, 58), (-52, -72, 60), (56, -72, 60), (0, 58, 66))) + ''.join(f'<circle cx="{x}" cy="{y}" r="{r}" fill="@papel"/>' for x, y, r in ((0, -10, 84), (-80, 8, 48), (80, 8, 48), (-46, -64, 50), (50, -64, 50), (0, 50, 54)))
P['sobrou'] = f'<path d="{MO}" fill="none" stroke="@papel" stroke-width="9" stroke-dasharray="26 20" stroke-linecap="round"/>' + txt(0, -100, '?', 130, '@papel')

# ---------------------------------------------------------------- o quiabo e as outras
P['qi_corpo'] = (tubo('M-22 -20 V44', 15, '@verdee') + tubo('M26 -20 V44', 15, '@verdee') + f'<path d="M-60 60 C-60 38 -32 34 -8 44 V60 Z M68 60 C68 38 40 34 14 44 V60 Z" fill="@linha" {S7}/>'
    f'<path d="M-6 0 C-44 -10 -74 -110 -72 -220 C-70 -300 -58 -350 -44 -388 H48 C70 -340 80 -280 76 -210 C72 -110 40 -10 -6 0 Z" fill="@verde" {S}/><path d="M34 -384 C58 -260 50 -110 0 -8 C40 -20 70 -120 72 -214 C74 -290 64 -340 46 -384 Z" fill="@verdee" fill-opacity=".75"/>'
    f'<path d="M-40 -384 C-54 -300 -52 -120 -14 -14 M2 -110 C4 -80 2 -50 -4 -14" fill="none" stroke="@verdee" stroke-width="7" stroke-linecap="round"/>'
    f'<path d="M-62 -378 C-62 -414 -34 -432 -12 -434 C-16 -462 -8 -486 14 -500 L30 -488 C20 -470 18 -452 20 -434 C46 -430 66 -410 66 -378 Q0 -398 -62 -378 Z" fill="@verdee" {S}/>'
    f'<path d="M-68 -186 Q0 -160 72 -186 L74 -154 Q0 -128 -66 -154 Z" fill="@roxo" {S7}/><path d="M-4 -158 L-44 -96 L-6 -108 L22 -88 L26 -154 Z" fill="@roxo" {S7}/><circle cx="4" cy="-156" r="15" fill="@roxo" {S7}/>')
P['qi_olhos'] = f'<g {S7}><circle cx="-26" cy="-304" r="29" fill="@branco"/><circle cx="34" cy="-304" r="29" fill="@branco"/><path d="M-56 -302 C-56 -346 4 -346 4 -302 Z M4 -302 C4 -346 64 -346 64 -302 Z" fill="@verdee"/></g><circle cx="-32" cy="-292" r="9" fill="@linha"/><circle cx="26" cy="-292" r="9" fill="@linha"/><path d="M-62 -344 Q-34 -368 -6 -352 M66 -356 Q42 -370 14 -352" fill="none" {S}/>'
P['qi_olhos_d'] = P['qi_olhos'].replace('cx="-32" cy="-292"', 'cx="-14" cy="-292"').replace('cx="26" cy="-292"', 'cx="46" cy="-292"')
P['qi_choro'] = f'<path d="M-52 -296 Q-28 -330 -4 -298 M10 -298 Q36 -330 60 -296 M-60 -326 Q-34 -350 -8 -356 M68 -326 Q42 -350 16 -356" fill="none" {S}/><path d="M-42 -290 C-48 -262 -46 -236 -58 -206 L-34 -206 C-26 -236 -20 -262 -20 -290 Z M50 -290 C56 -262 58 -236 70 -206 L46 -206 C36 -236 28 -262 28 -290 Z" fill="@azulc" {S7}/>'
P['qi_boca'] = f'<path d="M-24 -236 Q10 -214 40 -248" fill="none" {S}/>'
P['qi_chora'] = f'<path d="M-24 -214 Q-24 -256 6 -256 Q34 -256 34 -214 Q6 -230 -24 -214 Z" fill="@vinho" {S7}/>'
P['qi_braco'] = tubo('M0 0 C30 20 44 40 30 74', 15, '@verde') + f'<ellipse cx="24" cy="86" rx="18" ry="18" fill="@verde" {S7}/>'
P['lenco'] = f'<path d="M-34 -26 L30 -34 L44 14 L16 34 L-6 22 L-34 38 Z" fill="@papel" {S7}/><path d="M-18 -10 L18 -14 M-14 8 L20 4" stroke="@cinza" stroke-width="5"/>'
def olhao(x, y, e=1, cor='@verde'): return g(f'translate({x} {y}) scale({e})', f'<g {S7}><circle cx="-30" r="28" fill="@branco"/><circle cx="30" r="28" fill="@branco"/><path d="M-59 0 C-58 -42 -2 -42 -1 0 Z M1 0 C2 -42 58 -42 59 0 Z" fill="{cor}"/></g><circle cx="-36" cy="9" r="9" fill="@linha"/><circle cx="24" cy="9" r="9" fill="@linha"/><path d="M-58 -10 l-16 -12 M-46 -26 l-10 -16 M58 -10 l16 -12 M46 -26 l10 -16" fill="none" {S7}/><path d="M-20 52 Q0 70 22 50" fill="none" {S}/>')
P['couve'] = (tubo('M0 0 V-120', 44, '@creme') + f'<path d="M-40 -60 C-90 -40 -120 -80 -100 -110 C-150 -120 -156 -176 -120 -190 C-156 -226 -130 -284 -88 -276 C-90 -326 -30 -350 0 -316 C30 -350 92 -326 90 -276 C132 -284 156 -226 122 -190 C156 -176 150 -120 102 -110 C122 -80 90 -40 40 -60 Q0 -40 -40 -60 Z" fill="@verdee" {S}/>'
    '<path d="M0 -66 V-290 M0 -110 L-70 -170 M0 -110 L70 -170 M0 -240 L-50 -282 M0 -240 L50 -282" fill="none" stroke="@parede" stroke-width="8" stroke-linecap="round"/>' + olhao(0, -194, 1, '@verde'))
P['chuchu'] = (f'<path d="M0 0 C-96 0 -120 -80 -100 -140 C-84 -190 -72 -250 0 -254 C72 -250 84 -190 100 -140 C120 -80 96 0 0 0 Z" fill="@parede" {S}/><path d="M50 -238 C80 -160 70 -40 20 -6 C90 -10 112 -80 94 -140 C82 -180 74 -222 50 -238 Z" fill="@paredes"/><path d="M-60 -30 l-8 -12 M-20 -20 v-14 M34 -24 l6 -12 M-74 -80 l-14 -4 M80 -70 l10 -8" stroke="@verdee" stroke-width="7" stroke-linecap="round"/><path d="M0 -252 C-4 -276 8 -290 22 -292" fill="none" stroke="@verdee" stroke-width="14" stroke-linecap="round"/>' + olhao(0, -156, 1, '@paredes'))
P['jilo'] = (f'<ellipse cy="-90" rx="84" ry="90" fill="@laranja" {S}/><path d="M34 -168 C70 -110 60 -40 16 -8 C70 -14 86 -60 76 -110 C70 -140 56 -160 34 -168 Z" fill="@linha" fill-opacity=".2"/><path d="M-50 -164 Q0 -200 50 -164 L22 -152 L0 -166 L-22 -152 Z" fill="@verdee" {S7}/><path d="M0 -180 V-204" {S}/>' + olhao(0, -100, .95, '@laranja'))
P['coracao'] = f'<path d="M0 34 C-60 -8 -40 -48 -14 -44 C-4 -42 0 -34 0 -28 C0 -34 4 -42 14 -44 C40 -48 60 -8 0 34 Z" fill="@magenta" {S7}/>'

# ---------------------------------------------------------------- cenarios da novela
def coqueiro(x, y, e): return g(f'translate({x} {y}) scale({e})', '<path d="M0 0 C10 -90 6 -170 30 -240" fill="none" stroke="@noite" stroke-width="26" stroke-linecap="round"/><path d="M30 -240 C-10 -300 -70 -290 -100 -240 C-60 -256 -20 -250 30 -240 C0 -330 -40 -350 -90 -350 C-40 -320 0 -290 30 -240 C60 -330 110 -340 150 -310 C100 -304 60 -280 30 -240 C90 -280 140 -250 150 -200 C110 -236 70 -244 30 -240 Z" fill="@noite"/>')
SET = ('<rect width="1280" height="720" fill="@roxo"/><path d="M0 250 H1280 V470 H0 Z" fill="@magenta" fill-opacity=".34"/><path d="M0 360 H1280 V470 H0 Z" fill="@laranja" fill-opacity=".42"/><circle cx="700" cy="250" r="118" fill="@creme"/><circle cx="660" cy="220" r="20" fill="@papel"/><circle cx="742" cy="286" r="28" fill="@papel"/>'
    '<path d="M0 470 Q300 390 640 450 T1280 430 V560 H0 Z" fill="@noite" fill-opacity=".85"/>' + coqueiro(90, 470, .8) + coqueiro(1190, 470, .9)
    + ''.join(f'<path d="M{x} 470 C{x-20} 500 {x-20} 530 {x} 556 H{x+34} C{x+54} 530 {x+54} 500 {x+34} 470 Z" fill="@cinzac" stroke="@cinzae" stroke-width="6"/>' for x in range(-20, 1290, 82))
    + f'<rect x="-10" y="444" width="1300" height="32" fill="@papel" {SC}/><rect x="-10" y="552" width="1300" height="30" fill="@papel" {SC}/><path d="M0 582 H1280 V720 H0 Z" fill="@vinho"/>' + ''.join(f'<path d="M{x} 582 L{x-90+i*18} 720" stroke="@linha" stroke-opacity=".35" stroke-width="6"/>' for i, x in enumerate(range(60, 1280, 128))))
svg('cen_novela', SET, titulo='A varanda da novela, com lua de papelao')
lg = 'POLPA E PECADO'
P['logo_novela'] = f'<path d="M-250 -62 Q0 -84 250 -62 L262 60 Q0 82 -262 60 Z" fill="@magenta" {S}/>' + txt(0, 16, lg, cabe(lg, 76, 450), '@papel') + txt(0, 54, 'ANTES DO ÚLTIMO CAPÍTULO', 28, '@amarelo')
P['parte2'] = f'<rect x="-230" y="-62" width="460" height="124" rx="62" fill="@amarelo" {S}/><path d="M-178 -30 L-132 0 L-178 30 Z" fill="@linha" {S7}/>' + txt(44, 28, 'PARTE 2?', 78)

# ---------------------------------------------------------------- B: o telefonema
t1, t2 = 'A encomenda chega hoje.', 'Ninguém pode saber do recheio.'
P['balao'] = f'<path d="M-350 -8 C-354 -96 -190 -112 0 -110 C190 -112 354 -94 350 -4 C348 74 190 96 10 94 C-60 94 -130 92 -190 82 L-290 140 L-262 66 C-322 48 -350 24 -350 -8 Z" fill="@papel" {S}/>' + txt(0, -16, t1, 54) + txt(0, 46, t2, cabe(t2, 54, 610))
P['fone'] = f'<rect x="-24" y="-54" width="48" height="104" rx="11" fill="@noite" {S7}/><rect x="-14" y="-40" width="28" height="66" fill="@azulc"/>'
t = 'SEXTA, 18h00'; w = larg(t, 36)
svg('visor_05', f'<g fill="none" stroke="@papel" stroke-width="7" stroke-linecap="round"><path d="M-600 -270 L-600 -324 L-546 -324 M600 -270 L600 -324 L546 -324 M-600 270 L-600 324 L-546 324 M600 270 L600 324 L546 324"/></g><rect x="-584" y="-318" width="{w+80:.0f}" height="54" rx="8" fill="@linha" fill-opacity=".82"/><text x="-566" y="-279" {F} font-size="36" fill="@papel">{t}</text><circle cx="{-584+w+50:.0f}" cy="-291" r="12" fill="@perigo"/>', '-640 -360 1280 720', 'Moldura da camera')

# ---------------------------------------------------------------- C: a silhueta de giz
svg('cena_giz', '<defs><clipPath id="cc"><rect x="-380" y="-250" width="760" height="500"/></clipPath></defs><rect x="-380" y="-250" width="760" height="500" fill="@carpete" stroke="@papel" stroke-width="16"/><g clip-path="url(#cc)"><path d="M-380 -250 H380 V-150 H-380 Z" fill="@paredes"/><path d="M-380 -150 H380 V-126 H-380 Z" fill="@carpetes"/><path d="M-300 -126 L-360 250 M-60 -126 L-80 250 M180 -126 L240 250" stroke="@carpetes" stroke-width="5"/><ellipse cx="0" cy="30" rx="290" ry="140" fill="@papel" fill-opacity=".16"/>'
    + g('translate(6 172) rotate(-10) scale(1.12)', f'<path d="{MO}" fill="none" stroke="@branco" stroke-width="12" stroke-dasharray="44 12 28 12" stroke-linecap="round"/><path d="M0 -250 C-40 -290 -96 -280 -130 -236 M0 -250 C40 -290 96 -280 130 -236 M0 -252 C-6 -290 8 -306 30 -312" fill="none" stroke="@branco" stroke-width="12" stroke-linecap="round"/>' + ''.join(f'<path d="M{x} {y} v14" stroke="@branco" stroke-width="10" stroke-linecap="round"/>' for x, y in ((-70, -190), (0, -200), (70, -190), (-46, -126), (46, -126), (0, -80))))
    + strass(196, 70, 1.5) + strass(-214, 90, 1.2) + f'<g stroke="@linha" stroke-width="7" stroke-linejoin="round"><path d="M250 100 L284 16 L318 100 Z M-338 66 L-308 -8 L-278 66 Z" fill="@amarelo"/></g>{txt(284, 90, "1", 40)}{txt(-308, 58, "2", 36)}'
    f'<g transform="rotate(-6)"><path d="M-420 176 L420 176 L420 222 L-420 222 Z" fill="@amarelo" stroke="@linha" stroke-width="7"/><text x="-350" y="212" {F} font-size="35" fill="@linha">NÃO MEXE, SÔ   ·   NÃO MEXE, SÔ   ·   NÃO MEXE, SÔ</text></g></g>', '-400 -270 800 540', 'A pista: giz em forma de morango')
def tarja(nome, tit, sub):
    s = open(ARTE + '/cenario/tarja_plantao.svg').read(); tam = min(76, 1190/larg(tit, 1))
    s = s.replace('font-size="76"', f'font-size="{tam:.0f}"').replace('QUEM MATOU A IMPRESSORA?', tit).replace('TODOS SÃO SUSPEITOS. O TONER ESTÁ FORAGIDO.', sub); open(f'pecas/{nome}.svg', 'w').write(s)
tarja('tarja_some', 'MORANGUILDA DESAPARECE', 'O QUIABO TEM ÁLIBI. O ÁLIBI É UMA COUVE.')
tarja('tarja_luto', 'LUTO OFICIAL DE TRÊS DIAS', 'O QUIABO, ABALADO, É CONSOLADO PELA COUVE.')

# ---------------------------------------------------------------- D: a porta
svg('cen_porta', '<rect width="1280" height="720" fill="@parede"/><path d="M0 330 H1280 V580 H0 Z" fill="@paredes"/><path d="M0 330 H1280" stroke="@cinzae" stroke-width="6"/><path d="M0 580 H1280 V720 H0 Z" fill="@cinzac"/><path d="M0 580 H1280" stroke="@cinzae" stroke-width="9"/><path d="M150 590 L60 720 M470 590 L430 720 M810 590 L850 720 M1130 590 L1220 720" stroke="@cinza" stroke-width="6"/>'
    f'<rect x="690" y="150" width="270" height="432" fill="@carpetes" {SC}/><path d="M690 582 L730 540 H960 V582 Z" fill="@carpete"/><path d="M676 582 V138 H974" fill="none" stroke="@madeiras" stroke-width="24"/>' + g('translate(440 262) rotate(-2)', f'<rect x="-160" y="-66" width="320" height="132" rx="10" fill="@papel" {SC}/>' + txt(0, -8, 'PODE ENTRAR.', cabe('PODE ENTRAR.', 56, 280)) + txt(0, 42, 'Tá aberta, sô.', 44, '@verdee')), titulo='O corredor, com a porta aberta')
svg('porta_frente', f'<path d="M960 0 H1280 V330 H960 Z" fill="@parede"/><path d="M960 330 H1280 V580 H960 Z" fill="@paredes"/><path d="M960 330 H1280 M960 580 H1280" stroke="@cinzae" stroke-width="7"/><path d="M960 584 H1280 V720 H960 Z" fill="@cinzac"/><path d="M1130 590 L1220 720" stroke="@cinza" stroke-width="6"/><path d="M962 138 H974 V582" fill="none" stroke="@madeiras" stroke-width="24"/><path d="M974 138 L1130 104 V636 L974 582 Z" fill="@madeira" {SC}/><path d="M1000 172 L1104 152 V330 L1000 330 Z M1000 372 H1104 V584 L1000 552 Z" fill="none" stroke="@madeiras" stroke-width="8"/><circle cx="1106" cy="356" r="14" fill="@amarelo" {SC}/>', titulo='O que passa na frente de quem entra')
def guarda(pele, peles, pelo): return (tubo('M20 -110 C50 -100 66 -92 84 -92', 30, '@noite') + f'<path d="M-64 0 C-80 -70 -66 -140 -20 -150 H26 C62 -140 74 -70 60 0 Z" fill="@noite" {S}/><path d="M-66 -30 H64 V-8 H-66 Z" fill="@linha"/><rect x="18" y="-32" width="26" height="26" rx="4" fill="@amarelo" {S7}/>'
    f'<path d="M-62 -210 C-62 -264 62 -264 66 -210 C78 -170 50 -138 4 -138 C-44 -138 -72 -170 -62 -210 Z" fill="{pele}" {S}/><path d="M-60 -216 C-66 -200 -62 -184 -54 -178 L-34 -190 L-32 -220 Z" fill="{pelo}" {S7}/><circle cx="22" cy="-206" r="17" fill="@branco" {S7}/><circle cx="54" cy="-206" r="14" fill="@branco" {S7}/><circle cx="28" cy="-205" r="6" fill="@linha"/><circle cx="58" cy="-205" r="6" fill="@linha"/><path d="M6 -232 L34 -222 M72 -232 L50 -222" {S}/>'
    f'<ellipse cx="50" cy="-184" rx="22" ry="17" fill="{peles}" {S7}/><path d="M20 -160 Q42 -170 64 -160" fill="none" {S7}/><path d="M-74 -232 C-84 -290 70 -300 78 -238 L112 -224 L108 -210 L-74 -216 Z" fill="@noite" {S}/><path d="M-74 -236 L78 -242 L80 -228 L-74 -218 Z" fill="@amarelo"/>' + tubo('M-20 -100 C-10 -70 20 -62 48 -66', 32, '@noite') + f'<ellipse cx="62" cy="-68" rx="22" ry="20" fill="{pele}" {S7}/>')
P['guarda1'] = guarda('@media', '@medias', '@linha'); P['guarda2'] = guarda('@clara', '@claras', '@madeiras')
P['gu_perna'] = tubo('M0 0 V56', 24, '@noite') + f'<path d="M-18 74 H42 C44 50 20 46 -14 48 Z" fill="@linha" {S7}/>'
P['ariete'] = f'<path d="M-330 -34 H290 V34 H-330 Z" fill="@madeira" {S}/><path d="M-300 -8 H250 M-240 14 H120" stroke="@madeiras" stroke-width="7" stroke-linecap="round"/><ellipse cx="292" rx="22" ry="38" fill="@creme" {S}/><ellipse cx="292" rx="9" ry="18" fill="none" stroke="@madeiras" stroke-width="5"/><path d="M-330 -34 Q-352 0 -330 34" fill="@madeiras" {S}/>'
P['quepe'] = f'<path d="M-74 14 C-84 -44 70 -54 78 8 L112 22 L108 36 L-74 30 Z" fill="@noite" {S}/><path d="M-74 10 L78 4 L80 18 L-74 28 Z" fill="@amarelo"/>'

# ---------------------------------------------------------------- o cachorro farejador (vira-lata, virado para a direita)
P['cao_perna'] = tubo('M0 0 V54', 17, '@madeira') + f'<path d="M-12 66 H26 C28 48 8 46 -10 50 Z" fill="@creme" {S7}/>'
P['cao_corpo'] = tubo('M-104 -40 C-140 -60 -146 -96 -128 -116', 13, '@madeira') + f'<path d="M-112 -20 C-116 -78 -60 -84 0 -78 C60 -84 116 -84 112 -24 C110 14 60 14 0 12 C-60 14 -108 16 -112 -20 Z" fill="@madeira" {S}/><path d="M-54 -82 H56 V6 Q0 18 -54 6 Z" fill="@amarelo" {S7}/>' + txt(1, -24, 'FARO', 42)
CAB = (f'<path d="M-66 -30 C-78 -104 -20 -124 20 -112 C52 -104 58 -74 62 -56 C96 -58 116 -44 112 -22 C108 6 60 14 16 10 C-30 10 -60 4 -66 -30 Z" fill="@madeira" {S}/><path d="M58 -54 C92 -56 112 -44 108 -24 C104 0 60 8 28 4 C40 -10 44 -36 58 -54 Z" fill="@creme"/><path d="M-22 -104 C-60 -124 -98 -86 -92 -28 C-88 -8 -66 -4 -56 -22 C-46 -44 -44 -76 -22 -104 Z" fill="@madeiras" {S}/><ellipse cx="104" cy="-46" rx="18" ry="14" fill="@linha"/>')
P['cao_cab'] = CAB + f'<circle cx="16" cy="-66" r="20" fill="@branco" {S7}/><circle cx="22" cy="-65" r="8" fill="@linha"/><path d="M-4 -94 Q14 -106 32 -96" fill="none" {S7}/><path d="M50 -10 Q74 2 96 -14" fill="none" {S7}/>'
P['cao_choro'] = CAB + f'<path d="M-6 -62 Q14 -84 34 -60 M-6 -86 Q12 -106 34 -102" fill="none" {S7}/><path d="M50 -4 Q70 -22 94 -8" fill="none" {S7}/><path d="M6 -56 C-4 -34 0 -22 12 -22 C24 -22 24 -38 6 -56 Z M38 -44 C30 -24 32 -14 42 -14 C52 -14 52 -28 38 -44 Z" fill="@azulc" {S7}/>'
P['cao_feliz'] = tubo('M-10 -30 C-70 20 -140 80 -260 190', 84, '@madeira') + '<path d="M-84 -30 L-16 56 L-40 78 L-110 -8 Z" fill="@amarelo" stroke="@linha" stroke-width="7" stroke-linejoin="round"/>' + CAB + f'<path d="M-6 -62 Q14 -86 34 -60" fill="none" {S7}/><path d="M46 -12 Q70 16 100 -14 Z" fill="@vinho" {S7}/>'
P['cao_lingua'] = f'<path d="M-6 -14 C30 -26 74 -30 92 -12 C100 4 86 18 66 16 C40 14 14 18 -6 14 Z" fill="@magenta" {S7}/><path d="M4 0 H66" stroke="@vinho" stroke-width="6" stroke-linecap="round"/>'
P['cao_senta'] = tubo('M-70 -20 C-110 -10 -130 -30 -128 -56', 14, '@madeira') + f'<path d="M-80 0 C-90 -70 -50 -150 20 -160 C64 -150 70 -60 60 0 Z" fill="@madeira" {S}/><path d="M-14 -130 C10 -112 40 -112 60 -128 L62 -40 Q24 -26 -30 -44 Z" fill="@amarelo" {S7}/>' + tubo('M34 -40 V-10', 20, '@madeira') + f'<path d="M20 6 H70 C70 -18 40 -20 22 -14 Z M-84 6 H-10 C-10 -24 -60 -26 -80 -16 Z" fill="@creme" {S7}/>' + g('translate(18 -150) rotate(12) scale(1.15)', P['cao_choro'])

# ---------------------------------------------------------------- F: os dedos que apontam, a boca cheia, o strass no dente
def aponta(manga, pele): return tubo('M-420 40 C-300 30 -230 14 -150 0', 74, manga) + f'<path d="M-166 -46 L-138 -44 L-134 42 L-160 46 Z" fill="@papel" {S7}/>' + tubo('M-60 -12 L-8 -10', 20, pele) + f'<path d="M-134 -34 C-100 -46 -62 -42 -56 -20 C-48 0 -52 34 -84 38 C-110 42 -130 38 -134 30 Z" fill="{pele}" {S}/><path d="M-84 6 H-56 M-84 22 H-60" stroke="@linha" stroke-width="6" stroke-linecap="round"/>'
P['aponta_noite'] = aponta('@noite', '@media'); P['aponta_azul'] = aponta('@azulc', '@clara')
P['pata'] = tubo('M-420 50 C-300 40 -200 20 -90 4', 64, '@madeira') + f'<path d="M-104 -44 C-50 -58 0 -40 2 -4 C2 34 -50 52 -100 44 C-120 20 -120 -20 -104 -44 Z" fill="@creme" {S}/><path d="M-34 -26 H-4 M-40 2 H0 M-36 26 H-8" stroke="@linha" stroke-width="6" stroke-linecap="round"/>'
P['ge_cheia'] = ''.join(f'<ellipse cx="{k*72}" rx="66" ry="58" fill="@clara" stroke="@linha" stroke-width="8"/><ellipse cx="{k*84}" cy="6" rx="32" ry="22" fill="@perigo" fill-opacity=".28"/>' for k in (-1, 1)) + '<rect x="-40" y="-46" width="80" height="92" fill="@clara"/><path d="M-22 26 q11 -12 22 0 q11 12 22 0" fill="none" stroke="@linha" stroke-width="8" stroke-linecap="round"/>'
P['ge_sorriso'] = '<path d="M-62 -20 Q0 -8 64 -20 Q56 40 0 40 Q-54 40 -62 -20 Z" fill="@vinho" stroke="@linha" stroke-width="8" stroke-linejoin="round"/><path d="M-54 -16 Q0 -4 56 -16 L52 8 Q0 18 -50 8 Z" fill="@papel" stroke="@linha" stroke-width="5"/><path d="M-20 -10 V12 M14 -9 V12" stroke="@linha" stroke-width="4"/>'
P['ge_fecha'] = f'<path d="M-30 0 Q0 -8 32 0" fill="none" {S}/>'
P['dente'] = strass(0, 0, 1)
P['melado'] = f'<path d="M-70 -8 C-50 -22 -20 -14 -6 -8 C10 -18 30 -10 40 0 C38 12 28 10 24 22 C18 32 8 24 8 12 C-6 10 -14 14 -18 34 C-24 46 -36 40 -34 26 C-34 14 -56 14 -70 -8 Z" fill="@madeira" {S7}/><path d="M-48 -8 Q-30 -12 -16 -6" stroke="@amarelo" stroke-width="5" fill="none" stroke-linecap="round"/>'
P['farelo'] = f'<path d="M-9 -6 L6 -9 L10 5 L-5 9 Z" fill="@madeira" stroke="@linha" stroke-width="4" stroke-linejoin="round"/>'

# ---------------------------------------------------------------- G: a coletiva do quiabo
svg('cen_luto', '<rect width="1280" height="720" fill="@azulc"/><g fill="@branco" fill-opacity=".8"><ellipse cx="560" cy="110" rx="90" ry="22"/><ellipse cx="600" cy="92" rx="50" ry="26"/><ellipse cx="1130" cy="300" rx="90" ry="20"/></g><path d="M0 400 Q300 300 640 390 T1280 350 V720 H0 Z" fill="@parede"/><path d="M0 500 Q400 440 800 490 T1280 470 V720 H0 Z" fill="@paredes"/><path d="M1130 720 V40" stroke="@cinzae" stroke-width="18" stroke-linecap="round"/><circle cx="1130" cy="36" r="16" fill="@amarelo" stroke="@cinzae" stroke-width="6"/>', titulo='A praca, de luto')
P['bandeira'] = f'<path d="M0 -84 C50 -110 90 -58 140 -84 V70 C90 96 50 44 0 70 Z" fill="@papel" {SC}/>' + g('translate(70 54) scale(.42)', f'<path d="{MO}" fill="@perigo" stroke="@linha" stroke-width="14"/>' + g('translate(0 -254) scale(1.04)', P['cabinho'])) + '<path d="M0 -84 L46 -98 L0 -36 Z" fill="@linha"/>'
P['retrato'] = (f'<path d="M-40 150 L-110 330 M40 150 L110 330" stroke="@linha" stroke-width="22" stroke-linecap="round"/><path d="M-40 150 L-110 330 M40 150 L110 330" stroke="@madeiras" stroke-width="10" stroke-linecap="round"/><rect x="-150" y="-190" width="300" height="370" rx="10" fill="@madeira" {S}/><rect x="-124" y="-164" width="248" height="318" fill="@creme" {S7}/>'
    + g('translate(0 116) scale(.78)', P['mo_corpo'] + P['mo_olhos'] + f'<path d="M-24 -124 Q0 -98 24 -124" fill="none" {S}/>') + '<path d="M60 -194 H154 V-96 Z" fill="@linha"/>')
def mic(x, y, r, c): return g(f'translate({x} {y}) rotate({r})', f'<path d="M0 0 V190" stroke="@linha" stroke-width="30"/><path d="M0 0 V190" stroke="@cinzae" stroke-width="16"/><rect x="-26" y="26" width="52" height="38" rx="6" fill="{c}" {S7}/><ellipse cy="-8" rx="28" ry="34" fill="@cinza" {S7}/><path d="M-22 -18 H22 M-26 -2 H26" stroke="@linha" stroke-width="4"/>')
P['mics'] = mic(-120, 14, 24, '@magenta') + mic(-46, -6, 8, '@azul') + mic(36, -4, -8, '@laranja') + mic(112, 16, -24, '@roxo')

# ---------------------------------------------------------------- H: a sentenca. O martelo da Justica e uma colher de pau
P['sentenca'] = (f'<path d="M-400 -250 L396 -262 L404 250 L-394 258 Z" fill="@papel" {S}/><path d="M-360 -140 H360" stroke="@linha" stroke-width="6"/>' + txt(0, -168, 'SENTENÇA', 70) + txt(0, -84, 'A novela já foi vendida para 90 países.', cabe('A novela já foi vendida para 90 países.', 44, 700), '@cinzae')
    + txt(0, 40, 'QUEM COMEU,', 116, '@vinho') + txt(0, 150, 'SUBSTITUI.', 116, '@vinho') + '<path d="M-340 206 C-300 176 -280 226 -240 200 S-180 206 -150 196" fill="none" stroke="@azul" stroke-width="7" stroke-linecap="round"/>')
P['colher'] = tubo('M0 0 L-330 0', 26, '@madeira') + f'<ellipse cx="-392" rx="84" ry="62" fill="@madeira" {S}/><ellipse cx="-396" cy="-4" rx="56" ry="38" fill="@madeiras" stroke="@linha" stroke-width="6"/>' + tubo('M120 60 L30 6', 74, '@linha') + f'<path d="M44 -36 L72 34 L40 50 L6 -18 Z" fill="@papel" {S7}/><path d="M-60 -26 C-20 -44 24 -34 32 -2 C30 32 -20 40 -58 28 Z" fill="@media" {S}/><path d="M-56 -8 H-24 M-56 10 H-26" stroke="@linha" stroke-width="6" stroke-linecap="round"/>'

# ---------------------------------------------------------------- I, J: o chefe no papel da vida dele
MG = 'M0 26 C-130 26 -306 -130 -296 -280 C-286 -384 -150 -392 0 -366 C150 -392 286 -384 296 -280 C306 -130 130 26 0 26 Z'
def manga(k): return tubo(f'M{k*262} -286 C{k*350} -240 {k*356} -140 {k*250} -112', 50, '@perigo') + f'<path d="M{k*262} -146 L{k*238} -142 L{k*240} -76 L{k*268} -80 Z" fill="@verde" {S7}/><ellipse cx="{k*214}" cy="-110" rx="36" ry="30" fill="@clara" {S}/><path d="M{k*192} -122 v18 M{k*210} -128 v22" stroke="@linha" stroke-width="6" stroke-linecap="round"/>'
P['mg_corpo'] = (tubo('M-62 0 V62', 34, '@verde') + tubo('M62 0 V62', 34, '@verde') + f'<path d="M-134 96 C-134 58 -80 54 -38 66 V96 Z M134 96 C134 58 80 54 38 66 V96 Z" fill="@linha" {S7}/>' + f'<path d="{MG}" fill="@perigo" {S}/><path d="M210 -372 C262 -220 160 -50 20 14 C150 10 292 -140 288 -280 C286 -336 252 -362 210 -372 Z" fill="@vinho" fill-opacity=".6"/>'
    + ''.join(semente(x, y, r, 1.6) for x, y, r in ((-190, -190, -8), (-120, -110, -8), (-50, -200, 0), (66, -196, 4), (130, -116, 10), (196, -200, 10), (-56, -46, -6), (56, -42, 6))) + strass(0, -120, 1.6) + manga(-1) + manga(1))
P['mg_gola'] = f'<path d="M0 -40 C70 -50 150 -40 206 -8 C176 4 160 22 160 48 C124 26 98 28 74 42 C60 60 34 72 0 92 C-34 72 -60 60 -74 42 C-98 28 -124 26 -160 48 C-160 22 -176 4 -206 -8 C-150 -40 -70 -50 0 -40 Z" fill="@verde" {S}/><path d="M0 -10 V62 M-60 -6 C-90 2 -110 8 -136 18 M60 -6 C90 2 110 8 136 18" fill="none" stroke="@verdee" stroke-width="7" stroke-linecap="round"/>'
P['ge_tedio'] = '<g stroke="@linha" stroke-width="7"><ellipse cx="-46" cy="0" rx="36" ry="38" fill="@branco"/><ellipse cx="42" cy="0" rx="33" ry="36" fill="@branco"/></g><circle cx="-46" cy="10" r="9" fill="@linha"/><circle cx="42" cy="10" r="9" fill="@linha"/><path d="M-83 2 C-80 -52 -12 -52 -9 2 Z M8 2 C11 -50 74 -50 76 2 Z" fill="@claras" stroke="@linha" stroke-width="7" stroke-linejoin="round"/>'
def placar(n): return f'<rect x="-150" y="-62" width="300" height="124" rx="12" fill="@noite" {S}/>' + txt(0, -14, 'TRAIÇÃO Nº', 42, '@papel') + txt(0, 46, n, 62, '@amarelo')
for i, n in enumerate(('4.310', '4.311', '4.314')): P[f'placar{i}'] = placar(n)
P['trofeu'] = tubo('M430 60 C330 50 240 20 150 6', 80, '@roxo') + f'<path d="M168 -48 L138 -44 L134 50 L166 56 Z" fill="@papel" {S7}/><path d="M-50 84 H50 V116 H-50 Z" fill="@linha" {S}/><path d="M-9 84 L-7 -40 H7 L9 84 Z" fill="@amarelo" {S7}/><ellipse cy="-92" rx="44" ry="60" fill="@amarelo" {S}/><ellipse cy="-90" rx="28" ry="42" fill="@laranja" stroke="@linha" stroke-width="5"/><path d="M-14 -104 Q-10 -120 2 -122" fill="none" stroke="@papel" stroke-width="9" stroke-linecap="round"/><path d="M134 -26 C90 -40 20 -30 -20 -14 C-30 4 -20 18 0 18 C-14 30 0 44 20 40 C60 50 110 46 134 34 Z" fill="@media" {S}/>'
P['lagrima'] = f'<path d="M0 -34 C22 -4 28 18 0 26 C-28 18 -22 -4 0 -34 Z" fill="@azulc" {S7}/><path d="M-10 6 Q-8 14 0 16" fill="none" stroke="@branco" stroke-width="6" stroke-linecap="round"/>'

# ---------------------------------------------------------------- folha unica das pecas, em grade
o = ''; col = 10; cel = 1000
for i, (k, d) in enumerate(P.items()): o += f'<g transform="translate({cel*(i % col)+cel//2} {cel*(i//col)+cel//2})"><g id="{k}">{d}</g></g>\n'
svg('extras', '\n' + o, f'0 0 {cel*col} {cel*((len(P)-1)//col+1)}', 'Pecas novas do final 5. Cada grupo com id e uma peca, com o pivo na propria origem')

# ---------------------------------------------------------------- a foto, limpa (foto_ruim.py suja)
def grupo(s, gid): i = s.index(f'<g id="{gid}"'); return s[i:len(s) - len(tira(s, gid)) + i]
G0 = open(ARTE + '/personagens/seu-geraldao.svg').read()
r = random.Random(5); gt = 'translate(684 120) scale(.84)'; H = lambda y: f'translate(1004 {120 + .84*y:.0f}) scale(.84)'
foto = ('<rect width="1280" height="720" fill="@parede"/><path d="M0 300 H1280 V520 H0 Z" fill="@paredes"/><path d="M0 520 H1280 V720 H0 Z" fill="@carpete"/><path d="M0 520 H1280" stroke="@carpetes" stroke-width="14"/>'
    + f'[[usar personagens/seu-geraldao.svg | {gt} | sem sombra_chao braco_E suor olhos sobrancelhas boca bigode nariz]]' + g('translate(1177 481) scale(-.84 .84)', '')
    + g(H(200), P['ge_tedio'].replace('cx="-46" cy="10"', 'cx="-64" cy="6"').replace('cx="42" cy="10"', 'cx="22" cy="6"')) + g(H(334), P['ge_cheia']) + f'<g transform="{gt}" {S}>{grupo(G0, "bigode")}{grupo(G0, "nariz")}</g>' + g(H(330), P['melado']) + g(H(74), P['cabinho'])
    + g('translate(250 632) scale(1.32)', P['cao_senta'])
    + g('translate(566 560)', f'<path d="M-150 -70 L-210 -130 L-60 -150 L0 -90 Z M150 -70 L206 -136 L70 -150 L0 -90 Z" fill="@madeira" {S}/><path d="M-150 -70 H150 V-20 H-150 Z" fill="@escuras" {S}/><path d="M-150 -40 H150 V90 H-150 Z" fill="@madeira" {S}/>' + g('translate(-70 26)', brilho(0, 0, .9, '@amarelo')) + g('translate(74 28)', strass(0, 0, 1.6)) + txt(0, 44, '?', 90))
    + ''.join(g(f'translate({r.randint(400, 830)} {r.randint(640, 690)}) rotate({r.randint(0, 90)}) scale({r.uniform(1.4, 2.4):.1f})', P['farelo']) for _ in range(16)))
svg('foto1', foto, titulo='A foto, limpa: caixa vazia, cachorro e um suspeito ao fundo')
print(len(P), 'pecas')
