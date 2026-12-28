#!/usr/bin/env python3
"""Traz de arte/ para o jogo o que a abertura e o menu usam. Só lê arte/. Rode de novo quando a arte mudar:
    python3 jogo/Ferramentas/copia_arte.py
Recorta a sobra transparente das peças dos avisos (inteiras, as quatro pessoas passariam de 300 MB na memória) e guarda a posição de cada uma."""
import json, math, os, random, shutil, struct, wave
from PIL import Image
RAIZ = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
ARTE = RAIZ + '/arte'; JOGO = RAIZ + '/jogo/Assets/SegueEmAnexo'; REC = JOGO + '/Resources'
AB = ARTE + '/abertura'
# Os mesmos números de arte/abertura/monta_avisos.py e desenha_avisos.py.
ESCALA = dict(cidinha=1.0, ze=1.5, minino=1.2, geraldao=1.1)
ORDEM = dict(cidinha='atras corpo cabeca olhos olhos_fechados oculos boca_0 boca_1 boca_2 boca_3',
             ze='corpo braco_seis braco tronco cabeca olhos olhos_fechados boca_0 boca_1 boca_2 boca_3 microfone',
             minino='corpo torrado cabeca olhos olhos_fechados boca_0 boca_1 boca_2 boca_3 fumaca',
             geraldao='corpo bracos cabeca olhos olhos_fechados sobrancelhas boca_0 boca_1 boca_2 boca_3 bigode')

def pasta(p): os.makedirs(p, exist_ok=True); return p

def recortar(origem, destino):
    """Devolve x, y (canto, a partir do centro da imagem), largura e altura. Medidas em múltiplos de 4, que a compressão pede."""
    im = Image.open(origem).convert('RGBA'); w, h = im.size
    x0, y0, x1, y1 = im.getchannel('A').getbbox()
    x0, y0, x1, y1 = max(0, x0 - 2), max(0, y0 - 2), x1 + 2, y1 + 2
    x1 += -(x1 - x0) % 4; y1 += -(y1 - y0) % 4
    quadro = Image.new('RGBA', (x1 - x0, y1 - y0)); quadro.paste(im.crop((x0, y0, min(x1, w), min(y1, h))), (0, 0))
    quadro.save(destino, optimize=True)
    return x0 - w / 2, y0 - h / 2, x1 - x0, y1 - y0

def avisos():
    dados = {}
    for quem, ordem in ORDEM.items():
        e = ESCALA[quem]; pecas = []; pasta(f'{REC}/Avisos/{quem}')
        for nome in ordem.split():
            x, y, w, h = recortar(f'{AB}/avisos/{quem}/{nome}.png', f'{REC}/Avisos/{quem}/{nome}.png')
            pecas.append(dict(nome=nome, x=round(x / e, 2), y=round(y / e, 2), largura=round(w / e, 2), altura=round(h / e, 2)))
        dados[quem] = dict(escala=e, pecas=pecas)
    json.dump(dados, open(f'{REC}/Avisos/pecas.json', 'w'), ensure_ascii=False, indent=1)
    for n in ('fundo', 'placa'): shutil.copyfile(f'{AB}/avisos/{n}.png', f'{REC}/Avisos/{n}.png')

