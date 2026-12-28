using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Profiling;
using Unity.Profiling.LowLevel.Unsafe;
using UnityEngine;

namespace SegueEmAnexo
{
    public sealed partial class DemonstracaoDaAla
    {
        private IEnumerable<IEnumerator> Cenas()
        {
            Comecar("Nada acontece");
            yield return Andar(1f);
            yield return Foto("parado");
            yield return AteOGesto("gesto", p => p != Pessoa.Cadeira7);
            Comecar("A cadeira 7 vira quando ninguém espera");
            yield return AteOGesto("cadeira", p => p == Pessoa.Cadeira7);

            Comecar("Ícone voando: os olhos seguem").IconeNoAr = true;
            yield return Andar(0.7f, t => _situacao.OndeVoa = new PontoDaAla(100f, 700f));
            yield return Foto("voo-esquerda");
            yield return Andar(0.7f, t => _situacao.OndeVoa = new PontoDaAla(1585f, 60f));
            yield return Foto("voo-cima");
            yield return Andar(0.7f, t => _situacao.OndeVoa = new PontoDaAla(1900f, 900f));
            yield return Foto("voo-direita");

            foreach (var (motivo, nome, depois) in new[]
            {
                (MotivoDaAla.Errou, "Errou o alvo", 1.5f), (MotivoDaAla.Acertou, "Acertou", 1.5f), (MotivoDaAla.Resolveu, "Caos resolvido", 0.9f),
                (MotivoDaAla.PecaNoEmail, "Peça entra no e-mail", 1.4f), (MotivoDaAla.FogoNovo, "Fogo longe da câmera", 1.2f)
            })
            {
                Comecar(nome);
                yield return Andar(0.5f);
                Aconteceu(motivo, Impressora);
                yield return Andar(0.4f);
                yield return Foto(motivo + "-1");
                yield return Andar(depois);
                yield return Foto(motivo + "-2");
                yield return Andar(1.2f);
            }

            Comecar("Déjà vu: repetem o último gesto");
            yield return Andar(0.3f);
            Aconteceu(MotivoDaAla.Acertou, Impressora);
            yield return Andar(2.5f);
            Aconteceu(MotivoDaAla.DejaVu, Impressora);
            yield return Andar(0.6f);
            yield return Foto("dejavu-1");
            yield return Andar(1.1f);
            yield return Foto("dejavu-2");
            yield return Andar(1.2f);
            yield return Foto("dejavu-3");

            Comecar("Fogo na câmera");
            yield return Andar(0.5f);
            _situacao.Fogo = FogoDaAla.NaCamera;
            _situacao.OndeQueima = new PontoDaAla(1250f, 1060f);
            yield return Andar(0.15f);
            yield return Foto("fogo-entrando");
            yield return Andar(0.5f);
            yield return Foto("fogo-1");
            yield return Andar(1.8f);
            yield return Foto("fogo-2");
            _situacao.Fogo = FogoDaAla.Longe;
            Aconteceu(MotivoDaAla.Resolveu);
            yield return Andar(1f);
            yield return Foto("fogo-apagado");
            yield return Andar(1.5f);
            Comecar("Fogo na câmera, com Menos movimento e Menos clarão", s => s.Fogo = FogoDaAla.NaCamera);
            _camera.MenosMovimento = _grande.MenosMovimento = _camera.MenosClarao = _grande.MenosClarao = true;
            yield return Andar(1.5f);
            yield return Foto("fogo-menos-movimento");

            Comecar("Travamento em 60%");
            yield return Andar(0.3f);
            _situacao.Travamento = 60f;
            yield return Andar(1f);
            yield return Foto("travou60");
            Comecar("Travamento em 85%", s => s.Travamento = 85f);
            yield return Andar(1f);
            yield return Foto("travou85");

            Comecar("O chefe puxa a peça");
            yield return Andar(0.3f);
            _situacao.ChefePuxando = true;
            yield return Andar(0.5f);
            yield return Foto("chefe-chegando");
            yield return Andar(1.6f);
            yield return Foto("chefe-puxando");
            _situacao.ChefePuxando = false;
            yield return Andar(1.4f);
            yield return Foto("chefe-saiu");

            Comecar("Tela apagada (final 8)");
            yield return Andar(0.3f);
            _situacao.TelaApagada = true;
            yield return Andar(2f);
            yield return Foto("apagada");

            foreach (var sistema in new[] { SistemaAtualizando.Uaindows, SistemaAtualizando.Queijintosh, SistemaAtualizando.Trenux })
            {
                Comecar("Atualização do " + sistema, s => s.Fogo = FogoDaAla.NaCamera);
                yield return Andar(1f);
                _situacao.Atualizando = sistema;
                yield return Andar(1f);
                yield return Foto(sistema + "-1");
                yield return Andar(2.4f);
                yield return Foto(sistema + "-2");
                yield return Andar(2.6f);
                yield return Foto(sistema + "-3");
            }
            Comecar("Atualização do Trenux, no Sem RH", s => s.Modo = Modo.SemRh);
            yield return Andar(0.3f);
            _situacao.Atualizando = SistemaAtualizando.Trenux;
            yield return Andar(3.5f);
            yield return Foto("trenux-sem-rh");

            Comecar("O jogo na TV");
            yield return Andar(0.3f);
            _situacao.TvLigada = true;
            _situacao.Ar = ArDaAla.ElNino;
            yield return Andar(2f);
            yield return Foto("tv-el-nino");
            Comecar("14h: a Mimosa chega", s => s.Hora = 13.9f);
            yield return Andar(0.3f);
            _situacao.Hora = 14f;
            yield return Andar(0.7f);
            yield return Foto("mimosa-chega");
            Comecar("17h: olham o céu", s => s.Hora = 16.9f);
            yield return Andar(0.3f);
            _situacao.Hora = 17f;
            yield return Andar(1.7f);
            yield return Foto("fim-da-tarde");
            Comecar("17h50: encaram você", s => s.Hora = 17.9f);
            _situacao.Ar = ArDaAla.LaNina;
            yield return Andar(2f);
            yield return Foto("dez-para-as-seis");

            Comecar("Final 9: o feriado");
            yield return Andar(0.5f);
            _situacao.Final = 9;
            foreach (var parte in new[] { 0.8f, 0.8f, 0.8f, 1.6f })
            {
                yield return Andar(parte);
                yield return Foto("final9");
            }
            Comecar("Final 21: o fogo ouve o Tõezim", s => { s.Final = 21; s.Fogo = FogoDaAla.NaCamera; });
            yield return Andar(1.5f);
            yield return Foto("final21-digita");
            yield return Andar(1.5f);
            yield return Foto("final21-para");
            Comecar("Final 22: o Minino está na mesa", s => { s.Final = 22; s.PorNaMesa(Pessoa.Minino, new PontoDaAla(300f, 950f)); });
            yield return Andar(1.8f);
            yield return Foto("final22");
            Comecar("Final 23: Seu Tião não olha", s => { s.Final = 23; s.DiasDoTiao = 1; s.Fogo = FogoDaAla.NaCamera; });
            yield return Andar(1.8f);
            yield return Foto("final23");
            Comecar("Depois do final 23", s => { s.TiaoFoiEmbora = true; s.DiasDoTiao = 0; });
            yield return Andar(1f);
            yield return Foto("depois-do-23");
            Comecar("Final 24: a cadeira 7 na mão, três perguntas", s => s.Final = 24);
            yield return Andar(0.4f);
            _situacao.PorNaMesa(Pessoa.Cadeira7, new PontoDaAla(700f, 500f));
            for (var i = 0; i < 3; i++) Aconteceu(MotivoDaAla.Perguntou);
            yield return Andar(1.8f);
            yield return Foto("final24");
            Comecar("Final 25: os seis juntos", s => { s.Final = 25; s.TiaoFoiEmbora = true; s.Modo = Modo.SemRh; });
            yield return Andar(1.5f);
            yield return Foto("final25");
        }

