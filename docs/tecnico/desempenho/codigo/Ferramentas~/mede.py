#!/usr/bin/env python3
"""Roda as medidas, uma execução por rodada, em tela virtual, e junta tudo num CSV com a carga da máquina.
    python3 mede.py <pasta dos builds> <pasta de saída> <lista: principal | partes | video | som | solto | video-solto | fraco> [repetições]"""
import csv, os, shlex, subprocess, sys, threading, time
BUILDS, SAIDA, QUAL = sys.argv[1:4]; VEZES = int(sys.argv[4]) if len(sys.argv) > 4 else 3
SEG = 15  # s por rodada; conferido contra rodadas de 60 s
os.makedirs(SAIDA, exist_ok=True)
V = dict(A='-fogo Painter -figurinhas elementos', B='-fogo Textura -figurinhas elementos', C='-fogo Malha -figurinhas malha',
         D='-fogo Material -figurinhas malha', E='-fogo Textura -figurinhas malha')
BOM = ' -esconder escala'; R = []
if QUAL == 'principal':
    for lim in (0, 60):
        for at in (0, 1):
            for v, a in V.items(): R.append((f'{v}{"-atualizacao" if at else ""}-{lim or "livre"}', 'linux', f'{a}{BOM} -atualizacao {at} -limite {lim} -aquecer 3 -segundos {SEG}'))
elif QUAL == 'partes':  # tudo sobre a E, livre, 20 s
    base = V['E'] + BOM
    for n, a in dict(base='', visibility='-esconder visibility', sem_camera='-camera 0', camera_15fps='-camerafps 15', pecas_soltas='-soltas 1', sem_figurinhas='-figurinhas nenhuma',
                     sem_fogo='-fogo Nenhum', sem_danca='-danca 0', lanterna_painter='-lanterna painter', sem_lanterna='-lanterna nenhuma').items():
        t = shlex.split(base); x = shlex.split(a)
        for i in range(0, len(x), 2):
            if x[i] in t: t[t.index(x[i]) + 1] = x[i + 1]
            else: t += x[i:i + 2]
        R.append(('parte-' + n, 'linux', ' '.join(t) + f' -aquecer 3 -segundos {SEG}'))
    R.append(('parte-como_no_prototipo', 'linux', f'-fogo Painter -figurinhas elementos -lanterna painter -esconder visibility -aquecer 3 -segundos {SEG}'))
elif QUAL == 'fraco':  # só um núcleo e a linha gêmea dele, para imitar processador com menos núcleos (não imita o mais lento)
    for v in 'AE': R.append((f'fraco-{v}', 'linux', f'{V[v]}{BOM} -limite 0 -aquecer 3 -segundos {SEG}'))
elif QUAL == 'solto':
    for v in 'ABE': R.append((f'solto-{v}', 'linux-solto', f'{V[v]}{BOM} -limite 0 -aquecer 3 -segundos {SEG}'))
elif QUAL == 'video-solto': R.append(('video-sem-modo-dev', 'linux-solto', f'-teste video -modo acerto {V["E"]}{BOM} -limite 60'))
elif QUAL == 'video':
    for m in ('acerto', 'dsp', 'solto'): R.append((f'video-{m}', 'linux', f'-teste video -modo {m} {V["E"]}{BOM} -limite 60'))
elif QUAL == 'som':
    for c in ('NaMemoria', 'Descomprimido', 'Fluxo'): R.append((f'som-{c}', 'linux', f'-teste som -som camadas -comcena 1 -carga {c} {V["E"]}{BOM} -limite 60'))
def placa(): return subprocess.run(['nvidia-smi', '--query-gpu=clocks.gr,utilization.gpu', '--format=csv,noheader,nounits'], capture_output=True, text=True).stdout.strip().split(', ')
tudo = f'{SAIDA}/{QUAL}.csv'
for vez in range(1, VEZES + 1):
    for nome, build, args in R:
        rot = f'{nome}#{vez}'; arq = f'{SAIDA}/{rot}'; meio = []
        t = threading.Timer(15, lambda: meio.extend(placa())); t.start(); antes = os.getloadavg()[0]
        subprocess.run(['xvfb-run', '-a', '-s', '-screen 0 640x360x24', *(['taskset', '-c', '0,6'] if QUAL == 'fraco' else []), 'timeout', '180', f'{BUILDS}/{build}/Desempenho.x86_64', '-screen-width', '320', '-screen-height', '180', '-screen-fullscreen', '0',
                        '-textura', '1', '-saida', arq + '.csv', '-foto', arq, '-rotulo', rot, '-logFile', arq + '.log'] + shlex.split(args), stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
        t.cancel(); log = open(arq + '.log').read()
        if 'FIM DA RODADA' not in log or 'Exception:' in log: print('FALHOU', rot, flush=True)
        if os.path.isfile(arq + '.csv'):
            l = next(csv.DictReader(open(arq + '.csv'))); l.update(carga_antes=f'{antes:.1f}', carga_depois=f'{os.getloadavg()[0]:.1f}', placa_mhz=(meio + ['', ''])[0], placa_uso=(meio + ['', ''])[1])
            novo = not os.path.exists(tudo)
            with open(tudo, 'a', newline='') as s:
                w = csv.DictWriter(s, l.keys())
                if novo: w.writeheader()
                w.writerow(l)
        print(time.strftime('%H:%M'), rot, 'carga', f'{antes:.1f}', flush=True)
