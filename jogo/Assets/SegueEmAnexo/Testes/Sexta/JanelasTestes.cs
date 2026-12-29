using System;
using System.Linq;
using NUnit.Framework;

namespace SegueEmAnexo.Testes
{
    /// <summary>As janelas como num computador: a tabela "Comportamento" de area-de-trabalho.md, uma linha por vez, só com ponteiro e teclado.</summary>
    public class JanelasTestes
    {
        private static readonly string[] Comuns = { "email", "chat", "camera", "terminal" };

        private Jogador _j;
        private Mesa Mesa => _j.Sexta.Mesa;

        [SetUp]
        public void Comecar() => _j = Mundo.Jogar();

        private JanelaDaMesa Janela(string id) => Mesa.Janela(id);
        private BotaoDaBarra NaBarra(string id) => Mesa.Barra.Single(b => b.Id == id);
        private void ClicarNaBarra(string id) => _j.Clicar(NaBarra(id).Area.CentroX, NaBarra(id).Area.CentroY);
        private void MostrarAArea() => _j.Clicar(Mesa.MostrarAreaDeTrabalho.CentroX, Mesa.MostrarAreaDeTrabalho.CentroY);

        private (float x, float y) Controle(string id, ControleDaJanela qual)
        {
            var a = Janela(id).Area;
            for (var y = a.Y + 2; y < a.Y + 60; y += 2)
                for (var x = a.X + 2; x < a.X + a.Largura; x += 2)
                    if (Mesa.ControleEm(Janela(id), x, y) == qual && Mesa.ControleEm(Janela(id), x + 8, y + 8) == qual) return (x + 8, y + 8);
            throw new InvalidOperationException($"{id} não tem {qual}.");
        }

        private void Acionar(string id, ControleDaJanela qual)
        {
            var (x, y) = Controle(id, qual);
            _j.Clicar(x, y);
        }

        private GestoDeJanela[] Gestos => _j.Diario.Where(a => a.Tipo == Aconteceu.JanelaMudou).Select(a => (GestoDeJanela)(int)a.Valor).ToArray();

        private void Titulo(string id, out float x, out float y)
        {
            var a = Janela(id).Area;
            for (x = a.X + 10; x < a.X + a.Largura; x += 5)
            {
                y = a.Y + Janela(id).Modelo.Titulo / 2;
                if (Mesa.TituloEm(x, y) == Janela(id) && Mesa.TituloEm(x + 20, y) == Janela(id)) return;
            }
            throw new InvalidOperationException(id + ": título coberto.");
        }

        // ---------------------------------------------------------------- lugar livre

        [Test]
        public void Janela_VaiPorCimaDosIcones_EOCliqueEhDela()
        {
            var clipe = _j.Icone("clipe");
            Titulo("chat", out var x, out var y);
            _j.Apertar(x, y);
            _j.Levar(x - Janela("chat").X + 20, y + 40, 0.2f);
            _j.Soltar();
            Assert.AreEqual(20, Janela("chat").X, 1f);
            Assert.AreSame(Janela("chat"), Mesa.JanelaEm(clipe.X, clipe.Y));
            _j.Clicar(clipe.X, clipe.Y);
            Assert.IsFalse(_j.Diario.Any(a => a.Tipo == Aconteceu.Pegou), "o ícone está atrás da janela");
            Acionar("chat", ControleDaJanela.Minimizar);
            _j.Clicar(clipe.X, clipe.Y);
            Assert.IsTrue(_j.Diario.Any(a => a.Tipo == Aconteceu.Pegou));
        }

