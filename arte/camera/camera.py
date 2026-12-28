"""A câmera da ala ao vivo: poses, reações com prioridade e o desenho de um quadro a partir de pecas/ e pecas.json.
É o modelo do que o jogo faz: chega um acontecimento, o diretor escolhe a pose de cada um, as peças vão até lá com mola."""
import json, math, os, random
from PIL import Image, ImageChops
AQUI = os.path.dirname(os.path.abspath(__file__))
DOC = json.load(open(AQUI + '/pecas.json')); LARG, ALT = DOC['cena']
_img = {}
def img(quem, peca):
    if (quem, peca) not in _img: _img[quem, peca] = Image.open(f"{AQUI}/{DOC['pecas'][quem][peca]['arquivo']}").convert('RGBa')
    return _img[quem, peca]

# matriz (a, b, c, d, e, f): x' = a x + c y + e ; y' = b x + d y + f
def mul(m, n): return (m[0]*n[0]+m[2]*n[1], m[1]*n[0]+m[3]*n[1], m[0]*n[2]+m[2]*n[3], m[1]*n[2]+m[3]*n[3], m[0]*n[4]+m[2]*n[5]+m[4], m[1]*n[4]+m[3]*n[5]+m[5])
def trs(x, y, r=0, sx=1, sy=1):
    c, s = math.cos(math.radians(r)), math.sin(math.radians(r)); return (c*sx, s*sx, -s*sy, c*sy, x, y)
def desenha(tela, quem, peca, m, alfa=1):
    im = img(quem, peca); px, py = DOC['pecas'][quem][peca]['pivo']; m = mul(m, (1, 0, 0, 1, -px, -py)); w, h = im.size
    pts = [(m[0]*x+m[2]*y+m[4], m[1]*x+m[3]*y+m[5]) for x, y in ((0, 0), (w, 0), (0, h), (w, h))]
    x0, y0 = max(math.floor(min(p[0] for p in pts)), 0), max(math.floor(min(p[1] for p in pts)), 0)
    x1, y1 = min(math.ceil(max(p[0] for p in pts))+1, tela.width), min(math.ceil(max(p[1] for p in pts))+1, tela.height)
    det = m[0]*m[3]-m[1]*m[2]
    if x1 <= x0 or y1 <= y0 or abs(det) < 1e-4 or alfa <= 0: return
    a, b, c, d = m[3]/det, -m[2]/det, -m[1]/det, m[0]/det; ox, oy = x0+.5-m[4], y0+.5-m[5]
    r = im.transform((x1-x0, y1-y0), Image.AFFINE, (a, b, a*(ox-.5)+b*(oy-.5), c, d, c*(ox-.5)+d*(oy-.5)), Image.BILINEAR)
    if alfa < 1: r = r.point(lambda v: int(v*alfa))
    fundo = tela.crop((x0, y0, x1, y1)); inv = r.split()[3].point(lambda v: 255-v)
    preto = Image.new('RGBa', r.size, (0, 0, 0, 255)); preto.paste(fundo)
    f = [ImageChops.multiply(ch, inv) for ch in preto.split()[:3]]; g = r.split()[:3]
    tela.paste(Image.merge('RGB', [ImageChops.add(p, q) for p, q in zip(f, g)]), (x0, y0))

# ---------------------------------------------------------------- poses
# Em cada pose: lugar -> peça (texto ou None), dict(r=graus, x=, y=, sx=, sy=) ou (peça, dict). Lugares não citados voltam ao parado.
# mov = movimento que se repete. olhar = 'coisa' (segue o que acontece na tela), 'tela' (encara o jogador) ou (x, y).
def pose(olhar='coisa', mov=None, **k):
    f = lambda v: v if isinstance(v, tuple) else (None, v) if isinstance(v, dict) else (v or '-', {})
    v = {l: f(x) for l, x in k.items()}
    return dict(olhar=olhar, mov=mov, pecas={l: None if p == '-' else p for l, (p, _) in v.items() if p}, giros={l: g for l, (_, g) in v.items() if g})
