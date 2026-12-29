using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace SegueEmAnexo.Testes
{
    /// <summary>A tabela das interrupções leves, os sons delas e o que a ala faz. O ritmo está nos testes da sexta; o desenho, nos de PlayMode.</summary>
    public class InterrupcoesTestes
    {
        private static DadosDasInterrupcoes Tabela() => DadosDasInterrupcoes.Ler(Resources.Load<TextAsset>("Dados/interrupcoes").text);

        // A mesma nunca vem duas vezes seguidas: esta outra, que ninguém desenha, faz a vez entre uma e outra.
        private static readonly DadosDaInterrupcao Outra = new DadosDaInterrupcao { Id = "outra", Duracao = 0.1f };

        // Não é Mundo.Calmo(): ele tira todas as interrupções, para quem testa as outras regras.
        private static DadosDaPartida DeVerdade() => Mundo.SemAtualizacao(LeitorDaPartida.Ler());

        /// <summary>Sem caos do dia, e só com esta interrupção.</summary>
        private static Jogador So(string id, double hora = 0, bool comAtualizacao = false, bool repete = false)
        {
            var dados = comAtualizacao ? LeitorDaPartida.Ler() : DeVerdade();
            dados.Numeros.Sexta.Agenda.Primeiro = new[] { 590f, 590f };
            dados.Numeros.Diretor.Interrupcoes.RemoveAll(i => i.Id != id);
            dados.Numeros.Diretor.MexeACada = 1;
            if (repete) dados.Numeros.Diretor.Interrupcoes.Add(Outra);
            var j = new Jogador(new Sexta(dados, Mundo.Contexto(1, 3, true)));
            if (id == "terminal-fala") AbrirOTerminal(j);
            j.PassarAte(hora);
            return j;
        }

        // A fala do terminal só vem com ele à vista, e ele começa guardado.
        private static void AbrirOTerminal(Jogador j)
        {
            var botao = j.Sexta.Mesa.Barra.Single(b => b.Id == "terminal").Area;
            j.Clicar(botao.CentroX, botao.CentroY);
        }

        private static void AteInterromper(Jogador j) => j.PassarAte(() => j.Sexta.Interrupcao != null && j.Sexta.Interrupcao.Id != Outra.Id, 30);

        // ---------------------------------------------------------------- a tabela

        [Test]
        public void TodaInterrupcao_TemDesenhoESom_ETodoSomExiste()
        {
            var tabela = Tabela();
            var regras = LeitorDaPartida.Ler().Numeros.Diretor.Interrupcoes;
            CollectionAssert.AreEquivalent(regras.Select(i => i.Id), tabela.Todas.Keys);
            var sons = CatalogoDeSons.Ler(Resources.Load<TextAsset>("Dados/sons").text);
            foreach (var regra in regras)
            {
                var desenho = tabela.De(regra.Id);
                Assert.Greater(desenho.Sons.Count, 0, regra.Id);
                foreach (var som in desenho.Sons)
                {
                    Assert.IsNotNull(sons.De(som.Som), som.Som);
                    Assert.Less(som.Em, regra.Duracao, $"{regra.Id}, {som.Som}");
                }
                Assert.AreEqual(regra.Clique, desenho.SomDoClique != null, regra.Id);
                if (desenho.SomDoClique != null) Assert.IsNotNull(sons.De(desenho.SomDoClique), desenho.SomDoClique);
            }
        }

        [Test]
        public void Falas_SemRepetida_EAsDoZeSaoCurtas()
        {
            foreach (var par in Tabela().Todas) CollectionAssert.AllItemsAreUnique(par.Value.Falas, par.Key);
            Assert.GreaterOrEqual(Tabela().De("ze-palpite").Falas.Count, 12);
            Assert.GreaterOrEqual(Tabela().De("terminal-fala").Falas.Count, 10);
            foreach (var fala in Tabela().De("ze-palpite").Falas) Assert.LessOrEqual(fala.Split(' ').Length, 10, fala);
        }

        [TestCase("{\"x\": {}}")]
        [TestCase("{\"x\": {\"desenho\": \"visita\"}}")]
        [TestCase("{\"x\": {\"desenho\": \"terminal\", \"falas\": [\"date\"]}}")]
        [TestCase("{\"x\": {\"desenho\": \"voa\", \"sons\": [{\"em\": 2, \"som\": \"a\"}, {\"em\": 1, \"som\": \"b\"}]}}")]
        public void TabelaErrada_AvisaAoAbrir(string json) => Assert.Throws<System.FormatException>(() => DadosDasInterrupcoes.Ler(json));

        // ---------------------------------------------------------------- a mesa

        [Test]
        public void NenhumaMudaJanelaDeLugar()
        {
            foreach (var regra in LeitorDaPartida.Ler().Numeros.Diretor.Interrupcoes)
            {
                var j = So(regra.Id);
                var antes = j.Sexta.Mesa.Janelas.Select(x => (x.Area.X, x.Area.Y)).ToList();
                AteInterromper(j);
                j.AoPassar = () => CollectionAssert.AreEqual(antes, j.Sexta.Mesa.Janelas.Select(x => (x.Area.X, x.Area.Y)).ToList(), regra.Id);
                j.PassarAte(() => j.Sexta.Interrupcao == null, 10);
            }
        }

        [Test]
        public void Atualizacao_MandaEmboraADeAgora()
        {
            var j = So("mimosa-passa", comAtualizacao: true, repete: true);
            j.Sexta.Dados.Numeros.Diretor.Quietude[0] = j.Sexta.Dados.Numeros.Diretor.Quietude[1] = 0.3f; // quase sempre há uma
            var antes = false;
            j.AoPassar = () => antes |= j.Sexta.Interrupcao != null && !j.Sexta.Atualizacao.Aberta;
            j.PassarAte(() => j.Sexta.Atualizacao.Aberta, 600);
            Assert.IsTrue(antes);
            Assert.IsNull(j.Sexta.Interrupcao);
            var quantas = j.Diario.Count(a => a.Tipo == Aconteceu.Interrompeu);
            Assert.AreEqual(quantas, j.Diario.Count(a => a.Tipo == Aconteceu.InterrupcaoAcabou));
            j.PassarAte(() => !j.Sexta.Atualizacao.Aberta, 200);
            Assert.IsNull(j.Sexta.Interrupcao, "não volta no meio");
        }

        [Test]
        public void ComAJanelaDoZeAberta_OZeNaoDaPalpite()
        {
            var j = So("ze-palpite");
            j.Caos("valsa").Abrir();
            j.Passar(30);
            Assert.AreEqual(0, j.Diario.Count(a => a.Tipo == Aconteceu.Interrompeu));
            j.Resolver(j.Caos("valsa"));
            AteInterromper(j);
        }

        [Test]
        public void ComACameraOcupada_AsDaCameraEsperam()
        {
            var j = So("cadeira-7-gira");
            j.Aberta("camera").EmChamas = true;
            j.Passar(13);
            Assert.IsNull(j.Sexta.Interrupcao);
            j.Aberta("camera").EmChamas = false;
            AteInterromper(j);
        }

        [Test]
        public void SeAsQueFaltamNaoCabem_VoltaUmaDasOutras()
        {
            var dados = DeVerdade();
            dados.Numeros.Sexta.Agenda.Primeiro = new[] { 590f, 590f };
            dados.Numeros.Diretor.Interrupcoes.RemoveAll(i => i.Id != "ze-palpite" && i.Id != "aviaozinho" && i.Id != "terminal-fala");
            var j = new Jogador(new Sexta(dados, Mundo.Contexto(1, 3, true)));
            AbrirOTerminal(j);
            j.Caos("valsa").Abrir();
            j.Passar(80);
            var vieram = j.Diario.Where(a => a.Tipo == Aconteceu.Interrompeu).Select(a => a.Alvo).ToList();
            Assert.GreaterOrEqual(vieram.Count, 4);
            CollectionAssert.DoesNotContain(vieram, "ze-palpite");
            for (var i = 1; i < vieram.Count; i++) Assert.AreNotEqual(vieram[i - 1], vieram[i]);
        }

        // ---------------------------------------------------------------- a ala

        [Test]
        public void Mimosa_NaoFicaEmDoisLugares()
        {
            var j = So("mimosa-passa", 345, repete: true); // ela sobe às 14h, em 333 s
            j.PassarAte(() => j.Sexta.Interrupcao == null);
            j.Passar(1.5);
            Assert.AreEqual(LugarDaPessoa.NaCamera, j.Sexta.Ala[Pessoa.Mimosa].Lugar);
            AteInterromper(j);
            j.Passar(1.5);
            Assert.AreEqual(LugarDaPessoa.Fora, j.Sexta.Ala[Pessoa.Mimosa].Lugar);
            j.PassarAte(() => j.Sexta.Interrupcao == null);
            j.Passar(1.5);
            Assert.AreEqual(LugarDaPessoa.NaCamera, j.Sexta.Ala[Pessoa.Mimosa].Lugar);
        }

        [Test]
        public void Cadeira7_DaVoltas_EParaDeCostas()
        {
            var j = So("cadeira-7-gira");
            AteInterromper(j);
            var poses = new List<string>();
            var cadeira = j.Sexta.Ala[Pessoa.Cadeira7];
            j.AoPassar = () =>
            {
                if (poses.Count == 0 || poses[poses.Count - 1] != cadeira.Pose) poses.Add(cadeira.Pose);
            };
            j.Passar(4.2);
            CollectionAssert.AreEqual(new[] { "tedio", "tela", "parado", "tela", "parado", "alegria", "parado" }, poses.SkipWhile(p => p == "parado"));
        }

        [Test]
        public void ChefeNaPorta_AAlaFinge_MasUmaReacaoMaisForteVence()
        {
            var j = So("chefe-na-porta");
            AteInterromper(j);
            j.Passar(2.5);
            foreach (var quem in new[] { Pessoa.Toezim, Pessoa.Minino, Pessoa.SeuTiao }) Assert.AreEqual("finge", j.Sexta.Ala[quem].Pose, quem.ToString());
            j.Arremessar("calculadora", "impressora");
            j.Passar(0.1);
            Assert.AreEqual("fogoAlto", j.Sexta.Ala[Pessoa.Minino].Pose);
        }

        // ---------------------------------------------------------------- o som

        private static List<(double Hora, string Nome)> Ouvir(Jogador j)
        {
            var ouviu = new List<(double, string)>();
            var escolha = new EscolhaDeSons(CatalogoDeSons.Ler(Resources.Load<TextAsset>("Dados/sons").text), Mixagem.Ler(Resources.Load<TextAsset>("Dados/mixagem").text), 1, Tabela());
            j.AoPassar = () =>
            {
                escolha.Passar(j.Sexta, 1f / 120);
                foreach (var pedido in escolha.Pedidos) ouviu.Add((j.Sexta.Hora, pedido.Som.Nome));
            };
            return ouviu;
        }

        [Test]
        public void CadaUma_TocaOsSeusSons_NaHoraCerta()
        {
            foreach (var par in Tabela().Todas)
            {
                var j = So(par.Key);
                var ouviu = Ouvir(j);
                AteInterromper(j);
                var comeco = j.Sexta.Hora;
                j.PassarAte(() => j.Sexta.Interrupcao == null, 10);
                var dela = ouviu.Where(o => par.Value.Sons.Any(s => s.Som == o.Nome)).ToList();
                CollectionAssert.AreEqual(par.Value.Sons.Select(s => s.Som), dela.Select(o => o.Nome), par.Key);
                for (var i = 0; i < dela.Count; i++) Assert.AreEqual(comeco + par.Value.Sons[i].Em, dela[i].Hora, 0.03, $"{par.Key}, {dela[i].Nome}");
            }
        }

        [Test]
        public void Telefone_ClicadoParaDeTocar_EBateOFone()
        {
            var j = So("telefone-toca");
            var ouviu = Ouvir(j);
            AteInterromper(j);
            j.Passar(1);
            j.Sexta.Dispensar();
            j.Passar(8);
            Assert.AreEqual(1, ouviu.Count(o => o.Nome == "telefone_toca"));
            Assert.AreEqual(1, ouviu.Count(o => o.Nome == "telefone_desliga"));
        }
    }
}
