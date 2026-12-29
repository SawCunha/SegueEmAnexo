---
id: T004
status: done
milestone: E01
skills: codigo-testes-unity, create-ui
created: 2026-12-28
---
# T004 Final das 18h, chat, som e pausa

## Resultado
A sexta termina com o vídeo do final, a moldura e a pista, e a partida tem som, chat e pausa.

## Pronto quando
- [x] Dado um final, quando dá 18h, então o vídeo toca com som em sincronia, e a moldura fica no save
- [x] Dadas a reprise, o empate e a derrota, quando a sexta acaba, então cada uma tem a própria tela
- [x] Som e chat respondem aos acontecimentos da sexta
- [x] Esc e o botão de pausa param tudo, inclusive o vídeo

## Contexto
`Nucleo/Sexta/LEIA.md`, `docs/technical/architecture.md` e `docs/design/telas.md`.

## Evidência
2026-12-28, repetido pela conversa principal depois de juntar ao gesto novo.
- **Testes:** 529 EditMode (20 só rodam a pedido) e 62 PlayMode, nenhuma falha.
- **Vídeo e som:** desvio de 29 a 48 ms, com pausa no meio, sem salto. **RAM com o vídeo aberto:** 812 MB.
- **Telas de fim:** final novo, reprise, "Ok." e a carta de demissão, em 100% e 150%.

**Falta:** ouvir (a música deve estar baixa, perto de -42 LUFS), abrir no Windows, som da valsa e mostrar a pista na primeira derrota.
