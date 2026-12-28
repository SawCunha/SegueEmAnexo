using System;

namespace SegueEmAnexo.Demonstracao
{
    /// <summary>O pouco de partida que a demonstração precisa: relógio, travamento, um fogo e um e-mail. Não é a Sexta do jogo.</summary>
    internal sealed class MesaDeMentira : ISituacaoDaSexta
    {
        private const double Passo = 1.0 / 120;
        public const string Carta = "Prezado doutor Geraldão,\nconforme combinado, segue em anexo o relatório da impressora, que Deus a tenha.\nQualquer coisa, é só chamar.\nHoje não.";
        private double _resto;

        public AtualizacaoDoSistema Atualizacao;
        public double Hora { get; private set; } = 90;
        public bool IconeNaMaoOuNoAr { get; set; }
        public double DesdeOAcerto { get; private set; } = double.PositiveInfinity;
        public double Travamento { get; private set; } = 38;
        public bool TelaApagada => false;
        public bool Video => false;
        public bool ArremessouAlgo => true;
        public bool Feriado => false;
        public int FinalExtra => 0;
        /// <summary>Segundos de fogo. Parado durante a atualização.</summary>
        public double Fogo { get; private set; }
        public int Letras { get; private set; } = 60;

        public void Andar(double segundos)
        {
            _resto += Math.Min(segundos, 0.1);
            for (; _resto >= Passo; _resto -= Passo)
            {
                if (!Atualizacao.Para(ParteDaPartida.Relogio)) Hora += Passo;
                Atualizacao.Passo(Passo);
                if (!Atualizacao.Para(ParteDaPartida.Travamento)) Travamento = Math.Min(80, Travamento + 0.5 * Passo);
                if (!Atualizacao.Para(ParteDaPartida.Fogo)) Fogo += Passo;
            }
        }

        public void Escrever()
        {
            if (Atualizacao.Aceita(ComandoDaMesa.Escrever)) Letras = Letras % Carta.Length + 1;
        }
    }
}
