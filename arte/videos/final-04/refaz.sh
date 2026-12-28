#!/bin/bash
# Refaz tudo do final 4: pecas, foto, .anicraft, quadros, som, matriz limpa, previa com som, WebM da Unity e folha de quadros.
# Precisa de vectorcraft-cli, anicraft-cli, soundcraft-cli, ffmpeg e python3-pil. QUADROS=/pasta guarda os PNG. SO_IMAGEM=1 para depois dos PNG.
set -e; cd "$(dirname "$0")"; ARTE=../..; T=$(mktemp -d); trap 'rm -rf "$T"' EXIT; L="nice -n 10 taskset -c ${NUCLEOS_CPU:-8-11}"   # deixa o resto da maquina livre
mkdir -p para-unity matriz   # so a previa fica solta: e a unica para assistir
$L python3 pecas.py
$L vectorcraft-cli convert pecas/foto1.svg "$T/f1.png" --width 1280 >/dev/null
$L python3 $ARTE/efeitos/foto_ruim.py "$T/f1.png" foto1-ruim.jpg --torta 6 --flash 0.62,0.30 --forca .6 --dedao $ARTE/efeitos/dedao.png --semente 4
$L python3 monta.py
$L anicraft-cli render-seq final-04.anicraft --out-dir "$T/q" >/dev/null
[ -z "$QUADROS" ] || { rm -rf "$QUADROS"; cp -r "$T/q" "$QUADROS"; }
[ -z "$SO_IMAGEM" ] || exit 0
$L python3 som.py
SEQ=(-loglevel error -y -framerate 24 -i "$T/q/frame_%05d.png"); SUJO=$(cat $ARTE/efeitos/video_ruim.vf)
# limpa: matriz para reaproveitar, 24 quadros/s, sem som
$L ffmpeg "${SEQ[@]}" -an -c:v libx264 -crf 21 -preset slow -pix_fmt yuv420p matriz/final-04-limpo.mp4
# suja: "video de grupo da familia" (perde cor e definicao, ganha grao; sem piscar), com som
$L ffmpeg "${SEQ[@]}" -i para-unity/final-04-som.ogg -vf "$SUJO" -c:v libx264 -crf 29 -preset slow -pix_fmt yuv420p -c:a aac -b:a 160k -movflags +faststart final-04-previa.mp4
# Unity: a mesma imagem suja em VP8, 30 quadros/s, sem audio (o som e o .ogg, tocado junto)
$L ffmpeg "${SEQ[@]}" -an -vf "$SUJO,fps=30" -c:v libvpx -b:v 850k -crf 16 -g 60 -quality good -cpu-used 1 -threads 4 -pix_fmt yuv420p para-unity/final-04.webm
# folha: 1 quadro a cada 20
$L ffmpeg "${SEQ[@]}" -vf "select=not(mod(n\,20)),scale=384:-1,tile=6x6:padding=4,split[a][b];[a]palettegen[p];[b][p]paletteuse=dither=none" -frames:v 1 folha-de-quadros.png
sync
