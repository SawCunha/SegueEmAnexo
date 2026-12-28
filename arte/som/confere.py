#!/usr/bin/env python3
"""Lê os OGG prontos, mede tudo de novo, escreve sons.json e a tabela medidas.txt. Para com erro se algo sair da regra."""
from nucleo import *
G = 'Efeitos'; MU = 'Música'
# nome: (grupo de volume, família, volume sugerido, uso)
USO = {
 'pegar': (G, 'mão', .8, 'Agarrar ícone, arquivo ou janela'), 'soltar': (G, 'mão', .8, 'Soltar com calma'), 'arremessar': (G, 'mão', .9, 'Soltar em movimento'),
 'quicar': (G, 'pancada', .7, 'Bater na borda da tela'), 'acertar': (G, 'pancada', 1, 'Arremesso no alvo'), 'errar': (G, 'pancada', .7, 'Arremesso que não deu em nada'),
 'tecla': (G, 'tecla', .7, 'Uma por letra do e-mail; sortear sem repetir a última'), 'figurinha': (G, 'mão', .6, 'Figurinha colando; no máximo 4 ao mesmo tempo'),
 'peca_encaixa': (G, 'marco', 1, 'Peça entra no buraco do e-mail'), 'caos_resolvido': (G, 'marco', .9, 'Caos resolvido, menos 10% na barra'),
 'alarme_1': (G, 'alarme', .7, 'Travamento em 60%: uma vez a cada 10 s'), 'alarme_2': (G, 'alarme', .6, 'Travamento em 85%: enquanto durar'),
 'fogo': (G, 'laço', .5, 'Janela em chamas; um só laço, volume sobe com o número de janelas'), 'ventoinha': (G, 'laço', .4, 'Computador; subir o tom de 1,0 a 1,3 com o travamento'),
 'aviso': (G, 'marco', .8, 'Janela de aviso ou caos novo'), 'puxao_comeca': (G, 'marco', .9, 'O cursor do chefe agarra a peça'), 'puxao_laco': (G, 'laço', .8, 'Enquanto o chefe puxa'),
 'deja_vu': (G, 'marco', .9, 'A tela falha por 1 s e a peça sai REPRISE'), 'icone_cai': (G, 'mão', .8, 'Feriado: ícone caindo sozinho'), 'hora_18h': (G, 'marco', 1, 'O relógio chega às 18h'),
 'feriado_ambiente': (G, 'ambiente', 1, 'Feriado: entra no lugar da música, em 3 s'),
 'ui_passar': (G, 'interface', .7, 'Cursor ou seleção passa por um botão'), 'ui_clicar': (G, 'interface', .9, 'Confirmar'), 'ui_voltar': (G, 'interface', .9, 'Voltar, Esc'), 'ui_erro': (G, 'interface', .9, 'Não dá para fazer isso'),
 'conquista_comum': (G, 'prêmio', .8, 'As duas primeiras notas do tema'), 'conquista_incomum': (G, 'prêmio', .8, 'Quatro notas do tema'), 'conquista_rara': (G, 'prêmio', .8, 'Carimbo, harpa e harmônio'), 'conquista_muito_rara': (G, 'prêmio', .8, 'Rufo, cortejo inteiro e harpa'),
 'moldura_nova': (G, 'prêmio', .9, 'Final novo pendurado no álbum'),
 'musica_menu': (MU, 'música', .7, 'Menu, álbum e opções'), 'musica_fim': (MU, 'música', .7, 'Tela de fim'),
 'musica_partida_1_expediente': (MU, 'música', .5, 'Partida: sempre'), 'musica_partida_2_acumulo': (MU, 'música', .5, 'Partida: entra de 30% a 60% de travamento'), 'musica_partida_3_pane': (MU, 'música', .5, 'Partida: entra de 60% a 85% de travamento')}
for s, n in (('uaindows', 'Uaindows'), ('queijintosh', 'Queijintosh'), ('trenux', 'Trenux')):
    USO |= {s+'_inicio': (G, 'atualização', .8, 'A janela da atualização abre'), s+'_andamento': (G, 'atualização', .6, 'Barra andando ou senha esperando'), s+'_recusada': (G, 'atualização', .8, 'Senha errada; até 5 vezes na mesma atualização'), s+'_aceita': (G, 'atualização', .8, 'A senha passou ou a barra encheu')}
