using System.Collections.Generic;
using UnityEngine;

namespace SegueEmAnexo
{
    /// <summary>Onde as opções ficam guardadas.</summary>
    public interface IArmarioDeOpcoes
    {
        int Ler(string chave, int padrao);
        string Ler(string chave, string padrao);
        void Guardar(string chave, int valor);
        void Guardar(string chave, string valor);
        /// <summary>Leva ao disco; sem isso, só seria gravado ao fechar o jogo.</summary>
        void Gravar();
    }

    internal sealed class ArmarioDoComputador : IArmarioDeOpcoes
    {
        public int Ler(string chave, int padrao) => PlayerPrefs.GetInt(chave, padrao);
        public string Ler(string chave, string padrao) => PlayerPrefs.GetString(chave, padrao);
        public void Guardar(string chave, int valor) => PlayerPrefs.SetInt(chave, valor);
        public void Guardar(string chave, string valor) => PlayerPrefs.SetString(chave, valor);
        public void Gravar() => PlayerPrefs.Save();
    }

    /// <summary>Some ao fechar: a dos testes e a do roteiro, que não podem mexer nas opções de quem está no computador.</summary>
    public sealed class ArmarioNaMemoria : IArmarioDeOpcoes
    {
        private readonly Dictionary<string, object> _valores = new Dictionary<string, object>();

        public int Ler(string chave, int padrao) => _valores.TryGetValue(chave, out var valor) ? (int)valor : padrao;
        public string Ler(string chave, string padrao) => _valores.TryGetValue(chave, out var valor) ? (string)valor : padrao;
        public void Guardar(string chave, int valor) => _valores[chave] = valor;
        public void Guardar(string chave, string valor) => _valores[chave] = valor;
        public void Gravar() { }
    }
}
