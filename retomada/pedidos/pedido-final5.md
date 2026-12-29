Você vai fazer o vídeo do final 5, Sem RH, do jogo de comédia "Segue em Anexo", em `/run/media/mateusfragag/SSD-Projs/projetoslove/SegueEmAnexo`. Responda em português do Brasil, em texto simples.

OBJETIVO: `arte/videos/final-05/`, com 25 a 30 s, som e a mesma qualidade dos finais aprovados.

LEIA ANTES: `CLAUDE.md`; `arte/videos/final-07/COMO-FAZER.md` (o passo a passo) e os scripts de lá; `arte/LEIA.md`; `docs/design/arte.md`; no roteiro `Os 25 finais do jogo do escritório.md`, "Como todo final é contado" e o final 5; em `docs/design/textos.md`, "Peças de todo vídeo" e a parte do vídeo do final 5, Sem RH (textos aprovados: use como estão, e só corte o que não couber). Veja `folha-de-quadros.png` dos finais 7 e 3, para o nível esperado.

REGRAS
- Escreva só em `arte/videos/final-05/`. Reaproveite personagens, cenários, efeitos e funções copiando ou referenciando, sem alterar nada fora da pasta. Outros agentes fazem o final 10, os sons e `jogo/`.
- Conte a história do roteiro, com a cara do chefe antes da conta. No máximo 10 planos. A última piada fica parada pelo menos 1 s, e texto que precisa ser lido, 2 s. Nenhuma legenda cobre rosto.
- Moranguilda e o quiabo são desenhos originais, sem lembrar novela, emissora, vídeo da internet ou personagem existente. Nada de QR Code que um celular leia.
- Na raiz só fica um vídeo: `final-05-previa.mp4`, com som. WebM e OGG vão em `para-unity/`, e a matriz muda, em `matriz/`.
- A vinheta do plantão deve ser igual à do final 7.
- Nenhuma pessoa, marca, logotipo ou órgão real reconhecível; nenhuma música ou amostra de terceiros. A piada é o chefe e a bobagem, nunca vítima de crime, corpo, sotaque ou gênero.
- Só ferramentas grátis já instaladas: `vectorcraft-cli`, `anicraft-cli`, `soundcraft-cli`, ffmpeg e Pillow. Não instale nem baixe nada, e não use serviço externo. Rascunho em `/tmp/claude-1000/s/056724453635/scratchpad/final-05/`.
- Nunca use o comando `unity`, nem abra a Unity. Sem commit. Não edite `docs/`.
- Trabalho pesado com `nice -n 10 taskset -c 0-3`. Rode `sync` depois de gravar: o disco é exFAT. Evite muitos arquivos pequenos. Pasta até 15 MB.
- Economize: leia só o necessário e olhe folhas de quadros em vez de muitas imagens soltas.

PROVE: duas rodadas olhando folhas de quadros e corrigindo; prévia com faixa de áudio (ffprobe), duração, pico até -3 dB, sem silêncio acidental; sincronia do som medida; `confere_paleta.py`; nenhum arquivo de 0 byte. Relate em poucas linhas: caminho da prévia, planos e tempos, o que cortou, piadas que acrescentou, pontos fracos e o que não verificou. Você não ouve o som: diga isso.