# Arquitetura

> **RASCUNHO** até o teste do protótipo com pessoas (T001). Nada aqui foi medido. O que o teste pode derrubar está em "Riscos".
> Marcas: **[doc]** conferido na documentação da 6000.7 instalada com o editor; **[TZ]** já funciona no TribunalZureta; **[?]** não verificado.

**Engine:** Unity 6000.7.1f1, URP 2D, C# 9, Mono, Input System. **Alvos:** Windows e Linux x64, só Vulkan.
**PC mais fraco:** 4 GB de RAM e uma RX 580 (decidido em 2026-12-28). **Meta:** 60 quadros por segundo em 1920×1080.

## Decisões
| # | Decisão | Motivo | Recusei | Muda se |
|---|---|---|---|---|
| 1 | **Tudo que se vê na tela é UI Toolkit, em um painel só**, com `PanelRenderer` | O jogo é feito de janelas e texto. Num painel só, bicho, fogo e ícone passam na frente ou atrás de qualquer janela | Sprites: refazer texto, janela e foco. Misto: o painel de tela fica inteiro acima dos sprites, e nada passa entre duas janelas. `UIDocument`: obsoleto [doc] | O teste de desempenho falhar |
| 2 | **Regras em C# puro (`Nucleo`)**, inclusive posição das janelas, voo e colisão | Uma sexta inteira roda em teste, sem Unity | Física 2D e colisão pelo layout | - |
| 3 | **Final é um JSON; família de caos é uma classe C#** | Final com peça vira quase só conteúdo, e os agentes trabalham em pastas separadas | ScriptableObject: o núcleo não o lê. Linguagem de script própria: nenhum final pede | - |
| 4 | **A tela manda comandos e lê o estado; o núcleo devolve uma fila de acontecimentos** | Uma direção só; som, câmera, chat e conquistas ouvem a mesma fila | Eventos C# espalhados, barramento global | - |
| 5 | **Passo fixo de 1/120 s e sorteio próprio com semente** | Mesma semente e mesmos comandos dão a mesma sexta | Contas com `deltaTime`; `UnityEngine.Random` | - |
| 6 | **Uma cena só (`Jogo.unity`), com pilha de telas** | O menu é a mesma área de trabalho, e as Opções abrem no menu e na pausa. "Outra sexta" só cria outra `Sexta` | Uma cena por tela | O carregamento pesar |
| 7 | **Save em JSON versionado, com `.bak`; opções em `PlayerPrefs`** | [TZ], com testes prontos | Salvar no meio da sexta | - |
| 8 | **Vídeo WebM VP8, com som em arquivo separado** | VP8 é o recomendado no Linux [doc] e já toca nos dois [TZ] | H.264: a Unity não o importa no Linux [doc] | - |
| 9 | **Câmera da ala é cena de interface com personagens por peças** | Reage na hora e deixa o bicho sair da janela | Vídeo; segunda câmera com `RenderTexture` | - |

## Sistemas
As setas vão em um sentido: `Jogo → Nucleo`. No núcleo, só `Sexta` conhece os outros sistemas da partida.

| Sistema | Responsável por | Conhece | Onde fica |
|---|---|---|---|
| Sexta | Relógio, ordem do passo, vitória, empate, derrota | Todos os da partida | `Nucleo/Sexta` |
| Mesa | Janelas, ícones, mão, voo, colisão, bloqueio da entrada | Números | `Nucleo/Mesa` |
| E-mail | Palavras, letra seguinte, buracos, peças, assunto vencedor | Números | `Nucleo/Email` |
| Caos | Famílias, travamento, atualização do sistema | Mesa, E-mail | `Nucleo/Caos` |
| Combinação | Receita, déjà vu, pista, sorteio do dia | Catálogo, Caos, E-mail | `Nucleo/Sexta` |
| Ala | Onde está cada um e qual reação mostra | Acontecimentos, estado da Sexta | `Nucleo/Ala` |
| Catálogo | Ler e conferir finais, caos, números, conquistas, textos | - | `Nucleo/Conteudo` |
| Progresso | Save, molduras, pistas, contadores, conquistas | Catálogo, resultado e acontecimentos | `Nucleo/Progresso` |
| Tela da partida | Desenhar a mesa, a câmera e os caos; mandar comandos | Núcleo | `Jogo/Mesa`, `Jogo/Caos`, `Jogo/Ala` |
| Vídeo, som, telas | Vídeo das 18h, efeitos, música, menu, opções, pausa | Núcleo | `Jogo/Video`, `Jogo/Som`, `Jogo/Telas` |