        private IEnumerator AteOGesto(string nome, Func<Pessoa, bool> serve)
        {
            for (var limite = 200f; limite > 0f; limite -= 0.1f)
            {
                yield return Andar(0.1f);
                for (var i = 0; i < Ala.Quantos; i++)
                    if (serve((Pessoa)i) && _ala[(Pessoa)i].Pose != Ala.Parado && _ala[(Pessoa)i].Pose != null)
                    {
                        yield return Andar(0.4f);
                        yield return Foto(nome);
                        yield break;
                    }
            }
        }

        // ---------------------------------------------------------------- a folha de poses, para comparar com a arte

        private IEnumerator Folha()
        {
            var cenas = new (string pose, float hora, bool fogo)[] { ("parado", 15f, false), ("acompanha", 16f, false), ("susto", 15f, false), ("alegria", 16f, false), ("medo", 15f, true), ("tedio", 16f, false), ("tela", 15f, false), ("soDele", 16f, false), ("acompanha", 18f, false), (null, 16f, false) };
            var soDele = new Dictionary<Pessoa, string> { { Pessoa.Toezim, "exibe" }, { Pessoa.SeuTiao, "gole" }, { Pessoa.SeuGeraldao, "puxa" }, { Pessoa.Mimosa, "muuu" }, { Pessoa.Minino, "pergunta" } };
            foreach (var (pose, hora, fogo) in cenas)
            {
                // Todos na mesma pose só existe na folha: aqui o final 25 é trocado por ela, nesta cópia dos dados.
                var dados = LerDados();
                var poses = new Dictionary<Pessoa, string>();
                foreach (var quem in dados.Pessoas.Keys)
                    poses[quem] = pose != "soDele" ? pose : soDele.TryGetValue(quem, out var dele) ? dele : Ala.Parado;
                var reacao = dados.Reacoes.Find(r => r.Quando == MotivoDaAla.Final25);
                reacao.Presentes = new List<Pessoa>(dados.Pessoas.Keys);
                reacao.Fases = new List<FaseDaReacao> { new FaseDaReacao { Poses = poses } };
                Comecar(pose ?? "feriado", s =>
                {
                    s.Hora = hora;
                    s.Final = pose == null ? 9 : 25;
                    s.OndeVoa = hora == 18f ? new PontoDaAla(1280f + 369f, 770f + 40f) : new PontoDaAla(1280f - 150f, 770f - 75f);
                    if (fogo) s.Fogo = FogoDaAla.NaCamera;
                    if (hora == 18f) { s.Ar = ArDaAla.LaNina; s.TvLigada = true; }
                }, dados);
                yield return Andar(1.7f);
                yield return Foto(pose ?? "feriado");
            }
            Fechar();
        }