POSES = {
 'toezim': dict(
    parado=pose((-.3, .5), braco_E='braco_dedo', boca='boca_parado', cabeca=dict(r=-3)),
    acompanha=pose(boca='boca_reta', cabeca=dict(r=-6)),
    susto=pose(olhos='olhos_susto', boca='boca_o', braco_E='braco_alto', braco_D=dict(r=30), cabeca=dict(r=-8), bone=dict(y=-13, r=-9), corpo=dict(r=5, sy=1.05), pupilas=dict(sx=.7, sy=.7)),
    alegria=pose('tela', 'pula', olhos='olhos_alegria', pupilas=None, boca='boca_alegria', braco_E='braco_alto', braco_D=dict(r=118), cabeca=dict(r=5)),
    medo=pose('coisa', 'treme', olhos='olhos_susto', boca='boca_medo', braco_E='braco_alto', braco_D=dict(r=96), corpo=dict(r=6), cabeca=dict(r=-6), pupilas=dict(sx=.75, sy=.75)),
    tedio=pose((.1, 1), olhos='olhos_tedio', boca='boca_reta', corpo=dict(r=-3, sy=.97), cabeca=dict(r=-12)),
    tela=pose('tela', olhos='olhos_base', boca='boca_reta', cabeca=dict(r=6, sx=1.06, sy=1.06)),
    exibe=pose('tela', 'mostra', olhos='olhos_base', boca='boca_alegria', braco_E=('braco_alto', dict(r=12)), caneca_pro=('caneca_pro', dict(x=-8, y=-92, r=-12, sx=1.35, sy=1.35)), brilho='brilho', corpo=dict(r=-4), cabeca=dict(r=8))),
 'minino': dict(
    parado=pose((0, .4), boca='boca_parado', fogo=dict(sx=.5, sy=.45)),
    acompanha=pose(boca='boca_o', cabeca=dict(r=-5), fogo=dict(sx=.5, sy=.5)),
    susto=pose(olhos='olhos_susto', boca='boca_o', braco_D='braco_D_alto', braco_E='braco_E_alto', corpo=dict(sy=1.05), fogo=dict(sx=.6, sy=1.05), pupilas=dict(sx=.6, sy=.6)),
    alegria=pose('tela', 'pula', olhos='olhos_alegria', pupilas=None, boca='boca_alegria', braco_D='braco_D_alto', braco_E='braco_E_alto', fogo=dict(sx=.35, sy=.3)),
    medo=pose('coisa', 'corre', olhos='olhos_susto', boca='boca_grito', braco_D='braco_D_alto', braco_E='braco_E_alto', fogo=dict(sx=1.25, sy=1.35), pupilas=dict(sx=.7, sy=.7)),
    tedio=pose((0, 1), 'cochila', olhos='olhos_dormindo', pupilas=None, boca='boca_dormindo', cabeca=dict(r=13, y=6), fogo=dict(sx=.4, sy=.3)),
    tela=pose('tela', olhos='olhos_base', boca='boca_reta', cabeca=dict(sx=1.05, sy=1.05), fogo=dict(sx=.45, sy=.4)),
    pergunta=pose('tela', olhos='olhos_base', boca='boca_medo', braco_E='braco_E_dedo', fogo=dict(sx=1, sy=1))),
 'cidinha': dict(
    parado=pose((-.4, 1), 'anota', boca='boca_parado', cabeca=dict(r=-6)),
    acompanha=pose(boca='boca_reta', cabeca=dict(r=-4), braco_E='braco_E_baixo'),
    susto=pose(olhos='olhos_susto', boca='boca_o', braco_E='braco_E_rosto', cabeca=dict(r=5), cabelo_tras=dict(sy=1.05), pupilas=dict(sx=.75, sy=.75)),
    alegria=pose('tela', 'acena', olhos='olhos_alegria', pupilas=None, boca='boca_alegria', braco_E='braco_E_aceno', cabeca=dict(r=5)),
    medo=pose('coisa', 'anota_rapido', olhos='olhos_susto', boca='boca_reta', braco_E='braco_E_anota', cabeca=dict(r=-8), corpo=dict(r=-2)),
    tedio=pose((0, 1), olhos='olhos_tedio', boca='boca_reta', braco_E='braco_E_rosto', cabeca=dict(r=9)),
    tela=pose('tela', olhos='olhos_base', boca='boca_reta', braco_E='braco_E_baixo', cabeca=dict(sx=1.05, sy=1.05))),
 'seu-geraldao': dict(
    parado=pose('tela', olhos='olhos_base', boca='boca_manda', braco_E='braco_E_baixo'),
    acompanha=pose(braco_E='braco_E_baixo'),
    susto=pose(olhos='olhos_susto', sobrancelhas='sobrancelhas_medo', boca='boca_o', braco_E='braco_E_baixo', corpo=dict(sy=1.05), pupilas=dict(sx=.7, sy=.7)),
    alegria=pose('tela', olhos='olhos_alegria', pupilas=None, boca='boca_alegria', braco_E='braco_E_baixo', cabeca=dict(r=-5)),
    medo=pose('coisa', 'treme', olhos='olhos_susto', sobrancelhas='sobrancelhas_medo', boca='boca_tremida', braco_E='braco_E_baixo', corpo=dict(sy=.96)),
    tedio=pose((0, 1), olhos='olhos_base', boca='boca_tremida', braco_E='braco_E_baixo', cabeca=dict(r=8)),
    tela=pose('tela', olhos='olhos_base', braco_E='braco_E_baixo', cabeca=dict(sx=1.05, sy=1.05)),
    puxa=pose((-1, .7), 'puxa', olhos='olhos_base', boca='boca_manda', braco_E=('braco_E_mouse', dict(y=-34)), cabeca=dict(r=-7))),
 'seu-tiao': dict(
    parado=pose((.5, .5)),
    acompanha=pose(),
    susto=pose(olhos='olhos_abertos', sobrancelhas=dict(y=-9)),
    alegria=pose('tela', boca='boca_alegria', sobrancelhas=dict(y=-5)),
    medo=pose('coisa', 'esquenta', braco_D=dict(r=-12, x=-6)),
    tedio=pose((0, 1), 'cochila', olhos='olhos_fechados', pupilas=None, cabeca=dict(r=9)),
    tela=pose('tela', sobrancelhas=dict(y=-3)),
    gole=pose('tela', olhos='olhos_base', boca='boca_gole', braco_D='braco_D_gole', cabeca=dict(r=-5))),
 'mimosa': dict(
    parado=pose((-.4, .3), 'mastiga'),
    acompanha=pose('coisa', 'mastiga', cabeca=dict(r=-3)),
    susto=pose('coisa', None, olhos='olhos_abertos', cabeca=dict(r=-5, y=-6)),
    alegria=pose('tela', 'mastiga', olhos='olhos_fechados', pupilas=None, cabeca=dict(r=4)),
    medo=pose('coisa', 'mastiga', cabeca=dict(r=6)),
    tedio=pose((0, 1), 'mastiga', olhos='olhos_fechados', pupilas=None),
    tela=pose('tela', None, olhos='olhos_base', cabeca=dict(sx=1.05, sy=1.05)),
    muuu=pose('tela', None, olhos='olhos_base', boca='boca_muuu', samambaia=None, cabeca=dict(r=8, y=-8))),
 'cadeira-7': dict(
    parado=pose('tela'),
    acompanha=pose('tela', encosto=dict(r=-4)),
    susto=pose('tela', 'treme', encosto=dict(r=5)),
    alegria=pose('tela', encosto='frente', olhos='olhos_base', pupilas='pupilas', boca='boca_alegria'),
    medo=pose('tela', 'treme'),
    tedio=pose('tela', encosto=dict(r=7)),
    tela=pose('tela', encosto='frente', olhos='olhos_base', pupilas='pupilas', boca='boca_rancor')),
}
ALCANCE = dict(toezim=(6, 5), minino=(7, 8), cidinha=(5, 2.5), **{'seu-geraldao': (6, 3), 'seu-tiao': (7, 2.5), 'mimosa': (6, 2.5), 'cadeira-7': (4, 3)})
GIRO = dict(x=0, y=0, r=0, sx=1, sy=1)

