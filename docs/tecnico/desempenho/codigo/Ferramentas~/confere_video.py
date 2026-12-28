#!/usr/bin/env python3
"""Desvio entre som e quadro mostrado, em ms (positivo = som na frente), por trecho.   python3 confere_video.py <rodada.csv.desvio.csv>..."""
import csv, sys
for f in sys.argv[1:]:
    ls = list(csv.DictReader(open(f))); print(f.split('/')[-1].split('.csv')[0], '| linhas', len(ls), '| acertos do som', ls[-1]['acertos'], '| terminou em', ls[-1]['t'], 's, vídeo', ls[-1]['video_s'], 'som', ls[-1]['som_s'])
    for fase in ('inicio', 'pausa', 'retomada', 'travada'):
        q = [l for l in ls if l['fase'] == fase]
        if not q: continue
        d = [(float(l['som_s']) - float(l['quadro_mostrado_s'])) * 1000 for l in q if float(l['video_s']) < 29.8]
        if not d: continue
        o = sorted(d); n = len(o); t0 = float(q[0]['t']); cauda = [x for x, l in zip(d, q) if float(l['t']) - t0 > 1]
        c = sorted(cauda) or o
        print(f'   {fase:9} mediana {o[n // 2]:+6.0f}  1% {o[n // 100]:+6.0f}  99% {o[-1 - n // 100]:+6.0f}  | depois de 1 s: mediana {c[len(c) // 2]:+6.0f}, de {c[0]:+.0f} a {c[-1]:+.0f}')
