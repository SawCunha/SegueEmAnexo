#!/bin/bash
# Refaz as peças novas, o pecas.json, a folha.png e as provas. Precisa de vectorcraft-cli, python3-pil e das fontes IBM Plex e Lato.
set -e; cd "$(dirname "$0")"; mkdir -p svg png provas
python3 -B desenha.py
vai() { n=$(basename "$1" .svg); w=$(head -c 400 "$1" | grep -o ' width="[0-9]*"' | head -1 | tr -dc 0-9); nice -n 10 vectorcraft-cli convert "$1" "$2/$n.png" --width "$w" --background "$3" | grep -v '"warnings":\[\]' || true; }
export -f vai
ls svg/*.svg | xargs -P 3 -I{} bash -c 'vai {} png transparent'
nice -n 10 python3 -B confere.py
[ "$1" = so-pecas ] && { sync; exit; }
nice -n 10 python3 -B provas.py
ls provas/*.svg | xargs -P 3 -I{} bash -c 'vai {} provas "#2a1726"'
nice -n 10 python3 -B provas.py reduz
sync
