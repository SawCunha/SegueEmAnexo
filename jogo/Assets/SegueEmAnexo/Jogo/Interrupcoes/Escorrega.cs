using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>O ícone perde o pé, desliza e sobe de volta, suando. O lugar dele quem muda é a regra; aqui entram o bambear, os riscos e a gota.</summary>
    internal sealed class Escorrega : Desenho
    {
        private readonly VisualElement _icones, _riscos, _gota;
        private Icone _icone;
        private VisualElement _desenho;

        public Escorrega(Palco palco)
        {
            _icones = palco.Raiz.Q("icones");
            _riscos = PecasDasInterrupcoes.No(palco.Frente);
            _riscos.name = "derrapada";
            palco.Pecas.Imagem("derrapada", _riscos);
            _gota = PecasDasInterrupcoes.No(palco.Raiz.Q("mira")); // pequena, por cima do ícone
            _gota.name = "gota-de-suor"; // "suor" já é o nome de outra peça, na mira
            palco.Pecas.Imagem("gota", _gota);
        }

        public override void Comecar(Sexta sexta, Interrupcao qual)
        {
            _icone = qual.Icone;
            _desenho = _icone == null ? null : _icones.Q("icone-" + _icone.Id);
        }

        public override void Desenhar(float t, float dt)
        {
            if (_icone == null || _icone.Estado != EstadoDoIcone.EmCasa)
            {
                Sumir();
                return;
            }
            float x = _icone.Modelo.Casa[0], casa = _icone.Modelo.Casa[1], desceu = _icone.Y - casa, p = t / Dura;
            var calma = Opcoes.MenosMovimento;
            // Descendo, bambeia; no fundo, para e treme; subindo, faz força.
            _desenho.Girar(calma ? 0f : p < 0.45f ? 11f * Mathf.Sin(t * 15f) * (1f - p) : p < 0.6f ? 2.5f * Mathf.Sin(t * 60f) : -7f * Mathf.Sin(Mathf.PI * (p - 0.6f) / 0.4f));
            _riscos.Mover(x, _icone.Y - 28f);
            var risca = p < 0.62f ? Mathf.Clamp01(desceu / 45f) : 0f;
            _riscos.Escalar(risca > 0f ? 1f : 0f, risca);
            // A gota pula da testa e cai; com "Menos movimento", fica só ela, parada.
            var g = Animacao.Parte(t, 0.4f * Dura, 0.9f);
            var tamanho = calma ? t > 0.2f && t < Dura - 0.2f ? 1f : 0f : g <= 0f || g >= 1f ? 0f : Mathf.Min(1f, 6f * g) * Mathf.Min(1f, 5f * (1f - g));
            _gota.Mover(x + 40f + (calma ? 0f : 26f * g), casa - 30f + (calma ? 0f : desceu - 70f * g + 150f * g * g));
            _gota.Escalar(tamanho, tamanho);
        }

        public override void Sumir()
        {
            _desenho?.Girar(0f);
            _riscos.Aparecer(false);
            _gota.Aparecer(false);
        }
    }
}
