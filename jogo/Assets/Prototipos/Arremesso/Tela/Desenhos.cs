using UnityEngine;
using UnityEngine.UIElements;

namespace Arremesso.Tela
{
    /// <summary>Línguas de fogo na base da janela.</summary>
    sealed class Chamas : VisualElement
    {
        float _fase;

        public Chamas()
        {
            AddToClassList("camada");
            pickingMode = PickingMode.Ignore;
            style.display = DisplayStyle.None;
            generateVisualContent += Desenhar;
        }

        public void Arder(bool acesa, float fase)
        {
            style.display = acesa ? DisplayStyle.Flex : DisplayStyle.None;
            if (!acesa) return;
            _fase = fase;
            MarkDirtyRepaint();
        }

        void Desenhar(MeshGenerationContext contexto)
        {
            var r = contentRect;
            if (r.width < 1f) return;
            Fileira(contexto.painter2D, r, new Color(0.9f, 0.2f, 0.05f, 0.85f), 110f, 0f);
            Fileira(contexto.painter2D, r, new Color(1f, 0.55f, 0.05f, 0.9f), 76f, 1.7f);
            Fileira(contexto.painter2D, r, new Color(1f, 0.9f, 0.3f, 0.95f), 40f, 3.1f);
        }

        void Fileira(Painter2D p, Rect r, Color cor, float altura, float desvio)
        {
            int linguas = Mathf.Max(3, Mathf.RoundToInt(r.width / 48f));
            float passo = r.width / linguas;
            p.fillColor = cor;
            p.BeginPath();
            p.MoveTo(new Vector2(0f, r.height));
            for (int i = 0; i < linguas; i++)
            {
                float vida = 0.72f + 0.28f * Mathf.Sin(_fase * (7f + i % 3) + i * 2.4f + desvio);
                float ponta = (i + 0.5f) * passo + Mathf.Sin(_fase * 5f + i + desvio) * passo * 0.3f;
                p.LineTo(new Vector2(ponta, r.height - altura * vida));
                p.LineTo(new Vector2((i + 1) * passo, r.height - altura * 0.25f));
            }
            p.LineTo(new Vector2(r.width, r.height));
            p.ClosePath();
            p.Fill();
        }
    }

    /// <summary>Tela apagada: preta, com um buraco de luz em volta do cursor.</summary>
    sealed class Escuro : VisualElement
    {
        Vector2 _luz;

        public Escuro()
        {
            AddToClassList("camada");
            pickingMode = PickingMode.Ignore;
            style.display = DisplayStyle.None;
            generateVisualContent += Desenhar;
        }

        public void Apagar(bool apagada, Vector2 luz)
        {
            style.display = apagada ? DisplayStyle.Flex : DisplayStyle.None;
            _luz = luz;
            if (apagada) MarkDirtyRepaint();
        }

        void Desenhar(MeshGenerationContext contexto)
        {
            var r = contentRect;
            if (r.width < 1f) return;
            var p = contexto.painter2D;
            p.fillColor = new Color(0f, 0f, 0f, 0.6f);
            // Três camadas: a borda da luz fica macia, e fora dela sobra só um vulto.
            for (float raio = 190f; raio <= 240f; raio += 25f)
            {
                p.BeginPath();
                p.MoveTo(new Vector2(-400f, -400f));
                p.LineTo(new Vector2(r.width + 400f, -400f));
                p.LineTo(new Vector2(r.width + 400f, r.height + 400f));
                p.LineTo(new Vector2(-400f, r.height + 400f));
                p.ClosePath();
                p.MoveTo(_luz + new Vector2(raio, 0f));
                p.Arc(_luz, raio, 0f, 360f);
                p.ClosePath();
                p.Fill(FillRule.OddEven);
            }
        }
    }

    /// <summary>Em volta do ícone na mão: o anel enche com a velocidade. Cheio, soltar arremessa, e a seta diz para onde.</summary>
    sealed class Mira : VisualElement
    {
        Vector2 _centro, _velocidade;
        float _limiar = 1f;

        public Mira()
        {
            AddToClassList("camada");
            pickingMode = PickingMode.Ignore;
            style.display = DisplayStyle.None;
            generateVisualContent += Desenhar;
        }

        public void Apontar(Vector2 centro, Vector2 velocidade, float limiar)
        {
            style.display = DisplayStyle.Flex;
            (_centro, _velocidade, _limiar) = (centro, velocidade, limiar);
            MarkDirtyRepaint();
        }

        public void Esconder() => style.display = DisplayStyle.None;

        void Desenhar(MeshGenerationContext contexto)
        {
            const float raio = 68f;
            var p = contexto.painter2D;
            float forca = Mathf.Clamp01(_velocidade.magnitude / _limiar);
            bool arremesso = _velocidade.magnitude >= _limiar;
            p.lineWidth = 12f;
            p.strokeColor = new Color(0f, 0f, 0f, 0.55f);
            p.BeginPath();
            p.Arc(_centro, raio, 0f, 360f);
            p.Stroke();
            var cor = arremesso ? new Color(1f, 0.35f, 0f) : new Color(0.16f, 0.78f, 1f);
            p.strokeColor = cor;
            if (forca > 0.01f)
            {
                p.lineWidth = arremesso ? 14f : 8f;
                p.BeginPath();
                p.Arc(_centro, raio, -90f, -90f + 360f * forca);
                p.Stroke();
            }
            if (!arremesso) return;

            var rumo = _velocidade.normalized;
            var lado = new Vector2(-rumo.y, rumo.x);
            var ponta = _centro + rumo * (raio + Mathf.Min(_velocidade.magnitude * 0.1f, 280f));
            p.lineWidth = 14f;
            p.BeginPath();
            p.MoveTo(_centro + rumo * raio);
            p.LineTo(ponta);
            p.Stroke();
            p.fillColor = cor;
            p.BeginPath();
            p.MoveTo(ponta + rumo * 40f);
            p.LineTo(ponta + lado * 26f);
            p.LineTo(ponta - lado * 26f);
            p.ClosePath();
            p.Fill();
        }
    }

    /// <summary>Uma setinha de mouse: a do Seu Geraldão e, no roteiro, a do jogador.</summary>
    sealed class Setinha : VisualElement
    {
        readonly Color _cor;

        public Setinha(Color cor)
        {
            _cor = cor;
            style.position = Position.Absolute;
            style.left = 0f;
            style.top = 0f;
            style.width = 40f;
            style.height = 54f;
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Desenhar;
        }

        void Desenhar(MeshGenerationContext contexto)
        {
            var p = contexto.painter2D;
            p.fillColor = _cor;
            p.strokeColor = Color.white;
            p.lineWidth = 3f;
            p.BeginPath();
            p.MoveTo(new Vector2(2f, 2f));
            p.LineTo(new Vector2(2f, 44f));
            p.LineTo(new Vector2(13f, 34f));
            p.LineTo(new Vector2(22f, 52f));
            p.LineTo(new Vector2(30f, 48f));
            p.LineTo(new Vector2(21f, 31f));
            p.LineTo(new Vector2(36f, 30f));
            p.ClosePath();
            p.Fill();
            p.Stroke();
        }
    }
}
