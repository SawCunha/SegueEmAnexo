#!/usr/bin/env python3
"""Desenha as pecas novas do final 3 em pecas/*.svg. Cores so da paleta. Rode por refaz.sh.
extras.svg: cada grupo com id e uma peca, com o pivo na propria origem. foto1.svg vira a foto pessima no refaz.sh."""
import os, random, sys
from PIL import ImageFont
AQUI = os.path.dirname(os.path.abspath(__file__)); ARTE = os.path.dirname(os.path.dirname(AQUI)); os.chdir(AQUI)
sys.path.insert(0, ARTE + '/ferramentas')
from monta_svg import comp
from partes import _acha
F = 'font-family="IBM Plex Sans Condensed" font-weight="bold"'
FT = '/usr/share/fonts/truetype/ibm-plex/IBMPlexSansCondensed-Bold.ttf'
S = 'stroke="@linha" stroke-width="9" stroke-linejoin="round" stroke-linecap="round"'
def larg(t, tam): return ImageFont.truetype(FT, 100).getlength(t) * tam / 100
def txt(x, y, t, tam, cor='@linha', extra='', anc='middle'): return f'<text x="{x}" y="{y}" text-anchor="{anc}" {F} font-size="{tam}" fill="{cor}" {extra}>{t}</text>'
def svg(nome, corpo, vb='0 0 1280 720', titulo=''):
    w, h = vb.split()[2:]
    open(f'pecas/{nome}.svg', 'w').write(comp(f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="{vb}" width="{w}" height="{h}"><title>{titulo}</title>{corpo}</svg>'))
def grupo(g):          # um grupo do Seu Geraldao, sem mexer no original
    t = open(ARTE + '/personagens/seu-geraldao.svg').read(); i, f = _acha(t, g); return t[i:f]
P = {}
def leg(nome, t, tam=54, cor='@papel'):
    w = larg(t, tam) + 72; assert w < 1240, (t, w)
    P[nome] = f'<rect x="{-w/2:.0f}" y="-42" width="{w:.0f}" height="84" rx="10" fill="@linha"/>' + txt(0, 19, t, tam, cor)
leg('leg_fala', '“ABRE A BOCA! FALA, DESGRAÇADO!”', 60, '@amarelo')
leg('leg_peritos', 'PERITOS LIMPAM O SOM'); leg('leg_sache', 'ERA UM SACHÊ DE KETCHUP')
leg('leg_pressao', 'TRÊS HORAS DE PRESSÃO. ELE NÃO ABRIU A BOCA.', 50); leg('leg_palavra', 'SÓ UMA PALAVRINHA.')

# ---------------------------------------------------------------- o sache (sem rosto: ele nao se manifesta)
def zig(x0, x1, y, n, a):
    p = (x1 - x0)/n; return ' '.join(f'L{x0+p*(i+.5):.1f} {y+a} L{x0+p*(i+1):.1f} {y}' for i in range(n))
CORPO = f'M-78 -104 {zig(-78, 78, -104, 7, -13)} C70 -40 70 40 78 104 {zig(78, -78, 104, 7, 13)} C-70 40 -70 -40 -78 -104 Z'
TOMATE = '<g transform="translate(0 -14)"><circle r="25" fill="@perigo" stroke="@linha" stroke-width="6"/><path d="M-17 -23 L-5 -20 L0 -33 L5 -20 L17 -23 L7 -11 L-7 -11 Z" fill="@verde" stroke="@linha" stroke-width="4" stroke-linejoin="round"/></g>'
MIOLO = (f'<path d="M-66 -76 H66 M-66 76 H66" stroke="@vinho" stroke-width="6"/><path d="M-56 -60 Q-62 0 -56 56" fill="none" stroke="@papel" stroke-opacity=".55" stroke-width="8" stroke-linecap="round"/>'
    f'<path d="M56 -70 Q50 0 58 70 L74 92 Q66 0 74 -92 Z" fill="@vinho" fill-opacity=".55"/><ellipse rx="47" ry="54" fill="@papel" stroke="@linha" stroke-width="6"/>{TOMATE}' + txt(0, 33, 'KETCHUP', 17))
P['sache'] = f'<path d="{CORPO}" fill="@perigo" {S}/>{MIOLO}'
P['figurinha'] = f'<path d="{CORPO}" fill="@papel" stroke="@papel" stroke-width="34" stroke-linejoin="round"/>' + P['sache']
P['sache_aberto'] = ('<g transform="translate(0 104) scale(1.1 .62) translate(0 -104)">' + f'<path d="M-78 -92 {zig(-78, 22, -92, 4, -12)} L30 -58 L50 -72 L56 -40 L76 -44 C64 -20 58 50 78 104 {zig(78, -78, 104, 7, 13)} C-56 50 -58 -30 -78 -92 Z" fill="@perigo" {S}/>'
    f'<path d="M22 -92 L30 -58 L50 -72 L56 -40 L76 -44" fill="none" stroke="@vinho" stroke-width="13" stroke-linejoin="round"/><path d="M-58 -70 L-20 -20 M54 60 L20 30 M-54 70 L-30 34" stroke="@vinho" stroke-width="6" stroke-linecap="round"/><ellipse cy="6" rx="42" ry="46" fill="@papel" stroke="@linha" stroke-width="6"/>' + txt(0, 12, 'KETCHUP', 17) + '</g>')
P['faixa'] = f'<path d="M-76 -62 L-40 -92 L80 62 L70 98 L44 98 Z" fill="@verde" {S.replace("9", "7", 1)}/><path d="M-58 -77 L58 86" stroke="@amarelo" stroke-width="13"/>'
P['medalha'] = f'<circle r="19" fill="@amarelo" {S.replace("9", "6", 1)}/>'

# ---------------------------------------------------------------- A: a tela, o teclado e o Enter
r = random.Random(4); teclas = ''
for l in range(4):
    x = 60 + (0, 26, 44, 20)[l]
    while x < 850:
        w = 74 if not (l == 3 and 250 < x < 300) else 400
        if x + w > 868: break
        teclas += f'<rect x="{x}" y="{452+l*66}" width="{w}" height="54" rx="10" fill="@{"papel" if r.random() > .12 else "creme"}"/><path d="M{x+12} {452+l*66+44} H{x+w-12}" stroke="@cinza" stroke-width="5"/>'; x += w + 10
ICON = ''.join(f'<g opacity=".5"><rect x="{x}" y="{y}" width="64" height="58" rx="12" fill="{c}"/><rect x="{x-4}" y="{y+68}" width="72" height="9" rx="4" fill="@azulc"/></g>' for x, y, c in ((60, 50, '@azulc'), (60, 156, '@paredes'), (60, 262, '@carpete')))
svg('cen_tela', f'<rect width="1280" height="720" fill="@azul"/><path d="M0 330 Q330 200 640 320 T1280 250 V720 H0 Z" fill="@carpete"/><path d="M0 400 Q400 300 800 390 T1280 340 V720 H0 Z" fill="@carpetes"/>{ICON}'
    f'<rect x="24" y="424" width="1232" height="320" rx="26" fill="@cinzae"/><rect x="24" y="414" width="1232" height="312" rx="26" fill="@cinza" stroke="@cinzae" stroke-width="7"/>{teclas}', titulo='Tela com o teclado virtual')
def tecla(baixa):
    t = 26 if baixa else 0; f = 10 if baixa else 34
    return (f'<rect x="-150" y="{-100+t}" width="300" height="{170+f}" rx="22" fill="@cinzae" {S}/><rect x="-150" y="{-104+t}" width="300" height="178" rx="22" fill="@{"creme" if baixa else "papel"}" {S}/>'
        + txt(-118, -48+t, 'ENTER', 52, anc='start') + f'<path d="M104 {-76+t} V{-46+t} H60 M74 {-62+t} L58 {-46+t} L74 {-30+t}" fill="none" stroke="@linha" stroke-width="9" stroke-linejoin="round" stroke-linecap="round"/>')
P['tecla'] = tecla(False); P['tecla_presa'] = tecla(True)
P['goma'] = f'<path d="M-46 0 C-14 -20 -13 -70 -11 -100 H11 C13 -70 14 -20 46 0 Z" fill="@perigo" {S.replace("9", "7", 1)}/>'
onda = random.Random(2); barras = ''.join(f'M{-150+i*15} {-h} V{h} ' for i, h in enumerate([onda.randint(6, 28) for _ in range(21)]))
P['janela'] = (f'<rect x="-400" y="-150" width="800" height="300" rx="14" fill="@papel" {S}/><path d="M-400 -92 V-136 Q-400 -150 -386 -150 H386 Q400 -150 400 -136 V-92 Z" fill="@roxo" {S}/>'
    f'<path d="M354 -132 l24 24 M378 -132 l-24 24" stroke="@papel" stroke-width="8" stroke-linecap="round"/><rect x="-372" y="-68" width="744" height="100" rx="14" fill="@creme" {S.replace("9", "6", 1)}/>'
    f'<circle cx="-316" cy="-18" r="34" fill="@verde" {S.replace("9", "6", 1)}/><path d="M-326 -36 L-298 -18 L-326 0 Z" fill="@papel"/><g transform="translate(-100 -18)"><path d="{barras}" stroke="@cinzae" stroke-width="8" stroke-linecap="round"/></g>'
    + txt(356, 2, 'audio_3h.mp3', 40, anc='end').replace('text-anchor="end"', 'text-anchor="end" letter-spacing="0"') + txt(-370, 104, 'DESTINATÁRIOS:', 48, '@cinzae', anc='start'))
P['titulo0'] = txt(-376, -104, 'Áudio do doutor Geraldão', 38, '@papel', anc='start')
P['titulo1'] = txt(-376, -104, 'ENTER ESTÁ PRESO', 42, '@amarelo', anc='start')
for i, (t, cor) in enumerate((('1 pessoa', '@linha'), ('a ala', '@linha'), ('a padaria', '@linha'), ('O BRASIL', '@perigo'))): P[f'dest{i}'] = txt(0, 106, t, 48 if i < 3 else 76, cor, anc='start')
P['envelope'] = f'<g {S.replace("9", "7", 1)}><rect x="-50" y="-33" width="100" height="66" rx="8" fill="@papel"/><path d="M-46 -28 L0 8 L46 -28" fill="none"/><circle cy="10" r="11" fill="@perigo" stroke-width="5"/></g>'
P['relogio'] = f'<rect x="-120" y="-48" width="240" height="96" rx="16" fill="@linha"/>' + txt(0, 25, '17h58', 74, '@amarelo')

# ---------------------------------------------------------------- B: quadro do plantao; C: interrogatorio
svg('quadro_audio', '<defs><clipPath id="q"><rect x="-380" y="-250" width="760" height="500"/></clipPath></defs><rect x="-380" y="-250" width="760" height="500" fill="@carpetes" stroke="@papel" stroke-width="16"/><g clip-path="url(#q)">'
    '<path d="M-380 -250 H380 V120 H-380 Z" fill="@paredes"/><path d="M-380 120 H380" stroke="@linha" stroke-width="8"/>'
    f'<g {S}><path d="M-150 120 V-214 H70 V120 Z" fill="@linha"/><rect x="-134" y="-198" width="188" height="318" fill="@madeiras"/><rect x="-104" y="-150" width="128" height="104" fill="@amarelo"/><circle cx="32" cy="-6" r="10" fill="@amarelo" stroke-width="6"/></g>'
    '<path d="M-104 -46 V-92 C-96 -124 -58 -124 -50 -92 V-46 Z" fill="@linha"/><path d="M-66 -92 L-24 -122" stroke="@linha" stroke-width="13" stroke-linecap="round"/><path d="M-2 -46 v-26 h16 v26 Z" fill="@linha"/>'
    + txt(-40, 44, 'NÃO ENTRE', 38, '@papel') + txt(-40, 84, '(almoço)', 30, '@papel') +
    f'<g {S} fill="none"><path d="M120 -100 q22 26 0 54 M158 -128 q44 54 0 110 M198 -156 q66 84 0 166" stroke="@perigo" stroke-width="13"/></g>'
    '<g transform="rotate(-6)"><path d="M-420 176 H420 V222 H-420 Z" fill="@amarelo" stroke="@linha" stroke-width="7"/>' + txt(-350, 212, 'NÃO MEXE, SÔ   ·   NÃO MEXE, SÔ   ·   NÃO MEXE, SÔ', 35, anc='start') + '</g></g>', '-400 -270 800 540', 'A porta de onde vem o som')
def tarja(nome, t, sub):
    tam = min(76, int(76*1200/larg(t, 76)))
    s = open(ARTE + '/cenario/tarja_plantao.svg').read()
    s = s.replace('QUEM MATOU A IMPRESSORA?', t).replace('TODOS SÃO SUSPEITOS. O TONER ESTÁ FORAGIDO.', sub).replace('font-size="76"', f'font-size="{tam}"'); open(f'pecas/{nome}.svg', 'w').write(s)
tarja('tarja_vitima', 'QUEM É A VÍTIMA DO ÁUDIO?', 'OS DOIS LADOS DA ELEIÇÃO JURAM: “É DOS NOSSOS.”')
tarja('tarja_eleito', 'SACHÊ ELEITO COM 100% DOS VOTOS', 'VOTOU NELE ATÉ QUEM ODEIA KETCHUP.')
svg('cen_interro', '<rect width="1280" height="720" fill="@carpetes"/><path d="M0 0 H1280 V720 H0 Z" fill="@linha" fill-opacity=".45"/><ellipse cx="560" cy="330" rx="520" ry="330" fill="@carpete" fill-opacity=".55"/><ellipse cx="560" cy="330" rx="360" ry="250" fill="@paredes" fill-opacity=".35"/>'
    '<g stroke="@linha" stroke-opacity=".35" stroke-width="6"><path d="M0 120 H1280 M0 260 H1280 M0 400 H1280 M180 0 V120 M520 0 V120 M900 0 V120 M340 120 V260 M760 120 V260 M1100 120 V260 M160 260 V400 M980 260 V400"/></g>', titulo='Sala escura')
P['lampada'] = f'<path d="M0 0 V170" stroke="@linha" stroke-width="9"/><path d="M-46 214 L-330 760 H330 L46 214 Z" fill="@amarelo" fill-opacity=".2"/><path d="M-66 214 C-60 176 -30 164 0 164 C30 164 60 176 66 214 Z" fill="@cinzae" {S}/><ellipse cy="216" rx="34" ry="13" fill="@amarelo" stroke="@linha" stroke-width="6"/>'
P['mesa_i'] = f'<path d="M-420 0 H420 L450 60 H-450 Z" fill="@madeiras" {S}/><path d="M-440 60 H440 V110 H-440 Z" fill="@escuras" {S}/>'
P['cadeira_i'] = (f'<g {S}><path d="M-96 -330 V60 M96 -330 V60" stroke-width="40"/><path d="M-96 -330 V60 M96 -330 V60" stroke="@madeira" stroke-width="24"/><rect x="-116" y="-330" width="232" height="76" rx="14" fill="@madeira"/><rect x="-104" y="-226" width="208" height="54" rx="10" fill="@madeira"/><rect x="-104" y="-142" width="208" height="54" rx="10" fill="@madeira"/></g>'
    '<g fill="none" stroke-linecap="round"><path d="M-124 -196 Q0 -160 124 -200 M-124 -168 Q0 -132 124 -172 M-124 -112 Q0 -76 124 -116" stroke="@linha" stroke-width="24"/><path d="M-124 -196 Q0 -160 124 -200 M-124 -168 Q0 -132 124 -172 M-124 -112 Q0 -76 124 -116" stroke="@creme" stroke-width="13"/></g>')
for v in range(3):
    o = random.Random(20+v); b = ''.join(f'M{-300+i*20} {-h} V{h} ' for i, h in enumerate([max(5, int(o.uniform(.25, 1)*36*(1 if v else .3))) for _ in range(31)]))
    P[f'onda{v}'] = f'<path d="{b}" stroke="@amarelo" stroke-width="10" stroke-linecap="round"/>'
P['player'] = f'<rect x="-560" y="-54" width="1120" height="108" rx="20" fill="@linha" stroke="@papel" stroke-width="6"/><circle cx="-496" r="32" fill="@papel"/><path d="M-508 -14 V14 M-484 -14 V14" stroke="@linha" stroke-width="11"/>' + txt(440, 17, '2:47:09', 50, '@papel')
P['encaminhada'] = txt(0, 0, 'Encaminhada 40 vezes', 34, '@papel')

# ---------------------------------------------------------------- D: limpar o som, ao pe da letra
AZUL = ''.join(f'<path d="M{80*x} 0 V720" stroke="@papel" stroke-width="5"/>' for x in range(1, 16)) + ''.join(f'<path d="M0 {80*y} H1280" stroke="@papel" stroke-width="5"/>' for y in range(1, 8))
svg('cen_lab', f'<rect width="1280" height="720" fill="@azulc"/><g stroke-opacity=".6">{AZUL}</g><rect y="610" width="1280" height="110" fill="@cinzac"/><path d="M0 610 H1280" stroke="@cinza" stroke-width="9"/>', titulo='Lavagem do som')
alt = [40, 74, 120, 86, 150, 104, 168, 130, 90, 158, 112, 70, 134, 96, 52, 30]
P['som_limpo'] = f'<g {S}>' + ''.join(f'<rect x="{-416+i*52}" y="{-h}" width="34" height="{2*h}" rx="17" fill="@{"verde" if i % 2 else "azul"}"/>' for i, h in enumerate(alt)) + '</g>'
for i in range(8):
    o = random.Random(60+i); h = max(alt[2*i:2*i+2]) + 6
    h = round(h*.74); P[f'sujo{i}'] = f'<path d="M-52 {-h} Q-20 {-h-22} 10 {-h+4} Q52 {-h-12} 54 {-h+20} Q38 {-h*.3:.0f} 56 0 Q44 {h*.5:.0f} 54 {h} Q20 {h+26} -8 {h} Q-44 {h+20} -54 {h-10} Q-40 {h*.4:.0f} -56 0 Q-42 {-h*.5:.0f} -52 {-h} Z" fill="@medias" {S.replace("9", "7", 1)}/>' + ''.join(f'<circle cx="{o.randint(-32, 32)}" cy="{o.randint(-h+20, h-20)}" r="{o.randint(6, 12)}" fill="@escuras"/>' for _ in range(4))
P['esponja'] = f'<rect x="-62" y="-40" width="124" height="80" rx="18" fill="@amarelo" {S}/><path d="M-58 14 H58 V24 Q58 38 44 38 H-44 Q-58 38 -58 24 Z" fill="@verde"/><g fill="@laranja"><circle cx="-30" cy="-14" r="8"/><circle cx="6" cy="-20" r="6"/><circle cx="34" cy="-8" r="9"/></g>'
P['espuma'] = '<g fill="@branco" stroke="@azul" stroke-width="5"><circle cx="-26" cy="6" r="24"/><circle cx="22" cy="10" r="28"/><circle cx="0" cy="-20" r="22"/><circle cx="50" cy="-12" r="12"/></g>'
P['balde'] = f'<g {S}><path d="M-84 -120 Q0 -214 84 -120" fill="none"/><path d="M-90 -124 H90 L70 0 H-70 Z" fill="@roxo"/></g><g fill="@branco" stroke="@azul" stroke-width="5"><circle cx="-52" cy="-130" r="26"/><circle cx="-8" cy="-142" r="32"/><circle cx="42" cy="-132" r="28"/></g>' + txt(0, -42, 'PERÍCIA', 40, '@papel')
P['brilho'] = f'<path d="M0 -44 Q6 -6 44 0 Q6 6 0 44 Q-6 6 -44 0 Q-6 -6 0 -44 Z" fill="@amarelo" {S.replace("9", "6", 1)}/>'

# ---------------------------------------------------------------- Geraldao com o sache no dente
P['ge_sup'] = '<path d="M0 0 L0 122" fill="none" stroke="@linha" stroke-width="88" stroke-linecap="round"/><path d="M0 0 L0 122" fill="none" stroke="@noite" stroke-width="74" stroke-linecap="round"/>'
P['ge_ante'] = '<path d="M0 0 L0 76" fill="none" stroke="@linha" stroke-width="84" stroke-linecap="round"/><path d="M0 0 L0 76" fill="none" stroke="@noite" stroke-width="70" stroke-linecap="round"/><path d="M-37 82 L37 82 L34 116 L-34 116 Z" fill="@papel" stroke="@linha" stroke-width="7" stroke-linejoin="round"/>'
P['ge_junta'] = '<path d="M0 84 L0 122" fill="none" stroke="@noite" stroke-width="74" stroke-linecap="round"/>'
P['ge_dedos'] = '<path d="M-32 -16 C-40 0 -36 24 -14 30 C12 36 32 22 32 0 C32 -14 18 -24 0 -24 C-14 -24 -26 -24 -32 -16 Z" fill="@clara" stroke="@linha" stroke-width="7" stroke-linejoin="round"/><path d="M-30 -4 H2 M-32 12 H0" stroke="@linha" stroke-width="6" stroke-linecap="round"/>'
P['ge_punho'] = '<path d="M-38 -14 C-44 18 -30 40 0 42 C30 40 44 18 38 -14 C24 -28 -24 -28 -38 -14 Z" fill="@clara" stroke="@linha" stroke-width="7"/><path d="M-18 14 V36 M0 16 V40 M18 14 V36" stroke="@linha" stroke-width="6" stroke-linecap="round"/>'
P['ge_mordida'] = f'<path d="M-62 -24 C-30 -36 30 -36 62 -24 C72 0 60 34 0 36 C-60 34 -72 0 -62 -24 Z" fill="@vinho" {S.replace("9", "8", 1)}/><path d="M-44 8 H44 V20 Q20 28 0 28 Q-20 28 -44 20 Z" fill="@papel" stroke="@linha" stroke-width="5"/>'
P['ge_dentes'] = '<path d="M-52 -24 H52 L46 2 H-46 Z" fill="@papel" stroke="@linha" stroke-width="6" stroke-linejoin="round"/><path d="M-26 -22 V0 M0 -22 V2 M26 -22 V0" stroke="@linha" stroke-width="5"/>'
P['ge_forca'] = f'<g {S.replace("9", "12", 1)} fill="none"><path d="M-78 -18 L-22 4 L-78 24 M74 -18 L18 4 L74 24"/></g>'
P['ge_pisca'] = f'<g {S.replace("9", "7", 1)}><ellipse cx="-46" rx="36" ry="38" fill="@claras"/><ellipse cx="42" rx="33" ry="36" fill="@claras"/><path d="M-80 10 Q-46 26 -12 10 M10 10 Q42 24 74 10" fill="none"/></g>'
P['ge_vazio'] = f'<g {S.replace("9", "7", 1)}><ellipse cx="-46" rx="38" ry="42" fill="@branco"/><ellipse cx="42" rx="35" ry="40" fill="@branco"/></g><circle cx="-50" cy="0" r="7" fill="@linha"/><circle cx="46" cy="0" r="7" fill="@linha"/>'
P['ge_susto'] = f'<g {S.replace("9", "7", 1)}><ellipse cx="-46" rx="42" ry="50" fill="@branco"/><ellipse cx="42" rx="39" ry="48" fill="@branco"/></g><circle cx="-54" cy="2" r="9" fill="@linha"/><circle cx="32" cy="2" r="9" fill="@linha"/>'
P['ge_boca_o'] = '<ellipse rx="34" ry="40" fill="@vinho" stroke="@linha" stroke-width="8"/><path d="M-22 22 Q0 4 22 22 Q10 36 0 36 Q-10 36 -22 22 Z" fill="@magenta"/>'
P['ge_reta'] = '<path d="M-40 0 H40" stroke="@linha" stroke-width="9" stroke-linecap="round"/>'
svg('foto1', f'''<rect width="1280" height="720" fill="@parede"/><path d="M0 0 H1280 V360 H0 Z" fill="@creme"/><path d="M0 360 H1280" stroke="@madeiras" stroke-width="13"/>
<g {S}><rect x="70" y="60" width="330" height="190" rx="8" fill="@verdee"/><rect x="940" y="90" width="260" height="270" rx="12" fill="@azulc"/><path d="M940 180 H1200 M940 270 H1200" /></g>{txt(235, 140, "ALMOÇO", 62, "@papel")}{txt(235, 206, "3 HORAS", 54, "@amarelo")}
[[usar personagens/seu-geraldao.svg | translate(190 40) scale(1.18) | sem sombra_chao pernas braco_D braco_E boca olhos sobrancelhas nariz bigode]]
<g transform="translate(190 40) scale(1.18)"><g transform="translate(380 200)">{P["ge_forca"]}</g><path d="M286 146 C310 130 346 150 372 184 C346 186 306 180 286 146 Z M476 146 C452 130 412 150 390 184 C414 186 456 180 476 146 Z" fill="@cinzae" {S}/><g transform="translate(382 346)">{P["ge_mordida"]}</g>
<g transform="translate(382 446) scale(.96 1.02)">{P["sache"]}</g><g transform="translate(382 346)">{P["ge_dentes"]}</g>
<g stroke="@linha" stroke-width="9" stroke-linejoin="round" stroke-linecap="round">{grupo("bigode")}{grupo("nariz")}</g><g transform="translate(306 520) rotate(-60)">{P["ge_punho"]}</g><g transform="translate(458 520) rotate(60)">{P["ge_punho"]}</g></g>
''', titulo='A prova')

# ---------------------------------------------------------------- F: o debate
svg('cen_debate', '<rect width="1280" height="720" fill="@roxo"/><path d="M0 0 H1280 V720 H0 Z" fill="@noite" fill-opacity=".55"/><path d="M640 -200 L120 560 H1160 Z" fill="@roxo" fill-opacity=".55"/><path d="M0 560 H1280 V720 H0 Z" fill="@noite"/><path d="M0 560 H1280" stroke="@linha" stroke-width="9"/>'
    '<g fill="@amarelo" fill-opacity=".35">' + ''.join(f'<circle cx="{40+x*80}" cy="28" r="12"/>' for x in range(16)) + '</g>', titulo='Estudio do debate')
def pulpito(nome, t, cor):
    P[nome] = f'<path d="M-128 0 H128 L104 220 H-104 Z" fill="{cor}" {S}/><rect x="-146" y="-30" width="292" height="40" rx="8" fill="@creme" {S}/>' + txt(0, 92, t, min(56, int(56*196/larg(t, 56))), '@papel') + ''
pulpito('pulpito_m', 'O MURO', '@madeiras'); pulpito('pulpito_s', 'SACHÊ', '@vinho'); pulpito('pulpito_o', 'A OBRA', '@carpetes'); pulpito('pulpito_p', 'POSSE', '@azul')
tij = ''.join(f'<path d="M-120 {-300+i*50} H120"/>' + ''.join(f'<path d="M{x} {-300+i*50} v50"/>' for x in ((-40, 40) if i % 2 else (-80, 0, 80))) for i in range(6))
P['muro'] = (f'<rect x="-124" y="-300" width="248" height="300" rx="6" fill="@claras" {S}/><g stroke="@medias" stroke-width="6">{tij}</g><rect x="-140" y="-322" width="280" height="34" rx="6" fill="@cinzac" {S}/>'
    f'<path d="M-22 -78 L22 -78 L12 -52 L26 0 H-26 L-12 -52 Z" fill="@azul" {S.replace("9", "7", 1)}/><g {S.replace("9", "7", 1)} fill="@branco"><circle cx="-46" cy="-226" r="32"/><circle cx="46" cy="-226" r="32"/></g><circle cx="-34" cy="-222" r="10" fill="@linha"/><circle cx="34" cy="-222" r="10" fill="@linha"/>')
P['cone'] = (f'<path d="M-34 -290 H34 L104 0 H-104 Z" fill="@laranja" {S}/><path d="M-60 -178 H60 L74 -122 H-74 Z" fill="@papel" {S.replace("9", "6", 1)}/><rect x="-134" y="-22" width="268" height="28" rx="8" fill="@laranja" {S}/>'
    f'<path d="M-78 -276 C-78 -350 78 -350 78 -276 Z" fill="@amarelo" {S}/><path d="M-98 -276 H98" {S.replace("9", "18", 1)}/><path d="M-94 -276 H94" stroke="@amarelo" stroke-width="7"/><g {S.replace("9", "7", 1)} fill="@branco"><circle cx="-30" cy="-222" r="28"/><circle cx="32" cy="-222" r="28"/></g><circle cx="-34" cy="-218" r="9" fill="@linha"/><circle cx="28" cy="-218" r="9" fill="@linha"/>')
P['fala_a'] = f'<path d="M-50 -22 H50 C52 24 28 40 0 40 C-28 40 -52 24 -50 -22 Z" fill="@vinho" {S.replace("9", "7", 1)}/><path d="M-38 -20 H38 V-6 H-38 Z" fill="@papel"/>'
P['fala_b'] = f'<path d="M-36 -6 H36 C36 10 22 14 0 14 C-22 14 -36 10 -36 -6 Z" fill="@vinho" {S.replace("9", "7", 1)}/>'
P['fala_c'] = f'<path d="M-34 10 Q0 -20 34 10" fill="none" {S}/>'
def balao(nome, linhas, lado):
    w = max(larg(t, 50) for t in linhas)/2 + 34; h = 34*len(linhas) + 20; x = lado*30
    P[nome] = f'<path d="M{x-22} {h-6} L{x+lado*6} {h+58} L{x+30} {h-6} Z" fill="@papel" {S}/><rect x="{-w:.0f}" y="{-h}" width="{2*w:.0f}" height="{2*h}" rx="28" fill="@papel" {S}/><path d="M{x-16} {h-12} H{x+24} L{x+lado*5} {h+38} Z" fill="@papel"/>' + ''.join(txt(0, -h+66+i*62 - (4 if len(linhas) == 1 else 0), t, 50) for i, t in enumerate(linhas))
balao('balao_m', ['PROMETO', 'PROMETER.'], 1); balao('balao_o', ['VOU TERMINAR', 'A PLACA DA OBRA.'], -1)
P['desmentido'] = f'<rect x="-196" y="-46" width="392" height="92" rx="12" fill="@papel" stroke="@perigo" stroke-width="12"/>' + txt(0, 23, 'DESMENTIDO', 66, '@perigo')
w1, w2 = larg('SACHÊ: CALADO.', 56), larg('OS OUTROS: DESMENTIDOS.', 56)
P['placar'] = f'<rect x="-600" y="-50" width="1200" height="100" rx="12" fill="@linha" stroke="@papel" stroke-width="6"/>' + txt(-566, 20, 'SACHÊ: CALADO.', 56, '@amarelo', anc='start') + txt(566, 20, 'OS OUTROS: DESMENTIDOS.', 56, '@papel', anc='end')
P['micro'] = f'<path d="M0 0 L-6 -64" {S.replace("9", "13", 1)}/><path d="M0 0 L-6 -64" stroke="@cinza" stroke-width="5"/><ellipse cx="-8" cy="-78" rx="16" ry="21" fill="@cinzae" {S.replace("9", "6", 1)}/>'

# ---------------------------------------------------------------- G: apuracao
svg('quadro_votos', f'<rect x="-380" y="-250" width="760" height="500" fill="@papel" stroke="@papel" stroke-width="16"/><g fill="@creme"><rect x="-380" y="-250" width="760" height="78"/></g>{txt(0, -194, "APURAÇÃO", 56)}<path d="M-330 176 H330" stroke="@linha" stroke-width="9" stroke-linecap="round"/>'
    + txt(-210, 228, 'O MURO', 40) + txt(0, 228, 'SACHÊ', 40) + txt(210, 228, 'A OBRA', 40) + txt(-210, 160, '0%', 50, '@cinzae') + txt(210, 160, '0%', 50, '@cinzae'), '-400 -270 800 540', 'Apuracao')
P['barra'] = f'<path d="M-66 0 V-300 H66 V0 Z" fill="@perigo" {S}/>'
P['cem'] = f'<rect x="-150" y="-64" width="300" height="128" rx="14" fill="@papel" stroke="@perigo" stroke-width="13"/>' + txt(0, 38, '100%', 108, '@perigo')
for i, cor in enumerate(('amarelo', 'verde', 'magenta', 'azulc')): P[f'conf{i}'] = f'<rect x="-13" y="-8" width="26" height="16" rx="3" fill="@{cor}" stroke="@linha" stroke-width="4"/>'

# ---------------------------------------------------------------- H: a posse
band = ''.join(f'<path d="M{x} {y} h52 l-26 50 Z" fill="@{c}"/>' for x, y, c in ((20+i*82, 118 + (0, 14, 22, 26, 22, 14, 0, 8)[i % 8], ('amarelo', 'verde', 'magenta', 'papel')[i % 4]) for i in range(16)))
svg('cen_posse', '<rect width="1280" height="720" fill="@azulc"/><g fill="@papel" fill-opacity=".8"><ellipse cx="240" cy="250" rx="90" ry="26"/><ellipse cx="1080" cy="300" rx="110" ry="28"/></g><path d="M0 420 Q320 330 640 410 T1280 380 V720 H0 Z" fill="@parede"/><path d="M0 480 Q400 410 800 470 T1280 450 V720 H0 Z" fill="@paredes"/>'
    f'<g stroke="@cinza" stroke-width="5" stroke-linejoin="round"><path d="M0 116 Q320 170 640 122 T1280 116" fill="none"/>{band}</g><path d="M90 540 H1190 L1250 610 H30 Z" fill="@madeira"/><path d="M30 610 H1250 V720 H30 Z" fill="@madeiras"/><path d="M90 540 H1190 L1250 610 H30 Z M30 610 H1250" fill="none" stroke="@escuras" stroke-width="7"/>', titulo='Palanque da posse')
def povo(sem):
    o = random.Random(sem); s = ''
    for i in range(12):
        x = -640 + i*116 + o.randint(-14, 14); y = o.randint(-14, 14); pele = o.choice(('clara', 'media', 'escura', 'claras')); cab = o.choice(('escuras', 'cinzae', 'linha', 'vaca', 'laranja'))
        s += f'<path d="M{x-62} 120 C{x-60} {y+50} {x+60} {y+50} {x+62} 120 Z" fill="@{o.choice(("azul", "verdee", "roxo", "creme", "carpete"))}"/><path d="M{x-46} {y} C{x-50} {y+66} {x+50} {y+66} {x+46} {y} C{x+44} {y-66} {x-44} {y-66} {x-46} {y} Z" fill="@{pele}"/><path d="M{x-49} {y+16} C{x-62} {y-78} {x+62} {y-78} {x+49} {y+16} C{x+30} {y+30} {x-30} {y+30} {x-49} {y+16} Z" fill="@{cab}"/>'
    return f'<g stroke="@linha" stroke-width="8" stroke-linejoin="round">{s}</g>'
P['povo1'] = povo(5); P['povo2'] = povo(9)
P['cartaz'] = f'<path d="M0 0 V140" {S.replace("9", "16", 1)}/><rect x="-128" y="-96" width="256" height="104" rx="10" fill="@papel" {S}/>' + txt(0, -22, 'CALADO!', 62)
P['painel'] = f'<path d="M0 100 V330" {S.replace("9", "20", 1)}/><rect x="-140" y="-96" width="280" height="200" rx="16" fill="@noite" {S}/>' + txt(0, -44, 'CONFIANÇA', 48, '@papel')
P['p100'] = txt(0, 66, '100%', 104, '@amarelo'); P['p0'] = txt(0, 66, '0%', 104, '@perigo')
P['vara'] = f'<path d="M0 0 L300 0" {S.replace("9", "18", 1)}/><path d="M0 0 L300 0" stroke="@cinza" stroke-width="7"/><rect x="286" y="-26" width="92" height="52" rx="26" fill="@cinzae" {S}/><path d="M314 -22 V22 M338 -24 V24" stroke="@linha" stroke-width="5"/>'
P['jato'] = (f'<path d="M0 -7 C50 -30 90 -20 130 -40 C160 -54 190 -34 226 -52 C250 -64 276 -50 300 -66 L352 -92 L338 -58 L396 -62 L358 -34 L410 -12 L356 -8 L380 30 L326 6 C296 24 270 0 236 6 C200 14 180 -4 146 4 C100 16 60 0 0 9 Z" fill="@perigo" {S.replace("9", "7", 1)}/>'
    f'<g fill="@perigo" {S.replace("9", "6", 1)}><circle cx="120" cy="34" r="12"/><circle cx="212" cy="-88" r="14"/><circle cx="256" cy="36" r="16"/><circle cx="70" cy="-52" r="9"/></g><path d="M50 -10 C100 -14 130 -26 170 -30 M214 -34 C240 -44 262 -36 290 -46" fill="none" stroke="@papel" stroke-opacity=".7" stroke-width="7" stroke-linecap="round"/>')
P['pingo_k'] = f'<path d="M0 -26 C14 -4 20 6 14 16 C6 26 -8 26 -14 16 C-20 6 -12 -6 0 -26 Z" fill="@perigo" {S.replace("9", "6", 1)}/>'
P['mancha'] = (f'<path d="M-104 -20 C-112 -66 -60 -74 -40 -60 C-18 -92 34 -88 44 -60 C80 -78 118 -48 102 -14 C120 6 104 34 84 26 C82 60 82 76 70 78 C56 78 58 50 52 30 C36 42 22 34 16 24 C10 48 10 62 -2 62 C-16 62 -12 40 -22 24 C-34 36 -44 34 -52 24 C-56 52 -52 100 -68 102 C-86 102 -80 56 -84 26 C-104 26 -116 4 -104 -20 Z" fill="@perigo" {S.replace("9", "7", 1)}/>'
    '<path d="M-78 -36 C-66 -52 -50 -50 -40 -42 M-4 -62 C10 -70 24 -64 30 -54" fill="none" stroke="@papel" stroke-opacity=".75" stroke-width="8" stroke-linecap="round"/>')
P['escorre'] = f'<path d="M-13 0 V60 C-13 84 13 84 13 60 V0 Z" fill="@perigo" {S.replace("9", "6", 1)}/><path d="M-10 -6 H10 V8 H-10 Z" fill="@perigo"/>'
P['risco'] = '<path d="M-70 8 C-30 -14 20 -14 66 4" fill="none" stroke="@clara" stroke-width="22" stroke-linecap="round"/><path d="M-60 2 C-30 -14 10 -18 40 -12" fill="none" stroke="@vinho" stroke-width="4" stroke-opacity=".6"/>'
def batata(suja):
    return (f'<path d="M-420 -46 L-150 -36 L-150 36 L-420 60 Z" fill="@roxo" {S}/><path d="M-152 -44 L-128 -44 L-128 44 L-152 44 Z" fill="@papel" {S.replace("9", "7", 1)}/><path d="M-60 -13 H112 Q120 -13 120 -4 V10 Q120 18 112 18 H-60 Z" fill="@amarelo" {S.replace("9", "7", 1)}/>'
        + (f'<path d="M66 -20 Q96 -30 124 -20 Q136 4 120 26 Q94 34 74 24 Q56 14 66 -20 Z" fill="@perigo" {S.replace("9", "6", 1)}/>' if suja else '')
        + f'<path d="M-130 -34 C-90 -48 -50 -40 -22 -22 C-10 -12 -18 2 -34 0 L-66 -6 C-40 6 -22 14 -24 28 C-30 42 -80 42 -130 34 Z" fill="@clara" {S.replace("9", "7", 1)}/>')
P['mao_batata'] = batata(False); P['mao_batata_suja'] = batata(True)

# folha de pecas: 5 por linha
cel = [f'<g transform="translate({500 + (i % 5)*1000} {500 + (i//5)*1000})"><g id="{n}">{d}</g></g>' for i, (n, d) in enumerate(P.items())]
alto = (len(P)//5 + 1)*1000
svg('extras', '\n'.join(cel), f'0 0 5000 {alto}', 'Final 3: pecas novas, cada uma com o pivo na propria origem')
if __name__ == '__main__': print('pecas', len(P))
