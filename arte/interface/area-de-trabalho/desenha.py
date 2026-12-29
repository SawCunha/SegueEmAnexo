#!/usr/bin/env python3
"""Peças novas da área de trabalho: escreve svg/<folha>.svg e pecas.json, no mesmo formato de ../pecas/.
Medidas em px de 1920x1080. Usa as funções e os desenhos de ../pecas/desenha.py, sem mudar nada lá."""
import importlib.util, json, os, sys
sys.dont_write_bytecode = True
AQUI = os.path.dirname(os.path.abspath(__file__))
def modulo(nome, arq):
    e = importlib.util.spec_from_file_location(nome, arq); m = importlib.util.module_from_spec(e); e.loader.exec_module(m); return m
V = modulo('pecas_velhas', os.path.dirname(AQUI) + '/pecas/desenha.py')
VELHAS = {n: d for f in V.folhas.values() for n, d in f.items()}
V.folhas = {}                                            # daqui em diante, V.peca grava só as novas
r, p, c, g, topo, cantos, cor, peca = V.r, V.p, V.c, V.g, V.topo, V.cantos, V.cor, V.peca
W, H = 130, 160

# ---------------------------------------------------------------- janelas: título ativo e inativo
def par(nome, ativa, inativa, raio, fatias, area, **k):
    V.janela('janelas_novas', nome + '_ativa', W, H, ativa, raio, fatias, area, .45, (0,), **k)
    V.janela('janelas_novas', nome + '_inativa', W, H, inativa, raio, fatias, area, .22, (0,), **k)
def email(t): return r(0, 0, W, H, 26, '@papel', '@linha') + p(topo(0, 0, W, 62, 26), t, '@linha')
par('janela_email', email('@azulc'), email('@cinzac'), 26, (34, 66, 34, 34), (6, 64, 6, 6), barra=62)
def chat(t): return r(0, 0, W, H, 0, '@branco') + r(2, H - 36, W - 4, 34, 0, '@cinzac') + r(0, 0, W, 54, 0, t, '@linha') + r(0, 0, W, H, 0, 'none', '@linha')
par('janela_chat', chat('@azul'), chat('@cinzac'), 0, (30, 60, 30, 40), (2, 56, 2, 38), barra=54, rodape=34)
def camera(t): return r(0, 0, W, H, 8, '@cinza', '@linha') + p('M5 4 H125', s='@cinzac', sw=3) + r(6, 7, W - 12, 38, 0, t) + r(6, 46, W - 12, H - 52, 0, '@noite', '@linha')
par('janela_camera', camera('@noite'), camera('@cinzac'), 8, (30, 52, 30, 30), (8, 48, 8, 8), barra=46)
def terminal(t): return r(0, 0, W, H, 0, '@linha', '@cinzae') + r(2, 2, W - 4, 42, 0, t) + p(f'M2 45 H{W-2}', s='@parede' if t == '@verdee' else '@cinza', sw=2)
par('janela_terminal', terminal('@verdee'), terminal('@cinzae'), 0, (12, 50, 12, 12), (18, 54, 18, 14), barra=44)

# ---------------------------------------------------------------- botões de janela
S = {'minimizar': 'M-9 5 H9', 'maximizar': 'M-8 -8 H8 V8 H-8 Z', 'restaurar': 'M-9 -3 H4 V9 H-9 Z M-4 -4 V-9 H9 V4 H5', 'fechar': 'M-8 -8 L8 8 M8 -8 L-8 8'}
def estados(nome, w, h, fundo, tinta, sobre, desenho, forma, sw=4, off=('@cinzac', '@cinzae', '@cinza')):
    """forma(cx, cy, cor de fundo, espessura da borda). apagado = botão em janela inativa: continua valendo."""
    for e in 'normal sobre apertado foco indisponivel apagado'.split():
        cx, cy = w / 2, h / 2; t = {'normal': tinta, 'foco': tinta, 'sobre': '@linha', 'apertado': '@papel'}.get(e, off[1] if e == 'apagado' else off[2])
        s = forma(cx, cy, {'normal': fundo, 'foco': fundo, 'sobre': sobre, 'apertado': '@linha', 'indisponivel': off[0], 'apagado': off[0]}[e], e)
        s += g(f'translate({cx:g} {cy + 2 * (e == "apertado"):g})' + (' scale(1.18)' if e == 'sobre' else ''), p(desenho, s=t, sw=sw))
        peca('botoes_de_janela', f'{nome}_{e}', w, h, s + (cantos(5, 5, w - 10, h - 10, 10) if e == 'foco' else ''))
