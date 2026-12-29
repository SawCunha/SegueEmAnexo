#!/bin/bash
# Gera o build de Linux na cópia "partida", joga os dois roteiros e, se passarem, põe em dist/. Uso: faz_build.sh NOME
R=/run/media/mateusfragag/SSD-Projs/projetoslove/SegueEmAnexo; C=~/.cache/segue-em-anexo/partida; O=/tmp/claude-1000/s/056724453635/scratchpad/build/$1; mkdir -p $O; set -e
rsync -a --delete $R/jogo/Assets $R/jogo/Packages $R/jogo/ProjectSettings $C/
nice ~/Unity/Hub/Editor/6000.7.1f1/Editor/Unity -batchmode -quit -projectPath $C -executeMethod SegueEmAnexo.Compilacao.Compilador.JogoLinux -destino $O -logFile $O/linux.log
roda(){ mkdir -p $O/$1; nice timeout 560 xvfb-run -a -s "-screen 0 1920x1080x24" $O/jogo-linux/SegueEmAnexo.x86_64 -force-vulkan -roteiro $O/$1 -sem-capturas "${@:2}" -logFile $O/$1/log.txt > $O/$1/out.txt 2>&1 || true; }
roda menu & roda partida -so-partida -em-textura & wait
for r in menu partida; do echo "$r: $(grep -h 'ROTEIRO terminou' $O/$r/log.txt || echo NAO TERMINOU) | $(grep -h 'ROTEIRO memória' $O/$r/log.txt | tail -1)"; grep -hE "ROTEIRO.*(FALHA|falhou)" $O/$r/log.txt | head -5; done
[ $(grep -hE "ROTEIRO terminou.* 0 falhas, 0 erros" $O/{menu,partida}/log.txt | wc -l) = 2 ] && ! pgrep -f "$R/dist/jogo-linux/SegueEmAnexo" >/dev/null && rsync -a --delete $O/jogo-linux/ $R/dist/jogo-linux/ && sync && echo "POSTO EM DIST" || echo "NAO POSTO: falhou ou o jogo está aberto"
