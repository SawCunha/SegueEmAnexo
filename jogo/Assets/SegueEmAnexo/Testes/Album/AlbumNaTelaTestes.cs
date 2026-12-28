using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace SegueEmAnexo.Testes
{
    /// <summary>As histórias do álbum e o que ele entrega de cada moldura.</summary>
    public class AlbumNaTelaTestes
    {
        private static readonly DateTime Agora = new DateTime(2026, 12, 28, 21, 0, 0, DateTimeKind.Utc);

        // Palavras que entregam um final: só a história dele pode usar.
        private static readonly Dictionary<int, string[]> Marcas = new Dictionary<int, string[]>
        {
            [1] = new[] { "churrasco", "bacalhau", "azeitona", "Seleção", "Noruega", "Portugal" },
            [2] = new[] { "pracinha", "sacola", "tijolo", "R$ 12", "banco", "cofre" },
            [3] = new[] { "sachê", "ketchup", "áudio", "eleição", "tecla Enter" },
            [4] = new[] { "estreito", "chaveiro", "petróleo", "navios", "quitinete" },
            [5] = new[] { "Moranguilda", "quiabo", "novela", "sobremesa", "encomenda" },
            [6] = new[] { "samambaia", "oxigênio", "6x1", "planta", "bolha" },
            [7] = new[] { "impressora", "calculadora", "micro-ondas", "toner" },
            [8] = new[] { "chuveiro", "senha", "em branco", "supercomputador" },
            [9] = new[] { "cursor", "setinha", "vírgulas", "Melhor Gerente", "robô" },
            [10] = new[] { "Mimosa", "Vaca", "leite", "muuu", "queijo", "esquiando" }
        };

        private string _pasta;
        private Progresso _save;
        private CatalogoDeFinais _finais;
        private HistoriasDosFinais _historias;

        [SetUp]
        public void Criar()
        {
            _pasta = Path.Combine(Path.GetTempPath(), "segue-em-anexo-testes-" + Guid.NewGuid().ToString("N"));
            _save = Abrir();
            _finais = LeitorDaPartida.LerFinais();
            _historias = HistoriasDosFinais.Ler(Ler("Dados/historias.pt-BR"));
        }

        [TearDown]
        public void Limpar()
        {
            if (Directory.Exists(_pasta)) Directory.Delete(_pasta, true);
        }

        private static string Ler(string caminho) => Resources.Load<TextAsset>(caminho).text;
        private Progresso Abrir() => Progresso.Abrir(new RepositorioDeSaves(_pasta), new FilaDeGravacao(), CatalogoDeConquistas.Ler(Ler("Dados/conquistas")), 1, () => Agora);
        private MolduraNaTela Ver(int final, Modo modo = Modo.SemRh) => AlbumNaTela.Montar(_save, _finais, _historias, modo).Single(m => m.Final == final);

        [Test]
        public void TodoFinalComPasta_TemHistoria_EmCadaModoQueTemVideo()
        {
            foreach (var final in _finais.Todos)
            {
                Assert.IsNotNull(_historias.De(final.Id, Modo.SemRh), $"final {final.Id}");
                if (Resources.Load<Texture2D>(_finais.PastaDe(final.Id) + "/moldura-com-rh") != null) Assert.IsNotNull(_historias.De(final.Id, Modo.ComRh), $"final {final.Id}, Com RH");
            }
        }

        [Test]
        public void HistoriasDoSemRh_SaoDez_Com90PalavrasNoMaximo([NUnit.Framework.Range(1, 10)] int final)
        {
            var historia = _historias.De(final, Modo.SemRh);
            Assert.IsNotNull(historia);
            Assert.LessOrEqual(historia.Palavras, Historia.MaximoDePalavras);
            Assert.Greater(historia.Palavras, 60);
        }

        [Test]
        public void NenhumaHistoria_CitaFinalAlheio([NUnit.Framework.Range(1, 10)] int final)
        {
            var texto = string.Join(" ", _historias.De(final, Modo.SemRh).Trechos);
            foreach (var marca in Marcas[final]) Assert.IsTrue(Tem(texto, marca), $"A lista de marcas do final {final} envelheceu: \"{marca}\"");
            foreach (var outro in Marcas.Where(m => m.Key != final))
                foreach (var marca in outro.Value) Assert.IsFalse(Tem(texto, marca), $"A história {final} entrega o final {outro.Key}: \"{marca}\"");
            foreach (var extra in new[] { "25 finais", "25 molduras", "cadeira 7", "aposent", "spam", "julgamento", "crachá" }) Assert.IsFalse(Tem(texto, extra), $"A história {final} entrega um extra: \"{extra}\"");
        }

        private static bool Tem(string texto, string marca) => texto.IndexOf(marca, StringComparison.OrdinalIgnoreCase) >= 0;

        [Test]
        public void MolduraVazia_SoTemNumero_ENadaDoFinal()
        {
            foreach (var modo in new[] { Modo.SemRh, Modo.ComRh })
            {
                var molduras = AlbumNaTela.Montar(_save, _finais, _historias, modo);
                CollectionAssert.AreEqual(Enumerable.Range(1, 10), molduras.Select(m => m.Final));
                foreach (var m in molduras) CollectionAssert.AreEquivalent(new[] { "Final", "Modo" }, Preenchidos(m), $"final {m.Final}");
            }
        }

        [Test]
        public void MolduraComPista_MostraAPista_ENadaMais()
        {
            _save.GuardarPista(7, Modo.SemRh, new Pista { Icone = "calculadora" });
            CollectionAssert.AreEquivalent(new[] { "Final", "Modo", "Pista", "IconeDaPista" }, Preenchidos(Ver(7)));
            Assert.AreEqual("calculadora", Ver(7).IconeDaPista);
            Assert.AreEqual("A calculadora pisca. Essa conta não fecha.", Ver(7).Pista);
            Assert.IsNull(Ver(7, Modo.ComRh).Pista, "Cada modo tem a própria memória.");
        }

        private static IEnumerable<string> Preenchidos(MolduraNaTela m) =>
            typeof(MolduraNaTela).GetProperties().Where(p => p.Name != "Cheia" && !(p.GetValue(m) is null) && !false.Equals(p.GetValue(m))).Select(p => p.Name);

        [Test]
        public void MolduraCheia_MostraTudo_SoNoModoEmQueSaiu()
        {
            _save.GuardarPista(7, Modo.SemRh, new Pista { Icone = "calculadora" });
            _save.GuardarFinal(7, Modo.SemRh);
            var m = Ver(7);
            Assert.AreEqual("Quem matou a impressora?", m.Nome);
            Assert.AreEqual(Agora, m.Data);
            Assert.AreEqual("calculadora", m.Receita.Single().Icone);
            Assert.AreEqual("impressora", m.Receita.Single().Alvo);
            Assert.AreEqual("Finais/07-impressora", m.Pasta);
            StringAssert.Contains("magenta", m.Historia.Fim);
            Assert.IsNull(m.Pista, "Depois de cheia, a pista não faz falta.");
            Assert.IsTrue(m.Nova);
            Assert.IsFalse(m.VideoVisto);
            CollectionAssert.AreEquivalent(new[] { "Final", "Modo" }, Preenchidos(Ver(7, Modo.ComRh)));
        }

        [Test]
        public void MolduraDeUmFinalSemPasta_NaoQuebra()
        {
            _save.GuardarFinal(9, Modo.SemRh);
            Assume.That(_finais.De(9), Is.Null);
            var m = Ver(9);
            Assert.IsTrue(m.Cheia);
            Assert.IsNull(m.Pasta);
            Assert.IsNull(m.Nome);
        }

        [Test]
        public void VerMoldura_TiraONova_UmaVez_EFicaNoSave()
        {
            Assert.IsFalse(_save.VerMoldura(7, Modo.SemRh), "Vazia não muda nada.");
            _save.GuardarFinal(7, Modo.SemRh);
            Assert.IsTrue(_save.VerMoldura(7, Modo.SemRh));
            Assert.IsFalse(_save.VerMoldura(7, Modo.SemRh));
            Assert.IsNull(_save.Gravar().Result);
            _save = Abrir();
            Assert.IsFalse(Ver(7).Nova);
            Assert.IsTrue(Ver(7).Cheia);
        }

        [Test]
        public void Total_EDe20_AteAPastaAparecer()
        {
            Assert.AreEqual(20, _save.MoldurasTotal);
            _save.AbrirPasta();
            Assert.AreEqual(25, _save.MoldurasTotal);
        }

        [Test]
        public void ReceitaDeTodoFinal_TemNomeEDesenhoDoIcone()
        {
            var textos = TabelaDeTextos.Ler(Ler("Dados/textos.pt-BR"));
            foreach (var final in _finais.Todos)
                foreach (var passo in final.Combinacao)
                {
                    Assert.IsTrue(textos.Tem("mesa.icone." + passo.Icone), $"final {final.Id}: mesa.icone.{passo.Icone}");
                    Assert.IsTrue(textos.Tem("mesa.alvo." + passo.Alvo), $"final {final.Id}: mesa.alvo.{passo.Alvo}");
                    Assert.IsNotNull(Resources.Load<Texture2D>($"Partida/{passo.Icone}_normal"), $"final {final.Id}: {passo.Icone}");
                }
        }

        [TestCase("{ \"semRh\": { \"21\": { \"comeco\": \"a\", \"meio\": \"a\", \"fim\": \"a\", \"chefe\": \"a\" } } }", "21")]
        [TestCase("{ \"semRh\": { \"1\": { \"comeco\": \"a\", \"meio\": \"a\", \"fim\": \"a\" } } }", "falta um trecho")]
        [TestCase("{ \"semRh\": { \"1\": { \"comeco\": \"a\", \"meio\": \"a\", \"fin\": \"a\", \"chefe\": \"a\" } } }", "fin")]
        public void HistoriaErrada_EhErroAoAbrir(string json, string recado) => StringAssert.Contains(recado, Assert.Catch(() => HistoriasDosFinais.Ler(json)).Message);
    }
}
