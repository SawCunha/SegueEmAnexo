using System.Collections.Generic;

namespace SegueEmAnexo
{
    /// <summary>Lê de Resources os dados da partida. É lento: uma vez, na tela azul.</summary>
    public static class LeitorDaPartida
    {
        public static DadosDoChat LerChat() => DadosDoChat.Ler(Textos.LerArquivo("Dados/chat"));

        public static DadosDaPartida Ler()
        {
            var numeros = LerNumeros();
            return new DadosDaPartida(numeros, LerFinais(numeros),
                DadosDaAtualizacao.Ler(Textos.LerArquivo("Dados/atualizacao")), DadosDaCamera.Ler(Textos.LerArquivo("Dados/camera")));
        }

        /// <summary>Só os finais, para quem está fora da partida.</summary>
        public static CatalogoDeFinais LerFinais() => LerFinais(LerNumeros());

        private static Numeros LerNumeros() => Numeros.Ler(Textos.LerArquivo("Dados/numeros"));

        private static CatalogoDeFinais LerFinais(Numeros numeros)
        {
            var pastas = new List<PastaDeFinal>();
            foreach (var nome in CatalogoDeFinais.LerPastas(Textos.LerArquivo("Dados/finais")))
                pastas.Add(new PastaDeFinal(nome, Textos.LerArquivo($"Finais/{nome}/final"), Textos.LerArquivo($"Finais/{nome}/textos.pt-BR")));
            return CatalogoDeFinais.Ler(numeros, pastas);
        }
    }
}
