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
    /// <summary>As interrupções leves na tela de verdade: aparecem, somem, respondem ao clique e não deixam nada para trás.</summary>
    public class InterrupcoesNaMesaTestes
    {
        private static readonly string[] Todas =
        {
            "chefe-na-porta", "ze-palpite", "mimosa-passa", "telefone-toca", "cadeira-7-gira", "elevador-apita", "aviaozinho", "luz-pisca", "terminal-fala", "icone-escorrega",
            "janela-espirra", "ventilador"
        };
        private static readonly string[] Clicaveis = { "ze-palpite", "telefone-toca", "aviaozinho" };
        private const string Outra = "outra";
        private static readonly string[] Janelas = { "email", "chat", "camera", "terminal" };

        private JogoEmCena _jogo;
        private EntradaDeMentira _entrada;
        private InterfaceSemFoco _semFoco;
        private readonly List<Acontecimento> _diario = new List<Acontecimento>();
        private string _pasta;
        private float _volume;

        private TelaDaPartida Tela => _jogo.TelaDaPartida;
        private Sexta Sexta => Tela.Sexta;
        private InterrupcoesNaMesa Interrupcoes => Tela.Interrupcoes;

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

        // ---------------------------------------------------------------- ajuda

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

        /// <summary>Uma sexta sem caos do dia, em que só esta interrupção vem, e logo. A câmera e, para a fala dele, o terminal ficam à vista.</summary>
        private IEnumerator Jogar(string id, Action<DadosDaPartida> mexe = null, bool abreOTerminal = true)
        {
            foreach (var parte in Tela.Preparo()) parte();
            var n = Tela.Dados.Numeros;
            n.Sexta.Agenda.Primeiro = n.Sexta.Agenda.PrimeiroDaEstreia = new[] { 590f, 590f };
            n.Diretor.Quietude = new[] { 1f, 1f };
            n.Diretor.MexeACada = 1;
            n.Sexta.CameraNaEstreia = 0f; // as da ala só vêm com a câmera à vista, e a primeira sexta abre sem ela
            n.Diretor.Interrupcoes.RemoveAll(i => i.Id != id);
            // A mesma nunca vem duas vezes seguidas: esta, que ninguém desenha, faz a vez entre uma e outra.
            n.Diretor.Interrupcoes.Add(new DadosDaInterrupcao { Id = Outra, Duracao = 0.05f });
            mexe?.Invoke(Tela.Dados);
            _jogo.Jogar(true);
            yield return Ate(() => _jogo.Pilha.Topo == Tela, "a partida", 30f);
            yield return Ate(() => Sexta.Mesa.Janela("camera").NaTela, "a câmera");
            if (id == "terminal-fala" && abreOTerminal) yield return AbrirOTerminal();
        }

        // Ele começa guardado na barra.
        private IEnumerator AbrirOTerminal()
        {
            yield return Clicar(MeioDe(Achar("barra-terminal")));
            yield return Ate(() => Sexta.Mesa.Janela("terminal").NaTela && Mathf.Abs(Achar("terminal").resolvedStyle.scale.value.x - 1f) < 0.001f, "o terminal");
        }

        private IEnumerator AteVir(string id, float andamento = 0f)
        {
            yield return Ate(() => Vem(andamento), id, 15f);
            Assert.AreEqual(id, Interrupcoes.NaTela);
        }

        private bool Vem(float andamento = 0f) => Sexta.Interrupcao != null && Sexta.Interrupcao.Id != Outra && Sexta.Interrupcao.Andamento >= andamento;

        private VisualElement Achar(string nome) => Tela.Raiz.Q(nome);
        private Vector2 MeioDe(VisualElement e) => Tela.Mesa.WorldToLocal(e.worldBound.center);
        // Com folga: a Unity ignora a troca de um tamanho quase zero por zero, e um resto de milionésimos não se vê.
        private static bool Aparece(VisualElement e) => Mathf.Abs(e.resolvedStyle.scale.value.x) > 0.001f && Mathf.Abs(e.resolvedStyle.scale.value.y) > 0.001f;

        /// <summary>O que as interrupções mostram agora, nas camadas delas e na mesa.</summary>
        private List<string> NaTela()
        {
            var nomes = new List<string>();
            foreach (var camada in new[] { "interrupcoes", "interrupcoes-atras" })
                foreach (var filho in Achar(camada).Children())
                    if (Aparece(filho)) nomes.Add(filho.name);
            foreach (var nome in new[] { "terminal-falando", "gota-de-suor", "espia", "elevador_luz" })
            {
                var e = Achar(nome);
                if (Aparece(e) && Aparece(e.parent)) nomes.Add(nome);
            }
            return nomes;
        }

        private void NadaFicou(string onde)
        {
            CollectionAssert.IsEmpty(NaTela(), onde);
            Assert.IsNull(Interrupcoes.NaTela, onde);
            foreach (var nome in Janelas)
            {
                Assert.AreEqual(0f, Achar(nome).resolvedStyle.rotate.angle.value, onde + ": " + nome);
                // A guardada continua sem aparecer, e a que está na tela, inteira.
                var naTela = Sexta.Mesa.Janela(nome).NaTela;
                Assert.AreEqual(naTela ? Visibility.Visible : Visibility.Hidden, Achar(nome).resolvedStyle.visibility, onde + ": " + nome);
                Assert.AreEqual(naTela ? 1f : 0f, Achar(nome).resolvedStyle.scale.value.x, 0.001f, onde + ": " + nome);
            }
            foreach (var icone in Sexta.Mesa.Icones) Assert.AreEqual(0f, Achar("icone-" + icone.Id).resolvedStyle.rotate.angle.value, onde + ": " + icone.Id);
            Assert.AreEqual(1f, Achar("doca-ze_normal").resolvedStyle.scale.value.x, onde);
        }

        private IEnumerator Clicar(Vector2 onde)
        {
            _entrada.Por(Tela.Mesa, Tela.Mesa.LocalToWorld(onde), false);
            yield return Quadros(2);
            _entrada.Por(Tela.Mesa, Tela.Mesa.LocalToWorld(onde), true);
            yield return Quadros(2);
            _entrada.Por(Tela.Mesa, Tela.Mesa.LocalToWorld(onde), false);
            yield return Quadros(2);
        }

        // ---------------------------------------------------------------- testes

        [UnityTest]
        public IEnumerator CadaUma_Aparece_ESome_ENenhumaJanelaMudaDeLugar([ValueSource(nameof(Todas))] string id)
        {
            yield return Jogar(id);
            NadaFicou("antes");
            var antes = Janelas.Select(n => MeioDe(Achar(n))).ToArray();
            var estavam = Janelas.Select(n => Sexta.Mesa.Janela(n).NaTela).ToArray();
            yield return AteVir(id);
            var viu = new HashSet<string>();
            while (Sexta.Interrupcao != null)
            {
                viu.UnionWith(NaTela());
                for (var i = 0; i < Janelas.Length; i++) Assert.Less((MeioDe(Achar(Janelas[i])) - antes[i]).magnitude, 1.5f, $"{Janelas[i]} em {Sexta.Interrupcao.Andamento:0.00}");
                yield return null;
            }
            // Nestas duas, quem mostra é a sala inteira: a reação está nos testes da ala.
            if (id != "cadeira-7-gira" && id != "luz-pisca") Assert.Greater(viu.Count, 0, "ninguém viu");
            yield return Quadros(2);
            NadaFicou("depois");
            CollectionAssert.AreEqual(estavam, Janelas.Select(n => Sexta.Mesa.Janela(n).NaTela).ToArray(), "cada janela como estava, guardada ou aberta");
            Assert.AreEqual((0, 0, 0f), (Sexta.Arremessos, Sexta.CaosAbertos, Sexta.Travamento));
        }

        [UnityTest]
        public IEnumerator FalaDoTerminal_GuardadoNaoVem_AbertoMostraOComando()
        {
            yield return Jogar("terminal-fala", abreOTerminal: false);
            Assert.IsFalse(Sexta.Mesa.Janela("terminal").NaTela, "começa guardado");
            for (var fim = Sexta.Hora + 3; Sexta.Hora < fim;)
            {
                Assert.AreNotEqual("terminal-fala", Sexta.Interrupcao?.Id, "guardado, ninguém veria");
                yield return null;
            }
            NadaFicou("guardado");
            yield return AbrirOTerminal();
            yield return AteVir("terminal-fala", 0.7f);
            Assert.AreEqual(Visibility.Visible, Achar("terminal").resolvedStyle.visibility);
            Assert.IsTrue(Aparece(Achar("terminal")) && Aparece(Achar("terminal-falando")), "o comando na tela");
            var linhas = Achar("terminal-falando").Query<Label>().ToList();
            Assert.IsTrue(Aparece(linhas[1]), "e a resposta");
            StringAssert.StartsWith("$ ", linhas[0].text);
            CollectionAssert.Contains(Interrupcoes.Dados.De("terminal-fala").Falas, linhas[0].text.Substring(2) + "\n" + linhas[1].text);
        }

        [UnityTest]
        public IEnumerator Clique_RespondeNaHora_ENaoViraOutraCoisa([ValueSource(nameof(Clicaveis))] string id, [Values(100, 150)] int tamanho)
        {
            Opcoes.TamanhoDoTexto = tamanho;
            yield return Jogar(id);
            var respostas = 0;
            Tela.Botoes.AoResponder += (_, _) => respostas++;
            yield return AteVir(id, 0.3f);
            var ordem = Sexta.Mesa.VersaoDaOrdem;
            var onde = Interrupcoes.Alvo.center;
            _entrada.Por(Tela.Mesa, Tela.Mesa.LocalToWorld(onde), false);
            yield return null;
            _diario.Clear();
            onde = Interrupcoes.Alvo.center; // o avião não espera
            _entrada.Por(Tela.Mesa, Tela.Mesa.LocalToWorld(onde), true);
            yield return Quadros(2);
            Assert.AreNotEqual(id, Sexta.Interrupcao?.Id, "saiu de cena"); // a de faz de conta já pode ter entrado
            Assert.AreEqual(id, Interrupcoes.NaTela, "o gesto está passando");
            Assert.AreEqual(default(Rect), Interrupcoes.Alvo, "não se clica duas vezes");
            // Arrasta sem soltar: nada vem junto.
            for (var i = 1; i <= 5; i++)
            {
                _entrada.Por(Tela.Mesa, Tela.Mesa.LocalToWorld(onde + new Vector2(30f * i, -20f * i)), true);
                yield return null;
            }
            Assert.IsNull(Sexta.Mesa.JanelaNaMao);
            Assert.IsNull(Sexta.Mesa.IconeNaMao);
            _entrada.Por(Tela.Mesa, Tela.Mesa.LocalToWorld(onde), false);
            yield return Quadros(3);
            Assert.AreEqual((1, 0), (_diario.Count(a => a.Tipo == Aconteceu.InterrupcaoAcabou && a.Valor == 1), respostas));
            Assert.IsFalse(_diario.Any(a => a.Tipo == Aconteceu.Pegou || a.Tipo == Aconteceu.Arremessou || a.Tipo == Aconteceu.CliqueInutil || a.Tipo == Aconteceu.NaoServiu));
            Assert.AreEqual(ordem, Sexta.Mesa.VersaoDaOrdem, "nenhuma janela veio para a frente");
            yield return Ate(() => Interrupcoes.NaTela == null, "o fim do gesto", 4f);
            NadaFicou("depois do clique");
        }

        [UnityTest]
        public IEnumerator SemClique_OGestoContinuaDaMesa()
        {
            yield return Jogar("mimosa-passa");
            yield return AbrirOTerminal(); // é pelo título dele que se prova
            yield return AteVir("mimosa-passa", 0.52f);
            Assert.AreEqual(default(Rect), Interrupcoes.Alvo);
            var titulo = new Vector2(Sexta.Mesa.Janela("terminal").X + 60f, Sexta.Mesa.Janela("terminal").Y + 15f);
            _entrada.Por(Tela.Mesa, Tela.Mesa.LocalToWorld(titulo), false);
            yield return Quadros(2);
            _entrada.Por(Tela.Mesa, Tela.Mesa.LocalToWorld(titulo), true);
            yield return Quadros(2);
            Assert.AreEqual("terminal", Sexta.Mesa.JanelaNaMao?.Id);
            _entrada.Por(Tela.Mesa, Tela.Mesa.LocalToWorld(titulo), false);
            yield return Quadros(2);
            Assert.AreEqual("mimosa-passa", Interrupcoes.NaTela);
        }

        [UnityTest]
        public IEnumerator IconeNaMao_PassaNaFrenteDoZe()
        {
            yield return Jogar("ze-palpite");
            yield return AteVir("ze-palpite", 0.3f);
            var icone = Sexta.Mesa.Icone("clipe");
            _entrada.Por(Tela.Mesa, Tela.Mesa.LocalToWorld(new Vector2(icone.X, icone.Y)), false);
            yield return Quadros(2);
            _entrada.Por(Tela.Mesa, Tela.Mesa.LocalToWorld(new Vector2(icone.X, icone.Y)), true);
            yield return Quadros(3);
            Assert.AreEqual(icone, Sexta.Mesa.IconeNaMao);
            var camada = Achar("interrupcoes");
            Assert.Less(camada.resolvedStyle.opacity, 0.5f, "o alvo aparece atrás dele");
            // Na mão, o ícone sai da mesa para a camada de cima de tudo.
            var mao = Achar("mao");
            Assert.AreSame(mao, Achar("icone-clipe").parent);
            Assert.Greater(mao.parent.IndexOf(mao), mao.parent.IndexOf(Achar("treme")));
            _entrada.Por(Tela.Mesa, Tela.Mesa.LocalToWorld(new Vector2(icone.X, icone.Y)), false);
            yield return Quadros(3);
            Assert.AreEqual(1f, camada.resolvedStyle.opacity);
        }

        [UnityTest]
        public IEnumerator Pausa_ParaNoMeio_ContinuaDali_ESairLimpaTudo([ValueSource(nameof(Todas))] string id)
        {
            yield return Jogar(id);
            yield return AteVir(id, 0.4f);
            yield return _entrada.Teclar(Key.Escape);
            Assert.IsTrue(Sexta.Pausada);
            var parou = Sexta.Interrupcao.Andamento;
            var visto = NaTela();
            yield return new WaitForSecondsRealtime(0.4f);
            Assert.AreEqual(parou, Sexta.Interrupcao.Andamento);
            CollectionAssert.AreEqual(visto, NaTela());
            yield return _entrada.Teclar(Key.Escape);
            yield return Quadros(2);
            Assert.AreEqual(id, Interrupcoes.NaTela);
            Assert.Greater(Sexta.Interrupcao.Andamento, parou);
            yield return _entrada.Teclar(Key.Escape);
            yield return _entrada.Clicar(_jogo.Pausa.Raiz.Q("menu"));
            yield return _entrada.Clicar(_jogo.Pergunta.Raiz.Q("outro"));
            yield return Ate(() => _jogo.Pilha.Topo == _jogo.Menu, "o menu");
            NadaFicou("no menu");
        }

        // Sem peça, o fim da sexta não vira final, e sobra uma sexta só com a interrupção.
        private static void SemCombinacao(Numeros n) => n.Sexta.LimiteDaCombinacao = n.Sexta.Final.LimiteSemPeca = 1f;

        [UnityTest]
        public IEnumerator FimDaSexta_LimpaTudo([ValueSource(nameof(Todas))] string id)
        {
            yield return Jogar(id, dados => SemCombinacao(dados.Numeros));
            yield return AteVir(id);
            // As 18h caem no meio dela, seja qual for a duração.
            Tela.Dados.Numeros.Sexta.Duracao = (float)Sexta.Hora + 0.2f;
            yield return Ate(() => Sexta.Acabou, "as 18h", 15f);
            Assert.AreEqual(id, Sexta.Interrupcao?.Id, "acabou no meio dela");
            yield return Quadros(3);
            NadaFicou("às 18h");
        }

        [UnityTest]
        public IEnumerator Atualizacao_LimpaTudo([Values("mimosa-passa", "ze-palpite", "terminal-fala")] string id)
        {
            // A primeira sexta do save não tem atualização; a segunda tem uma. Aqui a primeira dura um instante.
            yield return Jogar(id, dados =>
            {
                SemCombinacao(dados.Numeros);
                dados.Numeros.Sexta.Duracao = 1.5f;
            });
            yield return Ate(() => _jogo.Pilha.Topo == _jogo.TelaDeFim, "o fim da primeira", 20f);
            var n = Tela.Dados.Numeros;
            n.Sexta.LimiteDaCombinacao = 480f;
            n.Sexta.Final.LimiteSemPeca = 550f;
            n.Sexta.Duracao = 600f;
            n.Diretor.Quietude = new[] { 0.1f, 0.1f }; // quase sempre há uma na tela
            yield return new WaitForSecondsRealtime(1f);
            yield return _entrada.Clicar(_jogo.TelaDeFim.Raiz.Q("outra"));
            yield return Ate(() => _jogo.Pilha.Topo == Tela && Sexta.Contexto.Numero == 2, "a segunda sexta", 30f);
            if (id == "terminal-fala") yield return AbrirOTerminal();
            var tinha = false;
            Tela.Passadas = 20;
            var fim = Time.realtimeSinceStartup + 90f;
            while (!Sexta.Atualizacao.Aberta && Time.realtimeSinceStartup < fim)
            {
                tinha |= Interrupcoes.NaTela != null;
                yield return null;
            }
            Tela.Passadas = 1;
            Assert.IsTrue(Sexta.Atualizacao.Aberta && tinha, "vieram antes de ela abrir");
            yield return Quadros(2);
            NadaFicou("na atualização");
        }

        [UnityTest]
        public IEnumerator MenosMovimento_ApareceParada([ValueSource(nameof(Todas))] string id)
        {
            Opcoes.MenosMovimento = Opcoes.MenosClarao = true;
            yield return Jogar(id);
            yield return AteVir(id, 0.36f);
            var nomes = NaTela();
            if (id != "cadeira-7-gira" && id != "luz-pisca" && id != "janela-espirra") Assert.Greater(nomes.Count, 0, "dá para ver");
            var antes = nomes.Select(n => Achar(n).worldBound.center).ToList();
            var mudou = 0f;
            while (Sexta.Interrupcao != null && Sexta.Interrupcao.Andamento < 0.5f)
            {
                for (var i = 0; i < nomes.Count; i++) mudou = Mathf.Max(mudou, (Achar(nomes[i]).worldBound.center - antes[i]).magnitude);
                foreach (var janela in Janelas) Assert.AreEqual(0f, Achar(janela).resolvedStyle.rotate.angle.value);
                yield return null;
            }
            Assert.Less(mudou, 1f);
            yield return Ate(() => Sexta.Interrupcao == null, "o fim");
            yield return Quadros(2);
            NadaFicou("no fim");
        }

        [UnityTest]
        public IEnumerator Textos_Cabem_ENaoCobremOQueSeEscreve([Values(100, 125, 150)] int tamanho)
        {
            Opcoes.TamanhoDoTexto = tamanho;
            yield return Jogar("ze-palpite");
            yield return AteVir("ze-palpite", 0.3f);
            var palpite = Tela.Raiz.Q<Label>("palpite");
            // Como o jogo o mostra, sem o teste trocar o texto.
            Assert.Greater(palpite.layout.width, 200f, $"{palpite.text}: {palpite.layout}");
            Tela.Passadas = 0;
            foreach (var fala in Interrupcoes.Dados.De("ze-palpite").Falas)
            {
                palpite.text = fala;
                yield return Quadros(3);
                var area = palpite.parent.layout; // o balão
                Assert.IsTrue(area.xMin >= 650f && area.yMin >= 640f && area.yMax <= 890f && area.xMax <= 1010f, $"{fala}: {area}");
                Assert.Greater(area.width, 1.5f * area.height, $"{fala}: o balão é deitado, não uma coluna de letras");
            }
            var quemEra = Tela.Raiz.Q<Label>("quem-era");
            foreach (var fala in Interrupcoes.Dados.De("telefone-toca").Falas)
            {
                quemEra.text = fala;
                yield return Quadros(3);
                Assert.IsTrue(quemEra.layout.xMin >= 0f && quemEra.layout.xMax <= 320f && quemEra.layout.yMin >= 690f, $"{fala}: {quemEra.layout}");
                Assert.Greater(quemEra.layout.width, quemEra.layout.height, fala);
            }
            var terminal = Achar("terminal-falando");
            var linhas = terminal.Query<Label>().ToList();
            foreach (var fala in Interrupcoes.Dados.De("terminal-fala").Falas)
            {
                linhas[0].text = "$ " + fala.Split('\n')[0];
                linhas[1].text = fala.Substring(fala.IndexOf('\n') + 1);
                yield return Quadros(3);
                Assert.LessOrEqual(linhas[1].layout.yMax, terminal.layout.height - 2f, fala);
                Assert.LessOrEqual(linhas[0].MeasureTextSize(linhas[0].text, 0f, VisualElement.MeasureMode.Undefined, 0f, VisualElement.MeasureMode.Undefined).x, linhas[0].layout.width, fala);
            }
        }

        [UnityTest]
        public IEnumerator Palpites_SoRepetemDepoisDeTodos()
        {
            yield return Jogar("ze-palpite", dados => dados.Numeros.Diretor.Interrupcoes[0].Duracao = 1f);
            var falas = new List<string>();
            var palpite = Tela.Raiz.Q<Label>("palpite");
            var quantas = Interrupcoes.Dados.De("ze-palpite").Falas.Count;
            while (falas.Count < quantas + 1)
            {
                yield return Ate(() => Vem(), "o Zé");
                yield return null;
                falas.Add(palpite.text);
                yield return Ate(() => Sexta.Interrupcao == null, "a volta dele");
            }
            Assert.AreEqual(quantas, falas.Take(quantas).Distinct().Count());
            Assert.AreNotEqual(falas[quantas - 1], falas[quantas]);
        }

        [UnityTest]
        public IEnumerator Desenhar_NaoCriaMemoria([ValueSource(nameof(Todas))] string id)
        {
            // O relógio quase para: o texto dele, que muda por minuto de jogo, não é das interrupções.
            yield return Jogar(id, dados => dados.Numeros.Sexta.Duracao = 1e7f);
            Tela.Passadas = 0; // quem anda a sexta é o teste
            while (!Vem()) Sexta.Passar(0.016f);
            void Andar(float ate)
            {
                while (Sexta.Interrupcao != null && Sexta.Interrupcao.Andamento < ate)
                {
                    Sexta.Passar(0.016f);
                    Tela.Atualizar(0.016f);
                }
            }
            // A primeira vez inteira aquece: o que só se cria uma vez, como uma pose que ainda não veio, não é custo por quadro.
            Andar(1f);
            while (!Vem())
            {
                Sexta.Passar(0.016f);
                Tela.Atualizar(0.016f);
            }
            Andar(0.03f);
            Assert.That(() => new int[8], Is.AllocatingGCMemory(), "a medida funciona");
            Assert.That(() => Andar(0.98f), Is.Not.AllocatingGCMemory());
            if (!Clicaveis.Contains(id)) yield break;
            while (!Vem(0.3f))
            {
                Sexta.Passar(0.016f);
                Tela.Atualizar(0.016f);
            }
            yield return Clicar(Interrupcoes.Alvo.center);
            Assert.AreEqual(id, Interrupcoes.NaTela);
            Assert.That(() =>
            {
                for (var i = 0; i < 40; i++) Tela.Atualizar(0.016f);
            }, Is.Not.AllocatingGCMemory());
        }
    }
}
