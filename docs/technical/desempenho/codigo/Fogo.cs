using UnityEngine;
using UnityEngine.UIElements;

namespace Desempenho
{
    public enum TipoDeFogo { Nenhum, Painter, Textura, Malha, Material }

    /// <summary>As chamas de uma janela, filhas dela: ficam atrás do que estiver na frente da janela.</summary>
    public sealed class Fogo : VisualElement
    {
        public const float Altura = 110f, LarguraDoQuadro = Altura * 256f / 136f;
        private const float QuadrosPorSegundo = 10f;

        private readonly TipoDeFogo _tipo;
        private readonly Texture2D _faixa;
        private readonly int _semente;
        private float _fase;
        private int _quadro = -1;

        public Fogo(TipoDeFogo tipo, Pecas pecas, int semente)
        {
            (_tipo, _faixa, _semente) = (tipo, pecas.fogo, semente);
            pickingMode = PickingMode.Ignore;
            style.position = Position.Absolute;
            style.left = style.right = style.bottom = 0f;
            style.height = Altura;
            if (tipo == TipoDeFogo.Material) style.unityMaterial = new MaterialDefinition(pecas.fogoEmMaterial);
            generateVisualContent += Desenhar;
        }

        public static int Quadro(float agora, int semente) => (int)(agora * QuadrosPorSegundo + semente * 0.37f + semente) % 8;

        public void Arder(float agora)
        {
            if (_tipo == TipoDeFogo.Painter) { _fase = agora; MarkDirtyRepaint(); return; }
            if (_tipo != TipoDeFogo.Textura) return; // no material, quem anima é a placa
            var quadro = Quadro(agora, _semente);
            if (quadro == _quadro) return;
            _quadro = quadro;
            MarkDirtyRepaint();
        }

        private void Desenhar(MeshGenerationContext contexto)
        {
            var r = contentRect;
            if (r.width < 1f) return;
            if (_tipo == TipoDeFogo.Painter)
            {
                Linguas(contexto.painter2D, r, new Color(0.9f, 0.2f, 0.05f, 0.85f), 110f, 0f);
                Linguas(contexto.painter2D, r, new Color(1f, 0.55f, 0.05f, 0.9f), 76f, 1.7f);
                Linguas(contexto.painter2D, r, new Color(1f, 0.9f, 0.3f, 0.95f), 40f, 3.1f);
                return;
            }
            var material = _tipo == TipoDeFogo.Material;
            var pedacos = Mathf.CeilToInt(r.width / LarguraDoQuadro);
            var malha = contexto.Allocate(pedacos * 4, pedacos * 6, material ? null : _faixa);
            // No material, o quadro sai do relógio da placa, e o vermelho do vértice atrasa cada janela.
            var cor = material ? new Color32((byte)(_semente * 37 % 256), 255, 255, 255) : new Color32(255, 255, 255, 255);
            var u0 = material ? 0f : Mathf.Max(0, _quadro) / 8f;
            var tamanho = material ? 1f : 1f / 8f;
            for (var i = 0; i < pedacos; i++)
            {
                var x = i * LarguraDoQuadro;
                var largura = Mathf.Min(LarguraDoQuadro, r.width - x);
                Quad(malha, i, new Vector2(x, 0f), new Vector2(x + largura, 0f), new Vector2(x + largura, r.height), new Vector2(x, r.height),
                    new Rect(u0, 0f, tamanho * largura / LarguraDoQuadro, 1f), cor);
            }
        }

        // Igual ao do protótipo do arremesso.
        private void Linguas(Painter2D p, Rect r, Color cor, float altura, float desvio)
        {
            var linguas = Mathf.Max(3, Mathf.RoundToInt(r.width / 48f));
            var passo = r.width / linguas;
            p.fillColor = cor;
            p.BeginPath();
            p.MoveTo(new Vector2(0f, r.height));
            for (var i = 0; i < linguas; i++)
            {
                var vida = 0.72f + 0.28f * Mathf.Sin(_fase * (7f + i % 3) + i * 2.4f + desvio);
                var ponta = (i + 0.5f) * passo + Mathf.Sin(_fase * 5f + i + desvio) * passo * 0.3f;
                p.LineTo(new Vector2(ponta, r.height - altura * vida));
                p.LineTo(new Vector2((i + 1) * passo, r.height - altura * 0.25f));
            }
            p.LineTo(new Vector2(r.width, r.height));
            p.ClosePath();
            p.Fill();
        }