class Boneco:
    """Um personagem: troca de peça na hora, e giro, posição e tamanho chegam com mola (passa um pouco do ponto e volta)."""
    def __init__(s, quem, semente=1):
        s.quem = quem; s.d = DOC['elenco'][quem]; s.nome = None; s.v = {}; s.vel = {}; s.fase = random.Random(quem).random()*6; s.rng = random.Random(quem+str(semente))
        s.pisca = 1 + s.rng.random()*3; s.olho = [0, 0]; s.pos = list(s.d['posicao']); s.so = None; s.fixa = {}; s.t0 = -9; s.virada = 1
        s.pecas = {l['lugar']: l['inicial'] for l in s.d['ordem']}; s.poe('parado', -9); s.v = {}
    def poe(s, nome, t):
        if nome == s.nome: return
        antes = s.pecas.get('encosto'); s.nome = nome; s.t0 = t
        s.pecas = {l['lugar']: l['inicial'] for l in s.d['ordem']}
        s.pecas.update(POSES[s.quem][nome]['pecas'])
        if s.pecas.get('encosto') != antes: s.v['encosto', 'sx'] = .08   # a cadeira gira: começa de perfil
    def passo(s, t, dt, alvo, menos=False):
        p = POSES[s.quem][s.nome]; q = {l['lugar']: dict(GIRO) for l in s.d['ordem']}
        for l, v in p['giros'].items(): q[l].update(v)
        for l, v in s.fixa.items(): q[l].update(v)
        w = t + s.fase; f = 0 if menos else 1; corpo = q.get('corpo', {}); cab = q.get('cabeca', {}); mv = p['mov']
        if s.quem != 'cadeira-7': corpo['sy'] += .008*f*math.sin(w*2.6); cab['r'] += 1.2*f*math.sin(w*1.1)
        if mv == 'pula': corpo['y'] -= 16*f*abs(math.sin((t-s.t0)*7)); cab['r'] += 3*f*math.sin((t-s.t0)*7)
        if mv == 'treme': (corpo or q['encosto'])['x'] += 2.2*f*math.sin(t*34)
        if mv == 'corre': corpo['x'] += 26*f*math.sin(t*5.2); corpo['r'] += 7*f*math.sin(t*5.2+1); corpo['y'] -= 9*f*abs(math.sin(t*10.4))
        if mv == 'cochila': cab['r'] += 4*f*math.sin(w*1.6); cab['y'] += 3*f*math.sin(w*1.6)
        if mv == 'mastiga': q['boca']['x'] += 3.5*f*math.sin(w*5); q['samambaia']['r'] += 7*f*math.sin(w*5); q['boca']['r'] += 5*f*math.sin(w*5)
        if mv in ('anota', 'anota_rapido'): q['braco_E']['r'] += (3 if mv == 'anota' else 6)*f*math.sin(w*(6 if mv == 'anota' else 17))
        if mv == 'acena': q['braco_E']['r'] += 11*f*math.sin(w*9)
        if mv == 'mostra': q['braco_E']['r'] += 5*f*math.sin(w*4); q['brilho']['sx'] = q['brilho']['sy'] = 1+.25*f*math.sin(w*8)
        if mv == 'puxa': z = max(0, math.sin(w*3.4)); q['braco_E']['x'] += 26*f*z; corpo['r'] += 6*f*z
        if mv == 'esquenta': q['braco_D']['r'] += 2*f*math.sin(w*2)
        if 'rabo' in q: q['rabo']['r'] += 7*f*math.sin(w*1.7)
        if 'fogo' in q: q['fogo']['sy'] *= 1+.13*f*math.sin(w*11); q['fogo']['r'] += 4*f*math.sin(w*7)
        if s.quem == 'minino' and mv == 'corre': q['pernas']['x'] += 26*f*math.sin(t*5.2)
        # olhar
        o = p['olhar']
        if o == 'tela': o = (0, .1)
        elif o == 'coisa':
            dx, dy = alvo[0]-s.pos[0], alvo[1]-(s.pos[1]-200); n = math.hypot(dx, dy) or 1; o = (dx/n, dy/n)
        for i in (0, 1): s.olho[i] += (o[i]*ALCANCE[s.quem][i]-s.olho[i])*min(1, dt*16)
        q['pupilas']['x'] += s.olho[0]; q['pupilas']['y'] += s.olho[1]
        # piscar: 0,12 s
        if t > s.pisca+.12: s.pisca = t+2+s.rng.random()*3.5
        if s.pisca <= t and str(s.pecas['olhos']) in ('olhos_base', 'olhos_tedio') and s.quem != 'cadeira-7': q['olhos']['sy'] = .12; q['pupilas']['sy'] = .1
        for l, a in q.items():
            for k, x in a.items():
                c = (l, k); v = s.v.get(c, x if c not in s.v else s.v[c])
                if l in ('olhos', 'pupilas'): s.v[c] = x; continue
                rig = 260 if not menos else 90; am = 19 if not menos else 19
                for _ in range(2):
                    h = dt/2; s.vel[c] = s.vel.get(c, 0)+((x-v)*rig-s.vel.get(c, 0)*am)*h; v += s.vel[c]*h
                s.v[c] = v
    def desenha(s, tela):
        base = trs(*s.pos); mats = {}; ordem = s.d['ordem']; por = {l['lugar']: l for l in ordem}
        def mat(n):
            if n not in mats:
                l = por[n]; pai = mat(l['pai']) if l['pai'] else base; g = {k: s.v.get((n, k), GIRO[k]) for k in GIRO}
                mats[n] = mul(pai, trs(l['pos'][0]+g['x'], l['pos'][1]+g['y'], g['r'], g['sx'], g['sy']))
            return mats[n]
        for l in ordem:
            pc = s.pecas[l['lugar']]
            if pc and (not s.so or l['lugar'] in s.so) and pecas_visiveis(s, l): desenha(tela, s.quem, pc, mat(l['lugar']))
        s.mats = mats
    def topo(s): return s.pos[0], s.pos[1]-{'toezim': 385, 'minino': 330, 'cidinha': 370, 'seu-tiao': 320, 'mimosa': 300, 'seu-geraldao': 300, 'cadeira-7': 330}[s.quem]
