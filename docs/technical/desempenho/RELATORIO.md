# O UI Toolkit aguenta a pior cena?
**Neste computador, sim, com folga: a decisão 1 fica de pé.** No PC de 4 GB com RX 580 ainda não está provado; a memória é o ponto apertado.

**Onde:** Ryzen 5 5500, RTX 5060, 32 GB, Linux; Unity 6000.7.1f1, build de desenvolvimento, Vulkan (o log confirma a RTX 5060). **Como:** 15 s por rodada depois de 3 s de aquecimento, 3 repetições, uma por vez. Duas rodadas de 60 s (A e B) deram as mesmas medianas de CPU que as de 15 s feitas logo depois (diferença de até 4%). O 99% muda mais: vai com o ruído, porque outros agentes trabalhavam (carga de 1 a 12 em 12 linhas).
**Tela virtual, nenhuma janela na tela real.** A interface foi desenhada em uma textura de 1920×1080, e a janela tinha 320×180: copiar a janela inteira para a tela virtual levava 72 ms e esconderia o jogo. O "quadro" abaixo inclui a cópia pequena.

## Pior cena, sem limite de quadros (ms; mediana das 3 e, entre parênteses, a pior delas)
| Variante | Quadro 99% | CPU da tela 50% | CPU da tela 99% | Placa 50% | Desenhos |
|---|---|---|---|---|---|
| A: elementos, fogo em `Painter2D` | 6,7 (11,6) | 1,26 | 2,2 (4,4) | 1,57 | 55 |
| B: elementos, fogo em textura | 4,1 (9,5) | 0,37 | 0,6 (1,4) | 0,95 | 12 |
| C: chuva e fogo em uma malha cada | 4,1 (7,8) | 0,34 | 0,5 (0,9) | 0,92 | 9 |
| D: chuva em malha, fogo em material | 5,3 (11,8) | 0,53 | 0,9 (3,0) | 0,93 | 57 |
| **E: chuva em malha, fogo em textura** | 4,0 (13,6) | 0,33 | 0,5 (2,6) | 0,91 | 14 |

Com a atualização por cima, a mediana da CPU da tela não sobe, e a placa gasta uns 0,07 ms a mais. O pior 99% do quadro foi 12,7 ms (A). Limitado a 60, a mediana do 99% fica entre 16,7 e 17,1 ms: é a espera do limitador, não trabalho. Entre B, C e E, a diferença é menor que o ruído.

| Meta | Resultado aqui |
|---|---|
| Quadro, 99% até 16,6 ms | **Passa** sem limite. A 60 a meta é impossível no papel (um quadro dura 16,67): troque por "até 17,5 ms" |
| CPU da tela até 8 ms | **Passa**: 99% entre 0,5 e 0,9 ms em B, C, D e E, e 3,2 ms na rodada mais ruidosa. Na A, 2,2 e 5,9 |
| Câmera até 1 ms | **Passa**: de 0,1 a 0,4 ms, comparando com e sem ela. Não precisa cair para 15 quadros |
| 0 B por quadro | **Passa, com uma regra:** a pose não pode usar `visibility`. Sobram uns 20 quadros com memória em 15 s, no ritmo do texto do relógio |
| RAM até 700 MB, vídeo aberto | **Passa raspando:** pico de 676 MB sem modo de desenvolvimento (735 com ele). Sem vídeo, 543 a 569 MB. Falta o resto do jogo |

## Fogo e figurinhas: use a E
- **Fogo em textura, dentro da janela:** uma folha com os 8 quadros, malha refeita só quando o quadro muda (10 por segundo).
- **Fogo em malha única (C) não serve:** fica na frente de todas as janelas. Veja `capturas/C-fogo-na-frente-errado.jpg`: o fogo das janelas de trás queima o e-mail.
- **Fogo em material (D) funciona no Vulkan**, com ordem certa, mas quebra os lotes (53 trocas contra 3) e não ganhou nada.
- **Figurinhas em malha:** um elemento em vez de 300. Elementos (B) também passam; se precisar clicar nelas, use B.

## O que mudar na arquitetura
1. Fogo e chuva como acima; tirar `Painter2D` do que muda a cada quadro. Como no protótipo (fogo e escuro pintados, `visibility`): 1,47 ms contra 0,39.
2. **Trocar pose com `scale` 0 e 1, não com `visibility`:** `visibility` criou memória em 210 quadros a cada 15 s e subiu os desenhos de 15 para 69.
3. Peças da câmera em **uma folha só**: soltas, 35 desenhos em vez de 15.
4. Lanterna em um elemento só com textura. Em cinco tiras apareceram riscos claros nas emendas.
5. **Vídeo com `VideoTimeUpdateMode.DSPTime`, sem o acerto de 0,12 s** (abaixo). Vale para o `TocadorDeVideo`.
6. O vídeo entregue tem 30 quadros por segundo; o documento diz 24.

## Vídeo das 18h (3 vezes cada; pausa de 3 s aos 12 s; travada de 0,4 s, de propósito, aos 22 s)
| Modo | Desvio normal e após a pausa | Depois da travada | Saltos no som |
|---|---|---|---|
| Acerto acima de 0,12 s | até 41 ms | volta em 0,5 s | **2 em todas as vezes** |
| **`DSPTime`** | até 29 ms | volta no quadro seguinte | **0** |
| Nenhum dos dois | até 40 ms | volta no quadro seguinte | 0 |

O acerto atrapalha: na travada, lê a hora velha do vídeo, puxa o som para trás e depois corrige de novo. Os arquivos quadro a quadro das duas primeiras rodadas com acerto foram sobrescritos por duas do build sem modo de desenvolvimento, que deram o mesmo; os números das três foram lidos antes. O desvio é entre as posições que a Unity informa; o atraso da placa de som e da tela não entra.

## Som
- **Emendas certas** nos 10 laços, nos 3 tipos de carga (uma gravação cada): nenhuma amostra a mais ou a menos, e sem degrau maior que o do próprio som.
- **As três camadas ficam juntas, amostra por amostra, por 90 s**, nos 3 tipos de carga: começo com volume zero, travada de 0,5 s, pausa de 3 s e emenda aos 76,8 s.
- Música em "comprimido na memória" serve; descomprimidas, as três camadas ocupariam uns 44 MB (conta, não medida).

## O que isto não prova
- **Processador:** o do alvo não está definido. Preso a um núcleo daqui (2 linhas), o 99% do quadro foi 9,7 ms na E e 13,2 na A. Isso imita menos núcleos, não um núcleo mais lento.
- **Placa:** pela força bruta, a RX 580 gastaria de 3 a 4 vezes mais, uns 4 ms. É conta, não medida.
- **Memória:** o driver da NVIDIA entra na conta, e o da AMD é outro. Com 32 GB nada foi para o disco.
- A cena não tem o núcleo (`Sexta`), os sons da partida nem o e-mail sendo escrito.

**Falta no PC fraco:** esta cena na E por 60 s, em tela real; RAM com o vídeo aberto e o sistema cheio; Windows de verdade (o build existe e nunca foi aberto); `DSPTime` no Windows.

**Refazer:** `Ferramentas~/mede.py`. Dados em `Resultados~/`, capturas em `Capturas~/` (as de "sem-lanterna" e a da C são de um build de ensaio, com o mesmo conteúdo).

**O que foi guardado aqui:** a tabela principal, quatro capturas reduzidas e o código, só para leitura. O projeto de teste completo, com arte, som e dados quadro a quadro, ficou fora do GitHub, por ter mais de 30 MB.