def bola(x, y, f, e): return c(x, y, 16 if e == 'sobre' else 14, f, '@linha' if e != 'indisponivel' and e != 'apagado' else '@cinzae', 3)
def quadro(w, h, a=0):
    return lambda x, y, f, e: r(x - w / 2 + 1.5, y - h / 2 + 1.5, w - 3, h - 3, a, f, '@linha' if e not in ('indisponivel', 'apagado') else '@cinza', 3)
def colchete(x, y, f, e):
    t = {'@verdee': '@parede'}.get(f, '@linha' if e == 'sobre' else '@papel' if e == 'apertado' else '@cinzac' if e == 'apagado' else '@cinza')
    return r(x - 23, y - 19, 46, 38, 0, f) + p(f'M{x-14} {y-13} H{x-20} V{y+13} H{x-14} M{x+14} {y-13} H{x+20} V{y+13} H{x+14}', s=t, sw=3)
for n, f in (('fechar', '@magenta'), ('minimizar', '@azul'), ('maximizar', '@verdee'), ('restaurar', '@verdee')):
    estados('bt_email_' + n, 40, 44, f, '@branco', '@papel', S[n], bola, 3.5)
for n in S:
    estados('bt_chat_' + n, 54, 54, '@vinho' if n == 'fechar' else '@azul', '@papel', '@clara' if n == 'fechar' else '@azulc', S[n], quadro(54, 54))
    estados('bt_camera_' + n, 44, 44, '@cinzac', '@linha', '@branco', S[n], quadro(36, 32, 4))
    estados('bt_terminal_' + n, 48, 42, '@verdee', '@papel', '@parede', S[n], colchete, off=('@cinzae', '@cinzac', '@cinza'))

# ---------------------------------------------------------------- mudar de tamanho: o cursor é sempre a seta, quem avisa é a borda
for e, f in (('sobre', '@amarelo'), ('apertado', '@laranja')):
    peca('mudar_tamanho', 'puxar_deitado_' + e, 48, 14, r(0, 1.5, 48, 11, 0, f) + r(0, 0, 48, 3, 0, '@linha') + r(0, 11, 48, 3, 0, '@linha'), fatias=(8, 6, 8, 6))
    peca('mudar_tamanho', 'puxar_em_pe_' + e, 14, 48, r(1.5, 0, 11, 48, 0, f) + r(0, 0, 3, 48, 0, '@linha') + r(11, 0, 3, 48, 0, '@linha'), fatias=(6, 8, 6, 8))
    d = 'M40 10 V40 H10'
    peca('mudar_tamanho', 'puxar_canto_' + e, 50, 50, p(d, s='@linha', sw=17) + p(d, s=f, sw=10), pivo=(40, 40))
peca('mudar_tamanho', 'alca_do_canto', 26, 26, p('M22 6 L6 22 M22 14 L14 22', s='@cinzae', sw=3.5), pivo=(24, 24))

