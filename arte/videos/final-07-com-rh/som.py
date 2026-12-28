#!/usr/bin/env python3
"""Som do final 7 Com RH, no SoundCraft (soundcraft-cli). So sintetizadores dele: nenhuma amostra, nada de terceiros.
Os tempos sao os QUADROS de monta.py (24 por segundo). Mudou um plano la? Mude os inicios aqui tambem.
Grava final-07-com-rh-som.scraft (abre no SoundCraft), para-unity/final-07-com-rh-som.ogg e, com WAV=1, tambem o .wav de 24 bits."""
import json, os, random, shutil, subprocess, sys
AQUI = os.path.dirname(os.path.abspath(__file__)); os.chdir(AQUI)
N = 712; A0, B0, C0, D0, E0, F0, G0, H0 = 0, 92, 138, 184, 232, 308, 420, 544
CH, LE, PAP, CAR, REL = E0 + 22, E0 + 36, F0 + 14, F0 + 58, F0 + 66
OI, VEU, REI, DOB, RAB, PL = G0 + 44, G0 + 54, G0 + 94, H0 + 56, H0 + 76, H0 + 112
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
    'doce':     ('subtractive_synth', sint(TRI, SENO, 0, 6, 40, 2400, 10, 12, 14, 180, 60, 90, glide=45), 0, -.2, dict(type=0, freq=1500, gain=5, q=1.2)),
    'sino':     ('subtractive_synth', sint(SENO, SENO, 19, 0, 28, 9000, 0, 0, 1, 900, 0, 700), -3, .15, None),
    'guincho':  ('subtractive_synth', sint(SENO, TRI, 7, 11, 35, 7000, 0, 0, 15, 200, 80, 60, glide=130), -14, .2, None),
}
notas = {p: [] for p in PISTAS}
def n(pista, q, alt, dur=3, f=90): notas[pista].append((q, alt, dur, f))    # quadro, altura MIDI, quadros, forca

def soluco(q, base, f): n('voz', q, base+7, 4, f); n('voz', q+3, base+2, 4, f-14); n('voz', q+7, base+10, 2, f-22)
def cidinha(q, vezes, f=70):      # fala de Cidinha: melodia mansa que sempre termina subindo, como quem pergunta a nota
    for i in range(vezes): n('doce', q + i*4, (67, 71, 69, 72, 67, 70, 69, 74)[i % 8] if i < vezes-1 else 76, 3, f)
def pancada(q, f=116): n('bateria', q, BUMBO, 4, f); n('bateria', q, CAIXA, 4, f-10); n('grave', q, 40, 4, f-14)

