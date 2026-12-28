#!/usr/bin/env python3
"""Som do final 4, no SoundCraft (soundcraft-cli). So sintetizadores dele: nenhuma amostra, nada de terceiros.
Os tempos sao os QUADROS de monta.py (24 por segundo). Mudou um plano la? Mude os inicios aqui tambem.
Grava final-04-som.scraft (abre no SoundCraft), para-unity/final-04-som.ogg e, com WAV=1, tambem o .wav de 24 bits."""
import json, os, random, shutil, subprocess, sys
AQUI = os.path.dirname(os.path.abspath(__file__)); os.chdir(AQUI)
N = 712; A0, B0, C0, C1, D0, E0, F0, G0, H0 = 0, 108, 154, 190, 246, 312, 382, 458, 596
FLAG, CAI, VE, EST, CX, LE = 46, E0 + 26, F0 + 22, F0 + 40, H0 + 24, H0 + 40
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

# A: a placa muda tres vezes, o carne desenrola, o susto e a desculpa
for q in (12, 25, 37): n('papel', q-3, CHIMBAL, 1, 84); n('papel', q, CAIXA, 2, 96)      # a placa vira
for q, a in ((13, 76), (26, 80), (38, 87)): n('bipe', q, a, 2, 78); n('bipe', q+3, a+5, 2, 78)
for i in range(5): n('papel', 11+i*2, CHIMBAL, 1, 92 - 6*i)                              # o carne desce
for q, a in ((2, 57), (6, 55), (17, 58), (21, 56), (30, 57)): n('voz', q, a, 3, 40)      # ele le resmungando
n('voz', FLAG, 72, 6, 112); n('guincho', FLAG, 80, 3, 70); n('bateria', FLAG, CAIXA, 2, 92)
n('guincho', FLAG+3, 92, 3, 62); n('papel', FLAG+4, CAIXA, 3, 104); n('bateria', FLAG+5, TOM, 2, 80)
for i in range(8): n('papel', FLAG+10+i*2, CAIXA if i % 2 else CHIMBAL, 1, 88 - 5*i)     # o carne foge por tras
for i in range(6): n('papel', FLAG+34+i*2, CHIMBAL, 1, 82 - 6*i)
for i, a in enumerate((62, 65, 63, 60, 64, 66, 62, 59, 57)): n('voz', FLAG+13+i*3, a, 2, 92)
n('bateria', FLAG+18, TOM, 1, 60); n('atola', B0-26, 40, 5, 44); n('atola', B0-20, 38, 8, 60); n('voz', B0-14, 58, 3, 60); n('voz', B0-9, 55, 5, 62)  # um mugido la fora
# B: vinheta de plantao propria: galope grave, tres degraus tortos e um tropeco
for i, q in enumerate((0, 2, 4, 6, 8, 10)): n('bateria', B0+q, TOM, 2, 70 + 7*i); n('grave', B0+q, 38 if i % 2 == 0 else 39, 2, 84 + 5*i)
for q, ac, d in ((12, (50, 57, 65), 4), (17, (51, 58, 66), 4), (22, (49, 56, 64, 68), 11)):
    n('bateria', B0+q, BUMBO, 4, 108); [n('metais', B0+q, a, d, 104) for a in ac]; n('grave', B0+q, ac[0]-12, d, 108)
