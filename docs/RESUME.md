# Retomada
Parada pedida pelo usuário em 2026-12-28, às 21h04, para desligar o computador. Apague este arquivo quando tudo abaixo estiver junto no `main`.

## Situação
- **`main`** está íntegro e testado: base, partida com os finais 1 e 7, 18h, chat, som, álbum, 33 botões e as regras (sem tela) dos finais 3, 6 e 4. O build dele está em `dist/jogo-linux`.
- **Três agentes foram parados no meio.** O trabalho deles não foi revisto nem entregue. Está em ramos no GitHub e nas cópias em `~/.cache/segue-em-anexo/`. Leia antes de juntar.

| Tarefa | Ramo | Cópia | Onde parou |
|---|---|---|---|
| T013 Tela dos finais 3, 6 e 4 | `wip/t013-finais-3-6-4` | `tela-e03` | Quase pronta, já junta com álbum e botões. Build: 34 conferências, 0 falhas, vídeos dos três tocando, 804 MB. EditMode: 626 passam, 0 falham. PlayMode: 1 de 28 novos falhou na última rodada completa; o teste refeito depois passou. Faltava só escrever a entrega |
| T014 Janelas como num PC | `wip/t014-janelas-de-pc` | `botoes` | Pilha única e janela ativa funcionando. A parte ampliada (livre por cima dos ícones, minimizar, maximizar, tamanho, barra) está pela metade: 10 testes EditMode falham. A cópia `botoes-b` tem a versão anterior, só com a pilha |
| T015 Interrupções | `wip/t015-interrupcoes` | `album` | Desenhos, sons e textos das 12 escritos. PlayMode: 21 de 75 falhavam. Estava olhando as tiras de quadros. Inclui o patch de regras da T011. `Roteiro.Interrupcoes.cs` está só em `retomada/rascunho/interrupcoes/` e na cópia `album-build` |
| T011 Ritmo novo | `wip/retomada`, pasta `retomada/t011/` | `e03` | Pronto e aceito. Entra junto com a T013: patch 1 (regras) e patch 2 (testes) |
| T016 Área de trabalho nova | desenho no `main` | | Desenho aprovado pelo usuário, em `arte/interface/area-de-trabalho/`. Falta aplicar no jogo |

## Como continuar
1. Terminar a T013, a T014 e a T015, cada uma na cópia dela, com um agente por tarefa. O pedido de cada uma está em `docs/versions/v0.1.0/tasks/`; as regras comuns, em `retomada/pedidos/regras-unity.md` (ramo `wip/retomada`). Os caminhos `/tmp/claude-1000/...` dali não existem mais: o rascunho foi copiado para `~/.cache/segue-em-anexo/retomada/rascunho/`.
2. Juntar no `main`, nesta ordem, testando a cada uma: T013 com a T011, T015, T014. Use `retomada/scripts/junta.py` e `testa.sh`; acerte neles as pastas de rascunho.
3. Aplicar o desenho da T016 e comparar com as provas.
4. Pendências pequenas: história rolando no painel do álbum; easter eggs que disputam clique com os botões; opções de qualidade (T005); som da valsa.
5. Gerar o build com `faz_build.sh`, que só troca `dist/` se o robô passar e o jogo estiver fechado.

**Nomes dos documentos:** desde 2026-12-29, os arquivos de `docs/` têm nome em inglês, no padrão da 1.2.1 das skills. Os ramos `wip/` ainda citam os antigos (`docs/design/telas.md` é `screens.md`, `textos.md` é `texts.md`, `docs/tecnico/` é `docs/technical/`). Traga o `main` para o ramo antes de continuar.

## O que o usuário quer nesta versão
Sexta agitada; tela que funciona como a de um PC, com o desenho aprovado; os cinco finais. O teste com outras pessoas fica por último. Nada pago.

Registros dos agentes: `~/.claude/projects/-run-media-mateusfragag-SSD-Projs-projetoslove-SegueEmAnexo/29a81373-558b-4335-8f7a-695c5e635d79/subagents/` (`agent-ae6084e9e7da42aae` T013, `agent-a9ccc9b3957e372e7` T014, `agent-a28005c1ff5b8e4f9` T015).
