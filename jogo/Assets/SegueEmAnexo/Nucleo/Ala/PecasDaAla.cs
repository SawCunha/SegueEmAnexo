using System;
using System.Collections.Generic;

namespace SegueEmAnexo
{
    /// <summary>Resources/Ala/pecas.json: tamanho e pivô de cada peça, e o esqueleto de cada personagem. Quem escreve é Ferramentas/copia_camera.py.</summary>
    public sealed class PecasDaAla
    {
        /// <summary>A pasta das peças da sala.</summary>
        public const string Sala = "cena";

        /// <summary>Largura e altura da cena.</summary>
        public float[] Cena { get; set; }
        public Dictionary<string, Dictionary<string, PecaDaAla>> Pecas { get; set; }
        public Dictionary<string, EsqueletoDaAla> Elenco { get; set; }

        public static PecasDaAla Ler(string json) => Json.Ler<PecasDaAla>(json) ?? throw new FormatException("Ala/pecas.json está vazio.");

        public static string CaminhoDe(string pasta, string peca) => $"Ala/{pasta}/{peca}";

        /// <summary>Tudo que a câmera abre, para a tela de carregamento adiantar.</summary>
        public IEnumerable<string> Caminhos()
        {
            foreach (var pasta in Pecas)
                foreach (var peca in pasta.Value.Keys) yield return CaminhoDe(pasta.Key, peca);
        }
    }

    public sealed class PecaDaAla
    {
        public float[] Tamanho { get; set; }
        /// <summary>Em pixels, a partir do canto de cima, à esquerda.</summary>
        public float[] Pivo { get; set; }
        /// <summary>Só as da sala: onde o pivô fica na cena.</summary>
        public float[] Pos { get; set; }
    }

    public sealed class EsqueletoDaAla
    {
        /// <summary>O ponto dos pés na cena.</summary>
        public float[] Posicao { get; set; }
        /// <summary>De trás para a frente.</summary>
        public List<LugarDoCorpo> Ordem { get; set; }
    }

    public sealed class LugarDoCorpo
    {
        public string Lugar { get; set; }
        /// <summary>Quem o carrega. Null são os pés.</summary>
        public string Pai { get; set; }
        /// <summary>Contada do pivô do pai.</summary>
        public float[] Pos { get; set; }
        public List<string> Opcoes { get; set; }
        /// <summary>A peça do parado. Null começa escondido.</summary>
        public string Inicial { get; set; }
    }
}
