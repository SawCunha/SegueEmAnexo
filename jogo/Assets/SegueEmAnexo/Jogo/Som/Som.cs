using System;
using UnityEngine;

namespace SegueEmAnexo
{
    /// <summary>Os sons fora da partida. Os volumes seguem as opções na hora.</summary>
    public sealed class Som : IDisposable
    {
        private readonly AudioSource _efeitos, _amostra, _fundo;
        private readonly AudioClip _plim, _ventilador;
        private float _forcaDoFundo, _alvoDoFundo;

        public Som(GameObject dono)
        {
            _efeitos = CriarFonte(dono);
            _amostra = CriarFonte(dono);
            _fundo = CriarFonte(dono);
            _fundo.loop = true;
            _plim = Resources.Load<AudioClip>("Sons/plim");
            _ventilador = Resources.Load<AudioClip>("Sons/ventilador");
            Opcoes.Mudaram += Acertar;
            Acertar();
        }

        public static AudioSource CriarFonte(GameObject dono)
        {
            var fonte = dono.AddComponent<AudioSource>();
            fonte.playOnAwake = false;
            fonte.spatialBlend = 0f;
            return fonte;
        }

        public static float Ganho(Volume canal) => Opcoes.Ganho(Volume.Geral) * (canal == Volume.Geral ? 1f : Opcoes.Ganho(canal));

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
            if (_forcaDoFundo == _alvoDoFundo) return;
            _forcaDoFundo = Mathf.MoveTowards(_forcaDoFundo, _alvoDoFundo, passo * 4f);
            _fundo.volume = Ganho(Volume.Efeitos) * _forcaDoFundo;
            if (_forcaDoFundo == 0f) _fundo.Stop();
        }

        public void Dispose() => Opcoes.Mudaram -= Acertar;

        private void Acertar()
        {
            _efeitos.volume = Ganho(Volume.Efeitos);
            _fundo.volume = Ganho(Volume.Efeitos) * _forcaDoFundo;
        }
    }
}
