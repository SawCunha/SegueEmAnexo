using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

namespace SegueEmAnexo.Testes
{
    /// <summary>Por que ninguém vê um final: quantas sextas de quem não conhece o jogo passam por cada etapa, e onde param. Rode pelo nome.</summary>
    public class NovatoTestes
    {
        private const int Sextas = 300;
        private const ulong OutrasSementes = 1_000_001;
        private static readonly int[] ComPista = { 1, 4, 7 };
        private static readonly string[] Etapas = { "arremessou", "acertou algo que reage", "fez combinação", "a peça saiu", "entrou no e-mail", "chegou às 18h" };
        private static readonly string[] Tropecos = { "sem buraco", "chefe puxou", "queimou", "tarde demais", "travou" };

        private sealed class Resultado
        {
            public Desfecho Desfecho;
            public int Etapa; // 0: nada; 6: final
            public string Parou; // null com final
            public readonly HashSet<string> Tropecou = new HashSet<string>();
            public int Arremessos, Acertos, Distintos, Aberturas, MaisRepetido;
            public double Acabou, Combinou; // segundos de partida; Combinou é negativo sem combinação
        }

        // O único lugar que lê uma receita: o ícone que o álbum desenha na moldura com pista, como SextaNoSave o grava.
        private static string IconeDaPista(DadosDoFinal final) => final.Combinacao[0].Icone;

        private static Jogador Sexta(DadosDaPartida dados, TabelaDeTextos textos, PerfilDoNovato perfil, int numero, ulong semente, Action<Jogador> antes = null, double? resolve = null)
        {
            var pistas = numero == 1 ? new int[0] : ComPista;
            var j = new Jogador(new Sexta(dados, new ContextoDaSexta
            {
                Semente = semente, Numero = numero, JaPerdeu = numero > 1, ComPista = new HashSet<int>(pistas), Texto = textos.De(SextaNoSave.ChaveDoEmail(numero))
            }));
            antes?.Invoke(j);
            var icones = pistas.ToDictionary(id => id, id => IconeDaPista(dados.Finais.Todos.First(f => f.Id == id)));
            if (resolve.HasValue) Novato.Jogar(j, perfil, icones, resolve.Value);
            else Novato.Jogar(j, perfil, icones);
            return j;
        }

        private static Resultado Uma(DadosDaPartida dados, TabelaDeTextos textos, PerfilDoNovato perfil, int numero, ulong semente, double? resolve)
        {
            var r = new Resultado { Combinou = -1 };
            var queimadas = new List<int>(); // os finais cuja peça queimou; as outras perdas são do chefe
            var j = Sexta(dados, textos, perfil, numero, semente, jogador =>
            {
                jogador.GuardaGestos = false;
                jogador.AoPassar = () =>
                {
                    var novos = jogador.Sexta.Acontecimentos;
                    for (var i = 0; i < novos.Count; i++) // foreach numa lista só de leitura cria memória
                        if (novos[i].Tipo == Aconteceu.PecaPerdida && jogador.Peca(PecaDe(jogador, novos[i].Alvo)).Chamuscada >= 1) queimadas.Add(PecaDe(jogador, novos[i].Alvo));
                };
            }, resolve);

            var abriu = new Dictionary<string, int>();
            string ultimoNaPeca = null;
            var queima = 0;
            foreach (var a in j.Diario)
            {
                switch (a.Tipo)
                {
                    case Aconteceu.Arremessou: r.Etapa = Math.Max(r.Etapa, 1); break;
                    case Aconteceu.Acertou: r.Etapa = Math.Max(r.Etapa, 2); break;
                    case Aconteceu.Combinou:
                        r.Etapa = Math.Max(r.Etapa, 3);
                        if (r.Combinou < 0) r.Combinou = a.Hora;
                        break;
                    case Aconteceu.PecaSaiu: r.Etapa = Math.Max(r.Etapa, 4); break;
                    case Aconteceu.PecaNoEmail: r.Etapa = Math.Max(r.Etapa, 5); break;
                    case Aconteceu.FaltaBuraco: r.Tropecou.Add(ultimoNaPeca = "sem buraco"); break;
                    case Aconteceu.TardeDemais: r.Tropecou.Add("tarde demais"); break;
                    case Aconteceu.PecaPerdida:
                        var queimou = queima < queimadas.Count && queimadas[queima] == PecaDe(j, a.Alvo);
                        if (queimou) queima++;
                        r.Tropecou.Add(ultimoNaPeca = queimou ? "queimou" : "chefe puxou");
                        break;
                    case Aconteceu.CaosAbriu:
                        abriu.TryGetValue(a.Caos, out var vezes);
                        abriu[a.Caos] = vezes + 1;
                        break;
                }
            }

            var s = j.Sexta;
            r.Desfecho = s.Desfecho;
            r.Acabou = s.Hora;
            r.Arremessos = s.Arremessos;
            r.Acertos = s.Acertos;
            r.Distintos = abriu.Count;
            r.Aberturas = abriu.Values.Sum();
            r.MaisRepetido = abriu.Count == 0 ? 0 : abriu.Values.Max();
            if (s.Desfecho == Desfecho.Derrota) r.Tropecou.Add("travou");
            if (s.Desfecho == Desfecho.Final)
            {
                r.Etapa = 6;
                return r;
            }
            if (s.Desfecho == Desfecho.Derrota) r.Parou = "travou";
            else if (r.Etapa == 0) r.Parou = "não arremessou";
            else if (r.Etapa == 1) r.Parou = "nada reagiu";
            else if (r.Etapa == 2) r.Parou = r.Tropecou.Contains("tarde demais") ? "tarde demais" : "só bateu em par que não combina";
            else if (r.Etapa == 3) r.Parou = "apagou o fogo antes de sair";
            else r.Parou = ultimoNaPeca ?? "ficou solta, ninguém levou";
            r.Parou = $"depois de \"{(r.Etapa == 0 ? "começar" : Etapas[r.Etapa - 1])}\": {r.Parou}";
            return r;
        }

