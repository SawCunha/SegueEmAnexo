using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>
    /// O robô joga sextas seguidas, com chat e som, e passa pela pausa e por cada tela de fim. Fora do jogo; saves e opções são descartáveis.
    /// "-fotos PASTA" salva capturas e fecha; "-texto 150" muda o tamanho do texto; "-medir" mede memória e sincronia; "-mudo" cala.
    /// </summary>
    [DefaultExecutionOrder(-100)] // antes de o jogo ler qualquer save
    public sealed class DemonstracaoDoDezoito : MonoBehaviour
    {
        private JogoEmCena _jogo;
        private MesaDeFaixas _mesa;
        private EntradaDeMentira _entrada;
        private string _pasta;
        private int _erros, _fotos;

        private void Awake()
        {
            var argumentos = Environment.GetCommandLineArgs();
            string De(string nome)
            {
                var i = Array.IndexOf(argumentos, nome);
                return i >= 0 && i + 1 < argumentos.Length ? argumentos[i + 1] : null;
            }

            if (Array.IndexOf(argumentos, "-mudo") >= 0) AudioListener.volume = 0f;
            _pasta = De("-fotos");
            var saves = Path.Combine(Application.temporaryCachePath, "dezoito-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(saves);
            Opcoes.Armario = new ArmarioNaMemoria();
            Opcoes.AberturaVista = true;
            Opcoes.TamanhoDoTexto = int.Parse(De("-texto") ?? "100");
            ServicoDeSaves.Pasta = saves;
            TelaDoJogo.SempreAndando = true;
            Application.logMessageReceived += AoRegistrar;
            StartCoroutine(Array.IndexOf(argumentos, "-medir") >= 0 ? Medir() : Demonstrar());
        }

        private void OnDestroy()
        {
            Application.logMessageReceived -= AoRegistrar;
            _entrada?.Dispose();
        }

        private void AoRegistrar(string texto, string pilha, LogType tipo)
        {
            if (tipo != LogType.Log && tipo != LogType.Warning) _erros++;
        }

        private TelaDeFim Fim => _jogo.TelaDeFim;

        private IEnumerator Preparar()
        {
            _jogo = GetComponent<JogoEmCena>();
            while (_jogo.Raiz == null) yield return null;
            _entrada = new EntradaDeMentira();
            var raiz = new VisualElement();
            raiz.AddToClassList("camada");
            _jogo.Raiz.Add(raiz);
            _jogo.Partida = _mesa = new MesaDeFaixas(_jogo, raiz);
            yield return _entrada.Teclar(Key.Escape);
            yield return Ate(() => _jogo.Pilha.Topo == _jogo.Menu);
        }

        private IEnumerator Ate(Func<bool> pronto, float limite = 40f)
        {
            var dizer = Time.realtimeSinceStartup + 15f;
            for (var fim = Time.realtimeSinceStartup + limite; !pronto();)
            {
                if (Time.realtimeSinceStartup > dizer)
                {
                    dizer += 15f;
                    Debug.Log($"DEZOITO esperando: {_jogo.Pilha.Topo?.GetType().Name}, {_mesa.Partida?.Sexta.Hora:0} s de partida, {1f / Time.smoothDeltaTime:0} quadros por segundo");
                }
                if (Time.realtimeSinceStartup > fim)
                {
                    Debug.LogError("DEZOITO: não chegou onde devia. " + new System.Diagnostics.StackTrace(1, false).GetFrame(0));
                    yield break;
                }
                yield return null;
            }
        }

        private static IEnumerator Esperar(float segundos)
        {
            for (var fim = Time.realtimeSinceStartup + segundos; Time.realtimeSinceStartup < fim;) yield return null;
        }

        private IEnumerator Foto(string nome)
        {
            if (_pasta == null) yield break;
            var pressa = _mesa.Pressa;
            _mesa.Pressa = 0;
            yield return null;
            yield return null;
            yield return new WaitForEndOfFrame();
            Directory.CreateDirectory(_pasta);
            var imagem = ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(Path.Combine(_pasta, $"{_fotos++:00}-{nome}.png"), imagem.EncodeToPNG());
            Destroy(imagem);
            _mesa.Pressa = pressa;
        }

        private IEnumerator Comecar(int final, bool cuida, ulong semente, Action jogar)
        {
            _mesa.Semente = semente;
            jogar();
            yield return Ate(() => _jogo.Pilha.Topo == _mesa);
            _mesa.Robo.Final = final;
            _mesa.Robo.Cuida = cuida;
            _mesa.Pressa = _pasta != null ? 90 : 1;
        }

        private IEnumerator Demonstrar()
        {
            yield return Preparar();
            yield return Comecar(0, true, 6, () => _jogo.Jogar(false));
            yield return Ate(() => _mesa.Sexta.AlaFora, 600f);
            _mesa.Pressa = 1;
            yield return Esperar(3f);
            yield return Foto("chat-feriado");
            _mesa.Pressa = _pasta != null ? 90 : 1;
            yield return Ate(() => Fim.Agora == TelaDeFim.Parte.Resultado, 600f);
            yield return Esperar(1f);
            yield return Foto("empate");

            yield return Comecar(7, true, 3, _jogo.OutraSexta);
            _mesa.Pressa = _pasta != null ? 10 : 1;
            yield return Ate(() => _mesa.Volta.Chat.PodeResponder);
            yield return Foto("chat-pergunta");
            _mesa.Volta.Chat.Responder();
            yield return Ate(() => _mesa.Sexta.Arremessos > 0, 120f);
            yield return _entrada.Teclar(Key.Escape);
            yield return Foto("pausa");
            yield return _entrada.Clicar(_jogo.Pausa.Raiz.Q("outra"));
            yield return Foto("pausa-pergunta");
            yield return _entrada.Teclar(Key.Escape);
            _mesa.Pressa = _pasta != null ? 90 : 1;
            yield return Ate(() => _mesa.Sexta.Hora > 420, 600f);
            yield return Foto("chat-tarde");
            yield return PassarPeloVideo("final-7");

            yield return Comecar(1, true, 4, _jogo.OutraSexta);
            yield return Ate(() => _mesa.Sexta.Hora > 200, 600f);
            _mesa.Robo.Arremessar("mudo", "chat");
            yield return Ate(() => _mesa.Sexta.Hora > 330, 600f);
            yield return Foto("chat-gritando");
            yield return PassarPeloVideo("final-1");

            // Sem nada novo para procurar, refaz o 7: déjà vu e reprise.
            yield return Comecar(7, true, 5, _jogo.OutraSexta);
            yield return Ate(() => _mesa.Sexta.TeveReprise, 600f);
            yield return Ate(() => _mesa.Volta.Chat.Mensagens[_mesa.Volta.Chat.Mensagens.Count - 1].Id.StartsWith("ti"));
            yield return Foto("chat-deja-vu");
            yield return Ate(() => Fim.Agora == TelaDeFim.Parte.Resultado, 600f);
            yield return Esperar(1f);
            yield return Foto("reprise-boceja");
            yield return Esperar(3f);
            yield return Foto("reprise");

            yield return Comecar(0, false, 7, _jogo.OutraSexta);
            yield return Ate(() => Fim.Agora == TelaDeFim.Parte.Resultado, 600f);
            yield return Esperar(1f);
            yield return Foto("derrota");
            yield return Esperar(2f);
            Fechar();
        }

        private IEnumerator PassarPeloVideo(string nome)
        {
            yield return Ate(() => Fim.Agora == TelaDeFim.Parte.Hora, 600f);
            yield return Esperar(0.5f);
            yield return Foto(nome + "-18h");
            yield return Ate(() => Fim.Agora == TelaDeFim.Parte.Video && Fim.Tocador.Hora > 6);
            yield return Foto(nome + "-video");
            yield return Ate(() => Fim.Agora == TelaDeFim.Parte.Resultado);
            yield return Foto(nome + "-moldura-entrando");
            yield return Esperar(1.2f);
            yield return Foto(nome + "-moldura");
        }

        private void Fechar()
        {
            Debug.Log($"DEZOITO terminou em {SystemInfo.graphicsDeviceType}, {SystemInfo.graphicsDeviceName}: {_fotos} fotos, {_erros} erros");
            Application.Quit(_erros == 0 ? 0 : 1);
        }

        // ---------------------------------------------------------------- medidas

        private IEnumerator Medir()
        {
            yield return Preparar();
            Debug.Log($"MEDIDA RAM no menu: {Ram()} MB");
            using (var lixo = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame"))
            {
                yield return Esperar(3f);
                var noMenu = new List<long>(256);
                for (var fim = Time.realtimeSinceStartup + 8f; Time.realtimeSinceStartup < fim; noMenu.Add(lixo.LastValue)) yield return null;
                noMenu.Sort();
                Debug.Log($"MEDIDA lixo por quadro no menu, sem partida: mediana {noMenu[noMenu.Count / 2]} B");
            }
            yield return Comecar(1, false, 4, () => _jogo.Jogar(true)); // sem cuidar: tudo aberto
            _mesa.Pressa = 1;
            var porQuadro = new List<long>(4096);
            using (var lixo = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame"))
            {
                yield return Esperar(2f);
                var falas = 0;
                for (var fim = Time.realtimeSinceStartup + 40f; Time.realtimeSinceStartup < fim;)
                {
                    yield return null;
                    if (_mesa.Volta.Chat.Versao == falas) porQuadro.Add(lixo.LastValue);
                    falas = _mesa.Volta.Chat.Versao;
                }
            }
            porQuadro.Sort();
            var zeros = porQuadro.FindAll(b => b == 0).Count;
            Debug.Log($"MEDIDA lixo por quadro, em {porQuadro.Count} quadros sem fala nova: mediana {porQuadro[porQuadro.Count / 2]} B, 99% até {porQuadro[porQuadro.Count * 99 / 100]} B, pior {porQuadro[porQuadro.Count - 1]} B, {zeros} com zero");

            Debug.Log($"MEDIDA RAM na partida: {Ram()} MB");
            yield return _entrada.Teclar(Key.Escape);
            yield return _entrada.Clicar(_jogo.Pausa.Raiz.Q("menu"));
            yield return _entrada.Clicar(_jogo.Pergunta.Raiz.Q("outro"));
            yield return Comecar(7, true, 3, () => _jogo.Jogar(true));
            _mesa.Pressa = 20;
            yield return Ate(() => Fim.Agora == TelaDeFim.Parte.Video && Fim.Tocador.HoraDoSom > 1, 200f);
            double pior = 0, total = 0;
            long pico = 0;
            var medidas = 0;
            var travou = false;
            var tocador = Fim.Tocador;
            while (Fim.Agora == TelaDeFim.Parte.Video)
            {
                if (tocador.Tocando && tocador.HoraDoSom >= 0)
                {
                    var desvio = Math.Abs(tocador.Hora - tocador.HoraDoSom);
                    pior = Math.Max(pior, desvio);
                    total += desvio;
                    if (medidas++ % 60 == 0) pico = Math.Max(pico, Ram());
                }
                if (!travou && tocador.Hora > 15)
                {
                    travou = true;
                    Debug.Log($"MEDIDA vídeo antes da travada: desvio médio {total / medidas * 1000:0} ms, pior {pior * 1000:0} ms, {1f / Time.smoothDeltaTime:0} quadros por segundo");
                    System.Threading.Thread.Sleep(400);
                }
                yield return null;
            }
            Debug.Log($"MEDIDA vídeo: desvio médio {total / medidas * 1000:0} ms, pior {pior * 1000:0} ms com travada de 400 ms, {tocador.Acertos} acertos, {medidas} medidas; RAM com ele aberto, pico {pico} MB");
            yield return Esperar(3f);
            Debug.Log($"MEDIDA RAM na tela de fim, vídeo solto: {Ram()} MB");
            Fechar();
        }

        private static long Ram()
        {
            foreach (var linha in File.ReadAllLines("/proc/self/status"))
                if (linha.StartsWith("VmRSS")) return long.Parse(linha.Replace("VmRSS:", "").Replace("kB", "").Trim()) / 1024;
            return 0;
        }
    }
}
