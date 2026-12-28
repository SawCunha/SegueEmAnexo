#!/usr/bin/env python3
"""Som do final 7, no SoundCraft (soundcraft-cli). So sintetizadores dele: nenhuma amostra, nada de terceiros.
Os tempos sao os QUADROS de monta.py (24 por segundo). Mudou um plano la? Mude os inicios aqui tambem.
Grava final-07-som.scraft (abre no SoundCraft), para-unity/final-07-som.ogg e, com WAV=1, tambem o .wav de 24 bits."""
import json, os, random, shutil, subprocess, sys
AQUI = os.path.dirname(os.path.abspath(__file__)); os.chdir(AQUI)
N = 718; A0, B0, C0, D0, D1, E0, F0, F1, G0, H0 = 0, 108, 154, 208, 260, 310, 390, 442, 496, 626
CH, NAO, GRUDA, J, PARA = E0 + 30, F0 + 22, F1 + 26, G0 + 58, H0 + 20
SERRA, QUAD, SENO, TRI = 0, 1, 2, 3; BUMBO, CAIXA, CHIMBAL, TOM, PRATO = 36, 38, 42, 45, 49
sorte = random.Random(7)
def sint(o1, o2, semi, det, mix, corte, res, env, a, d, s, r, fd=300, fs=30, glide=0):
    return dict(osc1_wave=o1, osc2_wave=o2, osc2_semitones=semi, osc2_detune=det, osc_mix=mix, cutoff=corte, resonance=res, filter_env_amount=env, amp_attack=a, amp_decay=d, amp_sustain=s, amp_release=r, filter_decay=fd, filter_sustain=fs, glide=glide, level=-6)
# pista: (instrumento, parametros, volume em dB, lado de -1 a 1, filtro ou None)
PISTAS = {
    'bateria':  ('drum_synth', dict(kick_decay=300, tom_decay=260, cymbal_decay=900, snare_decay=160), -6, 0, None),
    'fogo':     ('drum_synth', dict(cymbal_decay=1400, hat_decay=30, snare_decay=60, snare_snappy=100), 3, .1, dict(type=4, freq=2600, q=.7)),
    'papel':    ('drum_synth', dict(hat_decay=45, snare_decay=70, snare_snappy=100, cymbal_decay=300), -3, 0, dict(type=3, freq=900, q=.7)),
    'bipe':     ('subtractive_synth', sint(SENO, QUAD, 0, 0, 12, 5000, 0, 0, 2, 50, 100, 40), -8, .15, None),
    'metais':   ('subtractive_synth', sint(SERRA, SERRA, -12, 9, 50, 1500, 15, 45, 8, 260, 55, 160), -4, 0, None),
    'grave':    ('subtractive_synth', sint(SERRA, QUAD, -12, 5, 40, 420, 20, 30, 5, 250, 60, 120), -6, 0, None),
    'pingo':    ('subtractive_synth', sint(TRI, SENO, 12, 0, 30, 6000, 0, 10, 1, 160, 0, 160), -1, .1, None),
    'voz':      ('subtractive_synth', sint(SERRA, QUAD, 0, 14, 35, 900, 45, 28, 18, 160, 70, 90, 120, 40, 55), -2, 0, dict(type=0, freq=1050, gain=7, q=1.6)),
    'atola':    ('subtractive_synth', sint(QUAD, SERRA, -7, 30, 50, 1300, 50, 40, 1, 60, 30, 30, 60, 20), -4, 0, None),
    'buzina':   ('subtractive_synth', sint(QUAD, SERRA, 4, 6, 50, 1900, 10, 8, 10, 80, 90, 70), -5, .35, None),
    'guincho':  ('subtractive_synth', sint(SENO, TRI, 7, 11, 35, 7000, 0, 0, 15, 200, 80, 60, glide=130), -14, .2, None),
}
notas = {p: [] for p in PISTAS}
def n(pista, q, alt, dur=3, f=90): notas[pista].append((q, alt, dur, f))    # quadro, altura MIDI, quadros, forca

