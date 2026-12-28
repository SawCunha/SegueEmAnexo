# Como fazer o vídeo de um final
Modelo: este final 7, Sem RH (29,9 s, 10 planos). Regras visuais em `docs/design/arte.md`; a história, no roteiro.

## Passo a passo
1. **Escolha.** Leia o final no roteiro e liste uma ação por plano, no máximo 10 planos. O que não couber sai: não acelere.
2. **Copie** `monta.py`, `som.py`, `refaz.sh` e só as peças que vai usar para `arte/videos/final-NN/`. Troque `final-07` nos três.
3. **Tempo.** Preencha os inícios dos planos no topo de `monta.py`, em quadros (24 = 1 s). O total não passa de 720.
4. **Peças.** Desenhe as novas em um SVG só (`pecas/conta_extras.svg`): cada grupo com `id` é uma peça, com o pivô na origem dele. Olhe a folha inteira antes de animar.
5. **Poses.** Escreva cada plano com `K(nome, peça, início, fim, chaves, pai)`. Chave: `(quadro, o que muda, curva)`; curva `None` segura a pose.
6. **Olhe.** `QUADROS=/pasta bash refaz.sh` guarda os PNG. Monte folhas com um quadro a cada 3 ou 4 e, na pancada, todos. Anote defeitos, corrija e repita: pelo menos duas rodadas.
7. **Som.** Em `som.py`, ponha os mesmos inícios e uma nota no quadro de cada ação. Meça volume e pico.
8. **Entrega.** `bash refaz.sh` gera tudo. Confira duração, taxa, pico e tamanho da pasta (`du -sh`, até 25 MB).

## Tempo de cada passo
| Passo do roteiro | Plano deste vídeo | Quadros | Segundos |
|---|---|---|---|
| Silêncio, o fato | A: calculadora, fogo, última página, boné | 108 | 4,5 |
| Suspense | B: plantão, giz, CONFIDENCIAL | 46 | 1,9 |
| Prova | C: convite | 54 | 2,3 (parado: 2,0) |
| Prova e revelação | D: duas fotos | 52 + 50 | 2,2 + 2,1 |
| Cara do chefe | E: segura, desaba, soluça | 80 | 3,3 |
| A conta, começo | F: viúvo; o mundo adere e lambe lasanha | 52 + 54 | 2,2 + 2,3 |
| A conta, meio | G: enterro, 0:40, atolou | 130 | 5,4 |
| A conta, última piada | H: caminhão, toners, SEM CIANO | 92 | 3,8 |

Texto que precisa ser lido fica parado 2 s ou mais. A última piada precisa de 1 s quieto no fim (aqui, 0,9 s).

## O que dá para reaproveitar
- **Funções de `monta.py`:** `toezim()` monta o personagem inteiro; `braco()` e `caminho()` movem o braço em duas peças, e o que a mão segura vai junto; `fogo()` alterna três chamas; `pula()` e `sacode()`. O `K()` para com aviso se a chave sair do plano.
- **Rosto do Geraldão:** bravo, nervoso, segurando, choro, susto (`g_*`, `ge_*`). É só trocar olho, sobrancelha e boca.
- **Cenários:** plantão, ala, sala do chefe, copa, cemitério de aparelhos, estrada, prateleiras do mundo.
- **Objetos:** `conta_extras.svg` tem caminhão, caixa, coroa, pão, lasanha, micro-ondas com quatro caras e tarjas de texto.
- **Som:** as 11 pistas de `som.py`. A vinheta do plantão deve ser igual em todos os finais.

## Erros a evitar
- Trocar um braço pronto por outro no meio do gesto: pula. Use `braco()`; se precisar trocar, faça na pancada.
- Legenda sobre faixa, visor ou rosto. O lugar dela é em cima; no fim, ela foi para a direita para não cobrir o papel.
- Encher o plano: no enterro, o chefe tapava o viúvo e a caixa tapava a coroa. Reduza e abra espaço antes de animar.
- Objeto jogado passando na frente do rosto na hora do susto.
- Alterar ou apagar `fogo`, `calculadora`, `cursor`, `torradeira`, `*_extras`: os moldes de `arte/ferramentas/moldes` usam essas peças.
- Mexer no `.anicraft` à mão: o `refaz.sh` apaga. Mude `monta.py`.
- `fps=30` só repete quadros (1 a cada 4). Não acelera.
- Limitador no som. Abaixe o `MESTRE` até o pico ficar em -3 dB.
- Muitos arquivos pequenos: neste disco, cada um ocupa 128 KB.

## Arquivos
**Na raiz da pasta só fica um vídeo: a prévia com som.** Os outros não têm som, e quem abre acha que é defeito.

`final-07-previa.mp4` (com som, para ver) · `matriz/final-07-limpo.mp4` (matriz sem sujeira nem som) · `para-unity/final-07.webm` (Unity: VP8, 30 quadros/s, sem áudio) · `para-unity/final-07-som.ogg` (som, para a Unity) · `final-07-som.scraft` e `final-07.anicraft` (editáveis) · `folha-de-quadros.png`. O WAV sai com `WAV=1 python3 som.py`.

## Trabalho real deste final (28/12/2026)
- **Já existia:** 15 s e as peças dos planos A a E.
- **Novo:** 4 planos (viúvo, mundo, enterro com o atolamento, caminhão), 53 peças em `conta_extras.svg`, 4 cenários e o som inteiro (358 notas). Total: 188 camadas, 1.029 chaves.
- **Rodadas:** 3 de imagem (primeira montagem; enterro e caminhão refeitos; pessoas paradas e legenda final) e 3 de som (equilíbrio, fogo e volume), só por medida.
- **Tempo:** uns 15 minutos de agente, do primeiro arquivo lido à entrega. `refaz.sh` leva 1 min 35 s, usando 4 núcleos. Um final sem nada pronto pede também personagens e fotos novos: conte mais.
