Você vai fazer o vídeo do final 8, Sem RH, do jogo de comédia "Segue em Anexo", em `/run/media/mateusfragag/SSD-Projs/projetoslove/SegueEmAnexo`. Responda em português do Brasil, em texto simples.

OBJETIVO: `arte/videos/final-08/`, com 25 a 30 s, som e a mesma qualidade dos finais aprovados.

LEIA ANTES: `CLAUDE.md`; `arte/videos/final-07/COMO-FAZER.md` (o passo a passo) e os scripts de lá; `arte/LEIA.md`; `docs/design/arte.md`; no roteiro `Os 25 finais do jogo do escritório.md`, "Como todo final é contado" e o final 8; em `docs/design/textos.md`, "Peças de todo vídeo" e a parte do vídeo do final 8, Sem RH (textos aprovados: use como estão, e só corte o que não couber). Veja `folha-de-quadros.png` dos finais 10 e 5, para o nível esperado.

REGRAS
- Escreva só em `arte/videos/final-08/`. Reaproveite personagens, cenários, efeitos e funções copiando ou referenciando, sem alterar nada fora da pasta. Outros agentes fazem o final 2 e o código da Unity.
- Conte a história do roteiro, com a cara do chefe antes da conta ou no fim, como o roteiro pede. No máximo 10 planos. A última piada fica parada pelo menos 1 s, e texto que precisa ser lido, 2 s. Nenhuma legenda cobre rosto.
- A cena de todo mundo com o celular levantado, perdendo a vez no painel (66 e depois 68), é o ponto alto: dê a ela tempo e clareza. O branco do papel pode ficar em silêncio de propósito. O 67 é só o número da senha: não copie vídeo nem gesto de pessoa real. Nenhum país, exército, bandeira ou agência espacial reconhecível.
- Na raiz só fica um vídeo: `final-08-previa.mp4`, com som. WebM e OGG vão em `para-unity/`, e a matriz muda, em `matriz/`.
- A vinheta do plantão deve ser igual à do final 7.
- Nenhuma pessoa, marca, logotipo, símbolo olímpico ou órgão real reconhecível; nenhuma música ou amostra de terceiros. A piada é o chefe e a firma, nunca corpo, sotaque ou povo.
- Só ferramentas grátis já instaladas: `vectorcraft-cli`, `anicraft-cli`, `soundcraft-cli`, ffmpeg e Pillow. Não instale nem baixe nada, e não use serviço externo. Rascunho em `/tmp/claude-1000/s/056724453635/scratchpad/final-08/`.
- Nunca use o comando `unity`, nem abra a Unity. Sem commit. Não edite `docs/`.
- Trabalho pesado com `nice -n 10 taskset -c 4-7`. Rode `sync` depois de gravar: o disco é exFAT. Evite muitos arquivos pequenos. Pasta até 15 MB.
- Economize: leia só o necessário e olhe folhas de quadros em vez de muitas imagens soltas.

PROVE: duas rodadas olhando folhas de quadros e corrigindo; prévia com faixa de áudio (ffprobe), duração, pico até -3 dB, sem silêncio acidental; sincronia do som medida; `confere_paleta.py`; nenhum arquivo de 0 byte. Relate em poucas linhas: caminho da prévia, planos e tempos, o que cortou, piadas que acrescentou, pontos fracos e o que não verificou. Você não ouve o som: diga isso.