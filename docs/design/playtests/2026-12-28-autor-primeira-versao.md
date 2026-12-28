# Teste do autor, primeira versão jogável
2026-12-28, build do commit 6355475, sem vídeo, som nem chat.

| O que disse | Causa provável | O que muda |
|---|---|---|
| "Parada demais" | O primeiro caos só vem no minuto 1, e o resto vem de dois em dois minutos. Sem chat nem som, quase nada se mexe entre um e outro | T011 |
| "O mover ficou confuso demais, não segue um padrão, às vezes muda muito rápido as informações" | A mira recalcula a cada quadro, com um limite único de velocidade: o aviso oscila entre usar e arremessar, e o nome do alvo troca a cada janela no caminho | T010 |
| "Quero todos os botões do sistema clicáveis, com funções fora de sentido ao tentar abrir" | Menus, "Começar", bolinhas e botões de janela eram só desenho | T012 |
| Quer arrastar as janelas do sistema | Faltavam a atualização e o terminal | T009 |
| "Quando a tela começa a se mover, os ícones ficam sobre as telas" | Na valsa, o e-mail passa por baixo das colunas de ícones | T009: a faixa dos ícones é só deles, e nenhuma janela entra nela |

## Segunda versão, com botões e álbum
| O que disse | Causa provável | O que muda |
|---|---|---|
| "A tela do computador deve ter o mesmo comportamento, não só ficar parecida: as telas, a prioridade delas quando clica" | Três camadas fixas de janela | T014 |
| "O jogo ficou confuso, a tela toda tem que ser aproveitável como em um PC, revise ela por inteiro" | Três barras, faixa reservada, lugares fixos, objetos sem uso, avisos no mesmo canto. A faixa só dos ícones foi leitura errada nossa do primeiro teste | `area-de-trabalho.md`, T014 e T016 |
