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

**Os outros finais** (`videos/final-*/`) têm a mesma organização e usam peças de `videos/final-07/pecas/`; o final 10 usa também as dos finais 4 e 6. Não mova nem apague essas pastas.

**Vídeo novo:** copie `videos/final-07`, troque peças e números. `ferramentas/partes.py` recorta grupos de um personagem; `ferramentas/anicraft.py` cria camadas e quadros-chave.

**Sons e música:** `som/`, com guia próprio em `som/LEIA.md`.

## Abertura
**Assistir:** `abertura/previa-abertura.mp4` (31,4 s: TremOS ligando, quatro avisos, logo). **Refazer tudo:** `bash arte/abertura/refaz.sh`, cerca de 2 minutos; no fim ele mede tudo com `confere.py`. Precisa também do SoundCraft (`soundcraft-cli`).

| Arquivo em `abertura/` | O que é | Como mudar |
|---|---|---|
| `para-unity/tremos.webm`, `para-unity/logo.webm` | Vídeos para a Unity: VP8, 1920x1080, 30 quadros, sem som | `refaz.sh`. As matrizes, a 60 quadros e também sem som, ficam em `matriz/` |
| `som/tremos.wav`, `som/logo.wav`, `som/plim.wav` | O som de cada vídeo começa junto com ele; o "plim" toca 14 quadros (0,23 s) depois do começo de cada aviso | Tempos e volumes em `som.py`; sessões `.scraft` abrem no SoundCraft |
| `tremos.anicraft`, `logo.anicraft` | Animações editáveis. Batida do logo no quadro 108; trombada do TremOS no 266 | Números em `monta_*.py`. **O `refaz.sh` apaga o que foi mexido à mão: salve com outro nome** |
| `nomes.json` | Nomes dos três sistemas, TremOS e preços | Editar e rodar `refaz.sh` |
| `marcas/*.svg` | As três marcas e a do TremOS, sem nome; `nome-*.svg` são os nomes, já em curvas | Desenho em `desenha_tremos.py` |
| `avisos/<quem>/*.svg` e `.png` | Peças para a interface, todas do mesmo tamanho: empilhar no mesmo lugar, na ordem de `ORDEM` em `desenha_avisos.py`. `boca_0` fechada a `boca_3` em O; `olhos_fechados` para piscar | `desenha_avisos.py` |
| `avisos/fundo.*`, `avisos/placa.*` | Fundo e placa. A placa estica em 9 fatias, margem de 100 px | `desenha_avisos.py` |
| `avisos.json`, `avisos.anicraft` | Textos e tempos da prévia. No jogo, o texto é da interface | `avisos.json`; `monta_avisos.py` tem a mola, a fala e a saída |
| `logo.svg`, `logo.png`, `logo-no-menu.json` | Logo parado, sem fundo, e onde ele fica no menu | Sai do `monta_logo.py` |
| `menu-fundo.png`, `logo-ultimo-quadro.png` | Área de trabalho sem o logo e com ele, idênticas ao fim do vídeo | `refaz.sh` |

As peças em `pecas/` e `pecas-tremos/` saem de `desenha.py` e `desenha_tremos.py`: mude lá, não no SVG. Os sons são calculados em `som.py` (onda e ruído), sem gravação de ninguém.

## Origem e licença
Tudo foi desenhado por Claude (IA) em 28/12/2026, em SVG escrito por código, sem gerador de imagem e sem arte de terceiros. Fontes: IBM Plex e Lato, ambas SIL OFL 1.1; não estão copiadas aqui e entram na lista de créditos se forem para o jogo.
