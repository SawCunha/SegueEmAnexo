cd /run/media/mateusfragag/SSD-Projs/projetoslove/SegueEmAnexo/arte/videos/final-$1; V=final-$1-previa.mp4
find . -size 0; ffprobe -v error -show_entries stream=codec_type:format=duration -of compact $V
for f in $V para-unity/*; do ffmpeg -v error -i $f -f null - && echo ok $f; done
ffmpeg -hide_banner -i $V -af "ebur128=peak=true:framelog=quiet" -vn -f null - 2>&1 | grep -E 'I:|Peak:'
ffmpeg -v error -y -i $V -vf "fps=1,scale=480:-1,tile=6x5" -frames:v 1 /tmp/claude-1000/s/056724453635/scratchpad/f$1.jpg; ls
