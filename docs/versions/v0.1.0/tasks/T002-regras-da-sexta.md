---
id: T002
status: done
milestone: E01
skills: codigo-testes-unity, codigo-qualidade-csharp
created: 2026-12-28
---
# T002 Regras da sexta

## Resultado
Uma sexta inteira roda em teste, sem Unity na tela: os finais 7 e 1, reprise, derrota e feriado que não vinga.

## Pronto quando
- [x] Dadas só amostras de ponteiro e teclas, quando a sexta corre, então saem os finais 7 e 1, a reprise com pista, o empate e a derrota
- [x] Dada a mesma semente, quando a sexta corre a 30, 60 e 144 quadros, então o resultado é igual
- [x] Dado um final novo só com peças prontas, quando ele entra em JSON, então nenhuma classe muda
- [x] A atualização do sistema está ligada e para tudo, menos o relógio

## Contexto
`docs/technical/architecture.md` e `docs/design/loop.md`. O gesto fica isolado em `Mao`, porque o teste com pessoas pode mudá-lo.

## Fora desta tarefa
Tela, som, vídeo e os outros finais.

## Evidência
2026-12-28, repetido pela conversa principal depois de juntar ao jogo.
- **Testes:** 410 EditMode e 23 PlayMode passaram; 20 linhas da tabela do robô só rodam a pedido.
- **Tempo:** pior caso de cerca de 0,1 ms por quadro no editor, sem criar memória.
- **Guia para a tela:** `Nucleo/Sexta/LEIA.md`.

**A olhar quando der para jogar**
- Está fácil para quem joga bem: agindo a cada 5 a 12 s, o travamento não passa de 18% em média.
- O salto de fácil a impossível entre 14 e 16 s por ação vem do fogo, que muda de janela a cada 15 s.
- No final 1, quem age a cada 14 s perde 22% das vezes, e 46% com a atualização. O documento dizia que ela não pesava.