```
jogo/Assets/SegueEmAnexo/
  Nucleo/       SegueEmAnexo.Nucleo      noEngineReferences; só Newtonsoft
  Jogo/         SegueEmAnexo.Jogo        → Nucleo, Unity.InputSystem
  Testes/       SegueEmAnexo.Testes      EditMode → Nucleo, Jogo
  TestesPlay/   SegueEmAnexo.TestesPlay  PlayMode → Nucleo, Jogo
  Compilacao/   já existe; hoje aponta para o protótipo, e a E01 troca
  Resources/
    Dados/      numeros, camera, atualizacao, conquistas, textos.pt-BR (.json)
    Finais/07-impressora/   final.json, textos.pt-BR.json, moldura, video-sem-rh.webm, som-sem-rh.ogg
    Personagens/, Icones/, Sons/
```
`Resources` porque tudo vai no pacote e o caminho sai do id; não há conteúdo baixado que peça Addressables. O Newtonsoft hoje só vem de carona com `com.unity.pipeline`: a E01 o põe no `manifest.json`.

## Camadas da tela
De trás para a frente: papel de parede · e-mail · outras janelas (cada uma com o próprio fogo) · avisos que se multiplicam · gente e bicho fora da câmera · peças · ícones · escuro do final 8 · barra de tarefas · atualização do sistema · conquista · telas (pausa, fim) · seta. O botão ⏸ sobe acima da atualização enquanto ela estiver aberta.

- Mover é só `translate`, `rotate` e `scale`, com `UsageHints.DynamicTransform` posto antes de entrar no painel [doc]. Nunca `left`, `top` ou `width` por quadro: refazem o layout [doc].
- Fogo: quadros de textura trocados, dentro de cada janela. Figurinhas: uma malha só. Nunca `Painter2D` no que muda a cada quadro. Medido em `desempenho/RELATORIO.md`.
- Mostrar e esconder pose ou camada: `scale` 0 e 1, não `visibility`, que cria memória e multiplica os desenhos. Lanterna em um elemento só.
- Figurinha, aviso e crachá: elementos criados na carga e reusados.
- Coordenada única de 1920×1080, para desenho e colisão. O tremor é só desenho. A valsa muda a posição de verdade, no núcleo; "Menos movimento" zera a amplitude, e o travamento continua igual.

### Teste de desempenho, antes da E03
Melhor na E01, com retângulos no lugar da arte: o fogo já nasce lá.

**Pior cena:** 25 janelas dançando e em chamas, 300 figurinhas caindo, 15 ícones (3 voando), 4 bichos andando, câmera da ala com 7 personagens reagindo, tela apagada com lanterna. Depois, a mesma com a atualização por cima.
**Compare:** (A) um elemento por figurinha e fogo em `Painter2D`; (B) o mesmo, com fogo em textura; (C) chuva e fogo em uma malha só cada (`generateVisualContent`) ou em material próprio (`unityMaterial`, UI Shader Graph [doc]).
**Como:** build de desenvolvimento, Linux e Windows, Vulkan, 1920×1080, 60 s por variante, com `ProfilerRecorder`. Editor não vale.
**Passa** com as metas de "Orçamento". **Se falhar:** 1) C; 2) menos figurinhas, maiores; 3) só chuva e fogo em sprites, numa `RenderTexture` mostrada como fundo de um elemento. As janelas ficam em UI Toolkit em todos os casos.

## Dados do jogo
Número de equilíbrio fica em `numeros.json`; o que é de um caos fica no caos. Mudar número não pede código.

