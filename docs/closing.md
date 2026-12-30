# Encerramento
**Em uma frase:** a ideia agradou, mas jogar não é divertido o bastante. O jogo foi aposentado em 2026-12-29, por decisão do autor, e fica como lição.

## Última versão
v0.1.0, nunca publicada. Dá para jogar uma sexta inteira no modo Sem RH, com cinco finais na tela (1, 3, 4, 6 e 7), chat, som, álbum, conquistas e save. Prontos, mas fora da tela: os vídeos dos finais 2, 5, 8, 9 e 10 e o do 7 Com RH.

**Ficou sem o autor conferir no jogo:** C001, C002, T001, T014, T017 e T018. A T018 foi feita para resolver a queixa de que ninguém via um final, e não houve teste com pessoas depois dela.
**Cancelado:** área de trabalho nova (T016, com o desenho pronto), almoço (T019) e menos repetição (T020), com planos em `versions/v0.1.0/plans/`.

## Lições
1. **Provar a diversão antes de produzir conteúdo.** Onze vídeos, som, 38 conquistas e o roteiro de 25 finais vieram antes de alguém de fora jogar. No primeiro teste em grupo, o relato foi que as tarefas ficam repetitivas e jogar fica chato, e ninguém viu um final. *No próximo: protótipo feio primeiro, e arte só depois que alguém pedir outra partida.*
2. **Gesto gostoso não é jogo divertido.** O autor aprovou o arremesso, e o grupo arremessou muito. Faltou graça no que o gesto causa: quase todo caos se resolvia do mesmo jeito, levando o ícone ao "Solte aqui". *No próximo: perguntar "o que é divertido nos primeiros 30 segundos?" e responder jogando.*
3. **Teste automático diz que funciona, não que diverte.** Centenas de testes passavam, e o jogo era chato. O robô só achou por que ninguém via os finais depois que o grupo reclamou. *No próximo: pessoas cedo, e o robô para explicar o que elas sentiram.*

Uma hipótese, não provada: o prêmio só chegava depois de 10 minutos, e o meio não se sustentava sozinho.

Os fatos estão em `design/playtests/`. A dúvida mortal, em `design/loop.md`, perguntava só do gesto; a pergunta que faltou era se a pessoa se diverte entre um final e outro.

## O que reaproveitar
Caminhos a partir de `jogo/Assets/SegueEmAnexo/`.

| Peça | Onde | Observação |
|---|---|---|
| Save com migração | `Nucleo/Progresso` | Os campos são deste jogo |
| Pilha de telas, opções, menu e navegação | `Jogo/Telas`, `Jogo/Controles` | UI Toolkit |
| Segurar, soltar e arremessar | `Nucleo/Mesa/Mao.cs` | C# puro, isolado de propósito |
| Janelas como num PC | `Nucleo/Mesa`, `Jogo/Mesa` | T014, sem a conferência do autor |
| Vídeo e som em sincronia | `Jogo/Video` | Medido no Linux; falta Windows |
| Robôs que jogam | `Jogo/Roteiro`, `Testes/Sexta` | Bom modelo para medir regras |
| Painel de anotações com F8 | T017 | Serve a qualquer teste com pessoas |
| Desenhos, vídeos e som refeitos por script | `arte/`, na raiz | `arte/LEIA.md` e `arte/som/LEIA.md` |

Várias dessas peças nasceram no TribunalZureta: a lista está em `technical/architecture.md`. Fontes e bibliotecas de terceiros seguem as licenças em `Licencas/LICENCAS.txt`.

## Como refazer
- **Jogo:** Unity 6000.7.1f1 com suporte a Linux e Windows (Mono), chamada direto, como diz o `CLAUDE.md`:

  ```bash
  "$UNITY" -batchmode -quit -projectPath "$PWD/jogo" -executeMethod SegueEmAnexo.Compilacao.Compilador.JogoLinux -logFile /tmp/build.log
  ```

  Para Windows, `JogoWindows`. O resultado sai em `dist/`, que não vai para o git.
- **Arte:** `bash arte/refaz-tudo.sh`, com os programas listados em `arte/LEIA.md`.

## Onde está tudo
- Código, arte e documentos: este repositório, no `main`.
- Ramo `wip/retomada`: pedidos aos agentes e scripts de teste e build. Os ramos `wip/t013`, `t014` e `t015` são versões anteriores do que entrou no `main`.
- **Só no computador do autor:** os builds em `dist/`, os saves e as cópias em `~/.cache/segue-em-anexo/`. Guarde um build antes de limpar: é o jeito mais fácil de rever o jogo.

## Contas e serviços
Nenhuma loja, servidor ou serviço pago aparece nos documentos. Não há nada para desligar.
