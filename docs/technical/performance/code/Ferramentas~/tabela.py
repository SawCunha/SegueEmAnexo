#!/usr/bin/env python3
"""Uma linha por medida: mediana das repetições e, entre parênteses, a menor e a maior.   python3 tabela.py <arquivo.csv>..."""
import csv, sys
COL = [('quadro_media', 'quadro méd', 2), ('quadro_p99', 'quadro 99%', 2), ('quadro_pior', 'quadro pior', 1), ('cpu_principal_p50', 'CPU 50%', 2), ('cpu_principal_p99', 'CPU 99%', 2), ('tela_p50', 'tela 50%', 2),
       ('tela_p99', 'tela 99%', 2), ('gpu_p50', 'placa 50%', 2), ('gpu_p99', 'placa 99%', 2), ('desenhos_media', 'desenhos', 0), ('trocas_media', 'trocas', 0), ('gc_bytes_media', 'B/quadro', 1), ('quadros_com_gc', 'quadros c/ GC', 0),
       ('ram_pico_mb', 'RAM pico', 0), ('ram_pss_mb', 'RAM pss', 0), ('carga_antes', 'carga', 0)]
print('| rodada | n | ' + ' | '.join(c[1] for c in COL) + ' |\n|' + '---|' * (len(COL) + 2))
for f in sys.argv[1:]:
    g = {}
    for r in csv.DictReader(open(f)): g.setdefault(r['rodada'].split('#')[0], []).append(r)
    for n, rs in g.items():
        c = []
        for k, _, d in COL:
            v = sorted(float(r[k]) for r in rs); m = v[len(v) // 2]
            c.append(f'{m:.{d}f} ({v[0]:.{d}f}–{v[-1]:.{d}f})' if k.endswith(('p50', 'p99')) else f'{m:.{d}f}')
        print(f'| {n} | {len(rs)} | ' + ' | '.join(c) + ' |')
