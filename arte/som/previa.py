#!/usr/bin/env python3
"""previa-dos-sons.mp4: toca cada som com o nome na tela, no volume sugerido em sons.json. O som vem dos OGG prontos."""
from nucleo import *
import confere
SONS = {s['nome']: s for s in json.load(open(AQUI + '/sons.json'))['sons']}; GERAL = lin(3); TOTAL = 121
ouve = lambda n: (lambda x: np.stack([x, x]) if x.ndim == 1 else x)(le(SAI + n))
pedacos, cartas, agora = [], [], .5
def carta(titulo, sub, grupo, dura): cartas.append((agora, agora+dura, titulo, sub, grupo))
def bate(at, x, g): pedacos.append((at, x, g))
def toque(base, titulo, grupo, passo=None, folga=.22):
    """variações em seguida; passo = tempo entre elas"""
    global agora
    s = SONS[base]; t = 0; fim = 0
    for a in s['arquivos']:
        x = ouve(a); bate(agora+t, x, s['volume']); d = x.shape[1]/SR; fim = t+d; t += passo or d+.08
    n = len(s['arquivos']); carta(titulo, s['uso'] + (f' · {n} variações' if n > 1 else ''), grupo, max(fim, .55)+folga); agora += max(fim, .55)+folga
def recorte(x, seg, antes):
    """trecho que passa pela emenda: começa `antes` segundos antes do fim do laço"""
    n = x.shape[1]; y = x[:, (np.arange(int(seg*SR)) + n-int(antes*SR)) % n].copy(); k = int(.12*SR); y[:, :k] *= np.linspace(0, 1, k); y[:, -k:] *= np.linspace(1, 0, k); return y
def laco(base, titulo, grupo, seg, antes, vol=None, sub=None):
    global agora
    s = SONS[base]; bate(agora, recorte(ouve(s['arquivos'][0]), seg, antes), vol or s['volume']); carta(titulo, sub or s['uso'] + ' · em laço', grupo, seg+.15); agora += seg+.15
g = 'PARTIDA'
toque('pegar', 'Pegar', g, .3); toque('soltar', 'Soltar com calma', g, .33); toque('arremessar', 'Arremessar', g, .42); toque('quicar', 'Quicar', g, .36); toque('acertar', 'Acertar', g, .6); toque('errar', 'Errar', g, .55); toque('tecla', 'Tecla do e-mail', g, .13); toque('figurinha', 'Figurinhas', g, .16)
toque('aviso', 'Aviso', g, .75); toque('caos_resolvido', 'Caos resolvido', g, .8); toque('peca_encaixa', 'Peça encaixando', g); toque('alarme_1', 'Alarme, nível 1', g); laco('alarme_2', 'Alarme, nível 2', g, 3.2, 1.6); laco('fogo', 'Fogo', g, 2.6, 1.3); laco('ventoinha', 'Ventoinha', g, 2.2, 1.1, .8)
toque('puxao_comeca', 'Puxão do chefe: começa', g, folga=0); laco('puxao_laco', 'Puxão do chefe: puxando', g, 2.6, 1); toque('deja_vu', 'Déjà vu', g); toque('icone_cai', 'Ícone caindo', g, .8)
for s, n in (('uaindows', 'Uaindows'), ('queijintosh', 'Queijintosh'), ('trenux', 'Trenux')):
    g = 'ATUALIZAÇÃO DO SISTEMA'; toque(s+'_inicio', n + ': começa', g, folga=0); laco(s+'_andamento', n + ': andando', g, 2.2, 1); toque(s+'_recusada', n + ': senha recusada', g, .8, 0); toque(s+'_aceita', n + ': senha aceita', g, folga=.05)
g = 'INTERFACE'; toque('ui_passar', 'Passar por cima', g, .16); toque('ui_clicar', 'Clicar', g, .25); toque('ui_voltar', 'Voltar', g); toque('ui_erro', 'Erro', g)
for r, n in (('comum', 'comum'), ('incomum', 'incomum'), ('rara', 'rara'), ('muito_rara', 'muito rara')): toque('conquista_'+r, 'Conquista ' + n, g, folga=0)
toque('moldura_nova', 'Moldura nova', g, folga=0)
g = 'MÚSICA'; ALTO = 'Mais alta aqui do que no jogo'
laco('musica_menu', 'Menu', g, 8, 2.667, .9, ALTO)
cam = [ouve(f'musica_partida_{k}.ogg') for k in ('1_expediente', '2_acumulo', '3_pane')]; COMP = 2.4; ini = 24*COMP                                  # as três juntas, entrando uma a uma
for k, (tit, c) in enumerate((('Partida: expediente', 2), ('Partida: + acúmulo', 2), ('Partida: + pane', 3))):
    a, b = int(ini*SR), int((ini+c*COMP)*SR); x = sum(cam[:k+1])[:, a:b].copy(); f = 480; x[:, :f] *= np.linspace(0, 1, f); x[:, -f:] *= np.linspace(1, 0, f); bate(agora, x, .9); carta(tit, ('Sempre toca', 'Entra com o travamento médio', 'Entra com o travamento alto')[k], g, c*COMP); agora += c*COMP; ini += c*COMP
