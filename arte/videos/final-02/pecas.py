#!/usr/bin/env python3
"""Desenha as pecas novas do final 2 em SVG (pecas/*.svg). Cores so da paleta. Rode por refaz.sh.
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
for a in (('leg_pracinha', 'O ENDEREÇO: A PRACINHA.'), ('leg_janeiro', 'NO BANCO DA PRAÇA. DESDE JANEIRO.'), ('leg_lastro', 'LASTRO: UM TIJOLO.', 64, '@amarelo'), ('leg_12', 'A ÚLTIMA SACOLA: R$ 12.', 46)): leg(*a)
P['vazio'] = '<rect x="-1" y="-1" width="2" height="2" fill="@linha" fill-opacity=".01"/>'
NOITE = (('@papel', '@cinza'), ('@madeiras', '@escuras'), ('@madeira', '@escuras'), ('@laranja', '@medias'), ('@cinzac', '@cinzae'), ('@azulc', '@carpetes'), ('@verde"', '@verdee"'))
def escurece(d):
    for a, b in NOITE: d = d.replace(a + '"' if not a.endswith('"') else a, b + '"' if not b.endswith('"') else b)
    return d

# ---------------------------------------------------------------- o banco. Origem no chao, no meio. b = quanto o assento ja cedeu
def tijolo(w=66, h=100, extra=''):      # em pe, origem na base
    furos = ''.join(f'<rect x="{-w/2+w*(.17+.36*c):.0f}" y="{-h+h*(.1+.29*l):.0f}" width="{w*.29:.0f}" height="{h*.21:.0f}" rx="4" fill="@escuras" stroke="none"/>' for c in range(2) for l in range(3))
    return f'<rect x="{-w/2}" y="{-h}" width="{w}" height="{h}" rx="5" fill="@laranja" {S}/><path d="M{w/2-8} {-h+8} V-8" stroke="@medias" stroke-width="7"/>{furos}{extra}'
def curva(y, b, e): return f'M-330 {y} Q0 {y+2*b} 330 {y} L330 {y+e} Q0 {y+e+2*b} -330 {y+e} Z'
def pe(x, dx, y=-104, c='@cinzae'): return f'<path d="M{x} {y} L{x+dx} -2" stroke="@linha" stroke-width="32" stroke-linecap="round"/><path d="M{x} {y} L{x+dx} -2" stroke="{c}" stroke-width="16" stroke-linecap="round"/>'
def tras(b): return pe(-222, -b*.3, -110) + pe(222, b*.3, -110) + ''.join(f'<path d="M{x} -120 L{x+(-1 if x < 0 else 1)*b*.25:.0f} -330" stroke="@linha" stroke-width="32" stroke-linecap="round"/><path d="M{x} -120 L{x+(-1 if x < 0 else 1)*b*.25:.0f} -330" stroke="@cinzae" stroke-width="16" stroke-linecap="round"/>' for x in (-250, 250)) + ''.join(f'<path d="{curva(y, b*.7, 46)}" fill="{c}" {S}/>' for y, c in ((-322, '@madeira'), (-248, '@madeiras')))
def frente(b): return pe(-286, -b*.4, -100, '@cinza') + f'<path d="{curva(-132, b, 32)}" fill="@madeira" {S}/><path d="M-300 -110 Q0 {-110+2*b} 300 -110" fill="none" stroke="@madeiras" stroke-width="7" stroke-linecap="round"/>'
B = (0, 12, 26, 40, 54)
for i, b in enumerate(B): P[f'banco_t{i}'], P[f'banco_f{i}'] = tras(b), frente(b)
P['tijolo'] = tijolo(); P['banco_tn'], P['banco_fn'] = escurece(tras(0)), escurece(frente(0) + g('translate(286 0)', tijolo()))
def metade(l):     # meio banco, ja partido; pivo no pe de fora, no chao. l = -1 esquerda, 1 direita
    q = lambda x: l*(x - 286)      # x medido a partir do meio
    farpa = lambda y, e: f'M{q(330)} {y} L{q(16)} {y} L{q(34)} {y+e*.3:.0f} L{q(4)} {y+e*.5:.0f} L{q(30)} {y+e*.75:.0f} L{q(12)} {y+e} L{q(330)} {y+e} Z'
    return (pe(q(222), l*-10, -110) + f'<path d="M{q(250)} -120 V-330" stroke="@linha" stroke-width="32" stroke-linecap="round"/><path d="M{q(250)} -120 V-330" stroke="@cinzae" stroke-width="16" stroke-linecap="round"/>'
        + f'<path d="{farpa(-322, 46)}" fill="@madeira" {S}/><path d="{farpa(-248, 46)}" fill="@madeiras" {S}/>' + (pe(q(286), 0, -100, '@cinza') if l < 0 else '') + f'<path d="{farpa(-132, 32)}" fill="@madeira" {S}/>')
P['meio_e'], P['meio_d'] = metade(-1), metade(1)
P['lasca'] = f'<path d="M-40 -8 L30 -14 L44 0 L20 4 L36 14 L-44 10 Z" fill="@madeira" {S}/>'
P['nota'] = f'<rect x="-38" y="-20" width="76" height="40" rx="4" fill="@verde" stroke="@linha" stroke-width="7"/><circle r="10" fill="@papel"/>'

# ---------------------------------------------------------------- a sacola de supermercado: sem marca. Origem embaixo, no meio
ALCA = 'M-34 -80 C-40 -152 40 -152 34 -80'
def saco(c): return tubo(ALCA, 11, c) + f'<path d="M-50 -4 C-68 -44 -62 -76 -44 -84 Q0 -72 44 -84 C62 -76 68 -44 50 -4 Q0 8 -50 -4 Z" fill="{c}" {S}/>'
def sacola(c, faixa=''):
    return (f'<g {S}><path d="M-26 -70 L-30 -112 L6 -118 L12 -70 Z" fill="@verde"/><path d="M4 -70 L14 -106 L40 -98 L32 -70 Z" fill="@verdee"/></g><circle cx="-10" cy="-98" r="7" fill="@papel"/>'
        f'{saco(c)}{faixa}<path d="M-34 -70 Q-26 -58 -30 -46 M30 -70 Q24 -60 28 -48" fill="none" stroke="@linha" stroke-opacity=".5" stroke-width="6" stroke-linecap="round"/>')
FX = '<path d="M-59 -46 Q0 -36 59 -46 L58 -24 Q0 -14 -58 -24 Z" fill="{}"/>'
for i, (c, f) in enumerate((('@papel', FX.format('@magenta')), ('@azulc', ''), ('@creme', FX.format('@azul')), ('@papel', FX.format('@verde')))): P[f'sacola{i}'] = sacola(c, f)
P['sacola_n'] = escurece(sacola('@papel', FX.format('@vinho')))
P['sacola12'] = saco('@amarelo') + txt(0, -26, 'R$ 12', 44)

# ---------------------------------------------------------------- a pomba, que dorme na sacola desde janeiro. Origem nos pes
def pomba(olho): return (f'<g {S}><path d="M-10 -4 V6 M12 -4 V6" stroke-width="7"/><path d="M-44 -30 L-88 -22 L-78 -44 Z" fill="@cinzae"/><path d="M-56 -30 C-40 -70 14 -60 22 -84 C28 -108 66 -106 66 -78 C68 -30 40 0 0 -2 C-28 -2 -46 -12 -56 -30 Z" fill="@cinza"/><path d="M-44 -30 C-20 -52 10 -46 18 -30 C6 -12 -22 -12 -44 -30 Z" fill="@cinzae"/><path d="M66 -82 L86 -74 L66 -68 Z" fill="@laranja" stroke-width="6"/></g>{olho}')
P['pomba'] = pomba('<circle cx="48" cy="-82" r="8" fill="@linha"/>'); P['pomba_z'] = pomba('<path d="M38 -82 Q48 -74 57 -82" fill="none" stroke="@linha" stroke-width="6" stroke-linecap="round"/>')
P['pomba_v'] = f'<g {S}><path d="M-10 -40 C-40 -120 -80 -110 -96 -96 C-70 -80 -60 -50 -40 -24 Z" fill="@cinzae"/></g>' + pomba('<circle cx="48" cy="-82" r="8" fill="@linha"/>')

# ---------------------------------------------------------------- a pracinha. Origem no chao, embaixo do banco; sobra desenho para a camera abrir
def casa(x, y, w, h, c, t): return f'<rect x="{x}" y="{y-h}" width="{w}" height="{h}" fill="{c}"/><path d="M{x-16} {y-h} L{x+w/2} {y-h-56} L{x+w+16} {y-h} Z" fill="{t}"/><rect x="{x+w*.16:.0f}" y="{y-h*.66:.0f}" width="{w*.24:.0f}" height="{h*.34:.0f}" fill="@azul" fill-opacity=".55"/><rect x="{x+w*.56:.0f}" y="{y-h*.62:.0f}" width="{w*.26:.0f}" height="{h*.62:.0f}" fill="@madeiras" fill-opacity=".7"/>'
def arv(x, y, e=1): return g(f'translate({x} {y}) scale({e})', '<path d="M-14 0 L-10 -150 H12 L16 0 Z" fill="@madeiras"/><circle cx="0" cy="-210" r="92" fill="@verde"/><circle cx="-66" cy="-160" r="58" fill="@verde"/><circle cx="66" cy="-164" r="60" fill="@verdee" fill-opacity=".75"/>')
def poste(x, y): return f'<path d="M{x} {y} V{y-330}" stroke="@cinzae" stroke-width="14"/><circle cx="{x}" cy="{y-350}" r="28" fill="@creme" stroke="@cinzae" stroke-width="8"/>'
PRACA = ('<rect x="-1200" y="-1000" width="2400" height="1300" fill="@azulc"/><g fill="@branco" fill-opacity=".8"><ellipse cx="-520" cy="-560" rx="110" ry="26"/><ellipse cx="-480" cy="-580" rx="58" ry="30"/><ellipse cx="300" cy="-690" rx="120" ry="26"/><ellipse cx="260" cy="-712" rx="58" ry="30"/></g>'
    '<path d="M-1200 -240 Q-800 -420 -360 -280 T400 -300 T1200 -260 V0 H-1200 Z" fill="@parede"/>' + casa(-820, -100, 190, 150, '@creme', '@medias') + casa(-600, -100, 160, 170, '@parede', '@vinho') + casa(-410, -100, 180, 140, '@papel', '@medias') + casa(250, -100, 170, 150, '@creme', '@carpete') + casa(440, -100, 190, 170, '@papel', '@medias') + casa(660, -100, 170, 140, '@parede', '@vinho')
    + '<path d="M-1200 -100 H1200 V1000 H-1200 Z" fill="@paredes"/><path d="M-1200 -30 H1200 V130 H-1200 Z" fill="@creme"/><path d="M-1200 -30 H1200 M-1200 130 H1200" stroke="@cinza" stroke-width="8"/>' + ''.join(f'<path d="M{x} -28 L{x*1.12:.0f} 128" stroke="@cinza" stroke-opacity=".6" stroke-width="6"/>' for x in range(-1080, 1200, 180)) + arv(-560, -36, 1.05) + arv(960, -40, 1.1) + arv(-1010, -40, .95) + poste(-370, -34))
svg('cen_praca', PRACA, '-1200 -1000 2400 2000', 'A pracinha')
r = random.Random(2); ESTR = ''.join(f'<circle cx="{r.randint(-800, 800)}" cy="{r.randint(-620, -330)}" r="{r.choice((3, 4, 5))}" fill="@papel" fill-opacity=".8"/>' for _ in range(34))
svg('cen_noite', PRACA + '<rect x="-1200" y="-1000" width="2400" height="2000" fill="@noite" fill-opacity=".8"/>' + ESTR, '-1200 -1000 2400 2000', 'A pracinha, de madrugada')
P['poca'] = '<ellipse rx="430" ry="66" fill="@papel" fill-opacity=".42"/>'

# ---------------------------------------------------------------- A: o caixa da firma
P['cofre'] = f'<path d="M-170 -4 V14 M170 -4 V14" stroke="@linha" stroke-width="40"/><rect x="-220" y="-400" width="440" height="400" rx="18" fill="@cinza" {S}/><rect x="-176" y="-300" width="352" height="262" rx="8" fill="@linha"/><path d="M-176 -180 H176" stroke="@cinzae" stroke-width="12"/><path d="M-172 -296 L-90 -296 M-172 -296 L-172 -214 M-172 -296 L-112 -236 M-140 -294 Q-138 -264 -170 -262 M-108 -294 Q-112 -240 -170 -232" fill="none" stroke="@cinzac" stroke-width="5"/><rect x="-196" y="-382" width="180" height="62" rx="8" fill="@papel" stroke="@linha" stroke-width="6"/>' + txt(-106, -334, 'CAIXA', 50) + '<rect x="6" y="-382" width="190" height="62" rx="8" fill="@noite" stroke="@linha" stroke-width="6"/>' + txt(101, -334, 'R$ 0,00', 48, '@amarelo')
P['cofre_porta'] = f'<rect x="0" y="-306" width="364" height="276" rx="10" fill="@cinzac" {S}/><rect x="22" y="-284" width="320" height="232" rx="6" fill="none" stroke="@cinza" stroke-width="7"/><circle cx="230" cy="-168" r="52" fill="@cinza" {S}/><path d="M230 -212 V-124 M186 -168 H274" stroke="@linha" stroke-width="12" stroke-linecap="round"/><path d="M318 -200 V-136" stroke="@linha" stroke-width="16" stroke-linecap="round"/>'
def mari(k): return f'<g {S}><path d="M0 0 C{-60*k:.0f} -66 {-84*k:.0f} -20 {-60*k:.0f} 8 C{-40*k:.0f} 34 -10 20 0 6 Z" fill="@creme"/><path d="M0 0 C{60*k:.0f} -66 {84*k:.0f} -20 {60*k:.0f} 8 C{40*k:.0f} 34 10 20 0 6 Z" fill="@creme"/><path d="M0 -14 V22" stroke-width="16"/><path d="M-2 -20 L-14 -40 M2 -20 L14 -40" stroke-width="5" fill="none"/></g>'
P['mari_a'], P['mari_b'] = mari(1), mari(.4)
def balao(ls, tam, w, h, rabo): return f'<path d="{rabo}" fill="@papel" {S}/><rect x="{-w/2}" y="{-h/2}" width="{w}" height="{h}" rx="{min(h/2, 46)}" fill="@papel" {S}/><path d="{rabo}" fill="@papel"/>' + ''.join(txt(0, (i - (len(ls)-1)/2)*tam*1.06 + tam*.35, l, tam) for i, l in enumerate(ls))
P['bal_uai'] = balao(('Uai, o dinheiro', 'tá no banco.'), 64, 480, 170, 'M130 66 L262 128 L206 30 Z')

# ---------------------------------------------------------------- B e E: o plantao
def fita(y, a, w=430): return f'<g transform="rotate({a})"><path d="M{-w} {y} H{w} V{y+46} H{-w} Z" fill="@amarelo" stroke="@linha" stroke-width="7"/><text x="{-w+30}" y="{y+36}" {F} font-size="35" fill="@linha">' + '   ·   '.join(['NÃO MEXE, SÔ']*int(w/143)) + '</text></g>'
P['fita'] = fita(-23, 0, 760)
def quadro(nome, d, t): svg(nome, f'<defs><clipPath id="cc"><rect x="-380" y="-250" width="760" height="500"/></clipPath></defs><rect x="-380" y="-250" width="760" height="500" fill="@carpetes" stroke="@papel" stroke-width="16"/><g clip-path="url(#cc)">{d}</g>', '-400 -270 800 540', t)
quadro('cena_ilha', '<rect x="-380" y="-250" width="760" height="500" fill="@noite"/><circle cx="230" cy="-150" r="52" fill="@papel" fill-opacity=".85"/><path d="M-380 60 H380 V250 H-380 Z" fill="@carpetes"/><path d="M160 96 h140 M120 130 h90 M-340 110 h90" stroke="@azulc" stroke-opacity=".5" stroke-width="8" stroke-linecap="round"/>'
    f'<path d="M-250 130 Q-20 10 210 130 Z" fill="@creme" {S}/><path d="M-60 70 Q-90 -60 -30 -150" fill="none" stroke="@linha" stroke-width="40" stroke-linecap="round"/><path d="M-60 70 Q-90 -60 -30 -150" fill="none" stroke="@madeira" stroke-width="24" stroke-linecap="round"/>'
    f'<g fill="@verde" {S}>' + ''.join(f'<path d="M-30 -150 Q{x1} {y1} {x2} {y2} Q{x1*.6:.0f} {y1+44} -30 -150 Z"/>' for x1, y1, x2, y2 in ((-120, -240, -210, -120), (60, -250, 150, -130), (-90, -170, -140, -50), (40, -180, 90, -60))) + f'</g>'
    f'<rect x="20" y="-30" width="140" height="120" rx="10" fill="@cinza" {S}/>' + txt(90, 66, '?', 110) + fita(172, -4), 'A conta secreta, segundo o plantao')
quadro('cena_seguro', '[[usar videos/final-02/pecas/cen_praca.svg | translate(0 190) scale(.8)]]' + g('translate(0 204) scale(.98)', tras(0) + g('translate(-10 -126) scale(1.5)', sacola('@papel', FX.format('@magenta'))) + frente(0) + g('translate(286 0)', tijolo())) + g('translate(-16 -110)', P['pomba']), 'O banco mais seguro do Brasil')
P['selo'] = '<path d="M-34 40 L-58 128 L-22 108 L0 134 L6 50 Z M34 40 L58 128 L22 108 L0 134 L-6 50 Z" fill="@azul" ' + S + '/><circle r="68" fill="@amarelo" ' + S + '/><circle r="50" fill="none" stroke="@laranja" stroke-width="7"/>' + txt(0, 26, '1º', 74)
s = open(ARTE + '/cenario/tarja_plantao.svg').read(); assert 'QUEM MATOU A IMPRESSORA?' in s
for nome, tit, sub in (('tarja_conta', 'A CONTA SECRETA DA TREM BÃO', 'NENHUM BANCO CONHECE A EMPRESA.'), ('tarja_seguro', 'É O BANCO MAIS SEGURO DO BRASIL', 'NINGUÉM MEXE NO QUE É DOS OUTROS. NEM A POMBA.'), ('tarja_quebra', 'BANCO QUEBRA', 'A ECONOMIA FOI JUNTO. NO MESMO BARULHO.')):
    open(f'pecas/{nome}.svg', 'w').write(s.replace('font-size="76"', f'font-size="{min(76, 1190/larg(tit, 1)):.0f}"').replace('QUEM MATOU A IMPRESSORA?', tit).replace('TODOS SÃO SUSPEITOS. O TONER ESTÁ FORAGIDO.', sub))

# ---------------------------------------------------------------- C: o cerco
P['heli'] = (f'<g {S}><path d="M60 -20 L250 -46 L262 -24 L70 34 Z" fill="@azul"/><path d="M236 -92 L268 -92 L262 -20 L240 -24 Z" fill="@azul"/><path d="M-110 6 C-110 -54 -50 -72 10 -72 C70 -72 96 -40 96 0 C96 46 50 58 -10 58 C-70 58 -110 46 -110 6 Z" fill="@azul"/><path d="M-104 0 C-100 -46 -60 -60 -24 -60 V4 Z" fill="@azulc"/><path d="M-60 58 L-70 88 M50 56 L60 88 M-110 90 H90" fill="none"/><path d="M0 -72 V-98" stroke-width="16"/><rect x="-30" y="56" width="40" height="24" rx="6" fill="@amarelo"/></g>' + txt(34, 26, 'SÔ', 48, '@papel'))
P['helice'] = '<path d="M-210 0 H210" stroke="@linha" stroke-width="16" stroke-linecap="round"/><circle r="13" fill="@linha"/>'
P['rabeta'] = '<path d="M0 -44 V44" stroke="@linha" stroke-width="12" stroke-linecap="round"/>'
P['vaca'] = '[[usar personagens/mimosa.svg | translate(-560 -746) | sem sombra_chao]]'

# ---------------------------------------------------------------- F e H: o painel da economia
P['painel'] = f'<path d="M-130 0 V-300 M130 0 V-300" stroke="@linha" stroke-width="34"/><path d="M-130 0 V-300 M130 0 V-300" stroke="@cinzae" stroke-width="18"/><rect x="-230" y="-590" width="460" height="340" rx="14" fill="@noite" {S}/>' + txt(0, -530, 'ECONOMIA DO PAÍS', 50, '@papel') + '<path d="M-196 -276 H196 M-196 -276 V-420" stroke="@papel" stroke-opacity=".5" stroke-width="7" stroke-linecap="round" fill="none"/>'
for i, t in enumerate(('R$ 12 MIL', 'R$ 900 MILHÕES', 'R$ 4 TRILHÕES', 'TUDO', 'R$ 12')): P[f'val{i}'] = txt(0, -466, t, 58, '@amarelo')
PT = ((-180, -296), (-116, -318), (-60, -306), (0, -352), (56, -340), (108, -388), (176, -424))
def linha(p, c='@verde'): d = 'M' + ' L'.join(f'{x} {y}' for x, y in p); return f'<path d="{d}" fill="none" stroke="@linha" stroke-width="28" stroke-linecap="round" stroke-linejoin="round"/><path d="{d}" fill="none" stroke="{c}" stroke-width="14" stroke-linecap="round" stroke-linejoin="round"/>'
SETA = f'<path d="M150 -440 L206 -446 L190 -394 Z" fill="@verde" stroke="@linha" stroke-width="7" stroke-linejoin="round"/>'
for i, k in enumerate((2, 3, 4, 5, 7)): P[f'linha{i}'] = linha(PT[:k]) + (SETA if k == 7 else '')
P['linha_e'] = linha(PT[:4] + ((14, -338),), '@magenta'); P['linha_d'] = g('translate(-100 380)', linha(((30, -354),) + PT[4:], '@magenta') + SETA.replace('@verde', '@magenta'))

# ---------------------------------------------------------------- G: o lastro, de perto
svg('cen_lastro', '<rect width="1280" height="720" fill="@parede"/><path d="M0 330 H1280 V720 H0 Z" fill="@paredes"/><path d="M0 560 H1280 V720 H0 Z" fill="@creme"/><path d="M0 560 H1280" stroke="@cinza" stroke-width="10"/><path d="M200 562 L120 720 M640 562 V720 M1080 562 L1160 720" stroke="@cinza" stroke-opacity=".6" stroke-width="8"/><ellipse cx="650" cy="592" rx="210" ry="22" fill="@linha" fill-opacity=".25"/>', titulo='O lastro')
P['laje'] = f'<path d="M-900 -30 Q-300 40 130 -40 L130 50 Q-300 130 -900 60 Z" fill="@madeira" {S}/><path d="M-880 34 Q-300 100 110 22" fill="none" stroke="@madeiras" stroke-width="12" stroke-linecap="round"/>'
P['tijolao'] = tijolo(220, 330); P['racha'] = '<path d="M-6 -330 L16 -286 L-10 -250 L20 -206 L2 -170" fill="none" stroke="@linha" stroke-width="10" stroke-linecap="round" stroke-linejoin="round"/>'
P['farelo'] = '<path d="M-12 -8 L8 -12 L14 6 L-6 12 Z" fill="@medias" stroke="@linha" stroke-width="5" stroke-linejoin="round"/>'

# ---------------------------------------------------------------- H: a velhinha. O exagero dela sao os oculos. Origem no chao; cabeca e braco giram
P['ve_corpo'] = f'<g {S}><path d="M-58 -140 C-84 -90 -92 -50 -94 -26 H86 C82 -56 74 -96 54 -140 Z" fill="@azul"/><path d="M-62 -146 C-86 -112 -92 -86 -88 -70 Q-10 -40 78 -72 C80 -96 70 -124 52 -146 Z" fill="@vinho"/><path d="M-84 -68 l-4 16 M-52 -58 l-2 16 M-16 -52 v16 M22 -54 l2 16 M58 -64 l4 16" stroke-width="7"/></g>' + ''.join(f'<circle cx="{x}" cy="-36" r="6" fill="@papel"/>' for x in (-66, -30, 6, 42, 70))
P['ve_pe'] = f'<path d="M-22 0 C-24 -24 0 -30 16 -22 C36 -16 40 -4 38 0 Z" fill="@linha" stroke="@linha" stroke-width="7" stroke-linejoin="round"/>'
P['ve_cab'] = (f'<g {S}><circle cx="-26" cy="-158" r="38" fill="@cinzac"/><path d="M-78 -62 C-96 -130 -46 -152 2 -150 C58 -150 86 -112 74 -66 Z" fill="@cinzac"/><path d="M-68 -78 C-74 -20 -40 10 4 10 C52 10 80 -18 74 -72 C60 -112 -40 -120 -68 -78 Z" fill="@media"/><path d="M-72 -70 C-60 -118 20 -128 74 -76 C40 -98 -10 -96 -72 -70 Z" fill="@cinzac"/><ellipse cx="-66" cy="-48" rx="14" ry="19" fill="@media"/></g><path d="M-44 -166 Q-26 -184 -6 -168" fill="none" stroke="@cinza" stroke-width="7" stroke-linecap="round"/>'
    '<path d="M-52 -30 l12 6 M-48 -16 l12 2 M70 -24 l-9 5" stroke="@medias" stroke-width="6" stroke-linecap="round"/>')
OC = f'<circle cx="-8" cy="-60" r="33" fill="@branco" {S}/><circle cx="60" cy="-60" r="31" fill="@branco" {S}/>'; NZ = f'<path d="M26 -50 Q46 -34 24 -28" fill="@media" stroke="@linha" stroke-width="7" stroke-linecap="round"/>'
P['ve_olhos'] = OC + '<circle cx="4" cy="-60" r="11" fill="@linha"/><circle cx="68" cy="-60" r="11" fill="@linha"/>' + NZ
P['ve_cima'] = OC + '<circle cx="6" cy="-76" r="11" fill="@linha"/><circle cx="68" cy="-76" r="11" fill="@linha"/>' + NZ
P['ve_pisca'] = OC.replace('@branco', '@media') + '<path d="M-28 -56 Q-8 -46 12 -56 M42 -56 Q60 -46 78 -56" fill="none" stroke="@linha" stroke-width="7" stroke-linecap="round"/>' + NZ
P['ve_boca'] = '<path d="M6 -12 Q24 2 44 -14" fill="none" stroke="@linha" stroke-width="7" stroke-linecap="round"/>'
P['ve_braco'] = tubo('M0 0 Q6 40 0 74', 32, '@vinho') + f'<ellipse cx="0" cy="98" rx="20" ry="20" fill="@media" stroke="@linha" stroke-width="7"/>'
P['ploc'] = ''.join(f'<path d="M{52*math.cos(a):.0f} {52*math.sin(a):.0f} L{88*math.cos(a):.0f} {88*math.sin(a):.0f}" stroke="@linha" stroke-width="10" stroke-linecap="round"/>' for a in (i*math.pi/4 for i in range(8)))
P['tijolo_d'] = g('rotate(90) translate(0 80)', tijolo(100, 160))

# ---------------------------------------------------------------- folha unica das pecas, em grade
o = ''; col = 8; cel = 1000
for i, (k, d) in enumerate(P.items()): o += f'<g transform="translate({cel*(i % col)+cel//2} {cel*(i//col)+cel//2})"><g id="{k}">{d}</g></g>\n'
svg('extras', '\n' + o, f'0 0 {cel*col} {cel*((len(P)-1)//col+1)}', 'Pecas novas do final 2. Cada grupo com id e uma peca, com o pivo na propria origem')

# ---------------------------------------------------------------- a foto, limpa (foto_ruim.py suja)
foto = '[[usar videos/final-02/pecas/cen_praca.svg | translate(640 650) scale(.9)]]' + g('translate(84 108) scale(.86)', g('translate(640 660)', tras(0)) + '[[usar personagens/seu-geraldao.svg | translate(150 -12) scale(.76) | sem sombra_chao pernas suor]]' + g('translate(640 660)', frente(0) + g('translate(286 0)', tijolo())) + g('translate(826 528) scale(1.9)', sacola('@papel', FX.format('@magenta'))) + g('translate(818 296) scale(1.1)', P['pomba_z']))
svg('foto1', foto, titulo='A foto, limpa: o banco')
