# Como a tela usa a sexta

As regras estão todas aqui, em C# puro. A tela manda comandos, chama `Passar` uma vez por quadro e desenha o que lê.

```csharp
// Na tela azul, uma vez. É lento.
var dados = LeitorDaPartida.Ler();

// A cada sexta. A semente vai para o log.
var partida = new SextaNoSave(progresso, dados, textos, Modo.SemRh, semente);
var sexta = partida.Sexta;

// A cada quadro. Posições no palco de 1920x1080.
sexta.Ponteiro(x, y, apertado);              // mesmo com a mão parada; e também a cada evento de apertar e soltar
if (apertouTeclaDeTexto) sexta.Tecla();      // só "apertou": qual tecla foi não entra
sexta.Passar(Time.unscaledDeltaTime);
var conquistas = partida.Conferir();         // as que saíram agora; já pede a gravação
for (var i = 0; i < sexta.Acontecimentos.Count; i++) Reagir(sexta.Acontecimentos[i]);
Desenhar(sexta);
if (sexta.Acabou) Terminar(sexta.Desfecho, sexta.Final, sexta.PistaDe);
```

## Comandos
| Comando | Quando |
|---|---|
| `Ponteiro`, `Tecla` | Acima. O núcleo acha sozinho o que está embaixo do ponteiro: ícone, peça, botão ou título de janela |
| `PerderPonteiro()` | A captura caiu: o ícone volta ao lugar e não conta como arremesso |
| `Pausar()`, `Continuar()` | Pausa. O ícone na mão volta ao lugar |
| `ResponderToezim()` | Clicou para responder no chat |
| `Dispensar()` | Clicou na interrupção de agora; ver abaixo |
| `Mesa.SemDanca` | A opção "Menos movimento" |
| `Atualizacao.Puxar`, `SoltarBarra`, `Apertar` | Já ligados em `JanelaDaAtualizacao`. `Tecla()` durante a senha vira tentativa; mandar pelos dois caminhos não conta duas vezes |

## Estado
- **Dia:** `Relogio` (17,5 é 17h30), `Travamento`, `AlaFora`, `TelaFalhando`, `IconePiscando`, `Dica` (ícone e alvo da primeira sexta), `EsperaDoJogo`, `QuemGrita`, `AlaOffline`, `AvisosAbafados`, `Esfarelado`.
- **Mesa:** `Icones` (centro), `Janelas` (`Aberta`, `EmChamas`, `Area` já com a dança, o empurrão e o tamanho de agora), `Ordem`, de trás para a frente (`VersaoDaOrdem` avisa que mudou), `Pecas` e `AreaDa(peca)`. Com ícone na mão: `Mira`, `AlvoDaMira`, `MiraServe`.
- **Voo:** desenhe entre `XAntes, YAntes` e `X, Y`, na parte `sexta.Fracao`. O que está na mão segue o ponteiro direto.
- **E-mail:** `Email[i]` tem `Texto`, `Letras`, `Queimada` e `Peca`. Refaça o texto só quando `Versao` mudar.
- **Caos:** `TodosOsCaos`, com `Aberto`, `Quantidade` (avisos, figurinhas) e `Andamento` (de 0 a 1: o puxão do chefe, a pilha, a janela que cresce).
- **Peça:** `Estado`, `Andamento` ao sair da janela, `Anexando` (de 0 a 1, até ir sozinha ao e-mail), `Chamuscada`, `Presa` e `Enterrada` (embaixo dos crachás: não dá para pegar).
- **Câmera:** `Ala` já andou junto. Só desenhe.

## Como se chega a um final
Os números estão em `numeros.json`, `sexta.final`.

