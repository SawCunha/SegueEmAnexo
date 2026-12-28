# Arte de Segue em Anexo
Regras visuais em `docs/design/arte.md`. O original é sempre o SVG (ou o `.anicraft`); PNG, JPG e MP4 são exportados.

**Refazer tudo:** `bash arte/refaz-tudo.sh`. Precisa de VectorCraft 0.27.0, AniCraft 0.4.0, ffmpeg, Python 3 com Pillow e das fontes IBM Plex e Lato, já instaladas neste computador. Nada disso usa internet.

| Arquivo | O que é | Como refazer |
|---|---|---|
| `paleta.gpl` | As 31 cores. Abre no Krita e no VectorCraft | Editar à mão; `ferramentas/confere_paleta.py` acusa cor de fora |
| `personagens/<nome>.svg` | Original, com grupos nomeados (`cabeca`, `braco_E`...) e `data-pivo` onde a peça gira | Editar no VectorCraft |
| `personagens/<nome>.png` | 900 px de altura, fundo transparente | `vectorcraft-cli convert nome.svg nome.png --height 900 --background transparent` |
| `personagens/folha-personagens.*` | Todos juntos e as expressões | `ferramentas/monta_svg.py` com `moldes/folha-personagens.molde` |
| `personagens/teste-silhueta-cinza-tamanho.png` | Prova dos três testes | `ferramentas/teste_silhueta.py` |
| `cenario/*.svg` | Ala, corredor, estúdio e tarja do plantão, mesa, sala do chefe | Editar no VectorCraft |
| `interface/icones/*.svg` | 15 objetos, 5 alvos e o Zé. Rascunho para aprovar | Editar no VectorCraft |
| `interface/tela-alvo.*` | Alvo visual da tela, 1920x1080. Não é interface pronta | `ferramentas/monta_svg.py` com `moldes/tela-alvo.molde` |
| `efeitos/foto_ruim.py` | Faz a foto péssima a partir de um PNG limpo | Opções no começo do arquivo |
| `efeitos/video_ruim.vf` | Filtro do ffmpeg para o vídeo sujo | Editar à mão |
| `efeitos/dedao.*` | Dedão na lente | `refaz-tudo.sh` |
| `videos/final-07/pecas/*.svg` | Peças do final 7. `*_extras` são expressões e braços | Editar no VectorCraft. `foto1` e `foto2` vêm de `moldes/` |
| `videos/final-07/monta.py` | O tempo e as poses, por número de quadro | Editar e rodar `refaz.sh` |
| `videos/final-07/final-07.anicraft` | Animação editável | Sai do `monta.py`. **Mexeu nele à mão? O `refaz.sh` apaga: salve com outro nome** |
| `videos/final-07/matriz/final-07-limpo.mp4` | Matriz sem sujeira | `refaz.sh` |
| `videos/final-07/final-07-previa.mp4` | A versão para ver | `refaz.sh` |
| `videos/final-07/folha-de-quadros.png` | 25 quadros do clipe, numerados | Montada uma vez, à parte; com `QUADROS=/pasta bash refaz.sh` saem os 360 PNG |

**Vídeo novo:** copie `videos/final-07`, troque peças e números. `ferramentas/partes.py` recorta grupos de um personagem; `ferramentas/anicraft.py` cria camadas e quadros-chave.

## Origem e licença
Tudo foi desenhado por Claude (IA) em 28/12/2026, em SVG escrito por código, sem gerador de imagem e sem arte de terceiros. Fontes: IBM Plex e Lato, ambas SIL OFL 1.1; não estão copiadas aqui e entram na lista de créditos se forem para o jogo.
