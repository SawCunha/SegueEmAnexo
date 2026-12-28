using System;
using UnityEngine;
using UnityEngine.Video;

namespace SegueEmAnexo
{
    /// <summary>
    /// Toca um vídeo numa textura, com o som em arquivo separado. O vídeo manda, e o som é acertado quando desvia.
    /// Não trava o jogo: se o vídeo falhar ou demorar demais, avisa que terminou.
    /// </summary>
    public sealed class TocadorDeVideo : IDisposable
    {
        private const float LimiteParaCarregar = 5f; // s
        // O vídeo anda a cada 33 ms e o áudio, a cada bloco de uns 20 ms: menos que isto acertaria o som à toa, com um estalo.
        private const double DesvioDoSom = 0.12; // s
        private const int MaximoDeRecomecos = 2;

        private readonly VideoPlayer _video;
        private readonly AudioSource _som;
        private readonly RenderTexture _textura;
        private bool _pediu, _acabou = true;
        private int _recomecos;
        private float _espera;

        public TocadorDeVideo(GameObject dono, int largura, int altura)
        {
            _textura = new RenderTexture(largura, altura, 0) { name = "video" };
            _som = Som.CriarFonte(dono);
            _video = dono.AddComponent<VideoPlayer>();
            _video.playOnAwake = false;
            _video.isLooping = false;
            _video.renderMode = VideoRenderMode.RenderTexture;
            _video.targetTexture = _textura;
            _video.audioOutputMode = VideoAudioOutputMode.None;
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

        /// <summary>Carrega sem tocar.</summary>
        public void Preparar(VideoClip video, AudioClip som)
        {
            Parar();
            Limpar();
            _acabou = _pediu = false;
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
            else if (_video.isPrepared) _video.Play();
        }

        public void Atualizar(float passo)
        {
            if (_acabou || !_pediu) return;
            _som.volume = Som.Ganho(Volume.Efeitos);
            if (!_video.isPlaying)
            {
                _espera += passo;
                if (_espera > LimiteParaCarregar) AoFalhar(_video, "demorou demais");
                return;
            }
            _espera = 0f;
            // Depois de uma travada, o vídeo pula para a hora certa, mas o som continuaria de onde parou.
            if (_som.isPlaying && Math.Abs(_som.time - _video.time) > DesvioDoSom && _video.time < _som.clip.length) _som.time = (float)_video.time;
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
            if (!_acabou && _pediu) video.Play();
        }

        private void AoComecar(VideoPlayer video)
        {
            if (_acabou || _som.clip == null) return;
            _som.volume = Som.Ganho(Volume.Efeitos);
            _som.Play();
        }

        // A Unity às vezes avisa o fim com só alguns décimos tocados (visto na 6000.7.1f1, logo após importar arquivos).
        private void AoChegarAoFim(VideoPlayer video)
        {
            if (_acabou) return;
            if (video.time < video.length - 0.5 && _recomecos < MaximoDeRecomecos)
            {
                _recomecos++;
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
