using System.Collections.Generic;

namespace SegueEmAnexo
{
    /// <summary>Uma linha de Resources/Partida/pecas.json, por nome. Quem escreve é Ferramentas/copia_arte_da_partida.py.</summary>
    public sealed class MedidaDaPeca
    {
        public float Largura { get; set; }
        public float Altura { get; set; }
        /// <summary>Do canto de cima, à esquerda.</summary>
        public float[] Pivo { get; set; }
        /// <summary>A imagem em que ela está, com outras. Null: tem uma só dela.</summary>
        public string Folha { get; set; }
        public float X { get; set; }
        public float Y { get; set; }

        public static IReadOnlyDictionary<string, MedidaDaPeca> Ler(string json) => Json.Ler<Dictionary<string, MedidaDaPeca>>(json);
    }
}
