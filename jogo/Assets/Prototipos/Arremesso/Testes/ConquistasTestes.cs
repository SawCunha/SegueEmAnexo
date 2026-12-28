using System.Collections.Generic;
using System.Linq;
using Arremesso.Regras;
using NUnit.Framework;

namespace Arremesso.Testes
{
    /// <summary>Todas as sextas aqui são jogadas de verdade, pelas regras: nada é forçado por fora.</summary>
    public class ConquistasTestes
    {
        Conquistas _c;
        List<string> _avisos;

        [SetUp]
        public void Preparar()
        {
            _c = new Conquistas();
            _avisos = new List<string>();
            _c.Ganhou += c => _avisos.Add(c.Id);
        }

        Sexta Nova(int semente = 1) => new(semente, _c.FinaisVistos);

        void Lancar(Sexta s, Icone icone, Alvo alvo, bool quicou = false)
        {
            s.Lancar();
            if (alvo != Alvo.Nenhum) s.Bater(icone, alvo, quicou);
            _c.Conferir(s);
        }

        /// <summary>Passa o tempo resolvendo tudo. A La Niña só entra se pedida.</summary>
        void Cuidar(Sexta s, float ate, bool deixarQueimarEmail = false, bool esfriar = false)
        {
            while (s.Tempo < ate && s.Fim == Fim.EmAndamento)
            {
                s.Passar(1f);
                Ajuda.UmaDoFeriado(s);
                s.Usar(Icone.Cooler, Alvo.Email);
                s.Usar(Icone.Clipe, Alvo.Email);
                s.Usar(Icone.Mudo, Alvo.Chat);
                if (esfriar) s.Usar(Icone.Temperatura, Alvo.Email);
                foreach (var j in s.EmChamas.ToArray())
                    if (j != Alvo.Email || !deixarQueimarEmail) s.Usar(Icone.Bombeirim, j);
                _c.Conferir(s);
            }
        }

        void Combinar(Sexta s, Fim final)
        {
            if (final == Fim.Churrasco) Lancar(s, Icone.Player, Alvo.Gravador);
            else Lancar(s, Icone.Calculadora, Alvo.Impressora);
        }

        void AnexarPeca(Sexta s)
        {
            s.PrenderPeca();
            if (s.Buracos == 0) Lancar(s, Icone.Bombeirim, Alvo.Email);
            Assert.IsTrue(s.PorPecaNoEmail());
        }

        void Ver(Fim final)
        {
            var s = Nova();
            if (final == Fim.EmBranco)
            {
                while (s.Buracos < s.Palavras.Count) Lancar(s, Icone.Bombeirim, Alvo.Email);
            }
            else if (final != Fim.Perfeito) { Combinar(s, final); AnexarPeca(s); }
            Cuidar(s, 700f);
            Assert.AreEqual(final, s.Fim);
        }

        /// <summary>Sexta que termina em "ok": um arremesso à toa e tudo resolvido.</summary>
        void VerOk(bool comReprise = false)
        {
            var s = Nova();
            if (comReprise) Combinar(s, Fim.Churrasco); else Lancar(s, Icone.Clipe, Alvo.Nenhum);
            Cuidar(s, 700f);
            Assert.AreEqual(Fim.Ok, s.Fim);
        }

        void Travar()
        {
            var s = Nova();
            Combinar(s, Fim.Impressora);
            s.Passar(400f);
            _c.Conferir(s);
            Assert.AreEqual(Fim.Travou, s.Fim);
        }

        [Test]
        public void Lista_TemAsVinteDoDocumento_ComTresSecretas()
        {
            Assert.AreEqual(20, _c.Todas.Select(c => c.Id).Distinct().Count());
            CollectionAssert.AreEquivalent(new[] { "perfeito", "deja-vu-do-deja-vu", "uma-palavra" },
                _c.Todas.Where(c => c.Secreta).Select(c => c.Id));
        }

        [TestCase(Fim.Churrasco, "churrasco")]
        [TestCase(Fim.Impressora, "impressora")]
        [TestCase(Fim.EmBranco, "em-branco")]
        [TestCase(Fim.Perfeito, "perfeito")]
        public void Final_DaASuaEAPrimeira_ENaoAsOutras(Fim final, string id)
        {
            Ver(final);
            CollectionAssert.AreEquivalent(new[] { id }, _avisos.Intersect(new[] { "churrasco", "impressora", "em-branco", "perfeito" }));
            Assert.IsTrue(_c.Tem("primeiro-final"));
        }

        [Test]
        public void OkETravou_NaoSaoFinais()
        {
            VerOk();
            Travar();
            Assert.IsFalse(_c.Tem("primeiro-final"));
            Assert.IsEmpty(_c.FinaisVistos);
        }

        [Test]
        public void TodosOsFinais_SoComOsQuatro_EUmaVezSo()
        {
            Ver(Fim.Perfeito);
            Ver(Fim.Churrasco);
            Ver(Fim.Impressora);
            VerOk();
            Travar();
            Assert.IsFalse(_c.Tem("todos-os-finais"), "faltou o final 8; Ok e Travou não contam");
            Ver(Fim.EmBranco);
            VerOk();
            Assert.AreEqual(1, _avisos.Count(id => id == "todos-os-finais"));
            CollectionAssert.AllItemsAreUnique(_avisos, "cada conquista sai uma vez só");
        }

