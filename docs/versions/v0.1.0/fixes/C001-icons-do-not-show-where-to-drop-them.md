---
id: C001
status: doing
severity: high
created: 2026-12-29
---
# C001 Ícones de usar não mostram onde soltar, e alguns não fazem efeito

## O que acontece
Relato do usuário em 2026-12-29: itens de usar, como a Previsão e o Cooler, não têm efeito nem mostram onde devem ser colocados. Versão não informada; confirmado no código do `main` `f95be15`.

Segundo relato, no mesmo dia: a impressora reclama ("Sem ciano", "Papel atolado"), clicar em "Fechar" parece não fazer nada, e não se entende como resolver.

## O que deveria acontecer
Com um ícone na mão, a tela mostra onde ele serve agora, ou diz que agora não serve. Soltar onde está escrito "Solte aqui" resolve.

## Como repetir
1. Abrir os navios (final 4) e soltar a Previsão em cima de "Solte aqui: Previsão": nada acontece.
2. Deixar a chuva de figurinhas (final 1) encher o chat e soltar o Cooler no chat: nada acontece, e nenhuma placa diz o que resolve.
3. Sem caos aberto, pegar a Previsão ou o Cooler: a placa promete "Soltar: usa", mas nada serve.

## Causa
A tela promete usos que a regra não aceita:
- **Placa fora do alvo:** a dos navios começa em x 996; o alvo, `estreito`, vai de 894 a 986 (`Navios.cs`, `numeros.json`).
- **Figurinhas:** caem do e-mail e se amontoam no chat, mas o Cooler só vale no e-mail. Os caos antigos (finais 1 e 7) não têm o selo "Solte aqui" dos novos.
- **Avisos da impressora:** só o Clipe resolve, e nada na tela diz isso. "Fechar" abre outro aviso, às vezes embaixo dos que já estão lá; com os doze abertos, só aparece "nada...".
- **Mira:** `MiraNaMesa` escreve "Soltar: usa" em qualquer lugar e só cita o alvo depois que o ícone descansa em cima do certo.

## Conserto
1. Ícone na mão: os lugares em que ele resolve um caos aberto ficam marcados, com a moldura amarela que já existe. A placa diz "Leve para: X", "Soltar: usa / em: X" sobre o alvo, ou "Agora, sem uso".
2. Toda placa ou selo "Solte aqui" vale como alvo daquele caos.
3. O Cooler resolve as figurinhas também no chat.
4. Os caos dos finais 1 e 7 ganham o selo.
5. Clicar em "Fechar" num aviso da impressora, ou no X de uma propaganda, responde junto do clique que fechar não resolve, e o selo com o ícone certo chama a atenção.
6. Nunca marcar nem sugerir combinação de arremesso: isso é a descoberta do jogo.

## Evidência