PARTES = dict(alarme_2=4, puxao_laco=3, uaindows_andamento=2, queijintosh_andamento=4, trenux_andamento=4, musica_menu=24, musica_fim=12, musica_partida_1_expediente=32, musica_partida_2_acumulo=32, musica_partida_3_pane=32)
INICIO = lambda x: float(abs(np.atleast_2d(x)[:, 0]).max()); FIM = lambda x: float(abs(np.atleast_2d(x)[:, -1]).max())
if __name__ == '__main__':
    fam = json.load(open(RASC + 'efeitos.json')) | json.load(open(RASC + 'musica.json')); lista, linhas, erros, vistos = [], [], [], set(); tot = 0
    cab = f"{'arquivo':<32}{'família':<13}{'seg':>7}{'pico dB':>9}{'LUFS':>7}  emenda (só laço)"
    for base, (grupo, familia, vol, uso) in USO.items():
        arqs = [n for n in fam if n == base or (n.startswith(base + '_') and n[len(base)+1:].isdigit())]; laco = fam[arqs[0]]['laco'] if arqs else False
        if not arqs: erros.append(base + ': sem arquivo'); continue
        for n in arqs:
            vistos.add(n); f = SAI + n + '.ogg'; tam = os.path.getsize(f); tot += tam; x = le(f); p, v = pico(x), volume(x, laco); txt = ''
            if tam == 0: erros.append(n + ': 0 byte')
            if p > -3: erros.append(f'{n}: pico {p:.1f}')
            alvo = RASC + n + '.wav'
            dif = x.shape[-1] - wave.open(alvo).getnframes()
            if dif and (laco or not -128 <= dif <= 2000): erros.append(f'{n}: o OGG tem {dif} pontos a mais que o original')      # laço tem de ser exato
            if laco:
                e = emenda(x, PARTES.get(n, 0)); txt = f"salto {e['salto']:.2f}  curva {e['curva']:.2f}  degrau {e['degrau_db']:.1f} (outros até {e['degrau_igual_db']:.1f})"
                if max(e['salto'], e['curva']) > 1.5 or e['degrau_db'] > e['degrau_igual_db']+1: erros.append(n + ': emenda ' + txt)
            elif max(INICIO(x), FIM(x)) > .03: erros.append(f'{n}: ponta em {INICIO(x):.3f} / {FIM(x):.3f}')
            linhas.append((familia, v, f'{n:<32}{familia:<13}{x.shape[-1]/SR:>7.2f}{p:>9.1f}{v:>7.1f}  {txt}'))
        lista.append(dict(nome=base, grupo=grupo, familia=familia, uso=uso, volume=vol, laco=laco, variacoes=len(arqs), arquivos=[n + '.ogg' for n in arqs]))
    erros += [n + ': fora do sons.json' for n in fam if n not in vistos] + [f + ': sobrando na pasta' for f in os.listdir(SAI) if f[:-4] not in fam]
    s = sum(le(SAI + n + '.ogg') for n in fam if n.startswith('musica_partida')); p = pico(s); e = emenda(s, 32); res = f'as três camadas da partida juntas: pico {p:.1f} dB, {volume(s, True):.1f} LUFS, salto {e["salto"]}, curva {e["curva"]}, degrau {e["degrau_db"]} (outros até {e["degrau_igual_db"]})'
    if p > -3: erros.append('camadas juntas: pico ' + str(p))
    json.dump(dict(leia='volume = ponto de partida, de 0 a 1. As três camadas da partida têm o mesmo tamanho e começam juntas.', sons=lista), open(AQUI + '/sons.json', 'w'), ensure_ascii=False, indent=1)
    t = '\n'.join([cab] + [l for _, _, l in linhas] + ['', res, f'{len(linhas)} arquivos, {len(lista)} sons, {tot/1e6:.2f} MB em para-unity/', 'ERROS: ' + ('; '.join(erros) or 'nenhum')]); open(AQUI + '/medidas.txt', 'w').write(t + '\n'); print(t); sys.exit(bool(erros))
