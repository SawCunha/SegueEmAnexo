using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>Uma janela toma fôlego e espirra. Só gira e estufa: não sai do lugar, e a colisão nem fica sabendo.</summary>
    internal sealed class Espirra : Desenho
    {
        private const float Espirro = 0.5f; // a parte do tempo em que ela só toma fôlego

        private readonly VisualElement _janelas, _jato;
        private readonly Label _fala;
        private readonly Baralho _falas;
        private readonly Sorteio _sorteio;
        private readonly List<JanelaDaMesa> _podem = new List<JanelaDaMesa>();
        private Sexta _sexta;
        private JanelaDaMesa _janela;
        private VisualElement _desenho;

        public Espirra(DesenhoDaInterrupcao dados, Palco palco)
        {
            _sorteio = palco.Sorteio;
            _falas = new Baralho(dados.Falas, palco.Sorteio);
            _janelas = palco.Raiz.Q("janelas");
            _jato = PecasDasInterrupcoes.No(palco.Frente);
            _jato.name = "espirro";
            palco.Pecas.Imagem("espirro", PecasDasInterrupcoes.No(_jato, -92f));
            var linha = Montagem.Novo("flutuante interrupcao-atchim", _jato, true);
            _fala = Montagem.Escrito("flutuante-texto", linha, "", true);
        }

        public override void Comecar(Sexta sexta, Interrupcao qual)
        {
            _sexta = sexta;
            _podem.Clear();
            foreach (var janela in sexta.Mesa.Janelas)
                if (janela.NaTela && !janela.Maximizada && !janela.Modelo.Fixa && !janela.Modelo.AoFundo && janela.Modelo.Copias == 1 && !janela.EmChamas && janela != sexta.Mesa.JanelaNaMao) _podem.Add(janela);
            _janela = _podem.Count == 0 ? null : _podem[_sorteio.Inteiro(0, _podem.Count - 1)];
            _desenho = _janela == null ? null : _janelas.Q(_janela.Id);
            _fala.text = _falas.Tirar();
        }

        public override void Desenhar(float t, float dt)
        {
            if (_janela == null || !_janela.NaTela || _janela.Maximizada || _sexta.Mesa.JanelaNaMao == _janela)
            {
                Sumir();
                _janela = null; // arrastada, guardada ou fechada no meio: o espirro passa
                return;
            }
            var calma = Opcoes.MenosMovimento;
            var fim = Espirro * Dura;
            var folego = Animacao.Parte(t, 0f, fim);
            var p = Animacao.Parte(t, fim, Dura - fim);
            // Pequena, balança mais: senão não se vê.
            var graus = Mathf.Clamp(620f / _janela.Area.Largura, 1f, 2.4f);
            if (!calma)
            {
                var enche = p <= 0f ? 0.035f * folego * (0.75f + 0.25f * Mathf.Sin(folego * 14f)) : -0.02f * (1f - p) * Mathf.Cos(p * 22f);
                _desenho.Escalar(1f + enche, 1f + enche);
                _desenho.Girar(p <= 0f ? 0.8f * graus * folego : graus * (1f - p) * (1f - p) * -Mathf.Cos(p * 26f));
            }
            var area = _janela.Area;
            _jato.Mover(area.X + 6f, Mathf.Clamp(area.CentroY, 170f, 880f));
            var sai = calma ? p > 0f && p < 1f ? 1f : 0f : p <= 0f || p >= 1f ? 0f : Mathf.Min(1f, 7f * p) * Mathf.Min(1f, 5f * (1f - p));
            _jato.Escalar(sai, sai);
        }

        public override void Sumir()
        {
            _jato.Aparecer(false);
            if (_desenho == null) return;
            _desenho.Girar(0f);
            if (_janela == null || _janela.NaTela) _desenho.Escalar(1f, 1f); // escondida, a escala é zero
            _desenho = null;
        }
    }
}
