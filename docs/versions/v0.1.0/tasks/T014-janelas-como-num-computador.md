---
id: T014
status: doing
milestone: E01
skills: create-ui, codigo-testes-unity
created: 2026-12-28
---
# T014 Janelas que se comportam como num computador de verdade

## Resultado
Clicar, arrastar e sobrepor janelas na partida funciona como em qualquer computador, sem exceção que a pessoa precise aprender.

## Pronto quando
- [ ] Dada qualquer janela, inclusive o e-mail, quando clico em qualquer parte dela, então ela vem para a frente de todas e vira a ativa
- [ ] Dada a janela ativa, quando olho a tela, então dá para saber qual é; as outras ficam apagadas no título
- [ ] Dado um ponto coberto por duas janelas, quando clico, então só a de cima recebe
- [ ] Dado um caos ou recado novo, quando a janela dele abre, então nasce na frente, sem trazer as outras junto
- [ ] Barra de baixo, menu de cima e doca ficam sempre por cima das janelas

## Contexto
Pedido do usuário em 2026-12-28: "a tela do computador deve ter o mesmo comportamento, não só ficar parecido: as telas, a prioridade delas quando clica". Hoje há três camadas fixas (`JanelaDaMesa.Camada`), e as janelinhas dos botões ficam numa pilha à parte.

## Ampliada em 2026-12-28
Vale a tabela "Comportamento" de `docs/design/area-de-trabalho.md`: janela vai a qualquer lugar, por cima dos ícones; muda de tamanho; minimiza, maximiza e fecha de verdade.

## Fora desta tarefa
O teclado continua escrevendo o e-mail, qualquer que seja a janela ativa.