# A: a pancada, o fogo e o bipe comprido (tempos do modelo, 16 quadros antes). Cidinha nao se abala
cidinha(1, 4, 62)
n('guincho', 14, 74, 3, 60); n('guincho', 16, 90, 8, 80)
n('bateria', 24, BUMBO, 4, 127); n('bateria', 24, CAIXA, 4, 112); n('bateria', 24, PRATO, 6, 84); n('grave', 24, 38, 6, 116)
for i, a in enumerate((88, 81, 93)): n('pingo', 25 + i*2, a, 2, 80)
n('bateria', 33, TOM, 3, 100); n('bateria', 41, CHIMBAL, 2, 40)
for q in range(32, 82, 6): n('fogo', q, PRATO, 8, 46 if q < 68 else 34)
q = 33
while q < 84: n('fogo', q, sorte.choice((CHIMBAL, CHIMBAL, CAIXA)), 1, sorte.randint(40, 92 if q < 70 else 55)); q += sorte.choice((1, 1, 2, 3))
n('papel', 43, CHIMBAL, 2, 90); n('papel', 53, CAIXA, 2, 76)                              # o formulario azul
for q in (46, 52, 58): n('atola', q, 43 + (q-46)//6, 3, 62); n('papel', q, CAIXA, 2, 70)
cidinha(58, 5, 84)
n('bipe', 68, 83, 23, 92)
# B: vinheta de plantao, nota por nota a do modelo: galope grave, tres degraus tortos e um tropeco
for i, q in enumerate((0, 2, 4, 6, 8, 10)): n('bateria', B0+q, TOM, 2, 70 + 7*i); n('grave', B0+q, 38 if i % 2 == 0 else 39, 2, 84 + 5*i)
for q, ac, d in ((12, (50, 57, 65), 4), (17, (51, 58, 66), 4), (22, (49, 56, 64, 68), 11)):
    n('bateria', B0+q, BUMBO, 4, 108); [n('metais', B0+q, a, d, 104) for a in ac]; n('grave', B0+q, ac[0]-12, d, 108)
n('bateria', B0+25, CAIXA, 3, 116); n('bateria', B0+25, BUMBO, 3, 120)                   # carimbo
for i, a in enumerate((61, 60, 59)): n('metais', B0+35+i*3, a, 3 if i < 2 else 5, 82 - 6*i)
# C e D: caixinha de musica do convite; flash e circulo
n('papel', C0+3, CAIXA, 2, 96); n('bateria', C0+5, BUMBO, 3, 74)
for q, a in ((9, 76), (14, 81), (19, 80), (24, 85), (32, 83), (37, 78)): n('pingo', C0+q, a, 5, 82); n('pingo', C0+q, a-12, 5, 44)
n('papel', D0, CAIXA, 2, 120); n('bateria', D0, CHIMBAL, 2, 90); n('guincho', D0+2, 84, 4, 50); n('guincho', D0+5, 103, 16, 54)
n('papel', D0+25, CAIXA, 3, 84); n('bateria', D0+28, TOM, 3, 92); n('grave', D0+30, 45, 4, 88); n('grave', D0+36, 44, 8, 92)
# E: sem musica. Soluco, e a caixa de lenco chega
for i in range(4): n('voz', E0+10+i*3, 55 + i, 2, 38 + 4*i)
n('voz', CH-2, 58, 4, 80); n('voz', CH, 69, 5, 112)
for k, q in enumerate(range(CH+4, F0-10, 12)): soluco(q, 58 - k, 106 - 4*k)
n('papel', LE-7, CHIMBAL, 6, 84); n('bateria', LE, TOM, 2, 84); cidinha(LE+5, 4, 82)
n('voz', F0-6, 60, 5, 66)
# F: elevador (duas notas), licenca, carimbo e o relogio do luto
n('sino', F0, 76, 14, 78); n('sino', F0+6, 72, 14, 70)
cidinha(F0+12, 6, 88)
n('papel', PAP-2, CHIMBAL, 4, 90); n('papel', PAP+2, CAIXA, 2, 100); n('bateria', PAP+2, TOM, 2, 74)
n('voz', F0+38, 60, 4, 46); n('voz', F0+43, 57, 6, 42)
n('guincho', CAR-6, 80, 3, 40); pancada(CAR)
n('bipe', REL, 84, 2, 96); n('bipe', REL+3, 84, 2, 96)
for q in (12, 24, 36): n('bipe', REL+q, 79, 1, 84); n('bateria', REL+q, CHIMBAL, 1, 70)
for q in (6, 18, 30): n('bateria', REL+q, CHIMBAL, 1, 46)
cidinha(CAR+18, 3, 64)
for i, (a, b) in enumerate(((60, 64), (67, 71), (62, 65), (69, 72), (59, 62), (65, 69), (60, 64), (67, 71), (62, 66), (69, 72), (60, 64), (55, 59))):   # musica de elevador, baixinha; para na carimbada
    q = F0 + 14 + i*8 + (3 if i % 2 else 0)
    if not CAR-3 <= q < CAR+8: n('sino', q, a, 6, 46); n('sino', q, b, 6, 40)
# G: interrogatorio. Baixo de detetive ate o Ze perder o foco; dai, a caixinha do convite, mais rapida
for i in range(5): n('grave', G0+i*9, (38, 41, 40, 37, 38)[i], 5, 84); n('bateria', G0+4+i*9, CHIMBAL, 1, 48)
cidinha(G0+4, 9, 84)
for q in (18, 30): n('bipe', G0+q, 72, 1, 62)                                           # o Ze concorda
n('sino', OI, 86, 4, 52); n('guincho', OI+5, 78, 5, 60)
n('pingo', VEU, 76, 3, 104); n('bateria', VEU, TOM, 2, 88); n('pingo', VEU+5, 69, 3, 104); n('bateria', VEU+5, TOM, 2, 88)
for i, a in enumerate((76, 81, 80, 85, 83, 88)): n('pingo', VEU+9+i*4, a, 4, 96); n('pingo', VEU+9+i*4, a-12, 4, 60)
for i in range(6): n('bipe', VEU+11+i*4, (84, 88)[i % 2], 1, 58)                          # ele comemora
n('sino', VEU+23, 88, 8, 84)
pancada(REI, 124); n('metais', REI+8, 50, 4, 74); n('metais', REI+13, 49, 9, 78); n('grave', REI+8, 38, 4, 80); n('grave', REI+13, 37, 8, 84)
# H: a copa em silencio, com o relogio; o bilhete, o peixe e o plim
for q in range(0, 112, 12): n('bateria', H0+q, CHIMBAL, 1, 62)
n('papel', H0+7, CHIMBAL, 4, 84); n('papel', H0+12, CAIXA, 2, 112); n('bateria', H0+12, TOM, 2, 84); n('papel', H0+15, CHIMBAL, 2, 76)
soluco(H0+24, 54, 52); soluco(H0+42, 53, 46)
n('papel', DOB, CAIXA, 2, 104); n('papel', DOB+3, CHIMBAL, 3, 90)
for i, a in enumerate((60, 57)): n('metais', DOB+7+i*4, a, 3 + 3*i, 66)
n('guincho', RAB-4, 60, 3, 70); n('pingo', RAB, 53, 4, 118); n('pingo', RAB+1, 65, 3, 100)
for i in range(6): n('papel', RAB+9+4*i, CHIMBAL, 1, 70); n('pingo', RAB+9+4*i, 45 + 2*(i % 2), 1, 62)   # o rabo abana
n('bipe', RAB+18, 79, 1, 84); n('bipe', RAB+27, 79, 1, 88)
n('sino', PL, 88, 26, 124); n('sino', PL, 100, 20, 76); n('bateria', PL, CAIXA, 2, 80)
n('guincho', PL+2, 72, 3, 60); n('guincho', PL+4, 92, 7, 66)                            # o peixe voa
n('bateria', PL+15, TOM, 3, 108); n('papel', PL+15, CAIXA, 3, 100); n('sino', PL+15, 95, 5, 52)  # cai no prato
n('voz', PL+20, 60, 4, 62); n('voz', PL+24, 65, 3, 56); n('voz', PL+29, 57, 8, 54)

T = 40; nomes = list(PISTAS); cmd = [('session.new', dict(name='final-07-com-rh-som', sample_rate=48000)), ('event.tempo', dict(bpm=60)),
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
r = subprocess.run(['soundcraft-cli', 'script', 'som.txt', '--save', 'final-07-com-rh-som.scraft', '--bounce', 'final-07-com-rh-som.wav', '--start', '0', '--end', str(N/24)], capture_output=True, text=True); os.remove('som.txt')
if r.returncode: sys.exit(r.stderr[-800:])
ids = [json.loads(l.split(': ', 1)[1])['clip'] for l in r.stdout.splitlines() if l.startswith('midi.new_clip')]
if ids != [len(nomes) + 2 + k for k in range(len(nomes))]: sys.exit(f'clipes com numero inesperado: {ids}')
print('notas', sum(map(len, notas.values())))
subprocess.run('ffmpeg -v error -y -i final-07-com-rh-som.wav -c:a libvorbis -q:a 7 para-unity/final-07-com-rh-som.ogg'.split(), check=True)
if not os.environ.get('WAV'): os.remove('final-07-com-rh-som.wav')     # 9 MB; o .ogg e o que fica
shutil.rmtree('Backups', ignore_errors=True)                    # copia que o SoundCraft faz ao salvar por cima
