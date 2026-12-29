using System;

namespace SegueEmAnexo
{
    /// <summary>
    /// Por que a ala reage. Os primeiros são acontecimentos, que chegam pela fila; os outros duram, e a câmera os tira da <see cref="SituacaoDaAla"/>.
    /// </summary>
    public enum MotivoDaAla
    {
        Errou, Acertou, Resolveu, PecaNoEmail, FogoNovo, DejaVu, ChefeEspia, CadeiraGira, ElevadorApita, LuzPisca, Perguntou,
        JogoNaTv, FimDaTarde,
        Travou60, Travou85, DezParaAsSeis, IconeNoAr, ChefePuxa, FogoPerto, TelaApagada,
        Uaindows, Queijintosh, Trenux,
        Final9, Final21, Final22, Final23, Final24, Final25
    }

    /// <summary>O que a câmera precisa saber de um acontecimento da sexta. PROVISÓRIO: a partida terá a fila dela.</summary>
    public readonly struct AcontecimentoDaAla
    {
        public readonly MotivoDaAla Motivo;
        /// <summary>Onde foi, na tela de 1920x1080. É para lá que a ala olha.</summary>
        public readonly PontoDaAla Onde;

        public AcontecimentoDaAla(MotivoDaAla motivo, PontoDaAla onde = default)
        {
            if (!EhAcontecimento(motivo)) throw new ArgumentException($"{motivo} vem da situação, não da fila.", nameof(motivo));
            Motivo = motivo;
            Onde = onde;
        }

        public static bool EhAcontecimento(MotivoDaAla motivo) => motivo <= MotivoDaAla.Perguntou;
    }

    public enum FogoDaAla { Longe, NaVizinha, NaCamera }
    public enum SistemaAtualizando { Nenhum, Uaindows, Queijintosh, Trenux }
    public enum ArDaAla { Desligado, ElNino, LaNina }
    public enum CeuDaAla { Manha, Tarde, Noite }

    /// <summary>A sexta, do jeito que a câmera a vê. Um objeto só, que a partida atualiza a cada passo.</summary>
    public sealed class SituacaoDaAla
    {
        public Modo Modo;
        /// <summary>De 9 a 18. 17,5 é 17h30.</summary>
        public float Hora = 9f;
        /// <summary>De 0 a 100.</summary>
        public float Travamento;
        public bool IconeNoAr;
        public PontoDaAla OndeVoa;
        public FogoDaAla Fogo;
        public PontoDaAla OndeQueima;
        public bool ChefePuxando, TelaApagada, SamambaiaChamou, TvLigada;
        /// <summary>Ela atravessa a área de trabalho: não pode estar também na câmera.</summary>
        public bool MimosaPasseando;
        public SistemaAtualizando Atualizando;
        public ArDaAla Ar;
        /// <summary>9 quando o feriado começa; de 21 a 25 na sexta inteira de um extra; 0 no resto.</summary>
        public int Final;
        /// <summary>O número da plaquinha do Seu Tião, de 3 a 0.</summary>
        public int DiasDoTiao = 3;
        /// <summary>Depois do final 23: a cadeira vazia e o pratinho de bolo.</summary>
        public bool TiaoFoiEmbora;
        /// <summary>O canto de dentro da janela da câmera na tela, e quanto a cena encolhe nela.</summary>
        public PontoDaAla Janela;
        public float Escala = 0.5f;

        private readonly bool[] _naMesa = new bool[Ala.Quantos];
        private readonly PontoDaAla[] _ondeNaMesa = new PontoDaAla[Ala.Quantos];

        /// <summary>A pessoa sai da câmera e passa a andar na área de trabalho. Chame de novo para mudar a posição.</summary>
        public void PorNaMesa(Pessoa quem, PontoDaAla onde)
        {
            _naMesa[(int)quem] = true;
            _ondeNaMesa[(int)quem] = onde;
        }

        public void Devolver(Pessoa quem) => _naMesa[(int)quem] = false;
        public bool NaMesa(Pessoa quem) => _naMesa[(int)quem];
        public PontoDaAla OndeNaMesa(Pessoa quem) => _ondeNaMesa[(int)quem];
    }
}
