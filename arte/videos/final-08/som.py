#!/usr/bin/env python3
"""Som do final 8, no SoundCraft (soundcraft-cli). So sintetizadores dele: nenhuma amostra, nada de terceiros.
Os tempos sao os QUADROS de monta.py (24 por segundo). Mudou um plano la? Mude os inicios aqui tambem.
Grava final-08-som.scraft (abre no SoundCraft), para-unity/final-08-som.ogg e, com WAV=1, tambem o .wav de 24 bits."""
import json, os, random, shutil, subprocess, sys
AQUI = os.path.dirname(os.path.abspath(__file__)); os.chdir(AQUI)
N = 720; A0, B0, C0, D0, E0, F0, G0, H0, I0, J0 = 0, 56, 116, 164, 202, 284, 336, 384, 456, 664
APAGA, NAO, SAI, AFASTA, DESCE, FALA = 50, B0+10, B0+36, E0+16, E0+25, E0+33
SOCO, CHEGA, VIRA, RI = (F0+6, F0+22, F0+38), H0+10, H0+15, H0+24
SOBE, B67, CADE, B68, OLHA, ABAIXA, ENTRA, PARA, TROCA, PAGA, VAI = (I0+k for k in (24, 50, 80, 106, 116, 120, 118, 134, 141, 148, 162)); MOSTRA = J0+12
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
# A: o fogo estala, as palavras somem, a luz cai
def estala(a, b, f=60):
    for q in range(a, b, 2): n('fogo', q, CHIMBAL if sorte.random() < .7 else CAIXA, 1, f + sorte.randint(-16, 16))
