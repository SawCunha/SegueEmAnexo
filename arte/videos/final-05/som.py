#!/usr/bin/env python3
"""Som do final 5, no SoundCraft (soundcraft-cli). So sintetizadores dele: nenhuma amostra, nada de terceiros.
Os tempos sao os QUADROS de monta.py (24 por segundo). Mudou um plano la? Mude os inicios aqui tambem.
Grava final-05-som.scraft (abre no SoundCraft), para-unity/final-05-som.ogg e, com WAV=1, tambem o .wav de 24 bits."""
import json, os, random, shutil, subprocess, sys
AQUI = os.path.dirname(os.path.abspath(__file__)); os.chdir(AQUI)
N = 718; A0, B0, C0, D0, E0, F0, G0, H0, I0, J0 = 0, 78, 148, 196, 264, 330, 420, 484, 538, 622
COUVE, PUF, RECH, BATE, PAN, ROLA, DEDO, ENGOLE, FALA, PLIM, ESPIA = A0+14, A0+42, B0+40, D0+21, E0+34, E0+46, F0+10, F0+28, F0+38, F0+72, G0+36
TOC, TRAI, CHORA, IND, LAMBE = (H0+8, H0+15), (I0+6, I0+32, I0+58), J0+12, J0+40, J0+54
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
# O tema da novela (melodia propria, em la menor): volta no luto e na pena, cada vez mais cansado
TEMA = ((0, 69, 5), (6, 72, 2), (9, 76, 7), (18, 74, 3), (22, 72, 3), (26, 71, 6), (34, 68, 3), (38, 71, 4))
def tema(q0, ate, f, tom=0, passo=1.0):
    for d, a, dur in TEMA:
        q = q0 + round(d*passo)
        if q < ate: n('voz', q, a + tom, round(dur*passo), f); n('pingo', q, a + tom - 12, round(dur*passo), f - 14)
    for d, ac in ((0, (45, 52, 60)), (18, (50, 57, 65)), (34, (52, 56, 64))):
        q = q0 + round(d*passo)
        if q < ate:
            for a in ac: n('metais', q, a + tom, max(3, round(14*passo)), f - 34)
            n('grave', q, ac[0] - 12 + tom, round(10*passo), f - 22)
