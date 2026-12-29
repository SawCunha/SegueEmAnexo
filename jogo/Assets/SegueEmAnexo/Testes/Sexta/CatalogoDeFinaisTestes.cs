using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace SegueEmAnexo.Testes
{
    public class CatalogoDeFinaisTestes
    {
        private static string Ler(string caminho) => Resources.Load<TextAsset>(caminho).text;
        private static Numeros Numeros() => SegueEmAnexo.Numeros.Ler(Ler("Dados/numeros"));
        private static PastaDeFinal Impressora() => new PastaDeFinal("07-impressora", Ler("Finais/07-impressora/final"), Ler("Finais/07-impressora/textos.pt-BR"));

        [Test]
        public void OsFinaisDoJogo_EstaoCertos()
        {
            var finais = LeitorDaPartida.Ler().Finais;
            CollectionAssert.AreEqual(new[] { 1, 3, 4, 6, 7 }, finais.Todos.Select(f => f.Id));
            Assert.AreEqual("roda-de-conversa", finais.De(7).Cidinha.Entra.Id);
            Assert.AreEqual("cardapios", finais.De(1).Cidinha.Entra.Id);
            Assert.AreEqual("Quem matou a impressora?", finais.TextosDe(7).De("nome"));
        }

        [Test]
        public void TodaPastaDeFinal_EstaNaLista()
        {
            var pastas = Directory.GetDirectories("Assets/SegueEmAnexo/Resources/Finais").Select(Path.GetFileName);
            CollectionAssert.AreEquivalent(pastas, CatalogoDeFinais.LerPastas(Ler("Dados/finais")));
        }

        [TestCase("\"icone\": \"calculadora\"", "\"icone\": \"calculadoura\"", "o ícone \"calculadoura\" não existe")]
        [TestCase("\"alvo\": \"impressora\"", "\"alvo\": \"impresora\"", "o alvo \"impresora\" não existe")]
        [TestCase("\"familia\": \"multiplica\"", "\"familia\": \"multiplicar\"", "a família \"multiplicar\" não existe")]
        [TestCase("\"familia\": \"multiplica\"", "\"familia\": \"briga\"", "ainda não está pronta")]
        [TestCase("\"foco\": \"impressora\"", "\"foco\": \"geladeira\"", "a janela \"geladeira\" não existe")]
        [TestCase("\"em\": \"assistente-ze\"", "\"em\": \"assistente-zé\"", "o alvo \"assistente-zé\" não existe")]
        [TestCase("\"saiDe\": \"impressora\"", "\"saiDe\": \"xerox\"", "a janela \"xerox\" não existe")]
        [TestCase("\"sai\": \"valsa\"", "\"sai\": \"samba\"", "Cidinha tira \"samba\"")]
        [TestCase("\"teto\": 12", "\"teto\": 13", "o teto passa das cópias")]
        [TestCase("\"comeca\": 3", "\"comessa\": 3", "comessa")]
        [TestCase("\"id\": \"valsa\"", "\"id\": \"polca\"", "\"polca\": sem texto")]
        [TestCase("\"id\": 7", "\"id\": 11", "o final 11 não existe")]
        [TestCase("\"fecha\": \"peca\"", "\"fecha\": \"vazio\"", "vazio")]
        public void IdErrado_EhAcusadoPeloNome(string certo, string errado, string recado)
        {
            var pasta = Impressora();
            StringAssert.Contains(certo, pasta.Final);
            var ruim = new PastaDeFinal(pasta.Nome, pasta.Final.Replace(certo, errado), pasta.Textos);
            var erro = Assert.Throws<FormatException>(() => CatalogoDeFinais.Ler(Numeros(), new[] { ruim }));
            StringAssert.Contains("07-impressora", erro.Message);
            StringAssert.Contains(recado, erro.Message);
        }

        [Test]
        public void IconeForaDaMesa_EhAcusado()
        {
            var numeros = Numeros();
            numeros.Icone("mudo").NaMesa = false;
            var erro = Assert.Throws<FormatException>(() => CatalogoDeFinais.Ler(numeros, new[] { Impressora() }));
            StringAssert.Contains("o ícone \"mudo\" ainda não está na mesa", erro.Message);
        }

        [Test]
        public void TextoQueFalta_EFinalRepetido_SaoErro()
        {
            var pasta = Impressora();
            var semPista = new PastaDeFinal(pasta.Nome, pasta.Final, pasta.Textos.Replace("\"pista\"", "\"pisita\""));
            StringAssert.Contains("falta o texto \"pista\"", Assert.Throws<FormatException>(() => CatalogoDeFinais.Ler(Numeros(), new[] { semPista })).Message);
            StringAssert.Contains("já existe", Assert.Throws<FormatException>(() => CatalogoDeFinais.Ler(Numeros(), new[] { pasta, pasta })).Message);
        }

        [TestCase("\"vizinhas\": [\"chat\", \"camera\"]", "\"vizinhas\": [\"chat\", \"camara\"]")]
        [TestCase("\"em\": \"chat\", \"efeito\": \"grita\"", "\"em\": \"xat\", \"efeito\": \"grita\"")]
        [TestCase("\"limiar\"", "\"limite\"")]
        public void NumerosErrados_SaoErroAoAbrir(string certo, string errado)
        {
            var texto = Ler("Dados/numeros");
            StringAssert.Contains(certo, texto);
            Assert.That(() => SegueEmAnexo.Numeros.Ler(texto.Replace(certo, errado)), Throws.Exception);
        }

        /// <summary>Um final que não existe no jogo, só com famílias prontas: nenhum código sabe dele, e ele dá para jogar até o fim.</summary>
        [Test]
        public void FinalNovo_EmJson_JogaSemClasseNova()
        {
            const string final = @"{ ""id"": 4, ""combinacao"": [{ ""icone"": ""clipe"", ""alvo"": ""chat"" }], ""fecha"": ""peca"", ""furaEmail"": 2,
                ""peca"": { ""id"": ""escritura"", ""saiDe"": ""chat"" },
                ""caos"": [{ ""id"": ""sirene"", ""familia"": ""midia"", ""janela"": ""assistente-ze"", ""som"": ""sirene"", ""resolve"": [{ ""icone"": ""mudo"", ""em"": ""assistente-ze"" }] },
                           { ""id"": ""boletos"", ""familia"": ""chuva"", ""teto"": 50, ""porSegundo"": 5, ""resolve"": [{ ""icone"": ""cooler"", ""em"": ""email"" }] }] }";
            const string textos = @"{ ""nome"": ""x"", ""pista"": ""x"", ""peca.nome"": ""x"", ""caos.sirene.1"": ""x"", ""caos.boletos.1"": ""x"" }";
            var numeros = Numeros();
            var dados = new DadosDaPartida(numeros, CatalogoDeFinais.Ler(numeros, new[] { Impressora(), new PastaDeFinal("04-teste", final, textos) }), null, null);
            var j = new Jogador(new Sexta(dados, Mundo.Contexto(1, 3, true)));
            j.EscreverTudo();
            j.Arremessar("clipe", "chat");
            Assert.AreEqual(1, j.Sexta.CaosAbertos, "a combinação solta um caos só");
            j.PorPecaNoEmail(4);
            j.Cuidar(600);
            Assert.AreEqual(4, j.Sexta.Final.Id);
        }

        [Test]
        public void EmailsDoDia_SaoDez_Com24PalavrasEUmOk()
        {
            var textos = TabelaDeTextos.Ler(Ler("Dados/textos.pt-BR"));
            var chaves = Enumerable.Range(1, 30).Select(SextaNoSave.ChaveDoEmail).ToList();
            Assert.AreEqual("email.1", chaves[0]);
            Assert.IsFalse(chaves.Skip(1).Contains("email.1"));
            Assert.AreEqual(10, chaves.Distinct().Count());
            foreach (var chave in chaves.Distinct())
            {
                Assert.IsTrue(textos.Tem(chave), chave);
                var palavras = textos.De(chave).Split(' ');
                Assert.AreEqual(24, palavras.Length, chave);
                Assert.AreEqual(1, palavras.Count(p => p.TrimEnd('.', ',') == Email.Protegida), chave);
            }
        }
    }
}
