using System.Collections.Generic;

namespace SegueEmAnexo
{
    /// <summary>Uma imagem recortada de um personagem dos avisos. A posição é a do canto, a partir do ponto entre os pés.</summary>
    public sealed class PecaDoAviso
    {
        public string Nome { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public float Largura { get; set; }
        public float Altura { get; set; }
    }

    /// <summary>As peças de um personagem, de trás para a frente. Sai de jogo/Ferramentas/copia_arte.py.</summary>
    public sealed class PecasDoAviso
    {
        public float Escala { get; set; }
        public List<PecaDoAviso> Pecas { get; set; } = new List<PecaDoAviso>();

        public static IReadOnlyDictionary<string, PecasDoAviso> Ler(string json) => Json.Ler<Dictionary<string, PecasDoAviso>>(json);
    }
}
