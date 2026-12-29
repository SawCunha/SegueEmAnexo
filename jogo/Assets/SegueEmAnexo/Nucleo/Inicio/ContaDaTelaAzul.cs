using System;

namespace SegueEmAnexo
{
    public enum DemoraDaTelaAzul { Nenhuma, Avisa, OfereceVoltar }

    /// <summary>
    /// O andamento da tela azul. A porcentagem é o carregamento de verdade: só sobe, em saltos, e nunca passa do que já carregou.
    /// Se ele acabar cedo, ela segue os saltos até o tempo da tabela de docs/design/screens.md.
    /// </summary>
    public sealed class ContaDaTelaAzul
    {
        /// <summary>Segundos de cada versão, com a entrada e a saída.</summary>
        public const float PrimeiraVez = 4f, OutrasVezes = 2f, Rapida = 1f;
        public const float AvisaEm = 8f, OfereceVoltarEm = 20f;
        /// <summary>Quanto o 100% fica na tela antes de ela sair.</summary>
        public const float TempoCheia = 0.25f;

        // Parte do tempo em que cada salto acontece, e até onde ele vai.
        private static readonly (float quando, int ate)[] Saltos = { (0.06f, 3), (0.14f, 12), (0.3f, 31), (0.42f, 38), (0.55f, 64), (0.74f, 81), (0.88f, 97) };

        private readonly float _ateCheia;
        private float _tempo, _espera;
        private float _cheiaHa = -1f;

        /// <param name="duracao">Uma das três acima.</param>
        /// <param name="saida">Quanto a tela leva para sumir depois de <see cref="Terminou"/>.</param>
        public ContaDaTelaAzul(float duracao, float saida) => _ateCheia = Math.Max(0f, duracao - saida - TempoCheia);

        public int Porcento { get; private set; }
        /// <summary>O carregamento acabou: a partir daqui, um toque pula o resto.</summary>
        public bool PodePular { get; private set; }
        /// <summary>Hora de a tela sair e a partida abrir.</summary>
        public bool Terminou { get; private set; }
        public DemoraDaTelaAzul Demora { get; private set; }

        /// <param name="passo">Quanto a animação anda: uma travada não pode pular a tela.</param>
        /// <param name="real">Quanto passou no relógio.</param>
        /// <param name="carregado">De 0 a 1.</param>
        public void Passar(float passo, float real, float carregado)
        {
            if (Terminou) return;
            _tempo += passo;
            _espera += real;
            PodePular = carregado >= 1f;
            Demora = PodePular || _espera < AvisaEm ? DemoraDaTelaAzul.Nenhuma : _espera < OfereceVoltarEm ? DemoraDaTelaAzul.Avisa : DemoraDaTelaAzul.OfereceVoltar;

            if (PodePular && _tempo >= _ateCheia)
            {
                Porcento = 100;
                _cheiaHa = _cheiaHa < 0f ? 0f : _cheiaHa + passo;
                Terminou = _cheiaHa >= TempoCheia;
                return;
            }
            var salto = 0;
            foreach (var (quando, ate) in Saltos)
                if (_tempo >= quando * _ateCheia) salto = ate;
            Porcento = Math.Max(Porcento, Math.Min(salto, (int)(Math.Max(0f, carregado) * 100f)));
        }

        /// <returns>Falso se ainda não dá.</returns>
        public bool Pular()
        {
            if (!PodePular) return false;
            Porcento = 100;
            Terminou = true;
            return true;
        }
    }
}
