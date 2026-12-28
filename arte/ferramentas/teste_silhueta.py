#!/usr/bin/env python3
"""Gera personagens/teste-silhueta-cinza-tamanho.png: silhueta, cinza e tamanho real da camera (90 px)."""
import os
from PIL import Image
A = os.path.dirname(os.path.dirname(os.path.abspath(__file__))) + '/personagens/'
ns = 'seu-geraldao toezim cidinha minino seu-tiao mimosa cadeira-7'.split()
ims = [Image.open(A+n+'.png').convert('RGBA') for n in ns]; ims = [i.resize((i.width*2//5, 360)) for i in ims]
o = Image.new('RGB', (sum(i.width for i in ims), 860), '#fff6e0'); x = 0
for i in ims:
    o.paste((20, 12, 20), (x, 10), i.getchannel('A').point(lambda v: 255 if v > 150 else 0))
    g = Image.new('RGB', i.size, '#b9d0a8'); g.paste(i, (0, 0), i); o.paste(g.convert('L').convert('RGB'), (x, 390))
    p = i.resize((i.width//4, 90)); o.paste(p, (x+i.width//3, 762), p); x += i.width
o.save(A+'teste-silhueta-cinza-tamanho.png')
