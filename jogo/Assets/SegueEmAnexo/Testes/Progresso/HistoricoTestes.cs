using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using UnityEngine;

namespace SegueEmAnexo.Testes
{
    /// <summary>A linha que cada sexta deixa no save, terminada ou largada, e o save de antes dela, que continua abrindo.</summary>
    public class HistoricoTestes
    {
        private string _pasta;
        private DadosDaPartida _dados;
        private CatalogoDeConquistas _conquistas;
        private Progresso _save;
        private readonly FilaDeGravacao _fila = new FilaDeGravacao();
        private SextaNoSave _partida;

        [SetUp]
        public void Criar()
        {
            _pasta = Path.Combine(Path.GetTempPath(), "segue-em-anexo-testes-" + Guid.NewGuid().ToString("N"));
            // O ritmo fixo nos caos do dia, com os números dos finais de verdade.
            _dados = Mundo.SemAtualizacao(Mundo.RitmoFixo(LeitorDaPartida.Ler()));
            _dados.Numeros.Sexta.Final = LeitorDaPartida.Ler().Numeros.Sexta.Final;
            _conquistas = CatalogoDeConquistas.Ler(Ler("Dados/conquistas"));
            _save = Abrir();
        }

        [TearDown]
        public void Limpar()
        {
            _fila.Esperar(); // senão a pasta é apagada no meio da gravação
            if (Directory.Exists(_pasta)) Directory.Delete(_pasta, true);
        }

        private static string Ler(string caminho) => Resources.Load<TextAsset>(caminho).text;
        private Progresso Abrir() => Progresso.Abrir(new RepositorioDeSaves(_pasta), _fila, _conquistas, 1, () => new DateTime(2026, 12, 29, 21, 0, 0, DateTimeKind.Utc));
        private string Arquivo => new RepositorioDeSaves(_pasta).Caminho(1);

        private Jogador Comecar(ulong semente = 1)
        {
            var partida = _partida = new SextaNoSave(_save, _dados, TabelaDeTextos.Ler(Ler("Dados/textos.pt-BR")), Modo.SemRh, semente);
            return new Jogador(partida.Sexta) { AoPassar = () => partida.Conferir() };
        }

        // O que o disco tem agora, como se o jogo tivesse sido fechado.
        private JObject NoDisco()
        {
            Assert.IsNull(_partida.Gravacao.Result);
            return Json.LerArvore(File.ReadAllText(Arquivo));
        }

        private static int Segundo(Jogador j, Aconteceu tipo) => (int)j.Diario.First(a => a.Tipo == tipo).Hora;

        [Test]
        public void SextaTerminada_DizOndeChegou()
        {
            var j = Comecar();
            j.Cuidar(30);
            j.Arremessar("cafe", "teclado");
            j.Cuidar(600);
            _partida.Gravacao.Wait();

            var r = Abrir().Historico.Single();
            Assert.AreEqual((1, Modo.SemRh), (r.Sexta, r.Modo));
            Assert.AreEqual((1, 1, j.Sexta.Resolvidos), (r.Arremessos, r.Acertos, r.Resolvidos));
            Assert.AreEqual(Segundo(j, Aconteceu.Combinou), r.Combinou);
            Assert.AreEqual(Segundo(j, Aconteceu.PecaSaiu), r.PecaSaiu);
            Assert.AreEqual(Segundo(j, Aconteceu.PecaNoEmail), r.Anexou);
            Assert.IsTrue(r.AnexouSozinha);
            Assert.IsNull(r.Perdeu);
            Assert.IsNull(r.PerdeuPor);
            Assert.IsFalse(r.TravouEnviando);
            Assert.AreEqual(("final", 3, 600, 0), (r.Desfecho, r.Final, r.Acabou, r.Ajuda));
        }

        [Test]
        public void SemCombinar_FicaComAAjudaENada()
        {
            var j = Comecar();
            j.Cuidar(600);
            _partida.Gravacao.Wait();

            var r = Abrir().Historico.Single();
            Assert.IsNull(r.Combinou);
            Assert.IsNull(r.PecaSaiu);
            Assert.IsNull(r.Anexou);
            Assert.AreEqual(("empate", 0, 3), (r.Desfecho, r.Final, r.Ajuda));
        }

        [Test]
        public void SextaLargada_FicaSemDesfecho_ENadaMaisMuda()
        {
            var j = Comecar();
            j.Cuidar(30);
            j.Arremessar("cafe", "teclado");
            j.Cuidar(600);
            var antes = NoDisco();
            antes.Remove("historico");

            j = Comecar(2);
            j.Arremessar("player", "gravador");
            j.Passar(10); // e o jogo é fechado aqui

            var depois = NoDisco();
            var linhas = (JArray)depois["historico"];
            depois.Remove("historico");
            Assert.AreEqual(antes.ToString(), depois.ToString());
            var r = Abrir().Historico[1];
            Assert.AreEqual(2, linhas.Count);
            Assert.IsNull(r.Desfecho);
            Assert.AreEqual((0, 0), (r.Final, r.Acabou));
            Assert.AreEqual(Segundo(j, Aconteceu.Combinou), r.Combinou);
            Assert.AreEqual(Segundo(j, Aconteceu.PecaSaiu), r.PecaSaiu);
            Assert.AreEqual(Segundo(j, Aconteceu.PecaNoEmail), r.Anexou);
        }

