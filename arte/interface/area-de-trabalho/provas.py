#!/usr/bin/env python3
"""Monta as provas em provas/*.svg só com as peças (as novas e as de ../pecas/), em 9 fatias, como a Unity faz.
As medidas da tela estão em MEDIDAS: são as mesmas do LEIA.md. `provas.py reduz` faz as versões pequenas e em cinza."""
import base64, html, io, os, sys
sys.dont_write_bytecode = True
from PIL import Image, ImageDraw, ImageFont
from estica import estica
from desenha import AQUI, NOVAS, V, VELHAS, cor, modulo
ARTE = os.path.dirname(os.path.dirname(AQUI)); PE = {**VELHAS, **NOVAS}; T = V.P
FT = {'sans': ('IBM Plex Sans', 600, 'ibm-plex/IBMPlexSans-SemiBold'), 'cond': ('IBM Plex Sans Condensed', 700, 'ibm-plex/IBMPlexSansCondensed-Bold'),
      'mono': ('IBM Plex Mono', 700, 'ibm-plex/IBMPlexMono-Bold'), 'lato': ('Lato', 700, 'lato/Lato-Bold')}
def larg(s, f, t, _c={}):
    if (f, t) not in _c: _c[f, t] = ImageFont.truetype(f'/usr/share/fonts/truetype/{FT[f][2]}.ttf', round(t * 4))
    return _c[f, t].getlength(s) / 4
MEDIDAS = dict(menu=36, barra=980, grade=(12, 48, 120, 124), email=(264, 60, 968, 740), chat=(1256, 156, 640, 440), camera=(1256, 616, 640, 330), recado=(1416, 48, 480, 96),
               comecar=(12, 992, 164, 76), bandeja=184, travamento=1262, pausa=1546, medidores=1616, relogio=1752, canto=1892)
ICONES = [('antivirus', 'Bombeirim'), ('cooler', 'Cooler'), ('clipe', 'Clipe'), ('mudo', 'Mudo'), ('calculadora', 'Calculadora'), ('player', 'Jogo ao vivo')]
TEXTO1 = 'Prezado doutor Geraldão, segue em anexo o relatório dos trem, conforme o senhor pediu sem dizer qual. Aguardo o seu ok. Atenciosamente, a Gerência.'

