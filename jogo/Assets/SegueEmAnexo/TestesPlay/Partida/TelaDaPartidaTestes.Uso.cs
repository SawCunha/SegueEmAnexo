using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace SegueEmAnexo.Testes
{
    // Com o ícone na mão: a tela marca onde ele serve, a placa diz aonde levar, e o desenho de cada "Solte aqui" é alvo.
    public partial class TelaDaPartidaTestes
    {
        private Label PlacaDaMira => Achar("mira").Q<Label>(className: "mira-placa");
        private bool Marcada(string nome) => Achar(nome).Q(className: "alvo-foco").resolvedStyle.scale.value.x > 0f;
        private static string Leve(params string[] alvos) => Textos.De("mesa.mira.leve") + string.Concat(alvos.Select(a => "\n" + Textos.De("mesa.alvo." + a)));
        private Rect NaMesa(VisualElement e) => Rect.MinMaxRect(Tela.Mesa.WorldToLocal(e.worldBound.min).x, Tela.Mesa.WorldToLocal(e.worldBound.min).y,
            Tela.Mesa.WorldToLocal(e.worldBound.max).x, Tela.Mesa.WorldToLocal(e.worldBound.max).y);

        private void ConferirPlacaNaTela()
        {
            var placa = NaMesa(PlacaDaMira);
            Assert.GreaterOrEqual(placa.xMin, 0f, PlacaDaMira.text);
            Assert.LessOrEqual(placa.xMax, 1920f, PlacaDaMira.text);
            Assert.LessOrEqual(NaMesa(Achar("mira").Q(className: "mira-lugar")).yMax, 980f, "a mira entrou na barra de tarefas");
        }

        [UnityTest]
        public IEnumerator Previsao_ComOsNavios_MarcaOEstreito_ESoltaNaPlacaResolve([Values(100, 150)] int tamanho)
        {
            Opcoes.TamanhoDoTexto = tamanho;
            yield return Combinar(4);
            yield return Apertar(Casa("previsao"));
            yield return Quadros(3);
            Assert.AreEqual(Leve("estreito"), PlacaDaMira.text);
            ConferirPlacaNaTela();
            Assert.IsTrue(Marcada("estreito"));
            Assert.IsFalse(Marcada("gravador"), "só o que resolve");
            var selo = NaMesa(Achar("placa-navios").Q(className: "selo")).center;
            yield return Levar(selo, 0.3f);
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.AreEqual(Textos.De("mesa.mira.usa"), PlacaDaMira.text);
            Assert.AreEqual(Textos.De("mesa.mira.em", Textos.De("mesa.alvo.estreito")), Achar("mira").Q<Label>(className: "mira-alvo").text);
            ConferirPlacaNaTela();
            Por(selo, false);
            yield return Quadros(3);
            Assert.IsFalse(CaosDe("navios").Aberto);
        }

        [UnityTest]
        public IEnumerator Cooler_ComAsFigurinhas_MarcaOEmailEOChat()
        {
            Opcoes.TamanhoDoTexto = 150;
            yield return Combinar(1);
            yield return Apertar(Casa("cooler"));
            yield return Quadros(3);
            Assert.AreEqual(Leve("email", "chat"), PlacaDaMira.text);
            ConferirPlacaNaTela();
            Assert.IsTrue(Marcada("email") && Marcada("chat"));
            yield return Levar(Centro("chat"), 0.3f);
            yield return new WaitForSecondsRealtime(0.5f);
            Por(_mao, false);
            yield return Quadros(3);
            Assert.IsFalse(CaosDe("figurinhas").Aberto);
            Assert.IsFalse(Marcada("email") || Marcada("chat"), "sem ícone, sem marca");
        }

        [UnityTest]
        public IEnumerator IconeSemUso_Avisa_ENaoPromete()
        {
            yield return Apertar(Casa("previsao"));
            yield return Quadros(3);
            Assert.AreEqual(Textos.De("mesa.mira.sem-uso"), PlacaDaMira.text);
            ConferirPlacaNaTela();
            yield return Levar(Centro("email"), 0.3f);
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.AreEqual(Textos.De("mesa.mira.sem-uso"), PlacaDaMira.text);
            foreach (var janela in Sexta.Mesa.Janelas.Where(j => j.Aberta && j.Id != Sexta.Dica?.Alvo)) Assert.IsFalse(Marcada(janela.Id), janela.Id);
        }

        /// <summary>O selo do caos à vista: numa placa, solto ou dentro da janela da frente que resolve.</summary>
        private VisualElement SeloDe(Caos caos)
        {
            var solto = Achar("placa-" + caos.Id) ?? Achar("selo-" + caos.Id);
            var dono = solto ?? Achar("janelas").Children().Last(e => e.name == caos.Dados.Resolve[0].Em && Visivel(e));
            return dono.Query(className: "selo").ToList().Single(Visivel);
        }

        [UnityTest]
        [Timeout(300000)]
        public IEnumerator CadaSeloDesenhado_CaiNaAreaDoNucleo_EResolve([Values(1, 3, 4, 6, 7)] int final, [Values(100, 125, 150)] int tamanho)
        {
            Opcoes.TamanhoDoTexto = tamanho;
            Opcoes.MenosMovimento = true; // sem a valsa
            // Não o Combinar: a peça do final 7 ainda está saindo.
            PecaParada(); // os selos não mudam de lugar entre ler e soltar
            while (Sexta.Email.PorEscrever > 0) yield return Escrever(20);
            yield return Arremessar(Peca(final).Final.Combinacao[0].Icone, Peca(final).Final.Combinacao[0].Alvo);
            yield return AbrirOsCaos(final);
            yield return Avancar(4);
            var abertos = Sexta.TodosOsCaos.Where(c => c.Aberto).OrderByDescending(c => c.Dados.Familia == "empurra").ToList();
            Assert.AreEqual(3, abertos.Count, "os três caos do final");
            foreach (var caos in abertos)
            {
                var area = Sexta.PlacaDe(caos);
                var selo = NaMesa(SeloDe(caos));
                Assert.IsTrue(selo.xMin >= -1f && selo.xMax <= 1921f && selo.yMin >= 0f && selo.yMax <= 981f, $"{caos.Id}: selo fora da tela {selo}");
                if (area.Largura > 0f)
                {
                    var dono = Achar("placa-" + caos.Id) ?? Achar("selo-" + caos.Id);
                    var desenho = NaMesa(dono);
                    Assert.IsTrue(area.Contem(desenho.center.x, desenho.center.y), $"{caos.Id}: o desenho {desenho} saiu da área");
                    Assert.AreEqual(area.Largura, desenho.width, 2f, caos.Id);
                    Assert.AreEqual(area.Altura, desenho.height, 2f, caos.Id);
                    foreach (var parte in dono.Children().Where(p => !p.ClassListContains("triangulo")))
                    {
                        Assert.LessOrEqual(parte.layout.xMax, dono.layout.width + 1f, $"{caos.Id}: não cabe na largura");
                        Assert.IsTrue(parte.layout.yMin >= -1f && parte.layout.yMax <= dono.layout.height + 1f, $"{caos.Id}: não cabe na altura ({parte.layout} em {dono.layout.height})");
                    }
                }
                else if (caos.Id == "sem-ciano")
                {
                    var aviso = SeloDe(caos).parent;
                    var frase = aviso.Q<Label>(className: "aviso-texto");
                    var altura = frase.MeasureTextSize(frase.text, frase.layout.width, VisualElement.MeasureMode.AtMost, 0f, VisualElement.MeasureMode.Undefined).y;
                    Assert.LessOrEqual(frase.layout.y + altura, SeloDe(caos).layout.y + 6f, "o selo cobre o texto do aviso");
                    Assert.LessOrEqual(SeloDe(caos).layout.xMax, aviso.Q(className: "aviso-botao").layout.x + 12f, "o selo cobre o botão");
                }
            }
            ConferirRotulos();
            foreach (var caos in abertos)
            {
                yield return Quadros(3);
                yield return Usar(caos.Dados.Resolve[0].Icone, NaMesa(SeloDe(caos)).center);
                Assert.IsFalse(caos.Aberto, caos.Id);
                if (caos.Dados.Familia == "empurra") yield return new WaitForSecondsRealtime(1.5f); // as janelas voltam
            }
        }

        private System.Collections.Generic.List<VisualElement> Avisos() => Achar("janelas").Children().Where(e => e.name == "aviso-ciano" && Visivel(e)).ToList();
        private System.Collections.Generic.List<Label> Ditas() => Tela.Raiz.Query<Label>(className: "flutuante-texto").ToList().Where(Visivel).ToList();

        private IEnumerator FecharOAviso()
        {
            var botao = NaMesa(Avisos().Last().Q(className: "aviso-botao")).center;
            yield return Apertar(botao);
            Por(botao, false);
            yield return Quadros(3);
        }

        [UnityTest]
        [Timeout(300000)]
        public IEnumerator FecharOAviso_Responde_ChamaOSelo_EOClipeNeleResolve([Values(100, 125, 150)] int tamanho, [Values(false, true)] bool cheio)
        {
            Opcoes.TamanhoDoTexto = tamanho;
            Opcoes.MenosMovimento = cheio;
            while (Sexta.Email.PorEscrever > 0) yield return Escrever(20);
            yield return Arremessar(Peca(7).Final.Combinacao[0].Icone, Peca(7).Final.Combinacao[0].Alvo);
            yield return AbrirOsCaos(7);
            yield return Avancar(4);
            var caos = CaosDe("sem-ciano");
            if (cheio)
                for (var i = 0; caos.Quantidade < 12 && i < 20; i++) yield return FecharOAviso();
            Assert.AreEqual(cheio ? 12 : 3, caos.Quantidade);
            yield return new WaitForSecondsRealtime(2f); // as palavras de antes somem

            var clicado = Sexta.Mesa.Ordem.Last(j => j.Aberta && j.Id == "aviso-ciano");
            var desenho = Avisos().Last();
            yield return FecharOAviso();
            Assert.AreSame(clicado, Sexta.FechouEmVao);
            Assert.AreEqual(cheio ? 12 : 4, caos.Quantidade, "a regra não muda");
            var frase = Ditas().Single(l => l.text == Textos.De(cheio ? "mesa.fechar.cheio" : "mesa.fechar.veio-outro"));
            Assert.IsFalse(Ditas().Any(l => l.text == Textos.De("mesa.nada")));
            var caixa = NaMesa(frase);
            Assert.IsTrue(caixa.xMin >= 0f && caixa.xMax <= 1920f && caixa.yMin >= 0f, $"a resposta saiu da tela: {caixa}");
            Assert.IsTrue(desenho.Q(className: "selo").ClassListContains("selo--destaque"));
            if (!cheio)
            {
                Assert.AreNotSame(desenho, Avisos().Last(), "o novo nasce na frente");
                var novo = NaMesa(Avisos().Last());
                Assert.IsTrue(novo.xMin >= 0f && novo.xMax <= 1921f && novo.yMin >= 0f && novo.yMax <= 981f, $"o novo nasceu fora da vista: {novo}");
            }
            yield return new WaitForSecondsRealtime(2f);
            Assert.IsFalse(desenho.Q(className: "selo").ClassListContains("selo--destaque"), "o destaque é breve");

            foreach (var aviso in Avisos()) // os doze, com os nove textos
            {
                var texto = aviso.Q<Label>(className: "aviso-texto");
                var selo = aviso.Q(className: "selo").layout;
                var altura = texto.MeasureTextSize(texto.text, texto.layout.width, VisualElement.MeasureMode.AtMost, 0f, VisualElement.MeasureMode.Undefined).y;
                Assert.LessOrEqual(texto.layout.y + altura, selo.y + 6f, $"o selo cobre o texto: {texto.text}");
                Assert.LessOrEqual(selo.xMax, aviso.Q(className: "aviso-botao").layout.x + 12f, "o selo cobre o botão");
            }

            yield return Usar("clipe", NaMesa(Avisos().Last().Q(className: "selo")).center);
            Assert.IsFalse(caos.Aberto);
        }

        [UnityTest]
        public IEnumerator PrimeiraSexta_IconeDaDica_NaoSeDizSemUso_ESoDepoisDelaVolta()
        {
            Assert.AreEqual(1, Sexta.Contexto.Numero);
            var icone = Sexta.Dica.Icone;
            Assert.AreEqual("calculadora", icone, "a dica da semente 1");
            yield return Apertar(Casa(icone));
            yield return Quadros(3);
            Assert.IsFalse(Visivel(PlacaDaMira), PlacaDaMira.text);
            yield return Levar(Centro("email"), 0.3f);
            yield return new WaitForSecondsRealtime(0.5f);
            Assert.IsFalse(Visivel(PlacaDaMira), PlacaDaMira.text);
            Por(_mao, false);
            yield return Ate(() => Sexta.Mesa.Icone(icone).Estado == EstadoDoIcone.EmCasa, icone + " de volta");

            yield return Arremessar(icone, "chat"); // o primeiro arremesso encerra a dica
            Assert.IsNull(Sexta.Dica);
            yield return Apertar(Casa(icone));
            yield return Quadros(3);
            Assert.IsTrue(Visivel(PlacaDaMira));
            Assert.AreEqual(Textos.De("mesa.mira.sem-uso"), PlacaDaMira.text);
            Por(_mao, false);
            yield return Quadros(3);
        }

        [UnityTest]
        public IEnumerator XDaPropaganda_RespondeComoOFechar()
        {
            yield return Combinar(4);
            yield return Quadros(3);
            var caos = CaosDe("propagandas");
            var quantas = caos.Quantidade;
            var frente = Sexta.Mesa.Ordem.Last(j => j.Id == "propaganda" && j.Aberta);
            var desenho = Achar("janelas").Children().Last(e => e.name == "propaganda" && Visivel(e));
            yield return Apertar(new Vector2(frente.Area.X + frente.Modelo.Botao[0] + 24f, frente.Area.Y + frente.Modelo.Botao[1] + 20f));
            Por(_mao, false);
            yield return Quadros(3);
            Assert.AreSame(frente, Sexta.FechouEmVao);
            Assert.AreEqual(quantas + 1, caos.Quantidade);
            Assert.AreEqual(1, Ditas().Count(l => l.text == Textos.De("mesa.fechar.veio-outro")));
            Assert.IsFalse(Ditas().Any(l => l.text == Textos.De("mesa.nada")));
            Assert.IsTrue(desenho.Q(className: "selo").ClassListContains("selo--destaque"));
        }
    }
}
