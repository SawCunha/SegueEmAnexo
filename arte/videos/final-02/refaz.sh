#!/bin/bash
# Refaz tudo do final 2: pecas, foto, .anicraft, quadros, som, matriz limpa, previa com som, WebM da Unity e folha de quadros.
# Precisa de vectorcraft-cli, anicraft-cli, soundcraft-cli, ffmpeg e python3-pil. Leva cerca de 1 min 35 s. QUADROS=/pasta guarda os PNG.
set -e; cd "$(dirname "$0")"; ARTE=../..; T=$(mktemp -d); trap 'rm -rf "$T"' EXIT; NUCLEOS="nice -n 10 taskset -c 0-3"   # deixa o resto da maquina livre
# usa tambem pecas de ../final-03, 04, 05, 06, 07 e 10, sem alterar nada la
python3 pecas.py; vectorcraft-cli convert pecas/foto1.svg "$T/f1.png" --width 1280 >/dev/null
python3 $ARTE/efeitos/foto_ruim.py "$T/f1.png" foto1-ruim.jpg --torta -6 --flash 0.40,0.55 --forca .5 --dedao $ARTE/efeitos/dedao.png --semente 6 --vezes 4
mkdir -p para-unity matriz   # so a previa fica solta: e a unica para assistir
python3 monta.py; python3 som.py
$NUCLEOS anicraft-cli render-seq final-02.anicraft --out-dir "$T/q" >/dev/null
SEQ=(-loglevel error -y -framerate 24 -i "$T/q/frame_%05d.png"); SUJO=$(cat $ARTE/efeitos/video_ruim.vf)
# limpa: matriz para reaproveitar, 24 quadros/s, sem som
$NUCLEOS ffmpeg "${SEQ[@]}" -an -c:v libx264 -crf 28 -preset slow -pix_fmt yuv420p matriz/final-02-limpo.mp4
# suja: "video de grupo da familia" (perde cor e definicao, ganha grao; sem piscar), com som
$NUCLEOS ffmpeg "${SEQ[@]}" -i para-unity/final-02-som.ogg -vf "$SUJO" -c:v libx264 -crf 31 -preset slow -pix_fmt yuv420p -c:a aac -b:a 160k -movflags +faststart final-02-previa.mp4
# Unity: a mesma imagem suja em VP8, 30 quadros/s, sem audio (o som e o .ogg, tocado junto)
$NUCLEOS ffmpeg "${SEQ[@]}" -an -vf "$SUJO,fps=30" -c:v libvpx -b:v 700k -crf 20 -g 60 -quality good -cpu-used 1 -threads 4 -pix_fmt yuv420p para-unity/final-02.webm
# folha: 1 quadro a cada 20
ffmpeg "${SEQ[@]}" -vf "select=not(mod(n\,20)),scale=300:-1,tile=6x6:padding=4,split[a][b];[a]palettegen[p];[b][p]paletteuse=dither=none" -frames:v 1 folha-de-quadros.png
[ -z "$QUADROS" ] || { rm -rf "$QUADROS"; cp -r "$T/q" "$QUADROS"; }
sync
