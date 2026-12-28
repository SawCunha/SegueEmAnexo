using System.Collections.Generic;
using System.Text;

namespace SegueEmAnexo.Testes
{
    /// <summary>Os dados de verdade do jogo, lidos uma vez, e sextas prontas para testar.</summary>
    internal static class Mundo
    {
        public const string Texto = "Prezado doutor Geraldão, segue em anexo o relatório dos trem, conforme o senhor pediu sem dizer qual. Aguardo o seu ok. Atenciosamente, a Gerência.";

        /// <summary>Com câmera, sem atualização.</summary>
        public static DadosDaPartida Calmo()
        {
            var tudo = LeitorDaPartida.Ler();
            return new DadosDaPartida(tudo.Numeros, tudo.Finais, null, tudo.Camera);
        }

        /// <summary>Sem atualização, na terceira sexta do save.</summary>
        public static Jogador Jogar(ulong semente = 1, int numero = 3, bool jaPerdeu = true, params int[] vistos) =>
            new Jogador(new Sexta(Calmo(), Contexto(semente, numero, jaPerdeu, vistos)));

        public static Jogador JogarComAtualizacao(ulong semente = 1, int numero = 3, params int[] vistos) =>
            new Jogador(new Sexta(LeitorDaPartida.Ler(), Contexto(semente, numero, true, vistos)));

        public static ContextoDaSexta Contexto(ulong semente, int numero, bool jaPerdeu, params int[] vistos) =>
            new ContextoDaSexta { Semente = semente, Numero = numero, JaPerdeu = jaPerdeu, Texto = Texto, Vistos = new HashSet<int>(vistos) };

        /// <summary>Tudo que importa de uma sexta, em texto, para comparar duas.</summary>
        public static string Retrato(Sexta s, IEnumerable<Acontecimento> diario)
        {
            var texto = new StringBuilder();
            foreach (var a in diario) texto.Append(a).Append(' ').Append(a.X.ToString("R")).Append(' ').Append(a.Y.ToString("R")).Append(' ').Append(a.DaAtualizacao.Tipo).Append('\n');
            texto.Append(s.Desfecho).Append(' ').Append(s.Final?.Id).Append(' ').Append(s.Travamento.ToString("R")).Append(' ').Append(s.PicoDoTravamento.ToString("R"));
            texto.Append(' ').Append(s.Hora.ToString("R")).Append(' ').Append(s.Email.Vivas).Append(' ').Append(s.Email.Buracos).Append(' ').Append(s.PistaDe?.Id);
            return texto.ToString();
        }
    }
}
