#!/bin/bash
# Refaz todos os exportados a partir dos SVG originais. Leva menos de um minuto.
set -e; cd "$(dirname "$0")"; M=ferramentas/moldes; PC=videos/final-07/pecas
for n in seu-geraldao toezim cidinha minino seu-tiao mimosa cadeira-7; do vectorcraft-cli convert personagens/$n.svg personagens/$n.png --height 900 --background transparent >/dev/null; done
python3 ferramentas/monta_svg.py $M/folha-personagens.molde personagens/folha-personagens.svg 1760 personagens/folha-personagens.png
python3 ferramentas/monta_svg.py $M/tela-alvo.molde interface/tela-alvo.svg 1920 interface/tela-alvo.png
for k in 1 2; do python3 ferramentas/monta_svg.py $M/foto$k.molde $PC/foto$k.svg; done
vectorcraft-cli convert efeitos/dedao.svg efeitos/dedao.png --width 800 --background transparent >/dev/null
python3 ferramentas/teste_silhueta.py; python3 ferramentas/confere_paleta.py
bash videos/final-07/refaz.sh; sync
