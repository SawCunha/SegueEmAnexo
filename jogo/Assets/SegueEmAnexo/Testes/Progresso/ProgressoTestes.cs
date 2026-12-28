using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace SegueEmAnexo.Testes
{
    public class ProgressoTestes
    {
        private static readonly DateTime Agora = new DateTime(2026, 12, 28, 21, 0, 0, DateTimeKind.Utc);

        private string _pasta;
        private CatalogoDeConquistas _catalogo;
        private Progresso _save;

        [SetUp]
        public void Criar()
        {
            _pasta = Path.Combine(Path.GetTempPath(), "segue-em-anexo-testes-" + Guid.NewGuid().ToString("N"));
            _catalogo = CatalogoDeConquistas.Ler(Resources.Load<TextAsset>("Dados/conquistas").text);
            _save = Abrir();
        }

        [TearDown]
        public void Limpar()
        {
            if (Directory.Exists(_pasta)) Directory.Delete(_pasta, true);
        }

        private Progresso Abrir() => Progresso.Abrir(new RepositorioDeSaves(_pasta), new FilaDeGravacao(), _catalogo, 1, () => Agora);
        private ConquistaNaTela Ver(string id) => _save.Conquistas().Single(c => c.Id == id);

        [Test]
        public void PrimeiroFinal_DaAsDuasConquistas_UmaVezSo()
        {
            CollectionAssert.AreEquivalent(new[] { "primeiro-final", "impressora" }, _save.GuardarFinal(7, Modo.SemRh));
            Assert.IsEmpty(_save.GuardarFinal(7, Modo.SemRh));
            Assert.AreEqual(1, _save.Molduras);
            Assert.IsEmpty(_save.GuardarFinal(7, Modo.ComRh), "O mesmo final no outro modo é outra moldura, mas a mesma conquista.");
            Assert.AreEqual(2, _save.Molduras);
        }

        [Test]
        public void OsDezDeUmModo_DaoAConquistaDele_NaDecima()
        {
            for (var i = 1; i <= 9; i++) CollectionAssert.DoesNotContain(_save.GuardarFinal(i, Modo.SemRh), "sem-rh");
            CollectionAssert.Contains(_save.GuardarFinal(10, Modo.SemRh), "sem-rh");
            Assert.IsFalse(Ver("com-rh").Ganha);
        }

        [Test]
        public void TodosOsFinais_PedemAs25Molduras()
        {
            foreach (var modo in new[] { Modo.SemRh, Modo.ComRh })
                for (var i = 1; i <= Finais.PorModo; i++) _save.GuardarFinal(i, modo);
            for (var i = Finais.PrimeiroExtra; i < Finais.UltimoExtra; i++) _save.GuardarFinal(i, Modo.SemRh);
            Assert.IsFalse(Ver("todos-os-finais").Ganha);
            CollectionAssert.Contains(_save.GuardarFinal(Finais.UltimoExtra, Modo.ComRh), "todos-os-finais");
            Assert.AreEqual(Finais.Molduras, _save.Molduras);
        }

        [Test]
        public void TodosOsFinais_NaoContaQuantosSao_AteAPastaAparecer()
        {
            Assert.IsTrue(Ver("todos-os-finais").SemMeta);
            Assert.IsFalse(Ver("todos-os-finais").TemAndamento);
            CollectionAssert.AreEqual(new[] { "nao-e-nada" }, _save.AbrirPasta());
            Assert.IsFalse(Ver("todos-os-finais").SemMeta);
            Assert.IsTrue(Ver("todos-os-finais").TemAndamento);
        }

        [Test]
        public void Secreta_FicaEscondidaENoGrupoDela_MesmoDepoisDeGanha()
        {
            Assert.IsTrue(Ver("perfeito").Escondida);
            Assert.AreEqual(CatalogoDeConquistas.GrupoDasSecretas, Ver("perfeito").Grupo);
            _save.GuardarFinal(9, Modo.SemRh);
            Assert.IsFalse(Ver("perfeito").Escondida);
            Assert.AreEqual(CatalogoDeConquistas.GrupoDasSecretas, Ver("perfeito").Grupo);
        }

        [Test]
        public void Contador_MostraOAndamento_EDaNaMeta()
        {
            _save.Contar("toezim-ignorado", 63);
            Assert.AreEqual(63, Ver("ocupado").Feito);
            Assert.AreEqual(100, Ver("ocupado").Meta);
            CollectionAssert.AreEqual(new[] { "ocupado" }, _save.Contar("toezim-ignorado", 37));
        }

        [Test]
        public void DejaVusSeguidos_RecomecamSeUmaSextaFalhar()
        {
            _save.Contar("deja-vus-seguidos", 2);
            _save.Definir("deja-vus-seguidos", 0);
            Assert.IsEmpty(_save.Contar("deja-vus-seguidos", 2));
            CollectionAssert.AreEqual(new[] { "deja-vu-do-deja-vu" }, _save.Contar("deja-vus-seguidos"));
        }

        [Test]
        public void Feito_DaNaHora_EODesconhecidoNaoDaNada()
        {
            CollectionAssert.AreEqual(new[] { "tabela" }, _save.Registrar("tabela"));
            Assert.IsEmpty(_save.Registrar("tabela"));
            Assert.IsEmpty(_save.Registrar("nao-existe"));
        }

        [Test]
        public void Achados_GuardamASextaEmQueSairam_EDaoAsDuasSecretas()
        {
            Assert.IsEmpty(_save.Achados);
            _save.TerminarSexta();
            CollectionAssert.AreEqual(new[] { "isso-nao-aconteceu" }, _save.GuardarAchado("bolo"));
            Assert.AreEqual(2, _save.Achados["bolo"]);
            _save.TerminarSexta();
            _save.GuardarAchado("bolo");
            Assert.AreEqual(2, _save.Achados["bolo"], "Achar de novo não muda a sexta.");
            var folhinha = _catalogo.Todas.Single(c => c.Id == "quinta-feira").Metrica;
            StringAssert.StartsWith("achado.", folhinha);
            CollectionAssert.AreEqual(new[] { "quinta-feira" }, _save.GuardarAchado(folhinha.Substring("achado.".Length)));
        }

        [Test]
        public void GravarEAbrir_MantemTudo_InclusiveOPedidoDaPadaria()
        {
            _save.ComecarPartida(Modo.ComRh);
            _save.GuardarFinal(1, Modo.ComRh);
            _save.GuardarAchado("bolo");
            _save.PedidoDaPadaria = 4;
            Assert.IsNull(_save.Gravar().Result);

            var outro = Abrir();
            Assert.AreEqual(EstadoDoSave.Bom, outro.Estado);
            Assert.IsTrue(outro.JaJogou);
            Assert.AreEqual(Modo.ComRh, outro.UltimoModo);
            Assert.AreEqual(1, outro.MoldurasDe(Album.ComRh));
            Assert.AreEqual(4, outro.PedidoDaPadaria);
            Assert.AreEqual(1, outro.Achados["bolo"]);
            Assert.AreEqual(Agora, outro.Conquistas().Single(c => c.Id == "churrasco").Data);
        }

        [Test]
        public void Novas_DeixamDeSer_DepoisDeVistas()
        {
            Assert.IsFalse(_save.VerConquistas());
            _save.GuardarFinal(1, Modo.SemRh);
            Assert.IsTrue(Ver("churrasco").Nova);
            Assert.IsTrue(_save.VerConquistas());
            Assert.IsFalse(Ver("churrasco").Nova);
            Assert.IsFalse(_save.VerConquistas());
        }

        [Test]
        public void ConquistaDeOutraVersao_FicaNoSave_ENaoEntraNaConta()
        {
            var dados = new DadosDoSave();
            dados.Conquistas["de-outra-versao"] = new ConquistaGanha { Data = Agora };
            new RepositorioDeSaves(_pasta).Gravar(1, RepositorioDeSaves.Escrever(dados));
            _save = Abrir();
            Assert.AreEqual(0, _save.ConquistasGanhas);
            _save.Gravar().Wait();
            StringAssert.Contains("de-outra-versao", File.ReadAllText(new RepositorioDeSaves(_pasta).Caminho(1)));
        }

        [TestCase(0)]
        [TestCase(11)]
        [TestCase(26)]
        public void FinalQueNaoExiste_EhErro(int final) => Assert.Throws<ArgumentOutOfRangeException>(() => _save.GuardarFinal(final, Modo.SemRh));
    }
}
