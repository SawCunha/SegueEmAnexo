using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using NUnit.Framework;
using UnityEngine;

namespace SegueEmAnexo.Testes
{
    /// <summary>camera.json contra as peças que existem em Resources/Ala.</summary>
    public class PecasDaAlaTestes
    {
        private static string Texto() => Resources.Load<TextAsset>("Dados/camera").text;
        private static DadosDaCamera Dados() => DadosDaCamera.Ler(Texto());
        private static PecasDaAla Pecas() => PecasDaAla.Ler(Resources.Load<TextAsset>("Ala/pecas").text);

        [Test]
        public void TodaPecaTemImagem_DoTamanhoCerto()
        {
            var pecas = Pecas();
            Assert.AreEqual(154, pecas.Caminhos().Count());
            foreach (var pasta in pecas.Pecas)
                foreach (var peca in pasta.Value)
                {
                    var imagem = Resources.Load<Texture2D>(PecasDaAla.CaminhoDe(pasta.Key, peca.Key));
                    Assert.IsNotNull(imagem, $"{pasta.Key}/{peca.Key}");
                    Assert.AreEqual(peca.Value.Tamanho[0], imagem.width, peca.Key);
                    Assert.AreEqual(peca.Value.Tamanho[1], imagem.height, peca.Key);
                    Assert.AreEqual(0, imagem.width % 4 + imagem.height % 4, peca.Key); // senão entra sem compressão
                }
        }

        [Test]
        public void TodaPoseUsaLugarEPecaQueExistem()
        {
            var pecas = Pecas();
            foreach (var par in Dados().Poses)
            {
                var id = Ala.IdDe(par.Key);
                var lugares = pecas.Elenco[id].Ordem.ToDictionary(l => l.Lugar);
                foreach (var pose in par.Value)
                {
                    var onde = $"{id}, {pose.Key}";
                    foreach (var troca in pose.Value.Pecas ?? new Dictionary<string, string>())
                    {
                        Assert.IsTrue(lugares.ContainsKey(troca.Key), $"{onde}: {troca.Key}");
                        if (troca.Value != null) CollectionAssert.Contains(lugares[troca.Key].Opcoes, troca.Value, onde);
                    }
                    foreach (var lugar in (pose.Value.Giros ?? new Dictionary<string, GiroDaPeca>()).Keys) Assert.IsTrue(lugares.ContainsKey(lugar), $"{onde}: {lugar}");
                    if (pose.Value.Sinal != null) Assert.IsTrue(pecas.Pecas[PecasDaAla.Sala].ContainsKey(pose.Value.Sinal.Peca), onde);
                }
                foreach (var lugar in lugares.Values)
                    foreach (var opcao in lugar.Opcoes) Assert.IsTrue(pecas.Pecas[id].ContainsKey(opcao), $"{id}: {opcao}");
            }
        }

        // O desenho mexe em lugares pelo nome: cada movimento só pode ser usado por quem tem o lugar.
        [Test]
        public void CadaMovimentoSoVaiParaQuemTemOLugar()
        {
            var pede = new Dictionary<MovimentoDaPose, string[]>
            {
                { MovimentoDaPose.Nenhum, new string[0] }, { MovimentoDaPose.Pisca, new[] { "olhos" } }, { MovimentoDaPose.Treme, new string[0] },
                { MovimentoDaPose.Pula, new[] { "corpo", "cabeca" } }, { MovimentoDaPose.Corre, new[] { "corpo", "pernas" } }, { MovimentoDaPose.Cochila, new[] { "cabeca" } },
                { MovimentoDaPose.Mastiga, new[] { "boca", "samambaia" } }, { MovimentoDaPose.Anota, new[] { "braco_E" } }, { MovimentoDaPose.AnotaRapido, new[] { "braco_E" } },
                { MovimentoDaPose.Acena, new[] { "braco_E" } }, { MovimentoDaPose.Mostra, new[] { "braco_E", "brilho" } }, { MovimentoDaPose.Puxa, new[] { "braco_E", "corpo" } },
                { MovimentoDaPose.Esquenta, new[] { "braco_D" } }, { MovimentoDaPose.Concorda, new[] { "cabeca" } }, { MovimentoDaPose.Digita, new[] { "braco_E", "braco_D" } }
            };
            var pecas = Pecas();
            foreach (var par in Dados().Poses)
            {
                var ordem = pecas.Elenco[Ala.IdDe(par.Key)].Ordem;
                foreach (var pose in par.Value)
                    foreach (var lugar in pede[pose.Value.Mov]) Assert.IsTrue(ordem.Any(l => l.Lugar == lugar), $"{par.Key}, {pose.Key}: {lugar}");
                Assert.AreEqual("olhos_base", ordem.Single(l => l.Lugar == "olhos").Opcoes[0]); // é como o desenho sabe se dá para piscar
            }
        }

        [Test]
        public void OsOlhosDaFichaEstaoOndeAPecaEsta()
        {
            var pecas = Pecas();
            foreach (var par in Dados().Pessoas)
            {
                var corpo = pecas.Elenco[Ala.IdDe(par.Key)];
                float x = corpo.Posicao[0], y = corpo.Posicao[1];
                for (var l = corpo.Ordem.Single(o => o.Lugar == "olhos"); l != null; l = corpo.Ordem.SingleOrDefault(o => o.Lugar == l.Pai))
                {
                    x += l.Pos[0];
                    y += l.Pos[1];
                }
                Assert.AreEqual(x, par.Value.Olhos[0], 1f, par.Key.ToString());
                Assert.AreEqual(y, par.Value.Olhos[1], 1f, par.Key.ToString());
            }
        }

        [Test]
        public void NenhumNomeDeCampoErrado()
        {
            var rigido = new JsonSerializerSettings { MissingMemberHandling = MissingMemberHandling.Error, Converters = { new StringEnumConverter() } };
            Assert.DoesNotThrow(() => JsonConvert.DeserializeObject<DadosDaCamera>(Texto(), rigido));
        }

        [TestCase("\"outros\": \"parado\"", "\"outros\": \"paradu\"")]
        [TestCase("\"olhar\": \"tv\"", "\"olhar\": \"radio\"")]
        [TestCase("\"quando\": \"errou\"", "\"quando\": \"acertou\"")]
        [TestCase("\"dura\": 1.6, \"puxa\": \"susto\"", "\"puxa\": \"susto\"")]
        public void DadoErradoEAvisadoAoAbrir(string certo, string errado)
        {
            StringAssert.Contains(certo, Texto());
            Assert.Throws<FormatException>(() => DadosDaCamera.Ler(Texto().Replace(certo, errado)));
        }

        [Test]
        public void ACameraMontaTodasAsPecas_ETodaPoseDesenha()
        {
            var dados = Dados();
            var camera = new CameraDaAla(dados, Pecas());
            var ala = new Ala(dados, new SorteioDoEnfeite(1u));
            var situacao = new SituacaoDaAla { Modo = Modo.ComRh, Hora = 15f, ChefePuxando = true };
            foreach (SistemaAtualizando sistema in Enum.GetValues(typeof(SistemaAtualizando)))
            {
                situacao.Atualizando = sistema;
                for (var i = 0; i < 400; i++)
                {
                    situacao.Fogo = i > 200 ? FogoDaAla.NaCamera : FogoDaAla.Longe;
                    ala.Passar(1f / 60f, situacao, null);
                    camera.Mostrar(ala, 1f / 60f);
                }
            }
            Assert.AreEqual(610f, camera.style.width.value.value);
        }
    }
}
