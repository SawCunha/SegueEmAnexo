---
id: T011
status: done
milestone: E01
skills: gd-difficulty, code-tests-unity
created: 2026-12-28
---
# T011 Sexta mais agitada

## Resultado
Sempre há algo acontecendo ou por fazer, desde o primeiro meio minuto.

## Pronto quando
- [x] Dada uma sexta qualquer, quando meço os acontecimentos visíveis, então nunca passam 15 s sem nenhum
- [x] Dado o robô que age a cada 8 s, quando joga os cinco finais, então ainda vence quase sempre; a cada 14 s, a derrota não salta de 0% para 100%

## Contexto
`docs/design/playtests/2026-12-28-author-first-version.md`.

## Evidência
2026-12-29, junto com a T013: os testes de `RitmoDaSextaTestes` passam no `main`, inclusive o que mede 15 s sem nada visível, com e sem o robô. As tabelas do robô (80 testes) só rodam a pedido e não foram repetidas depois da junção.

**Consequência:** quem não arremessa e só cuida do mínimo agora pode perder, em vez de empatar.
