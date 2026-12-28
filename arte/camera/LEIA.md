# Câmera da ala

Peças para montar a cena ao vivo no jogo. Não é um vídeo. As regras estão em `docs/design/camera-e-atualizacao.md`.

**Veja primeiro:** `previa-camera.mp4` (24 s, com o acontecimento ao lado e a câmera no tamanho real), `folha-de-poses.png` (todas as poses) e `previa-so-a-camera.mp4` (só a câmera, em 1220x540).

| Arquivo | O que é | Como refazer |
|---|---|---|
| `originais/<nome>-camera.svg` | Olhos, bocas, braços e objetos novos, nas coordenadas de `../personagens/<nome>.svg` | Editar no VectorCraft |
| `originais/cena.svg` | Sala em peças, em 1220x540 | Editar no VectorCraft |
| `elenco.py` | Quem entra, em que ordem desenha, onde gira | Editar à mão |
| `pecas/<quem>/<peça>.png` | 154 peças com fundo transparente | `monta_pecas.py` |
| `pecas.json` | Tamanho e pivô de cada peça; ordem, pai e posição de cada lugar | `monta_pecas.py` |
| `poses.json` | Peças, giros, olhar e movimento de cada pose, e a força da mola | `camera.py` |
| `camera.py` | Modelo do comportamento: prioridade, mola, piscar, olhar | Editar à mão |
| `previa.py`, `folha.py` | A sequência da prévia e a folha de poses | Editar à mão |

**Refazer tudo:** `bash refaz.sh`, cerca de 2 minutos. Lê, sem mudar, `../personagens/`, `../ferramentas/partes.py`, `../interface/icones/` e duas peças de `../videos/final-07/pecas/`.

## Como montar
- 1 pixel do PNG é 1 unidade da cena de 1220x540. Em 1920x1080 a janela mostra a metade: 610x270.
- Cada personagem fica em `posicao` (o ponto dos pés). Cada lugar fica em `pos`, contado do pivô do pai, e gira no próprio pivô. Desenhe na ordem da lista.
- Trocar de expressão é trocar o PNG do lugar. Giro, posição e tamanho chegam com mola; olhos trocam na hora.
- Ordem da sala: parede, céu, janela, folhinha, buraco, quadro, TV, ar, porta, Mimosa, Cidinha, Seu Geraldão, Tõezim, Minino, cadeira 7, sua mesa e caneca, Seu Tião, fumaça, escuro, luz do fogo, chamas, sinais.
- `pupilas` anda sozinha: é o que faz a ala seguir o ícone. O alcance está em `poses.json`.
- Dentes, crachá e plaquinha têm texto desenhado: na Unity, importar como imagem.

## O que ainda falta
- **Andar:** as pernas são uma peça só. Para sair da câmera, hoje a pessoa só desliza e balança. Faltam pernas separadas e bicho de lado.
- **Reações da tabela que usam poses prontas, mas ainda não foram animadas:** errar, travamento, peça no e-mail, déjà vu, tela apagada e finais 21 a 25.
- **Feriado:** existe parado, em `folha-de-poses.png` e em `Sala.feriado()`. Falta a saída da ala.

## Peças e pivôs
Pivô em pixels do PNG, a partir do canto de cima, à esquerda. "Pai" é o lugar que carrega a peça.

### mimosa: pés em 652;466
| Lugar | Pai | Posição | Peças |
|---|---|---|---|
| sombra | pés | 0;3.2 | `sombra` 276x20, pivô 138;10 |
| rabo | corpo | 120.8;-176 | `rabo` 48x123, pivô 9;10 |
| corpo | pés | 0;0 | `corpo` 254x216, pivô 124;209 |
| cabeca | corpo | -96;-160 | `cabeca` 160x204, pivô 107;114 |
| olhos | cabeca | -26.4;-41.6 | `olhos_base` 77x37, pivô 38;20<br>`olhos_abertos` 76x38, pivô 38;21<br>`olhos_fechados` 78x15, pivô 39;4 |
| pupilas | cabeca | -26.4;-36.8 | `pupilas` 56x16, pivô 28;8 |
| boca | cabeca | -28;31.2 | `boca_parado` 74x19, pivô 36;11<br>`boca_rumina` 71x19, pivô 38;10<br>`boca_muuu` 46x33, pivô 23;14 |
| samambaia | cabeca | -49.6;32 | `samambaia` 62x65, pivô 56;13 |

