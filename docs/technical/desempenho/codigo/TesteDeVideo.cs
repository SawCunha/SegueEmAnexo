using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Video;

namespace Desempenho
{
    /// <summary>
    /// O vídeo das 18h numa janela sobre a cena, com o som em outro arquivo. Anota a cada quadro onde os dois estão.
    /// Modos: "acerto" (som vai para a hora do vídeo quando desvia mais de 0,12 s), "dsp" (VideoTimeUpdateMode.DSPTime, sem acerto) e "solto" (nada).
    /// </summary>
    public sealed class TesteDeVideo : MonoBehaviour
    {
        private const double DesvioDoSom = 0.12;
        private const float HoraDaPausa = 12f, TempoDaPausa = 3f, HoraDaTravada = 22f;

        private Rodada _rodada;
        private VideoPlayer _video;
        private AudioSource _som;
        private bool _acertar, _acabou;
        private int _acertos;
        private long _mostrado = -1;
        private readonly StringBuilder _linhas = new("t,fase,video_s,quadro_mostrado_s,som_s,dsp_s,acertos\n", 4 << 20);
        private float _inicio = -1f;
        private string _fase = "antes";

        public void Comecar(Rodada rodada)
        {
            _rodada = rodada;
            var modo = Argumentos.De("modo", "acerto");
            _acertar = modo == "acerto";
            var textura = new RenderTexture(1280, 720, 0);
            _som = gameObject.AddComponent<AudioSource>();
            _som.playOnAwake = false;
            _som.clip = rodada.Pecas.somDoVideo;
            _som.clip.LoadAudioData();
            _video = gameObject.AddComponent<VideoPlayer>();
            _video.playOnAwake = false;
            _video.renderMode = VideoRenderMode.RenderTexture;
            _video.targetTexture = textura;
            _video.audioOutputMode = VideoAudioOutputMode.None;
            if (modo == "dsp") _video.timeUpdateMode = VideoTimeUpdateMode.DSPTime;
            _video.sendFrameReadyEvents = true;
            _video.frameReady += (_, quadro) => _mostrado = quadro;
            _video.started += _ => { if (_inicio >= 0f) return; _som.Play(); _inicio = Time.unscaledTime; _fase = "inicio"; };
            _video.loopPointReached += _ => _acabou = true;
            _video.errorReceived += (_, erro) => { Debug.LogError(erro); _acabou = true; };
            _video.clip = rodada.Pecas.video;
            rodada.Cena.JanelaDoVideo.style.backgroundImage = Background.FromRenderTexture(textura);
            StartCoroutine(Tocar());
        }

        private IEnumerator Tocar()
        {
            _rodada.Medindo(false);
            _video.Prepare();
            yield return new WaitForSecondsRealtime(4f);
            while (!_video.isPrepared) yield return null;
            _rodada.Medindo(true);
            _video.Play();
            while (_inicio < 0f) yield return null;
            while (Time.unscaledTime - _inicio < HoraDaPausa) yield return null;
            _fase = "pausa";
            _video.Pause();
            AudioListener.pause = true;
            yield return new WaitForSecondsRealtime(TempoDaPausa);
            AudioListener.pause = false;
            _video.Play();
            _fase = "retomada";
            while (Time.unscaledTime - _inicio < HoraDaTravada) yield return null;
            if (Argumentos.Ligado("travada", true))
            {
                System.Threading.Thread.Sleep(400);
                _fase = "travada";
            }
            yield return _rodada.Fotografar("-video");
            while (!_acabou && Time.unscaledTime - _inicio < 45f) yield return null;
            _rodada.Medindo(false);
            _rodada.GravarMedidas();
            File.WriteAllText(Argumentos.De("saida", "saida.csv") + ".desvio.csv", _linhas.ToString());
            Debug.Log("FIM DA RODADA");
            Application.Quit();
        }

        // Depois do Update do VideoPlayer, para ler o quadro que vai à tela agora.
        private void LateUpdate()
        {
            if (_inicio < 0f || _acabou) return;
            var som = _som.timeSamples / (double)_som.clip.frequency;
            if (_acertar && _som.isPlaying && _video.isPlaying && Math.Abs(som - _video.time) > DesvioDoSom && _video.time < _som.clip.length)
            {
                _som.time = (float)_video.time;
                _acertos++;
            }
            _linhas.Append((Time.unscaledTime - _inicio).ToString("F4", CultureInfo.InvariantCulture)).Append(',').Append(_fase).Append(',')
                .Append(_video.time.ToString("F4", CultureInfo.InvariantCulture)).Append(',').Append((_mostrado / _video.frameRate).ToString("F4", CultureInfo.InvariantCulture)).Append(',')
                .Append(som.ToString("F4", CultureInfo.InvariantCulture)).Append(',').Append(AudioSettings.dspTime.ToString("F4", CultureInfo.InvariantCulture)).Append(',').Append(_acertos).Append('\n');
        }
    }
}
