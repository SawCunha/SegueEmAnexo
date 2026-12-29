---
id: T013
status: done
milestone: E03
skills: create-ui, art-ui-2d, code-tests-unity
created: 2026-12-28
---
# T013 Tela, chat e som dos finais 3, 6 e 4

## Resultado
Dá para jogar os finais 3, 6 e 4 com o mouse, do arremesso ao vídeo das 18h.

## Pronto quando
- [x] Dado cada um dos três finais, quando faço a combinação e defendo a peça, então o vídeo dele toca às 18h e a moldura fica no save
- [x] Dado cada caos novo, quando ele aparece, então dá para entender o que é e com que ícone se resolve
- [x] Os finais 7 e 1 continuam iguais

## Contexto
Regras prontas na T008. `Nucleo/Sexta/LEIA.md` diz o que ler de cada caos.

## Evidência
2026-12-29, junto com a T011: 751 testes EditMode (80 só a pedido) e 109 PlayMode. Três falharam por medirem errado (tranco de abertura e layout de um quadro atrás), foram consertados e passaram duas vezes. No build, os três finais foram jogados até o vídeo: 34 conferências, 0 falhas, pico de 805 MB. Capturas olhadas, em 100% e 150% de texto.

**Pendências**
- Na sexta do final 6, a pilha de crachás cobre a doca, onde ficam os alvos. A barra sempre por cima é da T014 e da T016.
- Medir os quadros por segundo com a máquina livre: em tela virtual, com editores abertos, deu 21.
- Som só medido, não ouvido.
