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

    /// <summary>Tela apagada: escura, com um buraco de luz em volta do cursor e outro em volta da chama.</summary>
    sealed class Escuro : VisualElement
    {
        Vector2 _a, _b;
        float _raioA, _raioB;

        public Escuro()
        {
            AddToClassList("camada");
            pickingMode = PickingMode.Ignore;
            style.display = DisplayStyle.None;
            generateVisualContent += Desenhar;
        }

        public void Apagar(bool apagada, Vector2 cursor, float raioDoCursor, Vector2 chama, float raioDaChama)
        {
            style.display = apagada ? DisplayStyle.Flex : DisplayStyle.None;
            (_a, _raioA, _b, _raioB) = (cursor, raioDoCursor, chama, raioDaChama);
            if (apagada) MarkDirtyRepaint();
        }

        void Desenhar(MeshGenerationContext contexto)
        {
            var r = contentRect;
            if (r.width < 1f) return;
            var p = contexto.painter2D;
            p.fillColor = new Color(0f, 0f, 0f, 0.6f);
            // Três camadas: a borda da luz fica macia, e fora dela sobra só um vulto.
            for (int camada = 0; camada < 3; camada++)
            {
                p.BeginPath();
                p.MoveTo(new Vector2(-400f, -400f));
                p.LineTo(new Vector2(r.width + 400f, -400f));
                p.LineTo(new Vector2(r.width + 400f, r.height + 400f));
                p.LineTo(new Vector2(-400f, r.height + 400f));
                p.ClosePath();
                Luzes(p, _raioA * (1f + camada * 0.13f), _raioB * (1f + camada * 0.13f));
                p.Fill(FillRule.OddEven);
            }
        }

        /// <summary>O contorno das duas luzes juntas. Dois círculos soltos escureceriam a parte em comum.</summary>
        void Luzes(Painter2D p, float ra, float rb)
        {
            float d = Vector2.Distance(_a, _b);
            if (d >= ra + rb) { Circulo(p, _a, ra); Circulo(p, _b, rb); return; }
            if (d <= Mathf.Abs(ra - rb) + 0.5f) { if (ra > rb) Circulo(p, _a, ra); else Circulo(p, _b, rb); return; }
            float rumo = Mathf.Atan2(_b.y - _a.y, _b.x - _a.x) * Mathf.Rad2Deg;
            float corteA = Mathf.Acos(Mathf.Clamp((d * d + ra * ra - rb * rb) / (2f * d * ra), -1f, 1f)) * Mathf.Rad2Deg;
            float corteB = Mathf.Acos(Mathf.Clamp((d * d + rb * rb - ra * ra) / (2f * d * rb), -1f, 1f)) * Mathf.Rad2Deg;
            float inicio = (rumo + corteA) * Mathf.Deg2Rad;
            p.MoveTo(_a + new Vector2(Mathf.Cos(inicio), Mathf.Sin(inicio)) * ra);
            p.Arc(_a, ra, rumo + corteA, rumo + 360f - corteA);
            p.Arc(_b, rb, rumo + 180f + corteB, rumo + 540f - corteB);
            p.ClosePath();
        }

        static void Circulo(Painter2D p, Vector2 centro, float raio)
        {
            p.MoveTo(centro + new Vector2(raio, 0f));
            p.Arc(centro, raio, 0f, 360f);
            p.ClosePath();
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
