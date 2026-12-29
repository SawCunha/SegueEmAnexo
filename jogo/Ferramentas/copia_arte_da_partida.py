#!/usr/bin/env python3
"""Traz de arte/interface/pecas/ as peças da área de trabalho. Só lê arte/. Rode de novo quando a arte mudar:
    python3 jogo/Ferramentas/copia_arte_da_partida.py [pasta arte]
As fixas viram classes em Jogo/Mesa/PecasDaMesa.uss. As que trocam durante a partida vão para Resources/Partida, com a lista em pecas.json; fogo e figurinhas, cada um numa folha só.
As figurinhas não existem em arte/: são montadas aqui, com os textos do final 1 e os retratos do chat. As peças dos caos dos finais 3, 4 e 6 vêm de arte_dos_caos.py."""
import json, os, sys, textwrap
from PIL import Image, ImageDraw, ImageFont
import arte_dos_caos as caos
AQUI = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ARTE = sys.argv[1] if len(sys.argv) > 1 else os.path.dirname(AQUI) + '/arte'
O = ARTE + '/interface/pecas'; D = json.load(open(O + '/pecas.json')); FOLHAS = {}
JOGO = AQUI + '/Assets/SegueEmAnexo'; MESA = JOGO + '/Jogo/Mesa'; REC = JOGO + '/Resources/Partida'

def corta(nome):
    p = D['pecas'][nome]; f = p['folha']
    if f not in FOLHAS: FOLHAS[f] = Image.open(f"{O}/{D['folhas'][f]['arquivo']}").convert('RGBA')
    return p, FOLHAS[f].crop((p['x'], p['y'], p['x'] + p['largura'], p['y'] + p['altura']))

# Classe do USS -> peça.
USOS = [('.moldura--email', 'janela_email'), ('.moldura--chat', 'janela_chat'), ('.moldura--camera', 'janela_camera'), ('.moldura--impressora', 'janela_impressora'),
        ('.moldura--caos', 'aviso_caos'), ('.moldura--serio', 'aviso_serio'), ('.moldura--conquista', 'aviso_conquista'), ('.triangulo', 'triangulo_aviso'),
        ('.balao', 'balao_fala'), ('.moldura--terminal', 'terminal'), ('.bolinhas', 'bolinhas_apagadas'), ('.campo-email', 'campo_email'), ('.linha-divisoria', 'linha_divisoria'),
        ('.queimada--curta', 'palavra_queimada_curta'), ('.queimada--media', 'palavra_queimada_media'), ('.queimada--longa', 'palavra_queimada_longa'), ('.peca-cartao', 'bolha_do_chefe'),
        ('.enviar', 'botao_email_indisponivel'), ('.aviso-botao', 'botao_neutro_normal'), ('.aviso-botao:hover', 'botao_neutro_sobre'), ('.mesa--apertada .aviso-botao:hover', 'botao_neutro_apertado'),
        ('.chat-enfeite--minimizar', 'chat_minimizar_normal'), ('.chat-enfeite--maximizar', 'chat_maximizar_normal'), ('.chat-enfeite--fechar', 'chat_fechar_normal'),
        ('.alvo-foco', 'foco'), ('.menu-do-tremos', 'barra_menu'), ('.doca', 'doca'), ('.barra-da-partida', 'barra_tarefas'), ('.comecar', 'comecar_enfeite'), ('.trenzinho', 'trenzinho'),
        ('.trilho', 'travamento_trilho'), ('.cheio', 'travamento_cheio_normal'), ('.cheio--alto', 'travamento_cheio_alto'), ('.cheio--critico', 'travamento_cheio_critico'),
        ('.marca-60', 'travamento_marca_60'), ('.marca-85', 'travamento_marca_85'), ('.relogio', 'relogio_normal'),
        ('.pausa', 'pausa_normal'), ('.pausa:hover', 'pausa_sobre'), ('.pausa:active', 'pausa_apertado'),
        ('.etiqueta', 'etiqueta_icone_normal'), ('.etiqueta--escolhida', 'etiqueta_icone_escolhida'), ('.vaga', 'vaga_vazia'), ('.riscos', 'riscos_de_arremesso'),
        ('.retrato-ze', 'retrato_ze'), ('.puxao', 'andamento_trilho'), ('.puxao-cheio', 'andamento_cheio'),
        ('.relogio--alvo', 'relogio_alvo'), ('.propaganda-x', 'aviso_fechar_normal'), ('.propaganda-x:hover', 'aviso_fechar_sobre'), ('.mesa--apertada .propaganda-x:hover', 'aviso_fechar_apertado')]

