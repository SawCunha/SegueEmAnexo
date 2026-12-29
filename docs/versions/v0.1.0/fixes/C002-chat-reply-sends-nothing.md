---
id: C002
status: review
severity: medium
created: 2026-12-29
---
# C002 Clicar em "Responder" no chat não envia nada

## O que acontece
Relato do usuário em 2026-12-29, no build de `dist/`: clica em "Responder" e nenhuma mensagem é enviada.

## O que deveria acontecer
A resposta do jogador aparece no chat na hora do clique, e o Tõezim reage em seguida.

## Como repetir
1. Começar uma sexta e esperar o Tõezim perguntar "Chefe, cê tá ocupado?".
2. Clicar em "Responder": o botão some, e nada do jogador aparece.

## Causa
`Chat.Responder()` só apaga a pergunta e põe na fila a fala do Tõezim ("Nó, esqueci o que era..."). O jogador não tem fala: nunca existiu mensagem dele. A reação ainda entra na fila das outras falas, com prioridade 95 e validade de 15 s, e por isso demora ou pode se perder.

## Conserto
1. O clique publica na hora uma fala do jogador, com aparência de mensagem enviada.
2. A reação do Tõezim vem logo depois, sem se perder na fila.

## Evidência
- EditMode: 698 passaram, nenhuma falha, 80 só a pedido. PlayMode: 186 de 186.
- Com o `Responder()` antigo, 8 dos testes novos falham.
- Capturas a 100% e 150% olhadas: a mensagem "Você" aparece no clique e o Tõezim reage logo abaixo.
- Falta ver no jogo compilado.
