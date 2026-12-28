using System.Collections.Generic;

namespace SegueEmAnexo
{
    /// <summary>Lê de Resources os dados da partida. É lento: uma vez, na tela azul.</summary>
    public static class LeitorDaPartida
    {
        public static DadosDoChat LerChat() => DadosDoChat.Ler(Textos.LerArquivo("Dados/chat"));

        public static DadosDaPartida Ler()
        {
            var numeros = Numeros.Ler(Textos.LerArquivo("Dados/numeros"));
            var pastas = new List<PastaDeFinal>();
            foreach (var nome in CatalogoDeFinais.LerPastas(Textos.LerArquivo("Dados/finais")))
                pastas.Add(new PastaDeFinal(nome, Textos.LerArquivo($"Finais/{nome}/final"), Textos.LerArquivo($"Finais/{nome}/textos.pt-BR")));
            return new DadosDaPartida(numeros, CatalogoDeFinais.Ler(numeros, pastas),
                DadosDaAtualizacao.Ler(Textos.LerArquivo("Dados/atualizacao")), DadosDaCamera.Ler(Textos.LerArquivo("Dados/camera")));
        }
    }
}