estala(0, APAGA, 74)
for q in range(0, APAGA, 8): n('grave', q, 38 + (q//8) % 2, 7, 74)
for i in range(18): n('atola', 5+i, 70-i, 1, 58); n('papel', 5+i, CHIMBAL, 1, 66)
for i in range(6): n('pingo', 28+2*i, 79-2*i, 2, 92)
n('pingo', 43, 60, 5, 96)
n('bateria', APAGA, BUMBO, 4, 122); n('papel', APAGA, CAIXA, 1, 104)
for i in range(5): n('atola', APAGA+i, 60-6*i, 1, 84-8*i)
# B: escuro. Um grito, um pingo de chuveiro que nao existe, a impressora
for i, (a, d) in enumerate(((50, 2), (53, 2), (50, 2), (57, 2), (60, 4), (52, 4))): n('voz', B0+2+i*3, a, d, 112)
estala(B0+4, C0-3, 40)
for q in range(B0, C0-4, 8): n('grave', q, 45, 7, 66)
for q in (NAO+8, NAO+19): n('pingo', q, 91, 2, 84); n('pingo', q+2, 86, 2, 46)
n('bipe', SAI-3, 84, 2, 90)
for i in range(5): n('atola', SAI+3*i, 46+(i % 2)*3, 2, 92); n('papel', SAI+3*i, CAIXA, 1, 80)
n('pingo', SAI+16, 76, 6, 96); n('pingo', SAI+18, 72, 4, 70)
vinheta(C0)
# D: a foto; o circulo risca o nada
n('papel', D0, CAIXA, 1, 112); n('guincho', D0, 96, 3, 58)
for q in range(D0+4, E0-6, 9): n('grave', q, 38, 4, 74)
n('papel', D0+10, PRATO, 3, 92); n('bateria', D0+12, TOM, 2, 88); n('pingo', D0+22, 79, 2, 60)
# E: o branco fica em silencio, de proposito. Depois, papel e emocao
n('papel', AFASTA+1, CAIXA, 1, 58); n('papel', DESCE+1, CAIXA, 1, 74); n('papel', DESCE+4, PRATO, 3, 60)
for i, a in enumerate((52, 55, 57, 55, 59, 57, 54, 52)): n('voz', FALA+1+i*3, a, 2, 100)
for q, ac in ((FALA, (57, 60, 64)), (FALA+16, (55, 59, 64)), (FALA+32, (53, 57, 60))): [n('metais', q, a, 15, 50) for a in ac]; n('grave', q, ac[0]-12, 15, 74)
for q in (FALA+15, FALA+29, FALA+39): n('pingo', q, 84, 4, 72)
# F: bipes de maquina e tres socos na mesa
for i, q in enumerate(range(F0, G0-2, 4)): n('bipe', q, (79, 84, 81, 88)[i % 4], 1, 62); n('grave', q, 36, 3, 88)
for t_ in SOCO: n('bateria', t_+2, BUMBO, 4, 122); n('bateria', t_+2, CAIXA, 2, 100); n('atola', t_+4, 67, 1, 70); n('atola', t_+8, 64, 1, 60)
for i, a in enumerate((47, 52, 48)): n('voz', F0+3+i*4, a, 3, 116)
for i, a in enumerate((47, 45)): n('voz', F0+27+i*4, a, 3, 92)
# G e J: radio. Clique, chiado, voz de lata, bipe de fim
def radio(q, alturas, passo):
    n('bipe', q, 86, 1, 88); n('fogo', q+1, PRATO, 2, 60)
    for i, a in enumerate(alturas): n('atola', q+4+i*passo, a, 2, 100); n('voz', q+4+i*passo, a, 2, 70); n('fogo', q+4+i*passo, CHIMBAL, 1, 48)
    f = q+4+len(alturas)*passo; n('bipe', f+1, 91, 3, 96); n('fogo', f, CAIXA, 1, 60)
def vazio(a, b):
    for q in range(a, b, 12): n('grave', q, 33 + 7*((q-a)//12 % 2), 11, 78); n('pingo', q+5, 88 if (q-a)//12 % 2 else 83, 6, 34)
vazio(G0, H0); radio(G0+2, (62, 62, 65, 62, 58), 4)
# H: passinhos, a folha vira, espanto, riso de crianca
for i, q in enumerate((H0+3, H0+6, H0+10)): n('bateria', q, TOM, 1, 76); n('pingo', q, 86 + i % 2, 1, 40)
for q in range(H0, VIRA-2, 5): n('grave', q, 38, 4, 74)
n('papel', VIRA-2, CHIMBAL, 2, 90); n('papel', VIRA, CAIXA, 2, 118); n('bateria', VIRA+3, BUMBO, 4, 112)
for a in (60, 64, 67, 72): n('metais', VIRA+3, a, 7, 92)
n('grave', VIRA+3, 36, 8, 104)
for j in range(4):
    for i, q in enumerate(range(RI + (0, 4, 2, 6)[j], I0-4, 5)): n('guincho', q + j % 3, (84, 88, 91, 86)[j] - (i % 3)*2, 2, 78); n('bipe', q + j % 3, (72, 76, 79, 74)[j] - (i % 3)*2, 1, 44)
for q in range(RI, I0, 8): n('grave', q, (43, 40)[(q-RI)//8 % 2], 5, 78)
# I: burburinho, celulares, 67, ninguem vai, 68
def campainha(q, f=118): n('pingo', q, 76, 5, f); n('bipe', q, 76, 4, f-20); n('pingo', q+5, 72, 8, f); n('bipe', q+5, 72, 6, f-20)
def povo(a, b, f): [n('voz', q, sorte.choice((45, 47, 50, 52, 54)), 3, f + sorte.randint(-8, 8)) for q in range(a, b, 3)]
povo(I0, SOBE, 46)
for q in (*range(I0, B67-4, 8), *range(B67+6, B68, 8)): n('grave', q, (43, 43, 48, 43)[(q-I0)//8 % 4], 4, 78)
for i in range(11): n('atola', SOBE+i, 58+i, 1, 66); n('papel', SOBE+2+i, CHIMBAL, 1, 74)
for i in range(4): n('pingo', SOBE+12+i*2, 88+i, 1, 58)
povo(SOBE+14, B67-5, 44)
campainha(B67, 126); n('bateria', B67, BUMBO, 4, 104)
for i in range(3): [n('voz', B67+6+i*8, a, 6, 84) for a in (57, 61)]; n('bateria', B67+6+i*8, CAIXA, 1, 60)
n('guincho', B67+8, 86, 5, 50); n('guincho', B67+17, 88, 5, 46)
for q in range(B67+4, CADE-2, 4): n('pingo', q, 93 + q % 3, 1, 46)
for i, a in enumerate((62, 66, 64)): n('voz', CADE+1+i*3, a, 3 if i < 2 else 5, 104)
for i, a in enumerate((60, 67)): n('voz', CADE+16+i*4, a, 3, 80)
campainha(B68, 124); n('bateria', B68, BUMBO, 4, 110)
[n('voz', OLHA, a, 6, 92) for a in (52, 55)]; n('grave', OLHA, 32, 9, 108); n('guincho', OLHA+4, 74, 6, 44)
for i in range(9): n('papel', ABAIXA+2+i, CHIMBAL, 1, 66); n('atola', ABAIXA+2+i, 62-2*i, 1, 54)
for q in (*range(ENTRA+4, PARA+1, 4), *range(VAI+4, VAI+30, 4)): n('bateria', q, TOM, 1, 78); n('pingo', q, 84 + (q//4) % 2*3, 1, 50)
for q in range(ENTRA+12, VAI, 8): n('grave', q, 41, 4, 74)
n('guincho', TROCA, 74, 4, 48); n('bateria', TROCA+7, TOM, 2, 96); n('papel', TROCA+7, CAIXA, 1, 80)
for i, a in enumerate((91, 96, 98)): n('pingo', PAGA+8+i*3, a, 3, 118-20*i); n('bipe', PAGA+8+i*3, a, 1, 70-15*i)
for q in range(VAI+4, J0, 8): n('grave', q, 38, 7, 74)
for q in (VAI+34, VAI+40): n('bipe', q, 96, 1, 46); n('bipe', q+2, 96, 1, 40)
# J: da Lua. Ninguem responde
vazio(J0, N-6); radio(J0+3, (62, 62, 65, 62, 67), 4)
n('papel', MOSTRA+19, CHIMBAL, 2, 84)
for i, a in enumerate((67, 63, 60)): n('pingo', J0+36+i*5, a, 4 if i < 2 else 8, 96)
# fundo baixinho nos respiros, para nao parecer que o som caiu; so o branco (plano E) fica mudo
for a, b, alt in ((B0, C0, 40), (D0, E0-3, 38), (FALA, F0, 45), (H0, VIRA+3, 40), (RI, I0, 45), (OLHA, J0, 43)):
    for q in range(a, b, 8): n('grave', q, alt + 7, min(8, b-q), 88); n('voz' if a == OLHA and q < VAI+20 else 'grave', q, alt, min(8, b-q), 40 if a == OLHA else 80)

T = 40; nomes = list(PISTAS); cmd = [('session.new', dict(name='final-08-som', sample_rate=48000)), ('event.tempo', dict(bpm=60)),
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
r = subprocess.run(['soundcraft-cli', 'script', 'som.txt', '--save', 'final-08-som.scraft', '--bounce', 'final-08-som.wav', '--start', '0', '--end', str(N/24)], capture_output=True, text=True); os.remove('som.txt')
if r.returncode: sys.exit(r.stderr[-800:])
ids = [json.loads(l.split(': ', 1)[1])['clip'] for l in r.stdout.splitlines() if l.startswith('midi.new_clip')]
if ids != [len(nomes) + 2 + k for k in range(len(nomes))]: sys.exit(f'clipes com numero inesperado: {ids}')
print('notas', sum(map(len, notas.values())))
subprocess.run('ffmpeg -v error -y -i final-08-som.wav -c:a libvorbis -q:a 7 para-unity/final-08-som.ogg'.split(), check=True)
if not os.environ.get('WAV'): os.remove('final-08-som.wav')     # 9 MB; o .ogg e o que fica
shutil.rmtree('Backups', ignore_errors=True)                    # copia que o SoundCraft faz ao salvar por cima
