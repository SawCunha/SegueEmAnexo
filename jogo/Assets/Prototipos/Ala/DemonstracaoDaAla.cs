using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>
    /// Passa sozinha por todas as reações da câmera da ala. Fora do jogo.
    /// "-fotos PASTA" salva capturas e fecha; com "-folha", mostra as mesmas poses de arte/camera/folha-de-poses.png. "-medir" mede o custo com 7 pessoas e fecha.
    /// </summary>
    public sealed partial class DemonstracaoDaAla : MonoBehaviour
    {
        private static readonly PontoDaAla Impressora = new PontoDaAla(560f, 900f), Chat = new PontoDaAla(1700f, 200f);

        private DadosDaCamera _dados;
        private PecasDaAla _pecas;
        private CameraDaAla _camera, _grande;
        private VisualElement _tela, _coisa;
        private Label _titulo, _estado;
        private Ala _ala;
        private SituacaoDaAla _situacao;
        private readonly List<AcontecimentoDaAla> _fila = new List<AcontecimentoDaAla>();
        private string _pasta;
        private int _erros, _fotos, _versao, _quadros;
        private float _tempo;

        private void Awake()
        {
            Application.logMessageReceived += AoRegistrar;
            GetComponent<PanelRenderer>().RegisterUIReloadCallback(Montar);
        }

        private void AoRegistrar(string texto, string pilha, LogType tipo)
        {
            if (tipo != LogType.Log && tipo != LogType.Warning) _erros++;
        }

        private void OnDestroy()
        {
            Application.logMessageReceived -= AoRegistrar;
            GetComponent<PanelRenderer>().UnregisterUIReloadCallback(Montar);
        }

        private void Montar(PanelRenderer painel, VisualElement raiz, int versao)
        {
            if (versao == _versao) return;
            _versao = versao;
            StopAllCoroutines();
            _dados = LerDados();
            _pecas = PecasDaAla.Ler(Resources.Load<TextAsset>("Ala/pecas").text);
            _tela = raiz.Q("tela");
            _tela.Clear();
            _grande = new CameraDaAla(_dados, _pecas);
            _grande.style.width = 1220f;
            _grande.style.height = 540f;
            Por(_grande, 40f, 110f);
            _camera = new CameraDaAla(_dados, _pecas);
            Por(_camera, 1280f, 770f);
            _titulo = new Label();
            _titulo.style.fontSize = 44f;
            _titulo.style.color = new Color(1f, 0.79f, 0.16f);
            Por(_titulo, 40f, 30f);
            _estado = new Label();
            _estado.style.fontSize = 24f;
            _estado.style.color = Color.white;
            Por(_estado, 1290f, 110f);
            _coisa = new VisualElement();
            _coisa.style.width = _coisa.style.height = 36f;
            _coisa.style.backgroundColor = Color.cyan;
            Por(_coisa, -18f, -18f);

            var argumentos = Environment.GetCommandLineArgs();
            var fotos = Array.IndexOf(argumentos, "-fotos");
            if (fotos >= 0 && fotos + 1 < argumentos.Length) Directory.CreateDirectory(_pasta = argumentos[fotos + 1]);
            if (Array.IndexOf(argumentos, "-medir") >= 0) StartCoroutine(Medir());
            else if (Array.IndexOf(argumentos, "-folha") >= 0) StartCoroutine(Folha());
            else StartCoroutine(Demonstrar());
        }

        private static DadosDaCamera LerDados() => DadosDaCamera.Ler(Resources.Load<TextAsset>("Dados/camera").text);

        private void Por(VisualElement o, float x, float y)
        {
            o.style.position = Position.Absolute;
            o.style.left = x;
            o.style.top = y;
            _tela.Add(o);
        }

        /// <summary>Uma sexta nova, às 15h no Com RH, para caber todo mundo.</summary>
        private SituacaoDaAla Comecar(string titulo, Action<SituacaoDaAla> arrumar = null, DadosDaCamera dados = null)
        {
            _ala = new Ala(dados ?? _dados, new SorteioDoEnfeite(4u));
            _situacao = new SituacaoDaAla { Modo = Modo.ComRh, Hora = 15f, Janela = new PontoDaAla(1280f, 770f), OndeVoa = Impressora };
            arrumar?.Invoke(_situacao);
            _titulo.text = titulo;
            _camera.MenosMovimento = _grande.MenosMovimento = _camera.MenosClarao = _grande.MenosClarao = false;
            return _situacao;
        }

        // Anda até o tempo pedido, quadro a quadro. A partida usa passos de 1/120 s; aqui também.
        private IEnumerator Andar(float quanto, Action<float> aCadaPasso = null)
        {
            var passado = 0f;
            while (passado < quanto)
            {
                var dt = _pasta != null ? 1f / 60f : Mathf.Min(Time.unscaledDeltaTime, 0.05f);
                passado += dt;
                _tempo += dt;
                aCadaPasso?.Invoke(passado);
                for (var passos = Mathf.Max(1, Mathf.RoundToInt(dt * 120f)); passos > 0; passos--)
                {
                    _ala.Passar(1f / 120f, _situacao, _fila);
                    _fila.Clear();
                }
                _camera.Mostrar(_ala, dt);
                _grande.Mostrar(_ala, dt);
                _coisa.style.translate = new Translate(_situacao.OndeVoa.X, _situacao.OndeVoa.Y);
                // Para as fotos, a conta anda igual, mas só um quadro em cada oito vai para a tela.
                if (_pasta != null && ++_quadros % 8 != 0) continue;
                EscreverEstado();
                yield return null;
            }
            EscreverEstado();
        }

        private void EscreverEstado()
        {
            var texto = "";
            for (var i = 0; i < Ala.Quantos; i++)
            {
                var p = _ala[(Pessoa)i];
                texto += $"{p.Quem}: {p.Lugar} {p.Pose} ({p.Prioridade}) {p.Olhar.X:0.0};{p.Olhar.Y:0.0}\n";
            }
            _estado.text = texto;
        }

        private IEnumerator Foto(string nome)
        {
            if (_pasta == null) yield break;
            yield return new WaitForEndOfFrame();
            var imagem = ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(Path.Combine(_pasta, $"{_fotos++:00}-{nome}.png"), imagem.EncodeToPNG());
            Destroy(imagem);
        }

        private void Aconteceu(MotivoDaAla motivo, PontoDaAla onde = default) => _fila.Add(new AcontecimentoDaAla(motivo, onde));

        private void Fechar()
        {
            Debug.Log($"ALA terminou em {SystemInfo.graphicsDeviceType}, {SystemInfo.graphicsDeviceName}: {_fotos} fotos, {_erros} erros");
            Application.Quit(_erros == 0 ? 0 : 1);
        }

        private IEnumerator Demonstrar()
        {
            do
            {
                foreach (var cena in Cenas()) yield return cena;
            } while (_pasta == null);
            Fechar();
        }
    }
}
