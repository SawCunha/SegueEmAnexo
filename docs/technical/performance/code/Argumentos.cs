using System;
using System.Globalization;

namespace Desempenho
{
    /// <summary>O que cada rodada mede, lido da linha de comando: -nome valor.</summary>
    public static class Argumentos
    {
        private static readonly string[] Todos = Environment.GetCommandLineArgs();

        public static string De(string nome, string padrao)
        {
            var i = Array.IndexOf(Todos, "-" + nome);
            return i >= 0 && i + 1 < Todos.Length ? Todos[i + 1] : padrao;
        }

        public static float Numero(string nome, float padrao) =>
            float.Parse(De(nome, padrao.ToString(CultureInfo.InvariantCulture)), CultureInfo.InvariantCulture);

        public static bool Ligado(string nome, bool padrao) => De(nome, padrao ? "1" : "0") == "1";
    }
}
