#!/bin/bash
# Testes em três frentes: EditMode em jogo/, PlayMode dividido em duas cópias. Uso: testa.sh NOME
R=/run/media/mateusfragag/SSD-Projs/projetoslove/SegueEmAnexo; O=/tmp/claude-1000/s/056724453635/scratchpad/conf; U=~/Unity/Hub/Editor/6000.7.1f1/Editor/Unity; C=~/.cache/segue-em-anexo; N=$1
copia(){ rsync -a --delete $R/jogo/Assets $R/jogo/Packages $R/jogo/ProjectSettings $C/$1/; }
P=SegueEmAnexo.Testes.JogoEmCenaTestes
roda(){ nice xvfb-run -a -s "-screen 0 1920x1080x24" $U -batchmode -runTests -projectPath $1 -testPlatform $2 -testResults $O/$N-$3.xml -logFile $O/$N-$3.log "${@:4}"; echo "$3 saiu com $?"; }
roda $R/jogo EditMode edit & 
copia ala && roda $C/ala PlayMode playA -testFilter "TelaAzul|Jogar_|Abertura_" &
copia play2 && roda $C/play2 PlayMode playB -testFilter '!TelaAzul;!Jogar_;!Abertura_' &
wait
python3 - $O $N <<'P'
import re,sys
O,N=sys.argv[1:]
for q in ('edit','playA','playB'):
    s=open(f'{O}/{N}-{q}.xml').read(); c=re.findall(r'<test-case (?=[^>]*?result="(\w+)")[^>]*?fullname="([^"]*)"',s)
    print(q,len(c),'testes; falhas:',[n for r,n in c if r not in('Passed','Skipped')],'pulados:',sum(r=='Skipped' for r,n in c))
P
grep -h "error CS" $O/$N-*.log | sort -u | head
