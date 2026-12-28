#!/usr/bin/env python3
"""Som do final 2, no SoundCraft (soundcraft-cli). So sintetizadores dele: nenhuma amostra, nada de terceiros.
Os tempos sao os QUADROS de monta.py (24 por segundo). Mudou um plano la? Mude os inicios aqui tambem.
Grava final-02-som.scraft (abre no SoundCraft), para-unity/final-02-som.ogg e, com WAV=1, tambem o .wav de 24 bits."""
import json, os, random, shutil, subprocess, sys
AQUI = os.path.dirname(os.path.abspath(__file__)); os.chdir(AQUI)
N = 720; A0, B0, C0, D0, E0, F0, G0, H0, I0 = 0, 76, 122, 210, 262, 318, 420, 470, 606
ABRE, FALA, VACA, SAI, LUZ = 11, 18, C0+14, C0+28, C0+36
CAI = [F0+8] + [F0 + 14 + round(74*(i/33)**.6) for i in range(1, 34)]; TOCA, CEDE = (G0+17, G0+23), G0+29
CHEGA, JOGA, POUSA, QUEBRA = H0+40, H0+52, H0+66, H0+82; VEM, POE = I0+34, I0+58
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

# A vinheta do plantao: nota por nota a do final 7
def vinheta(B0):
    for i, q in enumerate((0, 2, 4, 6, 8, 10)): n('bateria', B0+q, TOM, 2, 70 + 7*i); n('grave', B0+q, 38 if i % 2 == 0 else 39, 2, 84 + 5*i)
    for q, ac, d in ((12, (50, 57, 65), 4), (17, (51, 58, 66), 4), (22, (49, 56, 64, 68), 11)):
        n('bateria', B0+q, BUMBO, 4, 108); [n('metais', B0+q, a, d, 104) for a in ac]; n('grave', B0+q, ac[0]-12, d, 108)
    n('bateria', B0+25, CAIXA, 3, 116); n('bateria', B0+25, BUMBO, 3, 120)                   # carimbo
    for i, a in enumerate((61, 60, 59)): n('metais', B0+35+i*3, a, 3 if i < 2 else 5, 82 - 6*i)
