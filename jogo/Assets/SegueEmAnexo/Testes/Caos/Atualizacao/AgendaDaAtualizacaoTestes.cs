using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace SegueEmAnexo.Testes
{
    /// <summary>Quando a atualização vem, quando espera e quando desiste.</summary>
    public class AgendaDaAtualizacaoTestes
    {
        private static readonly DadosDaAtualizacao Dados = PartidaDeMentira.Dados();

        private static List<AtualizacaoMarcada> Sortear(int sexta, ulong semente, MemoriaDaAtualizacao memoria = null) =>
            AgendaDaAtualizacao.Sortear(Dados, memoria ?? new MemoriaDaAtualizacao(), sexta, new SorteioDaAtualizacao(semente));

        [Test]
        public void NenhumaNaPrimeira_UmaNaSegunda_DuasDepois()
        {
            for (ulong semente = 0; semente < 200; semente++)
            {
                Assert.AreEqual(0, Sortear(1, semente).Count);
                Assert.AreEqual(1, Sortear(2, semente).Count);
                Assert.AreEqual(2, Sortear(3, semente).Count);
                Assert.AreEqual(2, Sortear(50, semente).Count);
            }
        }

        [Test]
        public void DuasNaMesmaSexta_TemFormasESistemasDiferentes_NosHorariosCertos()
        {
            for (ulong semente = 0; semente < 2000; semente++)
            {
                var a = Sortear(3, semente);
                Assert.AreNotEqual(a[0].Forma, a[1].Forma);
                Assert.AreNotEqual(a[0].Sistema, a[1].Sistema);
                Assert.That(a[0].Hora, Is.InRange(100, 165)); // 1:40 a 2:45
                Assert.That(a[1].Hora, Is.InRange(330, 440)); // 5:30 a 7:20
            }
        }

        [Test]
        public void ARara_VemUmaEmCadaOito()
        {
            var raras = 0;
            for (ulong semente = 0; semente < 4000; semente++) raras += Sortear(3, semente).Count(a => a.Rara);
            Assert.That(raras / 8000.0, Is.InRange(0.11, 0.14));
        }

        [Test]
        public void Rodizio_NenhumSistemaRepeteSeguido_EAsSeisAparecemLogo()
        {
            var pior = 0;
            for (ulong semente = 0; semente < 300; semente++)
            {
                var memoria = new MemoriaDaAtualizacao();
                var vistos = new List<SistemaDoPc>();
                var sexta = 1;
                for (; !memoria.ViuAsSeis(); sexta++)
                {
                    foreach (var a in Sortear(sexta, semente * 1000 + (ulong)sexta, memoria))
                    {
                        vistos.Add(a.Sistema);
                        memoria.Marcar(a.Sistema, a.Forma);
                    }
                    Assert.Less(sexta, 30);
                }
                pior = Math.Max(pior, sexta - 1);
                for (var i = 1; i < vistos.Count; i++) Assert.AreNotEqual(vistos[i - 1], vistos[i], "semente " + semente);
                foreach (var tres in Enumerable.Range(0, vistos.Count / 3)) Assert.AreEqual(3, vistos.Skip(tres * 3).Take(3).Distinct().Count());
            }
            TestContext.WriteLine("As seis versões aparecem no máximo até a sexta " + pior);
            Assert.LessOrEqual(pior, 8);
        }

        [Test]
        public void SextaInteira_AbreNaHoraMarcada_TresSegundosDepoisDoAviso()
        {
            for (ulong semente = 0; semente < 40; semente++)
            {
                var agenda = Sortear(3, semente);
                var partida = PartidaDeMentira.Sexta(3, new MemoriaDaAtualizacao(), semente);
                partida.Travamento = -200; // longe do limite
                partida.Passar(600);
                var avisos = partida.Diario.Where(d => d.tipo == TipoDeAcontecimento.Avisou).ToList();
                var abriu = partida.Diario.Where(d => d.tipo == TipoDeAcontecimento.Abriu).ToList();
                var fechou = partida.Diario.Where(d => d.tipo == TipoDeAcontecimento.Fechou).ToList();
                Assert.AreEqual(2, abriu.Count, "semente " + semente);
                for (var i = 0; i < 2; i++)
                {
                    Assert.AreEqual(agenda[i].Hora, abriu[i].hora, 0.02);
                    Assert.AreEqual(3, abriu[i].hora - avisos[i].hora, 0.02);
                }
                Assert.LessOrEqual(fechou.Zip(abriu, (f, a) => f.hora - a.hora).Sum(), 20.02); // 20 s, ou 3% da sexta
            }
        }

        [Test]
        public void IconeNaMao_SeguraAJanela_ComOBalaoAVista()
        {
            var partida = PartidaDeMentira.Com(FormaDaAtualizacao.Espera);
            partida.Passar(3); // o balão sai aos 2 s
            Assert.AreEqual(FaseDaAtualizacao.Aviso, partida.Atualizacao.Fase);
            partida.IconeNaMaoOuNoAr = true;
            partida.Passar(10);
            Assert.AreEqual(FaseDaAtualizacao.Aviso, partida.Atualizacao.Fase);
            partida.IconeNaMaoOuNoAr = false;
            partida.Passar(PartidaDeMentira.Passo);
            Assert.IsTrue(partida.Atualizacao.Aberta);
            Assert.AreEqual(1, partida.Diario.Count(d => d.tipo == TipoDeAcontecimento.Avisou));
        }

        [Test]
        public void AcertoNoMeioDoAviso_TiraOBalao_EAvisaDeNovoDezSegundosDepois()
        {
            var partida = PartidaDeMentira.Com(FormaDaAtualizacao.Espera);
            partida.Passar(3);
            partida.DesdeOAcerto = 0;
            partida.Passar(9.9);
            Assert.AreEqual(FaseDaAtualizacao.Nada, partida.Atualizacao.Fase);
            partida.Passar(0.2);
            Assert.AreEqual(FaseDaAtualizacao.Aviso, partida.Atualizacao.Fase);
            partida.Passar(3);
            Assert.IsTrue(partida.Atualizacao.Aberta);
        }

        private static readonly (string nome, Action<PartidaDeMentira, bool> por)[] Obstaculos =
        {
            ("travamento em 85%", (p, sim) => p.Travamento = sim ? 85 : 0),
            ("tela apagada", (p, sim) => p.TelaApagada = sim),
            ("vídeo", (p, sim) => p.Video = sim),
            ("feriado", (p, sim) => p.Feriado = sim),
            ("final 21", (p, sim) => p.FinalExtra = sim ? 21 : 0),
            ("final 25", (p, sim) => p.FinalExtra = sim ? 25 : 0),
            ("ícone na mão ou no ar", (p, sim) => p.IconeNaMaoOuNoAr = sim)
        };

        [Test]
        public void CadaObstaculo_Adia_ELivreAbre()
        {
            foreach (var (nome, por) in Obstaculos)
            {
                var partida = PartidaDeMentira.Com(FormaDaAtualizacao.Espera);
                por(partida, true);
                partida.Passar(20);
                Assert.AreEqual(0, partida.Diario.Count, nome);
                por(partida, false);
                partida.Passar(3.1);
                Assert.IsTrue(partida.Atualizacao.Aberta, nome);
            }
        }

        [Test]
        public void HorarioPassou_NaoVemMais()
        {
            foreach (var (nome, por) in Obstaculos)
            {
                var partida = PartidaDeMentira.Com(FormaDaAtualizacao.Espera); // prazo: 60 s
                por(partida, true);
                partida.Passar(58);
                por(partida, false);
                partida.Passar(60);
                Assert.AreEqual(0, partida.Diario.Count(d => d.tipo == TipoDeAcontecimento.Abriu), nome);
            }
        }

        [Test]
        public void Finais22A24_SeguemARegraComum()
        {
            foreach (var final in new[] { 22, 23, 24 })
            {
                var partida = PartidaDeMentira.Com(FormaDaAtualizacao.Espera);
                partida.FinalExtra = final;
                partida.Passar(5.1);
                Assert.IsTrue(partida.Atualizacao.Aberta, "final " + final);
            }
        }

        [Test]
        public void QuemNaoArremessouNada_NaoRecebeDepoisDe4e30()
        {
            for (ulong semente = 0; semente < 20; semente++)
            {
                var partida = PartidaDeMentira.Sexta(3, new MemoriaDaAtualizacao(), semente);
                partida.ArremessouAlgo = false;
                partida.Travamento = -200;
                partida.Passar(600);
                var abriu = partida.Diario.Where(d => d.tipo == TipoDeAcontecimento.Abriu).ToList();
                Assert.AreEqual(1, abriu.Count);
                Assert.Less(abriu[0].hora, 270);
            }
        }
    }
}