        [Test]
        public void Tamanho_MudaPelaBordaEPeloCanto_AteOMinimo([ValueSource(nameof(Comuns))] string id)
        {
            var janela = Janela(id);
            MostrarAArea();
            ClicarNaBarra(id);
            var antes = janela.Area;
            // Canto de baixo, à direita: cresce para fora.
            Puxar(antes.X + antes.Largura - 3, antes.Y + antes.Altura - 3, 15, -20);
            Assert.AreEqual((antes.Largura + 15, antes.Altura - 20), (janela.Area.Largura, janela.Area.Altura));
            Assert.AreEqual((antes.X, antes.Y), (janela.Area.X, janela.Area.Y));
            // Borda da esquerda, muito para dentro: para no mínimo, e a direita não sai do lugar.
            var direita = janela.Area.X + janela.Area.Largura;
            Puxar(janela.Area.X + 3, janela.Area.CentroY, 3000, 50);
            Assert.AreEqual(janela.Modelo.Minimo[0], janela.Area.Largura, 0.1f);
            Assert.AreEqual(direita, janela.Area.X + janela.Area.Largura, 0.1f);
            Assert.AreEqual(antes.Altura - 20, janela.Area.Altura, 0.1f, "de lado, a altura não muda");
            // Com letra grande, o mínimo é o tamanho em que ela nasce.
            Mesa.EscalaDoTexto = 1.5f;
            Assert.AreEqual(janela.Modelo.Largura, janela.Area.Largura, 0.1f);
            Assert.AreEqual(janela.Modelo.Altura, janela.Area.Altura, 0.1f);
        }

        private void Puxar(float x, float y, float dx, float dy)
        {
            _j.Apertar(x, y);
            Assert.AreNotEqual(Borda.Nenhuma, Mesa.BordaNaMao, $"{x}, {y}");
            _j.Levar(x + dx, y + dy, 0.2f);
            _j.Soltar();
        }

        // ---------------------------------------------------------------- minimizar, maximizar, fechar

        [Test]
        public void Minimizar_GuardaNaBarra_EOBotaoTrazDeVolta([ValueSource(nameof(Comuns))] string id)
        {
            var antes = Janela(id).Area;
            Acionar(id, ControleDaJanela.Minimizar);
            Assert.IsFalse(Janela(id).NaTela);
            Assert.IsTrue(NaBarra(id).Aparece);
            Assert.AreNotSame(Janela(id), Mesa.JanelaEm(antes.CentroX, antes.CentroY));
            _j.Tecla();
            _j.Passar(0.1);
            Assert.AreEqual(1, _j.Sexta.Email[0].Letras, "o teclado escreve até com o e-mail guardado");
            ClicarNaBarra(id);
            Assert.AreSame(Janela(id), Mesa.Ativa);
            Assert.AreEqual((antes.X, antes.Y, antes.Largura), (Janela(id).Area.X, Janela(id).Area.Y, Janela(id).Area.Largura));
        }

        [Test]
        public void BotaoDaBarra_TrazParaAFrente_ESeJaEhAAtiva_Minimiza()
        {
            Assert.AreSame(Janela("email"), Mesa.Ativa);
            ClicarNaBarra("chat");
            Assert.AreSame(Janela("chat"), Mesa.Ativa);
            ClicarNaBarra("chat");
            Assert.IsFalse(Janela("chat").NaTela);
            Assert.AreSame(Janela("email"), Mesa.Ativa, "a seguinte da pilha assume");
            // Atrás de uma janela que só a tela conhece, ela não é a ativa: o botão a traz.
            Mesa.FrenteDeFora = Mesa.NovaFrente();
            ClicarNaBarra("email");
            Assert.IsTrue(Janela("email").NaTela);
            Assert.AreSame(Janela("email"), Mesa.Ativa);
        }

        [Test]
        public void Maximizar_OcupaAAreaLivre_EDeNovoVolta([ValueSource(nameof(Comuns))] string id, [Values] bool peloTitulo)
        {
            var antes = Janela(id).Area;
            Alternar();
            var livre = Mesa.Livre;
            var cheia = Janela(id).Area;
            Assert.AreEqual((livre.X, livre.Y, livre.Largura, livre.Altura), (cheia.X, cheia.Y, cheia.Largura, cheia.Altura));
            _j.Passar(1);
            Alternar();
            Assert.AreEqual((antes.X, antes.Y, antes.Largura, antes.Altura), (Janela(id).Area.X, Janela(id).Area.Y, Janela(id).Area.Largura, Janela(id).Area.Altura));
            CollectionAssert.AreEqual(new[] { GestoDeJanela.Maximizou, GestoDeJanela.Restaurou }, Gestos);

            void Alternar()
            {
                if (!peloTitulo)
                {
                    Acionar(id, ControleDaJanela.Maximizar);
                    return;
                }
                Titulo(id, out var x, out var y);
                _j.Clicar(x, y);
                _j.Passar(0.1);
                _j.Clicar(x, y);
            }
        }

