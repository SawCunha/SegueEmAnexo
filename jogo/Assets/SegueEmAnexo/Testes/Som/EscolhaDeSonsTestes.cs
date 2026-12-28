using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace SegueEmAnexo.Testes
{
    /// <summary>O que a sexta manda tocar. Ninguém ouve aqui: só se confere a escolha.</summary>
    public class EscolhaDeSonsTestes
    {
        private CatalogoDeSons _sons;
        private Mixagem _mixagem;
        private Jogador _j;
        private EscolhaDeSons _escolha;
        private readonly List<(double hora, PedidoDeSom pedido)> _tocou = new List<(double, PedidoDeSom)>();
        private int _maisJuntos;

        [SetUp]
        public void Ler()
        {
            _sons = CatalogoDeSons.Ler(Resources.Load<TextAsset>("Dados/sons").text);
            _mixagem = Mixagem.Ler(Resources.Load<TextAsset>("Dados/mixagem").text);
            _tocou.Clear();
            _maisJuntos = 0;
        }

        private void Ouvir(Jogador j)
        {
            _j = j;
            _escolha = new EscolhaDeSons(_sons, _mixagem, 1);
            j.AoPassar = Passar;
        }

        private void Passar()
        {
            _escolha.Passar(_j.Sexta, 1f / 120);
            _maisJuntos = Math.Max(_maisJuntos, _escolha.Pedidos.Count);
            foreach (var p in _escolha.Pedidos) _tocou.Add((_j.Sexta.Agora, p));
        }

        private int Quantos(string nome) => _tocou.Count(t => t.pedido.Som.Nome == nome);

        [Test]
        public void TodoSomDoCatalogo_TemArquivo_ETodoNomeUsadoExiste()
        {
            foreach (var som in _sons.Todos)
                foreach (var arquivo in som.Arquivos) Assert.IsNotNull(Resources.Load<AudioClip>("Sons/Partida/" + arquivo), arquivo);
            foreach (Laco laco in Enum.GetValues(typeof(Laco))) Assert.IsTrue(_sons.De(EscolhaDeSons.NomeDo(laco)).Laco, laco.ToString());
            foreach (var nome in _mixagem.EntreIguais.Keys.Concat(_mixagem.Tom.Keys).Where(n => n != "")) Assert.IsNotNull(_sons.De(nome), nome);
            foreach (Raridade raridade in Enum.GetValues(typeof(Raridade))) Assert.IsNotNull(_sons.De(SegueEmAnexo.Som.DaConquista(raridade)));
            var codigo = System.IO.File.ReadAllText("Assets/SegueEmAnexo/Nucleo/Som/EscolhaDeSons.cs");
            foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(codigo, "\"([a-z_0-9]{4,})\"")) Assert.IsNotNull(_sons.De(m.Groups[1].Value), m.Groups[1].Value);
        }

        [Test]
        public void CamadasDaMusica_TemOMesmoTamanho_EMemoriaPequena()
        {
            var camadas = new[] { Laco.Expediente, Laco.Acumulo, Laco.Pane }.Select(l => Resources.Load<AudioClip>("Sons/Partida/" + _sons.De(EscolhaDeSons.NomeDo(l)).Arquivos[0])).ToList();
            Assert.AreEqual(1, camadas.Select(c => c.samples).Distinct().Count());
            Assert.AreEqual(76.8, camadas[0].samples / (double)camadas[0].frequency, 0.001);
            foreach (var som in _sons.Todos.Where(s => s.EhMusica || s.Nome == "feriado_ambiente"))
                Assert.AreEqual(AudioClipLoadType.Streaming, Resources.Load<AudioClip>("Sons/Partida/" + som.Arquivos[0]).loadType, som.Nome);
            Assert.AreEqual(AudioClipLoadType.DecompressOnLoad, Resources.Load<AudioClip>("Sons/Partida/pegar_1").loadType);
        }

        [Test]
        public void Arremesso_TocaPegarSoltarEAcertar_NaOrdem()
        {
            Ouvir(Mundo.Jogar());
            _j.Arremessar("calculadora", "impressora");
            _j.Passar(0.1);
            var nomes = _tocou.Select(t => t.pedido.Som.Nome).ToList();
            Assert.Less(nomes.IndexOf("pegar"), nomes.IndexOf("arremessar"));
            Assert.Less(nomes.IndexOf("arremessar"), nomes.IndexOf("acertar"));
        }

        [Test]
        public void UmaSextaInteira_NaoFazRajada_NemRepeteAVariacao()
        {
            Ouvir(Mundo.Jogar(semente: 4));
            _j.Escreve = 9;
            _j.Reescreve = true;
            _j.Passar(100);
            _j.Arremessar("player", "gravador"); // chuva de figurinhas, fogo e chefe de uma vez
            _j.Cuidar(600);
            Assert.LessOrEqual(_maisJuntos, _mixagem.PorQuadro);
            foreach (var grupo in _tocou.GroupBy(t => t.pedido.Som.Nome))
            {
                var entre = _mixagem.EntreIguais.TryGetValue(grupo.Key, out var e) ? e : _mixagem.EntreIguais[""];
                var vezes = grupo.ToList();
                for (var i = 1; i < vezes.Count; i++)
                {
                    Assert.GreaterOrEqual(vezes[i].hora - vezes[i - 1].hora, entre - 0.02, grupo.Key);
                    if (vezes[i].pedido.Som.Arquivos.Count > 1) Assert.AreNotEqual(vezes[i].pedido.Arquivo, vezes[i - 1].pedido.Arquivo, grupo.Key);
                }
                foreach (var t in vezes) Assert.AreEqual(1f, t.pedido.Tom, _mixagem.Tom.TryGetValue(grupo.Key, out var tom) ? tom : 0f, grupo.Key);
            }
            Assert.Greater(Quantos("figurinha"), 5);
            Assert.Greater(Quantos("tecla"), 50);
            Assert.AreEqual(1, Quantos("hora_18h"));
            Assert.Less(Quantos("ui_erro"), 60);
            TestContext.WriteLine(string.Join(", ", _tocou.GroupBy(t => t.pedido.Som.Nome).Select(g => $"{g.Key} {g.Count()}")));
        }

        [Test]
        public void Musica_SobeComOTravamento_EAlarmeAvisaAntesDeNaoParar()
        {
            Ouvir(Mundo.Jogar());
            _j.Passar(3);
            Assert.AreEqual(1f, _escolha.Nivel(Laco.Expediente), 0.001f);
            Assert.AreEqual(0f, _escolha.Nivel(Laco.Acumulo));
            _j.PassarAte(() => _j.Sexta.Travamento >= 45, 600);
            _j.Passar(2);
            Assert.That(_escolha.Nivel(Laco.Acumulo), Is.InRange(0.4f, 0.65f));
            Assert.AreEqual(0f, _escolha.Nivel(Laco.Pane));
            Assert.AreEqual(0, Quantos("alarme_1"));
            _j.PassarAte(() => _j.Sexta.Travamento >= 84, 600);
            Assert.That(Quantos("alarme_1"), Is.InRange(2, 5));
            Assert.AreEqual(0f, _escolha.Nivel(Laco.Alarme));
            _j.PassarAte(() => _j.Sexta.Travamento >= 86, 60);
            _j.Passar(1);
            Assert.AreEqual(1f, _escolha.Nivel(Laco.Alarme));
            Assert.Greater(_escolha.Nivel(Laco.Pane), 0.9f);
            Assert.Greater(_escolha.TomDaVentoinha, 1.2f);
        }

        [Test]
        public void Derrota_VentoinhaMorreDevagar_ENaoTocaAs18h()
        {
            Ouvir(Mundo.Jogar());
            _j.PassarAte(() => _j.Sexta.Acabou, 600);
            Assert.AreEqual(Desfecho.Derrota, _j.Sexta.Desfecho);
            Assert.AreEqual(0, Quantos("hora_18h"));
            for (var i = 0; i < 120; i++) Passar();
            Assert.That(_escolha.Nivel(Laco.Ventoinha), Is.InRange(0.4f, 0.6f));
            Assert.Less(_escolha.TomDaVentoinha, 0.7f);
            Assert.AreEqual(0f, _escolha.Nivel(Laco.Alarme));
            Assert.IsFalse(_escolha.Calada);
            for (var i = 0; i < 150; i++) Passar();
            Assert.IsTrue(_escolha.Calada);
        }

        [Test]
        public void Feriado_TrocaAMusicaPeloAmbiente_EDepoisVolta()
        {
            Ouvir(Mundo.Jogar());
            var n = _j.Sexta.Dados.Numeros.Sexta;
            _j.Cuidar(n.Feriado + 4);
            Assert.AreEqual(0f, _escolha.Nivel(Laco.Expediente));
            Assert.AreEqual(1f, _escolha.Nivel(Laco.Feriado));
            _j.Cuidar(n.VoltaDoFeriado + 4);
            Assert.AreEqual(1f, _escolha.Nivel(Laco.Expediente));
            Assert.AreEqual(0f, _escolha.Nivel(Laco.Feriado));
        }

        [Test]
        public void Atualizacao_CalaOFogo_AbaixaAMusica_ETocaOSistemaDela()
        {
            for (ulong semente = 1; semente < 12; semente++)
            {
                Ouvir(Mundo.JogarComAtualizacao(semente));
                _tocou.Clear();
                _j.Arremessar("clipe", "chat");
                var atualizacao = _j.Sexta.Atualizacao;
                while (!_j.Sexta.Acabou && !atualizacao.Aberta)
                    if (!_j.ResolverUm()) _j.Passar(0.5);
                if (_j.Sexta.Acabou) continue;
                _j.Passar(1.2);
                Assert.IsTrue(atualizacao.Aberta);
                var sistema = atualizacao.Atual.Sistema;
                Assert.AreEqual(1, Quantos(sistema.ToString().ToLowerInvariant() + "_inicio"));
                Assert.AreEqual(1f, _escolha.Nivel(Laco.Uaindows + (int)sistema));
                Assert.AreEqual(_mixagem.MusicaNaAtualizacao, _escolha.Nivel(Laco.Expediente), 0.001f);
                Assert.AreEqual(0f, _escolha.Nivel(Laco.Fogo));
                Assert.AreEqual(0f, _escolha.Nivel(Laco.Alarme));
                _j.PassarAte(() => !atualizacao.Aberta, 60);
                Assert.AreEqual(1, Quantos(sistema.ToString().ToLowerInvariant() + "_aceita"), "Uma vez só, com senha ou com barra.");
                _j.Passar(1);
                Assert.AreEqual(0f, _escolha.Nivel(Laco.Uaindows + (int)sistema));
                return;
            }
            Assert.Fail("Nenhuma sexta teve atualização.");
        }

        [Test]
        public void Largar_CalaTudoAosPoucos()
        {
            Ouvir(Mundo.Jogar());
            _j.Passar(5);
            _escolha.Encerrar(0.05f);
            Assert.IsFalse(_escolha.Calada);
            for (var i = 0; i < 10; i++) _escolha.Encerrar(0.05f);
            Assert.IsTrue(_escolha.Calada);
        }

        [Test]
        public void NoMeioDaPartida_ConversaESom_NaoCriamMemoria()
        {
            Ouvir(Mundo.Jogar());
            var chat = new Chat(LeitorDaPartida.LerChat(), _j.Sexta, new MemoriaDoChat());
            var conversa = new Conversa(chat);
            _j.AoPassar = () =>
            {
                chat.Passar(1f / 120);
                conversa.Atualizar(1f / 120);
                _escolha.Passar(_j.Sexta, 1f / 120);
            };
            _j.Passar(200); // três caos abertos e várias falas
            var quadros = 0;
            for (var i = 0; i < 600; i++)
            {
                _j.Sexta.Passar(1f / 120);
                var versao = chat.Versao;
                var antes = GC.GetAllocatedBytesForCurrentThread();
                _j.AoPassar();
                var criou = GC.GetAllocatedBytesForCurrentThread() - antes;
                if (chat.Versao != versao) continue; // fala nova é texto novo
                quadros++;
                Assert.AreEqual(0, criou, $"quadro {i}");
            }
            Assert.Greater(quadros, 500);
        }
    }
}