# A: a pancada, o fogo e o bipe comprido
for q in range(0, 26, 5): n('voz', q, (62, 65, 63, 66, 61, 64)[q//5], 3, 44)            # Toezim fala qualquer coisa
n('guincho', 30, 74, 3, 60); n('guincho', 32, 90, 8, 80)                                 # a calculadora vem
n('bateria', 40, BUMBO, 4, 127); n('bateria', 40, CAIXA, 4, 112); n('bateria', 40, PRATO, 6, 84); n('grave', 40, 38, 6, 116)
for i, a in enumerate((88, 81, 93)): n('pingo', 41 + i*2, a, 2, 80)                      # teclas da calculadora
n('bateria', 49, TOM, 3, 100); n('bateria', 57, CHIMBAL, 2, 40)
for q in range(48, 98, 6): n('fogo', q, PRATO, 8, 46 if q < 84 else 34)
q = 49
while q < 100: n('fogo', q, sorte.choice((CHIMBAL, CHIMBAL, CAIXA)), 1, sorte.randint(40, 92 if q < 86 else 55)); q += sorte.choice((1, 1, 2, 3))
for q in (62, 68, 74): n('atola', q, 43 + (q-62)//6, 3, 62); n('papel', q, CAIXA, 2, 70)  # a folha sai em tres trancos
n('bipe', 84, 83, 23, 92)
# B: vinheta de plantao propria: galope grave, tres degraus tortos e um tropeco
for i, q in enumerate((0, 2, 4, 6, 8, 10)): n('bateria', B0+q, TOM, 2, 70 + 7*i); n('grave', B0+q, 38 if i % 2 == 0 else 39, 2, 84 + 5*i)
for q, ac, d in ((12, (50, 57, 65), 4), (17, (51, 58, 66), 4), (22, (49, 56, 64, 68), 11)):
    n('bateria', B0+q, BUMBO, 4, 108); [n('metais', B0+q, a, d, 104) for a in ac]; n('grave', B0+q, ac[0]-12, d, 108)
n('bateria', B0+25, CAIXA, 3, 116); n('bateria', B0+25, BUMBO, 3, 120)                   # carimbo
for i, a in enumerate((61, 60, 59)): n('metais', B0+35+i*3, a, 3 if i < 2 else 5, 82 - 6*i)
# C: o convite, caixinha de musica
n('papel', C0+3, CAIXA, 2, 96); n('bateria', C0+5, BUMBO, 3, 74)
for q, a in ((9, 76), (14, 81), (19, 80), (24, 85), (32, 83), (37, 78), (42, 81)): n('pingo', C0+q, a, 5, 82); n('pingo', C0+q, a-12, 5, 44)
# D: flash das duas fotos, e o circulo na filha
for d in (D0, D1):
    n('papel', d, CAIXA, 2, 120); n('bateria', d, CHIMBAL, 2, 90); n('guincho', d+2, 84, 4, 50); n('guincho', d+5, 103, 16, 54)
for i, a in enumerate((69, 72, 76)): n('pingo', D0+18+i*4, a, 4, 62)
n('papel', D1+25, CAIXA, 3, 84); n('bateria', D1+28, TOM, 3, 92); n('grave', D1+30, 45, 4, 88); n('grave', D1+36, 44, 8, 92)
# E: a cara do chefe. Sem musica: primeiro nada, depois o soluco (mesmos quadros dos trancos do corpo)
for i in range(5): n('voz', E0+16+i*3, 55 + i, 2, 34 + 4*i)
n('voz', CH-2, 58, 4, 80); n('voz', CH, 69, 5, 112)
def soluco(q, base, f): n('voz', q, base+7, 4, f); n('voz', q+3, base+2, 4, f-14); n('voz', q+7, base+10, 2, f-22)
for k, q in enumerate(range(CH+4, F0-10, 12)): soluco(q, 58 - k, 110 - 2*k)
n('voz', F0-13, 67, 5, 92); n('voz', F0-9, 60, 6, 74)                                      # o ultimo fiapo
# F: o viuvo recusa
n('pingo', F0+4, 64, 4, 60)
for a in (52, 59): n('buzina', NAO, a, 5, 92)
for a in (51, 58): n('buzina', NAO+6, a, 9, 92)
n('bateria', NAO, BUMBO, 3, 116); n('bateria', NAO, CAIXA, 3, 92); n('bateria', NAO+19, TOM, 3, 78); n('papel', NAO+19, CAIXA, 3, 70)
n('voz', F0+40, 64, 5, 50); n('voz', F0+44, 60, 7, 46)
# os seis do mundo dizem nao, cada um com o seu bipe; a lingua gruda
for i, d in enumerate((0, 9, 4, 14, 7, 18)): n('bipe', F1+6+d, (76, 79, 72, 81, 74, 69)[i], 2, 92); n('bateria', F1+10+d, TOM, 2, 58)
for q in (0, 13): n('voz', F1+q, 60, 3, 40); n('voz', F1+q+3, 70, 4, 44)
n('guincho', GRUDA+1, 70, 4, 84); n('guincho', GRUDA+3, 87, 6, 88); n('pingo', GRUDA+7, 57, 5, 100); n('pingo', GRUDA+10, 64, 4, 70)
for i in range(4): n('voz', GRUDA+11+i*4, 66 + i % 2, 3, 54)
# G: minuto de silencio. So o relogio, um soluco baixo e o pao; na parada final, nada
for d in (0, 10, 15, 20, 25, 30, 40, 52): n('bateria', G0+d, CHIMBAL, 1, 58)
soluco(G0+4, 55, 48); soluco(G0+32, 54, 40)
for q in (13, 17, 22, 26): n('papel', G0+q, CHIMBAL, 1, 46)
for i in range(16):                                                                     # atolou
    n('atola', J+i, (45, 52, 46, 54)[i % 4] + i//4, 1, 118 - 2*i); n('papel', J+i, CAIXA, 1, 112 - 3*i)
    if i % 2 == 0: n('bateria', J+i, TOM, 1, 92 - 3*i)
n('bateria', J, CAIXA, 3, 120); n('pingo', J+17, 60, 4, 90); n('bipe', J+18, 88, 2, 80)
for i, a in enumerate((69, 73, 76, 81, 85, 88)): n('pingo', J+22+i*3, a, 6, 88); n('pingo', J+22+i*3, a-12, 6, 60)
for i, a in enumerate((57, 61, 64)): n('metais', J+40, a, 12, 66)
for q in (34, 50): n('bateria', J+q, TOM, 2, 62)                                        # o micro-ondas pula de alegria
# H: motor, buzina, freada, a avalanche e o balde de agua fria
for i in range(0, 20): n('grave', H0+i, 33 if i % 2 else 31, 1, 66 + i)
for q, d in ((2, 5), (9, 11)): [n('buzina', H0+q, a, d, 108) for a in (59, 64)]
n('guincho', PARA-7, 96, 3, 96); n('guincho', PARA-5, 88, 7, 92); n('bateria', PARA+5, BUMBO, 3, 100)
n('bateria', H0+25, TOM, 3, 110)
for i in range(32):
    s0 = H0 + 25 + round(i*.8) + 10                                                    # quadro em que cada toner cai
    if s0 <= H0 + 61: n('bateria', s0, TOM if i % 3 else CAIXA, 1, 56 + sorte.randint(0, 26)); n('pingo', s0, sorte.choice((48, 50, 53, 55, 60)), 2, 74)
for q in (66, 70): n('bipe', H0+q, 83, 3, 92)                                           # SEM CIANO
for i, a in enumerate((50, 49, 48)): n('metais', H0+75+i*4, a, 4 if i < 2 else 8, 84); n('grave', H0+75+i*4, a-12, 4 if i < 2 else 7, 88)

T = 40; nomes = list(PISTAS); cmd = [('session.new', dict(name='final-07-som', sample_rate=48000)), ('event.tempo', dict(bpm=60)),
    ('track.new', dict(rows=[dict(kind='instrument', format='stereo', name=p, timebase='ticks') for p in nomes] + [dict(kind='master', format='stereo', name='Mestre')]))]
for p, (ins, par, db, lado, eq) in PISTAS.items():
    cmd += [('mix.instrument', dict(track=p, plugin=ins, params=par)), ('mix.volume', dict(tracks=[p], db=db)), ('mix.pan', dict(tracks=[p], index=0, pan=max(-1, lado - .7))), ('mix.pan', dict(tracks=[p], index=1, pan=min(1, lado + .7)))]
    if eq: cmd.append(('mix.insert', dict(track=p, slot=0, plugin='eq_1band', params=eq)))
for k, p in enumerate(nomes):
    cmd.append(('midi.new_clip', dict(track=p, start=0, length=N*2000)))                # numero em amostras: 48000/24
    for q, alt, dur, f in sorted(notas[p]):
        assert 0 <= q < N, (p, q)
        cmd.append(('midi.note_add', dict(clip=len(nomes) + 2 + k, pitch=alt, start_ticks=q*T, length_ticks=max(20, dur*T - 4), velocity=max(1, min(127, f)))))
cmd += [('mix.insert', dict(track='Mestre', slot=0, plugin='room_reverb', params=dict(mix=9, decay=.6, size=30, low_cut=200, damping=5000))),
        ('mix.volume', dict(tracks=['Mestre'], db=float(os.environ.get('MESTRE', '6'))))]    # sem limitador: o volume ja deixa folga
open('som.txt', 'w').write('\n'.join(f'{c} {json.dumps(p)}' for c, p in cmd) + '\n')
r = subprocess.run(['soundcraft-cli', 'script', 'som.txt', '--save', 'final-07-som.scraft', '--bounce', 'final-07-som.wav', '--start', '0', '--end', str(N/24)], capture_output=True, text=True); os.remove('som.txt')
if r.returncode: sys.exit(r.stderr[-800:])
ids = [json.loads(l.split(': ', 1)[1])['clip'] for l in r.stdout.splitlines() if l.startswith('midi.new_clip')]
if ids != [len(nomes) + 2 + k for k in range(len(nomes))]: sys.exit(f'clipes com numero inesperado: {ids}')
print('notas', sum(map(len, notas.values())))
subprocess.run('ffmpeg -v error -y -i final-07-som.wav -c:a libvorbis -q:a 7 para-unity/final-07-som.ogg'.split(), check=True)
if not os.environ.get('WAV'): os.remove('final-07-som.wav')     # 9 MB; o .ogg e o que fica
shutil.rmtree('Backups', ignore_errors=True)                    # copia que o SoundCraft faz ao salvar por cima
