using System;

namespace SegueEmAnexo
{
    /// <summary>O que aconteceria ao soltar agora.</summary>
    public readonly struct Soltura
    {
        public readonly bool Arremessa;
        /// <summary>Da mão, em pixels por segundo.</summary>
        public readonly float VelocidadeX, VelocidadeY;

        public Soltura(bool arremessa, float velocidadeX, float velocidadeY)
        {
            Arremessa = arremessa;
            VelocidadeX = velocidadeX;
            VelocidadeY = velocidadeY;
        }

        public float Rapidez => (float)Math.Sqrt(VelocidadeX * VelocidadeX + VelocidadeY * VelocidadeY);
    }

    /// <summary>
    /// O gesto: das amostras do ponteiro, decide se soltar é usar ou arremessar. É a única parte da partida que sabe como isso é medido;
    /// para trocar o gesto, troque a classe em <see cref="ContextoDaSexta.Mao"/>.
    /// </summary>
    public interface IMao
    {
        /// <summary>Pegou um ícone: começa do zero.</summary>
        void Pegar(double tempo, float x, float y);
        void Mover(double tempo, float x, float y);
        /// <summary>A mira mostra esta conta, e soltar usa a mesma.</summary>
        Soltura Avaliar();
    }

    /// <summary>A velocidade média da mão no passado recente, contra um limiar.</summary>
    public sealed class Mao : IMao
    {
        private struct Amostra
        {
            public double Tempo;
            public float X, Y;
        }

        private readonly NumerosDaMao _numeros;
        private readonly Amostra[] _amostras = new Amostra[256];
        private int _primeira, _quantas;

        public Mao(NumerosDaMao numeros) => _numeros = numeros;

        public void Pegar(double tempo, float x, float y)
        {
            _quantas = 0;
            Mover(tempo, x, y);
        }

        public void Mover(double tempo, float x, float y)
        {
            if (_quantas == _amostras.Length) Esquecer();
            _amostras[(_primeira + _quantas++) % _amostras.Length] = new Amostra { Tempo = tempo, X = x, Y = y };
            // Fica uma mais velha que a janela, para a média cobrir a janela inteira.
            while (_quantas > 2 && tempo - Da(1).Tempo >= _numeros.Janela) Esquecer();
        }

        public Soltura Avaliar()
        {
            if (_quantas < 2) return default;
            var de = Da(0);
            var ate = Da(_quantas - 1);
            var tempo = Math.Max((float)(ate.Tempo - de.Tempo), _numeros.Minimo);
            var x = (ate.X - de.X) / tempo;
            var y = (ate.Y - de.Y) / tempo;
            return new Soltura(x * x + y * y >= _numeros.Limiar * _numeros.Limiar, x, y);
        }

        private Amostra Da(int qual) => _amostras[(_primeira + qual) % _amostras.Length];

        private void Esquecer()
        {
            _primeira = (_primeira + 1) % _amostras.Length;
            _quantas--;
        }
    }
}
