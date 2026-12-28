# Peças da interface
Prontas para importar na Unity. `folha.png` mostra tudo no tamanho real, com o nome de cada peça. Regras visuais: `docs/design/arte.md`.

**Refazer:** `bash refaz.sh`, cerca de 10 segundos. Ele também confere: margens que deformam, tinta fora da peça, brilho do fogo e contraste do texto dos botões. `bash refaz.sh so-folhas` pula as provas.

| Arquivo | O que é |
|---|---|
| `desenha.py` | A origem. Mude aqui: o `refaz.sh` reescreve os SVG |
| `svg/*.svg` | Uma folha por assunto, um grupo por peça, com o nome dela |
| `png/*.png` | O que entra na Unity. Fundo transparente |
| `pecas.json` | Onde está cada peça, tamanho, pivô, margens das fatias e sequências do fogo |
| `provas/` | `lado-a-lado.png` (tela-alvo e montagem), `tela.png`, `esticar.png`, `atualizacao.png`, `menus.png`. Não importar |

## Como ler o `pecas.json`
- Medidas em px de 1920x1080. `x`, `y` e `pivo` contam do canto **de cima**, à esquerda. A Unity conta de baixo: `y da Unity = altura da folha - y - altura`, e o pivô normalizado é `(pivo_x / largura, 1 - pivo_y / altura)`.
- `fatias`: o que não estica. Na Unity, a ordem da borda é esquerda, baixo, direita, cima. Nunca use a peça menor que a soma das margens.
- `folga`: sombra e foco em volta da janela. Uma janela de 916x640 pede um sprite de 946x672, 10 px para a esquerda e 10 para cima. O clique vale só na janela, não na folga.
- `area`: onde vai o conteúdo. `barra` e `rodape`: altura da faixa de título e da de baixo. `texto`: cor do texto naquele estado do botão.
- `sequencias`: quadros e velocidade. Fogo a 10 quadros por segundo, fumaça a 8. Com "Menos movimento", use só o quadro 0.
- Importar: Sprite múltiplo, sem mipmap, sem compressão, filtro bilinear, tamanho máximo 2048.

## Como usar
- **Ícones:** todos em 160x160, com pivô no centro. O desenho ocupa uns 72 px; a sobra é para inclinar, para a sombra e para o fogo. A área de clique é de 88x84, no centro; a da impressora, 134x112.
- **Estados:** `_normal`, `_mao` (inclinado, borda clara e sombra), `_chamas`, `_indisponivel` (cinza e ampulheta). Alvo não tem `_mao`, porque não se pega. As peças que vão para o e-mail (`item_*`) têm só `_normal` e `_mao`.
- **Foco:** quatro cantos grossos, iguais em toda parte. Para o que não tem versão própria, use a peça `foco` por cima.
- **Caos ou piada:** `aviso_caos` e `janela_impressora` levam sempre o `triangulo_aviso`. `aviso_piada` é cinza, sem sombra e sem triângulo.
- **`bolinhas_apagadas` e `comecar_enfeite`** são para quando não há função. As versões acesas e com estados só valem se funcionarem.
- **Travamento:** o recheio ganha uma listra no alto e duas no crítico; a carinha muda junto. Assim se lê sem cor.
- **Fogo:** `fogo_faixa` emenda na horizontal: repita a peça e corte na largura da janela. `fogo_palavra` fica sobre `palavra_queimada_*`.
- **Atualização:** barra do Trenux é uma letra por vez (`trenux_letra_*`, 20 px cada). Nas outras, estique `*_cheio` dentro da `area` do trilho. Texto, inclusive o preço, é da interface.
- **O nome das folhas não muda, mas a posição das peças muda** quando entra peça nova. Importe sempre pelo `pecas.json`, pelo nome.

## Origem e licença
Desenhado por Claude (IA) em 28/12/2026, em SVG escrito por código. Reaproveita `arte/interface/icones/`, `arte/personagens/` e `arte/abertura/marcas/`. Nada de terceiros. O dentro da câmera nas provas é só ilustração; no jogo vem de `arte/camera/`.
