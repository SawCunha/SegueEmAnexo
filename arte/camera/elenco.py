"""Quem está na câmera, em que ordem desenha e onde cada peça gira.
Coordenadas de pivô: as do SVG de cada personagem. Fonte: 'p' = ../personagens/<nome>.svg, 'c' = originais/<nome>-camera.svg."""
def L(nome, pai, pivo, inicial, **var): return dict(nome=nome, pai=pai, pivo=pivo, inicial=inicial, var=var)
def P(*g, sem=()): return ('p', list(g), list(sem))
def C(*g): return ('c', list(g), [])
def cs(prefixo, *nomes): return {f'{prefixo}_{n}': C(f'{prefixo}_{n}') for n in nomes}

# peças do cenário: nome -> pivô na cena de 1220x540
CENA = dict(parede=(610, 270), ceu_manha=(142, 114), ceu_tarde=(142, 114), ceu_noite=(142, 114), janela=(142, 114), folhinha=(320, 50), buraco=(505, 90),
    quadro=(505, 36), tv=(738, 6), tv_apagada=(738, 82), tv_jogo=(738, 82), ar=(945, 36), ar_el_nino=(945, 36), ar_la_nina=(945, 36), vao=(1135, 398),
    porta=(1200, 240), sua_mesa=(1066, 548), sua_caneca=(1162, 456), chamas_a=(610, 560), chamas_b=(610, 560), luz_fogo=(610, 270), escuro=(610, 270),
    susto=(0, 0), zzz=(0, 0), suor=(0, 0), fumaca=(0, 0))

