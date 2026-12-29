using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace SegueEmAnexo.Testes
{
    /// <summary>Sextas inteiras, jogadas só com ponteiro e teclas.</summary>
    public class SextaTestes
    {
        private static bool Houve(Jogador j, Aconteceu tipo) => j.Diario.Any(a => a.Tipo == tipo);
        private static Acontecimento Primeiro(Jogador j, Aconteceu tipo) => j.Diario.First(a => a.Tipo == tipo);

        // ---------------------------------------------------------------- finais

        [Test]
        public void Final7_DoComecoAoFim([Values(1ul, 2ul, 3ul)] ulong semente)
        {
            var j = Mundo.Jogar(semente);
            j.EscreverTudo();
            j.Arremessar("calculadora", "impressora");
            Assert.AreEqual(EstadoDaPeca.Saindo, j.Peca(7).Estado, "a página não sai na hora");
            j.PassarAte(() => j.Peca(7).Estado == EstadoDaPeca.Solta);
            Assert.AreEqual(8, Primeiro(j, Aconteceu.PecaSaiu).Hora - Primeiro(j, Aconteceu.Combinou).Hora, 0.02);
            j.PorPecaNoEmail(7);
            Assert.AreEqual(EstadoDaPeca.NoEmail, j.Peca(7).Estado, "com o e-mail inteiro, ela entra do mesmo jeito");
            Assert.AreEqual(1, j.Sexta.Email.EspacoDa(j.Peca(7).Indice), "no lugar da última palavra");
            j.Cuidar(600);
            Assert.AreEqual(Desfecho.Final, j.Sexta.Desfecho);
            Assert.AreEqual(7, j.Sexta.Final.Id);
            Assert.AreEqual(600, j.Sexta.Hora, 1e-6);
            Assert.AreEqual(18, j.Sexta.Relogio, 1e-4);
        }

        [Test]
        public void Final1_DoComecoAoFim([Values(1ul, 2ul, 3ul)] ulong semente)
        {
            var j = Mundo.Jogar(semente);
            j.EscreverTudo();
            j.Arremessar("player", "gravador");
            Assert.AreEqual(EstadoDaPeca.Solta, j.Peca(1).Estado);
            Assert.AreEqual(1, j.Sexta.Email.Buracos, "a fumaça fura o e-mail");
            j.PorPecaNoEmail(1);
            j.Cuidar(600);
            Assert.IsTrue(j.Peca(1).Presa);
            Assert.AreEqual(Desfecho.Final, j.Sexta.Desfecho);
            Assert.AreEqual(1, j.Sexta.Final.Id);
        }

        [Test]
        public void NadaEscrito_AFumacaEsperaAPrimeiraPalavra()
        {
            var j = Mundo.Jogar();
            j.Arremessar("player", "gravador");
            Assert.AreEqual(0, j.Sexta.Email.Buracos);
            for (var i = 0; i < "Prezado".Length; i++) j.Tecla();
            j.UmQuadro();
            Assert.AreEqual(1, j.Sexta.Email.Buracos);
        }

        // ---------------------------------------------------------------- a última página

        [Test]
        public void FogoApagadoAntes_APaginaSaiAssimMesmo()
        {
            var j = Mundo.Jogar();
            j.Arremessar("calculadora", "impressora");
            j.Passar(3);
            j.Usar("antivirus", "impressora");
            Assert.IsFalse(j.Aberta("impressora").EmChamas);
            j.PassarAte(() => j.Peca(7).Estado == EstadoDaPeca.Solta, 6);
            Assert.AreEqual(8, Primeiro(j, Aconteceu.PecaSaiu).Hora - Primeiro(j, Aconteceu.Combinou).Hora, 0.02);
        }

        [Test]
        public void NosDadosDeHoje_APaginaNaoQueima()
        {
            var j = Mundo.Jogar();
            j.Arremessar("calculadora", "impressora");
            j.Passar(50);
            Assert.AreEqual(EstadoDaPeca.Solta, j.Peca(7).Estado);
            Assert.AreEqual(0, j.Peca(7).Chamuscada);
        }

        // Queimar continua sendo uma regra dos dados, para quem pedir.
        private static Jogador ComAPaginaQueQueima()
        {
            var dados = Mundo.Calmo();
            dados.Finais.De(7).Peca.QueimaEm = 30;
            return new Jogador(new Sexta(dados, Mundo.Contexto(1, 3, true)));
        }

        [Test]
        public void PaginaEsquecidaNoFogo_Queima_ERefazerTrazOutra()
        {
            var j = ComAPaginaQueQueima();
            j.Arremessar("calculadora", "impressora");
            j.PassarAte(() => Houve(j, Aconteceu.PecaPerdida), 45);
            // São 30 s em cima do fogo; dançando, a janela às vezes sai de baixo dela.
            Assert.That(Primeiro(j, Aconteceu.PecaPerdida).Hora - Primeiro(j, Aconteceu.PecaSaiu).Hora, Is.InRange(29.98, 40));
            Assert.AreEqual(EstadoDaPeca.Nenhuma, j.Peca(7).Estado);
            j.Arremessar("calculadora", "impressora");
            Assert.AreEqual(EstadoDaPeca.Saindo, j.Peca(7).Estado);
        }

        [Test]
        public void PaginaTiradaDoFogo_NaoQueima()
        {
            var j = ComAPaginaQueQueima();
            j.Arremessar("calculadora", "impressora");
            j.PassarAte(() => j.Peca(7).Estado == EstadoDaPeca.Solta);
            j.LevarPeca(7, 520, 850); // embaixo do e-mail, na área livre
            j.Passar(35);
            Assert.AreEqual(EstadoDaPeca.Solta, j.Peca(7).Estado);
        }

        // ---------------------------------------------------------------- chefe

        [Test]
        public void ChefeLevaAPecaDeDentroDoEmail_EOBuracoFica()
        {
            var j = Mundo.Jogar(vistos: 7); // o chefe só leva de quem já tem um final
            j.EscreverTudo();
            j.Arremessar("player", "gravador");
            j.PorPecaNoEmail(1);
            Assert.AreEqual(0, j.Sexta.Email.Buracos);
            j.PassarAte(() => Houve(j, Aconteceu.PecaPerdida), 65);
            Assert.AreEqual(60, Primeiro(j, Aconteceu.PecaPerdida).Hora - Primeiro(j, Aconteceu.Combinou).Hora, 0.02);
            Assert.AreEqual(EstadoDaPeca.Nenhuma, j.Peca(1).Estado);
            Assert.GreaterOrEqual(j.Sexta.Email.Buracos, 1);
            Assert.IsFalse(j.Caos("cursor-do-chefe").Aberto);
            j.Cuidar(600);
            Assert.AreEqual(Desfecho.Empate, j.Sexta.Desfecho, "peça perdida e não refeita");
        }

        [Test]
        public void ClipeNaPecaSolta_Prende_EGuardaAFolga()
        {
            var j = Mundo.Jogar();
            j.Arremessar("player", "gravador");
            j.PassarAte(() => j.Caos("cursor-do-chefe").Andamento > 0.9f);
            j.Resolver(j.Caos("cursor-do-chefe"));
            Assert.IsTrue(j.Peca(1).Presa);
            Assert.That(Primeiro(j, Aconteceu.PecaPresa).Valor, Is.InRange(1f, 6f));
            j.Passar(20);
            Assert.AreEqual(EstadoDaPeca.Solta, j.Peca(1).Estado);
        }

        // ---------------------------------------------------------------- fim sem final

        [Test]
        public void SemPeca_Empata_ELevaPista()
        {
            var j = Mundo.Jogar();
            j.Cuidar(600);
            Assert.AreEqual(Desfecho.Empate, j.Sexta.Desfecho);
            Assert.IsNull(j.Sexta.Final);
            Assert.IsNotNull(j.Sexta.PistaDe);
        }

        [Test]
        public void QuemNaoFazNada_Chega_AoFeriadoCom90_EPerde()
        {
            var j = Mundo.Jogar();
            j.PassarAte(300);
            Assert.AreEqual(90, j.Sexta.Travamento, 0.1f);
            j.Passar(60);
            Assert.AreEqual(Desfecho.Derrota, j.Sexta.Desfecho);
            Assert.IsNull(j.Sexta.PistaDe, "fora a primeira derrota do save, a derrota não dá pista; a da ajuda está desligada no ritmo fixo");
        }

        [Test]
        public void PrimeiraDerrota_DaPista()
        {
            var j = Mundo.Jogar(jaPerdeu: false);
            j.PassarAte(600);
            Assert.AreEqual(Desfecho.Derrota, j.Sexta.Desfecho);
            Assert.IsNotNull(j.Sexta.PistaDe);
            Assert.AreEqual(Aconteceu.Acabou, j.Diario.Last().Tipo);
        }

        // ---------------------------------------------------------------- déjà vu

        [Test]
        public void FinalVisto_ViraReprise_DaPista_EAindaDaParaVirar()
        {
            var j = Mundo.Jogar(vistos: 7);
            j.EscreverTudo();
            j.Arremessar("calculadora", "impressora");
            Assert.IsTrue(Houve(j, Aconteceu.Reprise));
            Assert.IsTrue(j.Sexta.TelaFalhando);
            Assert.AreEqual(EstadoDaPeca.Nenhuma, j.Peca(7).Estado);
            Assert.AreEqual(0, j.Sexta.CaosAbertos, "a reprise não solta caos");
            Assert.AreEqual(1, j.Sexta.PistaDe.Id);
            Assert.AreEqual("player", j.Sexta.IconePiscando);
            j.Passar(1.1);
            Assert.IsFalse(j.Sexta.TelaFalhando);
            j.Arremessar("player", "gravador");
            j.PorPecaNoEmail(1);
            j.Cuidar(600);
            Assert.AreEqual(1, j.Sexta.Final.Id);
            Assert.IsTrue(j.Sexta.TeveReprise);
        }

        [Test]
        public void SoReprise_Empata()
        {
            var j = Mundo.Jogar(vistos: new[] { 1, 7 });
            j.Arremessar("calculadora", "impressora");
            j.Arremessar("player", "gravador");
            Assert.AreEqual(2, j.Diario.Count(a => a.Tipo == Aconteceu.Reprise));
            Assert.IsNull(j.Sexta.PistaDe, "não falta nenhum");
            j.Cuidar(600);
            Assert.AreEqual(Desfecho.Empate, j.Sexta.Desfecho);
        }

        [Test]
        public void SegundaCombinacao_SoAteOMinuto8([Values] bool atrasada)
        {
            var j = Mundo.Jogar();
            j.Arremessar("calculadora", "impressora"); // com peça hoje, a próxima só até as 16h12
            j.Cuidar(atrasada ? 480.5 : 475);
            j.Arremessar("player", "gravador");
            Assert.AreEqual(atrasada, Houve(j, Aconteceu.TardeDemais));
            Assert.AreEqual(atrasada ? EstadoDaPeca.Nenhuma : EstadoDaPeca.Solta, j.Peca(1).Estado);
        }

        [Test]
        public void PistaPrefereQuemAindaNaoTem()
        {
            for (ulong semente = 1; semente <= 10; semente++)
            {
                var contexto = Mundo.Contexto(semente, 3, false);
                contexto.ComPista.Add(7);
                var j = new Jogador(new Sexta(Mundo.Calmo(), contexto));
                j.PassarAte(600);
                Assert.AreEqual(1, j.Sexta.PistaDe.Id);
            }
        }

        // ---------------------------------------------------------------- o dia

        [Test]
        public void TresCaosAbremODia_Diferentes_ENuncaODoChefe()
        {
            var vistos = new HashSet<string>();
            for (ulong semente = 1; semente <= 30; semente++)
            {
                var j = Mundo.Jogar(semente);
                j.Cuidar(310);
                var abriram = j.Diario.Where(a => a.Tipo == Aconteceu.CaosAbriu).ToList();
                Assert.AreEqual(3, abriram.Count);
                Assert.AreEqual(3, abriram.Select(a => a.Caos).Distinct().Count());
                Assert.AreEqual(60, abriram[0].Hora, 0.01);
                Assert.AreEqual(180, abriram[1].Hora, 0.01);
                Assert.AreEqual(300, abriram[2].Hora, 0.01);
                foreach (var a in abriram) vistos.Add(a.Caos);
            }
            CollectionAssert.AreEquivalent(new[] { "sem-ciano", "valsa", "fogo-impressora", "figurinhas", "fogo-gravador" }, vistos);
        }

        [Test]
        public void CaosDoDia_VemPrimeiroDosFinaisQueFaltam()
        {
            for (ulong semente = 1; semente <= 10; semente++)
            {
                var j = Mundo.Jogar(semente, vistos: 7);
                j.Cuidar(310);
                var abriram = j.Diario.Where(a => a.Tipo == Aconteceu.CaosAbriu).Select(a => a.Caos).ToList();
                CollectionAssert.AreEquivalent(new[] { "figurinhas", "fogo-gravador" }, abriram.Take(2));
            }
        }

        [Test]
        public void FeriadoNaoVinga_AAlaSaiEVolta_EOsCaosFicam()
        {
            var j = Mundo.Jogar();
            j.Cuidar(299);
            j.PassarAte(301);
            Assert.IsTrue(j.Sexta.AlaFora);
            Assert.AreEqual(1, j.Sexta.CaosAbertos);
            Assert.AreEqual(13.5, j.Sexta.Relogio, 0.03);
            j.Passar(4);
            Assert.AreEqual(LugarDaPessoa.Fora, j.Sexta.Ala[Pessoa.Toezim].Lugar);
            j.Cuidar(337);
            Assert.IsFalse(j.Sexta.AlaFora);
            Assert.AreEqual(14, 9 + Primeiro(j, Aconteceu.FeriadoNaoVingou).Hora * 9 / 600, 0.01);
            Assert.AreEqual(LugarDaPessoa.NaCamera, j.Sexta.Ala[Pessoa.Toezim].Lugar);
        }

        [Test]
        public void QuemArremessou_NaoVeOFeriado()
        {
            var j = Mundo.Jogar();
            j.Arremessar("clipe", 900, 500);
            Assert.IsTrue(Houve(j, Aconteceu.Errou));
            j.Cuidar(340);
            Assert.IsFalse(Houve(j, Aconteceu.Feriado));
        }

        [Test]
        public void PrimeiraSexta_PiscaIconeEAlvo_AteArremessarOuDarUmMinuto()
        {
            var j = Mundo.Jogar(numero: 1);
            j.Passar(1);
            var dica = j.Sexta.Dica;
            Assert.IsNotNull(dica);
            Assert.AreEqual(dica.Icone, j.Sexta.IconePiscando);
            j.PassarAte(60.1);
            Assert.IsNull(j.Sexta.Dica);

            j = Mundo.Jogar(numero: 1);
            j.Passar(1);
            j.Arremessar(j.Sexta.Dica.Icone, j.Sexta.Dica.Alvo);
            Assert.IsNull(j.Sexta.Dica);
            Assert.IsNull(Mundo.Jogar(numero: 2).Sexta.Dica);
        }

        [Test]
        public void Toezim_InsisteEContaQuemNaoResponde()
        {
            var j = Mundo.Jogar();
            j.PassarAte(80);
            Assert.AreEqual(1, j.Sexta.ToezimIgnorado);
            j.Sexta.ResponderToezim();
            j.PassarAte(155);
            Assert.AreEqual(1, j.Sexta.ToezimIgnorado);
        }

        // ---------------------------------------------------------------- caos

        [Test]
        public void CadaClique_AbreMaisUmAviso_AteOTeto_EOClipeLevaTodos()
        {
            var j = Mundo.Jogar();
            j.Arremessar("calculadora", "impressora");
            var ciano = j.Caos("sem-ciano");
            ciano.Abrir(); // a combinação solta um caos só, o fogo
            Assert.AreEqual(3, ciano.Quantidade);
            for (var i = 0; i < 12; i++)
            {
                var aviso = j.Aberta("aviso-ciano");
                var botao = aviso.Modelo.Botao;
                j.Clicar(aviso.X + botao[0] + 10, aviso.Y + botao[1] + 10);
            }
            Assert.AreEqual(12, ciano.Quantidade);
            Assert.AreEqual(3, j.Diario.Count(a => a.Tipo == Aconteceu.CliqueInutil));
            j.Usar("clipe", "aviso-ciano");
            Assert.IsFalse(ciano.Aberto);
            Assert.IsFalse(j.Sexta.Mesa.Janelas.Any(janela => janela.Id == "aviso-ciano" && janela.Aberta));
        }

        [Test]
        public void Valsa_FazAsJanelasDancarem_ComMenosMovimentoNao([Values] bool semDanca)
        {
            var j = Mundo.Jogar();
            j.Sexta.Mesa.SemDanca = semDanca;
            j.Arremessar("calculadora", "impressora");
            j.Caos("valsa").Abrir();
            j.Passar(3);
            var chat = j.Aberta("chat");
            Assert.AreEqual(!semDanca, Math.Abs(chat.BalancoX) + Math.Abs(chat.BalancoY) > 20);
            j.Usar("mudo", "assistente-ze");
            Assert.IsFalse(j.Caos("valsa").Aberto);
            j.Passar(1);
            Assert.AreEqual(0, chat.BalancoX);
        }

        [Test]
        public void FigurinhasAteOTopo_NaoDeixamEscrever_EOCoolerLimpa()
        {
            var j = Mundo.Jogar();
            j.Arremessar("player", "gravador");
            j.Caos("figurinhas").Abrir(); // a combinação solta um caos só, o fogo, e o chefe
            j.Passar(16);
            Assert.AreEqual(300, j.Caos("figurinhas").Quantidade);
            j.Tecla();
            j.UmQuadro();
            Assert.IsTrue(Houve(j, Aconteceu.NaoEscreveu));
            j.Usar("cooler", "email");
            j.Tecla();
            j.UmQuadro();
            Assert.IsTrue(Houve(j, Aconteceu.Escreveu));
        }

        [Test]
        public void Fogo_PassaACada15s_ENoEmailComeUmaPalavraACada5()
        {
            var j = Mundo.Jogar();
            j.EscreverTudo();
            j.Arremessar("calculadora", "impressora");
            j.Passar(50);
            var fogos = j.Diario.Where(a => a.Tipo == Aconteceu.PegouFogo).ToList();
            CollectionAssert.AreEqual(new[] { "impressora", "gravador", "email", "chat" }, fogos.Select(a => a.Alvo));
            for (var i = 1; i < fogos.Count; i++) Assert.AreEqual(15, fogos[i].Hora - fogos[i - 1].Hora, 0.02);
            var palavras = j.Diario.Where(a => a.Tipo == Aconteceu.PalavraQueimou).ToList();
            Assert.AreEqual(5, palavras[0].Hora - fogos[2].Hora, 0.02);
            Assert.AreEqual(5, palavras[1].Hora - palavras[0].Hora, 0.02);
        }

        [Test]
        public void ResolverTiraDezDaBarra()
        {
            var j = Mundo.Jogar();
            j.PassarAte(120);
            var antes = j.Sexta.Travamento;
            Assert.IsTrue(j.ResolverUm());
            Assert.AreEqual(antes - 10, j.Sexta.Travamento, 0.6f);
            Assert.AreEqual(1, j.Sexta.Resolvidos);
        }

        [Test]
        public void JogoAoVivo_SeguraABarraPor10s_EDemoraAVoltar()
        {
            var j = Mundo.Jogar();
            j.PassarAte(70);
            j.Usar("player", "chat");
            Assert.IsTrue(j.Sexta.Distraida);
            var antes = j.Sexta.Travamento;
            j.Passar(9);
            Assert.AreEqual(antes, j.Sexta.Travamento, 0.001f);
            Assert.IsTrue(j.Sexta.Situacao.TvLigada);
            j.Usar("player", "chat");
            Assert.AreEqual(1, j.Diario.Count(a => a.Tipo == Aconteceu.Distraiu));
            j.Passar(35);
            j.Usar("player", "chat");
            Assert.AreEqual(2, j.Diario.Count(a => a.Tipo == Aconteceu.Distraiu));
        }

        [Test]
        public void ArremessosQueEstragam()
        {
            var j = Mundo.Jogar();
            j.Arremessar("mudo", "chat");
            Assert.IsNotNull(j.Sexta.QuemGrita);
            j.Arremessar("cooler", "impressora");
            Assert.IsTrue(Houve(j, Aconteceu.Errou), "sem fogo, o cooler passa por cima"); // no gravador, ele agora é receita
            j.Arremessar("player", "gravador");
            j.Arremessar("cooler", "gravador");
            Assert.IsTrue(j.Aberta("impressora").EmChamas);
            Assert.IsTrue(j.Aberta("email").EmChamas);
        }

        // ---------------------------------------------------------------- dois assuntos

        [Test]
        public void DuasPecas_NoEmail_VenceAQueEntrouPorUltimo()
        {
            var j = Mundo.Jogar();
            j.EscreverTudo();
            j.Arremessar("player", "gravador");
            j.PorPecaNoEmail(1);
            j.Resolver(j.Caos("cursor-do-chefe"));
            j.Arremessar("calculadora", "impressora");
            j.PassarAte(() => j.Peca(7).Estado == EstadoDaPeca.Solta);
            j.PorPecaNoEmail(7);
            j.Cuidar(600);
            Assert.AreEqual(7, j.Sexta.Final.Id);
        }

        // ---------------------------------------------------------------- pausa e atualização

        [Test]
        public void Pausa_ParaTudo_EDevolveOIcone()
        {
            var j = Mundo.Jogar();
            j.PassarAte(70);
            j.PegarIcone("clipe");
            var (hora, barra) = (j.Sexta.Hora, j.Sexta.Travamento);
            j.Sexta.Pausar();
            j.Tecla();
            for (var i = 0; i < 100; i++) j.UmQuadro();
            Assert.AreEqual(hora, j.Sexta.Hora);
            Assert.AreEqual(barra, j.Sexta.Travamento);
            j.Sexta.Continuar();
            j.Soltar();
            j.Passar(1);
            Assert.AreEqual(EstadoDoIcone.EmCasa, j.Icone("clipe").Estado);
            Assert.AreEqual(0, j.Sexta.Arremessos);
            Assert.IsFalse(Houve(j, Aconteceu.Escreveu), "a tecla da pausa não vira letra");
        }

        private static Jogador ComAtualizacaoAberta(FormaDaAtualizacao forma)
        {
            for (ulong semente = 1; ; semente++)
            {
                var j = Mundo.JogarComAtualizacao(semente);
                j.Arremessar("player", "gravador"); // fogo, figurinhas e chefe correndo
                j.Usar("cooler", "email");
                j.PassarAte(30);
                j.Resolver(j.Caos("cursor-do-chefe"));
                while (!j.Sexta.Acabou && !j.Sexta.Atualizacao.Aberta && j.Sexta.Hora < 170)
                    if (!j.ResolverUm()) j.UmQuadro();
                if (j.Sexta.Atualizacao.Aberta && j.Sexta.Atualizacao.Atual.Forma == forma) return j;
                if (semente > 40) throw new InvalidOperationException("Nenhuma semente serviu.");
            }
        }

        [Test]
        public void Atualizacao_ParaTudo_MenosORelogio_EAMesaRecusa()
        {
            var j = ComAtualizacaoAberta(FormaDaAtualizacao.Espera);
            var s = j.Sexta;
            Assert.AreNotEqual(SistemaAtualizando.Nenhum, s.Situacao.Atualizando);
            var (hora, barra, letras, arremessos) = (s.Hora, s.Travamento, s.Email.Versao, s.Arremessos);
            var casa = j.Icone("clipe");
            j.Apertar(casa.X, casa.Y);
            j.Levar(800, 400, 0.05f);
            j.Tecla();
            j.Soltar();
            j.Passar(5);
            Assert.IsTrue(s.Atualizacao.Aberta);
            Assert.AreEqual(5, s.Hora - hora, 0.2);
            Assert.AreEqual(barra, s.Travamento);
            Assert.AreEqual(letras, s.Email.Versao);
            Assert.AreEqual(arremessos, s.Arremessos);
            Assert.AreEqual(EstadoDoIcone.EmCasa, casa.Estado);
            j.PassarAte(() => !s.Atualizacao.Aberta, 5);
            j.Usar("clipe", 800, 400);
            Assert.AreEqual(Aconteceu.NaoServiu, j.Diario.Last(a => a.Icone == "clipe").Tipo, "depois, a mesa volta a obedecer");
        }

        [Test]
        public void Atualizacao_TeclaViraTentativaDeSenha_ENaoLetra()
        {
            var j = ComAtualizacaoAberta(FormaDaAtualizacao.Senha);
            var letras = j.Sexta.Email.Versao;
            var inicio = j.Sexta.Hora;
            while (j.Sexta.Atualizacao.Aberta)
            {
                j.Tecla();
                j.Passar(0.1);
            }
            Assert.AreEqual(letras, j.Sexta.Email.Versao);
            Assert.Less(j.Sexta.Hora - inicio, 8);
            Assert.IsTrue(j.Diario.Any(a => a.Tipo == Aconteceu.Atualizacao && a.DaAtualizacao.Tipo == TipoDeAcontecimento.Aceitou));
        }

        [Test]
        public void PrimeiraSexta_NaoTemAtualizacao_EASegundaTemUma()
        {
            foreach (var (numero, quantas) in new[] { (1, 0), (2, 1), (3, 2) })
            {
                var j = Mundo.JogarComAtualizacao(4, numero);
                j.Arremessar("clipe", 900, 500);
                j.Cuidar(600);
                Assert.AreEqual(quantas, j.Diario.Count(a => a.Tipo == Aconteceu.Atualizacao && a.DaAtualizacao.Tipo == TipoDeAcontecimento.Abriu), $"sexta {numero}");
            }
        }

        // ---------------------------------------------------------------- Com RH

        [Test]
        public void ComRh_JaTemMemoriaPropria_EUsaOsCaosDoSemRhPorEnquanto()
        {
            var contexto = Mundo.Contexto(1, 3, true);
            contexto.Modo = Modo.ComRh;
            var s = new Sexta(Mundo.Calmo(), contexto);
            Assert.IsNotNull(Jogador.CaosDe(s, "valsa"));
            Assert.IsNull(Jogador.CaosDe(s, "roda-de-conversa"));
            Assert.AreEqual(Modo.ComRh, s.Situacao.Modo);
        }

        // ---------------------------------------------------------------- mesma semente, mesma sexta

        [Test]
        public void MesmosComandos_DaoAMesmaSexta_EmQualquerTaxaDeQuadros([Values(7, 1)] int final, [Values(1ul, 5ul)] ulong semente)
        {
            var original = Robo.Jogando(LeitorDaPartida.Ler(), Mundo.Texto, final, 9, semente, false, 3);
            var esperado = Mundo.Retrato(original.Sexta, original.Diario);
            StringAssert.Contains("Atualizacao", esperado);
            Assert.AreEqual(final, original.Sexta.Final.Id);
            foreach (var quadros in new[] { 30, 60, 144 })
            {
                var sexta = new Sexta(LeitorDaPartida.Ler(), Mundo.Contexto(semente, 3, false));
                var diario = new List<Acontecimento>();
                var proximo = 0;
                while (!sexta.Acabou)
                {
                    var fim = sexta.Agora + 1.0 / quadros;
                    for (; proximo < original.Gestos.Count && original.Gestos[proximo].Tempo <= fim; proximo++) Jogador.Enviar(sexta, original.Gestos[proximo]);
                    sexta.Passar(1f / quadros);
                    diario.AddRange(sexta.Acontecimentos);
                }
                Assert.AreEqual(esperado, Mundo.Retrato(sexta, diario), $"{quadros} quadros por segundo");
            }
        }

        [Test]
        public void OutraSemente_DaOutraSexta()
        {
            var retratos = Enumerable.Range(1, 5).Select(i =>
            {
                var j = Mundo.Jogar((ulong)i);
                j.Cuidar(200);
                return Mundo.Retrato(j.Sexta, j.Diario);
            });
            Assert.Greater(retratos.Distinct().Count(), 1);
        }

        // ---------------------------------------------------------------- câmera da ala

        [Test]
        public void AAlaVeASexta_NoMesmoPasso()
        {
            var j = Mundo.Jogar();
            var ala = j.Sexta.Ala;
            j.EscreverTudo();
            var viuVoar = false;
            j.AoPassar = () =>
            {
                var voa = j.Icone("clipe").Estado == EstadoDoIcone.Voando;
                Assert.AreEqual(voa, j.Sexta.Situacao.IconeNoAr);
                viuVoar |= voa;
            };
            j.Arremessar("clipe", 900, 500);
            j.AoPassar = null;
            Assert.IsTrue(viuVoar);
            j.UmQuadro();
            Assert.AreEqual("tedio", ala[Pessoa.Toezim].Pose, "errou");
            j.Passar(5);
            j.Arremessar("mudo", "chat");
            Assert.AreEqual("susto", ala[Pessoa.Minino].Pose, "acertou");
            j.Passar(5);

            Assert.AreEqual(LugarDaPessoa.Fora, ala[Pessoa.SeuGeraldao].Lugar);
            j.Arremessar("player", "gravador");
            Assert.IsTrue(j.Sexta.Situacao.ChefePuxando);
            j.Passar(2);
            Assert.AreEqual(LugarDaPessoa.NaCamera, ala[Pessoa.SeuGeraldao].Lugar);
            Assert.AreEqual(FogoDaAla.Longe, j.Sexta.Situacao.Fogo);
            j.PassarAte(() => j.Aberta("email").EmChamas);
            Assert.AreEqual(FogoDaAla.NaVizinha, j.Sexta.Situacao.Fogo);
            j.PassarAte(() => j.Aberta("camera").EmChamas);
            Assert.AreEqual(FogoDaAla.NaCamera, j.Sexta.Situacao.Fogo);
        }

        [Test]
        public void AAlaReconheceAReprise_EAJanelaDaCameraSegueAMao()
        {
            var j = Mundo.Jogar(vistos: 7);
            j.Arremessar("calculadora", "impressora");
            j.Passar(1.4);
            Assert.AreEqual("concorda", j.Sexta.Ala[Pessoa.SeuTiao].Pose);
            var antes = j.Sexta.Situacao.Janela;
            var titulo = j.Aberta("camera").Area;
            j.Apertar(titulo.X + 200, titulo.Y + 30);
            j.Levar(titulo.X + 300, titulo.Y + 50, 0.2f);
            j.Soltar();
            Assert.AreEqual(100, j.Sexta.Situacao.Janela.X - antes.X, 0.5f);
            Assert.AreEqual(20, j.Sexta.Situacao.Janela.Y - antes.Y, 0.5f);
        }
    }
}
