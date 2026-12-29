using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace SegueEmAnexo.Testes
{
    /// <summary>Quem fala o quê, em sextas de verdade, com os textos do jogo.</summary>
    public class ChatTestes
    {
        private DadosDoChat _dados;
        private MemoriaDoChat _memoria;

        /// <summary>Uma sexta com o chat ouvindo, e a hora de cada fala.</summary>
        private sealed class Cena
        {
            public Jogador J;
            public Chat Chat;
            public readonly List<(double hora, Mensagem fala)> Falas = new List<(double, Mensagem)>();
            private int _versao;

            public void Ouvir()
            {
                Chat.Passar(1f / 120);
                if (Chat.Versao == _versao) return;
                Assert.AreEqual(_versao + 1, Chat.Versao, "Duas falas no mesmo quadro.");
                _versao = Chat.Versao;
                Falas.Add((J.Sexta.Hora, Chat.Mensagens[Chat.Mensagens.Count - 1]));
            }

            public string[] Ids => Falas.Select(f => f.fala.Id).ToArray();
        }

        [SetUp]
        public void Ler()
        {
            _dados = LeitorDaPartida.LerChat();
            _memoria = new MemoriaDoChat();
        }

        private Cena Comecar(int numero = 3, ulong semente = 1, bool comAtualizacao = false, params int[] vistos)
        {
            var j = comAtualizacao ? Mundo.JogarComAtualizacao(semente, numero, vistos) : Mundo.Jogar(semente, numero, true, vistos);
            var cena = new Cena { J = j, Chat = new Chat(_dados, j.Sexta, _memoria) };
            j.AoPassar = cena.Ouvir;
            return cena;
        }

        private bool EhDe(string baralho, string id) => _dados.Baralho(baralho).Falas.Any(f => f.Id == id);

        [Test]
        public void Textos_TemAteDezPalavras_ENenhumCitaACidinha()
        {
            foreach (var fala in _dados.Baralhos.SelectMany(b => b.Falas))
            {
                Assert.LessOrEqual(fala.Texto.Split(' ').Length, 10, fala.Texto);
                Assert.AreNotEqual("cidinha", fala.Quem, "Ela só existe no Com RH.");
            }
            foreach (var texto in LeitorDaPartida.Ler().Atualizacao.Defesas.Concat(LeitorDaPartida.Ler().Atualizacao.Palpites)) Assert.IsNotNull(_dados.Pessoa(texto.Quem), texto.Id);
        }

        [Test]
        public void TodoCaosEGritoDosDados_TemBaralho()
        {
            var tudo = LeitorDaPartida.Ler();
            foreach (var caos in tudo.Finais.Todos.SelectMany(f => f.Caos)) Assert.IsTrue(_dados.Baralho("ignorado." + caos.Id) != null || _dados.Baralho("ignorado." + caos.Familia) != null, caos.Id);
            foreach (var quem in tudo.Numeros.Icone("mudo").Arremesso.SelectMany(a => a.Quem)) Assert.IsNotNull(_dados.Baralho("grito." + quem), quem);
            foreach (var b in _dados.Baralhos.Where(b => b.Icone != null))
            {
                Assert.IsNotNull(tudo.Numeros.Icone(b.Icone), b.Id);
                Assert.IsTrue(tudo.Numeros.ExisteAlvo(b.Alvo), b.Id);
            }
        }

        [Test]
        public void PrimeiraSexta_AbreNaOrdemDoRoteiro()
        {
            var cena = Comecar(numero: 1);
            cena.J.Passar(25);
            CollectionAssert.AreEqual(new[] { "ab01", "ab02", "ab03" }, cena.Ids);
        }

        [Test]
        public void OutrasSextas_AbremComGeraldao_ToezimEAla()
        {
            var cena = Comecar();
            cena.J.Passar(25);
            Assert.AreEqual(3, cena.Falas.Count);
            Assert.IsTrue(EhDe("abertura.geraldao", cena.Ids[0]));
            Assert.AreEqual("ab03", cena.Ids[1]);
            Assert.IsTrue(EhDe("abertura.ala", cena.Ids[2]));
        }

        [Test]
        public void NinguemFalaPorCima_EACadaFalaHaTempoDeLer()
        {
            var cena = Comecar(semente: 5);
            cena.J.Escreve = 5;
            cena.J.Cuidar(600);
            Assert.Greater(cena.Falas.Count, 10);
            for (var i = 1; i < cena.Falas.Count; i++)
            {
                var antes = cena.Falas[i - 1];
                Assert.GreaterOrEqual(cena.Falas[i].hora - antes.hora, _dados.Numeros.Respiro + antes.fala.Texto.Length * _dados.Numeros.PorLetra - 0.05, antes.fala.Texto);
            }
        }

        [Test]
        public void NenhumaFalaSeRepete_EnquantoOBaralhoTemOutra_NemDeUmaSextaParaAOutra()
        {
            var sorteio = new Sorteio(9);
            foreach (var baralho in _dados.Baralhos)
            {
                var saiu = Enumerable.Range(0, baralho.Falas.Count).Select(_ => _memoria.Comprar(baralho, sorteio).Id).ToList();
                CollectionAssert.AllItemsAreUnique(saiu, baralho.Id);
                if (saiu.Count > 1) Assert.AreNotEqual(saiu.Last(), _memoria.Comprar(baralho, sorteio).Id, baralho.Id);
            }
        }

        [Test]
        public void SeuTiao_ComentaEmOrdem_ERecomecaNaSegunda()
        {
            var baralho = _dados.Baralho("deja-vu.tiao");
            var ordem = baralho.Falas.Select(f => f.Id).ToList();
            var saiu = Enumerable.Range(0, ordem.Count + 2).Select(_ => _memoria.Comprar(baralho, new Sorteio(1)).Id).ToList();
            CollectionAssert.AreEqual(ordem.Concat(new[] { "ti02", "ti03" }), saiu);
        }

        [Test]
        public void FalaCortadaNumaVersaoNova_SaiDaMemoria()
        {
            _memoria.Baralhos["toezim.primeira"] = new List<string> { "te99" };
            Assert.AreEqual("ab03", _memoria.Comprar(_dados.Baralho("toezim.primeira"), new Sorteio(1)).Id);
        }

        [Test]
        public void Toezim_InsisteSemResposta_EEsqueceQuandoRespondem()
        {
            var cena = Comecar();
            Assert.IsFalse(cena.Chat.PodeResponder);
            cena.J.PassarAte(() => cena.Chat.PodeResponder, 30);
            Assert.AreEqual("ab03", cena.Ids.Last());
            Assert.IsTrue(cena.Falas.Last().fala.Pergunta);
            cena.J.PassarAte(90);
            Assert.IsTrue(cena.Ids.Any(id => EhDe("toezim.insiste", id)));
            Assert.IsFalse(cena.Ids.Contains("te01"));
            Assert.AreEqual(1, cena.J.Sexta.ToezimIgnorado);

            cena.J.PassarAte(() => cena.Chat.PodeResponder, 100);
            cena.Chat.Responder();
            Assert.IsFalse(cena.Chat.PodeResponder);
            Assert.IsFalse(cena.J.Sexta.ToezimEspera);
            cena.J.Passar(12);
            CollectionAssert.Contains(cena.Ids, "te01");
        }

        /// <summary>Clica em "Responder" e devolve a mensagem do jogador, que já tem de estar no chat.</summary>
        private static Mensagem Responder(Cena cena)
        {
            Assert.IsTrue(cena.Chat.PodeResponder, "Não há pergunta no ar.");
            var antes = cena.Chat.Versao;
            cena.Chat.Responder();
            Assert.AreEqual(antes + 1, cena.Chat.Versao, "A resposta entra no clique.");
            return cena.Chat.Mensagens[cena.Chat.Mensagens.Count - 1];
        }

        private static List<(double hora, Mensagem fala)> Desde(Cena cena, Mensagem minha) => cena.Falas.SkipWhile(f => f.fala != minha).ToList();

        // A abertura da ala ainda está na fila quando a pergunta aparece.
        [Test]
        public void Responder_AMensagemDoJogadorEntraNaHora_EAReacaoVemLogo()
        {
            var cena = Comecar();
            cena.J.PassarAte(() => cena.Chat.PodeResponder, 30);
            var clique = cena.J.Sexta.Hora;
            var minha = Responder(cena);
            Assert.AreEqual("jogador", minha.Quem.Id);
            Assert.AreEqual("Você", minha.Quem.Nome);
            Assert.IsTrue(EhDe("jogador.responde", minha.Id), minha.Id);
            cena.J.Passar(10);
            var depois = Desde(cena, minha);
            Assert.IsTrue(EhDe("toezim.respondeu", depois[1].fala.Id), string.Join(" ", cena.Ids));
            Assert.That(depois[1].hora - clique, Is.InRange(1.0, 1.5), "a pausa de quem digita");
            Assert.IsTrue(EhDe("abertura.ala", depois[2].fala.Id), "A fala que esperava a vez sai depois.");
        }

        // Em seis cliques saem seis reações e seis respostas diferentes, e a do roteiro abre o baralho.
        [Test]
        public void Responder_NaoRepeteEnquantoHouverNovo_EComecaPeloRoteiro()
        {
            var respostas = new List<string>();
            var reacoes = new List<string>();
            for (ulong semente = 1; semente <= 6; semente++)
            {
                var cena = Comecar(semente: semente);
                cena.J.PassarAte(() => cena.Chat.PodeResponder, 30);
                var minha = Responder(cena);
                cena.J.Passar(3);
                respostas.Add(minha.Id);
                reacoes.Add(Desde(cena, minha)[1].fala.Id);
            }
            CollectionAssert.AllItemsAreUnique(respostas);
            CollectionAssert.AreEquivalent(_dados.Baralho("toezim.respondeu").Falas.Select(f => f.Id), reacoes);
            Assert.AreEqual("te01", reacoes[0]);
        }

        [Test]
        public void Responder_ComOFeriadoEmCima_AReacaoSaiAntesDaDespedida()
        {
            var cena = Comecar();
            var n = cena.J.Sexta.Dados.Numeros.Sexta;
            cena.J.Cuidar(n.Feriado - 2);
            cena.J.PassarAte(n.Feriado - 0.3);
            var minha = Responder(cena);
            cena.J.Passar(10);
            Assert.IsTrue(cena.J.Sexta.AlaFora);
            var depois = Desde(cena, minha);
            Assert.IsTrue(EhDe("toezim.respondeu", depois[1].fala.Id), string.Join(" ", cena.Ids));
            Assert.IsTrue(EhDe("feriado.saida", depois[2].fala.Id), string.Join(" ", cena.Ids));
        }

        [Test]
        public void Responder_ComAAlaOfflineNoMeio_AReacaoEsperaElaVoltar()
        {
            _dados.Numeros.Digitando = 30; // tempo de a ala cair enquanto ele digita
            var j = new Jogador(new Sexta(Mundo.SemAtualizacao(LeitorDaPartida.Ler()), Mundo.Contexto(1, 3, true)));
            var cena = new Cena { J = j, Chat = new Chat(_dados, j.Sexta, _memoria) };
            j.AoPassar = cena.Ouvir;
            j.PassarAte(() => cena.Chat.PodeResponder, 30);
            var minha = Responder(cena);
            j.Arremessar("previsao", "relogio");
            j.PassarAte(() => j.Sexta.AlaOffline);
            j.Passar(1f / 60);
            var versao = cena.Chat.Versao;
            Assert.IsFalse(Desde(cena, minha).Any(f => EhDe("toezim.respondeu", f.fala.Id)), "Saiu antes de a ala cair.");
            j.Passar(40);
            Assert.IsTrue(j.Sexta.AlaOffline);
            Assert.AreEqual(versao, cena.Chat.Versao, "Offline não escreve.");
            j.Resolver(j.Caos("folgas"));
            j.Passar(10);
            Assert.IsTrue(EhDe("toezim.respondeu", cena.Falas[versao].fala.Id), "É a primeira a sair na volta: " + string.Join(" ", cena.Ids));
        }

        [Test]
        public void Responder_NaPausaNaoVale_EAPausaSoAdiaAReacao()
        {
            var cena = Comecar();
            cena.J.PassarAte(() => cena.Chat.PodeResponder, 30);
            cena.J.Sexta.Pausar();
            var antes = cena.Chat.Versao;
            cena.Chat.Responder();
            Assert.AreEqual(antes, cena.Chat.Versao);
            Assert.IsTrue(cena.J.Sexta.ToezimEspera);
            cena.J.Sexta.Continuar();

            var minha = Responder(cena);
            cena.J.Sexta.Pausar();
            for (var i = 0; i < 600; i++) cena.Chat.Passar(1f / 60);
            Assert.AreEqual(antes + 1, cena.Chat.Versao);
            cena.J.Sexta.Continuar();
            cena.J.Passar(2);
            Assert.IsTrue(EhDe("toezim.respondeu", Desde(cena, minha)[1].fala.Id), string.Join(" ", cena.Ids));
        }

        [Test]
        public void Responder_DepoisDeTodosSeCalarem_AindaTemReacao()
        {
            var cena = Comecar();
            cena.J.Cuidar(595);
            Assert.GreaterOrEqual(cena.J.Sexta.Relogio, _dados.Numeros.CalaNoFim);
            var minha = Responder(cena);
            cena.J.Passar(3);
            Assert.IsFalse(cena.J.Sexta.Acabou);
            var depois = Desde(cena, minha);
            Assert.AreEqual(2, depois.Count, string.Join(" ", cena.Ids));
            Assert.IsTrue(EhDe("toezim.respondeu", depois[1].fala.Id));
        }

        [Test]
        public void Responder_ComODiaAcabandoEmSeguida_AReacaoSaiNoUltimoQuadro()
        {
            var cena = Comecar();
            cena.J.Cuidar(599);
            cena.J.PassarAte(599.6);
            var minha = Responder(cena);
            cena.J.Passar(3);
            Assert.IsTrue(cena.J.Sexta.Acabou);
            var depois = Desde(cena, minha);
            Assert.AreEqual(2, depois.Count, string.Join(" ", cena.Ids));
            Assert.IsTrue(EhDe("toezim.respondeu", depois[1].fala.Id));
        }

        // O clique cai no mesmo quadro da pergunta seguinte: a reação vem primeiro, e a pergunta nova não se perde.
        [Test]
        public void Responder_NaHoraEmQueEleInsiste_NaoEngoleAPerguntaNova()
        {
            var ensaio = Comecar();
            var quadros = 0;
            for (; ensaio.J.Diario.Count(a => a.Tipo == Aconteceu.ToezimPerguntou) < 2; quadros++) ensaio.J.UmQuadro();

            _memoria = new MemoriaDoChat();
            var cena = Comecar();
            for (var i = 1; i < quadros; i++) cena.J.UmQuadro();
            var minha = Responder(cena);
            cena.J.UmQuadro();
            Assert.AreEqual(2, cena.J.Diario.Count(a => a.Tipo == Aconteceu.ToezimPerguntou), "A pergunta nova é deste quadro.");
            cena.J.Passar(10);
            var depois = Desde(cena, minha);
            Assert.IsTrue(EhDe("toezim.respondeu", depois[1].fala.Id), string.Join(" ", cena.Ids));
            Assert.IsTrue(EhDe("toezim.insiste", depois[2].fala.Id), string.Join(" ", cena.Ids));
            Assert.IsTrue(cena.Chat.PodeResponder);
            Assert.IsTrue(cena.J.Sexta.ToezimEspera);
        }

        [Test]
        public void Responder_NaoMudaASexta_EMesmaSementeDaAMesmaConversa()
        {
            var cliques = 0;
            string Rodar(bool responde, out string conversa)
            {
                _memoria = new MemoriaDoChat();
                var cena = Comecar(semente: 8, comAtualizacao: true);
                cena.J.AoPassar = () =>
                {
                    cena.Ouvir();
                    if (!responde || !cena.Chat.PodeResponder) return;
                    cena.Chat.Responder();
                    cliques++;
                };
                cena.J.Escreve = 4;
                cena.J.Cuidar(600);
                conversa = string.Join(" ", cena.Ids);
                return Mundo.Retrato(cena.J.Sexta, cena.J.Diario);
            }

            var sem = Rodar(false, out _);
            Assert.AreEqual(sem, Rodar(true, out var uma));
            Assert.Greater(cliques, 3);
            Rodar(true, out var outra);
            Assert.AreEqual(uma, outra);
            TestContext.WriteLine(uma);
        }

        [Test]
        public void Dados_SemRespostasDoJogador_OuComElasForaDoLugar_NaoSaoAceitos()
        {
            var json = UnityEngine.Resources.Load<UnityEngine.TextAsset>("Dados/chat").text;
            Assert.Throws<FormatException>(() => DadosDoChat.Ler(json.Replace("\"jogador.responde\"", "\"jogador.outro\"")));
            Assert.Throws<FormatException>(() => DadosDoChat.Ler(json.Replace("\"te14\", \"quem\": \"toezim\"", "\"te14\", \"quem\": \"jogador\"")));
            Assert.Throws<FormatException>(() => DadosDoChat.Ler(json.Replace("\"re01\", \"quem\": \"jogador\"", "\"re01\", \"quem\": \"toezim\"")));
        }

        [Test]
        public void DejaVu_ToezimEstranha_ESeuTiaoComentaLogoDepois()
        {
            var cena = Comecar(vistos: 7);
            cena.J.Passar(20);
            cena.J.Arremessar("calculadora", "impressora");
            cena.J.Passar(15);
            var i = Array.IndexOf(cena.Ids, "dv01");
            Assert.GreaterOrEqual(i, 0);
            Assert.AreEqual("ti01", cena.Ids[i + 1]);
        }

        [Test]
        public void QuemGrita_PassaAFalarEmMaiusculas_EOsOutrosNao()
        {
            var cena = Comecar(semente: 3);
            cena.J.Passar(20);
            var desde = cena.Falas.Count;
            cena.J.Arremessar("mudo", "chat");
            var quem = cena.J.Sexta.QuemGrita;
            Assert.IsNotNull(quem);
            cena.J.Passar(10);
            Assert.IsTrue(cena.Ids.Skip(desde).Any(id => EhDe("grito." + quem, id)), string.Join(" ", cena.Ids));
            cena.J.Cuidar(600);
            var depois = cena.Falas.Skip(desde).Select(f => f.fala).Where(f => f.Id != "ab28").ToList();
            foreach (var fala in depois) Assert.AreEqual(fala.Quem.Id == quem, fala.Texto == fala.Texto.ToUpperInvariant(), fala.Texto);
            Assert.IsTrue(depois.Any(f => f.Quem.Id == quem) && depois.Any(f => f.Quem.Id != quem));
        }

        [Test]
        public void CaosEsquecido_ViraAssunto_EOResolvidoNao()
        {
            var cena = Comecar();
            cena.J.Passar(60 + _dados.Numeros.Ignorado + 15);
            var aberto = cena.J.Sexta.TodosOsCaos.First(c => c.Aberto);
            Assert.IsTrue(cena.Ids.Any(id => EhDe("ignorado." + aberto.Id, id) || aberto.Dados.Familia == "fogo" && EhDe("ignorado.fogo", id)), string.Join(" ", cena.Ids));

            _memoria = new MemoriaDoChat();
            cena = Comecar();
            cena.J.Cuidar(95);
            Assert.IsFalse(cena.Falas.Any(f => f.fala.Id.StartsWith("ig")), string.Join(" ", cena.Ids));
        }

        [Test]
        public void Feriado_AlaSeDespede_SeCala_EVolta()
        {
            var cena = Comecar();
            var n = cena.J.Sexta.Dados.Numeros.Sexta;
            cena.J.Cuidar(n.VoltaDoFeriado - 1);
            Assert.IsTrue(cena.J.Sexta.AlaFora);
            var fora = cena.Falas.Where(f => f.hora >= n.Feriado).ToList();
            Assert.AreEqual(1, fora.Count);
            Assert.IsTrue(EhDe("feriado.saida", fora[0].fala.Id));
            cena.J.Passar(8);
            Assert.IsTrue(cena.Ids.Any(id => EhDe("feriado.volta", id)));
        }

        [Test]
        public void PertoDas18h_NoMaximoDuasLembrancas_ESilencioNoFim()
        {
            var cena = Comecar();
            cena.J.Cuidar(600);
            Assert.That(cena.Ids.Count(id => EhDe("fim-do-dia", id)), Is.InRange(1, 2));
            Assert.Less(cena.Falas.Last().hora, 595);
        }

        [Test]
        public void Atualizacao_AFalaDelaChegaAoChat()
        {
            for (ulong semente = 1; semente < 12; semente++)
            {
                var cena = Comecar(semente: semente, comAtualizacao: true);
                cena.J.Arremessar("clipe", "chat");
                cena.J.Cuidar(600);
                var disse = cena.J.Diario.Where(a => a.Tipo == Aconteceu.Atualizacao && a.DaAtualizacao.Tipo == TipoDeAcontecimento.FalouNoChat).Select(a => a.DaAtualizacao.Fala.Id).ToList();
                if (disse.Count == 0) continue;
                CollectionAssert.IsSubsetOf(disse, cena.Ids);
                return;
            }
            Assert.Fail("Nenhuma sexta teve atualização com fala.");
        }

        // A conversa é enfeite: com ela ou sem ela, a sexta é a mesma.
        [Test]
        public void Conversar_NaoMudaASexta_EMesmaSementeDaAMesmaConversa()
        {
            string Rodar(bool comChat, out string conversa)
            {
                _memoria = new MemoriaDoChat();
                var cena = Comecar(semente: 8, comAtualizacao: true);
                if (!comChat) cena.J.AoPassar = null;
                cena.J.Escreve = 4;
                cena.J.Cuidar(600);
                conversa = string.Join(" ", cena.Ids);
                return Mundo.Retrato(cena.J.Sexta, cena.J.Diario);
            }

            var sem = Rodar(false, out _);
            Assert.AreEqual(sem, Rodar(true, out var uma));
            Rodar(true, out var outra);
            Assert.AreEqual(uma, outra);
            TestContext.WriteLine(uma);
        }

        [Test]
        public void Pausa_CalaTodoMundo()
        {
            var cena = Comecar();
            cena.J.Sexta.Pausar();
            for (var i = 0; i < 2000; i++) cena.Chat.Passar(1f / 60);
            Assert.AreEqual(0, cena.Chat.Versao);
        }
    }
}