def quadrado():
    """Parece um QR, mas não é: quadradão nos quatro cantos, sem as marcas de tempo e com um pão de queijo no miolo."""
    N = 25; P = 6; random.seed(18); m = [[random.random() < .5 for _ in range(N)] for _ in range(N)]
    for cx, cy in ((0, 0), (N - 7, 0), (0, N - 7), (N - 7, N - 7)):
        for y in range(-1, 8):
            for x in range(-1, 8):
                X, Y = cx + x, cy + y
                if 0 <= X < N and 0 <= Y < N:
                    d = max(abs(x - 3), abs(y - 3)); m[Y][X] = d in (3, 0, 1)
    for y in range(N):                                     # o pão: casca, miolo claro e três furinhos
        for x in range(N):
            r = math.hypot((x - 12) / 5.6, (y - 12.3) / 4.6)
            if r < 1.28: m[y][x] = False
            if .84 < r <= 1.06: m[y][x] = True
    for x, y in ((10, 11), (13, 10), (14, 13), (11, 14)): m[y][x] = True
    im = Image.new('RGB', (N + 2, N + 2), '#ffffff')
    for y in range(N):
        for x in range(N):
            if m[y][x]: im.putpixel((x + 1, y + 1), (0, 105, 186))
    im.resize(((N + 2) * P, (N + 2) * P), Image.NEAREST).crop((3, 3, (N + 2) * P - 3, (N + 2) * P - 3)).resize((312, 312), Image.NEAREST).save(JOGO + '/Jogo/Arte/quadrado.png')

def ventilador():
    """Sopro de computador velho: ruído abafado e um ronco leve. 4 s que emendam sem estalo."""
    TAXA = 24000; N = TAXA * 4; EMENDA = TAXA // 2; random.seed(7); a = b = 0.0; s = []
    for i in range(N + EMENDA):
        a += .06 * (random.uniform(-1, 1) - a); b += .25 * (a - b)
        t = i / TAXA; s.append(b * 1.5 + .035 * math.sin(2 * math.pi * 118 * t) + .018 * math.sin(2 * math.pi * 236 * t))
    for i in range(EMENDA):
        k = i / EMENDA; s[i] = s[i] * math.sqrt(k) + s[N + i] * math.sqrt(1 - k)
    s = s[:N]; topo = max(map(abs, s))
    with wave.open(REC + '/Sons/ventilador.wav', 'wb') as w:
        w.setnchannels(1); w.setsampwidth(2); w.setframerate(TAXA)
        w.writeframes(b''.join(struct.pack('<h', int(v / topo * 9000)) for v in s))

# Seletor do USS -> peça de arte/interface/pecas. A ordem importa: o foco vence o mouse em cima, e o aperto vence os dois.
# Desligado é uma classe, e não :disabled: a tela que fica atrás de uma janela também está em :disabled e ficaria toda cinza.
def estados(seletor, peca): return [(seletor + e, f'{peca}_{n}') for e, n in (('', 'normal'), (':hover', 'sobre'), (':focus', 'foco'), (':active', 'apertado'), ('.botao--desligado', 'indisponivel'))]
USOS = (estados('.botao', 'botao_neutro') + estados('.botao--principal', 'botao_principal') + estados('.botao--apagar', 'botao_apagar')
    + [('.janela', 'aviso_serio'), ('.janela-x', 'aviso_fechar_normal'), ('.janela-x:hover', 'aviso_fechar_sobre'), ('.janela-x:active', 'aviso_fechar_apertado'),
       ('.aba', 'aba_normal'), ('.aba:hover', 'aba_sobre'), ('.aba--ativa', 'aba_ativa'), ('.aba--ativa:hover', 'aba_ativa'),
       ('.deslizante-trilho', 'deslizante_trilho'), ('.deslizante-cheio', 'deslizante_cheio'), ('.deslizante-botao', 'deslizante_botao_normal'),
       ('.deslizante:hover .deslizante-botao', 'deslizante_botao_sobre'), ('.deslizante:focus .deslizante-botao', 'deslizante_botao_foco'),
       ('.chave-desenho', 'chave_desligado'), ('.chave--ligada .chave-desenho', 'chave_ligado'), ('.chave:focus .chave-desenho', 'chave_desligado_foco'), ('.chave--ligada:focus .chave-desenho', 'chave_ligado_foco'),
       ('.seletor-valor', 'lista_aberta'), ('.seta-esquerda', 'seta_esquerda_normal'), ('.seta-esquerda:hover', 'seta_esquerda_sobre'), ('.seta-esquerda:active', 'seta_esquerda_apertado'),
       ('.seta-direita', 'seta_direita_normal'), ('.seta-direita:hover', 'seta_direita_sobre'), ('.seta-direita:active', 'seta_direita_apertado'),
       ('.foco', 'foco'), ('.caixa', 'caixa_de_grupo'), ('.etiqueta-nova', 'etiqueta_nova'), ('.andamento', 'andamento_trilho'), ('.andamento-cheio', 'andamento_cheio'),
       ('.rolagem-trilho, .unity-scroller--vertical > .unity-scroller__slider .unity-base-slider__tracker', 'rolagem_trilho'), ('.unity-scroller--vertical > .unity-scroller__slider .unity-base-slider__dragger', 'rolagem_puxador'),
       ('.barra', 'barra_tarefas'), ('.medalha--secreta', 'medalha_secreta')]
    + [(f'.medalha--{r}{"" if g else "-apagada"}', f'medalha_{r}{"" if g else "_apagada"}') for r in ('comum', 'incomum', 'rara', 'muito_rara') for g in (True, False)])

