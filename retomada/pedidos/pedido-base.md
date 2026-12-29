Você vai construir a parte do jogo "Segue em Anexo" que não depende do resultado do teste com jogadores. Projeto: `/run/media/mateusfragag/SSD-Projs/projetoslove/SegueEmAnexo`, Unity 6000.7.1f1 em `jogo/`. Responda em português do Brasil, em texto simples.

LEIA: `CLAUDE.md`; `docs/ESTADO.md`; `docs/tecnico/arquitetura.md` (siga as decisões e as regras do código); `docs/design/telas.md`; `docs/design/conquistas.md`; `arte/LEIA.md`, parte da abertura. Referência só para ler, nunca alterar: `../TribunalZureta` (save, opções, conquistas, abertura).

OBJETIVO, nesta ordem; pare com qualidade em vez de fazer tudo pela metade:
1. Estrutura `jogo/Assets/SegueEmAnexo/` com os asmdefs `Nucleo`, `Jogo`, `Testes` e `TestesPlay`; Newtonsoft declarado no `manifest.json` na versão já resolvida.
2. `Nucleo`: save versionado com `.bak`, três saves, recuperação de arquivo ruim, conquistas em dados, textos em JSON. Testes EditMode, incluindo arquivo corrompido, versão mais nova e gravação interrompida.
3. `Jogo`, cena `Jogo.unity`, UI Toolkit com `PanelRenderer`: abertura (TremOS, quatro avisos como interface, logo; pular; inteira só na primeira vez), menu com o fundo de `arte/abertura/`, Opções (som, tela com desfazer em 15 s, jogo, conforto), Saves, Conquistas, Créditos e a tela azul de carregamento descrita em `telas.md`. "Jogar" chega à tela azul e para numa tela provisória claramente marcada: a partida NÃO é construída agora.
4. Compilador: gerar o jogo novo sem perder o build do protótipo. O protótipo continua saindo em `dist/linux` e `dist/windows`; o jogo novo sai em `dist/jogo-linux` e `dist/jogo-windows`.

LIMITES
- Escreva só em `jogo/` e `dist/jogo-*`. Não altere `jogo/Assets/Prototipos/` nem o que o protótipo precisa para compilar e testar. Copie da pasta `arte/` o que usar; não edite `arte/` nem `docs/`: outros agentes trabalham lá.
- NUNCA use o comando `unity` (nem `unity test`, `open`, `build`), mesmo que uma skill mande: ele abre janelas pedindo senha. Chame `~/Unity/Hub/Editor/6000.7.1f1/Editor/Unity` direto, com `-batchmode` e `-projectPath` absoluto; testes sem `-quit`. Não mude polkit, chaveiro nem login.
- Você é o único agente que abre a Unity em `jogo/`. Antes de cada abertura, confira com `pgrep -af 'Editor/Unity'` se outra já usa esse projeto e espere ela sair. Não encerre processo que você não abriu. Use `BEE_CACHE_DIRECTORY` numa pasta sua do rascunho.
- Só Vulkan. PC mínimo: 4 GB de RAM e RX 580; meta de 700 MB para o jogo.
- Nada de rede, login ou compra. Não instale programas. Sem commit. Rode `sync` depois de gravar: o disco é exFAT.
- Teste visual em tela virtual (Xvfb), sem roubar o foco do usuário; não sobrescreva saves reais, use pasta temporária.
- Rascunho: `/tmp/claude-1000/s/056724453635/scratchpad/base/`.

PROVE: testes novos e os do protótipo passando, com números; build de Linux aberto num roteiro automático, com capturas de cada tela que você mesmo olhou e corrigiu; log sem exceção e com Vulkan; build de Windows gerado (diga que não foi aberto); memória medida. Relate o que ficou pronto, o que não ficou, desvios da arquitetura, decisões para o usuário e o que não verificou.

## Complemento do pedido
O jogo vai ter easter eggs: `docs/design/easter-eggs.md`, escrito agora. NÃO os construa nesta tarefa. Só deixe o lugar pronto: no save, o campo `achados` (por id, o número da sexta em que saiu) e o pedido pendente da padaria (número da sexta em que chega, ou nada), com valor padrão e teste; e, nos dados das conquistas, as duas novas do grupo "Achados" de `docs/design/conquistas.md` (`isso-nao-aconteceu` e `quinta-feira`), secretas. A gaveta "Achados e perdidos" do menu fica escondida enquanto `achados` estiver vazio; um ponto de entrada sem tela basta. Se isso atrapalhar o que você já fez, anote como pendência em vez de refazer. O resto continua igual.

## Complemento do pedido
As peças da interface estão aprovadas em `arte/interface/pecas/`: folhas PNG, `pecas.json` com margens das fatias, folga e pivôs, e `LEIA.md` com o modo de importar. Use-as nas telas que você ainda não fez (janela das Opções, abas, controles, botões, medalhas, cursor), copiando para `jogo/`. Nas telas já prontas, troque só se for simples; o resto anote como pendência. O cursor é sempre a seta, nunca a mão. Se alguma peça falhar na importação ou ao esticar, relate qual, sem editar `arte/`. O resto continua igual.