### cidinha: pés em 896;488
| Lugar | Pai | Posição | Peças |
|---|---|---|---|
| sombra | pés | 0;3.2 | `sombra` 132x18, pivô 66;9 |
| cabelo_tras | cabeca | 0;-2.4 | `cabelo_tras` 135x164, pivô 67;178 |
| pernas | pés | 0;0 | `pernas` 82x55, pivô 41;50 |
| corpo | pés | 0;-40 | `corpo` 108x151, pivô 54;141 |
| braco_D | corpo | -24.8;-104 | `braco_D` 93x98, pivô 35;10 |
| braco_E | corpo | 24.8;-104 | `braco_E_aceno` 79x79, pivô 12;52<br>`braco_E_anota` 64x76, pivô 28;10<br>`braco_E_rosto` 62x69, pivô 12;44<br>`braco_E_baixo` 51x91, pivô 12;10 |
| cabeca | corpo | -0.8;-125.6 | `cabeca` 156x187, pivô 67;181 |
| olhos | cabeca | -0.8;-43.2 | `olhos_base` 63x29, pivô 32;15<br>`olhos_tedio` 63x29, pivô 32;15<br>`olhos_susto` 67x34, pivô 34;18<br>`olhos_alegria` 63x29, pivô 32;15 |
| pupilas | cabeca | -0.8;-40.4 | `pupilas` 44x16, pivô 22;8 |
| oculos | cabeca | -0.8;-46.4 | `oculos` 105x87, pivô 52;24 |
| boca | cabeca | 0;-16.8 | `boca_parado` 37x18, pivô 19;9<br>`boca_reta` 30x10, pivô 15;5<br>`boca_alegria` 45x25, pivô 23;12<br>`boca_o` 22x23, pivô 11;10 |

### seu-geraldao: pés em 1128;466
| Lugar | Pai | Posição | Peças |
|---|---|---|---|
| pernas | pés | 0;0 | `pernas` 122x49, pivô 61;45 |
| corpo | pés | 0;-25.2 | `corpo` 208x148, pivô 104;137 |
| braco_D | corpo | -74.9;-102.2 | `braco_D` 86x104, pivô 47;17 |
| braco_E | corpo | 75.6;-102.2 | `braco_E_dedo` 74x147, pivô 20;123<br>`braco_E_baixo` 86x104, pivô 39;17<br>`braco_E_mouse` 152x127, pivô 126;17 |
| cabeca | corpo | 0.7;-122.4 | `cabeca` 131x141, pivô 65;133 |
| boca | cabeca | 0.7;-14.4 | `boca_manda` 43x24, pivô 22;10<br>`boca_tremida` 44x13, pivô 23;3<br>`boca_alegria` 56x25, pivô 28;10<br>`boca_o` 30x28, pivô 15;10 |
| olhos | cabeca | -0.7;-64.8 | `olhos_base` 66x36, pivô 34;18<br>`olhos_susto` 74x43, pivô 38;23<br>`olhos_alegria` 69x20, pivô 35;9 |
| pupilas | cabeca | -0.7;-61.2 | `pupilas` 44x14, pivô 23;7 |
| sobrancelhas | cabeca | -0.7;-79.2 | `sobrancelhas_bravo` 75x21, pivô 37;11<br>`sobrancelhas_medo` 80x26, pivô 40;19 |
| bigode | cabeca | -0.4;-25.2 | `bigode` 113x54, pivô 56;39 |

