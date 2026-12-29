---
id: T015
status: done
milestone: E01
skills: create-ui, art-animation-2d, code-tests-unity
created: 2026-12-28
---
# T015 Desenhar as interrupções leves

## Resultado
Quando nada acontece por uns 10 segundos, a tela apronta uma coisa curta que se vê e se ouve.

## Pronto quando
- [x] Dada cada uma das 12 interrupções, quando ela acontece, então tem desenho e som próprios
- [x] Dada uma interrupção com clique, quando clico nela, então responde na hora
- [x] Nenhuma janela muda de lugar sozinha por causa de uma interrupção

## Contexto
Regras na T011 e em `Nucleo/Sexta/LEIA.md`, "Interrupções leves".

## Evidência
2026-12-29: 768 testes EditMode (80 só a pedido) e 184 PlayMode; roteiros do build sem falha. As 12 foram olhadas em tiras de quadros. Só `icone-escorrega` mexe na mesa, e por isso `mexeACada` passou de 3 para 12. Textos lidos e aceitos por delegação, em `Resources/Dados/interrupcoes.json`.

**Pendências**
- Os 23 sons foram só medidos, não ouvidos.
- Vigiar: em uma rodada, `As18h_ASextaTerminaUmaVez_EOutraComecaDoZero` falhou na preparação, com o aviso interno da Unity `awake.loadStarted`, durante o carregamento. Quatro repetições passaram, e o aviso não aparece em nenhum outro registro. Causa desconhecida.
- `GC.GetAllocatedBytesForCurrentThread` devolve 0 neste Mono: `EscolhaDeSonsTestes` pode não estar medindo nada.
