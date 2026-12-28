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
| `Mesa.SemDanca` | A opção "Menos movimento" |
| `Atualizacao.Puxar`, `SoltarBarra`, `Apertar` | Já ligados em `JanelaDaAtualizacao`. `Tecla()` durante a senha vira tentativa; mandar pelos dois caminhos não conta duas vezes |

## Estado
- **Dia:** `Relogio` (17,5 é 17h30), `Travamento`, `AlaFora`, `TelaFalhando`, `IconePiscando`, `Dica` (ícone e alvo da primeira sexta), `EsperaDoJogo`, `QuemGrita`, `AlaOffline`, `AvisosAbafados`, `Esfarelado`.
- **Mesa:** `Icones` (centro), `Janelas` (`Aberta`, `EmChamas`, `Area` já com a dança, o empurrão e o tamanho de agora), `Ordem`, de trás para a frente (`VersaoDaOrdem` avisa que mudou), `Pecas` e `AreaDa(peca)`. Com ícone na mão: `Mira`, `AlvoDaMira`, `MiraServe`.
- **Voo:** desenhe entre `XAntes, YAntes` e `X, Y`, na parte `sexta.Fracao`. O que está na mão segue o ponteiro direto.
- **E-mail:** `Email[i]` tem `Texto`, `Letras`, `Queimada` e `Peca`. Refaça o texto só quando `Versao` mudar.
- **Caos:** `TodosOsCaos`, com `Aberto`, `Quantidade` (avisos, figurinhas) e `Andamento` (de 0 a 1: o puxão do chefe, a pilha, a janela que cresce).
- **Peça:** `Estado`, `Andamento` ao sair da janela, `Chamuscada`, `Presa` e `Enterrada` (embaixo dos crachás: não dá para pegar).
- **Câmera:** `Ala` já andou junto. Só desenhe.

## Finais 3, 4 e 6: o que a tela lê de novo
Uma janela não tem mais tamanho fixo: use `Area.Largura` e `Area.Altura`, não as de `Modelo`. Pode haver duas chuvas e dois chefes ao mesmo tempo: procure o caos pelo id, não pela família.

| Caos (final) | O que ler | O que mostrar |
|---|---|---|
| `santinhos` (3) | `Quantidade`, até 40 | Pop-ups caindo no texto. Cheio, não dá para escrever |
| `briga-da-ala` (3) | `Area` do chat e das outras, `Andamento` | O chat cresce e empurra as janelas, mas nunca para a faixa dos ícones. A ala briga e atira figurinhas |
| `audio-alto` (3) | Janela `player-do-audio`, `AvisosAbafados` | O áudio toca. `TravamentoSubiu` não vem; esconda também os outros sinais de perigo da barra |
| `propagandas` (4) | Janelas `propaganda`, 11 cópias | O X, em `Botao`, abre outra |
| `tarifa` (4) | `Area` da janela `boleto`, `Andamento` | O valor sobe com o tamanho. Em 1, tampa a tela, menos os ícones, e não dá para escrever |
| `navios` (4) | `Area` de todas, `Andamento` (1: o e-mail saiu da tela) | Navios saindo do `estreito`, para a direita. Resolvido, a maré sobe e as janelas voltam sozinhas |
| `folgas` (6) | Janelas `folga`, 10 cópias, sem botão; `AlaOffline` | Com as dez, os colegas ficam offline: ninguém escreve no chat, e o jogo ao vivo não distrai |
| `crachas` (6) | `Quantidade`, até 2000; `Peca.Enterrada` | Pilha na mesa inteira, por cima da peça |
| `cursor-na-lixeira` (6) | `Andamento` | O cursor do chefe. O cookie o afasta por 10 s, sem prender a peça; depois vem outro `CaosAbriu` |

- **Alvos novos:** `teclado` e `estreito` são janelas `fixa`, na doca; `relogio` é um lugar, na barra.
- **Ícones novos:** `cafe`, `carimbo`, `sache`, `previsao` e `cookie`. `Uso` não quer mais dizer só "distrai": veja `Uso.Efeito`. O sachê cola uma palavra queimada (`Colou`); o cookie no teclado digita sozinho (`Esfarelado`, com um `Escreveu` por letra).
- **`Consequencia`:** 17h58 com o áudio no e-mail. A tecla Enter gruda, e o país inteiro recebe.

## Acontecimentos
A lista do quadro, na ordem. `Passar` a apaga, e som, chat, câmera e tela leem a mesma. Os campos de cada um estão em `Acontecimento.cs`. Os textos ficam em `dados.Finais.TextosDe(final)`, com chaves como `caos.valsa.1.texto`.

## Cuidados
- `Agora` é o relógio dos comandos. Quem tiver a hora exata do evento usa `Ponteiro(tempo, ...)`; os outros não precisam.
- Sair para o menu é só largar a sexta: o save fica com as conquistas já ganhas e mais nada.
- `partida.Gravacao` traz o erro de gravação, ou null. Mostre na tela de fim.
- Mudar a posição de janela, ícone ou alvo é em `numeros.json`: a colisão é a mesma do desenho. O gesto inteiro está em `Mesa/Mao.cs`.
- Final novo: uma pasta em `Resources/Finais` e uma linha em `Dados/finais.json`. Família de caos nova: uma classe em `Nucleo/Caos` e uma linha em `Familias.cs`.
