#!/usr/bin/env python3
"""Prévia: uma sequência de partida com a câmera reagindo. Grava os quadros em <pasta>/a (demonstração) e <pasta>/b (só a câmera).
Uso: previa.py pasta [quadros separados por vírgula]. Rode por refaz.sh."""
import math, os, subprocess, sys, tempfile
sys.dont_write_bytecode = True
from PIL import Image, ImageDraw, ImageFont
from camera import AQUI, Boneco, Sala
FPS, DUR = 24, 24.0
SAIDA = sys.argv[1]; SO = set(map(int, sys.argv[2].split(','))) if len(sys.argv) > 2 else None
F = '/usr/share/fonts/truetype/ibm-plex/IBMPlex'
def fonte(n, p='SansCondensed-Bold'): return ImageFont.truetype(F+p+'.ttf', n)
FINA = 'SansCondensed-Regular'
LINHA, PAPEL, AMAR, NOITE, CINZA, CINZAE, AZUL, AZULC, LARANJA, CREME, CINZAC, ROXO, CARP = '#2a1726 #fff6e0 #ffc928 #26304f #a8a39f #5e5a66 #3f78b5 #9cc9e3 #f58a2b #f3e2b8 #d9d6cf #7a4b96 #38595f'.split()
T = tempfile.mkdtemp(); ICO = {}; AR = os.path.dirname(AQUI)
for n, a, l in (('calc', 'interface/icones/calculadora.svg', 62), ('imp', 'interface/icones/impressora.svg', 74), ('grav', 'interface/icones/gravador.svg', 52), ('bomb', 'interface/icones/antivirus.svg', 56), ('fogo', 'videos/final-07/pecas/fogo.svg', 74), ('cur', 'videos/final-07/pecas/cursor.svg', 44)):
    subprocess.run(['vectorcraft-cli', 'convert', f'{AR}/{a}', f'{T}/{n}.png', '--height', str(l), '--background', 'transparent'], check=True, stdout=subprocess.DEVNULL); ICO[n] = Image.open(f'{T}/{n}.png').convert('RGBA')

# ---------------- roteiro: (segundo, título, o que a câmera faz)
ROTULOS = [(0, 'Nada acontece', 'Cada um no seu. Seu Tião toma café.'), (3.6, 'Você arremessa a calculadora', 'Os olhos da ala seguem o ícone pela tela.'), (4.75, 'Acertou a impressora', 'O Minino leva o susto. Os outros só olham.'),
    (6.8, 'Fogo longe, na impressora', 'Todos olham para lá.'), (8.6, 'Fogo perto da câmera', 'Tõezim e Minino entram em pânico. Seu Tião esquenta o café.'), (12.0, 'Atualização do Queijintosh', 'Tudo para, menos o relógio. A ala encara você.'),
    (13.6, 'Atualização do Queijintosh', 'Tõezim exibe a caneca cara. Seu Tião faz igual com a velha.'), (17.0, 'A atualização acabou', 'O fogo continua de onde parou.'), (18.0, 'Fogo apagado', 'Alívio. O Minino ainda solta fumaça.'), (21.2, 'O chefe abre a porta', 'Todo mundo finge que trabalha.')]
ALA = ['toezim', 'minino', 'cidinha', 'seu-tiao', 'mimosa', 'cadeira-7']
ATU0, ATU1, APAGA = 12, 17, 18
def acontece(s, n):
    """n = linha de ROTULOS. Vence a prioridade maior; no máximo dois se mexem muito por vez."""
    if n == 1: [s.reage(q, 'acompanha', 1.4, 3, .05*i) for i, q in enumerate(ALA)]
    if n == 2:
        s.reage('minino', 'susto', 1.6, 4); s.marca('susto', 'minino', .7); s.bate(); s.reage('cidinha', 'susto', 1.0, 4, .2); [s.reage(q, 'acompanha', 1.9, 3) for q in ('toezim', 'seu-tiao', 'mimosa')]
    if n == 3: [s.reage(q, 'acompanha', 2.0, 5, .1*i) for i, q in enumerate(('minino', 'toezim', 'mimosa', 'seu-tiao', 'cidinha'))]
    if n == 4:
        s.alvo_fogo = 1; [s.reage(q, 'medo', 99, 6, a) for q, a in (('toezim', 0), ('minino', .25), ('cidinha', .5), ('cadeira-7', .3), ('mimosa', .8), ('seu-tiao', 1.3))]; s.marca('susto', 'toezim', .7)
    if n == 5: s.chamas_presas = True; [s.reage(q, 'tela', 2.6, 8, .08*i) for i, q in enumerate(ALA)]
    if n == 6:
        s.reage('toezim', 'exibe', 3.4, 8, .01); s.reage('seu-tiao', 'gole', 2.4, 9, 1.0)
        for q, a in (('minino', .5), ('cidinha', .3), ('mimosa', .8), ('cadeira-7', .4)): s.reage(q, 'tedio', 3.4-a, 8, a)
        s.marca('zzz', 'minino', 2.4, -92, 44, .8)
    if n == 7: s.chamas_presas = False
    if n == 8:
        s.fila = [f for f in s.fila if f[4] != 'medo']; s.alvo_fogo = 0
        for q, d, a in (('toezim', 1.9, .1), ('cidinha', 2.2, .5), ('minino', 1.5, .9), ('seu-tiao', 1.6, 1.3), ('mimosa', 1.4, 1)): s.reage(q, 'alegria', d, 4, a)
    if n == 9: s.b['seu-geraldao'] = Boneco('seu-geraldao')

