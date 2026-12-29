using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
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
    /// <summary>Os botões do sistema com mouse e teclado passando pelo Input System, na tela de verdade.</summary>
    public class BotoesNaMesaTestes
    {
        private JogoEmCena _jogo;
        private EntradaDeMentira _entrada;
        private InterfaceSemFoco _semFoco;
        private readonly List<(string Id, TipoDeResposta Tipo)> _respostas = new List<(string, TipoDeResposta)>();
        private readonly List<Acontecimento> _diario = new List<Acontecimento>();
        private Vector2 _mao;
        private string _pasta;
        private float _volume;

        private TelaDaPartida Tela => _jogo.TelaDaPartida;
        private Sexta Sexta => Tela.Sexta;
        private BotoesNaMesa Botoes => Tela.Botoes;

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
            _respostas.Clear();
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
            yield return Quadros(3);
            // Na primeira sexta do save a câmera só abre aos 30 s: aqui ela é aberta pela barra, e o e-mail volta para a frente.
            yield return ClicarNaBarra("camera");
            var email = Sexta.Mesa.Janela("email").Area;
            yield return Clicar(new Vector2(email.CentroX, email.Y + 30f));
            yield return Quadros(3);
            _diario.Clear();
            Botoes.AoResponder += (id, tipo) => _respostas.Add((id, tipo));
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

        // ---------------------------------------------------------------- gestos

        private static IEnumerator Ate(Func<bool> pronto, string oque, float limite = 10f)
        {
            var fim = Time.realtimeSinceStartup + limite;
            while (!pronto() && Time.realtimeSinceStartup < fim) yield return null;
            Assert.IsTrue(pronto(), "Não chegou: " + oque);
        }

        private static IEnumerator Quadros(int quantos)
        {
            for (var i = 0; i < quantos; i++) yield return null;
        }

        private IEnumerator ClicarNaBarra(string id)
        {
            var area = Sexta.Mesa.Barra.Single(b => b.Id == id).Area;
            return Clicar(new Vector2(area.CentroX, area.CentroY));
        }

        private void Por(Vector2 noPalco, bool apertado) => _entrada.Por(Tela.Mesa, Tela.Mesa.LocalToWorld(_mao = noPalco), apertado);

        private IEnumerator Clicar(Vector2 onde)
        {
            Por(onde, false);
            yield return Quadros(2);
            Por(onde, true);
            yield return Quadros(2);
            Por(onde, false);
            yield return Quadros(2);
        }

        private IEnumerator Clicar(string botao) => Clicar(Botoes.AreaDe(botao).center);
        private IEnumerator Clicar(VisualElement elemento) => Clicar(Tela.Mesa.WorldToLocal(elemento.worldBound.center));

        private IEnumerator Arrastar(Vector2 de, Vector2 ate)
        {
            Por(de, false);
            yield return Quadros(2);
            Por(de, true);
            yield return Quadros(2);
            for (var i = 1; i <= 6; i++)
            {
                Por(Vector2.Lerp(de, ate, i / 6f), true);
                yield return null;
            }
            yield return Quadros(2);
            Por(ate, false);
            yield return Quadros(2);
        }

        private List<VisualElement> Janelinhas => Tela.Raiz.Query(name: "janelinha").ToList();
        private VisualElement Ultima => Janelinhas.Last();
        private Vector2 CantoDe(VisualElement elemento) => Tela.Mesa.WorldToLocal(elemento.worldBound.min);
        private bool Pronta(VisualElement e) => e.resolvedStyle.scale.value.x > 0.99f;
        private IEnumerator Assentar() => Ate(() => Janelinhas.All(Pronta), "a janelinha no lugar");

        /// <summary>Clica até sair a primeira janelinha com título.</summary>
        private IEnumerator AbrirJanela(string botao)
        {
            var antes = Botoes.Abertas;
            for (var i = 0; i < 6 && (Botoes.Abertas == antes || Ultima.Q(className: "janelinha-titulo") == null); i++) yield return Clicar(botao);
            Assert.AreEqual(antes + 1, Botoes.Abertas, botao);
            yield return Assentar();
        }

        // ---------------------------------------------------------------- testes

        [UnityTest]
        public IEnumerator CadaBotao_RespondeACadaClique_CabeNaTela_EASextaNaoMuda([Values(100, 150)] int tamanho)
        {
            Opcoes.TamanhoDoTexto = tamanho;
            yield return Quadros(3);
            yield return ClicarNaBarra("terminal"); // ele começa guardado, e também é um botão
            var janelas = string.Join(" ", Sexta.Mesa.Janelas.Select(j => $"{j.Id} {j.X} {j.Y} {j.Aberta}"));
            var clicados = 0;
            foreach (var botao in Botoes.Dados.Botoes)
                for (var i = 0; i < botao.Passos.Count + botao.Conversas.Count; i++)
                {
                    Botoes.Limpar();
                    yield return Quadros(2);
                    // O botão que é uma janela: coberta, ela não recebe o clique; e dois cliques seguidos no título maximizam.
                    if (Sexta.Mesa.Barra.Any(b => b.Id == botao.Id))
                    {
                        yield return new WaitForSecondsRealtime(0.6f);
                        if (Sexta.Mesa.Ativa?.Id != botao.Id) yield return ClicarNaBarra(botao.Id);
                    }
                    yield return Clicar(botao.Id);
                    Assert.AreEqual(++clicados, _respostas.Count, $"{botao.Id}, clique {i + 1}");
                    var (id, tipo) = _respostas.Last();
                    Assert.AreEqual(botao.Id, id);
                    if (tipo == TipoDeResposta.Efeito) Assert.AreEqual(0, Botoes.Abertas);
                    else
                    {
                        Assert.AreEqual(1, Botoes.Abertas, botao.Id);
                        yield return Assentar();
                        var area = new Rect(CantoDe(Ultima), Ultima.layout.size);
                        Assert.IsTrue(area.xMin >= 0f && area.yMin >= 43.5f && area.xMax <= 1920f && area.yMax <= 1010f, $"{botao.Id} {i + 1}: {area}");
                        foreach (var rotulo in Ultima.Query<Label>().ToList()) Cabe(rotulo, rotulo.text);
                    }
                    if (botao.Passos.Concat(botao.Conversas.Select(c => c.Resposta)).Any(r => r.Troca != null))
                        foreach (var onde in new[] { "menu-ontem", "menu-tremos" }) Cabe(Tela.Raiz.Q<Label>(onde), Tela.Raiz.Q<Label>(onde).text);
                }
            Assert.AreEqual(janelas, string.Join(" ", Sexta.Mesa.Janelas.Select(j => $"{j.Id} {j.X} {j.Y} {j.Aberta}")));
            Assert.AreEqual((0, 0, 0, 0f), (Sexta.Arremessos, Sexta.Acertos, Sexta.Resolvidos, Sexta.Travamento));
            Assert.AreEqual(0, Sexta.Email[0].Letras);
            Assert.IsFalse(Sexta.Acabou);
            Assert.IsFalse(_diario.Any(a => a.Tipo == Aconteceu.CliqueInutil || a.Tipo == Aconteceu.NaoServiu));
        }

        private static void Cabe(Label rotulo, string texto)
        {
            var quebra = rotulo.resolvedStyle.whiteSpace != WhiteSpace.NoWrap;
            var pede = rotulo.MeasureTextSize(texto, quebra ? rotulo.contentRect.width : 0f, quebra ? VisualElement.MeasureMode.AtMost : VisualElement.MeasureMode.Undefined, 0f, VisualElement.MeasureMode.Undefined);
            Assert.LessOrEqual(pede.x, rotulo.contentRect.width + 1.5f, "Largura: " + texto);
            Assert.LessOrEqual(pede.y, rotulo.contentRect.height + 1.5f, "Altura: " + texto);
        }

        [UnityTest]
        public IEnumerator TextosDeUmaLinha_CabemEmQualquerJanelinha([Values(100, 125, 150)] int tamanho)
        {
            Opcoes.TamanhoDoTexto = tamanho;
            yield return Quadros(3);
            yield return Clicar("relogio"); // um formulário: tem título, campo e botão
            yield return Assentar();
            var (titulo, rotulo, campo, enviar) = (Ultima.Q<Label>(className: "janelinha-titulo"), Ultima.Q<Label>(className: "janelinha-rotulo"), Ultima.Q<Label>(className: "janelinha-campo"), Ultima.Q<Label>(className: "janelinha-botao"));
            var largura = Ultima.layout.width;
            float Mede(Label regua, string texto) => regua.MeasureTextSize(texto, 0f, VisualElement.MeasureMode.Undefined, 0f, VisualElement.MeasureMode.Undefined).x;
            foreach (var r in Botoes.Dados.Botoes.SelectMany(DadosDosBotoes.Todas))
            {
                if (r.Titulo != null) Assert.LessOrEqual(Mede(titulo, r.Titulo.Replace("{protocolo}", "8888")), titulo.contentRect.width, r.Titulo);
                if (r.Tipo == TipoDeResposta.Janela && r.Itens != null) Assert.LessOrEqual(r.Itens.Sum(i => Mede(enviar, i.Texto) + 56f + 12f), largura - 40f, r.Titulo);
                if (r.Enviar != null) Assert.LessOrEqual(Mede(enviar, r.Enviar) + 56f, largura - 40f, r.Enviar);
                if (r.Campos == null) continue;
                foreach (var c in r.Campos)
                {
                    // O rótulo pode quebrar; a palavra mais comprida dele, não.
                    var palavra = c.Rotulo.Split(' ').Max(p => Mede(rotulo, p));
                    foreach (var opcao in c.Opcoes) Assert.LessOrEqual(Mede(campo, opcao) + 48f + 14f + palavra, largura - 48f, $"{c.Rotulo} {opcao}");
                }
            }
        }

        [UnityTest]
        public IEnumerator Menu_CadaItemFazAlgo_ENaoFicaAberto()
        {
            foreach (var id in new[] { "tremos", "arquivo", "exibir", "reclamar", "janela", "comecar" })
            {
                var botao = Botoes.Dados.Botao(id);
                var menu = botao.Passos.FindIndex(p => p.Tipo == TipoDeResposta.Menu);
                for (var item = 0; item < botao.Passos[menu].Itens.Count; item++)
                {
                    // Dá a volta até o menu sair de novo.
                    for (var vez = 0; vez < 8; vez++)
                    {
                        Botoes.Limpar();
                        yield return Quadros(2);
                        yield return Clicar(id);
                        if (_respostas.Last().Tipo == TipoDeResposta.Menu) break;
                    }
                    yield return Assentar();
                    var antes = _respostas.Count;
                    var opcao = Ultima.Query<Label>(className: "janelinha-item").ToList()[item];
                    yield return Clicar(opcao);
                    Assert.AreEqual(antes + 1, _respostas.Count, $"{id}: {opcao.text}");
                    Assert.IsNull(opcao.panel, "O menu fecha.");
                }
            }
            Botoes.Limpar();
            yield return Clicar("arquivo");
            for (var vez = 0; vez < 4 && _respostas.Last().Tipo != TipoDeResposta.Menu; vez++) yield return Clicar("arquivo");
            yield return Clicar(new Vector2(960f, 420f));
            Assert.IsFalse(Janelinhas.Any(j => j.ClassListContains("janelinha--menu")), "Clicar fora fecha o menu.");
        }

        [UnityTest]
        public IEnumerator Editar_OsItensFogemParaOutrosMenus_ECansam()
        {
            yield return Clicar("editar");
            yield return Assentar();
            foreach (var destino in new[] { "janela", "tremos", "ajuda" })
            {
                Por(Tela.Mesa.WorldToLocal(Ultima.Q(className: "janelinha-item").worldBound.center), false);
                var x = Botoes.AreaDe(destino).x; // embaixo do próprio título, mesmo por cima dos ícones
                yield return Ate(() => Mathf.Abs(CantoDe(Ultima).x - x) < 12f, "o menu em " + destino);
                yield return Quadros(2);
            }
            var antes = _respostas.Count;
            yield return Clicar(Ultima.Q(className: "janelinha-item"));
            Assert.AreEqual(antes + 1, _respostas.Count, "Cansado, o item deixa clicar.");
        }

        [UnityTest]
        public IEnumerator Janelinha_ArrastaPeloTitulo_FechaNoX_EAMesaNaoSabe()
        {
            yield return AbrirJanela("bateria");
            var janela = Ultima;
            // Em cima do título do chat: sem a janelinha, este gesto levaria o chat.
            var titulo = janela.Q(className: "janelinha-titulo");
            yield return Arrastar(CantoDe(titulo) + new Vector2(40f, 20f), new Vector2(1310f, 180f));
            Assert.AreEqual(1270f, CantoDe(janela).x, 2f);
            Assert.AreEqual(160f, CantoDe(janela).y, 2f);
            yield return Arrastar(new Vector2(1310f, 180f), new Vector2(1000f, 390f));
            Assert.AreEqual(960f, CantoDe(janela).x, 2f);
            yield return Arrastar(new Vector2(1000f, 390f), new Vector2(60f, 390f));
            Assert.AreEqual(20f, CantoDe(janela).x, 2f, "Vai até por cima dos ícones.");
            var chat = Sexta.Mesa.Janela("chat");
            Assert.AreEqual((chat.Modelo.X, chat.Modelo.Y), (chat.X, chat.Y));
            var respostas = _respostas.Count;
            yield return Clicar(janela.Q(className: "janelinha-x"));
            Assert.AreEqual(0, Botoes.Abertas);
            Assert.AreEqual(respostas, _respostas.Count);
        }

        [UnityTest]
        public IEnumerator NoMaximoTres_AMaisVelhaSaiSozinha()
        {
            yield return AbrirJanela("bateria");
            var primeira = Ultima;
            yield return AbrirJanela("outra-janela");
            yield return AbrirJanela("estreito");
            Assert.AreEqual(3, Botoes.Abertas);
            yield return Clicar("termometro");
            Assert.AreEqual(3, Botoes.Abertas);
            Assert.IsNull(primeira.panel);
            for (var i = 3; i > 0; i--)
            {
                yield return Assentar();
                yield return Clicar(Ultima.Q(className: "janelinha-x"));
                Assert.AreEqual(i - 1, Botoes.Abertas, "Um clique fecha uma.");
            }
        }

        [UnityTest]
        public IEnumerator Formulario_TrocaAsOpcoes_ESempreResponde()
        {
            yield return Clicar("relogio");
            yield return Assentar();
            var dado = Botoes.Dados.Botao("relogio").Passos[0];
            var campo = Ultima.Q<Label>(className: "janelinha-campo");
            Assert.AreEqual(dado.Campos[0].Opcoes[0], campo.text);
            yield return Clicar(campo);
            Assert.AreEqual(dado.Campos[0].Opcoes[1], campo.text);
            foreach (var recusa in dado.Recusas)
            {
                yield return Clicar(Ultima.Q(className: "janelinha-botao"));
                Assert.AreEqual(recusa, Ultima.Q<Label>(className: "janelinha-recado").text);
            }
            yield return Clicar(Ultima.Q(className: "janelinha-botao"));
            Assert.AreEqual(0, Botoes.Abertas);
        }

        [UnityTest]
        public IEnumerator ComJanelinhaAberta_OTecladoContinuaNoEmail()
        {
            yield return AbrirJanela("relogio");
            yield return AbrirJanela("ajuda");
            yield return Clicar(Janelinhas[0].Q(className: "janelinha-campo"));
            for (var i = 0; i < 6; i++)
            {
                _entrada.Digitar(i % 2 == 0 ? Key.J : Key.Space);
                yield return Quadros(2);
            }
            _entrada.Digitar();
            yield return Quadros(2);
            yield return _entrada.Teclar(Key.Enter);
            Assert.AreEqual(7, Sexta.Email[0].Letras);
            Assert.AreEqual(2, Botoes.Abertas);
            Assert.AreEqual(2, _respostas.Count);
        }

        [UnityTest]
        public IEnumerator Arremesso_PassaPorCimaDaJanelinha_EAcerta()
        {
            yield return AbrirJanela("bateria");
            // No meio do caminho entre a calculadora e a impressora.
            yield return Arrastar(CantoDe(Ultima) + new Vector2(40f, 20f), new Vector2(400f, 560f));
            var area = new Rect(CantoDe(Ultima), Ultima.layout.size);
            var icone = Sexta.Mesa.Icone("calculadora");
            var casa = new Vector2(icone.X, icone.Y);
            var rumo = (new Vector2(Sexta.Mesa.Janela("impressora").Area.CentroX, Sexta.Mesa.Janela("impressora").Area.CentroY) - casa).normalized;
            Por(casa, false);
            yield return Quadros(2);
            Por(casa, true);
            yield return Quadros(3);
            var passou = false;
            for (float inicio = Time.realtimeSinceStartup, tempo = 0f; tempo < 0.18f;)
            {
                yield return null;
                tempo = Mathf.Min(0.25f, Time.realtimeSinceStartup - inicio);
                Por(casa + rumo * (2600f * tempo), tempo < 0.18f);
            }
            for (var i = 0; i < 600 && (i < 5 || icone.Estado != EstadoDoIcone.EmCasa); i++)
            {
                passou |= area.Contains(new Vector2(icone.X, icone.Y));
                yield return null;
            }
            Assert.IsTrue(passou, "O voo tinha de cruzar a janelinha.");
            Assert.AreEqual((1, 1), (Sexta.Arremessos, Sexta.Acertos));
            Assert.AreEqual(1, Botoes.Abertas);
            Assert.Less(Janelinhas[0].parent.parent.parent.IndexOf(Tela.Raiz.Q("treme")), Tela.Raiz.Q("mao").parent.IndexOf(Tela.Raiz.Q("mao")), "O que está na mão ou no ar é desenhado por cima de tudo.");
        }

        [UnityTest]
        public IEnumerator SoCliqueCurtoESemMover_Responde()
        {
            // O título da câmera é um botão, e também é por onde ela se arrasta.
            var antes = Sexta.Mesa.Janela("camera").Area;
            var x = Botoes.AreaDe("camera").center + new Vector2(60f, 0f);
            yield return Arrastar(x, x + new Vector2(-200f, -100f));
            Assert.AreEqual(antes.X - 200f, Sexta.Mesa.Janela("camera").X, 1f, "Foi arrasto, e a janela veio junto.");
            Assert.IsEmpty(_respostas);
            yield return Arrastar(x + new Vector2(-200f, -100f), x);
            Por(x, true);
            yield return new WaitForSecondsRealtime(0.8f);
            Por(x, false);
            yield return Quadros(3);
            Assert.IsEmpty(_respostas, "Segurar não é clicar.");
            yield return Clicar(new Vector2(Sexta.Mesa.Icone("clipe").X, Sexta.Mesa.Icone("clipe").Y));
            Assert.IsEmpty(_respostas);
            yield return Clicar("camera");
            Assert.AreEqual(1, _respostas.Count);
        }

        [UnityTest]
        public IEnumerator NaPausaENaAtualizacao_NadaAbre()
        {
            yield return _entrada.Teclar(Key.Escape);
            Assert.IsTrue(Sexta.Pausada);
            yield return Clicar("arquivo");
            yield return Clicar("relogio");
            Assert.IsEmpty(_respostas);
            yield return _entrada.Teclar(Key.Escape);
            yield return Clicar("arquivo");
            Assert.AreEqual(1, _respostas.Count);

            // A primeira sexta do save não tem atualização; a segunda tem uma.
            Tela.Passadas = 40;
            yield return Ate(() => Sexta.Acabou && _jogo.Pilha.Topo == _jogo.TelaDeFim, "o fim da primeira", 60f);
            Tela.Passadas = 1;
            yield return new WaitForSecondsRealtime(1f); // os botões do fim esperam quem ainda digitava
            yield return _entrada.Clicar(_jogo.TelaDeFim.Raiz.Q(Sexta.Desfecho == Desfecho.Derrota ? "derrota-outra" : "outra"));
            yield return Ate(() => _jogo.Pilha.Topo == Tela && Sexta.Contexto.Numero == 2, "a segunda sexta", 30f);
            Assert.AreEqual(0, Botoes.Abertas, "A sexta nova começa sem janelinhas.");
            Tela.Passadas = 30;
            yield return Ate(() => Sexta.Atualizacao.Aberta, "a atualização", 60f);
            Tela.Passadas = 1;
            var antes = _respostas.Count;
            yield return Clicar("arquivo");
            yield return Clicar("relogio");
            yield return Clicar("comecar");
            Assert.IsTrue(Sexta.Atualizacao.Aberta);
            Assert.AreEqual(antes, _respostas.Count);
            Assert.AreEqual(0, Botoes.Abertas);
        }

        [UnityTest]
        public IEnumerator MouseEmCima_MarcaOBotao_ESairApaga()
        {
            var marca = Tela.Raiz.Q("janelas").Q(className: "marca-do-botao");
            Por(new Vector2(700f, 400f), false); // o primeiro movimento do mouse só o apresenta à interface
            yield return Quadros(2);
            Por(Botoes.AreaDe("enviar").center, false);
            yield return Quadros(4);
            Assert.AreEqual(1f, marca.resolvedStyle.scale.value.x);
            Assert.AreEqual(Botoes.AreaDe("enviar").x, CantoDe(marca).x, 1f);
            Assert.AreEqual(Botoes.AreaDe("enviar").width, marca.layout.width, 1.5f);
            Por(new Vector2(800f, 400f), false);
            yield return Quadros(4);
            Assert.AreEqual(0f, marca.resolvedStyle.scale.value.x);
            Por(Botoes.AreaDe("relogio").center, false);
            yield return Quadros(4);
            var naBarra = Tela.Raiz.Q("marcas-dos-botoes").Q(className: "marca-do-botao");
            Assert.AreEqual(1f, naBarra.resolvedStyle.scale.value.x);
            Assert.AreEqual(Botoes.AreaDe("relogio").x, CantoDe(naBarra).x, 1f);
        }

        [UnityTest]
        public IEnumerator MenosMovimento_NadaSeMexe_MasAFalaAparece()
        {
            Opcoes.MenosMovimento = true;
            yield return Clicar("cara");
            yield return Quadros(6);
            Assert.AreEqual(0f, Tela.Raiz.Q("cara").resolvedStyle.rotate.angle.value);
            var fala = Tela.Raiz.Q<Label>("fala-do-botao");
            Assert.AreEqual(Botoes.Dados.Botao("cara").Passos[0].Fala, fala.text);
            Assert.AreEqual(1f, fala.resolvedStyle.scale.value.x);
        }

        // O título da câmera é um botão, e dois cliques seguidos nele maximizam a janela.
        private IEnumerator TresCliquesSemPressa(string botao)
        {
            for (var i = 0; i < 3; i++)
            {
                if (i > 0) yield return new WaitForSecondsRealtime(0.6f);
                yield return Clicar(botao);
            }
        }

        [UnityTest]
        public IEnumerator EfeitoNaJanela_VoltaAoLugar()
        {
            yield return TresCliquesSemPressa("camera");
            var camera = Tela.Raiz.Q("camera");
            yield return Ate(() => Mathf.Abs(camera.resolvedStyle.rotate.angle.value - 180f) < 1f, "a câmera de ponta-cabeça");
            yield return new WaitForSecondsRealtime(2.6f);
            Assert.AreEqual(0f, camera.resolvedStyle.rotate.angle.value);
            Assert.AreEqual(Sexta.Mesa.Janela("camera").Area.X, CantoDe(camera).x, 1.5f);
        }

        [UnityTest]
        public IEnumerator PegarUmIcone_DevolveAsJanelasAoTamanhoDaColisao()
        {
            yield return TresCliquesSemPressa("camera");
            var camera = Tela.Raiz.Q("camera");
            yield return Ate(() => camera.resolvedStyle.rotate.angle.value > 90f, "a câmera virando");
            var clipe = Sexta.Mesa.Icone("clipe");
            Por(new Vector2(clipe.X, clipe.Y), false);
            yield return Quadros(2);
            Por(new Vector2(clipe.X, clipe.Y), true);
            yield return Quadros(4);
            Assert.AreEqual(EstadoDoIcone.NaMao, clipe.Estado);
            Assert.AreEqual(0f, camera.resolvedStyle.rotate.angle.value);
        }

        [UnityTest]
        public IEnumerator Responder_ContinuaDeVerdade_EUmaJanelinhaPorCimaOProtege()
        {
            yield return Ate(() => Sexta.ToezimEspera && Tela.Raiz.Q("chat-responder").worldBound.height > 0f, "a pergunta do Tõezim", 20f);
            yield return Quadros(3);
            var responder = Tela.Mesa.WorldToLocal(Tela.Raiz.Q("chat-responder").worldBound.center);
            yield return AbrirJanela("bateria");
            var titulo = CantoDe(Ultima) + new Vector2(40f, 20f);
            yield return Arrastar(titulo, titulo + responder - (Vector2)Tela.Mesa.WorldToLocal(Ultima.Q(className: "janelinha-texto").worldBound.center));
            yield return Clicar(responder);
            Assert.IsTrue(Sexta.ToezimEspera, "O clique foi na janelinha.");
            yield return Clicar(Ultima.Q(className: "janelinha-x"));
            var respostas = _respostas.Count;
            yield return Clicar(responder);
            Assert.IsFalse(Sexta.ToezimEspera);
            Assert.AreEqual(respostas, _respostas.Count, "Responder não é piada.");
        }

        // ---------------------------------------------------------------- uma pilha só

        private int LugarNaTela(VisualElement janela) => Tela.Raiz.Q("janelas").IndexOf(janela);
        private static bool Apagada(VisualElement janela) => janela.Q(className: "faixa").ClassListContains("faixa--apagada");
        private int Acesas => Tela.Raiz.Q("janelas").Children().Count(j => j.Q(className: "faixa") != null && j.resolvedStyle.scale.value.x > 0f && !Apagada(j));

        /// <summary>Joga a calculadora na impressora: abre o Zé e os avisos.</summary>
        private IEnumerator AbrirOsAvisos()
        {
            Opcoes.MenosMovimento = true;
            var icone = Sexta.Mesa.Icone("calculadora");
            var casa = new Vector2(icone.X, icone.Y);
            var rumo = (new Vector2(770f, 924f) - casa).normalized;
            Por(casa, false);
            yield return Quadros(2);
            Por(casa, true);
            yield return Quadros(3);
            for (float inicio = Time.realtimeSinceStartup, tempo = 0f; tempo < 0.18f;)
            {
                yield return null;
                tempo = Mathf.Min(0.25f, Time.realtimeSinceStartup - inicio);
                Por(casa + rumo * (2600f * tempo), tempo < 0.18f);
            }
            yield return Ate(() => Sexta.Acertos == 1 && icone.Estado == EstadoDoIcone.EmCasa, "o acerto na impressora");
            // A combinação solta um caos só, o fogo: o Zé e os avisos abrem à mão. Abrir é interno do núcleo.
            var abrir = typeof(Caos).GetMethod("Abrir", BindingFlags.Instance | BindingFlags.NonPublic);
            foreach (var caos in Sexta.TodosOsCaos.Where(c => c.Final.Id == 7)) abrir.Invoke(caos, null);
            yield return Ate(() => Sexta.Mesa.Janela("assistente-ze").Aberta && Sexta.Mesa.Janelas.Any(j => j.Id == "aviso-ciano" && j.Aberta), "os avisos");
            yield return new WaitForSecondsRealtime(0.5f);
        }

        private Vector2 AVista(JanelaDaMesa janela)
        {
            Assert.IsTrue(RoboDaSexta.PontoAVista(Sexta.Mesa, janela, out var x, out var y), janela.Id + " está coberta.");
            return new Vector2(x, y);
        }

        [UnityTest]
        public IEnumerator Apertar_TrazQualquerJanela_ESoElaFicaAtiva()
        {
            yield return AbrirOsAvisos();
            // O arremesso começou no papel de parede, e aviso de caos não vira a ativa (desktop.md): nenhuma fica acesa.
            Assert.AreEqual(0, Acesas);
            yield return ClicarNaBarra("terminal"); // ele começa guardado
            Assert.AreEqual(Sexta.Mesa.DaFrente.Id, Tela.Raiz.Q("janelas").Children().Last(j => j.Q(className: "faixa") != null && j.resolvedStyle.scale.value.x > 0f).name);
            foreach (var id in new[] { "email", "chat", "camera", "assistente-ze", "aviso-ciano", "terminal", "email" })
            {
                var janela = Sexta.Mesa.Janelas.First(j => j.Id == id && j.Aberta && RoboDaSexta.PontoAVista(Sexta.Mesa, j, out _, out _));
                var onde = AVista(janela);
                Por(onde, false);
                yield return Quadros(2);
                Por(onde, true);
                yield return Quadros(3);
                Assert.AreSame(janela, Sexta.Mesa.DaFrente, id + ": já no apertar.");
                var daFrente = Tela.Raiz.Q("janelas").Children().Last(j => j.Q(className: "faixa") != null && j.resolvedStyle.scale.value.x > 0f);
                Assert.AreEqual(id, daFrente.name);
                Assert.AreEqual(janela.Area.X, CantoDe(daFrente).x, 1.5f, id);
                Assert.IsFalse(Apagada(daFrente), id);
                Assert.AreEqual(1, Acesas, id);
                Por(onde + new Vector2(12f, 0f), true); // mexeu: não é clique em botão nenhum
                yield return Quadros(2);
                Por(_mao, false);
                yield return Quadros(3);
            }
            Assert.IsEmpty(_respostas);
        }

        [UnityTest]
        public IEnumerator Janelinha_DivideAPilhaComAsJanelas()
        {
            yield return Clicar("enviar");
            yield return Assentar();
            var janelinha = Ultima;
            var email = Tela.Raiz.Q("email");
            Assert.Greater(LugarNaTela(janelinha), LugarNaTela(email));
            Assert.IsFalse(Apagada(janelinha));
            Assert.IsTrue(Apagada(email));
            Assert.AreEqual(1, Acesas);
            var x = Tela.Mesa.WorldToLocal(janelinha.Q(className: "janelinha-x").worldBound.center);
            var sobra = new Vector2(CantoDe(janelinha).x + janelinha.layout.width - 20f, CantoDe(janelinha).y + janelinha.layout.height - 12f);
            Assert.Greater(sobra.x, 1250f, "Um pedaço dela passa da borda do e-mail.");

            // O e-mail passa na frente: ela continua aberta, atrás.
            yield return Clicar(new Vector2(500f, 450f));
            Assert.Greater(LugarNaTela(email), LugarNaTela(janelinha));
            Assert.IsTrue(Apagada(janelinha));
            Assert.IsFalse(Apagada(email));
            if (x.x < 1240f)
            {
                yield return Clicar(x);
                Assert.AreEqual(1, Botoes.Abertas, "O X coberto não fecha.");
            }
            var texto = Tela.Mesa.WorldToLocal(janelinha.Q(className: "janelinha-texto").worldBound.min) + new Vector2(10f, 10f);
            yield return Clicar(texto);
            Assert.Greater(LugarNaTela(email), LugarNaTela(janelinha), "Coberta, ela não sente o clique.");

            // Pelo pedaço que aparece, volta para a frente.
            yield return Clicar(sobra);
            Assert.Greater(LugarNaTela(janelinha), LugarNaTela(email));
            Assert.IsFalse(Apagada(janelinha));
            yield return Clicar(janelinha.Q(className: "janelinha-x"));
            Assert.AreEqual(0, Botoes.Abertas);
            yield return Quadros(2);
            Assert.AreEqual(1, Acesas, "Fechou a ativa: a seguinte da pilha assume.");
        }

        [UnityTest]
        public IEnumerator AreaDeTrabalho_ApagaTodas_EOEmailContinuaEscrevendo()
        {
            Assert.IsFalse(Apagada(Tela.Raiz.Q("email")), "O dia começa no e-mail.");
            yield return Clicar(new Vector2(160f, 700f));
            Assert.AreEqual(0, Acesas);
            _entrada.Digitar(Key.J);
            yield return Quadros(2);
            _entrada.Digitar();
            yield return Quadros(2);
            Assert.AreEqual(1, Sexta.Email[0].Letras);
            Assert.IsNotNull(Tela.Raiz.Q("email").Q(className: "palavra-viva--cursor"), "O cursor de texto continua à vista.");
            yield return Clicar(new Vector2(1500f, 800f));
            Assert.IsFalse(Apagada(Tela.Raiz.Q("camera")));
            Assert.AreEqual(1, Acesas);
        }

        [UnityTest]
        public IEnumerator MenuDocaEBarra_FicamNaFrente_EOCliqueNaoPassa()
        {
            var numeros = Sexta.Dados.Numeros.Mesa.Doca;
            var bandeja = Tela.Raiz.Q(className: "doca");
            var desenho = new Rect(CantoDe(bandeja), bandeja.layout.size);
            foreach (var (numero, medida) in new[] { (numeros[0], desenho.x), (numeros[1], desenho.y), (numeros[2], desenho.width), (numeros[3], desenho.height) })
                Assert.AreEqual(numero, medida, 2.1f, "O desenho e a colisão da doca são iguais."); // a tela do teste não tem 1920 pixels
            yield return Arrastar(new Vector2(900f, 90f), new Vector2(900f, 390f));
            Assert.IsTrue(Sexta.Mesa.Janela("email").Area.Contem(616f, 960f));
            yield return Clicar(new Vector2(1500f, 800f)); // a câmera fica na frente
            yield return Clicar(new Vector2(1200f, 950f)); // a bandeja vazia
            Assert.AreEqual("camera", Sexta.Mesa.DaFrente.Id);
            yield return Clicar("teclado");
            Assert.AreEqual("teclado", _respostas.Last().Id);
            yield return Clicar("cara");
            Assert.AreEqual("cara", _respostas.Last().Id);
            Assert.AreEqual("camera", Sexta.Mesa.DaFrente.Id, "Doca e barra não trazem a janela que passa por baixo.");
            var treme = Tela.Raiz.Q("treme");
            foreach (var acima in new[] { treme.Q(className: "menu-do-tremos"), bandeja, treme.Q("alvos-da-doca"), treme.Q("recados"), treme.Q("pecas") })
                Assert.Greater(treme.IndexOf(acima), treme.IndexOf(treme.Q("janelas")));
            Assert.AreSame(treme.Q("alvos-da-doca"), treme.Q("impressora").parent);
        }

        [UnityTest]
        public IEnumerator Menu_AbreEmbaixoDoTitulo_PorCimaDosIcones()
        {
            foreach (var id in new[] { "tremos", "arquivo", "editar", "exibir", "comecar" })
            {
                yield return Clicar(id);
                yield return Assentar();
                var botao = Botoes.AreaDe(id);
                Assert.AreEqual(Mathf.Max(8f, botao.x), CantoDe(Ultima).x, 10f, id);
                if (id == "comecar") Assert.AreEqual(botao.yMin, CantoDe(Ultima).y + Ultima.layout.height, 24f);
                else Assert.AreEqual(botao.yMax, CantoDe(Ultima).y, 12f, id);
                Assert.IsFalse(Sexta.Mesa.SemFoco, "Abrir um menu não tira a janela do foco.");
                yield return Clicar(new Vector2(700f, 500f));
                Assert.AreEqual(0, Botoes.Abertas, "Clicar fora fecha.");
            }
            for (var vez = 0; vez < 8 && (Botoes.Abertas == 0 || !Ultima.ClassListContains("janelinha--menu")); vez++)
            {
                Botoes.Limpar();
                yield return Clicar("arquivo");
            }
            yield return Assentar();
            // Um item bem em cima do cooler.
            var cooler = Sexta.Mesa.Icone("carimbo");
            Assert.IsTrue(Ultima.worldBound.Contains(Tela.Mesa.LocalToWorld(new Vector2(cooler.X, cooler.Y))));
            Por(new Vector2(cooler.X, cooler.Y), false);
            yield return Quadros(2);
            Por(new Vector2(cooler.X, cooler.Y), true);
            yield return Quadros(3);
            Assert.AreEqual(EstadoDoIcone.EmCasa, cooler.Estado, "O clique é do menu.");
            Por(_mao, false);
            yield return Quadros(3);
        }

        [UnityTest]
        public IEnumerator Responder_Coberto_NaoResponde()
        {
            yield return Ate(() => Sexta.ToezimEspera && Tela.Raiz.Q("chat-responder").worldBound.height > 0f, "a pergunta do Tõezim", 20f);
            yield return Quadros(3);
            var responder = Tela.Mesa.WorldToLocal(Tela.Raiz.Q("chat-responder").worldBound.center);
            yield return Arrastar(new Vector2(900f, 90f), new Vector2(1500f, 90f));
            Assert.AreEqual("email", Sexta.Mesa.JanelaEm(responder.x, responder.y)?.Id);
            yield return Clicar(responder);
            Assert.IsTrue(Sexta.ToezimEspera);
            yield return Clicar(new Vector2(1890f, 350f)); // o chat vem para a frente
            Assert.AreEqual("chat", Sexta.Mesa.DaFrente.Id);
            yield return Clicar(responder);
            Assert.IsFalse(Sexta.ToezimEspera);
        }

        [UnityTest]
        public IEnumerator TresAbertas_DesenharNaoCriaMemoria()
        {
            yield return AbrirJanela("bateria");
            yield return AbrirJanela("outra-janela");
            yield return AbrirJanela("travamento"); // a barra ainda está andando
            Assert.AreEqual(3, Botoes.Abertas);
            Por(Botoes.AreaDe("arquivo").center, false);
            yield return Quadros(4);
            Tela.Passadas = 0;
            for (var i = 0; i < 3; i++) Tela.Atualizar(0.016f);
            Assert.That(() =>
            {
                for (var i = 0; i < 20; i++) Tela.Atualizar(0.016f);
            }, Is.Not.AllocatingGCMemory());
        }
    }
}
