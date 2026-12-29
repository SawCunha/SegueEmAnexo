using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace SegueEmAnexo.Testes
{
    /// <summary>Os finais 3, 4 e 6, jogados só com ponteiro e teclas, no jogo com todos os finais.</summary>
    public class FinaisDaE03Testes
    {
        private static readonly int[] Todos = { 1, 3, 4, 6, 7 };

        private static Jogador Jogar(ulong semente = 1, params int[] vistos) =>
            new Jogador(new Sexta(Mundo.SemAtualizacao(Mundo.RitmoFixo(LeitorDaPartida.Ler())), Mundo.Contexto(semente, 3, true, vistos)));

        private static void Combinar(Jogador j, int final)
        {
            var receita = j.Peca(final).Final.Combinacao[0];
            j.Arremessar(receita.Icone, receita.Alvo);
        }

        // A combinação solta um caos só, e o chefe: quem testa os outros os abre à mão.
        private static void AbrirOsCaos(Jogador j, int final)
        {
            foreach (var caos in j.Sexta.TodosOsCaos)
                if (caos.Final.Id == final) caos.Abrir();
        }

        private static int Quantos(Jogador j, Aconteceu tipo) => j.Diario.Count(a => a.Tipo == tipo);
        private static Acontecimento Primeiro(Jogador j, Aconteceu tipo) => j.Diario.First(a => a.Tipo == tipo);
        private static List<string> Abertos(Jogador j) => j.Sexta.TodosOsCaos.Where(c => c.Aberto).Select(c => c.Id).ToList();

        private static Jogador ComCaos(string id)
        {
            var j = Jogar();
            j.EscreverTudo();
            j.Caos(id).Abrir();
            return j;
        }

        // ---------------------------------------------------------------- finais

        [TestCase(3, "santinhos")]
        [TestCase(4, "propagandas")]
        [TestCase(6, "cursor-na-lixeira,folgas")]
        public void Final_DoComecoAoFim(int final, string caos)
        {
            for (ulong semente = 1; semente <= 3; semente++)
            {
                var j = Jogar(semente);
                j.EscreverTudo();
                Combinar(j, final);
                Assert.AreEqual(EstadoDaPeca.Solta, j.Peca(final).Estado, "sai na hora");
                Assert.AreEqual(1, j.Sexta.Email.Buracos, "abre o próprio buraco");
                CollectionAssert.AreEquivalent(caos.Split(','), Abertos(j));
                j.PorPecaNoEmail(final);
                Assert.AreEqual(EstadoDaPeca.NoEmail, j.Peca(final).Estado);
                j.Cuidar(600);
                Assert.AreEqual(Desfecho.Final, j.Sexta.Desfecho);
                Assert.AreEqual(final, j.Sexta.Final.Id);
            }
        }

        [Test]
        public void Final3_AEnterGrudaAs17h58_SoComOAudioNoEmail()
        {
            var j = Jogar();
            j.EscreverTudo();
            Combinar(j, 3);
            j.PorPecaNoEmail(3);
            j.Cuidar(600);
            var hora = Primeiro(j, Aconteceu.Consequencia);
            Assert.AreEqual(1, Quantos(j, Aconteceu.Consequencia));
            Assert.AreEqual(3, hora.Valor);
            Assert.AreEqual(17 + 58 / 60.0, 9 + hora.Hora * 9 / 600, 0.002);

            j = Jogar();
            Combinar(j, 3);
            j.Cuidar(600);
            Assert.AreEqual(0, Quantos(j, Aconteceu.Consequencia), "o áudio não estava no e-mail");
        }

        [Test]
        public void Combinacao_SemPecaHoje_ValeDepoisDas16h12_MasNaoNoFimDaTarde([Values(3, 4, 6)] int final, [Values] bool atrasada)
        {
            var j = Jogar();
            j.Cuidar(atrasada ? 550.5 : 520);
            Combinar(j, final);
            Assert.AreEqual(atrasada ? 1 : 0, Quantos(j, Aconteceu.TardeDemais));
            Assert.AreEqual(atrasada ? EstadoDaPeca.Nenhuma : EstadoDaPeca.Solta, j.Peca(final).Estado);
        }

        [Test]
        public void FinalVisto_ViraReprise_EDaPista([Values(3, 4, 6)] int final)
        {
            var j = Jogar(1, final);
            j.EscreverTudo();
            Combinar(j, final);
            Assert.AreEqual(1, Quantos(j, Aconteceu.Reprise));
            Assert.AreEqual(0, j.Sexta.CaosAbertos);
            Assert.AreEqual(0, j.Sexta.Email.Buracos);
            Assert.AreEqual(EstadoDaPeca.Nenhuma, j.Peca(final).Estado);
            Assert.AreNotEqual(final, j.Sexta.PistaDe.Id);
            var outro = j.Sexta.PistaDe.Id;
            Combinar(j, outro);
            Assert.AreNotEqual(EstadoDaPeca.Nenhuma, j.Peca(outro).Estado, "ainda dá para virar o jogo");
        }

        [TestCase(3, "sache")]
        [TestCase(4, "carimbo")]
        [TestCase(6, "previsao")]
        public void QuandoSoFaltaEle_APistaEhDele(int final, string icone)
        {
            var j = Jogar(1, Todos.Where(f => f != final).ToArray());
            j.Cuidar(600);
            Assert.AreEqual(Desfecho.Empate, j.Sexta.Desfecho);
            Assert.AreEqual(final, j.Sexta.PistaDe.Id);
            Assert.AreEqual(icone, j.Sexta.IconePiscando);
            Assert.IsTrue(j.Sexta.Dados.Finais.TextosDe(final).Tem("pista"));
        }

        [Test]
        public void PrimeiraSexta_PodeDarADicaDeUmDeles()
        {
            var j = new Jogador(new Sexta(Mundo.SemAtualizacao(Mundo.RitmoFixo(LeitorDaPartida.Ler())), Mundo.Contexto(1, 1, false, 1, 3, 4, 7)));
            j.Passar(1);
            Assert.AreEqual("relogio", j.Sexta.Dica.Alvo);
            Assert.AreEqual("previsao", j.Sexta.IconePiscando);
        }

        [Test]
        public void SorteioDoDia_ContaComTodos_MenosOsQueSoVemComACombinacao()
        {
            var vistos = new HashSet<string>();
            for (ulong semente = 1; semente <= 80; semente++)
            {
                var j = Jogar(semente);
                j.Cuidar(301);
                foreach (var a in j.Diario.Where(a => a.Tipo == Aconteceu.CaosAbriu)) vistos.Add(a.Caos);
            }
            CollectionAssert.AreEquivalent(new[] { "figurinhas", "fogo-gravador", "santinhos", "audio-alto", "propagandas", "tarifa", "navios", "folgas", "crachas", "sem-ciano", "valsa", "fogo-impressora" }, vistos);
        }

        // ---------------------------------------------------------------- final 3

        [Test]
        public void Santinhos_CobremOEmail_EOCoolerLimpa()
        {
            var j = ComCaos("santinhos");
            j.Arremessar("antivirus", "email"); // abre lugar para escrever
            j.Passar(20);
            Assert.AreEqual(40, j.Caos("santinhos").Quantidade);
            j.Tecla();
            j.UmQuadro();
            Assert.AreEqual(1, Quantos(j, Aconteceu.NaoEscreveu));
            j.Resolver(j.Caos("santinhos"));
            var letras = Quantos(j, Aconteceu.Escreveu);
            j.Tecla();
            j.UmQuadro();
            Assert.AreEqual(letras + 1, Quantos(j, Aconteceu.Escreveu));
        }

        [Test]
        public void Briga_OChatCresceEEmpurra_EOCafeAcalma()
        {
            var j = ComCaos("briga-da-ala");
            var camera = j.Aberta("camera").Area.Y;
            var antes = (Chat: j.Aberta("chat").Area, Email: j.Aberta("email").Area, Doca: j.Aberta("impressora").Area);
            j.Passar(46);
            var chat = j.Aberta("chat").Area;
            Assert.AreEqual(1, j.Caos("briga-da-ala").Andamento);
            Assert.Greater(chat.Largura, antes.Chat.Largura + 350);
            Assert.Greater(chat.Altura, antes.Chat.Altura + 350);
            var email = j.Aberta("email").Area;
            Assert.AreEqual(252, email.X, 0.01f, "empurrado até a faixa dos ícones, e não mais");
            Assert.AreEqual(chat.Y + chat.Altura, j.Aberta("camera").Area.Y, 3f, "a câmera desce, encostada nele");
            Assert.AreEqual(antes.Doca.X, j.Aberta("impressora").Area.X, "a doca não sai do lugar");
            j.Usar("cafe", "chat");
            Assert.IsFalse(j.Caos("briga-da-ala").Aberto);
            j.Passar(2);
            Assert.AreEqual((antes.Chat.X, antes.Chat.Largura, antes.Chat.Altura), (j.Aberta("chat").Area.X, j.Aberta("chat").Area.Largura, j.Aberta("chat").Area.Altura));
            Assert.AreEqual(antes.Email.X, j.Aberta("email").Area.X);
            Assert.AreEqual(camera, j.Aberta("camera").Area.Y);
        }

        [Test]
        public void AudioAlto_AbafaOsAvisosDaBarra_EOMudoCala([Values] bool ignora)
        {
            var j = ComCaos("audio-alto");
            Assert.IsTrue(j.Aberta("player-do-audio").Aberta);
            j.UmQuadro();
            Assert.IsTrue(j.Sexta.AvisosAbafados);
            if (!ignora) j.Usar("mudo", "player-do-audio");
            j.PassarAte(() => j.Sexta.Travamento > 61, 300);
            Assert.AreEqual(ignora, j.Sexta.AvisosAbafados);
            Assert.AreEqual(ignora ? 0 : 1, Quantos(j, Aconteceu.TravamentoSubiu));
        }

        // ---------------------------------------------------------------- final 4

        [Test]
        public void Propagandas_OXAbreOutra_ECadaUmaAbreMaisUma_AteOTeto()
        {
            var j = ComCaos("propagandas");
            var caos = j.Caos("propagandas");
            Assert.AreEqual(3, caos.Quantidade);
            var janela = j.Aberta("propaganda");
            j.Clicar(janela.X + janela.Modelo.Botao[0] + 5, janela.Y + janela.Modelo.Botao[1] + 5);
            Assert.AreEqual(4, caos.Quantidade);
            j.Passar(10);
            Assert.AreEqual(8, caos.Quantidade, "cada uma abre mais uma");
            j.Passar(10);
            Assert.AreEqual(11, caos.Quantidade, "com o do estreito, são doze");
            j.Usar("clipe", "propaganda");
            Assert.IsFalse(caos.Aberto);
            Assert.AreEqual(0, j.Sexta.Mesa.Janelas.Count(x => x.Id == "propaganda" && x.Aberta));
        }

        [Test]
        public void Tarifa_CresceAteTamparATela_EACalculadoraDerruba()
        {
            var j = ComCaos("tarifa");
            j.Arremessar("antivirus", "email");
            j.Passar(10);
            var no10 = j.Aberta("boleto").Area.Largura;
            j.Tecla();
            j.UmQuadro();
            Assert.AreEqual(0, Quantos(j, Aconteceu.NaoEscreveu), "ainda dá para ver o texto");
            j.Passar(36);
            var area = j.Aberta("boleto").Area;
            Assert.Greater(area.Largura, no10);
            Assert.AreEqual((330f, 36f, 1590f, 944f), (Arredondar(area.X), Arredondar(area.Y), Arredondar(area.Largura), Arredondar(area.Altura)));
            j.Tecla();
            j.UmQuadro();
            Assert.AreEqual(1, Quantos(j, Aconteceu.NaoEscreveu));
            j.Usar("calculadora", "boleto");
            Assert.IsFalse(j.Caos("tarifa").Aberto);
            Assert.IsFalse(j.Sexta.Mesa.Janela("boleto").Aberta);
            j.Caos("tarifa").Abrir();
            Assert.AreEqual(j.Aberta("boleto").Modelo.Largura, j.Aberta("boleto").Area.Largura, "volta pequeno");
        }

        private static float Arredondar(float x) => (float)Math.Round(x, 1);

        [Test]
        public void Navios_LevamOEmailParaForaDaTela_EAMareTrazDeVolta()
        {
            var j = ComCaos("navios");
            var antes = j.Aberta("email").Area.X;
            j.Passar(20);
            Assert.AreEqual(antes + 700, j.Aberta("email").Area.X, 2f);
            j.Passar(28); // o e-mail nasce em 264: leva 47 s para sair
            var email = j.Aberta("email").Area;
            Assert.GreaterOrEqual(email.X, 1920);
            Assert.AreEqual(1, j.Caos("navios").Andamento, 0.001f);
            Assert.AreEqual(894, j.Aberta("estreito").Area.X, "de onde eles saem, nada sai");
            j.Usar("previsao", "estreito");
            Assert.IsFalse(j.Caos("navios").Aberto);
            j.Passar(2);
            Assert.AreEqual(antes, j.Aberta("email").Area.X);
        }

        [Test]
        public void Navios_NaoLevamAJanelaQueEstaNaMao()
        {
            var j = ComCaos("navios");
            j.Passar(5);
            var chat = j.Aberta("chat").Area;
            j.Apertar(chat.X + 40, chat.Y + 30);
            var segura = j.Aberta("chat").Area.X;
            Assert.AreEqual(chat.X, segura, 1f, "pegar não dá salto");
            j.Passar(5);
            Assert.AreEqual(segura, j.Aberta("chat").Area.X, 0.01f);
            j.Soltar();
            j.Passar(1);
            Assert.Greater(j.Aberta("chat").Area.X, segura + 25);
        }

        // ---------------------------------------------------------------- final 6

        [Test]
        public void Folgas_DeixamAAlaOffline_EOCarimboAprovaTodas()
        {
            var j = ComCaos("folgas");
            var caos = j.Caos("folgas");
            Assert.AreEqual(2, caos.Quantidade);
            j.Passar(6.1);
            Assert.AreEqual(4, caos.Quantidade);
            Assert.IsFalse(j.Sexta.AlaOffline);
            j.Passar(12);
            Assert.AreEqual(10, caos.Quantidade);
            Assert.IsTrue(j.Sexta.AlaOffline);
            j.Usar("player", "chat");
            Assert.AreEqual(0, Quantos(j, Aconteceu.Distraiu), "ninguém para ver o jogo");
            var perguntas = Quantos(j, Aconteceu.ToezimPerguntou);
            j.PassarAte(90);
            Assert.AreEqual(perguntas, Quantos(j, Aconteceu.ToezimPerguntou), "nem o Tõezim");
            j.Usar("carimbo", "folga");
            Assert.AreEqual(0, caos.Quantidade);
            j.UmQuadro();
            Assert.IsFalse(j.Sexta.AlaOffline);
            j.Usar("player", "chat");
            Assert.AreEqual(1, Quantos(j, Aconteceu.Distraiu));
        }

        [Test]
        public void Crachas_EscondemOCerto_EOCoolerAcha()
        {
            var j = Jogar();
            j.EscreverTudo();
            Combinar(j, 6);
            AbrirOsCaos(j, 6);
            j.Passar(20.1);
            Assert.IsTrue(j.Peca(6).Enterrada);
            j.PorPecaNoEmail(6);
            Assert.AreEqual(EstadoDaPeca.Solta, j.Peca(6).Estado, "não dá para achar o certo");
            j.Tecla();
            j.UmQuadro();
            Assert.AreEqual(0, Quantos(j, Aconteceu.NaoEscreveu), "eles caem na mesa, não no texto");
            j.Resolver(j.Caos("crachas"));
            Assert.IsFalse(j.Peca(6).Enterrada);
            j.Arremessar("antivirus", "email");
            j.PorPecaNoEmail(6);
            Assert.AreEqual(EstadoDaPeca.NoEmail, j.Peca(6).Estado);
        }

        [Test]
        public void ChefeEsvaziaALixeira_ERefazerTrazOutroCracha()
        {
            var j = Jogar(1, 1); // o chefe só leva de quem já tem um final
            j.EscreverTudo();
            Combinar(j, 6);
            j.PorPecaNoEmail(6);
            j.PassarAte(() => Quantos(j, Aconteceu.PecaPerdida) == 1, 65);
            Assert.AreEqual(60, Primeiro(j, Aconteceu.PecaPerdida).Hora - Primeiro(j, Aconteceu.Combinou).Hora, 0.02);
            Assert.AreEqual(EstadoDaPeca.Nenhuma, j.Peca(6).Estado);
            Assert.IsFalse(j.Caos("cursor-na-lixeira").Aberto);
            j.Passar(12);
            Assert.IsFalse(j.Caos("cursor-na-lixeira").Aberto, "sem crachá, ele não volta");
            Combinar(j, 6);
            Assert.AreEqual(EstadoDaPeca.Solta, j.Peca(6).Estado);
            Assert.IsTrue(j.Caos("cursor-na-lixeira").Aberto);
        }

        [Test]
        public void Cookie_AfastaOChefePor10s_EDepoisPeloDobro()
        {
            var j = Jogar();
            Combinar(j, 6);
            AbrirOsCaos(j, 6);
            j.Resolver(j.Caos("crachas"));
            j.Resolver(j.Caos("folgas"));
            j.Passar(20);
            var chefe = j.Caos("cursor-na-lixeira");
            var (barra, resolvidos) = (j.Sexta.Travamento, j.Sexta.Resolvidos);
            j.Resolver(chefe);
            Assert.IsFalse(chefe.Aberto);
            Assert.IsFalse(j.Peca(6).Presa);
            Assert.Less(j.Sexta.Travamento, Math.Max(0.5f, barra - 5));
            Assert.AreEqual(resolvidos + 1, j.Sexta.Resolvidos);
            j.Passar(9.9);
            Assert.IsFalse(chefe.Aberto);
            j.Passar(0.2);
            Assert.IsTrue(chefe.Aberto);
            Assert.Less(chefe.Andamento, 0.01f, "o puxão recomeça");
            j.Resolver(chefe);
            Assert.AreEqual(resolvidos + 2, j.Sexta.Resolvidos);
            j.Passar(19.9);
            Assert.IsFalse(chefe.Aberto, "da segunda vez, o dobro");
            j.Passar(0.2);
            Assert.IsTrue(chefe.Aberto);
            Assert.AreEqual(0, Quantos(j, Aconteceu.PecaPresa));
        }

        // ---------------------------------------------------------------- ícones

        [Test]
        public void Sache_ColaUmaPalavraQueimada()
        {
            var j = Jogar();
            j.EscreverTudo();
            j.Usar("sache", "email");
            Assert.AreEqual(0, Quantos(j, Aconteceu.Colou), "não há palavra solta");
            j.Arremessar("antivirus", "email");
            Assert.AreEqual(4, j.Sexta.Email.Buracos);
            j.Usar("sache", "email");
            Assert.AreEqual(3, j.Sexta.Email.Buracos);
            Assert.IsTrue(j.Sexta.Email[(int)Primeiro(j, Aconteceu.Colou).Valor].Viva);
            Assert.AreEqual(0, j.Sexta.Resolvidos);
        }

        [Test]
        public void CookieNoTeclado_OFareloDigitaSozinho_EParaSeNaoCouber()
        {
            var j = Jogar();
            j.Arremessar("cookie", "teclado");
            Assert.IsTrue(j.Sexta.Esfarelado);
            j.Passar(4);
            Assert.AreEqual(24, Quantos(j, Aconteceu.Escreveu));
            Assert.IsFalse(j.Sexta.Esfarelado);
            j.EscreverTudo();
            j.Arremessar("cookie", "teclado");
            j.Passar(1);
            Assert.AreEqual(1, Quantos(j, Aconteceu.NaoEscreveu));
            Assert.IsFalse(j.Sexta.Esfarelado);
        }

        [Test]
        public void AlvosNovos_NaoSeArrastam_ENaoPegamFogo([Values("teclado", "estreito")] string id)
        {
            var j = Jogar();
            var antes = j.Aberta(id).Area;
            j.Apertar(antes.CentroX, antes.Y + 5);
            j.Levar(900, 500, 0.2f);
            j.Soltar();
            Assert.AreEqual(antes.X, j.Aberta(id).Area.X);
            Assert.IsFalse(j.Sexta.Dados.Numeros.Janelas.Any(x => x.Vizinhas.Contains(id)));
        }

        /// <summary>A valsa e as janelas arrastadas são da mesa; aqui, só os caos destes finais, todos ignorados até o fim deles.</summary>
        [Test]
        public void NenhumCaosNovo_PoeJanelaNaFaixaDosIcones_NemAtrasDoMenu()
        {
            var j = Jogar();
            foreach (var caos in j.Sexta.TodosOsCaos)
                if (caos.Final.Id == 3 || caos.Final.Id == 4 || caos.Final.Id == 6 && caos.Id != "cursor-na-lixeira") caos.Abrir();
            j.AoPassar = () =>
            {
                foreach (var janela in j.Sexta.Mesa.Janelas)
                {
                    if (!janela.NaTela) continue;
                    Assert.GreaterOrEqual(janela.Area.X, 251.9f, janela.Id);
                    Assert.GreaterOrEqual(janela.Area.Y, 35.9f, janela.Id);
                }
            };
            j.Passar(40);
            Assert.Greater(j.Caos("tarifa").Andamento, 0.8f);
        }

        [Test]
        public void IconesEAlvos_NaoFicamUmEmCimaDoOutro()
        {
            var n = LeitorDaPartida.Ler().Numeros;
            foreach (var a in n.Icones)
            {
                Assert.IsTrue(a.NaMesa, a.Id);
                foreach (var b in n.Icones.Where(b => b != a))
                    Assert.Greater(Math.Abs(a.Casa[0] - b.Casa[0]) + Math.Abs(a.Casa[1] - b.Casa[1]), n.Mao.RaioDePegar * 2, $"{a.Id} e {b.Id}");
                foreach (var janela in n.Janelas.Where(x => x.Aberta && !x.Minimizada)) // o terminal abre por cima deles
                    Assert.IsFalse(new Area(janela.X, janela.Y, janela.Largura, janela.Altura).Contem(a.Casa[0], a.Casa[1]), $"{a.Id} e {janela.Id}");
            }
            foreach (var a in n.Janelas.Where(x => x.Fixa))
                foreach (var b in n.Janelas.Where(x => x.Fixa && x != a))
                    Assert.IsFalse(new Area(a.X, a.Y, a.Largura, a.Altura).Toca(new Area(b.X, b.Y, b.Largura, b.Altura)), $"{a.Id} e {b.Id}");
        }

        // ---------------------------------------------------------------- mesma semente, custo e dados

        [Test]
        public void MesmosComandos_DaoAMesmaSexta_EmQualquerTaxaDeQuadros([Values(3, 4, 6)] int final, [Values(1ul, 5ul)] ulong semente)
        {
            var original = Robo.Jogando(LeitorDaPartida.Ler(), Mundo.Texto, final, 6, semente, false, 3);
            var esperado = Mundo.Retrato(original.Sexta, original.Diario);
            StringAssert.Contains("Atualizacao", esperado);
            Assert.AreEqual(final, original.Sexta.Final?.Id);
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

        /// <summary>Os caos dos três finais, todos abertos; o farelo digita, e um ícone voa a cada 2 s.</summary>
        [Test]
        public void Passar_ComOsCaosNovosAbertos_NaoCriaMemoriaPorQuadro()
        {
            var j = Jogar();
            j.EscreverTudo();
            foreach (var final in new[] { 3, 4, 6 }) Combinar(j, final);
            foreach (var final in new[] { 3, 4, 6 }) AbrirOsCaos(j, final);
            j.UmQuadro(); // a contagem é do passo
            Assert.AreEqual(9, j.Sexta.CaosAbertos);
            j.Arremessar("antivirus", "email");
            j.Arremessar("cookie", "teclado");
            var s = j.Sexta;
            Quadros(s, 130);
            Assert.That(() => new int[8], Is.AllocatingGCMemory(), "a medida funciona");
            Assert.That(() => Quadros(s, 600), Is.Not.AllocatingGCMemory());
            Assert.AreEqual(9, s.CaosAbertos);
            Assert.IsFalse(s.Acabou);
            // E a volta do empurrão e do chefe, com eles fechados.
            j.Resolver(j.Caos("navios"));
            j.Resolver(j.Caos("briga-da-ala"));
            j.Resolver(j.Caos("cursor-na-lixeira"));
            Assert.That(() => Quadros(s, 60), Is.Not.AllocatingGCMemory());
        }

        private static void Quadros(Sexta s, int quantos)
        {
            for (var i = 0; i < quantos; i++)
            {
                var t = i % 120;
                s.Ponteiro(84 + (t < 10 ? t * 60 : 0), 210, t > 0 && t < 10);
                s.Tecla();
                s.Passar(1f / 60);
            }
        }

        [TestCase("03-audio", "\"familia\": \"cresce\"", "\"familia\": \"engorda\"", "a família \"engorda\" não existe")]
        [TestCase("03-audio", "\"efeito\": \"empurra\"", "\"efeito\": \"abraca\"", "o efeito \"abraca\" não existe")]
        [TestCase("03-audio", "\"efeito\": \"barulho\"", "\"efeito\": \"silencio\"", "o efeito \"silencio\" não existe")]
        [TestCase("03-audio", "[870, 36, 1030, 944]", "[870, 36]", "\"espaco\" pede")]
        [TestCase("03-audio", "\"consequencia\": 17.9667", "\"consequencia\": 1758", "a hora da consequência")]
        [TestCase("03-audio", "\"alvo\": \"teclado\"", "\"alvo\": \"tecrado\"", "o alvo \"tecrado\" não existe")]
        [TestCase("04-estreito", "\"porSegundo\": 35", "\"porSegundo\": 0", "falta \"porSegundo\"")]
        [TestCase("04-estreito", "\"efeito\": \"tampa\",", "", "falta \"efeito\"")]
        [TestCase("04-estreito", "\"teto\": 11", "\"teto\": 12", "o teto passa das cópias")]
        [TestCase("06-vida-dupla", "\"segundos\": 6,", "", "confira \"comeca\"")]
        [TestCase("06-vida-dupla", "\"saiDe\": \"relogio\"", "\"saiDe\": \"despertador\"", "a janela \"despertador\" não existe")]
        [TestCase("06-vida-dupla", "\"efeito\": \"esconde-peca\"", "\"efeito\": \"esconde\"", "o efeito \"esconde\" não existe")]
        [TestCase("06-vida-dupla", "\"volta\": 10", "\"voltaa\": 10", "voltaa")]
        [TestCase("06-vida-dupla", "\"abreODia\": false", "\"abreODia\": true", "mexe na peça")]
        public void DadoErrado_EhAcusado(string pasta, string certo, string errado, string recado)
        {
            var final = Ler($"Finais/{pasta}/final");
            StringAssert.Contains(certo, final);
            var ruim = new PastaDeFinal(pasta, final.Replace(certo, errado), Ler($"Finais/{pasta}/textos.pt-BR"));
            var erro = Assert.Throws<FormatException>(() => CatalogoDeFinais.Ler(Numeros.Ler(Ler("Dados/numeros")), new[] { ruim }));
            StringAssert.Contains(pasta, erro.Message);
            StringAssert.Contains(recado, erro.Message);
        }

        [TestCase("\"voltaDoEmpurrao\": 900", "\"voltaDoEmpurrao\": 0")]
        [TestCase("\"quantas\": 24, \"porSegundo\": 8", "\"quantas\": 24")]
        [TestCase("\"em\": \"email\", \"efeito\": \"cola\"", "\"em\": \"email\", \"efeito\": \"digita\"")]
        public void NumeroErrado_EhErroAoAbrir(string certo, string errado)
        {
            var texto = Ler("Dados/numeros");
            StringAssert.Contains(certo, texto);
            Assert.Throws<FormatException>(() => Numeros.Ler(texto.Replace(certo, errado)));
        }

        [Test]
        public void TodoIconeETodoAlvo_TemNome()
        {
            var textos = TabelaDeTextos.Ler(Ler("Dados/textos.pt-BR"));
            var n = Numeros.Ler(Ler("Dados/numeros"));
            foreach (var icone in n.Icones) Assert.IsTrue(textos.Tem("mesa.icone." + icone.Id), icone.Id);
            foreach (var id in n.Janelas.Where(j => !j.Enfeite).Select(j => j.Id).Concat(n.Lugares.Select(l => l.Id))) Assert.IsTrue(textos.Tem("mesa.alvo." + id), id);
        }

        private static string Ler(string caminho) => Resources.Load<TextAsset>(caminho).text;

        /// <summary>Com que frequência o robô vence, no jogo todo. Demora minutos: só roda se pedirem.</summary>
        [Test, Explicit]
        public void Robo_TabelaDosCinco([Values(3, 6, 4, 7, 1)] int final, [Values(5, 8, 10, 12, 14)] int aCada)
        {
            const int sextas = 200;
            var placar = Robo.Jogar(LeitorDaPartida.Ler(), Mundo.Texto, final, aCada, sextas, 1);
            TestContext.WriteLine($"vence {placar.Vitorias * 100f / sextas:0.0}%, empata {placar.Empates * 100f / sextas:0.0}%, perde {placar.Derrotas * 100f / sextas:0.0}%, pico médio {placar.Pico:0.0}");
        }

        /// <summary>Os finais 7 e 1 como eram antes dos outros, para comparar com a tabela acima.</summary>
        [Test, Explicit]
        public void Robo_TabelaDosDois([Values(7, 1)] int final, [Values(5, 8, 10, 12, 14)] int aCada)
        {
            const int sextas = 200;
            var placar = Robo.Jogar(Mundo.DoisFinais(), Mundo.Texto, final, aCada, sextas, 1);
            TestContext.WriteLine($"vence {placar.Vitorias * 100f / sextas:0.0}%, empata {placar.Empates * 100f / sextas:0.0}%, perde {placar.Derrotas * 100f / sextas:0.0}%, pico médio {placar.Pico:0.0}");
        }

        // ---------------------------------------------------------------- save

        [TestCase(3, "audio")]
        [TestCase(4, "estreito")]
        [TestCase(6, "vida-dupla")]
        public void Vitoria_GuardaAMolduraEAConquista_EDepoisViraReprise(int final, string conquista)
        {
            var pasta = Path.Combine(Path.GetTempPath(), "segue-em-anexo-testes-" + Guid.NewGuid().ToString("N"));
            try
            {
                var conquistas = CatalogoDeConquistas.Ler(Ler("Dados/conquistas"));
                var save = Progresso.Abrir(new RepositorioDeSaves(pasta), new FilaDeGravacao(), conquistas, 1, () => new DateTime(2026, 12, 28, 21, 0, 0, DateTimeKind.Utc));
                var dados = Mundo.SemAtualizacao(Mundo.RitmoFixo(LeitorDaPartida.Ler()));
                var textos = TabelaDeTextos.Ler(Ler("Dados/textos.pt-BR"));
                var novas = new List<string>();

                var partida = new SextaNoSave(save, dados, textos, Modo.SemRh, 1);
                var j = new Jogador(partida.Sexta) { AoPassar = () => novas.AddRange(partida.Conferir()) };
                j.EscreverTudo();
                Combinar(j, final);
                j.PorPecaNoEmail(final);
                j.Cuidar(600);
                CollectionAssert.IsSubsetOf(new[] { "primeiro-final", conquista }, novas);
                Assert.IsNull(partida.Gravacao.Result);
                Assert.IsTrue(save.JaViu(final, Modo.SemRh));

                partida = new SextaNoSave(save, dados, textos, Modo.SemRh, 2);
                j = new Jogador(partida.Sexta) { AoPassar = () => novas.AddRange(partida.Conferir()) };
                Combinar(j, final);
                Assert.IsTrue(j.Sexta.TeveReprise);
                CollectionAssert.Contains(novas, "deja-vu");
                Assert.IsNull(partida.Gravacao.Result);
            }
            finally
            {
                if (Directory.Exists(pasta)) Directory.Delete(pasta, true);
            }
        }
    }
}
