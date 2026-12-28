# Loop
**Em uma frase:** o jogador arremessa ícones para estragar o e-mail do jeito certo e apaga o caos que isso solta, o que permite chegar às 18h com um final novo e uma pista do próximo.

## Três escalas
| Escala | Duração | Ação | Resposta | O que abre |
|---|---|---|---|---|
| Segundos | 2 a 5 s | Soltar com calma ou arremessar | O caos some, ou a peça e mais caos aparecem | Outro alvo na tela |
| Minutos | 10 min | Combinar, defender a peça, encaixar no buraco | O final às 18h | Moldura no álbum e pista |
| Sessões | 20 molduras e 5 extras | Tentar outra combinação | O dia muda porque você mudou | Pasta "NÃO É NADA" |

## Mecânica principal: soltar ou arremessar
- **Entrada:** segurar o ícone e soltar. A velocidade do cursor ao soltar decide.
- **Uso (devagar):** age na janela que está embaixo do ícone e resolve um caos. Tira 10% do travamento.
- **Arremesso (rápido):** voa, quica na borda, passa por cima do que não reage e estraga a primeira janela que reage.
- **Falha:** o ícone volta ao lugar. Errar custa tempo, nunca o ícone.
- **Casos estranhos:** arremesso que não acerta nada ainda conta como arremesso e impede o final 9. A peça só entra se houver um buraco no texto; se o fogo for apagado antes de chegar ao e-mail, o antivírus arremessado abre um. O chefe pode puxar a peça mesmo depois de ela entrar, até ser presa com o clipe.
- **Abuso previsto:** esperar o feriado do minuto 5. Resposta: quem não faz nada chega lá com 90% de travamento, e os caos do final 9 ainda precisam ser resolvidos. O final 9 vale uma vez.
- **Pausa forçada:** a atualização do sistema para tudo, menos o relógio. Regras em `camera-e-atualizacao.md`.

## Números
Os do documento e os que faltavam estão nas constantes de `jogo/Assets/Prototipos/Arremesso/Regras/Sexta.cs`. Escolhidos para o protótipo, a confirmar no teste: o fogo passa de janela a cada 15 s, o chefe leva 45 s para puxar a peça, a La Niña volta em 60 s e o antivírus arremessado apaga 4 palavras.

## Dúvida mortal
Se **soltar ou arremessar com o mouse** não for claro e gostoso, o jogo não funciona: os 25 finais dependem desse gesto. Risco principal: a pessoa arremessar sem querer.

**Menor versão testável:** finais 1, 7, 8 e 9, com 6 tipos de caos, sem arte e sem som.
**Fica se:** quem nunca viu arremessa de propósito, sem ajuda, e pede outra sexta.
**Morre se:** o gesto só faz sentido depois de explicado, ou a pessoa para depois de um final.
**Resposta do teste:** em 2026-12-28, o autor jogou com mouse e achou o arremesso gostoso. Falta quem nunca viu o jogo.
