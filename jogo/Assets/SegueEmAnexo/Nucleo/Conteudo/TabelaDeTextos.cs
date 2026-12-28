using System.Collections.Generic;

namespace SegueEmAnexo
{
    /// <summary>Textos da interface, por chave.</summary>
    public sealed class TabelaDeTextos
    {
        private readonly Dictionary<string, string> _textos;

        private TabelaDeTextos(Dictionary<string, string> textos) => _textos = textos;

        public IReadOnlyDictionary<string, string> Todos => _textos;

        public static TabelaDeTextos Ler(string json) => new TabelaDeTextos(Json.Ler<Dictionary<string, string>>(json) ?? new Dictionary<string, string>());

        public bool Tem(string chave) => _textos.TryGetValue(chave, out var texto) && !string.IsNullOrWhiteSpace(texto);

        /// <summary>Sem texto, devolve a própria chave: a falha aparece na tela em vez de travar o jogo.</summary>
        public string De(string chave) => Tem(chave) ? _textos[chave] : chave;
    }
}
