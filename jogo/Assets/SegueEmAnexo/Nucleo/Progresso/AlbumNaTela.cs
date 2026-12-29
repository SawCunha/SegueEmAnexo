using System;
using System.Collections.Generic;

namespace SegueEmAnexo
{
    /// <summary>O que o álbum pode mostrar de uma moldura. Na vazia, só o número e a pista que a pessoa já ganhou.</summary>
    public sealed class MolduraNaTela
    {
        public int Final { get; internal set; }
        public Modo Modo { get; internal set; }

        /// <summary>O ícone que o déjà vu revelou, ou null.</summary>
        public string IconeDaPista { get; internal set; }
        public string Pista { get; internal set; }

        /// <summary>Quando saiu. Null: a moldura está vazia, e daqui para baixo não há nada.</summary>
        public DateTime? Data { get; internal set; }
        public bool Nova { get; internal set; }
        public bool VideoVisto { get; internal set; }
        public string Nome { get; internal set; }
        public Historia Historia { get; internal set; }
        /// <summary>O que foi arremessado, e em quê.</summary>
        public IReadOnlyList<ArremessoCerto> Receita { get; internal set; }
        /// <summary>Onde estão a imagem e o vídeo, em Resources. Null se o save veio de um jogo com mais finais que este.</summary>
        public string Pasta { get; internal set; }

        public bool Cheia => Data.HasValue;
    }

    /// <summary>
    /// Junta o save, os finais e as histórias. É o único caminho do texto de um final até o álbum: o que não foi visto não sai daqui.
    /// </summary>
    public static class AlbumNaTela
    {
        /// <summary>As dez molduras de um modo, na ordem do número.</summary>
        public static IReadOnlyList<MolduraNaTela> Montar(Progresso save, CatalogoDeFinais finais, HistoriasDosFinais historias, Modo modo)
        {
            var molduras = new List<MolduraNaTela>(Finais.PorModo);
            for (var final = 1; final <= Finais.PorModo; final++) molduras.Add(Montar(save, finais, historias, modo, final));
            return molduras;
        }

        private static MolduraNaTela Montar(Progresso save, CatalogoDeFinais finais, HistoriasDosFinais historias, Modo modo, int final)
        {
            var naTela = new MolduraNaTela { Final = final, Modo = modo };
            var dados = finais.De(final);
            var moldura = save.MolduraDe(final, modo);
            if (moldura == null)
            {
                var pista = save.PistaDe(final, modo);
                if (pista == null || dados == null) return naTela;
                naTela.IconeDaPista = pista.Icone;
                naTela.Pista = finais.TextosDe(final).De("pista");
                return naTela;
            }
            naTela.Data = moldura.Data;
            naTela.Nova = moldura.Nova;
            naTela.VideoVisto = moldura.VideoVisto;
            naTela.Historia = historias.De(final, modo);
            if (dados == null) return naTela;
            naTela.Nome = finais.TextosDe(final).De("nome");
            // A receita que a pessoa usou; sem ela (save antigo ou rede), a da combinação.
            // shortcut: uma combinação de vários passos mostraria só o último; hoje todas têm um.
            naTela.Receita = moldura.Icone != null && moldura.Alvo != null ? new[] { new ArremessoCerto { Icone = moldura.Icone, Alvo = moldura.Alvo } } : dados.Combinacao;
            naTela.Pasta = finais.PastaDe(final);
            return naTela;
        }
    }
}
