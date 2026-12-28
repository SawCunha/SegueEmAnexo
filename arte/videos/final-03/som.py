#!/usr/bin/env python3
"""Som do final 3, no SoundCraft (soundcraft-cli). So sintetizadores dele: nenhuma amostra, nada de terceiros.
Os tempos sao os QUADROS de monta.py (24 por segundo). Mudou um plano la? Mude os inicios aqui tambem.
Grava final-03-som.scraft (abre no SoundCraft), para-unity/final-03-som.ogg e, com WAV=1, tambem o .wav de 24 bits."""
import json, os, random, shutil, subprocess, sys
AQUI = os.path.dirname(os.path.abspath(__file__)); os.chdir(AQUI)
N = 718; A0, B0, C0, D0, D1, E0, F0, G0, H0, I0 = 0, 98, 146, 204, 256, 308, 378, 482, 538, 636
HIT, T1, T2, X1, X2, OLHA = 34, C0+10, C0+32, E0+8, E0+24, E0+38
S1, S2, PL, PSIU, TREME, ABRE, BAT, MOL = F0+24, F0+48, F0+50, H0+34, H0+50, H0+70, I0+22, I0+32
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

# A: pega a figurinha, arremessa, gruda; cada envio e um bipe mais alto
n('papel', 2, CHIMBAL, 2, 70); n('guincho', 18, 70, 4, 50); n('guincho', 25, 88, 7, 82)
for q in (6, 12): n('bateria', q, CHIMBAL, 1, 46)
n('bateria', HIT, BUMBO, 4, 127); n('bateria', HIT, CAIXA, 4, 108); n('grave', HIT, 38, 6, 112); n('atola', HIT+1, 40, 4, 80); n('papel', HIT, CAIXA, 3, 110)
for q, a in ((HIT+6, 72), (HIT+14, 76), (HIT+24, 84)): n('bipe', q, a, 3, 92)
n('bipe', HIT+28, 84, 5, 92); n('metais', HIT+24, 57, 10, 70); n('metais', HIT+24, 64, 10, 70)
for i in range(14): n('pingo', HIT+26+i*2, 76 + (0, 4, 7, 12)[i % 4], 2, 66); n('papel', HIT+26+i*2, CHIMBAL, 1, 62)
n('guincho', HIT+41, 62, 3, 60); n('guincho', HIT+44, 80, 6, 84); n('bateria', HIT+52, TOM, 3, 104); n('atola', HIT+52, 42, 3, 84)      # puxa a goma e ela volta
# vinheta de plantao: as mesmas notas do final 7, nos dois plantoes
for B0 in (B0, G0):
    for i, q in enumerate((0, 2, 4, 6, 8, 10)): n('bateria', B0+q, TOM, 2, 70 + 7*i); n('grave', B0+q, 38 if i % 2 == 0 else 39, 2, 84 + 5*i)
    for q, ac, d in ((12, (50, 57, 65), 4), (17, (51, 58, 66), 4), (22, (49, 56, 64, 68), 11)):
        n('bateria', B0+q, BUMBO, 4, 108); [n('metais', B0+q, a, d, 104) for a in ac]; n('grave', B0+q, ac[0]-12, d, 108)
    n('bateria', B0+25, CAIXA, 3, 116); n('bateria', B0+25, BUMBO, 3, 120)                   # carimbo
    for i, a in enumerate((61, 60, 59)): n('metais', B0+35+i*3, a, 3 if i < 2 else 5, 82 - 6*i)
# C: o audio. Duas frases de voz sem palavra e dois murros
n('grave', C0, 33, 9, 62); n('grave', C0+22, 32, 9, 54)
for i, a in enumerate((58, 61, 60, 66)): n('voz', C0+4+i*3, a, 3, 92 + 5*i)
for i, a in enumerate((64, 60, 65, 62, 59, 57, 52)): n('voz', C0+27+i*3, a, 3, 112 - 4*i)
for z in (T1, T2): n('bateria', z, BUMBO, 4, 122); n('bateria', z, TOM, 4, 108); n('grave', z, 36, 5, 104); n('papel', z+3, CHIMBAL, 2, 56)
for q in (C0+18, C0+47): n('atola', q, 38, 2, 44)                                        # a cadeira range
n('grave', C0+44, 33, 14, 58)
# D0: esponja no som, um rangido limpo por passada, cada vez mais agudo
for i in range(8):
    z = D0 + 5 + round(i*4.6); n('papel', z, CAIXA, 3, 86); n('guincho', z, 76 + 2*i, 3, 54 + 3*i); n('pingo', z+3, 60 + (0, 2, 4, 7, 9, 12, 14, 16)[i], 3, 74)
for q, a in ((42, 84), (45, 88), (47, 91)): n('pingo', D0+q, a, 5, 86)
# D1: flash e circulo
n('papel', D1, CAIXA, 2, 120); n('bateria', D1, CHIMBAL, 2, 90); n('guincho', D1+2, 84, 4, 50); n('guincho', D1+5, 103, 14, 54)
n('papel', D1+21, CAIXA, 3, 84); n('bateria', D1+24, TOM, 3, 92); n('grave', D1+28, 45, 4, 88); n('grave', D1+34, 44, 9, 92)
# E: a cara do chefe, sem musica. So o plastico esticando e a respiracao
for z in (X1, X2):
    n('voz', z, 50, 6, 66); n('guincho', z+1, 66, 3, 50); n('guincho', z+3, 82, 5, 66); n('bateria', z+10, TOM, 3, 84); n('atola', z+10, 45, 2, 62); n('voz', z+11, 56, 3, 58)
