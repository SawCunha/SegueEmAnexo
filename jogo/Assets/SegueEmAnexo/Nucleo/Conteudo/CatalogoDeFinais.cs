using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace SegueEmAnexo
{
    /// <summary>Uma pasta de Resources/Finais, ainda em texto.</summary>
    public readonly struct PastaDeFinal
    {
        /// <summary>Como "07-impressora": o número é o do final.</summary>
        public readonly string Nome;
        public readonly string Final, Textos;

        public PastaDeFinal(string nome, string final, string textos)
        {
            Nome = nome;
            Final = final;
            Textos = textos;
        }
    }

    /// <summary>Os finais que a partida conhece, conferidos: tudo que um deles cita existe.</summary>
    public sealed class CatalogoDeFinais
    {
        private readonly Dictionary<int, TabelaDeTextos> _textos = new Dictionary<int, TabelaDeTextos>();
        private readonly Dictionary<int, string> _pastas = new Dictionary<int, string>();
        private readonly List<DadosDoFinal> _todos = new List<DadosDoFinal>();

        private CatalogoDeFinais() { }

        public IReadOnlyList<DadosDoFinal> Todos => _todos;
        public DadosDoFinal De(int id) => _todos.Find(f => f.Id == id);
        /// <summary>Nome, pista, peça e falas dos caos.</summary>
        public TabelaDeTextos TextosDe(int id) => _textos[id];

        /// <summary>Onde ficam o vídeo, o som e a moldura dele, em Resources.</summary>
        public string PastaDe(int id) => "Finais/" + _pastas[id];

        /// <summary>A lista de pastas, em Dados/finais.json.</summary>
        public static List<string> LerPastas(string json) => Json.LerSemSobras<List<string>>(json) ?? new List<string>();

        /// <summary>Lê e confere tudo de uma vez: o erro traz a lista inteira do que está errado.</summary>
        public static CatalogoDeFinais Ler(Numeros numeros, IEnumerable<PastaDeFinal> pastas)
        {
            var catalogo = new CatalogoDeFinais();
            var erros = new List<string>();
            foreach (var pasta in pastas)
            {
                DadosDoFinal final;
                try
                {
                    final = Json.LerSemSobras<DadosDoFinal>(pasta.Final) ?? throw new FormatException("está vazio.");
                }
                catch (Exception erro)
                {
                    erros.Add($"{pasta.Nome}: {erro.Message}");
                    continue;
                }
                var textos = TabelaDeTextos.Ler(pasta.Textos ?? "{}");
                new Conferencia(numeros, pasta.Nome, final, textos, erros).Conferir();
                if (catalogo._textos.ContainsKey(final.Id)) erros.Add($"{pasta.Nome}: o final {final.Id} já existe");
                else
                {
                    catalogo._textos.Add(final.Id, textos);
                    catalogo._pastas.Add(final.Id, pasta.Nome);
                }
                catalogo._todos.Add(final);
            }
            if (catalogo._todos.Count == 0) erros.Add("nenhum final");
            if (erros.Count == 0) ConferirRepetidos(catalogo._todos, erros);
            if (erros.Count > 0) throw new FormatException("Finais com erro:\n" + string.Join("\n", erros));
            catalogo._todos.Sort((a, b) => a.Id.CompareTo(b.Id));
            return catalogo;
        }

        private static void ConferirRepetidos(List<DadosDoFinal> finais, List<string> erros)
        {
            Repetidos(finais.SelectMany(f => f.Combinacao).Select(c => $"{c.Icone} em {c.Alvo}").Concat(finais.SelectMany(f => f.Receitas).Select(r => $"{r.Icone} em {r.Alvo}")), "combinação");
            Repetidos(finais.Select(f => f.Peca.Id), "peça");
            Repetidos(finais.SelectMany(f => f.Caos.Concat(f.Cidinha == null ? Enumerable.Empty<DadosDoCaos>() : new[] { f.Cidinha.Entra })).Select(c => c.Id), "caos");

            void Repetidos(IEnumerable<string> ids, string oQue)
            {
                foreach (var grupo in ids.GroupBy(id => id).Where(g => g.Count() > 1)) erros.Add($"{oQue} em mais de um lugar: \"{grupo.Key}\"");
            }
        }

        /// <summary>A conferência de um final contra os ícones, janelas e famílias que existem.</summary>
        private sealed class Conferencia
        {
            private readonly Numeros _numeros;
            private readonly string _pasta;
            private readonly DadosDoFinal _final;
            private readonly TabelaDeTextos _textos;
            private readonly List<string> _erros;

            public Conferencia(Numeros numeros, string pasta, DadosDoFinal final, TabelaDeTextos textos, List<string> erros)
            {
                _numeros = numeros;
                _pasta = pasta;
                _final = final;
                _textos = textos;
                _erros = erros;
            }

            public void Conferir()
            {
                Exigir(Finais.Existe(_final.Id), $"o final {_final.Id} não existe");
                Exigir(_pasta.StartsWith(_final.Id.ToString("00", CultureInfo.InvariantCulture) + "-", StringComparison.Ordinal), $"a pasta não combina com o id {_final.Id}");
                _final.Combinacao ??= new List<ArremessoCerto>();
                _final.Caos ??= new List<DadosDoCaos>();
                _final.Receitas ??= new List<Receita>();
                Exigir(_final.Combinacao.Count > 0, "falta a combinação");
                foreach (var arremesso in _final.Combinacao)
                {
                    ExigirIcone(arremesso.Icone, true, "combinação");
                    ExigirAlvo(arremesso.Alvo, "combinação");
                }
                foreach (var receita in _final.Receitas)
                {
                    ExigirIcone(receita.Icone, true, "receita");
                    ExigirAlvo(receita.Alvo, "receita");
                    Exigir(!string.IsNullOrEmpty(receita.Fala), $"a receita de \"{receita.Icone}\" não tem fala");
                }
                if (_final.Peca == null)
                {
                    _erros.Add($"{_pasta}: falta a peça");
                    _final.Peca = new DadosDaPeca();
                }
                Exigir(!string.IsNullOrEmpty(_final.Peca.Id), "peça sem id");
                if (_final.Peca.Demora > 0 || !_numeros.TemLugar(_final.Peca.SaiDe)) ExigirJanela(_final.Peca.SaiDe, "peça");
                Exigir(_final.Consequencia == 0 || _final.Consequencia > _numeros.Sexta.Abre && _final.Consequencia < _numeros.Sexta.Fecha, "a hora da consequência está fora do dia");
                Exigir(_final.Peca.Demora <= 0 || _final.Caos.Any(c => c.Foco == _final.Peca.SaiDe), "a peça que demora pede um fogo na janela de onde sai");
                Exigir(_final.Caos.Count > 0, "faltam os caos");
                foreach (var caos in _final.Caos) Conferir(caos, true);
                foreach (var chave in new[] { "nome", "pista", "peca.nome" }) Exigir(_textos.Tem(chave), $"falta o texto \"{chave}\"");
                foreach (var chave in _textos.Todos.Keys.Where(c => c.StartsWith("caos.", StringComparison.Ordinal)))
                    Exigir(TodosOsCaos().Any(c => chave.StartsWith($"caos.{c.Id}.", StringComparison.Ordinal)), $"o texto \"{chave}\" é de um caos que não existe");

                if (_final.Cidinha == null) return;
                Exigir(_final.Caos.Any(c => c.Id == _final.Cidinha.Sai), $"Cidinha tira \"{_final.Cidinha.Sai}\", que não existe");
                if (_final.Cidinha.Entra == null)
                {
                    _erros.Add($"{_pasta}: Cidinha não põe nada no lugar");
                    _final.Cidinha = null;
                }
                else Conferir(_final.Cidinha.Entra, false);
            }

            private IEnumerable<DadosDoCaos> TodosOsCaos() => _final.Cidinha?.Entra == null ? _final.Caos : _final.Caos.Append(_final.Cidinha.Entra);

            // O da Cidinha pode citar família e ícone que ainda não estão prontos, desde que previstos.
            private void Conferir(DadosDoCaos caos, bool precisaEstarPronto)
            {
                var onde = $"caos \"{caos.Id}\"";
                Exigir(!string.IsNullOrEmpty(caos.Id), "caos sem id");
                Exigir(Familias.Existe(caos.Familia), $"{onde}: a família \"{caos.Familia}\" não existe");
                Exigir(!precisaEstarPronto || !Familias.Existe(caos.Familia) || Familias.Pronta(caos.Familia), $"{onde}: a família \"{caos.Familia}\" ainda não está pronta");
                if (caos.Janela != null) ExigirJanela(caos.Janela, onde);
                if (caos.Foco != null) ExigirJanela(caos.Foco, onde);
                if (caos.Resolve == null || caos.Resolve.Count == 0) _erros.Add($"{_pasta}: {onde} não tem solução");
                else
                    foreach (var uso in caos.Resolve)
                    {
                        ExigirIcone(uso.Icone, precisaEstarPronto, onde);
                        ExigirAlvo(uso.Em, onde);
                    }
                Exigir(caos.Placa == null || caos.Placa.Length == 2 && caos.Placa[0] > 0 && caos.Placa[1] > 0, $"{onde}: \"placa\" pede largura e altura");
                if (Familias.Pronta(caos.Familia))
                {
                    var falta = Familias.OQueFalta(caos, _numeros);
                    Exigir(falta == null, $"{onde}: {falta}");
                }
                Exigir(_textos.Todos.Keys.Any(c => c.StartsWith($"caos.{caos.Id}.", StringComparison.Ordinal)) || !precisaEstarPronto, $"{onde}: sem texto");
            }

            private void ExigirIcone(string id, bool naMesa, string onde)
            {
                var icone = _numeros.Icone(id);
                Exigir(icone != null, $"{onde}: o ícone \"{id}\" não existe");
                Exigir(icone == null || !naMesa || icone.NaMesa, $"{onde}: o ícone \"{id}\" ainda não está na mesa");
            }

            private void ExigirAlvo(string id, string onde) => Exigir(id != null && _numeros.ExisteAlvo(id), $"{onde}: o alvo \"{id}\" não existe");
            private void ExigirJanela(string id, string onde) => Exigir(id != null && _numeros.Janela(id) != null, $"{onde}: a janela \"{id}\" não existe");

            private void Exigir(bool certo, string recado)
            {
                if (!certo) _erros.Add($"{_pasta}: {recado}");
            }
        }
    }

    /// <summary>Tudo que a partida lê do disco, uma vez só, e serve a todas as sextas.</summary>
    public sealed class DadosDaPartida
    {
        public DadosDaPartida(Numeros numeros, CatalogoDeFinais finais, DadosDaAtualizacao atualizacao, DadosDaCamera camera)
        {
            Numeros = numeros;
            Finais = finais;
            Atualizacao = atualizacao;
            Camera = camera;
        }

        public Numeros Numeros { get; }
        public CatalogoDeFinais Finais { get; }
        /// <summary>Null: a sexta não tem atualização.</summary>
        public DadosDaAtualizacao Atualizacao { get; }
        /// <summary>Null: a sexta não tem câmera.</summary>
        public DadosDaCamera Camera { get; }
    }
}
