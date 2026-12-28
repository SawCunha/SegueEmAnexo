#!/usr/bin/env python3
"""Músicas em laço, escritas nota por nota e tocadas pelos sintetizadores do SoundCraft; as teclas, o carimbo e o relógio são os sons de efeitos.py.
Tema próprio, em ré menor: ré, fá, mi, ré, lá... e um tropeço de meio tom (sol sustenido, sol). As conquistas usam o começo dele.
Como o laço fecha: o SoundCraft grava o ciclo mais 5 s de cauda, e a cauda é somada ao começo. Assim o fim já soa dentro do começo.
Nota: (tempo, altura MIDI, duração em tempos, força). Compasso de 4 tempos."""
from nucleo import *
import efeitos as ef
TIM = RASC + 'timbres/'; os.makedirs(TIM, exist_ok=True)
for n, x in dict(mq_tecla_a=ef.tecla(1500), mq_tecla_b=ef.tecla(1720, .9), mq_tecla_c=ef.tecla(1380, 1.1), mq_carimbo=ef.carimbo(), mq_campainha=ef.sino(1760, .22, .8), relogio_a=ef.tom(.05, 820, cai(.009)), relogio_b=ef.tom(.05, 700, cai(.009)), papel=ef.papel(.16)).items():
    x = x.copy(); x[-200:] *= np.linspace(1, 0, 200); grava_wav(TIM + n + '.wav', x/abs(x).max()*.7)
SERRA, QUAD, SENO, TRI = 0, 1, 2, 3; BUMBO, CAIXA, CHIMBAL, TOM = 36, 38, 42, 45
def sint(o1, o2, semi, det, mix, corte, res, env, a, d, s, r, fd=300, fs=30): return dict(osc1_wave=o1, osc2_wave=o2, osc2_semitones=semi, osc2_detune=det, osc_mix=mix, cutoff=corte, resonance=res, filter_env_amount=env, amp_attack=a, amp_decay=d, amp_sustain=s, amp_release=r, filter_decay=fd, filter_sustain=fs, level=-6)
# instrumento: (plugin, parâmetros, volume em dB, lado)
INST = {
    'tuba':      ('subtractive_synth', sint(TRI, SERRA, 0, 4, 30, 380, 12, 26, 9, 320, 35, 110, 180, 15), -1, 0),
    'harmonio':  ('subtractive_synth', sint(SERRA, QUAD, 0, 8, 45, 900, 5, 0, 70, 400, 85, 420), -16, -.15),
    'clarinete': ('subtractive_synth', sint(QUAD, SENO, 0, 3, 40, 1250, 8, 12, 28, 300, 75, 120), -9, .2),
    'fagote':    ('subtractive_synth', sint(SERRA, QUAD, 0, -5, 50, 620, 28, 18, 14, 240, 55, 90), -8, -.25),
    'harpa':     ('subtractive_synth', sint(TRI, SENO, 12, 0, 30, 3800, 0, 12, 2, 420, 0, 320), -8, .3),
    'metais':    ('subtractive_synth', sint(SERRA, SERRA, -12, 9, 45, 1050, 12, 34, 14, 260, 60, 150), -13, 0),
    'aflito':    ('subtractive_synth', sint(TRI, SENO, 12, 5, 20, 2600, 0, 0, 12, 90, 35, 70), -17, .35),
    'bateria':   ('drum_synth', dict(kick_decay=260, kick_tune=2, tom_decay=300, tom_tune=-3, snare_decay=110, snare_snappy=80, hat_decay=28), -13, 0)}
