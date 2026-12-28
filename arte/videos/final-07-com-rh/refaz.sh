#!/bin/bash
# Refaz tudo do final 7 Com RH: .anicraft, quadros, som, matriz limpa, previa com som, WebM da Unity e folha de quadros.
# Usa pecas de ../final-07 (nao apague). Precisa de vectorcraft-cli, anicraft-cli, soundcraft-cli, ffmpeg e python3-pil. QUADROS=/pasta guarda os PNG.
set -e; cd "$(dirname "$0")"; ARTE=../..; NOME=final-07-com-rh; T=$(mktemp -d); trap 'rm -rf "$T"' EXIT
NUCLEOS=""; [ "$(nproc --all)" -ge 12 ] && NUCLEOS="taskset -c 8-11"   # deixa o resto da maquina livre
mkdir -p para-unity matriz   # so a previa fica solta: e a unica para assistir
$NUCLEOS python3 monta.py; $NUCLEOS python3 som.py
$NUCLEOS anicraft-cli render-seq $NOME.anicraft --out-dir "$T/q" >/dev/null
SEQ=(-loglevel error -y -framerate 24 -i "$T/q/frame_%05d.png"); SUJO=$(cat $ARTE/efeitos/video_ruim.vf)
$NUCLEOS ffmpeg "${SEQ[@]}" -an -threads 4 -c:v libx264 -crf 19 -preset slow -pix_fmt yuv420p matriz/$NOME-limpo.mp4
$NUCLEOS ffmpeg "${SEQ[@]}" -i para-unity/$NOME-som.ogg -vf "$SUJO" -threads 4 -c:v libx264 -crf 29 -preset slow -pix_fmt yuv420p -c:a aac -b:a 160k -movflags +faststart $NOME-previa.mp4
# Unity: a mesma imagem suja em VP8, 30 quadros/s, sem audio (o som e o .ogg, tocado junto)
$NUCLEOS ffmpeg "${SEQ[@]}" -an -vf "$SUJO,fps=30" -c:v libvpx -b:v 1000k -crf 14 -g 60 -quality good -cpu-used 1 -threads 4 -pix_fmt yuv420p para-unity/$NOME.webm
$NUCLEOS ffmpeg "${SEQ[@]}" -vf "select=not(mod(n\,20)),scale=384:-1,tile=6x6:padding=4,split[a][b];[a]palettegen[p];[b][p]paletteuse=dither=none" -frames:v 1 -update 1 folha-de-quadros.png
[ -z "$QUADROS" ] || { rm -rf "$QUADROS"; cp -r "$T/q" "$QUADROS"; }
rm -f *.lock; sync
