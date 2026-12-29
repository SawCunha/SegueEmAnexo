#!/usr/bin/env python3
"""Compara o que saiu da Unity com o OGG original, emendado nele mesmo. Precisa de numpy e ffmpeg.
    python3 confere_som.py <pasta gravada> <arte/som/para-unity>
atraso: amostras fora do lugar previsto por PlayScheduled, antes e depois da emenda (iguais = a emenda não abre buraco).
erro: diferença para o original, em dB abaixo do som, longe da emenda e nos 20 ms em volta dela."""
import glob, os, subprocess, sys
import numpy as np
pasta, arte = sys.argv[1:3]
def original(nome, _c={}):
    if nome not in _c:
        b = subprocess.run(['ffmpeg', '-v', 'error', '-i', f'{arte}/{nome}.ogg', '-f', 'f32le', '-ac', '2', '-ar', '48000', '-'], capture_output=True, check=True).stdout
        est = subprocess.run(['ffprobe', '-v', 'error', '-show_entries', 'stream=channels', '-of', 'csv=p=0', f'{arte}/{nome}.ogg'], capture_output=True, text=True).stdout.strip()
        _c[nome] = np.frombuffer(b, np.float32).reshape(-1, 2)[:, 0] * (1 if est == '2' else 2 ** .5), est
    return _c[nome][0]
def atraso(x, ref, em, n, busca=2400):
    """Onde o trecho x[em:em+n] casa com ref (já alinhada ao previsto). Devolve amostras e correlação."""
    a = x[em:em + n].astype(np.float64); b = ref[em - busca:em + n + busca].astype(np.float64)
    if a.std() < 1e-6: return None, 0
    N = 1 << int(np.ceil(np.log2(len(b) + n))); c = np.fft.irfft(np.fft.rfft(b, N) * np.conj(np.fft.rfft(a, N)), N)[:2 * busca + 1]
    e = np.sqrt(np.convolve(b * b, np.ones(n), 'valid')[:2 * busca + 1] * (a * a).sum()) + 1e-12
    k = int(np.argmax(c / e)); return busca - k, float((c / e)[k])
def erro(x, r, a, b):
    x, r = x[a:b].astype(np.float64), r[a:b].astype(np.float64); g = (x @ r) / max(r @ r, 1e-12)
    return 20 * np.log10(np.std(x - g * r) / max(np.std(g * r), 1e-9) + 1e-9)
def ler(f):
    x = np.fromfile(f[:-4] + '.f32', np.float32); return x, open(f).read().split()

for f in sorted(glob.glob(pasta + '/*.txt')):
    base = os.path.basename(f)[:-4]; x, c = ler(f)
    if base.startswith('camadas'): continue
    carga, nome = base.split('-', 1); taxa, ini, saltos, hora, amostras = int(c[0]), float(c[1]), int(c[2]), float(c[3]), int(c[4])
    r = original(nome); n = len(r); s0 = round((hora - ini) * taxa); entra = amostras - 4 * 48000 if amostras / 48000 > 8 else 0
    ref = r[(np.arange(len(x) + 9600) - s0 + entra) % n]           # o que deveria ter saído
    em = s0 + amostras - entra                                     # a emenda
    p = min(24000, (em - s0) // 2 - 2500); a1, k1 = atraso(x, ref, em - p - 2500, p); a2, k2 = atraso(x, ref, em + 200, p)
    d = a1 or 0; rr = np.roll(ref, d)
    pulo = np.abs(np.diff(x)); emd = em + d
    print(f'{carga:14}{nome:30} amostras {amostras} (orig. {n})  atraso {a1:+d} / {a2:+d}  semelhança {k1:.4f}/{k2:.4f}  erro {erro(x, rr, emd - 20000, emd - 2000):6.1f} dB, na emenda {erro(x, rr, emd - 960, emd + 960):6.1f} dB'
          f'  maior degrau na emenda {pulo[emd - 3:emd + 3].max():.4f} (resto {pulo[emd - 48000:emd - 100].max():.4f})  blocos fora de hora {saltos}')

grupos = sorted({os.path.basename(f)[:-6] for f in glob.glob(pasta + '/camadas-*.txt')})
nomes = ['musica_partida_1_expediente', 'musica_partida_2_acumulo', 'musica_partida_3_pane']
for g in grupos:
    print(g)
    for i, nome in enumerate(nomes):
        x, c = ler(f'{pasta}/{g}-{i + 1}.txt'); taxa, ini, saltos, hora = int(c[0]), float(c[1]), int(c[2]), float(c[3]); r = original(nome)
        s0 = round((hora - ini) * taxa); ref = r[(np.arange(len(x) + 9600) - s0) % len(r)]
        res = []
        for t in (3, 8, 18, 28, 36, 48, 70, 76.0, 77.2, 85, 90):    # segundos de música
            p = saltos * 1024 if t > 41 else 0                      # na pausa, a Unity manda blocos mudos com a hora parada
            k = s0 + int(t * 48000)
            if k + p + 24000 > len(x): break
            a, q = atraso(x[p:], ref, k, 24000); res.append(f'{t:g}s: ' + ('mudo' if a is None else f'{a:+d} ({q:.3f})'))
        print(f'  camada {i + 1}, no começo {c[7]}, fora de hora {saltos}: ' + '  '.join(res))