**Exemplo, final 7** (`Finais/07-impressora/final.json`)
```json
{
  "id": 7,
  "combinacao": [{ "icone": "calculadora", "alvo": "impressora" }],
  "fecha": "peca",
  "peca": { "id": "ultima-pagina", "saiDe": "impressora", "espaco": 1 },
  "caos": [
    { "id": "sem-ciano", "familia": "multiplica", "abreODia": true,
      "janela": "aviso-ciano", "comeca": 3, "porClique": 1, "teto": 12,
      "resolve": [{ "icone": "clipe", "em": "aviso-ciano" }] },
    { "id": "valsa", "familia": "midia", "abreODia": true,
      "janela": "assistente-ze", "som": "valsa", "efeito": "danca",
      "resolve": [{ "icone": "mudo", "em": "assistente-ze" }] },
    { "id": "fogo-impressora", "familia": "fogo", "abreODia": true,
      "foco": "impressora",
      "resolve": [{ "icone": "antivirus", "em": "janela-em-chamas" }] }
  ],
  "cidinha": {
    "sai": "valsa",
    "entra": { "id": "roda-de-conversa", "familia": "briga", "janela": "chat",
               "resolve": [{ "icone": "cafe", "em": "chat" }] }
  }
}
```
`comeca` e `teto` vêm do protótipo; `espaco: 1` é provisório. Nome, falas e títulos ficam no `textos.pt-BR.json` da pasta. Vídeo e moldura são achados pelo nome do arquivo.

- **Combinação** é uma lista: o final 8 tem dois arremessos, e "qualquer janela" é um alvo. `furaEmail` existe só nos finais que abrem o próprio buraco, como o 1.
- **`fecha`:** `peca`, `vazio` (8), `intacto` (9) ou `regra` (21 a 25).
- **`abreODia: false`** em caos que mexe na peça. Os do final 9 usam `"quando": "feriado"`.
- **Cidinha** troca um caos; sem o bloco, vale o do Sem RH. Combinação e peça não mudam.
- **Família** é uma classe em `Nucleo/Caos` e um desenho em `Jogo/Caos`. São as 10 de `escopo.md` mais as próprias de cada final. O id liga à classe numa tabela escrita à mão, sem reflexão.
- **Regra da sexta:** 21 a 25 mudam o dia todo. Cada uma é uma classe, só uma ligada por vez.

**Honestidade:** final com peça e famílias prontas é JSON, textos e arte. O 8, o 9 e os extras pedem código.
O catálogo é conferido ao abrir no editor e em teste: id, ícone, alvo, janela, família, texto e arquivo que não existam são erro.

## Relógio, sorteio e travamento
- `Sexta.Passar(dt)` acumula e anda em passos de 1/120 s: a 4500 px/s são 38 px por passo, e o ícone não atravessa a bateria. A tela interpola o que voa; o que está na mão segue o ponteiro direto. `dt` acima de 0,1 s é cortado.
- 600 s de partida são 9h às 18h. O relógio só anda depois que a tela azul some.
- Dois sorteios: o das regras (gerador pequeno, nosso, com a semente no log) e o do enfeite, que nunca muda regra. `System.Random` não serve para as regras: a sequência pode mudar com o runtime.
- **Travamento:** `caos abertos × dt ÷ 4`, menos 10 por caos resolvido. Só `Travamento` escreve na barra.
- **Pausa:** para de chamar `Passar`, pausa o vídeo e usa `AudioListener.pause`, que congela o som [doc]. O som do menu ignora a pausa. Perder o foco pausa, a menos que a opção esteja desligada. Só uma classe escreve `Application.runInBackground`, hoje ligado no projeto.

## Entrada: mirar, usar e arremessar
```
mouse real ─┐
teste Play ─┴► Input System ► eventos do UI Toolkit ► Ponteiro (Jogo) ► amostra (tempo, posição, apertado) ─┐
teste Edit ─────────────────────────────────────────────────────────────────────────────────────────────────┴► Mao (Nucleo) ► Usar ou Arremessar
```
- `Mao` guarda os últimos 80 ms, calcula a velocidade ao soltar e compara com o limiar. A mira mostra **a mesma conta** que decide. Limiar, impulso, atrito e raio ficam em `numeros.json`.
- Mão parada também gera amostra a cada quadro: sem isso, parar e soltar viraria arremesso (visto no protótipo).
- Um ponteiro por vez, capturado no palco. Perder a captura devolve o ícone ao lugar.
- O teste nunca chama `Usar` ou `Arremessar`: manda amostras ou eventos do Input System.
- **Tecla:** só interessa que uma tecla de texto foi apertada. O jogo não guarda qual, nem no e-mail.

