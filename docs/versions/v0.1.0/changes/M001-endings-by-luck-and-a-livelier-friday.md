---
id: M001
status: accepted
created: 2026-12-29
---
# M001 Finais na sorte e uma sexta mais viva

## Motivo
Playtest de 2026-12-29 (`docs/design/playtests/2026-12-29-group-dist-build.md`): jogo repetitivo, e nenhum final visto. O save mostra 6 sextas, uma com 30 arremessos ou mais, e nenhuma moldura.

## O que muda
**A. Finais na sorte.** Arremessar sem saber a receita leva a um final.
- O robô mostrou que o final se perde depois da combinação. Por isso, primeiro: a peça se anexa sozinha ao e-mail, com ou sem texto; o travamento não apaga a recompensa de quem já tem peça; e várias combinações juntas não acumulam caos demais.
- Cada final passa a ter duas ou três receitas, todas com graça. A original continua sendo a da história.
- Quem não combinou nada até o meio da tarde recebe ajuda crescente: a pista mostra o ícone e também o alvo, e perto do fim um arremesso que acerta algo abre um final que falta.
- Meta na primeira sexta, medida com robô: 60% de finais para quem arremessa ao acaso e quase não resolve nada, 80% para quem resolve metade, 85% para o cuidadoso. Quem não arremessa nada continua sem final, salvo o 9.

**B. Menos repetição.** Mais coisas aleatórias, e nem toda tarefa é "levar o ícone ao lugar".
- Cada sexta sorteia só parte dos caos, e nenhum volta igual no mesmo dia.
- Alguns problemas se resolvem de outro jeito: clicar, segurar, sacudir, arrumar.
- Entram acontecimentos aleatórios que ajudam ou atrapalham, sempre com piada.

**C. Almoço, das 12h às 13h.** A ala sai para comer e o computador fica sozinho com você: ele trava coisas ao acaso.
- Dura uns 67 segundos. Os caos do trabalho param de chegar, e não se perde por travamento nesse intervalo.
- Cada sexta sorteia algumas travadas de uma lista grande. Arremessar continua valendo.

## Opções vistas
1. **Não mudar:** mais pistas e texto de ajuda. Barato, mas não resolve o tédio nem o acerto na sorte.
2. **Só a parte A:** resolve o final, e a sexta continua repetitiva.
3. **A, B e C, nesta ordem (escolhida):** atende os quatro pontos do relato.

## Impacto
| Onde | O que muda |
|---|---|
| Conceito | Nenhum pilar cai; o 2 e o 4 ficam mais fortes |
| Loop | "Mecânica principal" e "Números": peça, buraco e pistas |
| Código | Combinação por lista, peça que se anexa, agenda do dia, travadas do almoço |
| Save | Só acrescenta; save antigo abre |
| Vídeos e arte | Os vídeos não mudam. O almoço usa arte da T016 e efeitos feitos por código |

## O que sai em troca
A T016 (área de trabalho nova) espera as partes A e C. Os finais 2, 5, 8, 9 e 10 na tela entram depois da M001, já com várias receitas.

## Decisão
Aceita em 2026-12-29: a direção é pedido do usuário; os detalhes e números são delegados.
