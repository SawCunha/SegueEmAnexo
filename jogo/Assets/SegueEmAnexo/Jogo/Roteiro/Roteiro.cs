using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Profiling;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>
    /// "-roteiro PASTA": passa sozinho por todas as telas, com teclado e mouse de mentira, salva capturas e confere o que aconteceu.
    /// Os saves e as opções dele são descartáveis. Com "-so-partida", só joga as sextas; com "-so-album", só abre o álbum e revê vídeos; com "-so-botoes", clica em cada botão do sistema; com "-finais-novos", só joga os finais 3, 4 e 6; com "-janelas", só mexe nas janelas; com "-so-interrupcoes", fotografa cada interrupção leve. Com "-em-textura", desenha em 1920x1080 numa janela pequena, que é o jeito de medir em tela virtual. Com "-sem-capturas", serve para medir a memória: tirar a foto da tela gasta a dela. O código de saída é o número de falhas.
    /// </summary>
    public sealed partial class Roteiro : MonoBehaviour
    {
        private JogoEmCena _jogo;
        private EntradaDeMentira _entrada;
        private string _pasta;
        private bool _semCapturas, _soPartida, _soAlbum, _soBotoes, _soInterrupcoes;
        private RenderTexture _textura;
        private int _capturas, _falhas, _erros, _conferidas;
        private long _maiorMemoria;

        /// <summary>Antes de o jogo ler qualquer save ou opção.</summary>
        internal static void PrepararSePedido(JogoEmCena jogo)
        {
            if (Application.isEditor) return;
            var argumentos = Environment.GetCommandLineArgs();
            var i = Array.IndexOf(argumentos, "-roteiro");
            if (i < 0 || i + 1 >= argumentos.Length) return;
            var roteiro = jogo.gameObject.AddComponent<Roteiro>();
            roteiro._jogo = jogo;
            roteiro._soPartida = Array.IndexOf(argumentos, "-so-partida") >= 0;
            roteiro._soAlbum = Array.IndexOf(argumentos, "-so-album") >= 0;
            roteiro._soBotoes = Array.IndexOf(argumentos, "-so-botoes") >= 0;
            roteiro._finaisNovos = Array.IndexOf(argumentos, "-finais-novos") >= 0;
            roteiro._soInterrupcoes = Array.IndexOf(argumentos, "-so-interrupcoes") >= 0;
            roteiro._janelas = Array.IndexOf(argumentos, "-janelas") >= 0;
            if (Array.IndexOf(argumentos, "-em-textura") >= 0) roteiro.DesenharEmTextura();
            roteiro._semCapturas = Array.IndexOf(argumentos, "-sem-capturas") >= 0;
            roteiro._pasta = Path.GetFullPath(argumentos[i + 1]);
            var saves = Path.Combine(roteiro._pasta, "saves");
            if (Directory.Exists(saves)) Directory.Delete(saves, true);
            Directory.CreateDirectory(saves);
            File.WriteAllText(Path.Combine(saves, "save_2.json"), "{ \"versao\": 1, \"moldu"); // a luz caiu no meio
            File.WriteAllText(Path.Combine(saves, "save_3.json"), "{ \"versao\": 999 }");
            Opcoes.Armario = new ArmarioNaMemoria();
            ServicoDeSaves.Pasta = saves;
            TelaDoJogo.SempreAndando = true;
            AudioListener.volume = 0f; // joga sozinho: ninguém pediu para ouvir
            Application.logMessageReceived += roteiro.Contar;
            roteiro.StartCoroutine(roteiro.Rodar());
        }

        private void OnDestroy()
        {
            Application.logMessageReceived -= Contar;
            _entrada?.Dispose();
        }

        private void Contar(string mensagem, string pilha, LogType tipo)
        {
            if (tipo == LogType.Exception || tipo == LogType.Error || tipo == LogType.Assert) _erros++;
        }

        private IEnumerator Rodar()
        {
            Debug.Log($"ROTEIRO em {SystemInfo.graphicsDeviceType} {Screen.width}x{Screen.height}, {SystemInfo.graphicsDeviceName}");
            Conferir("só Vulkan", SystemInfo.graphicsDeviceType == GraphicsDeviceType.Vulkan);
            _entrada = new EntradaDeMentira();
            while (_jogo.Raiz == null) yield return null;

            foreach (var parte in _soInterrupcoes
                ? new Func<IEnumerator>[] { PularAbertura, AsInterrupcoes }
                : _soBotoes
                ? new Func<IEnumerator>[] { PularAbertura, OsBotoes }
                : _finaisNovos ? new Func<IEnumerator>[] { PularAbertura, OsFinaisNovos }
                : _janelas ? new Func<IEnumerator>[] { PularAbertura, AsJanelas }
                : _soPartida
                ? new Func<IEnumerator>[] { PularAbertura, AsSextas }
                : _soAlbum ? new Func<IEnumerator>[] { PularAbertura, Album, VideosEmSequencia }
                : new Func<IEnumerator>[] { Abertura, Menu, OpcoesDoJogo, TrocaDeTela, Saves, Conquistas, Album, Creditos, Partida, TextoGrande, SegundaAbertura })
            {
                Debug.Log($"ROTEIRO parte {parte.Method.Name}, {Memoria()} MB");
                var (quadros, inicio) = (Time.frameCount, Time.realtimeSinceStartup);
                yield return parte();
                Debug.Log($"ROTEIRO parte {parte.Method.Name}: {(Time.frameCount - quadros) / (Time.realtimeSinceStartup - inicio):0} quadros por segundo");
            }

            Conferir("nenhum erro no log", _erros == 0);
            Debug.Log($"ROTEIRO memória: {Memoria()} MB agora, pico {_maiorMemoria} MB; Unity {Profiler.GetTotalReservedMemoryLong() / 1048576} MB, placa {Profiler.GetAllocatedMemoryForGraphicsDriver() / 1048576} MB");
            Debug.Log($"ROTEIRO terminou: {_conferidas} conferidas, {_falhas} falhas, {_erros} erros, {_capturas} capturas");
            _jogo.Fechar = () => Application.Quit(_falhas);
            yield return _entrada.Clicar(Achar(_jogo.Menu, "sair"));
            yield return Esperar(5f);
            Debug.LogError("ROTEIRO: Sair não fechou o jogo.");
            Application.Quit(99);
        }

        private IEnumerator Abertura()
        {
            var abertura = _jogo.TelaDaAbertura;
            Conferir("a primeira abertura é inteira", abertura.Agora == TelaDaAbertura.Parte.Sistema);
            yield return Ate(() => abertura.HoraDoVideo > 2.5, 10f, "o vídeo do TremOS toca");
            yield return Capturar("abertura-tremos");
            for (var i = 0; i < 4; i++)
            {
                var aviso = i;
                yield return Ate(() => abertura.Agora == TelaDaAbertura.Parte.Avisos && abertura.Aviso == aviso, 15f, $"aviso {aviso + 1}");
                yield return Esperar(2.2f);
                yield return Capturar($"abertura-aviso-{aviso + 1}");
                if (aviso != 0) continue;
                yield return _entrada.Teclar(Key.Space);
                yield return Ate(() => abertura.Aviso == 1, 0.6f, "uma tecla passa um quadro só");
            }
            yield return Ate(() => abertura.Agora == TelaDaAbertura.Parte.Logo && abertura.HoraDoVideo > 2, 10f, "o vídeo do logo toca");
            yield return Capturar("abertura-logo");
            yield return Ate(() => abertura.Agora == TelaDaAbertura.Parte.Nenhuma, 10f, "a abertura acaba sozinha");
            Conferir("abertura guardada como vista", Opcoes.AberturaVista);
        }

        private IEnumerator Menu()
        {
            yield return Esperar(0.6f);
            yield return Capturar("menu");
            Conferir("a seleção começa em Jogar", Selecionado("jogar"));
            Conferir("o primeiro save nasce sozinho", ServicoDeSaves.Atual != null && File.Exists(Path.Combine(_pasta, "saves", "save_1.json")));
            Conferir("a gaveta dos achados não aparece", Achar(_jogo.Menu, "achados").resolvedStyle.display == DisplayStyle.None);
            yield return _entrada.Teclar(Key.DownArrow);
            Conferir("a seta desce a seleção", Selecionado("album"));
            yield return _entrada.Apontar(Achar(_jogo.Menu, "sair"));
            yield return _entrada.Apontar(Achar(_jogo.Menu, "opcoes"));
            yield return Capturar("menu-foco-e-mouse");
            var imagem = Achar(_jogo.Menu, "opcoes").resolvedStyle.backgroundImage.texture;
            Conferir("o mouse em cima muda o botão, sem mudar a seleção", imagem != null && imagem.name.EndsWith("_sobre") && Selecionado("album"));
        }

        private IEnumerator OpcoesDoJogo()
        {
            yield return _entrada.Clicar(Achar(_jogo.Menu, "opcoes"));
            Conferir("clicar em Opções abre a janela", _jogo.Pilha.Topo == _jogo.JanelaDeOpcoes);
            yield return Capturar("opcoes-foco-na-aba");
            yield return _entrada.Teclar(Key.DownArrow);
            yield return _entrada.Teclar(Key.LeftArrow);
            Conferir("a seta baixa o volume", Opcoes.VolumeDe(Volume.Geral) == 7);
            var pista = ((Deslizante)Achar(_jogo.JanelaDeOpcoes, "volume-musica")).Pista;
            var area = pista.worldBound;
            yield return _entrada.Arrastar(pista, area.center, new Vector2(area.xMin + area.width * 0.9f, area.center.y));
            Conferir("arrastar muda o volume", Opcoes.VolumeDe(Volume.Musica) == 9);
            yield return Capturar("opcoes-som");
            foreach (var aba in new[] { "tela", "jogo", "conforto" })
            {
                yield return _entrada.Clicar(Achar(_jogo.JanelaDeOpcoes, "aba-" + aba));
                yield return Capturar("opcoes-" + aba);
            }
            yield return _entrada.Clicar(Achar(_jogo.JanelaDeOpcoes, "menos-clarao").Q(className: "chave-desenho"));
            Conferir("clicar na chave liga", Opcoes.MenosClarao);
            yield return _entrada.Clicar(Achar(_jogo.JanelaDeOpcoes, "restaurar"));
            Conferir("restaurar a aba desliga", !Opcoes.MenosClarao && Opcoes.VolumeDe(Volume.Musica) == 9);
        }

        private IEnumerator TrocaDeTela()
        {
            var controle = TelaDoJogo.Controle;
            yield return _entrada.Clicar(Achar(_jogo.JanelaDeOpcoes, "aba-tela"));
            var antes = controle.Confirmada;
            yield return Esperar(1.5f);
            yield return _entrada.Clicar(Achar(_jogo.JanelaDeOpcoes, "modo").Q(className: "seta-direita"));
            Conferir("trocar o modo pede confirmação", controle.EmTeste && _jogo.Pilha.Topo == _jogo.Pergunta);
            Conferir("a seleção começa em Desfazer", Selecionado("seguro"));
            yield return Esperar(2f);
            yield return Capturar("opcoes-tela-pergunta");
            yield return Ate(() => !controle.EmTeste, 20f, "15 s sem resposta desfazem");
            yield return Esperar(2f);
            Conferir("a tela voltou ao que era", controle.Confirmada.Equals(antes) && _jogo.Pilha.Topo == _jogo.JanelaDeOpcoes);
            Conferir("a tela de verdade voltou", (Screen.fullScreenMode == FullScreenMode.Windowed) == antes.EmJanela);
            yield return _entrada.Teclar(Key.Escape);
            Conferir("Esc volta ao menu", _jogo.Pilha.Topo == _jogo.Menu && Selecionado("opcoes"));
        }

        private IEnumerator Saves()
        {
            yield return _entrada.Clicar(Achar(_jogo.Menu, "trocar-save"));
            yield return Capturar("saves");
            Conferir("save de versão mais nova não abre", Achar(_jogo.JanelaDeSaves, "usar-3") == null);
            yield return _entrada.Clicar(Achar(_jogo.JanelaDeSaves, "apagar-1"));
            Conferir("apagar pergunta antes, com Manter selecionado", _jogo.Pilha.Topo == _jogo.Pergunta && Selecionado("seguro"));
            yield return Capturar("saves-apagar");
            yield return _entrada.Teclar(Key.Escape);
            Conferir("Esc não apaga", File.Exists(Path.Combine(_pasta, "saves", "save_1.json")));
            yield return _entrada.Clicar(Achar(_jogo.JanelaDeSaves, "usar-2"));
            ServicoDeSaves.EsperarGravacao();
            Conferir("começar de novo guarda o arquivo ruim à parte", Directory.GetFiles(Path.Combine(_pasta, "saves"), "*.corrompido-*").Length == 1);
            Conferir("escolher um save volta ao menu", _jogo.Pilha.Topo == _jogo.Menu && ServicoDeSaves.Atual.Numero == 2);
        }

        private IEnumerator Conquistas()
        {
            yield return _entrada.Clicar(Achar(_jogo.Menu, "conquistas"));
            yield return Capturar("conquistas-vazias");
            yield return _entrada.Teclar(Key.Escape);

            // O que a partida vai fazer quando existir.
            var save = ServicoDeSaves.Atual;
            foreach (var final in new[] { 7, 1, 9, 21 }) save.GuardarFinal(final, Modo.SemRh);
            save.Contar("toezim-ignorado", 63);
            save.GuardarAchado("teste-do-roteiro");
            save.Registrar("deja-vu");
            _jogo.Gravar();
            _jogo.Menu.Mostrar();
            yield return null;
            yield return Capturar("menu-com-achados");
            Conferir("a gaveta aparece depois do primeiro achado", Achar(_jogo.Menu, "achados").resolvedStyle.display == DisplayStyle.Flex);
            yield return _entrada.Clicar(Achar(_jogo.Menu, "conquistas"));
            yield return Capturar("conquistas-ganhas");
            for (var i = 0; i < 9; i++) yield return _entrada.Teclar(Key.DownArrow);
            yield return Capturar("conquistas-secretas");
            yield return _entrada.Clicar(Achar(_jogo.JanelaDeConquistas, "fechar"));
            Conferir("o X fecha a janela", _jogo.Pilha.Topo == _jogo.Menu);
        }

        private IEnumerator Creditos()
        {
            yield return _entrada.Clicar(Achar(_jogo.Menu, "creditos"));
            yield return Capturar("creditos");
            for (var i = 0; i < 12; i++) yield return _entrada.Teclar(Key.DownArrow);
            yield return Capturar("creditos-fim");
            yield return _entrada.Teclar(Key.Escape);
        }

        private IEnumerator Partida()
        {
            yield return _entrada.Clicar(Achar(_jogo.Menu, "jogar"));
            var comeco = Time.realtimeSinceStartup;
            Conferir("Jogar abre a tela azul", _jogo.Pilha.Topo == _jogo.TelaAzul);
            yield return Ate(() => _jogo.TelaAzul.Conta == null || _jogo.TelaAzul.Conta.Porcento >= 64, 10f, "a porcentagem sobe");
            yield return Capturar("azul-primeira");
            yield return Ate(() => _jogo.Pilha.Topo == _jogo.TelaDaPartida, 10f, "a tela azul some");
            Medir("tela azul da primeira partida", Time.realtimeSinceStartup - comeco, 4f);
            yield return Capturar("partida");

            yield return SairDaPartida();
            _jogo.Jogar(true);
            comeco = Time.realtimeSinceStartup;
            yield return Esperar(0.45f);
            yield return Capturar("azul-rapida");
            yield return Ate(() => _jogo.Pilha.Topo == _jogo.TelaDaPartida, 5f, "a rápida some");
            Medir("tela azul rápida", Time.realtimeSinceStartup - comeco, 1f);
            yield return SairDaPartida();

            var carregar = _jogo.Carregar;
            var lento = new CarregamentoDeMentira { Andamento = 0.4f };
            _jogo.Carregar = () => lento;
            yield return _entrada.Clicar(Achar(_jogo.Menu, "jogar"));
            yield return Esperar(9f);
            yield return Capturar("azul-demora-9s");
            yield return Esperar(12f);
            yield return Capturar("azul-demora-21s");
            Conferir("não passa do que carregou", _jogo.TelaAzul.Conta.Porcento <= 40);
            lento.Falhou = true;
            yield return Esperar(0.3f);
            Conferir("a falha sai da tela azul", _jogo.Pilha.Topo == _jogo.Pergunta && !_jogo.Pilha.Tem(_jogo.TelaAzul));
            yield return Capturar("azul-falhou");
            yield return _entrada.Teclar(Key.Enter);
            Conferir("Voltar ao menu", _jogo.Pilha.Topo == _jogo.Menu);
            _jogo.Carregar = carregar;
        }

        private IEnumerator TextoGrande()
        {
            Opcoes.TamanhoDoTexto = 150;
            Opcoes.MenosClarao = Opcoes.MenosMovimento = true;
            yield return Esperar(0.2f);
            yield return Capturar("texto150-menu");
            yield return _entrada.Clicar(Achar(_jogo.Menu, "opcoes"));
            yield return Capturar("texto150-opcoes-som");
            yield return _entrada.Clicar(Achar(_jogo.JanelaDeOpcoes, "aba-tela"));
            yield return Capturar("texto150-opcoes-tela");
            yield return _entrada.Clicar(Achar(_jogo.JanelaDeOpcoes, "aba-conforto"));
            yield return Capturar("texto150-opcoes-conforto");
            yield return _entrada.Teclar(Key.Escape);
            yield return _entrada.Clicar(Achar(_jogo.Menu, "trocar-save"));
            yield return Capturar("texto150-saves");
            yield return _entrada.Teclar(Key.Escape);
            yield return _entrada.Clicar(Achar(_jogo.Menu, "conquistas"));
            yield return Capturar("texto150-conquistas");
            yield return _entrada.Teclar(Key.Escape);
            yield return _entrada.Clicar(Achar(_jogo.Menu, "creditos"));
            yield return Capturar("texto150-creditos");
            yield return _entrada.Teclar(Key.Escape);
            yield return _entrada.Clicar(Achar(_jogo.Menu, "jogar"));
            yield return Esperar(0.9f);
            yield return Capturar("texto150-azul-menos-clarao");
            yield return Ate(() => _jogo.Pilha.Topo == _jogo.TelaDaPartida, 5f, "a tela azul some");
            yield return SairDaPartida();
        }

        private IEnumerator SegundaAbertura()
        {
            // Pelos Créditos, inteira; com "Menos movimento", os avisos ficam parados e não há vídeo.
            yield return _entrada.Clicar(Achar(_jogo.Menu, "creditos"));
            yield return _entrada.Clicar(Achar(_jogo.JanelaDeCreditos, "rever"));
            Conferir("rever, com menos movimento, começa nos avisos", _jogo.TelaDaAbertura.Agora == TelaDaAbertura.Parte.Avisos);
            yield return Esperar(0.8f);
            yield return Capturar("texto150-aviso-parado");
            yield return _entrada.Teclar(Key.Escape);
            yield return Ate(() => _jogo.Pilha.Topo == _jogo.Menu, 3f, "Esc pula tudo");
            Opcoes.TamanhoDoTexto = 100;
            Opcoes.MenosClarao = Opcoes.MenosMovimento = false;
            _jogo.TelaDaAbertura.Comecar(!Opcoes.AberturaVista);
            Conferir("da segunda vez, só o logo", _jogo.TelaDaAbertura.Agora == TelaDaAbertura.Parte.Logo);
            yield return Ate(() => _jogo.TelaDaAbertura.HoraDoVideo > 0.5, 5f, "o logo toca");
            yield return _entrada.Clicar(_jogo.TelaDaAbertura.Raiz);
            yield return Ate(() => _jogo.Pilha.Topo == _jogo.Menu, 3f, "um clique pula o logo");
            yield return Esperar(0.6f);
        }

        private static VisualElement Achar(Tela tela, string nome) => tela.Raiz.Q(nome);

        private bool Selecionado(string nome) => (_jogo.Raiz.focusController.focusedElement as VisualElement)?.name == nome;

        private void Conferir(string oque, bool certo)
        {
            _conferidas++;
            if (certo) Debug.Log("ROTEIRO ok: " + oque);
            else
            {
                _falhas++;
                Debug.LogWarning("ROTEIRO FALHOU: " + oque);
            }
        }

        // Uma animação anda no máximo RitmoDeQuadros.MaiorPasso por quadro: com poucos quadros por segundo, como numa tela virtual, ela dura mais.
        private void Medir(string oque, float tempo, float esperado) => Conferir($"{oque}: {tempo:0.00} s de {esperado:0.00}", Mathf.Abs(tempo - esperado) < Mathf.Max(0.5f, Time.smoothDeltaTime * 15f));

        private IEnumerator Ate(Func<bool> pronto, float limite, string oque)
        {
            var fim = Time.realtimeSinceStartup + limite;
            while (!pronto() && Time.realtimeSinceStartup < fim) yield return null;
            Conferir(oque, pronto());
        }

        private static IEnumerator Esperar(float segundos)
        {
            yield return new WaitForSecondsRealtime(segundos);
        }

        private IEnumerator Capturar(string nome)
        {
            yield return Esperar(0.12f); // o botão apertado volta ao normal
            Memoria();
            if (_semCapturas) yield break;
            yield return new WaitForEndOfFrame();
            var arquivo = Path.Combine(_pasta, $"{++_capturas:00}-{nome}.png");
            var imagem = _textura != null ? LerTextura() : ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(arquivo, imagem.EncodeToPNG());
            Destroy(imagem);
            yield return null;
        }

        // A memória do processo inteiro, como o sistema a vê. Só no Linux; no Windows, zero.
        private long Memoria()
        {
            if (!File.Exists("/proc/self/status")) return 0;
            foreach (var linha in File.ReadAllLines("/proc/self/status"))
            {
                if (!linha.StartsWith("VmRSS:", StringComparison.Ordinal)) continue;
                var mb = long.Parse(linha.Substring(6).Replace("kB", "").Trim()) / 1024;
                _maiorMemoria = Math.Max(_maiorMemoria, mb);
                return mb;
            }
            return 0;
        }
    }
}
