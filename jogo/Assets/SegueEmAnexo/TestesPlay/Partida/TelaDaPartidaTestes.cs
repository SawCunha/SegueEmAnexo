using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.TestTools.Constraints;
using UnityEngine.UIElements;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace SegueEmAnexo.Testes
{
    /// <summary>A partida com mouse e teclado passando pelo Input System. As regras têm os testes delas; aqui se prova o caminho até elas e o desenho.</summary>
    public partial class TelaDaPartidaTestes
    {
        private JogoEmCena _jogo;
        private EntradaDeMentira _entrada;
        private InterfaceSemFoco _semFoco;
        private readonly List<Acontecimento> _diario = new List<Acontecimento>();
        private Vector2 _mao;
        private string _pasta;
        private float _volume;

        private TelaDaPartida Tela => _jogo.TelaDaPartida;
        private Sexta Sexta => Tela.Sexta;

        [UnitySetUp]
        public IEnumerator Abrir()
        {
            _pasta = Path.Combine(Application.temporaryCachePath, "testes-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_pasta);
            _volume = AudioListener.volume;
            AudioListener.volume = 0f;
            Opcoes.Armario = new ArmarioNaMemoria();
            Opcoes.AberturaVista = true;
            ServicoDeSaves.Pasta = _pasta;
            TelaDoJogo.Controle = null;
            TelaDoJogo.SempreAndando = true;
            _entrada = new EntradaDeMentira();
            _semFoco = new InterfaceSemFoco();
            _diario.Clear();
#if UNITY_EDITOR
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/SegueEmAnexo/Jogo/Jogo.unity", new LoadSceneParameters(LoadSceneMode.Single));
#endif
            _jogo = UnityEngine.Object.FindAnyObjectByType<JogoEmCena>();
            yield return Ate(() => _jogo.Raiz != null, "a interface");
            yield return _entrada.Teclar(Key.Escape);
            yield return Ate(() => _jogo.Pilha.Topo == _jogo.Menu, "o menu");
            Tela.Semente = () => 1;
            Tela.AoAcontecer += lista =>
            {
                for (var i = 0; i < lista.Count; i++) _diario.Add(lista[i]);
            };
            _jogo.Jogar(true);
            yield return Ate(() => _jogo.Pilha.Topo == Tela, "a partida", 30f);
            yield return AbrirACamera();
        }

        // Na primeira sexta do save a câmera só abre aos 30 s: aqui ela é aberta pela barra, e o e-mail volta para a frente.
        private IEnumerator AbrirACamera()
        {
            yield return Quadros(3);
            yield return Clicar(Meio(NaBarra("camera").Area));
            var email = Sexta.Mesa.Janela("email").Area;
            yield return Clicar(new Vector2(email.CentroX, email.Y + 30f));
            yield return Quadros(3);
            _diario.Clear();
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

        private static IEnumerator Ate(Func<bool> pronto, string oque, float limite = 10f)
        {
            var fim = Time.realtimeSinceStartup + limite;
            while (!pronto() && Time.realtimeSinceStartup < fim) yield return null;
            Assert.IsTrue(pronto(), "Não chegou: " + oque);
        }

        // ---------------------------------------------------------------- gestos

        private void Por(Vector2 naMesa, bool apertado) => _entrada.Por(Tela.Mesa, Tela.Mesa.LocalToWorld(_mao = naMesa), apertado);
        private Vector2 Casa(string icone) => new Vector2(Sexta.Mesa.Icone(icone).X, Sexta.Mesa.Icone(icone).Y);
        private Vector2 Centro(string alvo)
        {
            var area = Sexta.Dados.Numeros.Lugares.Find(l => l.Id == alvo)?.Area ?? Sexta.Mesa.Ordem.LastOrDefault(j => j.Aberta && j.Id == alvo)?.Area ?? Sexta.Mesa.Janela(alvo).Area;
            return new Vector2(area.CentroX, area.CentroY);
        }
        private VisualElement Achar(string nome) => Tela.Raiz.Q(nome);
        private bool Aconteceu(Aconteceu tipo) => _diario.Any(a => a.Tipo == tipo);

        private IEnumerator Quadros(int quantos)
        {
            for (var i = 0; i < quantos; i++) yield return null;
        }

        private IEnumerator Apertar(Vector2 onde)
        {
            Por(onde, false);
            yield return Quadros(2);
            Por(onde, true);
            yield return Quadros(3);
        }

        private IEnumerator Levar(Vector2 ate, float segundos)
        {
            var (de, inicio) = (_mao, Time.realtimeSinceStartup);
            for (var p = 0f; p < 1f;)
            {
                p = Mathf.Clamp01((Time.realtimeSinceStartup - inicio) / segundos);
                Por(Vector2.Lerp(de, ate, p), true);
                yield return null;
            }
        }

        private IEnumerator Usar(string icone, Vector2 onde)
        {
            yield return Apertar(Casa(icone));
            yield return Levar(onde, 0.3f);
            yield return new WaitForSecondsRealtime(0.5f);
            Por(onde, false);
            yield return Quadros(3);
        }

        private IEnumerator Arremessar(string icone, string janela)
        {
            var casa = Casa(icone);
            var rumo = (Centro(janela) - casa).normalized;
            // Solta antes de chegar, como quem atira: há alvo a menos de um palmo da casa do ícone.
            var dura = Mathf.Min(0.18f, Vector2.Distance(casa, Centro(janela)) * 0.6f / 2600f);
            yield return Apertar(casa);
            for (float inicio = Time.realtimeSinceStartup, tempo = 0f; tempo < dura;)
            {
                yield return null;
                tempo = Mathf.Min(0.25f, Time.realtimeSinceStartup - inicio);
                Por(casa + rumo * (2600f * Mathf.Min(tempo, dura + 0.02f)), tempo < dura);
            }
            yield return Ate(() => Sexta.Mesa.Icone(icone).Estado == EstadoDoIcone.EmCasa, icone + " de volta");
        }

        private IEnumerator Escrever(int letras)
        {
            for (var i = 0; i < letras; i++)
            {
                _entrada.Digitar(i % 2 == 0 ? Key.J : Key.K);
                yield return null;
            }
            _entrada.Digitar();
            yield return Quadros(2);
        }

        private Peca Peca(int final) => Sexta.Mesa.Pecas.Single(p => p.Final.Id == final);

        // ---------------------------------------------------------------- testes

        [UnityTest]
        public IEnumerator Mesa_DesenhaCadaJanelaNoLugarDaColisao()
        {
            yield return Quadros(3);
            foreach (var janela in Sexta.Mesa.Janelas.Where(j => j.NaTela))
            {
                var desenho = Achar(janela.Id);
                var canto = Tela.Mesa.WorldToLocal(desenho.worldBound.min);
                Assert.AreEqual(janela.Area.X, canto.x, 0.5f, janela.Id);
                Assert.AreEqual(janela.Area.Y, canto.y, 0.5f, janela.Id);
                Assert.AreEqual(janela.Area.Largura, desenho.layout.width, 1.5f, janela.Id); // a tela do teste não tem 1920 pixels
                Assert.AreEqual(janela.Area.Altura, desenho.layout.height, 1.5f, janela.Id);
            }
            Assert.IsNotNull(Tela.Conteudo, "Falta o lugar das mensagens do chat.");
            Assert.AreSame(Tela.Volta.Conversa, Tela.Conteudo.Children().Single());
            Assert.IsNotNull(Achar("camera-da-ala"));
        }

        [UnityTest]
        public IEnumerator SoltarComCalma_Usa_EOIconeVolta()
        {
            yield return Apertar(Casa("clipe"));
            Assert.AreEqual(EstadoDoIcone.NaMao, Sexta.Mesa.Icone("clipe").Estado);
            yield return Levar(new Vector2(600f, 850f), 0.3f);
            yield return Quadros(2);
            var desenho = Tela.Mesa.WorldToLocal(Achar("icone-clipe").worldBound.position);
            Assert.AreEqual(600f, desenho.x, 2f, "O desenho segue a mão.");
            Assert.AreEqual(850f, desenho.y, 2f);
            yield return new WaitForSecondsRealtime(0.5f);
            Por(_mao, false);
            yield return Ate(() => Aconteceu(SegueEmAnexo.Aconteceu.NaoServiu), "o uso");
            yield return Ate(() => Sexta.Mesa.Icone("clipe").Estado == EstadoDoIcone.EmCasa, "o clipe em casa");
            Assert.AreEqual(0, Sexta.Arremessos);
        }

        [UnityTest]
        public IEnumerator SoltarEmMovimento_Arremessa_EAcertaAImpressora()
        {
            yield return Arremessar("calculadora", "impressora");
            Assert.AreEqual(1, Sexta.Arremessos);
            Assert.AreEqual(1, Sexta.Acertos);
            Assert.IsTrue(Aconteceu(SegueEmAnexo.Aconteceu.Combinou));
            Assert.IsTrue(Sexta.Mesa.Janela("impressora").EmChamas);
        }

        [UnityTest]
        public IEnumerator CapturaPerdida_DevolveOIcone_SemContar_EAMaoVoltaAPegar()
        {
            yield return Apertar(Casa("cooler"));
            yield return Levar(new Vector2(900f, 300f), 0.05f); // depressa: solto aqui, seria arremesso
            Tela.Mesa.ReleasePointer(PointerId.mousePointerId);
            yield return Ate(() => Sexta.Mesa.Icone("cooler").Estado == EstadoDoIcone.EmCasa, "o cooler em casa");
            Assert.AreEqual(0, Sexta.Arremessos);
            Assert.IsFalse(Aconteceu(SegueEmAnexo.Aconteceu.Arremessou));
            Por(_mao, false);
            yield return Quadros(2);
            yield return Apertar(Casa("cooler"));
            Assert.AreEqual(EstadoDoIcone.NaMao, Sexta.Mesa.Icone("cooler").Estado);
        }

        [UnityTest]
        public IEnumerator CadaTecla_PoeUmaLetra_EEscNaoEscreve()
        {
            _entrada.Digitar(Key.X);
            yield return Quadros(2);
            Assert.AreEqual(1, Sexta.Email[0].Letras);
            _entrada.Digitar(Key.X, Key.Y); // a segunda desce antes de a primeira subir
            yield return Quadros(2);
            Assert.AreEqual(2, Sexta.Email[0].Letras);
            _entrada.Digitar(Key.X, Key.Y, Key.LeftShift, Key.F1, Key.UpArrow);
            yield return Quadros(2);
            Assert.AreEqual(2, Sexta.Email[0].Letras, "Só as teclas que escrevem.");
            _entrada.Digitar();
            yield return Quadros(2);
            yield return _entrada.Teclar(Key.Enter);
            yield return _entrada.Teclar(Key.Space);
            Assert.AreEqual(4, Sexta.Email[0].Letras);
            Assert.AreSame(Tela, _jogo.Pilha.Topo, "Enter e espaço não apertam botão.");
            Assert.AreEqual("Prez", Achar("email").Q<Label>(className: "palavra-viva").text, "Entra o texto pronto, e não a tecla.");
            yield return _entrada.Teclar(Key.Escape);
            Assert.AreEqual(4, Sexta.Email[0].Letras);
        }

        [UnityTest]
        public IEnumerator JanelaArrastadaPeloTitulo_VaiParaAFrente()
        {
            var antes = Sexta.Mesa.Janela("chat").Area;
            var titulo = new Vector2(antes.X + 200f, antes.Y + 20f);
            yield return Apertar(titulo);
            yield return Levar(titulo + new Vector2(-300f, 250f), 0.2f);
            Por(_mao, false);
            yield return Quadros(3);
            Assert.AreEqual(antes.X - 300f, Sexta.Mesa.Janela("chat").X, 1f);
            Assert.AreEqual(antes.Y + 250f, Sexta.Mesa.Janela("chat").Y, 1f);
            var janelas = Achar("janelas");
            Assert.Greater(janelas.IndexOf(Achar("chat")), janelas.IndexOf(Achar("camera")));
            Assert.Greater(janelas.IndexOf(Achar("email")), janelas.IndexOf(Achar("camera")));
            Assert.Greater(janelas.IndexOf(Achar("chat")), janelas.IndexOf(Achar("email")));
        }

        [UnityTest]
        public IEnumerator CadaJanela_SegueOMousePeloTitulo_EMostraAPega()
        {
            yield return Arremessar("calculadora", "impressora");
            yield return AbrirOsCaos(7); // o Zé e os avisos
            Opcoes.MenosMovimento = true; // sem a valsa, dá para medir
            yield return new WaitForSecondsRealtime(1f);
            yield return Clicar(Meio(NaBarra("terminal").Area)); // ele começa guardado
            foreach (var id in new[] { "aviso-ciano", "assistente-ze", "terminal", "camera", "chat", "email" })
            {
                var janela = Sexta.Mesa.Ordem.Last(j => j.Id == id && j.Aberta);
                // As abertas aparecem na tela na mesma ordem em que o núcleo as empilha.
                if (Sexta.Mesa.Ativa?.Id != id) yield return Clicar(Meio(NaBarra(id).Area)); // para a frente, se outra a cobre
                janela = Sexta.Mesa.Ordem.Last(j => j.Id == id && j.Aberta);
                var desenho = Achar("janelas").Children().Where(c => c.name == id && c.resolvedStyle.scale.value.x > 0f).Last();
                var titulo = PontoDoTitulo(janela);
                Por(new Vector2(960f, 1000f), false);
                yield return Quadros(3);
                var pega = desenho.Q(className: "pega");
                Assert.AreEqual(0f, pega.resolvedStyle.scale.value.x, id + ": a pega só aparece com o mouse em cima.");
                Por(titulo, false);
                yield return Quadros(3);
                Assert.AreEqual(1f, pega.resolvedStyle.scale.value.x, id);
                var antes = janela.Area;
                yield return Apertar(titulo);
                foreach (var passo in new[] { new Vector2(20f, 15f), new Vector2(60f, 50f), new Vector2(90f, 70f) })
                {
                    Por(titulo + passo, true);
                    yield return Quadros(4);
                    var canto = Tela.Mesa.WorldToLocal(desenho.worldBound.min);
                    Assert.AreEqual(antes.X + passo.x, canto.x, 1.5f, id);
                    Assert.AreEqual(antes.Y + passo.y, canto.y, 1.5f, id);
                    Assert.IsTrue(pega.ClassListContains("pega--na-mao"), id);
                }
                Por(_mao, false);
                yield return Quadros(3);
                Assert.IsFalse(pega.ClassListContains("pega--na-mao"), id);
                Assert.AreEqual(antes.X + 90f, janela.X, 1f, id + " fica onde foi solta.");
            }
            Assert.AreEqual(1, Sexta.Arremessos);
            _jogo.Jogar(true);
            yield return Ate(() => _jogo.Pilha.Topo == Tela, "outra sexta");
            foreach (var janela in Sexta.Mesa.Janelas.Where(j => j.Aberta)) Assert.AreEqual((janela.Modelo.X, janela.Modelo.Y), (janela.Area.X, janela.Area.Y), janela.Id);
        }

        private Vector2 PontoDoTitulo(JanelaDaMesa janela)
        {
            for (var x = janela.Area.X + 30f; x < janela.Area.X + janela.Area.Largura; x += 20f)
                if (Sexta.Mesa.TituloEm(x, janela.Area.Y + Mathf.Max(18f, janela.Modelo.Titulo / 2f)) == janela) return new Vector2(x, janela.Area.Y + Mathf.Max(18f, janela.Modelo.Titulo / 2f));
            throw new InvalidOperationException(janela.Id + ": título coberto.");
        }

        [UnityTest]
        public IEnumerator AtualizacaoArrastada_ContinuaBloqueandoAMesa()
        {
            ServicoDeSaves.Atual.TerminarSexta(); // na primeira sexta ela não vem
            Tela.Semente = () => 2;
            _jogo.Jogar(true);
            yield return Ate(() => _jogo.Pilha.Topo == Tela, "a segunda sexta");
            Tela.Passadas = 20;
            yield return Ate(() => Sexta.Atualizacao.Aberta || Sexta.Acabou, "a atualização", 60f);
            Tela.Passadas = 1;
            Assert.IsTrue(Sexta.Atualizacao.Aberta);
            yield return Quadros(20);
            var dono = Tela.Raiz.Query(className: "at").ToList().First(j => j.resolvedStyle.display == DisplayStyle.Flex);
            var antes = Tela.Mesa.WorldToLocal(dono.worldBound.min);
            var pega = Tela.Mesa.WorldToLocal(dono.Q("pega").worldBound.center);
            var tentativas = Sexta.Atualizacao.Tentativas;
            Por(pega, false);
            yield return Quadros(2);
            Por(pega, true);
            yield return Quadros(2);
            Por(pega + new Vector2(500f, 100f), true);
            yield return Quadros(2);
            Assert.IsFalse(Sexta.Atualizacao.Puxando, "Puxar o título não é puxar a barra.");
            Por(_mao, false);
            yield return Quadros(2);
            var depois = Tela.Mesa.WorldToLocal(dono.worldBound.min);
            Assert.AreEqual(500f, depois.x - antes.x, 2f);
            Assert.AreEqual(100f, depois.y - antes.y, 2f);
            Assert.AreEqual(tentativas, Sexta.Atualizacao.Tentativas);
            Assert.AreEqual(EstadoDaSenha.Esperando, Sexta.Atualizacao.Senha);
            Assert.IsTrue(Sexta.Atualizacao.Aberta);
            foreach (var icone in new[] { "calculadora", "clipe" }) // descobertos agora, e bloqueados do mesmo jeito
            {
                yield return Apertar(Casa(icone));
                Assert.AreEqual(EstadoDoIcone.EmCasa, Sexta.Mesa.Icone(icone).Estado);
                Por(_mao, false);
                yield return Quadros(2);
            }
            var chat = Sexta.Mesa.Janela("chat").Area;
            yield return Apertar(new Vector2(chat.X + 30f, chat.Y + 20f));
            Assert.IsNull(Sexta.Mesa.JanelaNaMao);
        }

        [UnityTest]
        public IEnumerator NomeDoAlvo_NaoPiscaNoCaminho_ESoApareceDescansando()
        {
            var alvo = Achar("mira").Q(className: "mira-alvo");
            var focos = Tela.Mesa.Query(className: "alvo-foco").Where(f => !f.ClassListContains("icone-foco") && f.parent.name != Sexta.Dica?.Alvo).ToList(); // o alvo da dica já está aceso
            bool Aceso(VisualElement e) => e.resolvedStyle.scale.value.x > 0f;
            yield return Apertar(Casa("player"));
            Assert.IsFalse(Aceso(alvo));
            var (de, inicio) = (_mao, Time.realtimeSinceStartup);
            for (var p = 0f; p < 1f;)
            {
                p = Mathf.Clamp01((Time.realtimeSinceStartup - inicio) / 1.2f);
                Por(Vector2.Lerp(de, new Vector2(1850f, 500f), p), true);
                yield return null;
                Assert.IsFalse(Aceso(alvo), "o nome piscou no caminho");
                Assert.IsFalse(focos.Any(Aceso), "uma janela piscou no caminho");
            }
            yield return Ate(() => Aceso(alvo), "o nome do alvo", 2f);
            StringAssert.Contains(Textos.De("mesa.alvo.chat"), ((Label)alvo).text);
            Assert.IsTrue(Aceso(Achar("chat").Q(className: "alvo-foco")));
            Assert.AreEqual(1, focos.Count(Aceso));
            var placa = Achar("mira").Q<Label>(className: "mira-placa");
            Assert.AreEqual(Textos.De("mesa.mira.usa"), placa.text);
            Assert.Greater(Tela.Mesa.WorldToLocal(placa.worldBound.min).y, _mao.y + 40f, "a placa não tapa a mão");
            Por(_mao, false);
            yield return Quadros(3);
            Assert.AreEqual(0, Sexta.Arremessos);
        }

        [UnityTest]
        public IEnumerator Final1_PecaEntraNoBuraco_EOClipePrende()
        {
            while (Sexta.Email.PorEscrever > 0) yield return Escrever(20);
            yield return Arremessar("player", "gravador");
            Assert.AreEqual(EstadoDaPeca.Solta, Peca(1).Estado);
            Assert.AreEqual(1, Sexta.Email.Buracos);
            Assert.AreEqual(1, Achar("email").Query(className: "palavra--queimada").ToList().Count);
            var area = Sexta.Mesa.AreaDa(Peca(1));
            yield return Apertar(new Vector2(area.CentroX, area.CentroY));
            Assert.AreSame(Peca(1), Sexta.Mesa.PecaNaMao);
            yield return Levar(Centro("email"), 0.2f);
            Por(_mao, false);
            yield return Quadros(4);
            Assert.AreEqual(EstadoDaPeca.NoEmail, Peca(1).Estado);
            var cartao = Achar("email").Query(className: "peca-cartao--no-email").ToList().Single(c => c.resolvedStyle.display == DisplayStyle.Flex);
            StringAssert.Contains(".zip", cartao.Q<Label>().text);
            StringAssert.Contains(".zip", Achar("email").Q<Label>(className: "email-anexo").text);
            Assert.IsFalse(Peca(1).Presa);
            yield return Usar("clipe", Centro("email"));
            Assert.IsTrue(Peca(1).Presa);
        }

        [UnityTest]
        public IEnumerator PausaPeloBotao_ParaORelogio_EEscContinua()
        {
            yield return Apertar(Casa("clipe"));
            yield return Levar(new Vector2(700f, 850f), 0.2f);
            yield return _entrada.Teclar(Key.Escape);
            Assert.IsTrue(Sexta.Pausada, "Esc pausa.");
            var hora = Sexta.Hora;
            Por(_mao, false);
            yield return new WaitForSecondsRealtime(0.3f);
            Assert.AreEqual(hora, Sexta.Hora);
            yield return _entrada.Teclar(Key.Escape);
            Assert.AreSame(Tela, _jogo.Pilha.Topo);
            yield return Ate(() => Sexta.Hora > hora, "o relógio");
            yield return Ate(() => Sexta.Mesa.Icone("clipe").Estado == EstadoDoIcone.EmCasa, "o clipe em casa");
            Assert.AreEqual(0, Sexta.Arremessos);
            yield return _entrada.Clicar(Achar("pausa"));
            Assert.IsTrue(Sexta.Pausada, "O botão pausa.");
        }

        [UnityTest]
        public IEnumerator As18h_ASextaTerminaUmaVez_EOutraComecaDoZero()
        {
            Tela.Passadas = 40;
            yield return Ate(() => _jogo.Pilha.Topo == _jogo.TelaDeFim, "o fim", 60f);
            Assert.IsTrue(Sexta.Acabou);
            Assert.AreEqual(1, _diario.Count(a => a.Tipo == SegueEmAnexo.Aconteceu.Acabou));
            Tela.Passadas = 1;
            var primeira = Sexta;
            yield return new WaitForSecondsRealtime(1f); // os botões esperam quem ainda digitava
            yield return _entrada.Clicar(_jogo.TelaDeFim.Raiz.Q(Sexta.Desfecho == Desfecho.Derrota ? "derrota-outra" : "outra"));
            yield return Ate(() => _jogo.Pilha.Topo == Tela, "outra sexta");
            Assert.AreNotSame(primeira, Sexta);
            Assert.AreEqual(2, Sexta.Contexto.Numero);
            Assert.Less(Sexta.Hora, 1);
        }

        [UnityTest]
        public IEnumerator QuemEstaNaMesa_SaiDaCamera_EEhDesenhadoNoLugarDele()
        {
            Assert.IsNull(Achar("na-mesa-minino"));
            Sexta.Situacao.PorNaMesa(Pessoa.Minino, new PontoDaAla(700f, 800f));
            yield return Ate(() => Sexta.Ala[Pessoa.Minino].Lugar == LugarDaPessoa.NaMesa, "o Minino na mesa");
            yield return Quadros(3);
            var corpo = Achar("na-mesa-minino").Q("corpo");
            Assert.Greater(corpo.resolvedStyle.scale.value.x, 0.5f);
            var onde = Tela.Mesa.WorldToLocal(corpo.worldBound.position);
            Assert.AreEqual(700f, onde.x, 60f);
            Assert.AreEqual(0f, Achar("camera-da-ala").Q("minino").Q("corpo").resolvedStyle.scale.value.x, "Ele não pode estar nos dois lugares.");
        }

        [UnityTest]
        public IEnumerator PiorCena_DesenharNaoCriaMemoria()
        {
            while (Sexta.Email.PorEscrever > 0) yield return Escrever(20);
            yield return Arremessar("player", "gravador");
            yield return Arremessar("calculadora", "impressora");
            yield return AbrirOsCaos(1, 7);
            yield return new WaitForSecondsRealtime(4f);
            Assert.AreEqual(5, Sexta.CaosAbertos);
            yield return Apertar(Casa("cooler"));
            Tela.Passadas = 0; // a sexta tem o teste dela; o texto do relógio, que muda por minuto, fica parado
            for (var i = 0; i < 3; i++) Tela.Atualizar(0.016f);
            Assert.That(() =>
            {
                for (var i = 0; i < 60; i++) Tela.Atualizar(0.016f);
            }, Is.Not.AllocatingGCMemory());
        }

        [UnityTest]
        public IEnumerator Textos_CabemNaMesa([Values(100, 125, 150)] int tamanho)
        {
            Opcoes.TamanhoDoTexto = tamanho;
            Opcoes.MenosMovimento = true;
            while (Sexta.Email.PorEscrever > 0) yield return Escrever(20);
            yield return Arremessar("player", "gravador");
            var area = Sexta.Mesa.AreaDa(Peca(1));
            yield return Apertar(new Vector2(area.CentroX, area.CentroY));
            yield return Levar(Centro("email"), 0.2f);
            Por(_mao, false);
            yield return Quadros(3);
            yield return Arremessar("calculadora", "impressora");
            yield return AbrirOsCaos(1, 7);
            var texto = Achar("email").Q(className: "email-texto");
            Assert.LessOrEqual(texto.Children().Where(c => c.resolvedStyle.display == DisplayStyle.Flex).Max(c => c.layout.yMax), texto.layout.height + 1f, "O texto do e-mail passa da janela.");
            Assert.LessOrEqual(texto.Children().Where(c => c.resolvedStyle.display == DisplayStyle.Flex).Max(c => c.layout.xMax), texto.layout.width + 1f, "O anexo passa da linha.");
            ConferirRotulos();
            // O aviso tem posição fixa por dentro: o texto não pode encostar no botão.
            var aviso = Achar("janelas").Query(name: "aviso-ciano").ToList();
            foreach (var um in aviso)
            {
                var frase = um.Q<Label>(className: "aviso-texto");
                var altura = frase.MeasureTextSize(frase.text, um.layout.width - 52f, VisualElement.MeasureMode.AtMost, 0f, VisualElement.MeasureMode.Undefined).y;
                Assert.LessOrEqual(frase.layout.y + altura, um.Q(className: "aviso-botao").layout.y + 12f, frase.text);
            }
        }

        private void ConferirRotulos()
        {
            foreach (var rotulo in Tela.Mesa.Query<Label>().ToList().Where(r => !string.IsNullOrEmpty(r.text) && !r.ClassListContains("email-anexo") && Visivel(r)))
            {
                var cabe = rotulo.contentRect;
                var quebra = rotulo.resolvedStyle.whiteSpace != WhiteSpace.NoWrap;
                var pede = rotulo.MeasureTextSize(rotulo.text, quebra ? cabe.width : 0f, quebra ? VisualElement.MeasureMode.AtMost : VisualElement.MeasureMode.Undefined, 0f, VisualElement.MeasureMode.Undefined);
                Assert.LessOrEqual(pede.x, cabe.width + 1.5f, $"Largura: {rotulo.text}");
                Assert.LessOrEqual(pede.y, rotulo.layout.height + 1.5f, $"Altura: {rotulo.text}");
            }
        }

        private static bool Visivel(VisualElement e)
        {
            for (var p = e; p != null; p = p.parent)
                if (p.resolvedStyle.display == DisplayStyle.None || p.resolvedStyle.scale.value.x == 0f) return false;
            return true;
        }
    }
}
