using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace SegueEmAnexo.Testes
{
    /// <summary>
    /// O que cerca a partida, na cena do jogo: conversa, pausa, vídeo das 18h e as telas de fim. A partida é um fundo vazio, e quem joga é o
    /// robô. O volume do ouvinte fica em zero: nada soa em quem roda.
    /// </summary>
    public class DezoitoTestes
    {
        /// <summary>O mínimo que a tela da partida faz para ligar o acompanhamento. Serve de exemplo.</summary>
        private sealed class PartidaVazia : Tela
        {
            private const float Passo = 1f / 60;
            private readonly DadosDaPartida _dados = LeitorDaPartida.Ler();
            private readonly DadosDoChat _falas = LeitorDaPartida.LerChat();
            private readonly VisualElement _conversa = new VisualElement();

            public PartidaVazia(JogoEmCena jogo, VisualElement raiz) : base(jogo, raiz)
            {
                raiz.style.backgroundColor = Color.gray;
                raiz.focusable = true; // sem nada selecionado, Esc não chega à tela
                _conversa.style.position = Position.Absolute;
                _conversa.pickingMode = PickingMode.Ignore;
                raiz.Add(_conversa);
                _conversa.style.left = 1420;
                _conversa.style.top = 128;
                _conversa.style.width = 480;
                _conversa.style.height = 660;
            }

            public override VisualElement Primeiro => Raiz;
            public override Tema? Musica => Tema.Silencio;
            public SextaNoSave Partida { get; private set; }
            public Acompanhamento Volta { get; private set; }
            public RoboDaSexta Robo { get; private set; }
            public Sexta Sexta => Partida.Sexta;

            public override void AoAbrir()
            {
                Partida = new SextaNoSave(ServicoDeSaves.Atual, _dados, TabelaDeTextos.Ler(Resources.Load<TextAsset>("Dados/textos.pt-BR").text), Modo.SemRh, 5);
                Volta = new Acompanhamento(Jogo, Partida, _falas, _conversa);
                Robo = new RoboDaSexta(Sexta);
            }

            public override void AoFechar() => Volta.Fechar();
            public override void AoCancelar() => Jogo.Pausa.Abrir(Volta);
            public override void AoPerderFoco() => Jogo.Pausa.Abrir(Volta);

            public override void Atualizar(float passo)
            {
                if (!Sexta.Acabou) UmQuadro();
                if (Sexta.Acabou) Volta.Terminar();
            }

            private void UmQuadro()
            {
                Robo.Quadro(Passo);
                Sexta.Passar(Passo);
                Volta.Atualizar(Partida.Conferir(), Passo);
            }

            public void Correr(Func<bool> ate)
            {
                while (!Sexta.Acabou && !ate()) UmQuadro();
            }
        }

        private JogoEmCena _jogo;
        private PartidaVazia _tela;
        private EntradaDeMentira _entrada;
        private InterfaceSemFoco _semFoco;
        private string _pasta;
        private float _volume;

        [UnitySetUp]
        public IEnumerator Abrir()
        {
            _pasta = Path.Combine(Application.temporaryCachePath, "testes-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_pasta);
            _volume = AudioListener.volume;
            AudioListener.volume = 0f;
            Opcoes.Armario = new ArmarioNaMemoria();
            Opcoes.AberturaVista = true;
            Opcoes.MenosMovimento = true;
            ServicoDeSaves.Pasta = _pasta;
            TelaDoJogo.Controle = null;
            TelaDoJogo.SempreAndando = true;
            _entrada = new EntradaDeMentira();
            _semFoco = new InterfaceSemFoco();
#if UNITY_EDITOR
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/SegueEmAnexo/Jogo/Jogo.unity", new LoadSceneParameters(LoadSceneMode.Single));
#endif
            _jogo = UnityEngine.Object.FindAnyObjectByType<JogoEmCena>();
            yield return Ate(() => _jogo.Raiz != null, "a interface");
            yield return _entrada.Teclar(Key.Escape);
            yield return Ate(() => _jogo.Pilha.Topo == _jogo.Menu, "o menu");
            var raiz = new VisualElement();
            raiz.AddToClassList("camada");
            _jogo.Raiz.Add(raiz);
            _jogo.Partida = _tela = new PartidaVazia(_jogo, raiz);
        }

        [UnityTearDown]
        public IEnumerator Fechar()
        {
            _entrada.Dispose();
            _semFoco.Dispose();
            UnityEngine.Object.Destroy(_jogo.gameObject);
            yield return null;
            ServicoDeSaves.Pasta = null;
            Opcoes.Armario = null;
            TelaDoJogo.Controle = null;
            TelaDoJogo.SempreAndando = false;
            AudioListener.volume = _volume;
            AudioListener.pause = false;
            Directory.Delete(_pasta, true);
        }

        private static IEnumerator Ate(Func<bool> pronto, string oque, float limite = 10f)
        {
            var fim = Time.realtimeSinceStartup + limite;
            while (!pronto() && Time.realtimeSinceStartup < fim) yield return null;
            Assert.IsTrue(pronto(), "Não chegou: " + oque);
        }

        private static IEnumerator Esperar(float segundos)
        {
            for (var fim = Time.realtimeSinceStartup + segundos; Time.realtimeSinceStartup < fim;) yield return null;
        }

        private IEnumerator AbrirPartida()
        {
            _jogo.Jogar(true);
            yield return Ate(() => _jogo.Pilha.Topo == _tela, "a partida");
        }

        /// <summary>Joga até o fim e espera a tela.</summary>
        private IEnumerator JogarAteOFim(int final = 0, bool cuida = true)
        {
            yield return AbrirPartida();
            _tela.Robo.Final = final;
            _tela.Robo.Cuida = cuida;
            _tela.Correr(() => false);
            yield return Ate(() => _jogo.Pilha.Topo == _jogo.TelaDeFim, "a tela de fim");
        }

        private TelaDeFim Fim => _jogo.TelaDeFim;
        private VisualElement Achar(Tela tela, string nome) => tela.Raiz.Q(nome);
        private string Selecao => (_jogo.Raiz.focusController.focusedElement as VisualElement)?.name;
        private static bool Aparece(VisualElement e)
        {
            for (; e != null; e = e.parent)
                if (e.resolvedStyle.display == DisplayStyle.None) return false;
            return true;
        }

        private string[] NaTela(Tela tela) => tela.Raiz.Query<TextElement>().ToList().Where(t => Aparece(t) && !string.IsNullOrEmpty(t.text)).Select(t => t.text).ToArray();

        [UnityTest]
        public IEnumerator Pausa_ParaASextaEOSom_EContinuarSegueDeOndeParou()
        {
            yield return AbrirPartida();
            yield return Esperar(0.5f);
            yield return _entrada.Teclar(Key.Escape);
            Assert.AreSame(_jogo.Pausa, _jogo.Pilha.Topo);
            Assert.AreEqual("continuar", Selecao);
            Assert.IsTrue(AudioListener.pause);
            var hora = _tela.Sexta.Hora;
            var musica = _jogo.Som.Partida.Fonte(Laco.Expediente).timeSamples;
            yield return Esperar(0.4f);
            Assert.AreEqual(hora, _tela.Sexta.Hora);
            Assert.AreEqual(musica, _jogo.Som.Partida.Fonte(Laco.Expediente).timeSamples, 2048);

            yield return _entrada.Clicar(Achar(_jogo.Pausa, "opcoes"));
            Assert.AreSame(_jogo.JanelaDeOpcoes, _jogo.Pilha.Topo);
            yield return _entrada.Teclar(Key.Escape);
            Assert.AreSame(_jogo.Pausa, _jogo.Pilha.Topo);
            Assert.IsTrue(AudioListener.pause, "Fechar as Opções soltou o som.");
            yield return _entrada.Teclar(Key.Escape);
            Assert.AreSame(_tela, _jogo.Pilha.Topo);
            Assert.IsFalse(AudioListener.pause);
            yield return Esperar(0.2f);
            Assert.Greater(_tela.Sexta.Hora, hora);
        }

        [UnityTest]
        public IEnumerator Pausa_SairPergunta_ComASelecaoNoQueNaoPerdeNada()
        {
            yield return AbrirPartida();
            var primeira = _tela.Partida;
            yield return _entrada.Teclar(Key.Escape);
            yield return _entrada.Clicar(Achar(_jogo.Pausa, "outra"));
            Assert.AreSame(_jogo.Pergunta, _jogo.Pilha.Topo);
            Assert.AreEqual("seguro", Selecao);
            yield return _entrada.Teclar(Key.Enter);
            Assert.AreSame(_tela, _jogo.Pilha.Topo, "\"Continuar jogando\" volta para a sexta.");
            Assert.IsFalse(_tela.Sexta.Pausada);

            yield return _entrada.Teclar(Key.Escape);
            yield return _entrada.Clicar(Achar(_jogo.Pausa, "outra"));
            yield return _entrada.Clicar(Achar(_jogo.Pergunta, "outro"));
            Assert.AreSame(_jogo.TelaAzul, _jogo.Pilha.Topo);
            Assert.IsFalse(AudioListener.pause);
            Assert.IsTrue(primeira.Sexta.Pausada, "A sexta largada andou embaixo da tela azul.");
            yield return Ate(() => _jogo.Pilha.Topo == _tela, "a sexta nova");
            Assert.AreNotSame(primeira, _tela.Partida);

            yield return _entrada.Teclar(Key.Escape);
            yield return _entrada.Clicar(Achar(_jogo.Pausa, "menu"));
            yield return _entrada.Clicar(Achar(_jogo.Pergunta, "outro"));
            Assert.AreSame(_jogo.Menu, _jogo.Pilha.Topo);
            Assert.AreEqual(0, ServicoDeSaves.Atual.Sextas);
            yield return Ate(() => _jogo.Som.Musica.Tocando(Tema.Menu), "a música do menu");
            yield return Ate(() => !_jogo.Som.Partida.Fonte(Laco.Expediente).isPlaying, "o silêncio da partida");
        }

        [UnityTest]
        public IEnumerator SemFoco_PausaAPartida_MasNaoOMenu()
        {
            _jogo.PausarPorFaltaDeFoco();
            Assert.AreSame(_jogo.Menu, _jogo.Pilha.Topo);
            yield return AbrirPartida();
            _jogo.PausarPorFaltaDeFoco();
            _jogo.PausarPorFaltaDeFoco();
            Assert.AreSame(_jogo.Pausa, _jogo.Pilha.Topo);
            Assert.IsTrue(_tela.Sexta.Pausada);
        }

        [UnityTest]
        public IEnumerator Musica_AsTresCamadasTocamNaMesmaAmostra()
        {
            yield return AbrirPartida();
            var som = _jogo.Som.Partida;
            yield return Ate(() => som.Fonte(Laco.Pane).timeSamples > 48000, "um segundo de música");
            for (var i = 0; i < 60; i++)
            {
                int a = som.Fonte(Laco.Expediente).timeSamples, b = som.Fonte(Laco.Acumulo).timeSamples, c = som.Fonte(Laco.Pane).timeSamples;
                Assert.That(Math.Max(a, Math.Max(b, c)) - Math.Min(a, Math.Min(b, c)), Is.LessThanOrEqualTo(1024), "Mais de um bloco de áudio.");
                yield return null;
            }
            Assert.Greater(som.Fonte(Laco.Expediente).volume, 0f);
            Assert.AreEqual(0f, som.Fonte(Laco.Pane).volume);
            Opcoes.MudarVolume(Volume.Musica, 0);
            yield return null;
            Assert.AreEqual(0f, som.Fonte(Laco.Expediente).volume);
            Assert.Greater(som.Fonte(Laco.Ventoinha).volume, 0f);
        }

        [UnityTest]
        public IEnumerator Chat_OCliqueRespondeAoToezim_ENuncaPegaASelecao()
        {
            yield return AbrirPartida();
            var botao = Achar(_tela, "chat-responder");
            Assert.IsFalse(Aparece(botao));
            _tela.Correr(() => _tela.Volta.Chat.PodeResponder);
            yield return null;
            yield return null;
            Assert.IsTrue(Aparece(botao));
            Assert.AreNotEqual("chat-responder", Selecao);
            Assert.AreEqual(1, _tela.Raiz.Query(className: "fala--pergunta").ToList().Count);
            yield return _entrada.Clicar(botao);
            Assert.IsFalse(_tela.Sexta.ToezimEspera);
            Assert.IsFalse(Aparece(botao));
        }

        [UnityTest]
        public IEnumerator FinalNovo_VideoEmSincronia_ComPausaNoMeio_MolduraEVisto()
        {
            yield return JogarAteOFim(7);
            Assert.AreEqual(Desfecho.Final, _tela.Sexta.Desfecho);
            Assert.AreEqual(TelaDeFim.Parte.Hora, Fim.Agora);
            Assert.IsTrue(ServicoDeSaves.Atual.JaViu(7, Modo.SemRh));
            ServicoDeSaves.EsperarGravacao();
            StringAssert.Contains("\"videoVisto\": false", File.ReadAllText(Path.Combine(_pasta, "save_1.json")), "Grava antes do vídeo.");
            yield return Ate(() => Fim.Agora == TelaDeFim.Parte.Video && Fim.Tocador.HoraDoSom > 0.5, "o vídeo com som");

            double pior = 0, soma = 0;
            var medidas = 0;
            var pausou = false;
            var tocador = Fim.Tocador;
            while (Fim.Agora == TelaDeFim.Parte.Video)
            {
                if (tocador.Tocando && tocador.HoraDoSom >= 0)
                {
                    var desvio = Math.Abs(tocador.Hora - tocador.HoraDoSom);
                    pior = Math.Max(pior, desvio);
                    soma += desvio;
                    medidas++;
                }
                if (!pausou && tocador.Hora > 8)
                {
                    pausou = true;
                    yield return _entrada.Teclar(Key.Space);
                    yield return _entrada.Clicar(Achar(Fim, "video"));
                    Assert.AreEqual(TelaDeFim.Parte.Video, Fim.Agora, "Pulou o que ainda não tinha visto.");
                    yield return _entrada.Teclar(Key.Escape);
                    Assert.AreSame(_jogo.Pausa, _jogo.Pilha.Topo);
                    Assert.IsFalse(Aparece(Achar(_jogo.Pausa, "outra")));
                    var (video, som) = (tocador.Hora, tocador.HoraDoSom);
                    yield return Esperar(6f); // mais que o limite de carregar
                    Assert.AreEqual(video, tocador.Hora, 0.05);
                    Assert.AreSame(_jogo.Pausa, _jogo.Pilha.Topo);
                    yield return _entrada.Teclar(Key.Escape);
                    yield return Ate(() => tocador.Tocando, "a volta da pausa");
                }
                yield return null;
            }
            TestContext.WriteLine($"Vídeo e som: {medidas} medidas, desvio médio {soma / medidas * 1000:0} ms, pior {pior * 1000:0} ms, {tocador.Acertos} acertos");
            Assert.Greater(medidas, 300);
            Assert.Less(pior, 0.12);
            Assert.AreEqual(0, tocador.Acertos);

            Assert.AreEqual(TelaDeFim.Parte.Resultado, Fim.Agora);
            Assert.IsNull(Fim.Tocador, "O vídeo ficou na memória.");
            yield return null;
            var textos = NaTela(Fim);
            CollectionAssert.IsSubsetOf(new[] { "FINAL 7", "Quem matou a impressora?", "Moldura nova: 1 de 20", "+ conquista: Todos magenta", "Outra sexta", "Menu" }, textos);
            CollectionAssert.Contains(textos, "Ver o álbum");
            Assert.IsNotNull(Achar(Fim, "imagem").resolvedStyle.backgroundImage.texture);
            ServicoDeSaves.EsperarGravacao();
            StringAssert.Contains("\"videoVisto\": true", File.ReadAllText(Path.Combine(_pasta, "save_1.json")));
            yield return Ate(() => Selecao == "outra", "a seleção em Outra sexta");
            yield return Ate(() => _jogo.Som.Musica.Tocando(Tema.Fim), "a música do fim");
            yield return _entrada.Teclar(Key.Enter);
            yield return Ate(() => _jogo.Pilha.Topo == _tela, "outra sexta");
            Assert.IsFalse(_tela.Sexta.Acabou);
            Assert.IsFalse(_jogo.Pilha.Tem(Fim));
        }

        // A abertura usa o mesmo tocador: os dois vídeos dela também andam pelo relógio do áudio.
        [UnityTest]
        public IEnumerator Abertura_VideoESomJuntos([Values("tremos", "logo")] string nome)
        {
            var dono = new GameObject("abertura");
            var tocador = new TocadorDeVideo(dono, 1920, 1080);
            bool? tocou = null;
            tocador.Terminou += t => tocou = t;
            tocador.Preparar(Resources.Load<UnityEngine.Video.VideoClip>("Abertura/" + nome), Resources.Load<AudioClip>("Sons/" + nome));
            tocador.Tocar();
            double pior = 0;
            var medidas = 0;
            for (var limite = Time.realtimeSinceStartup + 20f; tocou == null && Time.realtimeSinceStartup < limite;)
            {
                tocador.Atualizar(Time.unscaledDeltaTime);
                if (tocador.Tocando && tocador.HoraDoSom >= 0)
                {
                    pior = Math.Max(pior, Math.Abs(tocador.Hora - tocador.HoraDoSom));
                    medidas++;
                }
                yield return null;
            }
            TestContext.WriteLine($"{nome}: {medidas} medidas, pior {pior * 1000:0} ms, {tocador.Acertos} acertos");
            Assert.AreEqual(true, tocou);
            Assert.Greater(medidas, 60);
            Assert.Less(pior, 0.12);
            Assert.AreEqual(0, tocador.Acertos);
            tocador.Dispose();
            UnityEngine.Object.Destroy(dono);
        }

        [UnityTest]
        public IEnumerator Video_JaVisto_DaParaPular_ESairNoMeioNaoMarcaVisto()
        {
            yield return JogarAteOFim(1);
            yield return Ate(() => Fim.Agora == TelaDeFim.Parte.Video && Fim.Tocador.Hora > 0.5, "o vídeo");
            yield return _entrada.Teclar(Key.Escape);
            yield return _entrada.Clicar(Achar(_jogo.Pausa, "menu"));
            Assert.AreSame(_jogo.Menu, _jogo.Pilha.Topo, "O final já está guardado: não pergunta.");
            Assert.IsNull(Fim.Tocador);
            var save = ServicoDeSaves.Atual;
            Assert.IsTrue(save.JaViu(1, Modo.SemRh));
            Assert.IsFalse(save.ViuOVideo(1, Modo.SemRh));

            save.VerVideo(1, Modo.SemRh);
            Fim.Assistir("Finais/01-churrasco", 1, Modo.SemRh);
            yield return Ate(() => Fim.Agora == TelaDeFim.Parte.Video && Fim.Tocador.Hora > 0.4, "o vídeo de novo");
            Assert.IsTrue(Aparece(Achar(Fim, "pular")));
            yield return _entrada.Teclar(Key.Space);
            Assert.AreSame(_jogo.Menu, _jogo.Pilha.Topo);
        }

        [UnityTest]
        public IEnumerator VideoQueFalha_MostraMolduraETexto_SemTravar_ESemMarcarVisto()
        {
            Fim.LerVideo = _ => null;
            LogAssert.Expect(LogType.Warning, new Regex("^Vídeo não tocou"));
            yield return JogarAteOFim(7);
            yield return Ate(() => Fim.Agora == TelaDeFim.Parte.Resultado, "o resultado", 5f);
            CollectionAssert.Contains(NaTela(Fim), "Quem matou a impressora?");
            Assert.IsNotNull(Achar(Fim, "imagem").resolvedStyle.backgroundImage.texture);
            Assert.IsFalse(ServicoDeSaves.Atual.ViuOVideo(7, Modo.SemRh));
        }

        [UnityTest]
        public IEnumerator Empate_RespondeOk_EAnotaAPista()
        {
            yield return JogarAteOFim();
            Assert.AreEqual(Desfecho.Empate, _tela.Sexta.Desfecho);
            Assert.AreEqual(TelaDeFim.Parte.Resultado, Fim.Agora);
            yield return null;
            var textos = NaTela(Fim);
            CollectionAssert.IsSubsetOf(new[] { "Ok.", "Anotado na moldura.", "18h00" }, textos);
            Assert.IsTrue(textos.Any(t => t.Contains("pisca")));
            CollectionAssert.DoesNotContain(textos, "REPRISE");
            Assert.IsFalse(textos.Any(t => t.StartsWith("Moldura nova")));
        }

        [UnityTest]
        public IEnumerator Reprise_CarimbaEVoltaParaAs9h()
        {
            ServicoDeSaves.Atual.GuardarFinal(7, Modo.SemRh);
            yield return JogarAteOFim(7);
            Assert.IsTrue(_tela.Sexta.TeveReprise);
            yield return null;
            CollectionAssert.Contains(NaTela(Fim), "REPRISE");
            CollectionAssert.DoesNotContain(NaTela(Fim), "Ok.", "Ele ainda está bocejando.");
            yield return Ate(() => NaTela(Fim).Contains("Ok."), "a resposta");
            yield return Ate(() => NaTela(Fim).Contains("9h00"), "as 9h");
        }

        [UnityTest]
        public IEnumerator Derrota_CartaDeDemissao_SemMolduraNemMusica_ETeclaPerdidaNaoSai()
        {
            yield return JogarAteOFim(cuida: false);
            Assert.AreEqual(Desfecho.Derrota, _tela.Sexta.Desfecho);
            yield return _entrada.Teclar(Key.Enter);
            Assert.AreSame(Fim, _jogo.Pilha.Topo, "Quem ainda escrevia apertou um botão sem querer.");
            var textos = NaTela(Fim);
            CollectionAssert.Contains(textos, "O computador pediu demissão.");
            CollectionAssert.Contains(textos, "Anotado na moldura.", "A primeira derrota do save dá uma pista.");
            yield return Ate(() => Selecao == "derrota-outra", "a seleção");
            Assert.IsFalse(_jogo.Som.Musica.Tocando(Tema.Fim));
            yield return Ate(() => !_jogo.Som.Partida.Fonte(Laco.Ventoinha).isPlaying, "o computador desligar");
            yield return _entrada.Teclar(Key.Escape);
            Assert.AreSame(_jogo.Menu, _jogo.Pilha.Topo);
        }

        [UnityTest]
        public IEnumerator FalhaAoGravar_AvisaNaTelaDeFim_ENaoAntes()
        {
            yield return AbrirPartida();
            ServicoDeSaves.EsperarGravacao();
            var trava = Path.Combine(_pasta, "save_1.json.tmp");
            Directory.CreateDirectory(trava);
            LogAssert.Expect(LogType.Warning, new Regex("^Save 1 não gravado"));
            _tela.Correr(() => false);
            yield return Ate(() => _jogo.Pilha.Topo == _jogo.Pergunta, "a pergunta");
            Assert.IsTrue(_jogo.Pilha.Tem(Fim));
            yield return null;
            yield return null;
            Directory.Delete(trava);
            yield return _entrada.Clicar(Achar(_jogo.Pergunta, "outro"));
            ServicoDeSaves.EsperarGravacao();
            StringAssert.Contains("\"sextas\": 1", File.ReadAllText(Path.Combine(_pasta, "save_1.json")));
        }

        [UnityTest]
        public IEnumerator Textos_Cabem([Values(100, 150)] int tamanho)
        {
            Opcoes.TamanhoDoTexto = tamanho;
            Fim.LerVideo = _ => null;
            _jogo.AbrirAlbum = () => { };
            yield return AbrirPartida();
            _tela.Robo.Final = 1;
            _tela.Correr(() => _tela.Volta.Chat.PodeResponder);
            yield return Conferir(_tela);
            _tela.Correr(() => _tela.Volta.Chat.Versao > 9);
            yield return Conferir(_tela);
            _jogo.Pausa.Abrir(_tela.Volta);
            yield return Conferir(_jogo.Pausa);
            _jogo.Pilha.Fechar(_jogo.Pausa);
            LogAssert.Expect(LogType.Warning, new Regex("^Vídeo não tocou"));
            _tela.Correr(() => false);
            yield return Ate(() => Fim.Agora == TelaDeFim.Parte.Resultado, "o resultado");
            Assert.AreEqual(Desfecho.Final, _tela.Sexta.Desfecho, $"travamento {_tela.Sexta.PicoDoTravamento}");
            yield return Conferir(Fim);
            _jogo.Pilha.VoltarPara(_jogo.Menu);
            foreach (var cuida in new[] { true, false })
            {
                yield return JogarAteOFim(cuida: cuida);
                yield return Conferir(Fim);
                _jogo.Pilha.VoltarPara(_jogo.Menu);
            }
        }

        // Daqui para baixo, a tela da partida de verdade.
        [UnityTest]
        public IEnumerator NaPartida_ResponderPeloMouse_NaoMexeNaMesa_EEscPausa()
        {
            var tela = _jogo.TelaDaPartida;
            _jogo.Partida = tela;
            _jogo.Jogar(true);
            yield return Ate(() => _jogo.Pilha.Topo == tela, "a partida");
            tela.Passadas = 10;
            yield return Ate(() => tela.Volta.Chat.PodeResponder, "a pergunta");
            tela.Passadas = 1;
            yield return null;
            yield return null;
            Assert.IsTrue(tela.Conteudo.worldBound.Contains(Achar(tela, "chat-responder").worldBound.center));
            var lugares = tela.Sexta.Mesa.Janelas.Select(j => (j.X, j.Y, j.Aberta)).ToArray();
            yield return _entrada.Clicar(Achar(tela, "chat-responder"));
            Assert.IsFalse(tela.Sexta.ToezimEspera);
            CollectionAssert.AreEqual(lugares, tela.Sexta.Mesa.Janelas.Select(j => (j.X, j.Y, j.Aberta)));
            Assert.AreEqual("chat", tela.Sexta.Mesa.DaFrente.Id, "Clicar num botão traz a janela dele para a frente.");
            yield return _entrada.Teclar(Key.Escape);
            Assert.AreSame(_jogo.Pausa, _jogo.Pilha.Topo);
            Assert.IsTrue(tela.Sexta.Pausada);
            yield return _entrada.Teclar(Key.Escape);
            Assert.AreSame(tela, _jogo.Pilha.Topo);
            Assert.IsFalse(tela.Sexta.Pausada);
        }

        [UnityTest]
        public IEnumerator NaPartida_ResponderMostraAMensagem_EAReacaoDoToezim([Values(100, 150)] int tamanho)
        {
            Opcoes.TamanhoDoTexto = tamanho;
            var tela = _jogo.TelaDaPartida;
            _jogo.Partida = tela;
            _jogo.Jogar(true);
            yield return Ate(() => _jogo.Pilha.Topo == tela, "a partida");
            tela.Passadas = 10;
            yield return Ate(() => tela.Volta.Chat.PodeResponder, "a pergunta");
            tela.Passadas = 1;
            yield return null;
            yield return null;
            var chat = tela.Volta.Chat;
            var antes = chat.Versao;
            yield return _entrada.Clicar(Achar(tela, "chat-responder"));
            Assert.GreaterOrEqual(chat.Versao, antes + 1);
            var minha = chat.Mensagens.Single(m => m.Quem.Id == "jogador");
            yield return Ate(() => chat.Versao >= antes + 2, "a reação");
            var reacao = chat.Mensagens[chat.Mensagens.Count - 1];
            Assert.AreEqual("toezim", reacao.Quem.Id);
            yield return Esperar(0.4f); // a entrada da linha
            yield return Conferir(tela);

            var linha = tela.Conteudo.Query(className: "fala--sua").ToList().Single(Aparece);
            var balao = linha.Q(className: "fala-balao");
            var texto = linha.Q<Label>(className: "fala-texto");
            Assert.AreEqual(minha.Texto, texto.text);
            Assert.AreEqual("Você", linha.Q<Label>(className: "fala-nome").text);
            Assert.AreEqual(DisplayStyle.None, linha.Q(className: "fala-retrato").resolvedStyle.display);
            Assert.AreEqual(1f, linha.resolvedStyle.scale.value.x, "Cortada no alto da janela.");
            Assert.IsTrue(tela.Conteudo.worldBound.Contains(balao.worldBound.min) && tela.Conteudo.worldBound.Contains(balao.worldBound.max - Vector2.one), $"{balao.worldBound} fora de {tela.Conteudo.worldBound}");
            Assert.AreEqual(linha.worldBound.xMax, balao.worldBound.xMax, 1f, "à direita");
            Assert.Greater(balao.worldBound.xMin, linha.worldBound.xMin + 60f, "recuada");
            var dele = tela.Conteudo.Query<Label>(className: "fala-texto").ToList().Single(t => Aparece(t) && t.text == reacao.Texto);
            Assert.Greater(dele.worldBound.yMin, texto.worldBound.yMax, "A reação vem embaixo.");
        }

        private IEnumerator Conferir(Tela tela)
        {
            yield return null;
            yield return null;
            yield return null;
            yield return Esperar(0.1f);
            foreach (var texto in tela.Raiz.Query<TextElement>().ToList().Where(t => Aparece(t) && !string.IsNullOrEmpty(t.text) && t.GetFirstAncestorOfType<ScrollView>() == null))
            {
                if (texto.parent.parent is { } linha && linha.ClassListContains("fala") && linha.resolvedStyle.scale.value.x == 0f) continue;
                var cabe = texto.contentRect;
                var pede = texto.MeasureTextSize(texto.text, cabe.width, VisualElement.MeasureMode.AtMost, 0f, VisualElement.MeasureMode.Undefined);
                var livre = texto.resolvedStyle.whiteSpace == WhiteSpace.NoWrap ? texto.MeasureTextSize(texto.text, 0f, VisualElement.MeasureMode.Undefined, 0f, VisualElement.MeasureMode.Undefined).x : pede.x;
                Assert.LessOrEqual(livre, cabe.width + 1.5f, "largura: " + texto.text);
                Assert.LessOrEqual(pede.y, texto.layout.height + 1.5f, "altura: " + texto.text);
                var tudo = _jogo.Raiz.worldBound;
                Assert.IsTrue(texto.worldBound.yMax <= tudo.yMax + 1f && texto.worldBound.xMax <= tudo.xMax + 1f && texto.worldBound.yMin >= -1f, $"fora da tela: {texto.text} {texto.worldBound} em {tudo}");
                Assert.LessOrEqual(texto.worldBound.yMax, texto.parent.worldBound.yMax + 2f, "sai da caixa: " + texto.text);
            }
        }

        [Test]
        public void TextosDasTelasNovas_Existem()
        {
            var textos = TabelaDeTextos.Ler(Resources.Load<TextAsset>("Dados/textos.pt-BR").text);
            foreach (var arquivo in new[] { "Fim/Fim.uxml", "Telas/Pausa.uxml" })
                foreach (Match m in Regex.Matches(File.ReadAllText("Assets/SegueEmAnexo/Jogo/" + arquivo), "\"#([^\"]+)\"")) Assert.IsTrue(textos.Tem(m.Groups[1].Value), m.Groups[1].Value);
        }
    }
}
