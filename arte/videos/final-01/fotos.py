#!/usr/bin/env python3
"""As tres fotos: borrao, dedao e a prova. Uso: fotos.py pasta_temporaria. So Pillow e VectorCraft."""
import os, subprocess, sys
from PIL import Image, ImageChops, ImageFilter
os.chdir(os.path.dirname(os.path.abspath(__file__))); T = sys.argv[1]; EF = '../../efeitos/'
for n in ('foto1', 'foto3'): subprocess.run(['vectorcraft-cli', 'convert', f'pecas/{n}.svg', f'{T}/{n}.png', '--width', '1280'], check=True, stdout=subprocess.DEVNULL)
im = Image.open(f'{T}/foto1.png').convert('RGB'); ras = im
for k in range(1, 25): ras = Image.blend(ras, ImageChops.offset(im, k*9, k*4), 1/(k+1))     # a mao correu
ras.filter(ImageFilter.GaussianBlur(9)).save(f'{T}/b1.png')
d = Image.open(EF + 'dedao.png').convert('RGBA').resize((1900, 1900)).filter(ImageFilter.GaussianBlur(9))
b2 = im.filter(ImageFilter.GaussianBlur(3)); b2.paste(d, (-540, -500), d); b2.save(f'{T}/b2.png')
def ruim(a, b, *o): subprocess.run([sys.executable, EF + 'foto_ruim.py', f'{T}/{a}.png', b, *o], check=True)
ruim('b1', 'foto1-ruim.jpg', '--torta', '9', '--flash', '0.6,0.35', '--forca', '.6', '--vezes', '3')
ruim('b2', 'foto2-ruim.jpg', '--torta', '-5', '--flash', '0.45,0.5', '--forca', '.35', '--semente', '3', '--vezes', '3')
ruim('foto3', 'foto3-ruim.jpg', '--torta', '5', '--flash', '0.42,0.55', '--forca', '.5', '--semente', '5', '--vezes', '3')
