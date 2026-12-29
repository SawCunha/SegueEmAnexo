using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.TestTools.Constraints;
using UnityEngine.UIElements;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace SegueEmAnexo.Testes
{
    // Os finais 3, 4 e 6 pelo mouse: cada caos aparece, diz que ícone o resolve e some com ele.
    public partial class TelaDaPartidaTestes
    {
        private const float FaixaDosIcones = 252f; // as duas colunas da grade

        private Caos CaosDe(string id) => Sexta.TodosOsCaos.Single(c => c.Id == id);

        private IEnumerator Combinar(int final)
        {
            while (Sexta.Email.PorEscrever > 0) yield return Escrever(20);
            var receita = Peca(final).Final.Combinacao[0];
            yield return Arremessar(receita.Icone, receita.Alvo);
            Assert.IsTrue(Aconteceu(SegueEmAnexo.Aconteceu.Combinou), "a combinação");
            Assert.AreEqual(EstadoDaPeca.Solta, Peca(final).Estado);
            yield return Quadros(3);
            Assert.IsTrue(Visivel(Achar(Peca(final).Id)), "a peça");
            yield return AbrirOsCaos(final);
        }

        // A combinação solta um caos só, e o chefe: quem mede a cena cheia abre os outros do final. Abrir é interno do núcleo.
        private IEnumerator AbrirOsCaos(params int[] finais)
        {
            var abrir = typeof(Caos).GetMethod("Abrir", BindingFlags.Instance | BindingFlags.NonPublic);
            foreach (var caos in Sexta.TodosOsCaos)
                if (finais.Contains(caos.Final.Id)) abrir.Invoke(caos, null);
            yield return Quadros(3);
        }

        // Onde se mede o que há em volta da peça solta, ela não vai sozinha para o e-mail no meio do teste.
        private void PecaParada() => Sexta.Dados.Numeros.Sexta.Final.AnexaEm = 0;

        private IEnumerator Avancar(double segundos)
        {
            var ate = Sexta.Hora + segundos;
            Tela.Passadas = 20;
            yield return Ate(() => Sexta.Hora >= ate || Sexta.Acabou, "a hora", 60f);
            Tela.Passadas = 1;
            yield return Quadros(2);
        }

        private IEnumerator Resolver(Caos caos)
        {
            var uso = caos.Dados.Resolve[0];
            // Como uma pessoa: a janela do caos vem para a frente pelo botão dela na barra.
            var alvo = uso.Em == Alvo.DaPeca ? "email" : uso.Em;
            if (Sexta.Mesa.Ativa?.Id != alvo && Sexta.Mesa.Barra.Any(b => b.Id == alvo && b.Aparece)) yield return Clicar(Meio(NaBarra(alvo).Area));
            var onde = uso.Em == Alvo.DaPeca && Peca(caos.Final.Id).Estado == EstadoDaPeca.Solta
                ? new Vector2(Sexta.Mesa.AreaDa(Peca(caos.Final.Id)).CentroX, Sexta.Mesa.AreaDa(Peca(caos.Final.Id)).CentroY)
                : Centro(uso.Em == Alvo.DaPeca ? "email" : uso.Em == Alvo.JanelaEmChamas ? Sexta.Mesa.Janelas.First(j => j.EmChamas).Id : uso.Em);
            yield return Usar(uso.Icone, onde);
        }

        /// <summary>Os selos à vista, com o nome do ícone de cada um.</summary>
        private List<string> Selos() => Tela.Mesa.Query(className: "selo").ToList().Where(s => Visivel(s) && s.worldBound.width > 0f).Select(s => s.Query<Label>().Last().text).ToList();

        private string NomeDoQueResolve(string caos) => Textos.De("mesa.icone." + CaosDe(caos).Dados.Resolve[0].Icone);

        // Janela pode passar por cima dos ícones (desktop.md), mas não sair pela esquerda; o que cai e os recados não os cobrem.
        private void ConferirFaixa()
        {
            foreach (var classe in new[] { "janela-da-mesa", "placa-do-caos", "mar", "fora-dos-icones", "recado" })
                foreach (var e in Tela.Mesa.Query(className: classe).ToList().Where(e => Visivel(e) && e.worldBound.width > 0f))
                {
                    // Pelo centro, que o tranco não move: a escala passa da faixa por um instante, e o que vale é o lugar da janela.
                    var esquerda = Tela.Mesa.WorldToLocal(e.worldBound.center).x - e.layout.width / 2f;
                    var limite = classe == "fora-dos-icones" || classe == "recado" ? FaixaDosIcones : 0f;
                    Assert.GreaterOrEqual(esquerda, limite - 1f, $"{classe} {e.name} saiu do lugar.");
                }
        }

        [UnityTest]
        [Timeout(400000)]
        public IEnumerator FinaisDaE03_DoArremessoAoVideo([Values(3, 4, 6)] int final)
        {
            yield return Combinar(final);
            var vistos = new HashSet<string>();
            var resolvidos = new HashSet<string>();
            for (var acoes = 0; !Sexta.Acabou && acoes < 300; acoes++)
            {
                var peca = Peca(final);
                foreach (var caos in Sexta.TodosOsCaos.Where(c => c.Aberto && c.Final.Id == final && vistos.Add(c.Id))) CollectionAssert.Contains(Selos(), NomeDoQueResolve(caos.Id), caos.Id);
                ConferirFaixa();
                var primeiro = Sexta.TodosOsCaos.Where(c => c.Aberto).OrderByDescending(c => c.Dados.Familia == "empurra" || c.Dados.Efeito == "esconde-peca").ThenByDescending(c => c.Dados.Familia == "chefe").FirstOrDefault();
                if (primeiro != null && (peca.Estado != EstadoDaPeca.Solta || primeiro.Dados.Familia == "empurra" || peca.Enterrada))
                {
                    yield return Resolver(primeiro);
                    if (!primeiro.Aberto) resolvidos.Add(primeiro.Id);
                }
                else if (peca.Estado == EstadoDaPeca.Solta)
                {
                    // Janela coberta não recebe a peça: o e-mail vem para a frente antes.
                    if (Sexta.Mesa.Ativa?.Id != "email") yield return Clicar(Meio(NaBarra("email").Area));
                    yield return Apertar(new Vector2(Sexta.Mesa.AreaDa(peca).CentroX, Sexta.Mesa.AreaDa(peca).CentroY));
                    yield return Levar(Centro("email"), 0.2f);
                    Por(_mao, false);
                    yield return Quadros(3);
                }
                else yield return Avancar(4);
            }
            CollectionAssert.IsSubsetOf(Peca(final).Final.Caos.Select(c => c.Id), vistos);
            CollectionAssert.IsSubsetOf(Peca(final).Final.Caos.Select(c => c.Id), resolvidos);
            Assert.AreEqual(Desfecho.Final, Sexta.Desfecho);
            Assert.AreEqual(final, Sexta.Final.Id);
            var fim = _jogo.TelaDeFim;
            yield return Ate(() => fim.Agora == TelaDeFim.Parte.Video && fim.Tocador.HoraDoSom > 1.0 && fim.Tocador.Hora > 1.0, "o vídeo com som", 20f);
            Assert.IsTrue(ServicoDeSaves.Atual.JaViu(final, Modo.SemRh), "A moldura está no save.");
            yield return Ate(() => fim.Agora == TelaDeFim.Parte.Resultado, "o resultado", 45f);
            Assert.IsNotNull(fim.Raiz.Q("imagem").resolvedStyle.backgroundImage.texture, "Falta a moldura.");
        }

        [UnityTest]
        public IEnumerator Final3_CadaCaosDizOQueResolve_ESome()
        {
            yield return Combinar(3);
            yield return Avancar(4);
            CollectionAssert.IsSubsetOf(new[] { "Cooler", "cafe.exe", "Mudo" }, Selos());
            Assert.IsTrue(Visivel(Achar("placa-santinhos")));
            Assert.IsFalse(Achar("cheio").ClassListContains("cheio--alto"));
            // A briga: a janela cresce, a conversa não.
            var miolo = Tela.Conteudo.layout;
            yield return Avancar(15);
            Assert.Greater(Achar("chat").layout.width, 700f);
            // O layout é o do quadro anterior: com a sexta andando, o núcleo já cresceu mais o chat.
            Tela.Passadas = 0;
            yield return Quadros(2);
            Assert.AreEqual(Sexta.Mesa.Janela("chat").Area.Largura, Achar("chat").layout.width, 1.5f);
            Tela.Passadas = 1;
            // Presa à direita, a conversa arredonda ao pixel da tela: na janela pequena do teste, o tamanho varia um pixel com a posição.
            var pixel = Tela.Raiz.panel.visualTree.layout.width / Screen.width + 0.01f;
            Assert.AreEqual(miolo.width, Tela.Conteudo.layout.width, pixel, "O texto do chat se refez.");
            Assert.AreEqual(miolo.height, Tela.Conteudo.layout.height, pixel, "O texto do chat se refez.");
            Assert.IsTrue(Tela.Volta.Chat.Mensagens.Any(m => m.Id.StartsWith("k3")), "Ninguém brigou.");
            // Cheio de santinho, o texto não anda, e a tela diz por quê.
            Assert.IsTrue(CaosDe("santinhos").Quantidade >= 40 || CaosDe("santinhos").Quantidade > 20);
            yield return Resolver(CaosDe("santinhos"));
            Assert.IsFalse(CaosDe("santinhos").Aberto);
            Assert.IsFalse(Visivel(Achar("placa-santinhos")));
            yield return Resolver(CaosDe("briga-da-ala"));
            yield return Quadros(3);
            Assert.IsFalse(CaosDe("briga-da-ala").Aberto);
            Assert.AreEqual(Sexta.Mesa.Janela("chat").Modelo.Largura, Achar("chat").layout.width, 1.5f, "O chat não voltou ao tamanho.");
            yield return Resolver(CaosDe("audio-alto"));
            yield return Quadros(3);
            Assert.IsFalse(Visivel(Achar("player-do-audio")));
        }

        [UnityTest]
        public IEnumerator Final4_XAbreOutra_BoletoTampa_ENaviosEmpurram()
        {
            yield return Combinar(4);
            yield return Quadros(3);
            CollectionAssert.IsSubsetOf(new[] { "Clipe", "Calculadora", "Previsão" }, Selos());
            Assert.IsTrue(Visivel(Achar("placa-navios")) && Achar("mar").resolvedStyle.display == DisplayStyle.Flex);
            var quantas = CaosDe("propagandas").Quantidade;
            var frente = Sexta.Mesa.Ordem.Last(j => j.Id == "propaganda" && j.Aberta);
            yield return Apertar(new Vector2(frente.Area.X + frente.Modelo.Botao[0] + 24f, frente.Area.Y + frente.Modelo.Botao[1] + 20f));
            Por(_mao, false);
            yield return Quadros(3);
            Assert.Greater(CaosDe("propagandas").Quantidade, quantas);
            yield return Avancar(8);
            Assert.Greater(Tela.Mesa.WorldToLocal(Achar("email").worldBound.min).x, 500f, "Os navios não empurraram.");
            yield return Resolver(CaosDe("navios"));
            yield return new WaitForSecondsRealtime(1.5f);
            Assert.AreEqual(Sexta.Mesa.Janela("email").Modelo.X, Tela.Mesa.WorldToLocal(Achar("email").worldBound.min).x, 1.5f, "A maré não trouxe o e-mail.");
            Assert.AreEqual(DisplayStyle.None, Achar("mar").resolvedStyle.display);
            yield return Resolver(CaosDe("propagandas"));
            Assert.IsFalse(Tela.Mesa.Query(name: "propaganda").ToList().Any(Visivel));
            yield return Avancar(45);
            var boleto = Achar("boleto");
            Assert.GreaterOrEqual(boleto.layout.width, 1580f);
            Assert.GreaterOrEqual(Tela.Mesa.WorldToLocal(boleto.worldBound.min).x, FaixaDosIcones);
            Assert.AreEqual("R$ 163.430,40", boleto.Q<Label>(className: "boleto-valor").text);
            yield return Resolver(CaosDe("tarifa"));
            yield return Quadros(3);
            Assert.IsFalse(Visivel(boleto));
        }

        [UnityTest]
        public IEnumerator Final6_CrachasEnterram_CookieEspanta_EAlaOfflineCala()
        {
            PecaParada();
            yield return Combinar(6);
            yield return Avancar(21);
            CollectionAssert.IsSubsetOf(new[] { "Carimbo", "Cooler", "Cookie" }, Selos());
            Assert.IsTrue(Peca(6).Enterrada);
            Assert.IsTrue(Visivel(Achar("placa-crachas")));
            var barra = Achar("selo-cursor-na-lixeira").Q(className: "selo").worldBound;
            Assert.LessOrEqual(Tela.Mesa.WorldToLocal(barra.max).x, 1920f, "O aviso do chefe saiu da tela.");
            yield return Resolver(CaosDe("crachas"));
            yield return Quadros(3);
            Assert.IsFalse(Peca(6).Enterrada);
            Assert.IsFalse(Visivel(Achar("placa-crachas")));
            yield return Resolver(CaosDe("cursor-na-lixeira"));
            Assert.IsFalse(CaosDe("cursor-na-lixeira").Aberto);
            yield return Avancar(33);
            Assert.IsTrue(Sexta.AlaOffline);
            Assert.IsTrue(Tela.Mesa.Query(className: "chat-faixa--offline").ToList().Any(f => f.resolvedStyle.display == DisplayStyle.Flex));
            var falas = Tela.Volta.Chat.Versao;
            yield return Avancar(15);
            Assert.AreEqual(falas, Tela.Volta.Chat.Versao, "Offline não escreve.");
            yield return Resolver(CaosDe("folgas"));
            yield return Quadros(3);
            Assert.IsFalse(Sexta.AlaOffline);
            Assert.IsFalse(Tela.Mesa.Query(className: "chat-faixa--offline").ToList().Any(f => f.resolvedStyle.display == DisplayStyle.Flex));
        }

        [UnityTest]
        public IEnumerator DicaDoRelogio_AcendeORelogio()
        {
            ulong semente = 0; // a dica é sorteada: procura uma sexta em que ela é do final 6
            while (Sexta.Dica?.Alvo != "relogio" && semente < 40)
            {
                semente++;
                Tela.Semente = () => semente;
                _jogo.Jogar(true);
                yield return Ate(() => _jogo.Pilha.Topo == Tela, "outra sexta");
            }
            yield return Quadros(3);
            Assert.AreEqual("relogio", Sexta.Dica.Alvo);
            Assert.IsTrue(Achar("relogio").ClassListContains("relogio--alvo"));
        }

        [UnityTest]
        public IEnumerator PiorCenaDaE03_DesenharNaoCriaMemoria()
        {
            yield return AbrirTudoDaE03();
            yield return Avancar(12);
            Assert.GreaterOrEqual(Sexta.CaosAbertos, 9);
            yield return Apertar(Casa("cooler"));
            Tela.Passadas = 0;
            for (var i = 0; i < 3; i++) Tela.Atualizar(0.016f);
            Assert.That(() =>
            {
                for (var i = 0; i < 60; i++) Tela.Atualizar(0.016f);
            }, Is.Not.AllocatingGCMemory());
        }

        [UnityTest]
        public IEnumerator TextosDaE03_CabemNaMesa([Values(100, 125, 150)] int tamanho)
        {
            Opcoes.TamanhoDoTexto = tamanho;
            Opcoes.MenosMovimento = true;
            yield return AbrirTudoDaE03();
            yield return Quadros(3);
            ConferirRotulos();
            // O miolo dos avisos empilha frase, texto e selo: a soma precisa caber.
            foreach (var miolo in Tela.Mesa.Query(className: "aviso-miolo").ToList())
                foreach (var parte in miolo.Children()) Assert.LessOrEqual(parte.layout.yMax, miolo.layout.height - 4f, miolo.parent.parent.name + ": " + (parte as Label)?.text);
            foreach (var dono in Tela.Mesa.Query(className: "selo").ToList()) Assert.LessOrEqual(dono.layout.xMax, dono.parent.layout.width + 1f, "O selo passa de " + dono.parent.parent.name);
            yield return Avancar(20);
            ConferirRotulos();
            ConferirFaixa();
        }

        private IEnumerator AbrirTudoDaE03()
        {
            while (Sexta.Email.PorEscrever > 0) yield return Escrever(20);
            foreach (var final in new[] { 6, 3, 4 }) yield return Arremessar(Peca(final).Final.Combinacao[0].Icone, Peca(final).Final.Combinacao[0].Alvo);
            foreach (var final in new[] { 6, 3, 4 }) Assert.AreNotEqual(EstadoDaPeca.Nenhuma, Peca(final).Estado, "final " + final);
            yield return AbrirOsCaos(6, 3, 4);
        }
    }
}
