# junta.py BASE_GIT PASTA_DO_AGENTE: junção de três lados em jogo/ (Assets e Ferramentas). Não apaga nada; lista o que o agente não tem.
import subprocess,sys,os,filecmp,tempfile,shutil
base,deles=sys.argv[1:]; R='/run/media/mateusfragag/SSD-Projs/projetoslove/SegueEmAnexo'; os.chdir(R)
git=lambda *a: subprocess.run(['git',*a],capture_output=True)
nabase=set(git('ls-tree','-r','--name-only','-z',base,'--','jogo/Assets','jogo/Ferramentas').stdout.decode().split('\0'))
novos=copias=juntos=0; conf=[]
for sub in('Assets','Ferramentas'):
    for d,ds,fs in os.walk(f'{deles}/{sub}'):
        ds[:]=[x for x in ds if x!='__pycache__']
        for f in fs:
            t=os.path.join(d,f); m='jogo/'+os.path.relpath(t,deles); dt=open(t,'rb').read()
            db=git('show',f'{base}:{m}').stdout if m in nabase else None
            if db==dt: continue
            if not os.path.exists(m):
                if db is not None: conf.append('apagado aqui, mudado lá: '+m); continue
                os.makedirs(os.path.dirname(m),exist_ok=True); shutil.copyfile(t,m); novos+=1; continue
            dm=open(m,'rb').read()
            if dm==dt: continue
            if dm==db: open(m,'wb').write(dt); copias+=1; continue
            b=tempfile.NamedTemporaryFile(delete=False); b.write(db or b''); b.close()
            r=subprocess.run(['git','merge-file','-L','jogo','-L','base','-L','agente',m,b.name,t]); juntos+=1; print('junto:',m,'CONFLITOS' if r.returncode else 'ok',r.returncode)
            if r.returncode: conf.append(m)
for m in sorted(nabase):
    if m and not os.path.exists(deles+m[4:]) : print('agente não tem:',m)
print('novos',novos,'copiados',copias,'juntos',juntos); print('CONFLITOS:',conf)
