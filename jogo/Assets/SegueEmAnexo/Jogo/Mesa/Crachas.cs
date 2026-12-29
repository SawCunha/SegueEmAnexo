using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>
    /// Os crachás errados: um monte que sobe do chão e, em volta da peça, um punhado que a acompanha e a enterra onde ela estiver. O e-mail e os
    /// ícones ficam à vista. O monte é repartido em várias malhas: só a que ainda recebe crachá é refeita.
    /// </summary>
    internal sealed class Crachas
    {
        private const int PorMalha = 250, NaPeca = 60, Modelos = 6;
        private const float Chao = 985f;

        private readonly Figurinhas[] _monte;
        private readonly Figurinhas _punhado;
        private readonly VisualElement _placa;
        private readonly int _teto;
        private readonly float _esquerda, _largura;
        private Caos _caos;
        private Peca _peca;
        private bool _aparece = true;
        private Vector2 _onde;

        /// <param name="pai">A camada logo acima das peças.</param>
        /// <param name="aviso">Acima dela.</param>
        public Crachas(PecasDaMesa pecas, VisualElement pai, VisualElement aviso, DadosDoCaos dados, TabelaDeTextos textos, NumerosDaMesa mesa)
        {
            _teto = dados.Teto;
            _esquerda = mesa.JanelaDeX;
            _largura = mesa.Largura;
            var recorte = Montagem.Novo("fora-dos-icones", pai);
            recorte.style.left = _esquerda;
            var lugares = Empilhar(_teto, mesa.Largura - mesa.JanelaDeX);
            _monte = new Figurinhas[(_teto + PorMalha - 1) / PorMalha];
            for (var i = 0; i < _monte.Length; i++)
            {
                var parte = new Vector2[Math.Min(PorMalha, _teto - i * PorMalha)];
                Array.Copy(lugares, i * PorMalha, parte, 0, parte.Length);
                recorte.Add(_monte[i] = new Figurinhas(pecas, "crachas", "cracha_", Modelos, parte));
            }
            recorte.Add(_punhado = new Figurinhas(pecas, "crachas", "cracha_", Modelos, Figurinhas.Espalhar(NaPeca, new Area(20f, 0f, mesa.PecaLargura - 40f, mesa.PecaAltura))));
            _punhado.usageHints = UsageHints.DynamicTransform;
            _placa = Montagem.Placa(pecas, aviso, dados, textos, comSelo: true);
            _placa.AddToClassList("placa-solta");
            _placa.Mostrar(_aparece = false);
        }

        // De baixo para cima, com o topo ondulado.
        private static Vector2[] Empilhar(int quantos, float largura)
        {
            var sorteio = new SorteioDoEnfeite(6);
            var lugares = new Vector2[quantos];
            for (var i = 0; i < quantos; i++)
            {
                var x = sorteio.Entre(70f, largura - 40f);
                var alto = 115f + 30f * Mathf.Sin(x * 0.006f) + 15f * Mathf.Sin(x * 0.017f + 1f);
                lugares[i] = new Vector2(x, Chao - alto * i / quantos + sorteio.Entre(-20f, 20f));
            }
            return lugares;
        }

        public void Ligar(Caos caos, Peca peca)
        {
            _caos = caos;
            _peca = peca;
            foreach (var parte in _monte) parte.Limpar();
            _punhado.Limpar();
        }

        /// <param name="email">Onde o e-mail está: é nele que o cooler é solto, e a placa fica nele.</param>
        public void Desenhar(in Area email, float dt)
        {
            var quantos = _caos.Quantidade;
            for (var i = 0; i < _monte.Length; i++) _monte[i].Mostrar(quantos - i * PorMalha, _caos.Aberto, dt);
            var solta = _peca.Estado == EstadoDaPeca.Solta;
            _punhado.Mostrar(solta ? quantos * NaPeca / _teto : 0, _caos.Aberto && solta, dt);
            var onde = new Vector2(_peca.X, _peca.Y);
            if (solta && onde != _onde) _punhado.Mover((_onde = onde).x - _esquerda, onde.y);
            if (_caos.Aberto != _aparece) _placa.Mostrar(_aparece = _caos.Aberto);
            if (_aparece) _placa.Mover(Mathf.Min(email.X + 14f, _largura - 480f), email.Y + 62f);
        }
    }
}