def uss():
    destino = MESA + '/Arte/Interface'; os.makedirs(destino, exist_ok=True)
    for velho in os.listdir(destino):
        if velho.endswith('.png') and velho[:-4] not in {n for _, n in USOS} | {'mira_ponta'}: os.remove(f'{destino}/{velho}')
    saida = ['/* Gerado por Ferramentas/copia_arte_da_partida.py, a partir de arte/interface/pecas/pecas.json. Não edite. */']
    for seletor, nome in USOS:
        p, im = corta(nome); im.save(f'{destino}/{nome}.png', optimize=True)
        regra = f'    background-image: url("Arte/Interface/{nome}.png");\n'
        if 'fatias' in p:
            m = p['fatias']; regra += ''.join(f'    -unity-slice-{u}: {m[k]};\n' for u, k in (('left', 'esquerda'), ('top', 'cima'), ('right', 'direita'), ('bottom', 'baixo'))) + '    -unity-slice-scale: 1px;\n'
        saida.append(f'{seletor} {{\n{regra}}}')
    saida.append('.mira-ponta {\n    background-image: url("Arte/Interface/mira_ponta.png");\n}')
    open(MESA + '/PecasDaMesa.uss', 'w').write('\n\n'.join(saida) + '\n')

ICONES = 'antivirus cooler clipe mudo calculadora player cafe carimbo sache previsao cookie'.split()
TROCAM = ([f'{i}_{e}' for i in ICONES for e in ('normal', 'mao', 'indisponivel')] + [f'{a}_{e}' for a in ('gravador', 'impressora') for e in ('normal', 'chamas')]
    + ['planilha_2_indisponivel', 'teclado_normal', 'estreito_normal', 'ze_normal', 'clipe_normal', 'cursor_do_chefe'] + [f'item_{i}_{e}' for i in ('zip', 'pagina', 'audio', 'popup', 'cracha') for e in ('normal', 'mao')]
    + [f'travamento_cara_{c}' for c in ('bem', 'suando', 'mal', 'travado')] + [f'termometro_{c}' for c in ('frio', 'normal', 'quente')] + [f'bateria_{c}' for c in ('cheia', 'meia', 'baixa', 'critica')])
DOS_CAOS = ['navio_a', 'navio_b', 'navio_c', 'mar_onda', 'mar_espuma', 'lixeira']
FOLHAS_FEITAS = ['fogo', 'figurinhas', 'santinhos', 'crachas']
FOGOS = ('fogo_faixa', 'fogo_solto', 'fogo_palavra')

def cabe(im):
    """A compressão pede medidas em múltiplos de 4: a sobra entra à direita e embaixo, transparente."""
    w, h = im.size; W, H = w + -w % 4, h + -h % 4
    if (w, h) == (W, H): return im
    novo = Image.new('RGBA', (W, H)); novo.paste(im, (0, 0)); return novo

def folha(arquivo, pecas, largura, lista, emenda=()):
    """Junta numa imagem só o que é desenhado em malha. Guarda onde ficou cada peça."""
    FOLGA = 4; x = y = alto = 0; lugares = []
    for nome, im, pivo in pecas:
        w, h = im.width + 2 * FOLGA, im.height + 2 * FOLGA
        if x + w > largura: x, y, alto = 0, y + alto, 0
        lugares.append((nome, im, pivo, x + FOLGA, y + FOLGA)); x += w; alto = max(alto, h)
    saida = Image.new('RGBA', (largura, y + alto))
    for nome, im, pivo, x, y in lugares:
        if nome.startswith(emenda or '-'):                 # a que se repete leva a outra ponta na folga: sem isso, aparece um risco na emenda
            saida.paste(im.crop((im.width - FOLGA, 0, im.width, im.height)), (x - FOLGA, y)); saida.paste(im.crop((0, 0, FOLGA, im.height)), (x + im.width, y))
        saida.paste(im, (x, y)); lista[nome] = dict(largura=im.width, altura=im.height, pivo=pivo, folha=arquivo, x=x, y=y)
    saida = cabe(saida); saida.save(f'{REC}/{arquivo}.png', optimize=True); lista[arquivo] = dict(largura=saida.width, altura=saida.height, pivo=[0, 0])

