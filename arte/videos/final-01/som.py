#!/usr/bin/env python3
"""Som do final 1, no SoundCraft (soundcraft-cli). So sintetizadores dele: nenhuma amostra, nada de terceiros.
Os tempos sao os QUADROS de monta.py (24 por segundo). Mudou um plano la? Mude os inicios aqui tambem.
Grava final-01-som.scraft, para-unity/final-01-som.ogg e, com WAV=1, tambem o .wav de 24 bits."""
import json, os, random, shutil, subprocess, sys
AQUI = os.path.dirname(os.path.abspath(__file__)); os.chdir(AQUI)
N = 718; A0, B0, C0, D0, D1, D2, E0, F0, G0, H0 = 0, 98, 154, 206, 232, 258, 340, 424, 516, 606
CHUTE, CAI, FALA, TAPA, PEGA, BOCA, LE, PARA, GOL = 24, 44, B0+16, F0+44, G0+44, G0+62, H0+28, H0+54, H0+76
SERRA, QUAD, SENO, TRI = 0, 1, 2, 3; BUMBO, CAIXA, CHIMBAL, TOM, PRATO = 36, 38, 42, 45, 49
sorte = random.Random(1)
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
    'fina':     ('subtractive_synth', sint(SENO, QUAD, 0, 6, 22, 5200, 10, 10, 12, 120, 75, 60, glide=70), -7, 0, None),
    'torcida':  ('drum_synth', dict(cymbal_decay=2200, hat_decay=40, snare_decay=300, snare_snappy=100), 0, 0, dict(type=4, freq=1300, q=.7)),
}
notas = {p: [] for p in PISTAS}
def n(pista, q, alt, dur=3, f=90): notas[pista].append((q, alt, dur, f))    # quadro, altura MIDI, quadros, forca

def soluco(q, base, f): n('voz', q, base+7, 4, f); n('voz', q+3, base+2, 4, f-14); n('voz', q+7, base+10, 2, f-22)
def mastiga(q, f=84): n('papel', q, CAIXA, 1, f); n('papel', q+1, CHIMBAL, 1, f-20); n('voz', q, 47, 2, f-34)
def pancada(q, f=1): n('bateria', q, BUMBO, 4, int(124*f)); n('bateria', q, CAIXA, 4, int(108*f)); n('grave', q, 38, 6, int(112*f))

