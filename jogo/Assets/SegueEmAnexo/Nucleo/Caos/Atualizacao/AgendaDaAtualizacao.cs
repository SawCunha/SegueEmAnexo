using System;
using System.Collections.Generic;

namespace SegueEmAnexo
{
    /// <summary>Uma atualização com hora marcada.</summary>
    public sealed class AtualizacaoMarcada
    {
        public SistemaDoPc Sistema { get; set; }
        public FormaDaAtualizacao Forma { get; set; }
        /// <summary>Os três querem ao mesmo tempo e discutem. O <see cref="Sistema"/> é quem fica com a barra ou com o campo.</summary>
        public bool Rara { get; set; }
        /// <summary>Quando a janela abre, em segundos de partida.</summary>
        public double Hora { get; set; }
        /// <summary>Adiada para depois disto, não vem mais.</summary>
        public double Prazo { get; set; }
        /// <summary>De 0 a 1: vira o número da tentativa que aceita, quando a janela abre.</summary>
        public double Sorte { get; set; }
    }

    /// <summary>Decide, no começo da sexta, quais atualizações vêm e a que horas.</summary>
    public static class AgendaDaAtualizacao
    {
        /// <param name="numeroDaSexta">1 é a primeira do save.</param>
        public static List<AtualizacaoMarcada> Sortear(DadosDaAtualizacao dados, MemoriaDaAtualizacao memoria, int numeroDaSexta, SorteioDaAtualizacao sorteio)
        {
            var agenda = new List<AtualizacaoMarcada>();
            var quantas = dados.PorSexta[Math.Min(Math.Max(numeroDaSexta, 1), dados.PorSexta.Count) - 1];
            if (quantas == 0) return agenda;

            var sistema = memoria.Proximo(memoria.Ultimo, sorteio);
            var outro = memoria.Proximo(sistema, sorteio);
            var forma = Forma(memoria, sistema, quantas > 1 ? outro : (SistemaDoPc?)null, sorteio);
            for (var i = 0; i < quantas; i++)
            {
                var horario = dados.Horarios[i];
                agenda.Add(new AtualizacaoMarcada
                {
                    Sistema = i == 0 ? sistema : outro,
                    Forma = i == 0 ? forma : Oposta(forma),
                    Rara = sorteio.Inteiro(1, dados.RaraUmaEm) == 1,
                    Hora = sorteio.Entre(horario.De, horario.Ate),
                    Prazo = horario.Ate,
                    Sorte = sorteio.Fracao()
                });
            }
            return agenda;
        }

        // A forma que mostra mais versões novas; no empate, sorteio.
        private static FormaDaAtualizacao Forma(MemoriaDaAtualizacao memoria, SistemaDoPc primeiro, SistemaDoPc? segundo, SorteioDaAtualizacao sorteio)
        {
            var sorteada = (FormaDaAtualizacao)sorteio.Inteiro(0, 1);
            return Novas(Oposta(sorteada)) > Novas(sorteada) ? Oposta(sorteada) : sorteada;

            int Novas(FormaDaAtualizacao forma) =>
                (memoria.Viu(primeiro, forma) ? 0 : 1) + (segundo is SistemaDoPc s && !memoria.Viu(s, Oposta(forma)) ? 1 : 0);
        }

        private static FormaDaAtualizacao Oposta(FormaDaAtualizacao forma) =>
            forma == FormaDaAtualizacao.Espera ? FormaDaAtualizacao.Senha : FormaDaAtualizacao.Espera;
    }
}
