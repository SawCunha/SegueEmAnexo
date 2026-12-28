"""Ferramentas de som: ondas, ruído, medida de volume, emenda de laço e gravação.
Tudo é calculado (onda pura e ruído), sem gravação de ninguém. Precisa de numpy: refaz.sh usa o Python que vem com o Blender."""
import json, os, shutil, subprocess, sys, wave
import numpy as np
AQUI = os.path.dirname(os.path.abspath(__file__)); SAI = AQUI + '/para-unity/'; SES = AQUI + '/sessoes/'
RASC = os.environ.get('RASCUNHO', '/tmp/segue-em-anexo-som') + '/'; os.makedirs(RASC, exist_ok=True)
SR = 48000; TAU = 2*np.pi; R = np.random.default_rng(2026)
TETO = 10**(-4.5/20)                                     # teto do sinal; o OGG pode subir um pouco, e o limite do jogo é -3 dB
db = lambda v: 20*np.log10(max(float(v), 1e-9)); lin = lambda d: 10**(d/20)
nota = lambda m: 440*2**((np.asarray(m, float)-69)/12)

# ---------------------------------------------------------------- fontes
def eixo(seg): return np.arange(int(round(seg*SR)))/SR
def _v(f, t): return np.broadcast_to(np.asarray(f(t) if callable(f) else f, float), t.shape)
def tom(seg, f, env, harm=((1, 1),)):
    """f em Hz (número ou função de t), env de 0 a 1, harm = (múltiplo, força)"""
    t = eixo(seg); f = _v(f, t); fase = TAU*np.cumsum(f)/SR
    return _v(env, t)*sum(a*np.sin(fase*m)*(f*m < 18000) for m, a in harm)
def faixa(x, lo, hi, ordem=2):
    """filtro em círculo: o que sai pelo fim entra pelo começo, por isso serve para laço"""
    n = len(x); f = np.fft.rfftfreq(n, 1/SR); X = np.fft.rfft(x)
    H = 1/np.sqrt(1+(f/hi)**(2*ordem))
    if lo: H = H/np.sqrt(1+(lo/np.maximum(f, 1e-3))**(2*ordem))
    return np.fft.irfft(X*H, n)
def ruido(seg, env, lo, hi, passos=14):
    """ruído entre lo e hi (números ou funções de t)"""
    t = eixo(seg); n = len(t); x = R.standard_normal(n); a, b = _v(lo, t), _v(hi, t)
    norma = lambda y, l, h: y/ (np.sqrt(np.mean(y*y))+1e-12)
    if not (callable(lo) or callable(hi)): y = norma(faixa(x, a[0], b[0]), 0, 0)
    else:
        c = np.linspace(0, n-1, passos); y = np.zeros(n)
        for i in range(passos):
            j = int(c[i]); y += norma(faixa(x, a[j], b[j]), 0, 0)*np.clip(1-abs(np.arange(n)-c[i])/(c[1]-c[0]), 0, 1)
    return _v(env, t)*y*.33
def soma(*xs):
    """(começo em s, som, ganho)"""
    r = np.zeros(max(int(d*SR)+len(x) for d, x, _ in xs))
    for d, x, g in xs: o = int(d*SR); r[o:o+len(x)] += x*g
    return r
def poe(laco, d, x, g=1):
    """põe um toque num laço; o que passa do fim volta pelo começo"""
    i = (int(d*SR)+np.arange(len(x))) % len(laco); np.add.at(laco, i, x*g)
cai = lambda tau, sobe=.002: (lambda t: np.minimum(1, t/sobe)*np.exp(-t/tau))
arco = lambda seg, p=1: (lambda t: np.maximum(0, np.sin(np.pi*np.minimum(1, t/seg)))**p)
porta = lambda seg, sobe=.02, desce=.05: (lambda t: np.minimum(1, t/sobe)*np.clip((seg-t)/desce, 0, 1))
def boca(seg, f, env, fs, nh=22):
    """som com ressonâncias que andam: fs = (Hz, largura, força). Rangido e metal, não voz de pessoa"""
    t = eixo(seg); f = _v(f, t); fase = TAU*np.cumsum(f)/SR; r = 0
    for h in range(1, nh+1): r = r + np.sin(fase*h)/h*sum(g*np.exp(-((f*h-_v(c, t))/l)**2) for c, l, g in fs)
    return r*_v(env, t)
def sala(x, mix=.12, seg=.35, laco=False, lo=250, hi=4500):
    """sala pequena e abafada"""
    t = eixo(seg); ir = np.random.default_rng(5).standard_normal(len(t))*np.exp(-t/(seg/5))*np.minimum(1, t/.004); ir = faixa(ir, lo, hi); ir /= np.sqrt(np.sum(ir**2))
    n = len(x) if laco else len(x)+len(ir)
    if laco: k = np.zeros(n); np.add.at(k, np.arange(len(ir)) % n, ir); m = np.fft.irfft(np.fft.rfft(x)*np.fft.rfft(k), n); return x + mix*m
    m = np.fft.irfft(np.fft.rfft(x, n)*np.fft.rfft(ir, n), n); return np.pad(x, (0, n-len(x))) + mix*m

# ---------------------------------------------------------------- medida
def _K(f):
    """curva K da norma BS.1770, a 48 kHz"""
    z = np.exp(-1j*TAU*f/SR)
    def bi(b, a): return (b[0]+b[1]*z+b[2]*z*z)/(1+a[0]*z+a[1]*z*z)
    return abs(bi((1.53512485958697, -2.69169618940638, 1.19839281085285), (-1.69065929318241, .73248077421585))*bi((1, -2, 1), (-1.99004745483398, .99007225036621)))
