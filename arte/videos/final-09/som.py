#!/usr/bin/env python3
"""Som do final 9, no SoundCraft (soundcraft-cli). So sintetizadores dele: nenhuma amostra, nada de terceiros.
Os tempos sao os QUADROS de monta.py (24 por segundo). Mudou um plano la? Mude os inicios aqui tambem.
O silencio e de proposito: em F a ventoinha do computador para junto com a setinha, e em G tudo para ao mesmo tempo.
Grava final-09-som.scraft (abre no SoundCraft), para-unity/final-09-som.ogg e, com WAV=1, tambem o .wav de 24 bits."""
import json, os, random, shutil, subprocess, sys
AQUI = os.path.dirname(os.path.abspath(__file__)); os.chdir(AQUI)
N = 720; A0, B0, C0, D0, E0, F0, G0, H0 = 0, 60, 106, 210, 262, 376, 520, 624
CONTA = [C0+7+6*i for i in range(7)]; LEG = CONTA[-1]+5
PARA_F, VIRA_F, FALA_F = F0+22, F0+44, F0+90; PARA_G, VIRA_G, CHEGA = G0+24, G0+38, G0+76
PEDE, MAO, DESCE = H0+7, H0+24, H0+34; FECHOU = DESCE+26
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
    'ar':       ('subtractive_synth', sint(SERRA, QUAD, -12, 5, 40, 420, 20, 30, 5, 250, 60, 120), -34, 0, None),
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
def ventoinha(a, b, f=62):      # o zumbido do computador
    for q in range(a, b, 12): n('grave', q, 45, min(12, b-q), f); n('voz', q, 33, min(12, b-q), max(1, f-30))
def rato(q, f=70): n('papel', q, CHIMBAL, 1, f)      # a setinha andando
def clique(q, f=100): n('bipe', q, 96, 1, f); n('papel', q, CAIXA, 1, f-20); n('bipe', q+2, 90, 1, f-20)
# A: a ala vazia. Arrasta o anexo, encaixa, clica, enviado
ventoinha(0, B0, 66); clique(4, 70)
for q in range(6, 17, 2): rato(q, 62)
n('papel', 20, CAIXA, 1, 96); n('pingo', 20, 79, 4, 84)
for q in range(24, 32, 2): rato(q, 50)
clique(34, 112)
for i, a in enumerate((76, 83)): n('pingo', 40+3*i, a, 6, 90)
vinheta(B0)
# C: cada virgula, um pingo mais alto; na setima, o acorde de quem nao achou erro
for i, q in enumerate(CONTA): n('papel', q, CHIMBAL, 1, 96); n('pingo', q, (60, 62, 64, 65, 67, 69, 71)[i], 4, 108); n('bateria', q, TOM, 1, 70)
for q in range(C0, LEG, 6): n('grave', q, (40, 43)[(q-C0)//6 % 2], 4, 80)
for a in (60, 64, 67): n('metais', LEG, a, 14, 66)
n('pingo', LEG, 72, 8, 110); n('grave', LEG, 48, 14, 84)
for i, (a, q) in enumerate(((47, LEG+11), (45, LEG+15), (52, LEG+22), (50, LEG+26))): n('voz', q, a, 3, 70)      # hum. hum.
for q in range(LEG+14, D0, 12): n('grave', q, 41, min(12, D0-q), 74)
# D: o chefe manda
for i, (a, d) in enumerate(((50, 2), (55, 2), (52, 2), (57, 2), (50, 2), (45, 5))): n('voz', D0+2+i*3, a, d, 112)
n('bateria', D0+2, BUMBO, 3, 84); ventoinha(D0, E0, 66)
# E: chiado de camera, ventoinha, a setinha andando sozinha
n('fogo', E0, PRATO, 4, 70); n('bipe', E0, 81, 2, 60)
ventoinha(E0, F0, 64)
for a, b in ((0, 22), (34, 58), (70, 96), (98, 112)):
    for q in range(E0+a, E0+b, 3): rato(q, 58)
for i, q in enumerate((E0+4, E0+16, E0+28)): n('pingo', q, (64, 62, 59)[i], 9, 64)
n('pingo', E0+60, 52, 14, 78)
# F: ela para. Silencio. Vira. Uma nota so, baixa, quando se le a frase
for q in range(F0, PARA_F-3, 3): rato(q, 66)
ventoinha(F0, PARA_F, 64)
n('pingo', FALA_F, 57, 26, 78); n('pingo', FALA_F+2, 45, 26, 70)
# G: um zumbido em cada casa; todos param juntos. O computador lento tem o tique dele
ventoinha(G0, PARA_G, 70)
for q in range(G0, PARA_G-2, 2): rato(q + q % 3 // 2, 62)
for q in range(G0+6, CHEGA, 12): n('bipe', q, 74 if (q-G0)//12 % 2 else 77, 1, 40)
n('bipe', CHEGA, 88, 3, 54)
n('pingo', CHEGA+16, 64, 12, 60)
# H: com licenca. A tampa desce, encosta, e a sala fica quieta
ventoinha(H0, FECHOU, 58)
for i, (a, d) in enumerate(((52, 2), (50, 2), (54, 3), (50, 4))): n('voz', PEDE+i*3, a, d, 74)
n('papel', MAO+8, CAIXA, 1, 52)
for q in range(DESCE, FECHOU-2, 4): n('atola', q, 50 - (q-DESCE)//4, 1, 34)
n('papel', FECHOU, CAIXA, 1, 100); n('bateria', FECHOU, TOM, 2, 72); n('bipe', FECHOU+1, 79, 1, 50)
n('pingo', FECHOU+8, 57, 14, 62); n('pingo', FECHOU+8, 45, 14, 54)
# o ar da sala, quase nada: o silencio e de proposito, nao e som que caiu
for a, b in ((PARA_F, G0), (PARA_G, H0), (FECHOU, N)):
    for q in range(a, b, 24): n('ar', q, 45, min(24, b-q), 40)

T = 40; nomes = list(PISTAS); cmd = [('session.new', dict(name='final-09-som', sample_rate=48000)), ('event.tempo', dict(bpm=60)),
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
        ('mix.volume', dict(tracks=['Mestre'], db=float(os.environ.get('MESTRE', '7.2'))))]    # sem limitador: o volume ja deixa folga
open('som.txt', 'w').write('\n'.join(f'{c} {json.dumps(p)}' for c, p in cmd) + '\n')
r = subprocess.run(['soundcraft-cli', 'script', 'som.txt', '--save', 'final-09-som.scraft', '--bounce', 'final-09-som.wav', '--start', '0', '--end', str(N/24)], capture_output=True, text=True); os.remove('som.txt')
if r.returncode: sys.exit(r.stderr[-800:])
ids = [json.loads(l.split(': ', 1)[1])['clip'] for l in r.stdout.splitlines() if l.startswith('midi.new_clip')]
if ids != [len(nomes) + 2 + k for k in range(len(nomes))]: sys.exit(f'clipes com numero inesperado: {ids}')
print('notas', sum(map(len, notas.values())))
subprocess.run('ffmpeg -v error -y -i final-09-som.wav -c:a libvorbis -q:a 7 para-unity/final-09-som.ogg'.split(), check=True)
if not os.environ.get('WAV'): os.remove('final-09-som.wav')     # 9 MB; o .ogg e o que fica
shutil.rmtree('Backups', ignore_errors=True)                    # copia que o SoundCraft faz ao salvar por cima
