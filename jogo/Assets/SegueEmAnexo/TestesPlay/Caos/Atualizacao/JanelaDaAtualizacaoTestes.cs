#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;
using UnityEngine.TestTools.Constraints;
using UnityEngine.UIElements;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace SegueEmAnexo.Testes
{
    /// <summary>A janela com teclado e mouse de verdade para a Unity: os eventos entram pelo Input System.</summary>
    public class JanelaDaAtualizacaoTestes
    {
        private const string Marcador = "xqzjkwvy";
        private const string Interface = "Assets/SegueEmAnexo/Jogo/";

        private sealed class Situacao : ISituacaoDaSexta
        {
            public double Hora { get; set; }
            public bool IconeNaMaoOuNoAr => false;
            public double DesdeOAcerto => double.PositiveInfinity;
            public double Travamento => 0;
            public bool TelaApagada => false;
            public bool Video => false;
            public bool ArremessouAlgo => true;
            public bool Feriado => false;
            public int FinalExtra => 0;
        }

        private GameObject _objeto;
        private VisualElement _raiz;
        private TextField _campoDeTras;
        private EntradaDeMentira _entrada;
        private InterfaceSemFoco _semFoco;
        private JanelaDaAtualizacao _janela;
        private AtualizacaoDoSistema _nucleo;
        private MemoriaDaAtualizacao _memoria;
        private Situacao _situacao;
        private int _teclasQuePassaram;
        private readonly StringBuilder _log = new StringBuilder();
        private readonly List<AcontecimentoDaAtualizacao> _acontecimentos = new List<AcontecimentoDaAtualizacao>();

        [UnitySetUp]
        public IEnumerator Abrir()
        {
            Opcoes.Armario = new ArmarioNaMemoria();
            _objeto = new GameObject("Painel");
            _objeto.SetActive(false);
            var painel = _objeto.AddComponent<PanelRenderer>();
            painel.panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(Interface + "Interface/Painel.asset");
            painel.visualTreeAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(Interface + "Caos/Atualizacao/Atualizacao.uxml");
            painel.RegisterUIReloadCallback((_, raiz, _) => _raiz = raiz);
            _objeto.SetActive(true);
            for (var i = 0; i < 60 && _raiz == null; i++) yield return null;
            Assert.IsNotNull(_raiz, "a interface não carregou");
            _raiz.style.width = 1920;
            _raiz.style.height = 1080;
            _raiz.Insert(0, _campoDeTras = new TextField()); // como se fosse o e-mail, com o foco
            _campoDeTras.RegisterCallback<KeyDownEvent>(_ => _teclasQuePassaram++, TrickleDown.TrickleDown);
            _entrada = new EntradaDeMentira();
            _semFoco = new InterfaceSemFoco();
            _janela = new JanelaDaAtualizacao(_raiz, _raiz);
            _log.Clear();
            Application.logMessageReceived += Ouvir;
        }

        [TearDown]
        public void Fechar()
        {
            Application.logMessageReceived -= Ouvir;
            _janela.Dispose();
            _entrada.Dispose();
            _semFoco.Dispose();
            UnityEngine.Object.Destroy(_objeto);
            _raiz = null;
        }

        private void Ouvir(string mensagem, string pilha, LogType tipo) => _log.AppendLine(mensagem);

        private void Marcar(FormaDaAtualizacao forma, bool rara = false, SistemaDoPc sistema = default)
        {
            _situacao = new Situacao();
            _memoria = new MemoriaDaAtualizacao();
            _acontecimentos.Clear();
            _teclasQuePassaram = 0;
            _nucleo = new AtualizacaoDoSistema(DadosDaAtualizacao.Ler(Resources.Load<TextAsset>("Dados/atualizacao").text), _memoria, _situacao,
                new[] { new AtualizacaoMarcada { Sistema = sistema, Forma = forma, Rara = rara, Hora = 0, Prazo = 60 } }, 7);
            _janela.Ligar(_nucleo);
        }

        // Sempre dois passos por quadro: o resultado não depende da velocidade do PC.
        private void Quadro()
        {
            _janela.LerEntrada();
            for (var i = 0; i < 2; i++)
            {
                _situacao.Hora += 1.0 / 120;
                _nucleo.Passo(1.0 / 120);
            }
            _janela.Atualizar(1f / 60f);
            while (_nucleo.TentarLer(out var a)) _acontecimentos.Add(a);
        }

        private IEnumerator Quadros(int quantos)
        {
            for (var i = 0; i < quantos; i++)
            {
                yield return null;
                Quadro();
            }
        }

        private IEnumerator Junto(IEnumerator entrada)
        {
            // O que a entrada espera de quadros, a partida anda.
            while (entrada.MoveNext())
            {
                if (entrada.Current is IEnumerator dentro) yield return Junto(dentro);
                else
                {
                    yield return null;
                    Quadro();
                }
            }
        }

        // A tecla e o caractere, pelo Input System. O UI Toolkit lê as teclas direto do sistema, que o teste não imita: o evento dele vai à mão,
        // e para o pior lugar, o campo de texto de trás.
        private IEnumerator Tecla(char letra)
        {
            InputSystem.QueueTextEvent(Keyboard.current, letra);
            foreach (var (caractere, codigo) in new[] { ('\0', KeyCode.A + (letra - 'a')), (letra, KeyCode.None) })
            {
                using var evento = KeyDownEvent.GetPooled(caractere, codigo, EventModifiers.None);
                evento.target = _campoDeTras.Q<TextElement>();
                _campoDeTras.SendEvent(evento);
            }
            yield return _entrada.Teclar(Key.A + (letra - 'a'));
        }

        private IEnumerator Digitar(string texto)
        {
            _campoDeTras.Focus();
            yield return Quadros(200); // 3 s de aviso, a abertura e os 0,5 s de tecla morta
            yield return Quadros(30);
            Assert.IsTrue(_nucleo.Aberta);
            while (_nucleo.Aberta && _nucleo.Senha != EstadoDaSenha.Aceita)
            {
                foreach (var letra in texto)
                {
                    yield return Junto(Tecla(letra));
                }
            }
        }

        [UnityTest]
        public IEnumerator SequenciaMarcadora_NaoApareceEmLogNemEmEstado()
        {
            Marcar(FormaDaAtualizacao.Senha);
            yield return Digitar(Marcador);
            Assert.AreEqual(3, _nucleo.Tentativas, "as teclas não chegaram à senha");
            var comMarcador = Estado();
            var teclas = _teclasQuePassaram;

            StringAssert.DoesNotContain(Marcador, _log.ToString());
            StringAssert.DoesNotContain(Marcador, comMarcador);
            for (var i = 0; i + 3 <= Marcador.Length; i++) StringAssert.DoesNotContain(Marcador.Substring(i, 3), _log + comMarcador, "nem um pedaço");
            Assert.AreEqual("", _campoDeTras.value, "a tecla da senha virou texto");
            Assert.AreEqual(0, teclas, "uma tecla passou da janela para trás");

            // Outra sequência, mesma semente: tudo que o jogo guarda fica igual. Então ele não guarda nada que dependa da tecla.
            Marcar(FormaDaAtualizacao.Senha);
            yield return Digitar("aaaaaaaa");
            Assert.AreEqual(comMarcador, Estado());
        }

        // A prova de que o teste de cima vê alguma coisa: sem a janela, a mesma digitação chega ao campo de trás.
        [UnityTest]
        public IEnumerator SemJanela_AMesmaSequencia_ChegaAoCampoDeTras()
        {
            Marcar(FormaDaAtualizacao.Senha);
            _campoDeTras.Focus();
            yield return null;
            foreach (var letra in Marcador)
            {
                yield return Tecla(letra);
            }
            Assert.AreEqual(Marcador, _campoDeTras.value, $"teclas: {_teclasQuePassaram}, foco: {_raiz.focusController.focusedElement}");
        }

        [Test]
        public void NenhumaClasse_TemOndeGuardarUmaTecla()
        {
            var proibidos = new[] { typeof(char), typeof(char[]), typeof(StringBuilder), typeof(Key), typeof(KeyCode), typeof(KeyDownEvent), typeof(TextField) };
            var classes = new[] { typeof(AtualizacaoDoSistema), typeof(JanelaDaAtualizacao) }.SelectMany(t => t.Assembly.GetTypes())
                .Where(t => (t.FullName ?? "").Contains("Atualizacao") || t.Name == "TeclaQualquer" || t.DeclaringType == typeof(JanelaDaAtualizacao)).ToList();
            Assert.Greater(classes.Count, 10);
            foreach (var classe in classes)
                foreach (var campo in classe.GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                    CollectionAssert.DoesNotContain(proibidos, campo.FieldType, classe.Name + "." + campo.Name);
        }

        [UnityTest]
        public IEnumerator MousePuxaABarra_EmDobro()
        {
            Marcar(FormaDaAtualizacao.Espera);
            yield return Quadros(230);
            Assert.IsTrue(_nucleo.Aberta);
            var barra = _janela.Dono.Q("barra");
            var area = barra.worldBound;
            var arrasto = _entrada.Arrastar(barra, new Vector2(area.x + 100f, area.center.y), new Vector2(area.xMax, area.center.y));
            for (var passo = 0; arrasto.MoveNext(); passo++)
            {
                if (passo == 4)
                {
                    var antes = _nucleo.Andamento;
                    yield return Quadros(60);
                    Assert.AreEqual(0.25, _nucleo.Andamento - antes, 0.01); // 1 s puxando: um quarto da barra
                }
                yield return Junto((IEnumerator)arrasto.Current);
            }
            Assert.IsFalse(_nucleo.Puxando);
        }

        [UnityTest]
        public IEnumerator CliqueNoCampo_ETentativa_EEscNao()
        {
            Marcar(FormaDaAtualizacao.Senha);
            yield return Quadros(230);
            yield return Junto(_entrada.Teclar(Key.Escape));
            Assert.AreEqual(EstadoDaSenha.Esperando, _nucleo.Senha);
            yield return Junto(_entrada.Clicar(_janela.Dono.Q("campo")));
            Assert.AreEqual(EstadoDaSenha.Enviando, _nucleo.Senha);
        }

        [UnityTest]
        public IEnumerator TituloArrastaAJanela_EBarraESenhaFuncionamNoLugarNovo([Values] SistemaDoPc sistema)
        {
            Marcar(FormaDaAtualizacao.Espera, sistema: sistema);
            yield return Quadros(230);
            var dono = _janela.Dono;
            var casa = dono.worldBound.min;
            yield return Junto(Puxar(dono, new Vector2(300f, 60f)));
            Assert.AreEqual(300f, dono.worldBound.x - casa.x, 1.5f);
            Assert.AreEqual(60f, dono.worldBound.y - casa.y, 1.5f);
            Assert.IsFalse(_nucleo.Puxando);
            var area = dono.Q("barra").worldBound;
            var arrasto = _entrada.Arrastar(dono.Q("barra"), new Vector2(area.x + 100f, area.center.y), new Vector2(area.xMax, area.center.y));
            var puxou = false;
            while (arrasto.MoveNext())
            {
                yield return Junto((IEnumerator)arrasto.Current);
                puxou |= _nucleo.Puxando;
            }
            Assert.IsTrue(puxou, "A barra não respondeu no lugar novo.");
            // Bem para fora, nos dois cantos: o título continua ao alcance.
            foreach (var longe in new[] { new Vector2(-3000f, -3000f), new Vector2(3000f, 3000f) })
            {
                yield return Junto(Puxar(dono, longe));
                var pega = dono.Q("pega").worldBound;
                Assert.GreaterOrEqual(Mathf.Min(1920f, pega.xMax) - Mathf.Max(0f, pega.x), 150f);
                Assert.GreaterOrEqual(pega.y, 0f);
                Assert.LessOrEqual(pega.yMax, 1080f - 72f + 1f);
            }

            Marcar(FormaDaAtualizacao.Senha, sistema: sistema);
            yield return Quadros(230);
            Assert.AreEqual(casa.x, dono.worldBound.x, 1.5f, "Cada uma abre no lugar dela.");
            yield return Junto(Puxar(dono, new Vector2(-100f, 40f)));
            Assert.AreEqual(EstadoDaSenha.Esperando, _nucleo.Senha, "Arrastar não é tentativa.");
            yield return Junto(_entrada.Clicar(dono.Q("campo")));
            Assert.AreEqual(EstadoDaSenha.Enviando, _nucleo.Senha);
        }

        [UnityTest]
        public IEnumerator NaRara_AsTresSeArrastam_EAPuxadaVemParaAFrente()
        {
            Marcar(FormaDaAtualizacao.Espera, true);
            yield return Quadros(240);
            var tres = _raiz.Query(className: "at").ToList();
            Assert.AreEqual(3, tres.Count);
            foreach (var janela in tres)
            {
                var antes = janela.worldBound.min;
                Assert.GreaterOrEqual(janela.layout.x, 320f, janela.name + " nasce na faixa dos ícones.");
                yield return Junto(Puxar(janela, new Vector2(40f, 30f)));
                Assert.AreEqual(40f, janela.worldBound.x - antes.x, 1.5f, janela.name);
                Assert.AreEqual(30f, janela.worldBound.y - antes.y, 1.5f, janela.name);
                Assert.AreEqual(janela.parent.childCount - 1, janela.parent.IndexOf(janela), janela.name);
            }
        }

        // Pega o título perto do canto, que na rara nunca fica coberto.
        private IEnumerator Puxar(VisualElement janela, Vector2 quanto)
        {
            var pega = janela.Q("pega").worldBound;
            var x = Mathf.Clamp(pega.x + 60f, 20f, 1900f);
            yield return _entrada.Arrastar(janela, new Vector2(x, pega.center.y), new Vector2(x, pega.center.y) + quanto);
        }

        [UnityTest]
        public IEnumerator Janela_NaoCriaMemoriaPorQuadro()
        {
            foreach (var (forma, rara) in new[] { (FormaDaAtualizacao.Espera, false), (FormaDaAtualizacao.Senha, false), (FormaDaAtualizacao.Espera, true) })
            {
                Marcar(forma, rara);
                yield return Quadros(240);
                Assert.IsTrue(_nucleo.Aberta);
                Assert.That(() =>
                {
                    _janela.LerEntrada();
                    _nucleo.Passo(1.0 / 60);
                    _janela.Atualizar(1f / 60f);
                }, Is.Not.AllocatingGCMemory(), forma + (rara ? " rara" : ""));
            }
        }

        // Tudo que está guardado, campo por campo, no núcleo, na janela, na memória do save, nos acontecimentos e nos textos da tela.
        private string Estado()
        {
            var texto = new StringBuilder();
            var vistos = new HashSet<object>(new PorReferencia());
            Descrever(_nucleo, "nucleo", texto, vistos);
            Descrever(_janela, "janela", texto, vistos);
            Descrever(_memoria, "memoria", texto, vistos);
            Descrever(_acontecimentos, "acontecimentos", texto, vistos);
            _raiz.Query<TextElement>().ForEach(e => texto.AppendLine("tela " + e.text + " " + e.resolvedStyle.display));
            return texto.ToString();
        }

        private static void Descrever(object valor, string caminho, StringBuilder texto, HashSet<object> vistos)
        {
            if (valor == null || valor is string || valor.GetType().IsPrimitive || valor is Enum)
            {
                texto.AppendLine($"{caminho}={valor}");
                return;
            }
            if (valor is VisualElement elemento)
            {
                texto.AppendLine($"{caminho}={elemento.name} {string.Join(" ", elemento.GetClasses())} {(elemento as TextElement)?.text}");
                return;
            }
            if (valor is Delegate || !valor.GetType().IsValueType && !vistos.Add(valor)) return;
            if (valor is IEnumerable lista)
            {
                var i = 0;
                foreach (var item in lista) Descrever(item, $"{caminho}[{i++}]", texto, vistos);
                return;
            }
            foreach (var campo in valor.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)) Descrever(campo.GetValue(valor), caminho + "." + campo.Name, texto, vistos);
        }

        private sealed class PorReferencia : IEqualityComparer<object>
        {
            bool IEqualityComparer<object>.Equals(object a, object b) => ReferenceEquals(a, b);
            int IEqualityComparer<object>.GetHashCode(object o) => RuntimeHelpers.GetHashCode(o);
        }
    }
}
#endif
