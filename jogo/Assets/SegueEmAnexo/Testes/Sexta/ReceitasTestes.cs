using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace SegueEmAnexo.Testes
{
    /// <summary>Como se chega a um final: as receitas, a peça que se anexa sozinha, o chefe, a hora, os caos, a ajuda e a rede.</summary>
    public class ReceitasTestes
    {
        /// <summary>O ritmo fixo nos caos do dia, com os números dos finais de verdade.</summary>
        private static DadosDaPartida Dados()
        {
            var dados = Mundo.SemAtualizacao(Mundo.RitmoFixo(LeitorDaPartida.Ler()));
            dados.Numeros.Sexta.Final = LeitorDaPartida.Ler().Numeros.Sexta.Final;
            return dados;
        }

        private static Jogador Jogar(params int[] vistos) => new Jogador(new Sexta(Dados(), Mundo.Contexto(1, 3, true, vistos)));

        private static int Quantos(Jogador j, Aconteceu tipo) => j.Diario.Count(a => a.Tipo == tipo);
        private static Acontecimento Primeiro(Jogador j, Aconteceu tipo) => j.Diario.First(a => a.Tipo == tipo);
        private static string Abertos(Jogador j) => string.Join(",", j.Sexta.TodosOsCaos.Where(c => c.Aberto).Select(c => c.Id));
        private static void Ate(Jogador j, int final, EstadoDaPeca estado) => j.PassarAte(() => j.Peca(final).Estado == estado, 20);

        private static void GuardarOEmail(Jogador j)
        {
            var botao = j.Sexta.Mesa.Barra.Single(b => b.Id == Alvo.Email);
            j.Clicar(botao.Area.CentroX, botao.Area.CentroY);
            Assert.IsFalse(j.Sexta.Mesa.Janela(Alvo.Email).NaTela);
        }

        // A barra enche no próximo passo.
        private static void Travar(Jogador j)
        {
            j.Caos("santinhos").Abrir();
            j.Sexta.Dados.Numeros.Travamento.SegundosPorPonto = 1e-5f;
            j.UmQuadro();
        }

        // ---------------------------------------------------------------- receitas

        [TestCase("player", "gravador", 1)]
        [TestCase("cooler", "gravador", 1)]
        [TestCase("cookie", "gravador", 1)]
        [TestCase("sache", "teclado", 3)]
        [TestCase("cafe", "teclado", 3)]
        [TestCase("carimbo", "estreito", 4)]
        [TestCase("clipe", "estreito", 4)]
        [TestCase("previsao", "relogio", 6)]
        [TestCase("carimbo", "relogio", 6)]
        [TestCase("calculadora", "impressora", 7)]
        [TestCase("mudo", "impressora", 7)]
        public void CadaReceita_SozinhaDaOFinal_SemTocarNaPeca(string icone, string alvo, int final)
        {
            var j = Jogar();
            j.PassarAte(30);
            j.Arremessar(icone, alvo);
            Assert.AreEqual(1, Quantos(j, Aconteceu.Combinou));
            Ate(j, final, EstadoDaPeca.NoEmail);
            Assert.AreEqual("sozinha", Primeiro(j, Aconteceu.PecaNoEmail).Icone);
            j.Cuidar(600);
            Assert.AreEqual(Desfecho.Final, j.Sexta.Desfecho);
            Assert.AreEqual(final, j.Sexta.Final.Id);
            Assert.IsFalse(j.Sexta.TravouEnviando);
            Assert.AreEqual((icone, alvo), (j.Sexta.ReceitaDoFinal.Icone, j.Sexta.ReceitaDoFinal.Alvo));
            Assert.IsNotEmpty(j.Sexta.ReceitaDe(icone, alvo).Fala);
        }

        [Test]
        public void SaoOnzeReceitas_EOQueNaoEhReceita_NaoTemFala()
        {
            var j = Jogar();
            Assert.AreEqual(11, j.Sexta.Dados.Finais.Todos.Sum(f => f.Combinacao.Count + f.Receitas.Count));
            Assert.IsNull(j.Sexta.ReceitaDe("mudo", "bateria"));
        }

        [TestCase("\"icone\": \"mudo\", \"alvo\": \"impressora\"", "\"icone\": \"player\", \"alvo\": \"gravador\"", "combinação em mais de um lugar")]
        [TestCase("\"fala\": \"Mandou a impressora calar a boca. Ela respondeu em 40 páginas.\"", "\"fala\": \"\"", "não tem fala")]
        [TestCase("\"icone\": \"mudo\", \"alvo\": \"impressora\"", "\"icone\": \"mudo\", \"alvo\": \"impresora\"", "o alvo \"impresora\" não existe")]
        public void ReceitaErrada_EhAcusada(string certo, string errado, string recado)
        {
            static string Ler(string caminho) => Resources.Load<TextAsset>(caminho).text;
            static PastaDeFinal Pasta(string nome, string final) => new PastaDeFinal(nome, final, Ler($"Finais/{nome}/textos.pt-BR"));

            var sete = Ler("Finais/07-impressora/final");
            StringAssert.Contains(certo, sete);
            var pastas = new[] { Pasta("01-churrasco", Ler("Finais/01-churrasco/final")), Pasta("07-impressora", sete.Replace(certo, errado)) };
            var erro = Assert.Throws<FormatException>(() => CatalogoDeFinais.Ler(Numeros.Ler(Ler("Dados/numeros")), pastas));
            StringAssert.Contains(recado, erro.Message);
        }

        // ---------------------------------------------------------------- a peça

        [TestCase("vazio")]
        [TestCase("completo")]
        [TestCase("minimizado")]
        public void APecaSolta_VaiSozinhaAoEmail_Em6Segundos(string como)
        {
            var j = Jogar();
            if (como != "vazio") j.EscreverTudo();
            if (como == "minimizado") GuardarOEmail(j);
            j.Arremessar("calculadora", "impressora"); // sem furo: com o texto inteiro, não há buraco
            Ate(j, 7, EstadoDaPeca.Solta);
            Assert.AreEqual(0, j.Sexta.Email.Buracos);
            Ate(j, 7, EstadoDaPeca.NoEmail);
            Assert.AreEqual(6, Primeiro(j, Aconteceu.PecaNoEmail).Hora - Primeiro(j, Aconteceu.PecaSaiu).Hora, 0.1);
            Assert.AreEqual(j.Peca(7).Indice, j.Sexta.Email.Vencedora());
            Assert.AreEqual(1, j.Sexta.Email.EspacoDa(j.Peca(7).Indice));
        }

        [Test]
        public void NosUltimosInstantes_APecaVoaAteOEmail_ComMenosMovimentoNao([Values] bool semDanca)
        {
            var j = Jogar();
            j.Sexta.Mesa.SemDanca = semDanca;
            j.Arremessar("player", "gravador");
            var peca = j.Peca(1);
            var (x, y) = (peca.X, peca.Y);
            j.PassarAte(Primeiro(j, Aconteceu.PecaSaiu).Hora + 3);
            Assert.AreEqual(0.5f, peca.Anexando, 0.02f);
            j.PassarAte(Primeiro(j, Aconteceu.PecaSaiu).Hora + 5);
            Assert.AreEqual((x, y), (peca.X, peca.Y));
            j.PassarAte(Primeiro(j, Aconteceu.PecaSaiu).Hora + 5.9);
            var area = j.Sexta.Mesa.AreaDa(peca);
            Assert.AreEqual(!semDanca, j.Sexta.Mesa.Janela(Alvo.Email).Area.Contem(area.CentroX, area.CentroY) && peca.X != x);
        }

        [Test]
        public void NaMao_AContagemZera_ERecomecaAoLargar()
        {
            var j = Jogar();
            j.Arremessar("player", "gravador");
            j.Passar(4);
            var area = j.Sexta.Mesa.AreaDa(j.Peca(1));
            j.Apertar(area.CentroX, area.CentroY);
            j.Passar(10);
            Assert.AreEqual(EstadoDaPeca.Solta, j.Peca(1).Estado);
            Assert.AreEqual(0, j.Peca(1).Anexando);
            j.Levar(150, 850, 0.3f); // fora do e-mail
            j.Soltar();
            var largada = j.Sexta.Hora;
            Ate(j, 1, EstadoDaPeca.NoEmail);
            Assert.AreEqual(6, j.Sexta.Hora - largada, 0.1);
        }

        [Test]
        public void ValeAUltimaQueEntrou_EAReceitaRefeitaATrazDeVolta([Values] bool refaz)
        {
            var j = Jogar();
            j.PassarAte(30);
            j.Arremessar("player", "gravador");
            j.PassarAte(60);
            j.Arremessar("cafe", "teclado");
            j.Cuidar(500);
            if (refaz) j.Arremessar("cooler", "gravador"); // outra receita do mesmo final, já fora de hora para uma nova
            Assert.AreEqual(refaz ? 1 : 0, Quantos(j, Aconteceu.AssuntoMudou));
            j.Cuidar(600);
            Assert.AreEqual(refaz ? 1 : 3, j.Sexta.Final.Id);
            if (refaz) Assert.AreEqual("cooler", j.Sexta.ReceitaDoFinal.Icone);
        }

        [Test]
        public void ComAPecaSolta_AReceitaDeNovo_NaoFazNada()
        {
            var j = Jogar();
            j.Arremessar("player", "gravador");
            j.Arremessar("player", "gravador");
            Assert.AreEqual(1, Quantos(j, Aconteceu.Combinou));
            Assert.AreEqual(0, Quantos(j, Aconteceu.AssuntoMudou));
        }

        // ---------------------------------------------------------------- barra cheia

        [Test]
        public void BarraCheia_ComPecaNoEmail_DaOFinal_TravouEnviando()
        {
            var j = Jogar();
            j.PassarAte(30);
            j.Arremessar("player", "gravador");
            j.Cuidar(150);
            Travar(j);
            Assert.AreEqual(Desfecho.Final, j.Sexta.Desfecho);
            Assert.IsTrue(j.Sexta.TravouEnviando);
            Assert.AreEqual(1, j.Sexta.Final.Id);
            Assert.AreEqual(150, j.Sexta.Hora, 0.5);
        }

        [Test]
        public void BarraCheia_ComPecaSolta_TambemConta_MasNaoAQueAindaEstaSaindo([Values] bool saiu)
        {
            var j = Jogar();
            j.Arremessar("calculadora", "impressora");
            if (saiu) Ate(j, 7, EstadoDaPeca.Solta);
            Travar(j);
            Assert.AreEqual(saiu ? Desfecho.Final : Desfecho.Derrota, j.Sexta.Desfecho);
            Assert.AreEqual(saiu, j.Sexta.TravouEnviando);
            Assert.AreEqual(saiu ? 7 : (int?)null, j.Sexta.Final?.Id);
        }

        [Test]
        public void BarraCheia_SemPeca_EhDerrota_ComPistaNaPrimeiraDoSave()
        {
            var j = new Jogador(new Sexta(Dados(), Mundo.Contexto(1, 3, false)));
            j.PassarAte(150);
            Travar(j);
            Assert.AreEqual(Desfecho.Derrota, j.Sexta.Desfecho);
            Assert.IsFalse(j.Sexta.TravouEnviando);
            Assert.IsNull(j.Sexta.ReceitaDoFinal);
            Assert.IsNotNull(j.Sexta.PistaDe);
        }

        [Test]
        public void SemArremesso_NenhumaSextaTemFinal()
        {
            var dados = LeitorDaPartida.Ler();
            for (ulong semente = 1; semente <= 50; semente++)
            {
                var j = new Jogador(new Sexta(dados, Mundo.Contexto(semente, 1, false))) { GuardaGestos = false };
                j.PassarAte(600);
                Assert.IsNull(j.Sexta.Final, $"semente {semente}");
            }
        }

        // Sem anexação sozinha, as peças ficam soltas até o fim.
        private static Jogador ComAsPecasSoltas()
        {
            var j = Jogar();
            j.Sexta.Dados.Numeros.Sexta.Final.AnexaEm = 0;
            return j;
        }

        [Test]
        public void BarraCheia_ComDuasPecasSoltas_ValeAQueSaiuPorUltimo([Values] bool oTresDepois)
        {
            var j = ComAsPecasSoltas();
            var (primeira, ultima) = oTresDepois ? (1, 3) : (3, 1);
            foreach (var final in new[] { primeira, ultima })
            {
                var receita = j.Peca(final).Final.Combinacao[0];
                j.Arremessar(receita.Icone, receita.Alvo);
                Ate(j, final, EstadoDaPeca.Solta);
            }
            Travar(j);
            Assert.AreEqual(ultima, j.Sexta.Final.Id);
            Assert.AreEqual(EstadoDaPeca.Solta, j.Peca(primeira).Estado);
        }

        [Test]
        public void PecaNaMao_NaHoraDoFim_EntraAssimMesmo([Values] bool barraCheia)
        {
            var j = ComAsPecasSoltas();
            j.Arremessar("player", "gravador");
            j.Cuidar(barraCheia ? 150 : 598);
            var area = j.Sexta.Mesa.AreaDa(j.Peca(1));
            j.Apertar(area.CentroX, area.CentroY);
            Assert.AreSame(j.Peca(1), j.Sexta.Mesa.PecaNaMao);
            if (barraCheia) Travar(j);
            else j.PassarAte(600);
            Assert.AreEqual(Desfecho.Final, j.Sexta.Desfecho);
            Assert.AreEqual(barraCheia, j.Sexta.TravouEnviando);
            Assert.AreEqual(1, j.Sexta.Final.Id);
            Assert.AreEqual(EstadoDaPeca.NoEmail, j.Peca(1).Estado);
            Assert.IsNull(j.Sexta.Mesa.PecaNaMao);
        }

        // ---------------------------------------------------------------- o chefe

        [Test]
        public void SaveSemFinal_OChefeDesiste_EAPecaFica()
        {
            var j = Jogar();
            j.Arremessar("player", "gravador");
            j.Passar(61);
            Assert.AreEqual(1, Quantos(j, Aconteceu.ChefeDesistiu));
            Assert.AreEqual(0, Quantos(j, Aconteceu.PecaPerdida));
            Assert.AreEqual(EstadoDaPeca.NoEmail, j.Peca(1).Estado);
            Assert.IsTrue(j.Peca(1).Presa);
            Assert.IsFalse(j.Caos("cursor-do-chefe").Aberto);
            Assert.IsNull(j.Sexta.PecaPerdidaPor);
        }

        [Test]
        public void ComUmFinalVisto_OChefeLeva_EAReceitaDevolve()
        {
            var j = Jogar(7);
            j.Cuidar(300);
            j.Arremessar("player", "gravador");
            j.PassarAte(() => Quantos(j, Aconteceu.PecaPerdida) == 1, 65);
            Assert.AreEqual("chefe", j.Sexta.PecaPerdidaPor);
            Assert.AreEqual(EstadoDaPeca.Nenhuma, j.Peca(1).Estado);
            j.Arremessar("player", "gravador");
            Assert.AreEqual(EstadoDaPeca.Solta, j.Peca(1).Estado);
        }

        [Test]
        public void DepoisDas16h12_OChefeDesisteDeQualquerUm()
        {
            var j = Jogar(7);
            j.Cuidar(430);
            j.Arremessar("player", "gravador");
            j.Passar(61);
            Assert.AreEqual(1, Quantos(j, Aconteceu.ChefeDesistiu));
            Assert.AreEqual(0, Quantos(j, Aconteceu.PecaPerdida));
        }

        // ---------------------------------------------------------------- a hora

        [TestCase(520, false)]
        [TestCase(560, true)]
        public void SemPecaHoje_APrimeiraReceitaValeAte550s(int segundo, bool tarde)
        {
            var j = Jogar();
            j.Cuidar(segundo);
            j.Arremessar("player", "gravador");
            Assert.AreEqual(tarde ? 1 : 0, Quantos(j, Aconteceu.TardeDemais));
            Assert.AreEqual(tarde ? 0 : 1, Quantos(j, Aconteceu.PecaSaiu));
        }

        // ---------------------------------------------------------------- os caos da combinação

        [TestCase("calculadora", "impressora", "fogo-impressora")]
        [TestCase("player", "gravador", "fogo-gravador,cursor-do-chefe")]
        [TestCase("sache", "teclado", "santinhos")]
        public void APrimeiraCombinacao_SoltaUmCaos_EOChefeSeHouver(string icone, string alvo, string caos)
        {
            var j = Jogar();
            j.PassarAte(30);
            j.Arremessar(icone, alvo);
            Assert.AreEqual(caos, Abertos(j));
        }

        [Test]
        public void ASegunda_NaoSoltaNada_ComTresAbertos([Values] bool tres)
        {
            var j = Jogar();
            j.Arremessar("calculadora", "impressora");
            j.Caos("santinhos").Abrir();
            if (tres) j.Caos("tarifa").Abrir();
            j.UmQuadro();
            var antes = j.Sexta.CaosAbertos;
            j.Arremessar("sache", "teclado");
            Assert.AreEqual(2, Quantos(j, Aconteceu.Combinou));
            // Com 2 abertos, o do final 3 que falta vem; o santinhos já estava, então é o próximo da lista.
            Assert.AreEqual(tres ? antes : antes + 1, j.Sexta.CaosAbertos);
        }

        // ---------------------------------------------------------------- a ajuda e a rede

        [Test]
        public void SemPeca_AAjudaSobeUmDegrauAs13h_14h30_E15h30()
        {
            var j = Jogar();
            j.Cuidar(266);
            Assert.AreEqual(0, j.Sexta.DegrauDaAjuda);
            Assert.IsNull(j.Sexta.PistaDe);
            j.Cuidar(367);
            Assert.AreEqual(2, j.Sexta.DegrauDaAjuda);
            j.Cuidar(440);
            var subidas = j.Diario.Where(a => a.Tipo == Aconteceu.AjudaSubiu).ToList();
            CollectionAssert.AreEqual(new[] { 1f, 2f, 3f }, subidas.Select(a => a.Valor));
            foreach (var (subida, hora) in subidas.Zip(new[] { 266.67, 366.67, 433.33 }, (a, h) => (a, h))) Assert.AreEqual(hora, subida.Hora, 0.02);
            var pista = j.Sexta.PistaDe.Combinacao[0];
            Assert.AreEqual((pista.Icone, (string)null), (subidas[0].Icone, subidas[0].Alvo));
            Assert.AreEqual((pista.Icone, pista.Alvo), (subidas[1].Icone, subidas[1].Alvo));
            Assert.AreEqual(pista.Icone, j.Sexta.IconePiscando);
            Assert.AreSame(pista, j.Sexta.PistaComAlvo);
        }

        [Test]
        public void ComPecaHoje_NaoHaAjuda()
        {
            var j = Jogar();
            j.Arremessar("player", "gravador");
            j.Cuidar(600);
            Assert.AreEqual(0, Quantos(j, Aconteceu.AjudaSubiu));
            Assert.IsNull(j.Sexta.PistaComAlvo);
        }

        [Test]
        public void SaiuUmaPeca_AAjudaParaDePiscar()
        {
            var j = Jogar();
            j.Cuidar(367);
            var icone = j.Sexta.PistaDe.Combinacao[0].Icone;
            j.Arremessar("calculadora", "impressora");
            Assert.AreEqual(icone, j.Sexta.IconePiscando, "enquanto imprime, a peça não saiu");
            Ate(j, 7, EstadoDaPeca.Solta);
            Assert.IsNull(j.Sexta.IconePiscando);
            Assert.IsNull(j.Sexta.PistaComAlvo);
            Assert.IsNotNull(j.Sexta.PistaDe, "a derrota e o save ainda a leem");
            Assert.AreEqual(2, j.Sexta.DegrauDaAjuda);
        }

        [Test]
        public void SaiuUmaPeca_SubirAjuda_NaoFazNada()
        {
            var j = Jogar();
            j.Arremessar("player", "gravador");
            j.Sexta.SubirAjuda();
            Assert.AreEqual(0, j.Sexta.DegrauDaAjuda);
            Assert.IsNull(j.Sexta.PistaDe);
        }

        [Test]
        public void APistaDaReprise_ContinuaPiscando_DepoisQueSaiUmaPeca()
        {
            var j = Jogar(1);
            j.Arremessar("player", "gravador"); // reprise: dá a pista
            var icone = j.Sexta.IconePiscando;
            Assert.IsNotNull(icone);
            j.Arremessar("calculadora", "impressora");
            Ate(j, 7, EstadoDaPeca.Solta);
            Assert.AreEqual(icone, j.Sexta.IconePiscando);
        }

        [Test]
        public void ReprisesDepoisDaPecaDaAjuda_DizAPistaDeNovo_SeOFinalDelaAindaNaoSaiu()
        {
            var j = Jogar(1);
            j.Cuidar(367);
            var pista = j.Sexta.PistaDe;
            var outro = j.Peca(pista.Id == 3 ? 4 : 3).Final.Combinacao[0];
            j.Arremessar(outro.Icone, outro.Alvo);
            j.PassarAte(j.Sexta.Hora + 1);
            Assert.IsNull(j.Sexta.IconePiscando);
            j.Arremessar("player", "gravador");
            Assert.AreEqual(1, Quantos(j, Aconteceu.DeuPista));
            Assert.AreEqual(pista.Combinacao[0].Icone, j.Sexta.IconePiscando);
        }

        // Com pista na moldura de todos os outros, a ajuda escolhe o 7, que demora a sair.
        private static Jogador ComAAjudaNoSete()
        {
            var contexto = Mundo.Contexto(1, 3, true);
            contexto.ComPista = new System.Collections.Generic.HashSet<int> { 1, 3, 4, 6 };
            return new Jogador(new Sexta(Dados(), contexto));
        }

        [Test]
        public void ARede_AgeUmaVez_EnquantoAPecaDaPistaSai()
        {
            var j = ComAAjudaNoSete();
            j.Cuidar(440);
            Assert.AreEqual(7, j.Sexta.PistaDe.Id);
            j.Arremessar("mudo", "bateria");
            Assert.AreEqual(EstadoDaPeca.Saindo, j.Peca(7).Estado);
            j.Arremessar("mudo", "bateria");
            Assert.AreEqual(EstadoDaPeca.Saindo, j.Peca(7).Estado);
            Assert.AreEqual(1, Quantos(j, Aconteceu.RedeAgiu));
            Assert.AreEqual(1, Quantos(j, Aconteceu.Errou));
        }

        [Test]
        public void DepoisDaHora_NaoHaRede_OIconeAtravessa()
        {
            var j = Jogar();
            j.Cuidar(555);
            Assert.AreEqual(3, j.Sexta.DegrauDaAjuda);
            j.Arremessar("mudo", "bateria");
            Assert.AreEqual(0, Quantos(j, Aconteceu.RedeAgiu));
            Assert.AreEqual(0, Quantos(j, Aconteceu.TardeDemais));
            Assert.AreEqual(1, Quantos(j, Aconteceu.Errou));
        }

        [Test]
        public void SubirAjuda_AdiantaSoAteOAlvo()
        {
            var j = Jogar();
            for (var i = 0; i < 3; i++) j.Sexta.SubirAjuda();
            Assert.AreEqual(2, j.Sexta.DegrauDaAjuda);
            Assert.IsNotNull(j.Sexta.PistaComAlvo);
        }

        [Test]
        public void NaUltimaAjuda_UmArremessoQualquer_DaOFinalDaPista()
        {
            var j = Jogar();
            j.Cuidar(440);
            j.Arremessar("mudo", "bateria");
            Assert.AreEqual(1, Quantos(j, Aconteceu.RedeAgiu));
            var final = j.Sexta.PistaDe.Id;
            Assert.AreEqual(final, Primeiro(j, Aconteceu.RedeAgiu).Valor);
            Assert.AreEqual(final, Primeiro(j, Aconteceu.Combinou).Valor);
            j.Cuidar(600);
            Assert.AreEqual(Desfecho.Final, j.Sexta.Desfecho);
            Assert.AreEqual(final, j.Sexta.Final.Id);
            Assert.AreEqual("mudo", j.Sexta.ReceitaDoFinal.Icone);
        }

        [Test]
        public void ARede_VemAntesDaReprise()
        {
            var j = Jogar(1);
            j.Cuidar(440);
            j.Arremessar("player", "gravador"); // receita do final 1, já visto
            Assert.AreEqual(1, Quantos(j, Aconteceu.RedeAgiu));
            Assert.AreEqual(0, Quantos(j, Aconteceu.Reprise));
        }

        [Test]
        public void ComTresFinaisVistos_NaoHaRede_OIconeAtravessa()
        {
            var j = Jogar(1, 3, 4);
            j.Cuidar(440);
            Assert.AreEqual(2, j.Sexta.DegrauDaAjuda);
            j.Arremessar("mudo", "bateria");
            Assert.AreEqual(0, Quantos(j, Aconteceu.RedeAgiu));
            Assert.AreEqual(0, Quantos(j, Aconteceu.Combinou));
            Assert.AreEqual(1, Quantos(j, Aconteceu.Errou));
        }
    }
}
