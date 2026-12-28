"""Cliente do anicraft-cli (modo serve) e um montador de camadas com quadros-chave.
Quadros contam a partir de 0. Chave: (quadro, dict(x,y,sx,sy,r,a,sym), curva ate a proxima chave ou None para segurar)."""
import json, os, subprocess
class AniCraft:
    def __init__(s, doc):
        s.p = subprocess.Popen(['anicraft-cli', 'serve', doc], stdin=subprocess.PIPE, stdout=subprocess.PIPE, text=True); s.n = 0; s.p.stdout.readline()
    def __call__(s, cmd, **k):
        s.n += 1; s.p.stdin.write(json.dumps(dict(id=s.n, cmd=cmd, params=k)) + '\n'); s.p.stdin.flush()
        r = json.loads(s.p.stdout.readline())
        if 'error' in r or r.get('ok') is False: raise RuntimeError(f'{cmd} {k}: {r}')
        return r.get('result', r)
    def fecha(s): s.p.stdin.close(); s.p.wait()
class Cena:
    def __init__(s, doc, w, h, fps, quadros, fundo='#2a1726'):
        if os.path.exists(doc): os.remove(doc)
        subprocess.run(['anicraft-cli', 'new', '--out', doc, '--width', str(w), '--height', str(h), '--fps', str(fps)], check=True, stdout=subprocess.DEVNULL)
        s.a = AniCraft(doc); s.doc = doc; s.N = quadros; s.sim = {}; s.cam = {}; s.chaves = 0; s.meio = (w / 2, h / 2)
        s.a('doc.set_stage', background=fundo)
        s.a('timeline.insert_frame', frame=0, count=quadros - 1)   # o documento nasce com o tamanho final
    def lib(s, nome, caminho):
        r = s.a('file.import_to_library', path=os.path.abspath(caminho), name=nome)
        if 'symbol' not in r:   # imagem: embrulha em simbolo
            r = dict(bitmap=r.get('bitmap', r.get('id')))
        s.sim[nome] = r; return r
    def camada(s, nome, sym, ini, fim, chaves, pai=None):
        a = s.a; L = a('layer.new', name=nome); L = L.get('layer', L.get('id')); s.cam[nome] = L
        if ini > 0: a('timeline.insert_blank_keyframe', layer=L, frame=ini)
        a('layer.select', layer=L); a('timeline.goto', frame=ini)
        ref = s.sim[sym]; e = a('library.place', x=0, y=0, **({'symbol': ref['symbol']} if 'symbol' in ref else {'bitmap': ref['bitmap']}))['element']
        if 'bitmap' in ref: a('modify.convert_to_symbol', name=nome + '_img', kind='graphic')
        if fim < s.N: a('timeline.insert_blank_keyframe', layer=L, frame=fim)
        est = dict(x=0, y=0, sx=1, sy=1, r=0, a=100); atual = sym; feitas = []
        for q, v, curva in chaves:
            if q > ini: a('timeline.insert_keyframe', layer=L, frame=q)
            feitas.append((q, dict(v), curva))
        for q, v, curva in feitas:
            novo = {**est, **{k: x for k, x in v.items() if k != 'sym'}}
            a('layer.select', layer=L); a('timeline.goto', frame=q); a('edit.deselect'); a('layer.select', layer=L, select=True)
            if v.get('sym', atual) != atual or 'sym' in v: atual = v.get('sym', atual)
            if atual != sym: a('element.swap_symbol', symbol=s.sim[atual]['symbol'])
            a('element.set_transform', x=novo['x'], y=novo['y'], sx=novo['sx'], sy=novo['sy'], rotation=novo['r'])
            if novo['a'] != 100 or est['a'] != 100: a('element.set_color_effect', style='alpha', alpha=novo['a'])
            est = novo; s.chaves += 1
        for q, v, curva in feitas:
            if curva: a('timeline.create_tween', layer=L, frame=q, easing=curva)
        if pai: a('layer.set_parent', layer=L, parent=s.cam[pai], keep=False)
        return L
    def camera(s, chaves, curva_final=None):
        """chaves: (quadro, zoom, dx, dy); curva_final interpola entre as duas ultimas"""
        L = s.a('camera.add')['layer']; cx, cy = s.meio
        for q, *_ in chaves:
            if q: s.a('timeline.insert_keyframe', layer=L, frame=q)
        for q, z, dx, dy in chaves: s.a('timeline.goto', frame=q); s.a('camera.set', frame=q, x=cx + dx, y=cy + dy, zoom=z)
        if curva_final: s.a('timeline.create_tween', layer=L, frame=chaves[-2][0], easing=curva_final)
        s.chaves += len(chaves)
    def salva(s): s.a('file.save_as', path=os.path.abspath(s.doc), confirm=True); s.a.fecha()
