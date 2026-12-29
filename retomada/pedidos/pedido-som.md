Você vai criar os efeitos sonoros e a música do jogo de comédia "Segue em Anexo". Projeto: `/run/media/mateusfragag/SSD-Projs/projetoslove/SegueEmAnexo`. Responda em português do Brasil, em texto simples.

LEIA: `CLAUDE.md`; `docs/design/arte.md`; o que cita som em `docs/design/telas.md`, `docs/design/escopo.md` e `docs/design/camera-e-atualizacao.md`; "Como o caos funciona" no roteiro `Os 25 finais do jogo do escritório.md`; os scripts `arte/videos/final-07/som.py` e `arte/abertura/som.py`, para combinar timbres e volume.

OBJETIVO: `arte/som/`:
1. Efeitos da partida: pegar, soltar com calma, arremessar, quicar, acertar, errar, tecla do e-mail (várias, para não cansar), peça encaixando, caos resolvido, alarme de travamento em dois níveis, fogo em laço, ventoinha, figurinhas, aviso, puxão do chefe, déjà vu, ícone caindo, atualização dos três sistemas (início, andamento, senha recusada, aceita), 18h.
2. Interface: passar por cima, clicar, voltar, erro, conquista em quatro raridades, moldura nova.
3. Música em laço: menu, partida em três camadas que se somam conforme o travamento, silêncio do feriado (só ambiente) e tela de fim. Original, com clima de escritório abafado e solene que leva bobagem a sério.
4. OGG para a Unity em `para-unity/`, sessões editáveis, `som.py` ou scripts equivalentes, `sons.json` (nome, uso, volume, laço, variações) e `LEIA.md` curto.
5. `previa-dos-sons.mp4`, na raiz: até 2 minutos, com o nome de cada som na tela enquanto toca. É o que o usuário vai abrir. O vídeo PRECISA ter faixa de áudio: ele já abriu um arquivo mudo por engano.

REGRAS
- Escreva só em `arte/som/`. Outros agentes trabalham em `arte/videos/`, `arte/interface/pecas/` e `jogo/`.
- Só síntese (`soundcraft-cli` e código). Nenhuma amostra de terceiros, melodia existente, hino, som de sistema ou marca real, nem algo que os lembre de perto. Nada de voz de pessoa real.
- Nenhum susto: pico até -3 dB, volume parecido entre sons da mesma família, sem estalo nas pontas. Laços sem emenda audível, conferidos por medida.
- Não instale nada nem use serviço externo. Nunca use o comando `unity`, nem abra a Unity. Sem commit. No máximo 2 threads, com `nice -n 10`. Rode `sync` no fim.
- Rascunho: `/tmp/claude-1000/s/056724453635/scratchpad/som/`.

PROVE: tabela com duração, pico e volume; emenda dos laços medida; prévia com áudio (ffprobe); nenhum arquivo de 0 byte; tamanho total. Você não ouve: diga isso, sem afirmar que soa bem. Relate pontos fracos e o que o usuário precisa julgar de ouvido.