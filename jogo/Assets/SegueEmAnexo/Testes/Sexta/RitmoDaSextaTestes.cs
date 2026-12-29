using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace SegueEmAnexo.Testes
{
    /// <summary>O ritmo de verdade: a agenda dos caos, as interrupções leves e o diretor, com todos os finais.</summary>
    public class RitmoDaSextaTestes
    {
        private static readonly int[] Finais = { 1, 3, 4, 6, 7 };

        private static Jogador Jogar(ulong semente = 1, int numero = 3) => new Jogador(new Sexta(Mundo.SemAtualizacao(LeitorDaPartida.Ler()), Mundo.Contexto(semente, numero, true)));

        /// <summary>Sem caos do dia, e só com esta interrupção.</summary>
        private static Jogador So(string id, Action<Numeros> muda = null)
        {
            var dados = Mundo.SemAtualizacao(LeitorDaPartida.Ler());
            dados.Numeros.Sexta.Agenda.Primeiro = new[] { 590f, 590f };
            dados.Numeros.Diretor.Interrupcoes.RemoveAll(i => i.Id != id);
            dados.Numeros.Diretor.MexeACada = 1;
            muda?.Invoke(dados.Numeros);
            return new Jogador(new Sexta(dados, Mundo.Contexto(1, 3, true)));
        }

        // Pedido do usuário: nas sextas de verdade, nenhuma janela muda de lugar sozinha. A regra de mexer continua no diretor,
        // e quem a testa põe o efeito na mão.
        private static void Mexer(Numeros n, string id, EfeitoDaInterrupcao efeito, float forca)
        {
            var i = n.Diretor.Interrupcoes.Find(x => x.Id == id);
            (i.Efeito, i.Forca) = (efeito, forca);
        }

        private static void Soprando(Numeros n) => Mexer(n, "ventilador", EfeitoDaInterrupcao.Sopra, 26);

        [Test]
        public void NosDadosDeVerdade_NenhumaMexeEmJanela() =>
            Assert.IsFalse(LeitorDaPartida.Ler().Numeros.Diretor.Interrupcoes.Any(i => i.Efeito == EfeitoDaInterrupcao.Pula || i.Efeito == EfeitoDaInterrupcao.Sopra));

        private static void AteInterromper(Jogador j) => j.PassarAte(() => j.Sexta.Interrupcao != null, 16);

        /// <summary>O maior tempo sem nada visível, fora do feriado e da atualização.</summary>
        public static double MaiorVazio(IEnumerable<Acontecimento> diario, double fim)
        {
            double antes = 0, vazio = 0;
            bool fora = false, atualizando = false;
            foreach (var a in diario.Where(a => Diretor.Visivel(a.Tipo)))
            {
                if (!fora && !atualizando) vazio = Math.Max(vazio, a.Hora - antes);
                antes = a.Hora;
                if (a.Tipo == Aconteceu.Feriado) fora = true;
                if (a.Tipo == Aconteceu.FeriadoNaoVingou) fora = false;
                if (a.Tipo != Aconteceu.Atualizacao) continue;
                if (a.DaAtualizacao.Tipo == TipoDeAcontecimento.Abriu) atualizando = true;
                if (a.DaAtualizacao.Tipo == TipoDeAcontecimento.Fechou) atualizando = false;
            }
            return fora || atualizando ? vazio : Math.Max(vazio, fim - antes);
        }

        // ---------------------------------------------------------------- nunca parada

        [Test]
        public void NuncaPassam15s_SemNadaVisivel([Values(1, 3, 4, 6, 7)] int final, [Values(5, 14)] int aCada)
        {
            for (ulong semente = 1; semente <= 5; semente++)
            {
                var j = Robo.Jogando(LeitorDaPartida.Ler(), Mundo.Texto, final, aCada, semente, false, 3);
                Assert.LessOrEqual(MaiorVazio(j.Diario, j.Sexta.Hora), 15, $"semente {semente}");
            }
        }

        [Test]
        public void NuncaPassam15s_NemParaQuemSoOlha([Values(1, 2, 3)] int numero)
        {
            for (ulong semente = 1; semente <= 5; semente++)
            {
                var j = Mundo.JogarDeVerdade(semente, numero);
                j.PassarAte(600);
                Assert.LessOrEqual(MaiorVazio(j.Diario, j.Sexta.Hora), 15, $"semente {semente}");
            }
        }

        [Test]
        public void NuncaPassam15s_ComUmIconeParadoNaMao()
        {
            var j = Jogar();
            j.PegarIcone("clipe");
            j.Passar(90);
            Assert.LessOrEqual(MaiorVazio(j.Diario, j.Sexta.Hora), 15);
            Assert.AreEqual(EstadoDoIcone.NaMao, j.Icone("clipe").Estado);
        }

        // ---------------------------------------------------------------- agenda

        [Test]
        public void PrimeiroCaos_VemCedo_ENaEstreiaSoDepoisDaDica()
        {
            for (ulong semente = 1; semente <= 20; semente++)
                foreach (var (numero, de, ate) in new[] { (3, 20, 25), (1, 62, 68) })
                {
                    var j = Jogar(semente, numero);
                    j.PassarAte(() => j.Sexta.CaosAbertos > 0, 70);
                    Assert.That(j.Sexta.Hora, NUnit.Framework.Is.InRange(de, ate + 0.1));
                }
        }

        [Test]
        public void Caos_NaoSeEmpilham_EORitmoCresce()
        {
            var agenda = LeitorDaPartida.Ler().Numeros.Sexta.Agenda;
            double manha = 0, tarde = 0;
            for (ulong semente = 1; semente <= 20; semente++)
            {
                var j = Jogar(semente);
                var antes = 0;
                j.AoPassar = () =>
                {
                    if (j.Sexta.CaosAbertos > antes) Assert.LessOrEqual(j.Sexta.CaosAbertos, agenda.Aperto);
                    antes = j.Sexta.CaosAbertos;
                };
                j.Cuidar(600);
                var horas = j.Diario.Where(a => a.Tipo == Aconteceu.CaosAbriu).Select(a => a.Hora).ToList();
                for (var i = 1; i < horas.Count; i++) Assert.GreaterOrEqual(horas[i] - horas[i - 1], agenda.Folga - 0.02);
                Assert.Greater(horas.Count, 3);
                manha += horas.Count(h => h < 280);
                tarde += horas.Count(h => h >= 280 && h < 560);
            }
            Assert.Greater(tarde, manha * 1.3);
        }

        [Test]
        public void DepoisDeUmAperto_HaUmRespiro()
        {
            var j = Jogar();
            var agenda = j.Sexta.Dados.Numeros.Sexta.Agenda;
            foreach (var id in new[] { "santinhos", "crachas", "tarifa" }) j.Caos(id).Abrir();
            j.PassarAte(40);
            Assert.AreEqual(agenda.Aperto, j.Sexta.CaosAbertos, "a hora do próximo já passou, e ele espera");
            j.Resolver(j.Caos("tarifa"));
            var aliviou = j.Diario.Last(a => a.Tipo == Aconteceu.Resolveu).Hora;
            j.PassarAte(aliviou + agenda.Respiro - 0.1);
            Assert.AreEqual(2, j.Sexta.CaosAbertos);
            j.Passar(0.2);
            Assert.AreEqual(3, j.Sexta.CaosAbertos);
        }

        [Test]
        public void QuemNaoFazNada_AindaChegaAoFeriadoPertoDe90()
        {
            for (ulong semente = 1; semente <= 20; semente++)
            {
                var j = Jogar(semente);
                j.PassarAte(300);
                Assert.That(j.Sexta.Travamento, NUnit.Framework.Is.InRange(84f, 92f));
                j.PassarAte(600);
                Assert.AreEqual(Desfecho.Derrota, j.Sexta.Desfecho);
            }
        }

        [Test]
        public void ApagarOFogo_DaFolegoAteAProximaVizinha()
        {
            var j = new Jogador(new Sexta(Mundo.Calmo(), Mundo.Contexto(1, 3, true)));
            j.Arremessar("calculadora", "impressora");
            j.Passar(29); // a segunda janela já queima, e a terceira está por um fio
            j.Usar("antivirus", "impressora");
            var apagou = j.Diario.Last(a => a.Tipo == Aconteceu.ApagouFogo).Hora;
            j.PassarAte(apagou + 14.9);
            Assert.IsFalse(j.Diario.Any(a => a.Tipo == Aconteceu.PegouFogo && a.Hora > apagou));
            j.Passar(0.2);
            Assert.AreEqual(1, j.Diario.Count(a => a.Tipo == Aconteceu.PegouFogo && a.Hora > apagou));
        }

        // ---------------------------------------------------------------- interrupções

        [Test]
        public void Interrupcoes_SaoPeloMenosOito_ENaoRepetemAteAcabar()
        {
            var j = Jogar();
            var todas = j.Sexta.Dados.Numeros.Diretor.Interrupcoes;
            Assert.GreaterOrEqual(todas.Count, 8);
            j.Cuidar(600);
            var vieram = j.Diario.Where(a => a.Tipo == Aconteceu.Interrompeu).Select(a => a.Alvo).ToList();
            var leves = vieram.Where(id => todas.Find(i => i.Id == id).Efeito == EfeitoDaInterrupcao.Nenhum).ToList();
            // A que pede uma janela à vista não conta: o terminal fica guardado.
            var quantas = Math.Min(leves.Count, todas.Count(i => i.Efeito == EfeitoDaInterrupcao.Nenhum && i.ComJanela == null));
            Assert.Greater(vieram.Count, 8);
            Assert.AreEqual(quantas, leves.Take(quantas).Distinct().Count());
            for (var i = 1; i < vieram.Count; i++) Assert.AreNotEqual(vieram[i - 1], vieram[i]);
        }

        [Test]
        public void Interrupcao_NaoEhCaos_EAcabaSozinha()
        {
            var j = So("mimosa-passa");
            AteInterromper(j);
            Assert.That(j.Sexta.Hora, NUnit.Framework.Is.InRange(9, 12.1));
            j.Passar(4);
            Assert.AreEqual(0.5f, j.Sexta.Interrupcao.Andamento, 0.02f);
            j.Passar(4.1);
            Assert.IsNull(j.Sexta.Interrupcao);
            Assert.AreEqual(0, j.Sexta.CaosAbertos);
            Assert.AreEqual(0, j.Sexta.Travamento);
            Assert.AreEqual(0, j.Sexta.Resolvidos);
            Assert.AreEqual(0, j.Diario.Last(a => a.Tipo == Aconteceu.InterrupcaoAcabou).Valor);
        }

        [Test]
        public void Dispensar_SoValeNasQuePedemClique([Values("telefone-toca", "mimosa-passa")] string id)
        {
            var j = So(id);
            j.Sexta.Dispensar(); // sem nenhuma, não faz nada
            AteInterromper(j);
            j.Sexta.Dispensar();
            j.UmQuadro();
            Assert.AreEqual(id == "telefone-toca", j.Sexta.Interrupcao == null);
            Assert.AreEqual(id == "telefone-toca" ? 1 : 0, j.Diario.Count(a => a.Tipo == Aconteceu.InterrupcaoAcabou && a.Valor == 1));
        }

        [Test]
        public void IconeEscorrega_EVolta([Values] bool menosMovimento)
        {
            var j = So("icone-escorrega");
            j.Sexta.Mesa.SemDanca = menosMovimento;
            AteInterromper(j);
            var icone = j.Sexta.Interrupcao.Icone;
            var casa = icone.Modelo.Casa;
            j.Passar(1.5);
            Assert.AreEqual(menosMovimento ? casa[1] : casa[1] + 45, icone.Y, 1f);
            Assert.AreEqual(EstadoDoIcone.EmCasa, icone.Estado);
            j.Passar(2);
            Assert.AreEqual((casa[0], casa[1]), (icone.X, icone.Y));
        }

        [Test]
        public void JanelaEspirra_EMudaDeLugar_SemTamparNada()
        {
            var mudaram = 0;
            for (ulong semente = 1; semente <= 30; semente++)
            {
                var dados = Mundo.SemAtualizacao(LeitorDaPartida.Ler());
                dados.Numeros.Sexta.Agenda.Primeiro = new[] { 590f, 590f };
                dados.Numeros.Diretor.Interrupcoes.RemoveAll(i => i.Id != "janela-espirra");
                dados.Numeros.Diretor.MexeACada = 1;
                Mexer(dados.Numeros, "janela-espirra", EfeitoDaInterrupcao.Pula, 150);
                var j = new Jogador(new Sexta(dados, Mundo.Contexto(semente, 3, true)));
                AteInterromper(j);
                var janela = j.Sexta.Interrupcao.Janela;
                var antes = janela.Area;
                Assert.AreNotEqual("email", janela.Id);
                j.Passar(1.3);
                Assert.IsNull(j.Sexta.Interrupcao);
                var depois = janela.Area;
                var m = dados.Numeros.Mesa;
                Assert.GreaterOrEqual(depois.X, m.JanelaDeX);
                Assert.LessOrEqual(depois.X + depois.Largura, m.Largura);
                Assert.LessOrEqual(depois.Y + depois.Altura, m.Chao);
                foreach (var alvo in j.Sexta.Mesa.Janelas.Where(x => x.Modelo.Fixa || x.Id == "email"))
                    Assert.IsTrue(!depois.Toca(alvo.Area) || antes.Toca(alvo.Area), $"{janela.Id} tampou {alvo.Id}");
                if (Math.Abs(depois.X - antes.X) + Math.Abs(depois.Y - antes.Y) > 50) mudaram++;
            }
            Assert.Greater(mudaram, 15);
        }

        [Test]
        public void JanelaEspirra_NaoEscolheAGuardadaNemAMaximizada()
        {
            var escolhidas = new HashSet<string>();
            for (ulong semente = 1; semente <= 10; semente++)
            {
                var dados = Mundo.SemAtualizacao(LeitorDaPartida.Ler());
                dados.Numeros.Sexta.Agenda.Primeiro = new[] { 590f, 590f };
                dados.Numeros.Diretor.Interrupcoes.RemoveAll(i => i.Id != "janela-espirra");
                dados.Numeros.Diretor.MexeACada = 1;
                Mexer(dados.Numeros, "janela-espirra", EfeitoDaInterrupcao.Pula, 150);
                var j = new Jogador(new Sexta(dados, Mundo.Contexto(semente, 3, true)));
                j.Aberta("camera").Maximizada = true; // o terminal já começa guardado
                AteInterromper(j);
                escolhidas.Add(j.Sexta.Interrupcao.Janela?.Id);
            }
            CollectionAssert.AreEquivalent(new[] { "chat" }, escolhidas);
        }

        [Test]
        public void DaAla_ComACameraGuardada_NaoVem()
        {
            var j = So("luz-pisca");
            j.Aberta("camera").Minimizada = true;
            j.Passar(16);
            Assert.IsFalse(j.Diario.Any(a => a.Tipo == Aconteceu.Interrompeu), "ninguém veria");
        }

        [Test]
        public void FalaDoTerminal_SoVemComEleAVista()
        {
            var j = So("terminal-fala");
            j.Passar(16);
            Assert.IsFalse(j.Diario.Any(a => a.Tipo == Aconteceu.Interrompeu), "guardado, ninguém veria");
            var botao = j.Sexta.Mesa.Barra.Single(b => b.Id == "terminal").Area;
            j.Clicar(botao.CentroX, botao.CentroY);
            AteInterromper(j);
            Assert.AreEqual("terminal-fala", j.Sexta.Interrupcao.Id);
        }

        [Test]
        public void UmaQueNaoCabe_NaoSeguraOBaralho()
        {
            var dados = Mundo.SemAtualizacao(LeitorDaPartida.Ler());
            dados.Numeros.Sexta.Agenda.Primeiro = new[] { 590f, 590f };
            var outras = new[] { "mimosa-passa", "telefone-toca", "aviaozinho" };
            dados.Numeros.Diretor.Interrupcoes.RemoveAll(i => i.Id != "terminal-fala" && !outras.Contains(i.Id));
            var j = new Jogador(new Sexta(dados, Mundo.Contexto(1, 3, true)));
            j.Passar(300);
            var vieram = j.Diario.Where(a => a.Tipo == Aconteceu.Interrompeu).Select(a => a.Alvo).ToArray();
            Assert.Greater(vieram.Length, 12);
            CollectionAssert.DoesNotContain(vieram, "terminal-fala");
            for (var i = 0; i + 5 <= vieram.Length; i++) CollectionAssert.IsSubsetOf(outras, vieram.Skip(i).Take(5).ToArray(), $"a partir da {i}ª: o baralho recomeça");
        }

        [Test]
        public void IconeEscorrega_SoUmQueSeVe()
        {
            var j = So("icone-escorrega");
            var chat = j.Aberta("chat");
            (chat.X, chat.Y, chat.Largura, chat.Altura) = (0, 36, 140, 944); // em cima da primeira coluna de ícones
            AteInterromper(j);
            Assert.AreEqual(192, j.Sexta.Interrupcao.Icone.X, "o coberto ninguém vê");
        }

        [Test]
        public void Ventilador_SopraEVolta_ENuncaParaAFaixaDosIcones()
        {
            var j = So("ventilador", Soprando);
            var email = j.Aberta("email");
            var (antes, doca) = (email.Area.X, j.Aberta("impressora").Area.X);
            AteInterromper(j);
            j.Passar(2);
            Assert.AreEqual(antes + 26, email.Area.X, 1f);
            Assert.AreEqual(doca, j.Aberta("impressora").Area.X);
            j.Passar(2.1);
            Assert.AreEqual(antes, email.Area.X, 0.5f);
        }

        [Test]
        public void QuemPegaAlgo_NaoEhAtrapalhado()
        {
            var j = So("ventilador", Soprando);
            AteInterromper(j);
            j.Passar(1);
            var chat = j.Aberta("chat");
            var antes = chat.Area.X;
            j.PegarIcone("clipe");
            Assert.IsNull(j.Sexta.Interrupcao, "ela sai de cena");
            var onde = chat.Area.X;
            Assert.AreEqual(antes, onde, 2f, "sem salto");
            j.Passar(20);
            Assert.AreEqual(onde, chat.Area.X, "com um ícone na mão, nada se mexe");
            Assert.AreEqual(1, j.Diario.Count(a => a.Tipo == Aconteceu.Interrompeu), "só havia essa, e ela mexe na mesa");
        }

        [Test]
        public void JanelaNaMao_NaoSaltaComOVento()
        {
            var j = So("ventilador", Soprando);
            AteInterromper(j);
            j.Passar(2);
            var chat = j.Aberta("chat");
            var antes = chat.Area;
            j.Apertar(antes.X + 40, antes.Y + 10);
            j.Passar(0.5);
            Assert.AreEqual(antes.X, chat.Area.X, 1f);
        }

        [Test]
        public void ComCaosDemais_SoEntraNoLimite_ESemTocarNaMesa()
        {
            var j = So("mimosa-passa", n => n.Diretor.Interrupcoes.Add(new DadosDaInterrupcao { Id = "x", Duracao = 1, Efeito = EfeitoDaInterrupcao.Sopra, Forca = 20 }));
            foreach (var id in new[] { "santinhos", "crachas", "tarifa" }) j.Caos(id).Abrir();
            j.UmQuadro();
            Assert.AreEqual(3, j.Sexta.CaosAbertos);
            j.Passar(13.9);
            Assert.AreEqual(0, j.Diario.Count(a => a.Tipo == Aconteceu.Interrompeu));
            j.Passar(0.3);
            Assert.AreEqual("mimosa-passa", j.Sexta.Interrupcao.Id);
        }

        [Test]
        public void NoFeriado_NadaInterrompe()
        {
            var j = Jogar();
            while (!j.Sexta.AlaFora && !j.Sexta.Acabou)
                if (!j.ResolverUm()) j.Passar(0.5);
            Assert.IsTrue(j.Sexta.AlaFora);
            var saiu = j.Sexta.Hora;
            while (j.Sexta.AlaFora)
                if (!j.ResolverUm()) j.UmQuadro();
            Assert.IsFalse(j.Diario.Any(a => a.Tipo == Aconteceu.Interrompeu && a.Hora > saiu && a.Hora < j.Sexta.Hora - 1));
        }

        // ---------------------------------------------------------------- mesma semente, custo e dados

        [Test]
        public void MesmosComandos_ComCliqueNasInterrupcoes_DaoAMesmaSexta([Values(1ul, 7ul)] ulong semente)
        {
            var j = Mundo.JogarDeVerdade(semente);
            var cliques = new List<double>();
            j.AoPassar = () =>
            {
                if (j.Sexta.Interrupcao == null || !j.Sexta.Interrupcao.Dados.Clique || j.Sexta.Interrupcao.Andamento < 0.3f || j.Sexta.Acabou) return;
                cliques.Add(j.Sexta.Agora);
                j.Sexta.Dispensar();
            };
            j.Cuidar(600);
            var esperado = Mundo.Retrato(j.Sexta, j.Diario);
            StringAssert.Contains("Interrompeu", esperado);
            Assert.Greater(cliques.Count, 0);
            foreach (var quadros in new[] { 30, 60, 144 })
            {
                var sexta = Mundo.JogarDeVerdade(semente).Sexta;
                var diario = new List<Acontecimento>();
                int gesto = 0, clique = 0;
                while (!sexta.Acabou)
                {
                    var fim = sexta.Agora + 1.0 / quadros;
                    for (; gesto < j.Gestos.Count && j.Gestos[gesto].Tempo <= fim; gesto++)
                    {
                        for (; clique < cliques.Count && cliques[clique] <= j.Gestos[gesto].Tempo; clique++) sexta.Dispensar(cliques[clique]);
                        Jogador.Enviar(sexta, j.Gestos[gesto]);
                    }
                    sexta.Passar(1f / quadros);
                    diario.AddRange(sexta.Acontecimentos);
                }
                Assert.AreEqual(esperado, Mundo.Retrato(sexta, diario), $"{quadros} quadros por segundo");
            }
        }

        [Test]
        public void Interrupcoes_NaoCriamMemoriaPorQuadro()
        {
            var j = So("ventilador", n =>
            {
                n.Diretor.Quietude = new[] { 0.5f, 0.6f };
                n.Diretor.Interrupcoes.AddRange(LeitorDaPartida.Ler().Numeros.Diretor.Interrupcoes.Where(i => i.Id != "ventilador"));
                foreach (var i in n.Diretor.Interrupcoes) i.Duracao = 0.4f;
            });
            var s = j.Sexta;
            j.Passar(12);
            void Quadros()
            {
                for (var i = 0; i < 600; i++) s.Passar(1f / 60);
            }
            Assert.That(() => new int[8], Is.AllocatingGCMemory(), "a medida funciona");
            Assert.That(Quadros, Is.Not.AllocatingGCMemory());
        }

        [TestCase("\"quietude\": [9, 12]", "\"quietude\": [12, 9]")]
        [TestCase("\"id\": \"mimosa-passa\"", "\"id\": \"luz-pisca\"")]
        [TestCase("\"duracao\": 8", "\"duracao\": 0")]
        [TestCase("\"efeito\": \"escorrega\"", "\"efeito\": \"espalha\"")]
        [TestCase("\"primeiro\": [20, 25]", "\"primeiro\": [20]")]
        [TestCase("\"aperto\": 3", "\"aperto\": 0")]
        public void NumeroErrado_EhErroAoAbrir(string certo, string errado)
        {
            var texto = Resources.Load<TextAsset>("Dados/numeros").text;
            StringAssert.Contains(certo, texto);
            Assert.That(() => Numeros.Ler(texto.Replace(certo, errado)), Throws.Exception);
        }

        /// <summary>As metas do robô, com folga para poucas sextas. A tabela inteira sai de <see cref="Robo_Metas"/>.</summary>
        [Test]
        public void Robo_A8s_VenceEmTodosOsFinais([Values(1, 3, 4, 6, 7)] int final) =>
            Assert.GreaterOrEqual(Robo.Jogar(LeitorDaPartida.Ler(), Mundo.Texto, final, 8, 20, 1).Vitorias, 19);

        [Test, Explicit]
        public void Robo_Metas([ValueSource(nameof(Finais))] int final, [Values(5, 8, 10, 12, 14)] int aCada)
        {
            const int sextas = 200;
            var vence = Robo.Jogar(LeitorDaPartida.Ler(), Mundo.Texto, final, aCada, sextas, 1).Vitorias * 100f / sextas;
            TestContext.WriteLine($"vence {vence:0.0}%");
            var (de, ate) = aCada <= 8 ? (95, 100) : aCada == 10 ? (90, 100) : aCada == 12 ? (60, 95) : (30, 80);
            Assert.That(vence, NUnit.Framework.Is.InRange(de - 3, ate + 3)); // três pontos de sorte
        }
    }
}
