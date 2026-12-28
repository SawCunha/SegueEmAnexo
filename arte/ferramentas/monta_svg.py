#!/usr/bin/env python3
"""Compila um .molde em SVG puro e, se pedir largura, exporta PNG no VectorCraft.
Uso: monta_svg.py entrada.molde saida.svg [largura] [saida.png] [fundo]
No molde: @cor usa a paleta; [[usar caminho.svg | transform | sem grupo1 grupo2]] cola outro SVG de arte/ sem os grupos citados;
[[t largura @cor caminho]] desenha um tubo com contorno (bracos e pernas)."""
import re,sys,subprocess,os
ARTE=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
P=dict(linha='2a1726',papel='fff6e0',creme='f3e2b8',parede='b9d0a8',paredes='94b08a',carpete='4f7f80',carpetes='38595f',
madeira='c08048',madeiras='8f5632',cinzac='d9d6cf',cinza='a8a39f',cinzae='5e5a66',noite='26304f',azul='3f78b5',azulc='9cc9e3',
verde='3f9a4e',verdee='27663b',amarelo='ffc928',laranja='f58a2b',perigo='d8232a',magenta='e0348b',roxo='7a4b96',vinho='8c2f45',
clara='f3b48d',claras='d98463',media='cc8a58',medias='a3623a',escura='8a5234',escuras='683a28',vaca='8b4a2c',branco='ffffff')
def tira(s,gid):
    i=s.index(f'<g id="{gid}"');d=0
    for m in re.finditer(r'<g\b[^>]*?(/?)>|</g>',s[i:]):
        if m.group(0)=='</g>': d-=1
        elif not m.group(1): d+=1
        if d==0: return s[:i]+s[i+m.end():]
def comp(t):
    def tubo(m):
        w,c,d=m.group(1),m.group(2),m.group(3); w=float(w)
        return (f'<path d="{d}" fill="none" stroke="@linha" stroke-width="{w+14:g}" stroke-linecap="round" stroke-linejoin="round"/>'
                f'<path d="{d}" fill="none" stroke="{c}" stroke-width="{w:g}" stroke-linecap="round" stroke-linejoin="round"/>')
    t=re.sub(r'\[\[t ([\d.]+) (@\w+) ([^\]]+)\]\]',tubo,t)
    def usar(m):
        s=open(ARTE+'/'+m.group(1)).read()
        s=re.sub(r'<title>.*?</title>','',s[s.index('>',s.index('<svg'))+1:s.rindex('</svg>')],flags=re.S)
        for g in (m.group(3) or '').split():
            s=tira(s,g)
        return f'<g transform="{m.group(2).strip()}">{s}</g>'
    t=re.sub(r'\[\[usar (\S+) \| ([^|\]]+?)(?: \| sem ([^\]]+))?\]\]',usar,t)
    return re.sub(r'@([a-z]+)',lambda m:'#'+P[m.group(1)],t)
if __name__=='__main__':
    src,out=sys.argv[1:3]; w=sys.argv[3] if len(sys.argv)>3 else None
    open(out,'w').write(comp(open(src).read()))
    if w:
        png=sys.argv[4] if len(sys.argv)>4 else out[:-4]+'.png'
        r=subprocess.run(['vectorcraft-cli','convert',out,png,'--width',w,'--background',sys.argv[5] if len(sys.argv)>5 else 'transparent'],capture_output=True,text=True)
        if '"warnings":[]' not in r.stdout: print(r.stdout[:600],r.stderr[:600])
