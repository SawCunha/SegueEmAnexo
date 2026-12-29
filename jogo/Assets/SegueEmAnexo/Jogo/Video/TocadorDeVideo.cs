using System;
using UnityEngine;
using UnityEngine.Video;

namespace SegueEmAnexo
{
    /// <summary>
    /// Toca um vídeo numa textura, com o som em arquivo separado. O vídeo anda pelo relógio do áudio, então os dois não se desencontram.
    /// Não trava o jogo: se o vídeo falhar ou demorar demais, avisa que terminou.
    /// </summary>
    public sealed class TocadorDeVideo : IDisposable
    {
        private const float LimiteParaCarregar = 5f; // s
        // Só uma proteção: medido no Linux, o desvio fica abaixo de 0,03 s, mesmo com pausa e travada. Acertar à toa dá um salto no som.
        private const double DesvioDoSom = 0.3; // s
        private const int MaximoDeRecomecos = 2;

        private readonly VideoPlayer _video;
        private readonly AudioSource _som;
        private readonly RenderTexture _textura;
        private readonly Volume _canal;
        private bool _pediu, _comecou, _pausado, _congelado, _acabou = true;
        private double _horaAntes;
        private int _recomecos;
        private float _espera;

        /// <param name="canal">De qual volume das Opções o som depende.</param>
        public TocadorDeVideo(GameObject dono, int largura, int altura, Volume canal = Volume.Efeitos)
        {
            _canal = canal;
            _textura = new RenderTexture(largura, altura, 0) { name = "video" };
            _som = Som.CriarFonte(dono);
            _video = dono.AddComponent<VideoPlayer>();
            _video.playOnAwake = false;
            _video.isLooping = false;
            _video.renderMode = VideoRenderMode.RenderTexture;
            _video.targetTexture = _textura;
            _video.audioOutputMode = VideoAudioOutputMode.None;
            _video.timeUpdateMode = VideoTimeUpdateMode.DSPTime;
            _video.prepareCompleted += AoPreparar;
            _video.started += AoComecar;
            _video.loopPointReached += AoChegarAoFim;
            _video.errorReceived += AoFalhar;
        }

        /// <summary>Verdadeiro se o vídeo foi até o fim; falso se não deu para tocar.</summary>
        public event Action<bool> Terminou;

        public Texture Textura => _textura;
        public bool Tocando => !_acabou && _video.isPlaying;
        public double Hora => _video.time;
        /// <summary>Onde o som está, ou -1 calado.</summary>
        public double HoraDoSom => _som.isPlaying ? _som.timeSamples / (double)_som.clip.frequency : -1;
        /// <summary>Quantas vezes o som precisou saltar para alcançar o vídeo. O normal é zero.</summary>
        public int Acertos { get; private set; }

        /// <summary>Carrega sem tocar.</summary>
        public void Preparar(VideoClip video, AudioClip som)
        {
            Parar();
            Limpar();
            _acabou = _pediu = _comecou = _pausado = _congelado = false;
            _horaAntes = -1;
            Acertos = 0;
            _recomecos = 0;
            _espera = 0f;
            _video.clip = video;
            _som.clip = som;
            if (video == null) AoFalhar(_video, "arquivo não encontrado");
            else _video.Prepare();
        }

        /// <summary>Toca assim que estiver carregado.</summary>
        public void Tocar()
        {
            _pediu = true;
            if (_acabou) Terminou?.Invoke(false); // falhou enquanto carregava
            else if (_video.isPrepared && !_pausado) _video.Play();
        }

        /// <summary>Para o vídeo e o som juntos, também se ele ainda estiver carregando.</summary>
        public void Pausar()
        {
            if (_acabou || _pausado) return;
            _pausado = true;
            _video.Pause();
            _som.Pause();
        }

        /// <summary>Segue de onde parou.</summary>
        public void Continuar()
        {
            if (!_pausado) return;
            _pausado = false;
            _espera = 0f;
            if (_acabou || !_pediu || !_video.isPrepared) return;
            _video.Play();
            _som.UnPause();
        }

        /// <summary>Para e segue por um motivo de fora das telas, sem desfazer uma pausa que já havia.</summary>
        public void Congelar(bool parar)
        {
            if (parar && !_pausado)
            {
                Pausar();
                _congelado = _pausado;
            }
            else if (!parar && _congelado)
            {
                _congelado = false;
                Continuar();
            }
        }

        public void Atualizar(float passo)
        {
            if (_acabou || !_pediu || _pausado) return;
            _som.volume = Som.Ganho(_canal);
            var parado = _video.time == _horaAntes; // sem áudio no computador, o relógio dele pode não andar
            _horaAntes = _video.time;
            if (!_video.isPlaying || parado)
            {
                _espera += passo;
                if (_espera > LimiteParaCarregar) AoFalhar(_video, "demorou demais");
                return;
            }
            _espera = 0f;
            if (!_som.isPlaying || Math.Abs(HoraDoSom - _video.time) <= DesvioDoSom || _video.time >= _som.clip.length) return;
            _som.time = (float)_video.time;
            Acertos++;
        }

        public void Parar(bool calar = true)
        {
            _acabou = true;
            _video.Stop();
            if (calar) _som.Stop();
        }

        public void Dispose()
        {
            _acabou = true;
            _video.prepareCompleted -= AoPreparar;
            _video.started -= AoComecar;
            _video.loopPointReached -= AoChegarAoFim;
            _video.errorReceived -= AoFalhar;
            _video.targetTexture = null;
            UnityEngine.Object.Destroy(_video);
            _textura.Release();
            UnityEngine.Object.Destroy(_textura);
            UnityEngine.Object.Destroy(_som, _som.isPlaying ? 3f : 0f); // o acorde final termina por cima do menu
        }

        private void AoPreparar(VideoPlayer video)
        {
            if (!_acabou && _pediu && !_pausado) video.Play();
        }

        private void AoComecar(VideoPlayer video)
        {
            if (_acabou || _comecou || _som.clip == null) return; // também avisa ao voltar de uma pausa
            _comecou = true;
            _som.volume = Som.Ganho(_canal);
            _som.Play();
        }

        // A Unity às vezes avisa o fim com só alguns décimos tocados (visto na 6000.7.1f1, logo após importar arquivos).
        private void AoChegarAoFim(VideoPlayer video)
        {
            if (_acabou) return;
            if (video.time < video.length - 0.5 && _recomecos < MaximoDeRecomecos)
            {
                _recomecos++;
                _comecou = false;
                _som.Stop();
                video.Stop();
                video.Prepare(); // AoPreparar toca de novo, do começo
                return;
            }
            _acabou = true;
            Terminou?.Invoke(true);
        }

        private void AoFalhar(VideoPlayer video, string erro)
        {
            if (_acabou) return;
            Debug.LogWarning("Vídeo não tocou: " + erro);
            Parar();
            if (_pediu) Terminou?.Invoke(false);
        }

        private void Limpar()
        {
            var antes = RenderTexture.active;
            RenderTexture.active = _textura;
            GL.Clear(false, true, Color.black);
            RenderTexture.active = antes;
        }
    }
}
