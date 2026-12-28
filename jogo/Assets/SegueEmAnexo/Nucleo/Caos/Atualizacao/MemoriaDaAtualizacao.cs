using System;
using System.Collections.Generic;
using System.Linq;

namespace SegueEmAnexo
{
    /// <summary>O que passa de uma sexta para a outra: o rodízio, o que já se viu e os textos que ainda não saíram. Vai no save. Nada do que se digita chega aqui.</summary>
    public sealed class MemoriaDaAtualizacao
    {
        /// <summary>As versões já vistas, como "trenux.senha".</summary>
        public List<string> Vistas { get; set; } = new List<string>();
        public bool SenhaJaPedida { get; set; }
        /// <summary>Os próximos sistemas do rodízio.</summary>
        public List<SistemaDoPc> Fila { get; set; } = new List<SistemaDoPc>();
        public SistemaDoPc? Ultimo { get; set; }
        /// <summary>Por grupo de textos, os ids que faltam sair, na ordem.</summary>
        public Dictionary<string, List<string>> Baralhos { get; set; } = new Dictionary<string, List<string>>();

        /// <summary>Um arquivo mexido à mão pode trazer nulos.</summary>
        internal void Normalizar()
        {
            Vistas = (Vistas ?? new List<string>()).Where(v => v != null).Distinct().ToList();
            Fila ??= new List<SistemaDoPc>();
            Baralhos ??= new Dictionary<string, List<string>>();
            foreach (var baralho in Baralhos.Values) baralho?.RemoveAll(id => id == null);
        }

        public bool ViuAsSeis() => Vistas.Distinct().Count() >= 6;

        public bool Viu(SistemaDoPc sistema, FormaDaAtualizacao forma) => Vistas.Contains(Chave(sistema, forma));

        internal void Marcar(SistemaDoPc sistema, FormaDaAtualizacao forma)
        {
            if (!Viu(sistema, forma)) Vistas.Add(Chave(sistema, forma));
            Fila.Remove(sistema);
            Ultimo = sistema;
        }

        /// <summary>O próximo sistema do rodízio, sem tirá-lo da fila: só sai quem apareceu de verdade.</summary>
        internal SistemaDoPc Proximo(SistemaDoPc? menos, Sorteio sorteio)
        {
            while (true)
            {
                foreach (var sistema in Fila) if (sistema != menos) return sistema;
                var novos = Embaralhar(new List<SistemaDoPc> { SistemaDoPc.Uaindows, SistemaDoPc.Queijintosh, SistemaDoPc.Trenux }, sorteio);
                if (novos[0] == (Fila.Count > 0 ? Fila[Fila.Count - 1] : menos)) novos.Reverse();
                Fila.AddRange(novos);
            }
        }

        /// <summary>Tira o próximo texto do grupo. Nenhum volta antes de saírem todos. Sem sorteio, saem na ordem escrita.</summary>
        internal T Comprar<T>(string grupo, List<T> todos, Func<T, string> id, Sorteio sorteio)
        {
            if (!Baralhos.TryGetValue(grupo, out var faltam) || faltam == null) Baralhos[grupo] = faltam = new List<string>();
            faltam.RemoveAll(f => todos.All(t => id(t) != f)); // texto cortado numa versão nova do jogo
            if (faltam.Count == 0) Encher(faltam, todos, id, sorteio);
            var texto = todos.First(t => id(t) == faltam[0]);
            faltam.RemoveAt(0);
            if (faltam.Count > 0) return texto;
            Encher(faltam, todos, id, sorteio);
            if (faltam.Count > 1 && faltam[0] == id(texto)) faltam.Reverse(); // o último não vira o primeiro
            return texto;
        }

        private static void Encher<T>(List<string> faltam, List<T> todos, Func<T, string> id, Sorteio sorteio)
        {
            faltam.AddRange(todos.Select(id));
            if (sorteio != null) Embaralhar(faltam, sorteio);
        }

        private static List<T> Embaralhar<T>(List<T> lista, Sorteio sorteio)
        {
            for (var i = lista.Count - 1; i > 0; i--)
            {
                var j = sorteio.Inteiro(0, i);
                (lista[i], lista[j]) = (lista[j], lista[i]);
            }
            return lista;
        }

        private static string Chave(SistemaDoPc sistema, FormaDaAtualizacao forma) => (sistema + "." + forma).ToLowerInvariant();
    }
}
