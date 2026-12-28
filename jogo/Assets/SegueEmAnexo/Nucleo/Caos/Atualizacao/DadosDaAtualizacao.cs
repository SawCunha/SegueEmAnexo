using System;
using System.Collections.Generic;
using System.Linq;

namespace SegueEmAnexo
{
    public enum SistemaDoPc { Uaindows, Queijintosh, Trenux }

    public enum FormaDaAtualizacao { Espera, Senha }

    /// <summary>Uma frase aprovada em textos.md, com o id de lá.</summary>
    public sealed class TextoDaAtualizacao
    {
        public string Id { get; set; }
        /// <summary>Quem fala, nos textos do chat. Vazio nos dos sistemas.</summary>
        public string Quem { get; set; }
        public string Texto { get; set; }
    }

    /// <summary>Os textos de um dos três sistemas.</summary>
    public sealed class TextosDoSistema
    {
        public string Nome { get; set; }
        public string Aviso { get; set; }
        public string Titulo { get; set; }
        public List<TextoDaAtualizacao> Andamento { get; set; }
        public string DicaDaBarra { get; set; }
        public string Fim { get; set; }
        public string TituloDaSenha { get; set; }
        public List<TextoDaAtualizacao> Recusas { get; set; }
        public string Aceitacao { get; set; }
        /// <summary>Preço pendurado na janela. É só texto: não há nada para comprar.</summary>
        public string Etiqueta { get; set; }
    }

    /// <summary>O mesmo recurso, anunciado por um e respondido pelos outros dois.</summary>
    public sealed class RecursoComparado
    {
        public string Id { get; set; }
        public string Queijintosh { get; set; }
        public string Uaindows { get; set; }
        public string Trenux { get; set; }

        public string De(SistemaDoPc sistema) =>
            sistema == SistemaDoPc.Queijintosh ? Queijintosh : sistema == SistemaDoPc.Uaindows ? Uaindows : Trenux;
    }

    /// <summary>Um trecho da partida em que cabe uma atualização, em segundos de partida.</summary>
    public sealed class JanelaDeHorario
    {
        public double De { get; set; }
        public double Ate { get; set; }
    }

    /// <summary>De quantas a quantas tentativas a senha pede.</summary>
    public sealed class FaixaDeTentativas
    {
        public int De { get; set; }
        public int Ate { get; set; }
    }

    /// <summary>Resources/Dados/atualizacao.json: os números de camera-e-atualizacao.md e os textos de textos.md.</summary>
    public sealed class DadosDaAtualizacao
    {
        /// <summary>Quantas na primeira sexta do save, na segunda e assim por diante. A última vale para o resto.</summary>
        public List<int> PorSexta { get; set; }
        public List<JanelaDeHorario> Horarios { get; set; }
        public double Aviso { get; set; }
        public double DescansoDoAcerto { get; set; }
        public double TravamentoMaximo { get; set; }
        /// <summary>Daqui até o feriado, quem não arremessou nada não recebe atualização.</summary>
        public double SilencioDesde { get; set; }
        public List<int> FinaisSem { get; set; }
        public double Espera { get; set; }
        public double EsperaCurta { get; set; }
        public double VezesPuxando { get; set; }
        public FaixaDeTentativas TentativasNaEstreia { get; set; }
        public FaixaDeTentativas Tentativas { get; set; }
        public FaixaDeTentativas TentativasCurta { get; set; }
        public double EnvioDaSenha { get; set; }
        public double RespostaDaSenha { get; set; }
        public double SenhaAceitaSozinha { get; set; }
        public double TeclaMortaAoAbrir { get; set; }
        public double TeclaMortaAoFechar { get; set; }
        public FaixaDeTentativas Bolinhas { get; set; }
        /// <summary>A rara, em que os três discutem: 1 em cada tantas.</summary>
        public int RaraUmaEm { get; set; }
        /// <summary>Em que parte da barra cada frase aparece, conforme quantas são.</summary>
        public double SegundaFrase { get; set; }
        public double TerceiraFrase { get; set; }
        public double FalaDoChat { get; set; }
        public double Despedida { get; set; }
        public string AvisoDaRara { get; set; }
        public string CampoDaSenha { get; set; }
        public string EmbaixoDaSenha { get; set; }
        public string DicaDaSenha { get; set; }
        public Dictionary<SistemaDoPc, TextosDoSistema> Sistemas { get; set; }
        public List<RecursoComparado> Recursos { get; set; }
        /// <summary>No chat, quando o Queijintosh atualiza.</summary>
        public List<TextoDaAtualizacao> Defesas { get; set; }
        /// <summary>No chat, quando algum pede a senha.</summary>
        public List<TextoDaAtualizacao> Palpites { get; set; }

        public static DadosDaAtualizacao Ler(string json)
        {
            var dados = Json.Ler<DadosDaAtualizacao>(json);
            dados.Conferir();
            return dados;
        }

        private void Conferir()
        {
            Exigir(PorSexta?.Count > 0 && PorSexta.All(n => n >= 0 && n <= Horarios?.Count), "porSexta");
            Exigir(Horarios.All(h => h.De < h.Ate), "horarios");
            Exigir(Espera > 0 && EsperaCurta > 0 && VezesPuxando >= 1, "espera");
            foreach (var faixa in new[] { TentativasNaEstreia, Tentativas, TentativasCurta, Bolinhas }) Exigir(faixa != null && faixa.De >= 1 && faixa.De <= faixa.Ate, "tentativas ou bolinhas");
            Exigir(RaraUmaEm > 0, "raraUmaEm");
            Exigir(Sistemas?.Count == 3 && Sistemas.Values.All(s => s.Andamento?.Count > 0 && s.Recusas?.Count > 0), "sistemas");
            Exigir(Recursos?.Count > 0 && Defesas?.Count > 0 && Palpites?.Count > 0, "recursos, defesas ou palpites");
        }

        private static void Exigir(bool certo, string campo)
        {
            if (!certo) throw new FormatException($"atualizacao.json: confira {campo}.");
        }
    }
}
