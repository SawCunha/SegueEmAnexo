using System;
using System.Globalization;
using System.Linq;

namespace SegueEmAnexo
{
    /// <summary>
    /// O que uma conquista mede. Quase tudo sai do próprio save, para não haver dois números que possam discordar:
    /// molduras.todas, molduras.sem-rh, molduras.com-rh, final.N, pasta-aberta, achados, achado.ID e contador.NOME.
    /// feito.NOME é algo que aconteceu numa sexta: a partida avisa, e a conquista sai na hora.
    /// </summary>
    internal static class Metricas
    {
        private const string Final = "final.", Achado = "achado.", Contador = "contador.", Feito = "feito.";

        public static bool Existe(string metrica) => metrica switch
        {
            null => false,
            "molduras.todas" or "molduras.sem-rh" or "molduras.com-rh" or "pasta-aberta" or "achados" => true,
            _ => NumeroDoFinal(metrica) is int final && Finais.Existe(final) || TemNome(metrica, Achado) || TemNome(metrica, Contador) || TemNome(metrica, Feito)
        };

        public static bool EhFeito(string metrica, string feito) => metrica == Feito + feito;

        public static long Medir(string metrica, DadosDoSave dados)
        {
            switch (metrica)
            {
                case "molduras.todas": return dados.Molduras.Values.Sum(m => m.Count);
                case "molduras.sem-rh": return Cheias(dados, Album.SemRh);
                case "molduras.com-rh": return Cheias(dados, Album.ComRh);
                case "pasta-aberta": return dados.PastaAberta ? 1 : 0;
                case "achados": return dados.Achados.Count;
            }
            if (NumeroDoFinal(metrica) is int final) return dados.Molduras.Values.Any(m => m.ContainsKey(final)) ? 1 : 0;
            if (TemNome(metrica, Achado)) return dados.Achados.ContainsKey(metrica.Substring(Achado.Length)) ? 1 : 0;
            if (TemNome(metrica, Contador)) return dados.Contadores.TryGetValue(metrica.Substring(Contador.Length), out var valor) ? valor : 0;
            return 0; // um feito não fica guardado: só a conquista
        }

        public static int Cheias(DadosDoSave dados, Album album) => dados.Molduras.TryGetValue(album, out var molduras) ? molduras.Count : 0;

        private static int? NumeroDoFinal(string metrica) =>
            metrica.StartsWith(Final, StringComparison.Ordinal) && int.TryParse(metrica.Substring(Final.Length), NumberStyles.None, CultureInfo.InvariantCulture, out var n) ? n : (int?)null;

        private static bool TemNome(string metrica, string prefixo) => metrica.StartsWith(prefixo, StringComparison.Ordinal) && metrica.Length > prefixo.Length;
    }
}
