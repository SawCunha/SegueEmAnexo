#!/bin/bash
# Refaz a abertura inteira: peças, animações, sons, vídeos do jogo e a prévia. Leva cerca de 2 minutos. Sem internet.
# Precisa de vectorcraft-cli, anicraft-cli, soundcraft-cli, ffmpeg, Python 3 e das fontes IBM Plex e Lato.
set -e; cd "$(dirname "$0")"; T=$(mktemp -d); trap 'rm -rf "$T"' EXIT; P="nice -n 10"
python3 desenha.py; python3 desenha_tremos.py; python3 desenha_avisos.py
for n in tremos avisos logo; do python3 monta_$n.py; $P anicraft-cli render-seq $n.anicraft --out-dir "$T/$n" >/dev/null; done
python3 som.py
png() { vectorcraft-cli convert "$1" "${1%.svg}.png" --scale "$2" --background transparent >/dev/null; }
png logo.svg 1; for f in marcas/*.svg; do png $f 1; done
for q in cidinha:1 ze:1.5 minino:1.2 geraldao:1.1; do for f in avisos/${q%:*}/*.svg; do png $f ${q#*:}; done; done
png avisos/fundo.svg 1; png avisos/placa.svg 1
rm -f menu-fundo.png; python3 monta_logo.py "$T/menu.anicraft" >/dev/null; anicraft-cli render "$T/menu.anicraft" --frame 1 --out menu-fundo.png >/dev/null
python3 ../ferramentas/folha_quadros.py "$T/logo" folha-logo.png 7 320 30-100-10,72-156-3,162-214-6
python3 ../ferramentas/folha_quadros.py "$T/tremos" folha-tremos.png 7 320 20-350-9
cp "$T/logo/frame_00216.png" logo-ultimo-quadro.png
video() { # nome: matriz MP4 a 60 e WebM VP8 a 30, sem som, para a Unity
  # o VP8 é lido em BT.601: sem a conversão, a cor do último quadro não bate com o menu
  $P ffmpeg -loglevel error -y -framerate 60 -i "$T/$1/frame_%05d.png" -an -c:v libx264 -crf 16 -preset slow -threads 5 -pix_fmt yuv420p -color_primaries bt709 -color_trc bt709 -colorspace bt709 -vf scale=out_color_matrix=bt709:flags=accurate_rnd+full_chroma_int matriz/$1.mp4
  $P ffmpeg -loglevel error -y -framerate 60 -i "$T/$1/frame_%05d.png" -an -vf "select='not(mod(n,2))',setpts=N/30/TB,scale=out_color_matrix=bt601:out_range=tv:flags=accurate_rnd+full_chroma_int,format=yuv420p" -colorspace smpte170m -r 30 -c:v libvpx -b:v 9M -crf 8 -qmin 2 -qmax 30 -cpu-used 2 -threads 4 -auto-alt-ref 0 para-unity/$1.webm; }
mkdir -p matriz para-unity   # so a previa, com som, fica solta
video tremos & video logo & wait
# prévia: TremOS ligando, avisos, logo e 1,8 s do menu parado para ouvir o acorde acabar
mkdir "$T/p"; i=1; for f in "$T"/tremos/*.png "$T"/avisos/*.png "$T"/logo/*.png; do printf -v d "$T/p/%05d.png" $i; ln -s "$f" "$d"; i=$((i+1)); done
A=$(python3 -c "
import json; a=[x['tempo'][0]*1000+6233 for x in json.load(open('avisos.json'))]
print(''.join(f'[1]adelay={t}:all=1[p{i}];' for i,t in enumerate(a)) + '[2]adelay=26000:all=1[l];[0]apad=whole_dur=31.4[t];[t][p0][p1][p2][p3][l]amix=inputs=6:normalize=0:duration=first[a]')")
$P ffmpeg -loglevel error -y -i som/tremos.wav -i som/plim.wav -i som/logo.wav -framerate 60 -i "$T/p/%05d.png" -filter_complex "$A;[3]tpad=stop=108:stop_mode=clone,scale=out_color_matrix=bt709:flags=accurate_rnd+full_chroma_int[v]" -map "[v]" -map "[a]" -c:v libx264 -crf 22 -preset slow -threads 8 -pix_fmt yuv420p -colorspace bt709 -c:a aac -b:a 192k -movflags +faststart previa-abertura.mp4
[ -z "$QUADROS" ] || { rm -rf "$QUADROS"; mkdir -p "$QUADROS"; cp -r "$T"/{tremos,avisos,logo} "$QUADROS"; }
sync; python3 confere.py