        // ---------------------------------------------------------------- custo

        private const int Quadros = 500;
        private static readonly string[] MarcasDaInterface = { "PostLateUpdate.PlayerUpdateCanvases", "UIElements.UpdatePanels", "UIElements.UpdateRenderData", "UIR.DrawChain", "UIR.JobManager" };

        private IEnumerator Medir()
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
            _grande.RemoveFromHierarchy();
            _estado.RemoveFromHierarchy();
            _titulo.text = "Medindo";
            using var lixo = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
            // O tempo do quadro inteiro inclui esperar a tela; por isso, soma só o trabalho da interface. O quadro lido é sempre o anterior.
            var marcas = new List<ProfilerRecorderHandle>();
            ProfilerRecorderHandle.GetAvailable(marcas);
            var nomes = new List<string>();
            var relogios = new List<ProfilerRecorder>();
            foreach (var marca in marcas)
            {
                var d = ProfilerRecorderHandle.GetDescription(marca);
                if (d.UnitType != ProfilerMarkerDataUnit.TimeNanoseconds || Array.IndexOf(MarcasDaInterface, d.Name) < 0 || nomes.Contains(d.Name)) continue;
                nomes.Add(d.Name);
                relogios.Add(ProfilerRecorder.StartNew(d.Category, d.Name));
            }
            foreach (var marca in marcas)
            {
                var d = ProfilerRecorderHandle.GetDescription(marca);
                if (d.UnitType == ProfilerMarkerDataUnit.TimeNanoseconds && (d.Name.Contains("UIElements") || d.Name.Contains("UIR") || d.Name.Contains("Panel"))) Debug.Log("MARCA " + d.Name);
            }
            // Alternadas, para o relógio da máquina não favorecer uma delas.
            for (var volta = 0; volta < 3; volta++)
                foreach (var modo in new[] { "sem câmera", "parada", "7 reagindo" })
                {
                    if (modo == "sem câmera") _camera.RemoveFromHierarchy();
                    else if (_camera.parent == null) Por(_camera, 1280f, 770f);
                    Comecar("Medindo", s =>
                    {
                        s.ChefePuxando = true;
                        if (modo == "7 reagindo") s.Fogo = FogoDaAla.NaCamera;
                    });
                    for (var i = 0; i < 120; i++) yield return Quadro(modo, null, null);
                    var regras = new List<double>(4096);
                    var desenho = new List<double>(4096);
                    var interfaces = new List<double>[relogios.Count];
                    for (var k = 0; k < interfaces.Length; k++) interfaces[k] = new List<double>(4096);
                    long criada = 0, pior = 0;
                    for (var i = 0; i < Quadros; i++)
                    {
                        yield return Quadro(modo, regras, desenho);
                        for (var k = 0; k < interfaces.Length; k++) interfaces[k].Add(relogios[k].LastValue / 1e6);
                        if (i == 0) continue; // o quadro anterior ainda é o das listas desta medida
                        criada += lixo.LastValue;
                        pior = Math.Max(pior, lixo.LastValue);
                    }
                    Debug.Log($"MEDIDA {modo}: regras {Resumo(regras)}; desenho {Resumo(desenho)}; memória {criada / (float)Quadros:0.0} B por quadro, pior {pior} B");
                    for (var k = 0; k < interfaces.Length; k++) Debug.Log($"MEDIDA    {modo}: {nomes[k]} {Resumo(interfaces[k])}");
                }
            Fechar();
        }

        private object Quadro(string modo, List<double> regras, List<double> desenho)
        {
            if (modo == "sem câmera") return null;
            const float dt = 1f / 60f;
            var a = Time.realtimeSinceStartupAsDouble;
            _tempo += dt;
            if (modo == "7 reagindo") _situacao.OndeQueima = new PontoDaAla(960f + 800f * Mathf.Sin(_tempo * 3f), 500f);
            _ala.Passar(dt / 2f, _situacao, _fila);
            _ala.Passar(dt / 2f, _situacao, _fila);
            var b = Time.realtimeSinceStartupAsDouble;
            _camera.Mostrar(_ala, dt);
            var c = Time.realtimeSinceStartupAsDouble;
            regras?.Add((b - a) * 1000.0);
            desenho?.Add((c - b) * 1000.0);
            return null;
        }

        private static string Resumo(List<double> tempos)
        {
            if (tempos.Count == 0) return "-";
            tempos.Sort();
            return $"mediana {tempos[tempos.Count / 2]:0.000} ms, 99% {tempos[tempos.Count * 99 / 100]:0.000} ms";
        }
    }
}