# ---------------- a telinha da esquerda
X, Y, W, H = 20, 196, 606, 341
IMPX, CHAT, CAM = (X+330, Y+286), (X+520, Y+90), (X+528, Y+262)
def cola(im, ic, x, y, r=0, z=1):
    i = ICO[ic]
    if r or z != 1: i = i.resize((max(1, int(i.width*z)), max(1, int(i.height*z)))).rotate(r, expand=True, resample=Image.BICUBIC)
    im.paste(i, (int(x-i.width/2), int(y-i.height/2)), i)
def voo(t):
    """calculadora: o cursor puxa, solta em movimento, ela bate e quica"""
    a, b = (X+60, Y+110), IMPX
    if t < 3.4: k = (t-3.0)/.4; return a[0]+60*k, a[1]+20*k, 0
    if t < 3.75: k = (t-3.4)/.35; return a[0]+60-44*k, a[1]+20-16*k, 14*k
    x0, y0 = a[0]+16, a[1]+4
    if t < 4.75: k = t-3.75; return x0+(b[0]-x0)*k, y0+(b[1]-y0)*k-110*math.sin(math.pi*k), -400*k
    k = min((t-4.75)/.7, 1); return b[0]+130*k, b[1]-150*math.sin(math.pi*k*.8)+60*k, -400-300*k
def telinha(im, t):
    d = ImageDraw.Draw(im); d.rectangle((X-6, Y-6, X+W+6, Y+H+6), fill=LINHA); d.rectangle((X, Y, X+W, Y+H), fill=ROXO); d.rectangle((X, Y+200, X+W, Y+H), fill=CARP)
    d.rounded_rectangle((X+110, Y+16, X+400, Y+232), 14, PAPEL, LINHA, 4); d.rounded_rectangle((X+110, Y+16, X+400, Y+48), 14, AZULC, LINHA, 4); d.text((X+255, Y+32), 'E-mail para o chefe', LINHA, fonte(18), 'mm')
    for i, w in enumerate((210, 250, 190, 240, 120)): d.rounded_rectangle((X+128, Y+68+i*30, X+128+w, Y+80+i*30), 5, CINZAC)
    d.rectangle((X+420, Y+16, X+594, Y+184), '#ffffff', LINHA, 4); d.rectangle((X+420, Y+16, X+594, Y+46), AZUL, LINHA, 4); d.text((X+432, Y+31), 'Chat da ala', PAPEL, fonte(17), 'lm')
    for i in range(4): d.rectangle((X+432, Y+56+i*31, X+582, Y+80+i*31), CREME)
    d.rectangle((X+458, Y+212, X+594, Y+300), CINZA, LINHA, 4); d.text((X+526, Y+262), 'câmera', LINHA, fonte(17), 'mm')
    cola(im, 'grav', X+230, Y+288); cola(im, 'imp', *IMPX)
    if t < 3.0: cola(im, 'calc', X+60, Y+110)
    fogo = [f for f, q in ((IMPX, 5.2), (CHAT, 8.0), (CAM, 8.6)) if q <= t < APAGA]
    for i, (fx, fy) in enumerate(fogo): q = 0 if ATU0 <= t < ATU1 else math.sin(t*9+i); cola(im, 'fogo', fx, fy-26, 5*q, 1+.08*q)
    cx, cy = X+250+20*math.sin(t), Y+150+12*math.sin(t*1.7)
    if t < 3.0: k = min(1, max(0, (t-2)/.9)); cx, cy = X+250+(60-250)*k, Y+150+(110-150)*k
    elif t < 5.45:
        x, y, r = voo(t); cola(im, 'calc', x, y, r); cx, cy = (x, y) if t < 3.75 else (X+76+min(1, t-3.75)*60, Y+114)
    if ATU0 <= t < ATU1:
        k = min(1, (t-ATU0)*5); x0, y0, x1, y1 = X+8, Y+8+int(30*(1-k)), X+448, Y+H-44
        d.rounded_rectangle((x0+6, y0+6, x1+6, y1+6), 22, LINHA); d.rounded_rectangle((x0, y0, x1, y1), 22, '#ffffff', CINZA, 3); m = (x0+x1)//2
        d.text((m, y0+46), 'Queijintosh', LINHA, fonte(38, 'SansCondensed-Light'), 'mm')
        for i, x in enumerate(('A mesma atualização dos outros.', 'Edição de luxo.')): d.text((m, y0+84+26*i), x, CINZAE, fonte(21, FINA), 'mm')
        p = min(1, (t-ATU0)/4.9); d.polygon([(m-60, y0+196), (m+60, y0+196), (m+60, y0+160), (m-20, y0+138)], AMAR, LINHA, 4); d.ellipse((m-6, y0+168, m+8, y0+182), LARANJA); d.ellipse((m+28, y0+162, m+40, y0+174), LARANJA)
        d.rounded_rectangle((x0+50, y0+216, x1-50, y0+232), 8, CINZAC); d.rounded_rectangle((x0+50, y0+216, x0+50+max(16, (x1-x0-100)*p), y0+232), 8, AMAR); cx, cy = x0+50+(x1-x0-100)*p, y0+230
    if 17.3 <= t < 18.4: k = min(1, (t-17.3)/.6); cx, cy = X+70+(CAM[0]-X-70)*k, Y+190+(CAM[1]-Y-190)*k; cola(im, 'bomb', cx-10, cy-10)
    cola(im, 'cur', cx+14, cy+16)
