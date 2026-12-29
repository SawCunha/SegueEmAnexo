# uso: envia.sh "mensagem" arquivos...
cd /run/media/mateusfragag/SSD-Projs/projetoslove/SegueEmAnexo; set -e; M=$1; shift
sync; git add -- "$@"; git commit -q -m "$M

Co-Authored-By: Claude Opus 5.6 <noreply@anthropic.com>
Claude-Session: https://claude.ai/code/session_01X74bLRJ7MFmuLhtXYejfTU" -- "$@"
sync; GIT_SSH_COMMAND="ssh -o BatchMode=yes" git push 2>&1 | tail -1; git log --oneline -1
