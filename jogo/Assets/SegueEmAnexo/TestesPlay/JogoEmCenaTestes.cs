using System;
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace SegueEmAnexo.Testes
{
    /// <summary>
    /// A cena inteira, com teclado e mouse passando pelo Input System. Saves, opções e tela são de mentira: nada toca nos de quem roda.
    /// </summary>
    public class JogoEmCenaTestes
    {
        private JogoEmCena _jogo;
        private EntradaDeMentira _entrada;
        private InterfaceSemFoco _semFoco;
        private string _pasta;
        private float _volume;
        private bool _fechou;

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
            _fechou = false;
            yield return AbrirCena();
        }

        [UnityTearDown]
        public IEnumerator Fechar()
        {
            _entrada.Dispose();
            _semFoco.Dispose();
            if (_jogo != null) UnityEngine.Object.Destroy(_jogo.gameObject);
            yield return null;
            ServicoDeSaves.Pasta = null;
            Opcoes.Armario = null;
            TelaDoJogo.Controle = null;
            TelaDoJogo.SempreAndando = false;
            AudioListener.volume = _volume;
            AudioListener.pause = false;
            Directory.Delete(_pasta, true);
        }

        private IEnumerator AbrirCena()
        {
#if UNITY_EDITOR
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/SegueEmAnexo/Jogo/Jogo.unity", new LoadSceneParameters(LoadSceneMode.Single));
#endif
            _jogo = UnityEngine.Object.FindAnyObjectByType<JogoEmCena>();
            _jogo.Fechar = () => _fechou = true;
            yield return Ate(() => _jogo.Raiz != null, "a interface");
        }

        private IEnumerator IrAoMenu()
        {
            yield return _entrada.Teclar(Key.Escape);
            yield return Ate(() => _jogo.Pilha.Topo == _jogo.Menu, "o menu");
            yield return null;
        }

        private static IEnumerator Ate(Func<bool> pronto, string oque, float limite = 10f)
        {
            var fim = Time.realtimeSinceStartup + limite;
            while (!pronto() && Time.realtimeSinceStartup < fim) yield return null;
            Assert.IsTrue(pronto(), "Não chegou: " + oque);
        }

        private static VisualElement Achar(Tela tela, string nome) => tela.Raiz.Q(nome);
        private string Selecao => (_jogo.Raiz.focusController.focusedElement as VisualElement)?.name;
        private string Arquivo(int save) => Path.Combine(_pasta, $"save_{save}.json");

        [UnityTest]
        public IEnumerator Abertura_InteiraSoNaPrimeiraVez_EUmToquePassaUmQuadro()
        {
            Assert.AreEqual(TelaDaAbertura.Parte.Logo, _jogo.TelaDaAbertura.Agora, "Já vista: só o logo.");
            yield return IrAoMenu();

            _jogo.ReverAbertura();
            Assert.AreEqual(TelaDaAbertura.Parte.Avisos, _jogo.TelaDaAbertura.Agora);
            for (var i = 0; i < 4; i++)
            {
                Assert.AreEqual(i, _jogo.TelaDaAbertura.Aviso);
                yield return new WaitForSecondsRealtime(0.3f);
                yield return _entrada.Teclar(Key.Space);
                yield return new WaitForSecondsRealtime(0.1f);
            }
            Assert.AreEqual(TelaDaAbertura.Parte.Logo, _jogo.TelaDaAbertura.Agora);
            yield return Ate(() => _jogo.Pilha.Topo == _jogo.Menu, "o menu, sozinho");
        }

        [UnityTest]
        public IEnumerator Abertura_OToqueQuePulaNaoApertaJogar()
        {
            yield return new WaitForSecondsRealtime(0.3f);
            yield return _entrada.Teclar(Key.Enter);
            yield return _entrada.Teclar(Key.Enter);
            yield return Ate(() => _jogo.Pilha.Topo == _jogo.Menu, "o menu");
            yield return new WaitForSecondsRealtime(0.3f);
            Assert.AreSame(_jogo.Menu, _jogo.Pilha.Topo);
        }

        [UnityTest]
        public IEnumerator Menu_ComecaEmJogar_CriaOPrimeiroSave_EEscNaoFecha()
        {
            yield return IrAoMenu();
            Assert.AreEqual("jogar", Selecao);
            ServicoDeSaves.EsperarGravacao();
            Assert.IsTrue(File.Exists(Arquivo(1)));
            yield return _entrada.Teclar(Key.Escape);
            Assert.IsFalse(_fechou);
            yield return _entrada.Clicar(Achar(_jogo.Menu, "sair"));
            Assert.IsTrue(_fechou);
        }

        [UnityTest]
        public IEnumerator SoComOTeclado_ChegaEmTodosOsBotoesDoMenu()
        {
            yield return IrAoMenu();
            var vistos = new System.Collections.Generic.HashSet<string>();
            for (var i = 0; i < 8; i++)
            {
                vistos.Add(Selecao);
                yield return _entrada.Teclar(Key.Tab);
            }
            CollectionAssert.IsSupersetOf(vistos, new[] { "jogar", "conquistas", "opcoes", "sair", "trocar-save", "creditos" });
        }

        [UnityTest]
        public IEnumerator Janelas_AbremComSelecao_EscFecha_ESelecaoVoltaAoBotao()
        {
            yield return IrAoMenu();
            foreach (var (botao, tela) in new (string, Tela)[] { ("conquistas", _jogo.JanelaDeConquistas), ("opcoes", _jogo.JanelaDeOpcoes), ("trocar-save", _jogo.JanelaDeSaves), ("creditos", _jogo.JanelaDeCreditos) })
            {
                yield return _entrada.Clicar(Achar(_jogo.Menu, botao));
                Assert.AreSame(tela, _jogo.Pilha.Topo);
                Assert.IsNotNull(Selecao, botao);
                yield return _entrada.Clicar(Achar(_jogo.Menu, "sair")); // atrás da janela
                Assert.IsFalse(_fechou, "Um botão de trás recebeu o clique.");
                yield return _entrada.Teclar(Key.Escape);
                Assert.AreSame(_jogo.Menu, _jogo.Pilha.Topo);
                Assert.AreEqual(botao, Selecao);
            }
        }

        [UnityTest]
        public IEnumerator Achados_SoApareceDepoisDoPrimeiro()
        {
            yield return IrAoMenu();
            Assert.AreEqual(DisplayStyle.None, Achar(_jogo.Menu, "achados").resolvedStyle.display);
            ServicoDeSaves.Atual.GuardarAchado("bolo");
            _jogo.Menu.Mostrar();
            yield return null;
            Assert.AreEqual(DisplayStyle.Flex, Achar(_jogo.Menu, "achados").resolvedStyle.display);
        }

        [UnityTest]
        public IEnumerator Opcoes_ValemNaHora_ERestaurarSoMexeNaAba()
        {
            yield return IrAoMenu();
            yield return _entrada.Clicar(Achar(_jogo.Menu, "opcoes"));
            yield return _entrada.Teclar(Key.DownArrow);
            Assert.AreEqual("volume-geral", Selecao);
            yield return _entrada.Teclar(Key.RightArrow);
            Assert.AreEqual(9, Opcoes.VolumeDe(Volume.Geral));
            yield return _entrada.Clicar(Achar(_jogo.JanelaDeOpcoes, "aba-conforto"));
            yield return _entrada.Clicar(Achar(_jogo.JanelaDeOpcoes, "tamanho-do-texto").Q(className: "seta-direita"));
            Assert.AreEqual(125, Opcoes.TamanhoDoTexto);
            Assert.IsTrue(_jogo.Raiz.ClassListContains("texto-125"));
            yield return _entrada.Clicar(Achar(_jogo.JanelaDeOpcoes, "restaurar"));
            Assert.AreEqual(100, Opcoes.TamanhoDoTexto);
            Assert.AreEqual(9, Opcoes.VolumeDe(Volume.Geral));
        }

        [UnityTest]
        public IEnumerator Resolucao_EsperaAplicar_EEscNaPerguntaDesfaz()
        {
            yield return IrAoMenu();
            yield return _entrada.Clicar(Achar(_jogo.Menu, "opcoes"));
            yield return _entrada.Clicar(Achar(_jogo.JanelaDeOpcoes, "aba-tela"));
            var controle = TelaDoJogo.Controle;
            var antes = controle.Confirmada;
            Assert.IsFalse(Achar(_jogo.JanelaDeOpcoes, "aplicar").enabledSelf);
            yield return _entrada.Clicar(Achar(_jogo.JanelaDeOpcoes, "resolucao").Q(className: "seta-direita"));
            Assert.IsFalse(controle.EmTeste, "A tela mudou sem Aplicar.");
            yield return _entrada.Clicar(Achar(_jogo.JanelaDeOpcoes, "aplicar"));
            Assert.IsTrue(controle.EmTeste);
            Assert.AreEqual("seguro", Selecao);
            yield return _entrada.Teclar(Key.Escape);
            Assert.IsFalse(controle.EmTeste);
            Assert.AreEqual(antes, controle.Confirmada);

            yield return _entrada.Clicar(Achar(_jogo.JanelaDeOpcoes, "modo").Q(className: "seta-direita"));
            yield return _entrada.Clicar(Achar(_jogo.Pergunta, "outro"));
            Assert.IsTrue(controle.Confirmada.EmJanela, "Ficou bom não guardou.");
        }

        [UnityTest]
        public IEnumerator Saves_TrocarCriaNoDisco_EApagarSoDepoisDaPergunta()
        {
            yield return IrAoMenu();
            yield return _entrada.Clicar(Achar(_jogo.Menu, "trocar-save"));
            yield return _entrada.Clicar(Achar(_jogo.JanelaDeSaves, "usar-3"));
            Assert.AreSame(_jogo.Menu, _jogo.Pilha.Topo);
            Assert.AreEqual(3, ServicoDeSaves.Atual.Numero);
            Assert.AreEqual(3, Opcoes.UltimoSave);
            ServicoDeSaves.EsperarGravacao();
            Assert.IsTrue(File.Exists(Arquivo(3)));

            yield return _entrada.Clicar(Achar(_jogo.Menu, "trocar-save"));
            yield return _entrada.Clicar(Achar(_jogo.JanelaDeSaves, "apagar-3"));
            Assert.AreEqual("seguro", Selecao);
            yield return _entrada.Teclar(Key.Enter);
            Assert.IsTrue(File.Exists(Arquivo(3)), "Manter apagou.");
            yield return _entrada.Clicar(Achar(_jogo.JanelaDeSaves, "apagar-3"));
            yield return _entrada.Clicar(Achar(_jogo.Pergunta, "outro"));
            Assert.IsFalse(File.Exists(Arquivo(3)));
            Assert.IsTrue(File.Exists(Arquivo(1)));
        }

        [UnityTest]
        public IEnumerator SaveDeVersaoMaisNova_NaoAbre_EJogarMandaEscolherOutro()
        {
            UnityEngine.Object.Destroy(_jogo.gameObject);
            yield return null;
            ServicoDeSaves.EsperarGravacao();
            const string novo = "{ \"versao\": 999 }";
            File.WriteAllText(Arquivo(1), novo);
            LogAssert.Expect(LogType.Warning, "Save 1: MaisNovo.");
            yield return AbrirCena();
            yield return IrAoMenu();
            Assert.IsNull(ServicoDeSaves.Atual);
            yield return _entrada.Clicar(Achar(_jogo.Menu, "jogar"));
            Assert.AreSame(_jogo.JanelaDeSaves, _jogo.Pilha.Topo);
            Assert.IsNull(Achar(_jogo.JanelaDeSaves, "usar-1"));
            Assert.AreEqual(novo, File.ReadAllText(Arquivo(1)));
        }

        [UnityTest]
        public IEnumerator FalhaAoGravar_Pergunta_ETentarDeNovoGrava()
        {
            yield return IrAoMenu();
            ServicoDeSaves.EsperarGravacao();
            var trava = Arquivo(1) + ".tmp";
            Directory.CreateDirectory(trava);
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("^Save 1 não gravado"));
            ServicoDeSaves.Atual.GuardarFinal(1, Modo.SemRh);
            _jogo.Gravar();
            yield return Ate(() => _jogo.Pilha.Topo == _jogo.Pergunta, "a pergunta");
            Directory.Delete(trava);
            yield return _entrada.Clicar(Achar(_jogo.Pergunta, "outro"));
            ServicoDeSaves.EsperarGravacao();
            StringAssert.Contains("churrasco", File.ReadAllText(Arquivo(1)));
            Assert.AreSame(_jogo.Menu, _jogo.Pilha.Topo);
        }

        [UnityTest]
        public IEnumerator Conquistas_SetasPassamPorTodas_EAsNovasDeixamDeSer()
        {
            yield return IrAoMenu();
            ServicoDeSaves.Atual.GuardarFinal(7, Modo.SemRh);
            yield return _entrada.Clicar(Achar(_jogo.Menu, "conquistas"));
            var janela = _jogo.JanelaDeConquistas.Raiz;
            Assert.AreEqual(38, janela.Query(className: "medalha").ToList().Count);
            Assert.AreEqual(2, janela.Query(className: "etiqueta-nova").ToList().Count);
            Assert.IsFalse(janela.Query<Label>().ToList().Any(l => l.text.Contains("25")), "A tela entregou quantos finais existem.");
            for (var i = 0; i < 20 && Selecao != "voltar"; i++) yield return _entrada.Teclar(Key.DownArrow);
            Assert.AreEqual("voltar", Selecao);
            Assert.AreEqual("???", janela.Q<Label>("nome").text, "A última é uma secreta.");
            yield return _entrada.Teclar(Key.Escape);
            yield return _entrada.Clicar(Achar(_jogo.Menu, "conquistas"));
            Assert.AreEqual(0, janela.Query(className: "etiqueta-nova").ToList().Count);
        }

        [UnityTest]
        public IEnumerator Jogar_PassaPelaTelaAzul_EParaNaProvisoria()
        {
            yield return IrAoMenu();
            Assert.IsFalse(ServicoDeSaves.Atual.JaJogou);
            yield return _entrada.Teclar(Key.Enter);
            Assert.AreSame(_jogo.TelaAzul, _jogo.Pilha.Topo);
            yield return Ate(() => _jogo.Pilha.Topo == _jogo.TelaProvisoria, "a tela provisória");
            Assert.IsTrue(ServicoDeSaves.Atual.JaJogou);
            Assert.AreEqual("menu", Selecao);
            yield return _entrada.Teclar(Key.Enter);
            Assert.AreSame(_jogo.Menu, _jogo.Pilha.Topo);
        }

        [UnityTest]
        public IEnumerator TelaAzul_SoPulaDepoisDeCarregar_EOToqueNaoChegaAPartida()
        {
            yield return IrAoMenu();
            var carga = new CarregamentoDeMentira { Andamento = 0.5f };
            _jogo.Carregar = () => carga;
            yield return _entrada.Clicar(Achar(_jogo.Menu, "jogar"));
            yield return new WaitForSecondsRealtime(0.4f);
            yield return _entrada.Teclar(Key.Space);
            Assert.IsFalse(_jogo.TelaAzul.Conta.Terminou);
            carga.Andamento = 1f;
            yield return null;
            yield return _entrada.Teclar(Key.Enter);
            yield return _entrada.Teclar(Key.Enter);
            yield return Ate(() => _jogo.Pilha.Topo == _jogo.TelaProvisoria, "a tela provisória", 2f);
            yield return new WaitForSecondsRealtime(0.3f);
            Assert.AreSame(_jogo.TelaProvisoria, _jogo.Pilha.Topo, "O toque que pulou apertou um botão da partida.");
        }

        [UnityTest]
        public IEnumerator TelaAzul_SeFalhar_SaiEPergunta_ETentarDeNovoFunciona()
        {
            yield return IrAoMenu();
            var carga = new CarregamentoDeMentira { Falhou = true };
            _jogo.Carregar = () => carga;
            yield return _entrada.Clicar(Achar(_jogo.Menu, "jogar"));
            yield return Ate(() => _jogo.Pilha.Topo == _jogo.Pergunta, "a pergunta");
            Assert.IsFalse(_jogo.Pilha.Tem(_jogo.TelaAzul));
            carga.Falhou = false;
            carga.Andamento = 1f;
            yield return _entrada.Clicar(Achar(_jogo.Pergunta, "outro"));
            yield return Ate(() => _jogo.Pilha.Topo == _jogo.TelaProvisoria, "a tela provisória");
        }

        [UnityTest]
        public IEnumerator Textos_CabemNasTelas([Values(100, 150)] int tamanho)
        {
            Opcoes.TamanhoDoTexto = tamanho;
            yield return IrAoMenu();
            foreach (var tela in new Tela[] { _jogo.Menu, _jogo.JanelaDeConquistas, _jogo.JanelaDeOpcoes, _jogo.JanelaDeSaves, _jogo.JanelaDeCreditos })
            {
                if (tela != _jogo.Menu) _jogo.Pilha.Abrir(tela);
                for (var i = 0; i < (tela == _jogo.JanelaDeOpcoes ? 4 : 1); i++)
                {
                    if (tela == _jogo.JanelaDeOpcoes) _jogo.JanelaDeOpcoes.Escolher((AbaDeOpcoes)i);
                    yield return null;
                    yield return null;
                    foreach (var texto in tela.Raiz.Query<TextElement>().ToList().Where(t => !string.IsNullOrEmpty(t.text) && Visivel(t)))
                    {
                        var cabe = texto.contentRect;
                        var pede = texto.MeasureTextSize(texto.text, cabe.width, VisualElement.MeasureMode.AtMost, 0f, VisualElement.MeasureMode.Undefined);
                        var livre = texto.resolvedStyle.whiteSpace == WhiteSpace.NoWrap ? texto.MeasureTextSize(texto.text, 0f, VisualElement.MeasureMode.Undefined, 0f, VisualElement.MeasureMode.Undefined).x : pede.x;
                        Assert.LessOrEqual(livre, cabe.width + 1.5f, $"{tela.GetType().Name}, largura: {texto.text}");
                        Assert.LessOrEqual(pede.y, texto.layout.height + 1.5f, $"{tela.GetType().Name}, altura: {texto.text}");
                    }
                    var painel = tela.Raiz.Query(className: "painel").ToList().FirstOrDefault(Visivel);
                    if (painel != null) Assert.LessOrEqual(painel.Children().Max(c => c.worldBound.yMax), painel.parent.worldBound.yMax + 1f, $"Aba {i} passa da janela.");
                }
                if (tela != _jogo.Menu) _jogo.Pilha.Fechar(tela);
            }
        }

        private static bool Visivel(VisualElement e)
        {
            for (var p = e; p != null; p = p.parent)
                if (p.resolvedStyle.display == DisplayStyle.None) return false;
            return e.resolvedStyle.visibility == Visibility.Visible;
        }
    }
}