# A: a novela
tema(A0, PUF-2, 96)
for q in (2, 9, COUVE+20, COUVE+22): n('pingo', q+4, 86, 2, 60)                             # lagrimas
n('guincho', COUVE, 72, 2, 60); n('guincho', COUVE+3, 79, 4, 70); n('atola', COUVE+4, 64, 2, 50)
for i in range(3): n('pingo', COUVE+7+i*5, 84 + 4*i, 3, 78)                                # beijos
for a in (57, 60, 63, 66): n('metais', COUVE+8, a, 9, 84)                                  # ela viu
n('bateria', PUF-2, BUMBO, 3, 104); n('papel', PUF-2, PRATO, 6, 104); n('fogo', PUF-1, PRATO, 8, 70)
for i, a in enumerate((88, 83, 79, 74)): n('guincho', PUF+1+i*2, a, 2, 60)
n('pingo', PUF+11, 76, 2, 100); n('pingo', PUF+14, 83, 4, 104)                              # PARTE 2?
for a in (45, 51, 57): n('metais', PUF+20, a, 13, 70)
n('bateria', PUF+20, TOM, 3, 84)
# B: o cochicho. Quase nada por baixo
for q in range(B0, C0, 10): n('grave', q, 33, 9, 40); n('bateria', q+5, CHIMBAL, 1, 44)
for i, q in enumerate(range(B0+4, B0+56, 4)): n('voz', q, (62, 65, 61, 66, 63, 59, 64, 67, 62, 65, 69, 64, 60)[i], 2, 92 if i < 9 else 100)
n('guincho', RECH, 80, 2, 74); n('guincho', RECH+2, 88, 4, 78); n('pingo', RECH+1, 91, 3, 76)      # ele ouviu recheio
for i, q in enumerate((RECH+13, RECH+18, RECH+23)): n('atola', q, 62 + 3*i, 2, 66)            # a lingua no bigode
vinheta(C0)
# D: correria, a porta que nao existe, o tombo la dentro
for i, q in enumerate(range(D0, BATE, 3)): n('bateria', q, TOM, 1, 84 + 3*i); n('papel', q, CAIXA, 1, 74); n('grave', q, 40 + i, 2, 84)
for a in (50, 56, 62): n('metais', D0+8, a, 11, 78)
n('bateria', BATE, BUMBO, 4, 122); n('bateria', BATE, CAIXA, 3, 112); n('papel', BATE, PRATO, 6, 116); n('fogo', BATE+1, PRATO, 7, 90)
for i, a in enumerate((64, 59, 55, 50)): n('atola', BATE+3+i*3, a, 2, 84 - 6*i); n('bateria', BATE+4+i*3, TOM, 1, 88 - 10*i)
n('bateria', BATE+16, CAIXA, 1, 82); n('bateria', BATE+24, CHIMBAL, 1, 66)                  # o quepe
for q in range(BATE+8, BATE+30, 4): n('pingo', q, 67 if (q-BATE) % 8 == 0 else 71, 1, 82); n('papel', q, CHIMBAL, 1, 58)   # patinhas
n('voz', BATE+34, 74, 3, 74); n('voz', BATE+38, 79, 5, 78)                                  # hum?
# E: flash, choro do cachorro, e a foto anda ate o culpado
n('papel', E0, CAIXA, 2, 120); n('bateria', E0, CHIMBAL, 2, 90); n('guincho', E0+2, 84, 3, 50)
for q, a in ((6, 81), (10, 78), (17, 82), (21, 77), (27, 79)): n('voz', E0+q, a, 4, 74); n('guincho', E0+q, a, 4, 58)
n('grave', E0+4, 38, 14, 70); n('grave', E0+20, 37, 13, 74)
for i in range(4): n('guincho', PAN+i*2, 64 + 4*i, 2, 62)
n('papel', ROLA-2, CAIXA, 3, 88); n('bateria', ROLA+1, TOM, 3, 100)
for a in (44, 50, 56): n('metais', ROLA+4, a, 13, 78)
n('grave', ROLA+4, 32, 14, 92)
# F: a cara do chefe. Sem musica: so mastigacao, dedos, um gole e a fala
for q in range(F0, G0-1, 8): n('grave', q, 33, 8, 30)                                         # zumbido baixo da sala: constrangimento, nao defeito
for i, q in enumerate(range(F0+1, DEDO+3, 3)): n('papel', q, CAIXA, 1, 78); n('atola', q, (50, 47)[i % 2], 1, 70)
for i in range(4): n('papel', DEDO+3*i, CHIMBAL, 2, 92); n('pingo', DEDO+3*i+3, 60 + 3*i, 1, 84)
n('atola', ENGOLE, 57, 2, 104); n('atola', ENGOLE+2, 45, 3, 100); n('pingo', ENGOLE+1, 55, 3, 100)   # glup
for i, a in enumerate((57, 62, 60, 64, 59, 57, 62, 58, 53)): n('voz', FALA+3*i, a, 2, 112)
n('guincho', PLIM, 96, 6, 84); n('pingo', PLIM, 96, 8, 112); n('pingo', PLIM+2, 100, 8, 90)     # o strass no dente
# G: a mesma vinheta, e o quiabo chora. No meio, para de chorar para olhar a couve
vinheta(G0)
for i, q in enumerate(range(G0+4, ESPIA-3, 5)): n('voz', q, (76, 72)[i % 2], 4, 70)
n('pingo', ESPIA+2, 84, 3, 92); n('pingo', ESPIA+8, 88, 3, 92); n('atola', ESPIA+4, 57, 4, 60)
for i, q in enumerate(range(ESPIA+17, H0-2, 4)): n('voz', q, (77, 73, 70)[i], 4, 92)
# H: toc, toc: colher de pau
for t in TOC: n('bateria', t, TOM, 2, 118); n('bateria', t, CAIXA, 1, 96); n('pingo', t, 57, 2, 112)
for a in (45, 48, 52): n('metais', H0+20, a, 12, 86)
for a in (44, 47, 52): n('metais', H0+34, a, 18, 84)
n('grave', H0+20, 33, 12, 92); n('grave', H0+34, 32, 18, 92)
# I: o tema, com pressa; cada traicao tem a mesma campainha
tema(I0, TRAI[1], 80, 0, .62); tema(TRAI[1], TRAI[2], 76, 1, .62); tema(TRAI[2], J0, 76, 2, .62)
for i, t in enumerate(TRAI):
    n('guincho', t, 74, 2, 66); n('pingo', t, 88, 2, 112); n('bateria', t, CAIXA, 1, 80)
    for k in range(3 if i < 2 else 2): n('pingo', t+6+k*4, 84 + 3*k, 2, 88)
