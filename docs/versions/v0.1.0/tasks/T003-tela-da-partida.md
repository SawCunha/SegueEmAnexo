---
id: T003
status: done
milestone: E01
skills: create-ui, codigo-testes-unity
created: 2026-12-28
---
# T003 Tela da partida

## Resultado
"Jogar" abre a sexta de verdade: dá para escrever, arremessar, apagar fogo e chegar às 18h.

## Pronto quando
- [x] Dado o menu, quando clico em Jogar, então a sexta começa depois da tela azul e os finais 7 e 1 podem ser feitos com o mouse
- [x] Dada a pior cena, quando ela roda, então não cria memória por quadro nem gera exceção
- [x] Câmera, atualização, déjà vu e feriado aparecem na tela

## Contexto
`Nucleo/Sexta/LEIA.md`, `docs/technical/architecture.md` e `docs/design/telas.md`.

## Evidência
2026-12-28, repetido pela conversa principal depois de juntar ao jogo.
- **Testes:** 431 EditMode e 37 PlayMode, nenhuma falha; 20 simulações longas só rodam a pedido.
- **Roteiro no build de Linux:** 30 conferências, 0 falhas, com capturas dos finais 1 e 7, reprise, feriado, derrota e texto a 150%.
- **Memória por quadro na pior cena:** 14 de 600 quadros criam até 276 bytes, no ritmo do relógio. Aceito.
- **RAM:** pico de 740 MB, sem o vídeo das 18h.

**Falta:** gente jogando com a mão, Windows, PC fraco. Pendências: peças da câmera em folha única e a escolha de modo.
