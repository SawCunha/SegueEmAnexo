<!-- skills-jogo:inicio -->
## Skills de jogo
Para qualquer tarefa deste jogo, siga a skill `jogo-maestro`. O estado do projeto está em `docs/`.
As skills de outros autores ficam em `.skills-jogo/biblioteca/`. Ache a certa com
`uv run .claude/skills/jogo-maestro/scripts/rota.py buscar "assunto" --engine unity`, sem abrir uma por uma.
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
