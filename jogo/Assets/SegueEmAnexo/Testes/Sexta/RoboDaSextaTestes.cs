using NUnit.Framework;

namespace SegueEmAnexo.Testes
{
    /// <summary>O robô das demonstrações chega aonde se pede, para uma demonstração quebrada não parecer jogo quebrado.</summary>
    public class RoboDaSextaTestes
    {
        private static Sexta Jogar(int final, bool cuida, ulong semente, int numero, params int[] vistos)
        {
            var sexta = Mundo.JogarComAtualizacao(semente, numero, vistos).Sexta;
            var robo = new RoboDaSexta(sexta) { Final = final, Cuida = cuida };
            while (!sexta.Acabou)
            {
                robo.Quadro(1f / 60);
                sexta.Passar(1f / 60);
            }
            return sexta;
        }

        [Test]
        public void Robo_FazOFinalPedido([Values(1, 7)] int final, [Values(3u, 4u, 5u)] uint semente, [Values(1, 3)] int numero)
        {
            var sexta = Jogar(final, true, semente, numero);
            Assert.AreEqual(final, sexta.Final?.Id, $"{sexta.Desfecho} aos {sexta.Hora:0} s, travamento {sexta.PicoDoTravamento:0}");
        }

        [Test]
        public void Robo_EmpataEPerde()
        {
            Assert.AreEqual(Desfecho.Empate, Jogar(0, true, 6, 3).Desfecho);
            Assert.AreEqual(Desfecho.Derrota, Jogar(0, false, 7, 3).Desfecho);
            Assert.IsTrue(Jogar(7, true, 5, 3, 7).TeveReprise);
        }
    }
}
