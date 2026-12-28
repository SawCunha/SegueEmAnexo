using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>Cria os elementos da câmera, todos na carga. Depois disso, só mudam posição, giro, tamanho e se aparecem.</summary>
    internal static class ImagemDaAla
    {
        /// <summary>Um ponto sem tamanho, que gira e estica em volta de si mesmo.</summary>
        public static VisualElement No(string nome, bool move)
        {
            var no = new VisualElement { name = nome, pickingMode = PickingMode.Ignore };
            // O aviso à Unity precisa vir antes de o elemento entrar no painel.
            if (move) no.usageHints = UsageHints.DynamicTransform;
            no.style.position = Position.Absolute;
            no.style.left = 0f;
            no.style.top = 0f;
            no.style.width = 0f;
            no.style.height = 0f;
            no.style.transformOrigin = new TransformOrigin(0f, 0f);
            return no;
        }

        /// <summary>A peça, com o pivô dela em cima do ponto do pai.</summary>
        public static VisualElement Peca(PecasDaAla pecas, string pasta, string nome)
        {
            var peca = pecas.Pecas[pasta][nome];
            var imagem = new VisualElement { name = nome, pickingMode = PickingMode.Ignore, usageHints = UsageHints.DynamicColor };
            imagem.style.position = Position.Absolute;
            imagem.style.left = -peca.Pivo[0];
            imagem.style.top = -peca.Pivo[1];
            imagem.style.width = peca.Tamanho[0];
            imagem.style.height = peca.Tamanho[1];
            imagem.style.backgroundImage = Background.FromTexture2D(Abrir(pasta, nome));
            imagem.style.backgroundSize = new BackgroundSize(Length.Percent(100f), Length.Percent(100f));
            return imagem;
        }

        public static Texture2D Abrir(string pasta, string nome)
        {
            var caminho = PecasDaAla.CaminhoDe(pasta, nome);
            var imagem = Resources.Load<Texture2D>(caminho);
            return imagem != null ? imagem : throw new InvalidOperationException($"Falta a peça Resources/{caminho}.png.");
        }

        /// <summary>
        /// Liga ou desliga sem refazer o layout. É pelo tamanho, e não por "visibility", que cria memória e quebra os lotes de desenho (medido).
        /// Quem também estica o mesmo elemento acerta o tamanho depois.
        /// </summary>
        public static void Aparecer(this VisualElement alvo, bool aparece) => alvo.style.scale = aparece ? Inteiro : Sumido;

        private static readonly StyleScale Inteiro = new StyleScale(new Scale(Vector2.one)), Sumido = new StyleScale(new Scale(Vector2.zero));
    }

    /// <summary>Posição, giro em graus e tamanho de uma peça.</summary>
    internal struct Giro
    {
        public float X, Y, R, Sx, Sy;

        public static readonly Giro Parado = new Giro { Sx = 1f, Sy = 1f };

        public static Giro De(GiroDaPeca g) => new Giro { X = g.X, Y = g.Y, R = g.R, Sx = g.Sx, Sy = g.Sy };
    }

    /// <summary>x' = Ax + Cy + E; y' = Bx + Dy + F.</summary>
    internal readonly struct Matriz
    {
        public readonly float A, B, C, D, E, F;

        private Matriz(float a, float b, float c, float d, float e, float f)
        {
            A = a;
            B = b;
            C = c;
            D = d;
            E = e;
            F = f;
        }

        public static Matriz De(float x, float y, float graus, float sx, float sy)
        {
            var c = 1f;
            var s = 0f;
            if (graus != 0f)
            {
                c = Mathf.Cos(graus * Mathf.Deg2Rad);
                s = Mathf.Sin(graus * Mathf.Deg2Rad);
            }
            return new Matriz(c * sx, s * sx, -s * sy, c * sy, x, y);
        }

        public static Matriz operator *(in Matriz m, in Matriz n) => new Matriz(
            m.A * n.A + m.C * n.B, m.B * n.A + m.D * n.B, m.A * n.C + m.C * n.D, m.B * n.C + m.D * n.D,
            m.A * n.E + m.C * n.F + m.E, m.B * n.E + m.D * n.F + m.F);
    }
}
