using NUnit.Framework;

namespace SegueEmAnexo.Testes
{
    public class ContaDaTelaAzulTestes
    {
        private const float Saida = 0.25f, Passo = 1f / 60f;

        [TestCase(ContaDaTelaAzul.PrimeiraVez)]
        [TestCase(ContaDaTelaAzul.OutrasVezes)]
        [TestCase(ContaDaTelaAzul.Rapida)]
        public void CarregouLogo_DuraOTempoDaTabela(float duracao)
        {
            var conta = new ContaDaTelaAzul(duracao, Saida);
            var tempo = 0f;
            var antes = 0;
            while (!conta.Terminou && tempo < 10f)
            {
                conta.Passar(Passo, Passo, 1f);
                tempo += Passo;
                Assert.GreaterOrEqual(conta.Porcento, antes);
                antes = conta.Porcento;
            }
            Assert.AreEqual(100, conta.Porcento);
            Assert.AreEqual(duracao, tempo + Saida, 0.06f);
        }

        [Test]
        public void NuncaPassaDoQueCarregou_ENaoVolta()
        {
            var conta = new ContaDaTelaAzul(ContaDaTelaAzul.PrimeiraVez, Saida);
            for (var i = 0; i < 600; i++) conta.Passar(Passo, Passo, 0.4f);
            Assert.That(conta.Porcento, Is.InRange(1, 40));
            var antes = conta.Porcento;
            conta.Passar(Passo, Passo, 0.1f);
            Assert.AreEqual(antes, conta.Porcento);
            Assert.IsFalse(conta.Terminou);
        }

        [Test]
        public void SoPula_DepoisDeCarregar()
        {
            var conta = new ContaDaTelaAzul(ContaDaTelaAzul.PrimeiraVez, Saida);
            conta.Passar(Passo, Passo, 0.99f);
            Assert.IsFalse(conta.Pular());
            conta.Passar(Passo, Passo, 1f);
            Assert.IsTrue(conta.Pular());
            Assert.IsTrue(conta.Terminou);
            Assert.AreEqual(100, conta.Porcento);
        }

        // O aviso conta o relógio, e não a animação: num PC travando, a pessoa esperou do mesmo jeito.
        [Test]
        public void Demora_AvisaAos8s_EOfereceVoltarAos20()
        {
            var conta = new ContaDaTelaAzul(ContaDaTelaAzul.PrimeiraVez, Saida);
            conta.Passar(0.05f, 7.9f, 0.5f);
            Assert.AreEqual(DemoraDaTelaAzul.Nenhuma, conta.Demora);
            conta.Passar(0.05f, 0.2f, 0.5f);
            Assert.AreEqual(DemoraDaTelaAzul.Avisa, conta.Demora);
            conta.Passar(0.05f, 12f, 0.5f);
            Assert.AreEqual(DemoraDaTelaAzul.OfereceVoltar, conta.Demora);
        }
    }
}
