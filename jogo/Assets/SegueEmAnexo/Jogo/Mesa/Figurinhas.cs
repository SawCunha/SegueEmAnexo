using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>
    /// A chuva de figurinhas em cima do e-mail, numa malha só. A malha é refeita enquanto alguma cai ou voa; parada, não custa nada.
    /// Está sozinha nesta classe para poder trocar de técnica sem mexer no resto: quem usa só chama <see cref="Mostrar"/>.
    /// </summary>
    internal sealed class Figurinhas : VisualElement
    {
        private const int Modelos = 6;
        private const float Queda = 0.55f, Sopro = 0.6f, Altura = 760f;

        private struct Uma
        {
            public float X, Y, Giro, Desde, VaiX, VaiY, VaiGiro;
        }

        private readonly Uma[] _todas;
        private readonly Rect[] _recortes = new Rect[Modelos];
        private readonly Vector2[] _metades = new Vector2[Modelos];
        private readonly Texture2D _folha;
        private float _relogio, _soprando = -1f;
        private int _nasceram, _paradas; // as paradas são sempre as primeiras

        /// <param name="onde">Em volta de onde elas param, a partir do canto do e-mail.</param>
        public Figurinhas(PecasDaMesa pecas, int quantas, Area onde)
        {
            pickingMode = PickingMode.Ignore;
            AddToClassList("figurinhas");
            _folha = pecas.Abrir("figurinhas");
            for (var i = 0; i < Modelos; i++)
            {
                var medida = pecas.Medida("figurinha_" + (i + 1));
                _recortes[i] = pecas.Recorte("figurinha_" + (i + 1));
                _metades[i] = new Vector2(medida.Largura / 2f, medida.Altura / 2f);
            }
            var sorteio = new SorteioDoEnfeite(300);
            _todas = new Uma[quantas];
            for (var i = 0; i < quantas; i++)
                _todas[i] = new Uma { X = sorteio.Entre(onde.X, onde.X + onde.Largura), Y = sorteio.Entre(onde.Y, onde.Y + onde.Altura), Giro = sorteio.Entre(-18f, 18f) };
            generateVisualContent += Desenhar;
        }

        /// <param name="quantas">Quantas já caíram.</param>
        /// <param name="aberto">Falso com figurinhas na tela: o cooler soprou.</param>
        public void Mostrar(int quantas, bool aberto, float dt)
        {
            _relogio += dt;
            if (!aberto)
            {
                Soprar(dt);
                return;
            }
            if (_soprando >= 0f) Limpar(); // choveu de novo antes de a última sair
            var antes = _paradas;
            for (; _nasceram < quantas && _nasceram < _todas.Length; _nasceram++) _todas[_nasceram].Desde = _relogio;
            for (var i = _paradas; i < _nasceram; i++)
            {
                ref var uma = ref _todas[i];
                var p = Animacao.Salto(Animacao.Parte(_relogio, uma.Desde, Queda));
                uma.VaiX = 0f;
                uma.VaiY = -Altura * (1f - Animacao.EntradaSuave(p));
                uma.VaiGiro = uma.Giro * 2f * (1f - p);
                if (p >= 1f && i == _paradas) _paradas++;
            }
            if (antes < _nasceram) MarkDirtyRepaint();
        }

        public void Limpar()
        {
            _nasceram = _paradas = 0;
            _soprando = -1f;
            MarkDirtyRepaint();
        }

        private void Soprar(float dt)
        {
            if (_nasceram == 0) return;
            _soprando = Mathf.Max(0f, _soprando) + dt;
            var p = Animacao.Salto(_soprando / Sopro);
            if (p >= 1f)
            {
                Limpar();
                return;
            }
            for (var i = 0; i < _nasceram; i++)
            {
                ref var uma = ref _todas[i];
                var vai = Animacao.EntradaSuave(Mathf.Clamp01(p * 1.4f - 0.4f * uma.X / 900f));
                uma.VaiX = 1900f * vai;
                uma.VaiY = 300f * vai * (1 - i % 3);
                uma.VaiGiro = 400f * vai;
            }
            MarkDirtyRepaint();
        }

        private void Desenhar(MeshGenerationContext contexto)
        {
            if (_nasceram == 0) return;
            var malha = contexto.Allocate(_nasceram * 4, _nasceram * 6, _folha);
            for (var i = 0; i < _nasceram; i++)
            {
                ref var uma = ref _todas[i];
                var modelo = i % Modelos;
                var giro = (uma.Giro + uma.VaiGiro) * Mathf.Deg2Rad;
                var lado = new Vector2(Mathf.Cos(giro), Mathf.Sin(giro));
                var x = lado * _metades[modelo].x;
                var y = new Vector2(-lado.y, lado.x) * _metades[modelo].y;
                var centro = new Vector2(uma.X + uma.VaiX, uma.Y + uma.VaiY);
                Montagem.Retangulo(malha, i, centro - x - y, centro + x - y, centro + x + y, centro - x + y, _recortes[modelo]);
            }
        }
    }
}
