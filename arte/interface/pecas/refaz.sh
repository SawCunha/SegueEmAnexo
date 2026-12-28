#!/bin/bash
# Refaz as folhas, o pecas.json, a folha.png e as provas. Menos de 1 minuto. Precisa de vectorcraft-cli, python3-pil e das fontes IBM Plex e Lato.
set -e; cd "$(dirname "$0")"; mkdir -p png provas
python3 -B desenha.py
for s in svg/*.svg; do
  n=$(basename "$s" .svg); w=$(head -c 400 "$s" | grep -o ' width="[0-9]*"' | head -1 | tr -dc 0-9)
  nice -n 10 vectorcraft-cli convert "$s" "png/$n.png" --width "$w" --background transparent | grep -v '"warnings":\[\]' || true
done
[ "$1" = so-folhas ] || nice -n 10 python3 -B prova.py
sync
