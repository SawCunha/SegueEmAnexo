using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace SegueEmAnexo.Testes
{
    /// <summary>O que o chat e o som fazem com os caos dos finais 3, 4 e 6.</summary>
    public class ChatESomDaE03Testes
    {
        private Jogador _j;
        private Chat _chat;
        private EscolhaDeSons _som;
        private readonly List<string> _tocou = new List<string>();
        private readonly List<string> _abrir = new List<string>();

        // A combinação solta um caos só: os outros deste teste abrem no mesmo quadro, e o chat e o som os ouvem.
        private void Abrir(string id)
        {
            _abrir.Add(id);
            _j.UmQuadro();
        }

        [SetUp]
        public void Comecar()
        {
            _tocou.Clear();
            _abrir.Clear();
            _j = new Jogador(new Sexta(Mundo.SemAtualizacao(LeitorDaPartida.Ler()), Mundo.Contexto(1, 3, true)));
            _chat = new Chat(LeitorDaPartida.LerChat(), _j.Sexta, new MemoriaDoChat());
            _som = new EscolhaDeSons(CatalogoDeSons.Ler(Resources.Load<TextAsset>("Dados/sons").text), Mixagem.Ler(Resources.Load<TextAsset>("Dados/mixagem").text), 1);
            _j.AoPassar = () =>
            {
                foreach (var id in _abrir) _j.Caos(id).Abrir();
                _abrir.Clear();
                _chat.Passar(1f / 120);
                _som.Passar(_j.Sexta, 1f / 120);
                foreach (var pedido in _som.Pedidos) _tocou.Add(pedido.Som.Nome);
            };
        }

        [Test]
        public void AlaOffline_NinguemEscreve_NemRespondeAoToezim_EDepoisVolta()
        {
            _j.Arremessar("previsao", "relogio");
            _j.PassarAte(() => _j.Sexta.AlaOffline);
            var antes = _chat.Versao;
            _j.Passar(30);
            Assert.IsTrue(_j.Sexta.AlaOffline);
            Assert.AreEqual(antes, _chat.Versao);
            Assert.IsFalse(_chat.PodeResponder);
            _j.Resolver(_j.Caos("folgas"));
            _j.Passar(40);
            Assert.Greater(_chat.Versao, antes);
        }

        [Test]
        public void Briga_ComecaLogo_ETemAlguemFalandoEnquantoDura()
        {
            _j.Arremessar("sache", "teclado");
            Abrir("briga-da-ala");
            _j.Passar(45);
            Assert.GreaterOrEqual(_chat.Mensagens.Count(m => m.Id.StartsWith("k3")), 3, string.Join(" ", _chat.Mensagens.Select(m => m.Id)));
        }

        [TestCase("sache", "teclado", "ea01")]
        [TestCase("carimbo", "estreito", "ea02")]
        [TestCase("previsao", "relogio", "ea03")]
        [TestCase("cookie", "teclado", "ea04")]
        public void ArremessoCerto_TemFalaPropria(string icone, string alvo, string fala)
        {
            _j.Passar(15);
            _j.Arremessar(icone, alvo);
            _j.Passar(7);
            Assert.IsTrue(_chat.Mensagens.Any(m => m.Id == fala), string.Join(" ", _chat.Mensagens.Select(m => m.Id)));
        }

        [Test]
        public void AudioAlto_CalaOsAlarmes_EBaixaAMusica([Values] bool comAudio)
        {
            _j.Arremessar("sache", "teclado");
            Abrir("audio-alto");
            if (!comAudio) _j.Resolver(_j.Caos("audio-alto"));
            _j.PassarAte(() => _j.Sexta.Travamento >= 87, 300);
            _j.Passar(2);
            Assert.AreEqual(comAudio, _j.Sexta.AvisosAbafados);
            Assert.AreEqual(!comAudio, _tocou.Contains("alarme_1"));
            Assert.AreEqual(comAudio ? 0f : 1f, _som.Nivel(Laco.Alarme));
            Assert.AreEqual(comAudio, _som.Nivel(Laco.Expediente) < 0.5f);
        }

        [Test]
        public void ChuvaDeCracha_NaoViraMetralhadora()
        {
            _j.Arremessar("previsao", "relogio");
            _tocou.Clear();
            Abrir("crachas");
            _j.Passar(10);
            var quantas = _tocou.Count(n => n == "figurinha");
            Assert.Greater(quantas, 20);
            Assert.LessOrEqual(quantas, 210, "Caem cem por segundo; soam no máximo vinte.");
        }
    }
}
