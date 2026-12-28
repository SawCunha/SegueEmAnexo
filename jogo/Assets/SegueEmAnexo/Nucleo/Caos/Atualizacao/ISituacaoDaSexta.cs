namespace SegueEmAnexo
{
    /// <summary>O que a atualização precisa saber da partida. A Sexta implementa; os testes e a demonstração imitam.</summary>
    public interface ISituacaoDaSexta
    {
        /// <summary>Segundos de partida: 0 é 9h, 600 é 18h.</summary>
        double Hora { get; }
        /// <summary>Um ícone está na mão ou ainda voando.</summary>
        bool IconeNaMaoOuNoAr { get; }
        /// <summary>Segundos desde o último acerto. Infinito, se não houve.</summary>
        double DesdeOAcerto { get; }
        /// <summary>De 0 a 100.</summary>
        double Travamento { get; }
        bool TelaApagada { get; }
        bool Video { get; }
        bool ArremessouAlgo { get; }
        bool Feriado { get; }
        /// <summary>O final extra que manda na sexta, de 21 a 25, ou 0.</summary>
        int FinalExtra { get; }
    }

    /// <summary>O que pode parar durante a atualização.</summary>
    public enum ParteDaPartida { Relogio, Travamento, Fogo, PuxaoDoChefe, CaosComTempo, Email, Camera, Chat, BarraDeTarefas }

    /// <summary>O que o jogador pede à mesa.</summary>
    public enum ComandoDaMesa { Pegar, Soltar, Escrever }
}
