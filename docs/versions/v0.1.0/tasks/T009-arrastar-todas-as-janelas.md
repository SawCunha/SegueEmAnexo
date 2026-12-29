---
id: T009
status: done
milestone: E01
skills: create-ui, codigo-testes-unity
created: 2026-12-28
---
# T009 Arrastar todas as janelas da partida

## Resultado
Toda janela do TremOS se arrasta pela barra de título durante a sexta, inclusive a da atualização e o terminal.

## Pronto quando
- [x] Dada qualquer janela aberta, quando puxo o título, então ela segue o mouse, vem para a frente e fica onde soltei
- [x] Dado um título com o mouse em cima, quando ainda não cliquei, então dá para perceber que ele se arrasta
- [x] Dada a janela da atualização arrastada, quando ela continua aberta, então ainda bloqueia a mesa do mesmo jeito
- [x] Nenhuma janela some da tela: um pedaço do título sempre fica ao alcance
- [x] Dada a valsa ou uma janela arrastada, quando ela chega à esquerda, então nunca fica sob os ícones

## Contexto
Pedido do usuário em 2026-12-28. E-mail, chat, câmera, Zé e avisos já se arrastavam.

## Fora desta tarefa
Redimensionar, minimizar e fechar janelas. Impressora e gravador, que são ícones da doca.

## Evidência
2026-12-28, repetido depois de juntar ao jogo: 487 testes EditMode (20 só rodam a pedido) e 44 PlayMode, nenhuma falha; capturas da dança no ponto mais à esquerda e dos dois estados da placa. **Falta** o autor confirmar jogando: para usar, agora é preciso parar a mão por uns 0,3 s (`acalma`, em `numeros.json`).
