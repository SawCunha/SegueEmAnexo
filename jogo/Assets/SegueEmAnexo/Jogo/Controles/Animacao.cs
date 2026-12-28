using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>Contas de animação. Só mudam translate, scale e rotate, que não refazem o layout.</summary>
    internal static class Animacao
    {
        /// <summary>Quanto já passou de um trecho, de 0 a 1.</summary>
        public static float Parte(float relogio, float inicio, float duracao) => Mathf.Clamp01((relogio - inicio) / duracao);

        /// <summary>Com "Menos movimento", o trecho não passa pelo meio: quem ia entrar já aparece no lugar.</summary>
        public static float Salto(float p) => Opcoes.MenosMovimento ? 1f : p;

        public static float EntradaSuave(float p) => p * p;
        public static float SaidaSuave(float p) => 1f - (1f - p) * (1f - p);
        public static float VaiEVem(float p) => p < 0.5f ? 2f * p * p : 1f - 2f * (1f - p) * (1f - p);
        public static float Onda(float p) => 0.5f - 0.5f * Mathf.Cos(p * Mathf.PI);

        public static void Escalar(this VisualElement alvo, float x, float y) => alvo.style.scale = new Scale(new Vector2(x, y));
        public static void Mover(this VisualElement alvo, float x, float y) => alvo.style.translate = new Translate(x, y);
        public static void Girar(this VisualElement alvo, float graus) => alvo.style.rotate = new Rotate(graus);
    }

    internal enum Curva { Parada, Entrada, Saida, VaiEVem, Onda }

    /// <summary>Um valor no tempo, por quadros-chave. A curva de cada chave vale dela até a seguinte.</summary>
    internal readonly struct Chaves
    {
        private readonly (float quando, float valor, Curva curva)[] _chaves;

        public Chaves(params (float quando, float valor, Curva curva)[] chaves) => _chaves = chaves;

        public float Em(float t)
        {
            var k = _chaves;
            if (t <= k[0].quando) return k[0].valor;
            for (var i = 0; i < k.Length - 1; i++)
            {
                if (t >= k[i + 1].quando) continue;
                var p = (t - k[i].quando) / (k[i + 1].quando - k[i].quando);
                p = k[i].curva switch
                {
                    Curva.Entrada => Animacao.EntradaSuave(p),
                    Curva.Saida => Animacao.SaidaSuave(p),
                    Curva.VaiEVem => Animacao.VaiEVem(p),
                    Curva.Onda => Animacao.Onda(p),
                    _ => 0f
                };
                return k[i].valor + (k[i + 1].valor - k[i].valor) * p;
            }
            return k[k.Length - 1].valor;
        }
    }
}
