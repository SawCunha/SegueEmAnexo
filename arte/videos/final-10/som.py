#!/usr/bin/env python3
"""Som do final 10, no SoundCraft (soundcraft-cli). So sintetizadores dele: nenhuma amostra, nada de terceiros.
Os tempos sao os QUADROS de monta.py (24 por segundo). Mudou um plano la? Mude os inicios aqui tambem.
Grava final-10-som.scraft (abre no SoundCraft), para-unity/final-10-som.ogg e, com WAV=1, tambem o .wav de 24 bits."""
import json, os, random, shutil, subprocess, sys
AQUI = os.path.dirname(os.path.abspath(__file__)); os.chdir(AQUI)
N = 720; A0, B0, C0, D0, E0, F0, G0, H0, I0, J0 = 0, 58, 114, 160, 200, 256, 356, 488, 580, 632
LAMBE, ENVIA, TRANCA = (10, 20, 30), 42, (B0+26, B0+33, B0+40)
ESCADA, OLHA, MORDE, ARRANCA, SOLTA, PULA, CAI, VAI = (F0+k for k in (22, 36, 47, 53, 58, 62, 70, 78))
BRECA, MEDALHA, SOME, PAES, PORTA = G0+90, G0+100, H0+14, (H0+26, H0+31, H0+36), H0+48
TIRA, TOMBA, APONTA, PEGA, PINGA = I0+14, I0+20, J0+10, J0+26, J0+45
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
# A: escritorio quieto; o sino dela, tres lambidas molhadas e as teclas
def sino(q, f=60, a=86): n('pingo', q, a, 2, f); n('bipe', q, a+7, 1, f//3)
def mastiga(a, b, f=40): [n('atola', q, 40, 1, f) for q in range(a, b, 10)]
for q in (0, 5, 10): sino(q, 56); n('bateria', q, TOM, 1, 46)
for q in LAMBE:
    for k, a in enumerate((50, 53, 57, 60)): n('voz', q+k*2, a, 2, 56); n('fogo', q+k*2, CHIMBAL, 1, 46)
    n('atola', q+7, 48, 2, 66)
for q, a in ((13, 72), (23, 76), (27, 76), (34, 76)): n('papel', q, CAIXA, 1, 92); n('bipe', q, a, 1, 70)
for i, a in enumerate((84, 88, 91)): n('pingo', ENVIA+i*2, a, 4, 92)
n('guincho', ENVIA, 84, 6, 40)
# B: Toezim imita, comprido; o chefe gela; tres trancas
for a, f in ((45, 118), (52, 84)): n('voz', B0+3, a, 4, f); n('voz', B0+7, a+3, 10, f); n('voz', B0+17, a, 5, f-20)
n('guincho', B0+12, 88, 10, 46)
for i, t in enumerate(TRANCA): n('papel', t, CHIMBAL, 2, 90); n('bateria', t+3, CAIXA, 2, 106); n('bateria', t+3, BUMBO, 3, 112); n('atola', t+3, 52+i, 1, 90)
sino(B0+49, 50)
vinheta(C0)
# D: a foto; o circulo risca. E: a folha bate na mesa, o circulo, o copo
n('papel', D0, CAIXA, 1, 112); n('guincho', D0, 96, 3, 58)
for q in range(D0+4, E0-2, 9): n('grave', q, 38, 4, 74)
n('papel', D0+12, PRATO, 3, 92); n('bateria', D0+14, TOM, 2, 88); n('pingo', D0+30, 79, 2, 60)
n('papel', E0+5, CAIXA, 2, 116); n('bateria', E0+5, BUMBO, 3, 108)
for i, q in enumerate((E0+9, E0+12, E0+15)): n('atola', q, 45, 2, 78)
n('papel', E0+19, PRATO, 3, 92)
for i, a in enumerate((72, 76, 79, 84)): n('pingo', E0+21+i*2, a, 4, 104)
n('bateria', E0+32, CAIXA, 2, 100); n('pingo', E0+32, 91, 5, 110); n('pingo', E0+35, 88, 3, 62)
for q in (E0+42, E0+48): n('grave', q, 36, 5, 72)
# F: a calma dele, o olhar dela, o quadro sai da parede
for i, a in enumerate((57, 60, 57, 62, 59, 57, 55)): n('voz', F0+9+i*4, a, 2, 92)
for q in (F0+1, F0+13, F0+25): n('grave', q, 40, 6, 60)
mastiga(F0+4, ESCADA)
sino(ESCADA+3, 66, 83); n('grave', ESCADA+3, 33, 6, 84); sino(OLHA+3, 70, 88); n('guincho', OLHA+3, 78, 4, 36)
n('papel', MORDE, CHIMBAL, 2, 90); n('atola', MORDE+2, 44, 3, 74); n('papel', ARRANCA, CAIXA, 3, 120); n('bateria', ARRANCA, CAIXA, 2, 100); n('atola', ARRANCA, 58, 2, 88)
n('guincho', SOLTA, 72, 3, 60); n('guincho', PULA, 79, 4, 60); n('bateria', CAI, BUMBO, 4, 124); n('bateria', CAI, CAIXA, 3, 108); sino(CAI+2, 90)
mastiga(CAI+6, VAI, 50); n('guincho', CAI+2, 91, 5, 58)
for i in range(VAI, G0): n('fogo', i, CHIMBAL, 1, 46 + 3*(i-VAI))
n('grave', VAI+2, 43, 4, 78); n('grave', VAI+8, 45, 4, 88); n('grave', VAI+14, 47, 5, 98)
# G: galope de campeonato, original. Os degraus batem; cada portao estala; as curvas chiam
LANCES = ((5, 31), (39, 63), (70, 90)); LUGAR = ((.22, .5, .78), (.12, .5, .72), (.26, .5, .9))
for m, (a, b) in enumerate(LANCES):
    for i, q in enumerate(range(G0+a, G0+b, 2)): n('bateria', q, TOM, 1, 84 if i % 2 else 64); n('fogo', q, CHIMBAL, 1, 74)
    for t in LUGAR[m]: q = G0 + round(a+(b-a)*t); n('papel', q, CAIXA, 2, 100); n('atola', q, 64, 1, 76); sino(q+1, 70)
for a, b in ((31, 39), (63, 70)): n('fogo', G0+a, PRATO, 5, 80); n('guincho', G0+a, 81, 4, 66); n('guincho', G0+a+4, 86, 3, 60); n('bateria', G0+b, BUMBO, 3, 104)
for q in range(G0, BRECA, 6): n('grave', q, (38, 38, 43, 38, 45, 43, 38, 45)[((q-G0)//6) % 8], 2, 88); n('grave', q+3, 50, 1, 62)
for q, a, d in ((0, 62, 3), (6, 66, 2), (9, 69, 5), (18, 71, 2), (21, 69, 2), (24, 66, 5), (32, 67, 5), (39, 71, 2), (42, 74, 5), (51, 76, 2), (54, 74, 2), (57, 71, 5), (64, 73, 5), (70, 74, 2), (73, 78, 5), (80, 79, 2), (83, 78, 2), (86, 76, 4)): n('metais', G0+q, a, d, 92); n('metais', G0+q, a-5, d, 62)
n('fogo', BRECA, PRATO, 9, 112); n('papel', BRECA, PRATO, 7, 98); n('guincho', BRECA, 84, 6, 60)
for a in (62, 66, 69, 74): n('metais', MEDALHA, a, 12, 98)
n('bateria', MEDALHA, PRATO, 10, 80); n('bateria', MEDALHA, BUMBO, 4, 112); n('grave', MEDALHA, 38, 12, 100); n('pingo', MEDALHA, 93, 6, 112); n('pingo', MEDALHA+3, 98, 5, 90)
mastiga(MEDALHA+13, H0, 54)
# H: some, some, some, some; a porta desce
for i in range(3): n('pingo', H0+i*4, 74, 3, 60)
for q, a in zip((SOME, *PAES), (79, 76, 74, 71)): n('pingo', q, a, 3, 116); n('bateria', q, TOM, 1, 84)
n('voz', SOME+3, 67, 4, 84); n('voz', PAES[2]+3, 60, 5, 74)
for q in range(PORTA, PORTA+6): n('papel', q, CAIXA, 1, 80); n('atola', q, 50-q+PORTA, 1, 76)
n('bateria', PORTA+6, BUMBO, 5, 126); n('bateria', PORTA+6, CAIXA, 4, 116); n('papel', PORTA+12, CAIXA, 2, 80)
for i, q in enumerate((PORTA+18, PORTA+24, PORTA+30)): n('guincho', q, (74, 71, 74)[i], 3, 40)
for q in range(PORTA+14, I0, 10): n('grave', q, 35, 5, 78)
# I: meia-noite; o calco sai, o mundo cai e rola
for q in (I0, I0+7): n('pingo', q, 60, 6, 104); n('bipe', q, 72, 4, 44)
n('papel', TIRA, PRATO, 4, 96); n('guincho', TIRA, 88, 4, 64); n('bateria', TOMBA, BUMBO, 6, 127); n('grave', TOMBA, 29, 6, 116); n('bateria', TOMBA, TOM, 3, 110)
for i, q in enumerate(range(TOMBA+7, J0, 3)): n('bateria', q, TOM, 2, 74 + 4*i); n('grave', q, 34 - i % 2, 2, 78 + 2*i)
# J: pasto. Passarinho, sino (agora no chefe), a pata, o balde, uma gota
for q in (2, 5, 16, 19, 50, 53): n('bipe', J0+q, 98 + q % 3, 1, 34)
for q, a, d in ((0, 57, 9), (10, 62, 9), (20, 60, 9), (30, 57, 10)): n('grave', J0+q, a-12, d, 62); n('pingo', J0+q+3, a+12, 5, 58)
n('guincho', APONTA, 76, 3, 44); n('bateria', APONTA+5, TOM, 2, 80); n('papel', PEGA, CHIMBAL, 2, 80); n('pingo', PEGA+1, 81, 3, 84); n('atola', PEGA+2, 62, 1, 70); n('bateria', PEGA+8, TOM, 2, 80)
for q in (PEGA, PEGA+8, PEGA+15): sino(q, 64)
for i in range(5): n('guincho', PINGA-10+i*2, 90 - 3*i, 1, 46)
n('pingo', PINGA, 96, 6, 122); n('pingo', PINGA+3, 88, 4, 76)
for i, (a, d) in enumerate(((62, 3), (66, 3), (69, 10))): n('metais', PINGA+12+i*4, a, d, 66); n('grave', PINGA+12+i*4, a-24, d, 70)
mastiga(PINGA+18, N-4, 56)
# fundo baixinho nos respiros, para nao parecer que o som caiu
for a, b, alt in ((0, B0, 41), (B0+28, C0, 38), (D0+14, E0, 38), (F0, VAI, 40), (MEDALHA+6, H0, 45), (J0+30, N, 45)):
    for q in range(a, b, 8): n('grave', q, alt + 7, min(8, b-q), 84)
mastiga(ENVIA+7, B0, 60)

T = 40; nomes = list(PISTAS); cmd = [('session.new', dict(name='final-10-som', sample_rate=48000)), ('event.tempo', dict(bpm=60)),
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
        ('mix.volume', dict(tracks=['Mestre'], db=float(os.environ.get('MESTRE', '5.6'))))]    # sem limitador: o volume ja deixa folga
open('som.txt', 'w').write('\n'.join(f'{c} {json.dumps(p)}' for c, p in cmd) + '\n')
r = subprocess.run(['soundcraft-cli', 'script', 'som.txt', '--save', 'final-10-som.scraft', '--bounce', 'final-10-som.wav', '--start', '0', '--end', str(N/24)], capture_output=True, text=True); os.remove('som.txt')
if r.returncode: sys.exit(r.stderr[-800:])
ids = [json.loads(l.split(': ', 1)[1])['clip'] for l in r.stdout.splitlines() if l.startswith('midi.new_clip')]
if ids != [len(nomes) + 2 + k for k in range(len(nomes))]: sys.exit(f'clipes com numero inesperado: {ids}')
print('notas', sum(map(len, notas.values())))
subprocess.run('ffmpeg -v error -y -i final-10-som.wav -c:a libvorbis -q:a 7 para-unity/final-10-som.ogg'.split(), check=True)
if not os.environ.get('WAV'): os.remove('final-10-som.wav')     # 9 MB; o .ogg e o que fica
shutil.rmtree('Backups', ignore_errors=True)                    # copia que o SoundCraft faz ao salvar por cima
