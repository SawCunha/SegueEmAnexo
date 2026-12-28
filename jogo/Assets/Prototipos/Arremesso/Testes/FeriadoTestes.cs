using System.Linq;
using Arremesso.Regras;
using NUnit.Framework;

namespace Arremesso.Testes
{
    /// <summary>As quatro correções pedidas depois de o usuário jogar.</summary>
    public class FeriadoTestes
    {
        static void Lancar(Sexta s, Icone icone, Alvo alvo) { s.Lancar(icone); s.Bater(icone, alvo); }

        /// <summary>Resolve com calma até a hora pedida e entrega a sexta no feriado.</summary>
        static Sexta NoFeriado(float ate, bool cuidar = true)
        {
            var s = new Sexta(1);
            while (s.Tempo < ate)
            {
                s.Passar(0.5f);
                foreach (var j in s.EmChamas.ToArray()) s.Usar(Icone.Bombeirim, j);
                s.Usar(Icone.Cooler, Alvo.Email);
                s.Usar(Icone.Clipe, Alvo.Email);
                s.Usar(Icone.Mudo, Alvo.Chat);
                if (cuidar) Ajuda.UmaDoFeriado(s);
            }
            Assert.IsTrue(s.Feriado);
            return s;
        }

        // 1. A última palavra.