AUD = {'mq_tecla_a': (-19, -.3), 'mq_tecla_b': (-21, .3), 'mq_tecla_c': (-20, .05), 'mq_carimbo': (-13, 0), 'mq_campainha': (-23, .4), 'relogio_a': (-24, .45), 'relogio_b': (-24, .45), 'papel': (-22, -.4)}
AC = {'Dm': (38, 62, 65, 69), 'Gm': (43, 62, 67, 70), 'A7': (45, 61, 64, 67), 'A': (45, 61, 64, 69), 'Bb': (46, 62, 65, 70), 'F': (41, 60, 65, 69), 'C': (36, 60, 64, 67), 'C7': (36, 58, 64, 67), 'Em7b5': (40, 58, 62, 67), 'Fa': (41, 57, 60, 65), 'Bbs': (46, 58, 62, 65), 'Dms': (38, 57, 62, 65)}
class Peca:
    def __init__(s, nome, bpm, comp): s.nome, s.bpm, s.comp, s.n, s.a = nome, bpm, comp, {}, []; s.bt = SR*60//bpm; assert SR*60 % bpm == 0; s.L = s.bt*4*comp
    def n_(s, cam, inst, t, alt, dur, f=90): assert 0 <= t < s.comp*4, (inst, t); s.n.setdefault((cam, inst), []).append((t, alt, min(dur, s.comp*4-t), f))
    def som(s, cam, tim, t): s.a.append((cam, tim, t % (s.comp*4)))
    def cmds(s, cams, sala):
        ni = [k for k in s.n if k[0] in cams]; na = list(dict.fromkeys((c, t) for c, t, _ in s.a if c in cams)); pist = [f'{c} {t}' for c, t in na] + [f'{c} {i}' for c, i in ni]
        c = [('session.new', dict(name=s.nome, sample_rate=SR, bit_depth=16)), ('event.tempo', dict(bpm=s.bpm)), ('track.new', dict(rows=[dict(kind='audio', format='stereo', name=p) for p in pist[:len(na)]] + [dict(kind='instrument', format='stereo', name=p, timebase='ticks') for p in pist[len(na):]] + [dict(kind='master', format='stereo', name='Mestre')]))]
        prox = len(pist)+2
        for cam, tim, t in s.a:
            if cam in cams: c.append(('file.import_audio', dict(path=TIM + tim + '.wav', track=f'{cam} {tim}', at=round(t*s.bt), new_tracks=False))); prox += 2
        mix = lambda p, d, l: [('mix.volume', dict(tracks=[p], db=d))] + [('mix.pan', dict(tracks=[p], index=i, pan=max(-1, min(1, l+v)))) for i, v in ((0, -.6), (1, .6))]
        for cam, tim in na: c += mix(f'{cam} {tim}', *AUD[tim])
        for cam, ins in ni:
            p = f'{cam} {ins}'; plug, par, d, l = INST[ins]; c += [('mix.instrument', dict(track=p, plugin=plug, params=par))] + mix(p, d, l) + [('midi.new_clip', dict(track=p, start=0, length=s.L))]
            for t, alt, dur, f in sorted(s.n[(cam, ins)]): c.append(('midi.note_add', dict(clip=prox, pitch=int(alt), start_ticks=round(t*960), length_ticks=max(30, round(dur*960)-8), velocity=int(max(1, min(127, f))))))
            prox += 1
        return c + [('mix.insert', dict(track='Mestre', slot=0, plugin='room_reverb', params=dict(mix=sala, decay=.9, size=40, low_cut=220, damping=3800))), ('markers.add', dict(name='começo do laço', at=0)), ('markers.add', dict(name='fim do laço', at=s.L))]
    def toca(s, cams, sala):
        """grava e dobra a cauda sobre o começo"""
        w = RASC + 'ciclo.wav'; sessao(s.cmds(cams, sala), bounce=w, fim=s.L/SR+5); x = le(w); y = x[:, :s.L].copy(); c = x[:, s.L:]; y[:, :c.shape[1]] += c
        if abs(c[:, -SR//10:]).max() > 1e-4: sys.exit(s.nome + ': a cauda não acabou em 5 s')
        return np.stack([faixa(k, 30, 15000) for k in y])
    def salva(s, cams, sala): sessao(s.cmds(cams, sala), salva=SES + s.nome + '.scraft')
def melodia(p, cam, inst, comp0, frases, oit=0, f=92):
    """frases: um texto por compasso; 're4:1.5' = nota e duração em tempos; '-' = pausa"""
    N = dict(do=0, dos=1, re=2, mib=3, mi=4, fa=5, fas=6, sol=7, sols=8, la=9, sib=10, si=11)
    for i, fr in enumerate(frases):
        t = 0.
        for x in fr.split():
            a, d = x.split(':'); d = float(d)
            if a != '-': p.n_(cam, inst, (comp0+i)*4+t, N[a[:-1]]+12*(int(a[-1])+1)+oit, d*.94, f + (6 if t == 0 else 0))
            t += d
        assert t == 4, (i, fr, t)

# ---------------------------------------------------------------- menu: cortejo de repartição, 90 bpm, 24 compassos, 64 s
M = Peca('menu', 90, 24)
HM = 'Dm Dm Gm A7 Dm Bb Em7b5 Dm  F C Gm Dm Bb F Em7b5 A7  Dm Dm Gm A7 Bb Gm A7 A7'.split()
A1 = ['re4:1.5 fa4:.5 mi4:1 re4:1', 'la4:2 sols4:.5 sol4:1.5', 'sol4:1.5 sib4:.5 la4:1 sol4:1', 'mi4:2.5 -:1.5', 're4:1.5 fa4:.5 mi4:1 re4:1', 'sib4:2 la4:1 fa4:1', 'sol4:1 mi4:1 fa4:.5 mi4:1.5', 're4:2.5 -:1.5']
B1 = ['do5:1 la4:.5 do5:.5 fa5:2', 'mi5:1 sol4:1 do5:2', 'sib4:1 sol4:.5 sib4:.5 re5:2', 'dos5:.5 re5:1.5 la4:2', 're5:1 sib4:1 fa4:1 sib4:1', 'do5:1.5 la4:.5 fa4:2', 'sol4:1 sib4:1 mi5:1 re5:1', 'dos5:3 -:1']
A2 = A1[:4] + ['re5:1.5 do5:.5 sib4:1 la4:1', 'sib4:1 la4:1 sol4:2', 'mi4:1 sol4:1 sols4:.5 sol4:1.5', 'la4:1 -:.5 la3:.5 dos4:1 mi4:1']
melodia(M, 'm', 'clarinete', 0, A1); melodia(M, 'm', 'harpa', 8, B1, 0, 86); melodia(M, 'm', 'fagote', 8, ['la3:4', 'sol3:4', 'sib3:4', 'la3:4', 'sib3:4', 'la3:4', 'sib3:4', 'la3:2 sol3:2'], 0, 70); melodia(M, 'm', 'clarinete', 16, A2); melodia(M, 'm', 'harpa', 16, A2, 12, 50)
for i, h in enumerate(HM):
    b, *v = AC[h]; t = i*4; q = b-5 if b-5 >= 33 else b+7
    M.n_('m', 'tuba', t, b, .8, 98); M.n_('m', 'tuba', t+2, q, .7, 84)
    if i % 8 == 7: M.n_('m', 'tuba', t+3, b+2 if i < 23 else 40, .6, 80)
    for k in (1, 3): [M.n_('m', 'harmonio', t+k, a, .55, 84) for a in v]
    if 8 <= i < 16: [M.n_('m', 'harmonio', t, a-12, 3.9, 58) for a in v[1:]]
    for k in range(4): M.som('m', 'relogio_a' if k % 2 == 0 else 'relogio_b', t+k)
    M.n_('m', 'bateria', t, BUMBO, .3, 72); M.n_('m', 'bateria', t+2, TOM, .3, 44)
    if i % 4 == 3: M.som('m', 'mq_carimbo', t+2.5)
    if i % 4 == 1:
        for k, d in enumerate((2.5, 2.75, 3, 3.25, 3.5)): M.som('m', 'mq_tecla_' + 'abcab'[k], t+d)
        M.som('m', 'mq_campainha', t+3.75)
M.som('m', 'papel', 31.5); M.som('m', 'papel', 63.5)

# ---------------------------------------------------------------- partida: 100 bpm, 32 compassos, 76,8 s, três camadas do mesmo tamanho
P = Peca('partida-musica', 100, 32)
HP = 'Dm Dm Gm Dm Bb Gm A7 A7  Dm F Gm Dm Bb Em7b5 A7 Dm  Gm Gm Dm Dm C7 F Em7b5 A7  Dm Bb Gm A7 Dm Gm A7 A7'.split()
c1, c2, c3 = '1-expediente', '2-acumulo', '3-pane'
for i, h in enumerate(HP):
    b, *v = AC[h]; t = i*4; q = b-5 if b-5 >= 33 else b+7
    # 1: baixo de ponta de pé, harmônio segurando e o relógio
    P.n_(c1, 'tuba', t, b, .45, 92); P.n_(c1, 'tuba', t+1.5, b, .3, 58); P.n_(c1, 'tuba', t+2, q, .45, 80)
    if i % 4 == 3: P.n_(c1, 'tuba', t+3, q+1, .4, 72); P.n_(c1, 'tuba', t+3.5, q+2, .3, 66)
    if i % 2 == 0:
        mesmo = HP[i+1] == h; [P.n_(c1, 'harmonio', t, a, 7.8 if mesmo else 3.9, 62) for a in v]
        if not mesmo: [P.n_(c1, 'harmonio', t+4, a, 3.9, 60) for a in AC[HP[i+1]][1:]]
    for k in range(4): P.som(c1, 'relogio_a' if k % 2 == 0 else 'relogio_b', t+k)
    # 2: datilografia, fagote teimoso e vassourinha
    des = ((0, .5, .75, 1.25, 1.5, 2, 2.25, 2.5, 3), (0, .25, .75, 1, 1.75, 2, 2.75, 3, 3.25, 3.5))[i % 2]
    for k, d in enumerate(des): P.som(c2, 'mq_tecla_' + 'abcbacabca'[(k+i) % 10], t+d)
    if i % 4 == 3: P.som(c2, 'mq_campainha', t+3.75)
    if i % 8 == 7: P.som(c2, 'mq_carimbo', t+3.5)
    for k, a in enumerate((b+12, v[1]-12, v[0]-12, v[1]-12, v[2]-12, v[1]-12, v[0]-12, v[1]-12)): P.n_(c2, 'fagote', t+k*.5, a, .3, 84 if k % 4 == 0 else 62)
    for k in (1, 3): P.n_(c2, 'bateria', t+k, CAIXA, .2, 48)
    for k in range(8): P.n_(c2, 'bateria', t+k*.5, CHIMBAL, .1, 44 if k % 2 else 30)
    # 3: metais solenes demais, galope e um agudo que não sossega
    for d, dur in ((0, .35), (.75, .2), (1, .7)) if i % 2 == 0 else ((0, .35), (1.5, .3), (2, .35), (3, .7)): [P.n_(c3, 'metais', t+d, a, dur, 92) for a in v]
    for k in range(4): P.n_(c3, 'bateria', t+k, BUMBO, .2, 88 if k % 2 == 0 else 66); P.n_(c3, 'bateria', t+k+.5, TOM, .15, 54); P.n_(c3, 'bateria', t+k+.75, TOM, .15, 66)
    for k in range(4): P.n_(c3, 'tuba', t+k+.5, b+12 if b < 40 else b, .22, 74); P.n_(c3, 'tuba', t+k+.75, b+12 if b < 40 else b, .22, 82)
    for k in range(8): P.n_(c3, 'aflito', t+k*.5, v[2]+12 + (1 if k in (2, 3) and i % 4 != 3 else 0), .3, 70)
    if i % 8 == 7: [P.n_(c3, 'bateria', t+2+k*.125, CAIXA, .1, 34+3*k) for k in range(16)]
melodia(P, c1, 'clarinete', 8, A1[:2] + ['sol4:1.5 sib4:.5 la4:1 sol4:1', 'fa4:2.5 -:1.5', '-:4', '-:4', '-:4', '-:4'], 0, 74)          # o tema só aparece de vez em quando
melodia(P, c1, 'harpa', 16, ['-:2 sib4:.5 re5:.5 sol5:1', '-:4', '-:2 la4:.5 re5:.5 fa5:1', '-:4', '-:2 sol4:.5 sib4:.5 mi5:1', '-:4', '-:2 sib4:.5 re5:.5 sol5:1', '-:2 mi5:.5 dos5:.5 la4:1'], 0, 74)
melodia(P, c3, 'metais', 24, ['re4:1.5 fa4:.5 mi4:1 re4:1', 'sib4:2 la4:1 fa4:1', 'sol4:1.5 sib4:.5 la4:1 sol4:1', 'mi4:4', 're4:1.5 fa4:.5 mi4:1 re4:1', 'sib4:1 la4:1 sol4:2', 'la4:2 sols4:.5 sol4:1.5', 'mi4:3 -:1'], 0, 112)

# ---------------------------------------------------------------- fim: expediente encerrado, 75 bpm, 12 compassos, 38,4 s, em fá maior
F = Peca('fim', 75, 12); HF = 'Fa Dms Bbs C Fa A7 Dms Bbs Gm C7 Fa C7'.split()
melodia(F, 'f', 'harpa', 0, ['fa4:1.5 la4:.5 sol4:1 fa4:1', 'do5:2 si4:.5 sib4:1.5', 'sib4:1 la4:1 fa4:2', 'sol4:3 -:1', 'fa4:1.5 la4:.5 sol4:1 fa4:1', 'dos5:2 mi5:2', 're5:1.5 do5:.5 la4:2', 'sib4:1 re5:1 fa5:2', 're5:1 sib4:1 sol4:2', 'mi4:1 sol4:1 do5:2', 'la4:3 -:1', '-:2 sib4:1 sol4:1'], 0, 84)
melodia(F, 'f', 'clarinete', 4, ['la3:4', 'la3:4', 'fa4:4', 're4:4', '-:4', '-:4', 'do4:4', '-:4'], 0, 56)
for i, h in enumerate(HF):
    b, *v = AC[h]; t = i*4; F.n_('f', 'tuba', t, b, 1.6, 80); F.n_('f', 'tuba', t+2, b+7 if b < 41 else b-5, 1.2, 60)
    [F.n_('f', 'harmonio', t, a, 3.85, 60) for a in v]
    for k in (0, 2): F.som('f', 'relogio_a' if k == 0 else 'relogio_b', t+k)
F.som('f', 'mq_carimbo', 42); F.som('f', 'papel', 14)

if __name__ == '__main__':
    os.makedirs(SES, exist_ok=True); info = {}
    for p, cams, sala_, alvo, nomes in ((M, ['m'], 16, -21, ['musica_menu']), (F, ['f'], 22, -23, ['musica_fim']), (P, [c1, c2, c3], 14, -20.5, ['musica_partida_1_expediente', 'musica_partida_2_acumulo', 'musica_partida_3_pane'])):
        xs = [p.toca([c], sala_) for c in cams]; tudo = sum(xs)
        if len(cams) > 1: dif = p.toca(cams, sala_) - tudo; print(f'{p.nome}: juntas menos a soma das camadas = {db(abs(dif).max()):.1f} dB (pico)')
        g = lin(alvo-volume(tudo, True)); print(f'{p.nome}: pico antes de segurar {pico(tudo*g):.1f} dB')
        c = abs(tudo*g).max(0)                                                 # segura o pico da soma e usa o mesmo ganho em cada camada
        gan = segura(c, laco=True)/np.maximum(c, 1e-9); gan[c < 1e-6] = 1
        for n, x in zip(nomes, xs): x = x*g*gan; ogg(n, x, 5); info[n] = dict(familia='musica', laco=True)
        p.salva(cams, sala_)
    json.dump(info, open(RASC + 'musica.json', 'w'))
