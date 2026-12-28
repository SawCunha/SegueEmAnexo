#!/bin/bash
# Refaz peças, tabelas, folha de poses e prévias da câmera da ala. Leva cerca de 2 minutos. Precisa de vectorcraft-cli, ffmpeg, python3-pil e das fontes IBM Plex.
set -e; cd "$(dirname "$0")"; T=$(mktemp -d); trap 'rm -rf "$T"' EXIT
python3 monta_pecas.py; python3 -B camera.py; python3 folha.py
python3 previa.py "$T"
V=(-an -c:v libx264 -threads 3 -crf 18 -preset slow -pix_fmt yuv420p -movflags +faststart)
ffmpeg -loglevel error -y -framerate 24 -i "$T/a/%04d.png" "${V[@]}" previa-camera.mp4
ffmpeg -loglevel error -y -framerate 24 -i "$T/b/%04d.png" "${V[@]}" previa-so-a-camera.mp4
[ -z "$QUADROS" ] || cp -r "$T/a" "$QUADROS"
sync
