using System;
using System.Collections.Generic;
using System.Linq;

namespace SegueEmAnexo
{
    /// <summary>O recorte de jornal de um final: três trechos curtos e a cara do chefe.</summary>
    public sealed class Historia
    {
        /// <summary>Somando os quatro.</summary>
        public const int MaximoDePalavras = 90;

        public string Comeco { get; set; }
        public string Meio { get; set; }
        public string Fim { get; set; }
        public string Chefe { get; set; }

        internal IEnumerable<string> Trechos => new[] { Comeco, Meio, Fim, Chefe };
        public int Palavras => Trechos.Sum(t => t.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length);
    }

    /// <summary>
    /// As histórias do álbum, de Dados/historias.pt-BR.json, por modo e número do final. Ficam todas num arquivo só: a de um final pode
    /// estar escrita antes de a pasta dele existir. Quem mostra é <see cref="AlbumNaTela"/>, que só entrega a de final já visto.
    /// </summary>
    public sealed class HistoriasDosFinais
    {
        private readonly Dictionary<Album, Dictionary<int, Historia>> _todas;

        private HistoriasDosFinais(Dictionary<Album, Dictionary<int, Historia>> todas) => _todas = todas;

        public static HistoriasDosFinais Ler(string json)
        {
            var todas = Json.LerSemSobras<Dictionary<Album, Dictionary<int, Historia>>>(json) ?? new Dictionary<Album, Dictionary<int, Historia>>();
            var erros = new List<string>();
            foreach (var album in todas)
                foreach (var historia in album.Value)
                {
                    if (!Finais.Existe(historia.Key) || Finais.EhExtra(historia.Key) != (album.Key == Album.Extras)) erros.Add($"{album.Key}: o final {historia.Key} não é deste álbum");
                    if (historia.Value == null || historia.Value.Trechos.Any(string.IsNullOrWhiteSpace)) erros.Add($"{album.Key} {historia.Key}: falta um trecho");
                }
            if (erros.Count > 0) throw new FormatException("Histórias com erro:\n" + string.Join("\n", erros));
            return new HistoriasDosFinais(todas);
        }

        /// <summary>Null se ainda não foi escrita.</summary>
        internal Historia De(int final, Modo modo) => _todas.TryGetValue(Finais.AlbumDe(final, modo), out var album) && album.TryGetValue(final, out var historia) ? historia : null;

        /// <summary>Um modo sem nenhuma história ainda não existe no jogo.</summary>
        public bool TemAlguma(Album album) => _todas.TryGetValue(album, out var historias) && historias.Count > 0;
    }
}
