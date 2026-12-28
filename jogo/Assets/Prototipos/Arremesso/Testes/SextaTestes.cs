using System.Linq;
using Arremesso.Regras;
using NUnit.Framework;

namespace Arremesso.Testes
{
    public class SextaTestes
    {
        static void Lancar(Sexta s, Icone icone, Alvo alvo) { s.Lancar(); s.Bater(icone, alvo); }

        /// <summary>Resolve tudo o que aparece, menos o fogo do e-mail quando se quer buraco.</summary>
        static void Cuidar(Sexta s, float ate, bool deixarQueimarEmail)
        {
            while (s.Tempo < ate && s.Fim == Fim.EmAndamento)
            {
                s.Passar(1f);
                s.Usar(Icone.Cooler, Alvo.Email);
                s.Usar(Icone.Clipe, Alvo.Email);
                s.Usar(Icone.Mudo, Alvo.Chat);
                foreach (var j in s.EmChamas.ToArray())
                    if (j != Alvo.Email || !deixarQueimarEmail) s.Usar(Icone.Bombeirim, j);
            }
        }

        [Test]
        public void SemFazerNada_OFeriadoSalvaODia([Values(1, 2, 3, 4, 5, 6)] int semente)
        {
            var s = new Sexta(semente);
            s.Passar(Sexta.HoraDoFeriado + 1f);
            Assert.IsTrue(s.Feriado);
            Assert.IsEmpty(s.CaosAbertos);
            // 1 caos do minuto 1 ao 3 e 2 do 3 ao 5: (120 + 240) / 4 = 90.
            Assert.AreEqual(90f, s.Travamento, 0.5f);
            Assert.AreEqual(Fim.EmAndamento, s.Fim);
            float barra = s.Travamento;
            s.Passar(700f);
            TestContext.WriteLine($"MEDIDO semente {semente}: barra {barra:0.00}% no feriado, buracos {s.Buracos}, fim {s.Fim}");
            Assert.AreNotEqual(Fim.Travou, s.Fim);
        }

        [Test]
        public void SoResolvendo_SaiOEmailPerfeito([Values(1, 2, 3, 4, 5, 6)] int semente)
        {
            var s = new Sexta(semente);
            Cuidar(s, 700f, false);
            Assert.AreEqual(Fim.Perfeito, s.Fim);
        }

        [TestCase(Icone.Player, Alvo.Gravador, Fim.Churrasco)]
        [TestCase(Icone.Calculadora, Alvo.Impressora, Fim.Impressora)]
        public void Combinacao_ComPecaNoBuraco_DaOFinal(Icone icone, Alvo alvo, Fim final)
        {
            var s = new Sexta(1);
            s.Passar(10f);
            Lancar(s, icone, alvo);
            s.PrenderPeca();
            if (final == Fim.Impressora)
            {
                Assert.IsFalse(s.PorPecaNoEmail(), "sem buraco, a peça não entra");
                Lancar(s, Icone.Bombeirim, Alvo.Email);
            }
            Assert.IsTrue(s.PorPecaNoEmail());
            Cuidar(s, 700f, false);
            Assert.AreEqual(final, s.Fim);
        }

        [TestCase(Icone.Player, Alvo.Gravador, 1)]
        [TestCase(Icone.Calculadora, Alvo.Impressora, 0)]
        public void SoAFumacaDoFinal1FuraOEmail(Icone icone, Alvo alvo, int buracos)
        {
            var s = new Sexta(1);
            Lancar(s, icone, alvo);
            Assert.IsTrue(s.Usar(Icone.Bombeirim, alvo), "apaga o fogo antes de ele chegar ao e-mail");
            s.Passar(30f);
            Assert.AreEqual(buracos, s.Buracos);
            Assert.AreEqual(buracos > 0, s.PorPecaNoEmail());
        }

        [Test]
        public void ElNinoComCafe_QueimaOEmailInteiro()
        {
            var s = new Sexta(1);
            s.Passar(200f);
            Lancar(s, Icone.Temperatura, Alvo.Camera);
            Lancar(s, Icone.Cafe, Alvo.Bateria);
            Cuidar(s, 700f, true);
            Assert.AreEqual(Fim.EmBranco, s.Fim);
        }

        [Test]
        public void EmBrancoJaVisto_UmaPalavraSobrevive()
        {
            var s = new Sexta(1, new[] { Fim.EmBranco });
            for (int i = 0; i < 20; i++) Lancar(s, Icone.Bombeirim, Alvo.Email);
            Assert.AreEqual(s.Palavras.Count - 1, s.Buracos);
        }

        [Test]
        public void FinalJaVisto_ViraReprise()
        {
            var s = new Sexta(1, new[] { Fim.Churrasco });
            Lancar(s, Icone.Player, Alvo.Gravador);
            Assert.AreEqual(Peca.Nenhuma, s.Peca);
        }

        [Test]
        public void ChefePuxaAPecaSolta()
        {
            var s = new Sexta(1);
            Lancar(s, Icone.Player, Alvo.Gravador);
            s.Passar(Sexta.SegundosParaOChefePuxar + 1f);
            Assert.AreEqual(Peca.Nenhuma, s.Peca);
        }

        [Test]
        public void CaosIgnorado_TravaOComputador()
        {
            var s = new Sexta(1);
            Lancar(s, Icone.Calculadora, Alvo.Impressora);
            s.Passar(200f);
            Assert.AreEqual(Fim.Travou, s.Fim);
        }

        [Test]
        public void DepoisDoMinutoOito_NaoCombina()
        {
            var s = new Sexta(1);
            s.Lancar();
            Cuidar(s, Sexta.LimiteDaCombinacao + 1f, false);
            s.Bater(Icone.Calculadora, Alvo.Impressora);
            Assert.AreEqual(Peca.Nenhuma, s.Peca);
        }

        [Test]
        public void PerfeitoJaVisto_NinguemEmendaOFeriado()
        {
            var s = new Sexta(1, new[] { Fim.Perfeito });
            s.Passar(Sexta.HoraDoFeriado + 1f);
            Assert.IsFalse(s.Feriado);
        }
    }
}