        [Test]
        public void DejaVu_NaoNaPrimeiraVez_SimNaReprise_UmaVezSo()
        {
            var primeira = Nova();
            Combinar(primeira, Fim.Churrasco);
            Combinar(primeira, Fim.Churrasco);
            Assert.IsFalse(_c.Tem("deja-vu"));
            Ver(Fim.Churrasco);
            Assert.IsFalse(_c.Tem("deja-vu"));
            Combinar(Nova(), Fim.Impressora);
            Assert.IsFalse(_c.Tem("deja-vu"), "outra combinação não é reprise");
            var s = Nova();
            Combinar(s, Fim.Churrasco);
            Combinar(s, Fim.Churrasco);
            Assert.AreEqual(1, _avisos.Count(id => id == "deja-vu"));
        }

        [Test]
        public void DejaVu_NaoSaiDepoisDoMinutoOito()
        {
            Ver(Fim.Churrasco);
            var s = Nova();
            Cuidar(s, Sexta.LimiteDaCombinacao + 1f);
            Assert.AreEqual(Fim.EmAndamento, s.Fim);
            Combinar(s, Fim.Churrasco);
            Assert.IsFalse(_c.Tem("deja-vu"));
        }

        [Test]
        public void DejaVuDoDejaVu_TresSextasSeguidas()
        {
            Ver(Fim.Churrasco);
            VerOk(comReprise: true);
            VerOk(comReprise: true);
            Assert.IsFalse(_c.Tem("deja-vu-do-deja-vu"));
            Combinar(Nova(), Fim.Churrasco);
            Assert.IsTrue(_c.Tem("deja-vu-do-deja-vu"));
        }

        [Test]
        public void DejaVuDoDejaVu_NaoSaiSeUmaSextaQuebraASequencia()
        {
            Ver(Fim.Churrasco);
            VerOk(comReprise: true);
            VerOk(comReprise: true);
            VerOk();
            VerOk(comReprise: true);
            Assert.IsFalse(_c.Tem("deja-vu-do-deja-vu"));
        }

        [Test]
        public void VirouOJogo_PedeRepriseEFinalNovoNaMesmaSexta()
        {
            Ver(Fim.Churrasco);
            VerOk(comReprise: true);
            Ver(Fim.EmBranco);
            Assert.IsFalse(_c.Tem("virou-o-jogo"), "reprise e final novo em sextas diferentes");
            var s = Nova();
            Combinar(s, Fim.Churrasco);
            Combinar(s, Fim.Impressora);
            AnexarPeca(s);
            Cuidar(s, 700f);
            Assert.AreEqual(Fim.Impressora, s.Fim);
            Assert.IsTrue(_c.Tem("virou-o-jogo"));
        }

        [Test]
        public void PrimeiroArremesso_NaoSaiSoUsando()
        {
            var s = Nova();
            s.Usar(Icone.Temperatura, Alvo.Email);
            _c.Conferir(s);
            Assert.IsEmpty(_avisos);
            Lancar(s, Icone.Clipe, Alvo.Nenhum);
            CollectionAssert.AreEqual(new[] { "primeiro-arremesso" }, _avisos);
        }

        [Test]
        public void Tabela_SoSeQuicouAntesDeAcertar()
        {
            var s = Nova();
            Lancar(s, Icone.Mudo, Alvo.Chat);
            Lancar(s, Icone.Clipe, Alvo.Chat, quicou: true);
            Assert.IsFalse(_c.Tem("tabela"), "acerto direto e quique em quem não reage não valem");
            Lancar(s, Icone.Mudo, Alvo.Chat, quicou: true);
            Assert.IsTrue(_c.Tem("tabela"));
        }

        [TestCase(5, 0, true)]
        [TestCase(4, 0, false)]
        [TestCase(5, 1, false)]
        public void Pontaria_CincoOuMaisSemErrar(int acertos, int erros, bool sai)
        {
            var s = Nova();
            for (int i = 0; i < acertos; i++) Lancar(s, Icone.Mudo, Alvo.Chat);
            for (int i = 0; i < erros; i++) Lancar(s, Icone.Mudo, Alvo.Nenhum);
            Assert.IsFalse(_c.Tem("pontaria"), "só se sabe no fim da sexta");
            Cuidar(s, 700f);
            Assert.AreEqual(sai, _c.Tem("pontaria"));
        }

        [Test]
        public void ChuvaDeIcones_TrintaNumaSextaSo()
        {
            var ontem = Nova();
            for (int i = 0; i < 29; i++) Lancar(ontem, Icone.Clipe, Alvo.Nenhum);
            var s = Nova();
            Lancar(s, Icone.Clipe, Alvo.Nenhum);
            Assert.IsFalse(_c.Tem("chuva-de-icones"), "não soma sextas");
            Lancar(ontem, Icone.Clipe, Alvo.Nenhum);
            Assert.IsTrue(_c.Tem("chuva-de-icones"));
        }

