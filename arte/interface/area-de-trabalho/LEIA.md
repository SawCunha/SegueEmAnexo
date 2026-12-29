# Área de trabalho nova
Segue `docs/design/area-de-trabalho.md`. As provas estão em `provas/` (PNG e SVG com texto editável), `folha.png` mostra as peças novas e `provas/reduzidas-e-cinza.png` é o teste de um segundo.

**Refazer:** `bash refaz.sh`, uns 10 segundos. Peças em `desenha.py`, telas e medidas em `provas.py`. O script reescreve os SVG. `pecas.json` tem o formato de `../pecas/pecas.json`; a leitura e a importação são as mesmas. Os nomes não se repetem entre os dois.

## Medidas em 1920x1080: x, y, largura, altura
| Coisa | Onde |
|---|---|
| Menu | 0, 0, 1920, 36. Texto 22 |
| Área livre, e janela maximizada | 0, 36, 1920, 944 |
| Grade dos ícones | Começa em 12, 48. Célula 120x124, 15 colunas e 7 linhas. Enche a coluna de cima para baixo. Centro do desenho a 46 do alto; etiqueta a 90, texto 22 |
| E-mail | 264, 60, 968, 740. Título 62, rodapé 84, texto 34 com 62 entre linhas |
| Chat | 1256, 156, 640, 440. Título 54, texto 27 |
| Câmera | 1256, 616, 640, 330. Título 46, imagem 624x274 |
| Terminal | Nasce minimizado; abre em 28, 500, 470, 300. Título 44, texto 24 |
| Recado do canto | 1416, 48, 480, 96. O chat começa em 156 para o recado nunca tampar os botões dele |
| Peça solta | Altura 84; largura = 96 + nome + 22. O brilho passa 26 px de cada lado |
| Buraco no e-mail | 230x54, com 22 px livres de cada lado |

| Janela | Mínimo | Mínimo a 150% |
|---|---|---|
| E-mail | 640x420 | 860x540 |
| Chat | 460x320 | 560x400 |
| Câmera | 500x270 | 620x326 |
| Terminal | 440x190 | 520x250 |

## Barra de baixo: 0, 980, 1920, 100
| Parte | x | Tamanho e regra |
|---|---|---|
| Começar | 12 | 164x76, y 992 |
| Bandeja dos objetos | 184 | Altura 76. Cada objeto ocupa 84; a impressora, 140; mais 12 no total. Centro do objeto em y 1020, impressora 1014. Passam até 13 px da barra; em chamas, 30 |
| Botões de janela | 12 depois da bandeja, até 1250 | Altura 76. Largura = espaço dividido pelas janelas, no máximo 204. Vão de 6 até cinco janelas; de seis em diante, 4. Se o maior nome não couber, todos ficam só com o desenho, no máximo 76. Com 6 objetos e 8 janelas, 56 cada |
| Travamento | 1262 | Cara 54x50; trilho em 1324, 1028, 212x40. Riscos em 60% e 85% |
| Pausa | 1546 | 60x60, y 1000 |
| Temperatura e bateria | 1616 | Uma em cima da outra, centros em y 1010 e 1052, texto 30 |
| Relógio | 1752 | 134x88 com a folga. SEXTA 25, hora 46 |
| Mostrar a área de trabalho | 1892 | 28x100, até a beirada da tela |

## Como usar
- **Janela:** `janela_*_ativa` e `janela_*_inativa`. Na inativa, título `#5e5a66` e botões `_apagado`, que continuam clicáveis. **Aviso de caos não rouba a vez:** fica na frente, mas a última janela clicada segue ativa.
- **Botões do título:** `bt_email_*` (células de 40x44 em x +18, +60 e +102, y +9), `bt_chat_*` (54x54, colados à direita), `bt_camera_*` (44x44; fechar à esquerda, +8; os outros a 92 e 50 da direita, y +4) e `bt_terminal_*` (48x42; a 152, 102 e 52 da direita, y +2). Maximizada, troque `maximizar` por `restaurar`.
- **Botão da barra:** `tarefa_ativa` clara, `aberta` azul-escura com risco, `minimizada` só contorno (vale para fechada). Caos em janela à vista: só o `selo_do_caos` com a quantidade. Caos em janela escondida: `tarefa_caos` inteira vermelha e o selo.
- **Ícone parado na mão sobre um botão:** use `_sobre`. Objeto na mira do arremesso: `objeto_*_sobre`.
- **Mudar de tamanho:** o cursor é sempre a seta. Zona de 16 px na borda e 28 nos cantos; nela, mostre `puxar_*_sobre`, e `_apertado` ao puxar. Gire `puxar_canto` para os outros cantos. `alca_do_canto` fica sempre à vista, embaixo à direita.
- **Peça e buraco:** `brilho_peca` em volta da `peca_solta`; `brilho_buraco` com `seta_do_buraco`. Os dois existem e somem juntos. Se respirar, só no tamanho, até 3%, nunca no brilho; parado com "Menos movimento".
- **Texto a 150%:** janelas, ícones e chat crescem 1,5. O e-mail usa 88 entre linhas e rola. A grade vira 180x152, com 6 linhas. O recado vira 1256, 48, 640, 104. Menu e barra não têm altura para 1,5: menu 28, nomes 34, medidores 38, hora 48; saem o trenzinho, a palavra TRAVAMENTO e o "C" da temperatura. No chat sai o anúncio.

## Cores
| Uso | Cor |
|---|---|
| Perigo, só caos | `#d8232a` |
| Fazer agora: peça, buraco, mira | `#ffc928` com contorno `#2a1726` |
| Título ativo: e-mail, chat, câmera, terminal | `#9cc9e3`, `#3f78b5`, `#26304f`, `#27663b` |
| Título inativo; no terminal | `#d9d6cf`; `#5e5a66` |
| Barra, bandeja, botão ativo, botão aberto | `#2a1726`, `#38595f`, `#fff6e0`, `#26304f` |

## O que mudou
- Sai: doca, faixa dos ícones, ampulheta nos objetos, fio amarelo da barra, "Atualizado ontem", bolinhas apagadas e triângulos do travamento.
- E-mail: três bolinhas com símbolo no lugar de cinco sem função. O fechar continua respondendo com piada.
- Câmera e terminal ganham minimizar, maximizar e título ativo; o terminal ganha fechar.
- Relógio, temperatura e bateria em duas linhas, para caber tudo.
- Continuam de `../pecas/`: ícones, fogo, janela da impressora, balões, botões comuns, `comecar_*`, `pausa_*`, `travamento_*`, `relogio_*`, cursores e papel de parede.

**Origem:** desenhado por Claude (IA) em 28/12/2026, em SVG escrito por código, com as peças deste projeto. Nada de terceiros. A imagem dentro da câmera é um quadro de `arte/camera/`.
