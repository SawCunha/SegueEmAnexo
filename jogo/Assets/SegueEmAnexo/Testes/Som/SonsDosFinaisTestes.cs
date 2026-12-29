using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace SegueEmAnexo.Testes
{
    /// <summary>Os sons das regras novas dos finais: a ajuda, o assunto que muda, o chefe que desiste e o fim "travou enviando".</summary>
    public class SonsDosFinaisTestes
    {
        private const float Quadro = 1f / 120;

        private CatalogoDeSons _sons;
        private Jogador _j;
        private EscolhaDeSons _escolha;
        private readonly List<string> _tocou = new List<string>();
        private readonly List<string> _junto = new List<string>(); // o que se pediu no quadro do acontecimento procurado
        private Aconteceu _procurado;

        [SetUp]
        public void Jogar()
        {
            _sons = CatalogoDeSons.Ler(Resources.Load<TextAsset>("Dados/sons").text);
            // O ritmo fixo nos caos do dia, com os números dos finais de verdade.
            var dados = Mundo.SemAtualizacao(Mundo.RitmoFixo(LeitorDaPartida.Ler()));
            dados.Numeros.Sexta.Final = LeitorDaPartida.Ler().Numeros.Sexta.Final;
            _j = new Jogador(new Sexta(dados, Mundo.Contexto(1, 3, true)));
            _escolha = new EscolhaDeSons(_sons, Mixagem.Ler(Resources.Load<TextAsset>("Dados/mixagem").text), 1);
            _tocou.Clear();
            _junto.Clear();
            _j.AoPassar = Ouvir;
        }

        private void Ouvir()
        {
            _escolha.Passar(_j.Sexta, Quadro);
            var achou = false;
            foreach (var a in _j.Sexta.Acontecimentos) achou |= a.Tipo == _procurado;
            foreach (var pedido in _escolha.Pedidos)
            {
                _tocou.Add(pedido.Som.Nome);
                if (achou) _junto.Add(pedido.Som.Nome);
            }
        }

        private void Pediu(string som)
        {
            Assert.IsNotNull(_sons.De(som), som);
            CollectionAssert.Contains(_junto, som);
        }

        [Test]
        public void AAjudaQueSobe_Avisa()
        {
            _procurado = Aconteceu.AjudaSubiu;
            _j.Cuidar(268);
            Pediu("aviso");
        }

        [Test]
        public void OAssuntoQueMuda_SoaComoAPecaEncaixando()
        {
            _j.Arremessar("player", "gravador");
            _j.PassarAte(() => _j.Peca(1).Estado == EstadoDaPeca.NoEmail, 20);
            _j.Passar(2); // o intervalo entre dois sons iguais
            _procurado = Aconteceu.AssuntoMudou;
            _j.Arremessar("cooler", "gravador");
            Pediu("peca_encaixa");
        }

        [Test]
        public void OChefeQueDesiste_Resmunga()
        {
            _procurado = Aconteceu.ChefeDesistiu;
            _j.Arremessar("player", "gravador");
            _j.Passar(61);
            Pediu("chefe_resmunga");
        }

        [Test]
        public void TravouEnviando_OComputadorDesliga_SemABadaladaDas18h([Values] bool travou)
        {
            _j.Arremessar("player", "gravador");
            if (travou)
            {
                _j.Caos("santinhos").Abrir();
                _j.Sexta.Dados.Numeros.Travamento.SegundosPorPonto = 1e-5f;
                _j.UmQuadro();
            }
            else _j.Cuidar(600);
            Assert.AreEqual(Desfecho.Final, _j.Sexta.Desfecho);
            Assert.AreEqual(travou, _j.Sexta.TravouEnviando);
            Assert.IsNotNull(_sons.De("hora_18h"));
            Assert.AreEqual(travou ? 0 : 1, _tocou.FindAll(n => n == "hora_18h").Count);
            // A tela de fim continua chamando até tudo calar: o som da derrota é o do computador desligando.
            for (var i = 0; i < 180; i++) _escolha.Passar(_j.Sexta, Quadro);
            if (travou) Assert.Less(_escolha.TomDaVentoinha, 0.7f);
            else Assert.GreaterOrEqual(_escolha.TomDaVentoinha, 1f);
        }
    }
}
