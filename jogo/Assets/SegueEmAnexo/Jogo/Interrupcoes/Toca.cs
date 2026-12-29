using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>Um telefone sobe no canto e toca. Clicado, bate o fone, diz quem era e desce. As horas do toque são as do som, em interrupcoes.json.</summary>
    internal sealed class Toca : Desenho
    {
        private const float X = 160f, Y = 950f, Embaixo = 1130f, UmToque = 0.75f, Gesto = 1.9f;

        private readonly VisualElement _raiz, _corpo, _fone, _riscos;
        private readonly Label _balao;
        private readonly Baralho _falas;
        private readonly List<SomNaHora> _toques;

        public Toca(DesenhoDaInterrupcao dados, Palco palco)
        {
            var peca = dados.Pecas[0];
            _falas = new Baralho(dados.Falas, palco.Sorteio);
            _toques = dados.Sons;
            _raiz = PecasDasInterrupcoes.No(palco.Frente);
            _raiz.name = "telefone";
            _riscos = PecasDasInterrupcoes.No(_raiz, 0f, -20f);
            palco.Pecas.Imagem(peca + "_toque", _riscos);
            _corpo = PecasDasInterrupcoes.No(_raiz, 0f, 56f); // apoiado embaixo, para achatar no chão
            palco.Pecas.Imagem(peca + "_base", PecasDasInterrupcoes.No(_corpo, 0f, -56f));
            _fone = PecasDasInterrupcoes.No(_corpo);
            palco.Pecas.Imagem(peca + "_fone", _fone);
            _balao = Montagem.Escrito("balao interrupcao-balao interrupcao-balao--telefone", palco.Frente, "", true);
            _balao.name = "quem-era";
        }

        public override Rect Alvo => new Rect(X - 95f, Y - 80f, 190f, 145f);

        public override void Comecar(Sexta sexta, Interrupcao qual)
        {
            _balao.text = _falas.Tirar();
            _balao.Aparecer(false);
        }

        public override void Desenhar(float t, float dt)
        {
            _raiz.Mover(X, Mathf.LerpUnclamped(Embaixo, Y, Presenca(t, 0f, 0.45f, Dura - 0.4f)));
            _raiz.Escalar(Realce, Realce);
            var toque = 0f;
            foreach (var som in _toques)
                if (t >= som.Em && t < som.Em + UmToque) toque = Mathf.Sin(Mathf.PI * (t - som.Em) / UmToque);
            _riscos.Escalar(toque > 0f ? 0.8f + 0.25f * toque : 0f, toque > 0f ? 0.8f + 0.25f * toque : 0f);
            if (Opcoes.MenosMovimento) toque = 0f;
            _corpo.Girar(5f * toque * Mathf.Sin(t * 58f));
            _corpo.Escalar(1f + 0.05f * toque, 1f - 0.04f * toque);
            Fone(-14f * toque * Mathf.Abs(Mathf.Sin(t * 29f)), 7f * toque * Mathf.Sin(t * 47f));
        }

        public override float Clicar()
        {
            _riscos.Aparecer(false);
            return Gesto;
        }

        public override void Despedir(float t)
        {
            var calma = Opcoes.MenosMovimento;
            // O fone salta, gira e bate; a base achata e volta.
            var salto = calma ? 0f : Mathf.Sin(Mathf.PI * Animacao.Parte(t, 0f, 0.32f));
            var pancada = calma ? 0f : Mathf.Sin(Mathf.PI * Animacao.Parte(t, 0.32f, 0.22f));
            Fone(-74f * salto, calma ? 0f : 360f * Animacao.VaiEVem(Animacao.Parte(t, 0f, 0.32f)));
            _corpo.Girar(0f);
            _corpo.Escalar(1f + 0.16f * pancada, 1f - 0.24f * pancada);
            var balao = calma ? t < Gesto ? 1f : 0f : Animacao.SaidaSuave(Animacao.Parte(t, 0.4f, 0.15f)) * (1f - Animacao.EntradaSuave(Animacao.Parte(t, 1.6f, 0.15f)));
            _balao.Escalar(balao, balao);
            _raiz.Escalar(1f, 1f);
            _raiz.Mover(X, Mathf.Lerp(Y, Embaixo, calma ? 0f : Animacao.EntradaSuave(Animacao.Parte(t, 1.6f, 0.28f))));
        }

        private void Fone(float y, float giro)
        {
            _fone.Mover(0f, -100f + y);
            _fone.Girar(giro);
        }

        public override void Sumir()
        {
            _raiz.Aparecer(false);
            _balao.Aparecer(false);
        }
    }
}
