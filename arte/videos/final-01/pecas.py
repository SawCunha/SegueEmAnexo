#!/usr/bin/env python3
"""Desenha as pecas novas do final 1 em SVG (pecas/*.svg). Cores so da paleta. Rode por refaz.sh.
extras.svg: cada grupo com id e uma peca, com o pivo na propria origem. As funcoes de monta_svg.py colam personagens nas fotos."""
import os, random, re, sys
from PIL import ImageFont
AQUI = os.path.dirname(os.path.abspath(__file__)); ARTE = os.path.dirname(os.path.dirname(AQUI)); os.chdir(AQUI)
sys.path.insert(0, ARTE + '/ferramentas')
from monta_svg import comp, tira
F = 'font-family="IBM Plex Sans Condensed" font-weight="bold"'
FT = '/usr/share/fonts/truetype/ibm-plex/IBMPlexSansCondensed-Bold.ttf'
S = 'stroke="@linha" stroke-width="9" stroke-linejoin="round" stroke-linecap="round"'
def larg(t, tam): return ImageFont.truetype(FT, 100).getlength(t) * tam / 100
def txt(x, y, t, tam, cor='@linha', extra=''): return f'<text x="{x}" y="{y}" text-anchor="middle" {F} font-size="{tam}" fill="{cor}" {extra}>{t}</text>'
def svg(nome, corpo, vb='0 0 1280 720', titulo=''):
    w, h = vb.split()[2:]
    open(f'pecas/{nome}.svg', 'w').write(comp(f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="{vb}" width="{w}" height="{h}"><title>{titulo}</title>{corpo}</svg>'))
P = {}                                        # nome: desenho
def leg(nome, t, tam=54, cor='@papel'):
    w = larg(t, tam) + 72; P[nome] = f'<rect x="{-w/2:.0f}" y="-42" width="{w:.0f}" height="84" rx="10" fill="@linha"/>' + txt(0, 19, t, tam, cor)
for a in (('leg_f1', 'FOTO 1: BORRÃO'), ('leg_f2', 'FOTO 2: DEDÃO'), ('leg_f3', 'FOTO 3: BACALHAU DA NORUEGA'), ('leg_2002', 'DESDE 2002, O QUE ELE COME ELIMINA O BRASIL'),
          ('leg_final', 'FINAL DA COPA. 49 DO SEGUNDO TEMPO.'), ('leg_azeitona', 'UMA AZEITONA.', 64, '@amarelo')): leg(*a)

# ---------------------------------------------------------------- a laje
def casas():
    r = random.Random(3); o = ''; x = -20
    while x < 1300:
        w = r.randint(90, 170); h = r.randint(60, 150); c = r.choice(('@creme', '@parede', '@paredes', '@cinzac'))
        o += f'<path d="M{x} 440 V{440-h} H{x+w} V440 Z" fill="{c}"/>' + (f'<path d="M{x-8} {440-h} L{x+w/2:.0f} {400-h} L{x+w+8} {440-h} Z" fill="@claras"/>' if r.random() < .5 else f'<rect x="{x+w*.3:.0f}" y="{412-h}" width="44" height="28" rx="6" fill="@azul"/>')
        o += f'<rect x="{x+w*.35:.0f}" y="{440-h+22}" width="26" height="28" fill="@carpete"/>'; x += w - 4
    return o
LAJE = ('<rect width="1280" height="720" fill="@azulc"/><path d="M0 330 Q240 230 520 320 T1280 260 V460 H0 Z" fill="@paredes"/>'
    f'<g stroke="@cinza" stroke-width="6" stroke-linejoin="round">{casas()}</g>'
    '<path d="M0 500 H1280 V720 H0 Z" fill="@cinzac"/><path d="M0 610 H1280 M260 500 L160 720 M640 500 V720 M1020 500 L1120 720" stroke="@cinza" stroke-width="5"/>'
    '<path d="M0 424 H1280 V512 H0 Z" fill="@claras"/><path d="M0 408 H1280 V434 H0 Z" fill="@cinzac"/>'
    '<path d="M0 470 H1280 M80 434 V470 M240 434 V470 M400 434 V470 M560 434 V470 M720 434 V470 M880 434 V470 M1040 434 V470 M1200 434 V470 M160 470 V512 M320 470 V512 M480 470 V512 M640 470 V512 M800 470 V512 M960 470 V512 M1120 470 V512" stroke="@cinzac" stroke-width="6"/>'
    '<path d="M0 408 H1280 M0 512 H1280" stroke="@cinzae" stroke-width="6"/>')
svg('cen_laje', LAJE, titulo='Laje da padaria')
P['faixa_hexa'] = ('<path d="M0 0 Q220 46 440 0" fill="none" stroke="@linha" stroke-width="6"/>' + ''.join(
    f'<g transform="translate({x} {y})"><path d="M-46 0 H46 L0 112 Z" fill="{c}" {S}/>{txt(0, 56, l, 60, k)}</g>' for x, y, l, c, k in ((60, 12, 'H', '@verde', '@papel'), (166, 23, 'E', '@amarelo', '@linha'), (272, 23, 'X', '@verde', '@papel'), (378, 12, 'A', '@amarelo', '@linha'))))
P['tv'] = (f'<g {S}><path d="M-130 0 V-96 H130 V0 Z" fill="@laranja"/><path d="M-130 -64 H130 M-130 -32 H130 M-44 -96 V0 M44 -96 V0" stroke-width="7"/>'
    '<path d="M-60 -372 L-96 -424 M-20 -372 L30 -424" stroke-width="8"/><rect x="-190" y="-376" width="380" height="280" rx="24" fill="@vinho"/><rect x="-168" y="-354" width="282" height="232" rx="18" fill="@verde"/><circle cx="152" cy="-316" r="17" fill="@creme" stroke-width="6"/><circle cx="152" cy="-264" r="17" fill="@creme" stroke-width="6"/><path d="M136 -206 H168 M136 -184 H168 M136 -162 H168" stroke-width="6"/></g>'
    '<path d="M-164 -340 Q-164 -350 -150 -350 H96 Q110 -350 110 -340 V-250 H-164 Z" fill="@verdee"/><path d="M-164 -250 H110" stroke="@papel" stroke-width="5"/>'
    '<path d="M-116 -250 V-326 H62 V-250 M-116 -326 L-100 -262 H46 L62 -326" fill="none" stroke="@papel" stroke-width="8" stroke-linejoin="round"/><path d="M-90 -322 V-264 M-60 -322 V-264 M-27 -322 V-264 M6 -322 V-264 M36 -322 V-264 M-110 -304 H56 M-106 -284 H52" stroke="@papel" stroke-opacity=".5" stroke-width="3"/><ellipse cx="-27" cy="-150" rx="16" ry="5" fill="@papel"/>')
P['goleiro'] = f'<g stroke="@linha" stroke-width="5" stroke-linejoin="round" stroke-linecap="round"><path d="M-14 -34 L-32 -58 M14 -34 L32 -58" stroke-width="13"/><path d="M-14 -34 L-32 -58 M14 -34 L32 -58" stroke="@laranja" stroke-width="6"/><path d="M-9 0 V-14 M9 0 V-14" stroke-width="9"/><rect x="-16" y="-42" width="32" height="32" rx="7" fill="@laranja"/><circle cy="-54" r="14" fill="@media"/></g>'
P['bola'] = f'<g stroke="@linha" stroke-width="8" stroke-linejoin="round" stroke-linecap="round"><circle r="46" fill="@branco"/><path d="M-14 -16 L12 -20 L22 4 L2 20 L-20 6 Z" fill="@cinzae" stroke-width="6"/><path d="M12 -20 L20 -40 M22 4 L44 8 M2 20 L4 44 M-20 6 L-42 14 M-14 -16 L-28 -34" stroke-width="6"/></g>'
P['grelha'] = (f'<g {S}><path d="M-74 -96 L-96 0 M74 -96 L96 0" stroke-width="14"/><path d="M-132 -176 H132 C132 -112 84 -78 0 -78 C-84 -78 -132 -112 -132 -176 Z" fill="@cinzae"/><path d="M-150 -178 H150" stroke-width="14"/>'
    '<path d="M-116 -190 H-10 M22 -190 H124" stroke-width="6"/><rect x="-106" y="-206" width="26" height="26" rx="6" fill="@medias" stroke-width="6"/><rect x="-74" y="-206" width="26" height="26" rx="6" fill="@medias" stroke-width="6"/><rect x="-42" y="-206" width="26" height="26" rx="6" fill="@verde" stroke-width="6"/><path d="M34 -196 Q70 -222 106 -196 Q70 -176 34 -196 Z" fill="@vinho" stroke-width="6"/></g>')
P['freezer'] = f'<g {S}><path d="M-130 -4 V6 M130 -4 V6" stroke-width="20"/><rect x="-160" y="-222" width="320" height="222" rx="14" fill="@branco"/><path d="M118 -216 H146 Q154 -216 154 -206 V-14 Q154 -6 146 -6 H118 Z" fill="@cinzac" stroke="none"/><rect x="-172" y="-262" width="344" height="48" rx="14" fill="@cinzac"/><path d="M-34 -222 H34" stroke-width="13"/></g>' + txt(-6, -84, 'GELO', 84, '@azul') + '<path d="M-120 -40 q14 -14 28 0 t28 0 t28 0" fill="none" stroke="@azulc" stroke-width="7"/>'
P['bacalhau'] = (f'<g {S}><path d="M150 0 L236 -58 Q224 0 240 54 Z" fill="@cinza"/><path d="M-40 -56 Q10 -108 74 -50 Z M-10 52 Q30 92 70 46 Z" fill="@cinza"/><path d="M-196 6 C-160 -60 -60 -74 40 -52 C100 -40 140 -20 166 0 C140 24 100 40 40 52 C-60 72 -160 56 -196 6 Z" fill="@cinza"/></g>'
    '<path d="M-186 12 C-110 30 60 30 150 4 C120 28 80 38 36 46 C-60 64 -150 52 -186 12 Z" fill="@papel"/><path d="M-92 -50 Q-66 0 -92 50" fill="none" stroke="@linha" stroke-width="7" stroke-linecap="round"/><path d="M-148 -22 l20 20 M-128 -22 l-20 20" stroke="@linha" stroke-width="7" stroke-linecap="round"/><g fill="@branco"><circle cx="-40" cy="-30" r="6"/><circle cx="0" cy="-14" r="6"/><circle cx="40" cy="-32" r="6"/><circle cx="84" cy="-14" r="6"/><circle cx="-20" cy="-50" r="5"/><circle cx="110" cy="6" r="5"/></g>')

# ---------------------------------------------------------------- o telefonema
t = 'NAO_ABRIR_churrasco_hexa_FINAL_2.zip'
w = larg(t, 46) + 130
P['aviso_zip'] = f'<rect x="{-w/2:.0f}" y="-44" width="{w:.0f}" height="88" rx="16" fill="@papel" {S}/><path d="M{-w/2+34:.0f} 10 V-14 a14 14 0 0 1 28 0 V18 a9 9 0 0 1 -18 0 V-10" fill="none" stroke="@linha" stroke-width="6" stroke-linecap="round"/>' + txt(30, 16, t, 46)
P['balao_abriu'] = f'<path d="M-196 -6 C-200 -84 -90 -100 0 -98 C110 -100 200 -78 198 -4 C196 66 104 84 6 82 C-30 82 -60 80 -86 74 L-196 128 L-142 52 C-180 38 -196 18 -196 -6 Z" fill="@papel" {S}/>' + f'<text x="0" y="16" text-anchor="middle" font-family="IBM Plex Sans Condensed" font-weight="300" font-style="italic" font-size="76" fill="@linha">Ocê abriu?</text>'
P['celular'] = f'<g {S}><rect x="-34" y="-72" width="68" height="144" rx="14" fill="@cinzae"/><rect x="-24" y="-56" width="48" height="104" rx="4" fill="@azulc" stroke-width="5"/></g>'
P['ge_sup'] = '<path d="M0 0 L0 122" fill="none" stroke="@linha" stroke-width="88" stroke-linecap="round"/><path d="M0 0 L0 122" fill="none" stroke="@noite" stroke-width="74" stroke-linecap="round"/>'
P['ge_ante'] = '<path d="M0 0 L0 76" fill="none" stroke="@linha" stroke-width="84" stroke-linecap="round"/><path d="M0 0 L0 76" fill="none" stroke="@noite" stroke-width="70" stroke-linecap="round"/><path d="M-37 82 L37 82 L34 116 L-34 116 Z" fill="@papel" stroke="@linha" stroke-width="7" stroke-linejoin="round"/>'
P['ge_junta'] = '<path d="M0 84 L0 122" fill="none" stroke="@noite" stroke-width="74" stroke-linecap="round"/>'
P['ge_palma'] = '<path d="M-24 -30 C-40 -6 -38 26 -14 36 C14 42 36 30 38 4 C38 -14 32 -26 24 -32 Z" fill="@clara" stroke="@linha" stroke-width="7" stroke-linejoin="round"/>'
P['ge_dedos'] = '<path d="M-32 -16 C-40 0 -36 24 -14 30 C12 36 32 22 32 0 C32 -14 18 -24 0 -24 C-14 -24 -26 -24 -32 -16 Z" fill="@clara" stroke="@linha" stroke-width="7" stroke-linejoin="round"/><path d="M-30 -4 H2 M-32 12 H0" stroke="@linha" stroke-width="6" stroke-linecap="round"/>'

# ---------------------------------------------------------------- o plantao
svg('cena_crime', '<defs><clipPath id="cc"><rect x="-380" y="-250" width="760" height="500"/></clipPath></defs><rect x="-380" y="-250" width="760" height="500" fill="@verdee" stroke="@papel" stroke-width="16"/><g clip-path="url(#cc)"><path d="M-380 -90 H380 V20 H-380 Z M-380 130 H380 V250 H-380 Z" fill="@verde" fill-opacity=".55"/><path d="M-380 -250 H380 V-90 H-380 Z" fill="@carpetes"/><path d="M-380 -90 H380" stroke="@papel" stroke-width="8"/>'
    '<path d="M-250 -90 V-222 H250 V-90" fill="none" stroke="@papel" stroke-width="14" stroke-linejoin="round"/><path d="M-200 -216 V-94 M-150 -216 V-94 M-100 -216 V-94 M-50 -216 V-94 M0 -216 V-94 M50 -216 V-94 M100 -216 V-94 M150 -216 V-94 M200 -216 V-94 M-244 -190 H244 M-244 -158 H244 M-244 -126 H244" stroke="@papel" stroke-opacity=".4" stroke-width="4"/>'
    '<ellipse cx="0" cy="66" rx="230" ry="100" fill="@papel" fill-opacity=".14"/><g fill="none" stroke="@branco" stroke-width="12" stroke-linecap="round" stroke-linejoin="round"><circle cy="50" r="78" stroke-dasharray="40 14 24 12"/><path d="M-22 26 L20 20 L36 56 L4 84 L-32 62 Z M20 20 L34 -12 M36 56 L66 62 M4 84 L6 116 M-32 62 L-62 74 M-22 26 L-44 -2" stroke-width="9"/></g>'
    f'<g stroke="@linha" stroke-width="7" stroke-linejoin="round"><path d="M190 120 L224 36 L258 120 Z M-300 50 L-270 -24 L-240 50 Z" fill="@amarelo"/></g>{txt(224, 110, "1", 40)}{txt(-270, 42, "2", 36)}'
    f'<g transform="rotate(-6)"><path d="M-420 176 L420 176 L420 222 L-420 222 Z" fill="@amarelo" stroke="@linha" stroke-width="7"/><text x="-350" y="212" {F} font-size="35" fill="@linha">NÃO MEXE, SÔ   ·   NÃO MEXE, SÔ   ·   NÃO MEXE, SÔ</text></g></g>', '-400 -270 800 540', 'Contorno de giz da bola')
s = open(ARTE + '/cenario/tarja_plantao.svg').read()
t = 'ALGUÉM SECOU A SELEÇÃO POR DENTRO'; s = s.replace('font-size="76"', f'font-size="{1190/larg(t, 1):.0f}"').replace('y="38"', 'y="36"').replace('QUEM MATOU A IMPRESSORA?', t).replace('O TONER ESTÁ FORAGIDO.', 'A BOLA ESTÁ FORAGIDA.')
open('pecas/tarja_plantao_1.svg', 'w').write(s)
svg('visor_laje', f'<g fill="none" stroke="@papel" stroke-width="7" stroke-linecap="round"><path d="M-600 -270 L-600 -324 L-546 -324 M600 -270 L600 -324 L546 -324 M-600 270 L-600 324 L-546 324 M600 270 L600 324 L546 324"/></g><rect x="-584" y="-318" width="{larg("LAJE DA PADARIA · OITAVAS DE FINAL", 36)+80:.0f}" height="54" rx="8" fill="@linha" fill-opacity=".82"/><text x="-566" y="-279" {F} font-size="36" fill="@papel">LAJE DA PADARIA · OITAVAS DE FINAL</text><circle cx="{-584+larg("LAJE DA PADARIA · OITAVAS DE FINAL", 36)+50:.0f}" cy="-291" r="12" fill="@perigo"/>', '-640 -360 1280 720', 'Moldura da camera da laje')

# ---------------------------------------------------------------- os recibos
CROIS = f'<g {S}><path d="M-108 34 C-116 -20 -60 -66 0 -66 C60 -66 116 -20 108 34 C102 54 78 48 70 30 C58 6 34 -4 0 -4 C-34 -4 -58 6 -70 30 C-78 48 -102 54 -108 34 Z" fill="@madeira"/><path d="M-34 -62 L-26 -6 M34 -62 L26 -6 M-78 -38 L-52 6 M78 -38 L52 6" stroke-width="7"/><path d="M-10 -50 H10 M-58 -40 L-46 -46 M50 -46 L60 -38" stroke="@creme" stroke-width="7"/></g>'
CHOC = f'<g {S}><rect x="-96" y="-62" width="192" height="104" rx="10" fill="@escuras"/><path d="M-48 -62 V42 M0 -62 V42 M48 -62 V42 M-96 -10 H96" stroke-width="6"/><path d="M-104 -4 L-70 -16 L-36 -2 L0 -16 L36 -2 L70 -16 L104 -4 V52 H-104 Z" fill="@roxo"/><path d="M-84 24 H84" stroke="@amarelo" stroke-width="8"/></g>'
def recibo(a, b, des):
    z = ' '.join(f'L{x} {(232, 256)[i % 2]}' for i, x in enumerate(range(196, -221, -26)))
    return (f'<path d="M-222 -246 H222 V256 {z} L-222 256 Z" fill="@papel" {S}/>' + txt(0, -176, a, 56) + '<path d="M-186 -146 H186" stroke="@cinza" stroke-width="6" stroke-dasharray="14 10"/>'
        f'<g transform="translate(0 -22)">{des}</g><path d="M-186 72 H186" stroke="@cinza" stroke-width="6" stroke-dasharray="14 10"/>' + txt(0, 144, b, 62) + '<path d="M-150 178 H60 M-150 200 H10 M110 178 H150 M110 200 H150" stroke="@cinza" stroke-width="7"/>')
P['recibo_fr'] = recibo('DIA DA FRANÇA', '1 CROISSANT', CROIS); P['recibo_be'] = recibo('DIA DA BÉLGICA', '1 CHOCOLATE', CHOC)
P['recibo_mini'] = f'<path d="M-90 -120 H90 V116 L68 104 L46 116 L22 104 L0 116 L-22 104 L-46 116 L-68 104 L-90 116 Z" fill="@creme" stroke="@linha" stroke-width="8" stroke-linejoin="round"/><path d="M-62 -84 H62 M-62 -52 H30 M-62 -20 H50 M-62 12 H16 M-62 60 H62" stroke="@cinza" stroke-width="9"/>'
P['croissant'] = CROIS
P['eliminou'] = f'<rect x="-140" y="-42" width="280" height="84" rx="12" fill="@papel" fill-opacity=".85" stroke="@vinho" stroke-width="10"/>' + txt(0, 19, 'ELIMINOU', 54, '@vinho')

# ---------------------------------------------------------------- segredo de Estado
svg('cen_cofre', '<rect width="1280" height="720" fill="@carpetes"/><path d="M0 0 H150 V720 H0 Z M300 0 H450 V720 H300 Z M600 0 H750 V720 H600 Z M900 0 H1050 V720 H900 Z M1200 0 H1280 V720 H1200 Z" fill="@carpete" fill-opacity=".45"/>'
    '<g stroke="@cinzae" stroke-width="8"><circle cx="800" cy="300" r="286" fill="@cinza"/><circle cx="800" cy="300" r="238" fill="@cinzac"/><path d="M800 40 V90 M800 510 V560 M540 300 H590 M1010 300 H1060 M616 116 L652 152 M984 116 L948 152 M616 484 L652 448 M984 484 L948 448" stroke-width="22" stroke-linecap="round"/></g><path d="M0 640 H1280 V720 H0 Z" fill="@noite"/>', titulo='O cofre onde ele almoca')
P['ordem'] = (f'<path d="M-176 -196 H176 L184 190 C60 204 -80 184 -182 198 Z" fill="@papel" {S}/><path d="M-150 -170 H150 V-112 H-150 Z" fill="@noite"/>' + txt(0, -127, 'ORDEM OFICIAL', 40, '@papel')
    + txt(0, -48, 'ATÉ 2030:', 66) + txt(0, 20, 'SÓ ARROZ,', 60) + txt(0, 84, 'FEIJÃO', 60) + txt(0, 148, 'E COUVE.', 60, '@verdee') + '<circle cx="0" cy="-196" r="13" fill="@amarelo" stroke="@linha" stroke-width="6"/>')
P['mesa_f'] = f'<path d="M-250 0 H250 V54 H-250 Z" fill="@madeira" {S}/><path d="M-222 54 H222 V150 H-222 Z" fill="@madeiras" {S}/>'
P['prato'] = (f'<g {S}><ellipse cy="6" rx="150" ry="30" fill="@branco"/><path d="M-112 0 C-108 -56 -30 -64 -14 0 Z" fill="@papel" stroke-width="7"/><path d="M-30 0 C-26 -46 52 -46 56 0 Z" fill="@escuras" stroke-width="7"/><path d="M34 0 C26 -30 40 -60 58 -44 C68 -74 96 -60 92 -40 C116 -46 122 -14 112 0 Z" fill="@verde" stroke-width="7"/></g>'
    '<path d="M-84 -26 l10 -6 M-60 -36 l10 4 M-58 -16 l10 -4 M-84 -10 l10 2" stroke="@cinza" stroke-width="5" stroke-linecap="round"/><path d="M-4 -18 q8 -6 14 0 M22 -22 q8 -6 14 0 M8 -30 q8 -4 12 0" fill="none" stroke="@media" stroke-width="5"/>')
P['garfo'] = f'<path d="M0 50 V-40" stroke="@linha" stroke-width="17" stroke-linecap="round"/><path d="M0 50 V-40" stroke="@cinzac" stroke-width="7" stroke-linecap="round"/><path d="M-30 -48 C-46 -76 -22 -100 -6 -86 C2 -112 36 -100 30 -78 C50 -70 40 -40 20 -42 C4 -34 -16 -34 -30 -48 Z" fill="@verde" {S}/><path d="M-14 -58 Q0 -74 18 -76" fill="none" stroke="@verdee" stroke-width="6"/>'
P['escorredor'] = f'<g {S}><path d="M-132 -6 H-108 M108 -6 H132" stroke-width="20"/><path d="M-112 4 C-112 -96 -60 -128 0 -128 C60 -128 112 -96 112 4 Q0 22 -112 4 Z" fill="@cinza"/><path d="M-30 -128 H30 V-144 H-30 Z" fill="@cinza" stroke-width="7"/></g><g fill="@linha"><circle cx="-60" cy="-52" r="7"/><circle cx="-28" cy="-46" r="7"/><circle cx="4" cy="-44" r="7"/><circle cx="36" cy="-46" r="7"/><circle cx="68" cy="-52" r="7"/><circle cx="-44" cy="-82" r="7"/><circle cx="-12" cy="-78" r="7"/><circle cx="20" cy="-78" r="7"/><circle cx="52" cy="-82" r="7"/></g>'
P['panela'] = f'<g {S}><path d="M120 -40 H236" stroke-width="28"/><path d="M122 -40 H234" stroke="@madeiras" stroke-width="13"/><path d="M-130 4 L-118 -108 Q0 -126 118 -108 L130 4 Q0 24 -130 4 Z" fill="@cinza"/><path d="M-96 -84 L-104 -20" stroke="@cinzac" stroke-width="10"/></g>'
P['colher'] = f'<path d="M0 40 V-120" stroke="@linha" stroke-width="28" stroke-linecap="round"/><ellipse cy="-150" rx="38" ry="50" fill="@madeira" {S}/><path d="M0 38 V-120" stroke="@madeira" stroke-width="13" stroke-linecap="round"/><ellipse cx="0" cy="-152" rx="20" ry="30" fill="@madeiras"/>'

# ---------------------------------------------------------------- a final
def torcida(preso):
    r = random.Random(11); o = ''
    for fila, (y, esc) in enumerate(((0, .82), (120, .95), (250, 1.1))):
        n = 11 - fila; dx = 1400 / n
        for i in range(n):
            x = -700 + dx*(i + .5) + r.randint(-14, 14); yy = y + r.randint(-14, 14); pele = r.choice(('@clara', '@media', '@medias', '@escura')); cab = r.choice(('@escuras', '@linha', '@cinzae', '@vaca'))
            cam = r.choice(('@amarelo', '@verde', '@creme', '@verde')); tipo = r.randint(0, 3); bra = r.random() < .45
            g = f'<g transform="translate({x:.0f} {yy}) scale({esc})" stroke="@cinzae" stroke-width="5" stroke-linejoin="round" stroke-linecap="round">'
            if bra and not preso: g += f'<path d="M-46 66 L-66 -34 M46 66 L66 -34" stroke-width="25"/><path d="M-46 66 L-66 -34 M46 66 L66 -34" stroke="{pele}" stroke-width="15"/>'
            g += f'<path d="M-62 190 C-66 90 -50 56 0 56 C50 56 66 90 62 190 Z" fill="{cam}"/>'
            if tipo == 1: g += f'<circle cy="-20" r="56" fill="{cab}"/>'
            g += f'<ellipse cy="8" rx="42" ry="50" fill="{pele}"/>'
            if tipo == 0: g += f'<path d="M-44 0 C-48 -60 48 -60 44 0 C30 -26 -30 -26 -44 0 Z" fill="{cab}"/>'
            if tipo == 2: g += f'<path d="M-46 -12 C-44 -64 44 -64 46 -12 Z" fill="{cam}"/><path d="M-46 -12 H70" stroke-width="9"/>'
            if tipo == 3: g += f'<path d="M-42 -4 C-50 -58 10 -70 44 -34 C40 -20 0 -26 -42 -4 Z" fill="{cab}"/>'
            if preso:
                d = 6 if x < 0 else -6
                g += f'<circle cx="-16" cy="4" r="15" fill="@branco" stroke-width="4"/><circle cx="16" cy="4" r="15" fill="@branco" stroke-width="4"/><circle cx="{-16+d}" cy="6" r="4.5" fill="@linha" stroke="none"/><circle cx="{16+d}" cy="6" r="4.5" fill="@linha" stroke="none"/><ellipse cy="36" rx="6" ry="8" fill="@vinho" stroke-width="3"/>'
            else: g += '<path d="M-24 4 q8 -10 16 0 M8 4 q8 -10 16 0" fill="none" stroke="@linha"/><path d="M-18 22 H18 Q16 46 0 46 Q-16 46 -18 22 Z" fill="@vinho" stroke-width="4"/>'
            o += g + '</g>'
    return o
P['torcida_a'] = torcida(False); P['torcida_b'] = torcida(True)
svg('cen_tribuna', '<rect width="1280" height="720" fill="@noite"/><path d="M0 0 H1280 V120 H0 Z" fill="@linha"/>', titulo='Fundo da tribuna')
svg('sombra_tribuna', '<rect width="1280" height="720" fill="@noite" fill-opacity=".42"/>', titulo='Escurece a torcida para o chefe aparecer')
P['parapeito'] = f'<path d="M-660 0 H660 V130 H-660 Z" fill="@cinzac" stroke="@cinzae" stroke-width="8"/><path d="M-660 0 H660 V24 H-660 Z" fill="@cinza" stroke="@cinzae" stroke-width="7"/>' + ''.join(f'<path d="M{x} 26 H{x+90} L{x+45} 92 Z" fill="{c}" stroke="@cinzae" stroke-width="6" stroke-linejoin="round"/>' for x, c in zip(range(-640, 640, 98), ('@verde', '@amarelo')*7))
def placar():
    return (f'<rect x="-270" y="-66" width="540" height="132" rx="14" fill="@linha" stroke="@cinza" stroke-width="8"/><g {F} font-size="38" fill="@papel" text-anchor="middle"><text x="-176" y="2">BRASIL</text><text x="162" y="2">PORTUGAL</text></g>'
        f'<rect x="-86" y="-48" width="56" height="70" rx="8" fill="@noite"/><rect x="0" y="-48" width="56" height="70" rx="8" fill="@noite"/>' + txt(-58, 9, '1', 62, '@amarelo') + txt(-15, 2, 'x', 36, '@papel') + txt(0, 54, '49 DO SEGUNDO TEMPO', 26, '@azulc'))
P['placar'] = placar()
for k in '01': P['gol' + k] = '<rect x="-28" y="-35" width="56" height="70" rx="8" fill="@noite"/>' + txt(0, 22, k, 62, '@amarelo')
P['garcom'] = (f'<g {S}><path d="M150 40 L520 60" stroke="@linha" stroke-width="86"/><path d="M150 40 L520 60" stroke="@papel" stroke-width="70"/><path d="M96 8 L142 2 L146 82 L100 80 Z" fill="@papel"/><path d="M102 14 C60 -2 20 4 14 20 C10 36 30 40 44 38 C40 56 62 70 104 72 Z" fill="@media" stroke-width="7"/><path d="M-170 -10 H170 L150 16 H-150 Z" fill="@cinzac"/></g>')
P['azeitona'] = f'<g transform="translate(0 78)"><path d="M0 -86 V10" stroke="@linha" stroke-width="13" stroke-linecap="round"/><path d="M0 -86 V10" stroke="@creme" stroke-width="5" stroke-linecap="round"/><ellipse rx="34" ry="28" fill="@verde" {S}/><circle cx="17" cy="2" r="8" fill="@vinho" stroke="@linha" stroke-width="5"/><path d="M-18 -10 Q-10 -18 0 -17" fill="none" stroke="@parede" stroke-width="6" stroke-linecap="round"/></g>'
def oliva(x, y): return f'<g transform="translate({x} {y})"><ellipse rx="26" ry="21" fill="@verde" stroke="@linha" stroke-width="6"/><circle cx="11" cy="2" r="6" fill="@vinho"/></g>'
P['vidro'] = (f'<g {S}><path d="M-84 -92 C-106 -76 -106 -60 -106 -40 V104 Q-106 126 -84 126 H84 Q106 126 106 104 V-40 C106 -60 106 -76 84 -92 Z" fill="@azulc"/></g>' + ''.join(oliva(x, y) for x, y in ((-66, -48), (-14, -58), (40, -52), (76, -30), (-40, -20), (18, -24), (-66, 100), (-16, 104), (34, 100), (74, 104)))
    + f'<path d="M-106 4 H106 V82 H-106 Z" fill="@papel" {S}/>' + txt(-15, 34, 'PRODUTO DE', 29) + txt(-15, 69, 'PORTUGAL', 36, '@verdee') + f'<path d="M-92 -130 H92 V-90 H-92 Z" fill="@amarelo" {S}/><path d="M-88 -60 V-14" stroke="@branco" stroke-width="9" stroke-linecap="round"/>')
P['balao_port'] = f'<path d="M-236 -8 C-240 -74 -130 -92 0 -90 C140 -92 240 -70 238 -6 C236 52 130 72 60 74 L206 126 L-30 76 C-160 72 -234 50 -236 -8 Z" fill="@papel" {S}/>' + txt(0, 13, 'Produto de Portugal.', 50)
P['ge_mast_a'] = f'<path d="M-46 6 Q-20 -12 6 0 Q24 8 38 -2" fill="none" {S}/>'
P['ge_mast_b'] = f'<path d="M-34 -4 Q-10 10 14 0 Q34 -10 50 8" fill="none" {S}/><path d="M-26 26 Q8 36 36 26" fill="none" stroke="@linha" stroke-width="6" stroke-linecap="round"/>'
P['ge_parou'] = f'<path d="M-30 0 H36" fill="none" {S}/>'
P['ge_bochecha'] = '<ellipse rx="42" ry="38" fill="@clara"/><path d="M-10 -37 C-52 -34 -56 32 -8 38" fill="none" stroke="@linha" stroke-width="9" stroke-linecap="round"/><ellipse cx="-6" cy="0" rx="20" ry="15" fill="@claras" fill-opacity=".7"/>'
P['ge_gostoso'] = f'<g fill="none" stroke="@linha" stroke-width="13" stroke-linecap="round"><path d="M-82 10 Q-46 -34 -10 8 M10 8 Q44 -34 78 10"/></g>'

# ---------------------------------------------------------------- folha unica das pecas, em grade
o = ''; col = 6; cel = 760
for i, (k, d) in enumerate(P.items()): o += f'<g transform="translate({cel*(i % col)+cel//2} {cel*(i//col)+cel//2})"><g id="{k}">{d}</g></g>\n'
svg('extras', '\n' + o, f'0 0 {cel*col} {cel*((len(P)-1)//col+1)}', 'Pecas novas do final 1. Cada grupo com id e uma peca, com o pivo na propria origem')

# ---------------------------------------------------------------- as fotos, limpas (fotos.py suja)
def cola(arq, t, sem='', troca=()):
    s = comp(f'[[usar {arq} | {t} | sem {sem}]]')
    for a, b in troca: s = s.replace(a, b)
    return s
V = 'videos/final-01/pecas/'
AMARELA = (('#9cc9e3', '#ffc928'), ('#3f78b5', '#f58a2b')); JATOS = 'olhos_choro olhos_marejados olhos_nervosos pupilas sobrancelhas_choro boca_choro boca_tremida gota faixa cravo'
tz = cola('personagens/toezim.svg', 'translate(10 60) scale(.74)', 'sombra_chao braco_E olhos sobrancelhas boca bone', AMARELA) + cola(V+'toezim_extras.svg', 'translate(10 60) scale(.74)', 'braco_baixo braco_meio braco_alto braco_peito') + cola(V+'geraldao_extras.svg', 'translate(90 108) scale(.42)', JATOS)
mi = cola('personagens/minino.svg', 'translate(352 176) scale(.72)', 'sombra_chao boca braco_E') + f'<g transform="translate(539 452) scale(.6)"><path d="M-66 -34 C-42 -48 42 -48 64 -34 C88 0 58 36 0 36 C-58 36 -88 0 -66 -34 Z" fill="@vinho" {S}/></g>' + cola(V+'geraldao_extras.svg', 'translate(330 294) scale(.55)', JATOS)
gt = 'translate(740 180) scale(.66)'
# so bigode e nariz por cima do peixe
g0 = open(ARTE + '/personagens/seu-geraldao.svg').read()
gx = open('pecas/geraldao_extras.svg').read()
def grupo(s, gid):
    i = s.index(f'<g id="{gid}"'); return s[i:len(s) - len(tira(s, gid)) + i]
ge = (cola('personagens/seu-geraldao.svg', gt, 'sombra_chao pernas braco_D braco_E boca bigode nariz suor olhos sobrancelhas') + f'<g transform="{gt}">{grupo(gx, "olhos_nervosos")}{grupo(gx, "sobrancelhas_choro")}<g transform="translate(-17 6)">{grupo(gx, "pupilas")}</g></g>' + f'<g transform="translate(1000 406) scale(.86) rotate(-4)">{P["bacalhau"]}</g>'
    + f'<g transform="{gt}" {S}>{grupo(g0, "bigode")}{grupo(g0, "nariz")}</g>' + ''.join(f'<g transform="translate({x} {y}) scale({e} .9)">{P["ge_dedos"]}</g>' for x, y, e in ((874, 426, .9), (1118, 414, -.9)))
    + f'<g transform="translate(990 790) scale(1.02 1.12)">{P["freezer"]}</g>')
faixa = f'<g transform="translate(470 96) rotate(7)">{P["faixa_hexa"]}</g>'
svg('foto3', LAJE + faixa + ge + mi + tz, titulo='Foto 3, limpa: a laje chora, e o chefe come bacalhau')
svg('foto1', LAJE + faixa + mi + tz, titulo='Foto 1, limpa: so vira borrao em fotos.py')