class Tela:
    def __init__(s, nome, k=1): s.nome, s.k, s.o = nome, k, []
    def g(s, nome): s.o.append(f'<g id="{nome}">')
    def f(s): s.o.append('</g>')
    def canto(s, n, x, y, e=1): s.o.append(f'<g transform="translate({x:g} {y:g})' + (f' scale({e:g})' if e != 1 else '') + f'">{cor(PE[n]["svg"])}</g>')
    def solta(s, n, x, y, e=1): pv = PE[n]['pivo']; s.canto(n, x - pv[0] * e, y - pv[1] * e, e)
    def nove(s, n, x, y, w, h):
        """9 fatias em vetor. x, y, w, h são da peça sem a folga."""
        d = PE[n]; a, b, c, e = d['fatias']; F = d['mais'].get('folga') or (0, 0, 0, 0); svg = cor(d['svg']); W, H = d['w'], d['h']
        x, y, w, h = round(x - F[0]), round(y - F[1]), round(w + F[0] + F[2]), round(h + F[1] + F[3])
        assert w >= a + c and h >= b + e, (n, w, h, 'menor que as margens')
        s.o.append(f'<g transform="translate({x} {y})">{estica(svg, W, H, w, h, d["fatias"])}</g>')
    def t(s, x, y, txt, f='sans', tam=28, c='linha', a='start', op=1):
        assert tam >= 21, (txt, tam); m, p, _ = FT[f]
        s.o.append(f'<text x="{x:g}" y="{y:g}" font-family="{m}" font-weight="{p}" font-size="{tam:g}" fill="#{T[c]}" text-anchor="{a}"' + (f' opacity="{op}"' if op != 1 else '') + f'>{html.escape(txt)}</text>')
    def ret(s, x, y, w, h, c, **k): s.o.append(cor(V.r(x, y, w, h, k.get('a', 0), '@' + c)))
    def salva(s):
        open(f'{AQUI}/provas/{s.nome}.svg', 'w').write(f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1920 1080" width="1920" height="1080"><title>Segue em Anexo, prova: {s.nome}</title>\n' + '\n'.join(s.o) + '\n</svg>\n')

    # ------------------------------------------------ fundo, menu, ícones
    def mesa(s, icones=ICONES, lugares={}):
        s.g('papel_de_parede'); s.canto('papel_de_parede', 0, 0); s.f(); s.g('icones'); gx, gy, cw, ch = MEDIDAS['grade']; cw, ch, linhas = (cw, ch, 7) if s.k == 1 else (180, 152, 6)
        for i, (n, r) in enumerate(icones):
            col, lin = lugares.get(n, (i // linhas, i % linhas)); x, y, t = gx + cw * (col + .5), gy + ch * lin, round(22 * s.k)
            s.solta(n + '_normal', x, y + 46); w = larg(r, 'cond', t) + 14; s.nove('etiqueta_icone_normal', x - w / 2, y + 90, w, t + 7); s.t(x, y + 90 + t * .95, r, 'cond', t, 'papel', 'middle')
        s.f()
    def menu(s):
        s.g('menu'); t = 22 if s.k == 1 else 28; s.nove('barra_menu', 0, 0, 1920, 36); y = 26 if s.k == 1 else 28; s.t(20, y, 'TremOS', 'cond', t + 1, 'papel'); x = 20 + larg('TremOS', 'cond', t + 1) + 28
        for m in 'Arquivo,Editar,Exibir,Reclamar,Janela,Outra Janela,Ajuda?'.split(','): s.t(x, y, m, 'lato', t, 'cinzac'); x += larg(m, 'lato', t) + 28
        s.t(1900, y, 'Ontem corrigimos a correção de anteontem.', 'lato', t, 'cinzac', 'end'); s.f()

    # ------------------------------------------------ janelas
    def botoes(s, estilo, ativa, xs, y, maxi=False):
        for n, x in xs: s.canto(f'bt_{estilo}_{"restaurar" if n == "maximizar" and maxi else n}_{"normal" if ativa else "apagado"}', x, y)
    def email(s, x, y, w, h, texto, ativa=True, anexo='Anexo: nenhum. Coragem.', cursor=True, rolar=0):
        k = s.k; s.g('janela_email'); s.nove('janela_email_' + ('ativa' if ativa else 'inativa'), x, y, w, h); cz = 'linha' if ativa else 'cinzae'
        s.botoes('email', ativa, [('fechar', x + 18), ('minimizar', x + 60), ('maximizar', x + 102)], y + 9); s.t(x + w / 2, y + 41 + (k > 1) * 4, 'E-mail para o chefe', tam=round(28 * k), c=cz, a='middle')
        t = round(26 * k); y1 = y + 62 + 14 + round(24 * k); y2 = y1 + round(50 * k); yd = y2 + round(30 * k); xa = x + 40 + larg('Assunto:', 'sans', t) + 16
        s.t(x + 36, y1 + t * .35, 'Para:', tam=t, c='cinzae'); wp = larg('Doutor Geraldão (não é)', 'sans', t) + 44; s.nove('campo_email', xa, y1 - round(23 * k), wp, max(46, round(46 * k))); s.t(xa + 22, y1 + t * .35, 'Doutor Geraldão (não é)', tam=t)
        s.t(x + 36, y2 + t * .35, 'Assunto:', tam=t, c='cinzae'); s.t(xa, y2 + t * .35, 'Segue em anexo', tam=t + (2 if k == 1 else 0)); s.nove('linha_divisoria', x + 4, yd, w - 8, 4)
        rod = round(56 * k) + 28; t = round(34 * k); lh = round(62 * (k if k == 1 else 1.42)); X, Y = x + 40, yd + round(56 * k); fim = x + w - 40 - (24 if rolar else 0); esp = larg(' ', 'sans', t); linhas = 0
        depois = []
        for it in texto:                                   # palavra, ('fogo', palavra) ou ('buraco',)
            fogo, bur = isinstance(it, tuple) and it[0] == 'fogo', it == ('buraco',); pw = 230 * k + 44 if bur else max(84, larg(it[1], 'sans', t)) if fogo else larg(it, 'sans', t)
            if X + pw > fim: X = x + 40; Y += lh; linhas += 1
            if bur: s.buraco = (X + 22, Y - round(39 * k), pw - 44, round(54 * k)); depois.append(lambda b=s.buraco: (s.nove('brilho_buraco', *b), s.solta('seta_do_buraco', b[0] + b[2] / 2, b[1] + b[3] / 2)))
            elif fogo: depois.append(lambda X=X, Y=Y, pw=pw: (s.queimada(X + pw / 2, Y - 14, pw), s.solta('fogo_palavra_3', X + pw * .32, Y - 24, 1.15), s.solta('fogo_palavra_6', X + pw * .7, Y - 24, .95)))
            else: s.t(X, Y, it, tam=t)
            X += pw + esp
        [d() for d in depois]
        if cursor: s.ret(X - esp + 5, Y - t * .82, 5, t * 1.05, 'linha')
        yr = y + h - rod; s.nove('linha_divisoria', x + 4, yr, w - 8, 4); t = round(26 * k); s.t(x + 36, yr + rod / 2 + t * .35, anexo, tam=t, c='cinzae'); b = larg('Envia às 18h', 'sans', t) + 60
        s.nove('botao_email_indisponivel', x + w - 30 - b, yr + 14, b, rod - 28); s.t(x + w - 30 - b / 2, yr + rod / 2 + t * .33, 'Envia às 18h', tam=t, c='cinzae', a='middle')
        if rolar: s.nove('rolagem_trilho', x + w - 34, yd + 12, 24, yr - yd - 20); H = yr - yd - 20; s.nove('rolagem_puxador', x + w - 34, yd + 12 + H * (1 - rolar), 24, H * rolar)
        s.canto('alca_do_canto', x + w - 34, y + h - 34); s.f()
    def queimada(s, x, y, w): d = PE['palavra_queimada_curta']; s.o.append(f'<g transform="translate({x - w/2 - 6:.1f} {y - 44})">{estica(cor(d["svg"]), d["w"], d["h"], w + 12, d["h"], (0, 0, 0, 0))}</g>')
    def chat(s, x, y, w, h, falas, ativa=False, responder=True):
        k = s.k; s.g('janela_chat'); s.nove('janela_chat_' + ('ativa' if ativa else 'inativa'), x, y, w, h); s.t(x + 20, y + 37 + (k > 1) * 4, 'Chat da ala', 'lato', round(27 * k), 'branco' if ativa else 'cinzae')
        s.botoes('chat', ativa, [('minimizar', x + w - 162), ('maximizar', x + w - 108), ('fechar', x + w - 54)], y)
        if k == 1: s.t(x + 16, y + h - 12, 'Fiado só amanhã. Hoje é sexta de novo.', 'lato', 21, 'cinzae'); base = y + h - 46
        else: s.ret(x + 2, y + h - 36, w - 4, 34, 'branco'); base = y + h - 16
        if responder: bh = round(52 * k) if k == 1 else 68; s.nove('botao_neutro_normal', x + 20, base - bh, w - 40, bh); s.t(x + w / 2, base - bh / 2 + 9 * k, 'Responder', tam=round(27 * k), a='middle'); base -= bh + 10
        tn, tt, lh = round(22 * k), round(27 * k), round(32 * k)
        for q, nome, b, txt in reversed(falas):
            ls = ['']; W = w - 100 - 34
            for p in txt.split(): ls = ls[:-1] + [f'{ls[-1]} {p}'.strip()] if larg(f'{ls[-1]} {p}', 'lato', tt) <= W else ls + [p]
            H = round(14 + tn * 1.12) + lh * len(ls) + 8
            if base - H < y + 60: break
            yb = base - H; s.solta('retrato_' + q, x + 48, yb + 38); s.nove('bolha_' + b, x + 92, yb, w - 108, H); s.t(x + 108, yb + 6 + tn, nome, 'lato', tn, 'vinho')
            for i, l in enumerate(ls): s.t(x + 108, yb + 6 + tn + lh * (i + 1), l, 'lato', tt)
            base = yb - 8
        s.canto('alca_do_canto', x + w - 28, y + h - 28); s.f()
    def camera(s, x, y, w, h, humor='parado', ativa=False):
        s.g('janela_camera'); s.nove('janela_camera_' + ('ativa' if ativa else 'inativa'), x, y, w, h); C = modulo('camera_da_ala', ARTE + '/camera/camera.py')
        quem = [q for q in C.POSES if q not in ('cidinha', 'seu-geraldao')]; a = C.Sala(quem, 'ceu_tarde' if humor != 'parado' else 'ceu_manha'); [a.reage(q, humor, 9, 1) for q in quem]; a.alvo_fogo = .0
        for _ in range(40): a.passo(1 / 24)
        b = io.BytesIO(); a.desenha().save(b, 'PNG', optimize=True); s.o.append(f'<image x="{x+8}" y="{y+48}" width="{w-16}" height="{h-56}" preserveAspectRatio="xMidYMid slice" href="data:image/png;base64,{base64.b64encode(b.getvalue()).decode()}"/>')
        s.t(x + w / 2 - 20, y + 34 + (s.k > 1) * 3, 'Câmera da ala, ao vivo', 'mono', round(24 * min(s.k, 1.4)), 'papel' if ativa else 'cinzae', 'middle'); s.botoes('camera', ativa, [('fechar', x + 8), ('minimizar', x + w - 92), ('maximizar', x + w - 50)], y + 4); s.f()
    def terminal(s, x, y, w, h, ls, ativa=False):
        s.g('janela_terminal'); s.nove('janela_terminal_' + ('ativa' if ativa else 'inativa'), x, y, w, h); s.t(x + 18, y + 31 + (s.k > 1) * 3, 'TremOS', 'mono', 24 if s.k == 1 else 34, 'papel' if ativa else 'cinzac'); s.botoes('terminal', ativa, [('minimizar', x + w - 152), ('maximizar', x + w - 102), ('fechar', x + w - 52)], y + 2)
        tm = round(24 * s.k)
        for i, l in enumerate(ls): s.t(x + 20, y + 58 + tm + round(34 * s.k) * i, l, 'mono', tm, 'parede' if l[0] == '$' else 'cinzac')
        s.f()
    def aviso(s, x, y, tit, txt, w=480, h=214):
        s.g('aviso_impressora'); s.nove('janela_impressora', x, y, w, h); s.solta('triangulo_aviso', x + 34, y + 14); s.t(x + 82, y + 36, 'Impressora', 'cond', 28, 'papel'); s.t(x + 28, y + 96, tit, 'cond', 30); s.t(x + 28, y + 132, txt, 'cond', 26, 'cinzae')
        s.nove('botao_neutro_normal', x + w - 180, y + h - 64, 136, 48); s.t(x + w - 112, y + h - 31, 'Fechar', tam=25, a='middle'); s.f()
    def recado(s, tit, txt, peca='recado_normal'):
        k = s.k; x, y, w, h = MEDIDAS['recado']
        if k > 1: x, w, h = 1256, 640, 104
        s.g('recado'); s.nove(peca, x, y, w, h); s.t(x + 34, y + (39 if k == 1 else 46), tit, 'cond', round(27 * k), 'linha'); s.t(x + 34, y + (74 if k == 1 else 88), txt, 'cond', round(24 * k) if k == 1 else 34, 'cinzae'); s.canto('aviso_fechar_normal', x + w - 56, y + 8); s.f()

    # ------------------------------------------------ barra
    def barra(s, janelas, objetos=(('gravador', 'normal'), ('impressora', 'normal')), trav=0, graus=30, bat=99, hora='09:04', canto='normal'):
        """janelas: (miniatura, nome, estado, quantidade de caos)."""
        k = s.k; M = MEDIDAS; s.g('barra'); s.nove('barra_unica', 0, 980, 1920, 100); x, y, w, h = M['comecar']
        s.nove('comecar_normal', x - 6, y - 6, w + 12, h + 12); t = 26 if k == 1 else 37; s.t(x + w - (12 if k == 1 else w / 2), y + 38 + t * .35, 'Começar', 'cond', t, 'papel', 'end' if k == 1 else 'middle')
        if k == 1: s.canto('trenzinho', x + 8, y + 21, .86)
        x = M['bandeja']; ls = [140 if n == 'impressora' else 84 for n, _ in objetos]; w = sum(ls) + 12; s.nove('bandeja_dos_objetos', x, 992, w, 76); s.n_objetos = []
        xo = x + 6
        for (n, e), l in zip(objetos, ls): s.n_objetos.append((n, e, xo + l / 2)); xo += l
        ini = x + w + 12; fim = M['travamento'] - 12; n = len(janelas); vao = 6 if n < 6 else 4; lb = min(204, (fim - ini - vao * (n - 1)) // n); t = 26 if k == 1 else 34; com_nome = lb >= 56 + max(larg(j[1], 'cond', t) for j in janelas) + 12
        if not com_nome: lb = min(lb, 76)
        for i, (m, nome, e, q) in enumerate(janelas):
            xb = ini + i * (lb + vao); pc = f'tarefa_{e}_normal'; s.nove(pc, xb, 992, lb, 76); tx = PE[pc]['mais']['texto']; caos = q and not com_nome
            s.solta('mini_' + m, xb + (32 if com_nome else lb / 2), 1026 if not caos else 1040, 1 if not caos else .86)
            if com_nome: s.t(xb + 60, 1026 + t * .35, nome, 'cond', t, tx)
            if q: ws = 34 + larg(str(q), 'cond', 26) + 14; s.nove('selo_do_caos', xb + lb - ws + (-4 if com_nome else (ws - lb) / 2), 984, ws, 34); s.t(xb + lb - ws + (-4 if com_nome else (ws - lb) / 2) + 34, 1010, str(q), 'cond', 26, 'papel')
        # travamento
        x = M['travamento']; cara = 'bem' if trav < 35 else 'suando' if trav < 60 else 'mal' if trav < 100 else 'travado'; s.canto('travamento_cara_' + cara, x, 1006); X = x + 62; W = 212
        if k == 1: s.t(X, 1016, 'TRAVAMENTO', 'cond', 23, 'papel')
        s.t(X + W, 1018, f'{trav}%', 'cond', 30 if k == 1 else 40, 'papel', 'end')
        s.nove('travamento_trilho', X, 1028, W, 40); c = 'critico' if trav >= 85 else 'alto' if trav >= 60 else 'normal'
        if trav: s.nove('travamento_cheio_' + c, X + 6, 1034, max(18, (W - 12) * trav / 100), 28)
        [s.solta('travamento_marca', X + 6 + (W - 12) * m, 1048, .87) for m in (.6, .85)]
        s.canto('pausa_normal', M['pausa'], 1000); x = M['medidores']; t = 30 if k == 1 else 38
        s.solta('termometro_' + ('frio' if graus < 35 else 'normal' if graus < 60 else 'quente') + '_menor', x + 25, 1010); s.solta('bateria_' + ('cheia' if bat > 60 else 'meia' if bat > 30 else 'baixa' if bat > 10 else 'critica') + '_menor', x + 27, 1052)
        s.t(x + 58, 1010 + t * .35, f'{graus} °C' if k == 1 else f'{graus}°', 'cond', t, 'papel'); s.t(x + 58, 1052 + t * .35, f'{bat}%', 'cond', t, 'papel')
        x = M['relogio']; s.nove('relogio_normal', x, 986, 134, 88); s.t(x + 67, 1016 + (k > 1) * 2, 'SEXTA', 'cond', 25 if k == 1 else 32, 'papel', 'middle'); s.t(x + 67, 1059 + (k > 1) * 3, hora, 'cond', 46 if k == 1 else 48, 'amarelo', 'middle')
        s.canto('mostrar_area_' + canto, M['canto'], 980)
        for n, e, xo in s.n_objetos: s.solta(f'objeto_{n}_{e}', xo, 1020 if n != 'impressora' else 1014)
        s.f()
    def solta_peca(s, x, y, nome, icone='item_pagina_normal'):
        k = s.k; w = 96 + larg(nome, 'cond', 28 * k) + 22; s.g('peca_solta'); s.nove('brilho_peca', x, y, w, 84); s.nove('peca_solta', x, y, w, 84); s.solta(icone, x + 48, y + 42, .84); s.t(x + 92, y + 51, nome, 'cond', 28 * k); s.f()
    def seta(s, x, y): s.g('cursor'); s.solta('cursor_seta', x, y); s.f()

GER = ('seu_geraldao', 'Seu Geraldão', 'do_chefe'); TOE = ('toezim', 'Tõezim', 'destaque'); ZE = ('ze', 'Zé Eficiência', 'dos_outros'); MIN = ('minino', 'Minino', 'dos_outros'); TIAO = ('seu_tiao', 'Seu Tião', 'dos_outros')
def janelas(email='ativa', chat='aberta', camera='aberta', terminal='minimizada', q=0): return [('email', 'E-mail', email, q), ('chat', 'Chat', chat, 0), ('camera', 'Câmera', camera, 0), ('terminal', 'Terminal', terminal, 0)]
E, C, K = MEDIDAS['email'], MEDIDAS['chat'], MEDIDAS['camera']
def cena_a():
    s = Tela('a-primeira-sexta'); s.mesa(); s.email(*E, []); s.chat(*C, [(*GER, 'Preciso daquele trem até as 18h, sô.'), (*GER, 'Me manda por e-mail, sô.')], responder=False)
    s.menu(); s.barra(janelas()[:2]); s.seta(980, 560); s.salva()
FALAS = [(*GER, 'Cê não me mandou aquele e-mail, sô.'), (*TOE, 'Chefe, cê tá ocupado?'), (*MIN, 'Devo tirar o boné? Eu não tenho boné.')]
def cena_b(k=1):
    s = Tela('b-sexta-comum' if k == 1 else 'e-texto-150', k); s.mesa(); s.camera(*K); s.chat(*C, FALAS if k == 1 else FALAS[:2]); w = TEXTO1.split()
    s.email(*E, w if k == 1 else w[8:], rolar=0 if k == 1 else .62); s.menu(); s.barra(janelas(), trav=13, graus=34, bat=78, hora='11:27'); s.seta(700, 640); s.salva()
def cena_c():
    s = Tela('c-uso-de-pc'); s.mesa(lugares={'calculadora': (14, 1)}); s.email(300, 72, 1230, 800, TEXTO1.split(), ativa=False)
    s.terminal(28, 500, 470, 300, ['$ echo uai', 'uai', '$ kill reuniao', 'A reunião voltou.', '$ date', 'sexta-feira, ainda']); s.chat(1040, 380, 700, 500, FALAS, ativa=True)
    s.g('puxar'); s.solta('puxar_canto_sobre', 1740, 880); s.f(); s.menu(); s.barra(janelas('aberta', 'ativa', 'minimizada', 'aberta'), trav=22, graus=36, bat=64, hora='13:40'); s.seta(1742, 880); s.salva()
def cena_d():
    s = Tela('d-aperto-do-final-7'); s.mesa(); s.camera(*K, humor='medo'); s.chat(*C, FALAS[1:])
    s.email(*E, ['Prezado', 'doutor', 'Geraldão,', 'segue', ('buraco',), 'anexo,', 'de', 'novo,', 'o', ('fogo', 'mesmo'), 'relatório', 'dos', 'trem', 'de', 'sempre.', 'Nada', 'mudou.', 'Aguardo', 'o', 'seu', ('fogo', 'ok.'), 'Atenciosamente,', 'a', 'Gerência.'])
    s.aviso(1060, 520, 'Sem ciano', 'Falta ciano.'); s.aviso(1100, 578, 'Ainda sem ciano', 'Fechar o aviso não produz ciano.'); s.aviso(1140, 636, 'Sobre o preto', 'Seu texto é preto. Mesmo assim, ciano.')
    s.recado('Fila de impressão', '1 documento: ultima_pagina.pdf'); s.menu(); s.barra(janelas(q=2), objetos=(('gravador', 'normal'), ('impressora', 'chamas')), trav=71, graus=64, bat=41, hora='15:46')
    s.solta_peca(440, 846, 'ultima_pagina.pdf'); s.seta(860, 900); s.salva()
CHEIA = [('email', 'E-mail', 'ativa', 3), ('chat', 'Chat', 'aberta', 0), ('camera', 'Câmera', 'caos', 1), ('terminal', 'Terminal', 'minimizada', 0), ('fila', 'Fila', 'aberta', 0), ('player', 'Jogo', 'minimizada', 0), ('lixeira', 'Lixeira', 'aberta', 0), ('previsao', 'Previsão', 'aberta', 0)]
def cena_barra():
    """A barra em quatro situações, uma embaixo da outra, no tamanho real."""
    s = Tela('barra-cheia'); s.ret(0, 0, 1920, 1080, 'carpetes'); OBS = [('gravador', 'normal'), ('planilha_2', 'normal'), ('teclado', 'normal'), ('impressora', 'chamas'), ('estreito', 'normal'), ('ze', 'normal')]
    for i, (nome, f) in enumerate((('Tudo cheio: 6 objetos e 8 janelas, só o desenho', lambda: s.barra(CHEIA, OBS, 71, 64, 41, '15:46')), ('Tudo cheio, com o texto a 150%', lambda: s.barra(CHEIA, OBS, 100, 64, 9, '16:12')),
                                  ('Hoje: 2 objetos e 4 janelas, com caos escondido no chat', lambda: s.barra([('email', 'E-mail', 'ativa', 0), ('chat', 'Chat', 'caos', 12), ('camera', 'Câmera', 'aberta', 0), ('terminal', 'Terminal', 'minimizada', 0)], trav=88, graus=41, bat=23, hora='16:02')),
                                  ('Área de trabalho à mostra: tudo minimizado', lambda: s.barra(janelas('minimizada', 'minimizada', 'minimizada'), trav=5, hora='09:40', canto='ligado')))):
        s.k = 1.5 if i == 1 else 1; s.t(24, 80 + 262 * i, nome, 'cond', 32, 'amarelo'); s.o.append(f'<g transform="translate(0 {-980 + 140 + 262*i})">'); f(); s.o.append('</g>')
    s.salva()
def cena_minimo(k):
    """As janelas no menor tamanho permitido: nada pode sair cortado."""
    s = Tela('tamanho-minimo' + ('' if k == 1 else '-150'), k); s.mesa([]); m = MINIMOS[k]
    s.email(24, 60, *m['email'], ['Aguardo', 'o', 'seu', 'ok.']); s.chat(24 + m['email'][0] + 30, 60, *m['chat'], FALAS[1:2], ativa=True); s.camera(24, 960 - m['camera'][1], *m['camera'], ativa=True)
    s.terminal(24 + m['email'][0] + 30, 960 - m['terminal'][1], *m['terminal'], ['$ kill reuniao', 'A reunião voltou.', '$ date'][:3], ativa=True); s.menu(); s.barra(janelas()); s.salva()
MINIMOS = {1: dict(email=(640, 420), chat=(460, 320), camera=(500, 270), terminal=(440, 190)), 1.5: dict(email=(860, 540), chat=(560, 400), camera=(620, 326), terminal=(520, 250))}
def reduz():
    ns = sorted(n[:-4] for n in os.listdir(AQUI + '/provas') if n.endswith('.svg') and n[1] == '-'); o = Image.new('RGB', (980, 20 + 290 * len(ns)), '#' + T['cinza'])
    for i, n in enumerate(ns):
        m = Image.open(f'{AQUI}/provas/{n}.png').convert('RGB').resize((480, 270), Image.LANCZOS); o.paste(m, (5, 10 + 290 * i)); o.paste(m.convert('L').convert('RGB'), (495, 10 + 290 * i))
    o.save(AQUI + '/provas/reduzidas-e-cinza.png', optimize=True)
if __name__ == '__main__':
    os.makedirs(AQUI + '/provas', exist_ok=True)
    if sys.argv[1:] == ['reduz']: reduz()
    else: cena_a(); cena_b(); cena_c(); cena_d(); cena_b(1.5); cena_barra(); cena_minimo(1); cena_minimo(1.5); print('provas montadas')
