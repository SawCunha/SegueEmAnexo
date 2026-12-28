using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>
    /// Quem saiu da câmera e anda por cima das janelas. A pessoa é a mesma de <see cref="Ala"/>: quando ela está em <see cref="LugarDaPessoa.NaMesa"/>,
    /// a câmera não a desenha e esta camada desenha. O boneco só é montado na primeira vez que alguém sai.
    /// </summary>
    internal sealed class GenteNaMesa
    {
        // Na mesa ela fica um pouco maior do que na janela da câmera.
        private const float Escala = 0.62f;

        private sealed class Um
        {
            public VisualElement Ponto;
            public Boneco Boneco;
            public Vector2 Pes;
        }

        private readonly PecasDaAla _pecas;
        private readonly DadosDaCamera _dados;
        private readonly VisualElement _pai;
        private readonly Um[] _todos = new Um[Ala.Quantos];

        public GenteNaMesa(PecasDaAla pecas, DadosDaCamera dados, VisualElement pai)
        {
            _pecas = pecas;
            _dados = dados;
            _pai = pai;
        }

        public void Desenhar(Ala ala, SituacaoDaAla situacao, float dt)
        {
            for (var i = 0; i < _todos.Length; i++)
            {
                var pessoa = ala[(Pessoa)i];
                var naMesa = pessoa.Lugar == LugarDaPessoa.NaMesa;
                if (!naMesa && _todos[i] == null) continue;
                var um = _todos[i] ??= Montar((Pessoa)i);
                um.Boneco.Passar(pessoa, dt, Opcoes.MenosMovimento);
                if (!naMesa) continue;
                var onde = situacao.OndeNaMesa((Pessoa)i);
                um.Ponto.Mover(onde.X - um.Pes.x * Escala, onde.Y - um.Pes.y * Escala);
            }
        }

        private Um Montar(Pessoa quem)
        {
            var id = Ala.IdDe(quem);
            var pes = _pecas.Elenco[id].Posicao;
            var um = new Um { Ponto = Montagem.Novo("ponto", _pai, true), Boneco = new Boneco(id, _pecas, _dados, quem) { Onde = LugarDaPessoa.NaMesa }, Pes = new Vector2(pes[0], pes[1]) };
            um.Ponto.name = "na-mesa-" + id;
            um.Ponto.Escalar(Escala, Escala);
            um.Ponto.Add(um.Boneco.Raiz);
            um.Ponto.Add(um.Boneco.Sinais);
            return um;
        }
    }
}
