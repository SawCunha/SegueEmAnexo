using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>Um ícone e a vaga dele. A vaga e o nome ficam parados; o desenho segue a mão ou o voo.</summary>
    internal sealed class IconeNaMesa
    {
        private const float NaMao = 1.12f, GirosNoRicochete = 900f, InclinacaoMaxima = 28f;

        private enum Cara { Normal, Mao, Esperando }

        private readonly VisualElement _raiz, _vaga, _foco, _imagem, _riscos;
        private readonly Label _nome;
        private readonly StyleBackground[] _caras;
        private Icone _icone;
        private Cara _cara;
        private bool _fora, _pisca, _riscado, _primeiro = true;
        private float _giro, _pulso, _escala = 1f;

        public IconeNaMesa(PecasDaMesa pecas, VisualElement vagas, VisualElement icones, ModeloDeIcone modelo)
        {
            Id = modelo.Id;
            Distrai = modelo.Uso != null;
            var casa = Montagem.Novo("ponto", vagas);
            casa.Mover(modelo.Casa[0], modelo.Casa[1]);
            _vaga = Montagem.Novo("vaga", casa);
            _vaga.Aparecer(false);
            _foco = Montagem.Novo("alvo-foco icone-foco", casa);
            _foco.Aparecer(false);
            _nome = Montagem.Escrito("etiqueta", Montagem.Novo("etiqueta-lugar", casa), Textos.De("mesa.icone." + modelo.Id));

            _raiz = Montagem.Novo("ponto", icones, true);
            _raiz.name = "icone-" + modelo.Id;
            _riscos = Montagem.Novo("ponto", _raiz, true);
            Montagem.Novo("riscos", _riscos);
            _riscos.Aparecer(false);
            _caras = new[] { pecas.Fundo(modelo.Id + "_normal"), pecas.Fundo(modelo.Id + "_mao"), pecas.Fundo(modelo.Id + "_indisponivel") };
            _imagem = pecas.Imagem(modelo.Id + "_normal", _raiz, true);
        }

        public string Id { get; }
        /// <summary>O uso dele tem intervalo, como o do jogo ao vivo.</summary>
        public bool Distrai { get; }
        /// <summary>O centro do desenho, no palco.</summary>
        public Vector2 Onde { get; private set; }

        public void Ligar(Icone icone)
        {
            _icone = icone;
            _primeiro = true;
        }

        /// <param name="ponteiro">Onde a mão está agora: o ícone na mão não espera o próximo passo.</param>
        /// <param name="fracao">Quanto do próximo passo já andou.</param>
        /// <param name="esperando">Não dá para usar agora; arremessar dá.</param>
        public void Desenhar(Mesa mesa, Vector2 ponteiro, float fracao, bool pisca, bool esperando, float dt)
        {
            var naMao = _icone.Estado == EstadoDoIcone.NaMao;
            var voando = _icone.Estado == EstadoDoIcone.Voando;
            var solto = voando || _icone.Estado == EstadoDoIcone.Ricochete;
            var fora = _icone.Estado != EstadoDoIcone.EmCasa;
            var onde = naMao
                ? ponteiro + new Vector2(_icone.X - mesa.PonteiroX, _icone.Y - mesa.PonteiroY)
                : new Vector2(Mathf.Lerp(_icone.XAntes, _icone.X, fracao), Mathf.Lerp(_icone.YAntes, _icone.Y, fracao));
            if (onde != Onde || _primeiro) _raiz.Mover(onde.x, onde.y);
            Onde = onde;
            _primeiro = false;

            if (fora != _fora)
            {
                _vaga.Aparecer(_fora = fora);
                if (fora) _raiz.BringToFront();
            }
            var cara = naMao || solto ? Cara.Mao : esperando ? Cara.Esperando : Cara.Normal;
            if (cara != _cara) _imagem.style.backgroundImage = _caras[(int)(_cara = cara)];
            var arremessa = naMao && mesa.Mira.Arremessa;
            Riscar(arremessa || voando, naMao ? new Vector2(mesa.Mira.VelocidadeX, mesa.Mira.VelocidadeY) : new Vector2(_icone.VelocidadeX, _icone.VelocidadeY));
            Girar(arremessa, mesa.Mira.VelocidadeX, dt);
            Piscar(pisca, naMao || solto, dt);
        }

        private void Riscar(bool sim, Vector2 velocidade)
        {
            if (sim) _riscos.Girar(Mathf.Atan2(velocidade.y, velocidade.x) * Mathf.Rad2Deg);
            if (sim != _riscado) _riscos.Aparecer(_riscado = sim);
        }

        private void Girar(bool arremessa, float velocidadeX, float dt)
        {
            var giro = 0f;
            if (!Opcoes.MenosMovimento)
            {
                if (_icone.Estado == EstadoDoIcone.Voando) giro = _giro + new Vector2(_icone.VelocidadeX, _icone.VelocidadeY).magnitude * 0.4f * dt * (_icone.VelocidadeX < 0f ? -1f : 1f);
                else if (_icone.Estado == EstadoDoIcone.Ricochete) giro = _giro + GirosNoRicochete * dt;
                else if (arremessa) giro = Mathf.Clamp(velocidadeX * 0.012f, -InclinacaoMaxima, InclinacaoMaxima);
            }
            if (giro != _giro) _imagem.Girar(_giro = giro);
        }

        // Nada pisca de verdade: o ícone respira, e o nome fica amarelo. Com "Menos movimento", só o amarelo e os cantos.
        private void Piscar(bool pisca, bool naMao, float dt)
        {
            if (pisca != _pisca)
            {
                _pisca = pisca;
                _pulso = 0f;
                _foco.Aparecer(pisca);
                _nome.EnableInClassList("etiqueta--escolhida", pisca);
            }
            _pulso += dt;
            var escala = naMao ? NaMao : pisca && !Opcoes.MenosMovimento ? 1f + 0.09f * Mathf.Sin(_pulso * 6f) : 1f;
            if (escala != _escala) _imagem.Escalar(_escala = escala, escala);
        }
    }
}