def interface():
    """Corta as folhas em peças soltas e escreve o USS com as margens das fatias: posição e margem saem sempre do pecas.json."""
    O = ARTE + '/interface/pecas'; d = json.load(open(O + '/pecas.json')); folhas = {}; destino = JOGO + '/Jogo/Arte/Interface'
    pasta(destino)
    def corta(nome):
        p = d['pecas'][nome]; f = p['folha']
        if f not in folhas: folhas[f] = Image.open(f"{O}/{d['folhas'][f]['arquivo']}").convert('RGBA')
        return p, folhas[f].crop((p['x'], p['y'], p['x'] + p['largura'], p['y'] + p['altura']))
    uss = ['/* Gerado por jogo/Ferramentas/copia_arte.py, a partir de arte/interface/pecas/pecas.json. Não edite. */']
    for seletor, nome in USOS:
        p, im = corta(nome); im.save(f'{destino}/{nome}.png', optimize=True)
        regra = f'    background-image: url("Arte/Interface/{nome}.png");\n'
        if 'fatias' in p:
            m = p['fatias']; regra += ''.join(f'    -unity-slice-{u}: {m[k]};\n' for u, k in (('left', 'esquerda'), ('top', 'cima'), ('right', 'direita'), ('bottom', 'baixo'))) + '    -unity-slice-scale: 1px;\n'
        uss.append(f'{seletor} {{\n{regra}}}')
    open(JOGO + '/Jogo/Pecas.uss', 'w').write('\n\n'.join(uss) + '\n')
    p, im = corta('cursor_seta'); cx, cy = map(int, p['pivo'])           # 64x64: maior que isso, o Windows não aceita como cursor do sistema
    print('tinta do cursor', im.getbbox(), 'ponta', (cx, cy)); im.crop((cx - 6, cy - 6, cx + 58, cy + 58)).save(f'{REC}/Interface/cursor.png')

if __name__ == '__main__':
    for p in ('Abertura', 'Sons', 'Avisos', 'Partida', 'Interface'): pasta(f'{REC}/{p}')
    pasta(JOGO + '/Jogo/Arte')
    avisos(); quadrado(); ventilador(); interface()
    for n in ('tremos', 'logo'):
        shutil.copyfile(f'{AB}/para-unity/{n}.webm', f'{REC}/Abertura/{n}.webm')
        shutil.copyfile(f'{AB}/som/{n}.wav', f'{REC}/Sons/{n}.wav')
    shutil.copyfile(f'{AB}/som/plim.wav', f'{REC}/Sons/plim.wav')
    Image.open(f'{AB}/menu-fundo.png').convert('RGB').crop((0, 0, 1920, 1008)).save(JOGO + '/Jogo/Arte/papel-de-parede.png', optimize=True)
    shutil.copyfile(f'{AB}/logo.png', JOGO + '/Jogo/Arte/logo.png')
    recortar(f'{ARTE}/personagens/cadeira-7.png', f'{REC}/Partida/cadeira-7.png')
    print('pronto')
