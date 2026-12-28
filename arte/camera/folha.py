#!/usr/bin/env python3
"""Monta folha-de-poses.png: todas as poses, no tamanho real da janela (610x270)."""
import sys
sys.dont_write_bytecode = True
from PIL import Image, ImageDraw, ImageFont
from camera import AQUI, POSES, Sala
F = ImageFont.truetype('/usr/share/fonts/truetype/ibm-plex/IBMPlexSansCondensed-Bold.ttf', 26)
FOLHA = [('Parado', 'parado', {}), ('Olha para a coisa', 'acompanha', {}), ('Susto', 'susto', {}), ('Alegria', 'alegria', {}), ('Medo do fogo', 'medo', {}), ('Tédio', 'tedio', {}), ('Olha para a sua tela', 'tela', {}),
    ('Só dele: caneca de luxo, gole, puxão, muuu', 'parado', {'toezim': 'exibe', 'seu-tiao': 'gole', 'seu-geraldao': 'puxa', 'mimosa': 'muuu', 'minino': 'pergunta'}), ('18h: noite, jogo na TV, La Niña', 'acompanha', {}), ('Feriado do final 9', None, {})]
c = Image.new('RGB', (1260, 5*316+10), '#2a1726'); d = ImageDraw.Draw(c)
for i, (nome, p, so) in enumerate(FOLHA):
    s = Sala(list(POSES), 'ceu_noite' if '18h' in nome else 'ceu_tarde' if i % 2 else 'ceu_manha'); s.coisa = (-300, -150); s.porta = 1
    if p is None: s.feriado(); s.porta = 0; s.alvo_escuro = .5
    else: [s.reage(q, so.get(q, p), 9, 1) for q in POSES]
    if '18h' in nome: s.tv = True; s.ar = 'la_nina'; s.alvo_escuro = .35; s.coisa = (738, 80)
    if p == 'medo': s.alvo_fogo = 1
    for _ in range(40): s.passo(1/24)
    x, y = 10+(i % 2)*625, 10+(i//2)*316; d.text((x+4, y+14), nome, '#ffc928', F, 'lm'); c.paste(s.desenha().resize((610, 270), Image.LANCZOS), (x, y+32))
c.save(AQUI+'/folha-de-poses.png', optimize=True)
