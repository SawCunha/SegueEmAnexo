using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>Uma coisa cruza a tela voando, com um rasante no vão do meio. Clicada, vira bola, cai, quica e rola para fora.</summary>
    internal sealed class Voa : Desenho
    {
        private const float Pega = 78f, Chao = 978f, Gesto = 1.35f;
        // Para 5 s. O rasante é devagar, para dar tempo de clicar, e passa embaixo do e-mail e por cima da doca.
        private static readonly Chaves
            X = new Chaves((0f, -110f, Curva.Saida), (1.5f, 640f, Curva.VaiEVem), (3.1f, 1120f, Curva.Entrada), (4.8f, 2060f, Curva.Parada)),
            Y = new Chaves((0f, 690f, Curva.VaiEVem), (0.75f, 850f, Curva.VaiEVem), (1.7f, 765f, Curva.VaiEVem), (2.8f, 822f, Curva.VaiEVem), (4.8f, 330f, Curva.Parada)),
            Quique = new Chaves((0f, 0f, Curva.Entrada), (0.34f, 1f, Curva.Saida), (0.54f, 0.62f, Curva.Entrada), (0.74f, 1f, Curva.Saida), (0.86f, 0.88f, Curva.Entrada), (0.98f, 1f, Curva.Parada));

        private readonly VisualElement _raiz, _inteiro, _bola;
        private Vector2 _onde, _noClique;
        private float _giro;

        public Voa(DesenhoDaInterrupcao dados, Palco palco)
        {
            _raiz = PecasDasInterrupcoes.No(palco.Frente);
            _raiz.name = dados.Pecas[0];
            _inteiro = palco.Pecas.Imagem(dados.Pecas[0], PecasDasInterrupcoes.No(_raiz));
            _bola = palco.Pecas.Imagem(dados.Pecas[1], PecasDasInterrupcoes.No(_raiz));
        }

        public override Rect Alvo => new Rect(_onde.x - Pega, _onde.y - Pega, 2f * Pega, 2f * Pega);

        public override void Comecar(Sexta sexta, Interrupcao qual)
        {
            _bola.Aparecer(false);
            _raiz.Girar(0f);
        }

        public override void Desenhar(float t, float dt)
        {
            // Com "Menos movimento", já está pousado no vão.
            var p = Opcoes.MenosMovimento ? 2.2f : t * 5f / Dura;
            _onde = Onde(p);
            var rumo = Onde(p + 0.05f) - _onde;
            // O desenho já aponta 34 graus para cima. Além de seguir o rumo, balança.
            _giro = (rumo.sqrMagnitude > 0.01f ? Mathf.Atan2(rumo.y, rumo.x) * Mathf.Rad2Deg * 0.8f : 0f) + 22f + (Opcoes.MenosMovimento ? 0f : 4f * Mathf.Sin(t * 5f));
            _raiz.Mover(_onde.x, _onde.y);
            _raiz.Escalar(1f, 1f);
            _inteiro.Girar(_giro);
            _inteiro.Escalar(Realce, Realce);
        }

        private static Vector2 Onde(float p) => new Vector2(X.Em(p), Y.Em(p));

        public override float Clicar()
        {
            _noClique = _onde;
            return Gesto;
        }

        public override void Despedir(float t)
        {
            var calma = Opcoes.MenosMovimento;
            // Amassa no lugar, com um aperto a mais, e só então cai.
            var amassa = Animacao.Salto(Animacao.Parte(t, 0f, 0.13f));
            _inteiro.Escalar(amassa < 1f ? 1f - 0.7f * amassa : 0f, amassa < 1f ? 1f - 0.5f * amassa : 0f);
            var bola = amassa < 0.5f ? 0f : calma ? 1f : t < 0.24f ? 1.35f - 0.35f * Animacao.Parte(t, 0.13f, 0.11f) : 1f;
            _bola.Escalar(bola, bola);
            var cai = calma ? 0f : Mathf.Max(0f, t - 0.24f);
            var rola = 420f * cai * cai;
            _raiz.Mover(_noClique.x + 90f * cai + rola * 0.6f, Mathf.Lerp(_noClique.y, Chao, calma ? 0f : Quique.Em(cai)));
            _bola.Girar(calma ? 0f : 620f * cai);
            var some = Animacao.Parte(t, Gesto - 0.2f, 0.2f);
            _raiz.Escalar(1f - some, 1f - some);
        }

        public override void Sumir() => _raiz.Aparecer(false);
    }
}