# A: a laje. O penalti sai da TV e cai na brasa
for q in range(0, 21, 5): n('voz', q, (62, 66, 63, 67, 61)[q//5], 3, 44)
for q in range(0, 58, 6): n('torcida', q, PRATO, 8, 44 if q < CAI else 22)
for q in (0, 6, 12, 18): n('bateria', q, TOM, 2, 60); n('bateria', q+3, CHIMBAL, 1, 44)
q = 1
while q < CAI: n('fogo', q, sorte.choice((CHIMBAL, CHIMBAL, CAIXA)), 1, sorte.randint(36, 74)); q += sorte.choice((2, 3, 3))
for q in (18, 19, 20, 21): n('guincho', q, 95 + q % 2, 1, 70)                              # apito
n('bateria', CHUTE, BUMBO, 3, 112); n('bateria', CHUTE, TOM, 3, 96)
for i in range(6): n('guincho', CHUTE+3+i*3, (76, 82, 87, 88, 84, 77)[i], 3, 62)          # a bola sobe e desce
pancada(CAI); n('bateria', CAI, PRATO, 6, 76)
for q in range(CAI+1, 92, 7): n('fogo', q, PRATO, 8, max(20, 70 - (q-CAI)))               # a brasa chia
n('bateria', CAI+10, TOM, 2, 74)
for i, a in enumerate((76, 73, 70, 66, 61)): n('pingo', CAI+10+i*2, a, 3, 84); n('pingo', CAI+10+i*2, a-12, 3, 56)   # a faixa cai
soluco(CAI+20, 63, 96); soluco(CAI+32, 62, 88); soluco(CAI+44, 61, 80)
n('pingo', CAI+26, 55, 3, 92); n('pingo', CAI+29, 67, 3, 92)                                # o rabo do peixe aparece
# B: chega o arquivo, chama, e ele fala fino
n('pingo', B0+2, 81, 3, 92); n('pingo', B0+5, 88, 5, 92)
for a in (69, 73): n('bipe', B0+8, a, 6, 58)
for q, a, d in ((0, 84, 3), (4, 91, 5), (9, 86, 2), (11, 89, 2), (13, 96, 7)): n('fina', FALA+q, a, d, 112)
for q in range(FALA+22, C0-2, 3): n('voz', q, 58 + (q % 2), 2, 40)
n('pingo', B0+34, 74, 2, 50)
# C: a vinheta do plantao, nota por nota igual a do final 7: galope grave, tres degraus tortos e um tropeco
for i, q in enumerate((0, 2, 4, 6, 8, 10)): n('bateria', C0+q, TOM, 2, 70 + 7*i); n('grave', C0+q, 38 if i % 2 == 0 else 39, 2, 84 + 5*i)
for q, ac, d in ((12, (50, 57, 65), 4), (17, (51, 58, 66), 4), (22, (49, 56, 64, 68), 11)):
    n('bateria', C0+q, BUMBO, 4, 108); [n('metais', C0+q, a, d, 104) for a in ac]; n('grave', C0+q, ac[0]-12, d, 108)
n('bateria', C0+25, CAIXA, 3, 116); n('bateria', C0+25, BUMBO, 3, 120)                   # carimbo
for i, a in enumerate((61, 60, 59)): n('metais', C0+35+i*3, a, 3 if i < 2 else 5, 82 - 6*i)
# D: tres fotos. A terceira tem prova
for d in (D0, D1, D2): n('papel', d, CAIXA, 2, 120); n('bateria', d, CHIMBAL, 2, 90); n('guincho', d+2, 84, 4, 50); n('guincho', d+5, 103, 14, 54)
for i in range(5): n('voz', D0+8+i*2, 52 + (i*5 % 7), 2, 56)                               # o borrao
n('pingo', D1+8, 45, 5, 100); n('pingo', D1+13, 41, 7, 96)                                  # o dedao
soluco(D2+4, 63, 76); soluco(D2+14, 61, 66)
for i in range(4): n('guincho', D2+22+i*2, 70 + i*5, 2, 56)
n('papel', D2+36, CAIXA, 3, 84); n('bateria', D2+38, TOM, 3, 96)
for i, a in enumerate((45, 44, 43)): n('grave', D2+38+i*7, a, 6, 96); n('metais', D2+38+i*7, a+12, 6, 62)
for q in (D2+62, D2+68, D2+74, D2+79): mastiga(q)
# E: recibo, recibo, carimbo, carimbo e a pilha
for q in (E0, E0+13): n('guincho', q, 88, 2, 60); n('guincho', q+2, 74, 3, 64)              # o papel vem voando
for a in (E0+5, E0+18): pancada(a, .8); n('papel', a, CAIXA, 3, 110)
for a in (E0+19, E0+32): n('bateria', a, CAIXA, 3, 104); n('bateria', a, TOM, 3, 100); n('grave', a, 40, 3, 90)
for i in range(16):
    a = E0 + 41 + round(i*1.7); n('papel', a, CAIXA if i % 2 else CHIMBAL, 1, 70 + 2*i); n('pingo', a, 57 + i, 2, 40 + 2*i)
for a in (50, 57, 63): n('metais', E0+72, a, 10, 84)
n('grave', E0+72, 38, 10, 96); n('bateria', E0+72, BUMBO, 4, 104)
# F: marcha solene de panela; o croissant canta; colherada
for i, q in enumerate(range(F0, TAPA-4, 8)): n('bateria', q, TOM, 2, 80); n('bateria', q+4, CHIMBAL, 1, 60); n('grave', q, (38, 38, 41, 40, 38)[i % 5], 5, 78)
for i, a in enumerate((76, 81, 85, 88, 93)): n('pingo', F0+14+i*4, a, 5, 84); n('pingo', F0+14+i*4, a-12, 5, 48)
n('voz', F0+26, 60, 3, 54); n('voz', F0+29, 67, 6, 60)
n('guincho', TAPA-4, 78, 3, 70); pancada(TAPA); n('bipe', TAPA, 86, 5, 76)                   # colher de pau e escorredor
for i in range(5): n('guincho', TAPA+2+i*2, 80 + i*4, 2, 66)
for i, a in enumerate((64, 62, 59)): n('voz', TAPA+13+i*4, a, 4, 72)
for i in range(4): mastiga(TAPA+32+i*4, 78)
# G: a final. A torcida some no instante em que ele pega
for q in range(G0, PEGA+4, 5): n('torcida', q, PRATO, 8, 92); n('torcida', q+2, CAIXA, 5, 58)
for i, q in enumerate(range(G0, PEGA-2, 4)): n('bateria', q, TOM if i % 4 != 2 else CAIXA, 2, 74); n('bateria', q+2, CHIMBAL, 1, 52)
for i, a in enumerate((72, 76, 79)): n('pingo', G0+16+i*5, a, 4, 72)
n('pingo', PEGA, 88, 4, 104); n('pingo', PEGA+2, 93, 4, 80)
for i, a in enumerate((62, 61, 60)): n('metais', PEGA+6, a - 5*i, 5, 74)                     # o susto do pais
for q in (PEGA+13, PEGA+16): n('bateria', q, BUMBO, 3, 92 if q == PEGA+13 else 70)
n('bateria', BOCA+7, BUMBO, 3, 92); n('bateria', BOCA+10, BUMBO, 3, 70)
for i in range(5): mastiga(BOCA+4+5*i, 92)
# H: mastiga, le, para. Sem musica
for q in range(H0+4, LE, 4): mastiga(q, 92)
n('pingo', H0+24, 79, 3, 70)
for i, (a, d) in enumerate(((58, 2), (57, 2), (55, 3), (57, 2), (60, 2), (56, 3), (51, 6))): n('voz', LE+3+3*i, a, d, 96)
mastiga(LE+22, 70)                                                                            # a ultima mastigada; depois, nada
n('bateria', PARA+8, BUMBO, 3, 64); n('bateria', PARA+11, BUMBO, 3, 48)
n('pingo', GOL-3, 86, 2, 70)                                                                  # a gota
n('bateria', GOL, CAIXA, 2, 100); n('papel', GOL, CAIXA, 2, 110); n('bateria', GOL, TOM, 3, 90); n('pingo', GOL+1, 52, 6, 92)
for q in range(GOL+3, GOL+34, 6): n('torcida', q, PRATO, 8, 26)                                # longe, a outra torcida comemora
n('voz', GOL+13, 57, 2, 82); n('voz', GOL+15, 48, 4, 76)                                      # engole
for q in (GOL+25, GOL+27, GOL+33, GOL+35): n('bipe', q, 100, 1, 40)                           # grilo

T = 40; nomes = list(PISTAS); cmd = [('session.new', dict(name='final-01-som', sample_rate=48000)), ('event.tempo', dict(bpm=60)),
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
r = subprocess.run(['soundcraft-cli', 'script', 'som.txt', '--save', 'final-01-som.scraft', '--bounce', 'final-01-som.wav', '--start', '0', '--end', str(N/24)], capture_output=True, text=True); os.remove('som.txt')
if r.returncode: sys.exit(r.stderr[-800:])
ids = [json.loads(l.split(': ', 1)[1])['clip'] for l in r.stdout.splitlines() if l.startswith('midi.new_clip')]
if ids != [len(nomes) + 2 + k for k in range(len(nomes))]: sys.exit(f'clipes com numero inesperado: {ids}')
print('notas', sum(map(len, notas.values())))
subprocess.run('ffmpeg -v error -y -i final-01-som.wav -c:a libvorbis -q:a 7 para-unity/final-01-som.ogg'.split(), check=True)
if not os.environ.get('WAV'): os.remove('final-01-som.wav')     # 9 MB; o .ogg e o que fica
shutil.rmtree('Backups', ignore_errors=True)                    # copia que o SoundCraft faz ao salvar por cima
