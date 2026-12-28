using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace SegueEmAnexo.Testes
{
    /// <summary>Os dados que vão no jogo: tudo que é citado existe.</summary>
    public class ConteudoTestes
    {
        private const string Interface = "Assets/SegueEmAnexo/Jogo/Interface";

        private static TabelaDeTextos Textos() => TabelaDeTextos.Ler(Ler("Dados/textos.pt-BR"));
        private static CatalogoDeConquistas Catalogo() => CatalogoDeConquistas.Ler(Ler("Dados/conquistas"));
        private static string Ler(string caminho) => Resources.Load<TextAsset>(caminho).text;

        [Test]
        public void Conquistas_SaoAs38DoDocumento_ComTextosEGrupos()
        {
            var textos = Textos();
            var catalogo = Catalogo();
            Assert.AreEqual(38, catalogo.Todas.Count);
            Assert.AreEqual(12, catalogo.Todas.Count(c => c.Secreta));
            foreach (var c in catalogo.Todas)
            {
                Assert.IsTrue(textos.Tem($"conquista.{c.Id}.nome"), c.Id);
                Assert.IsTrue(textos.Tem($"conquista.{c.Id}.como"), c.Id);
                if (c.EsperaAPasta) Assert.IsTrue(textos.Tem($"conquista.{c.Id}.como-antes"), c.Id);
                Assert.IsTrue(textos.Tem("conquistas.grupo." + c.Grupo), c.Id);
                Assert.That(c.Simbolo, Is.Not.Null.And.Length.InRange(1, 4), c.Id);
            }
            foreach (var id in new[] { "isso-nao-aconteceu", "quinta-feira" })
            {
                var c = catalogo.Todas.Single(x => x.Id == id);
                Assert.IsTrue(c.Secreta);
                Assert.AreEqual("achados", c.Grupo);
            }
        }

        [Test]
        public void CadaFinalTemUmaConquista()
        {
            var metricas = Catalogo().Todas.Select(c => c.Metrica).ToList();
            foreach (var final in Enumerable.Range(1, 30).Where(Finais.Existe)) CollectionAssert.Contains(metricas, "final." + final);
        }

        [Test]
        public void AntesDaPasta_NenhumTextoEntregaOsExtras()
        {
            StringAssert.DoesNotContain("25", Textos().De("conquista.todos-os-finais.como-antes"));
            Assert.IsTrue(Catalogo().Todas.Where(c => c.Metrica.StartsWith("final.2") && c.Metrica.Length == 8).All(c => c.Secreta));
        }

        [TestCase("[{ \"id\": \"a\", \"grupo\": \"finais\", \"metrica\": \"final.11\", \"meta\": 1 }]")]
        [TestCase("[{ \"id\": \"a\", \"grupo\": \"finais\", \"metrica\": \"feito.\", \"meta\": 1 }]")]
        [TestCase("[{ \"id\": \"a\", \"grupo\": \"outro\", \"metrica\": \"feito.x\", \"meta\": 1 }]")]
        [TestCase("[{ \"id\": \"a\", \"grupo\": \"ala\", \"metrica\": \"feito.x\", \"meta\": 0 }]")]
        [TestCase("[{ \"id\": \"a\", \"grupo\": \"ala\", \"metrica\": \"feito.x\", \"meta\": 1 }, { \"id\": \"a\", \"grupo\": \"ala\", \"metrica\": \"feito.y\", \"meta\": 1 }]")]
        public void CatalogoErrado_EhErroAoAbrir(string json) => Assert.Throws<FormatException>(() => CatalogoDeConquistas.Ler(json));

        [Test]
        public void TextosCitadosNasTelas_Existem()
        {
            var textos = Textos();
            var arquivos = Directory.GetFiles(Interface, "*.uxml");
            Assert.AreEqual(10, arquivos.Length);
            foreach (var arquivo in arquivos)
                foreach (Match m in Regex.Matches(File.ReadAllText(arquivo), "\"#([^\"]+)\""))
                    Assert.IsTrue(textos.Tem(m.Groups[1].Value), $"{Path.GetFileName(arquivo)}: {m.Groups[1].Value}");
        }

        [Test]
        public void TextosCitadosNoCodigo_Existem()
        {
            var textos = Textos();
            foreach (var arquivo in Directory.GetFiles("Assets/SegueEmAnexo/Jogo", "*.cs", SearchOption.AllDirectories))
                foreach (Match m in Regex.Matches(File.ReadAllText(arquivo), "Textos\\.De\\(\"([^\"]+)\"[,)]"))
                    Assert.IsTrue(textos.Tem(m.Groups[1].Value), $"{Path.GetFileName(arquivo)}: {m.Groups[1].Value}");
            foreach (var quem in new[] { "cidinha", "ze", "minino", "geraldao" })
            {
                Assert.IsTrue(textos.Tem($"aviso.{quem}.titulo"));
                Assert.IsTrue(textos.Tem($"aviso.{quem}.texto"));
            }
            for (var i = 0; i < 5; i++) Assert.IsTrue(textos.Tem("azul.codigo." + i));
        }

        [Test]
        public void ChaveSemTexto_ApareceNaTela() => Assert.AreEqual("nao.existe", TabelaDeTextos.Ler("{ \"a\": \"b\" }").De("nao.existe"));

        [Test]
        public void PecasDosAvisos_TemImagem_EAsQuatroBocas()
        {
            var pessoas = PecasDoAviso.Ler(Ler("Avisos/pecas"));
            CollectionAssert.AreEquivalent(new[] { "cidinha", "ze", "minino", "geraldao" }, pessoas.Keys);
            foreach (var pessoa in pessoas)
            {
                foreach (var peca in pessoa.Value.Pecas) Assert.IsNotNull(Resources.Load<Texture2D>($"Avisos/{pessoa.Key}/{peca.Nome}"), $"{pessoa.Key}/{peca.Nome}");
                for (var i = 0; i < 4; i++) Assert.IsTrue(pessoa.Value.Pecas.Any(p => p.Nome == "boca_" + i), pessoa.Key);
            }
        }

        // Uma peça redimensionada ou comprimida pela Unity deforma ou suja as 9 fatias.
        [Test]
        public void PecasDaInterface_EntramNoTamanhoDoArquivo_SemCompressao()
        {
            var pecas = AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/SegueEmAnexo/Jogo/Arte/Interface" });
            Assert.Greater(pecas.Length, 40);
            foreach (var guid in pecas)
            {
                var caminho = AssetDatabase.GUIDToAssetPath(guid);
                var importador = (TextureImporter)AssetImporter.GetAtPath(caminho);
                importador.GetSourceTextureWidthAndHeight(out var largura, out var altura);
                var imagem = AssetDatabase.LoadAssetAtPath<Texture2D>(caminho);
                Assert.AreEqual((largura, altura), (imagem.width, imagem.height), caminho);
                Assert.AreEqual(TextureImporterCompression.Uncompressed, importador.textureCompression, caminho);
                Assert.AreEqual(1, imagem.mipmapCount, caminho);
            }
        }
    }
}
