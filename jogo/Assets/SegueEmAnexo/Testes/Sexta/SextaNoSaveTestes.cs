using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace SegueEmAnexo.Testes
{
    /// <summary>O que uma sexta deixa no save, e o que não deixa quando é abandonada.</summary>
    public class SextaNoSaveTestes
    {
        private string _pasta;
        private DadosDaPartida _dados;
        private TabelaDeTextos _textos;
        private CatalogoDeConquistas _conquistas;
        private Progresso _save;
        private readonly List<string> _novas = new List<string>();

        [SetUp]
        public void Criar()
        {
            _pasta = Path.Combine(Path.GetTempPath(), "segue-em-anexo-testes-" + Guid.NewGuid().ToString("N"));
            _dados = LeitorDaPartida.Ler();
            _textos = TabelaDeTextos.Ler(Resources.Load<TextAsset>("Dados/textos.pt-BR").text);
            _conquistas = CatalogoDeConquistas.Ler(Resources.Load<TextAsset>("Dados/conquistas").text);
            _save = Abrir();
        }

        [TearDown]
        public void Limpar()
        {
            if (Directory.Exists(_pasta)) Directory.Delete(_pasta, true);
        }

        private Progresso Abrir() => Progresso.Abrir(new RepositorioDeSaves(_pasta), new FilaDeGravacao(), _conquistas, 1, () => new DateTime(2026, 12, 28, 21, 0, 0, DateTimeKind.Utc));

        private (Jogador, SextaNoSave) Comecar(ulong semente = 1, Modo modo = Modo.SemRh)
        {
            _novas.Clear();
            var partida = new SextaNoSave(_save, _dados, _textos, modo, semente);
            return (new Jogador(partida.Sexta) { AoPassar = () => _novas.AddRange(partida.Conferir()) }, partida);
        }

        private static void Vencer(Jogador j, int final)
        {
            j.EscreverTudo();
            j.Arremessar(final == 7 ? "calculadora" : "player", final == 7 ? "impressora" : "gravador");
            j.PassarAte(() => j.Peca(final).Estado == EstadoDaPeca.Solta);
            if (j.Sexta.Email.Buracos == 0) j.Arremessar("antivirus", "email");
            j.PorPecaNoEmail(final);
            j.Cuidar(600);
        }

        [Test]
        public void Vitoria_GuardaMoldura_Conquistas_EGrava()
        {
            var (j, partida) = Comecar();
            Vencer(j, 7);
            CollectionAssert.IsSubsetOf(new[] { "primeiro-arremesso", "primeiro-final", "impressora" }, _novas);
            Assert.IsNull(partida.Gravacao.Result);
            var lido = Abrir();
            Assert.IsTrue(lido.JaViu(7, Modo.SemRh));
            Assert.IsFalse(lido.JaViu(7, Modo.ComRh), "cada modo tem a própria memória");
            Assert.AreEqual(1, lido.Sextas);
            Assert.AreEqual(1, lido.Contador(SextaNoSave.ImpressorasQueimadas));
            Assert.Greater(lido.Contador(SextaNoSave.ToezimIgnorado), 3);
        }

        [Test]
        public void SegundaSexta_DaReprise_GuardaAPista_EViraOJogo()
        {
            Vencer(Comecar().Item1, 7);
            var (j, _) = Comecar(2);
            j.Arremessar("calculadora", "impressora");
            CollectionAssert.Contains(_novas, "deja-vu");
            Vencer(j, 1);
            CollectionAssert.Contains(_novas, "virou-o-jogo");
            Assert.AreEqual("player", _save.PistaDe(1, Modo.SemRh).Icone);
            Assert.AreEqual(1, _save.Contador(SextaNoSave.DejaVusSeguidos));

            // No outro modo, nada foi visto.
            var (outro, _) = Comecar(3, Modo.ComRh);
            outro.Arremessar("calculadora", "impressora");
            Assert.IsFalse(outro.Sexta.TeveReprise);
        }

        [Test]
        public void Abandonada_SoDeixaAsConquistas()
        {
            Vencer(Comecar().Item1, 7);
            _save.Gravar().Wait();
            var memoria = Json.Escrever(_save.CopiaDaMemoria());
            var (sextas, ignorado) = (_save.Sextas, _save.Contador(SextaNoSave.ToezimIgnorado));

            var (j, _) = Comecar(2);
            j.Arremessar("mudo", "chat");
            j.Arremessar("calculadora", "impressora"); // reprise
            j.Cuidar(400);
            Assert.IsTrue(j.Diario.Any(a => a.Tipo == Aconteceu.Atualizacao && a.DaAtualizacao.Tipo == TipoDeAcontecimento.Abriu));

            Assert.AreEqual(sextas, _save.Sextas);
            Assert.AreEqual(ignorado, _save.Contador(SextaNoSave.ToezimIgnorado));
            Assert.AreEqual(0, _save.Contador(SextaNoSave.DejaVusSeguidos));
            Assert.IsNull(_save.PistaDe(1, Modo.SemRh));
            Assert.AreEqual(memoria, Json.Escrever(_save.CopiaDaMemoria()));
            Assert.IsTrue(_save.Conquistas().Single(c => c.Id == "deja-vu").Ganha);
        }

        [Test]
        public void PrimeiraDerrota_DaPistaEConquista_ASegundaNaoDaPista()
        {
            var (j, _) = Comecar();
            j.PassarAte(600);
            CollectionAssert.Contains(_novas, "travou");
            Assert.AreEqual(1, new[] { 1, 7 }.Count(f => _save.PistaDe(f, Modo.SemRh) != null));
            (j, _) = Comecar(2);
            j.PassarAte(600);
            Assert.AreEqual(Desfecho.Derrota, j.Sexta.Desfecho);
            Assert.AreEqual(1, new[] { 1, 7 }.Count(f => _save.PistaDe(f, Modo.SemRh) != null));
        }

        [Test]
        public void TresEmpates_DaoOOk()
        {
            for (ulong i = 1; i <= 3; i++)
            {
                var (j, partida) = Comecar(i);
                j.Cuidar(600);
                Assert.AreEqual(Desfecho.Empate, j.Sexta.Desfecho);
                Assert.AreEqual(i == 3, _novas.Contains("ok"));
                Assert.IsNull(partida.Gravacao.Result); // espera: senão a pasta do teste é apagada no meio da gravação
            }
        }

        [Test]
        public void MemoriaDaAtualizacao_VaiParaOSave_SoNoFim()
        {
            Comecar().Item1.Cuidar(600);
            var (j, partida) = Comecar(2);
            j.Arremessar("clipe", 900, 500);
            j.Cuidar(600);
            Assert.IsNull(partida.Gravacao.Result);
            Assert.AreEqual(1, Abrir().CopiaDaMemoria().Vistas.Count + (j.Diario.Any(a => a.DaAtualizacao.Qual?.Rara == true) ? 1 : 0));
        }

        [Test]
        public void MemoriaEstragadaNoArquivo_NaoTrava()
        {
            var arquivos = new RepositorioDeSaves(_pasta);
            _save.Gravar().Wait();
            foreach (var ruim in new[] { "null", "{ \"vistas\": null, \"fila\": null, \"baralhos\": null }", "{ \"vistas\": [null, \"trenux.senha\"], \"baralhos\": { \"palpites\": null } }" })
            {
                var arvore = Json.LerArvore(File.ReadAllText(arquivos.Caminho(1)));
                arvore["atualizacao"] = Newtonsoft.Json.Linq.JToken.Parse(ruim);
                File.WriteAllText(arquivos.Caminho(1), arvore.ToString());
                _save = Abrir();
                Assert.AreEqual(EstadoDoSave.Bom, _save.Estado);
                Comecar().Item1.Passar(1);
            }
        }

        [Test]
        public void DezCaosResolvidos_DaoABrigada()
        {
            var (j, _) = Comecar();
            j.Arremessar("calculadora", "impressora");
            j.PassarAte(40); // o fogo passa para as vizinhas
            while (j.Sexta.Resolvidos < 10)
            {
                if (!j.ResolverUm()) j.Arremessar(j.Peca(1).Estado == EstadoDaPeca.Nenhuma ? "player" : "calculadora", j.Peca(1).Estado == EstadoDaPeca.Nenhuma ? "gravador" : "impressora");
                Assert.IsFalse(j.Sexta.Acabou);
                if (j.Sexta.Hora > 200) break;
            }
            Assert.AreEqual(j.Sexta.Resolvidos >= 10, _novas.Contains("bombeiro"));
            Assert.GreaterOrEqual(j.Sexta.Resolvidos, 8);
        }

        [Test]
        public void Falas_ContinuamDeUmaSextaParaAOutra_MasNaoDeUmaAbandonada()
        {
            var chat = LeitorDaPartida.LerChat();
            var (j, partida) = Comecar();
            var conversa = new Chat(chat, partida.Sexta, partida.Falas);
            for (var i = 0; i < 2000; i++)
            {
                j.UmQuadro();
                conversa.Passar(1f / 120);
            }
            Assert.Greater(conversa.Versao, 0);
            Assert.AreEqual(0, Comecar().Item2.Falas.Baralhos.Count, "A sexta largada gastou as falas.");
            j.PassarAte(600);
            Assert.AreEqual(partida.Falas.Baralhos.Count, Comecar().Item2.Falas.Baralhos.Count);
            partida.Gravacao.Wait();
            _save = Abrir();
            Assert.AreEqual(partida.Falas.Baralhos.Count, Comecar().Item2.Falas.Baralhos.Count, "Não foram para o disco.");
        }

        [Test]
        public void Video_SoFicaVistoDepoisDeIrAteOFim_ENaoSemAMoldura()
        {
            Assert.IsFalse(_save.VerVideo(7, Modo.SemRh), "Não há moldura.");
            _save.GuardarFinal(7, Modo.SemRh);
            Assert.IsFalse(_save.ViuOVideo(7, Modo.SemRh));
            Assert.IsTrue(_save.VerVideo(7, Modo.SemRh));
            Assert.IsFalse(_save.VerVideo(7, Modo.SemRh), "Nada mudou, não é preciso gravar.");
            Assert.IsNull(_save.Gravar().Result);
            Assert.IsTrue(Abrir().ViuOVideo(7, Modo.SemRh));
            Assert.IsFalse(_save.ViuOVideo(7, Modo.ComRh));
        }
    }
}