        [Test]
        public void DoisCliquesDevagar_NaoMaximizam()
        {
            Titulo("email", out var x, out var y);
            _j.Clicar(x, y);
            _j.Passar(0.6);
            _j.Clicar(x, y);
            Assert.IsFalse(Janela("email").Maximizada);
        }

        [Test]
        public void Maximizada_PuxadaPeloTitulo_VoltaAoTamanhoEmbaixoDaMao()
        {
            Acionar("chat", ControleDaJanela.Maximizar);
            Titulo("chat", out _, out var y);
            _j.Apertar(1000, y);
            _j.Levar(1100, 400, 0.2f);
            Assert.AreEqual(630, Janela("chat").Area.Largura);
            Assert.AreSame(Janela("chat"), Mesa.JanelaNaMao);
            Assert.IsTrue(Janela("chat").Area.Contem(1100, 400));
            _j.Soltar();
        }

        [Test]
        public void Fechar_FechaDeVerdade_EReabrePelaBarra_MenosOEmail()
        {
            foreach (var id in new[] { "chat", "camera", "terminal" })
            {
                Acionar(id, ControleDaJanela.Fechar);
                Assert.IsFalse(Janela(id).Aberta, id);
                Assert.IsTrue(NaBarra(id).Aparece, id);
                ClicarNaBarra(id);
                Assert.AreSame(Janela(id), Mesa.Ativa, id);
            }
            Acionar("email", ControleDaJanela.Fechar);
            Assert.IsTrue(Janela("email").NaTela);
            Assert.AreEqual(GestoDeJanela.NaoFechou, Gestos.Last());
        }

        [Test]
        public void Controle_SoValeSoltandoEmCimaDele()
        {
            var (x, y) = Controle("chat", ControleDaJanela.Fechar);
            _j.Apertar(x, y);
            Assert.AreSame(Janela("chat"), Mesa.Ativa, "mas a janela vem para a frente já no apertar");
            Assert.IsNull(Mesa.JanelaNaMao, "e não se arrasta por ele");
            _j.Levar(x - 300, y + 300, 0.2f);
            _j.Soltar();
            Assert.IsTrue(Janela("chat").NaTela);
        }

        // ---------------------------------------------------------------- área de trabalho e barra

        [Test]
        public void MostrarAreaDeTrabalho_RecolheTudo_EDevolveNaMesmaOrdem()
        {
            _j.Caos("sem-ciano").Abrir();
            _j.Clicar(1880, 400);
            var ordem = Mesa.Ordem.Where(w => w.NaTela).ToArray();
            MostrarAArea();
            Assert.IsNull(Mesa.DaFrente);
            Assert.IsNull(Mesa.Ativa);
            Assert.IsTrue(Mesa.Janela("impressora").NaTela, "os alvos ficam");
            Assert.AreEqual(3, _j.Caos("sem-ciano").Quantidade, "o caos continua aberto e contando");
            Assert.IsTrue(NaBarra("aviso-ciano").Aparece);
            MostrarAArea();
            CollectionAssert.AreEqual(ordem, Mesa.Ordem.Where(w => w.NaTela));
        }

        [Test]
        public void AvisosEscondidos_VoltamTodosPeloBotao()
        {
            Assert.IsFalse(NaBarra("aviso-ciano").Aparece);
            _j.Caos("sem-ciano").Abrir();
            _j.Clicar(1880, 400);
            _j.Clicar(Janela("email").Area.X + 10, Janela("email").Area.Y + 300);
            var avisos = Mesa.Janelas.Where(w => w.Id == "aviso-ciano" && w.Aberta).ToArray();
            ClicarNaBarra("aviso-ciano");
            Assert.IsTrue(avisos.All(a => a.Frente > Janela("email").Frente));
            Assert.AreEqual(3, avisos.Length, "trazer não abre outro");
            _j.Usar("clipe", "aviso-ciano");
            Assert.IsFalse(NaBarra("aviso-ciano").Aparece, "acabou o caos, some o botão");
        }

        [Test]
        public void CaosEmJanelaGuardada_AReabre([Values] bool peloCaos)
        {
            Acionar("email", ControleDaJanela.Minimizar);
            if (peloCaos) _j.Caos("figurinhas").Abrir();
            else ClicarNaBarra("email");
            Assert.IsTrue(Janela("email").NaTela);
            Assert.AreSame(Janela("email"), Mesa.DaFrente);
        }

