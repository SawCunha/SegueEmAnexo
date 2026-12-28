using System;
using System.Collections.Generic;

namespace SegueEmAnexo
{
    /// <summary>As falas que ainda não saíram, por baralho. Vai no save: o baralho continua de uma sexta para a outra.</summary>
    public sealed class MemoriaDoChat
    {
        public Dictionary<string, List<string>> Baralhos { get; set; } = new Dictionary<string, List<string>>();

        /// <summary>Um arquivo mexido à mão pode trazer nulos.</summary>
        internal void Normalizar()
        {
            Baralhos ??= new Dictionary<string, List<string>>();
            foreach (var faltam in Baralhos.Values) faltam?.RemoveAll(id => id == null);
        }

        /// <summary>Tira a próxima fala do baralho. O sorteio é o do enfeite.</summary>
        internal Fala Comprar(BaralhoDeFalas baralho, Sorteio sorteio)
        {
            var estreia = !Baralhos.TryGetValue(baralho.Id, out var faltam) || faltam == null;
            if (estreia) Baralhos[baralho.Id] = faltam = new List<string>();
            faltam.RemoveAll(id => !baralho.Falas.Exists(f => f.Id == id)); // fala cortada numa versão nova do jogo
            if (faltam.Count == 0) Encher(faltam, baralho, sorteio, estreia);
            var qual = faltam[0];
            faltam.RemoveAt(0);
            if (faltam.Count == 0)
            {
                Encher(faltam, baralho, sorteio, false);
                if (faltam.Count > 1 && faltam[0] == qual) faltam.Reverse(); // a última não vira a primeira
            }
            return baralho.Falas.Find(f => f.Id == qual);
        }

        private static void Encher(List<string> faltam, BaralhoDeFalas baralho, Sorteio sorteio, bool estreia)
        {
            var volta = estreia || baralho.VoltaEm == null ? 0 : baralho.Falas.FindIndex(f => f.Id == baralho.VoltaEm);
            for (var i = volta; i < baralho.Falas.Count; i++) faltam.Add(baralho.Falas[i].Id);
            if (baralho.EmOrdem) return;
            for (var i = faltam.Count - 1; i > 0; i--)
            {
                var j = sorteio.Inteiro(0, i);
                (faltam[i], faltam[j]) = (faltam[j], faltam[i]);
            }
            if (!estreia || baralho.Primeira == null) return;
            faltam.Remove(baralho.Primeira);
            faltam.Insert(0, baralho.Primeira);
        }
    }
}
