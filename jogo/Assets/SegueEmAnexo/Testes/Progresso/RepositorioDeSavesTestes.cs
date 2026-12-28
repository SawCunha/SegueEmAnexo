using System;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace SegueEmAnexo.Testes
{
    public class RepositorioDeSavesTestes
    {
        private string _pasta;
        private RepositorioDeSaves _saves;

        [SetUp]
        public void Criar()
        {
            _pasta = Path.Combine(Path.GetTempPath(), "segue-em-anexo-testes-" + Guid.NewGuid().ToString("N"));
            _saves = new RepositorioDeSaves(_pasta);
        }

        [TearDown]
        public void Limpar()
        {
            if (Directory.Exists(_pasta)) Directory.Delete(_pasta, true);
        }

        private static DadosDoSave Com(int sextas) => new DadosDoSave { Sextas = sextas };
        private void Gravar(int numero, int sextas) => Assert.IsNull(_saves.Gravar(numero, RepositorioDeSaves.Escrever(Com(sextas))));
        private string[] Isolados() => Directory.GetFiles(_pasta, "*.corrompido-*");

        [Test]
        public void SemArquivo_EhVazio_ENaoCriaNada()
        {
            var carga = _saves.Carregar(1);
            Assert.AreEqual(EstadoDoSave.Vazio, carga.Estado);
            Assert.IsTrue(carga.PodeGravar);
            Assert.IsFalse(Directory.Exists(_pasta));
        }

        [Test]
        public void GravarELer_DevolveTudo()
        {
            var data = new DateTime(2026, 12, 28, 18, 0, 0, DateTimeKind.Utc);
            var dados = new DadosDoSave { Sextas = 3, PedidoDaPadaria = 5, PastaAberta = true, SextaEscolhida = 23, DiasDoTiao = 2, PenaDoCursor = true, UltimoModo = Modo.ComRh, JaJogou = true };
            dados.Molduras[Album.ComRh] = new System.Collections.Generic.Dictionary<int, Moldura> { [7] = new Moldura { Data = data, VideoVisto = true, Nova = true } };
            dados.Pistas[Album.SemRh] = new System.Collections.Generic.Dictionary<int, Pista> { [2] = new Pista { Icone = "clipe" } };
            dados.Conquistas["impressora"] = new ConquistaGanha { Data = data, Nova = true };
            dados.Contadores["toezim-ignorado"] = 63;
            dados.Achados["folhinha"] = 2;
            dados.ExtrasQueFalharam.Add(24);
            Assert.IsNull(_saves.Gravar(2, RepositorioDeSaves.Escrever(dados)));

            var carga = _saves.Carregar(2);
            Assert.AreEqual(EstadoDoSave.Bom, carga.Estado);
            Assert.AreEqual(RepositorioDeSaves.Escrever(dados), RepositorioDeSaves.Escrever(carga.Dados));
            Assert.AreEqual(DateTimeKind.Utc, carga.Dados.Molduras[Album.ComRh][7].Data.Kind);
            Assert.AreEqual(5, carga.Dados.PedidoDaPadaria);
            Assert.AreEqual(2, carga.Dados.Achados["folhinha"]);
        }

        [Test]
        public void NomesNoArquivo_SaoOsDaArquitetura()
        {
            var dados = new DadosDoSave();
            dados.Molduras[Album.SemRh] = new System.Collections.Generic.Dictionary<int, Moldura> { [1] = new Moldura() };
            var texto = RepositorioDeSaves.Escrever(dados);
            foreach (var nome in new[] { "versao", "molduras", "semRh", "pistas", "conquistas", "contadores", "achados", "pedidoDaPadaria", "pastaAberta", "sextaEscolhida", "diasDoTiao", "penaDoCursor", "extrasQueFalharam", "ultimoModo", "jaJogou" })
                StringAssert.Contains($"\"{nome}\"", texto);
        }

        [Test]
        public void SaveSemOsCamposNovos_AbreComOPadrao()
        {
            Directory.CreateDirectory(_pasta);
            File.WriteAllText(_saves.Caminho(1), "{ \"versao\": 1, \"sextas\": 4 }");
            var carga = _saves.Carregar(1);
            Assert.AreEqual(EstadoDoSave.Bom, carga.Estado);
            Assert.AreEqual(4, carga.Dados.Sextas);
            Assert.IsEmpty(carga.Dados.Achados);
            Assert.IsNull(carga.Dados.PedidoDaPadaria);
        }

        [Test]
        public void SegundaGravacao_GuardaAAnteriorNaCopia()
        {
            Gravar(1, 1);
            Assert.IsFalse(File.Exists(_saves.Caminho(1) + ".bak"));
            Gravar(1, 2);
            Assert.AreEqual(2, _saves.Carregar(1).Dados.Sextas);
            StringAssert.Contains("\"sextas\": 1", File.ReadAllText(_saves.Caminho(1) + ".bak"));
            Assert.IsFalse(File.Exists(_saves.Caminho(1) + ".tmp"));
        }

        [TestCase("")]
        [TestCase("{ \"versao\": 1, \"moldu")]
        [TestCase("{ \"sextas\": 1 }")]
        [TestCase("{ \"versao\": 0 }")]
        [TestCase("{ \"versao\": \"um\" }")]
        [TestCase("{ \"versao\": 1, \"sextas\": \"muitas\" }")]
        [TestCase("{ \"versao\": 1, \"sextas\": 99999999999 }")]
        [TestCase("{ \"versao\": 1, \"molduras\": { \"outroAlbum\": {} } }")]
        [TestCase("[]")]
        [TestCase("null")]
        [TestCase("\0\0\0\0\0\0")]
        public void ArquivoCorrompido_VoltaDaCopia_EOProximoSalvarNaoAEstraga(string ruim)
        {
            Gravar(1, 1);
            Gravar(1, 2);
            File.WriteAllText(_saves.Caminho(1), ruim);

            var carga = _saves.Carregar(1);
            Assert.AreEqual(EstadoDoSave.Recuperado, carga.Estado, carga.Erro);
            Assert.AreEqual(1, carga.Dados.Sextas);
            Assert.AreEqual(1, Isolados().Length);

            Gravar(1, 3);
            Assert.AreEqual(3, _saves.Carregar(1).Dados.Sextas);
            StringAssert.Contains("\"sextas\": 1", File.ReadAllText(_saves.Caminho(1) + ".bak"));
        }

        [Test]
        public void OsDoisCorrompidos_EhDanificado_EGuardaOsArquivosAParte()
        {
            Gravar(1, 1);
            Gravar(1, 2);
            File.WriteAllText(_saves.Caminho(1), "lixo");
            File.WriteAllText(_saves.Caminho(1) + ".bak", "lixo");
            Assert.AreEqual(EstadoDoSave.Danificado, _saves.Resumir(1).Estado);
            Assert.IsEmpty(Isolados(), "Olhar a lista não pode mexer nos arquivos.");

            var carga = _saves.Carregar(1);
            Assert.AreEqual(EstadoDoSave.Danificado, carga.Estado);
            Assert.IsTrue(carga.PodeGravar);
            Assert.AreEqual(2, Isolados().Length);
        }

        [Test]
        public void VersaoMaisNova_NuncaEhSobrescrita_NemTrocadaPelaCopia()
        {
            Gravar(1, 1);
            Gravar(1, 2);
            var novo = $"{{ \"versao\": {DadosDoSave.VersaoAtual + 1}, \"sextas\": 50 }}";
            File.WriteAllText(_saves.Caminho(1), novo);

            var carga = _saves.Carregar(1);
            Assert.AreEqual(EstadoDoSave.MaisNovo, carga.Estado);
            Assert.IsFalse(carga.PodeGravar);

            var progresso = Progresso.Abrir(_saves, new FilaDeGravacao(), CatalogoDeConquistas.Ler("[]"), 1, () => DateTime.UtcNow);
            Assert.IsNotNull(progresso.Gravar().Result);
            Assert.AreEqual(novo, File.ReadAllText(_saves.Caminho(1)));
            Assert.IsEmpty(Isolados());
        }

        [Test]
        public void GravacaoInterrompida_ComSoOTemporario_NaoAtrapalha()
        {
            Gravar(1, 1);
            File.WriteAllText(_saves.Caminho(1) + ".tmp", "{ \"versao\": 1, \"sex"); // a luz caiu antes da troca
            Assert.AreEqual(EstadoDoSave.Bom, _saves.Carregar(1).Estado);
            Gravar(1, 2);
            Assert.AreEqual(2, _saves.Carregar(1).Dados.Sextas);
        }

        [Test]
        public void GravacaoInterrompida_NoMeioDaTroca_VoltaDaCopia()
        {
            Gravar(1, 1);
            Gravar(1, 2);
            File.Delete(_saves.Caminho(1)); // o antigo já virou cópia, e o novo não chegou ao lugar
            var carga = _saves.Carregar(1);
            Assert.AreEqual(EstadoDoSave.Recuperado, carga.Estado);
            Assert.AreEqual(1, carga.Dados.Sextas);
        }

        [Test]
        public void DiscoQueNaoGrava_DevolveOErro_EOSaveAnteriorFica()
        {
            Gravar(1, 1);
            Directory.CreateDirectory(_saves.Caminho(1) + ".tmp"); // o temporário não abre, como num disco cheio ou sem permissão
            Assert.IsNotNull(_saves.Gravar(1, RepositorioDeSaves.Escrever(Com(2))));
            Assert.AreEqual(1, _saves.Carregar(1).Dados.Sextas);
        }

        [Test]
        public void Apagar_TiraOSaveEACopia_SemMexerNosOutros()
        {
            Gravar(1, 1);
            Gravar(1, 2);
            Gravar(2, 9);
            Assert.IsNull(_saves.Apagar(1));
            Assert.AreEqual(EstadoDoSave.Vazio, _saves.Carregar(1).Estado);
            Assert.AreEqual(9, _saves.Carregar(2).Dados.Sextas);
        }

        [Test]
        public void ArquivoMexidoAMao_EhConsertado_SemPerderOQueFoiGanho()
        {
            Directory.CreateDirectory(_pasta);
            File.WriteAllText(_saves.Caminho(1), "{ \"versao\": 1, \"sextas\": -4, \"molduras\": { \"semRh\": { \"7\": {}, \"8\": null } }, \"conquistas\": null, \"achados\": null, \"contadores\": { \"x\": -1 }, \"sextaEscolhida\": 3, \"extrasQueFalharam\": [21, 21, 5] }");
            var carga = _saves.Carregar(1);
            Assert.AreEqual(EstadoDoSave.Bom, carga.Estado, carga.Erro);
            Assert.AreEqual(0, carga.Dados.Sextas);
            CollectionAssert.AreEqual(new[] { 7 }, carga.Dados.Molduras[Album.SemRh].Keys);
            Assert.IsEmpty(carga.Dados.Conquistas);
            Assert.IsEmpty(carga.Dados.Achados);
            Assert.AreEqual(0, carga.Dados.Contadores["x"]);
            Assert.IsNull(carga.Dados.SextaEscolhida);
            CollectionAssert.AreEqual(new[] { 21 }, carga.Dados.ExtrasQueFalharam);
        }

        [TestCase(0)]
        [TestCase(4)]
        public void NumeroForaDosTres_EhErro(int numero) => Assert.Throws<ArgumentOutOfRangeException>(() => _saves.Caminho(numero));

        [Test]
        public void Fila_GravaNaOrdem_EUmErroNaoParaOsSeguintes()
        {
            var fila = new FilaDeGravacao();
            var ordem = new System.Collections.Concurrent.ConcurrentQueue<int>();
            var ruim = fila.Pedir<int>(() => throw new InvalidOperationException());
            for (var i = 0; i < 20; i++)
            {
                var n = i;
                fila.Pedir(() => { ordem.Enqueue(n); return n; });
            }
            fila.Esperar();
            CollectionAssert.AreEqual(Enumerable.Range(0, 20), ordem);
            Assert.IsTrue(ruim.IsFaulted);
        }
    }
}
