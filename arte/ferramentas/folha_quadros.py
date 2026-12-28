#!/usr/bin/env python3
"""Junta quadros exportados numa folha numerada, para conferir movimento.
Uso: folha_quadros.py pasta saida.png colunas largura quadro,quadro,ini-fim-passo... [quadros por segundo]"""
import sys
from PIL import Image, ImageDraw
d, saida, col, w, lista = sys.argv[1], sys.argv[2], int(sys.argv[3]), int(sys.argv[4]), sys.argv[5]; fps = int(sys.argv[6]) if len(sys.argv) > 6 else 60
q = [k for p in lista.split(',') for k in ([int(p)] if '-' not in p else range(*(lambda a: (a[0], a[1]+1, a[2]))([int(v) for v in p.split('-')])))]; h = w*9//16
im = Image.new('RGB', (col*w, -(-len(q)//col)*(h+16)), '#000')
for i, k in enumerate(q):
    a = Image.open(f'{d}/frame_{k+1:05d}.png').convert('RGB').resize((w-4, h)); x, y = i % col*w, i//col*(h+16)
    im.paste(a, (x, y+16)); ImageDraw.Draw(im).text((x+3, y+2), f'quadro {k}  {k/fps:.2f} s', fill='white')
im.quantize(128).save(saida)
