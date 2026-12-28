namespace SegueEmAnexo
{
    /// <summary>O sorteio das regras, com semente (SplitMix64): um só por sexta. A mesma semente dá a mesma sequência em qualquer PC, o que System.Random não promete.</summary>
    public sealed class Sorteio
    {
        private ulong _estado;

        public Sorteio(ulong semente) => _estado = semente;

        /// <summary>De 0, incluído, a 1, fora.</summary>
        public double Fracao()
        {
            _estado += 0x9E3779B97F4A7C15UL;
            var z = _estado;
            z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
            z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
            return ((z ^ (z >> 31)) >> 11) * (1.0 / (1UL << 53));
        }

        /// <summary>Os dois limites entram.</summary>
        public int Inteiro(int minimo, int maximo) => minimo + (int)(Fracao() * (maximo - minimo + 1));

        public double Entre(double minimo, double maximo) => minimo + Fracao() * (maximo - minimo);
    }
}
