using System;
using System.Collections.Generic;
using System.Linq;

namespace SegueEmAnexo
{
    /// <summary>
    /// O conteúdo de um arquivo de save. Campo novo entra com valor padrão, que serve aos saves antigos; mudança de sentido pede uma
    /// migração em <see cref="Migracoes"/>.
    /// </summary>
    public sealed class DadosDoSave
    {
        public const int VersaoAtual = 1;
        /// <summary>Quantas sextas o histórico lembra.</summary>
        public const int MaximoDoHistorico = 50;

        public int Versao { get; set; } = VersaoAtual;
        public Dictionary<Album, Dictionary<int, Moldura>> Molduras { get; set; } = new Dictionary<Album, Dictionary<int, Moldura>>();
        /// <summary>O que o déjà vu já revelou de cada final.</summary>
        public Dictionary<Album, Dictionary<int, Pista>> Pistas { get; set; } = new Dictionary<Album, Dictionary<int, Pista>>();
        public Dictionary<string, ConquistaGanha> Conquistas { get; set; } = new Dictionary<string, ConquistaGanha>();
        /// <summary>Andamento das conquistas e os números lidos no final 24.</summary>
        public Dictionary<string, long> Contadores { get; set; } = new Dictionary<string, long>();
        /// <summary>Sextas levadas até o fim. A interrompida não conta.</summary>
        public int Sextas { get; set; }
        /// <summary>Easter eggs: por id, o número da sexta em que saiu.</summary>
        public Dictionary<string, int> Achados { get; set; } = new Dictionary<string, int>();
        /// <summary>Número da sexta em que o pedido da padaria chega, ou nada.</summary>
        public int? PedidoDaPadaria { get; set; }
        /// <summary>A pasta "NÃO É NADA" já apareceu.</summary>
        public bool PastaAberta { get; set; }
        /// <summary>O final extra que vai valer na próxima sexta, ou nada.</summary>
        public int? SextaEscolhida { get; set; }
        /// <summary>Quantas sextas do final 23 já passaram.</summary>
        public int DiasDoTiao { get; set; }
        /// <summary>A pena do final 24: trabalhar em pé.</summary>
        public bool PenaDoCursor { get; set; }
        /// <summary>Extras tentados sem sucesso: a pasta mostra a pista mais clara.</summary>
        public List<int> ExtrasQueFalharam { get; set; } = new List<int>();
        /// <summary>O rodízio e os textos da atualização do sistema. Muda só quando a sexta termina.</summary>
        public MemoriaDaAtualizacao Atualizacao { get; set; } = new MemoriaDaAtualizacao();
        /// <summary>As falas do chat que ainda não saíram. Muda só quando a sexta termina.</summary>
        public MemoriaDoChat Chat { get; set; } = new MemoriaDoChat();
        public Modo UltimoModo { get; set; }
        /// <summary>Já houve a primeira partida.</summary>
        public bool JaJogou { get; set; }
        /// <summary>Até onde cada sexta chegou, da mais velha para a mais nova. Só fica neste arquivo.</summary>
        public List<RegistroDaSexta> Historico { get; set; } = new List<RegistroDaSexta>();

        /// <summary>Conserta o que um arquivo mexido à mão pode trazer, sem apagar o que foi ganho.</summary>
        internal void Normalizar()
        {
            Molduras = SemNulos(Molduras);
            Pistas = SemNulos(Pistas);
            foreach (var album in Molduras.Keys.ToList()) Molduras[album] = SemNulos(Molduras[album]);
            foreach (var album in Pistas.Keys.ToList()) Pistas[album] = SemNulos(Pistas[album]);
            Conquistas = SemNulos(Conquistas);
            Contadores ??= new Dictionary<string, long>();
            foreach (var chave in Contadores.Keys.ToList()) Contadores[chave] = Math.Max(0, Contadores[chave]);
            Achados ??= new Dictionary<string, int>();
            ExtrasQueFalharam = (ExtrasQueFalharam ?? new List<int>()).Where(Finais.EhExtra).Distinct().ToList();
            Atualizacao ??= new MemoriaDaAtualizacao();
            Atualizacao.Normalizar();
            Chat ??= new MemoriaDoChat();
            Chat.Normalizar();
            Historico = (Historico ?? new List<RegistroDaSexta>()).Where(r => r != null).ToList();
            Sextas = Math.Max(0, Sextas);
            DiasDoTiao = Math.Max(0, DiasDoTiao);
            if (SextaEscolhida is int escolhida && !Finais.EhExtra(escolhida)) SextaEscolhida = null;
        }

        private static Dictionary<TChave, TValor> SemNulos<TChave, TValor>(Dictionary<TChave, TValor> dados) where TValor : class =>
            (dados ?? new Dictionary<TChave, TValor>()).Where(p => p.Value != null).ToDictionary(p => p.Key, p => p.Value);
    }

    public sealed class Moldura
    {
        public DateTime Data { get; set; }
        /// <summary>O vídeo foi até o fim. Senão, o álbum oferece "Assistir".</summary>
        public bool VideoVisto { get; set; }
        /// <summary>Ainda não foi aberta no álbum.</summary>
        public bool Nova { get; set; }
        /// <summary>A receita que a pessoa usou. Null num save antigo e no final ganho pela rede.</summary>
        public string Icone { get; set; }
        public string Alvo { get; set; }
    }

    public sealed class Pista
    {
        public string Icone { get; set; }
        public string Alvo { get; set; }
    }

    /// <summary>Uma linha do histórico. Os tempos são segundos de partida, da primeira vez de cada coisa; null, se não houve.</summary>
    public sealed class RegistroDaSexta
    {
        public int Sexta { get; set; }
        public Modo Modo { get; set; }
        public int Arremessos { get; set; }
        public int Acertos { get; set; }
        public int Resolvidos { get; set; }
        public int? Combinou { get; set; }
        public int? PecaSaiu { get; set; }
        public int? Anexou { get; set; }
        public int? Perdeu { get; set; }
        /// <summary>"chefe", ou null.</summary>
        public string PerdeuPor { get; set; }
        public bool AnexouSozinha { get; set; }
        public bool TravouEnviando { get; set; }
        /// <summary>O degrau da ajuda a que chegou.</summary>
        public int Ajuda { get; set; }
        /// <summary>"final", "empate" ou "derrota". Null enquanto não acaba: a sexta foi abandonada.</summary>
        public string Desfecho { get; set; }
        /// <summary>O número do final, ou 0.</summary>
        public int Final { get; set; }
        /// <summary>O segundo em que acabou, ou 0.</summary>
        public int Acabou { get; set; }
    }

    public sealed class ConquistaGanha
    {
        public DateTime Data { get; set; }
        /// <summary>Ainda não apareceu na tela de conquistas.</summary>
        public bool Nova { get; set; }
    }
}