        public static void Quad(MeshWriteData malha, int indice, Vector2 a, Vector2 b, Vector2 c, Vector2 d, Rect uv, Color32 cor)
        {
            malha.SetNextVertex(new Vertex { position = new Vector3(a.x, a.y, Vertex.nearZ), tint = cor, uv = new Vector2(uv.xMin, uv.yMax) });
            malha.SetNextVertex(new Vertex { position = new Vector3(b.x, b.y, Vertex.nearZ), tint = cor, uv = new Vector2(uv.xMax, uv.yMax) });
            malha.SetNextVertex(new Vertex { position = new Vector3(c.x, c.y, Vertex.nearZ), tint = cor, uv = new Vector2(uv.xMax, uv.yMin) });
            malha.SetNextVertex(new Vertex { position = new Vector3(d.x, d.y, Vertex.nearZ), tint = cor, uv = new Vector2(uv.xMin, uv.yMin) });
            var n = indice * 4;
            malha.SetNextIndex((ushort)n); malha.SetNextIndex((ushort)(n + 1)); malha.SetNextIndex((ushort)(n + 2));
            malha.SetNextIndex((ushort)(n + 2)); malha.SetNextIndex((ushort)(n + 3)); malha.SetNextIndex((ushort)n);
        }
    }

    /// <summary>O fogo de todas as janelas numa malha só, refeita a cada quadro. Fica acima de todas: não há como passar entre duas janelas.</summary>
    public sealed class MalhaDeFogo : VisualElement
    {
        private readonly Texture2D _faixa;
        private readonly Janela[] _janelas;
        private float _agora;

        public MalhaDeFogo(Pecas pecas, Janela[] janelas)
        {
            (_faixa, _janelas) = (pecas.fogo, janelas);
            pickingMode = PickingMode.Ignore;
            this.StretchToParentSize();
            generateVisualContent += Desenhar;
        }

        public void Arder(float agora) { _agora = agora; MarkDirtyRepaint(); }

        private void Desenhar(MeshGenerationContext contexto)
        {
            var quads = 0;
            foreach (var j in _janelas) quads += Mathf.CeilToInt(j.Tamanho.x / Fogo.LarguraDoQuadro);
            var malha = contexto.Allocate(quads * 4, quads * 6, _faixa);
            var n = 0;
            for (var k = 0; k < _janelas.Length; k++)
            {
                var j = _janelas[k];
                float giro = j.Giro * Mathf.Deg2Rad, c = Mathf.Cos(giro), s = Mathf.Sin(giro);
                var centro = j.Posicao + j.Tamanho / 2f;
                Vector2 Ponto(float x, float y)
                {
                    x -= j.Tamanho.x / 2f; y -= j.Tamanho.y / 2f;
                    return centro + new Vector2(x * c - y * s, x * s + y * c);
                }
                float alto = j.Tamanho.y - Fogo.Altura, baixo = j.Tamanho.y;
                for (var x = 0f; x < j.Tamanho.x; x += Fogo.LarguraDoQuadro)
                {
                    var largura = Mathf.Min(Fogo.LarguraDoQuadro, j.Tamanho.x - x);
                    Fogo.Quad(malha, n++, Ponto(x, alto), Ponto(x + largura, alto), Ponto(x + largura, baixo), Ponto(x, baixo),
                        new Rect(Fogo.Quadro(_agora, k) / 8f, 0f, largura / Fogo.LarguraDoQuadro / 8f, 1f), new Color32(255, 255, 255, 255));
                }
            }
        }
    }
}
