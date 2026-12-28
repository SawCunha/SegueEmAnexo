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
            Botoes.AoResponder += (id, tipo) => _respostas.Add((id, tipo));
            yield return Quadros(3);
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
            var janelas = string.Join(" ", Sexta.Mesa.Janelas.Select(j => $"{j.Id} {j.X} {j.Y} {j.Aberta}"));
            var clicados = 0;
            foreach (var botao in Botoes.Dados.Botoes)
                for (var i = 0; i < botao.Passos.Count + botao.Conversas.Count; i++)
                {
                    Botoes.Limpar();
                    yield return Quadros(2);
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
                        Assert.IsTrue(area.xMin >= 319.5f && area.yMin >= 43.5f && area.xMax <= 1920f && area.yMax <= 1010f, $"{botao.Id} {i + 1}: {area}");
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
            foreach (var destino in new[] { "ajuda", "editar", "outra-janela" })
            {
                Por(Tela.Mesa.WorldToLocal(Ultima.Q(className: "janelinha-item").worldBound.center), false);
                var x = Mathf.Max(320f, Botoes.AreaDe(destino).x); // a faixa dos ícones fica livre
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
            yield return Arrastar(CantoDe(titulo) + new Vector2(40f, 20f), new Vector2(1310f, 90f));
            Assert.AreEqual(1270f, CantoDe(janela).x, 2f);
            Assert.AreEqual(70f, CantoDe(janela).y, 2f);
            yield return Arrastar(new Vector2(1310f, 90f), new Vector2(1000f, 300f));
            Assert.AreEqual(960f, CantoDe(janela).x, 2f);
            yield return Arrastar(new Vector2(1000f, 300f), new Vector2(200f, 300f));
            Assert.AreEqual(320f, CantoDe(janela).x, 1f, "Não entra na faixa dos ícones.");
            Assert.AreEqual((1270f, 62f), (Sexta.Mesa.Janela("chat").X, Sexta.Mesa.Janela("chat").Y));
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
            var camada = Janelinhas[0].parent;
            Assert.Less(camada.parent.IndexOf(camada), camada.parent.IndexOf(Tela.Raiz.Q("icones")), "O ícone é desenhado por cima.");
        }

        [UnityTest]
        public IEnumerator SoCliqueCurtoESemMover_Responde()
        {
            var antes = Sexta.Mesa.Janela("chat").Area;
            var x = Botoes.AreaDe("chat-fechar").center;
            yield return Arrastar(x, x + new Vector2(-200f, 100f));
            Assert.AreEqual(antes.X - 200f, Sexta.Mesa.Janela("chat").X, 1f, "Foi arrasto, e a janela veio junto.");
            Assert.IsEmpty(_respostas);
            yield return Arrastar(x + new Vector2(-200f, 100f), x);
            Por(x, true);
            yield return new WaitForSecondsRealtime(0.8f);
            Por(x, false);
            yield return Quadros(3);
            Assert.IsEmpty(_respostas, "Segurar não é clicar.");
            // Um ícone por cima do botão: quem clica quer o ícone.
            Assert.IsFalse(Botoes.Abertas > 0);
            yield return Clicar(new Vector2(Sexta.Mesa.Icone("clipe").X, Sexta.Mesa.Icone("clipe").Y));
            Assert.IsEmpty(_respostas);
            yield return Clicar("chat-fechar");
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
            var marca = Tela.Raiz.Q(className: "marca-do-botao");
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
            var janelinhas = Tela.Raiz.Q("janelinhas");
            Assert.Less(marca.parent.IndexOf(marca), janelinhas.parent.IndexOf(janelinhas), "A marca não risca a janelinha que está na frente do botão.");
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
            yield return Clicar("chat-fechar");
            yield return Quadros(6);
            Assert.AreEqual(1f, Tela.Raiz.Q("chat").resolvedStyle.scale.value.x);
            var fala = Tela.Raiz.Q<Label>("fala-do-botao");
            Assert.AreEqual(Botoes.Dados.Botao("chat-fechar").Passos[0].Fala, fala.text);
            Assert.AreEqual(1f, fala.resolvedStyle.scale.value.x);
        }

        [UnityTest]
        public IEnumerator EfeitoNaJanela_VoltaAoLugar()
        {
            yield return Clicar("chat-fechar");
            yield return new WaitForSecondsRealtime(0.4f);
            Assert.Less(Tela.Raiz.Q("chat").resolvedStyle.scale.value.x, 0.1f, "O chat some.");
            yield return Ate(() => Tela.Raiz.Q("chat").resolvedStyle.scale.value.x > 1.05f, "o chat maior");
            yield return new WaitForSecondsRealtime(2.5f);
            Assert.AreEqual(1f, Tela.Raiz.Q("chat").resolvedStyle.scale.value.x);
            Assert.AreEqual(new Vector2(1270f, 62f).x, CantoDe(Tela.Raiz.Q("chat")).x, 1f);
        }

        [UnityTest]
        public IEnumerator PegarUmIcone_DevolveAsJanelasAoTamanhoDaColisao()
        {
            yield return Clicar("chat-minimizar");
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.Less(Tela.Raiz.Q("chat").resolvedStyle.scale.value.x, 0.9f);
            var clipe = Sexta.Mesa.Icone("clipe");
            Por(new Vector2(clipe.X, clipe.Y), false);
            yield return Quadros(2);
            Por(new Vector2(clipe.X, clipe.Y), true);
            yield return Quadros(4);
            Assert.AreEqual(EstadoDoIcone.NaMao, clipe.Estado);
            Assert.AreEqual(1f, Tela.Raiz.Q("chat").resolvedStyle.scale.value.x);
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
