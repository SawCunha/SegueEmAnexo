# Retomada
Parada em 2026-12-29, por pedido do usuário: os agentes em curso terminaram e nenhum novo foi aberto.

## Situação
- **No jogo:** janelas como num PC (T014), finais na sorte (T018), painel F8 (T017) e os consertos C001 e C002. Todos em `review`: falta o usuário jogar e dizer se ficou bom.
- **Planejado, sem código:** almoço das 12h às 13h (T019) e menos repetição com acasos (T020). Planos em `versions/v0.1.0/plans/`, desenho em `M001.md`, dados prontos em `M001-dados/`.
- **Desenhado, sem código:** área de trabalho nova (T016), em `arte/interface/area-de-trabalho/`.

## Como continuar
1. Ler o que o usuário anotou com o F8 e o que disse da partida.
2. T019-P1; depois T019-P2, T020-P1 e T020-P2 lado a lado; depois T019-P3 e T020-P3. A ordem e as regras estão em `M001.md`, "Ondas".
3. Aplicar o desenho da T016.
4. Pendências pequenas: a peça ou uma placa cobre parte do recado; história rolando no álbum; easter eggs que disputam clique com os botões; opções de qualidade (T005); som da valsa; o build de Windows ainda é o de 28/12.

## Cuidados
- Se `SubirAjuda()` (T020) for chamado fora de `Passar`, o evento se apaga e o alvo não vai para o save.
- PlayMode roda na conversa principal, em partes ao mesmo tempo; agentes não rodam.
- Cópias de trabalho em `~/.cache/segue-em-anexo/`: as da T014 e da T018 já foram juntadas.
