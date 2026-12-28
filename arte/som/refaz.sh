#!/usr/bin/env bash
# Refaz tudo: efeitos, músicas, medidas, sons.json e prévia. Precisa de ffmpeg, soundcraft-cli e um Python com numpy.
# Usa o Python que vem no Blender; para outro: PYTHON=/caminho/python3 ./refaz.sh
set -euo pipefail
cd "$(dirname "$0")"
PYTHON="${PYTHON:-$(ls /snap/blender/current/*/python/bin/python3.* 2>/dev/null | head -1)}"
"$PYTHON" -c 'import numpy' || { echo "Falta um Python com numpy. Use PYTHON=/caminho/python3"; exit 1; }
export RASCUNHO="${RASCUNHO:-/tmp/segue-em-anexo-som}" PYTHONDONTWRITEBYTECODE=1 OMP_NUM_THREADS=2 OPENBLAS_NUM_THREADS=2
rm -rf para-unity sessoes "$RASCUNHO"
for passo in efeitos.py musica.py confere.py previa.py; do nice -n 10 "$PYTHON" "$passo"; done
sync
