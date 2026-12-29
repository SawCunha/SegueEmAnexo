# Loop
**Em uma frase:** o jogador arremessa ícones para estragar o e-mail do jeito certo e segura o caos que isso solta, o que dá um final novo às 18h, ou antes, se o computador travar enviando, e uma pista do próximo.

## Três escalas
| Escala | Duração | Ação | Resposta | O que abre |
|---|---|---|---|---|
| Segundos | 2 a 5 s | Soltar com calma ou arremessar | O caos some, ou a peça e mais caos aparecem | Outro alvo na tela |
| Minutos | 10 min | Combinar, segurar a barra, escolher a última peça | O final às 18h, ou "travou enviando" | Moldura no álbum e pista |
| Sessões | 20 molduras e 5 extras | Tentar outra combinação | O dia muda porque você mudou | Pasta "NÃO É NADA" |

## Mecânica principal: soltar ou arremessar
- **Entrada:** segurar o ícone e soltar. A velocidade do cursor ao soltar decide.
- **Uso (devagar):** age na janela que está embaixo do ícone e resolve um caos. Tira 4 pontos do travamento. Alguns caos também se resolvem com gesto: sacudir, clicar, segurar ou juntar.
- **Arremesso (rápido):** voa, quica na borda, passa por cima do que não reage e estraga a primeira janela que reage. Cada final tem 2 ou 3 receitas; cada objeto da doca puxa para um final.
- **Falha:** o ícone volta ao lugar. Errar custa tempo, nunca o ícone.
- **Peça:** solta, vai sozinha ao e-mail em 6 s, com texto, buraco ou não. Na mão, a contagem para. Vale a última que entrou, e repetir a receita a traz de volta para a frente.
- **Travou enviando:** barra cheia com peça anexada ou solta dá o final dela, na hora. Sem peça, é derrota.
- **Ajuda:** quem não combinou nada vê o ícone às 13h e o alvo às 14h30. Às 15h30, com menos de 3 finais vistos, qualquer arremesso que acerte um alvo abre um final que falta.
- **Casos estranhos:** arremesso que não acerta nada ainda conta como arremesso e impede o final 9. A peça só se perde para o chefe, e só se o save já tem um final, antes de 16h12 e depois de 60 s de puxão sem ser preso nem espantado; refazer uma receita traz outra. O fogo não queima mais a peça. A combinação abre 1 caos, mais o chefe, se o final tem um.
- **Abuso previsto:** esperar o feriado do minuto 5. Quem não faz nada continua sem final, salvo o 9, e os caos do final 9 ainda precisam ser resolvidos. O final 9 vale uma vez. Outro abuso é travar de propósito com a peça no e-mail: dá o final, mas perde a tarde, a troca de final e as conquistas do fim.
- **Respiro:** das 12h às 13h a ala almoça, os caos param e a barra não sobe. O TremOS trava coisas ao acaso.
- **Variedade:** cada sexta usa 7 dos 12 caos do dia, nenhum mais de 2 vezes, e de 5 a 7 acasos.
- **Pausa forçada:** a atualização do sistema para tudo, menos o relógio. Regras em `camera-and-update.md`.

## Números
Os do jogo estão em `Resources/Dados/numeros.json`, `almoco.json`, `acontecimentos.json` e no `final.json` de cada final. Valores iniciais, faixas de ajuste e a medida que os sustenta: `docs/versions/v0.1.0/plans/M001.md`.

**Meta da primeira sexta, sem conhecer receita:** final em 60% ou mais de quem joga ao acaso e quase não resolve caos, 80% ou mais de quem resolve metade e 85% ou mais de quem é cuidadoso.

## Dúvida mortal
Se **soltar ou arremessar com o mouse** não for claro e gostoso, o jogo não funciona: os 25 finais dependem desse gesto. Risco principal: a pessoa arremessar sem querer.

**Menor versão testável:** finais 1, 7, 8 e 9, com 6 tipos de caos, sem arte e sem som.
**Fica se:** quem nunca viu arremessa de propósito, sem ajuda, e pede outra sexta.
**Morre se:** o gesto só faz sentido depois de explicado, ou a pessoa para depois de um final.
**Resposta do teste:** em 2026-12-28, o autor jogou com mouse e achou o arremesso gostoso. Falta quem nunca viu o jogo.
