---
id: T012
status: done
milestone: E01
skills: create-ui, gd-narrativa
created: 2026-12-28
---
# T012 Botões do sistema com funções sem sentido

## Resultado
Todo botão da tela responde ao clique com algo absurdo, e nenhum estraga a partida.

## Pronto quando
- [x] Dado qualquer botão, menu ou indicador da área de trabalho, quando clico, então algo acontece em até 0,1 s
- [x] Dado o mesmo botão clicado várias vezes, quando insisto, então a resposta muda
- [x] Dada qualquer resposta aberta, quando quero me livrar dela, então ela fecha com um clique e se arrasta pelo título

## Contexto
`docs/design/playtests/2026-12-28-autor-primeira-versao.md`.

## Evidência
2026-12-28, repetido depois de juntar com o álbum: 576 testes EditMode (20 só a pedido) e 98 PlayMode, nenhuma falha. São 33 botões, com 3 ou 4 passos cada, e 7 respostas que dependem de outro botão. A mesma semente, com e sem cliques, dá a mesma sexta. Textos lidos e aceitos; ficam em `Resources/Dados/botoes.json`.

**Pendências**
- Os menus de TremOS, Arquivo, Editar e Começar abrem à direita da faixa dos ícones, longe do título. Devem abrir embaixo dele, por cima dos ícones.
- Relógio, terminal, impressora, anúncio e Zé também servem a easter eggs: falta dizer quem responde primeiro.
