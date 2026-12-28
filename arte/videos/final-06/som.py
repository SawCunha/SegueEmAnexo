#!/usr/bin/env python3
"""Som do final 6, no SoundCraft (soundcraft-cli). So sintetizadores dele: nenhuma amostra, nada de terceiros.
Os tempos sao os QUADROS de monta.py (24 por segundo). Mudou um plano la? Mude os inicios aqui tambem.
Grava final-06-som.scraft (abre no SoundCraft), para-unity/final-06-som.ogg e, com WAV=1, tambem o .wav de 24 bits."""
import json, os, random, shutil, subprocess, sys
AQUI = os.path.dirname(os.path.abspath(__file__)); os.chdir(AQUI)
N = 718; A0, B0, C0, D0, E0, F0, G0, H0, H1, I0, J0 = 0, 96, 150, 210, 254, 304, 378, 436, 484, 516, 630
PAROU, REGA, PLIM, PUFF, APAGA, POP, INALA, CARIMBA, VIU = 44, F0+30, F0+58, H0+9, H0+26, I0+46, I0+78, (J0+12, J0+30), J0+24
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

# A vinheta do plantao: nota por nota a do final 7. Toca nas duas entradas do plantao
def vinheta(B0):
    for i, q in enumerate((0, 2, 4, 6, 8, 10)): n('bateria', B0+q, TOM, 2, 70 + 7*i); n('grave', B0+q, 38 if i % 2 == 0 else 39, 2, 84 + 5*i)
    for q, ac, d in ((12, (50, 57, 65), 4), (17, (51, 58, 66), 4), (22, (49, 56, 64, 68), 11)):
        n('bateria', B0+q, BUMBO, 4, 108); [n('metais', B0+q, a, d, 104) for a in ac]; n('grave', B0+q, ac[0]-12, d, 108)
    n('bateria', B0+25, CAIXA, 3, 116); n('bateria', B0+25, BUMBO, 3, 120)                   # carimbo
    for i, a in enumerate((61, 60, 59)): n('metais', B0+35+i*3, a, 3 if i < 2 else 5, 82 - 6*i)
# A: a festa (sambinha torto) ate o quadro 44; ai a musica cai e so o chefe fala
for q in range(0, 44, 4):
    n('bateria', q, BUMBO if q % 8 == 0 else TOM, 2, 84); n('papel', q+2, CHIMBAL, 1, 70)
    if q % 8 == 4: n('bateria', q+2, CAIXA, 1, 62)
for q, a in ((0, 69), (3, 73), (6, 76), (8, 78), (12, 76), (16, 73), (19, 74), (22, 78), (24, 81), (28, 78), (32, 76), (35, 78), (38, 81), (41, 83)): n('metais', q, a, 2, 80); n('pingo', q, a, 2, 54)
for q, a in ((0, 45), (8, 50), (16, 45), (24, 50), (32, 52), (40, 52)): n('grave', q, a, 4, 84)
for q in (6, 17, 28, 39): n('voz', q, 72, 2, 56); n('voz', q+2, 76, 2, 48)                 # a ala grita nos pulos
n('guincho', 28, 90, 12, 44)                                                              # ele empalidece
n('guincho', PAROU, 98, 1, 100); n('guincho', PAROU+1, 60, 5, 100); n('papel', PAROU, CAIXA, 2, 100)   # o disco arranha
for q, a in zip((46, 49, 52, 55, 60, 63, 66, 69), (57, 60, 64, 66, 57, 59, 63, 68)): n('voz', q, a, 2, 108)
for q in (80, 87): n('bipe', q, 88, 1, 46)                                                # a impressora, sem graca
n('bateria', 76, CHIMBAL, 1, 44); n('bateria', 91, CHIMBAL, 1, 44)                        # papel picado no chao
vinheta(B0)
# C: as paginas caem, todas com a mesma nota
for i, d in enumerate((0, 9, 15, 20, 24, 28, 32)):
    q = C0 + d + (4 if d else 0); n('papel', max(C0, q-3), CHIMBAL, 2, 74); n('papel', q, CAIXA, 1, 104); n('bateria', q, TOM, 2, 74); n('pingo', q, 64, 2, 70)
for q in range(C0+4, D0-4, 12): n('grave', q, 38, 4, 62)
n('metais', C0+44, 57, 5, 60); n('metais', C0+50, 56, 8, 62)
# D: flash, e o circulo
n('papel', D0, CAIXA, 2, 120); n('bateria', D0, CHIMBAL, 2, 90); n('guincho', D0+2, 84, 3, 50); n('guincho', D0+5, 103, 14, 54)
n('papel', D0+21, CAIXA, 3, 88); n('bateria', D0+24, TOM, 3, 96); n('grave', D0+26, 45, 4, 88); n('grave', D0+32, 44, 9, 92)
# E: musiquinha de recepcao; a samambaia olha de lado
for q, a in ((0, 72), (6, 76), (12, 79), (18, 83), (24, 81), (30, 79), (36, 76), (42, 74)): n('pingo', E0+q, a, 5, 72)
for q, a in ((0, 48), (12, 52), (24, 53), (36, 55)): n('grave', E0+q, a, 7, 50); n('papel', E0+q+6, CHIMBAL, 1, 40)
n('voz', E0+21, 52, 3, 46)
# F: a cara do chefe. Sem musica: agua, pingo e um broto
for q in range(F0, G0, 12): n('bateria', q, CHIMBAL, 1, 62 if (q-F0) % 24 == 0 else 48)      # o relogio da recepcao
for q in range(F0, G0, 8): n('grave', q, 33, 8, 26)                                         # zumbido baixo da sala: nao e defeito, e constrangimento
for i in range(11): q = REGA + 4 + round(i*1.7); n('pingo', q, (88, 93, 86, 91, 95)[i % 5], 1, 70); n('fogo', q, CHIMBAL, 1, 46)
for q, a in ((F0+49, 74), (F0+55, 71), (F0+73, 74)): n('pingo', q, a, 2, 66)
n('guincho', PLIM, 79, 2, 60); n('guincho', PLIM+2, 91, 4, 66); n('pingo', PLIM+3, 88, 6, 96)
# G: a mesma vinheta; a batida do vaso cai na pancada do carimbo. Depois, a assembleia
vinheta(G0)
for f, a in ((0, 67), (5, 71), (3, 62)):
    for k in (0, 2, 4): n('voz', G0+4+f+7*k, a, 2, 50 if k < 3 else 72)