        private static int PecaDe(Jogador j, string id) => j.Sexta.Mesa.Pecas.First(p => p.Id == id).Final.Id;

        private static Resultado[] Medir(DadosDaPartida dados, TabelaDeTextos textos, PerfilDoNovato perfil, int numero, ulong primeira, double? resolve = null)
        {
            var sextas = new Resultado[Sextas];
            // Cada sexta é independente, e os dados só são lidos.
            Parallel.For(0, Sextas, i => sextas[i] = Uma(dados, textos, perfil, numero, primeira + (ulong)i, resolve));
            return sextas;
        }

        private static float Parte(Resultado[] sextas, Func<Resultado, bool> qual) => sextas.Count(qual) * 100f / sextas.Length;

        private static TabelaDeTextos Textos() => TabelaDeTextos.Ler(Resources.Load<TextAsset>("Dados/textos.pt-BR").text);

        private static string Escrever(string titulo, List<(string nome, Resultado[] a, Resultado[] b)> colunas)
        {
            var t = new StringBuilder(titulo).Append('\n');
            t.Append("medida".PadRight(70));
            foreach (var c in colunas) t.Append(c.nome.PadLeft(16));
            t.Append('\n');

            void Linha(string nome, Func<Resultado[], float> conta)
            {
                t.Append(nome.PadRight(70));
                foreach (var c in colunas) t.Append(FormattableString.Invariant($"{conta(c.a):0.0}/{conta(c.b):0.0}").PadLeft(16));
                t.Append('\n');
            }

            foreach (var desfecho in new[] { Desfecho.Final, Desfecho.Empate, Desfecho.Derrota }) Linha($"% {desfecho}", s => Parte(s, r => r.Desfecho == desfecho));
            t.Append("-- funil, % das sextas que chegaram à etapa\n");
            for (var i = 0; i < Etapas.Length; i++) Linha(Etapas[i], s => Parte(s, r => r.Etapa > i));
            t.Append("-- onde cada sexta sem final parou, % de todas as sextas\n");
            foreach (var motivo in colunas.SelectMany(c => c.a.Concat(c.b)).Select(r => r.Parou).Where(m => m != null).Distinct().OrderBy(m => m, StringComparer.Ordinal))
                Linha(motivo, s => Parte(s, r => r.Parou == motivo));
            t.Append("-- % das sextas em que aconteceu ao menos uma vez\n");
            foreach (var tropeco in Tropecos) Linha(tropeco, s => Parte(s, r => r.Tropecou.Contains(tropeco)));
            t.Append("-- média por sexta\n");
            Linha("arremessos", s => (float)s.Average(r => r.Arremessos));
            Linha("acertos", s => (float)s.Average(r => r.Acertos));
            Linha("caos distintos", s => (float)s.Average(r => r.Distintos));
            Linha("caos abertos, contando as voltas", s => (float)s.Average(r => r.Aberturas));
            Linha("voltas de um caos já visto no dia", s => (float)s.Average(r => r.Aberturas - r.Distintos));
            Linha("vezes do caos que mais voltou", s => (float)s.Average(r => r.MaisRepetido));
            Linha("segundo em que a sexta acabou (600 = 18h)", s => (float)s.Average(r => r.Acabou));
            Linha("segundo da primeira combinação", s => (float)s.Where(r => r.Combinou >= 0).Select(r => r.Combinou).DefaultIfEmpty().Average());
            return t.ToString();
        }