        [Test]
        public void Bombeiro_NoDecimoCaosResolvido()
        {
            var s = Nova();
            while (s.Resolvidos < 10)
            {
                Assert.IsFalse(_c.Tem("bombeiro"));
                Lancar(s, Icone.Temperatura, Alvo.Camera);
                while (s.EmChamas.Count > 0 && s.Resolvidos < 10)
                {
                    Assert.IsFalse(_c.Tem("bombeiro"));
                    s.Usar(Icone.Bombeirim, s.EmChamas.First());
                    _c.Conferir(s);
                }
            }
            Assert.IsTrue(_c.Tem("bombeiro"));
        }

        [Test]
        public void Travou_SoComABarraCheia()
        {
            Ver(Fim.Churrasco);
            VerOk();
            Assert.IsFalse(_c.Tem("travou"));
            Travar();
            Assert.IsTrue(_c.Tem("travou"));
        }

        [TestCase(414f, 93f, true)]
        [TestCase(440f, 80f, false)]
        public void PorUmFio_FinalNovoComABarraEm90OuMais(float combina, float barra, bool sai)
        {
            var s = Nova();
            Lancar(s, Icone.Clipe, Alvo.Nenhum); // sem feriado
            Cuidar(s, combina);
            Combinar(s, Fim.Impressora);
            AnexarPeca(s);
            // Deixa a valsa e os avisos abertos: 0,5% por segundo até as 18h.
            while (s.Fim == Fim.EmAndamento)
            {
                foreach (var j in s.EmChamas.ToArray()) s.Usar(Icone.Bombeirim, j);
                s.Passar(0.2f);
                _c.Conferir(s);
            }
            Assert.AreEqual(Fim.Impressora, s.Fim);
            Assert.AreEqual(sai, s.Travamento >= 90f, $"a barra terminou em {s.Travamento}");
            Assert.AreEqual(barra, s.Travamento, 3f);
            Assert.AreEqual(sai, _c.Tem("por-um-fio"));
        }

        [Test]
        public void Gelado_FinalNovoSemABarraPassarDeTrinta()
        {
            VerOk();
            Assert.IsFalse(_c.Tem("gelado"), "ok não é final novo");
            var s = Nova();
            Cuidar(s, 700f, esfriar: true);
            Assert.AreEqual(Fim.Perfeito, s.Fim);
            Assert.LessOrEqual(s.PicoDoTravamento, 30f);
            Assert.IsTrue(_c.Tem("gelado"));
        }

        [Test]
        public void Gelado_NaoSaiSeABarraJaPassou_MesmoQueDesca()
        {
            var s = Nova();
            s.Passar(200f);
            Assert.Greater(s.PicoDoTravamento, 30f);
            Cuidar(s, 700f, esfriar: true);
            Assert.AreEqual(Fim.Perfeito, s.Fim);
            Assert.Less(s.Travamento, 30f);
            Assert.IsFalse(_c.Tem("gelado"));
        }

        [Test]
        public void UmaPalavra_SoAs18hEComUmaViva()
        {
            var s = Nova();
            while (s.Palavras.Count - s.Buracos > 1) Lancar(s, Icone.Bombeirim, Alvo.Email);
            Assert.AreEqual(s.Palavras.Count - 1, s.Buracos);
            Assert.IsFalse(_c.Tem("uma-palavra"), "ainda não são 18h");
            Cuidar(s, 700f);
            Assert.IsTrue(_c.Tem("uma-palavra"));
        }

        [Test]
        public void UmaPalavra_AQueSobraPeloDejaVuDoFinal8NaoConta()
        {
            Ver(Fim.EmBranco);
            Assert.IsFalse(_c.Tem("uma-palavra"), "nenhuma viva não vale");
            var s = Nova();
            for (int i = 0; i < 20; i++) Lancar(s, Icone.Bombeirim, Alvo.Email);
            Cuidar(s, 700f);
            Assert.AreEqual(Fim.Ok, s.Fim);
            Assert.AreEqual(s.Palavras.Count - 1, s.Buracos);
            Assert.IsFalse(_c.Tem("uma-palavra"));
        }

        [TestCase(Sexta.SegundosParaOChefePuxar - 3f, true)]
        [TestCase(Sexta.SegundosParaOChefePuxar - 8f, false)]
        public void Salvo_NosUltimosCincoSegundosDoChefe(float espera, bool sai)
        {
            var s = Nova();
            Combinar(s, Fim.Churrasco);
            s.Passar(espera);
            Assert.IsTrue(s.PrenderPeca());
            _c.Conferir(s);
            Assert.AreEqual(sai, _c.Tem("salvo"));
        }

        [Test]
        public void Ok_NoTerceiro()
        {
            VerOk();
            VerOk();
            Travar();
            Assert.IsFalse(_c.Tem("ok"));
            VerOk();
            Assert.IsTrue(_c.Tem("ok"));
        }
    }
}