ELENCO = {
 'mimosa': dict(escala=.40, pe=(560, 740), posicao=(652, 466), lugares=[
    L('sombra', None, (560, 748), 'sombra', sombra=P('sombra_chao')),
    L('rabo', 'corpo', (862, 300), 'rabo', rabo=P('rabo')),
    L('corpo', None, (560, 740), 'corpo', corpo=P('pernas_tras', 'ubere', 'corpo', 'pernas_frente')),
    L('cabeca', 'corpo', (320, 340), 'cabeca', cabeca=P('cabeca', sem=('olhos', 'boca', 'samambaia'))),
    L('olhos', 'cabeca', (254, 236), 'olhos_base', **cs('olhos', 'base', 'abertos', 'fechados')),
    L('pupilas', 'cabeca', (254, 248), 'pupilas', pupilas=C('pupilas')),
    L('boca', 'cabeca', (250, 418), 'boca_parado', **cs('boca', 'parado', 'rumina', 'muuu')),
    L('samambaia', 'cabeca', (196, 420), 'samambaia', samambaia=P('samambaia'))]),
 'cidinha': dict(escala=.40, pe=(300, 900), posicao=(896, 488), lugares=[
    L('sombra', None, (300, 908), 'sombra', sombra=P('sombra_chao')),
    L('cabelo_tras', 'cabeca', (298, 480), 'cabelo_tras', cabelo_tras=P('cabelo_tras')),
    L('pernas', None, (300, 900), 'pernas', pernas=P('pernas')),
    L('corpo', None, (300, 800), 'corpo', corpo=P('corpo')),
    L('braco_D', 'corpo', (238, 540), 'braco_D', braco_D=P('braco_D')),
    L('braco_E', 'corpo', (362, 540), 'braco_E_anota', braco_E_aceno=P('braco_E'), **cs('braco_E', 'anota', 'rosto', 'baixo')),
    L('cabeca', 'corpo', (298, 486), 'cabeca', cabeca=P('cabeca', sem=('olhos', 'oculos', 'boca', 'corrente'))),
    L('olhos', 'cabeca', (296, 378), 'olhos_base', **cs('olhos', 'base', 'tedio', 'susto', 'alegria')),
    L('pupilas', 'cabeca', (296, 385), 'pupilas', pupilas=C('pupilas')),
    L('oculos', 'cabeca', (296, 370), 'oculos', oculos=P('oculos', 'corrente')),
    L('boca', 'cabeca', (298, 444), 'boca_parado', **cs('boca', 'parado', 'reta', 'alegria', 'o'))]),
 'seu-geraldao': dict(escala=.36, pe=(380, 790), posicao=(1128, 466), lugares=[
    L('pernas', None, (380, 790), 'pernas', pernas=P('pernas')),
    L('corpo', None, (380, 720), 'corpo', corpo=P('corpo')),
    L('braco_D', 'corpo', (172, 436), 'braco_D', braco_D=P('braco_D')),
    L('braco_E', 'corpo', (590, 436), 'braco_E_dedo', braco_E_dedo=P('braco_E'), **cs('braco_E', 'baixo', 'mouse')),
    L('cabeca', 'corpo', (382, 380), 'cabeca', cabeca=P('cabeca', sem=('olhos', 'sobrancelhas', 'boca', 'bigode', 'nariz', 'suor'))),
    L('boca', 'cabeca', (384, 340), 'boca_manda', boca_manda=P('boca'), **cs('boca', 'tremida', 'alegria', 'o')),
    L('olhos', 'cabeca', (380, 200), 'olhos_base', **cs('olhos', 'base', 'susto', 'alegria')),
    L('pupilas', 'cabeca', (380, 210), 'pupilas', pupilas=C('pupilas')),
    L('sobrancelhas', 'cabeca', (380, 160), 'sobrancelhas_bravo', sobrancelhas_bravo=P('sobrancelhas'), **cs('sobrancelhas', 'medo')),
    L('bigode', 'cabeca', (381, 310), 'bigode', bigode=P('bigode', 'nariz'))]),
 'toezim': dict(escala=.44, pe=(308, 900), posicao=(424, 508), lugares=[
    L('sombra', None, (310, 906), 'sombra', sombra=P('sombra_chao')),
    L('pernas', None, (308, 900), 'pernas', pernas=P('pernas')),
    L('corpo', None, (308, 700), 'corpo', corpo=P('corpo')),
    L('braco_D', 'corpo', (250, 500), 'braco_D', braco_D=P('braco_D')),
    L('cabeca', 'corpo', (312, 390), 'cabeca', cabeca=P('cabeca', sem=('olhos', 'sobrancelhas', 'boca', 'nariz', 'bone'))),
    L('olhos', 'cabeca', (314, 232), 'olhos_base', **cs('olhos', 'base', 'susto', 'tedio', 'alegria')),
    L('pupilas', 'cabeca', (314, 234), 'pupilas', pupilas=C('pupilas')),
    L('nariz', 'cabeca', (314, 270), 'nariz', nariz=P('nariz')),
    L('boca', 'cabeca', (314, 350), 'boca_parado', boca_alegria=P('boca'), **cs('boca', 'parado', 'reta', 'o', 'medo')),
    L('cabelo', 'cabeca', (312, 180), 'cabelo', cabelo=C('cabelo_amassado')),
    L('bone', 'cabeca', (312, 180), 'bone', bone=P('bone')),
    L('braco_E', 'corpo', (374, 500), 'braco_baixo', braco_dedo=P('braco_E'), **cs('braco', 'baixo', 'meio', 'alto', 'peito')),
    L('caneca_pro', 'braco_E', (510, 400), None, caneca_pro=C('caneca_pro')),
    L('brilho', 'caneca_pro', (510, 340), None, brilho=C('brilho'))]),
 'minino': dict(escala=.44, pe=(258, 720), posicao=(752, 524), lugares=[
    L('sombra', None, (258, 728), 'sombra', sombra=P('sombra_chao')),
    L('pernas', None, (258, 720), 'pernas', pernas=P('pernas')),
    L('corpo', None, (258, 630), 'corpo', corpo=P('corpo')),
    L('cracha', 'corpo', (258, 440), 'cracha', cracha=P('cracha')),
    L('fogo', 'cabeca', (262, 175), 'fogo', fogo=P('fogo')),
    L('cabeca', 'corpo', (258, 430), 'cabeca', cabeca=P('cabeca', sem=('fogo', 'olhos', 'boca'))),
    L('olhos', 'cabeca', (259, 314), 'olhos_base', **cs('olhos', 'base', 'susto', 'tedio', 'alegria', 'dormindo')),
    L('pupilas', 'cabeca', (259, 318), 'pupilas', pupilas=C('pupilas')),
    L('boca', 'cabeca', (258, 386), 'boca_parado', boca_medo=P('boca'), **cs('boca', 'parado', 'reta', 'alegria', 'o', 'grito', 'dormindo')),
    L('braco_D', 'corpo', (196, 470), 'braco_D_baixo', braco_D_baixo=P('braco_D'), **cs('braco_D', 'alto')),
    L('braco_E', 'corpo', (322, 470), 'braco_E_baixo', braco_E_dedo=P('braco_E'), **cs('braco_E', 'baixo', 'alto'))]),
 'cadeira-7': dict(escala=.36, pe=(320, 806), posicao=(1016, 524), lugares=[
    L('base', None, (320, 806), 'base', base=P('base')),
    L('encosto', None, (320, 500), 'costas', frente=P('encosto', sem=('olhos', 'boca')), costas=C('costas')),
    L('olhos', 'encosto', (320, 260), None, **cs('olhos', 'base')),
    L('pupilas', 'encosto', (320, 278), None, pupilas=C('pupilas')),
    L('boca', 'encosto', (320, 380), None, boca_rancor=P('boca'), **cs('boca', 'alegria')),
    L('assento', None, (320, 590), 'assento', assento=P('assento')),
    L('bracos', None, (320, 500), 'bracos', bracos=P('bracos'))]),
 'seu-tiao': dict(escala=.44, pe=(410, 730), posicao=(188, 526), lugares=[
    L('cadeira', None, (394, 560), 'cadeira', cadeira=P('cadeira')),
    L('corpo', None, (394, 560), 'corpo', corpo=P('corpo', 'braco_E')),
    L('cabeca', 'corpo', (390, 380), 'cabeca', cabeca=P('cabeca', sem=('olhos', 'sobrancelhas', 'boca', 'nariz'))),
    L('olhos', 'cabeca', (390, 222), 'olhos_base', **cs('olhos', 'base', 'abertos', 'fechados')),
    L('pupilas', 'cabeca', (390, 234), 'pupilas', pupilas=C('pupilas')),
    L('sobrancelhas', 'cabeca', (390, 180), 'sobrancelhas', sobrancelhas=P('sobrancelhas')),
    L('nariz', 'cabeca', (390, 250), 'nariz', nariz=P('nariz')),
    L('boca', 'cabeca', (390, 322), 'boca_parado', boca_parado=P('boca'), **cs('boca', 'alegria', 'gole')),
    L('mesa', None, (410, 730), 'mesa', mesa=P('mesa')),
    L('plaquinha', 'mesa', (645, 560), 'plaquinha_3', plaquinha_3=P('plaquinha'), **cs('plaquinha', '2', '1', '0')),
    L('bolo', 'mesa', (410, 556), None, bolo=C('bolo')),
    L('braco_D', 'corpo', (226, 450), 'braco_D_caneca', braco_D_caneca=P('braco_D'), **cs('braco_D', 'gole'))]),
}
