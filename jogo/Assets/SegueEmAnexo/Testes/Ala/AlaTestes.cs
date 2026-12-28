using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace SegueEmAnexo.Testes
{
    /// <summary>As regras da câmera, uma a uma: docs/design/camera-e-atualizacao.md, seção 1. Os tempos vêm do camera.json de verdade.</summary>
    public class AlaTestes
    {
        private const float Passo = 1f / 120f;
        private static readonly PontoDaAla Longe = new PontoDaAla(500f, 900f);

        private DadosDaCamera _dados;
        private Ala _ala;
        private SituacaoDaAla _s;
        private readonly List<AcontecimentoDaAla> _fila = new List<AcontecimentoDaAla>();

        [SetUp]
        public void Preparar()
        {
            _dados = DadosDaCamera.Ler(Resources.Load<TextAsset>("Dados/camera").text);
            Comecar();
        }

        // Às 15h, no Com RH: seis na câmera. Sem gestos, para o parado ser parado.
        private void Comecar(Action<SituacaoDaAla> arrumar = null, bool gestos = false, uint semente = 1)
        {
            if (!gestos) _dados.Tempos.GestoDe = _dados.Tempos.GestoAte = _dados.Tempos.ViradaDe = _dados.Tempos.ViradaAte = 1e6f;
            _ala = new Ala(_dados, new SorteioDoEnfeite(semente));
            _s = new SituacaoDaAla { Modo = Modo.ComRh, Hora = 15f, Janela = new PontoDaAla(1280f, 770f), OndeVoa = Longe };
            arrumar?.Invoke(_s);
            Andar(0.1f);
        }

        private void Andar(float segundos, Action aCadaPasso = null)
        {
            for (var i = Mathf.RoundToInt(segundos / Passo); i > 0; i--)
            {
                _ala.Passar(Passo, _s, _fila);
                _fila.Clear();
                aCadaPasso?.Invoke();
            }
        }

        private void Acontece(MotivoDaAla motivo, PontoDaAla onde = default)
        {
            _fila.Add(new AcontecimentoDaAla(motivo, onde));
            Andar(Passo);
        }

        private string Pose(Pessoa quem) => _ala[quem].Pose;
        private void Confere(Pessoa quem, string pose) => Assert.AreEqual(pose, Pose(quem), quem.ToString());
        private IEnumerable<PessoaNaAla> NaCamera() => Enum.GetValues(typeof(Pessoa)).Cast<Pessoa>().Select(q => _ala[q]).Where(p => p.Lugar == LugarDaPessoa.NaCamera);
        private int Grandes() => NaCamera().Count(p => !p.Andando && _dados.Poses[p.Quem][p.Pose].Grande);

        // ---------------------------------------------------------------- regras 1 a 8

        [Test]
        public void Regra1_SoUmPuxa_EOsOutrosSoOlham()
        {
            Acontece(MotivoDaAla.Acertou, Longe);
            Confere(Pessoa.Minino, "susto");
            Confere(Pessoa.Cidinha, "susto"); // a mão no rosto
            Confere(Pessoa.Toezim, "acompanha");
            Confere(Pessoa.Mimosa, "acompanha");
            Assert.AreEqual(1, _ala.Balancos);
        }

        [Test]
        public void Regra1_EmQualquerSexta_NoMaximoDoisSeMexemMuito([Values(1, 2, 3, 4)] int semente)
        {
            var rng = new System.Random(semente);
            Comecar(gestos: true, semente: (uint)semente);
            var pior = 0;
            var fatos = Enum.GetValues(typeof(MotivoDaAla)).Cast<MotivoDaAla>().Where(AcontecimentoDaAla.EhAcontecimento).ToArray();
            for (var i = 0; i < 1200; i++)
            {
                switch (rng.Next(9))
                {
                    case 0: _s.Fogo = (FogoDaAla)rng.Next(3); break;
                    case 1: _s.ChefePuxando = rng.Next(3) == 0; break;
                    case 2: _s.Atualizando = rng.Next(3) == 0 ? (SistemaAtualizando)rng.Next(4) : SistemaAtualizando.Nenhum; break;
                    case 3: _s.Travamento = rng.Next(100); break;
                    case 4: _s.IconeNoAr = !_s.IconeNoAr; break;
                    case 5: _s.TelaApagada = rng.Next(4) == 0; break;
                    case 6: _s.TvLigada = !_s.TvLigada; break;
                    case 7: if (_s.NaMesa(Pessoa.Minino)) _s.Devolver(Pessoa.Minino); else _s.PorNaMesa(Pessoa.Minino, Longe); break;
                }
                if (rng.Next(2) == 0) _fila.Add(new AcontecimentoDaAla(fatos[rng.Next(fatos.Length)], Longe));
                Andar(0.05f + (float)rng.NextDouble() * 0.6f, () => pior = Math.Max(pior, Grandes()));
            }
            Assert.AreEqual(2, pior);
        }

        [Test]
        public void Regra2_OsOlhosApontamParaACoisa()
        {
            _s.IconeNoAr = true;
            _s.OndeVoa = new PontoDaAla(100f, 900f);
            Andar(0.1f);
            Assert.Less(_ala[Pessoa.Toezim].Olhar.X, -0.9f);
            _s.OndeVoa = new PontoDaAla(1910f, 900f);
            Andar(Passo);
            Assert.Greater(_ala[Pessoa.Toezim].Olhar.X, 0.9f);
            // Bem em cima do Minino: a janela em 1280;770, a cena na metade, os olhos em 752;345.
            _s.OndeVoa = new PontoDaAla(1280f + 376f, 100f);
            Andar(Passo);
            Assert.AreEqual(0f, _ala[Pessoa.Minino].Olhar.X, 0.01f);
            Assert.AreEqual(-1f, _ala[Pessoa.Minino].Olhar.Y, 0.01f);
        }

        [Test]
        public void Regra2_SeAJanelaMudaDeLugar_OOlharMudaJunto()
        {
            _s.IconeNoAr = true;
            _s.OndeVoa = new PontoDaAla(900f, 500f);
            Andar(0.1f);
            Assert.Less(_ala[Pessoa.Toezim].Olhar.X, 0f);
            _s.Janela = new PontoDaAla(0f, 0f);
            Andar(Passo);
            Assert.Greater(_ala[Pessoa.Toezim].Olhar.X, 0f);
        }

        [Test]
        public void Regra3_PrioridadeMaiorVence_EQuemPerdeNaoVolta()
        {
            Acontece(MotivoDaAla.Acertou);
            Andar(0.3f);
            _s.Fogo = FogoDaAla.NaVizinha;
            Andar(0.3f);
            Confere(Pessoa.Minino, "medo");
            _s.Fogo = FogoDaAla.Longe;
            Andar(Passo);
            Confere(Pessoa.Minino, Ala.Parado); // o susto ainda teria 1 s, mas foi descartado
        }

        [Test]
        public void Regra3_ReacaoMaisFracaEDescartada_ENaoEntraEmFila()
        {
            _s.Fogo = FogoDaAla.NaVizinha;
            Andar(0.2f);
            Acontece(MotivoDaAla.Errou);
            Acontece(MotivoDaAla.PecaNoEmail);
            Confere(Pessoa.Toezim, "medo");
            _s.Fogo = FogoDaAla.Longe;
            var poses = new HashSet<string>();
            Andar(5f, () => poses.Add(Pose(Pessoa.Toezim)));
            CollectionAssert.AreEquivalent(new[] { Ala.Parado }, poses);
        }

        [Test]
        public void Regra3_NoEmpate_ValeOMaisNovo()
        {
            Acontece(MotivoDaAla.Acertou);
            Andar(0.3f);
            Acontece(MotivoDaAla.PecaNoEmail);
            Confere(Pessoa.Toezim, "alegria");
            Confere(Pessoa.Minino, "tela"); // largou o susto: um protagonista por vez
            // E entre os que duram: chefe e fogo novo valem 5.
            Comecar(s => s.ChefePuxando = true);
            Andar(0.5f);
            Confere(Pessoa.Minino, "finge");
            Acontece(MotivoDaAla.FogoNovo, Longe);
            Confere(Pessoa.Minino, "fogoAlto");
        }

        [Test]
        public void Regra3_QuandoAcaba_VoltaAoQueAindaAcontece()
        {
            _s.Travamento = 85f;
            Andar(0.1f);
            Confere(Pessoa.Toezim, "tela");
            Acontece(MotivoDaAla.Errou);
            Confere(Pessoa.Toezim, "tedio");
            Andar(0.95f);
            Confere(Pessoa.Toezim, "tedio");
            Andar(0.1f);
            Confere(Pessoa.Toezim, "tela");
            _s.Travamento = 10f;
            Andar(Passo);
            Confere(Pessoa.Toezim, Ala.Parado);
        }

        [Test]
        public void Regra4_ChuvaDeArremessos_ViraOlhosSeguindo()
        {
            _s.IconeNoAr = true;
            var sustos = 0;
            var antes = "";
            // 8 s, um acerto a cada 0,5 s: 16 acertos, dois sustos.
            for (var i = 0; i < 16; i++)
            {
                _fila.Add(new AcontecimentoDaAla(MotivoDaAla.Acertou, Longe));
                Andar(0.5f, () =>
                {
                    if (Pose(Pessoa.Minino) == "susto" && antes != "susto") sustos++;
                    antes = Pose(Pessoa.Minino);
                });
            }
            Assert.AreEqual(2, sustos);
            Confere(Pessoa.Minino, "acompanha");
        }

        [Test]
        public void Regra4_ODescansoEDe4Segundos_EPorReacao()
        {
            Acontece(MotivoDaAla.Acertou);
            Andar(3.9f);
            Acontece(MotivoDaAla.Acertou);
            Confere(Pessoa.Minino, Ala.Parado);
            Acontece(MotivoDaAla.PecaNoEmail);
            Confere(Pessoa.Toezim, "alegria");
            Andar(2.1f);
            Acontece(MotivoDaAla.Acertou);
            Confere(Pessoa.Minino, "susto");
        }

        [Test]
        public void Regra5_SeuTiaoChega1Segundo3Depois()
        {
            _s.IconeNoAr = true;
            Andar(1.29f);
            Confere(Pessoa.SeuTiao, Ala.Parado);
            Confere(Pessoa.Toezim, "acompanha");
            Andar(0.03f);
            Confere(Pessoa.SeuTiao, "acompanha");
            _s.IconeNoAr = false;
            Andar(1.5f); // 0,3 s de sobra e 1,3 s dele
            Confere(Pessoa.Toezim, Ala.Parado);
            Confere(Pessoa.SeuTiao, "acompanha");
            Andar(0.15f);
            Confere(Pessoa.SeuTiao, Ala.Parado);
        }

        [Test]
        public void Regra5_NoVooCurto_SeuTiaoOlhaQuandoJaCaiu()
        {
            _s.IconeNoAr = true;
            Andar(0.5f);
            _s.IconeNoAr = false;
            Andar(0.4f);
            Confere(Pessoa.SeuTiao, Ala.Parado);
            Andar(0.5f);
            Confere(Pessoa.SeuTiao, "acompanha");
        }

        [Test]
        public void Regra5_AMimosaNaoSeAssusta()
        {
            var citadas = new HashSet<string>();
            foreach (var fase in _dados.Reacoes.SelectMany(r => r.Fases))
            {
                if (fase.Poses != null && fase.Poses.TryGetValue(Pessoa.Mimosa, out var pose)) citadas.Add(pose);
                else if (fase.Outros != null) citadas.Add(fase.Outros);
            }
            CollectionAssert.DoesNotContain(citadas, "susto");
            _s.Fogo = FogoDaAla.NaCamera;
            Andar(0.5f);
            Assert.AreEqual(MovimentoDaPose.Mastiga, _dados.Poses[Pessoa.Mimosa][Pose(Pessoa.Mimosa)].Mov);
        }

        [Test]
        public void Regra5_ACadeira7FicaDeCostas_ESoViraNaCalma()
        {
            bool DeFrente() => _dados.Poses[Pessoa.Cadeira7][Pose(Pessoa.Cadeira7)].Pecas?.ContainsKey("encosto") == true;
            foreach (var reacao in _dados.Reacoes.SelectMany(r => r.Fases))
                if (reacao.Poses != null && reacao.Poses.TryGetValue(Pessoa.Cadeira7, out var pose)) Assert.IsNull(_dados.Poses[Pessoa.Cadeira7][pose].Pecas);

            _dados = DadosDaCamera.Ler(Resources.Load<TextAsset>("Dados/camera").text);
            Comecar(gestos: true);
            int viradas = 0, passosDeFrente = 0;
            var estava = false;
            Andar(600f, () =>
            {
                if (DeFrente() && !estava) viradas++;
                if (DeFrente()) passosDeFrente++;
                estava = DeFrente();
            });
            Assert.That(viradas, Is.InRange(5, 13)); // a cada 45 a 90 s, quando há calma
            Assert.AreEqual(1.2f, passosDeFrente * Passo / viradas, 0.02f);

            _s.IconeNoAr = true; // com gente olhando, nunca
            Andar(2f);
            Andar(200f, () => Assert.IsFalse(DeFrente()));
        }

        [Test]
        public void Regra7_QuemSaiAndaAteABorda_EFicaUmSo()
        {
            _s.PorNaMesa(Pessoa.Minino, Longe);
            Andar(0.6f);
            var minino = _ala[Pessoa.Minino];
            Assert.AreEqual(LugarDaPessoa.NaCamera, minino.Lugar); // ainda saindo: na mesa, só depois
            Assert.IsTrue(minino.Andando);
            Assert.Greater(minino.Desvio.X, 100f);
            Andar(0.62f);
            Assert.AreEqual(LugarDaPessoa.NaMesa, minino.Lugar);
            Assert.IsNull(minino.Pose);
            _s.Devolver(Pessoa.Minino);
            Andar(Passo);
            Assert.AreEqual(LugarDaPessoa.NaCamera, minino.Lugar);
            Assert.Greater(752f + minino.Desvio.X, 1220f); // volta de fora da borda
            Andar(1.21f);
            Assert.IsFalse(minino.Andando);
            Assert.AreEqual(0f, minino.Desvio.X);
        }

        [Test]
        public void Regra7_ComOMininoFora_OutroPuxaNoLugarDele()
        {
            Comecar(s => s.PorNaMesa(Pessoa.Minino, Longe));
            Acontece(MotivoDaAla.Acertou);
            Confere(Pessoa.Toezim, "susto");
        }

        [TestCase(Modo.SemRh, 9f, "SeuTiao Toezim Minino Cadeira7")]
        [TestCase(Modo.ComRh, 13.9f, "SeuTiao Toezim Minino Cidinha Cadeira7")]
        [TestCase(Modo.SemRh, 14f, "SeuTiao Toezim Minino Mimosa Cadeira7")]
        [TestCase(Modo.ComRh, 14f, "SeuTiao Toezim Minino Cidinha Mimosa Cadeira7")]
        public void Regra8_QuemAparece(Modo modo, float hora, string quem)
        {
            Comecar(s =>
            {
                s.Modo = modo;
                s.Hora = hora;
            });
            Assert.AreEqual(quem, string.Join(" ", NaCamera().Select(p => p.Quem)));
        }

        [Test]
        public void Regra8_ASamambaiaChamaAMimosa_EOChefeSoVemPelaPorta()
        {
            Comecar(s => s.Hora = 10f);
            _s.SamambaiaChamou = true;
            _s.ChefePuxando = true;
            Andar(1.3f);
            Assert.AreEqual(LugarDaPessoa.NaCamera, _ala[Pessoa.Mimosa].Lugar);
            Confere(Pessoa.SeuGeraldao, "puxa");
            Assert.IsTrue(_ala.PortaAberta);
            _s.ChefePuxando = false;
            Andar(1.3f);
            Assert.AreEqual(LugarDaPessoa.Fora, _ala[Pessoa.SeuGeraldao].Lugar);
            Assert.IsFalse(_ala.PortaAberta);
        }

        // ---------------------------------------------------------------- a tabela de reações

        [Test]
        public void Tabela_PrioridadesEDuracoesSaoAsDoDocumento()
        {
            var esperado = new (MotivoDaAla quando, int prioridade, float dura)[]
            {
                (MotivoDaAla.Travou60, 1, 10f), (MotivoDaAla.Travou85, 2, 0f), (MotivoDaAla.IconeNoAr, 3, 0f), (MotivoDaAla.Errou, 4, 1f), (MotivoDaAla.Acertou, 4, 1.6f),
                (MotivoDaAla.Resolveu, 4, 1.5f), (MotivoDaAla.PecaNoEmail, 4, 2f), (MotivoDaAla.FogoNovo, 5, 2f), (MotivoDaAla.ChefePuxa, 5, 0f), (MotivoDaAla.FogoPerto, 6, 0f),
                (MotivoDaAla.TelaApagada, 6, 0f), (MotivoDaAla.DejaVu, 7, 2f), (MotivoDaAla.FimDaTarde, 1, 3f), (MotivoDaAla.DezParaAsSeis, 2, 0f)
            };
            foreach (var (quando, prioridade, dura) in esperado)
            {
                var reacao = _dados.Reacoes.Single(r => r.Quando == quando);
                Assert.AreEqual(prioridade, reacao.Prioridade, quando.ToString());
                Assert.AreEqual(dura, reacao.Duracao(), 0.001f, quando.ToString());
            }
            foreach (var reacao in _dados.Reacoes)
            {
                if (reacao.Quando >= MotivoDaAla.Final9) Assert.AreEqual(9, reacao.Prioridade, reacao.Quando.ToString());
                else if (reacao.Quando >= MotivoDaAla.Uaindows) Assert.AreEqual(8, reacao.Prioridade, reacao.Quando.ToString());
            }
        }

        [Test]
        public void Nada_UmGestoPorVez_ACada6A10Segundos()
        {
            _dados = DadosDaCamera.Ler(Resources.Load<TextAsset>("Dados/camera").text);
            _dados.Tempos.ViradaDe = _dados.Tempos.ViradaAte = 1e6f;
            _ala = new Ala(_dados, new SorteioDoEnfeite(3u));
            var tempo = 0f;
            var inicios = new List<float>();
            var quem = new HashSet<Pessoa>();
            var antes = 0;
            Andar(300f, () =>
            {
                tempo += Passo;
                var fora = NaCamera().Where(p => p.Pose != Ala.Parado).ToList();
                Assert.LessOrEqual(fora.Count, 1);
                if (fora.Count == 1 && antes == 0)
                {
                    inicios.Add(tempo);
                    quem.Add(fora[0].Quem);
                }
                antes = fora.Count;
            });
            var espacos = inicios.Zip(inicios.Skip(1), (a, b) => b - a).ToList();
            Assert.GreaterOrEqual(espacos.Min(), 5.95f);
            Assert.LessOrEqual(espacos.Max(), 10.05f);
            Assert.GreaterOrEqual(quem.Count, 4);
        }

        [Test]
        public void Travamento60_OMininoEncara2Segundos_ACada10()
        {
            _s.Travamento = 60f;
            var encarando = 0;
            Andar(20f, () => encarando += Pose(Pessoa.Minino) == "pergunta" ? 1 : 0);
            Assert.AreEqual(4f, encarando * Passo, 0.05f);
            Confere(Pessoa.Toezim, Ala.Parado);
        }

        [Test]
        public void Arremesso_DuraOVooEMais03()
        {
            _s.IconeNoAr = true;
            Andar(0.8f);
            _s.IconeNoAr = false;
            Andar(0.28f);
            Confere(Pessoa.Toezim, "acompanha");
            Andar(0.04f);
            Confere(Pessoa.Toezim, Ala.Parado);
        }

        [Test]
        public void Resolvido_QuemEstavaPiorComemora_EOsOutrosSorriemUmDeCadaVez()
        {
            Acontece(MotivoDaAla.PecaNoEmail);
            Andar(4f);
            _s.Fogo = FogoDaAla.NaCamera;
            Andar(1f);
            _s.Fogo = FogoDaAla.Longe;
            var inicios = new Dictionary<Pessoa, float>();
            _fila.Add(new AcontecimentoDaAla(MotivoDaAla.Resolveu));
            var tempo = 0f;
            Andar(4f, () =>
            {
                tempo += Passo;
                foreach (var p in NaCamera())
                    if (p.Pose == "sorriso" && !inicios.ContainsKey(p.Quem)) inicios[p.Quem] = tempo;
                if (tempo < 1.4f) Confere(Pessoa.Minino, "alegria");
            });
            Assert.IsTrue(_ala[Pessoa.Minino].Pose == Ala.Parado);
            Assert.AreEqual(4, inicios.Count); // Seu Tião, Tõezim, Cidinha e Mimosa
            var ordem = inicios.Values.OrderBy(t => t).ToList();
            for (var i = 1; i < ordem.Count; i++) Assert.Greater(ordem[i] - ordem[i - 1], 0.2f);
        }

        [Test]
        public void FogoLonge_TodosOlhamParaAJanela_EAFumacaSoVemDepoisDoFogoPerto()
        {
            Acontece(MotivoDaAla.FogoNovo, new PontoDaAla(100f, 900f));
            Confere(Pessoa.Minino, "fogoAlto");
            Confere(Pessoa.Cidinha, "medo"); // anota
            Assert.Less(_ala[Pessoa.Toezim].Olhar.X, -0.9f);
            Assert.IsFalse(_ala.PegandoFogo);
            _s.Fogo = FogoDaAla.NaVizinha;
            Andar(0.2f);
            Assert.IsFalse(_ala.PegandoFogo); // regra 6: o vermelho só entra com fogo na própria câmera
            _s.Fogo = FogoDaAla.NaCamera;
            Andar(Passo);
            Assert.IsTrue(_ala.PegandoFogo);
            _s.Fogo = FogoDaAla.Longe;
            Andar(0.1f);
            Assert.IsTrue(_ala.Fumaca);
            Andar(2.6f);
            Assert.IsFalse(_ala.Fumaca);
        }

        [Test]
        public void DejaVu_SeuTiaoConcordaETomaUmGole_EOsOutrosRepetemOUltimoGesto()
        {
            Acontece(MotivoDaAla.Acertou, Longe);
            Andar(3f);
            Confere(Pessoa.Minino, Ala.Parado);
            Acontece(MotivoDaAla.DejaVu, Longe);
            Confere(Pessoa.Minino, "susto");
            Confere(Pessoa.Cidinha, "susto");
            Confere(Pessoa.Toezim, "acompanha");
            Andar(1.35f);
            Confere(Pessoa.SeuTiao, "concorda");
            Andar(0.8f);
            Confere(Pessoa.SeuTiao, "gole");
            Confere(Pessoa.Minino, Ala.Parado);
        }

        [Test]
        public void Atualizacao_CadaSistemaTemASuaPiada()
        {
            _s.Fogo = FogoDaAla.NaCamera;
            _s.Atualizando = SistemaAtualizando.Queijintosh;
            Andar(1f);
            foreach (var quem in new[] { Pessoa.Toezim, Pessoa.Minino, Pessoa.Cidinha, Pessoa.Mimosa }) Confere(quem, "tela");
            Assert.IsTrue(_ala.ChamasPresas);
            Andar(1f);
            Confere(Pessoa.Toezim, "exibe");
            Andar(1.3f);
            Confere(Pessoa.SeuTiao, "gole");
            Andar(3f);
            Confere(Pessoa.Toezim, "tedio");

            Comecar(s => s.Atualizando = SistemaAtualizando.Uaindows);
            Andar(3f);
            Assert.IsTrue(NaCamera().Where(p => p.Quem != Pessoa.Cadeira7).All(p => p.Imovel && p.Pose == "tedio"));

            Comecar(s => s.Atualizando = SistemaAtualizando.Trenux);
            Andar(2f);
            Confere(Pessoa.Cidinha, "anotaTudo");
            Confere(Pessoa.Minino, "tedio");
            Andar(3f);
            Confere(Pessoa.Cidinha, "tedio"); // desiste
            Comecar(s =>
            {
                s.Atualizando = SistemaAtualizando.Trenux;
                s.Modo = Modo.SemRh;
            });
            Andar(2f);
            Confere(Pessoa.Minino, "anotaTudo");
        }

        [Test]
        public void As17h_JuntamAsCoisasUmaVez_EAs17h50Encaram()
        {
            Comecar(s => s.Hora = 16.99f);
            _s.Hora = 17f;
            Andar(0.1f);
            Confere(Pessoa.Toezim, "junta");
            Assert.Greater(_ala[Pessoa.Toezim].Olhar.X, 0.9f);  // a porta
            Assert.Less(_ala[Pessoa.Cidinha].Olhar.X, -0.9f);   // o céu
            Andar(3f);
            Andar(20f, () => Assert.AreNotEqual("junta", Pose(Pessoa.Toezim)));
            _s.Hora = 17.84f;
            Andar(0.1f);
            Confere(Pessoa.Toezim, "tela");
            Assert.IsTrue(_ala[Pessoa.Toezim].Imovel);
            _s.Fogo = FogoDaAla.NaVizinha; // o fogo ainda ganha
            Andar(0.1f);
            Confere(Pessoa.Toezim, "medo");
        }

        [Test]
        public void Sala_CeuMudaAs16hEAs17h30_EOJogoNaTvDistraiPor10Segundos()
        {
            Assert.AreEqual(CeuDaAla.Manha, _ala.Ceu);
            _s.Hora = 16f;
            Andar(Passo);
            Assert.AreEqual(CeuDaAla.Tarde, _ala.Ceu);
            _s.Hora = 17.5f;
            Andar(Passo);
            Assert.AreEqual(CeuDaAla.Noite, _ala.Ceu);

            Comecar();
            _s.TvLigada = true;
            Andar(9.9f);
            Confere(Pessoa.Toezim, "acompanha");
            Assert.Greater(_ala[Pessoa.Toezim].Olhar.X, 0f);
            Assert.Less(_ala[Pessoa.Cidinha].Olhar.X, 0f);
            Andar(0.2f);
            Confere(Pessoa.Toezim, Ala.Parado);
        }

        [Test]
        public void TelaApagada_SoOlhosSeguindo()
        {
            _s.TelaApagada = true;
            Andar(1.4f);
            Assert.IsTrue(_ala.Apagada);
            Assert.IsTrue(NaCamera().Where(p => p.Quem != Pessoa.Cadeira7).All(p => p.Pose == "acompanha" && p.Prioridade == 6));
        }

        // ---------------------------------------------------------------- finais

        [Test]
        public void Final9_AAlaSaiEm3Segundos_ESobraACadeira7()
        {
            _s.Final = 9;
            Andar(1.29f);
            Assert.IsFalse(_ala[Pessoa.SeuTiao].Andando);
            Assert.IsTrue(_ala[Pessoa.Toezim].Andando);
            Andar(1.6f);
            Assert.AreEqual(LugarDaPessoa.NaCamera, _ala[Pessoa.SeuTiao].Lugar); // é o último
            Assert.AreEqual(1, NaCamera().Count(p => p.Andando));
            Andar(0.15f);
            Assert.AreEqual("Cadeira7", string.Join(" ", NaCamera().Select(p => p.Quem)));
            var cadeira = _ala[Pessoa.Cadeira7];
            Assert.AreEqual(262f, 1016f + cadeira.Desvio.X, 0.5f);
            Assert.AreEqual(0.5f, _ala.Escuro);
            _s.IconeNoAr = true;
            _s.Fogo = FogoDaAla.NaCamera;
            Acontece(MotivoDaAla.Acertou);
            Andar(60f, () =>
            {
                Assert.AreEqual("encostada", cadeira.Pose);
                Assert.IsTrue(cadeira.Imovel);
                Assert.AreEqual(262f, 1016f + cadeira.Desvio.X, 0.5f);
            });
        }

        [Test]
        public void Final21_TodosOlhamOToezim_ENinguemEntraEmPanico()
        {
            Comecar(s =>
            {
                s.Final = 21;
                s.Fogo = FogoDaAla.NaCamera;
            });
            var poses = new HashSet<string>();
            Andar(8f, () => poses.Add(Pose(Pessoa.Toezim)));
            CollectionAssert.AreEquivalent(new[] { "digita", "parou" }, poses);
            Confere(Pessoa.Minino, "acompanha");
            Assert.Less(_ala[Pessoa.Minino].Olhar.X, 0f);
            Assert.Greater(_ala[Pessoa.SeuTiao].Olhar.X, 0f);
            Assert.IsTrue(_ala.ChamasPresas && _ala.ChamasOuvindo);
        }

        [Test]
        public void Final22_OLugarDoMininoFicaVazio_EOsOutrosOSeguem()
        {
            Comecar(s =>
            {
                s.Final = 22;
                s.PorNaMesa(Pessoa.Minino, new PontoDaAla(100f, 900f));
            });
            Assert.AreEqual(LugarDaPessoa.NaMesa, _ala[Pessoa.Minino].Lugar);
            Assert.Less(_ala[Pessoa.Cidinha].Olhar.X, -0.9f);
            _s.PorNaMesa(Pessoa.Minino, new PontoDaAla(1910f, 900f));
            Andar(Passo);
            Assert.Greater(_ala[Pessoa.Cidinha].Olhar.X, 0.9f);
        }

        [Test]
        public void Final23_SeuTiaoNaoOlhaNada_EDepoisACadeiraFicaVazia()
        {
            Comecar(s =>
            {
                s.Final = 23;
                s.DiasDoTiao = 2;
            });
            _s.Fogo = FogoDaAla.NaCamera;
            var olhar = _ala[Pessoa.SeuTiao].Olhar;
            Andar(5f, () =>
            {
                Confere(Pessoa.SeuTiao, Ala.Parado);
                Assert.AreEqual(olhar.X, _ala[Pessoa.SeuTiao].Olhar.X);
            });
            Confere(Pessoa.Toezim, "medo");
            Assert.AreEqual(2, _ala.DiasDoTiao);
            Comecar(s => s.TiaoFoiEmbora = true);
            Assert.AreEqual(LugarDaPessoa.Fora, _ala[Pessoa.SeuTiao].Lugar);
            Assert.IsTrue(_ala.CadeiraVazia);
        }

        [Test]
        public void Final24_AgarrarACadeiraEsvaziaOLugar_ECadaPerguntaAfastaAlguem()
        {
            Comecar(s => s.Final = 24);
            Confere(Pessoa.Toezim, Ala.Parado);
            _s.PorNaMesa(Pessoa.Cadeira7, Longe);
            Andar(Passo);
            Assert.AreEqual(LugarDaPessoa.NaMesa, _ala[Pessoa.Cadeira7].Lugar); // na hora: foi a mão
            Assert.IsTrue(_ala[Pessoa.Toezim].Imovel);
            for (var i = 1; i <= 3; i++)
            {
                Acontece(MotivoDaAla.Perguntou);
                Assert.AreEqual(i, NaCamera().Sum(p => p.PassosAtras));
                Assert.AreEqual(i, NaCamera().Count(p => p.PassosAtras == 1));
            }
        }

        [Test]
        public void Final25_OsSeisJuntos_MesmoNoSemRhEAntesDas14h()
        {
            Comecar(s =>
            {
                s.Final = 25;
                s.Modo = Modo.SemRh;
                s.Hora = 9f;
                s.TiaoFoiEmbora = true;
            });
            Assert.AreEqual("SeuTiao Toezim Minino Cidinha Mimosa Cadeira7", string.Join(" ", NaCamera().Select(p => p.Quem)));
            Confere(Pessoa.SeuTiao, "emPe");
            Assert.IsTrue(NaCamera().Where(p => p.Quem != Pessoa.Cadeira7).All(p => p.Imovel));
        }

        // ---------------------------------------------------------------- repetição e custo

        [Test]
        public void MesmaSementeEMesmosPassos_MesmaCamera()
        {
            string Rodar()
            {
                Comecar(gestos: true, semente: 9);
                _dados.Tempos.GestoDe = 6f;
                _dados.Tempos.GestoAte = 10f;
                _ala = new Ala(_dados, new SorteioDoEnfeite(9));
                var tudo = new System.Text.StringBuilder();
                Andar(40f, () => tudo.Append(Pose(Pessoa.SeuTiao)[0]).Append(Pose(Pessoa.Minino)[0]));
                return tudo.ToString();
            }
            Assert.AreEqual(Rodar(), Rodar());
        }

        [Test]
        public void PassarNaoCriaMemoria()
        {
            _dados.Tempos.GestoDe = _dados.Tempos.GestoAte = 0.5f;
            Comecar(s =>
            {
                s.ChefePuxando = true;
                s.IconeNoAr = true;
                s.Travamento = 90f;
            }, true);
            _fila.Capacity = 8;
            void Rodar()
            {
                for (var i = 0; i < 2000; i++)
                {
                    if (i % 100 == 0) _fila.Add(new AcontecimentoDaAla(MotivoDaAla.Acertou, Longe));
                    _s.Fogo = i % 600 < 200 ? FogoDaAla.NaCamera : FogoDaAla.Longe;
                    _s.Final = i > 1800 ? 9 : 0;
                    _ala.Passar(Passo, _s, _fila);
                    _fila.Clear();
                }
            }
            Rodar();
            Assert.That((TestDelegate)Rodar, new NUnit.Framework.Constraints.NotConstraint(new UnityEngine.TestTools.Constraints.AllocatingGCMemoryConstraint()));
        }

        [Test]
        public void SoAcontecimentoEntraNaFila() => Assert.Throws<ArgumentException>(() => new AcontecimentoDaAla(MotivoDaAla.FogoPerto));
    }
}
