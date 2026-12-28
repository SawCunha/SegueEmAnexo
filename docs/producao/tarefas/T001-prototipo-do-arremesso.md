---
id: T001
estado: fazendo
entrega: nenhuma
skills: prototype-fast, create-ui, grafico-vulkan
criada: 2026-12-28
---
# T001 Protótipo do arremesso

## Resultado
Quem joga passa a poder viver uma sexta de 10 minutos em caixa cinza e chegar aos finais 1, 7, 8 e 9.

## Pronto quando
- [ ] Dado um ícone na mão, quando solto devagar, então ele é usado; quando solto rápido, então ele voa
- [x] Dado um final já visto, quando repito a combinação, então aparece REPRISE e uma pista
- [x] Dada uma conquista marcada P em `design/conquistas.md`, quando a condição acontece, então o aviso aparece uma vez por sessão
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

Falta para fechar:
- Uma pessoa confirmar o gesto com mouse de verdade. No build final, as 3 checagens de mouse e teclado do sistema falharam com a janela sem foco. O agente relata que passaram no build anterior, com foco, mas esse log se perdeu.
- Abrir o build de Windows, que só foi gerado.

Limites conhecidos, a pesar antes do teste com pessoas:
- Ficar parado pode dar o final 8, porque o fogo sorteado queima o texto todo.
- O Jogo ao vivo não tem espera: usado sem parar, congela o travamento.
- Tela apagada não tem solução, e os cinco minutos depois do feriado ficam vazios.
