using UnityEngine;
using UnityEngine.UIElements;

namespace Desempenho
{
    /// <summary>Janela que dança: posição e giro mudam a cada quadro, só por translate e rotate.</summary>
    public sealed class Janela
    {
        public readonly VisualElement Elemento = new() { usageHints = UsageHints.DynamicTransform };
        public readonly VisualElement Corpo = new() { pickingMode = PickingMode.Ignore };
        public readonly Vector2 Tamanho;
        public Vector2 Posicao;
        public float Giro;

        private readonly Vector2 _lugar;
        private readonly float _fase;
        private readonly Fogo _fogo;

        public Janela(Pecas pecas, string moldura, string titulo, bool claro, Rect lugar, int numero, TipoDeFogo fogo)
        {
            (_lugar, Tamanho, _fase) = (lugar.position, lugar.size, numero * 0.7f);
            Elemento.AddToClassList("janela");
            Elemento.style.width = lugar.width;
            Elemento.style.height = lugar.height;
            Elemento.style.backgroundImage = Background.FromSprite(pecas.Sprite(moldura));
            var t = new Label(titulo) { pickingMode = PickingMode.Ignore };
            t.AddToClassList("titulo");
            if (claro) t.AddToClassList("titulo-claro");
            t.style.unityFontDefinition = FontDefinition.FromFont(pecas.fonteForte);
            Elemento.Add(t);
            var x = new VisualElement();
            x.AddToClassList("fechar");
            x.style.backgroundImage = Background.FromSprite(pecas.Sprite("triangulo_aviso"));
            Elemento.Add(x);
            Corpo.AddToClassList("corpo");
            Elemento.Add(Corpo);
            if (fogo is TipoDeFogo.Nenhum or TipoDeFogo.Malha) return;
            Elemento.Add(_fogo = new Fogo(fogo, pecas, numero));
        }

        public void Dancar(float agora)
        {
            var t = agora * 3f + _fase;
            Posicao = _lugar + new Vector2(Mathf.Sin(t) * 26f, -Mathf.Abs(Mathf.Cos(t)) * 16f);
            Giro = Mathf.Sin(t) * 1.5f;
            Elemento.style.translate = new Translate(Posicao.x, Posicao.y);
            Elemento.style.rotate = new Rotate(Giro);
            _fogo?.Arder(agora);
        }

        public Label Linha(string texto, string classe = "linha")
        {
            var l = new Label(texto) { pickingMode = PickingMode.Ignore };
            l.AddToClassList(classe);
            Corpo.Add(l);
            return l;
        }
    }
}
