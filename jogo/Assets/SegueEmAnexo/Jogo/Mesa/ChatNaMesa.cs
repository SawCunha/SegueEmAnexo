using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>
    /// A janela do chat. O miolo não muda de tamanho nem quando ela cresce: o que a briga ganha de espaço se enche de figurinhas, e o texto não
    /// se refaz enquanto alguém lê. Uma faixa embaixo do título diz quando a ala briga ou está offline.
    /// </summary>
    internal sealed class ChatNaMesa : JanelaNaMesa
    {
        private const int NaEsquerda = 34, Embaixo = 40;

        private readonly VisualElement _brigando, _offline;
        private readonly Figurinhas _figurinhas;
        private readonly float[] _aparecem; // em que tamanho da briga cada figurinha já cabe
        private Caos _briga;
        private Sexta _sexta;
        private int _faixa = -1;

        /// <param name="briga">O caos que a faz crescer, ou null.</param>
        public ChatNaMesa(PecasDaMesa pecas, VisualElement pai, ModeloDeJanela modelo, DadosDoCaos briga, TabelaDeTextos textos, int fase)
            : base(pecas, pai, modelo, "chat", Textos.De("mesa.alvo.chat"), fase)
        {
            foreach (var enfeite in new[] { "minimizar", "maximizar", "fechar" }) Montagem.Novo("chat-enfeite chat-enfeite--" + enfeite, Corpo);
            if (briga != null)
            {
                var fundo = Montagem.Novo("chat-fundo", Corpo);
                var lugares = Espalhar(briga, modelo, out _aparecem);
                fundo.Add(_figurinhas = new Figurinhas(pecas, "figurinhas", "figurinha_", 6, lugares));
                _figurinhas.AddToClassList("chat-figurinhas"); // presas ao canto de cima, à direita, que quase não anda
                _figurinhas.style.width = briga.Espaco[2];
                _figurinhas.style.height = briga.Espaco[3];
                _brigando = Montagem.Novo("chat-faixa chat-faixa--briga", Corpo);
                var dentro = Montagem.Novo("chat-faixa-dentro", _brigando);
                Montagem.Novo("triangulo", dentro);
                Montagem.Escrito("placa-titulo", dentro, textos.De($"caos.{briga.Id}.titulo"));
                Montagem.Selo(pecas, dentro, briga);
            }
            _offline = Montagem.Novo("chat-faixa chat-faixa--offline", Corpo);
            Montagem.Escrito("placa-titulo", _offline, Textos.De("mesa.chat.offline"));
            // O que vai dentro é do Acompanhamento.
            Montagem.Novo("chat-conteudo", Corpo).name = "chat-conteudo";
            Montagem.Escrito("chat-anuncio", Corpo, Textos.De("mesa.chat.anuncio"));
            MostrarFaixa(0);
        }

        // Uma coluna à esquerda da conversa e uma faixa embaixo dela, na ordem em que a janela chega lá.
        private static Vector2[] Espalhar(DadosDoCaos briga, ModeloDeJanela modelo, out float[] aparecem)
        {
            const float meiaLargura = 122f, meiaAltura = 62f;
            float largura = briga.Espaco[2], altura = briga.Espaco[3], esquerda = largura - modelo.Largura, embaixo = altura - modelo.Altura;
            var sorteio = new SorteioDoEnfeite(307);
            var todas = new List<(float quando, Vector2 onde)>();
            for (var i = 0; i < NaEsquerda + Embaixo; i++)
            {
                var onde = i < NaEsquerda
                    ? new Vector2(sorteio.Entre(90f, esquerda - meiaLargura), sorteio.Entre(40f, altura - 150f))
                    : new Vector2(sorteio.Entre(esquerda, largura - meiaLargura), sorteio.Entre(modelo.Altura - 20f, altura - 150f));
                todas.Add((Mathf.Clamp01(Mathf.Max((esquerda + meiaLargura - onde.x) / esquerda, (onde.y + meiaAltura + 100f - modelo.Altura) / embaixo)), onde));
            }
            todas.Sort((a, b) => a.quando.CompareTo(b.quando));
            aparecem = todas.ConvertAll(t => t.quando * 0.97f).ToArray();
            return todas.ConvertAll(t => t.onde).ToArray();
        }

        public void Comecar(Sexta sexta, Caos briga)
        {
            _sexta = sexta;
            _briga = briga;
            _figurinhas?.Limpar();
        }

        public override void Desenhar(int quadroDoFogo, bool marcada, float dt)
        {
            base.Desenhar(quadroDoFogo, marcada, dt);
            var brigando = _briga != null && _briga.Aberto;
            MostrarFaixa(brigando ? 2 : _sexta.AlaOffline ? 1 : 0);
            if (_briga == null) return;
            var quantas = 0;
            while (quantas < _aparecem.Length && _aparecem[quantas] <= _briga.Andamento) quantas++;
            _figurinhas.Mostrar(brigando ? quantas : 0, brigando, dt);
        }

        private void MostrarFaixa(int qual)
        {
            if (qual == _faixa) return;
            _faixa = qual;
            _brigando?.Mostrar(qual == 2);
            _offline.Mostrar(qual == 1);
            Raiz.EnableInClassList("chat--com-faixa", qual > 0);
        }
    }
}