for q in (0, 5): n('pingo', q, 60, 2, 50)
# A: a trava, a porta range, a mariposa bate asa; ele explica
n('papel', ABRE, CHIMBAL, 1, 96); n('atola', ABRE, 55, 1, 88); n('guincho', ABRE+3, 74, 6, 70); n('bateria', ABRE+11, CAIXA, 2, 84); n('bateria', ABRE+11, BUMBO, 3, 90)
for i, q in enumerate(range(ABRE+8, 58, 4)): n('fogo', q, CHIMBAL, 1, 66 - (i % 2)*16); n('guincho', q, 96 - (i % 3), 1, 26)
for i, a in enumerate((57, 62, 60, 57, 55, 57, 60, 57, 53, 50)): n('voz', FALA+2+i*3, a, 2, 96)
n('pingo', 58, 86, 3, 88); n('voz', 62, 64, 6, 58)
for q in range(0, B0, 8): n('grave', q, 45, min(8, B0-q), 78)
vinheta(B0)
# C: helicoptero (batida de helice), sirene baixa; achou a vaca; achou o banco
for q in range(C0, D0, 2): n('bateria', q, TOM, 1, 54 if (q//2) % 2 else 42); n('grave', q, 31, 1, 72)
for i, q in enumerate(range(C0, D0-8, 8)): n('bipe', q, (69, 74)[i % 2], 7, 34)
n('papel', VACA, CHIMBAL, 1, 100); n('pingo', VACA, 74, 3, 90); n('voz', VACA+2, 45, 10, 110); n('voz', VACA+2, 52, 10, 76)
n('papel', LUZ, CHIMBAL, 1, 110); n('bateria', LUZ, BUMBO, 4, 108)
for a in (50, 53, 57, 62): n('metais', LUZ, a, 9, 74)
for q in (LUZ+10, LUZ+14, LUZ+24, LUZ+34): n('voz', q, 74, 2, 56); n('voz', q+2, 71, 2, 48)
# D: a foto; o circulo risca
n('papel', D0, CAIXA, 1, 112); n('guincho', D0, 96, 3, 58); n('papel', D0+11, PRATO, 3, 92); n('bateria', D0+14, TOM, 2, 88)
for q in range(D0+4, E0-2, 9): n('grave', q, 38, 4, 74)
for i, a in enumerate((62, 60, 57)): n('metais', D0+22+i*7, a, 6, 58)
# E: o plantao muda de ideia: fanfarra curta, em tom maior
for i, (q, a) in enumerate(((0, 62), (4, 66), (8, 69), (12, 74))): n('metais', E0+q, a, 4 if i < 3 else 10, 92); n('grave', E0+q, 38, 3, 90)
n('bateria', E0+12, PRATO, 8, 76); n('papel', E0+22, CAIXA, 2, 100); n('bateria', E0+22, BUMBO, 3, 112)
for i, a in enumerate((86, 90, 93)): n('pingo', E0+30+i*2, a, 4, 96)
for q in range(E0+26, F0-2, 6): n('grave', q, (38, 45)[(q//6) % 2], 3, 78)
# F: cada sacola e um baque no quadro em que cai; o banco range mais grave a cada vez que cede; marcha original que acelera
for q in range(F0, F0+18, 6): n('grave', q, 45, 6, 84)
n('voz', F0+6, 71, 2, 44)
for i, q in enumerate(CAI[1:], 1): n('bateria', q, TOM, 1, 86 + i//2); n('papel', q, CAIXA, 1, 78 + i % 3*8); n('pingo', q, 60 + (0, 2, 4, 7, 9)[i % 5] + 12*(i//12), 2, 74)
for k, i in enumerate((6, 14, 22, 29)): n('guincho', CAI[i], 70 - 4*k, 6, 74 + 6*k); n('atola', CAI[i], 44 - 3*k, 3, 96); n('grave', CAI[i], 33 - k, 6, 100)
for i in range(6): n('fogo', CAI[1] + i*2, CHIMBAL, 1, 84)          # a pomba vai embora
for i, q in enumerate(range(F0+18, G0-12, 6)): n('grave', q, (38, 45, 43, 45)[i % 4], 2, 84); n('metais', q, (62, 66, 69, 66, 67, 71, 74, 71, 69, 73, 76, 73, 74, 78)[i % 14], 3, 68 + 2*i)
n('guincho', G0-9, 58, 8, 80); n('grave', G0-11, 40, 11, 84)
# G: toc, toc. O banco responde
for t in TOCA: n('bateria', t, CAIXA, 1, 90); n('atola', t, 67, 1, 104); n('pingo', t, 67, 2, 92)
n('atola', CEDE, 38, 3, 118); n('bateria', CEDE, BUMBO, 4, 112); n('guincho', CEDE, 62, 10, 90)
for i in range(6): n('papel', CEDE+3+i*2, CHIMBAL, 1, 74 - 7*i)
n('voz', CEDE+5, 55, 3, 70)
for q in range(G0, H0, 10): n('grave', q, 35, 6, 74)
# H: quase silencio. Passos de velhinha, grilo, a sacola sobe, plim. E o barulho, um so, para o banco e a economia
for i, q in enumerate(range(H0+4, CHEGA+1, 8)): n('bateria', q, TOM, 1, 80); n('pingo', q, 55 + (i % 2)*3, 1, 62)
for q in range(H0+2, QUEBRA-2, 12): n('bipe', q, 100, 1, 30); n('bipe', q+2, 100, 1, 26)
for q in range(H0, QUEBRA-3, 8): n('grave', q, 45, 8, 60)
n('voz', JOGA-2, 69, 3, 70)
for i in range(6): n('guincho', JOGA+i*2, 72 + (0, 4, 7, 7, 4, 0)[i], 2, 50)
n('pingo', POUSA, 91, 6, 120); n('pingo', POUSA+3, 96, 5, 70)
for a, f in ((BUMBO, 82), (CAIXA, 70), (PRATO, 70)): n('bateria', QUEBRA, a, 8, f)
for a in (31, 36): n('grave', QUEBRA, a, 12, 84)
for a in (43, 50): n('atola', QUEBRA, a, 4, 84)
n('papel', QUEBRA, PRATO, 8, 84); n('fogo', QUEBRA+1, PRATO, 14, 104)
for k, (a, m) in enumerate(((CAIXA, 52), (BUMBO, 45), (TOM, 50), (CAIXA, 43), (BUMBO, 47), (TOM, 41))): n('bateria', QUEBRA+1+k, a, 3, 112 - 4*k); n('atola', QUEBRA+4+k, m, 2, 104 - 5*k); n('papel', QUEBRA+1+k, CAIXA, 2, 112 - 5*k)    # o mesmo barulho, rachando
sorte.seed(5)
for k in range(24): q = QUEBRA + 5 + round(17*(k/23)**.8); n('bateria', q, TOM, 1, 100 - 2*k); n('papel', q, CAIXA, 1, 84 - 2*k)
for i, q in enumerate((QUEBRA+27, QUEBRA+32, QUEBRA+36, QUEBRA+39)): n('pingo', q, 84 - 2*i, 2, 76 - 9*i)
for q in range(QUEBRA+20, I0, 9): n('grave', q, 40, 9, 72); n('fogo', q, CHIMBAL, 2, 36)
for a, b, alt in ((D0, F0, 41), (G0, H0, 42)):
    for q in range(a, b, 8): n('grave', q, alt, min(8, b-q), 84)      # fundo baixinho, para nao parecer que o som caiu
# I: a cara dele, sem musica; a tarja bate; ela deposita de novo
for q in range(I0, N, 8): n('grave', q, 43, min(8, N-q), 74)
n('bateria', I0+6, BUMBO, 3, 100); n('metais', I0+6, 50, 5, 78); n('metais', I0+6, 51, 5, 72)
n('pingo', I0+20, 80, 3, 54); n('voz', I0+25, 50, 6, 62)
for k in range(4): n('bateria', VEM+2+4*k, TOM, 1, 84); n('pingo', VEM+2+4*k, 55 + (k % 2)*3, 1, 66)
n('pingo', POE, 91, 6, 122); n('pingo', POE+3, 96, 5, 78); n('papel', POE, CAIXA, 1, 90); n('bateria', POE, TOM, 2, 92)
for i, (a, d) in enumerate(((62, 4), (61, 4), (60, 4), (54, 13))): n('metais', POE+22+i*5, a, d, 74); n('grave', POE+22+i*5, a-24, d, 78)

T = 40; nomes = list(PISTAS); cmd = [('session.new', dict(name='final-02-som', sample_rate=48000)), ('event.tempo', dict(bpm=60)),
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
        ('mix.volume', dict(tracks=['Mestre'], db=float(os.environ.get('MESTRE', '4.6'))))]    # sem limitador: o volume ja deixa folga
open('som.txt', 'w').write('\n'.join(f'{c} {json.dumps(p)}' for c, p in cmd) + '\n')
r = subprocess.run(['soundcraft-cli', 'script', 'som.txt', '--save', 'final-02-som.scraft', '--bounce', 'final-02-som.wav', '--start', '0', '--end', str(N/24)], capture_output=True, text=True); os.remove('som.txt')
if r.returncode: sys.exit(r.stderr[-800:])
ids = [json.loads(l.split(': ', 1)[1])['clip'] for l in r.stdout.splitlines() if l.startswith('midi.new_clip')]
if ids != [len(nomes) + 2 + k for k in range(len(nomes))]: sys.exit(f'clipes com numero inesperado: {ids}')
print('notas', sum(map(len, notas.values())))
subprocess.run('ffmpeg -v error -y -i final-02-som.wav -c:a libvorbis -q:a 7 para-unity/final-02-som.ogg'.split(), check=True)
if not os.environ.get('WAV'): os.remove('final-02-som.wav')     # 9 MB; o .ogg e o que fica
shutil.rmtree('Backups', ignore_errors=True)                    # copia que o SoundCraft faz ao salvar por cima