### toezim: pés em 424;508
| Lugar | Pai | Posição | Peças |
|---|---|---|---|
| sombra | pés | 0.9;2.6 | `sombra` 164x18, pivô 82;9 |
| pernas | pés | 0;0 | `pernas` 135x109, pivô 65;105 |
| corpo | pés | 0;-88 | `corpo` 81x171, pivô 40;159 |
| braco_D | corpo | -25.5;-88 | `braco_D` 87x121, pivô 53;11 |
| cabeca | corpo | 1.8;-136.4 | `cabeca` 142x106, pivô 71;99 |
| olhos | cabeca | 0.9;-69.5 | `olhos_base` 67x40, pivô 34;20<br>`olhos_susto` 81x48, pivô 40;24<br>`olhos_tedio` 67x40, pivô 34;20<br>`olhos_alegria` 68x22, pivô 34;11 |
| pupilas | cabeca | 0.9;-68.6 | `pupilas` 44x17, pivô 21;9 |
| nariz | cabeca | 0.9;-52.8 | `nariz` 23x32, pivô 10;14 |
| boca | cabeca | 0.9;-17.6 | `boca_alegria` 53x34, pivô 27;17<br>`boca_parado` 54x28, pivô 27;13<br>`boca_reta` 48x23, pivô 24;7<br>`boca_o` 34x40, pivô 17;18<br>`boca_medo` 60x32, pivô 30;15 |
| cabelo | cabeca | 0;-92.4 | `cabelo` 94x71, pivô 48;60 |
| bone | cabeca | 0;-92.4 | `bone` 152x86, pivô 50;66 |
| braco_E | corpo | 29;-88 | `braco_dedo` 75x127, pivô 9;86<br>`braco_baixo` 40x110, pivô 9;11<br>`braco_meio` 80x98, pivô 9;68<br>`braco_alto` 74x164, pivô 8;144<br>`braco_peito` 65x75, pivô 30;11 |
| caneca_pro | braco_E | 59.8;-44 | `caneca_pro` 76x88, pivô 28;27 |
| brilho | caneca_pro | 0;-26.4 | `brilho` 81x25, pivô 34;15 |

### minino: pés em 752;524
| Lugar | Pai | Posição | Peças |
|---|---|---|---|
| sombra | pés | 0;3.5 | `sombra` 136x18, pivô 68;9 |
| pernas | pés | 0;0 | `pernas` 114x59, pivô 56;53 |
| corpo | pés | 0;-39.6 | `corpo` 94x131, pivô 47;109 |
| cracha | corpo | 0;-83.6 | `cracha` 80x88, pivô 40;6 |
| fogo | cabeca | 1.8;-112.2 | `fogo` 80x79, pivô 40;73 |
| cabeca | corpo | 0;-88 | `cabeca` 168x134, pivô 84;131 |
| olhos | cabeca | 0.4;-51 | `olhos_base` 94x49, pivô 47;25<br>`olhos_susto` 106x59, pivô 53;32<br>`olhos_tedio` 94x49, pivô 47;25<br>`olhos_alegria` 94x25, pivô 47;13<br>`olhos_dormindo` 94x18, pivô 47;5 |
| pupilas | cabeca | 0.4;-49.3 | `pupilas` 72x26, pivô 36;13 |
| boca | cabeca | 0;-19.4 | `boca_medo` 35x12, pivô 17;7<br>`boca_parado` 33x13, pivô 16;7<br>`boca_reta` 31x8, pivô 15;3<br>`boca_alegria` 48x25, pivô 24;11<br>`boca_o` 26x30, pivô 13;13<br>`boca_grito` 54x29, pivô 27;14<br>`boca_dormindo` 18x19, pivô 9;9 |
| braco_D | corpo | -27.3;-70.4 | `braco_D_baixo` 63x94, pivô 49;13<br>`braco_D_alto` 97x139, pivô 83;120 |
| braco_E | corpo | 28.2;-70.4 | `braco_E_dedo` 82x84, pivô 14;54<br>`braco_E_baixo` 63x94, pivô 14;13<br>`braco_E_alto` 97x139, pivô 14;120 |

### cadeira-7: pés em 1016;524
| Lugar | Pai | Posição | Peças |
|---|---|---|---|
| base | pés | 0;0 | `base` 160x98, pivô 80;87 |
| encosto | pés | 0;-110.2 | `frente` 126x175, pivô 63;164<br>`costas` 124x174, pivô 62;163 |
| olhos | encosto | 0;-86.4 | `olhos_base` 104x47, pivô 52;25 |
| pupilas | encosto | 0;-79.9 | `pupilas` 56x14, pivô 28;7 |
| boca | encosto | 0;-43.2 | `boca_rancor` 67x24, pivô 33;17<br>`boca_alegria` 80x30, pivô 40;15 |
| assento | pés | 0;-77.8 | `assento` 144x46, pivô 72;40 |
| bracos | pés | 0;-110.2 | `bracos` 194x78, pivô 97;48 |