        [Test]
        public void Guardada_NaoEhAlvo_NaoPegaFogo_ESeJaQueimava_OFogoAbre()
        {
            _j.EscreverTudo();
            Acionar("email", ControleDaJanela.Minimizar);
            _j.Arremessar("antivirus", 788, 382);
            Assert.AreEqual(0, _j.Sexta.Acertos);
            _j.Caos("fogo-gravador").Abrir(); // vizinhas: impressora e e-mail
            _j.Passar(50);
            Assert.IsFalse(Janela("email").EmChamas, "guardada, o fogo não a acha");
            ClicarNaBarra("email");
            _j.PassarAte(() => Janela("email").EmChamas, 60);
            var vivas = _j.Sexta.Email.Vivas;
            Acionar("email", ControleDaJanela.Minimizar);
            Assert.IsFalse(Janela("email").NaTela);
            _j.Passar(0.8);
            Assert.AreEqual(vivas, _j.Sexta.Email.Vivas, "guardada, não queima");
            _j.PassarAte(() => Janela("email").NaTela, 2);
            Assert.AreEqual(GestoDeJanela.Voltou, Gestos.Last());
        }

        // ---------------------------------------------------------------- ícones

        [Test]
        public void IconeSoltoNoPapel_FicaNaGrade_EVoltaParaLaDepoisDeVoar()
        {
            var clipe = _j.Icone("clipe");
            Acionar("email", ControleDaJanela.Minimizar);
            _j.Usar("clipe", 700, 450);
            _j.PassarAte(() => clipe.Estado == EstadoDoIcone.EmCasa);
            var g = _j.Sexta.Dados.Numeros.Mesa.Grade;
            Assert.AreEqual(0, (clipe.X - g[0]) % g[2], 0.01f);
            Assert.AreEqual(0, (clipe.Y - g[1]) % g[3], 0.01f);
            Assert.Less(Math.Abs(clipe.X - 700), g[2]);
            Assert.Less(Math.Abs(clipe.Y - 450), g[3]);
            var (x, y) = (clipe.X, clipe.Y);
            Assert.AreEqual(0, _j.Sexta.Arremessos);
            _j.Arremessar("clipe", 1200, 300, 1500);
            _j.PassarAte(() => clipe.Estado == EstadoDoIcone.EmCasa);
            Assert.AreEqual((x, y), (clipe.X, clipe.Y), "a casa agora é ali");

            // Em cima de outro: fica no lugar livre mais perto.
            _j.Usar("mudo", x, y);
            _j.PassarAte(() => _j.Icone("mudo").Estado == EstadoDoIcone.EmCasa);
            Assert.AreNotEqual((x, y), (_j.Icone("mudo").X, _j.Icone("mudo").Y));
            // Solto numa janela, volta para casa.
            _j.Usar("clipe", "chat");
            _j.PassarAte(() => clipe.Estado == EstadoDoIcone.EmCasa);
            Assert.AreEqual((x, y), (clipe.X, clipe.Y));
        }

        [Test]
        public void IconeParadoNoBotaoDaBarra_AbreAJanela_EDaParaSoltarNela()
        {
            _j.Caos("figurinhas").Abrir();
            Acionar("email", ControleDaJanela.Minimizar);
            _j.PegarIcone("cooler");
            _j.Levar(NaBarra("email").Area.CentroX, NaBarra("email").Area.CentroY, 0.3f);
            Assert.IsFalse(Janela("email").NaTela, "só passar não abre");
            _j.Passar(0.6);
            Assert.IsTrue(Janela("email").NaTela);
            _j.Levar(Janela("email").Area.CentroX, Janela("email").Area.CentroY, 0.3f);
            _j.Passar(0.4);
            _j.Soltar();
            Assert.IsFalse(_j.Caos("figurinhas").Aberto);
            Assert.AreEqual(0, _j.Sexta.Arremessos);
        }

        [Test]
        public void TudoValeSoNestaSexta()
        {
            _j.Usar("clipe", 160, 700);
            Acionar("chat", ControleDaJanela.Fechar);
            var outra = Mundo.Jogar().Sexta.Mesa;
            Assert.IsTrue(outra.Janela("chat").NaTela);
            Assert.AreEqual((84f, 210f), (outra.Icone("clipe").CasaX, outra.Icone("clipe").CasaY));
        }
    }
}
