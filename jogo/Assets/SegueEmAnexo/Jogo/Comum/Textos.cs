using System;
using System.Globalization;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>Textos da interface. Ficam em Resources/Dados/textos.pt-BR.json; no UXML, são escritos como "#chave".</summary>
    [AutoStaticsCleanup]
    public static partial class Textos
    {
        private static TabelaDeTextos _tabela;

        private static TabelaDeTextos Tabela => _tabela ??= TabelaDeTextos.Ler(LerArquivo("Dados/textos.pt-BR"));

        public static string De(string chave) => Tabela.De(chave);
        public static string De(string chave, object parte) => string.Format(CultureInfo.InvariantCulture, Tabela.De(chave), parte);
        public static string De(string chave, object a, object b) => string.Format(CultureInfo.InvariantCulture, Tabela.De(chave), a, b);

        // Formato fixo: não depende das culturas instaladas no sistema.
        public static string Data(DateTime utc) => utc.ToLocalTime().ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        public static string DataEHora(DateTime utc) => utc.ToLocalTime().ToString("dd/MM/yyyy, HH'h'mm", CultureInfo.InvariantCulture);

        /// <summary>Troca cada "#chave" do UXML pelo texto.</summary>
        public static void Preencher(VisualElement raiz) => raiz.Query<TextElement>().ForEach(elemento =>
        {
            if (elemento.text != null && elemento.text.StartsWith("#", StringComparison.Ordinal)) elemento.text = De(elemento.text.Substring(1));
        });

        internal static string LerArquivo(string caminho)
        {
            var arquivo = Resources.Load<TextAsset>(caminho);
            if (arquivo == null) throw new InvalidOperationException($"Falta o arquivo Resources/{caminho}.json.");
            return arquivo.text;
        }
    }
}
