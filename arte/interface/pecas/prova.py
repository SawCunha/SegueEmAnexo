#!/usr/bin/env python3
"""Confere as peças e monta folha.png e provas/. Usa só png/ e pecas.json, como a Unity vai usar.
Só o conteúdo de dentro da câmera vem de fora (cenário e personagens): no jogo quem o desenha é arte/camera/."""
import json, os, re, subprocess, sys, tempfile
sys.dont_write_bytecode = True
from PIL import Image, ImageDraw, ImageFont, ImageChops, ImageStat
A = os.path.dirname(os.path.abspath(__file__)); ARTE = os.path.dirname(os.path.dirname(A)); sys.path.insert(0, ARTE + '/ferramentas')
from monta_svg import P, comp
J = json.load(open(A + '/pecas.json')); PE = J['pecas']; F = {f: Image.open(f'{A}/{v["arquivo"]}').convert('RGBA') for f, v in J['folhas'].items()}
cor = lambda n: tuple(int(P[n][i:i+2], 16) for i in (0, 2, 4)) + (255,)
FT = {'sans': 'ibm-plex/IBMPlexSans-SemiBold', 'cond': 'ibm-plex/IBMPlexSansCondensed-Bold', 'mono': 'ibm-plex/IBMPlexMono-Bold', 'lato': 'lato/Lato-Bold'}
def fonte(f, t, _c={}): return _c.setdefault((f, t), ImageFont.truetype(f'/usr/share/fonts/truetype/{FT[f]}.ttf', t))
def corta(n):
    d = PE[n]; return F[d['folha']].crop((d['x'], d['y'], d['x'] + d['largura'], d['y'] + d['altura']))
def estica(n, w, h):
    """9 fatias: cantos no tamanho certo, lados esticam numa direção, meio nas duas."""
    s = corta(n); a = PE[n]['fatias']; w, h = round(w), round(h)
    e, c, d, b = a['esquerda'], a['cima'], a['direita'], a['baixo']; W, H = s.size; o = Image.new('RGBA', (w, h))
    assert w >= e + d and h >= c + b, (n, w, h, 'menor que as margens')
    for x0, x1, X0, X1 in ((0, e, 0, e), (e, W - d, e, w - d), (W - d, W, w - d, w)):
        for y0, y1, Y0, Y1 in ((0, c, 0, c), (c, H - b, c, h - b), (H - b, H, h - b, h)):
            if min(x1 - x0, y1 - y0, X1 - X0, Y1 - Y0) > 0: o.paste(s.crop((x0, y0, x1, y1)).resize((X1 - X0, Y1 - Y0), Image.BILINEAR), (X0, Y0))
    return o
class Tela:
    def __init__(s, w, h, f='linha'): s.i = Image.new('RGBA', (w, h), cor(f))
    def solta(s, n, x, y):                                    # pelo pivô
        d = PE[n]; s.i.alpha_composite(corta(n), (round(x - d['pivo'][0]), round(y - d['pivo'][1])))
    def canto(s, n, x, y): s.i.alpha_composite(corta(n), (round(x), round(y)))
    def nove(s, n, x, y, w, h):                               # x, y, w, h são da janela, sem a folga
        f = PE[n].get('folga', dict(esquerda=0, cima=0, direita=0, baixo=0))
        s.i.alpha_composite(estica(n, w + f['esquerda'] + f['direita'], h + f['cima'] + f['baixo']), (round(x - f['esquerda']), round(y - f['cima'])))
    def t(s, x, y, txt, f='sans', tam=28, c='linha', a='ls'): ImageDraw.Draw(s.i).text((x, y), txt, font=fonte(f, tam), fill=cor(c), anchor=a)
    def salva(s, n): s.i.convert('RGB').save(f'{A}/{n}', optimize=True)

