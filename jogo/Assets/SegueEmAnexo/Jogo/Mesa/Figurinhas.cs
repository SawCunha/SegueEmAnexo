using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>
    /// Coisas que caem e se amontoam, como as figurinhas em cima do e-mail, numa malha só. A malha é refeita enquanto alguma cai ou voa; parada, não custa nada.
    /// Está sozinha nesta classe para poder trocar de técnica sem mexer no resto: quem usa só chama <see cref="Mostrar"/>.
    /// </summary>
    internal sealed class Figurinhas : VisualElement
    {
        private const float Queda = 0.55f, Sopro = 0.6f, Altura = 760f;

        private struct Uma
        {
            public float X, Y, Giro, Desde, VaiX, VaiY, VaiGiro;
        }

        private readonly Uma[] _todas;
        private readonly Rect[] _recortes;
        private readonly Vector2[] _metades;
        private readonly Texture2D _folha;
        private float _relogio, _soprando = -1f;
        private Vector2 _estica = Vector2.one;
        private int _nasceram, _paradas; // as paradas são sempre as primeiras

        /// <param name="folha">A imagem com todos os modelos.</param>
        /// <param name="modelo">O nome de cada um na folha, sem o número do fim.</param>
        /// <param name="lugares">Onde cada uma para, a partir do canto do pai, na ordem em que caem.</param>
        public Figurinhas(PecasDaMesa pecas, string folha, string modelo, int modelos, Vector2[] lugares)
        {
            pickingMode = PickingMode.Ignore;
            AddToClassList("figurinhas");
            _folha = pecas.Abrir(folha);
            _recortes = new Rect[modelos];
            _metades = new Vector2[modelos];
            for (var i = 0; i < modelos; i++)
            {
                var medida = pecas.Medida(modelo + (i + 1));
                _recortes[i] = pecas.Recorte(modelo + (i + 1));
                _metades[i] = new Vector2(medida.Largura / 2f, medida.Altura / 2f);
            }
            var sorteio = new SorteioDoEnfeite(300);
            _todas = new Uma[lugares.Length];
            for (var i = 0; i < lugares.Length; i++) _todas[i] = new Uma { X = lugares[i].x, Y = lugares[i].y, Giro = sorteio.Entre(-18f, 18f) };
            generateVisualContent += Desenhar;
        }

        /// <summary>Lugares ao acaso, sempre os mesmos, dentro deste retângulo.</summary>
        public static Vector2[] Espalhar(int quantas, Area onde)
        {
            var sorteio = new SorteioDoEnfeite(301);
            var lugares = new Vector2[quantas];
            for (var i = 0; i < quantas; i++) lugares[i] = new Vector2(sorteio.Entre(onde.X, onde.X + onde.Largura), sorteio.Entre(onde.Y, onde.Y + onde.Altura));
            return lugares;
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

        /// <summary>Os lugares acompanham o tamanho da janela; o desenho de cada uma, não.</summary>
        public void Esticar(float naLargura, float naAltura)
        {
            if (_estica.x == naLargura && _estica.y == naAltura) return;
            _estica = new Vector2(naLargura, naAltura);
            MarkDirtyRepaint();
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
                var modelo = i % _metades.Length;
                var giro = (uma.Giro + uma.VaiGiro) * Mathf.Deg2Rad;
                var lado = new Vector2(Mathf.Cos(giro), Mathf.Sin(giro));
                var x = lado * _metades[modelo].x;
                var y = new Vector2(-lado.y, lado.x) * _metades[modelo].y;
                var centro = new Vector2(uma.X * _estica.x + uma.VaiX, uma.Y * _estica.y + uma.VaiY);
                Montagem.Retangulo(malha, i, centro - x - y, centro + x - y, centro + x + y, centro - x + y, _recortes[modelo]);
            }
        }
    }
}