### Quem recebe a entrada
Um lugar só decide, `DonoDaEntrada`, nesta ordem: **telas** (pausa, fim) → **atualização do sistema** → **mesa**. Esc e ⏸ são lidos antes dos três; o X da janela e o Alt+F4 são do sistema e nunca são interceptados.

## Atualização do sistema
É um caos com família própria (`atualizacao`) e dois tipos, `espera` e `senha`. Quantidade, duração, tentativas, sistemas e finais em que não aparece são dados de `atualizacao.json`, com as regras de `docs/design/camera-e-atualizacao.md`.

- **Bloquear:** a camada cobre a mesa e recebe o ponteiro, e o núcleo recusa pegar, soltar e escrever enquanto `Mesa.Bloqueada`. São duas travas: a do núcleo é a que o teste confere. Por baixo, só o relógio anda: travamento, fogo, puxão do chefe e caos com tempo param.
- **Teclas:** na `espera`, são ignoradas. Na `senha`, vão só para ela: qualquer tecla, ou um clique no campo, desenha bolinhas em número sorteado, e a tentativa vai sozinha 0,8 s depois. Aos 12 s, aceita sozinha. Nenhuma tecla escreve no e-mail.
- **Ícone na mão ou no ar:** a atualização espera para começar. Se a mão perder a captura por outro motivo, o ícone volta ao lugar e **não** conta como arremesso. Janela e peça ficam onde estavam.
- **Senha descartada na hora:** a camada de entrada passa ao núcleo só "apertou". O campo é desenhado por nós, **não é `TextField`**, que guardaria o texto. Nenhum caractere vai para variável de classe, acontecimento, save, log ou captura de teste. A janela diz que ninguém sabe a senha e que qualquer tecla serve.

**Já existe** em `Nucleo/Caos/Atualizacao` e `Jogo/Caos/Atualizacao`, com demonstração em `Prototipos/Atualizacao`. Para ligar à partida:
1. A `Sexta` implementa `ISituacaoDaSexta` e cria `AtualizacaoDoSistema`. A cada passo: relógio, `Passo(dt)`, `Para(parte)` antes de andar cada parte, e esvaziar `TentarLer`.
2. Mesa e e-mail perguntam `Aceita(...)`. Pausa liga `Pausada`. Chat e câmera ouvem os acontecimentos.
3. `Atualizacao.uxml` fica na área de 1920×1080, acima da barra de tarefas e abaixo do ⏸. `JanelaDaAtualizacao` nasce antes de outros ouvintes de tecla.
4. O save ganha `MemoriaDaAtualizacao`, com padrão e proteção contra nulo, gravada só quando a sexta termina.
5. O sorteio dela (`SorteioDaAtualizacao`) vira o sorteio das regras da `Sexta`: um só para os dois.

## Câmera da ala, ao vivo
1. A cada passo, o núcleo põe na fila o que aconteceu: `Arremessou`, `Acertou`, `PegouFogo`, `JanelaCaiu`, `TravamentoSubiu`, `Resolveu`, `Feriado`...
2. `Ala` lê a fila no mesmo passo. Cada pessoa tem um **estado de base**, que sai da situação (calma, em chamas, fora, na mesa do jogador), e no máximo uma **reação** curta por cima.
3. `Jogo/Ala` desenha o resultado no mesmo quadro. Não decide nada.

**Reações ao mesmo tempo:** `camera.json` diz, por acontecimento, quem reage, a pose, a prioridade, a duração e o descanso. Por pessoa, vence a prioridade maior; no empate, vale a mais nova. Na câmera inteira, uma reação grande por vez, e os outros seguem na base. Quem perde é **descartado, não entra em fila**: reação atrasada não é ao vivo. Risco à peça e fogo vêm acima de piada.

**Já existe** em `Nucleo/Ala` e `Jogo/Ala`, com demonstração em `Prototipos/Ala`. Para ligar à partida: a cada passo, `ala.Passar(dt, situacao, fila)`, com a fila da sexta traduzida para `AcontecimentoDaAla`; a cada quadro, `camera.Mostrar(ala, dt)`. Falta somar `PecasDaAla.Caminhos()` ao carregamento, ligar as duas opções de conforto e desenhar na mesa quem estiver em `NaMesa`. Medido aqui, com RTX 5060: cerca de 0,25 ms por quadro.

