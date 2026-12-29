using System.Collections.Generic;
using UnityEngine;

namespace SegueEmAnexo
{
    /// <summary>Os arquivos de Resources/Sons/Partida, por nome. Cada um é lido uma vez, na primeira vez que alguém pede.</summary>
    public sealed class BancoDeSons
    {
        private const string Pasta = "Sons/Partida/";
        private readonly Dictionary<string, AudioClip> _clipes = new Dictionary<string, AudioClip>();

        public BancoDeSons()
        {
            Catalogo = CatalogoDeSons.Ler(Textos.LerArquivo("Dados/sons"));
            Mixagem = Mixagem.Ler(Textos.LerArquivo("Dados/mixagem"));
            Interrupcoes = DadosDasInterrupcoes.Ler(Textos.LerArquivo("Dados/interrupcoes"));
        }

        public CatalogoDeSons Catalogo { get; }
        public Mixagem Mixagem { get; }
        public DadosDasInterrupcoes Interrupcoes { get; }

        /// <summary>Null, com um aviso no log, se o arquivo não existe: o jogo segue sem o som.</summary>
        public AudioClip Clipe(string arquivo)
        {
            if (_clipes.TryGetValue(arquivo, out var clipe)) return clipe;
            clipe = Resources.Load<AudioClip>(Pasta + arquivo);
            if (clipe == null) Debug.LogWarning($"Falta o som {arquivo}.");
            return _clipes[arquivo] = clipe;
        }

        /// <summary>Segura todos na memória. Depois de a tela azul carregar os <see cref="Caminhos"/>, é rápido.</summary>
        public void LerTudo()
        {
            foreach (var som in Catalogo.Todos)
                foreach (var arquivo in som.Arquivos) Clipe(arquivo);
        }

        /// <summary>Para a tela azul carregar antes: no meio da partida, a leitura engasgaria um arremesso.</summary>
        public IEnumerable<string> Caminhos()
        {
            foreach (var som in Catalogo.Todos)
                foreach (var arquivo in som.Arquivos) yield return Pasta + arquivo;
        }
    }
}