        [TestCase(false, false)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        public void SemACombinacao_OFogoPoupaAUltimaPalavra(bool elNino, bool cafe)
        {
            var c = new Conquistas();
            var s = new Sexta(1);
            if (elNino) Lancar(s, Icone.Temperatura, Alvo.Camera);
            if (cafe) Lancar(s, Icone.Cafe, Alvo.Bateria);
            if (!elNino) Lancar(s, Icone.Player, Alvo.Gravador);
            QueimarTudo(s, c);
            Assert.AreEqual(s.Palavras.Count - 1, s.Buracos);
            Assert.IsTrue(s.PalavraPoupada);
            Assert.AreNotEqual(Fim.EmBranco, s.Fim);
            Assert.IsFalse(c.Tem("uma-palavra"), "a palavra protegida não conta");
        }

        [TestCase(true)]
        [TestCase(false)]
        public void ComACombinacao_EmQualquerOrdem_OFogoLevaTudo(bool cafePrimeiro)
        {
            var c = new Conquistas();
            var s = new Sexta(1);
            if (cafePrimeiro) Lancar(s, Icone.Cafe, Alvo.Bateria);
            Lancar(s, Icone.Temperatura, Alvo.Camera);
            if (!cafePrimeiro) Lancar(s, Icone.Cafe, Alvo.Bateria);
            s.AcenderLanterna(); // resolver a tela apagada não desfaz a combinação
            QueimarTudo(s, c);
            Assert.AreEqual(Fim.EmBranco, s.Fim);
        }

        /// <summary>Deixa o fogo chegar ao e-mail, mantém só ele queimando e chega às 18h sem travar.</summary>
        static void QueimarTudo(Sexta s, Conquistas c)
        {
            while (s.Fim == Fim.EmAndamento)
            {
                s.Passar(1f);
                if (s.EmChamas.Contains(Alvo.Email))
                    foreach (var j in s.EmChamas.ToArray()) if (j != Alvo.Email) s.Usar(Icone.Bombeirim, j);
                s.Usar(Icone.Cooler, Alvo.Email);
                s.Usar(Icone.Clipe, Alvo.Email);
                s.Usar(Icone.Mudo, Alvo.Chat);
                s.Usar(Icone.Temperatura, Alvo.Camera);
                c.Conferir(s);
            }
            Assert.AreNotEqual(Fim.Travou, s.Fim);
        }

        // 2. A lanterna.

        [Test]
        public void Lanterna_ResolveATelaApagada_UmaVez_EATelaContinuaEscura()
        {
            var s = new Sexta(1);
            Assert.IsFalse(s.AcenderLanterna(), "sem tela apagada não há lanterna");
            Lancar(s, Icone.Cafe, Alvo.Bateria);
            s.Passar(50f);
            float antes = s.Travamento;
            Assert.AreEqual(12.5f, antes, 0.1f);
            Assert.IsTrue(s.AcenderLanterna());
            Assert.AreEqual(antes - Sexta.AlivioAoResolver, s.Travamento, 0.01f);
            Assert.IsEmpty(s.CaosAbertos);
            Assert.IsTrue(s.Escura && s.LanternaAcesa);
            Assert.IsFalse(s.AcenderLanterna(), "mudar de lugar não alivia de novo");
            Assert.AreEqual(1, s.Resolvidos);
            float parada = s.Travamento;
            s.Passar(5f);
            Assert.AreEqual(parada, s.Travamento, 0.01f, "parou de travar");
        }

        [Test]
        public void ChamaArremessada_PoeFogoNoAlvo_ENaoResolve()
        {
            var s = new Sexta(1);
            Assert.IsFalse(s.Reage(Icone.Chama, Alvo.Chat), "sem tela apagada não há chama");
            Lancar(s, Icone.Cafe, Alvo.Bateria);
            Lancar(s, Icone.Chama, Alvo.Chat);
            CollectionAssert.AreEqual(new[] { Alvo.Chat }, s.EmChamas);
            Assert.IsFalse(s.LanternaAcesa);
            CollectionAssert.Contains(s.CaosAbertos, Caos.TelaApagada);
            Assert.AreEqual(2, s.Arremessos);
            Assert.IsFalse(s.Reage(Icone.Chama, Alvo.Bateria));
        }

        // 3. O feriado.

        [Test]
        public void Feriado_ComecaEmSilencio_EOsTresCaosChegamEscalonados()
        {
            var s = NoFeriado(Sexta.HoraDosIcones - 1f);
            Assert.IsEmpty(s.CaosAbertos, "um minuto de silêncio");
            s.Passar(2f);
            CollectionAssert.AreEqual(new[] { Caos.IconesCaindo }, s.CaosAbertos);
            s = NoFeriado(Sexta.HoraDaProva + 1f, cuidar: false);
            CollectionAssert.Contains(s.CaosAbertos, Caos.ProvaDeGente);
            CollectionAssert.DoesNotContain(s.CaosAbertos, Caos.Webcam);
            s.Passar(Sexta.HoraDaWebcam + 1f - s.Tempo);
            CollectionAssert.Contains(s.CaosAbertos, Caos.Webcam);
        }

        [TestCase(true, false)]
        [TestCase(false, true)]
        public void ForaDoFeriado_NaoHaCaosDoFinal9(bool jaViu, bool arremessou)
        {
            var s = new Sexta(1, jaViu ? new[] { Fim.Perfeito } : null);
            if (arremessou) s.Lancar();
            while (s.Fim == Fim.EmAndamento)
            {
                s.Passar(1f);
                foreach (var j in s.EmChamas.ToArray()) s.Usar(Icone.Bombeirim, j);
                s.Usar(Icone.Cooler, Alvo.Email);
                s.Usar(Icone.Clipe, Alvo.Email);
                s.Usar(Icone.Mudo, Alvo.Chat);
                Assert.IsFalse(s.CaosAbertos.Any(c => c is Caos.IconesCaindo or Caos.ProvaDeGente or Caos.Webcam));
            }
            Assert.IsEmpty(s.Caindo);
            Assert.AreEqual(Fim.Ok, s.Fim);
        }

        [Test]
        public void IconeQueCai_ValeComoArremessoParaOFinal9_MasNaoNosDadosNemNasConquistas()
        {
            var c = new Conquistas();
            var s = NoFeriado(Sexta.HoraDosIcones + 1f, cuidar: false);
            s.Passar(Sexta.SegundosDaQueda);
            Assert.AreEqual(1, s.Quedas);
            Assert.AreEqual(0, s.Arremessos);
            while (s.Fim == Fim.EmAndamento) { s.Passar(0.5f); Ajuda.UmaDoFeriado(s); c.Conferir(s); }
            Assert.AreEqual(1, s.Quedas);
            Assert.AreEqual(Fim.Ok, s.Fim);
            Assert.IsFalse(c.Tem("primeiro-arremesso"));
        }

        [Test]
        public void IconeNaMao_NaoCai()
        {
            var s = NoFeriado(Sexta.HoraDosIcones + 1f, cuidar: false);
            var icone = s.Caindo.Single();
            s.Segurar(icone);
            float queda = s.Queda(icone);
            s.Passar(3f);
            Assert.AreEqual(queda, s.Queda(icone));
            s.Largar();
            s.Passar(1f);
            Assert.Greater(s.Queda(icone), queda, "largado sem devolver, volta a cair");
            Assert.IsTrue(s.Devolver(icone));
            Assert.IsFalse(s.Devolver(icone));
        }

        [Test]
        public void OitoIconesDevolvidos_ResolvemOCaos()
        {
            var s = NoFeriado(Sexta.HoraDosIcones - 1f);
            int antes = s.Resolvidos, devolvidos = 0;
            while (s.Tempo < Sexta.HoraDaProva - 1f)
            {
                s.Passar(0.5f);
                foreach (var i in s.Caindo.ToArray()) if (s.Devolver(i)) devolvidos++;
            }
            Assert.AreEqual(8, devolvidos);
            Assert.AreEqual(0, s.Quedas);
            Assert.AreEqual(antes + 1, s.Resolvidos);
            Assert.IsEmpty(s.CaosAbertos);
        }

        [Test]
        public void Prova_ErroRecomeca_AcertoAprova()
        {
            var s = NoFeriado(Sexta.HoraDaProva - 1f);
            s.Passar(2f);
            s.Marcar(1);
            s.Marcar(1);
            s.Marcar(3);
            Assert.AreEqual(2, s.Marcados.Count);
            s.Marcar(0);
            Assert.IsEmpty(s.Marcados);
            CollectionAssert.Contains(s.CaosAbertos, Caos.ProvaDeGente);
            foreach (int i in new[] { 1, 3, 5 }) s.Marcar(i);
            CollectionAssert.DoesNotContain(s.CaosAbertos, Caos.ProvaDeGente);
        }

        [TestCase(Caos.IconesCaindo)]
        [TestCase(Caos.ProvaDeGente)]
        [TestCase(Caos.Webcam)]
        [TestCase(null)]
        public void Final9_PedeOsTresResolvidos(Caos? ignorado)
        {
            var s = new Sexta(1);
            while (s.Fim == Fim.EmAndamento)
            {
                s.Passar(0.5f);
                foreach (var j in s.EmChamas.ToArray()) s.Usar(Icone.Bombeirim, j);
                s.Usar(Icone.Cooler, Alvo.Email);
                s.Usar(Icone.Clipe, Alvo.Email);
                s.Usar(Icone.Mudo, Alvo.Chat);
                if (ignorado != Caos.IconesCaindo) foreach (var i in s.Caindo.ToArray()) s.Devolver(i);
                if (ignorado != Caos.ProvaDeGente) foreach (int i in new[] { 1, 3, 5 }) s.Marcar(i);
                if (ignorado != Caos.Webcam) s.EnviarSelfie();
            }
            Assert.AreEqual(ignorado == null ? Fim.Perfeito : Fim.Ok, s.Fim);
        }

        // 4. O jogo ao vivo.

        [Test]
        public void JogoAoVivo_EsperaTrintaSegundosDepoisDosDez_MasPodeVoar()
        {
            var s = new Sexta(1);
            Lancar(s, Icone.Calculadora, Alvo.Impressora);
            Assert.IsTrue(s.Usar(Icone.Player, Alvo.Chat));
            float barra = s.Travamento;
            s.Passar(9.9f);
            Assert.AreEqual(barra, s.Travamento, 0.01f);
            s.Passar(29f);
            Assert.Greater(s.Travamento, barra + 10f);
            Assert.IsFalse(s.Usar(Icone.Player, Alvo.Chat), "ainda na espera");
            Assert.IsTrue(s.Reage(Icone.Player, Alvo.Gravador));
            Lancar(s, Icone.Player, Alvo.Gravador);
            Assert.AreEqual(Peca.Zip, s.Peca, "arremessar vale na espera");
            s.Passar(1.2f);
            Assert.IsTrue(s.Usar(Icone.Player, Alvo.Chat));
        }

        // Muitas sextas inteiras, com três jeitos de jogar.

        const int Sementes = 300;

        static Sexta Jogar(int semente, float segundosPorAcao)
        {
            var s = new Sexta(semente);
            while (s.Fim == Fim.EmAndamento)
            {
                if (segundosPorAcao <= 0f) { s.Passar(700f); break; }
                s.Passar(segundosPorAcao);
                UmaAcao(s);
            }
            return s;
        }

        static void UmaAcao(Sexta s)
        {
            if (Ajuda.UmaDoFeriado(s)) return;
            if (s.EmChamas.Count > 0) s.Usar(Icone.Bombeirim, s.EmChamas.Last() == Alvo.Email || !s.EmChamas.Contains(Alvo.Email) ? s.EmChamas.Last() : Alvo.Email);
            else if (s.CaosAbertos.Contains(Caos.Figurinhas)) s.Usar(Icone.Cooler, Alvo.Email);
            else if (s.CaosAbertos.Contains(Caos.SemCiano)) s.Usar(Icone.Clipe, Alvo.Impressora);
            else if (s.CaosAbertos.Contains(Caos.Valsa)) s.Usar(Icone.Mudo, Alvo.Chat);
        }

        [Test]
        public void Parado_SempreChegaAoFeriado_ESoPerdeParaOsCaosDoFinal9()
        {
            var fins = Enumerable.Range(1, Sementes).Select(i =>
            {
                var s = new Sexta(i);
                s.Passar(Sexta.HoraDoFeriado + 1f);
                Assert.IsTrue(s.Feriado && s.Fim == Fim.EmAndamento, $"semente {i}");
                Assert.IsEmpty(s.CaosAbertos);
                float noFeriado = s.Travamento;
                s.Passar(700f);
                Assert.AreEqual(Fim.Travou, s.Fim);
                Assert.Greater(s.Tempo, Sexta.HoraDosIcones);
                return (noFeriado, s.Tempo, caos: string.Join("+", s.CaosAbertos), s.Quedas);
            }).ToArray();
            TestContext.WriteLine($"MEDIDO parado: {fins.Min(f => f.noFeriado):0.0} a {fins.Max(f => f.noFeriado):0.0}% no feriado; " +
                $"trava entre {fins.Min(f => f.Tempo):0.0} e {fins.Max(f => f.Tempo):0.0} s; caos abertos: {string.Join(" / ", fins.Select(f => f.caos).Distinct())}; quedas {fins.Max(f => f.Quedas)}");
        }

        /// <summary>Só mede: quem perde, e quando, conforme o ritmo.</summary>
        [Test]
        public void Ritmo_Medicao([Values(8f, 10f, 11f, 12f, 13f, 14f, 15f, 16f, 18f, 20f, 25f, 30f)] float segundosPorAcao)
        {
            var sextas = Enumerable.Range(1, Sementes).Select(i => Jogar(i, segundosPorAcao)).ToArray();
            var travadas = sextas.Where(s => s.Fim == Fim.Travou).ToArray();
            TestContext.WriteLine($"MEDIDO ritmo {segundosPorAcao:0} s: derrota {100f * travadas.Length / Sementes:0}%, antes do feriado {travadas.Count(s => !s.Feriado)}, " +
                $"pico médio {sextas.Average(s => s.PicoDoTravamento):0}%, quedas {sextas.Average(s => s.Quedas):0.0}" +
                (travadas.Length > 0 ? $", trava aos {travadas.Average(s => s.Tempo):0} s" : ""));
        }

        /// <summary>Só mede: arremessa a calculadora entre 70 e 270 s e resolve por prioridade, com o ritmo variando 40% para os lados.</summary>
        [Test]
        public void RitmoComCombinacao_Medicao([Values(5f, 8f, 10f, 11f, 12f, 13f, 14f, 15f, 16f, 20f, 25f)] float ritmo)
        {
            int perdeu = 0, final7 = 0;
            for (int i = 1; i <= 1000; i++)
            {
                var s = new Sexta(i);
                var sorte = new System.Random(i * 7 + 1);
                float combina = 70f + (float)sorte.NextDouble() * 200f, proxima = ritmo;
                while (s.Fim == Fim.EmAndamento)
                {
                    s.Passar(0.5f);
                    if (s.Arremessos == 0 && s.Tempo >= combina) Lancar(s, Icone.Calculadora, Alvo.Impressora);
                    if (s.Tempo < proxima) continue;
                    proxima = s.Tempo + ritmo * (0.6f + 0.8f * (float)sorte.NextDouble());
                    AgirComPeca(s);
                }
                if (s.Fim == Fim.Travou) perdeu++;
                if (s.Fim == Fim.Impressora) final7++;
            }
            TestContext.WriteLine($"MEDIDO com combinação, {ritmo:0} s: derrota {perdeu / 10f:0.0}%, final 7 {final7 / 10f:0.0}%");
        }

        static void AgirComPeca(Sexta s)
        {
            if (s.Peca != Peca.Nenhuma && !s.PecaPresa && s.PrenderPeca()) return;
            if (s.Peca != Peca.Nenhuma && !s.PecaNoEmail)
            {
                if (s.Buracos > 0) s.PorPecaNoEmail();
                else Lancar(s, Icone.Bombeirim, Alvo.Email);
                return;
            }
            if (s.EmChamas.Count > 0) { s.Usar(Icone.Bombeirim, s.EmChamas.Contains(Alvo.Email) ? Alvo.Email : s.EmChamas.First()); return; }
            if (s.Usar(Icone.Cooler, Alvo.Email) || s.Usar(Icone.Clipe, Alvo.Email) || s.Usar(Icone.Mudo, Alvo.Chat)) return;
            if (s.Travamento > 40f) s.Usar(Icone.Temperatura, Alvo.Chat);
        }

        [TestCase("parado", 0f)]
        [TestCase("devagar", 8f)]
        [TestCase("busca o 9", 4f)]
        [TestCase("no limite", 5f)]
        [TestCase("no limite", 6f)]
        public void Simulacao(string quem, float segundosPorAcao)
        {
            var sextas = Enumerable.Range(1, Sementes).Select(i => Jogar(i, segundosPorAcao)).ToArray();
            string fins = string.Join(", ", sextas.GroupBy(s => s.Fim).OrderBy(g => g.Key).Select(g => $"{g.Key} {g.Count()}"));
            TestContext.WriteLine($"MEDIDO {quem}, {segundosPorAcao} s por ação: {fins}; quedas em média {sextas.Average(s => s.Quedas):0.0}; " +
                $"pico médio {sextas.Average(s => s.PicoDoTravamento):0}%; fim em média aos {sextas.Average(s => s.Tempo):0} s; " +
                $"com buraco {sextas.Count(s => s.Buracos > 0)}");
            Assert.IsFalse(sextas.Any(s => s.Fim == Fim.EmBranco));
            if (quem == "parado") Assert.IsFalse(sextas.Any(s => s.Fim == Fim.Perfeito));
            if (quem == "busca o 9") Assert.IsTrue(sextas.All(s => s.Fim == Fim.Perfeito));
        }
    }
}
