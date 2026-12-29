using System.Collections;
using System.Linq;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UIElements;

namespace Desempenho
{
    /// <summary>Uma execução é uma rodada: monta a cena pedida, esquenta, mede, fotografa e fecha.</summary>
    [RequireComponent(typeof(PanelRenderer), typeof(Pecas))]
    public sealed class Rodada : MonoBehaviour
    {
        private static readonly ProfilerMarker Marca = new(ProfilerCategory.Scripts, "Desempenho.Cena");

        private Mouse _mouse;
        private int _versao, _eventos;
        private float _agora;
        private bool _medindo;
        private RenderTexture _alvo;
        private Medidor _medidor;

        public Cena Cena { get; private set; }
        public VisualElement Tela { get; private set; }
        public Pecas Pecas { get; private set; }

        private void Awake()
        {
            QualitySettings.vSyncCount = 0;
            var limite = (int)Argumentos.Numero("limite", 0f);
            Application.targetFrameRate = limite > 0 ? limite : -1;
            Application.runInBackground = true;
            Pecas = GetComponent<Pecas>();
            Pecas.Recortar();
            // Ponteiro de mentira, dentro do jogo: o do computador não é lido nem mexido.
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            foreach (var d in InputSystem.devices.ToArray()) InputSystem.DisableDevice(d);
            _mouse = InputSystem.AddDevice<Mouse>("MouseDoTeste");
            PintarEmTextura();
            GetComponent<PanelRenderer>().RegisterUIReloadCallback(AoCriarInterface);
            Debug.Log($"PLACA {SystemInfo.graphicsDeviceName} | {SystemInfo.graphicsDeviceType} | {SystemInfo.graphicsDeviceVersion} | CPU {SystemInfo.processorType} | tela {Screen.width}x{Screen.height}");
        }

        /// <summary>A interface vai para uma textura de 1920x1080, e a janela pode ser pequena. Numa tela virtual, copiar a janela inteira
        /// para o X custa mais do que o jogo; assim a placa faz o mesmo desenho, e a cópia quase some.</summary>
        private void PintarEmTextura()
        {
            if (!Argumentos.Ligado("textura", false)) return;
            Screen.SetResolution(320, 180, FullScreenMode.Windowed);
            _alvo = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var painel = GetComponent<PanelRenderer>().panelSettings;
            painel.targetTexture = _alvo;
            painel.clearColor = true;
            painel.SetScreenToPanelSpaceFunction(p => new Vector2(p.x * 1920f / Screen.width, p.y * 1080f / Screen.height));
        }

        private void AoCriarInterface(PanelRenderer painel, VisualElement raiz, int versao)
        {
            if (versao == _versao) return;
            _versao = versao;
            Tela = raiz.Q("tela");
            var teste = Argumentos.De("teste", "cena");
            if (teste != "som" || Argumentos.Ligado("comcena", false)) Cena = new Cena(Tela, Pecas);
            Tela.RegisterCallback<PointerMoveEvent>(_ => _eventos++, TrickleDown.TrickleDown);
            if (teste == "cena") StartCoroutine(Medir());
            else if (teste == "video") gameObject.AddComponent<TesteDeVideo>().Comecar(this);
            else gameObject.AddComponent<TesteDeSom>().Comecar(this);
        }

        private void Update()
        {
            if (Cena == null) return;
            if (_medindo) _medidor.Anotar();
            var dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            _agora += dt;
            using (Marca.Auto()) Cena.Passar(_agora, dt);
            var escala = new Vector2(Screen.width / 1920f, Screen.height / 1080f);
            InputSystem.QueueStateEvent(_mouse, new MouseState { position = new Vector2(Cena.Cursor.x, 1080f - Cena.Cursor.y) * escala });
        }

        /// <summary>Mede enquanto outro teste roda.</summary>
        public void Medindo(bool sim)
        {
            _medidor ??= new Medidor();
            _medindo = sim;
        }

        public void GravarMedidas() => _medidor.Gravar(Argumentos.De("saida", "saida.csv"), Argumentos.De("rotulo", "teste"), Cena.Contar(Tela), _eventos);

        public IEnumerator Fotografar(string sufixo)
        {
            var foto = Argumentos.De("foto", "");
            if (foto == "") yield break;
            if (_alvo == null) ScreenCapture.CaptureScreenshot(foto + sufixo + ".png");
            else
            {
                yield return new WaitForEndOfFrame();
                var antes = RenderTexture.active;
                RenderTexture.active = _alvo;
                var copia = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
                copia.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
                RenderTexture.active = antes;
                System.IO.File.WriteAllBytes(foto + sufixo + ".png", copia.EncodeToPNG());
                Destroy(copia);
            }
            yield return new WaitForSecondsRealtime(0.4f);
        }

        private IEnumerator Medir()
        {
            _medidor = new Medidor();
            yield return new WaitForSecondsRealtime(Argumentos.Numero("aquecer", 5f));
            System.GC.Collect();
            yield return new WaitForSecondsRealtime(0.5f);
            _eventos = 0;
            _medindo = true;
            yield return new WaitForSecondsRealtime(Argumentos.Numero("segundos", 60f));
            _medindo = false;
            GravarMedidas();
            yield return Fotografar("-a");
            yield return Fotografar("-b");
            Debug.Log("FIM DA RODADA");
            Application.Quit();
        }

        private void OnDestroy() => _medidor?.Dispose();
    }
}