n('voz', TRAI[0]+5, 71, 4, 96)                                                            # so se espanta na primeira
n('voz', TRAI[1]+14, 50, 9, 74); n('pingo', TRAI[2]+3, 91, 2, 90); n('pingo', TRAI[2]+6, 95, 2, 90)
# J: o tema devagar, sozinho; lagrima, trofeu e lambida
for q, a, d in ((0, 69, 8), (10, 72, 4), (16, 76, 14), (32, 74, 7)): n('pingo', J0+q, a, d, 98); n('voz', J0+q, a-12, d, 50)
for a in (45, 52, 60): n('metais', J0+2, a, 34, 46)
for q in (CHORA+6, CHORA+18, CHORA+28): n('pingo', q+13, 90, 2, 72)
for i, a in enumerate((57, 61, 64, 69)): n('metais', IND+i*2, a, 12-i*2, 86); n('grave', IND+i*2, a-24, 3, 78)
n('bateria', IND+2, PRATO, 6, 70)
for i, a in enumerate((52, 57, 62, 66)): n('atola', LAMBE+2+i*3, a, 3, 88)
n('guincho', LAMBE+3, 82, 4, 60); n('voz', LAMBE+17, 57, 4, 66)
for a in (45, 52, 57, 61): n('metais', J0+76, a, 14, 70)
n('grave', J0+76, 33, 14, 84); n('bateria', J0+76, TOM, 2, 76)

T = 40; nomes = list(PISTAS); cmd = [('session.new', dict(name='final-05-som', sample_rate=48000)), ('event.tempo', dict(bpm=60)),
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
        ('mix.volume', dict(tracks=['Mestre'], db=float(os.environ.get('MESTRE', '3.6'))))]    # sem limitador: o volume ja deixa folga
open('som.txt', 'w').write('\n'.join(f'{c} {json.dumps(p)}' for c, p in cmd) + '\n')
r = subprocess.run(['soundcraft-cli', 'script', 'som.txt', '--save', 'final-05-som.scraft', '--bounce', 'final-05-som.wav', '--start', '0', '--end', str(N/24)], capture_output=True, text=True); os.remove('som.txt')
if r.returncode: sys.exit(r.stderr[-800:])
ids = [json.loads(l.split(': ', 1)[1])['clip'] for l in r.stdout.splitlines() if l.startswith('midi.new_clip')]
if ids != [len(nomes) + 2 + k for k in range(len(nomes))]: sys.exit(f'clipes com numero inesperado: {ids}')
print('notas', sum(map(len, notas.values())))
subprocess.run('ffmpeg -v error -y -i final-05-som.wav -c:a libvorbis -q:a 7 para-unity/final-05-som.ogg'.split(), check=True)
if not os.environ.get('WAV'): os.remove('final-05-som.wav')     # 9 MB; o .ogg e o que fica
shutil.rmtree('Backups', ignore_errors=True)                    # copia que o SoundCraft faz ao salvar por cima
