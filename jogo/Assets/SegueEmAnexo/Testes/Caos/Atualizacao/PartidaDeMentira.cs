using System;
using System.Collections.Generic;
using UnityEngine;

namespace SegueEmAnexo.Testes
{
    /// <summary>O pedaço da Sexta que a atualização usa: relógio em passos de 1/120 s e um travamento que só anda se deixarem.</summary>
    internal sealed class PartidaDeMentira : ISituacaoDaSexta
    {
        public const double Passo = 1.0 / 120;
        private double _pedido;
        private long _passos;

        public AtualizacaoDoSistema Atualizacao;
        public double Inicio;
        public double Hora { get; private set; }
        public bool IconeNaMaoOuNoAr { get; set; }
        public double DesdeOAcerto { get; set; } = double.PositiveInfinity;
        public double Travamento { get; set; }
        public bool TelaApagada { get; set; }
        public bool Video { get; set; }
        public bool ArremessouAlgo { get; set; } = true;
        public bool Feriado { get; set; }
        public int FinalExtra { get; set; }

        /// <summary>Tudo que aconteceu, com a hora.</summary>
        public readonly List<(double hora, TipoDeAcontecimento tipo, string fala)> Diario = new List<(double, TipoDeAcontecimento, string)>();

        public static DadosDaAtualizacao Dados() => DadosDaAtualizacao.Ler(Resources.Load<TextAsset>("Dados/atualizacao").text);

        /// <summary>Já com uma atualização marcada para os 5 s.</summary>
        public static PartidaDeMentira Com(FormaDaAtualizacao forma, SistemaDoPc sistema = SistemaDoPc.Uaindows, MemoriaDaAtualizacao memoria = null, double sorte = 0, bool rara = false, ulong semente = 1)
        {
            var partida = new PartidaDeMentira();
            var marcada = new AtualizacaoMarcada { Sistema = sistema, Forma = forma, Hora = 5, Prazo = 60, Sorte = sorte, Rara = rara };
            partida.Atualizacao = new AtualizacaoDoSistema(Dados(), memoria ?? new MemoriaDaAtualizacao(), partida, new[] { marcada }, semente);
            return partida;
        }

        /// <summary>Uma sexta de verdade, com a agenda sorteada.</summary>
        public static PartidaDeMentira Sexta(int numero, MemoriaDaAtualizacao memoria, ulong semente)
        {
            var partida = new PartidaDeMentira();
            partida.Atualizacao = new AtualizacaoDoSistema(Dados(), memoria, partida, numero, semente);
            return partida;
        }

        /// <summary>Um quadro da tela, de qualquer duração.</summary>
        public void Quadro(double dt)
        {
            _pedido += dt;
            for (var alvo = (long)Math.Floor(_pedido / Passo + 1e-6); _passos < alvo; _passos++) UmPasso();
        }

        public void Passar(double segundos)
        {
            for (var i = Math.Round(segundos / Passo); i > 0; i--) UmPasso();
        }

        public void PassarAte(Func<bool> pronto, double limite = 60)
        {
            for (var i = limite / Passo; i > 0 && !pronto(); i--) UmPasso();
            if (!pronto()) throw new TimeoutException("Não aconteceu em " + limite + " s.");
        }

        public PartidaDeMentira Aberta()
        {
            PassarAte(() => Atualizacao.Aberta);
            return this;
        }

        private void UmPasso()
        {
            if (!Atualizacao.Para(ParteDaPartida.Relogio)) Hora += Passo;
            Atualizacao.Passo(Passo);
            if (!Atualizacao.Para(ParteDaPartida.Travamento)) Travamento += 0.25 * Passo;
            if (!Atualizacao.Para(ParteDaPartida.CaosComTempo)) DesdeOAcerto += Passo;
            while (Atualizacao.TentarLer(out var a)) Diario.Add((Hora, a.Tipo, a.Fala?.Id));
        }
    }
}
