using System.Collections.Generic;

namespace SegueEmAnexo
{
    /// <summary>Como o final sai às 18h. Por enquanto só com peça: os outros jeitos pedem código próprio.</summary>
    public enum FechoDoFinal { Peca }

    /// <summary>Um ícone e um alvo: serve para a combinação e para o que resolve um caos.</summary>
    public sealed class ArremessoCerto
    {
        public string Icone { get; set; }
        public string Alvo { get; set; }
    }

    public sealed class UsoCerto
    {
        public string Icone { get; set; }
        /// <summary>Uma janela, um lugar, "janela-em-chamas", "qualquer-janela" ou "peca".</summary>
        public string Em { get; set; }
    }

    public sealed class DadosDaPeca
    {
        public string Id { get; set; }
        /// <summary>Uma janela ou, se sai na hora, também um lugar.</summary>
        public string SaiDe { get; set; }
        /// <summary>Segundos até sair, contados só enquanto a janela de onde sai está queimando. Zero: sai na hora.</summary>
        public float Demora { get; set; }
        /// <summary>Segundos que aguenta solta em cima de uma janela em chamas. Zero: não queima.</summary>
        public float QueimaEm { get; set; }
    }

    /// <summary>Um caos de um final. Cada família usa só os campos dela; ver <see cref="Familias"/>.</summary>
    public sealed class DadosDoCaos
    {
        public string Id { get; set; }
        public string Familia { get; set; }
        /// <summary>Pode ser sorteado para abrir o dia. Falso em quem mexe na peça.</summary>
        public bool AbreODia { get; set; } = true;
        public List<UsoCerto> Resolve { get; set; } = new List<UsoCerto>();
        /// <summary>A janela que ele abre ou cobre.</summary>
        public string Janela { get; set; }
        public string Foco { get; set; }
        public int Comeca { get; set; }
        public int PorClique { get; set; }
        public int Teto { get; set; }
        public float PorSegundo { get; set; }
        public float Segundos { get; set; }
        /// <summary>O retângulo que ele toma da tela, fora da faixa dos ícones: x, y, largura e altura.</summary>
        public float[] Espaco { get; set; }
        /// <summary>Largura e altura da placa ou selo que a mesa desenha fora das janelas, e que vale como alvo; ver <see cref="Sexta.PlacaDe"/>.</summary>
        public float[] Placa { get; set; }
        /// <summary>Quanto o chefe demora a voltar. Zero: resolver é de vez.</summary>
        public float Volta { get; set; }
        public string Som { get; set; }
        public string Efeito { get; set; }
    }

    /// <summary>No Com RH, a ajuda da Cidinha entra no lugar de um caos.</summary>
    public sealed class TrocaDaCidinha
    {
        public string Sai { get; set; }
        public DadosDoCaos Entra { get; set; }
    }

    /// <summary>Resources/Finais/NN-nome/final.json.</summary>
    public sealed class DadosDoFinal
    {
        public int Id { get; set; }
        /// <summary>Todos precisam acontecer, em qualquer ordem.</summary>
        public List<ArremessoCerto> Combinacao { get; set; }
        public FechoDoFinal Fecha { get; set; }
        /// <summary>Quantas palavras a combinação já queima.</summary>
        public int FuraEmail { get; set; }
        /// <summary>A hora do relógio em que a peça que está no e-mail apronta: 17,9667 é 17h58. Zero: só às 18h.</summary>
        public float Consequencia { get; set; }
        public DadosDaPeca Peca { get; set; }
        public List<DadosDoCaos> Caos { get; set; }
        public TrocaDaCidinha Cidinha { get; set; }

        /// <summary>Os caos deste modo. Se a família da Cidinha ainda não existe no código, vale o do Sem RH.</summary>
        internal IEnumerable<DadosDoCaos> CaosNo(Modo modo)
        {
            foreach (var caos in Caos)
                yield return modo == Modo.ComRh && Cidinha?.Sai == caos.Id && Familias.Pronta(Cidinha.Entra.Familia) ? Cidinha.Entra : caos;
        }
    }
}