**Sair da câmera:** é a mesma pessoa mudando de lugar (`NaCamera`, `NaMesa`, `Fora`), nunca uma cópia. Finais 5, 10, 22 e 23 dependem disso.

**Personagem:** camadas de corpo, olhos, boca e braço, como o `Boneco` [TZ]. Troca de pose liga e desliga camada já carregada; não troca imagem no meio da partida.
**Custo:** cerca de 7 pessoas × 6 camadas, uns 45 elementos num retângulo recortado. Estimativa: até 1 ms de CPU, perto de 1/8 do orçamento da tela. Chuva e fogo devem pesar mais. O teste mede com a câmera ligada e desligada. Se pesar, ela anima a 15 quadros por segundo, o que combina com câmera ruim; a reação continua entrando na hora.

## Salvamento
**Onde:** `persistentDataPath`, `save_1.json` a `save_3.json`. A pasta usa o nome da empresa e do produto [doc]: **fechar os dois antes do primeiro build público**, ou o save "some".

| Campo | Conteúdo |
|---|---|
| `versao` | Começa em 1 |
| `molduras` | Por modo (`semRh`, `comRh`, `extras`) e id: `data`, `videoVisto`, `nova` |
| `pistas` | Por modo e id: ícone ou alvo revelado |
| `conquistas` | Por id: `data`, `nova` |
| `contadores` | Andamento das conquistas e números lidos no final 24 |
| `pastaAberta`, `sextaEscolhida`, `diasDoTiao`, `penaDoCursor` | Extras, 23 e 24 |
| `extrasQueFalharam` | Para a pista mais clara |
| `achados` | Easter eggs, por id: a sexta em que saiu; e o pedido da padaria pendente |
| `ultimoModo`, `jaJogou` | Menu e tela azul |

`extrasQueFalharam` e os números do final 24 não estão na lista de `telas.md`, mas as regras de lá e do roteiro pedem. Total do álbum, folhinha e cadeira vazia são calculados, não gravados.

- **Quando:** às 18h antes do vídeo; na derrota; na hora em que ganha conquista; ao ver o vídeo até o fim; ao abrir moldura nova. Sair no meio descarta os contadores da sexta, e as conquistas ganhas ficam.
- **Como:** monta o texto na thread principal e grava em **uma** fila de fundo, para o disco não engasgar um arremesso: `.tmp`, `Flush(true)`, `File.Replace` com `.bak`. Fechar espera a fila. O final 23 só fecha depois de a gravação confirmar.
- **Recuperar:** principal ruim usa o `.bak`; os dois ruins viram `.corrompido-*` e o save aparece danificado; versão mais nova ou ilegível nunca é sobrescrita [TZ].
- **Versão:** campo novo com padrão não migra; mudança de sentido ganha uma migração e um save antigo de exemplo no teste.
- **Fora do save, em `PlayerPrefs`:** opções, último save usado, abertura já vista.

## Textos, vídeo, som e conquistas
- **Textos:** `Dados/textos.pt-BR.json` para a interface e um por final. No UXML, `#chave`; no código, `Textos.De("chave")`. Chave sem texto aparece na tela e falha no teste. Só português: sem troca de idioma.
- **Vídeo das 18h:** 1280×720, 24 ou 30 quadros por segundo, 25 a 30 s, numa `RenderTexture` dentro da janela. O som é um `AudioSource`, e a sincronia vem de `VideoTimeUpdateMode.DSPTime`: medido no Linux, até 29 ms de desvio e nenhum salto; o acerto de 0,12 s do TribunalZureta fazia o som saltar. Pausa e pulo param os dois. Falta testar no Windows [?].
- **Legenda:** na interface, por cima do vídeo, com tempos no JSON do final, para corrigir texto e aumentar letra sem refazer o vídeo (PROPOSTA; muda como `arte.md` faz hoje). Tarja e carimbo continuam no vídeo.
- **Se o vídeo falhar:** mostra a moldura e o texto do final. O final já está salvo.
- **Efeitos** ouvem a fila de acontecimentos. Volumes: geral, música, efeitos e vídeos.
- **Conquistas:** `conquistas.json` com id, grupo, raridade, secreta, métrica e meta. Métrica é um contador do save ou um feito da sexta. Contam desde a E01, mesmo sem tela. Id publicado não muda.

