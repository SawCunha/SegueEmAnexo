#!/usr/bin/env python3
"""Traz de arte/ as peças que só o álbum usa; as molduras cheias e a lupa da pista são as da tela de fim. Rode de novo quando a arte mudar:
    python3 jogo/Ferramentas/copia_album.py [pasta arte]"""
from copia_som_e_finais import pecas
import copia_som_e_finais

ALBUM = [('.album-moldura--vazia', 'moldura_vazia'), ('.album-interrogacao', 'interrogacao'), ('.album-assistir', 'assistir')]

if __name__ == '__main__':
    pecas(ALBUM, 'Album', 'PecasDoAlbum.uss')
    uss = f'{copia_som_e_finais.JOGO}/Jogo/Album/PecasDoAlbum.uss'
    texto = open(uss).read().replace('copia_som_e_finais.py', 'copia_album.py')
    open(uss, 'w').write(texto)
    print('pronto')
