#!/usr/bin/env python3
"""Desenha as pecas novas do final 9 em SVG (pecas/*.svg). Cores so da paleta. Rode por refaz.sh.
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
leg('leg_virg', 'SETE VÍRGULAS. TODAS NO LUGAR.', 54); leg('leg_mesa', 'A MESA. A CANECA. A CADEIRA.', 54); leg('leg_vazia', 'VAZIA HÁ SEIS ANOS.', 54); leg('leg_cursor', 'VOCÊ SEMPRE FOI SÓ O CURSOR.', 60)
def balao(ls, tam, w, h, rabo): return f'<path d="{rabo}" fill="@papel" {S}/><rect x="{-w/2}" y="{-h/2}" width="{w}" height="{h}" rx="{min(h/2, 46)}" fill="@papel" {S}/><path d="{rabo}" fill="@papel"/>' + ''.join(txt(0, (i - (len(ls)-1)/2)*tam*1.06 + tam*.35, l, tam) for i, l in enumerate(ls))
P['bal_puxa'] = balao(('PUXA A', 'CÂMERA, SÔ.'), 62, 420, 176, 'M110 60 L214 112 L160 34 Z')
P['bal_licenca'] = balao(('COM LICENÇA, SÔ.',), 56, 540, 120, 'M130 40 L250 96 L186 20 Z')
def relogio(t): w = 190; return f'<rect x="{-w/2}" y="-36" width="{w}" height="72" rx="10" fill="@linha"/>' + txt(0, 19, t, 54, '@amarelo')
P['h1759'] = relogio('17h59'); P['h1800'] = relogio('18h00')
CARTA = ('Prezado doutor Geraldão, conforme solicitado,', 'segue em anexo, revisado, conferido e datado,', 'o relatório dos trem. Grato, aguardo o seu ok.', 'Atenciosamente, a Gerência.')
assert len(' '.join(CARTA).split()) == 24 and ' '.join(CARTA).count(',') == 7
def carta(x, y, tam, passo): return ''.join(f'<text x="{x}" y="{y+i*passo}" {F} font-size="{tam}" fill="@linha">{l}</text>' for i, l in enumerate(CARTA))
def virgulas(x, y, tam, passo): return [(x + larg(l[:i], tam) + larg(',', tam)/2, y + n*passo) for n, l in enumerate(CARTA) for i, ch in enumerate(l) if ch == ',']

# ---------------------------------------------------------------- A: o e-mail inteiro
svg('cen_email', f'<rect width="1280" height="720" fill="@carpete"/><path d="M0 660 H1280 V720 H0 Z" fill="@carpetes"/><rect x="50" y="36" width="1180" height="604" rx="22" fill="@papel" {S}/><path d="M54 122 V58 Q54 40 72 40 H1208 Q1226 40 1226 58 V122 Z" fill="@creme"/><path d="M50 122 H1230" stroke="@linha" stroke-width="7"/>'
    + ''.join(f'<circle cx="{92+i*40}" cy="81" r="14" fill="{c}" stroke="@linha" stroke-width="5"/>' for i, c in enumerate(('@laranja', '@amarelo', '@verde', '@azul', '@roxo')))
    + f'<text x="310" y="98" {F} font-size="46" fill="@linha">Segue em anexo</text>' + carta(92, 208, 55, 80)
    + '<rect x="92" y="528" width="500" height="80" rx="12" fill="none" stroke="@cinza" stroke-width="6" stroke-dasharray="18 12"/>', titulo='O e-mail perfeito')
def folhinha(e): return g(f'scale({e})', f'<path d="M-26 -34 H10 L28 -16 V34 H-26 Z" fill="@branco" {S}/><path d="M-12 2 H14 M-12 16 H14" stroke="@perigo" stroke-width="7"/>')
P['anexo'] = f'<rect x="-250" y="-40" width="500" height="80" rx="12" fill="@azulc" {S}/>' + g('translate(-204 0)', folhinha(.72)) + txt(28, 14, 'relatorio_dos_trem.pdf', 42)
def botao(t, c): return f'<rect x="-130" y="-42" width="260" height="84" rx="16" fill="{c}" {S}/>' + txt(0, 17, t, 50, '@branco')
P['bt_enviar'] = botao('Enviar', '@verdee'); P['bt_enviado'] = botao('Enviado', '@cinzae')

# ---------------------------------------------------------------- B: plantao. O clipe, interditado
def fita(y, a): return f'<g transform="rotate({a})"><path d="M-430 {y} H430 V{y+46} H-430 Z" fill="@amarelo" stroke="@linha" stroke-width="7"/><text x="-400" y="{y+36}" {F} font-size="35" fill="@linha">NÃO MEXE, SÔ   ·   NÃO MEXE, SÔ   ·   NÃO MEXE, SÔ</text></g>'
CLIPE = 'M-40 60 V-70 C-40 -124 40 -124 40 -70 V84 C40 116 -12 116 -12 84 V-50'
svg('cena_anexo', '<defs><clipPath id="cc"><rect x="-380" y="-250" width="760" height="500"/></clipPath></defs><rect x="-380" y="-250" width="760" height="500" fill="@carpetes" stroke="@papel" stroke-width="16"/><g clip-path="url(#cc)"><path d="M-380 90 H380 V250 H-380 Z" fill="@noite"/><path d="M-120 -260 H120 L330 190 H-330 Z" fill="@papel" fill-opacity=".16"/><ellipse cy="172" rx="290" ry="40" fill="@papel" fill-opacity=".2"/>'
    + g('rotate(-5)', f'<path d="M-150 -120 H150 V176 H-150 Z" fill="@papel" {S}/>' + ''.join(f'<path d="M-114 {y} H{x}" stroke="@cinza" stroke-width="12" stroke-linecap="round"/>' for y, x in ((-60, 0), (-20, 110), (20, 84), (60, 110))) + g('translate(84 -110) rotate(14)', f'<path d="{CLIPE}" fill="none" stroke="@linha" stroke-width="32" stroke-linecap="round"/><path d="{CLIPE}" fill="none" stroke="@cinzac" stroke-width="15" stroke-linecap="round"/>'))
    + f'<g {S}><path d="M250 176 L284 92 L318 176 Z M-318 176 L-284 92 L-250 176 Z" fill="@amarelo"/></g>' + txt(284, 166, '1', 42) + txt(-284, 166, '2', 42) + fita(196, -4) + '</g>', '-400 -270 800 540', 'O anexo, interditado')
s = open(ARTE + '/cenario/tarja_plantao.svg').read(); TIT = 'ROBÔ LEMBRA DO ANEXO'; assert 'QUEM MATOU A IMPRESSORA?' in s
open('pecas/tarja_robo.svg', 'w').write(s.replace('QUEM MATOU A IMPRESSORA?', TIT).replace('TODOS SÃO SUSPEITOS. O TONER ESTÁ FORAGIDO.', 'GENTE DE VERDADE ESQUECE, DIZ ESPECIALISTA.'))

# ---------------------------------------------------------------- C: os especialistas contam virgulas ao vivo
TC = 42; VIRG = virgulas(84, 146, TC, 76)
svg('cen_conta', '<rect width="1280" height="720" fill="@noite"/><path d="M0 0 L300 0 L0 420 Z M1280 0 L1000 0 L1280 420 Z" fill="@azul" fill-opacity=".28"/>'
    f'<rect x="40" y="36" width="920" height="362" rx="16" fill="@papel" {S}/><path d="M44 84 V52 Q44 40 56 40 H944 Q956 40 956 52 V84 Z" fill="@creme"/><path d="M40 86 H960" stroke="@linha" stroke-width="7"/>'
    + ''.join(f'<circle cx="{74+i*30}" cy="62" r="10" fill="{c}" stroke="@linha" stroke-width="4"/>' for i, c in enumerate(('@laranja', '@amarelo', '@verde', '@azul', '@roxo'))) + carta(84, 146, TC, 76)
    + f'<rect x="990" y="36" width="250" height="250" rx="16" fill="@linha" stroke="@papel" stroke-width="8"/>' + txt(1115, 92, 'VÍRGULAS', 46, '@papel') + f'<rect x="1018" y="318" width="194" height="60" rx="10" fill="@perigo" {S}/>' + txt(1115, 364, 'AO VIVO', 44, '@papel'), titulo='O estudio dos especialistas')
for k in range(8): P[f'n{k}'] = txt(0, 62, str(k), 180, '@amarelo')
P['marca'] = '<circle r="25" fill="none" stroke="@perigo" stroke-width="8"/>'
P['bancada'] = f'<path d="M-700 0 H700 V44 H-700 Z" fill="@madeira" {S}/><path d="M-690 44 H690 V240 H-690 Z" fill="@madeiras" {S}/>'
def olhos_e(x, r=30): return f'<g stroke="@linha" stroke-width="7"><circle cx="{-x}" cy="-60" r="{r}" fill="@branco"/><circle cx="{x}" cy="-60" r="{r}" fill="@branco"/></g>'
P['ea_corpo'] = f'<path d="M-140 200 C-146 60 -110 20 -40 10 H40 C110 20 146 60 140 200 Z" fill="@roxo" {S}/><path d="M-40 10 L0 70 L40 10 Z" fill="@papel" {S}/>'
P['ea_cab'] = f'<circle cy="-196" r="40" fill="@vinho" {S}/><circle cx="-86" cy="-56" r="18" fill="@escura" {S}/><circle cx="86" cy="-56" r="18" fill="@escura" {S}/><path d="M-84 -80 C-86 -10 -50 36 0 36 C50 36 86 -10 84 -80 C70 -160 -70 -160 -84 -80 Z" fill="@escura" {S}/><path d="M-88 -84 C-96 -200 96 -200 88 -84 C70 -124 20 -132 -10 -128 C-40 -126 -70 -112 -88 -84 Z" fill="@vinho" {S}/><circle cx="-86" cy="-30" r="8" fill="@amarelo" stroke="@linha" stroke-width="4"/><circle cx="86" cy="-30" r="8" fill="@amarelo" stroke="@linha" stroke-width="4"/>' + olhos_e(36, 30) + f'<circle cx="-36" cy="-60" r="36" fill="none" {S}/><circle cx="36" cy="-60" r="36" fill="none" {S}/><path d="M-14 6 Q0 14 16 6" fill="none" {S}/>'
P['eb_corpo'] = f'<path d="M-150 200 C-156 60 -120 20 -40 10 H40 C120 20 156 60 150 200 Z" fill="@madeira" {S}/><path d="M-34 10 L0 50 L34 10 Z" fill="@papel" {S}/><path d="M0 50 l-26 -14 v30 Z M0 50 l26 -14 v30 Z" fill="@verdee" {S}/>'
P['eb_cab'] = f'<path d="M-92 -80 C-96 0 -56 40 0 40 C56 40 96 0 92 -80 C84 -190 -84 -190 -92 -80 Z" fill="@clara" {S}/><path d="M-98 -60 C-130 -110 -96 -140 -80 -110 Z M98 -60 C130 -110 96 -140 80 -110 Z" fill="@cinzac" {S}/>' + olhos_e(36, 30) + f'<path d="M-50 2 C-30 -20 -8 -16 0 -6 C8 -16 30 -20 50 2 C30 14 10 8 0 4 C-10 8 -30 14 -50 2 Z" fill="@cinzac" {S}/><ellipse cy="-22" rx="18" ry="16" fill="@claras" {S}/>'
P['e_pup'] = '<circle cx="-36" cy="-60" r="11" fill="@linha"/><circle cx="36" cy="-60" r="11" fill="@linha"/>'
P['e_boca'] = f'<ellipse cy="16" rx="13" ry="12" fill="@vinho" {S}/>'
P['lupa'] = f'<path d="M0 74 V170" stroke="@linha" stroke-width="34" stroke-linecap="round"/><path d="M0 78 V166" stroke="@madeiras" stroke-width="18" stroke-linecap="round"/><circle r="72" fill="@azulc" {S}/><circle r="54" fill="@branco" stroke="@linha" stroke-width="6"/><circle cx="-6" cy="-10" r="22" fill="@linha"/><path d="M-40 -46 Q-20 -64 6 -62" fill="none" stroke="@papel" stroke-width="9" stroke-linecap="round"/><rect x="-40" y="118" width="80" height="58" rx="26" fill="@clara" {S}/>'
def vara(p, r):      # do punho dela ate a virgula
    d = math.hypot(r[0]-p[0], r[1]-p[1]); ux, uy = (r[0]-p[0])/d, (r[1]-p[1])/d; f = (r[0]-ux*27, r[1]-uy*27)
    return f'<path d="M{p[0]:.0f} {p[1]:.0f} L{f[0]:.0f} {f[1]:.0f}" stroke="@linha" stroke-width="17" stroke-linecap="round"/><path d="M{p[0]:.0f} {p[1]:.0f} L{f[0]:.0f} {f[1]:.0f}" stroke="@madeira" stroke-width="7" stroke-linecap="round"/>'
PUNHO = (350, 560)
for i, v in enumerate(VIRG): P[f'vara{i}'] = vara(PUNHO, (v[0], v[1]+2))
P['ea_mao'] = tubo('M-100 70 Q-50 66 0 10', 44, '@roxo') + f'<circle r="32" fill="@escura" {S}/>'

# ---------------------------------------------------------------- D e I: o notebook do chefe. O mesmo gesto, em passos
def oval(x, y, r=0): return f'<g transform="translate({x:.0f} {y:.0f}) rotate({r})"><rect x="-36" y="-26" width="72" height="52" rx="25" fill="@clara" {S}/><path d="M-12 4 V24 M12 4 V24" stroke="@linha" stroke-width="6" stroke-linecap="round"/></g>'
def note(alt, maos):      # alt: altura da tampa vista de frente; maos: (x a partir do meio, y)
    topo = 200 - 20*alt/185; o = ''
    for k in (-1, 1): o += tubo(f'M{k*187} -136 C{k*250} -70 {k*260} -40 {k*(maos[0]+20)} {maos[1]+6}', 54, '@noite')
    o += f'<rect x="-216" y="-14" width="432" height="22" rx="10" fill="@cinza" {S}/><path d="M-206 -10 L{-topo:.0f} {-12-alt:.0f} Q0 {-16-alt:.0f} {topo:.0f} {-12-alt:.0f} L206 -10 Z" fill="@cinzae" {S}/>'
    if alt > 40: o += g(f'translate(0 {-12-alt/2:.0f}) scale(1 {alt/185:.2f})', f'<circle r="38" fill="@papel" stroke="@linha" stroke-width="7"/>' + txt(0, 14, 'DR.', 40))
    return o + ''.join(oval(k*maos[0], maos[1], k*-6) for k in (-1, 1))
REPOUSO, TAMPA = (262, -20), (150, -196)
def meio(a, b, t): return tuple(p + (q-p)*t for p, q in zip(a, b))
for i in range(6): t = i/5; t = t*t*(3-2*t); m = meio(REPOUSO, TAMPA, t); P[f'pega{i}'] = note(185, (m[0], m[1] - 30*math.sin(math.pi*t)))
NF = 14
for i in range(NF): t = i/(NF-1); t = t*t*(3-2*t); a = 185*math.cos(math.pi/2*t); P[f'fecha{i}'] = note(a + 6, (150 - 62*t, -26 - a))
P['mesa'] = f'<path d="M-700 0 H700 V40 H-700 Z" fill="@madeira" {S}/><path d="M-690 40 H690 V240 H-690 Z" fill="@madeiras" {S}/>'
P['luz_tela'] = ''.join(f'<ellipse cy="{40-i*8}" rx="{260-i*36}" ry="{240-i*34}" fill="@azulc" fill-opacity=".05"/>' for i in range(5))
P['noitinha'] = '<rect x="-680" y="-400" width="1360" height="800" fill="@noite" fill-opacity=".42"/>'

# ---------------------------------------------------------------- E: o que a camera mostra (fundo vira foto ruim; a setinha entra por cima)
CAD = open(ARTE + '/personagens/cadeira-7.svg').read()
MESA = f'<path d="M-300 26 H300 L288 250 H-288 Z" fill="@madeiras" {S}/><path d="M-330 -10 H330 V34 H-330 Z" fill="@madeira" {S}/>'
TELA_E = (-150, -262, 300, 186)      # dentro do monitor, relativo ao tampo da mesa
MONITOR = f'<path d="M-40 -60 H40 L54 -12 H-54 Z" fill="@cinza" {S}/><rect x="-172" y="-284" width="344" height="230" rx="16" fill="@cinzae" {S}/><rect x="{TELA_E[0]}" y="{TELA_E[1]}" width="{TELA_E[2]}" height="{TELA_E[3]}" fill="@carpete"/>'
CANECA = f'<path d="M58 -90 C104 -98 104 -24 56 -30" fill="none" stroke="@linha" stroke-width="30"/><path d="M58 -90 C104 -98 104 -24 56 -30" fill="none" stroke="@papel" stroke-width="13"/><path d="M-66 -120 H62 L56 0 H-60 Z" fill="@papel" {S}/>' + txt(-2, -68, 'MELHOR', 30) + txt(-2, -34, 'GERENTE', 28)
TEIA = '<path d="M0 0 L-70 -60 M0 0 L-92 -8 M0 0 L-22 -84 M-24 -21 Q-34 -12 -31 -3 M-24 -21 Q-18 -32 -7 -28 M-48 -41 Q-62 -26 -62 -5 M-48 -41 Q-34 -58 -14 -56" fill="none" stroke="@papel" stroke-width="4" stroke-linecap="round"/>'
MX, MY = 880, 440

# ---------------------------------------------------------------- F: a setinha. A mesma seta do jogo, com volume, em 20 posicoes: sai do lugar dela e aponta para quem olha
SETA = [(0, 0), (0, 58), (14, 45), (25, 68), (37, 62), (27, 40), (46, 38)]
def seta(t):
    """t de 0 (a seta de sempre) a 1 (a ponta vem para a camera). So gira: nenhum traco novo aparece nela"""
    A = math.atan2(31, 65); e = 4; c = (21, 36); gira = -A + (-math.pi + A)*t; tomba = math.radians(52)*t; D = 380; esp = 84
    def proj(p, z):
        x, y = (p[0]-c[0])*e, (p[1]-c[1])*e; u = x*math.cos(A) - y*math.sin(A); v = -(x*math.sin(A) + y*math.cos(A))      # v: para a ponta
        w, vv = z*math.cos(tomba) + v*math.sin(tomba), v*math.cos(tomba) - z*math.sin(tomba); k = D/(D - w)
        return k*(u*math.cos(gira) + vv*math.sin(gira)), k*(u*math.sin(gira) - vv*math.cos(gira))
    f = [proj(p, 0) for p in SETA]; b = [proj(p, -esp*min(1, t*4)) for p in SETA]; n = len(f); o = ''
    pt = lambda L: 'M' + ' L'.join(f'{x:.1f} {y:.1f}' for x, y in L) + ' Z'; T = 'stroke="@linha" stroke-width="28" stroke-linejoin="round"'
    if t: o = f'<path d="{pt(b)}" fill="@cinza" stroke="@linha" stroke-width="18" stroke-linejoin="round"/>' + ''.join(f'<path d="{pt([f[i], f[(i+1)%n], b[(i+1)%n], b[i]])}" fill="@cinza" stroke="@linha" stroke-width="12" stroke-linejoin="round"/>' for i in range(n))
    return o + f'<path d="{pt(f)}" fill="@branco" stroke="@linha" stroke-width="{28 - 10*min(1, t*1.5):.0f}" stroke-linejoin="round"/>'
NS = 20
for i in range(NS): t = i/(NS-1); P[f'seta{i}'] = seta(t*t*(3-2*t))
svg('cen_tela', f'<rect width="1280" height="720" fill="@cinzae"/><rect x="50" y="40" width="1180" height="640" rx="26" fill="@carpete" {S}/><path d="M55 500 L700 45 H1000 L340 675 H81 Q55 675 55 649 Z" fill="@papel" fill-opacity=".06"/>'
    + g('translate(236 190)', folhinha(1.3)) + txt(236, 278, 'relatorio_dos_trem.pdf', 28, '@papel') + g('translate(1226 676) scale(1.9)', TEIA), titulo='A tela da mesa vazia, de perto')
def hud(extra): return ''.join(f'<path d="{d}" fill="none" stroke="@papel" stroke-width="7"/>' for d in ('M-600 -270 V-322 H-548', 'M600 -270 V-322 H548', 'M-600 270 V322 H-548', 'M600 270 V322 H548')) + f'<text x="-566" y="-276" {F} font-size="38" fill="@papel" stroke="@linha" stroke-width="8" paint-order="stroke">{extra}</text>' + f'<circle cx="436" cy="-289" r="13" fill="@perigo" stroke="@linha" stroke-width="5"/><text x="462" y="-276" {F} font-size="38" fill="@papel">18h00</text>'
P['hud_ala'] = hud('CÂMERA DA ALA'); P['hud_zoom'] = hud('CÂMERA DA ALA, DE PERTO')
P['linhas'] = '<path d="' + ' '.join(f'M-650 {y} H650' for y in range(-360, 361, 12)) + '" stroke="@linha" stroke-opacity=".10" stroke-width="4"/><rect x="-660" y="-380" width="1320" height="760" fill="@noite" fill-opacity=".16"/>'

# ---------------------------------------------------------------- G: as casas do Brasil, as 18h
COR = ('@creme', '@azulc', '@parede', '@laranja', '@papel', '@amarelo', '@magenta', '@azulc', '@parede', '@creme', '@azulc')
CASAS = [(160 + 320*i, 236) for i in range(4)] + [(320 + 320*i, 466) for i in range(3)] + [(160 + 320*i, 700) for i in range(4)]     # meio e chao de cada casa
def casa(i, x, y):
    c = COR[i]; tel = '@madeiras' if i % 3 else '@vinho'
    o = f'<path d="M-136 0 V-168 H136 V0 Z" fill="{c}" {S}/><path d="M-164 -160 L-110 -222 H110 L164 -160 Z" fill="{tel}" {S}/>' + ''.join(f'<path d="M{k*44} -218 L{k*56} -166" stroke="@linha" stroke-opacity=".5" stroke-width="6"/>' for k in (-2, -1, 0, 1, 2))
    o += '<path d="M-136 0 V-164 L-110 -222 H110 L136 -164 V0 Z" fill="@noite" fill-opacity=".38"/>'
    return g(f'translate({x} {y})', o + f'<rect x="-100" y="-146" width="200" height="132" rx="6" fill="@amarelo" {S}/><rect x="-88" y="-136" width="176" height="112" rx="8" fill="@cinzae" stroke="@linha" stroke-width="6"/><rect x="-78" y="-126" width="156" height="92" fill="@carpete"/>')
def arv(x, y, r): return g(f'translate({x} {y})', f'<path d="M0 0 V-60" stroke="@linha" stroke-width="24"/><circle cy="-96" r="{r}" fill="@verdee" {S}/><circle cx="-20" cy="-110" r="{r*.45:.0f}" fill="@verde" fill-opacity=".5"/>')
ceu = random.Random(9); svg('cen_casas', '<rect width="1280" height="720" fill="@noite"/>' + ''.join(f'<circle cx="{ceu.randint(0,1280)}" cy="{ceu.randint(4,60)}" r="{ceu.choice((2,3))}" fill="@papel"/>' for _ in range(26))
    + '<path d="M0 150 Q320 60 640 130 T1280 110 V720 H0 Z" fill="@carpetes"/>' + ''.join(casa(i, *p) for i, p in enumerate(CASAS[:4])) + '<path d="M0 236 H1280 V300 H0 Z" fill="@verdee"/><path d="M0 262 H1280 V720 H0 Z" fill="@carpetes"/>'
    + arv(60, 466, 62) + arv(1222, 466, 62) + ''.join(casa(4+i, *p) for i, p in enumerate(CASAS[4:7])) + '<path d="M0 466 H1280 V500 H0 Z" fill="@verdee"/><path d="M0 494 H1280 V720 H0 Z" fill="@carpetes"/>' + ''.join(casa(7+i, *p) for i, p in enumerate(CASAS[7:])) + '<path d="M0 700 H1280 V720 H0 Z" fill="@verdee"/>', titulo='As casas do Brasil')
P['ampulheta'] = f'<path d="M-24 -38 H24 M-24 38 H24" {S}/><path d="M-18 -36 H18 C18 -12 5 -8 5 0 C5 8 18 12 18 36 H-18 C-18 12 -5 8 -5 0 C-5 -8 -18 -12 -18 -36 Z" fill="@branco" stroke="@linha" stroke-width="6"/><path d="M-12 32 Q0 14 12 32 Z M-8 -20 H8 L0 -8 Z" fill="@amarelo"/>'
def nuca(p, c, r, extra=''): return f'<path d="M-46 60 C-48 24 -26 14 0 14 C26 14 48 24 46 60 Z" fill="{r}" stroke="@linha" stroke-width="6"/><path d="M-26 -10 C-28 -44 28 -44 26 -10 C26 14 14 22 0 22 C-14 22 -26 14 -26 -10 Z" fill="{p}" stroke="@linha" stroke-width="6"/><path d="M-28 -6 C-34 -50 34 -50 28 -6 C22 10 -22 10 -28 -6 Z" fill="{c}" stroke="@linha" stroke-width="6"/>' + extra
P['mor0'] = nuca('@escura', '@cinzac', '@magenta', '<circle cy="-42" r="14" fill="@cinzac" stroke="@linha" stroke-width="6"/>'); P['mor1'] = nuca('@clara', '@madeiras', '@azul')
P['mor2'] = nuca('@media', '@linha', '@amarelo', '<circle cx="-30" cy="-26" r="13" fill="@linha"/><circle cx="30" cy="-26" r="13" fill="@linha"/>')
P['mor3'] = f'<path d="M-34 60 C-40 20 -20 6 0 6 C20 6 40 20 34 60 Z M-22 -30 L-26 -48 L-8 -38 H8 L26 -48 L22 -30 C30 0 14 14 0 14 C-14 14 -30 0 -22 -30 Z" fill="@laranja" stroke="@linha" stroke-width="6" stroke-linejoin="round"/><path d="M-8 -30 V-20 M0 -32 V-20 M8 -30 V-20" stroke="@linha" stroke-width="4"/>'

# ---------------------------------------------------------------- folha unica das pecas, em grade
if __name__ == '__main__':
    o = ''; col = 10; cel = 1000
    for i, (k, d) in enumerate(P.items()): o += f'<g transform="translate({cel*(i % col)+cel//2} {cel*(i//col)+cel//2})"><g id="{k}">{d}</g></g>\n'
    svg('extras', '\n' + o, f'0 0 {cel*col} {cel*((len(P)-1)//col+1)}', 'Pecas novas do final 9. Cada grupo com id e uma peca, com o pivo na propria origem')
    # o que a camera filma, limpo (foto_ruim.py suja): a mesa, a caneca, a cadeira
    foto = '[[usar cenario/ala.svg | translate(-150 -46) scale(1.15) | sem armario ar]]<rect width="1280" height="720" fill="@noite" fill-opacity=".3"/>' + f'<ellipse cx="{MX}" cy="{MY+252}" rx="350" ry="20" fill="@linha" fill-opacity=".25"/>' + g(f'translate({MX} {MY})', MESA + MONITOR + g('translate(248 -12) scale(1.05)', CANECA)) + g(f'translate({MX+172} {MY-262})', g('scale(-1 1) rotate(0)', TEIA))
    foto += '[[usar personagens/cadeira-7.svg | translate(250 196) scale(.6) | sem olhos boca]]'
    foto = comp(foto).replace('<g id="numero">', '<g id="numero" transform="translate(320 118) scale(.72) translate(-320 -118)">') + '<rect width="1280" height="720" fill="@noite" fill-opacity=".16"/>'
    svg('foto1', foto, titulo='A imagem da camera, limpa: a mesa, a caneca e a cadeira')