## O que vem do TribunalZureta
Copiar e adaptar, com novo namespace; nada de dependência entre os projetos.

| Reaproveita | Como adaptar |
|---|---|
| `RepositorioPerfil`, `Migracoes`, `Json` e os testes de save | Trocar os dados, zerar as migrações, gravar em fila de fundo |
| `Perfil` (conceder conquistas, novas, andamento), `TelaDeConquistas`, `Navegacao` | Métricas nossas, 4 raridades, grupo "Secretas" |
| `ServicoPerfil`, `Textos`, `TabelaDeTextos` | Um idioma, um arquivo por final |
| `Nucleo/Tela`, `Jogo/Tela` | Quase inteiro: resolução, modo e desfazer em 15 s |
| `RitmoDeQuadros`, `SegundoPlano` | Meta de 60, sem proteger a IA |
| Abertura de `MenuInicial`: preparar, tocar, acertar som, recomeçar se acabar cedo, falhar sem travar | Separar em `TocadorDeVideo`, que serve ao logo e aos 25 vídeos |
| `AvisosDaAbertura`, `Animacao`, `Boneco`, `MenosMovimento` | Personagens nossos; `Boneco` ganha braço |
| `BotoesFalsos`, `MouseDesligado`, `SemSom` | Direto; o de som perde a parte da IA |
| `scripts/build.py` e `Compilador` | Só a ideia: compilar numa cópia, conferir e empacotar. O nosso exige só Vulkan |

**Não serve:** IA, voz, microfone, julgamento, registro de falas, partida pela metade, idiomas, troca de botões, limite de 30 quadros (existe para poupar a placa para a IA) e uma cena por tela. **Não repetir:** `MenuInicial` com 666 linhas e `JulgamentoEmCena` com 1.093.

## Orçamento
Metas são PROPOSTA, a medir num PC de 4 GB de RAM com RX 580. A placa sobra para o jogo; o aperto é a memória, sobretudo com vídeo aberto e texturas carregadas.

| Medida | Meta | Pior cena | Medido em |
|---|---|---|---|
| Quadro, 99% deles | até 17,5 ms a 60 | a do teste acima | 4,0 ms sem limite, com RTX 5060 |
| CPU da tela (UI Toolkit) | até 8 ms | a mesma | 0,5 ms, com Ryzen 5 5500 |
| Câmera da ala | até 1 ms | 7 pessoas reagindo | 0,1 a 0,4 ms |
| `Sexta.Passar` | até 0,5 ms | todos os caos abertos | não medido |
| Memória criada por quadro na partida | 0 B, fora de texto que mudou | a mesma | não medido |
| RAM do jogo | até 1 GB (era 700 MB; o usuário aumentou em 2026-12-28). O sistema já ocupa boa parte dos 4 GB | vídeo aberto | não medido |
| Carregar a partida | até 2 s | "Jogar", na segunda vez | não medido |
| Vídeos | até 10 MB cada, 250 MB no total | 25 vídeos | não medido |

## Testes
| Camada | O que prova | Onde |
|---|---|---|
| Regras | Cada final possível por amostras de ponteiro; déjà vu, feriado, derrota; mesma semente, mesma sexta; resultado igual a 30, 60 e 144 quadros | EditMode, só núcleo |
| Conteúdo | Todo JSON abre e só cita o que existe; todo caos tem solução; todo texto existe | EditMode |
| Save | Arquivo ruim, `.bak`, versão nova, disco cheio, migração | EditMode, pasta temporária |
| Ala | Prioridade, descarte, pessoa em um lugar só | EditMode |
| Atualização | Mesa recusa comandos; ícone na mão não conta; pausa abre por cima; uma sequência marcadora digitada na senha não aparece em save, log nem e-mail | EditMode e PlayMode |
| Tela | Arrastar, soltar, arremessar, pausar e navegar pelo Input System | PlayMode |
| Build | "-roteiro": joga sozinho, salva capturas, falha se houver exceção ou não for Vulkan | Linux e Windows |

