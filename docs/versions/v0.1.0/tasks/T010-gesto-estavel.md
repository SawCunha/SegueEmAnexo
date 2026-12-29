---
id: T010
status: done
milestone: E01
skills: codigo-testes-unity, create-ui
created: 2026-12-28
---
# T010 Gesto que segue sempre o mesmo padrão

## Resultado
Quem segura um ícone sabe o tempo todo o que vai acontecer ao soltar, sem o aviso piscar.

## Pronto quando
- [x] Dada a mão tremendo perto do limite, quando seguro o ícone, então o aviso não troca mais de uma vez a cada 0,25 s
- [x] Dado o que o aviso mostra, quando solto, então é exatamente o que acontece
- [x] Dado o ícone passando por várias janelas, quando não paro em nenhuma, então nenhum nome de alvo pisca

## Contexto
`docs/design/playtests/2026-12-28-autor-primeira-versao.md`.

## Evidência
2026-12-28, repetido depois de juntar ao jogo: 487 testes EditMode (20 só rodam a pedido) e 44 PlayMode, nenhuma falha; capturas da dança no ponto mais à esquerda e dos dois estados da placa. **Falta** o autor confirmar jogando: para usar, agora é preciso parar a mão por uns 0,3 s (`acalma`, em `numeros.json`).