        [Test, Explicit]
        public void Novato_Tabela()
        {
            var relogio = Stopwatch.StartNew();
            var dados = LeitorDaPartida.Ler();
            var textos = Textos();
            var colunas = new List<(string nome, Resultado[] a, Resultado[] b)>();
            foreach (var numero in new[] { 1, 6 })
                foreach (PerfilDoNovato perfil in Enum.GetValues(typeof(PerfilDoNovato)))
                    colunas.Add(($"{perfil} {numero}", Medir(dados, textos, perfil, numero, 1), Medir(dados, textos, perfil, numero, OutrasSementes)));

            TestContext.WriteLine(Escrever($"{Sextas} sextas por coluna; cada célula: sementes 1.. / sementes {OutrasSementes}..", colunas));
            TestContext.WriteLine($"tempo: {relogio.Elapsed.TotalSeconds:0} s");

            foreach (var c in colunas) // três desvios de 300 sorteios
                Assert.AreEqual(Parte(c.a, r => r.Desfecho == Desfecho.Final), Parte(c.b, r => r.Desfecho == Desfecho.Final), 12, c.nome);
        }

        /// <summary>Quanto a medida depende de quantas vezes quem arremessa ao acaso vai ao "Solte aqui".</summary>
        [Test, Explicit]
        public void Novato_Sensibilidade()
        {
            var dados = LeitorDaPartida.Ler();
            var textos = Textos();
            var colunas = new List<(string nome, Resultado[] a, Resultado[] b)>();
            foreach (var resolve in new[] { 0, 0.25, 0.5, 0.75, 1 })
                colunas.Add((FormattableString.Invariant($"resolve {resolve}"),
                    Medir(dados, textos, PerfilDoNovato.AoAcaso, 1, 1, resolve), Medir(dados, textos, PerfilDoNovato.AoAcaso, 1, OutrasSementes, resolve)));
            TestContext.WriteLine(Escrever("Ao acaso, primeira sexta", colunas));
        }

        /// <summary>
        /// Com todas as receitas apontando para lugar nenhum, o robô faz os mesmos gestos até o mundo mudar (o primeiro acerto). Se ele
        /// as lesse para escolher o alvo, os gestos mudariam antes. O curioso fica de fora: a dica mostra o alvo na tela.
        /// </summary>
        [Test, Explicit]
        public void Novato_NaoUsaAReceita([Values(0, 1)] int qual, [Values(1, 6)] int numero)
        {
            var perfil = (PerfilDoNovato)qual;
            var textos = Textos();
            DadosDaPartida certo = LeitorDaPartida.Ler(), trocado = LeitorDaPartida.Ler();
            foreach (var final in trocado.Finais.Todos)
                foreach (var arremesso in final.Combinacao) arremesso.Alvo = "nenhum";

            var comparados = 0;
            for (ulong semente = 1; semente <= 20; semente++)
            {
                Jogador a = Sexta(certo, textos, perfil, numero, semente), b = Sexta(trocado, textos, perfil, numero, semente);
                var mudou = double.MaxValue;
                for (var i = 0; i < Math.Min(a.Diario.Count, b.Diario.Count) && mudou == double.MaxValue; i++)
                    if (a.Diario[i].ToString() != b.Diario[i].ToString()) mudou = Math.Min(a.Diario[i].Hora, b.Diario[i].Hora);
                for (var i = 0; i < a.Gestos.Count && i < b.Gestos.Count && a.Gestos[i].Tempo < mudou - 0.01; i++, comparados++)
                    Assert.AreEqual((a.Gestos[i].X, a.Gestos[i].Y, a.Gestos[i].Apertado), (b.Gestos[i].X, b.Gestos[i].Y, b.Gestos[i].Apertado), $"semente {semente}, gesto {i}");
            }
            TestContext.WriteLine($"gestos comparados: {comparados}");
            Assert.Greater(comparados, 20 * 1000);
        }
    }
}