O UI Test Framework simula arrasto no painel [doc], mas pula o Input System; por isso não é o caminho principal.

## Build
Editor chamado direto, como no `CLAUDE.md`; **nunca o comando `unity`**. `Compilador` gera os dois alvos com **Mono**: é o que está instalado aqui, e o Windows sai do Linux. O build para se a lista de APIs não for só Vulkan. O protótipo e o atalho de teste dos extras não entram no build público. Windows precisa ser aberto num Windows de verdade a cada entrega.

## Regras do código
Copiar para o `CLAUDE.md` quando este documento sair de rascunho.
1. `Nucleo` não usa `UnityEngine`. Regra do jogo só existe nele.
2. A tela lê o estado e manda comando. Nunca muda regra, e desenho não decide acerto.
3. Número de equilíbrio e texto ficam em JSON, nunca no código.
4. Final novo começa pelo JSON. Classe nova só se nenhuma família servir.
5. Na partida, tempo e sorteio vêm da `Sexta`; nada de `Time`, `DateTime` ou `Random` no núcleo.
6. Mover na tela é `translate`, `rotate` e `scale`. Nada de LINQ, `Q()` ou texto novo a cada quadro.
7. Animação consulta `MenosMovimento`; brilho consulta `MenosClarao`. Nenhum dos dois muda o resultado.
8. O que a pessoa digita nunca é guardado nem escrito no log.
9. Campo novo do save entra com padrão, teste e, se mudar o sentido, migração.
10. Estático só com `[AutoStaticsCleanup]`: o Play não recarrega o domínio [TZ]. Protótipo não é referenciado.

## Riscos
| Risco | Resposta |
|---|---|
| UI Toolkit não aguenta a pior cena | Teste na E01, com as três saídas já escolhidas |
| Vulkan falha em placa antiga no Windows, sem outra API para cair | Testar em Windows real; mensagem clara ao abrir [?] |
| Vídeo engasga, perde sincronia ou pesa demais no repositório | Testar um de 30 s nos dois sistemas na E01; vídeo-fonte fora do git |
| Atualização cobre um caos urgente e parece injusta | Números em dados; testar com pessoas |
| Alguém digita uma senha de verdade | Descarte na entrada e teste com sequência marcadora |
| `File.Replace` com queda de luz, no Mono e no Linux [?] | `.bak` e recuperação; saves não ficam no disco exFAT |

**O que o playtest pode derrubar**

| Se o teste mostrar | Muda | Fica |
|---|---|---|
| Limiar errado ou arremesso sem querer | `numeros.json`; talvez a opção "Gesto" | Todo o resto |
| Velocidade não é clara; outro gesto (botão, estilingue) | `Mao` e a mira | Mesa, caos, finais, save |
| Buraco e peça não são entendidos | E-mail e `fecha` | Mesa, caos, save |
| Caos demais ou de menos | Dados | Código |
| Arremessar não diverte | **Tudo espera**: volta a `gd-loop-mecanicas` | Save, opções, abertura, vídeo |

Por isso, antes do resultado, só faz sentido adiantar o que está na última célula.

## Não verificado
- Desempenho de qualquer parte, e o UI Shader Graph com fogo em Vulkan.
- Sincronia por `DSPTime` no Linux; WebM VP8 em Windows real (o TribunalZureta ainda não rodou num).
- Garantia do `File.Replace` numa queda de luz.
- IL2CPP para Windows a partir do Linux: não está instalado e não faz falta agora.

## Falta decidir
1. ~~Mais de um assunto no e-mail~~ Decidido: conta o número de palavras do buraco ocupado; no empate, vale a peça mais recente.
2. Final 7: quanto a última página demora a sair, e o que acontece se o fogo for apagado antes.
3. Legenda na interface, como proposto, ou desenhada no vídeo.
4. Final 22: o nome dado ao Minino fica guardado? Final 23: de onde vem "o seu nome" da etiqueta?

## Skills parceiras deste projeto
`codigo-testes-unity`, `codigo-desempenho`, `codigo-qualidade-csharp`, `grafico-vulkan`, `create-ui`, `save-systems`.
