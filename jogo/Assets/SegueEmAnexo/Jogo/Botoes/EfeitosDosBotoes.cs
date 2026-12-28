using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>
    /// Mexe em um elemento da tela por uns segundos e devolve tudo ao lugar. Com "Menos movimento", nada se mexe.
    /// Janela da mesa só gira e muda de tamanho: a posição dela é escrita pelo desenho da mesa, e a colisão fica onde está.
    /// </summary>
    internal sealed class EfeitosDosBotoes
    {
        private const float FolgaDaTela = 40f;

        private sealed class Ativo
        {
            public VisualElement Alvo;
            public Movimento Como;
            public bool Janela;
            public float Idade, Anda;
        }

        private static readonly Chaves
            Pulo = new Chaves((0f, 0f, Curva.Saida), (0.16f, 1f, Curva.Entrada), (0.34f, 0f, Curva.Saida), (0.46f, 0.4f, Curva.Entrada), (0.6f, 0f, Curva.Parada)),
            Volta = new Chaves((0f, 0f, Curva.VaiEVem), (0.8f, 360f, Curva.Parada)),
            Tombo = new Chaves((0f, 0f, Curva.VaiEVem), (0.35f, 180f, Curva.Parada), (2f, 180f, Curva.VaiEVem), (2.35f, 360f, Curva.Parada)),
            Aperto = new Chaves((0f, 1f, Curva.VaiEVem), (0.25f, 0.5f, Curva.Parada), (1.6f, 0.5f, Curva.Saida), (1.8f, 1.05f, Curva.VaiEVem), (1.95f, 1f, Curva.Parada)),
            Estufada = new Chaves((0f, 0f, Curva.Saida), (0.25f, 1f, Curva.Parada), (1.6f, 1f, Curva.VaiEVem), (1.9f, 0f, Curva.Parada)),
            // Some, demora um instante e volta maior do que saiu.
            Magoa = new Chaves((0f, 1f, Curva.Entrada), (0.2f, 0f, Curva.Parada), (0.8f, 0f, Curva.Saida), (1f, 1.12f, Curva.VaiEVem), (1.15f, 1.08f, Curva.Parada), (2.6f, 1.08f, Curva.VaiEVem), (2.9f, 1f, Curva.Parada)),
            // Sai pela esquerda e volta por onde saiu.
            Passeio = new Chaves((0f, 0f, Curva.Entrada), (0.8f, 1f, Curva.Parada), (1.3f, 1f, Curva.Saida), (2.1f, 0f, Curva.Parada));

        private readonly List<Ativo> _ativos = new List<Ativo>();

        public bool Algum => _ativos.Count > 0;

        /// <param name="area">Onde o alvo está, no palco.</param>
        public void Comecar(VisualElement alvo, Movimento como, Rect area)
        {
            if (Opcoes.MenosMovimento) return;
            Parar(alvo);
            // No menu de cima, pular para cima sairia da tela.
            var anda = como == Movimento.Passear ? -(area.xMax + FolgaDaTela) : area.y < 60f ? 22f : -30f;
            _ativos.Add(new Ativo { Alvo = alvo, Como = como, Janela = alvo.ClassListContains(BotoesNaMesa.ClasseDaJanela), Anda = anda });
        }

        public void Desenhar(float dt)
        {
            for (var i = _ativos.Count - 1; i >= 0; i--)
            {
                var ativo = _ativos[i];
                ativo.Idade += dt;
                if (ativo.Idade >= Duracao(ativo.Como))
                {
                    _ativos.RemoveAt(i);
                    Devolver(ativo);
                }
                else Mexer(ativo);
            }
        }

        public void Limpar()
        {
            foreach (var ativo in _ativos) Devolver(ativo);
            _ativos.Clear();
        }

        private void Parar(VisualElement alvo)
        {
            for (var i = _ativos.Count - 1; i >= 0; i--)
            {
                if (_ativos[i].Alvo != alvo) continue;
                Devolver(_ativos[i]);
                _ativos.RemoveAt(i);
            }
        }

        private static float Duracao(Movimento como) => como switch
        {
            Movimento.Tremer => 0.6f,
            Movimento.Pular => 0.6f,
            Movimento.Girar => 0.8f,
            Movimento.Virar => 2.35f,
            Movimento.Encolher => 1.95f,
            Movimento.Crescer => 1.9f,
            Movimento.Magoar => 2.9f,
            _ => 2.1f
        };

        private static void Mexer(Ativo a)
        {
            var t = a.Idade;
            switch (a.Como)
            {
                case Movimento.Tremer:
                    a.Alvo.Girar((a.Janela ? 1.2f : 6f) * (1f - t / 0.6f) * Mathf.Sin(t * 42f));
                    break;
                case Movimento.Pular:
                    a.Alvo.Mover(0f, a.Anda * Pulo.Em(t));
                    break;
                case Movimento.Girar:
                    a.Alvo.Girar(Volta.Em(t));
                    break;
                case Movimento.Virar:
                    a.Alvo.Girar(Tombo.Em(t));
                    break;
                case Movimento.Encolher:
                    Escalar(a.Alvo, Aperto.Em(t));
                    break;
                case Movimento.Crescer:
                    Escalar(a.Alvo, 1f + (a.Janela ? 0.06f : 0.3f) * Estufada.Em(t));
                    break;
                case Movimento.Magoar:
                    Escalar(a.Alvo, Magoa.Em(t));
                    a.Alvo.Girar(t > 1.15f && t < 2.6f ? Mathf.Sin(t * 26f) * 0.5f : 0f);
                    break;
                case Movimento.Passear:
                    a.Alvo.Mover(a.Anda * Passeio.Em(t), 0f);
                    break;
            }
        }

        private static void Escalar(VisualElement alvo, float quanto) => alvo.Escalar(quanto, quanto);

        private static void Devolver(Ativo a)
        {
            a.Alvo.Girar(0f);
            a.Alvo.Escalar(1f, 1f);
            if (!a.Janela) a.Alvo.Mover(0f, 0f);
        }
    }
}
