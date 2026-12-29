using System.Linq;
using NUnit.Framework;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace SegueEmAnexo.Testes
{
    /// <summary>Com o ícone na mão: toda placa e todo selo "Solte aqui" valem como alvo, e a mesa só promete o que resolve.</summary>
    public class SoltarNaPlacaTestes
    {
        private static Jogador Jogar()
        {
            var j = new Jogador(new Sexta(Mundo.SemAtualizacao(Mundo.RitmoFixo(LeitorDaPartida.Ler())), Mundo.Contexto(1, 3, true)));
            j.Sexta.Mesa.SemDanca = true; // a valsa leva a janela embora no meio do caminho
            return j;
        }

        private static void Combinar(Jogador j, int final)
        {
            var receita = j.Peca(final).Final.Combinacao[0];
            j.Arremessar(receita.Icone, receita.Alvo);
            // A combinação solta um caos só, e o chefe: os outros do final abrem à mão, para cada placa ter o que testar.
            foreach (var caos in j.Sexta.TodosOsCaos)
                if (caos.Final.Id == final) caos.Abrir();
        }

        private static Jogador Com(params string[] caos)
        {
            var j = Jogar();
            foreach (var id in caos) j.Caos(id).Abrir();
            j.Passar(0.1);
            return j;
        }

        // O meio da placa; quem não tem placa fora das janelas tem o selo dentro da janela que resolve.
        private static (float x, float y) NoSelo(Jogador j, string id)
        {
            var caos = j.Caos(id);
            var area = j.Sexta.PlacaDe(caos);
            Assert.AreEqual(caos.Dados.Placa != null, area.Largura > 0, id);
            if (area.Largura == 0) area = j.Aberta(caos.Dados.Resolve[0].Em).Area;
            return (area.CentroX, area.CentroY);
        }

        private static void SoltarNoSelo(Jogador j, string id)
        {
            var (x, y) = NoSelo(j, id);
            j.Usar(j.Caos(id).Dados.Resolve[0].Icone, x, y);
        }

        // Os pontos são o meio do selo desenhado, medido na tela.
        [TestCase(4, "navios", "previsao", 1223, 957)]
        [TestCase(6, "cursor-na-lixeira", "cookie", 1693, 875)]
        public void SoltoOndeOSeloEstaDesenhado_Resolve(int final, string caos, string icone, int x, int y)
        {
            var j = Jogar();
            j.EscreverTudo();
            Combinar(j, final);
            j.Passar(2);
            Assert.IsTrue(j.Caos(caos).Aberto, "o caos abriu");
            j.Usar(icone, x, y);
            Assert.IsFalse(j.Caos(caos).Aberto, "soltar no selo resolve");
        }

        [TestCase(1, "figurinhas")]
        [TestCase(1, "fogo-gravador")]
        [TestCase(1, "cursor-do-chefe")]
        [TestCase(3, "santinhos")]
        [TestCase(3, "briga-da-ala")]
        [TestCase(3, "audio-alto")]
        [TestCase(4, "propagandas")]
        [TestCase(4, "tarifa")]
        [TestCase(4, "navios")]
        [TestCase(6, "folgas")]
        [TestCase(6, "crachas")]
        [TestCase(6, "cursor-na-lixeira")]
        [TestCase(7, "sem-ciano")]
        [TestCase(7, "valsa")]
        [TestCase(7, "fogo-impressora")]
        public void SoltoNaPlacaOuNoSelo_Resolve(int final, string caos)
        {
            var j = Jogar();
            j.EscreverTudo();
            Combinar(j, final);
            j.Passar(2);
            Assert.IsTrue(j.Caos(caos).Aberto, "o caos abriu");
            SoltarNoSelo(j, caos);
            Assert.IsFalse(j.Caos(caos).Aberto);
            Assert.AreEqual(0, j.Sexta.PlacaDe(j.Caos(caos)).Largura, "a placa sai com ele");
        }

        [TestCase(1, "cursor-do-chefe")]
        [TestCase(6, "cursor-na-lixeira")]
        public void ChefeComAPecaNoEmail_OSeloFicaNoEmail_EResolve(int final, string caos)
        {
            var j = Jogar();
            j.EscreverTudo();
            Combinar(j, final);
            if (j.Caos("crachas").Aberto) SoltarNoSelo(j, "crachas");
            j.PorPecaNoEmail(final);
            Assert.AreEqual(EstadoDaPeca.NoEmail, j.Peca(final).Estado);
            var (x, y) = NoSelo(j, caos);
            Assert.IsTrue(j.Aberta("email").Area.Contem(x, y));
            SoltarNoSelo(j, caos);
            Assert.IsFalse(j.Caos(caos).Aberto);
        }

        [Test]
        public void TresDoCoolerNoMesmoEmail_CadaPlacaResolveOSeu()
        {
            var j = Com("figurinhas", "santinhos", "crachas");
            SoltarNoSelo(j, "crachas");
            Assert.AreEqual("False True True", $"{j.Caos("crachas").Aberto} {j.Caos("figurinhas").Aberto} {j.Caos("santinhos").Aberto}");
            var segunda = j.Sexta.PlacaDe(j.Caos("santinhos"));
            var primeira = j.Sexta.PlacaDe(j.Caos("figurinhas"));
            Assert.GreaterOrEqual(segunda.Y, primeira.Y + primeira.Altura, "empilhadas");
            SoltarNoSelo(j, "santinhos");
            Assert.AreEqual("True False", $"{j.Caos("figurinhas").Aberto} {j.Caos("santinhos").Aberto}");
        }

        [Test]
        public void CoolerNoChat_ResolveFigurinhas()
        {
            var j = Com("figurinhas");
            var chat = j.Aberta("chat").Area;
            j.Usar("cooler", chat.CentroX, chat.CentroY);
            Assert.IsFalse(j.Caos("figurinhas").Aberto);
        }

        [Test]
        public void CrachasComOEmailForaDaTela_APlacaFica_EResolve()
        {
            var j = Com("navios", "crachas");
            j.Passar(45);
            Assert.Greater(j.Aberta("email").Area.X, 1700f, "os navios levaram o e-mail");
            var placa = j.Sexta.PlacaDe(j.Caos("crachas"));
            Assert.LessOrEqual(placa.X + placa.Largura, j.Sexta.Dados.Numeros.Mesa.Largura);
            SoltarNoSelo(j, "crachas");
            Assert.IsFalse(j.Caos("crachas").Aberto);
        }

        // ---------------------------------------------------------------- o que a mesa promete

        private static string Levar(Jogador j) => string.Join(",", j.Sexta.Mesa.LevarPara);
        private static string Marcadas(Jogador j) => string.Join(",", j.Sexta.Mesa.Janelas.Where(w => w.Destino).Select(w => w.Id).Distinct());

        [TestCase("antivirus")]
        [TestCase("cooler")]
        [TestCase("clipe")]
        [TestCase("mudo")]
        [TestCase("calculadora")]
        [TestCase("cafe")]
        [TestCase("carimbo")]
        [TestCase("sache")]
        [TestCase("previsao")]
        [TestCase("cookie")]
        public void SemCaos_OIconeNaoPrometeNada(string icone)
        {
            var j = Jogar();
            j.PegarIcone(icone);
            j.Passar(0.1);
            Assert.AreEqual("", Levar(j));
            Assert.AreEqual("", Marcadas(j));
            var email = j.Aberta("email").Area;
            j.Levar(email.CentroX, email.CentroY, 0.3f);
            j.Passar(0.5);
            Assert.IsFalse(j.Sexta.Mesa.MiraServe);
        }

        [TestCase("previsao", "navios", "estreito")]
        [TestCase("cooler", "figurinhas", "email,chat")]
        [TestCase("calculadora", "tarifa", "boleto")]
        [TestCase("mudo", "valsa", "assistente-ze")]
        [TestCase("antivirus", "fogo-gravador", "gravador")]
        public void ComOCaos_MarcaSoOndeResolve(string icone, string caos, string onde)
        {
            var j = Com(caos);
            j.PegarIcone(icone);
            j.Passar(0.1);
            CollectionAssert.AreEquivalent(onde.Split(','), j.Sexta.Mesa.LevarPara);
            CollectionAssert.AreEquivalent(onde.Split(','), Marcadas(j).Split(','));
            j.Soltar();
            j.Passar(0.1);
            Assert.AreEqual("", Marcadas(j), "sem ícone na mão, nada marcado");
        }

        [Test]
        public void UsoProprio_DizAondeLevar_SemMarcarAsJanelas()
        {
            var j = Jogar();
            j.PegarIcone("player");
            j.Passar(0.1);
            Assert.AreEqual("qualquer-janela", Levar(j));
            Assert.AreEqual("", Marcadas(j));
            j.Soltar();
            j.EscreverTudo();
            Combinar(j, 3); // abre um buraco no e-mail
            j.PegarIcone("sache");
            j.Passar(0.1);
            Assert.AreEqual("email", Levar(j));
            Assert.AreEqual("", Marcadas(j));
        }

        [Test]
        public void ParadoEmCimaDaPlaca_AcendeOAlvoQueElaRepresenta()
        {
            var j = Com("navios");
            var (x, y) = NoSelo(j, "navios");
            j.PegarIcone("previsao");
            j.Levar(x, y, 0.35f);
            j.Passar(0.6);
            Assert.IsTrue(j.Sexta.Mesa.MiraDescansa);
            Assert.AreEqual("estreito", j.Sexta.Mesa.AlvoDaMira.Id);
        }

        [Test]
        public void IconeNaMao_NaoCriaMemoria()
        {
            var j = Com("figurinhas", "santinhos", "crachas", "navios", "fogo-gravador");
            var (x, y) = NoSelo(j, "crachas");
            j.PegarIcone("cooler");
            j.Levar(x, y, 0.35f);
            j.Passar(0.5);
            var sexta = j.Sexta;
            Assert.That(() =>
            {
                for (var i = 0; i < 60; i++) sexta.Passar(0f);
            }, Is.Not.AllocatingGCMemory());
        }

        [Test]
        public void FecharUmAviso_AvisaQueNaoResolve_AntesEDepoisDoTeto()
        {
            var j = Mundo.Jogar();
            j.Arremessar("calculadora", "impressora");
            j.Caos("sem-ciano").Abrir();
            for (var i = 0; i < 10; i++)
            {
                var aviso = j.Aberta("aviso-ciano");
                j.Clicar(aviso.X + aviso.Modelo.Botao[0] + 10, aviso.Y + aviso.Modelo.Botao[1] + 10);
                Assert.AreSame(aviso, j.Sexta.FechouEmVao);
            }
            var cliques = j.Diario.Where(a => a.Tipo == Aconteceu.FechouEmVao).ToList();
            Assert.AreEqual(10, cliques.Count);
            Assert.AreEqual(1, cliques.Count(a => a.Valor > 0), "só o décimo acha os doze já abertos");
            Assert.AreEqual("sem-ciano", cliques[0].Caos);
        }

        [Test]
        public void AvisoNovo_NasceInteiroNaTela_ComOEmailNaBorda()
        {
            var j = Mundo.Jogar();
            var email = j.Sexta.Mesa.Janela(Alvo.Email);
            email.X = 1720;
            email.Y = 930;
            j.Arremessar("calculadora", "impressora");
            j.Caos("sem-ciano").Abrir();
            var avisos = j.Sexta.Mesa.Janelas.Where(janela => janela.Id == "aviso-ciano" && janela.Aberta).ToList();
            Assert.AreEqual(3, avisos.Count);
            foreach (var aviso in avisos)
            {
                Assert.LessOrEqual(aviso.X + aviso.Modelo.Largura, 1920f);
                Assert.LessOrEqual(aviso.Y + aviso.Modelo.Altura, 980f);
            }
        }

        // ---------------------------------------------------------------- o que se vê é o que resolve

        private static JanelaDaMesa Janela(Jogador j, string id) => j.Sexta.Mesa.Janela(id);
        private static bool NaBarra(Jogador j, string id) => j.Sexta.Mesa.Barra.Single(b => b.Id == id).Destino;

        private static void ClicarNaBarra(Jogador j, string id)
        {
            var area = j.Sexta.Mesa.Barra.Single(b => b.Id == id).Area;
            j.Clicar(area.CentroX, area.CentroY);
        }

        [Test]
        public void PlacaDoEmailCobertaPorOutraJanela_NaoResolve_ADaFrenteSim()
        {
            var j = Com("santinhos");
            var placa = j.Sexta.PlacaDe(j.Caos("santinhos"));
            ClicarNaBarra(j, "chat"); // na frente
            (Janela(j, "chat").X, Janela(j, "chat").Y) = (placa.X - 20, placa.Y - 20);
            j.Usar("cooler", placa.CentroX, placa.CentroY);
            Assert.IsTrue(j.Caos("santinhos").Aberto, "a placa está atrás do chat");
            ClicarNaBarra(j, "email");
            j.Usar("cooler", placa.CentroX, placa.CentroY);
            Assert.IsFalse(j.Caos("santinhos").Aberto);
        }

        [TestCase(3, "santinhos")]
        [TestCase(6, "crachas")]
        public void EmailGuardado_APlacaSomeJunto_EOBotaoDaBarraEMarcado(int final, string caos)
        {
            var j = Com(caos);
            var placa = j.Sexta.PlacaDe(j.Caos(caos));
            Assert.Greater(placa.Largura, 0f);
            ClicarNaBarra(j, "email"); // é a ativa: o clique guarda
            Assert.IsFalse(Janela(j, "email").NaTela);
            Assert.AreEqual(0f, j.Sexta.PlacaDe(j.Caos(caos)).Largura);
            j.Usar("cooler", placa.CentroX, placa.CentroY);
            Assert.IsTrue(j.Caos(caos).Aberto, "não sobrou placa invisível");

            Assert.IsFalse(NaBarra(j, "email"), "sem ícone, sem marca");
            j.PegarIcone("cooler");
            j.Passar(0.1);
            Assert.AreEqual("email", Levar(j));
            Assert.IsTrue(NaBarra(j, "email"));
            j.Soltar();
            ClicarNaBarra(j, "email");
            Assert.Greater(j.Sexta.PlacaDe(j.Caos(caos)).Largura, 0f, "voltou com a janela");
        }

        [Test]
        public void JanelaQueResolveTodaCoberta_MarcaOBotao_ComUmPedacoAVista_Nao()
        {
            var j = Com("santinhos");
            var (email, chat) = (Janela(j, "email"), Janela(j, "chat"));
            ClicarNaBarra(j, "chat");
            (chat.X, chat.Y, chat.Largura, chat.Altura) = (email.X, email.Y, email.Largura, email.Altura - 40);
            j.PegarIcone("cooler");
            j.Passar(0.1);
            Assert.IsFalse(NaBarra(j, "email"), "o pé do e-mail aparece");
            chat.Altura = email.Altura;
            j.Passar(0.1);
            Assert.IsTrue(NaBarra(j, "email"));
            Assert.IsFalse(NaBarra(j, "chat"), "o chat não resolve os santinhos");
            j.Soltar();
            j.Passar(0.1);
            Assert.IsFalse(NaBarra(j, "email"));
        }

        [TestCase(1, "fogo-gravador")]
        [TestCase(7, "fogo-impressora")]
        public void SeloDoBombeirim_NaDoca_NaoCobreJanelaNemOndeOAnexoNasce(int final, string caos)
        {
            var j = Jogar();
            j.EscreverTudo();
            Combinar(j, final);
            j.Passar(12); // o anexo do 7 demora a sair
            var selo = j.Sexta.PlacaDe(j.Caos(caos));
            foreach (var janela in j.Sexta.Mesa.Janelas.Where(w => w.NaTela && !w.Modelo.Fixa))
                Assert.IsFalse(janela.Area.Toca(selo), $"o selo cobre {janela.Id}");
            Assert.AreEqual(EstadoDaPeca.Solta, j.Peca(final).Estado);
            Assert.IsFalse(j.Sexta.Mesa.AreaDa(j.Peca(final)).Toca(selo), "o selo cobre o anexo");
            Assert.GreaterOrEqual(selo.X, j.Sexta.Dados.Numeros.Mesa.JanelaDeX, "em cima dos ícones");
        }

        [Test]
        public void IconeDaDica_SoDeixaDeSerQuandoUmCaosAbertoOPede()
        {
            ulong semente = 0; // a dica é sorteada: procura uma sexta em que ela é a Previsão
            Jogador j;
            do j = Mundo.JogarDeVerdade(++semente, numero: 1);
            while (j.Sexta.IconePiscando != "previsao" && semente < 40);
            Assert.AreEqual("previsao", j.Sexta.IconePiscando);
            Assert.IsTrue(j.Sexta.SoDaDica("previsao"));
            Assert.IsFalse(j.Sexta.SoDaDica("cooler"), "fora da dica, nada muda");
            j.Caos("navios").Abrir();
            Assert.IsFalse(j.Sexta.SoDaDica("previsao"), "os navios pedem a Previsão");
        }
    }
}