- **Receitas:** 11 arremessos, na `combinacao` e nas `receitas` de cada `final.json`. Uma, sozinha, abre o final que falta; de um final visto, dá reprise. A fala é `ReceitaDe(icone, alvo)`.
- **Peça:** solta e fora da mão, vai sozinha ao e-mail em `AnexaEm` s, voando nos últimos `VooDaPeca` (`PecaNoEmail` com Icone `"sozinha"`). Sempre entra: no maior buraco; sem buraco, na última palavra escrita; sem texto, na primeira por escrever. Refazer a receita de uma peça do e-mail a põe na frente (`AssuntoMudou`).
- **Fim:** às 18h ou com a barra cheia, vale a peça do e-mail que entrou, ou foi refeita, por último; sem ela, a que saiu por último e está solta ou na mão. Barra cheia com peça é `Final` com `TravouEnviando`; sem peça, `Derrota`. `ReceitaDoFinal` é o arremesso que a fez.
- **Hora:** sem peça no dia, combina até `LimiteSemPeca`; depois que uma sai, até `LimiteDaCombinacao` (16h12).
- **Caos:** a combinação abre um do final, e o chefe, se houver; da segunda em diante, nenhum com `CaosDemais` abertos. O fogo não queima peça.
- **Chefe:** puxando até o fim, só leva a peça de quem já tem um final, antes das 16h12. No resto, `ChefeDesistiu`, e a peça fica `Presa`.
- **Ajuda,** enquanto não saiu peça: em cada hora de `Ajuda`, `DegrauDaAjuda` sobe (`AjudaSubiu`): 1, o ícone (`IconePiscando`); 2, também o alvo (`PistaComAlvo`); 3, a rede, para quem viu menos de `RedeAte` finais. Saiu uma peça, o ícone para e `PistaComAlvo` é null; a pista da reprise continua. O degrau e `PistaDe` ficam: o alvo que a ajuda mostrou é `DegrauDaAjuda >= 2 ? PistaDe.Combinacao[0].Alvo : null`.
- **Rede:** até `LimiteSemPeca`, com a peça da pista ainda por sair, acertar um dos alvos de `Sexta.Ajuda.cs` abre o final dela (`RedeAgiu`).

## Finais 3, 4 e 6: o que a tela lê de novo
Uma janela não tem mais tamanho fixo: use `Area.Largura` e `Area.Altura`, não as de `Modelo`. Pode haver duas chuvas e dois chefes ao mesmo tempo: procure o caos pelo id, não pela família.

| Caos (final) | O que ler | O que mostrar |
|---|---|---|
| `santinhos` (3) | `Quantidade`, até 40 | Pop-ups caindo no texto. Cheio, não dá para escrever |
| `briga-da-ala` (3) | `Area` do chat e das outras, `Andamento` | O chat cresce e empurra as janelas, mas nunca para a faixa dos ícones. A ala briga e atira figurinhas |
| `audio-alto` (3) | Janela `player-do-audio`, `AvisosAbafados` | O áudio toca. `TravamentoSubiu` não vem; esconda também os outros sinais de perigo da barra |
| `propagandas` (4) | Janelas `propaganda`, 11 cópias | O X, em `Botao`, abre outra |
| `tarifa` (4) | `Area` da janela `boleto`, `Andamento` | O valor sobe com o tamanho. Em 1, tampa a tela, menos os ícones, e não dá para escrever. Guardado, volta sozinho depois de `voltaGuardada` segundos |
| `navios` (4) | `Area` de todas, `Andamento` (1: o e-mail saiu da tela) | Navios saindo do `estreito`, para a direita. Resolvido, a maré sobe e as janelas voltam sozinhas |
| `folgas` (6) | Janelas `folga`, 10 cópias, sem botão; `AlaOffline` | Com as dez, os colegas ficam offline: ninguém escreve no chat, e o jogo ao vivo não distrai |
| `crachas` (6) | `Quantidade`, até 2000; `Peca.Enterrada` | Pilha na mesa inteira, por cima da peça |
| `cursor-na-lixeira` (6) | `Andamento` | O cursor do chefe. O cookie o afasta por 10 s, e pelo dobro a cada outra vez, sem prender a peça; depois vem outro `CaosAbriu` |

- **Alvos novos:** `teclado` e `estreito` são janelas `fixa`, na doca; `relogio` é um lugar, na barra.
- **Ícones novos:** `cafe`, `carimbo`, `sache`, `previsao` e `cookie`. `Uso` não quer mais dizer só "distrai": veja `Uso.Efeito`. O sachê cola uma palavra queimada (`Colou`); o cookie no teclado digita sozinho (`Esfarelado`, com um `Escreveu` por letra).
- **`Consequencia`:** 17h58 com o áudio no e-mail. A tecla Enter gruda, e o país inteiro recebe.

