using System.Collections.Generic;
using UnityEngine;

namespace SegueEmAnexo
{
    /// <summary>O que o sistema comenta quando a pessoa minimiza, maximiza ou fecha uma janela. O gesto já aconteceu: a fala só acompanha, de vez em quando.</summary>
    internal sealed class GestosDasJanelas
    {
        private readonly DadosDosBotoes _dados;
        private readonly BalaoDoBotao _balao;
        private readonly SonsDaInterface _sons;
        private readonly Dictionary<GestoDeJanela, int> _vezes = new Dictionary<GestoDeJanela, int>();

        public GestosDasJanelas(DadosDosBotoes dados, BalaoDoBotao balao, SonsDaInterface sons)
        {
            _dados = dados;
            _balao = balao;
            _sons = sons;
        }

        public void Reagir(IReadOnlyList<Acontecimento> acontecimentos)
        {
            for (var i = 0; i < acontecimentos.Count; i++)
            {
                var a = acontecimentos[i];
                if (a.Tipo != Aconteceu.JanelaMudou) continue;
                var gesto = (GestoDeJanela)(int)a.Valor;
                if (gesto == GestoDeJanela.Fechou || gesto == GestoDeJanela.Minimizou) _sons.Voltar();
                else _sons.Clicar();
                Comentar(gesto, new Vector2(a.X, a.Y));
            }
        }

        private void Comentar(GestoDeJanela gesto, Vector2 onde)
        {
            if (!_dados.Gestos.TryGetValue(gesto, out var falas)) return;
            _vezes.TryGetValue(gesto, out var vez);
            _vezes[gesto] = vez + 1;
            // Quem tenta fechar o e-mail recebe sempre uma resposta: é ela que diz que não fecha.
            var aCada = gesto == GestoDeJanela.NaoFechou ? 1 : _dados.GestosACada;
            if (vez % aCada == 0) _balao.Dizer(falas[vez / aCada % falas.Count], new Rect(onde.x - 20f, onde.y - 20f, 40f, 40f));
        }
    }
}
