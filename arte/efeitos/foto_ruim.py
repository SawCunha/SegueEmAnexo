#!/usr/bin/env python3
"""Transforma um desenho limpo em "foto encaminhada 40 vezes".
Uso: foto_ruim.py limpa.png saida.jpg [--torta 7] [--flash 0.45,0.4] [--dedao dedao.png] [--lado D|E] [--data "TEXTO"] [--vezes 5]
So usa Pillow (python3-pil). Nada aqui pisca: e uma imagem parada."""
import argparse, io, random
from PIL import Image, ImageChops, ImageDraw, ImageEnhance, ImageFilter, ImageFont, ImageOps
a = argparse.ArgumentParser(); a.add_argument('entrada'); a.add_argument('saida')
a.add_argument('--torta', type=float, default=7); a.add_argument('--flash', default='0.45,0.42'); a.add_argument('--forca', type=float, default=.8)
a.add_argument('--dedao'); a.add_argument('--lado', default='D'); a.add_argument('--data', default="00 00 '26"); a.add_argument('--vezes', type=int, default=5)
a.add_argument('--semente', type=int, default=7); o = a.parse_args(); random.seed(o.semente)
W, H = 1280, 720
im = Image.open(o.entrada).convert('RGB').resize((W, H), Image.LANCZOS)
# 1. enquadramento torto, com folga para nao aparecer canto vazio
z = 1.0 + abs(o.torta) / 38
im = im.resize((int(W*z), int(H*z)), Image.BICUBIC).rotate(o.torta, Image.BICUBIC)
l, t = (im.width-W)//2, (im.height-H)//2; im = im.crop((l, t, l+W, t+H))
# 2. mao tremida: duas copias deslocadas
im = Image.blend(im, ImageChops.offset(im, 9, 3), .38).filter(ImageFilter.GaussianBlur(1.3))
# 3. flash: miolo estourado e bordas escuras
fx, fy = (float(v) for v in o.flash.split(','))
g = ImageOps.invert(Image.radial_gradient('L')).resize((int(W*1.25), int(H*1.5)), Image.BICUBIC)
def mascara(cx, cy, img):
    m = Image.new('L', (W, H), 0); m.paste(img, (int(cx*W-img.width/2), int(cy*H-img.height/2))); return m
luz = mascara(fx, fy, g)
im = Image.composite(im, ImageEnhance.Brightness(im).enhance(.42), luz.point(lambda v: min(255, int(v*2.1))))
im = ImageEnhance.Contrast(im).enhance(1.25)
nucleo = mascara(fx, fy, g.resize((int(W*.8), int(H*1.05)))).point(lambda v: int(min(255, max(0, v-40)*1.5)*o.forca))
im = Image.composite(Image.new('RGB', (W, H), (255, 252, 236)), im, nucleo.point(lambda v: int(v*.72)))
# 4. dedao desfocado na frente da lente
if o.dedao:
    d = Image.open(o.dedao).convert('RGBA')
    if o.lado == 'E': d = ImageOps.mirror(d)
    d = d.resize((620, 620)).filter(ImageFilter.GaussianBlur(13))
    im.paste(d, (W-430 if o.lado == 'D' else -190, H-400), d)
# 5. data errada da camera
f = ImageFont.truetype('/usr/share/fonts/truetype/ibm-plex/IBMPlexMono-Bold.ttf', 54)
q = ImageDraw.Draw(im); x = 56 if o.lado == 'D' else W-380
q.text((x, H-96), o.data, font=f, fill=(255, 150, 40), stroke_width=2, stroke_fill=(150, 40, 0))
# 6. grao colorido
r = Image.merge('RGB', [Image.effect_noise((W//2, H//2), 46).resize((W, H)) for _ in range(3)])
im = Image.blend(im, ImageChops.overlay(im, r), .5)
# 7. "encaminhada": encolhe, comprime e estica varias vezes
for k in range(o.vezes):
    w = random.choice((520, 480, 560, 500)); p = im.resize((w, w*9//16), Image.BILINEAR)
    b = io.BytesIO(); p.save(b, 'JPEG', quality=random.randint(13, 24), subsampling=2); im = Image.open(b).convert('RGB').resize((W, H), Image.BILINEAR)
im = ImageEnhance.Color(im).enhance(1.25)
im.save(o.saida, quality=88)
