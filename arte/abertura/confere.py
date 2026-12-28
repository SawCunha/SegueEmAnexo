#!/usr/bin/env python3
"""Mede o que foi exportado: duração, taxa, quadros, pico, saltos (estalo) e a hora da batida no som e na imagem."""
import json, os, re, subprocess, sys, wave
from array import array
A = os.path.dirname(os.path.abspath(__file__)); ruim = []
def sh(*a): return subprocess.run(a, capture_output=True, text=True)
def video(f, q, fps, som):
    d = json.loads(sh('ffprobe', '-v', 'error', '-count_frames', '-show_entries', 'stream=codec_name,codec_type,width,height,r_frame_rate,nb_read_frames', '-show_entries', 'format=duration', '-of', 'json', f'{A}/{f}').stdout)
    v = next(s for s in d['streams'] if s['codec_type'] == 'video'); tem = any(s['codec_type'] == 'audio' for s in d['streams'])
    ok = int(v['nb_read_frames']) == q and v['r_frame_rate'] == f'{fps}/1' and v['width'] == 1920 and tem == som
    print('ok  ' if ok else 'RUIM', f, v['codec_name'], f"{v['width']}x{v['height']}", v['r_frame_rate'], v['nb_read_frames'], 'quadros', d['format']['duration'][:6] + ' s', 'com som' if tem else 'sem som', os.path.getsize(f'{A}/{f}')//1024, 'KB')
    if not ok: ruim.append(f)
def som(f, batida=None):
    w = wave.open(f'{A}/{f}'); sr, ch, lb = w.getframerate(), w.getnchannels(), w.getsampwidth(); b = w.readframes(w.getnframes())
    n = len(b)//(ch*lb); x = [max((int.from_bytes(b[(i*ch+c)*lb:(i*ch+c+1)*lb], 'little', signed=True) for c in range(ch)), key=abs)/2**(8*lb-1) for i in range(n)]
    import math
    pico = 20*math.log10(max(map(abs, x))); l = sh('ffmpeg', '-hide_banner', '-nostats', '-i', f'{A}/{f}', '-af', 'loudnorm=print_format=json', '-f', 'null', '-').stderr; lufs = re.search(r'"input_i" : "([-\d.]+)"', l).group(1)
    ponta = max(map(abs, x[:4] + x[-4:])); cheio = sum(1 for v in x if abs(v) > .985)
    jan = sr//100; en = [sum(v*v for v in x[i:i+jan])/jan for i in range(0, n-jan, jan)]
    txt = ''
    if batida is not None:                          # a maior subida de energia perto da batida
        o = int(batida*100); k = max(range(o-15, o+15), key=lambda i: en[i] - en[i-1]); txt = f'maior ataque perto da batida: {k/100:.2f} s (alvo {batida:.2f})'
        if abs(k/100 - batida) > .021: ruim.append(f + ' fora da batida')
    ok = pico < -1 and cheio == 0 and ponta < .02
    print('ok  ' if ok else 'RUIM', f, f'{n/sr:.2f} s  pico {pico:.1f} dB  {lufs} LUFS  pontas {ponta:.4f}  amostras no teto {cheio}', txt)
    if not ok: ruim.append(f)
if 'som' not in sys.argv:
    for f, q in (('tremos', 360), ('logo', 216)): video(f'matriz/{f}.mp4', q, 60, False); video(f'para-unity/{f}.webm', q//2, 30, False)
    video('previa-abertura.mp4', 360 + 1200 + 216 + 108, 60, True)
som('som/tremos.wav', 266/60); som('som/plim.wav'); som('som/logo.wav', 1.8)
print('TUDO CERTO' if not ruim else f'PROBLEMAS: {ruim}'); sys.exit(bool(ruim))
