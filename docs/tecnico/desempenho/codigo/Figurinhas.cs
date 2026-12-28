using UnityEngine;
using UnityEngine.UIElements;

namespace Desempenho
{
    /// <summary>A chuva: um elemento por figurinha ou todas numa malha só. A conta do movimento é a mesma.</summary>
    public sealed class Figurinhas : VisualElement
    {
        private const float Lado = 72f;
        private static readonly string[] Desenhos =
        {
            "item_zip_normal", "item_aba_oculta_normal", "item_audio_normal", "item_popup_normal", "item_encomenda_normal",
            "item_cracha_normal", "item_pagina_normal", "item_relatorio_pdf_normal", "item_lambida_normal", "cookie_normal"
        };

        private readonly Vector2[] _pos, _vel;
        private readonly float[] _giro, _rodar;
        private readonly Rect[] _uv;
        private readonly VisualElement[] _elementos;
        private readonly Texture2D _folha;

        public Figurinhas(Pecas pecas, int quantas, bool emMalha)
        {
            pickingMode = PickingMode.Ignore;
            this.StretchToParentSize();
            var sorte = new System.Random(18);
            float Entre(float a, float b) => a + (float)sorte.NextDouble() * (b - a);
            (_pos, _vel, _giro, _rodar, _uv, _folha) = (new Vector2[quantas], new Vector2[quantas], new float[quantas], new float[quantas], new Rect[quantas], pecas.icones);
            if (!emMalha) _elementos = new VisualElement[quantas];
            else generateVisualContent += Desenhar;
            for (var i = 0; i < quantas; i++)
            {
                _pos[i] = new Vector2(Entre(-40f, 1920f), Entre(-80f, 1080f));
                _vel[i] = new Vector2(Entre(-40f, 40f), Entre(140f, 420f));
                _giro[i] = Entre(0f, 360f);
                _rodar[i] = Entre(-120f, 120f);
                var nome = Desenhos[i % Desenhos.Length];
                _uv[i] = pecas.Uv(nome);
                if (emMalha) continue;
                var e = pecas.Imagem(nome, Lado / 160f);
                e.usageHints = UsageHints.DynamicTransform;
                Add(_elementos[i] = e);
            }
        }

        public void Cair(float dt)
        {
            for (var i = 0; i < _pos.Length; i++)
            {
                _pos[i] += _vel[i] * dt;
                _giro[i] += _rodar[i] * dt;
                if (_pos[i].y > 1080f) _pos[i].y -= 1080f + Lado;
                if (_elementos == null) continue;
                _elementos[i].style.translate = new Translate(_pos[i].x, _pos[i].y);
                _elementos[i].style.rotate = new Rotate(_giro[i]);
            }
            if (_elementos == null) MarkDirtyRepaint();
        }

        private void Desenhar(MeshGenerationContext contexto)
        {
            var malha = contexto.Allocate(_pos.Length * 4, _pos.Length * 6, _folha);
            for (var i = 0; i < _pos.Length; i++)
            {
                var giro = _giro[i] * Mathf.Deg2Rad;
                var x = new Vector2(Mathf.Cos(giro), Mathf.Sin(giro)) * (Lado / 2f);
                var y = new Vector2(-x.y, x.x);
                var c = _pos[i] + new Vector2(Lado / 2f, Lado / 2f);
                Fogo.Quad(malha, i, c - x - y, c + x - y, c + x + y, c - x + y, _uv[i], new Color32(255, 255, 255, 255));
            }
        }
    }
}
