---
id: T002
estado: fazendo
entrega: E01
skills: codigo-testes-unity, codigo-qualidade-csharp
criada: 2026-12-28
---
# T002 Regras da sexta

## Resultado
Uma sexta inteira roda em teste, sem Unity na tela: os finais 7 e 1, reprise, derrota e feriado que não vinga.

## Pronto quando
- [ ] Dadas só amostras de ponteiro e teclas, quando a sexta corre, então saem os finais 7 e 1, a reprise com pista, o empate e a derrota
- [ ] Dada a mesma semente, quando a sexta corre a 30, 60 e 144 quadros, então o resultado é igual
- [ ] Dado um final novo só com peças prontas, quando ele entra em JSON, então nenhuma classe muda
- [ ] A atualização do sistema está ligada e para tudo, menos o relógio

## Contexto
`docs/tecnico/arquitetura.md` e `docs/design/loop.md`. O gesto fica isolado em `Mao`, porque o teste com pessoas pode mudá-lo.

## Fora desta tarefa
Tela, som, vídeo e os outros finais.
