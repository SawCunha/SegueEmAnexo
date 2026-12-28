using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>O quadro do fogo, igual em toda a mesa.</summary>
    internal sealed class RelogioDoFogo
    {
        public const int Quadros = 8;
        private const float PorSegundo = 10f;
        private float _tempo;

        public int Quadro { get; private set; }

        public void Passar(float dt)
        {
            _tempo += dt;
            Quadro = Opcoes.MenosMovimento ? 0 : (int)(_tempo * PorSegundo) % Quadros;
        }
    }

    internal enum TipoDeChama { Faixa, Solta, Palavra }

    /// <summary>
    /// Uma chama. Fica dentro da janela que queima, para passar atrás do que está na frente dela. Todas usam a mesma imagem, com todos os quadros,
    /// e a malha só é refeita quando o quadro muda. Está sozinha nesta classe para poder trocar de técnica sem mexer no resto.
    /// </summary>
    internal sealed class Chama : VisualElement
    {
        private const float Pegar = 0.4f;
        private static readonly string[] Nomes = { "fogo_faixa", "fogo_solto", "fogo_palavra" };

        private readonly Texture2D _folha;
        private readonly Rect[] _quadros = new Rect[RelogioDoFogo.Quadros];
        private readonly float _largura;
        private readonly int _fase;
        private float _forca;
        private int _quadro = -1;

        /// <param name="fase">Para duas chamas vizinhas não mexerem juntas.</param>
        public Chama(PecasDaMesa pecas, TipoDeChama tipo, int fase)
        {
            var nome = Nomes[(int)tipo];
            var medida = pecas.Medida(nome + "_0");
            _largura = medida.Largura;
            _fase = fase;
            _folha = pecas.Abrir(medida.Folha);
            for (var i = 0; i < _quadros.Length; i++) _quadros[i] = pecas.Recorte(nome + "_" + i);
            pickingMode = PickingMode.Ignore;
            usageHints = UsageHints.DynamicTransform;
            AddToClassList(nome.Replace('_', '-'));
            style.height = medida.Altura;
            if (tipo != TipoDeChama.Faixa) style.width = medida.Largura;
            this.Escalar(1f, 0f);
            generateVisualContent += Desenhar;
        }

        public void Mostrar(bool queimando, int quadro, float dt)
        {
            var antes = _forca;
            _forca = Mathf.MoveTowards(_forca, queimando ? 1f : 0f, Animacao.Salto(dt / Pegar));
            if (_forca != antes) this.Escalar(_forca > 0f ? 1f : 0f, _forca);
            if (_forca <= 0f) return;
            quadro = (quadro + _fase) % _quadros.Length;
            if (quadro == _quadro) return;
            _quadro = quadro;
            MarkDirtyRepaint();
        }

        private void Desenhar(MeshGenerationContext contexto)
        {
            var area = contentRect;
            if (_quadro < 0 || !(area.width >= 1f)) return;
            var pedacos = Mathf.CeilToInt(area.width / _largura);
            var malha = contexto.Allocate(pedacos * 4, pedacos * 6, _folha);
            var uv = _quadros[_quadro];
            for (var i = 0; i < pedacos; i++)
            {
                float x = i * _largura, largura = Mathf.Min(_largura, area.width - x);
                Montagem.Retangulo(malha, i, new Vector2(x, 0f), new Vector2(x + largura, 0f), new Vector2(x + largura, area.height), new Vector2(x, area.height),
                    new Rect(uv.x, uv.y, uv.width * largura / _largura, uv.height));
            }
        }
    }
}
