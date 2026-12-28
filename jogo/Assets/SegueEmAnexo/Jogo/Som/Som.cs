using System;
using System.Collections.Generic;
using UnityEngine;

namespace SegueEmAnexo
{
    /// <summary>O som do jogo: os avisos e a interface ficam aqui; a música e a partida têm classe própria. Os volumes seguem as opções na hora.</summary>
    public sealed class Som : IDisposable
    {
        private readonly AudioSource _efeitos, _amostra, _fundo, _interface;
        private readonly AudioClip _plim, _ventilador;
        private readonly Dictionary<string, int> _ultimas = new Dictionary<string, int>();
        private float _forcaDoFundo, _alvoDoFundo;

        public Som(GameObject dono)
        {
            _efeitos = CriarFonte(dono);
            _amostra = CriarFonte(dono);
            _fundo = CriarFonte(dono);
            _fundo.loop = true;
            _interface = CriarFonte(dono);
            // A pausa cala a partida, mas não os botões dela.
            _amostra.ignoreListenerPause = _interface.ignoreListenerPause = true;
            Banco = new BancoDeSons();
            Musica = new Musica(dono, Banco);
            Partida = new SomDaPartida(dono, Banco);
            _plim = Resources.Load<AudioClip>("Sons/plim");
            _ventilador = Resources.Load<AudioClip>("Sons/ventilador");
            Opcoes.Mudaram += Acertar;
            Acertar();
        }

        public BancoDeSons Banco { get; }
        public Musica Musica { get; }
        public SomDaPartida Partida { get; }

        public static AudioSource CriarFonte(GameObject dono)
        {
            var fonte = dono.AddComponent<AudioSource>();
            fonte.playOnAwake = false;
            fonte.spatialBlend = 0f;
            return fonte;
        }

        public static float Ganho(Volume canal) => Opcoes.Ganho(Volume.Geral) * (canal == Volume.Geral ? 1f : Opcoes.Ganho(canal));

        /// <summary>Um efeito de sons.json, fora da partida: botão, conquista, moldura.</summary>
        public void Tocar(string nome)
        {
            var som = Banco.Catalogo.De(nome);
            if (som == null) return;
            _ultimas.TryGetValue(nome, out var qual);
            _ultimas[nome] = qual = (qual + 1) % som.Arquivos.Count; // em rodízio, nunca repete o último
            var clipe = Banco.Clipe(som.Arquivos[qual]);
            if (clipe != null) _interface.PlayOneShot(clipe, som.Volume);
        }

        public static string DaConquista(Raridade raridade) => raridade switch
        {
            Raridade.Comum => "conquista_comum", Raridade.Incomum => "conquista_incomum", Raridade.Rara => "conquista_rara", _ => "conquista_muito_rara"
        };

        /// <summary>Uma só, a da mais rara: várias juntas viram barulho.</summary>
        public void Conquista(Progresso save, IReadOnlyList<string> ids)
        {
            var melhor = Raridade.Comum;
            foreach (var conquista in save.Conquistas())
                foreach (var id in ids)
                    if (conquista.Id == id && conquista.Raridade > melhor) melhor = conquista.Raridade;
            Tocar(DaConquista(melhor));
        }

        /// <summary>Um e-mail chegando.</summary>
        public void Plim() => _efeitos.PlayOneShot(_plim);

        public void CalarEfeitos() => _efeitos.Stop();

        /// <summary>O mesmo "plim", no volume que a pessoa acabou de escolher.</summary>
        public void Amostra(Volume canal)
        {
            _amostra.Stop();
            _amostra.volume = Ganho(canal);
            _amostra.PlayOneShot(_plim);
        }

        /// <summary>O ventilador do computador, na tela azul.</summary>
        public void Ventilador(bool ligado)
        {
            _alvoDoFundo = ligado ? 1f : 0f;
            if (!ligado || _fundo.isPlaying) return;
            _fundo.clip = _ventilador;
            _fundo.Play();
        }

        public void Atualizar(float passo)
        {
            Musica.Atualizar(passo);
            Partida.Sair(passo);
            if (_forcaDoFundo == _alvoDoFundo) return;
            _forcaDoFundo = Mathf.MoveTowards(_forcaDoFundo, _alvoDoFundo, passo * 4f);
            _fundo.volume = Ganho(Volume.Efeitos) * _forcaDoFundo;
            if (_forcaDoFundo == 0f) _fundo.Stop();
        }

        public void Dispose() => Opcoes.Mudaram -= Acertar;

        private void Acertar()
        {
            _efeitos.volume = _interface.volume = Ganho(Volume.Efeitos);
            _fundo.volume = Ganho(Volume.Efeitos) * _forcaDoFundo;
        }
    }
}
