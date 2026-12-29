"""As peças dos caos dos finais 3, 4 e 6 que arte/ não tem prontas: santinhos, crachás, navios, mar e lixeira. Só lê arte/.
Quem usa é copia_arte_da_partida.py. Navio, muro e cone são os dos vídeos; o resto é desenhado aqui, com a paleta e o traço de docs/design/arte.md.
Precisa do vectorcraft-cli e da fonte IBM Plex Sans Condensed, como arte/."""
import json, os, re, subprocess, sys, tempfile
from PIL import Image
S = 'stroke="@linha" stroke-width="4" stroke-linejoin="round" stroke-linecap="round"'

class Prancheta:
    def __init__(self, arte, jogo):
        sys.dont_write_bytecode = True; sys.path.insert(0, arte + '/ferramentas')
        from monta_svg import P
        from partes import _acha
        self.P, self.acha, self.arte, self.jogo = P, _acha, arte, jogo; self.T = tempfile.mkdtemp()

    def pinta(self, svg, w, h, gira=0):
        """Desenha em 3x e reduz, para a borda ficar lisa também depois de girar."""
        svg = re.sub(r'@([a-z]+)', lambda m: '#' + self.P[m.group(1)], svg); a = f'{self.T}/p'
        open(a + '.svg', 'w').write(f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {w} {h}" width="{w}" height="{h}">{svg}</svg>')
        subprocess.run(['vectorcraft-cli', 'convert', a + '.svg', a + '.png', '--width', str(w * 3), '--background', 'transparent'], check=True, capture_output=True)
        im = Image.open(a + '.png').convert('RGBA')
        if gira: im = im.rotate(gira, Image.BICUBIC, expand=True)
        return im.resize((round(im.width / 3), round(im.height / 3)), Image.LANCZOS)

    def grupo(self, arquivo, nome):
        s = open(f'{self.arte}/videos/{arquivo}').read(); i, f = self.acha(s, nome); return s[i:f]

    def textos(self, pasta): return json.load(open(f'{self.jogo}/Resources/Finais/{pasta}/textos.pt-BR.json'))

def texto(x, y, t, tam, cor='@linha', meio=False):
    return f'<text x="{x}" y="{y}" font-family="IBM Plex Sans Condensed" font-weight="bold" font-size="{tam}" fill="{cor}"{" text-anchor=" + chr(34) + "middle" + chr(34) if meio else ""}>{t}</text>'

def linhas(t, cabe):
    """Quebra em linhas de até tantas letras."""
    saida = ['']
    for p in t.split():
        if saida[-1] and len(saida[-1]) + 1 + len(p) > cabe: saida.append('')
        saida[-1] = (saida[-1] + ' ' + p).strip()
    return saida

def olhos(x, y, e=1): return ''.join(f'<circle cx="{x + d * 11 * e}" cy="{y}" r="{8 * e}" fill="@branco" {S.replace("4", str(3 * e), 1)}/><circle cx="{x + d * 9 * e}" cy="{y + 1}" r="{3 * e}" fill="@linha"/>' for d in (-1, 1))

def santinhos(m):
    t = m.textos('03-audio'); W, H = 340, 140; prontos = []
    esquina = f'<rect x="51" y="70" width="8" height="70" fill="@cinzac" {S}/><rect x="22" y="56" width="66" height="34" rx="6" fill="@azul" {S}/>' + olhos(55, 70) + f'<path d="M44 83 Q55 89 66 83" fill="none" {S.replace("4", "3", 1)}/>'
    primo = f'<path d="M20 140 Q22 104 55 104 Q88 104 90 140 Z" fill="@magenta" {S}/><circle cx="55" cy="82" r="22" fill="@cinza" {S}/>' + texto(55, 92, '?', 30, '@papel', True)
    obra, muro = (f'<g transform="translate(55 138) scale({e})">{m.grupo("final-03/pecas/extras.svg", n)}</g>' for n, e in (('cone', .27), ('muro', .25)))
    for i, (cara, barra, fundo, gira) in enumerate(((esquina, '@verdee', '@amarelo', -4), (primo, '@azul', '@papel', 3), (obra, '@roxo', '@azulc', 5), (muro, '@magenta', '@creme', -2))):
        partes = linhas(t[f'caos.santinhos.{i + 1}.texto'], 19); y = 92 - 13 * (len(partes) - 1)
        svg = (f'<rect x="3" y="3" width="{W - 6}" height="{H - 6}" rx="8" fill="{fundo}" {S}/><path d="M3 38 V11 Q3 3 11 3 H{W - 11} Q{W - 3} 3 {W - 3} 11 V38 Z" fill="{barra}" {S}/>'
            + texto(14, 29, t[f'caos.santinhos.{i + 1}.titulo'], 24, '@branco') + f'<path d="M{W - 28} 14 l14 14 M{W - 14} 14 l-14 14" stroke="@branco" stroke-width="4" stroke-linecap="round"/>'
            + f'<clipPath id="c"><path d="M5 40 H110 V{H - 5} H5 Z"/></clipPath><g clip-path="url(#c)">{cara}</g>' + ''.join(texto(116, y + 28 * k + 8, l, 25) for k, l in enumerate(partes)))
        im = m.pinta(svg, W, H, gira); prontos.append((f'santinho_{i + 1}', im, [im.width / 2, im.height / 2]))
    return prontos

def crachas(m):
    """Os errados. São da Trem Bão, brancos e com foto apagada: o certo, colorido, é a peça."""
    t = m.textos('06-vida-dupla'); W, H = 104, 132; prontos = []
    foto = [f'<circle cx="52" cy="62" r="12" fill="@cinza"/><path d="M32 88 Q32 74 52 74 Q72 74 72 88 Z" fill="@cinza"/>', texto(52, 78, '?', 36, '@cinza', True),
        '<rect x="38" y="50" width="28" height="26" rx="7" fill="@cinzae"/><path d="M52 76 V84 M40 88 L52 82 L64 88" stroke="@cinzae" stroke-width="4" fill="none"/>']
    frases = [t[f'caos.crachas.{i}.texto'] for i in (1, 2, 3)]
    for i, gira in enumerate((-24, 12, 31, -9, 20, -38)):
        qual = i % 3; partes = linhas(frases[qual].split('.')[0], 12); faixa = ('@azul', '@verde')[i % 2]
        svg = (f'<rect x="3" y="10" width="{W - 6}" height="{H - 13}" rx="9" fill="@branco" {S}/><path d="M3 38 V19 Q3 10 12 10 H{W - 12} Q{W - 3} 10 {W - 3} 19 V38 Z" fill="{faixa}" {S}/><rect x="38" y="2" width="28" height="12" rx="4" fill="@cinzac" {S.replace("4", "3", 1)}/>'
            + texto(52, 33, t['caos.crachas.1.titulo'], 18, '@branco', True) + f'<rect x="26" y="45" width="52" height="43" fill="@papel" stroke="@cinza" stroke-width="2"/>' + foto[qual]
            + ''.join(texto(52, (112 if len(partes) == 1 else 103) + 17 * k, l, 22 if len(partes) == 1 else 16, meio=True) for k, l in enumerate(partes)))
        im = m.pinta(svg, W, H, gira); prontos.append((f'cracha_{i + 1}', im, [im.width / 2, im.height / 2]))
    return prontos

def soltas(m):
    """Nome -> imagem e pivô."""
    saida = {}
    for n in 'abc':                                      # a proa olha para a direita, que é para onde eles empurram
        im = m.pinta(f'<g transform="translate(300 300)">{m.grupo("final-04/pecas/extras.svg", "navio_" + n)}</g>', 600, 600)
        saida['navio_' + n] = im.crop(im.getbbox())
    onda = '<path d="M4 16 Q14 4 24 14 T44 14 T64 14" fill="none" stroke="@azulc" stroke-width="5" stroke-linecap="round"/>'
    saida['mar_onda'] = m.pinta(onda, 72, 24)
    saida['mar_espuma'] = m.pinta('<path d="M0 0 H14 Q34 24 14 48 Q34 72 14 96 H0 Z" fill="@azul"/><path d="M14 0 Q34 24 14 48 Q34 72 14 96" fill="none" stroke="@branco" stroke-width="7"/>', 32, 96)
    saida['lixeira'] = m.pinta(f'<path d="M12 20 H52 L47 60 H17 Z" fill="@cinzac" {S}/><path d="M25 30 L27 50 M39 30 L37 50" {S}/><rect x="7" y="12" width="50" height="9" rx="4" fill="@cinza" {S}/><path d="M25 11 V5 H39 V11" fill="none" {S}/>', 64, 64)
    return saida