        [Test]
        public void PecaLevada_DizQuandoEPorQuem()
        {
            var j = Comecar();
            j.Arremessar("cafe", "teclado");
            j.Cuidar(600);
            j = Comecar(2); // com um final visto, o chefe leva
            j.Arremessar("player", "gravador");
            j.PassarAte(() => j.Diario.Any(a => a.Tipo == Aconteceu.PecaPerdida), 65);

            NoDisco();
            var r = Abrir().Historico[1];
            Assert.AreEqual(Segundo(j, Aconteceu.PecaPerdida), r.Perdeu);
            Assert.AreEqual("chefe", r.PerdeuPor);
            Assert.IsNotNull(r.Anexou);
        }

        [Test]
        public void ALinha_NaoTemTextoNomeNemHoraDoComputador()
        {
            var j = Comecar();
            j.Cuidar(600);
            CollectionAssert.AreEquivalent(new[]
            {
                "sexta", "modo", "arremessos", "acertos", "resolvidos", "combinou", "pecaSaiu", "anexou", "perdeu", "perdeuPor", "anexouSozinha",
                "travouEnviando", "ajuda", "desfecho", "final", "acabou"
            }, ((JObject)NoDisco()["historico"][0]).Properties().Select(p => p.Name));
        }

        [Test]
        public void ASextaCinquentaEUm_TiraAPrimeira()
        {
            for (var i = 1; i <= 51; i++) _save.Anotar(new RegistroDaSexta { Sexta = i });
            Assert.IsNull(_save.Gravar().Result);
            var lidas = Abrir().Historico;
            Assert.AreEqual(50, lidas.Count);
            Assert.AreEqual((2, 51), (lidas[0].Sexta, lidas[49].Sexta));
        }

        [Test]
        public void SaveDeAntes_AbreComTudo_EOAlbumMostraACombinacao()
        {
            Directory.CreateDirectory(_pasta);
            File.WriteAllText(Arquivo, @"{
  ""versao"": 1,
  ""molduras"": { ""semRh"": { ""3"": { ""data"": ""2026-12-28T21:00:00Z"", ""videoVisto"": true, ""nova"": false } } },
  ""pistas"": { ""semRh"": { ""1"": { ""icone"": ""player"", ""alvo"": null } } },
  ""conquistas"": { ""primeiro-final"": { ""data"": ""2026-12-28T21:00:00Z"", ""nova"": false } },
  ""contadores"": { ""derrotas"": 2 },
  ""sextas"": 4,
  ""achados"": { ""folhinha"": 2 },
  ""pedidoDaPadaria"": 5,
  ""pastaAberta"": true,
  ""sextaEscolhida"": null,
  ""diasDoTiao"": 1,
  ""penaDoCursor"": false,
  ""extrasQueFalharam"": [],
  ""atualizacao"": { ""vistas"": [""trenux.senha""] },
  ""chat"": {},
  ""ultimoModo"": ""semRh"",
  ""jaJogou"": true
}");
            _save = Abrir();

            Assert.AreEqual(EstadoDoSave.Bom, _save.Estado);
            Assert.AreEqual((4, 1, 1, true, true), (_save.Sextas, _save.Molduras, _save.ConquistasGanhas, _save.PastaAberta, _save.JaJogou));
            Assert.AreEqual(2, _save.Contador(SextaNoSave.Derrotas));
            Assert.AreEqual(2, _save.Achados["folhinha"]);
            Assert.AreEqual(5, _save.PedidoDaPadaria);
            Assert.AreEqual("player", _save.PistaDe(1, Modo.SemRh).Icone);
            Assert.AreEqual(1, _save.CopiaDaMemoria().Vistas.Count);
            Assert.IsTrue(_save.ViuOVideo(3, Modo.SemRh));
            Assert.IsEmpty(_save.Historico);
            var moldura = AlbumNaTela.Montar(_save, _dados.Finais, HistoriasDosFinais.Ler(Ler("Dados/historias.pt-BR")), Modo.SemRh)[2];
            var receita = moldura.Receita.Single();
            Assert.AreEqual(("sache", "teclado"), (receita.Icone, receita.Alvo));
        }

        [TestCase("null", 0)]
        [TestCase("[null, {\"sexta\": 7}]", 1)]
        public void HistoricoEstragadoNoArquivo_NaoTrava(string historico, int linhas)
        {
            Directory.CreateDirectory(_pasta);
            File.WriteAllText(Arquivo, "{ \"versao\": 1, \"historico\": " + historico + " }");
            _save = Abrir();
            Assert.AreEqual(EstadoDoSave.Bom, _save.Estado);
            Assert.AreEqual(linhas, _save.Historico.Count);
        }
    }
}
