#!/usr/bin/env python3
"""Traz de arte/ os sons, os vídeos das 18h e as peças do chat e da tela de fim. Só lê arte/. Rode de novo quando a arte mudar:
    python3 jogo/Ferramentas/copia_som_e_finais.py [pasta arte]
Vídeo só dos finais que estão em Dados/finais.json. A moldura é um quadro do próprio vídeo."""
import json, os, shutil, subprocess, sys
from PIL import Image
AQUI = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
ARTE = os.path.abspath(sys.argv[1]) if len(sys.argv) > 1 else os.path.dirname(AQUI) + '/arte'
JOGO = AQUI + '/Assets/SegueEmAnexo'; REC = JOGO + '/Resources'
MOLDURA = {1: 28.6, 3: 28.6, 4: 28.6, 6: 14.6, 7: 29.0}                    # o segundo do vídeo que vira a imagem do álbum
O = ARTE + '/interface/pecas'; D = json.load(open(O + '/pecas.json')); FOLHAS = {}

def pasta(p): os.makedirs(p, exist_ok=True); return p

def sons():
    destino = pasta(REC + '/Sons/Partida')
    dados = json.load(open(ARTE + '/som/sons.json'))
    for som in dados['sons']:
        for a in som['arquivos']: shutil.copyfile(f'{ARTE}/som/para-unity/{a}', f'{destino}/{a}')
    shutil.copyfile(ARTE + '/som/sons.json', REC + '/Dados/sons.json')

def finais():
    for nome in json.load(open(REC + '/Dados/finais.json')):
        n = int(nome[:2]); origem = f'{ARTE}/videos/final-{n:02}/para-unity/final-{n:02}'; destino = pasta(f'{REC}/Finais/{nome}')
        shutil.copyfile(origem + '.webm', destino + '/video-sem-rh.webm')
        shutil.copyfile(origem + '-som.ogg', destino + '/som-sem-rh.ogg')
        subprocess.run(['ffmpeg', '-v', 'error', '-y', '-ss', str(MOLDURA[n]), '-i', origem + '.webm', '-frames:v', '1', '-q:v', '2', destino + '/moldura-sem-rh.jpg'], check=True)

def corta(nome):
    p = D['pecas'][nome]; f = p['folha']
    if f not in FOLHAS: FOLHAS[f] = Image.open(f"{O}/{D['folhas'][f]['arquivo']}").convert('RGBA')
    return p, FOLHAS[f].crop((p['x'], p['y'], p['x'] + p['largura'], p['y'] + p['altura']))

CHAT = [('.fala-balao', 'bolha_dos_outros'), ('.fala--pergunta .fala-balao', 'bolha_destaque'), ('.fala--chefe .fala-balao', 'bolha_do_chefe'), ('.fala-retrato--cadeira-7', 'cadeira_7_normal')] + [
    (f".fala-retrato--{q}", f"retrato_{q.replace('-', '_')}") for q in ('toezim', 'cidinha', 'seu-tiao', 'minino', 'seu-geraldao', 'ze')]
FIM = [('.fim-moldura', 'moldura_sem_rh'), ('.fim-moldura--com-rh', 'moldura_com_rh'), ('.fim-moldura--extra', 'moldura_extra'), ('.fim-pista-desenho', 'pista'), ('.fim-balao', 'balao_fala'), ('.fim-ponta', 'balao_fala_ponta')]

def pecas(usos, onde, arquivo):
    destino = pasta(f'{JOGO}/Jogo/{onde}/Arte/Interface')
    uss = ['/* Gerado por jogo/Ferramentas/copia_som_e_finais.py, a partir de arte/interface/pecas/pecas.json. Não edite. */']
    for seletor, nome in usos:
        p, im = corta(nome); im.save(f'{destino}/{nome}.png', optimize=True)
        regra = f'    background-image: url("Arte/Interface/{nome}.png");\n'
        if 'fatias' in p:
            m = p['fatias']; regra += ''.join(f'    -unity-slice-{u}: {m[k]};\n' for u, k in (('left', 'esquerda'), ('top', 'cima'), ('right', 'direita'), ('bottom', 'baixo'))) + '    -unity-slice-scale: 1px;\n'
        uss.append(f'{seletor} {{\n{regra}}}')
    open(f'{JOGO}/Jogo/{onde}/{arquivo}', 'w').write('\n\n'.join(uss) + '\n')

def chefe():
    """Seu Geraldão responde "ok" no empate, e boceja na reprise. As peças são as da abertura, todas do mesmo tamanho."""
    A = ARTE + '/abertura/avisos/geraldao/'
    for nome, camadas in (('geraldao', 'corpo bracos cabeca olhos sobrancelhas boca_0 bigode'), ('geraldao-boceja', 'corpo bracos cabeca olhos_fechados sobrancelhas boca_3 bigode')):
        im = None
        for c in camadas.split():
            peca = Image.open(f'{A}{c}.png').convert('RGBA'); im = peca if im is None else Image.alpha_composite(im, peca)
        x0, y0, x1, y1 = im.getchannel('A').getbbox()
        if nome == 'geraldao': caixa = (x0, y0, x1, y1)
        im = im.crop(caixa); w = 560; h = round(im.height * w / im.width / 4) * 4
        im.resize((w, h), Image.LANCZOS).save(f"{pasta(REC + '/Fim')}/{nome}.png", optimize=True)

if __name__ == '__main__':
    sons(); finais(); chefe(); pecas(CHAT, 'Chat', 'PecasDoChat.uss'); pecas(FIM, 'Fim', 'PecasDoFim.uss')
    print('pronto')
