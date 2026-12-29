---
id: T018
status: review
milestone: E01
skills: code-tests-unity, code-quality-csharp, create-ui, save-systems
created: 2026-12-29
---
# T018 Finais na sorte: a peça chega sozinha ao e-mail

## Resultado
Quem joga passa a poder: ver um final jogando ao acaso, sem conhecer receita, mesmo que o computador trave com a peça no e-mail.

## Pronto quando
- [x] Dada a primeira sexta de quem não conhece receita, quando o robô joga 300 por perfil, então há final em 60% ou mais (resolve 0,25), 80% ou mais (0,5) e 85% ou mais (cuidadoso)
- [x] Dada a barra cheia, quando há peça anexada ou solta, então o final acontece; quando não há, é derrota
- [x] Dada uma peça que ninguém toca, quando passam 6 s, então ela está no e-mail
- [x] Dada uma sexta sem arremesso, quando ela acaba, então não há final
- [x] Dada uma sexta terminada ou abandonada, quando se abre o save, então ele diz até onde a pessoa chegou

## Contexto
Plano: `docs/versions/v0.1.0/plans/T018.md`, com o desenho em `docs/versions/v0.1.0/plans/M001.md` ("Decisões" e "Desenho A"). Vem da M001 e do playtest de 2026-12-29. A medida do robô mostrou que o gargalo é sobreviver e entregar a peça, não o par exato. É a primeira das três a entregar.

## Passos
1. Onda 1: P1, regras e robô.
2. Onda 2: P2, tela, e P3, save e álbum, lado a lado.
3. Medir com o robô, jogar uma sexta inteira e entregar.

## Fora desta tarefa
Finais 2, 5, 8, 9 e 10, defesas novas e tela para ler o histórico.

## Evidência
Primeira sexta de quem não conhece receita, 300 por perfil, dois blocos de sementes (`Novato_Meta`):

| | Resolve 0,25 | Resolve 0,5 | Cuidadoso |
|---|---|---|---|
| Nenhum final visto | 100% | 100% | 99 a 100% |
| 2 vistos (sexta 6, final novo) | 98 a 99% | 99 a 100% | 94 a 96% |
| 4 vistos (sexta 6, final novo) | 75 a 79% | 86 a 87% | 51 a 53% |

- Cada um dos cinco finais sai em 10% ou mais; o 1 é o mais raro.
- `ReceitasTestes`, `SextaNoSaveTestes`, `HistoricoTestes` e `SonsDosFinaisTestes` passam. Capturas olhadas em 100% e 150%.
- Save antigo testado com um JSON escrito à mão no formato de hoje, não com o de uma pessoa.
- A segunda receita do 7 virou Mudo na Impressora: o Antivírus batia no e-mail antes.
- Final ganho pela ajuda das 15h30 não guarda o arremesso no álbum: ele não funcionaria de novo.
- Os pacotes P2 e P3 não passaram por revisão de outro agente, por pedido do usuário de não abrir mais agentes; foram conferidos pelos testes e pelas capturas.

### Ficou para depois
- A peça ou uma placa pode cobrir parte do recado por alguns segundos.
- `uma-palavra`: num canto raro, a quarta peça toma a última palavra e a conquista sai.
- Só o teste com gente diz se ficou fácil demais.
