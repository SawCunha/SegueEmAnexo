using System.Globalization;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>Uma propaganda ou um pedido de folga: frase, texto e o selo do que resolve. O X da propaganda é só o desenho: quem sabe do clique é o núcleo.</summary>
    internal sealed class AvisoDoCaos : JanelaNaMesa
    {
        /// <param name="frase">Null: só o texto.</param>
        public AvisoDoCaos(PecasDaMesa pecas, VisualElement pai, ModeloDeJanela modelo, DadosDoCaos caos, string titulo, string frase, string texto, int fase)
            : base(pecas, pai, modelo, "caos", titulo, fase)
        {
            Montagem.Novo("triangulo", Raiz);
            var miolo = Montagem.Novo("aviso-miolo", Corpo);
            miolo.style.top = modelo.Titulo;
            if (frase != null) Montagem.Escrito("miolo-frase", miolo, frase);
            Montagem.Escrito("miolo-texto", miolo, texto);
            Montagem.Selo(pecas, miolo, caos);
            if (modelo.Botao == null) return;
            var x = Montagem.Novo("propaganda-x", Corpo);
            x.pickingMode = PickingMode.Position;
            x.style.left = modelo.Botao[0];
            x.style.top = modelo.Botao[1] - 4f;
        }
    }

    /// <summary>O player do áudio de três horas. As barras do som só sobem e descem.</summary>
    internal sealed class PlayerDoAudio : JanelaNaMesa
    {
        private readonly VisualElement[] _barras = new VisualElement[9];
        private float _relogio;

        public PlayerDoAudio(PecasDaMesa pecas, VisualElement pai, ModeloDeJanela modelo, DadosDoCaos caos, TabelaDeTextos textos, int fase)
            : base(pecas, pai, modelo, "caos", textos.De($"caos.{caos.Id}.titulo"), fase)
        {
            Montagem.Novo("triangulo", Raiz);
            var miolo = Montagem.Novo("aviso-miolo", Corpo);
            miolo.style.top = modelo.Titulo;
            Montagem.Escrito("miolo-texto", miolo, textos.De($"caos.{caos.Id}.texto"));
            var linha = Montagem.Novo("player-linha", miolo);
            Montagem.Selo(pecas, linha, caos); // primeiro: a peça do final 3 nasce por perto, à direita
            var som = Montagem.Novo("player-som", linha);
            for (var i = 0; i < _barras.Length; i++)
            {
                _barras[i] = Montagem.Novo("player-barra", som, true);
                _barras[i].Escalar(1f, 0.35f + 0.6f * Mathf.Abs(Mathf.Sin(i * 1.7f)));
            }
        }

        public override void Desenhar(int quadroDoFogo, bool marcada, float dt)
        {
            base.Desenhar(quadroDoFogo, marcada, dt);
            if (!Janela.Aberta || Opcoes.MenosMovimento) return;
            _relogio += dt;
            for (var i = 0; i < _barras.Length; i++) _barras[i].Escalar(1f, 0.2f + 0.8f * Mathf.Abs(Mathf.Sin(_relogio * (3f + i % 3) + i * 1.7f)));
        }
    }

    /// <summary>O boleto que cresce. O valor muda em degraus, e não a cada quadro: dá para ler cada um.</summary>
    internal sealed class Boleto : JanelaNaMesa
    {
        private const int Degraus = 12;
        private const float Parcela = 39.9f, Maior = 3.6f;

        private readonly Label _valor;
        private readonly string[] _valores = new string[Degraus + 1];
        private Caos _caos;
        private int _degrau = -1;
        private float _escala = 1f;

        public Boleto(PecasDaMesa pecas, VisualElement pai, ModeloDeJanela modelo, DadosDoCaos caos, TabelaDeTextos textos, int fase)
            : base(pecas, pai, modelo, "caos", textos.De($"caos.{caos.Id}.1.titulo"), fase)
        {
            var brasil = new NumberFormatInfo { NumberDecimalSeparator = ",", NumberGroupSeparator = "." };
            for (var i = 0; i <= Degraus; i++) _valores[i] = textos.De($"caos.{caos.Id}.valor").Replace("{0}", (Parcela * (1 << i)).ToString("N2", brasil));
            Montagem.Novo("triangulo", Raiz);
            var miolo = Montagem.Novo("aviso-miolo boleto-miolo", Corpo);
            miolo.style.top = modelo.Titulo;
            _valor = Montagem.Escrito("boleto-valor", miolo, _valores[0], true);
            Montagem.Escrito("miolo-texto", miolo, textos.De($"caos.{caos.Id}.frase"));
            Montagem.Selo(pecas, miolo, caos);
        }

        public void Comecar(Caos caos)
        {
            _caos = caos;
            _degrau = -1;
        }

        public override void Desenhar(int quadroDoFogo, bool marcada, float dt)
        {
            base.Desenhar(quadroDoFogo, marcada, dt);
            if (!Janela.Aberta) return;
            var degrau = (int)(_caos.Andamento * Degraus);
            if (degrau != _degrau) _valor.text = _valores[_degrau = degrau];
            var escala = 1f + (Maior - 1f) * degrau / Degraus;
            if (escala != _escala) _valor.Escalar(_escala = escala, escala);
        }
    }
}