def pecas_visiveis(s, l):
    while l['pai']:
        l = next(x for x in s.d['ordem'] if x['lugar'] == l['pai'])
        if not s.pecas[l['lugar']]: return False
    return True

# ---------------------------------------------------------------- a sala
ORDEM = ['mimosa', 'cidinha', 'seu-geraldao', 'toezim', 'minino', 'cadeira-7', '#mesa', 'seu-tiao']
class Sala:
    def __init__(s, presentes, ceu='ceu_tarde', menos=False):
        s.b = {q: Boneco(q) for q in presentes}; s.ceu = ceu; s.menos = menos; s.coisa = (-700, -200); s.fila = []; s.t = 0
        s.fogo = s.escuro = 0; s.alvo_fogo = s.alvo_escuro = 0; s.chamas_presas = False; s.ar = None; s.tv = False; s.porta = 0; s.marcas = []; s.fumaca = []; s.quadro_r = -7; s.v_quadro = 0
    def reage(s, quem, nome, dura, prioridade, atraso=0): s.fila.append((prioridade, s.t+atraso, s.t+atraso+dura, quem, nome))
    def marca(s, peca, quem, dura=.7, dx=0, dy=0, atraso=0): s.marcas.append((s.t+atraso, s.t+atraso+dura, peca, quem, dx, dy))
    def bate(s): s.v_quadro += 60 if not s.menos else 0
    def feriado(s):
        """Final 9: a ala inteira foi embora. A cadeira 7 fica sozinha, atrás da mesa do Seu Tião, encostada na borda."""
        s.b = {q: Boneco(q) for q in ('cadeira-7', 'seu-tiao')}; s.fila = []; s.vazia = True
        c = s.b['cadeira-7']; c.pos = [262, 512]; c.fixa = dict(encosto=dict(r=9), assento=dict(r=4))
        s.b['seu-tiao'].so = ('mesa', 'plaquinha')
    def passo(s, dt):
        s.t += dt; t = s.t; s.fila = [f for f in s.fila if f[2] > t]
        for q, b in s.b.items():
            ativas = [f for f in s.fila if f[3] == q and f[1] <= t]
            b.poe(max(ativas, key=lambda f: (f[0], f[1]))[4] if ativas else 'parado', t)
            b.passo(t, dt, s.coisa, s.menos)
        s.porta += ((1 if 'seu-geraldao' in s.b else 0)-s.porta)*min(1, dt*8); s.fogo += (s.alvo_fogo-s.fogo)*min(1, dt*4); s.escuro += (s.alvo_escuro-s.escuro)*min(1, dt*3)
        s.v_quadro += ((-7-s.quadro_r)*60-s.v_quadro*3)*dt; s.quadro_r += s.v_quadro*dt
        s.marcas = [m for m in s.marcas if m[1] > t]; s.fumaca = [f for f in s.fumaca if t-f[0] < 1.6]
    def desenha(s):
        t = s.t; tela = Image.new('RGB', (LARG, ALT)); P = lambda n, r=0, sx=1, sy=1, a=1, dx=0, dy=0: desenha(tela, 'cena', n, trs(DOC['pecas']['cena'][n]['pos'][0]+dx, DOC['pecas']['cena'][n]['pos'][1]+dy, r, sx, sy), a)
        P('parede'); P(s.ceu); P('janela'); P('folhinha', 1.2*math.sin(t*1.3)*(not s.menos)); P('buraco'); P('quadro', s.quadro_r); P('tv'); P('tv_jogo' if s.tv else 'tv_apagada'); P('ar')
        if s.ar: P('ar_'+s.ar, dy=0)
        P('vao'); P('porta', sx=1-.84*s.porta)
        for q in ORDEM:
            if q == '#mesa': P('sua_mesa'); P('sua_caneca')
            elif q in s.b:
                if q == 'seu-geraldao': s.b[q].pos[0] = DOC['elenco'][q]['posicao'][0]+90*(1-s.porta)**2
                s.b[q].desenha(tela)
        for t0, x, y in s.fumaca:
            k = (t-t0)/1.6; desenha(tela, 'cena', 'fumaca', trs(x+14*math.sin(k*5), y-90*k, 40*k, .35+.6*k, .35+.6*k), .85*(1-k))
        if s.escuro > .02: P('escuro', a=s.escuro)
        if s.fogo > .02:
            P('luz_fogo', a=s.fogo)
            q = 0 if s.chamas_presas or s.menos else int(t*7) % 2
            P('chamas_'+'ab'[q], sy=max(.02, s.fogo)*(1 if s.chamas_presas or s.menos else 1+.05*math.sin(t*9)), dy=(1-s.fogo)*30)
        for t0, t1, pc, quem, dx, dy in s.marcas:
            if quem in s.b and t >= t0:
                x, y = s.b[quem].topo(); k = min(1, (t-t0)/.1); z = 1+.12*math.sin(t*5) if pc == 'zzz' else 1; desenha(tela, 'cena', pc, trs(x+dx, max(y+dy, 62), 0, k*z, k*z))
        return tela

if __name__ == '__main__':      # grava as poses para quem for programar no jogo: poses.json
    json.dump(dict(nota='giros: r em graus, x e y em unidades da cena, sx e sy em escala; valem sobre o parado. pecas: null esconde. olhar: coisa, tela ou direção',
        mola=dict(rigidez=260, amortecimento=19), alcance_dos_olhos=ALCANCE, poses=POSES), open(AQUI+'/poses.json', 'w'), ensure_ascii=False, indent=1)