# ------------------------------------------------------------ conferência
def confere():
    erros = []
    for f, v in J['folhas'].items():
        if list(F[f].size) != v['tamanho']: erros.append(f'{f}: PNG {F[f].size} e json {v["tamanho"]}')
        if f == 'fundo': continue
        m = F[f].getchannel('A').copy()
        for d in PE.values():
            if d['folha'] == f: m.paste(0, (d['x'], d['y'], d['x'] + d['largura'], d['y'] + d['altura']))
        if m.getbbox(): erros.append(f'{f}: tinta fora das peças em {m.getbbox()}')
    n9 = 0
    for n, d in PE.items():
        s = corta(n)
        if not s.getchannel('A').getbbox(): erros.append(f'{n}: vazia')
        if 'fatias' not in d: continue
        if min(d['fatias'].values()) < 0: erros.append(f'{n}: margem')
        n9 += 1; e, c, r, b = (d['fatias'][k] for k in ('esquerda', 'cima', 'direita', 'baixo')); W, H = s.size
        meio = s.crop((e, 0, W - r, H)); igual = meio.crop((0, 0, 1, H)).resize(meio.size, Image.NEAREST)
        if max(x[1] for x in ImageChops.difference(meio, igual).getextrema()) > 3: erros.append(f'{n}: o meio muda na horizontal, vai deformar')
        meio = s.crop((0, c, W, H - b)); igual = meio.crop((0, 0, W, 1)).resize(meio.size, Image.NEAREST)
        if c + b and max(x[1] for x in ImageChops.difference(meio, igual).getextrema()) > 3: erros.append(f'{n}: o meio muda na vertical, vai deformar')
    for n, q in J['sequencias'].items():                       # sem piscar: brilho médio quase parado
        def brilho(k):
            s = corta(k); b = Image.new('RGBA', s.size, cor('carpetes')); b.alpha_composite(s); return ImageStat.Stat(b.convert('L')).mean[0]
        v = [brilho(k) for k in q['quadros']]; salto = max(abs(a - b) for a, b in zip(v, v[1:] + v[:1])) / 255 * 100
        print(f'  {n}: brilho médio de {min(v)/2.55:.1f}% a {max(v)/2.55:.1f}%, maior salto entre quadros {salto:.2f} ponto')
        if salto > 3: erros.append(f'{n}: pisca')
        if q.get('emenda'):
            for k in q['quadros']:
                s = corta(k); W, H = s.size; dif = lambda a, b: ImageStat.Stat(ImageChops.difference(s.crop((a, 0, a+1, H)), s.crop((b, 0, b+1, H)))).mean[3]
                if dif(0, W - 1) > dif(W//2, W//2 + 1) + 12: erros.append(f'{k}: emenda aparece')
    def lum(n):
        v = [x / 255 for x in cor(n)[:3]]; v = [x / 12.92 if x <= .03928 else ((x + .055) / 1.055) ** 2.4 for x in v]; return .2126 * v[0] + .7152 * v[1] + .0722 * v[2]
    for n, d in PE.items():
        if 'texto' in d:
            s = corta(n).convert('RGB'); fundo = s.getpixel((s.width // 2, s.height // 2 - 4)); nome = min(P, key=lambda k: sum(abs(a - b) for a, b in zip(cor(k), fundo)))
            a, b = sorted((lum(nome), lum(d['texto']))); k = (b + .05) / (a + .05)
            if k < 4.5: erros.append(f'{n}: contraste do texto {k:.1f}')
    print(f'  {len(PE)} peças, {n9} em 9 fatias;', 'ERROS:' if erros else 'nenhum erro'); [print('   -', e) for e in erros]; return erros

# ------------------------------------------------------------ folha com tudo no tamanho real
def folha():
    L = 2400; T = Tela(L, 7000, 'carpetes'); y = 20
    for f in J['folhas']:
        if f == 'fundo': continue
        T.t(24, y + 40, f, 'cond', 44, 'amarelo'); y += 62; x = 24; alto = 0
        for n, d in PE.items():
            if d['folha'] != f: continue
            w = max(d['largura'], fonte('cond', 15).getlength(n)) + 18
            if x + w > L - 20: x = 24; y += alto + 34; alto = 0
            T.canto(n, x, y); T.t(x, y + d['altura'] + 18, n, 'cond', 15, 'papel'); x += w; alto = max(alto, d['altura'])
        y += alto + 50
    T.i = T.i.crop((0, 0, L, y)); T.salva('folha.png')

# ------------------------------------------------------------ esticar em três tamanhos
def esticar():
    ns = [n for n in PE if re.match(r'(janela|aviso)_\w+|(uaindows|queijintosh|trenux)_janela$', n) and 'fatias' in PE[n] and not n.endswith('_foco') and n not in ('aviso_piada', 'aviso_conquista') and 'fechar' not in n]
    T = Tela(1920, 340 * len(ns) + 20, 'carpete'); y = 24
    for i, n in enumerate(ns):
        for k, (x, w, h) in enumerate([(30, 190, 210), (270, 560, 290), (880, 1000, 230)]):
            T.nove(n + ('_foco' if k == 1 and n + '_foco' in PE else ''), x, y, w, h)
        T.t(1860, y + 285, n, 'cond', 26, 'papel', 'rs'); y += 340
    T.salva('provas/esticar.png')

# ------------------------------------------------------------ a tela da partida
def camera():
    m = open(ARTE + '/ferramentas/moldes/tela-alvo.molde').read(); m = m[m.index('[[usar cenario/ala.svg'):]; m = m[:m.index('</g>')]
    with tempfile.TemporaryDirectory() as t:
        open(t + '/c.svg', 'w').write(comp(f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="1298 724 596 264" width="596" height="264">{m}</svg>'))
        subprocess.run(['vectorcraft-cli', 'convert', t + '/c.svg', t + '/c.png', '--width', '596'], check=True, capture_output=True); return Image.open(t + '/c.png').convert('RGBA').copy()
ICONES = [('antivirus', 'Bombeirim'), ('cooler', 'Cooler'), ('clipe', 'Clipe'), ('carimbo', 'Carimbo'), ('mudo', 'Mudo'), ('cafe', 'cafe.exe'), ('cookie', 'Cookie'), ('previsao', 'Previsão'),
          ('samambaia', 'samambaia.jpg'), ('player', 'Jogo ao vivo'), ('sache', 'Sachê'), ('temperatura', 'Temperatura'), ('planilha', 'Planilha'), ('calculadora', 'Calculadora'), ('cadeira_7', 'cadeira_7.ico')]
def partida():
    T = Tela(1920, 1080); T.canto('papel_de_parede', 0, 0)
    T.nove('barra_menu', 0, 0, 1920, 40); T.t(22, 29, 'TremOS', 'cond', 25, 'papel')
    for x, s in ((130, 'Arquivo'), (230, 'Editar'), (316, 'Exibir'), (402, 'Reclamar'), (518, 'Janela'), (608, 'Outra Janela'), (758, 'Ajuda?')): T.t(x, 29, s, 'lato', 22, 'cinzac')
    T.t(1898, 29, '3 lojas de aplicativo se atualizaram ontem', 'lato', 22, 'cinzac', 'rs')
    for i, (n, s) in enumerate(ICONES):
        x, y = 84 + 152 * (i % 2), 94 + 116 * (i // 2); T.solta('vaga_vazia' if n == 'calculadora' else n + '_normal', x, y if n != 'calculadora' else y - 1)
        w = round(fonte('cond', 22).getlength(s)) + 18; T.nove('etiqueta_icone_normal', x - w / 2, y + 42, w, 28); T.t(x, y + 63, s, 'cond', 22, 'papel', 'ms')
    # terminal
    T.nove('terminal', 328, 728, 322, 120)
    for k, (s, c) in enumerate([('$ trem instala uai', 'parede'), ('falta: queijo 2.0', 'cinzac'), ('queijo pede: trem', 'cinzac')]): T.t(346, 762 + 32 * k, s, 'mono', 22, c)
    # e-mail
    T.nove('janela_email', 330, 62, 916, 640); T.canto('bolinhas_apagadas', 350, 77); T.t(848, 103, 'E-mail para o chefe', a='ms')
    T.t(360, 168, 'Para:', tam=26, c='cinzae'); T.nove('campo_email', 458, 136, 364, 46); T.t(480, 168, 'Doutor Geraldão (não é)', tam=25)
    T.t(360, 224, 'Assunto:', tam=26, c='cinzae'); T.t(480, 224, 'Segue em anexo'); T.nove('linha_divisoria', 334, 242, 908, 4); T.nove('linha_divisoria', 334, 614, 908, 4)
    for y, s, x in ((302, 'Prezado doutor Geraldão,', 370), (368, 'conforme combinado, segue em anexo o', 370), (434, 'da impressora, que Deus a tenha.', 620), (500, 'Qualquer coisa, é só chamar.', 370), (566, 'Hoje não.|', 370)): T.t(x, y, s, tam=34)
    T.solta('palavra_queimada_media', 482, 424)
    for x, y, q in ((552, 414, 3), (402, 410, 6)): T.solta(f'fogo_palavra_{q}', x, y)
    T.t(364, 668, 'Anexo: nenhum. Coragem.', tam=26, c='cinzae'); T.nove('botao_email_normal', 1020, 630, 196, 56); T.t(1118, 669, 'Enviar', tam=30, c='branco', a='ms')
    # chat
    T.nove('janela_chat', 1270, 62, 630, 592); T.t(1288, 99, 'Chat da ala', 'lato', 27, 'branco')
    for k, n in enumerate(('minimizar', 'maximizar', 'fechar')): T.canto(f'chat_{n}_normal', 1738 + 54 * k, 62)
    for y, q, n, b, ls in ((128, 'toezim', 'Tõezim', 'destaque', ['Chefe, cê tá ocupado?']), (212, 'cidinha', 'Cidinha, do RH', 'dos_outros', ['De 0 a 10, quanto esse fogo', 'te representa, meu bem?']),
                           (327, 'seu_tiao', 'Seu Tião', 'dos_outros', ['Uai, eu já vi pior em 87.']), (411, 'minino', 'Minino', 'dos_outros', ['Eu tô pegando fogo.', 'Conta como hora extra?']), (526, 'seu_geraldao', 'Seu Geraldão', 'do_chefe', ['Me manda por e-mail, sô.'])):
        T.solta('retrato_' + q, 1322, y + 38); T.nove('bolha_' + b, 1368, y - 2, 514, 46 + 31 * len(ls)); T.t(1384, y + 27, n, 'lato', 22, 'vinho')
        for k, s in enumerate(ls): T.t(1384, y + 58 + 31 * k, s, 'lato', 27)
    T.t(1286, 643, 'Anúncio: pão de queijo a 1 clique. Dona Fiota.', 'lato', 21, 'cinzae')
    # câmera
    T.nove('janela_camera', 1290, 680, 612, 316); T.i.paste(camera(), (1298, 724)); T.t(1612, 710, 'camera-da-ala v0.9 (não mexer)', 'mono', 23, a='ms'); T.solta('camera_fechar_normal', 1314, 701)
    # doca
    T.nove('doca', 328, 900, 934, 100)
    for n, x, y in (('gravador', 400, 950), ('planilha_2', 500, 946), ('teclado', 616, 938), ('impressora', 770, 922), ('estreito', 940, 936), ('ze', 1074, 938)): T.solta(n + '_normal', x, y)
    # caos da impressora
    for x, y in ((842, 694), (812, 728)):
        T.nove('janela_impressora', x, y, 420, 150); T.solta('triangulo_aviso', x + 34, y + 12); T.t(x + 76, y + 36, 'IMPRESSORA', 'cond', 30, 'papel')
    T.t(842, 820, 'Sem ciano.', 'cond', 34); T.t(842, 858, 'Para imprimir em preto.', 'cond', 28, 'cinzae')
    T.nove('balao_fala', 1104, 866, 150, 50); T.solta('balao_fala_ponta', 1112, 940); T.t(1179, 900, 'Já ajudei!', tam=25, a='ms')
    T.solta('riscos_de_arremesso', 656, 784); T.solta('calculadora_mao', 716, 784); T.solta('cursor_mao_fechada', 748, 830)
    # barra
    T.nove('barra_tarefas', 0, 1008, 1920, 72); T.nove('comecar_enfeite', 6, 1014, 208, 62); T.canto('trenzinho', 20, 1024); T.t(80, 1055, 'Começar', tam=26, c='papel'); T.t(236, 1055, 'Atualizado ontem', tam=23, c='cinza')
    T.canto('travamento_cara_bem', 474, 1020); T.t(716, 1056, 'TRAVAMENTO', 'cond', 30, 'papel', 'rs'); T.nove('travamento_trilho', 730, 1024, 424, 44); T.nove('travamento_cheio_normal', 736, 1030, 156, 32)
    for x in (840, 944, 1048): T.solta('travamento_marca', x, 1046)
    T.t(1168, 1056, '38%', 'cond', 32, 'papel'); T.canto('pausa_normal', 1246, 1015); T.canto('termometro_normal', 1312, 1018); T.t(1360, 1056, '41 °C', 'cond', 32, 'papel')
    T.canto('bateria_baixa', 1488, 1022); T.t(1564, 1056, '23%', 'cond', 32, 'papel'); T.nove('relogio_normal', 1654, 1014, 262, 60); T.t(1896, 1058, 'SEXTA  16:02', 'cond', 38, 'amarelo', 'rs')
    T.salva('provas/tela.png')
    alvo = Image.open(ARTE + '/interface/tela-alvo.png').convert('RGB'); o = Image.new('RGB', (3840, 1136), cor('linha')[:3]); o.paste(alvo, (0, 56)); o.paste(T.i.convert('RGB'), (1920, 56))
    d = ImageDraw.Draw(o); d.text((960, 42), 'TELA-ALVO', font=fonte('cond', 36), fill=cor('amarelo'), anchor='ms'); d.text((2880, 42), 'SÓ COM AS PEÇAS', font=fonte('cond', 36), fill=cor('amarelo'), anchor='ms')
    o.save(A + '/provas/lado-a-lado.png', optimize=True); return T.i

# ------------------------------------------------------------ as três atualizações, nas duas formas
def atualizacao():
    T = Tela(1920, 1080); T.canto('papel_de_parede', 0, 0); W, H = 560, 440
    for i, s in enumerate(('uaindows', 'queijintosh', 'trenux')):
        for k, y in enumerate((40, 560)):
            x = 60 + 620 * i; T.nove(s + '_janela', x, y, W, H); q = s == 'queijintosh'; txt = 'papel' if s == 'trenux' else 'linha'; f = {'uaindows': 'sans', 'queijintosh': 'lato', 'trenux': 'mono'}[s]
            nw = PE[s + '_nome']['largura']; cx = x + W // 2
            if q:
                T.solta('queijintosh_marca', cx, y + 92); T.solta(s + '_nome', cx, y + 172); T.solta('queijintosh_enfeite', cx, y + 210)
            elif s == 'uaindows': T.solta(s + '_nome', x + 40 + nw / 2, y + 46)
            else: T.solta(s + '_nome', x + 40 + nw / 2, y + 32)
            if not q: T.solta(s + '_marca', x + W - 104, y + (150 if s == 'uaindows' else 130))
            if k == 0:
                ls = {'uaindows': ['Vai atualizar.', 'Você vai assistir.'], 'queijintosh': ['Igual ao antigo.'], 'trenux': ['libtrem precisa', 'de libuai.']}[s]
                for j, l in enumerate(ls): T.t(cx if q else x + 44, y + (252 if q else 130) + 38 * j, l, f, 28, txt, 'ms' if q else 'ls')
                ty = y + (300 if q else 280); a, b = x + (80 if q else 44), x + W - (80 if q else 44); p = .45; m = a + (b - a) * p
                if s == 'trenux':
                    T.solta('trenux_colchete_esq', a + 10, ty); n = (b - a - 40) // 20; [T.solta('trenux_letra_cheia' if j < n * p else 'trenux_letra_vazia', a + 30 + 20 * j, ty) for j in range(int(n))]; T.solta('trenux_colchete_dir', a + 30 + 20 * int(n), ty); m = a + 20 + 20 * int(n * p + 1)
                else:
                    t = PE[s + '_trilho']; ar = t['area']; T.nove(s + '_trilho', a, ty - t['altura'] // 2, b - a, t['altura']); T.nove(s + '_cheio', a + ar['esquerda'], ty - t['altura'] // 2 + ar['cima'], m - a, PE[s + '_cheio']['altura'])
                T.solta(s + '_puxador', m, ty)
                if q: T.nove('queijintosh_preco', cx - 100, y + 330, 210, 70); T.t(cx + 18, y + 374, 'R$ 14.990', 'lato', 26, 'papel', 'ms')
                else: T.t(x + 44, y + 356, 'Puxe a barra.', f, 26, txt)
            else:
                T.t(cx if q else x + 44, y + (250 if q else 130), 'Senha da firma', f, 28, txt, 'ms' if q else 'ls')
                if not q: T.t(x + 44, y + 168, 'Agora.' if s == 'uaindows' else 'De novo.', f, 28, txt)
                cy = y + (264 if q else 236); T.nove(f'{s}_campo_' + ('foco', 'normal', 'normal')[i], x + 60, cy, W - 120, 64)
                if i: T.solta(('', 'selo_aceita', 'selo_recusada')[i], x + W - 92, cy + (28 if q else 32))
                if s == 'trenux': T.solta('trenux_sinal', x + 80, cy + 32)
                [T.solta(s + '_bolinha', x + 112 + 30 * j, cy + 32) for j in range(5)]
                T.t(cx, cy + (108 if q else 104), 'Ninguém sabe. Qualquer tecla serve.', 'lato', 24, txt, 'ms')
    T.salva('provas/atualizacao.png')

# ------------------------------------------------------------ Opções, álbum e conquistas
def menus():
    T = Tela(1920, 1080); T.canto('papel_de_parede', 0, 0)
    T.nove('aviso_serio_foco', 40, 40, 900, 600); T.t(66, 77, 'Opções', c='papel')
    for i, (s, e) in enumerate((('Som', 'ativa'), ('Tela', 'sobre'), ('Jogo', 'normal'), ('Conforto', 'normal'))): T.nove('aba_' + e, 70 + 190 * i, 110, 184, 66); T.t(162 + 190 * i, 156, s, a='ms')
    for i, (s, v, e) in enumerate((('Volume geral', 8, 'normal'), ('Música', 5, 'foco'), ('Efeitos', 7, 'sobre'))):
        y = 220 + 62 * i; T.t(80, y + 10, s); T.nove('deslizante_trilho', 380, y - 10, 440, 20); T.nove('deslizante_cheio', 380, y - 10, 44 * v, 20); T.solta('deslizante_botao_' + e, 380 + 44 * v, y); T.t(860, y + 10, str(v))
    for i, (s, n) in enumerate((('Menos movimento', 'chave_ligado_foco'), ('Menos clarão', 'chave_desligado'))): T.t(80, 424 + 66 * i, s); T.solta(n, 440, 414 + 66 * i); T.t(510, 424 + 66 * i, 'Ligado' if 'des' not in n else 'Desligado')
    T.nove('lista_normal', 660, 385, 250, 62); T.solta('lista_seta', 884, 417); T.t(684, 426, 'Tela cheia')
    for x, w, s, n in ((70, 170, 'Voltar', 'neutro_foco'), (260, 190, 'Continuar', 'principal_normal'), (470, 170, 'Apagar', 'apagar_normal'), (660, 250, 'Restaurar', 'neutro_indisponivel')):
        T.nove('botao_' + n, x, 560, w, 56); T.t(x + w / 2, 598, s, c=PE['botao_' + n]['texto'], a='ms')
    for i, n in enumerate(('sem_rh', 'com_rh', 'extra', 'vazia')):
        x = 1010 + 220 * i; T.nove('moldura_' + n, x, 60, 200, 160)
        if n == 'vazia': T.solta('interrogacao', x + 100, 140)
        else: T.i.alpha_composite(corta('impressora_normal').resize((110, 110)), (x + 45, 85))
    T.nove('foco', 1000, 50, 220, 180); T.solta('etiqueta_nova', 1390, 70); T.t(1388, 78, 'Nova', 'cond', 24, a='ms'); T.solta('visto', 1200, 210)
    for i, (n, s) in enumerate((('comum', 'Comum'), ('incomum', 'Incomum'), ('rara', 'Rara'), ('muito_rara', 'Muito rara'), ('secreta', '???'))):
        x = 1090 + 170 * i; T.solta('medalha_' + n, x, 350); T.t(x, 450, s, 'cond', 28, 'papel', 'ms')
        if n != 'secreta': T.i.alpha_composite(corta(('impressora', 'clipe', 'cafe', 'cadeira_7')[i] + '_normal').resize((84, 84), Image.LANCZOS), (x - 42, 308)); T.solta(f'medalha_{n}_apagada', x, 550)
    T.nove('aviso_conquista', 1010, 680, 520, 110); T.t(1054, 724, 'Conquista: Todos magenta', 'cond', 28); T.t(1054, 762, 'Comum', 'cond', 26, 'cinzae')
    T.nove('balao_vai_atualizar', 1010, 830, 560, 120); T.t(1040, 888, 'O Uaindows vai atualizar.', 'cond', 28); T.nove('aviso_piada', 1620, 680, 260, 80); T.t(1750, 728, 'Atualizado ontem', 'cond', 26, a='ms')
    T.nove('janela_gravador', 60, 700, 420, 300); T.t(118, 735, 'Gravador de CD', c='papel')
    for i, n in enumerate(('ejetar_normal', 'gravar_sobre', 'parar_apertado')): T.canto('gravador_' + n, 80 + 60 * i, 770)
    for i in range(2): T.i.alpha_composite(corta(f'fogo_faixa_{2}'), (60 + 256 * i, 872)) if i == 0 else T.i.alpha_composite(corta('fogo_faixa_2').crop((0, 0, 164, 136)), (316, 872))
    T.nove('aviso_caos', 540, 720, 400, 200); T.solta('triangulo_aviso', 576, 734); T.t(620, 756, 'FOGO', 'cond', 30, 'papel'); T.canto('aviso_fechar_normal', 884, 722)
    for i, n in enumerate(('seta', 'mao_aberta', 'mao_fechada', 'espera', 'nao_pode', 'do_chefe', 'texto')): T.solta('cursor_' + n, 1040 + 100 * i, 1010)
    T.salva('provas/menus.png')
if __name__ == '__main__':
    os.makedirs(A + '/provas', exist_ok=True); e = confere(); folha(); esticar(); partida(); atualizacao(); menus(); sys.exit(bool(e))
