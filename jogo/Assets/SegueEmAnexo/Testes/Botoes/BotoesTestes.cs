using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace SegueEmAnexo.Testes
{
    /// <summary>Os botões do sistema: o que está em botoes.json, a insistência, e a promessa de nunca mexer na sexta.</summary>
    public class BotoesTestes
    {
        // Todo botão, menu ou indicador da área de trabalho. O ⏸ não entra: é a pausa de verdade.
        private static readonly string[] Pedidos =
        {
            "tremos", "arquivo", "editar", "exibir", "reclamar", "janela", "outra-janela", "ajuda", "ontem",
            "comecar", "atualizado", "cara", "travamento", "termometro", "bateria", "relogio",
            "bolinhas", "enviar", "para", "assunto", "anexo",
            "chat-minimizar", "chat-maximizar", "chat-fechar", "anuncio", "camera",
            "gravador", "planilha", "teclado", "impressora", "estreito", "ze", "terminal"
        };

        private static string Json() => Resources.Load<TextAsset>("Dados/botoes").text;
        private static DadosDosBotoes Dados() => DadosDosBotoes.Ler(Json());

        [Test]
        public void TodoBotaoDaTela_TemTresPassosOuMais_ETextos()
        {
            var dados = Dados(); // ler já confere campos, tipos e referências
            CollectionAssert.AreEquivalent(Pedidos, dados.Botoes.Select(b => b.Id));
            Assert.LessOrEqual(dados.JanelinhasAbertas, 3);
            foreach (var botao in dados.Botoes)
            {
                Assert.GreaterOrEqual(botao.Passos.Count, 3, botao.Id);
                // Insistir muda mesmo a resposta: nenhum passo repete outro.
                CollectionAssert.AllItemsAreUnique(botao.Passos.Select(p => string.Join("|", Textos(p))), botao.Id);
            }
        }

        [Test]
        public void HaDeTudo_EAlgumasRespostasConversam()
        {
            var dados = Dados();
            var todas = dados.Botoes.SelectMany(DadosDosBotoes.Todas).ToList();
            foreach (TipoDeResposta tipo in Enum.GetValues(typeof(TipoDeResposta))) Assert.GreaterOrEqual(todas.Count(r => r.Tipo == tipo), 5, tipo.ToString());
            foreach (Movimento como in Enum.GetValues(typeof(Movimento))) Assert.IsTrue(todas.Any(r => r.Efeito?.Como == como), como.ToString());
            Assert.GreaterOrEqual(dados.Botoes.Sum(b => b.Conversas.Count), 5);
        }

        [Test]
        public void Janela_NaoEhEmpurradaPorEfeito()
        {
            // A posição da janela é do núcleo: o desenho dela não pode andar para um lado enquanto a colisão fica.
            foreach (var resposta in Dados().Botoes.SelectMany(DadosDosBotoes.Todas).Where(r => r.Efeito != null))
                if (new[] { "#email", "#chat", "#camera", "#impressora", "#gravador", "#terminal" }.Contains(resposta.Efeito.Em))
                    Assert.IsFalse(resposta.Efeito.Como == Movimento.Pular || resposta.Efeito.Como == Movimento.Passear, resposta.Efeito.Em);
        }

        [Test]
        public void Imagens_Existem()
        {
            foreach (var nome in Dados().Botoes.SelectMany(DadosDosBotoes.Todas).Select(r => r.Imagem).Where(i => i != null)) Assert.IsNotNull(Resources.Load<Texture2D>("Partida/" + nome), nome);
        }

        [Test]
        public void Textos_SaoCurtos_ENaoFingemDefeitoNemPedemNada()
        {
            var proibidas = new[] { "erro", "senha", "vírus", "urgente", "cpf", "cartão", "pix", "chefe", "arremess", "final " };
            foreach (var botao in Dados().Botoes)
                foreach (var texto in DadosDosBotoes.Todas(botao).SelectMany(Textos))
                {
                    Assert.LessOrEqual(texto.Length, 115, texto);
                    foreach (var palavra in proibidas) StringAssert.DoesNotContain(palavra, texto.ToLowerInvariant(), botao.Id);
                }
        }

        [Test]
        public void Insistir_AndaUmPasso_ENoFimRecomeca()
        {
            var dados = Dados();
            var respostas = new RespostasDosBotoes(dados, new Sorteio(1));
            var passos = dados.Botao("chat-fechar").Passos;
            for (var i = 0; i < passos.Count * 2; i++) Assert.AreSame(passos[i % passos.Count], respostas.Clicar("chat-fechar"));
            Assert.AreEqual(passos.Count * 2, respostas.Cliques("chat-fechar"));
        }

        [Test]
        public void Conversa_VemUmaVez_DepoisDoOutroBotao_ENaoGastaOPasso()
        {
            var dados = Dados();
            var respostas = new RespostasDosBotoes(dados, new Sorteio(1));
            var arquivo = dados.Botao("arquivo");
            Assert.AreSame(arquivo.Passos[0], respostas.Clicar("arquivo"));
            respostas.Clicar("reclamar");
            Assert.AreSame(arquivo.Conversas[0].Resposta, respostas.Clicar("arquivo"));
            Assert.AreSame(arquivo.Passos[1], respostas.Clicar("arquivo"));
        }

        [Test]
        public void Protocolo_EhOMesmoEmTodoLugar()
        {
            var respostas = new RespostasDosBotoes(Dados(), new Sorteio(7));
            var numero = respostas.Escrever("{protocolo}");
            Assert.That(int.Parse(numero), Is.InRange(1000, 9999));
            Assert.AreEqual($"Protocolo {numero} responde", respostas.Escrever("Protocolo {protocolo} responde"));
        }

        [TestCase("\"cliqueAnda\": 8", "\"cliqueAnda\": 0")]
        [TestCase("\"depoisDe\": \"reclamar\"", "\"depoisDe\": \"ninguem\"")]
        [TestCase("\"tipo\": \"menu\"", "\"tipo\": \"janela\"")]
        [TestCase("\"id\": \"arquivo\"", "\"id\": \"tremos\"")]
        [TestCase("\"fala\": \"Ui. De novo.\"", "\"fala\": \"\"")]
        public void DadoErrado_EhErroAoAbrir(string de, string para)
        {
            var json = Json();
            StringAssert.Contains(de, json);
            Assert.Throws<FormatException>(() => DadosDosBotoes.Ler(json.Replace(de, para)));
        }

        [Test]
        public void ClicarEmTudo_NaoMudaASexta([Values(1ul, 7ul, 42ul)] ulong semente)
        {
            Assert.AreEqual(Jogar(semente, false), Jogar(semente, true));
        }

        /// <summary>A mesma sexta, com o final 1 pelo meio. Com cliques, cada botão é apertado no lugar dele várias vezes, e a resposta é pedida.</summary>
        private static string Jogar(ulong semente, bool clica)
        {
            var j = Mundo.JogarComAtualizacao(semente);
            var dados = Dados();
            var respostas = new RespostasDosBotoes(dados, new Sorteio(~semente));
            // Onde cada um fica no palco, na ordem de Pedidos.
            var lugares = new (float x, float y)[]
            {
                (58, 20), (160, 20), (255, 20), (341, 20), (444, 20), (552, 20), (677, 20), (803, 20), (1675, 20),
                (110, 1045), (324, 1046), (500, 1045), (940, 1045), (1380, 1045), (1555, 1045), (1784, 1045),
                (434, 93), (1106, 658), (600, 162), (575, 219), (519, 660),
                (1765, 89), (1819, 89), (1873, 89), (1476, 638), (1594, 702),
                (400, 950), (500, 946), (616, 938), (770, 924), (940, 936), (1074, 938), (490, 806)
            };
            Assert.AreEqual(Pedidos.Length, lugares.Length);
            j.Escreve = 4;
            var qual = 0;
            for (var hora = 1.0; hora < 600 && !j.Sexta.Acabou; hora += 1)
            {
                j.PassarAte(hora);
                if (hora == 100)
                {
                    j.Arremessar("player", "gravador");
                    continue;
                }
                var (x, y) = lugares[qual % lugares.Length];
                var id = Pedidos[qual++ % Pedidos.Length];
                // Um aviso do jogo por cima leva o clique, como na tela.
                if (!clica || j.Sexta.Atualizacao.Aberta || j.Sexta.Mesa.Janelas.Any(w => w.Aberta && w.Modelo.Botao != null && w.Area.Contem(x, y))) continue;
                j.Apertar(x, y);
                j.Soltar();
                Assert.IsNotNull(respostas.Clicar(id));
            }
            // O lugar das janelas fica de fora: apertar um título com o Zé valsando já segura a janela, com ou sem botões.
            var diario = string.Join("\n", j.Diario.Select(a => $"{a} {a.DaAtualizacao.Tipo}"));
            var janelas = string.Join(" ", j.Sexta.Mesa.Janelas.Select(w => $"{w.Id} {w.Aberta} {w.EmChamas}"));
            return Mundo.Retrato(j.Sexta, Array.Empty<Acontecimento>()) + "\n" + j.Sexta.Arremessos + " " + j.Sexta.Acertos + " " + j.Sexta.Resolvidos + "\n" + janelas + "\n" + diario;
        }

        private static IEnumerable<string> Textos(RespostaDoBotao r)
        {
            var textos = new List<string> { r.Titulo, r.Texto, r.Fala, r.Troca?.Texto, r.Enviar };
            if (r.Itens != null) textos.AddRange(r.Itens.Select(i => i.Texto));
            if (r.Recusas != null) textos.AddRange(r.Recusas);
            if (r.Trechos != null) textos.AddRange(r.Trechos.Select(t => t.Texto));
            if (r.Campos != null) textos.AddRange(r.Campos.SelectMany(c => c.Opcoes.Append(c.Rotulo)));
            return textos.Where(t => t != null);
        }
    }
}
