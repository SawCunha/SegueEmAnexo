using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.TestTools.Constraints;
using UnityEngine.UIElements;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace SegueEmAnexo.Testes
{
    // As janelas como num computador: uma linha da tabela "Comportamento" de desktop.md por teste, pelo Input System.
    public partial class TelaDaPartidaTestes
    {
        private JanelaDaMesa Janela(string id) => Sexta.Mesa.Ordem.Last(j => j.Id == id);
        private BotaoDaBarra NaBarra(string id) => Sexta.Mesa.Barra.Single(b => b.Id == id);
        private static Vector2 Meio(in Area area) => new Vector2(area.CentroX, area.CentroY);
        private bool Acesa(string id) => !Achar(id).Q(className: "faixa").ClassListContains("faixa--apagada");
        private bool Vermelho(string id) => Achar("barra-" + id).ClassListContains("botao-da-barra--perigo");
        private string Selo(string id)
        {
            var selo = Achar("barra-" + id).Q<Label>(className: "botao-da-barra-quantos");
            return selo.resolvedStyle.display == DisplayStyle.None || selo.resolvedStyle.scale.value.x == 0f ? "" : selo.text;
        }

        private IEnumerator Soltar()
        {
            Por(_mao, false);
            yield return Quadros(3);
        }

        private IEnumerator Clicar(Vector2 onde)
        {
            yield return Apertar(onde);
            yield return Soltar();
        }

        private IEnumerator Arrastar(Vector2 de, Vector2 ate)
        {
            yield return Apertar(de);
            yield return Levar(ate, 0.2f);
            yield return Soltar();
        }

        private IEnumerator NaBarraClicar(string id) => Clicar(Meio(NaBarra(id).Area));

        // Um pedaço livre do título, longe das bordas e dos botões.
        private Vector2 Titulo(string id)
        {
            var janela = Janela(id);
            var a = janela.Area;
            var y = a.Y + Mathf.Max(18f, janela.Modelo.Titulo / 2f);
            for (var x = a.X + 30f; x < a.X + a.Largura - 30f; x += 10f)
                if (Sexta.Mesa.TituloEm(x, y) == janela && Sexta.Mesa.TituloEm(x + 20f, y) == janela) return new Vector2(x, y);
            Assert.Fail(id + ": título coberto.");
            return default;
        }

        private Vector2 Botao(string id, ControleDaJanela qual)
        {
            var janela = Janela(id);
            var a = janela.Area;
            for (var y = a.Y + 2f; y < a.Y + 60f; y += 2f)
                for (var x = a.X + 2f; x < a.X + a.Largura; x += 2f)
                    if (Mesa.ControleEm(janela, x, y) == qual && Mesa.ControleEm(janela, x + 8f, y + 8f) == qual) return new Vector2(x + 8f, y + 8f);
            Assert.Fail($"{id} não tem {qual}.");
            return default;
        }

        private void Desenhada(string id)
        {
            var (desenho, area) = (Achar(id), Janela(id).Area);
            var canto = Tela.Mesa.WorldToLocal(desenho.worldBound.min);
            Assert.AreEqual(area.X, canto.x, 1.5f, id);
            Assert.AreEqual(area.Y, canto.y, 1.5f, id);
            Assert.AreEqual(area.Largura, desenho.layout.width, 1.5f, id);
            Assert.AreEqual(area.Altura, desenho.layout.height, 1.5f, id);
        }

        // Sem a valsa e sem o vento, para medir; e o terminal, que começa guardado, à vista quando se pede.
        private IEnumerator Preparar(bool comTerminal = false)
        {
            Opcoes.MenosMovimento = true;
            yield return Quadros(3);
            if (!comTerminal) yield break;
            yield return NaBarraClicar("terminal");
        }

        [UnityTest]
        public IEnumerator ClicarEmQualquerPonto_TrazParaAFrente_EAcendeOTitulo()
        {
            yield return Preparar();
            Assert.AreSame(Janela("email"), Sexta.Mesa.Ativa);
            Assert.IsTrue(Acesa("email"));
            Assert.IsFalse(Acesa("chat"));
            yield return Clicar(Meio(Janela("chat").Area));
            Assert.AreSame(Janela("chat"), Sexta.Mesa.Ativa);
            Assert.IsTrue(Acesa("chat"));
            Assert.IsFalse(Acesa("email"));
            var janelas = Achar("janelas");
            Assert.Greater(janelas.IndexOf(Achar("chat")), janelas.IndexOf(Achar("email")));
        }

        [UnityTest]
        public IEnumerator PontoCobertoPorDuasJanelas_EhDaDeCima()
        {
            yield return Preparar();
            var (email, chat) = (Janela("email"), Janela("chat"));
            var titulo = Titulo("chat");
            yield return Arrastar(titulo, titulo + new Vector2(-500f, 200f));
            var ponto = new Vector2(chat.Area.X + 100f, chat.Area.Y + 200f);
            Assert.IsTrue(email.Area.Contem(ponto.x, ponto.y));
            Assert.AreSame(chat, Sexta.Mesa.JanelaEm(ponto.x, ponto.y));
            yield return Clicar(ponto);
            Assert.AreSame(chat, Sexta.Mesa.Ativa);
            yield return Clicar(new Vector2(email.Area.X + 60f, email.Area.CentroY)); // o pedaço do e-mail que sobra
            yield return Clicar(ponto);
            Assert.AreSame(email, Sexta.Mesa.Ativa);
            Assert.AreSame(email, Sexta.Mesa.JanelaEm(ponto.x, ponto.y));
        }

        [UnityTest]
        public IEnumerator Arremesso_PorCimaDeDuasJanelas_ChegaAOndeOAlvoAparece()
        {
            yield return Preparar();
            var titulo = Titulo("chat");
            yield return Arrastar(titulo, titulo + new Vector2(-300f, 0f));
            yield return Clicar(new Vector2(Janela("email").Area.X + 60f, Janela("email").Area.CentroY));
            // O e-mail fica por cima do começo do chat; o arremesso passa por ele e bate no pedaço do chat que aparece.
            var chat = Janela("chat").Area;
            var (casa, alvo) = (Casa("mudo"), new Vector2(chat.X + chat.Largura - 60f, chat.CentroY));
            Assert.AreSame(Janela("email"), Sexta.Mesa.JanelaEm(chat.X + 30f, chat.CentroY));
            var acertos = Sexta.Acertos;
            yield return Apertar(casa);
            var rumo = (alvo - casa).normalized;
            for (float inicio = Time.realtimeSinceStartup, tempo = 0f; tempo < 0.18f;)
            {
                yield return null;
                tempo = Mathf.Min(0.25f, Time.realtimeSinceStartup - inicio);
                Por(casa + rumo * (2600f * tempo), tempo < 0.18f);
            }
            yield return Ate(() => Sexta.Mesa.Icone("mudo").Estado == EstadoDoIcone.EmCasa, "o mudo de volta");
            Assert.AreEqual(1, Sexta.Arremessos);
            Assert.AreEqual(acertos + 1, Sexta.Acertos);
            Assert.AreEqual("chat", _diario.Last(a => a.Tipo == SegueEmAnexo.Aconteceu.Acertou).Alvo);
        }

        [UnityTest]
        public IEnumerator TituloArrastado_PassaPorCimaDosIcones_ESempreSobraUmPedaco()
        {
            yield return Preparar();
            var titulo = Titulo("chat");
            var clipe = Casa("clipe");
            yield return Arrastar(titulo, new Vector2(clipe.x + 10f, clipe.y - 50f));
            Assert.AreSame(Janela("chat"), Sexta.Mesa.JanelaEm(clipe.x, clipe.y), "a janela cobre o ícone");
            foreach (var longe in new[] { new Vector2(-3000f, -3000f), new Vector2(3000f, 3000f) })
            {
                yield return Arrastar(Titulo("chat"), longe);
                Titulo("chat"); // falha se nenhum pedaço ficou ao alcance
                Desenhada("chat");
            }
        }

        [UnityTest]
        public IEnumerator BordaECanto_MudamOTamanho_AteOMinimo([Values("email", "chat", "camera", "terminal")] string id)
        {
            yield return Preparar(id == "terminal");
            yield return Clicar(Titulo(id));
            var janela = Janela(id);
            var antes = janela.Area;
            var canto = new Vector2(antes.X + antes.Largura - 4f, antes.Y + antes.Altura - 4f);
            yield return Arrastar(canto, canto + new Vector2(-30f, 20f));
            Assert.AreEqual(antes.Largura - 30f, janela.Area.Largura, 1.5f);
            Assert.AreEqual(antes.Altura + 20f, janela.Area.Altura, 1.5f);
            Desenhada(id);
            var esquerda = new Vector2(janela.Area.X + 4f, janela.Area.CentroY);
            yield return Arrastar(esquerda, esquerda + new Vector2(3000f, 0f));
            Assert.AreEqual(janela.Modelo.Minimo[0], janela.Area.Largura, 0.6f);
            var baixo = new Vector2(janela.Area.CentroX, janela.Area.Y + janela.Area.Altura - 4f);
            yield return Arrastar(baixo, baixo + new Vector2(0f, -3000f));
            Assert.AreEqual(janela.Modelo.Minimo[1], janela.Area.Altura, 0.6f);
            Desenhada(id);
        }

        [UnityTest]
        public IEnumerator DoisCliquesNoTitulo_OuOBotao_Maximizam_EDeNovoVoltam([Values("email", "chat", "camera", "terminal")] string id)
        {
            yield return Preparar(id == "terminal");
            var antes = Janela(id).Area;
            var titulo = Titulo(id);
            yield return Clicar(titulo);
            yield return Clicar(titulo);
            Assert.IsTrue(Janela(id).Maximizada);
            var livre = Sexta.Mesa.Livre;
            Assert.AreEqual((livre.Largura, livre.Altura), (Janela(id).Area.Largura, Janela(id).Area.Altura));
            Desenhada(id);
            yield return new WaitForSecondsRealtime(0.6f);
            yield return Clicar(Botao(id, ControleDaJanela.Maximizar));
            Assert.IsFalse(Janela(id).Maximizada);
            Assert.AreEqual((antes.X, antes.Y, antes.Largura, antes.Altura), (Janela(id).Area.X, Janela(id).Area.Y, Janela(id).Area.Largura, Janela(id).Area.Altura));
            Desenhada(id);
        }

        [UnityTest]
        public IEnumerator Maximizada_OQueSeUsaNoPeFicaAcimaDaDoca([Values("email", "chat")] string id)
        {
            yield return Preparar();
            yield return NaBarraClicar(id);
            if (Sexta.Mesa.Ativa?.Id != id) yield return NaBarraClicar(id);
            yield return Clicar(Botao(id, ControleDaJanela.Maximizar));
            Assert.IsTrue(Janela(id).Maximizada);
            yield return Quadros(3);
            var pe = id == "email" ? Achar("email").Q(className: "enviar") : Achar("chat-conteudo");
            const float doca = 878f; // o alto dela, em Partida.uss
            Assert.LessOrEqual(Tela.Mesa.WorldToLocal(pe.worldBound.max).y, doca + 1f);
        }

        [UnityTest]
        public IEnumerator Minimizar_VaiParaABarra_EOBotaoTrazDeVolta([Values("email", "chat", "camera", "terminal")] string id)
        {
            yield return Preparar(id == "terminal");
            var antes = Janela(id).Area;
            yield return Clicar(Botao(id, ControleDaJanela.Minimizar));
            Assert.IsFalse(Janela(id).NaTela);
            Assert.AreEqual(0f, Achar(id).resolvedStyle.scale.value.x);
            Assert.IsTrue(Achar("barra-" + id).ClassListContains("botao-da-barra--minimizada"));
            yield return Escrever(1);
            Assert.AreEqual(1, Sexta.Email[0].Letras, "o teclado escreve sempre");
            yield return NaBarraClicar(id);
            Assert.AreSame(Janela(id), Sexta.Mesa.Ativa);
            Assert.AreEqual((antes.X, antes.Y), (Janela(id).Area.X, Janela(id).Area.Y));
            Desenhada(id);
        }

        [UnityTest]
        public IEnumerator Fechar_FechaEAReabrePelaBarra_EOEmailRespondeComPiada()
        {
            yield return Preparar(true);
            foreach (var id in new[] { "terminal", "chat", "camera" })
            {
                yield return Clicar(Titulo(id));
                yield return Clicar(Botao(id, ControleDaJanela.Fechar));
                Assert.IsFalse(Janela(id).Aberta, id);
                Assert.IsTrue(Achar("barra-" + id).ClassListContains("botao-da-barra--fechada"), id);
                yield return NaBarraClicar(id);
                Assert.IsTrue(Janela(id).NaTela, id);
                Desenhada(id);
            }
            yield return Clicar(Titulo("email"));
            yield return Clicar(Botao("email", ControleDaJanela.Fechar));
            Assert.IsTrue(Janela("email").NaTela);
            Assert.IsTrue(_diario.Any(a => a.Tipo == SegueEmAnexo.Aconteceu.JanelaMudou && (GestoDeJanela)(int)a.Valor == GestoDeJanela.NaoFechou));
            var piadas = Tela.Botoes.Dados.Gestos[GestoDeJanela.NaoFechou];
            Assert.IsTrue(Tela.Raiz.Query<Label>().ToList().Any(r => piadas.Contains(r.text)), "a piada aparece");
        }

        [UnityTest]
        public IEnumerator BotaoNaBarra_TrazParaAFrente_ESeJaEhAAtiva_Minimiza()
        {
            yield return Preparar();
            yield return NaBarraClicar("chat");
            Assert.AreSame(Janela("chat"), Sexta.Mesa.Ativa);
            Assert.IsTrue(Achar("barra-chat").ClassListContains("botao-da-barra--ativa"));
            yield return NaBarraClicar("chat");
            Assert.IsFalse(Janela("chat").NaTela);
        }

        [UnityTest]
        public IEnumerator CantoDireito_MostraAAreaDeTrabalho_EDeNovoDevolve()
        {
            yield return Preparar();
            var antes = Sexta.Mesa.Ordem.Where(j => j.NaTela).ToArray();
            yield return Clicar(Meio(Sexta.Mesa.MostrarAreaDeTrabalho));
            Assert.IsNull(Sexta.Mesa.DaFrente);
            Assert.IsNotNull(Janela("impressora"));
            Assert.IsTrue(Janela("impressora").NaTela);
            yield return Clicar(Meio(Sexta.Mesa.MostrarAreaDeTrabalho));
            CollectionAssert.AreEqual(antes, Sexta.Mesa.Ordem.Where(j => j.NaTela).ToArray());
        }

        [UnityTest]
        public IEnumerator IconeSoltoComCalmaNoPapel_FicaNaGrade()
        {
            yield return Preparar();
            yield return Usar("clipe", new Vector2(600f, 850f));
            var clipe = Sexta.Mesa.Icone("clipe");
            yield return Ate(() => clipe.Estado == EstadoDoIcone.EmCasa, "o clipe em casa");
            var grade = Sexta.Dados.Numeros.Mesa.Grade;
            Assert.AreEqual(0f, (clipe.CasaX - grade[0]) % grade[2], 0.01f);
            Assert.AreEqual(0f, (clipe.CasaY - grade[1]) % grade[3], 0.01f);
            Assert.Less(Mathf.Abs(clipe.X - 600f), grade[2]);
            var desenho = Tela.Mesa.WorldToLocal(Achar("icone-clipe").worldBound.position);
            Assert.AreEqual(clipe.X, desenho.x, 2f);
        }

        [UnityTest]
        public IEnumerator IconeParadoSobreOBotao_AbreAJanela_EDaParaSoltarNela()
        {
            yield return Preparar();
            yield return Clicar(Botao("chat", ControleDaJanela.Minimizar));
            yield return Apertar(Casa("mudo"));
            yield return Levar(Meio(NaBarra("chat").Area), 0.3f);
            Assert.IsFalse(Janela("chat").NaTela, "só passar não abre");
            yield return new WaitForSecondsRealtime(0.8f);
            Assert.IsTrue(Janela("chat").NaTela);
            yield return Levar(Meio(Janela("chat").Area), 0.3f);
            yield return new WaitForSecondsRealtime(0.5f);
            yield return Soltar();
            Assert.IsTrue(_diario.Any(a => a.Tipo == SegueEmAnexo.Aconteceu.NaoServiu && a.Alvo == "chat"), "o ícone foi usado na janela que abriu");
            Assert.AreEqual(0, Sexta.Arremessos);
        }

        [UnityTest]
        public IEnumerator CaosNaJanela_SeloAVista_EBotaoVermelhoEscondida()
        {
            yield return Preparar();
            Assert.IsFalse(Vermelho("chat"));
            Assert.AreEqual("", Selo("chat"));
            while (Sexta.Email.PorEscrever > 0) yield return Escrever(20);
            yield return Arremessar("player", "gravador");
            yield return AbrirOsCaos(1); // as figurinhas caem no e-mail
            yield return Ate(() => Sexta.TodosOsCaos.Single(c => c.Id == "figurinhas").Aberto, "as figurinhas");
            yield return new WaitForSecondsRealtime(0.3f);
            Assert.IsFalse(Vermelho("email"), "à vista, só o selo");
            Assert.AreNotEqual("", Selo("email"));
            yield return Clicar(Titulo("email"));
            yield return Clicar(Botao("email", ControleDaJanela.Minimizar));
            Assert.IsTrue(Vermelho("email"), "escondida, o botão inteiro");
            Assert.AreNotEqual("", Selo("email"));
        }

        [UnityTest]
        public IEnumerator AvisoDeCaos_NasceNaFrente_SemRoubarAAtiva_EOsBotoesValem()
        {
            yield return Preparar();
            yield return Arremessar("calculadora", "impressora");
            yield return AbrirOsCaos(7); // o Zé e os avisos
            yield return Ate(() => Sexta.Mesa.Ordem.Any(j => j.Id == "aviso-ciano" && j.NaTela), "os avisos");
            yield return Quadros(3);
            var janelas = Achar("janelas");
            var aviso = janelas.Children().Last(c => c.name == "aviso-ciano" && c.resolvedStyle.scale.value.x > 0f);
            Assert.Greater(janelas.IndexOf(aviso), janelas.IndexOf(Achar("email")), "o aviso nasce na frente");
            Assert.AreNotEqual("aviso-ciano", Sexta.Mesa.Ativa?.Id, "e não vira a ativa");
            Assert.AreNotEqual("", Selo("aviso-ciano"));
            Assert.IsFalse(Vermelho("aviso-ciano"));
            yield return NaBarraClicar("aviso-ciano");
            yield return NaBarraClicar("aviso-ciano");
            Assert.IsFalse(NaBarra("aviso-ciano").NaTela);
            Assert.IsTrue(Vermelho("aviso-ciano"));
        }

        [UnityTest]
        public IEnumerator ArrastarERedimensionar_NaoCriaMemoriaPorQuadro()
        {
            yield return Preparar();
            Tela.Passadas = 0; // o tempo anda aqui dentro, pouco, para o texto do relógio não mudar no meio da medida
            var chat = Janela("chat");
            foreach (var peloTitulo in new[] { true, false })
            {
                var deOnde = peloTitulo ? Titulo("chat") : new Vector2(chat.Area.X + 4f, chat.Area.CentroY);
                var passo = 0;
                Sexta.Ponteiro(deOnde.x, deOnde.y, false);
                Sexta.Passar(1f / 60f);
                Sexta.Ponteiro(deOnde.x, deOnde.y, true);
                Sexta.Passar(1f / 60f);
                void Quadro()
                {
                    passo++;
                    Sexta.Ponteiro(deOnde.x - passo % 40, deOnde.y + passo % 20, true);
                    Sexta.Passar(1f / 120f);
                    Tela.Atualizar(1f / 120f);
                }
                for (var i = 0; i < 45; i++) Quadro(); // a primeira volta prepara o que é preguiçoso
                var hora = Achar("hora") as Label;
                var minuto = hora.text;
                while (hora.text == minuto) Quadro(); // começa logo depois de o minuto virar
                Assert.That(() =>
                {
                    for (var i = 0; i < 40; i++) Quadro();
                }, Is.Not.AllocatingGCMemory());
                Sexta.Ponteiro(deOnde.x - 30f, deOnde.y, false); // solta longe de onde pegou
                Sexta.Passar(1f / 60f);
            }
            Assert.AreNotEqual(chat.Modelo.Largura, chat.Largura, "mudou de tamanho mesmo");
        }
    }
}
