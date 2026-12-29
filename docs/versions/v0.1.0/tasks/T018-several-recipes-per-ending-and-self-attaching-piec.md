---
id: T018
status: doing
milestone: E01
skills: code-tests-unity, code-quality-csharp, create-ui, save-systems
created: 2026-12-29
---
# T018 Finais na sorte: a peça chega sozinha ao e-mail

## Resultado
Quem joga passa a poder: ver um final jogando ao acaso, sem conhecer receita, mesmo que o computador trave com a peça no e-mail.

## Pronto quando
- [ ] Dada a primeira sexta de quem não conhece receita, quando o robô joga 300 por perfil, então há final em 60% ou mais (resolve 0,25), 80% ou mais (0,5) e 85% ou mais (cuidadoso)
- [ ] Dada a barra cheia, quando há peça anexada ou solta, então o final acontece; quando não há, é derrota
- [ ] Dada uma peça que ninguém toca, quando passam 6 s, então ela está no e-mail
- [ ] Dada uma sexta sem arremesso, quando ela acaba, então não há final
- [ ] Dada uma sexta terminada ou abandonada, quando se abre o save, então ele diz até onde a pessoa chegou

## Contexto
Plano: `docs/versions/v0.1.0/plans/T018.md`, com o desenho em `docs/versions/v0.1.0/plans/M001.md` ("Decisões" e "Desenho A"). Vem da M001 e do playtest de 2026-12-29. A medida do robô mostrou que o gargalo é sobreviver e entregar a peça, não o par exato. É a primeira das três a entregar.

## Passos
1. Onda 1: P1, regras e robô.
2. Onda 2: P2, tela, e P3, save e álbum, lado a lado.
3. Medir com o robô, jogar uma sexta inteira e entregar.

## Fora desta tarefa
Finais 2, 5, 8, 9 e 10, defesas novas e tela para ler o histórico.

## Evidência
