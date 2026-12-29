---
id: T008
status: done
milestone: E03
skills: codigo-testes-unity, codigo-qualidade-csharp
created: 2026-12-28
---
# T008 Regras dos finais 3, 6 e 4

## Resultado
Um robô joga a sexta e chega aos finais 3, 6 e 4 só com ponteiro e teclas.

## Pronto quando
- [x] Dadas só amostras de ponteiro e teclas, quando a sexta corre, então saem os finais 3, 6 e 4, a reprise e a pista de cada um
- [x] Dado cada caos novo, quando é resolvido ou ignorado, então acontece o que a tabela do roteiro diz
- [x] Os finais 7 e 1 continuam iguais, com os mesmos testes

## Contexto
`Nucleo/Sexta/LEIA.md`, o roteiro e `docs/design/scope.md`, "Peças compartilhadas".

## Fora desta tarefa
Tela, som, vídeo e Com RH.

## Evidência
2026-12-28. Testes do agente com os três finais ligados: 569 EditMode passam; a única falha é a falta das falas no chat, que é da T013. Só o núcleo (etapa 1) entrou no jogo, com 591 testes repetidos pela conversa principal. Os dados dos três finais entram com a T013, porque a tela ainda não sabe desenhá-los.

**Robô, vitórias a cada 12 s e 14 s por ação:** final 3, 100% e 100%; final 4, 100% e 100%; final 6, 71% e 66%; final 7, 100% e 100%; final 1, 100% e 41,5%.