def _canais(x): return x[None] if x.ndim == 1 else x
def volume(x, laco=False):
    """LUFS. Laço: média do ciclo inteiro. Toque: o trecho de 0,4 s mais forte, com silêncio em volta"""
    p = 0
    for c in _canais(x):
        c = c if laco else np.pad(c, (SR//2, SR//2)); n = len(c)
        y = np.fft.irfft(np.fft.rfft(c)*_K(np.fft.rfftfreq(n, 1/SR)), n); p = p + y*y
    j = int(.4*SR); m = p.mean() if laco else np.max(np.diff(np.concatenate(([0], np.cumsum(p)))[::1][::240], 1).cumsum()[j//240:] - np.diff(np.concatenate(([0], np.cumsum(p)))[::240], 1).cumsum()[:-(j//240)])/j
    return -.691 + 10*np.log10(max(m, 1e-12))
def pico(x):
    """pico verdadeiro, com 4 vezes mais pontos, em dB"""
    m = 0
    for c in _canais(x):
        n = len(c)+2048; n += n % 2; X = np.fft.rfft(c, n); Y = np.zeros(2*n+1, complex); Y[:len(X)] = X; m = max(m, abs(np.fft.irfft(Y, 4*n)).max()*4)
    return db(m)
def segura(x, teto=TETO, laco=False):
    """abaixa só os picos, sem distorcer: ganho que se move em 3 ms"""
    c = _canais(x); w = 145; a = abs(c).max(0); a = np.pad(a, w, mode='wrap' if laco else 'constant')
    g = np.minimum(1, teto/np.maximum(a, 1e-9)); v = np.lib.stride_tricks.sliding_window_view(np.pad(g, w//2, mode='edge'), w).min(1)
    k = np.hanning(w+2)[1:-1]; k /= k.sum(); g = np.convolve(np.pad(v, w//2, mode='edge'), k, 'valid')[w:-w]
    return x*g
def emenda(x, partes=0):
    """laço: compara o encontro do fim com o começo ao resto do som. Emenda boa = igual a qualquer outro ponto parecido do próprio laço.
    salto e curva = diferença entre pontos vizinhos na emenda / a que 99,9% do som não passa. Estalo daria bem mais que 1
    degrau_db = mudança de volume entre os 50 ms antes e os 50 ms depois
    degrau_igual_db = o maior degrau nos outros pontos parecidos: as outras batidas (partes = quantas cabem no laço) ou, sem batida, qualquer ponto"""
    piores = []
    for c in _canais(x):
        d = abs(np.diff(c, append=c[:1])); d2 = abs(np.diff(np.concatenate((c, c[:2])), 2)); piores.append((d[-1]/np.quantile(d, .999), max(d2[-2:])/np.quantile(d2, .999)))
    m = _canais(x).mean(0); n = len(m); j = int(.05*SR); pts = np.arange(1, partes or n//j)*n/(partes or n//j)
    r = lambda i: 10*np.log10((m[np.arange(int(i), int(i)+j) % n]**2).mean()+1e-10); deg = lambda i: abs(r(i)-r(i-j))
    return dict(salto=round(float(max(p[0] for p in piores)), 2), curva=round(float(max(p[1] for p in piores)), 2), degrau_db=round(float(deg(0)), 1), degrau_igual_db=round(float(max(deg(i) for i in pts)), 1))

# ---------------------------------------------------------------- gravar e ler
def grava_wav(arq, x):
    a = (np.clip(_canais(x).T, -1, 1)*32767).round().astype('<i2'); w = wave.open(arq, 'wb'); w.setnchannels(a.shape[1]); w.setsampwidth(2); w.setframerate(SR); w.writeframes(a.tobytes()); w.close()
def le(arq):
    ch = int(subprocess.run(['ffprobe', '-v', 'error', '-show_entries', 'stream=channels', '-of', 'csv=p=0', arq], capture_output=True, text=True, check=True).stdout.strip().strip(','))
    b = subprocess.run(['ffmpeg', '-v', 'error', '-i', arq, '-f', 'f32le', '-ar', str(SR), '-'], capture_output=True, check=True).stdout
    x = np.frombuffer(b, '<f4').astype(float).reshape(-1, ch).T; return x[0] if ch == 1 else x
def ogg(nome, x, q=5):
    if x.shape[-1] < SR//4: q = 8                       # som curto: qualidade maior, para não borrar o começo
    os.makedirs(SAI, exist_ok=True); w = RASC + nome + '.wav'; grava_wav(w, x)
    subprocess.run(['ffmpeg', '-v', 'error', '-y', '-i', w, '-threads', '1', '-map_metadata', '-1', '-fflags', '+bitexact', '-flags:a', '+bitexact', '-c:a', 'libvorbis', '-q:a', str(q), SAI + nome + '.ogg'], check=True)

# ---------------------------------------------------------------- sessões do SoundCraft
def sessao(cmds, salva=None, bounce=None, fim=None):
    rot = RASC + 'roteiro.txt'; open(rot, 'w').write('\n'.join(f'{c} {json.dumps(p)}' for c, p in cmds) + '\n'); a = ['soundcraft-cli', 'script', rot]
    if salva: a += ['--save', salva]
    if bounce: a += ['--bounce', bounce, '--start', '0', '--end', str(fim)]
    r = subprocess.run(a, capture_output=True, text=True)
    if r.returncode: sys.exit(r.stdout[-600:] + r.stderr[-900:])
    if salva:
        shutil.rmtree(os.path.dirname(salva) + '/Backups', ignore_errors=True); d = os.path.dirname(salva) + '/Audio Files/'
        for f in os.listdir(d):                              # o SoundCraft copia em 32 bits; 16 bastam e ocupam metade
            if open(d+f, 'rb').read(36)[34] == 32: grava_wav(d+f, le(d+f))
    return r.stdout
