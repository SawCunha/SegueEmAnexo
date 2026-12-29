<!-- skills-jogo:inicio -->
## Game skills
**Using these skills is mandatory** for any work on this game: idea, design, code, editor, art, test, fix, release. Before the first action, load `game-maestro`, and before each subject, the skill for it. Your own knowledge completes a skill and does not replace it. Only the user can waive this, by saying so. A question or a chat needs no skill. If none exists for the subject, say so and go on.
The project state is in `docs/`.
Development always uses subagents: `game-researcher` researches, `game-planner` writes the plan, `game-programmer`
builds each package (several at once), `game-reviewer` reviews and `game-tester` tests the running game. How: `.claude/skills/game-maestro/references/team.md`.
Unsure which skill to use: `uv run .claude/skills/game-maestro/scripts/route.py search "subject" --engine unity`.
The skill list shows shortened descriptions, so search when a name looks close.

How to reason, reply, document and write code comes from the configuration below. `config.user.toml` wins over `config.toml`, and what the user asks in the conversation wins over both.
@.skills-jogo/config.toml
@.skills-jogo/config.user.toml
Meaning of each key: `.claude/skills/game-maestro/references/configuration.md`. File names, frontmatter keys and states are always in English, as the skills show. In `docs/versions/`, read only the current version (`working_version` in `docs/STATUS.md`): `project.py search` looks into earlier ones when needed.
<!-- skills-jogo:fim -->

## Unity
O projeto Unity (6000.7.1f1) fica em `jogo/`. Alvos: Windows e Linux, só com Vulkan.

**Nunca use o comando `unity`** (`unity test`, `unity open`, `unity build`...), nem em subagentes, mesmo que uma skill mande:
ele lê o login pelo `systemd-creds`, e o Linux abre janelas pedindo a senha. Não mude polkit, chaveiro nem login.
Chame o editor direto, com caminho absoluto:

```bash
UNITY=~/Unity/Hub/Editor/6000.7.1f1/Editor/Unity
# testes: sem -quit, que fecha o editor antes deles
"$UNITY" -batchmode -runTests -projectPath "$PWD/jogo" -testPlatform EditMode -testResults /tmp/edit.xml -logFile /tmp/edit.log
```

## Agentes
O desenvolvimento é feito via agentes (decisão do usuário). A conversa principal conduz: escolhe a tarefa, escreve o pedido,
confere a entrega e atualiza `docs/`. Código, cena, arte e testes ficam com agentes.

- Cada agente recebe uma tarefa fechada: objetivo, arquivos que pode mudar, documentos para ler e como provar que está pronto.
- Em paralelo, só tarefas que não mexem nos mesmos arquivos.
- Só um agente por vez abre a Unity em `jogo/`: ela não abre o mesmo projeto duas vezes.
- Todo pedido repete a regra de nunca usar o comando `unity`.
- A conversa principal confere o resultado (testes, build, captura de tela) antes de dar por feito.
