using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace SegueEmAnexo.Testes
{
    /// <summary>O gesto, a mesa e o e-mail, cada um sozinho; e o custo de tudo junto.</summary>
    public class PartesTestes
    {
        private static readonly NumerosDaMao DaMao = new NumerosDaMao { Limiar = 900, Claro = 1440, Calmo = 450, Confirma = 0.05f, Acalma = 0.25f, Firmeza = 0.03f, Janela = 0.08f, Minimo = 0.02f };

        // ---------------------------------------------------------------- mão

        [TestCase(890f, false)]
        [TestCase(910f, true)]
        public void Mao_ComparaAVelocidadeComOLimiar(float rapidez, bool arremessa)
        {
            var mao = new Mao(DaMao);
            mao.Pegar(0, 0, 0);
            for (var i = 1; i <= 30; i++) mao.Mover(i / 60.0, rapidez * i / 60f, 0);
            Assert.AreEqual(rapidez, mao.Avaliar().Rapidez, 1f);
            Assert.AreEqual(arremessa, mao.Avaliar().Arremessa);
        }

        [Test]
        public void Mao_CorrerPararESoltar_NaoArremessa()
        {
            var mao = new Mao(DaMao);
            mao.Pegar(0, 0, 0);
            for (var i = 1; i <= 10; i++) mao.Mover(i / 60.0, 50f * i, 0);
            Assert.IsTrue(mao.Avaliar().Arremessa);
            mao.Mover(0.6, 500, 0); // nenhuma amostra enquanto esteve parada
            Assert.IsFalse(mao.Avaliar().Arremessa);
        }

        [Test]
        public void Mao_DeMilAmostrasPorSegundo_NaoEstoura()
        {
            var mao = new Mao(DaMao);
            mao.Pegar(0, 0, 0);
            for (var i = 1; i <= 5000; i++) mao.Mover(i / 8000.0, i * 0.2f, 0);
            Assert.AreEqual(1600, mao.Avaliar().Rapidez, 5f);
        }

        /// <summary>Uma mão que anda em linha reta, com a velocidade de cada instante.</summary>
        private static IEnumerable<(double tempo, Soltura soltura)> Andar(Mao mao, int quadros, double segundos, Func<double, double> velocidade)
        {
            mao.Pegar(0, 0, 0);
            double x = 0;
            for (var i = 1; i <= segundos * quadros; i++)
            {
                var tempo = i / (double)quadros;
                x += velocidade(tempo) / quadros;
                mao.Mover(tempo, (float)x, 0);
                yield return (tempo, mao.Avaliar());
            }
        }

        [Test]
        public void Mao_TremendoEmVoltaDoLimiar_NaoTrocaMaisDeUmaVezACadaQuartoDeSegundo([Values(30, 60, 144)] int quadros, [Values(2, 5, 9)] double tremores, [Values(150, 450, 900)] double tamanho)
        {
            var trocas = new List<double>();
            var antes = false;
            foreach (var (tempo, soltura) in Andar(new Mao(DaMao), quadros, 6, t => 900 + tamanho * Math.Sin(t * tremores * Math.PI * 2)))
            {
                if (soltura.Arremessa != antes) trocas.Add(tempo);
                antes = soltura.Arremessa;
            }
            for (var i = 1; i < trocas.Count; i++) Assert.GreaterOrEqual(trocas[i] - trocas[i - 1], 0.249, $"trocas em {string.Join(" ", trocas)}");
            Assert.Less(trocas.Count, 24);
        }

        [Test]
        public void Mao_PuxaoDeUmGestoSo_Arremessa([Values(30, 60, 144)] int quadros, [Values(1600, 2500, 4000)] int rapidez)
        {
            var ultima = Andar(new Mao(DaMao), quadros, 0.1, _ => rapidez).Last().soltura;
            Assert.IsTrue(ultima.Arremessa);
            Assert.IsTrue(ultima.Clara);
            Assert.AreEqual(rapidez, ultima.Rapidez, rapidez * 0.02f);
        }

        [Test]
        public void Mao_CorreEPara_SoVoltaAUsarDepoisDaCalma([Values(30, 60, 144)] int quadros)
        {
            var voltou = 0.0;
            foreach (var (tempo, soltura) in Andar(new Mao(DaMao), quadros, 1.5, t => t <= 0.3 ? 2000 : 0))
                if (tempo > 0.3 && !soltura.Arremessa && voltou == 0) voltou = tempo;
            Assert.That(voltou - 0.3, NUnit.Framework.Is.InRange(0.25, 0.4));
        }

        [Test]
        public void Mao_ADirecaoFicaFirme_ComAMaoFreandoOuTremendo()
        {
            var mao = new Mao(DaMao);
            mao.Pegar(0, 0, 0);
            var antes = 0.0;
            for (var i = 1; i <= 60; i++)
            {
                mao.Mover(i / 60.0, i * 30, 6 * (i % 2)); // 1800 px/s para a direita, com 6 px de tremor a cada quadro
                var soltura = mao.Avaliar();
                var angulo = Math.Atan2(soltura.VelocidadeY, soltura.VelocidadeX) * 180 / Math.PI;
                if (i > 10) Assert.Less(Math.Abs(angulo - antes), 3, "a seta tremeu");
                antes = angulo;
            }
            for (var i = 1; i <= 10; i++) mao.Mover(1 + i / 60.0, 1800, i * 3); // freou, escorregando para baixo
            var parada = mao.Avaliar();
            Assert.IsTrue(parada.Arremessa);
            Assert.Less(Math.Abs(Math.Atan2(parada.VelocidadeY, parada.VelocidadeX) * 180 / Math.PI), 8);
            Assert.GreaterOrEqual(parada.Rapidez, 899.9f);
        }

        [Test]
        public void OQueMostra_EhOQueFaz()
        {
            var numeros = Mundo.Calmo().Numeros;
            var sorte = new Sorteio(5);
            int usos = 0, arremessos = 0;
            for (var vez = 0; vez < 60; vez++)
            {
                var j = Mundo.Jogar((ulong)vez + 1);
                j.PegarIcone("cooler");
                // Um passeio aos trancos, que acaba no meio de qualquer movimento.
                for (var trecho = sorte.Inteiro(1, 5); trecho > 0; trecho--)
                    j.Levar((float)sorte.Entre(400, 1700), (float)sorte.Entre(100, 900), (float)sorte.Entre(0.05, 1.2));
                var mira = j.Sexta.Mesa.Mira;
                j.Soltar();
                Assert.AreEqual(mira.Arremessa ? 1 : 0, j.Sexta.Arremessos, $"vez {vez}: mostrava {mira.Arremessa}, a {mira.DaMao} px/s");
                if (!mira.Arremessa)
                {
                    usos++;
                    continue;
                }
                arremessos++;
                var solto = j.Icone("cooler");
                if (solto.Estado != EstadoDoIcone.Voando || solto.Quicou) continue;
                Assert.AreEqual(Math.Atan2(mira.VelocidadeY, mira.VelocidadeX), Math.Atan2(solto.VelocidadeY, solto.VelocidadeX), 0.02, "saiu para onde a seta apontava");
            }
            Assert.Greater(usos, 5);
            Assert.Greater(arremessos, 5);
            Assert.Greater(numeros.Mao.Claro, numeros.Mao.Limiar);
        }

        [Test]
        public void AlvoSoAcende_QuandoOIconeDescansa()
        {
            var j = Mundo.Jogar();
            var acesos = 0;
            j.AoPassar = () => acesos += j.Sexta.Mesa.MiraDescansa ? 1 : 0;
            j.PegarIcone("player"); // serve em qualquer janela
            j.Levar(1890, 500, 1.2f); // por cima do e-mail e do chat, sem parar
            Assert.AreEqual(0, acesos);
            j.Passar(0.6);
            Assert.IsTrue(j.Sexta.Mesa.MiraDescansa);
            Assert.AreEqual("chat", j.Sexta.Mesa.AlvoDaMira.Id);
            j.Levar(1600, 520, 1.2f); // devagar, dentro do mesmo alvo
            Assert.IsTrue(j.Sexta.Mesa.MiraDescansa, "não apaga enquanto está nele");
        }

        // ---------------------------------------------------------------- dança

        [Test]
        public void ValsaInteira_NenhumaJanelaSaiPelaEsquerda_NemCobreAlvoDaDoca([Values("casa", "esquerda", "direita", "embaixo")] string onde)
        {
            var j = Mundo.Jogar();
            var mesa = j.Sexta.Mesa;
            var numeros = j.Sexta.Dados.Numeros;
            if (onde != "casa")
                foreach (var id in new[] { "chat", "camera", "email" })
                {
                    var area = j.Aberta(id).Area;
                    var titulo = PontoDoTitulo(j, j.Aberta(id));
                    j.Apertar(titulo.x, titulo.y);
                    j.Levar(onde == "esquerda" ? -2000 : onde == "direita" ? 1900 : area.X, onde == "embaixo" ? 2000 : 60, 0.2f);
                    j.Soltar();
                }
            j.Caos("valsa").Abrir();
            var antes = mesa.Janelas.ToDictionary(janela => janela, janela => janela.Area);
            var menor = mesa.Janelas.ToDictionary(janela => janela, janela => float.MaxValue);
            var maior = mesa.Janelas.ToDictionary(janela => janela, janela => float.MinValue);
            var maiorPasso = 0f;
            j.AoPassar = () =>
            {
                foreach (var janela in mesa.Janelas)
                {
                    if (!janela.Aberta || janela.Modelo.Fixa) continue;
                    var area = janela.Area;
                    if (onde != "esquerda") Assert.GreaterOrEqual(area.X, -0.01f, janela.Id); // quem foi arrastada para fora continua lá
                    maiorPasso = Math.Max(maiorPasso, Math.Abs(area.X - antes[janela].X) + Math.Abs(area.Y - antes[janela].Y));
                    antes[janela] = area;
                    menor[janela] = Math.Min(menor[janela], area.X);
                    maior[janela] = Math.Max(maior[janela], area.X);
                    if (onde != "casa") continue;
                    foreach (var alvo in mesa.Janelas)
                        if (alvo.Modelo.Fixa) Assert.IsFalse(area.X < alvo.Area.X + alvo.Area.Largura && alvo.Area.X < area.X + area.Largura && area.Y < alvo.Area.Y + alvo.Area.Altura && alvo.Area.Y < area.Y + area.Altura, $"{janela.Id} cobre {alvo.Id}");
                }
            };
            j.Passar(1 / numeros.Danca.VoltasPorSegundo + 2);
            Assert.Less(maiorPasso, 4f, "sem tranco");
            Assert.Greater(maior[j.Aberta("email")] - menor[j.Aberta("email")], 150f, "a volta não encolhe: só muda de lugar");
        }

        [Test]
        public void JanelaNaMao_ParaDeDancar_SemPulo()
        {
            var j = Mundo.Jogar();
            j.Caos("valsa").Abrir();
            j.Passar(2);
            var chat = j.Aberta("chat");
            var antes = chat.Area;
            j.Apertar(antes.X + 200, antes.Y + 30);
            Assert.AreEqual(antes.X, chat.Area.X, 1.5f);
            Assert.AreEqual(antes.Y, chat.Area.Y, 1.5f);
            var pega = chat.Area;
            j.Levar(antes.X, antes.Y + 130, 0.5f);
            j.Passar(1);
            Assert.AreEqual(pega.X - 200, chat.Area.X, 1f);
            Assert.AreEqual(pega.Y + 100, chat.Area.Y, 1f);
        }

        [Test]
        public void PecaSolta_VaiAQualquerLugar_SemSairDaTela()
        {
            var j = Mundo.Jogar();
            j.Arremessar("player", "gravador");
            j.Arremessar("calculadora", "impressora");
            j.PassarAte(() => j.Peca(7).Estado == EstadoDaPeca.Solta);
            foreach (var final in new[] { 1, 7 })
            {
                j.LevarPeca(final, 100, 600);
                Assert.AreEqual(0, j.Peca(final).X);
                j.LevarPeca(final, 1500, 600);
            }
        }

        private sealed class SempreArremessa : IMao
        {
            public void Pegar(double tempo, float x, float y) { }
            public void Mover(double tempo, float x, float y) { }
            public Soltura Avaliar() => new Soltura(true, 2000, 0);
        }

        [Test]
        public void OutroGesto_EntraSemMudarAMesa()
        {
            var contexto = Mundo.Contexto(1, 3, true);
            contexto.Mao = new SempreArremessa();
            var j = new Jogador(new Sexta(Mundo.Calmo(), contexto));
            j.PegarIcone("clipe");
            j.Soltar();
            Assert.AreEqual(1, j.Sexta.Arremessos);
        }

        // ---------------------------------------------------------------- mesa

        [Test]
        public void Mira_MostraOQueVaiAcontecer()
        {
            var j = Mundo.Jogar();
            j.Arremessar("player", "gravador");
            j.PegarIcone("antivirus");
            j.Levar(j.Aberta("gravador").Area.CentroX, j.Aberta("gravador").Area.CentroY, 0.15f);
            Assert.IsTrue(j.Sexta.Mesa.Mira.Arremessa);
            j.Passar(0.15);
            Assert.IsTrue(j.Sexta.Mesa.Mira.Arremessa, "uma parada curta ainda não muda a decisão");
            j.Passar(0.25);
            Assert.IsFalse(j.Sexta.Mesa.Mira.Arremessa);
            Assert.AreEqual("gravador", j.Sexta.Mesa.AlvoDaMira.Id);
            Assert.IsTrue(j.Sexta.Mesa.MiraServe);
            j.Soltar();
            Assert.IsFalse(j.Aberta("gravador").EmChamas);
        }

        [Test]
        public void Tabela_QuicaEAcerta()
        {
            var j = Mundo.Jogar();
            // Sai para a esquerda, bate na borda e volta para a impressora.
            j.Arremessar("calculadora", -702, 900, 3500);
            var acertou = j.Diario.Single(a => a.Tipo == Aconteceu.Acertou);
            Assert.AreEqual("impressora", acertou.Alvo);
            Assert.AreEqual(1, acertou.Valor);
            Assert.IsTrue(j.Diario.Any(a => a.Tipo == Aconteceu.Quicou));
        }

        [Test]
        public void ArremessoNoMaximo_NaoAtravessaNemOAlvoPequeno()
        {
            var numeros = Mundo.Calmo().Numeros;
            var passo = numeros.Voo.VelocidadeMaxima * Sexta.Passo;
            foreach (var lugar in numeros.Lugares) Assert.Less(passo, lugar.Altura + numeros.Voo.Raio * 2);
        }

        [Test]
        public void IconePegoNoAr_VoltaASerDaMao()
        {
            var j = Mundo.Jogar();
            j.PegarIcone("clipe");
            j.Levar(276, 296, 0.08f);
            j.Soltar();
            var clipe = j.Icone("clipe");
            j.Passar(0.1);
            Assert.AreEqual(EstadoDoIcone.Voando, clipe.Estado);
            j.Sexta.Ponteiro(clipe.X, clipe.Y, true);
            j.Sexta.Passar(1f / 120);
            Assert.AreEqual(EstadoDoIcone.NaMao, clipe.Estado);
            Assert.AreEqual(1, j.Sexta.Arremessos, "o arremesso já contou");
        }

        [Test]
        public void PerderOPonteiro_DevolveOIcone_SemContar()
        {
            var j = Mundo.Jogar();
            j.PegarIcone("clipe");
            j.Levar(800, 300, 0.1f);
            j.Sexta.PerderPonteiro();
            j.Passar(1);
            Assert.AreEqual(EstadoDoIcone.EmCasa, j.Icone("clipe").Estado);
            Assert.AreEqual(0, j.Sexta.Arremessos);
        }

        [Test]
        public void JanelaArrastada_FicaNaFrente_InclusiveOEmail()
        {
            var j = Mundo.Jogar();
            Assert.AreEqual("email", j.Sexta.Mesa.DaFrente.Id, "o dia começa nele");
            ArrastarOTitulo(j, "chat", -400, 110);
            Assert.AreEqual("chat", j.Sexta.Mesa.DaFrente.Id);
            ArrastarOTitulo(j, "email", 0, 100);
            Assert.AreEqual("email", j.Sexta.Mesa.DaFrente.Id);
        }

        [Test]
        public void PontoCoberto_SoADaFrenteRecebeOClique()
        {
            var j = Mundo.Jogar();
            var (email, chat) = (j.Aberta("email"), j.Aberta("chat"));
            ArrastarOTitulo(j, "chat", -600, -80);
            var (x, y) = (chat.Area.X + 100, chat.Area.Y + 20); // o título do chat, em cima do título do e-mail
            Assert.IsTrue(email.Area.Contem(x, y));
            Assert.AreSame(chat, j.Sexta.Mesa.JanelaEm(x, y));
            Assert.AreSame(chat, j.Sexta.Mesa.TituloEm(x, y));
            j.Clicar(email.Area.X + 20, email.Area.CentroY); // o pedaço do e-mail que sobra
            Assert.AreSame(email, j.Sexta.Mesa.DaFrente);
            Assert.AreSame(email, j.Sexta.Mesa.TituloEm(x, y));
            j.Apertar(x, y);
            Assert.AreSame(email, j.Sexta.Mesa.JanelaNaMao);
            Assert.AreSame(email, j.Sexta.Mesa.DaFrente);
            j.Soltar();
        }

        [Test]
        public void Janela_VemNoApertar_AteNoBotaoDela()
        {
            var j = Mundo.Jogar();
            j.Caos("sem-ciano").Abrir();
            var avisos = j.Sexta.Mesa.Janelas.Where(w => w.Id == "aviso-ciano" && w.Aberta).ToArray();
            Assert.AreSame(j.Sexta.Mesa.DaFrente, avisos.OrderBy(w => w.Frente).Last(), "janela nova nasce na frente");
            j.Clicar(1880, 400); // o chat passa na frente dos avisos
            Assert.AreEqual("chat", j.Sexta.Mesa.DaFrente.Id);
            var aviso = avisos.First(w => j.Sexta.Mesa.JanelaEm(w.Area.X + 370, w.Area.Y + 200) == w);
            j.Apertar(aviso.Area.X + 370, aviso.Area.Y + 200);
            Assert.AreEqual(4, j.Caos("sem-ciano").Quantidade, "o botão valeu");
            Assert.Greater(aviso.Frente, j.Aberta("chat").Frente, "e a janela veio junto, antes de soltar");
            Assert.Greater(j.Sexta.Mesa.DaFrente.Frente, aviso.Frente, "o aviso novo nasce na frente de todos");
            j.Soltar();
        }

        [Test]
        public void AreaDeTrabalho_TiraOFoco_EOTecladoContinuaNoEmail()
        {
            var j = Mundo.Jogar();
            var mesa = j.Sexta.Mesa;
            Assert.IsFalse(mesa.SemFoco);
            j.Clicar(160, 700); // papel de parede
            Assert.IsTrue(mesa.SemFoco);
            Assert.AreEqual("email", mesa.DaFrente.Id, "perder o foco não muda a ordem");
            j.Tecla();
            j.Passar(0.1);
            Assert.AreEqual(1, j.Sexta.Email[0].Letras);
            j.Clicar(1500, 300);
            Assert.IsFalse(mesa.SemFoco);
            foreach (var (x, y) in new[] { (600f, 20f), (1200f, 940f), (1560f, 1074f), (400f, 920f) }) // menu, bandeja, barra e um alvo da doca
            {
                j.Clicar(x, y);
                Assert.IsFalse(mesa.SemFoco, $"{x}, {y}");
                Assert.AreEqual("chat", mesa.DaFrente.Id, $"{x}, {y}");
            }
            j.Clicar(160, 700);
            j.Caos("valsa").Abrir();
            Assert.AreEqual("assistente-ze", mesa.DaFrente.Id, "janela nova nasce na frente");
            Assert.IsNull(mesa.Ativa, "mas aviso de caos não vira a ativa");
        }

        [Test]
        public void Doca_FicaPorCima_ENadaPassaParaAJanelaAtrasDela()
        {
            var j = Mundo.Jogar();
            var mesa = j.Sexta.Mesa;
            ArrastarOTitulo(j, "email", 0, 300);
            j.Clicar(1500, 300);
            Assert.IsTrue(j.Aberta("email").Area.Contem(1200, 950));
            Assert.IsNull(mesa.JanelaEm(1200, 950));
            j.Clicar(1200, 950);
            Assert.AreEqual("chat", mesa.DaFrente.Id, "a bandeja não deixa o clique passar");
            Assert.AreEqual("impressora", mesa.JanelaEm(770, 920).Id);
            // O alvo continua acertável com o e-mail atrás.
            j.Arremessar("calculadora", "impressora");
            Assert.AreEqual("impressora", j.Diario.Last(a => a.Tipo == Aconteceu.Acertou).Alvo);
        }

        [Test]
        public void UsoEArremesso_SoValemNoQueSeVe()
        {
            var j = new Jogador(new Sexta(Mundo.SemAtualizacao(Mundo.RitmoFixo(LeitorDaPartida.Ler())), Mundo.Contexto(1, 3, true)));
            j.Caos("santinhos").Abrir(); // o Cooler só vale no e-mail; as figurinhas ele resolve no chat também
            var (email, chat) = (j.Aberta("email"), j.Aberta("chat"));
            ArrastarOTitulo(j, "chat", -700, 0);
            j.Usar("cooler", chat.Area.CentroX, chat.Area.CentroY);
            Assert.IsTrue(j.Caos("santinhos").Aberto, "o chat está na frente");
            j.Clicar(email.Area.X + 20, email.Area.CentroY);
            j.Usar("cooler", chat.Area.CentroX, chat.Area.CentroY);
            Assert.IsFalse(j.Caos("santinhos").Aberto, "agora é o e-mail que se vê ali");

            // O mudo só reage ao chat, que está atrás do e-mail: passa por cima até onde o chat aparece, ou erra.
            var acertos = j.Sexta.Acertos;
            j.Arremessar("mudo", email.Area.X + 300, email.Area.CentroY, 1200);
            Assert.AreEqual(acertos, j.Sexta.Acertos);
            j.Clicar(chat.Area.X + chat.Area.Largura - 5, email.Area.Y + 100);
            j.Clicar(1500, 1000);
            j.Arremessar("mudo", "chat");
            Assert.AreEqual("chat", j.Sexta.Acertos > acertos ? j.Diario.Last(a => a.Tipo == Aconteceu.Acertou).Alvo : null);
        }

        [Test]
        public void PecaSoltaNoAvisoQueCobreOEmail_NaoEntra()
        {
            var j = Mundo.Jogar();
            j.EscreverTudo();
            j.Arremessar("player", "gravador");
            var chat = j.Aberta("chat");
            ArrastarOTitulo(j, "chat", -700, 0);
            j.LevarPeca(1, chat.Area.CentroX, chat.Area.CentroY);
            Assert.AreEqual(EstadoDaPeca.Solta, j.Peca(1).Estado, "caiu no chat");
            j.PorPecaNoEmail(1);
            Assert.AreEqual(EstadoDaPeca.NoEmail, j.Peca(1).Estado);
        }

        [Test]
        public void FogoEDanca_NaoMudamAOrdem()
        {
            var j = Mundo.Jogar();
            j.Caos("valsa").Abrir();
            j.Caos("fogo-impressora").Abrir();
            var ordem = j.Sexta.Mesa.Ordem.ToArray();
            j.Passar(40);
            Assert.IsTrue(j.Aberta("email").EmChamas || j.Aberta("gravador").EmChamas, "o fogo andou");
            CollectionAssert.AreEqual(ordem, j.Sexta.Mesa.Ordem);
        }

        [Test]
        public void JanelaSoDaTela_EntraNaMesmaContagem_SemMudarARegra()
        {
            var mesa = Mundo.Jogar().Sexta.Mesa;
            var ordem = mesa.Ordem.ToArray();
            var frente = mesa.NovaFrente();
            Assert.Greater(frente, mesa.DaFrente.Frente);
            CollectionAssert.AreEqual(ordem, mesa.Ordem);
        }

        [Test]
        public void AlvoDaDoca_NaoSeArrasta_NemDanca()
        {
            var j = Mundo.Jogar();
            var antes = j.Aberta("impressora").Area;
            j.Apertar(antes.CentroX, antes.Y + 5);
            j.Levar(900, 500, 0.2f);
            j.Soltar();
            j.Caos("valsa").Abrir();
            j.Passar(3);
            Assert.AreNotEqual(0, j.Aberta("chat").BalancoX, "a valsa toca");
            Assert.AreEqual((antes.X, antes.Y), (j.Aberta("impressora").Area.X, j.Aberta("impressora").Area.Y));
        }

        [Test]
        public void Terminal_SeArrasta_MasNaoEhAlvo_NemQueima_NemDanca()
        {
            var j = Mundo.Jogar();
            AbrirOTerminal(j);
            var terminal = j.Aberta("terminal");
            ArrastarOTitulo(j, "terminal", 300, -300);
            Assert.AreSame(terminal, j.Sexta.Mesa.DaFrente);
            // Em cima do e-mail, ele cobre: o que se solta nele não vale para o e-mail.
            j.Caos("figurinhas").Abrir();
            j.Usar("cooler", terminal.Area.CentroX, terminal.Area.CentroY);
            Assert.IsTrue(j.Caos("figurinhas").Aberto);
            j.Usar("cooler", "email");
            Assert.IsFalse(j.Caos("figurinhas").Aberto);
            j.EscreverTudo();
            // O arremesso não bate nele: segue até onde o e-mail aparece.
            j.Arremessar("antivirus", terminal.Area.CentroX, terminal.Area.CentroY);
            Assert.AreEqual("email", j.Diario.Last(a => a.Tipo == Aconteceu.Acertou).Alvo);
            var antes = terminal.Area;
            j.Caos("valsa").Abrir();
            j.Arremessar("calculadora", "impressora");
            j.Passar(40);
            Assert.IsFalse(terminal.EmChamas);
            Assert.AreEqual((antes.X, antes.Y), (terminal.Area.X, terminal.Area.Y));
        }

        [TestCase("email")]
        [TestCase("chat")]
        [TestCase("camera")]
        [TestCase("terminal")]
        [TestCase("assistente-ze")]
        [TestCase("aviso-ciano")]
        public void JanelaLevadaParaFora_DeixaOTituloAoAlcance(string id)
        {
            var j = Mundo.Jogar();
            if (id == "assistente-ze") j.Caos("valsa").Abrir();
            if (id == "aviso-ciano") j.Caos("sem-ciano").Abrir();
            if (id == "terminal") AbrirOTerminal(j);
            j.Sexta.Mesa.SemDanca = true;
            var janela = j.Aberta(id);
            foreach (var (x, y) in new[] { (-3000f, -3000f), (3000f, 3000f), (-3000f, 3000f), (3000f, -3000f) })
            {
                j.Apertar(PontoDoTitulo(j, janela).x, PontoDoTitulo(j, janela).y);
                Assert.AreSame(janela, j.Sexta.Mesa.JanelaNaMao, $"{id} em {janela.X}, {janela.Y}");
                j.Levar(x, y, 0.2f);
                j.Soltar();
            }
            PontoDoTitulo(j, janela);
        }

        // Ele começa guardado na barra.
        private static void AbrirOTerminal(Jogador j)
        {
            var botao = j.Sexta.Mesa.Barra.Single(b => b.Id == "terminal").Area;
            j.Clicar(botao.CentroX, botao.CentroY);
        }

        // Um ponto do título dentro da tela e acima da barra de tarefas, por onde uma pessoa o pegaria.
        private static (float x, float y) PontoDoTitulo(Jogador j, JanelaDaMesa janela)
        {
            for (var y = Mathf.Max(0, janela.Area.Y) + 4; y < Mathf.Min(980, janela.Area.Y + janela.Modelo.Titulo); y += 8)
                for (var x = Mathf.Max(0, janela.Area.X) + 4; x < Mathf.Min(1920, janela.Area.X + janela.Area.Largura); x += 8)
                    if (j.Sexta.Mesa.TituloEm(x, y) == janela) return (x, y);
            Assert.Fail($"{janela.Id} em {janela.X}, {janela.Y}: nenhum pedaço do título ao alcance.");
            return default;
        }

        [Test]
        public void ClicarNoCorpo_TrazParaAFrente_SemMover()
        {
            var j = Mundo.Jogar();
            var chat = j.Aberta("chat");
            Assert.AreNotSame(chat, j.Sexta.Mesa.DaFrente);
            j.Apertar(chat.Area.CentroX, chat.Area.CentroY);
            Assert.IsNull(j.Sexta.Mesa.JanelaNaMao);
            j.Levar(300, 800, 0.1f);
            j.Soltar();
            Assert.AreSame(chat, j.Sexta.Mesa.DaFrente);
            Assert.AreEqual(chat.Modelo.X, chat.X);
        }

        private static void ArrastarOTitulo(Jogador j, string id, float dx, float dy)
        {
            var janela = j.Aberta(id);
            var antes = janela.Area;
            // Longe dos botões e da borda de cima, que muda o tamanho.
            j.Apertar(antes.X + 200, antes.Y + 30);
            j.Levar(antes.X + 200 + dx, antes.Y + 30 + dy, 0.2f);
            j.Soltar();
            Assert.AreEqual(antes.X + dx, janela.X, 1f);
            Assert.AreEqual(antes.Y + dy, janela.Y, 1f);
        }

        // ---------------------------------------------------------------- e-mail

        private static Email Escrito(string texto = "um dois tres ok cinco")
        {
            var email = new Email(texto, 3);
            while (email.Escrever(out _)) { }
            return email;
        }

        [Test]
        public void Email_UmaLetraPorTecla_EOFogoSoComeOQueJaFoiEscrito()
        {
            var email = new Email("um dois ok", 1);
            Assert.AreEqual(-1, email.Queimar(new Sorteio(1)));
            email.Escrever(out var completou);
            Assert.AreEqual(-1, completou);
            Assert.AreEqual(1, email[0].Letras);
            Assert.AreEqual(-1, email.Queimar(new Sorteio(1)), "palavra pela metade não queima");
            email.Escrever(out completou);
            Assert.AreEqual(0, completou);
            Assert.AreEqual(0, email.Queimar(new Sorteio(1)));
            email.Escrever(out _);
            Assert.AreEqual(1, email[1].Letras, "primeiro o texto que falta, depois o buraco");
        }

        [Test]
        public void Email_ReescreverFechaOBuraco_MasNaoOOcupado()
        {
            var email = Escrito("um dois ok");
            email.Queimar(new Sorteio(1));
            Assert.AreEqual(1, email.Buracos);
            email.Por(0);
            Assert.AreEqual(1, email.EspacoDa(0));
            Assert.IsFalse(email.Escrever(out _));
            email.Tirar(0);
            while (email.Escrever(out _)) { }
            Assert.AreEqual(0, email.Buracos);
            Assert.AreEqual(3, email.Vivas);
        }

        [Test]
        public void Email_OFogoNuncaLevaOOk()
        {
            var email = Escrito();
            for (var i = 0; i < 4; i++) Assert.GreaterOrEqual(email.Queimar(new Sorteio((ulong)i)), 0);
            Assert.IsFalse(email.Poupou);
            Assert.AreEqual(-1, email.Queimar(new Sorteio(9)));
            Assert.IsTrue(email.Poupou);
            Assert.IsTrue(email[3].Viva);
        }

        [Test]
        public void Email_SemBuraco_APecaTomaAUltimaPalavraEscrita()
        {
            var email = new Email("um dois tres ok", 1);
            while (!email[1].Viva) email.Escrever(out _);
            email.Por(0);
            Assert.AreEqual((-1, 0, -1), (email[0].Peca, email[1].Peca, email[2].Peca));
            Assert.IsTrue(email[0].Viva);

            email = Escrito("um dois ok");
            email.Por(0);
            Assert.AreEqual((0, -1), (email[1].Peca, email[2].Peca), "o ok é o último, e fica");
        }

        [Test]
        public void Email_SemTexto_APecaTomaAPrimeiraPorEscrever()
        {
            var email = new Email("um dois tres ok", 1);
            email.Por(0);
            Assert.AreEqual((0, -1), (email[0].Peca, email[1].Peca));
        }

        [Test]
        public void Email_APecaPegaOMaiorBuraco_EVenceAUltima()
        {
            var email = Escrito();
            for (var i = 0; i < 4; i++) email.Queimar(new Sorteio((ulong)i)); // sobram "um dois tres" e "cinco"
            Assert.AreEqual(-1, email.Vencedora());
            email.Por(2);
            Assert.AreEqual(3, email.EspacoDa(2));
            email.Por(0);
            Assert.AreEqual(1, email.EspacoDa(0));
            Assert.AreEqual(0, email.Vencedora(), "a última, mesmo menor");
            email.Por(1); // sem buraco e sem palavra: divide o lugar de quem ocupa mais de uma
            Assert.AreEqual((2, 1), (email.EspacoDa(2), email.EspacoDa(1)));
            Assert.AreEqual(1, email.Vencedora());
            email.Promover(2);
            Assert.AreEqual(2, email.Vencedora());
            Assert.IsTrue(email[3].Viva, "o ok nunca sai");

            email = Escrito("um ok dois");
            email.Queimar(new Sorteio(1));
            email.Queimar(new Sorteio(1));
            email.Por(1);
            email.Por(0);
            Assert.AreEqual(0, email.Vencedora());
        }

        [Test]
        public void NenhumaTecla_EntraNoNucleo()
        {
            // Os comandos de tecla não têm por onde receber qual foi.
            foreach (var metodo in typeof(Sexta).GetMethods().Where(m => m.Name == "Tecla"))
                Assert.IsTrue(metodo.GetParameters().All(p => p.ParameterType == typeof(double)));
            foreach (var arquivo in Directory.GetFiles("Assets/SegueEmAnexo/Nucleo", "*.cs", SearchOption.AllDirectories))
                StringAssert.DoesNotContain("KeyCode", File.ReadAllText(arquivo), arquivo);
        }

        // ---------------------------------------------------------------- custo

        /// <summary>Todos os caos abertos, doze avisos, cinco janelas em chamas e um ícone voando de vez em quando.</summary>
        private static Jogador PiorCena()
        {
            var j = Mundo.JogarComAtualizacao();
            j.EscreverTudo();
            j.Arremessar("player", "gravador");
            j.Arremessar("calculadora", "impressora");
            for (var i = 0; i < 9; i++)
            {
                var aviso = j.Aberta("aviso-ciano");
                j.Clicar(aviso.X + aviso.Modelo.Botao[0] + 10, aviso.Y + aviso.Modelo.Botao[1] + 10);
            }
            // A combinação solta um caos só: os outros destes dois finais abrem à mão.
            j.Caos("figurinhas").Abrir();
            j.Caos("valsa").Abrir();
            j.Arremessar("cooler", "gravador");
            j.Passar(16);
            Assert.AreEqual(5, j.Sexta.CaosAbertos);
            Assert.GreaterOrEqual(j.Sexta.Mesa.Janelas.Count(janela => janela.EmChamas), 4);
            Assert.AreEqual(17, j.Sexta.Mesa.Janelas.Count(janela => janela.Aberta && !janela.Modelo.Enfeite) - 1);
            return j;
        }

        private static void Quadros(Sexta s, int quantos)
        {
            for (var i = 0; i < quantos; i++)
            {
                // Um arremesso a cada 2 s, uma tecla por quadro.
                var t = i % 120;
                s.Ponteiro(76 + (t < 10 ? t * 60 : 0), 296, t > 0 && t < 10);
                s.Tecla();
                s.Passar(1f / 60);
            }
        }

        [Test]
        public void Passar_NaoCriaMemoriaPorQuadro()
        {
            var s = PiorCena().Sexta;
            Quadros(s, 130); // a primeira volta prepara o que é preguiçoso
            Assert.That(() => new int[8], Is.AllocatingGCMemory(), "a medida funciona");
            Assert.That(() => Quadros(s, 480), Is.Not.AllocatingGCMemory());
            Assert.IsFalse(s.Acabou);
        }

        [Test]
        public void Passar_ComTudoAberto_CabeNaMeta()
        {
            var s = PiorCena().Sexta;
            Quadros(s, 130);
            const int quantos = 900;
            var tempos = new double[quantos];
            for (var i = 0; i < quantos; i++)
            {
                var relogio = Stopwatch.StartNew();
                Quadros(s, 1);
                tempos[i] = relogio.Elapsed.TotalMilliseconds;
            }
            Assert.IsFalse(s.Acabou);
            Array.Sort(tempos);
            var recado = $"Sexta.Passar, pior cena, 60 quadros por segundo: mediana {tempos[quantos / 2]:0.000} ms, 99% até {tempos[quantos * 99 / 100]:0.000} ms, pior {tempos[quantos - 1]:0.000} ms";
            TestContext.WriteLine(recado);
            Assert.Less(tempos[quantos / 2], 0.5, recado);
        }

        // ---------------------------------------------------------------- robô

        [Test]
        public void Robo_QueAgeACada8s_VenceSempre([Values(7, 1)] int final)
        {
            var placar = Robo.Jogar(LeitorDaPartida.Ler(), Mundo.Texto, final, 8, 10, 1);
            Assert.AreEqual(10, placar.Vitorias);
        }

        /// <summary>A tabela para comparar com camera-and-update.md, depois de mudar um número. Demora minutos: só roda se pedirem.</summary>
        [Test, Explicit]
        public void Robo_Tabela([Values(7, 1)] int final, [Values(5, 8, 10, 12, 14)] int aCada, [Values] bool aoAcaso)
        {
            const int sextas = 1000;
            var placar = Robo.Jogar(LeitorDaPartida.Ler(), Mundo.Texto, final, aCada, sextas, 1, aoAcaso);
            TestContext.WriteLine($"vence {placar.Vitorias * 100f / sextas:0.0}%, empata {placar.Empates * 100f / sextas:0.0}%, perde {placar.Derrotas * 100f / sextas:0.0}%, pico médio {placar.Pico:0.0}");
        }
    }
}
