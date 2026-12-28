using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace SegueEmAnexo.Testes
{
    /// <summary>O gesto, a mesa e o e-mail, cada um sozinho; e o custo de tudo junto.</summary>
    public class PartesTestes
    {
        private static readonly NumerosDaMao DaMao = new NumerosDaMao { Limiar = 900, Janela = 0.08f, Minimo = 0.02f };

        // ---------------------------------------------------------------- mão

        [TestCase(890f, false)]
        [TestCase(910f, true)]
        public void Mao_ComparaAVelocidadeComOLimiar(float rapidez, bool arremessa)
        {
            var mao = new Mao(DaMao);
            mao.Pegar(0, 0, 0);
            for (var i = 1; i <= 30; i++) mao.Mover(i / 60.0, rapidez * i / 60f, 0);
            Assert.AreEqual(rapidez, mao.Avaliar().Rapidez, 1f);
            Assert.AreEqual(arremessa, mao.Avaliar().Arremessa);
        }

        [Test]
        public void Mao_CorrerPararESoltar_NaoArremessa()
        {
            var mao = new Mao(DaMao);
            mao.Pegar(0, 0, 0);
            for (var i = 1; i <= 10; i++) mao.Mover(i / 60.0, 50f * i, 0);
            Assert.IsTrue(mao.Avaliar().Arremessa);
            mao.Mover(0.6, 500, 0); // nenhuma amostra enquanto esteve parada
            Assert.IsFalse(mao.Avaliar().Arremessa);
        }

        [Test]
        public void Mao_DeMilAmostrasPorSegundo_NaoEstoura()
        {
            var mao = new Mao(DaMao);
            mao.Pegar(0, 0, 0);
            for (var i = 1; i <= 5000; i++) mao.Mover(i / 8000.0, i * 0.2f, 0);
            Assert.AreEqual(1600, mao.Avaliar().Rapidez, 5f);
        }

        private sealed class SempreArremessa : IMao
        {
            public void Pegar(double tempo, float x, float y) { }
            public void Mover(double tempo, float x, float y) { }
            public Soltura Avaliar() => new Soltura(true, 2000, 0);
        }

        [Test]
        public void OutroGesto_EntraSemMudarAMesa()
        {
            var contexto = Mundo.Contexto(1, 3, true);
            contexto.Mao = new SempreArremessa();
            var j = new Jogador(new Sexta(Mundo.Calmo(), contexto));
            j.PegarIcone("clipe");
            j.Soltar();
            Assert.AreEqual(1, j.Sexta.Arremessos);
        }

        // ---------------------------------------------------------------- mesa

        [Test]
        public void Mira_MostraOQueVaiAcontecer()
        {
            var j = Mundo.Jogar();
            j.Arremessar("player", "gravador");
            j.PegarIcone("antivirus");
            j.Levar(j.Aberta("gravador").Area.CentroX, j.Aberta("gravador").Area.CentroY, 0.15f);
            Assert.IsTrue(j.Sexta.Mesa.Mira.Arremessa);
            j.Passar(0.15);
            Assert.IsFalse(j.Sexta.Mesa.Mira.Arremessa);
            Assert.AreEqual("gravador", j.Sexta.Mesa.AlvoDaMira.Id);
            Assert.IsTrue(j.Sexta.Mesa.MiraServe);
            j.Soltar();
            Assert.IsFalse(j.Aberta("gravador").EmChamas);
        }

        [Test]
        public void Tabela_QuicaEAcerta()
        {
            var j = Mundo.Jogar();
            // Sai para a esquerda, bate na borda e volta para a impressora.
            j.Arremessar("calculadora", -400, 520, 3500);
            var acertou = j.Diario.Single(a => a.Tipo == Aconteceu.Acertou);
            Assert.AreEqual("impressora", acertou.Alvo);
            Assert.AreEqual(1, acertou.Valor);
            Assert.IsTrue(j.Diario.Any(a => a.Tipo == Aconteceu.Quicou));
        }

        [Test]
        public void ArremessoNoMaximo_NaoAtravessaNemOAlvoPequeno()
        {
            var numeros = Mundo.Calmo().Numeros;
            var passo = numeros.Voo.VelocidadeMaxima * Sexta.Passo;
            foreach (var lugar in numeros.Lugares) Assert.Less(passo, lugar.Altura + numeros.Voo.Raio * 2);
        }

        [Test]
        public void IconePegoNoAr_VoltaASerDaMao()
        {
            var j = Mundo.Jogar();
            j.PegarIcone("clipe");
            j.Levar(276, 296, 0.08f);
            j.Soltar();
            var clipe = j.Icone("clipe");
            j.Passar(0.1);
            Assert.AreEqual(EstadoDoIcone.Voando, clipe.Estado);
            j.Sexta.Ponteiro(clipe.X, clipe.Y, true);
            j.Sexta.Passar(1f / 120);
            Assert.AreEqual(EstadoDoIcone.NaMao, clipe.Estado);
            Assert.AreEqual(1, j.Sexta.Arremessos, "o arremesso já contou");
        }

        [Test]
        public void PerderOPonteiro_DevolveOIcone_SemContar()
        {
            var j = Mundo.Jogar();
            j.PegarIcone("clipe");
            j.Levar(800, 300, 0.1f);
            j.Sexta.PerderPonteiro();
            j.Passar(1);
            Assert.AreEqual(EstadoDoIcone.EmCasa, j.Icone("clipe").Estado);
            Assert.AreEqual(0, j.Sexta.Arremessos);
        }

        [Test]
        public void JanelaArrastada_FicaNaFrente_MasOEmailFicaAoFundo()
        {
            var j = Mundo.Jogar();
            ArrastarOTitulo(j, "chat", -400, 110);
            Assert.AreEqual("chat", j.Sexta.Mesa.Ordem.Last(janela => janela.Aberta).Id);
            ArrastarOTitulo(j, "email", 0, 100);
            Assert.AreEqual("email", j.Sexta.Mesa.Ordem[0].Id);
        }

        [Test]
        public void AlvoDaDoca_NaoSeArrasta_NemDanca()
        {
            var j = Mundo.Jogar();
            var antes = j.Aberta("impressora").Area;
            j.Apertar(antes.CentroX, antes.Y + 5);
            j.Levar(900, 500, 0.2f);
            j.Soltar();
            j.Caos("valsa").Abrir();
            j.Passar(3);
            Assert.AreNotEqual(0, j.Aberta("chat").BalancoX, "a valsa toca");
            Assert.AreEqual((antes.X, antes.Y), (j.Aberta("impressora").Area.X, j.Aberta("impressora").Area.Y));
        }

        private static void ArrastarOTitulo(Jogador j, string id, float dx, float dy)
        {
            var janela = j.Aberta(id);
            var antes = janela.Area;
            j.Apertar(antes.X + 30, antes.Y + 10);
            j.Levar(antes.X + 30 + dx, antes.Y + 10 + dy, 0.2f);
            j.Soltar();
            Assert.AreEqual(antes.X + dx, janela.X, 1f);
            Assert.AreEqual(antes.Y + dy, janela.Y, 1f);
        }

        // ---------------------------------------------------------------- e-mail

        private static Email Escrito(string texto = "um dois tres ok cinco")
        {
            var email = new Email(texto, 3);
            while (email.Escrever(out _)) { }
            return email;
        }

        [Test]
        public void Email_UmaLetraPorTecla_EOFogoSoComeOQueJaFoiEscrito()
        {
            var email = new Email("um dois ok", 1);
            Assert.AreEqual(-1, email.Queimar(new Sorteio(1)));
            email.Escrever(out var completou);
            Assert.AreEqual(-1, completou);
            Assert.AreEqual(1, email[0].Letras);
            Assert.AreEqual(-1, email.Queimar(new Sorteio(1)), "palavra pela metade não queima");
            email.Escrever(out completou);
            Assert.AreEqual(0, completou);
            Assert.AreEqual(0, email.Queimar(new Sorteio(1)));
            email.Escrever(out _);
            Assert.AreEqual(1, email[1].Letras, "primeiro o texto que falta, depois o buraco");
        }

        [Test]
        public void Email_ReescreverFechaOBuraco_MasNaoOOcupado()
        {
            var email = Escrito("um dois ok");
            email.Queimar(new Sorteio(1));
            Assert.AreEqual(1, email.Buracos);
            Assert.IsTrue(email.Por(0));
            Assert.IsFalse(email.Escrever(out _));
            email.Tirar(0);
            while (email.Escrever(out _)) { }
            Assert.AreEqual(0, email.Buracos);
            Assert.AreEqual(3, email.Vivas);
        }

        [Test]
        public void Email_OFogoNuncaLevaOOk()
        {
            var email = Escrito();
            for (var i = 0; i < 4; i++) Assert.GreaterOrEqual(email.Queimar(new Sorteio((ulong)i)), 0);
            Assert.IsFalse(email.Poupou);
            Assert.AreEqual(-1, email.Queimar(new Sorteio(9)));
            Assert.IsTrue(email.Poupou);
            Assert.IsTrue(email[3].Viva);
        }

        [Test]
        public void Email_VenceOBuracoMaior_ENoEmpateAMaisNova()
        {
            var email = Escrito();
            for (var i = 0; i < 4; i++) email.Queimar(new Sorteio((ulong)i)); // sobram "um dois tres" e "cinco"
            Assert.AreEqual(-1, email.Vencedora());
            Assert.IsTrue(email.Por(2));
            Assert.AreEqual(3, email.EspacoDa(2));
            Assert.IsTrue(email.Por(0));
            Assert.AreEqual(1, email.EspacoDa(0));
            Assert.AreEqual(2, email.Vencedora());
            Assert.IsFalse(email.Por(1));

            email = Escrito("um ok dois");
            email.Queimar(new Sorteio(1));
            email.Queimar(new Sorteio(1));
            email.Por(1);
            email.Por(0);
            Assert.AreEqual(0, email.Vencedora());
        }

        [Test]
        public void NenhumaTecla_EntraNoNucleo()
        {
            // Os comandos de tecla não têm por onde receber qual foi.
            foreach (var metodo in typeof(Sexta).GetMethods().Where(m => m.Name == "Tecla"))
                Assert.IsTrue(metodo.GetParameters().All(p => p.ParameterType == typeof(double)));
            foreach (var arquivo in Directory.GetFiles("Assets/SegueEmAnexo/Nucleo", "*.cs", SearchOption.AllDirectories))
                StringAssert.DoesNotContain("KeyCode", File.ReadAllText(arquivo), arquivo);
        }

        // ---------------------------------------------------------------- custo

        /// <summary>Todos os caos abertos, doze avisos, cinco janelas em chamas e um ícone voando de vez em quando.</summary>
        private static Jogador PiorCena()
        {
            var j = Mundo.JogarComAtualizacao();
            j.EscreverTudo();
            j.Arremessar("player", "gravador");
            j.Arremessar("calculadora", "impressora");
            for (var i = 0; i < 9; i++)
            {
                var aviso = j.Aberta("aviso-ciano");
                j.Clicar(aviso.X + aviso.Modelo.Botao[0] + 10, aviso.Y + aviso.Modelo.Botao[1] + 10);
            }
            j.Arremessar("cooler", "gravador");
            j.Passar(16);
            Assert.AreEqual(5, j.Sexta.CaosAbertos);
            Assert.GreaterOrEqual(j.Sexta.Mesa.Janelas.Count(janela => janela.EmChamas), 4);
            Assert.AreEqual(17, j.Sexta.Mesa.Janelas.Count(janela => janela.Aberta) - 1);
            return j;
        }

        private static void Quadros(Sexta s, int quantos)
        {
            for (var i = 0; i < quantos; i++)
            {
                // Um arremesso a cada 2 s, uma tecla por quadro.
                var t = i % 120;
                s.Ponteiro(76 + (t < 10 ? t * 60 : 0), 296, t > 0 && t < 10);
                s.Tecla();
                s.Passar(1f / 60);
            }
        }

        [Test]
        public void Passar_NaoCriaMemoriaPorQuadro()
        {
            var s = PiorCena().Sexta;
            Quadros(s, 130); // a primeira volta prepara o que é preguiçoso
            Assert.That(() => new int[8], Is.AllocatingGCMemory(), "a medida funciona");
            Assert.That(() => Quadros(s, 480), Is.Not.AllocatingGCMemory());
            Assert.IsFalse(s.Acabou);
        }

        [Test]
        public void Passar_ComTudoAberto_CabeNaMeta()
        {
            var s = PiorCena().Sexta;
            Quadros(s, 130);
            const int quantos = 900;
            var tempos = new double[quantos];
            for (var i = 0; i < quantos; i++)
            {
                var relogio = Stopwatch.StartNew();
                Quadros(s, 1);
                tempos[i] = relogio.Elapsed.TotalMilliseconds;
            }
            Assert.IsFalse(s.Acabou);
            Array.Sort(tempos);
            var recado = $"Sexta.Passar, pior cena, 60 quadros por segundo: mediana {tempos[quantos / 2]:0.000} ms, 99% até {tempos[quantos * 99 / 100]:0.000} ms, pior {tempos[quantos - 1]:0.000} ms";
            TestContext.WriteLine(recado);
            Assert.Less(tempos[quantos / 2], 0.5, recado);
        }

        // ---------------------------------------------------------------- robô

        [Test]
        public void Robo_QueAgeACada8s_VenceSempre([Values(7, 1)] int final)
        {
            var placar = Robo.Jogar(LeitorDaPartida.Ler(), Mundo.Texto, final, 8, 10, 1);
            Assert.AreEqual(10, placar.Vitorias);
        }

        /// <summary>A tabela para comparar com camera-e-atualizacao.md, depois de mudar um número. Demora minutos: só roda se pedirem.</summary>
        [Test, Explicit]
        public void Robo_Tabela([Values(7, 1)] int final, [Values(5, 8, 10, 12, 14)] int aCada, [Values] bool aoAcaso)
        {
            const int sextas = 1000;
            var placar = Robo.Jogar(LeitorDaPartida.Ler(), Mundo.Texto, final, aCada, sextas, 1, aoAcaso);
            TestContext.WriteLine($"vence {placar.Vitorias * 100f / sextas:0.0}%, empata {placar.Empates * 100f / sextas:0.0}%, perde {placar.Derrotas * 100f / sextas:0.0}%, pico médio {placar.Pico:0.0}");
        }
    }
}