def trocam():
    os.makedirs(REC, exist_ok=True); lista = {}
    for velho in os.listdir(REC):
        if velho.endswith('.png') and velho[:-4] not in TROCAM + DOS_CAOS + FOLHAS_FEITAS: os.remove(f'{REC}/{velho}')
    for nome in dict.fromkeys(TROCAM):
        p, im = corta(nome); im = cabe(im); im.save(f'{REC}/{nome}.png', optimize=True)
        lista[nome] = dict(largura=im.width, altura=im.height, pivo=p['pivo'])
    folha('fogo', [(f'{s}_{q}', (c := corta(f'{s}_{q}'))[1], c[0]['pivo']) for s in FOGOS for q in range(8)], 1056, lista, 'fogo_faixa')
    return lista

# Fundo e letra de cada figurinha: cores de arte/paleta.gpl.
CORES = [('#ffc928', '#2a1726'), ('#27663b', '#fff6e0'), ('#3f78b5', '#ffffff'), ('#e0348b', '#ffffff'), ('#9cc9e3', '#2a1726'), ('#7a4b96', '#ffffff')]
CARAS = 'toezim seu_tiao minino seu_geraldao ze toezim'.split()

def figurinhas(lista):
    textos = json.load(open(JOGO + '/Resources/Finais/01-churrasco/textos.pt-BR.json')); G = 3; W, H = 232, 104; prontas = []
    letra = JOGO + '/Jogo/Fontes/IBMPlexSansCondensed-Bold.ttf'
    for i, ((fundo, cor), cara) in enumerate(zip(CORES, CARAS)):
        im = Image.new('RGBA', (W * G, H * G)); d = ImageDraw.Draw(im)
        d.rounded_rectangle((0, 0, W * G - 1, H * G - 1), 20 * G, '#2a1726'); d.rounded_rectangle((2 * G, 2 * G, (W - 2) * G, (H - 2) * G), 18 * G, '#ffffff')
        d.rounded_rectangle((8 * G, 8 * G, (W - 8) * G, (H - 8) * G), 13 * G, fundo)
        rosto = corta('retrato_' + cara)[1].resize((72 * G, 72 * G), Image.LANCZOS); im.alpha_composite(rosto, (14 * G, 16 * G))
        texto = textos[f'caos.figurinhas.{i + 1}']
        for tamanho in range(30, 13, -1):                  # a maior letra em que o texto cabe
            fonte = ImageFont.truetype(letra, tamanho * G); linhas = textwrap.wrap(texto, max(len(p) for p in texto.split()) if tamanho > 24 else 13)
            larga = max(d.textlength(l, fonte) for l in linhas)
            if larga <= 126 * G and len(linhas) * tamanho * 1.08 <= 82: break
        d.multiline_text(((92 + 64) * G, H / 2 * G), '\n'.join(linhas), cor, fonte, 'mm', spacing=1 * G, align='center')
        im = im.resize((W, H), Image.LANCZOS).rotate((-7, 5, -3, 8, -5, 4)[i], Image.BICUBIC, expand=True); im = cabe(im)
        prontas.append((f'figurinha_{i + 1}', im, [im.width / 2, im.height / 2]))
    folha('figurinhas', prontas, 768, lista)

def ponta():
    """A ponta da seta da mira, que arte/ não tem: laranja, com o contorno do jogo."""
    G = 4; im = Image.new('RGBA', (48 * G, 56 * G)); d = ImageDraw.Draw(im)
    d.polygon([(0, 0), (48 * G - 1, 28 * G), (0, 56 * G - 1)], '#2a1726'); d.polygon([(4 * G, 7 * G), (39 * G, 28 * G), (4 * G, 49 * G)], '#f58a2b')
    im.resize((48, 56), Image.LANCZOS).save(MESA + '/Arte/Interface/mira_ponta.png')

def dos_caos(lista):
    m = caos.Prancheta(ARTE, JOGO)
    folha('santinhos', [(n, cabe(im), pivo) for n, im, pivo in caos.santinhos(m)], 720, lista)
    folha('crachas', [(n, cabe(im), pivo) for n, im, pivo in caos.crachas(m)], 520, lista)
    for nome, im in caos.soltas(m).items():
        im = cabe(im); im.save(f'{REC}/{nome}.png', optimize=True); lista[nome] = dict(largura=im.width, altura=im.height, pivo=[im.width / 2, im.height / 2])

if __name__ == '__main__':
    uss(); lista = trocam(); figurinhas(lista); dos_caos(lista); ponta()
    json.dump(lista, open(REC + '/pecas.json', 'w'), indent=1); print(len(USOS), 'classes,', len(lista), 'peças')