for q in range(G0+46, H0, 6): n('bateria', q, TOM, 2, 84); n('voz', q, 64, 2, 78)
# H: todo mundo puxa o ar, estufa e segura; o fogo apaga
for i in range(4): n('fogo', H0+i*2, CHIMBAL, 1, 50 + 12*i); n('guincho', H0+i*2, 70 + 4*i, 1, 40 + 8*i)
for i, a in enumerate((60, 64, 67)): n('bateria', PUFF+i, TOM, 1, 104); n('pingo', PUFF+i, a, 3, 96)
for q in range(PUFF+3, APAGA-4, 3): n('fogo', q, CHIMBAL, 1, 48)
n('papel', APAGA-3, PRATO, 6, 104); n('fogo', APAGA-3, PRATO, 8, 84); n('guincho', APAGA-2, 66, 7, 54)
for i, q in enumerate(range(PUFF+8, H1, 5)): n('atola', q, 50 + i, 2, 48 + 3*i)
for i, q in enumerate(range(H1, I0, 4)): n('grave', q, 33 + i % 2, 3, 84 + 2*i); n('atola', q+2, 45 + i, 2, 60 + 3*i)
for i, a in enumerate((83, 88, 85, 90)): n('pingo', H1+12+i*4, a, 3, 64)                  # a planta, de folga
# I: a forca, o ploc, o voo e o ar
for i, q in enumerate(range(I0+3, POP-2, 3)): n('atola', q, 45 + i, 2, 62 + 4*i); n('grave', q, 34 + i//2, 2, 70 + 3*i)
for i in range(4): n('voz', I0+6+i*10, 50 + 3*i, 8, 60 + 8*i)
n('pingo', POP, 72, 1, 118); n('pingo', POP+1, 84, 3, 110); n('bateria', POP, TOM, 2, 104)
for i, a in enumerate((76, 79, 83, 81, 84, 88, 86, 83)): n('pingo', POP+5+i*3, a, 3, 62)
n('guincho', INALA-4, 74, 2, 70); n('guincho', INALA-1, 86, 4, 84); n('fogo', INALA-4, CAIXA, 3, 70)
n('voz', INALA+7, 71, 4, 92); n('voz', INALA+12, 66, 5, 82); n('voz', INALA+18, 62, 9, 68)
for a in (57, 61, 64): n('metais', INALA+12, a, 16, 56)
# J: fanfarra de heroi, que murcha. A samambaia trabalha
for q, a in ((0, 62), (4, 66), (8, 69), (12, 74), (16, 78)): n('metais', J0+q, a, 3, 92); n('grave', J0+q, a-24, 3, 80)
for q in (4, 8, 16): n('bateria', J0+q, TOM, 2, 70)
for t in CARIMBA: n('bateria', t, CAIXA, 2, 112); n('bateria', t, BUMBO, 3, 116); n('papel', t, CAIXA, 2, 90)
n('metais', VIU, 73, 2, 74); n('metais', VIU+3, 70, 4, 60)
for i, a in enumerate((76, 81, 85, 88)): n('pingo', CARIMBA[1]+2+i*2, a, 3, 84)
n('voz', J0+36, 60, 4, 54); n('voz', J0+41, 57, 6, 46)
n('bateria', J0+48, CAIXA, 2, 88); n('bateria', J0+48, BUMBO, 3, 96)
for i, a in enumerate((50, 49, 48)): n('metais', J0+58+i*4, a, 3 if i < 2 else 8, 84); n('grave', J0+58+i*4, a-12, 3 if i < 2 else 7, 88)

T = 40; nomes = list(PISTAS); cmd = [('session.new', dict(name='final-06-som', sample_rate=48000)), ('event.tempo', dict(bpm=60)),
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
r = subprocess.run(['soundcraft-cli', 'script', 'som.txt', '--save', 'final-06-som.scraft', '--bounce', 'final-06-som.wav', '--start', '0', '--end', str(N/24)], capture_output=True, text=True); os.remove('som.txt')
if r.returncode: sys.exit(r.stderr[-800:])
ids = [json.loads(l.split(': ', 1)[1])['clip'] for l in r.stdout.splitlines() if l.startswith('midi.new_clip')]
if ids != [len(nomes) + 2 + k for k in range(len(nomes))]: sys.exit(f'clipes com numero inesperado: {ids}')
print('notas', sum(map(len, notas.values())))
subprocess.run('ffmpeg -v error -y -i final-06-som.wav -c:a libvorbis -q:a 7 para-unity/final-06-som.ogg'.split(), check=True)
if not os.environ.get('WAV'): os.remove('final-06-som.wav')     # 9 MB; o .ogg e o que fica
shutil.rmtree('Backups', ignore_errors=True)                    # copia que o SoundCraft faz ao salvar por cima
