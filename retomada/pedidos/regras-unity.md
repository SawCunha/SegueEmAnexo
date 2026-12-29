# Regras comuns dos agentes de código (jogo "Segue em Anexo")
Responda em português do Brasil, em texto simples. Projeto: `/run/media/mateusfragag/SSD-Projs/projetoslove/SegueEmAnexo`. Unity 6000.7.1f1.

ONDE TRABALHAR
- Você tem uma cópia só sua do projeto Unity em `~/.cache/segue-em-anexo/<sua-parte>/`, com `Library` pronta. Escreva código, dados e testes só nela, nas pastas da sua tarefa. NUNCA escreva em `jogo/`, `arte/` ou `docs/` do projeto original: leia à vontade. Outro agente termina a base (save, menu, opções, abertura) em `jogo/` agora, e a conversa principal junta tudo depois.
- A cópia foi tirada com a base ainda em obras. Se algo de fora da sua parte não compilar, faça na cópia o conserto mínimo e relate; não melhore código dos outros.
- Não altere arquivo que já existia, salvo a sua tarefa dizer. Se precisar de um gancho num arquivo existente, descreva no relato (arquivo e trecho). Assim a junção é só copiar pastas. Guarde os `.meta` dos arquivos novos.

UNITY
- NUNCA use o comando `unity` (nem `unity test`, `open`, `build`), mesmo que uma skill mande: ele abre janelas pedindo senha. Só o editor direto: `~/Unity/Hub/Editor/6000.7.1f1/Editor/Unity -batchmode -projectPath <caminho absoluto da sua cópia>`. Testes: `-runTests -testPlatform EditMode -testResults ... -logFile ...`, sem `-quit`. Não mude polkit, chaveiro nem login.
- Até quatro editores rodam ao mesmo tempo, cada um em sua cópia. Use `nice -n 10` e uma `BEE_CACHE_DIRECTORY` no seu rascunho. Não encerre processo que você não abriu.
- Só Vulkan. Teste visual em tela virtual (Xvfb), sem roubar o foco; nada de saves reais.

CÓDIGO
- Siga `docs/tecnico/arquitetura.md`, em especial "Regras do código". Resumo: `Nucleo` é C# puro, sem `UnityEngine`; número de equilíbrio e texto ficam em JSON; tempo e sorteio entram por parâmetro; a tela lê estado e manda comando, sem decidir regra; mover é `translate`, `rotate` e `scale`; nada de memória criada por quadro.
- Simples e legível, no estilo do código que já existe. Um teste para cada regra que importa.

GERAL
- Nada pago, instalado, baixado ou enviado para fora. Sem commit. Outros agentes usam a máquina: seja econômico em CPU e em leitura.
- O computador já caiu uma vez: rode `sync` a cada etapa que funcione.
- No relato: arquivos novos, testes com números, o que você viu com os próprios olhos, ganchos necessários na base, desvios da arquitetura, pontos fracos e o que não verificou.