n('bateria', B0+25, CAIXA, 3, 116); n('bateria', B0+25, BUMBO, 3, 120)                   # carimbo
for i, a in enumerate((61, 60, 59)): n('metais', B0+35+i*3, a, 3 if i < 2 else 5, 82 - 6*i)
# C: tres trancos do satelite, a foto e o papelao balancando na corrente
for q in (0, 5, 15, 27, 31): n('bipe', C0+q, 91, 1, 60)
for q, a in ((10, 74), (21, 79)): n('guincho', C0+q, a, 3, 84); n('guincho', C0+q+2, a+14, 4, 84); n('bateria', C0+q+4, TOM, 2, 104); n('grave', C0+q+4, 40, 3, 92); n('bipe', C0+q+7, 91, 2, 76)
n('papel', C1, CAIXA, 2, 120); n('bateria', C1, CHIMBAL, 2, 90); n('guincho', C1+2, 84, 4, 50); n('guincho', C1+5, 103, 14, 50)   # o mesmo flash do final 7
for i, q in enumerate((4, 6, 9, 12, 15, 20)): n('pingo', C1+q, (86, 91, 84, 89, 85, 88)[i], 1, 70 - 6*i)   # correntinha
for q, f in ((8, 74), (16, 60), (24, 48)): n('atola', C1+q, 47, 2, f)                     # range
for a in (45, 52): n('buzina', C1+30, a, 7, 88)
for a in (43, 50): n('buzina', C1+40, a, 12, 84)
# D: o anuncio cai na mesa; o circulo; a ficha
n('papel', D0+3, CAIXA, 2, 100); n('bateria', D0+5, BUMBO, 3, 84)
for q, a in ((9, 72), (13, 76), (17, 79)): n('pingo', D0+q, a, 4, 80)
n('papel', D0+23, CAIXA, 3, 92); n('bateria', D0+26, TOM, 3, 100); n('grave', D0+28, 45, 4, 88); n('grave', D0+34, 44, 8, 92)
for i, a in enumerate((67, 66, 65, 60)): n('pingo', D0+44+i*5, a, 6, 76)
# E: a cara do chefe. Sem musica: um relogio, o chiado do ferro e a ficha caindo
for q in range(4, F0-E0, 12): n('bateria', E0+q, CHIMBAL, 1, 62)
for i, q in enumerate(range(2, F0-E0-6, 7)): n('fogo', E0+q, PRATO, 7, 26 + 4*i)
n('pingo', CAI, 96, 3, 96); n('pingo', CAI+3, 91, 3, 70); n('pingo', CAI+5, 96, 3, 50)
n('voz', CAI+6, 52, 8, 44); n('voz', CAI+36, 63, 3, 84); n('voz', CAI+39, 57, 4, 72)      # engole em seco
# F: bate nos bolsos, ve a chave, estica o braco e nao alcanca
for i, q in enumerate(range(0, 18, 4)): n('bateria', F0+q, TOM, 2, 98 - 4*(i % 2)); n('papel', F0+q, CHIMBAL, 1, 64)
for q in (VE-4, VE+16, VE+36): n('pingo', q, 100, 4, 76); n('pingo', q+2, 105, 5, 66)     # a chave brilha
n('voz', VE, 71, 6, 100)
for i in range(6): n('atola', EST-5+i*2, 46 + 2*i, 2, 58 + 5*i)                           # o paleto range
for i in range(7): n('voz', EST+8+i*4, 67 + (i % 2)*2, 3, 80 - 3*i); n('pingo', EST+9+i*4, 60 + (i % 2)*3, 2, 52)
for a in (57, 61): n('buzina', EST+20, a, 3, 60); n('buzina', EST+25, a, 6, 60)
# G: cinco moedas, cada uma mais aguda; a ultima demora
for i, a in enumerate((60, 64)): n('pingo', G0+4+i*4, a, 4, 66)
for q in (8, 11, 14): n('voz', G0+q, 50, 2, 56)
for q in (18, 24): n('papel', G0+q, CHIMBAL, 1, 62)
for i, d in enumerate((28, 40, 52, 64, 78)):
    n('guincho', G0+d-8, 66+2*i, 4, 40); n('pingo', G0+d+3, 88+2*i, 3, 98); n('pingo', G0+d+5, 95+2*i, 5, 90); n('bateria', G0+d+4, TOM, 2, 76); n('bipe', G0+d+6, 79+i, 1, 44)
for q in (71, 73): n('atola', G0+q, 50, 1, 50)
n('atola', G0+84, 41, 6, 60)                                                             # a vaca avisa que acabou
NAO = G0 + 92
for i, a in enumerate((52, 50, 53, 49, 51, 46)): n('voz', NAO+i*3, a, 3, 104)
for i in range(4): n('papel', NAO+3+i*5, CHIMBAL, 1, 58)
for i, a in enumerate((57, 56, 55, 50)): n('metais', NAO+22+i*4, a, 4 if i < 3 else 8, 78); n('grave', NAO+22+i*4, a-12, 4 if i < 3 else 8, 78)
# H: ele cantarola, a caixa cai, a agua balanca, o papel, a buzininha e silencio com relogio
for i, a in enumerate((64, 67, 71, 67)): n('voz', H0+3+i*4, a, 3, 62)
n('guincho', CX-9, 98, 3, 76); n('guincho', CX-6, 80, 6, 80)
n('bateria', CX, BUMBO, 4, 122); n('bateria', CX, CAIXA, 3, 104); n('grave', CX, 36, 5, 108); n('papel', CX, CAIXA, 3, 100); n('bateria', CX+8, TOM, 2, 84)
for i, (q, a) in enumerate(((3, 72), (6, 67), (9, 74), (12, 65), (15, 70), (17, 62))): n('pingo', CX+q, a, 3, 84 - 5*i)
n('voz', CX+3, 70, 6, 96)
for i, a in enumerate((62, 61, 60)): n('metais', LE+4+i*5, a, 4 if i < 2 else 9, 72); n('grave', LE+4+i*5, a-12, 4 if i < 2 else 9, 76)
for q in (22, 52, 64): n('bateria', LE+q, CHIMBAL, 1, 56)
for a in (76, 81): n('buzina', LE+30, a, 3, 92); n('buzina', LE+35, a, 8, 92)
n('pingo', LE+56, 84, 6, 60); n('pingo', LE+66, 60, 6, 56)                              # um pingo, e acabou

T = 40; nomes = list(PISTAS); cmd = [('session.new', dict(name='final-04-som', sample_rate=48000)), ('event.tempo', dict(bpm=60)),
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
r = subprocess.run(['soundcraft-cli', 'script', 'som.txt', '--save', 'final-04-som.scraft', '--bounce', 'final-04-som.wav', '--start', '0', '--end', str(N/24)], capture_output=True, text=True); os.remove('som.txt')
if r.returncode: sys.exit(r.stderr[-800:])
ids = [json.loads(l.split(': ', 1)[1])['clip'] for l in r.stdout.splitlines() if l.startswith('midi.new_clip')]
if ids != [len(nomes) + 2 + k for k in range(len(nomes))]: sys.exit(f'clipes com numero inesperado: {ids}')
print('notas', sum(map(len, notas.values())))
subprocess.run('ffmpeg -v error -y -i final-04-som.wav -c:a libvorbis -q:a 7 para-unity/final-04-som.ogg'.split(), check=True)
if not os.environ.get('WAV'): os.remove('final-04-som.wav')     # 9 MB; o .ogg e o que fica
shutil.rmtree('Backups', ignore_errors=True)                    # copia que o SoundCraft faz ao salvar por cima