### seu-tiao: pés em 188;526
| Lugar | Pai | Posição | Peças |
|---|---|---|---|
| cadeira | pés | -7;-74.8 | `cadeira` 159x73, pivô 79;69 |
| corpo | pés | -7;-74.8 | `corpo` 218x130, pivô 92;94 |
| cabeca | corpo | -1.8;-79.2 | `cabeca` 165x170, pivô 83;147 |
| olhos | cabeca | 0;-69.5 | `olhos_base` 95x32, pivô 48;17<br>`olhos_abertos` 93x34, pivô 47;19<br>`olhos_fechados` 94x15, pivô 47;3 |
| pupilas | cabeca | 0;-64.2 | `pupilas` 61x14, pivô 31;7 |
| sobrancelhas | cabeca | 0;-88 | `sobrancelhas` 103x22, pivô 52;12 |
| nariz | cabeca | 0;-57.2 | `nariz` 40x42, pivô 20;20 |
| boca | cabeca | 0;-25.5 | `boca_parado` 103x34, pivô 31;26<br>`boca_alegria` 111x37, pivô 39;26<br>`boca_gole` 40x11, pivô 21;1 |
| mesa | pés | 0;0 | `mesa` 320x85, pivô 160;81 |
| plaquinha | mesa | 103.4;-74.8 | `plaquinha_3` 80x54, pivô 39;50<br>`plaquinha_2` 80x54, pivô 39;50<br>`plaquinha_1` 80x54, pivô 39;50<br>`plaquinha_0` 80x54, pivô 39;50 |
| bolo | mesa | 0;-76.6 | `bolo` 106x89, pivô 53;80 |
| braco_D | corpo | -73.9;-48.4 | `braco_D_caneca` 108x134, pivô 87;82<br>`braco_D_gole` 154x105, pivô 53;76 |

### cena
| Peça | Posição na sala |
|---|---|
| `parede` 1284x605, pivô 642;302 | 610;270 |
| `ceu_manha` 220x176, pivô 110;88 | 142;114 |
| `ceu_tarde` 220x176, pivô 110;88 | 142;114 |
| `ceu_noite` 220x176, pivô 110;88 | 142;114 |
| `janela` 254x188, pivô 127;91 | 142;114 |
| `folhinha` 82x120, pivô 41;9 | 320;50 |
| `buraco` 192x116, pivô 86;53 | 505;90 |
| `quadro` 236x114, pivô 118;1 | 505;36 |
| `tv` 170x141, pivô 85;8 | 738;6 |
| `tv_apagada` 140x84, pivô 70;42 | 738;82 |
| `tv_jogo` 140x84, pivô 70;42 | 738;82 |
| `ar` 200x82, pivô 100;5 | 945;36 |
| `ar_el_nino` 150x132, pivô 83;-10 | 945;36 |
| `ar_la_nina` 162x117, pivô 86;-10 | 945;36 |
| `vao` 140x326, pivô 70;321 | 1135;398 |
| `porta` 140x326, pivô 135;163 | 1200;240 |
| `sua_mesa` 310x106, pivô 155;101 | 1066;548 |
| `sua_caneca` 89x70, pivô 36;65 | 1162;456 |
| `chamas_a` 1272x148, pivô 636;142 | 610;560 |
| `chamas_b` 1272x158, pivô 636;152 | 610;560 |
| `luz_fogo` 1284x604, pivô 642;302 | 610;270 |
| `escuro` 1284x604, pivô 642;302 | 610;270 |
| `susto` 142x72, pivô 71;69 | 0;0 |
| `zzz` 80x86, pivô 20;50 | 0;0 |
| `suor` 32x46, pivô 15;25 | 0;0 |
| `fumaca` 146x114, pivô 80;60 | 0;0 |

## Origem e licença
Desenhado por Claude (IA) em 28/12/2026, em SVG escrito por código e exportado no VectorCraft. Sem gerador de imagem e sem arte de terceiros. Letras: IBM Plex, SIL OFL 1.1.