## Interrupções leves
Coisas curtas que o `Diretor` põe quando nada visível acontece há 9 a 12 s; com três caos abertos, só aos 14 s. Não são caos: não travam, não contam e acabam sozinhas. No feriado e na atualização não vem nenhuma. A lista, com a duração e a força, está em `numeros.json`, `diretor`.

- **`sexta.Interrupcao`:** a de agora, ou null, com `Id`, `Andamento` (de 0 a 1), `Icone` e `Janela`. O objeto é reusado: não o guarde.
- **Acontecimentos:** `Interrompeu` ao começar e `InterrupcaoAcabou` ao terminar, com o id em `Alvo`. Quem não os conhece os ignora.
- **`sexta.Dispensar()`:** a pessoa clicou no desenho dela. Só vale nas de `Clique`. A mesa não sabe onde o desenho está: quem acerta o clique é a tela, sem passá-lo ao `Ponteiro`. Não clicar não custa nada.
- **Nenhuma janela muda de lugar sozinha** (pedido do usuário). Só `icone-escorrega` mexe na mesa: move `Icone.X, Y`, some sem salto quando a pessoa pega algo e fica parado com "Menos movimento". Os efeitos `pula` e `sopra` continuam no diretor, mas nenhuma entrada os usa.
- Em `numeros.json`, `ala` diz como a ala reage (com a câmera ocupada, a interrupção espera) `semJanela`, com qual janela aberta ela não vem, e `comJanela`, qual precisa estar à vista (o terminal, na fala dele). As da ala pedem a câmera à vista.
- O desenho e os sons de cada id ficam em `Dados/interrupcoes.json` e em `Jogo/Interrupcoes/`.

| Id | O que desenhar | Na mesa |
|---|---|---|
| `chefe-na-porta` | Na câmera, a porta abre, o Seu Geraldão olha e fecha | |
| `ze-palpite` | O Zé sobe da doca com um balão. Clique: ele se recolhe | |
| `mimosa-passa` | A Mimosa atravessa a tela por baixo das janelas | |
| `telefone-toca` | Um telefone treme no canto. Clique: desliga | |
| `cadeira-7-gira` | Na câmera, a cadeira 7 dá uma volta sozinha | |
| `elevador-apita` | Na câmera, a luz do elevador acende e apaga. Ninguém sai | |
| `aviaozinho` | Um avião de papel cruza a tela. Clique: amassa | |
| `luz-pisca` | A luz da ala falha. Com "Menos clarão", só escurece um pouco | |
| `terminal-fala` | O terminal escreve uma linha sozinho | |
| `icone-escorrega` | O ícone de `Icone` escorrega e volta | Desce até 45 px |
| `janela-espirra` | Uma janela espirra, tremendo no próprio lugar | |
| `ventilador` | Vento, papéis voando | |

## Acontecimentos
A lista do quadro, na ordem. `Passar` a apaga, e som, chat, câmera e tela leem a mesma. Os campos de cada um estão em `Acontecimento.cs`. Os textos ficam em `dados.Finais.TextosDe(final)`, com chaves como `caos.valsa.1.texto`.

## Cuidados
- `Agora` é o relógio dos comandos. Quem tiver a hora exata do evento usa `Ponteiro(tempo, ...)`; os outros não precisam.
- Sair para o menu é só largar a sexta: o save fica com as conquistas já ganhas e mais nada.
- `partida.Gravacao` traz o erro de gravação, ou null. Mostre na tela de fim.
- Mudar a posição de janela, ícone ou alvo é em `numeros.json`: a colisão é a mesma do desenho. O gesto inteiro está em `Mesa/Mao.cs`.
- O ritmo dos caos do dia está em `numeros.json`, `sexta.agenda`, e a classe é `AgendaDoCaos`. Mudou um número? Rode `Robo_Metas`.
- Final novo: uma pasta em `Resources/Finais` e uma linha em `Dados/finais.json`. Família de caos nova: uma classe em `Nucleo/Caos` e uma linha em `Familias.cs`.
