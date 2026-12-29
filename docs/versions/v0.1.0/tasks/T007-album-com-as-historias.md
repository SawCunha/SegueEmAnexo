---
id: T007
status: done
milestone: E01
skills: create-ui, codigo-testes-unity
created: 2026-12-28
---
# T007 Álbum com as histórias dos finais

## Resultado
Do menu ou do fim da sexta, o jogador abre o álbum, vê quais finais já encontrou, lê a história de cada um e revê o vídeo.

## Pronto quando
- [x] Dado um final visto, quando abro a moldura, então aparecem imagem, receita, data, história e "Rever"
- [x] Dado um final não visto, quando olho a moldura, então só há número, "???" e a pista que eu tiver
- [x] As histórias dos dez finais do Sem RH estão escritas, com até 90 palavras cada

## Contexto
`docs/design/telas.md`, 3.4 e 3.5. Depende da T004, que toca o vídeo e guarda a moldura.

## Fora desta tarefa
Com RH, pasta "NÃO É NADA" e a gaveta dos achados.

## Evidência
2026-12-28, repetido pela conversa principal: 560 testes EditMode (20 só a pedido) e 78 PlayMode, nenhuma falha; capturas em 100% e 150%. RAM ao rever 24 vídeos: até 731 MB, sem crescer depois da décima volta.

**Pendência:** no painel cabe só o começo da história; o resto rola. Vale dar mais altura a ela quando a tela for revista.
