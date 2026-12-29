using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Unity.Profiling;
using Unity.Profiling.LowLevel.Unsafe;
using UnityEngine;

namespace Desempenho
{
    /// <summary>Guarda uma amostra por quadro de cada medida, em memória reservada antes, e no fim escreve uma linha de CSV.</summary>
    public sealed class Medidor : IDisposable
    {
        private const int Capacidade = 60000;

        // nome no CSV, nome na Unity, divisor (ns para ms)
        private static readonly (string coluna, string nome, float divisor)[] Lista =
        {
            ("cpu_principal", "CPU Main Thread Frame Time", 1e6f),
            ("cpu_desenho", "CPU Render Thread Frame Time", 1e6f),
            ("gpu", "GPU Frame Time", 1e6f),
            ("ui_preparar", "PreUpdate.UIElementsPreparePanelRenderers", 1e6f),
            ("ui_agenda_antes", "PainelDoTeste.TickScheduledActionsPreLayout", 1e6f),
            ("ui_validar", "PainelDoTeste.ValidateLayout", 1e6f),
            ("ui_agenda_depois", "PainelDoTeste.TickScheduledActionsPostLayout", 1e6f),
            ("ui_repintar", "PainelDoTeste.PrepareRepaint", 1e6f),
            ("ui_desenhar", "PainelDoTeste.Render", 1e6f),
            ("ui_estilo", "UIElements.UpdateStyle", 1e6f),
            ("ui_layout", "UIElements.UpdateLayout", 1e6f),
            ("ui_dados", "UIElements.UpdateRenderData", 1e6f),
            ("ui_ponteiro", "UIElements.PickAll", 1e6f),
            ("ui_corrente", "UIR.DrawChain", 1e6f),
            ("cena", "Desempenho.Cena", 1e6f),
            ("gc_bytes", "GC Allocated In Frame", 1f),
            ("desenhos", "Draw Calls Count", 1f),
            ("trocas", "SetPass Calls Count", 1f),
            ("vertices", "Vertices Count", 1f),
        };

        private readonly ProfilerRecorder[] _gravadores = new ProfilerRecorder[Lista.Length];
        private readonly float[][] _valores = new float[Lista.Length][];
        private readonly float[] _quadro = new float[Capacidade], _tela = new float[Capacidade];
        private readonly int _preparar = Indice("ui_preparar"), _desenhar = Indice("ui_desenhar");
        private int _n;

        private static int Indice(string coluna) => Array.FindIndex(Lista, l => l.coluna == coluna);

        public Medidor()
        {
            var todos = new List<ProfilerRecorderHandle>();
            ProfilerRecorderHandle.GetAvailable(todos);
            var categoria = new Dictionary<string, ProfilerCategory>();
            foreach (var h in todos)
            {
                var d = ProfilerRecorderHandle.GetDescription(h);
                categoria[d.Name] = d.Category;
            }
            for (var i = 0; i < Lista.Length; i++)
            {
                _valores[i] = new float[Capacidade];
                if (!categoria.TryGetValue(Lista[i].nome, out var c)) { Debug.LogWarning("Sem medida: " + Lista[i].nome); continue; }
                _gravadores[i] = new ProfilerRecorder(c, Lista[i].nome, 1, ProfilerRecorderOptions.StartImmediately | ProfilerRecorderOptions.SumAllSamplesInFrame |
                    ProfilerRecorderOptions.WrapAroundWhenCapacityReached);
            }
            if (Argumentos.Ligado("lista", false))
            {
                var nomes = new List<string>(categoria.Keys);
                nomes.Sort(StringComparer.Ordinal);
                File.WriteAllLines(Argumentos.De("saida", "saida.csv") + ".medidas.txt", nomes);
            }
        }

        public int Quadros => _n;

        /// <summary>Chamar uma vez por quadro. Os valores são do quadro anterior.</summary>
        public void Anotar()
        {
            if (_n >= Capacidade) return;
            _quadro[_n] = Time.unscaledDeltaTime * 1000f;
            for (var i = 0; i < _gravadores.Length; i++) _valores[i][_n] = _gravadores[i].Valid ? _gravadores[i].LastValue / Lista[i].divisor : 0f;
            for (var i = _preparar; i <= _desenhar; i++) _tela[_n] += _valores[i][_n];
            _n++;
        }

        private static void Resumir(StringBuilder cabeca, StringBuilder linha, string nome, float[] v, int n)
        {
            var c = new float[n];
            Array.Copy(v, c, n);
            Array.Sort(c);
            double soma = 0;
            foreach (var x in c) soma += x;
            void Por(string sufixo, double valor)
            {
                cabeca.Append(',').Append(nome).Append('_').Append(sufixo);
                linha.Append(',').Append(valor.ToString("0.####", CultureInfo.InvariantCulture));
            }
            Por("media", soma / n);
            Por("p50", c[n / 2]);
            Por("p99", c[Math.Min(n - 1, (int)Math.Ceiling(n * 0.99) - 1)]);
            Por("pior", c[n - 1]);
        }

        public void Gravar(string arquivo, string rotulo, int elementos, int ponteiro)
        {
            var cabeca = new StringBuilder("rodada,quadros,elementos,eventos_de_ponteiro,quadros_acima_de_20ms,quadros_com_gc");
            int lentos = 0, comLixo = 0, gc = Indice("gc_bytes");
            for (var i = 0; i < _n; i++) { if (_quadro[i] > 20f) lentos++; if (_valores[gc][i] > 0f) comLixo++; }
            var linha = new StringBuilder($"{rotulo},{_n},{elementos},{ponteiro},{lentos},{comLixo}");
            Resumir(cabeca, linha, "quadro", _quadro, _n);
            Resumir(cabeca, linha, "tela", _tela, _n);
            for (var i = 0; i < Lista.Length; i++) Resumir(cabeca, linha, Lista[i].coluna, _valores[i], _n);
            foreach (var (arq, campo, coluna) in new[]
                     {
                         ("status", "VmRSS:", "ram_mb"), ("status", "VmHWM:", "ram_pico_mb"), ("status", "RssAnon:", "ram_anonima_mb"), ("status", "RssFile:", "ram_de_arquivos_mb"),
                         ("smaps_rollup", "Pss:", "ram_pss_mb")
                     })
            {
                cabeca.Append(',').Append(coluna);
                linha.Append(',').Append(Ram("/proc/self/" + arq, campo).ToString("0", CultureInfo.InvariantCulture));
            }
            File.WriteAllText(arquivo, cabeca + "\n" + linha + "\n");
        }

        private static float Ram(string arquivo, string campo)
        {
            if (!File.Exists(arquivo)) return 0f; // Windows
            foreach (var l in File.ReadLines(arquivo))
                if (l.StartsWith(campo, StringComparison.Ordinal))
                    return float.Parse(l.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries)[1], CultureInfo.InvariantCulture) / 1024f;
            return 0f;
        }

        public void Dispose() { foreach (var g in _gravadores) g.Dispose(); }
    }
}
