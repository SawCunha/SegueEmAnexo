# Arte
**Sensação em três palavras:** caricato, abafado, solene. A graça é tratar bobagem como crime federal.
**Referências, só pela ideia:** charge de jornal (silhueta exagerada), adesivo (contorno grosso, cor chapada), plantão de TV local (tarja, letra enorme), foto de grupo da família (tudo torto).
**Vista:** de frente, como numa tela. **Resolução:** interface em 1920x1080; vídeo em 1280x720, 24 quadros por segundo.
**Original:** vetor em `arte/`; como refazer cada arquivo está em `arte/LEIA.md`.

## Regras
| Assunto | Regra |
|---|---|
| Paleta | `arte/paleta.gpl`, 31 cores. Cor fora dela só no efeito de foto |
| Perigo | Vermelho `#d8232a`: fogo, caos, plantão e, no máximo, um detalhe pequeno |
| Destaque | Amarelo `#ffc928`: o que se pega, relógio e aviso |
| Traço | Contorno `#2a1726`, nunca preto. Em personagem de 900 px: 9 por fora, 5 a 7 por dentro. Objeto de cenário usa contorno cinza |
| Proporção | Cabeça de 40% a 50% da altura, pernas curtas, mão de 4 dedos. Um exagero por personagem, um só |
| Cor e luz | Chapada, com uma sombra. Luz de cima, à esquerda |
| Fundo | Mais claro ou mais apagado que o personagem, sem contorno escuro |
| Animação | Peças que giram, mais troca de olho, boca e braço. Antes do golpe, recuo; no golpe, achata; depois, passa do ponto e volta |
| Letra | IBM Plex Sans Condensed Bold no vídeo. Interface: ver abaixo |

| Quem | O exagero | Silhueta |
|---|---|---|
| Seu Geraldão | Bigode e barriga | Pera com dedo em riste |
| Tõezim | Pescoço, dentes | Poste com boné |
| Cidinha | Cabelo | Torre com caneta espetada |
| Seu Tião | Pálpebra | Careca, dois tufos e caneca atrás da mesa. A mão esquerda nunca aparece |
| Minino | Olhos e crachá | Cabeçudo com fogo no cabelo |
| Mimosa | Indiferença | Caixa com pernas e samambaia na boca |
| Cadeira 7 | Rancor | Cadeira de braços abertos |

O jogador nunca aparece: é só o cursor.

## A receita do vídeo péssimo
| Desenha-se limpo | Faz-se por efeito |
|---|---|
| Pose, cenário, objeto, letra | Foto: torta de 5 a 9 graus, duas cópias tremidas, flash estourado no miolo, borda escura, dedão borrado, data errada, grão, 5 compressões seguidas (`foto_ruim.py`) |
| Legenda, tarja, carimbo, círculo vermelho | **Nunca** sujar: entram por cima da foto, nítidos |
| Animação inteira | Vídeo: reduz para 432 linhas, desloca a cor, grão leve e volta a 720 (`video_ruim.vf`) |

A piada tem de sobreviver ao efeito. Se a foto ficar ilegível, diminua a compressão, não o enquadramento torto.

**Duração aprovada: 25 a 30 s por vídeo.** O modelo é o final 7, Sem RH (30 s, aprovado em 2026-12-28); o tempo de cada plano e o passo a passo estão em `arte/videos/final-07/COMO-FAZER.md`.

## Interface: o pior de cada um
O computador é moderno e junta os defeitos de três sistemas. Nome: **TremOS**, aprovado em 2026-12-28. Cada janela parece de um sistema:

- **E-mail:** cantos redondos e três bolinhas à esquerda, com símbolo: fechar, que responde com piada, minimizar e maximizar (eram cinco, sem função).
- **Chat:** chapado, quadrado, fechar à direita, com anúncio no rodapé.
- **Câmera:** barra cinza antiga, letra de máquina, fechar à esquerda.
- **Barra de baixo:** uma só, com os alvos numa bandeja, as janelas abertas e os medidores (`area-de-trabalho.md`). Não há mais doca separada. Ícones misturam três temas de propósito.
- **Terminal e três lojas:** cenário, sem função. A atualização é um caos de verdade, em `camera-e-atualizacao.md`.
- **Câmera da ala:** peças, poses e prévia em `arte/camera/`. Falta animar quem anda.

Enfeite sem função não pode parecer botão (`telas.md`). Na amostra, as bolinhas do e-mail e o "Começar" ainda parecem: ao fazer a interface, ou funcionam, ou ficam apagados.

**Piada não é caos.** O jogador distingue na hora:

| | Caos que se resolve | Piada de cenário |
|---|---|---|
| Cor | Barra e borda vermelhas | Cinza ou transparente |
| Forma | Triângulo com "!" e sombra dura | Sem triângulo e sem sombra |
| Lugar | Por cima das janelas | Atrás ou nas barras |

**Leitura em 1920x1080:** e-mail 34 px; chat 27; relógio 38; medidores 32; nada abaixo de 21, e nada importante abaixo de 24. Medidor tem sempre desenho, número e cor. A barra de baixo é a única peça séria: não entra em piada.

## Conforto
- Nada pisca. Fogo e lágrima mudam de forma, não de brilho. Flash é foto parada, nunca clarão de tela.
- Mudança brusca de brilho, só em corte de plano: no máximo 2 em um segundo.
- Tremor até 10 px, por até 8 quadros, uma vez por pancada. O jogo precisa de opção para desligar tremor e sujeira.

## Nunca
Pessoa real, marca real, logotipo, ícone, som ou papel de parede de sistema real. Cor de pele, idade ou corpo como a piada. Dia do mês. Texto dentro da foto suja que precise ser lido.

## Peças
| Peça | Estado |
|---|---|
| 7 personagens | Aprovados. Só Geraldão e Tõezim têm expressões extras |
| Ala, plantão, corredor, sala do chefe | Servem ao final 7; ala e plantão são os mais reusados |
| Final 7, Sem RH | Pronto, com som, e aprovado como modelo |
| Tela e 21 ícones | Alvo visual, não importar |
| Peças da interface | Prontas em `arte/interface/pecas/`, com margens em `pecas.json`. Faltam os símbolos das conquistas, as imagens do álbum e a exportação em 2x |
| Final 7, Com RH; finais 1 a 6 e 8 a 10, Sem RH | Prontos, com som |
| Dona Fiota | Aprovada; nasceu no final 6 (`arte/videos/final-06/`). O cabelo é uma rosca trançada |
| Sons e música | Prontos em `arte/som/`: 47 sons e a lista de uso em `sons.json`. Falta ouvir e testar os laços na Unity |
| Velhinha dos R$ 12 | Aprovada, sem nome; nasceu no final 2 (`arte/videos/final-02/`) |
| Os outros vídeos | A fazer, seguindo o modelo |

## Origem e licença
Tudo desenhado por IA (Claude), em vetor, com VectorCraft 0.27.0 e AniCraft 0.4.0, em 28/12/2026. Sem gerador de imagem, sem peça de terceiros. Fontes IBM Plex e Lato, SIL OFL 1.1. **O uso de IA precisa ser declarado na loja**, conforme a regra de cada uma.
