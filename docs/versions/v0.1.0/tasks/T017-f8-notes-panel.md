---
id: T017
status: review
milestone: E01
skills: game-test-rounds
created: 2026-12-29
---
# T017 Painel de anotações com F8

## Resultado
Enquanto joga, o usuário aperta F8, escreve o problema, e ele vira uma ficha em `docs/` com imagem, sem precisar contar na conversa.

## Pronto quando
- [x] Dada uma sexta em andamento, quando aperto F8, então a partida para e a caixa abre; ao salvar ou cancelar, ela continua de onde estava
- [x] Dada a caixa aberta, quando escrevo, então nenhuma letra entra no e-mail e nem Enter nem Esc mexem no jogo
- [ ] Dada uma anotação feita no build de `dist/`, quando o editor abre `jogo/`, então nasce a ficha com texto, imagem e commit
- [x] Dado um build final, quando aperto F8, então nada acontece, e o pacote não está nele

## Contexto
Pedido do usuário em 2026-12-29. O pacote vem da skill e não é editado: reinstalar apagaria a mudança. O jogo usa `unscaledDeltaTime` e lê o teclado direto, então não obedece sozinho ao `timeScale = 0` do painel.

`dist/jogo-linux` é gerado com `-painel` enquanto a versão estiver em teste: build normal, só com o painel a mais, sem marca d'água. A publicação usa o build sem essa opção, e o painel não entra nele.

## Evidência
- Teclas reais em tela virtual: a nota sai inteira, com acentos; o relógio e o e-mail não mudam; depois segue sem salto.
- PlayMode 226 de 226, contando os 3 com o painel de verdade, que só rodam sem `-batchmode`. EditMode 741, sem falha.
- Numa cópia de `docs/`, a nota virou ficha com imagem, gravidade e commit. Falta ver com uma nota feita pelo usuário.
- Build final: nada do pacote nos arquivos, e F8 não faz nada. O `-painel` pesa 15 KB a mais, com a mesma memória.
- No Linux, o texto só chega ao painel porque o jogo liga a composição de texto (`JogoEmCena`): sem isso a caixa fica vazia.
- Limite aceito: a caixa é transparente demais. O visual é do pacote, que não se edita aqui.
