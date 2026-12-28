using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NUnit.Framework;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace SegueEmAnexo.Testes
{
    /// <summary>A janela aberta: barra, senha, o que para e o que não se repete.</summary>
    public class AtualizacaoDoSistemaTestes
    {
        private static MemoriaDaAtualizacao QuemViuTudo()
        {
            var memoria = new MemoriaDaAtualizacao { SenhaJaPedida = true };
            foreach (SistemaDoPc s in Enum.GetValues(typeof(SistemaDoPc)))
                foreach (FormaDaAtualizacao f in Enum.GetValues(typeof(FormaDaAtualizacao))) memoria.Marcar(s, f);
            return memoria;
        }

        private static double Duracao(PartidaDeMentira partida, Action<AtualizacaoDoSistema> aCadaPasso = null)
        {
            partida.Aberta();
            var inicio = partida.Hora;
            partida.PassarAte(() =>
            {
                aCadaPasso?.Invoke(partida.Atualizacao);
                return !partida.Atualizacao.Aberta;
            });
            return partida.Hora - inicio;
        }

        // ---------- espera

        [TestCase(false, false, 8.0)]
        [TestCase(false, true, 4.0)]
        [TestCase(true, false, 5.0)]
        [TestCase(true, true, 2.5)]
        public void Barra_DuraOPrevisto(bool viuTudo, bool puxando, double segundos)
        {
            foreach (SistemaDoPc sistema in Enum.GetValues(typeof(SistemaDoPc)))
            {
                var partida = PartidaDeMentira.Com(FormaDaAtualizacao.Espera, sistema, viuTudo ? QuemViuTudo() : null);
                Assert.AreEqual(segundos, Duracao(partida, a => { if (puxando) a.Puxar(1); }), 0.02, sistema.ToString());
            }
        }

        [Test]
        public void Barra_SegueOCursor_NaoPassaDele_ENuncaVolta()
        {
            var partida = PartidaDeMentira.Com(FormaDaAtualizacao.Espera).Aberta();
            var a = partida.Atualizacao;
            a.Puxar(0.49);
            partida.Passar(2);
            Assert.AreEqual(0.5, a.Andamento, 0.01); // o dobro do ritmo até o cursor
            Assert.IsFalse(a.Puxando);
            a.Puxar(0);
            partida.Passar(0.8);
            Assert.AreEqual(0.6, a.Andamento, 0.01); // cursor atrás: segue no ritmo normal
            a.Puxar(1);
            partida.Passar(0.4);
            Assert.AreEqual(0.7, a.Andamento, 0.01);
            a.SoltarBarra();
            partida.Passar(0.8);
            Assert.AreEqual(0.8, a.Andamento, 0.01);
        }

        [Test]
        public void Tecla_NaEspera_NaoFazNada()
        {
            var partida = PartidaDeMentira.Com(FormaDaAtualizacao.Espera);
            Assert.AreEqual(8, Duracao(partida, a => a.Apertar()), 0.02);
            Assert.AreEqual(0, partida.Atualizacao.Bolinhas);
        }

        // ---------- senha

        [Test]
        public void Senha_NaEstreia_AceitaNaTerceira()
        {
            foreach (var sorte in new[] { 0, 0.5, 0.999 })
            {
                var partida = PartidaDeMentira.Com(FormaDaAtualizacao.Senha, sorte: sorte);
                var durou = Duracao(partida, a => a.Apertar());
                Assert.AreEqual(3, partida.Atualizacao.Tentativas);
                Assert.AreEqual(0.5 + 3 * 2, durou, 0.05); // 0,5 s de tecla morta e 2 s por tentativa
            }
        }

        [TestCase(false, 3, 5)]
        [TestCase(true, 2, 4)]
        public void Senha_Depois_AceitaDentroDaFaixa(bool viuTudo, int de, int ate)
        {
            var vezes = new Dictionary<int, int>();
            var sorteio = new SorteioDaAtualizacao(9);
            for (var i = 0; i < 300; i++)
            {
                var memoria = viuTudo ? QuemViuTudo() : new MemoriaDaAtualizacao { SenhaJaPedida = true };
                var a = PartidaDeMentira.Com(FormaDaAtualizacao.Senha, memoria: memoria, sorte: sorteio.Fracao()).Aberta().Atualizacao;
                vezes[a.AceitaNa] = vezes.TryGetValue(a.AceitaNa, out var n) ? n + 1 : 1;
            }
            CollectionAssert.AreEquivalent(Enumerable.Range(de, ate - de + 1), vezes.Keys);
            foreach (var par in vezes) Assert.That(par.Value, Is.InRange(70, 130), par.Key + "ª"); // perto de um terço cada
        }

        [Test]
        public void Senha_CincoTentativas_CabemEmDozeSegundos()
        {
            var partida = PartidaDeMentira.Com(FormaDaAtualizacao.Senha, memoria: new MemoriaDaAtualizacao { SenhaJaPedida = true }, sorte: 0.99);
            Assert.AreEqual(10.5, Duracao(partida, a => a.Apertar()), 0.05);
            Assert.AreEqual(5, partida.Atualizacao.Tentativas);
        }

        [Test]
        public void Senha_SemNinguemTocar_AceitaAosDoze()
        {
            var partida = PartidaDeMentira.Com(FormaDaAtualizacao.Senha);
            Assert.AreEqual(12, Duracao(partida), 0.02);
            Assert.AreEqual(1, partida.Diario.Count(d => d.tipo == TipoDeAcontecimento.Aceitou));
            Assert.AreEqual(0, partida.Atualizacao.Tentativas);
            Assert.AreEqual("Senha aceita. Era a primeira.", partida.Atualizacao.Despedida);
            partida.Passar(3.1);
            Assert.IsNull(partida.Atualizacao.Despedida);
        }

        [Test]
        public void Senha_VaiSozinha_OitoDecimosDepois_EBolinhasSaoSorteadas()
        {
            var quantas = new HashSet<int>();
            for (ulong semente = 0; semente < 60; semente++)
            {
                var partida = PartidaDeMentira.Com(FormaDaAtualizacao.Senha, semente: semente).Aberta();
                var a = partida.Atualizacao;
                partida.Passar(0.5);
                a.Apertar();
                quantas.Add(a.Bolinhas);
                for (var i = 0; i < 20; i++) a.Apertar(); // teclar mais não muda as bolinhas nem gasta tentativa
                partida.Passar(0.78);
                Assert.AreEqual(EstadoDaSenha.Enviando, a.Senha);
                partida.Passar(0.04);
                Assert.AreEqual(EstadoDaSenha.Recusada, a.Senha);
                Assert.AreEqual(1, a.Tentativas);
            }
            CollectionAssert.AreEquivalent(Enumerable.Range(4, 6), quantas);
        }

        [Test]
        public void Tecla_NaoVale_NoPrimeiroMeioSegundo_NemTresDecimosDepois()
        {
            var partida = PartidaDeMentira.Com(FormaDaAtualizacao.Senha).Aberta();
            var a = partida.Atualizacao;
            partida.Passar(0.48);
            a.Apertar();
            Assert.AreEqual(EstadoDaSenha.Esperando, a.Senha);
            partida.Passar(0.03);
            a.Apertar();
            Assert.AreEqual(EstadoDaSenha.Enviando, a.Senha);
            partida.PassarAte(() => !a.Aberta);
            Assert.IsTrue(a.Aceita(ComandoDaMesa.Pegar));
            Assert.IsFalse(a.Aceita(ComandoDaMesa.Escrever));
            partida.Passar(0.28);
            Assert.IsFalse(a.Aceita(ComandoDaMesa.Escrever));
            partida.Passar(0.04);
            Assert.IsTrue(a.Aceita(ComandoDaMesa.Escrever));
        }

        // ---------- o que para

        [Test]
        public void Aberta_ParaTudoMenosORelogio_ERecusaAMesa()
        {
            foreach (FormaDaAtualizacao forma in Enum.GetValues(typeof(FormaDaAtualizacao)))
            {
                var partida = PartidaDeMentira.Com(forma).Aberta();
                var a = partida.Atualizacao;
                foreach (var parte in new[] { ParteDaPartida.Travamento, ParteDaPartida.Fogo, ParteDaPartida.PuxaoDoChefe, ParteDaPartida.CaosComTempo, ParteDaPartida.Email }) Assert.IsTrue(a.Para(parte), parte.ToString());
                foreach (var parte in new[] { ParteDaPartida.Relogio, ParteDaPartida.Camera, ParteDaPartida.Chat, ParteDaPartida.BarraDeTarefas }) Assert.IsFalse(a.Para(parte), parte.ToString());
                foreach (ComandoDaMesa comando in Enum.GetValues(typeof(ComandoDaMesa))) Assert.IsFalse(a.Aceita(comando), comando.ToString());
                var (hora, travamento) = (partida.Hora, partida.Travamento);
                partida.Passar(4);
                Assert.AreEqual(hora + 4, partida.Hora, 0.01);
                Assert.AreEqual(travamento, partida.Travamento);
                partida.PassarAte(() => !a.Aberta);
                foreach (ParteDaPartida parte in Enum.GetValues(typeof(ParteDaPartida))) Assert.IsFalse(a.Para(parte), parte.ToString());
            }
        }

        [Test]
        public void Pausa_ParaAAtualizacao_ERecusaTudo()
        {
            foreach (FormaDaAtualizacao forma in Enum.GetValues(typeof(FormaDaAtualizacao)))
            {
                var partida = PartidaDeMentira.Com(forma).Aberta();
                var a = partida.Atualizacao;
                partida.Passar(1);
                var (hora, tempo, andamento) = (partida.Hora, a.TempoAberta, a.Andamento);
                a.Pausada = true;
                a.Apertar();
                a.Puxar(1);
                partida.Passar(30);
                Assert.AreEqual(hora, partida.Hora);
                Assert.AreEqual(tempo, a.TempoAberta);
                Assert.AreEqual(andamento, a.Andamento);
                Assert.AreEqual(0, a.Bolinhas);
                Assert.IsFalse(a.Puxando);
                a.Pausada = false;
                partida.PassarAte(() => !a.Aberta);
                Assert.AreEqual(forma == FormaDaAtualizacao.Espera ? 8 : 12, partida.Hora - hora + tempo, 0.02);
            }
        }

        // ---------- textos, rodízio e a rara

        [Test]
        public void Textos_NaoRepetemEnquantoHouverNovo_ESaemTodos()
        {
            var memoria = new MemoriaDaAtualizacao();
            var chat = new List<string>();
            var frases = new List<string>();
            var recados = new List<string>();
            var recusas = new List<string>();
            for (ulong i = 0; i < 24; i++)
            {
                var forma = (FormaDaAtualizacao)(i % 2);
                var partida = PartidaDeMentira.Com(forma, SistemaDoPc.Queijintosh, memoria, 0.99, semente: i).Aberta();
                if (forma == FormaDaAtualizacao.Espera)
                {
                    frases.Add(partida.Atualizacao.Frases[0].Texto);
                    recados.Add(partida.Atualizacao.Recado);
                }
                string antes = null;
                partida.PassarAte(() =>
                {
                    partida.Atualizacao.Apertar();
                    var agora = partida.Atualizacao.Senha == EstadoDaSenha.Recusada ? partida.Atualizacao.Resposta.Texto : null;
                    if (agora != null && antes == null) recusas.Add(agora);
                    antes = agora;
                    return !partida.Atualizacao.Aberta;
                });
                chat.AddRange(partida.Diario.Where(d => d.fala != null).Select(d => d.fala));
            }
            SemRepetir(frases, 4);
            SemRepetir(recados, 3);
            SemRepetir(recusas, 5);
            SemRepetir(chat.Where(c => c.StartsWith("df")).ToList(), 7);
            SemRepetir(chat.Where(c => c.StartsWith("pa")).ToList(), 11);
        }

        private static void SemRepetir(List<string> saiu, int quantosHa)
        {
            Assert.GreaterOrEqual(saiu.Count, quantosHa);
            for (var i = 0; i + quantosHa <= saiu.Count; i += quantosHa) Assert.AreEqual(quantosHa, saiu.Skip(i).Take(quantosHa).Distinct().Count(), string.Join(" | ", saiu));
            for (var i = 1; i < saiu.Count; i++) Assert.AreNotEqual(saiu[i - 1], saiu[i]);
        }

        [Test]
        public void Memoria_VaiEVoltaDoSave()
        {
            var memoria = new MemoriaDaAtualizacao();
            PartidaDeMentira.Com(FormaDaAtualizacao.Senha, SistemaDoPc.Trenux, memoria).Passar(20);
            var texto = Json.Escrever(memoria);
            Assert.AreEqual(texto, Json.Escrever(Json.Ler<MemoriaDaAtualizacao>(texto)));
            Assert.IsTrue(Json.Ler<MemoriaDaAtualizacao>(texto).Viu(SistemaDoPc.Trenux, FormaDaAtualizacao.Senha));
        }

        [Test]
        public void Rara_DuraIgual_OsTresFalam_ENaoContaEntreAsSeis()
        {
            var memoria = new MemoriaDaAtualizacao();
            var partida = PartidaDeMentira.Com(FormaDaAtualizacao.Espera, SistemaDoPc.Trenux, memoria, rara: true).Aberta();
            CollectionAssert.AreEquivalent(Enum.GetValues(typeof(SistemaDoPc)), partida.Atualizacao.Frases.Select(f => f.Quem));
            Assert.AreEqual(8, Duracao(partida), 0.02);
            Assert.IsEmpty(memoria.Vistas);

            var senha = PartidaDeMentira.Com(FormaDaAtualizacao.Senha, SistemaDoPc.Trenux, new MemoriaDaAtualizacao { SenhaJaPedida = true }, 0.99, true);
            var quem = new HashSet<SistemaDoPc>();
            Assert.AreEqual(10.5, Duracao(senha, a =>
            {
                a.Apertar();
                if (a.Senha == EstadoDaSenha.Recusada) quem.Add(a.Resposta.Quem);
            }), 0.05);
            Assert.AreEqual(3, quem.Count);
        }

        // ---------- mesma semente, mesmo resultado

        // Uma sexta inteira com o jogador mexendo sempre nas mesmas horas. As horas são múltiplos de 1/6 s, que caem num quadro a 30, 60 e 144.
        private static string Historia(ulong semente, int quadrosPorSegundo)
        {
            var memoria = new MemoriaDaAtualizacao();
            var historia = new StringBuilder();
            for (var sexta = 1; sexta <= 6; sexta++)
            {
                var partida = PartidaDeMentira.Sexta(sexta, memoria, semente + (ulong)sexta);
                partida.Travamento = -200;
                var a = partida.Atualizacao;
                for (var quadro = 0; quadro < 460 * quadrosPorSegundo; quadro++)
                {
                    if (quadro % (quadrosPorSegundo / 6) == 0)
                    {
                        var sexto = quadro / (quadrosPorSegundo / 6);
                        partida.IconeNaMaoOuNoAr = sexto % 23 < 5;
                        if (sexto % 200 == 0) partida.DesdeOAcerto = 0;
                        if (sexto % 3 == 0) a.Apertar();
                        if (sexto % 7 == 0) a.Puxar(sexto % 11 / 10.0);
                        if (sexto % 13 == 0) a.SoltarBarra();
                    }
                    partida.Quadro(1.0 / quadrosPorSegundo);
                }
                foreach (var d in partida.Diario) historia.AppendLine($"{sexta} {d.hora:R} {d.tipo} {d.fala}");
                historia.AppendLine($"{partida.Hora:R} {partida.Travamento:R} {a.Tentativas} {a.Bolinhas} {a.Andamento:R}");
            }
            return historia + Json.Escrever(memoria);
        }

        [Test]
        public void MesmaSemente_MesmoResultado_A30_60_E144Quadros()
        {
            for (ulong semente = 1; semente <= 3; semente++)
            {
                var a60 = Historia(semente, 60);
                Assert.That(a60, Does.Contain("Abriu"));
                Assert.AreEqual(a60, Historia(semente, 60));
                Assert.AreEqual(a60, Historia(semente, 30));
                Assert.AreEqual(a60, Historia(semente, 144));
                Assert.AreNotEqual(a60, Historia(semente + 100, 60));
            }
        }

        [Test]
        public void Passo_NaoCriaMemoria()
        {
            foreach (FormaDaAtualizacao forma in Enum.GetValues(typeof(FormaDaAtualizacao)))
            {
                var partida = PartidaDeMentira.Com(forma).Aberta();
                var a = partida.Atualizacao;
                a.Passo(PartidaDeMentira.Passo);
                Assert.That(() =>
                {
                    a.Puxar(1);
                    for (var i = 0; i < 100; i++) a.Passo(1.0 / 120);
                }, Is.Not.AllocatingGCMemory());
            }
        }

        [Test]
        public void Janela_DizSempreSenhaDaFirma_ENuncaPedeADaPessoa()
        {
            var dados = PartidaDeMentira.Dados();
            Assert.AreEqual("senha da firma", dados.CampoDaSenha);
            StringAssert.Contains("Qualquer tecla serve", dados.EmbaixoDaSenha);
            foreach (var s in dados.Sistemas.Values)
            {
                StringAssert.Contains("senha da firma", s.TituloDaSenha.ToLowerInvariant());
                foreach (var texto in s.Recusas.Select(r => r.Texto).Append(s.TituloDaSenha).Append(s.Aceitacao)) StringAssert.DoesNotContain("sua senha", texto.ToLowerInvariant());
            }
        }
    }
}
