using System;
using UnityEngine;

namespace SegueEmAnexo
{
    /// <summary>Toca o que <see cref="EscolhaDeSons"/> decide. Um por jogo: as fontes são criadas uma vez e servem a todas as sextas.</summary>
    public sealed class SomDaPartida
    {
        private const int Vozes = 10;
        private const double Folga = 0.1; // s, para as três camadas da música estarem prontas na mesma hora

        private readonly BancoDeSons _banco;
        private readonly AudioSource[] _vozes = new AudioSource[Vozes];
        private readonly AudioSource[] _lacos = new AudioSource[EscolhaDeSons.Lacos];
        private readonly ModeloDeSom[] _modelos = new ModeloDeSom[EscolhaDeSons.Lacos];
        private EscolhaDeSons _escolha;
        private Sexta _acabou; // null enquanto anda
        private bool _saindo;
        private int _voz;

        public SomDaPartida(GameObject dono, BancoDeSons banco)
        {
            _banco = banco;
            for (var i = 0; i < Vozes; i++) _vozes[i] = Som.CriarFonte(dono);
            for (var i = 0; i < _lacos.Length; i++)
            {
                _modelos[i] = banco.Catalogo.De(EscolhaDeSons.NomeDo((Laco)i));
                _lacos[i] = Som.CriarFonte(dono);
                _lacos[i].loop = true;
            }
        }

        public AudioSource Fonte(Laco laco) => _lacos[(int)laco];
        /// <summary>Quantos sons já começaram, para os testes.</summary>
        public int Tocados { get; private set; }

        public void Comecar(ulong semente)
        {
            Calar();
            _banco.LerTudo();
            _saindo = false;
            _acabou = null;
            _escolha = new EscolhaDeSons(_banco.Catalogo, _banco.Mixagem, semente, _banco.Interrupcoes);
            for (var i = 0; i < _lacos.Length; i++)
            {
                _lacos[i].clip = _banco.Clipe(_modelos[i].Arquivos[0]);
                _lacos[i].volume = 0f;
            }
            // As camadas têm o mesmo tamanho: começando na mesma amostra, nunca se desencontram. Depois, só o volume muda.
            var hora = AudioSettings.dspTime + Folga;
            for (var laco = Laco.Expediente; laco <= Laco.Pane; laco++) Fonte(laco).PlayScheduled(hora);
        }

        /// <summary>Uma vez depois de cada <see cref="Sexta.Passar"/>, até a que acabou, inclusive.</summary>
        public void Atualizar(Sexta sexta, float passo)
        {
            if (_escolha == null || _saindo || _acabou != null) return;
            Escolher(sexta, passo);
            if (sexta.Acabou) _acabou = sexta;
        }

        private void Escolher(Sexta sexta, float passo)
        {
            _escolha.Passar(sexta, passo);
            var pedidos = _escolha.Pedidos;
            for (var i = 0; i < pedidos.Count; i++) Tocar(pedidos[i]);
            Acertar();
        }

        /// <summary>A partida foi largada. O resto da saída anda com <see cref="Sair"/>.</summary>
        public void Encerrar() => _saindo = _escolha != null;

        /// <summary>Uma vez por quadro, com ou sem partida: os laços da que acabou saem aos poucos.</summary>
        public void Sair(float passo)
        {
            if (!_saindo && _acabou == null) return;
            if (_saindo)
            {
                _escolha.Encerrar(passo);
                Acertar();
            }
            else Escolher(_acabou, passo);
            if (!_escolha.Calada) return;
            _escolha = null;
            _saindo = false;
            _acabou = null;
            Calar();
        }

        private void Tocar(in PedidoDeSom pedido)
        {
            var clipe = _banco.Clipe(pedido.Arquivo);
            if (clipe == null) return;
            // Uma voz livre; se não houver, a mais antiga.
            for (var i = 0; i < Vozes && _vozes[_voz].isPlaying; i++) _voz = (_voz + 1) % Vozes;
            var fonte = _vozes[_voz];
            _voz = (_voz + 1) % Vozes;
            fonte.clip = clipe;
            fonte.pitch = pedido.Tom;
            fonte.volume = pedido.Som.Volume * Som.Ganho(Volume.Efeitos);
            fonte.Play();
            Tocados++;
        }

        private void Acertar()
        {
            float efeitos = Som.Ganho(Volume.Efeitos), musica = Som.Ganho(Volume.Musica);
            for (var i = 0; i < _lacos.Length; i++)
            {
                var laco = (Laco)i;
                var nivel = _escolha.Nivel(laco);
                var fonte = _lacos[i];
                fonte.volume = nivel * _modelos[i].Volume * (_modelos[i].EhMusica ? musica : efeitos);
                if (laco <= Laco.Pane) continue; // as camadas tocam sempre juntas, mesmo mudas
                if (nivel > 0f && !fonte.isPlaying && !AudioListener.pause) fonte.Play();
                else if (nivel == 0f && fonte.isPlaying) fonte.Stop();
            }
            Fonte(Laco.Ventoinha).pitch = _escolha.TomDaVentoinha;
        }

        private void Calar()
        {
            foreach (var fonte in _lacos) fonte.Stop();
        }
    }
}