# ---------------------------------------------------------------- barra de baixo
B = 'barra_nova'
peca(B, 'barra_unica', 32, 100, r(0, 0, 32, 100, 0, '@linha') + r(0, 0, 32, 3, 0, '@cinzae'), fatias=(4, 8, 4, 8))
peca(B, 'bandeja_dos_objetos', 60, 60, r(1.5, 1.5, 57, 57, 14, '@carpetes', '@carpete', 3), fatias=(18, 18, 18, 18), area=(6, 0, 6, 0))
peca(B, 'divisoria_da_barra', 4, 60, r(0, 0, 4, 60, 2, '@cinzae'))
def tarefa(nome, fundo, borda, sinal, tinta, sobre, sw=3):
    for e in 'normal sobre apertado foco'.split() + ['indisponivel'] * (nome == 'minimizada'):
        w, h, X = 50, 76, 8
        f, b, t, z = (fundo, borda, tinta, sw)
        if e == 'sobre': f, b, t, z = sobre, '@papel', '@linha' if sobre not in ('@cinzae', '@vinho') else '@papel', 5
        if e == 'apertado': f, b, t, z = '@linha', '@amarelo', '@papel', 4
        if e == 'indisponivel': f, b, t, z = '@linha', '@cinzae', '@cinza', 2
        s = r(X, X, w, h, 10, f, b, z)
        if sinal and e != 'indisponivel': s += r(X + 12, X + h - 11, w - 24, 6, 0, sinal if e != 'apertado' else '@papel')
        if e == 'foco': s += cantos(5, 5, w + 6, h + 6, 14)
        peca(B, f'tarefa_{nome}_{e}' if e != 'indisponivel' else 'tarefa_indisponivel', w + 16, h + 16, s, fatias=(24, 24, 24, 24), area=(X + 8, X + 6, X + 8, X + 12), folga=(X, X, X, X), texto=t[1:])
tarefa('ativa', '@papel', '@papel', '@azul', '@linha', '@branco')
tarefa('aberta', '@noite', '@cinza', '@cinza', '@papel', '@cinzae')
tarefa('minimizada', '@linha', '@cinzae', None, '@cinzac', '@cinzae', 2)
tarefa('caos', '@perigo', '@papel', None, '@papel', '@clara')
# triângulo com a quantidade: igual na barra inteira. O número é texto, à direita do triângulo
peca(B, 'selo_do_caos', 64, 34, r(2, 2, 60, 30, 15, '@perigo', '@papel', 3) + p('M18 8 L28 26 H8 Z', '@amarelo', '@linha', 3) + p('M18 14 V19', s='@linha', sw=3.4) + c(18, 23, 1.8, '@linha'),
     fatias=(34, 0, 18, 0), area=(32, 4, 12, 4), texto='papel')
CW, CH = 28, 100
for e in 'normal sobre apertado foco ligado'.split():
    f, t = {'normal': ('@noite', '@cinzac'), 'foco': ('@noite', '@cinzac'), 'sobre': ('@parede', '@linha'), 'apertado': ('@linha', '@papel'), 'ligado': ('@papel', '@linha')}[e]
    s = r(0, 0, CW, CH, 0, f) + r(0, 0, 3, CH, 0, '@cinzae')
    s += r(8, 32, 14, 11, 1, 'none', t, 3) + (p('M15 50 V62 M10 58 L15 64 L20 58 M8 71 H22', s=t, sw=3) if e != 'ligado' else p('M15 64 V52 M10 56 L15 50 L20 56 M8 71 H22', s=t, sw=3))
    peca(B, 'mostrar_area_' + e, CW, CH, s + (cantos(5, 6, CW - 10, CH - 12, 8) if e == 'foco' else ''))
def menor(nome, e): d = VELHAS[nome]; w, h = round(d['w'] * e), round(d['h'] * e); peca(B, nome + '_menor', w, h, g(f'scale({e})', d['svg']))
for n in 'frio normal quente'.split(): menor('termometro_' + n, .74)
for n in 'cheia meia baixa critica derramada carregando'.split(): menor('bateria_' + n, .74)

