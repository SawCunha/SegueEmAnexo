---
id: T014
status: review
milestone: E01
skills: create-ui, code-tests-unity
created: 2026-12-28
---
# T014 Janelas que se comportam como num computador de verdade

## Resultado
Clicar, arrastar e sobrepor janelas na partida funciona como em qualquer computador, sem exceção que a pessoa precise aprender.

## Pronto quando
- [x] Dada qualquer janela, inclusive o e-mail, quando clico em qualquer parte dela, então ela vem para a frente de todas e vira a ativa
- [x] Dada a janela ativa, quando olho a tela, então dá para saber qual é; as outras ficam apagadas no título
- [x] Dado um ponto coberto por duas janelas, quando clico, então só a de cima recebe
- [x] Dado um caos ou recado novo, quando a janela dele abre, então nasce na frente, sem trazer as outras junto
- [x] Barra de baixo, menu de cima e doca ficam sempre por cima das janelas

## Contexto
Pedido do usuário em 2026-12-28: "a tela do computador deve ter o mesmo comportamento, não só ficar parecido: as telas, a prioridade delas quando clica". Hoje há três camadas fixas (`JanelaDaMesa.Camada`), e as janelinhas dos botões ficam numa pilha à parte.

## Ampliada em 2026-12-28
Vale a tabela "Comportamento" de `docs/design/desktop.md`: janela vai a qualquer lugar, por cima dos ícones; muda de tamanho; minimiza, maximiza e fecha de verdade.

## Fora desta tarefa
O teclado continua escrevendo o e-mail, qualquer que seja a janela ativa.

## Evidência
- Revisão achou cinco defeitos, todos consertados: janela guardada que reaparecia depois de um efeito de menu; minimizar o boleto resolvia o caos de graça (agora só adia 5 s); botões da câmera inativa quase invisíveis; nomes cortados na barra em 150%; navios que empurravam janela guardada.
- Outro, achado pelo robô: na primeira sexta, a câmera aberta e fechada antes da hora reabria sozinha.
- A fala do terminal e as interrupções da ala só vêm com a janela delas à vista.
- Robô no build da tarefa: janelas 119, interrupções 131, menu 78, partida 36, finais 34, botões 9, sem falha.
- Falta: alguém jogar e dizer se arrastar e redimensionar está gostoso.