def quadro(im, t, cam, trava):
    d = ImageDraw.Draw(im); r = [r for r in ROTULOS if r[0] <= t][-1]
    d.rectangle((0, 0, 1280, 150), LINHA); d.rectangle((0, 150, 1280, 154), AMAR); d.text((24, 52), r[1], AMAR, fonte(52), 'lm'); d.text((24, 112), r[2], PAPEL, fonte(32, FINA), 'lm')
    x, y = 648, 196     # janela da câmera, como em interface/tela-alvo: 610x270 por dentro
    d.rounded_rectangle((x-3, y-6, x+623, y+318), 8, CINZA, LINHA, 4); d.text((x+310, y+16), 'camera-da-ala v0.9 (não mexer)', LINHA, fonte(20, 'Mono-Bold'), 'mm')
    d.rectangle((x+2, y+36, x+617, y+311), LINHA); im.paste(cam.resize((610, 270), Image.LANCZOS), (x+5, y+39))
    d.text((x+310, y+338), 'Tamanho real na tela de 1920x1080', LINHA, fonte(20, FINA), 'mm')
    d.rectangle((0, 580, 1280, 720), LINHA); d.rectangle((0, 580, 1280, 584), AMAR); par = ATU0 <= t < ATU1
    d.text((24, 650), 'TRAVAMENTO', PAPEL, fonte(32), 'lm'); d.rounded_rectangle((230, 630, 640, 670), 6, NOITE, PAPEL, 3); d.rounded_rectangle((233, 633, 233+int(404*trava/100), 667), 4, CINZA if par else LARANJA); d.text((660, 650), f'{int(trava)}%' + (' parado' if par else ''), PAPEL, fonte(32), 'lm')
    m = 14*60+20+int(t*.9); d.text((1256, 650), f'SEXTA {m//60:02}:{m%60:02}', AMAR, fonte(44), 'rm')

for p in 'ab': os.makedirs(f'{SAIDA}/{p}', exist_ok=True)
s = Sala(ALA, 'ceu_manha'); feitos = set(); trava = 18.
for q in range(int(DUR*FPS)):
    t = q/FPS
    for i, r in enumerate(ROTULOS):
        if t >= r[0] and i not in feitos: feitos.add(i); acontece(s, i)
    if q == int(1.4*FPS): s.reage('seu-tiao', 'gole', 1.5, 2)
    caos = 0 if t < 4.9 else 3
    if not ATU0 <= t < ATU1 and t < APAGA: trava += caos/4/FPS*3      # 3 vezes mais rápido que no jogo, para dar para ver
    if t >= APAGA: trava = max(trava-20/FPS, 24)
    s.passo(1/FPS)
    if 18.2 < t < 20.8 and q % 12 == 0: s.fumaca.append((s.t, s.b['minino'].pos[0], 200))
    # a ala olha para o que se mexe, visto da janela da câmera
    p = voo(t)[:2] if 3 <= t < 5.45 else IMPX if t < 8.6 else (X+250, Y+150)
    s.coisa = (-60, 700) if 8.6 <= t < ATU0 else ((p[0]-653)*2, (p[1]-235)*2)
    if SO and q not in SO: continue
    cam = s.desenha(); im = Image.new('RGB', (1280, 720), CREME); telinha(im, t); quadro(im, t, cam, trava)
    im.save(f'{SAIDA}/a/{q:04}.png', compress_level=1); cam.save(f'{SAIDA}/b/{q:04}.png', compress_level=1)