agora += .2; laco('musica_fim', 'Tela de fim', g, 6.4, 0, .9, ALTO)
# tudo junto, no volume do jogo
D = 7.2; bate(agora, sum(cam)[:, int(16*COMP*SR):int((16*COMP+D)*SR)], .5); bate(agora, recorte(ouve('fogo.ogg'), D, 0), SONS['fogo']['volume']); bate(agora+3.5, recorte(ouve('alarme_2.ogg'), 3.2, 0), SONS['alarme_2']['volume'])
r = np.random.default_rng(3)
for q in range(26): bate(agora+.2+q*.155+r.uniform(0, .05), ouve(f'tecla_{r.integers(1, 9)}.ogg'), SONS['tecla']['volume'])
for d, n in ((.9, 'pegar_1'), (1.7, 'arremessar_1'), (1.95, 'acertar_1'), (3., 'aviso_1'), (4.4, 'pegar_2'), (5.1, 'arremessar_3'), (5.4, 'quicar_2'), (6.2, 'caos_resolvido_1')): bate(agora+d, ouve(n + '.ogg'), SONS[n[:-2]]['volume'])
carta('Tudo junto', 'No volume do jogo: serve para julgar o equilíbrio', 'PARTIDA', D); agora += D
toque('hora_18h', '18h', 'PARTIDA', folga=0); laco('feriado_ambiente', 'Silêncio do feriado', 'PARTIDA', 4.5, 2, sub='Só a sala vazia, sem música. É baixo de propósito')
fim = agora+.4; print(f'{fim:.1f} s, {len(cartas)} cartas'); assert fim <= 120, 'passou de 2 minutos'
y = np.zeros((2, int(fim*SR)))
for at, x, v in pedacos: o = int(at*SR); x = x[:, :y.shape[1]-o]; y[:, o:o+x.shape[1]] += x*v*GERAL
y = segura(y, lin(-4.5)); grava_wav(RASC + 'previa.wav', y)
h = lambda s: f'{int(s//3600)}:{int(s%3600//60):02d}:{s%60:05.2f}'; cor = lambda x: f'&H00{x[4:6]}{x[2:4]}{x[0:2]}'
est = lambda n, t, c, al, mv, b=1: f'Style: {n},IBM Plex Sans Condensed,{t},{cor(c)},{cor(c)},{cor(c)},{cor(c)},{-b},0,0,0,100,100,0,0,1,0,0,{al},90,90,{mv},1'
L = ['[Script Info]', 'ScriptType: v4.00+', 'PlayResX: 1280', 'PlayResY: 720', '', '[V4+ Styles]', 'Format: Name,Fontname,Fontsize,PrimaryColour,SecondaryColour,OutlineColour,BackColour,Bold,Italic,Underline,StrikeOut,ScaleX,ScaleY,Spacing,Angle,BorderStyle,Outline,Shadow,Alignment,MarginL,MarginR,MarginV,Encoding',
     est('Grupo', 34, '385960', 7, 60), est('Nome', 96, '2a1726', 7, 180), est('Uso', 40, '5e5a66', 7, 310, 0), est('Conta', 34, '5e5a66', 9, 60, 0), '', '[Events]', 'Format: Layer,Start,End,Style,Name,MarginL,MarginR,MarginV,Effect,Text']
for i, (a, b, t, u, gr) in enumerate(cartas):
    for st, tx in (('Grupo', gr), ('Nome', t), ('Uso', u), ('Conta', f'{i+1} de {len(cartas)}')): L.append(f'Dialogue: 0,{h(a)},{h(b)},{st},,0,0,0,,{tx}')
open(RASC + 'previa.ass', 'w').write('\n'.join(L) + '\n')
fc = f"[0:a]asplit[a][b];[b]showwaves=s=1100x170:mode=cline:draw=full:rate=24:colors=0x8f5632:scale=sqrt[w];[1:v]drawbox=x=0:y=0:w=1280:h=16:color=0xffc928:t=fill[f];[f][w]overlay=90:480[v0];[v0]ass={RASC}previa.ass,format=yuv420p[v]"
subprocess.run(['ffmpeg', '-v', 'error', '-y', '-i', RASC + 'previa.wav', '-f', 'lavfi', '-i', f'color=0xfff6e0:s=1280x720:r=24:d={fim}', '-filter_complex_threads', '2', '-filter_complex', fc, '-map', '[v]', '-map', '[a]', '-threads', '2', '-c:v', 'libx264', '-crf', '27', '-preset', 'medium', '-c:a', 'aac', '-b:a', '192k', '-ar', str(SR), '-shortest', '-movflags', '+faststart', AQUI + '/previa-dos-sons.mp4'], check=True)
json.dump(cartas, open(RASC + 'cartas.json', 'w'), ensure_ascii=False)