# ---------------------------------------------------------------- miniaturas dos botões de janela, 44x44
E4 = f'stroke="@linha" stroke-width="3.5" {V.J}'
MINI = {
 'email': f'<g {E4}><rect x="-19" y="-13" width="38" height="27" rx="4" fill="@azulc"/><path d="M-18 -11 L0 4 L18 -11" fill="@papel"/></g>',
 'chat': f'<g {E4}><path d="M-18 -15 H18 V9 H-2 L-11 18 V9 H-18 Z" fill="@azul"/><path d="M-10 -6 H10 M-10 1 H4" stroke="@papel"/></g>',
 'camera': f'<g {E4}><path d="M-19 -12 H8 V12 H-19 Z" fill="@cinzac"/><path d="M8 -3 L19 -11 V11 L8 3 Z" fill="@cinza"/><circle cx="-6" cy="0" r="6" fill="@noite"/></g>',
 'terminal': f'<g {E4}><rect x="-19" y="-15" width="38" height="30" fill="@verdee"/><path d="M-12 -7 L-5 0 L-12 7 M0 8 H11" fill="none" stroke="@papel"/></g>',
 'janela': f'<g {E4}><rect x="-19" y="-15" width="38" height="30" rx="4" fill="@papel"/><path d="M-19 -5 V-11 Q-19 -15 -15 -15 H15 Q19 -15 19 -11 V-5 Z" fill="@cinza"/></g>',
 'lixeira': f'<g {E4}><path d="M-13 -9 H13 L10 18 H-10 Z" fill="@cinzac"/><path d="M-17 -10 H17 M-5 -10 V-16 H5 V-10 M-4 -2 V11 M4 -2 V11" fill="none"/></g>',
 'fila': f'<g {E4}><path d="M-12 -4 V-17 H12 V-4" fill="@branco"/><rect x="-19" y="-5" width="38" height="17" rx="3" fill="@creme"/><path d="M-11 6 H11 V18 H-11 Z" fill="@papel"/></g>'}
for n, s in MINI.items(): peca(B, 'mini_' + n, 44, 44, g('translate(22 22)', s))
for n, e in (('calculadora', .5), ('player', .48), ('previsao', .48)): peca(B, 'mini_' + n, 44, 44, g(f'translate(22 22) scale({e})', cor(V.desenhos[n][0])))

# ---------------------------------------------------------------- objetos da barra: os mesmos desenhos, maiores, sem ampulheta
def halo(s):                                             # contorno claro: "vai cair aqui"
    return ''.join(g(f'translate({5*V.math.cos(a*V.math.pi/8):.2f} {5*V.math.sin(a*V.math.pi/8):.2f})', V.chapa(s, '@amarelo')) for a in range(16)) + s
for n in 'gravador planilha_2 teclado impressora estreito ze'.split():
    e = {'gravador': 1.06, 'planilha_2': 1.0, 'teclado': .84, 'estreito': .84, 'ze': .92}.get(n, 1)
    for k in ('normal', 'chamas'):
        peca('objetos', f'objeto_{n}_{k}', 176, 176, g(f'translate({88-80*e:g} {88-80*e:g}) scale({e})', cor(VELHAS[f'{n}_{k}']['svg'])))
    s = g(f'translate(88 88) scale({e})', cor(V.desenhos[n][0])); a, b = (72, 58) if n == 'impressora' else (46, 46)
    peca('objetos', f'objeto_{n}_sobre', 176, 176, halo(s)); peca('objetos', f'objeto_{n}_foco', 176, 176, s + cantos(88 - a, 88 - b, 2 * a, 2 * b, 18))

# ---------------------------------------------------------------- recado do canto
def recado(nome, faixa, fundo='@papel', borda='@linha', sw=4, foco=0):
    s = r(16, 18, W, 96, 10, '@linha', extra='fill-opacity=".45"') + g('translate(10 10)', r(0, 0, W, 96, 10, fundo, borda, sw) + p('M2 10 Q2 2 10 2 H16 V94 H10 Q2 94 2 86 Z', faixa) + p('M16 2 V94', s='@linha', sw=3))
    peca('recados', nome, W + 26, 96 + 26, s + (cantos(5, 5, W + 10, 106) if foco else ''), fatias=(42, 34, 42, 42), area=(44, 18, 74, 20), folga=(10, 10, 16, 16), texto='linha')
recado('recado_normal', '@azul'); recado('recado_sobre', '@azul', '@branco', sw=7); recado('recado_apertado', '@azul', '@creme', sw=7); recado('recado_foco', '@azul', foco=1)
recado('recado_conquista', '@roxo')