n('voz', OLHA+6, 53, 4, 34); n('voz', OLHA+22, 52, 5, 30); n('pingo', OLHA+17, 80, 2, 50); n('pingo', OLHA+25, 72, 3, 44)
# F: os dois falam sem parar; o carimbo cala um de cada vez; o sache, grilo
for i, q in enumerate(range(F0+1, S1-1, 3)): n('voz', q, (52, 55, 53, 57, 54, 50, 56, 52)[i % 8], 3, 82)
for i, q in enumerate(range(S1+2, S2-1, 3)): n('voz', q, (67, 70, 66, 72, 69, 65, 71, 68)[i % 8], 3, 82)
for z in (S1, S2): n('bateria', z, CAIXA, 3, 116); n('bateria', z, BUMBO, 3, 118); n('buzina', z+2, 52, 5, 74); n('buzina', z+2, 51, 5, 70)
n('papel', PL, CAIXA, 2, 80); n('bateria', PL+4, TOM, 3, 76)
for z in (S2+14, S2+27):
    for i in range(3): n('guincho', z+i*2, 98, 1, 58)                                       # grilo
for i in range(13): n('papel', G0-15+i, sorte.choice((CAIXA, CHIMBAL)), 1, 44 + 4*i)        # palmas
# G: a mesma vinheta, por cima da barra subindo; confete
for i in range(8): n('pingo', G0+26+i*3, sorte.choice((81, 84, 88, 93)), 3, 60)
# H: povo, pedido, silencio, tremor e o sache abre
for i, q in enumerate(range(H0+1, PSIU, 5)): n('bateria', q, TOM, 2, 64); n('papel', q+2, CAIXA, 1, 66); n('voz', q, (57, 60, 57, 62)[i % 4], 3, 58)
for i, a in enumerate((57, 61, 64)): n('metais', H0, a, 8, 74); n('metais', H0+10, a+2, 8, 74)
n('bipe', H0+24, 79, 3, 62); n('guincho', H0+25, 97, 7, 46)                                 # microfonia
n('voz', PSIU+4, 67, 2, 60); n('voz', PSIU+7, 71, 4, 66)                                    # "uma palavrinha?"
for i in range(9): n('bateria', TREME+i*2, TOM, 1, 44 + 7*i); n('grave', TREME+i*2, 33 + i//2, 2, 50 + 6*i); n('atola', TREME+i*2, 40 + i, 1, 40 + 5*i)
n('papel', ABRE, CAIXA, 3, 124); n('guincho', ABRE, 60, 4, 96); n('atola', ABRE, 33, 6, 112); n('atola', ABRE+3, 31, 6, 104)
n('bateria', ABRE+4, BUMBO, 4, 124); n('bateria', ABRE+4, CAIXA, 3, 112); n('bateria', ABRE+4, PRATO, 6, 70); n('papel', ABRE+5, PRATO, 6, 100)
for i, q in enumerate((8, 11, 13, 16)): n('pingo', ABRE+q, 55 - 2*i, 3, 76)
for i, a in enumerate((64, 61, 57, 52)): n('bipe', ABRE+10+i*3, a, 3, 80)                    # a confianca cai
# I: silencio de chefe. Pingo, batata, molhou, mastigou
for q, a in ((4, 57), (15, 55)): n('pingo', I0+q, a, 4, 72)
n('voz', I0+8, 52, 5, 30)
for i, a in enumerate((72, 76, 79)): n('pingo', BAT+2+i*3, a, 3, 64)
n('atola', MOL+4, 36, 3, 84); n('papel', MOL+4, CAIXA, 4, 84); n('guincho', MOL+6, 78, 4, 46); n('pingo', MOL+13, 84, 3, 74)
for q in (22, 26, 30): n('papel', MOL+q, CAIXA, 1, 78); n('bateria', MOL+q, CHIMBAL, 1, 56)  # alguem mastiga, fora da tela
n('pingo', N-12, 50, 6, 74); n('voz', N-10, 51, 7, 34)

T = 40; nomes = list(PISTAS); cmd = [('session.new', dict(name='final-03-som', sample_rate=48000)), ('event.tempo', dict(bpm=60)),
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
        ('mix.volume', dict(tracks=['Mestre'], db=float(os.environ.get('MESTRE', '5.4'))))]    # sem limitador: o volume ja deixa folga
open('som.txt', 'w').write('\n'.join(f'{c} {json.dumps(p)}' for c, p in cmd) + '\n')
r = subprocess.run(['soundcraft-cli', 'script', 'som.txt', '--save', 'final-03-som.scraft', '--bounce', 'final-03-som.wav', '--start', '0', '--end', str(N/24)], capture_output=True, text=True); os.remove('som.txt')
if r.returncode: sys.exit(r.stderr[-800:])
ids = [json.loads(l.split(': ', 1)[1])['clip'] for l in r.stdout.splitlines() if l.startswith('midi.new_clip')]
if ids != [len(nomes) + 2 + k for k in range(len(nomes))]: sys.exit(f'clipes com numero inesperado: {ids}')
print('notas', sum(map(len, notas.values())))
subprocess.run('ffmpeg -v error -y -i final-03-som.wav -c:a libvorbis -q:a 7 para-unity/final-03-som.ogg'.split(), check=True)
if not os.environ.get('WAV'): os.remove('final-03-som.wav')     # 9 MB; o .ogg e o que fica
shutil.rmtree('Backups', ignore_errors=True)                    # copia que o SoundCraft faz ao salvar por cima
