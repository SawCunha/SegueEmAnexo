---
id: T001
status: review
milestone: none
skills: prototype-fast, create-ui, graphics-vulkan
created: 2026-12-28
---
# T001 Protótipo do arremesso

## Resultado
Quem joga passa a poder viver uma sexta de 10 minutos em caixa cinza e chegar aos finais 1, 7, 8 e 9.

## Pronto quando
- [ ] Dado um ícone na mão, quando solto devagar, então ele é usado; quando solto rápido, então ele voa
- [x] Dado um final já visto, quando repito a combinação, então aparece REPRISE e uma pista
- [x] Dada uma conquista marcada P em `design/achievements.md`, quando a condição acontece, então o aviso aparece uma vez por sessão
- [x] Dado o build de Linux, quando ele abre, então o log mostra Vulkan e nenhuma exceção
- [x] O build de Windows é gerado só com Vulkan
- [x] Os testes das regras passam

## Contexto
`docs/design/loop.md`. Código descartável em `jogo/Assets/Prototipos/Arremesso/`.

## Fora desta tarefa
Arte, som, menu, salvamento, modo Com RH e os outros finais.

## Evidência
Conferido em 2026-12-28.
- **Testes:** 52 de 52 em EditMode, rodados de novo na conferência.
- **Vulkan:** única API nos dois alvos, com a escolha automática desligada.
- **Linux:** partida automática com os finais 1, 7, 8 e 9, Ok e Travou, a uns 59 quadros por segundo e sem exceção.
- **Defeito corrigido:** o ícone não seguia o cursor, e quase todo uso virava arremesso.

**Segunda rodada, no mesmo dia** (correções pedidas pelo usuário, sem mexer no gesto):
- Sem a combinação do final 8, o fogo poupa a última palavra. A tela apagada se resolve com a chama como lanterna. O feriado tem os três caos do final 9. O Jogo ao vivo espera 30 s.
- **Testes:** 100 de 100, rodados de novo na conferência.
- **Roteiro automático no Linux:** 30 capturas, 0 falhas e 0 exceções, com mouse e teclado do sistema.
- **Memória:** cerca de 430 MB, pico de 530 MB, medidos num PC com RTX 5060, não no PC mínimo.
- O autor jogou com mouse, antes desta rodada, e aprovou o arremesso.

Falta para fechar:
- Teste com 5 pessoas que nunca viram o jogo.
- Abrir o build de Windows, que só foi gerado.

A observar no teste, sem mudar número antes:
- **O travamento vira de fácil a impossível muito depressa.** Em simulação, quem age a cada 12 s quase não perde; a cada 14 s, perde 57% das vezes. Causa provável: o fogo muda de janela a cada 15 s.
- **O final 9 também:** com uma ação a cada 5 s sai sempre, a cada 6 s nunca.
- Quem ignora tudo chega ao feriado com 90% e trava 40 s depois de os ícones começarem a cair.
- Apagar o e-mail inteiro com o antivírus ainda dá o final 8 sem a combinação.