# ---------------------------------------------------------------- brilho: a peça e o buraco dela, sempre iguais
G = 26                                                   # quanto o brilho passa da borda
def brilho(w, h, a, miolo):
    s = ''.join(r(G - d, G - d, w + 2 * d, h + 2 * d, a + d, 'none', '@amarelo', z, f'stroke-opacity="{o}"') for d, z, o in ((19, 12, .28), (12, 10, .55)))
    return s + r(G - 5, G - 5, w + 10, h + 10, a + 5, 'none', '@linha', 15) + r(G - 5, G - 5, w + 10, h + 10, a + 5, 'none', '@amarelo', 9) + miolo
m = 14 + G
peca('brilhos', 'brilho_peca', 80 + 2 * G, 60 + 2 * G, brilho(80, 60, 8, ''), fatias=(m, m, m, m), folga=(G, G, G, G))
peca('brilhos', 'brilho_buraco', 80 + 2 * G, 60 + 2 * G, brilho(80, 60, 8, r(G, G, 80, 60, 8, '@amarelo', '@linha', 4)), fatias=(m, m, m, m), folga=(G, G, G, G))
peca('brilhos', 'peca_solta', 60, 60, r(2, 2, 56, 56, 6, '@papel', '@linha', 4), fatias=(12, 12, 12, 12), area=(10, 6, 14, 6))
peca('brilhos', 'seta_do_buraco', 44, 44, p('M22 5 V32 M10 22 L22 35 L34 22', s='@linha', sw=7), pivo=(22, 22))

NOVAS = {n: d for f in V.folhas.values() for n, d in f.items()}
def grava():
    os.makedirs(AQUI + '/svg', exist_ok=True); saida = {}; tam = {}
    for f, ps in V.folhas.items():
        pos, w, h = V.arruma(ps); assert max(w, h) <= 2048, (f, w, h)
        corpo = '\n'.join(f'<g id="{n}" transform="translate({x} {y})">{cor(ps[n]["svg"])}</g>' for n, (x, y) in pos.items())
        open(f'{AQUI}/svg/{f}.svg', 'w').write(f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {w} {h}" width="{w}" height="{h}"><title>Segue em Anexo, área de trabalho: {f}</title>\n{corpo}\n</svg>\n')
        tam[f] = dict(arquivo=f'png/{f}.png', origem=f'svg/{f}.svg', tamanho=[w, h])
        for n, d in ps.items():
            assert n not in saida and n not in VELHAS, n
            o = dict(folha=f, x=pos[n][0], y=pos[n][1], largura=d['w'], altura=d['h'], pivo=[round(v, 2) for v in d['pivo']])
            if d['fatias']: o['fatias'] = V.quatro(d['fatias']); assert d['fatias'][0] + d['fatias'][2] < d['w'] and d['fatias'][1] + d['fatias'][3] < d['h'], n
            if d['area']: o['area'] = V.quatro(d['area'])
            for k, v in d['mais'].items():
                if v is not None: o[k] = V.quatro(v) if k == 'folga' else v
            saida[n] = o
    L = ['{', ' "nota": "px de 1920x1080; x, y e pivo a partir do canto de cima, à esquerda. fatias = margens que não esticam; area = onde vai o conteúdo; folga = sombra, brilho e foco em volta. Mesmo formato de ../pecas/pecas.json.",',
         ' "folhas": ' + json.dumps(tam, ensure_ascii=False) + ',', ' "sequencias": {},', ' "pecas": {']
    L += [f'  "{n}": {json.dumps(o, ensure_ascii=False)}' + (',' if i < len(saida) - 1 else '') for i, (n, o) in enumerate(saida.items())] + [' }', '}']
    open(AQUI + '/pecas.json', 'w').write('\n'.join(L) + '\n'); print(len(saida), 'peças em', len(tam), 'folhas:', {f: v['tamanho'] for f, v in tam.items()})
if __name__ == '__main__': grava()
