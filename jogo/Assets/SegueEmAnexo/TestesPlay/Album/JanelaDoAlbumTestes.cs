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
    /// <summary>O álbum na cena do jogo, com teclado e mouse passando pelo Input System. A sexta é jogada pelo robô, sem a tela dela.</summary>
    public class JanelaDoAlbumTestes
    {
        private const float Passo = 1f / 60;

        private JogoEmCena _jogo;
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
            yield return null;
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

        private JanelaDoAlbum Album => _jogo.JanelaDoAlbum;
        private Progresso Save => ServicoDeSaves.Atual;
        private string Selecao => (_jogo.Raiz.focusController.focusedElement as VisualElement)?.name;
        private static VisualElement Achar(Tela tela, string nome) => tela.Raiz.Q(nome);
        private string Texto(string nome) => Album.Raiz.Q<Label>(nome).text;
        private int Etiquetas => Album.Raiz.Query(className: "etiqueta-nova").ToList().Count;

        private static bool Aparece(VisualElement e)
        {
            for (; e != null; e = e.parent)
                if (e.resolvedStyle.display == DisplayStyle.None) return false;
            return true;
        }

        private static string[] NaTela(Tela tela) => tela.Raiz.Query<TextElement>().ToList().Where(t => Aparece(t) && !string.IsNullOrEmpty(t.text)).Select(t => t.text).ToArray();

        private IEnumerator AbrirPeloMenu()
        {
            yield return _entrada.Clicar(Achar(_jogo.Menu, "album"));
            Assert.AreSame(Album, _jogo.Pilha.Topo);
            yield return null;
        }

        private int _ajuda; // o degrau a que chegou a última sexta terminada

        /// <summary>Uma sexta inteira, sem tela, entregue à tela de fim. Sem vídeo: vai direto ao resultado.</summary>
        private IEnumerator TerminarUmaSexta(int final = 0, bool cuida = true, Action<DadosDaPartida> ajustar = null)
        {
            _jogo.TelaDeFim.LerVideo = _ => null;
            if (final != 0) LogAssert.Expect(LogType.Warning, new Regex("^Vídeo não tocou"));
            var textos = TabelaDeTextos.Ler(Resources.Load<TextAsset>("Dados/textos.pt-BR").text);
            var dados = LeitorDaPartida.Ler();
            ajustar?.Invoke(dados);
            var partida = new SextaNoSave(Save, dados, textos, Modo.SemRh, 5);
            var robo = new RoboDaSexta(partida.Sexta) { Final = final, Cuida = cuida };
            var conquistas = new List<string>();
            while (!partida.Sexta.Acabou)
            {
                robo.Quadro(Passo);
                partida.Sexta.Passar(Passo);
                conquistas.AddRange(partida.Conferir());
            }
            Assert.AreEqual(final != 0 ? Desfecho.Final : cuida ? Desfecho.Empate : Desfecho.Derrota, partida.Sexta.Desfecho);
            _ajuda = partida.Sexta.DegrauDaAjuda;
            _jogo.TelaDeFim.Comecar(partida, conquistas);
            yield return Ate(() => _jogo.TelaDeFim.Agora == TelaDeFim.Parte.Resultado, "o resultado");
            yield return new WaitForSecondsRealtime(0.9f); // a espera dos botões
        }

        [UnityTest]
        public IEnumerator Vazio_SoNumerosEInterrogacoes_ENadaEntregaOsExtras()
        {
            Assert.AreEqual("0 de 20", _jogo.Menu.Raiz.Q<Label>("album-contagem").text);
            yield return AbrirPeloMenu();
            Assert.AreEqual("moldura-1", Selecao);
            CollectionAssert.AreEquivalent(new[] { "Álbum", "0 de 20", "Sem RH 0 de 10", "1. ???", "Ainda não aconteceu.", "Voltar" }.Concat(Enumerable.Range(1, 10).Select(i => i.ToString())), NaTela(Album));
            // Nem escondido: o nome e a história de um final não visto não chegam à tela.
            var tudo = string.Join("\n", Album.Raiz.Query<TextElement>().ToList().Select(t => t.text));
            StringAssert.DoesNotContain("churrasco", tudo);
            StringAssert.DoesNotContain("25", tudo);
            StringAssert.DoesNotContain("Com RH", string.Join("\n", NaTela(Album)));
            yield return _entrada.Teclar(Key.Enter);
            Assert.AreEqual("moldura-1", Selecao, "Não há o que abrir.");
            yield return _entrada.Teclar(Key.Escape);
            Assert.AreSame(_jogo.Menu, _jogo.Pilha.Topo);
            Assert.AreEqual("album", Selecao);
        }

        [UnityTest]
        public IEnumerator Teclado_AndaPelaGrade_PeloPainel_EPelosBotoes()
        {
            Save.GuardarFinal(7, Modo.SemRh);
            Save.GuardarPista(1, Modo.SemRh, new Pista { Icone = "player" });
            _jogo.Menu.Raiz.Q<Button>("jogar").Focus();
            yield return _entrada.Teclar(Key.DownArrow);
            yield return _entrada.Teclar(Key.Enter);
            Assert.AreSame(Album, _jogo.Pilha.Topo);
            Assert.AreEqual("moldura-7", Selecao, "Abre na nova.");
            Assert.AreEqual("7. Quem matou a impressora?", Texto("nome"));
            yield return _entrada.Teclar(Key.UpArrow);
            Assert.AreEqual("moldura-2", Selecao);
            Assert.AreEqual("2. ???", Texto("nome"));
            Assert.IsFalse(Aparece(Achar(Album, "rever")));
            Assert.AreEqual("", Texto("comeco"), "A história da última cheia ficou para trás.");
            yield return _entrada.Teclar(Key.LeftArrow);
            Assert.AreEqual("O jogo ao vivo pisca. Tem cheiro de brasa.", Texto("pista-texto"));
            Assert.IsTrue(Aparece(Achar(Album, "pista")));
            yield return _entrada.Teclar(Key.LeftArrow);
            yield return _entrada.Teclar(Key.UpArrow);
            Assert.AreEqual("moldura-1", Selecao);
            yield return _entrada.Teclar(Key.DownArrow);
            yield return _entrada.Teclar(Key.DownArrow);
            Assert.AreEqual("voltar", Selecao);
            yield return _entrada.Teclar(Key.UpArrow);
            Assert.AreEqual("moldura-6", Selecao);
            yield return _entrada.Teclar(Key.RightArrow);
            Assert.AreEqual("moldura-7", Selecao);
            for (var i = 0; i < 3; i++) yield return _entrada.Teclar(Key.RightArrow);
            Assert.AreEqual("moldura-10", Selecao);
            yield return _entrada.Teclar(Key.RightArrow);
            Assert.AreEqual("detalhe", Selecao);
            yield return _entrada.Teclar(Key.DownArrow);
            Assert.AreEqual("voltar", Selecao, "Moldura vazia não rola e não tem vídeo.");
            yield return _entrada.Clicar(Achar(Album, "moldura-7"));
            yield return _entrada.Teclar(Key.Enter);
            Assert.AreEqual("rever", Selecao);
            yield return _entrada.Teclar(Key.LeftArrow);
            Assert.AreEqual("voltar", Selecao);
            yield return _entrada.Teclar(Key.Enter);
            Assert.AreSame(_jogo.Menu, _jogo.Pilha.Topo);
        }

        [UnityTest]
        public IEnumerator Painel_RolaPelasSetas_AteACaraDoChefe([Values(100, 150)] int tamanho)
        {
            Opcoes.TamanhoDoTexto = tamanho;
            Save.GuardarFinal(1, Modo.SemRh);
            yield return AbrirPeloMenu();
            Achar(Album, "detalhe").Focus();
            var rolo = Album.Raiz.Q<ScrollView>("rolo");
            var chefe = Achar(Album, "chefe");
            for (var i = 0; i < 30 && Selecao == "detalhe"; i++) yield return _entrada.Teclar(Key.DownArrow);
            Assert.AreEqual("rever", Selecao);
            Assert.LessOrEqual(chefe.worldBound.yMax, rolo.contentViewport.worldBound.yMax + 1f, "O fim da história não aparece.");
            yield return _entrada.Teclar(Key.UpArrow);
            Assert.AreEqual("detalhe", Selecao);
            for (var i = 0; i < 30; i++) yield return _entrada.Teclar(Key.UpArrow);
            Assert.AreEqual(0f, rolo.scrollOffset.y);
            yield return _entrada.Teclar(Key.LeftArrow);
            Assert.AreEqual("moldura-1", Selecao);
        }

        [UnityTest]
        public IEnumerator Nova_DeixaDeSer_QuandoEAberta_EFicaNoDisco()
        {
            Save.GuardarFinal(1, Modo.SemRh);
            Save.GuardarFinal(7, Modo.SemRh);
            yield return AbrirPeloMenu();
            Assert.AreEqual("moldura-1", Selecao);
            Assert.AreEqual(2, Etiquetas, "A aberta ainda mostra a etiqueta enquanto está selecionada.");
            yield return _entrada.Clicar(Achar(Album, "moldura-7"));
            Assert.AreEqual(1, Etiquetas);
            Assert.AreEqual("7. Quem matou a impressora?", Texto("nome"));
            CollectionAssert.IsSubsetOf(new[] { "Calculadora → Impressora", "O que aconteceu", "A cara do chefe", "Choro de soluçar. Era o padrinho.", "Assistir" }, NaTela(Album));
            StringAssert.StartsWith("Visto em ", Texto("data"));
            Assert.IsNotNull(Achar(Album, "imagem").resolvedStyle.backgroundImage.texture);
            yield return _entrada.Teclar(Key.Escape);
            ServicoDeSaves.EsperarGravacao();
            StringAssert.DoesNotContain("\"nova\": true", File.ReadAllText(Path.Combine(_pasta, "save_1.json")).Split(new[] { "\"conquistas\"" }, StringSplitOptions.None)[0]);
            yield return AbrirPeloMenu();
            Assert.AreEqual(0, Etiquetas);
            Assert.AreEqual("2 de 20", Texto("contagem"));
        }

        [UnityTest]
        public IEnumerator Assistir_ViraRever_EOVideoVoltaAMesmaMoldura()
        {
            Save.GuardarFinal(1, Modo.SemRh);
            Save.GuardarFinal(7, Modo.SemRh);
            Save.VerVideo(1, Modo.SemRh);
            yield return AbrirPeloMenu();
            yield return _entrada.Clicar(Achar(Album, "moldura-7"));
            Assert.AreEqual("Assistir", Album.Raiz.Q<Button>("rever").text);
            Assert.AreEqual(1, Album.Raiz.Query(className: "album-assistir").ToList().Count);
            yield return _entrada.Clicar(Achar(Album, "rever"));
            var video = _jogo.TelaDeRever;
            Assert.AreSame(video, _jogo.Pilha.Topo);
            yield return Ate(() => video.Agora == TelaDeFim.Parte.Video && video.Tocador.Hora > 1, "o vídeo");
            yield return _entrada.Teclar(Key.Space);
            Assert.AreSame(video, _jogo.Pilha.Topo, "O que nunca foi visto não se pula.");
            yield return Ate(() => _jogo.Pilha.Topo == Album, "a volta ao álbum", 45f);
            yield return null;
            yield return null;
            Assert.IsNull(video.Tocador);
            Assert.IsTrue(Save.ViuOVideo(7, Modo.SemRh));
            Assert.AreEqual("rever", Selecao);
            Assert.AreEqual("Rever", Album.Raiz.Q<Button>("rever").text);
            Assert.AreEqual("7. Quem matou a impressora?", Texto("nome"));
            Assert.AreEqual(0, Album.Raiz.Query(className: "album-assistir").ToList().Count);

            yield return _entrada.Teclar(Key.Enter);
            yield return Ate(() => video.Agora == TelaDeFim.Parte.Video && video.Tocador.Hora > 0.5, "o vídeo de novo");
            yield return _entrada.Teclar(Key.Space);
            Assert.AreSame(Album, _jogo.Pilha.Topo, "Já visto: uma tecla pula.");
            Assert.AreEqual("7. Quem matou a impressora?", Texto("nome"));
            yield return _entrada.Teclar(Key.Escape);
            Assert.AreSame(_jogo.Menu, _jogo.Pilha.Topo);
        }

        [UnityTest]
        public IEnumerator PelaTelaDeFim_AbreNaMolduraNova_ReVe_EVoltaAoResultado()
        {
            Save.GuardarFinal(1, Modo.SemRh); // outra nova, de antes
            yield return TerminarUmaSexta(7);
            yield return _entrada.Clicar(Achar(_jogo.TelaDeFim, "album"));
            Assert.AreSame(Album, _jogo.Pilha.Topo);
            Assert.AreEqual("moldura-7", Selecao);
            yield return _entrada.Teclar(Key.Enter);
            Save.VerVideo(7, Modo.SemRh);
            yield return _entrada.Teclar(Key.Enter);
            Assert.AreSame(_jogo.TelaDeRever, _jogo.Pilha.Topo);
            yield return Ate(() => _jogo.TelaDeRever.Agora == TelaDeFim.Parte.Video && _jogo.TelaDeRever.Tocador.Hora > 0.5, "o vídeo");
            yield return _entrada.Teclar(Key.Space);
            Assert.AreSame(Album, _jogo.Pilha.Topo);
            Assert.AreEqual("7. Quem matou a impressora?", Texto("nome"));
            yield return _entrada.Teclar(Key.Escape);
            Assert.AreSame(_jogo.TelaDeFim, _jogo.Pilha.Topo);
            Assert.AreEqual("album", Selecao);
            CollectionAssert.IsSubsetOf(new[] { "FINAL 7", "Quem matou a impressora?", "Moldura nova: 2 de 20" }, NaTela(_jogo.TelaDeFim));
            yield return _entrada.Clicar(Achar(_jogo.TelaDeFim, "menu"));
            Assert.AreSame(_jogo.Menu, _jogo.Pilha.Topo);
        }

        [UnityTest]
        public IEnumerator Empate_AbreNaMolduraDaPista()
        {
            yield return TerminarUmaSexta();
            var pista = _jogo.TelaDeFim.Raiz.Q<Label>("pista-texto").text;
            yield return _entrada.Clicar(Achar(_jogo.TelaDeFim, "album"));
            Assert.AreEqual("moldura-" + _jogo.TelaDeFim.Moldura, Selecao);
            Assert.AreEqual(pista, Texto("pista-texto"));
            Assert.IsTrue(Aparece(Achar(Album, "pista")));
        }

        [UnityTest]
        public IEnumerator Derrota_SemAAjuda_SoAPrimeiraDoSaveMostraAPista_EComElaMostra()
        {
            // A barra enche antes das 13h, quando a ajuda ainda não começou.
            Action<DadosDaPartida> depressa = dados => dados.Numeros.Travamento.SegundosPorPonto = 0.1f;
            yield return TerminarUmaSexta(cuida: false, ajustar: depressa);
            Assert.AreEqual(0, _ajuda);
            Assert.IsTrue(Aparece(Achar(_jogo.TelaDeFim, "derrota-pista")));
            var pista = _jogo.TelaDeFim.Raiz.Q<Label>("derrota-pista-texto").text;
            StringAssert.Contains("pisca", pista);
            CollectionAssert.Contains(NaTela(_jogo.TelaDeFim), "Anotado na moldura.");
            yield return _entrada.Teclar(Key.Escape);
            yield return AbrirPeloMenu();
            Assert.IsTrue(Album.Raiz.Query(className: "album-lupa").ToList().Count == 1, "A pista também está na moldura.");
            yield return _entrada.Teclar(Key.Escape);

            yield return TerminarUmaSexta(cuida: false, ajustar: depressa);
            Assert.AreEqual(0, _ajuda);
            Assert.IsFalse(Aparece(Achar(_jogo.TelaDeFim, "derrota-pista")));
            CollectionAssert.DoesNotContain(NaTela(_jogo.TelaDeFim), "Anotado na moldura.");
            CollectionAssert.DoesNotContain(NaTela(_jogo.TelaDeFim), pista);
            yield return _entrada.Teclar(Key.Escape);

            yield return TerminarUmaSexta(cuida: false); // no ritmo de verdade, a barra só enche depois que a ajuda começou
            Assert.Greater(_ajuda, 0);
            Assert.IsTrue(Aparece(Achar(_jogo.TelaDeFim, "derrota-pista")));
            CollectionAssert.Contains(NaTela(_jogo.TelaDeFim), "Anotado na moldura.");
        }

        [UnityTest]
        public IEnumerator ComRh_GanhaAba_QuandoTemHistoria()
        {
            Album.Historias = HistoriasDosFinais.Ler("{ \"semRh\": {}, \"comRh\": { \"7\": { \"comeco\": \"a\", \"meio\": \"b\", \"fim\": \"c\", \"chefe\": \"d\" } } }");
            Save.GuardarFinal(1, Modo.SemRh);
            Save.GuardarFinal(7, Modo.ComRh);
            yield return AbrirPeloMenu();
            Assert.AreEqual("moldura-1", Selecao);
            CollectionAssert.IsSubsetOf(new[] { "Sem RH 1 de 10", "Com RH 1 de 10", "2 de 20" }, NaTela(Album));
            yield return _entrada.Teclar(Key.UpArrow);
            Assert.AreEqual("aba-sem-rh", Selecao);
            yield return _entrada.Teclar(Key.RightArrow);
            Assert.AreEqual("aba-com-rh", Selecao);
            yield return _entrada.Teclar(Key.Enter);
            Assert.AreEqual("aba-com-rh", Selecao, "Trocar de aba não tira a seleção dela.");
            Assert.AreEqual("a", Texto("comeco"));
            yield return _entrada.Teclar(Key.DownArrow);
            Assert.AreEqual("moldura-7", Selecao);
        }

        [UnityTest]
        public IEnumerator SemSaveQueAbra_MandaEscolherOutro()
        {
            UnityEngine.Object.Destroy(_jogo.gameObject);
            yield return null;
            ServicoDeSaves.EsperarGravacao();
            File.WriteAllText(Path.Combine(_pasta, "save_1.json"), "{ \"versao\": 999 }");
            LogAssert.Expect(LogType.Warning, "Save 1: MaisNovo.");
#if UNITY_EDITOR
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/SegueEmAnexo/Jogo/Jogo.unity", new LoadSceneParameters(LoadSceneMode.Single));
#endif
            _jogo = UnityEngine.Object.FindAnyObjectByType<JogoEmCena>();
            yield return Ate(() => _jogo.Raiz != null, "a interface");
            yield return _entrada.Teclar(Key.Escape);
            yield return Ate(() => _jogo.Pilha.Topo == _jogo.Menu, "o menu");
            yield return null;
            yield return _entrada.Clicar(Achar(_jogo.Menu, "album"));
            Assert.AreSame(_jogo.JanelaDeSaves, _jogo.Pilha.Topo);
        }

        [UnityTest]
        public IEnumerator Textos_Cabem([Values(100, 125, 150)] int tamanho)
        {
            Opcoes.TamanhoDoTexto = tamanho;
            Save.GuardarAchado("bolo"); // o menu com todos os botões
            Save.GuardarFinal(1, Modo.SemRh);
            Save.GuardarFinal(7, Modo.SemRh);
            Save.GuardarPista(3, Modo.SemRh, new Pista { Icone = "clipe" });
            _jogo.Menu.Mostrar();
            yield return Conferir(_jogo.Menu);
            Assert.LessOrEqual(Achar(_jogo.Menu, "sair").worldBound.yMax, Achar(_jogo.Menu, "barra").worldBound.yMin + 1f, "O último botão entra na barra.");
            yield return AbrirPeloMenu();
            foreach (var moldura in new[] { 1, 7, 2 })
            {
                Achar(Album, "moldura-" + moldura).Focus();
                yield return Conferir(Album);
            }
            // As dez histórias, mesmo as de finais que ainda não têm pasta.
            for (var i = 1; i <= 10; i++) Save.GuardarFinal(i, Modo.SemRh);
            Save.GuardarFinal(1, Modo.ComRh);
            Album.Historias = HistoriasDosFinais.Ler(Resources.Load<TextAsset>("Dados/historias.pt-BR").text.TrimEnd().TrimEnd('}') + ", \"comRh\": { \"1\": { \"comeco\": \"a\", \"meio\": \"b\", \"fim\": \"c\", \"chefe\": \"d\" } } }");
            _jogo.Pilha.Fechar(Album);
            yield return AbrirPeloMenu();
            for (var i = 1; i <= 10; i++)
            {
                Achar(Album, "moldura-" + i).Focus();
                yield return Conferir(Album);
            }
            _jogo.Pilha.Fechar(Album);
        }

        [UnityTest]
        public IEnumerator Derrota_ComPista_CabeNaTela([Values(100, 150)] int tamanho)
        {
            Opcoes.TamanhoDoTexto = tamanho;
            yield return TerminarUmaSexta(cuida: false);
            yield return Conferir(_jogo.TelaDeFim);
            Assert.LessOrEqual(Achar(_jogo.TelaDeFim, "derrota-menu").worldBound.yMax, _jogo.Raiz.worldBound.yMax);
            Assert.GreaterOrEqual(_jogo.TelaDeFim.Raiz.Q(className: "fim-carta").worldBound.yMin, 0f);
        }

        private IEnumerator Conferir(Tela tela)
        {
            for (var i = 0; i < 4; i++) yield return null;
            foreach (var texto in tela.Raiz.Query<TextElement>().ToList().Where(t => Aparece(t) && !string.IsNullOrEmpty(t.text) && !t.ClassListContains("etiqueta-nova"))) // a etiqueta sai da moldura de propósito
            {
                var cabe = texto.contentRect;
                var pede = texto.MeasureTextSize(texto.text, cabe.width, VisualElement.MeasureMode.AtMost, 0f, VisualElement.MeasureMode.Undefined);
                var livre = texto.resolvedStyle.whiteSpace == WhiteSpace.NoWrap ? texto.MeasureTextSize(texto.text, 0f, VisualElement.MeasureMode.Undefined, 0f, VisualElement.MeasureMode.Undefined).x : pede.x;
                Assert.LessOrEqual(livre, cabe.width + 1.5f, "largura: " + texto.text);
                Assert.LessOrEqual(pede.y, texto.layout.height + 1.5f, "altura: " + texto.text);
                var rolo = texto.GetFirstAncestorOfType<ScrollView>();
                var dentro = (rolo?.contentViewport ?? texto.parent).worldBound;
                Assert.LessOrEqual(texto.worldBound.xMax, dentro.xMax + 2f, "sai para o lado: " + texto.text);
                if (rolo == null) Assert.LessOrEqual(texto.worldBound.yMax, dentro.yMax + 2f, "sai da caixa: " + texto.text);
            }
        }
    }
}
