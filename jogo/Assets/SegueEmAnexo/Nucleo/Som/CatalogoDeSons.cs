using System;
using System.Collections.Generic;

namespace SegueEmAnexo
{
    /// <summary>Uma linha de sons.json, que vem pronto de arte/som.</summary>
    public sealed class ModeloDeSom
    {
        public string Nome { get; set; }
        /// <summary>"Efeitos" ou "Música": de qual volume das Opções ele depende.</summary>
        public string Grupo { get; set; }
        public string Familia { get; set; }
        /// <summary>De 0 a 1, antes das Opções.</summary>
        public float Volume { get; set; }
        public bool Laco { get; set; }
        public List<string> Arquivos { get; set; }

        public bool EhMusica => Grupo == "Música";
    }

    /// <summary>Resources/Dados/sons.json.</summary>
    public sealed class CatalogoDeSons
    {
        private readonly Dictionary<string, ModeloDeSom> _porNome = new Dictionary<string, ModeloDeSom>();

        private sealed class Arquivo
        {
            public List<ModeloDeSom> Sons { get; set; }
        }

        public IReadOnlyCollection<ModeloDeSom> Todos => _porNome.Values;

        /// <summary>O jogo não para por causa de um som: sem ele, null.</summary>
        public ModeloDeSom De(string nome) => _porNome.TryGetValue(nome, out var som) ? som : null;

        public static CatalogoDeSons Ler(string json)
        {
            var catalogo = new CatalogoDeSons();
            foreach (var som in Json.Ler<Arquivo>(json)?.Sons ?? throw new FormatException("sons.json está vazio."))
            {
                if (string.IsNullOrEmpty(som.Nome) || !(som.Arquivos?.Count > 0)) throw new FormatException($"sons.json: \"{som.Nome}\" sem nome ou sem arquivo.");
                for (var i = 0; i < som.Arquivos.Count; i++) som.Arquivos[i] = som.Arquivos[i].Replace(".ogg", ""); // Resources não usa a extensão
                catalogo._porNome.Add(som.Nome, som);
            }
            return catalogo;
        }
    }

    /// <summary>Resources/Dados/mixagem.json: o que se acerta de ouvido, fora o volume de cada som.</summary>
    public sealed class Mixagem
    {
        /// <summary>Segundos entre dois sons de mesmo nome. "" vale para quem não está na lista.</summary>
        public Dictionary<string, float> EntreIguais { get; set; }
        /// <summary>Segundos entre dois avisos de que o texto está coberto: quem escreve aperta muitas teclas seguidas.</summary>
        public float EntreTeclasMudas { get; set; }
        /// <summary>Quanto o tom pode variar, para mais e para menos.</summary>
        public Dictionary<string, float> Tom { get; set; }
        /// <summary>Quantos sons podem começar no mesmo quadro.</summary>
        public int PorQuadro { get; set; }
        /// <summary>Em que travamento cada camada da música começa a entrar, e em qual está inteira.</summary>
        public float[] Camada2 { get; set; }
        public float[] Camada3 { get; set; }
        /// <summary>Segundos para uma camada ir de nada a tudo.</summary>
        public float SubidaDaCamada { get; set; }
        /// <summary>Segundos para a música dar lugar ao feriado, e voltar.</summary>
        public float TrocaDoFeriado { get; set; }
        /// <summary>Quanto da música fica durante a atualização do sistema.</summary>
        public float MusicaNaAtualizacao { get; set; }
        /// <summary>Quanto da música fica enquanto o áudio de três horas toca por cima.</summary>
        public float MusicaComBarulho { get; set; }
        /// <summary>De uma chuva, quantas peças por segundo se ouvem, no máximo.</summary>
        public float CaemPorSegundo { get; set; }
        /// <summary>O travamento de cada alarme. O primeiro repete de tempos em tempos; o segundo não para.</summary>
        public float Alarme1 { get; set; }
        public float Alarme2 { get; set; }
        public float EntreAlarmes { get; set; }
        /// <summary>O fogo com uma janela, e quanto cada outra soma.</summary>
        public float Fogo { get; set; }
        public float PorJanela { get; set; }
        /// <summary>O tom da ventoinha com o travamento em 0 e em 100.</summary>
        public float[] TomDaVentoinha { get; set; }
        /// <summary>Segundos para um laço entrar ou sair sem estalo.</summary>
        public float EntradaDoLaco { get; set; }
        /// <summary>Na derrota, quanto a ventoinha demora a parar.</summary>
        public float Desligar { get; set; }

        public static Mixagem Ler(string json)
        {
            var m = Json.LerSemSobras<Mixagem>(json);
            var certo = m?.EntreIguais != null && m.EntreIguais.ContainsKey("") && m.Tom != null && m.PorQuadro > 0 && m.Camada2?.Length == 2 && m.Camada3?.Length == 2
                && m.TomDaVentoinha?.Length == 2 && m.SubidaDaCamada > 0 && m.TrocaDoFeriado > 0 && m.EntradaDoLaco > 0 && m.Desligar > 0 && m.EntreAlarmes > 0 && m.CaemPorSegundo > 0;
            return certo ? m : throw new FormatException("mixagem.json: falta algum número.");
        }
    }
}
