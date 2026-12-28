using System;

namespace SegueEmAnexo
{
    /// <summary>O que acontece ao soltar agora.</summary>
    public readonly struct Soltura
    {
        public readonly bool Arremessa;
        /// <summary>A do arremesso, já firme, em pixels por segundo. Sem arremesso, a da mão.</summary>
        public readonly float VelocidadeX, VelocidadeY;
        /// <summary>Quão depressa a mão anda agora. Com arremesso, ela pode já ter freado.</summary>
        public readonly float DaMao;
        /// <summary>A mão está em pleno puxão: arremessa mesmo que a tela ainda não tenha tido tempo de avisar.</summary>
        public readonly bool Clara;

        public Soltura(bool arremessa, float velocidadeX, float velocidadeY, float daMao = 0, bool clara = false)
        {
            Arremessa = arremessa;
            VelocidadeX = velocidadeX;
            VelocidadeY = velocidadeY;
            DaMao = daMao;
            Clara = clara;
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

    /// <summary>
    /// A velocidade média da mão no passado recente, com memória: começa em usar, passa a arremessar quando a mão corre e só volta a usar
    /// depois de ela ficar calma por um tempo. Entre as duas velocidades vale o que já valia, e a mão que treme não muda a decisão.
    /// </summary>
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
        private bool _arremessa;
        private double _corre, _calma, _voltou; // desde quando corre, desde quando está calma e quando voltou a usar
        private float _x, _y, _rapidez; // a mão agora
        private float _rumoX, _rumoY; // o arremesso

        public Mao(NumerosDaMao numeros) => _numeros = numeros;

        public void Pegar(double tempo, float x, float y)
        {
            _quantas = 0;
            _arremessa = false;
            _corre = double.PositiveInfinity;
            _calma = tempo;
            _voltou = double.NegativeInfinity;
            _x = _y = _rapidez = _rumoX = _rumoY = 0;
            Guardar(tempo, x, y);
        }

        public void Mover(double tempo, float x, float y)
        {
            var antes = Da(_quantas - 1).Tempo;
            Guardar(tempo, x, y);
            Medir();
            Decidir(antes, tempo);
        }

        public Soltura Avaliar()
        {
            var clara = _rapidez >= _numeros.Claro;
            if (!_arremessa) return new Soltura(false, _x, _y, _rapidez, clara);
            // A mão pode ter freado um pouco sem mudar a decisão: sai pelo menos com a velocidade de um arremesso.
            var rapidez = (float)Math.Sqrt(_rumoX * _rumoX + _rumoY * _rumoY);
            var vezes = rapidez > 0 && rapidez < _numeros.Limiar ? _numeros.Limiar / rapidez : 1;
            return new Soltura(true, _rumoX * vezes, _rumoY * vezes, _rapidez, clara);
        }

        private void Guardar(double tempo, float x, float y)
        {
            if (_quantas == _amostras.Length) Esquecer();
            _amostras[(_primeira + _quantas++) % _amostras.Length] = new Amostra { Tempo = tempo, X = x, Y = y };
            // Fica uma mais velha que a janela, para a média cobrir a janela inteira.
            while (_quantas > 2 && tempo - Da(1).Tempo >= _numeros.Janela) Esquecer();
        }

        private void Medir()
        {
            var de = Da(0);
            var ate = Da(_quantas - 1);
            var tempo = Math.Max((float)(ate.Tempo - de.Tempo), _numeros.Minimo);
            _x = (ate.X - de.X) / tempo;
            _y = (ate.Y - de.Y) / tempo;
            _rapidez = (float)Math.Sqrt(_x * _x + _y * _y);
        }

        private void Decidir(double antes, double agora)
        {
            // Sem amostras no meio, a mão ficou assim desde a anterior.
            if (_rapidez < _numeros.Limiar) _corre = double.PositiveInfinity;
            else if (double.IsPositiveInfinity(_corre)) _corre = agora;
            if (_rapidez >= _numeros.Calmo) _calma = double.PositiveInfinity;
            else if (double.IsPositiveInfinity(_calma)) _calma = antes;

            if (!_arremessa)
            {
                var firme = agora - _corre >= _numeros.Confirma && agora - _voltou >= _numeros.Acalma;
                if (!firme && _rapidez < _numeros.Claro) return;
                _arremessa = true;
                _rumoX = _x;
                _rumoY = _y;
            }
            else if (agora - _calma >= _numeros.Acalma)
            {
                _arremessa = false;
                _voltou = agora;
            }
            else if (_rapidez >= _numeros.Calmo)
            {
                // Com a mão freando, a direção fica: é a do puxão, e não a do último tremor.
                var parte = 1 - (float)Math.Exp(-(agora - antes) / _numeros.Firmeza);
                _rumoX += (_x - _rumoX) * parte;
                _rumoY += (_y - _rumoY) * parte;
            }
        }

        private Amostra Da(int qual) => _amostras[(_primeira + qual) % _amostras.Length];

        private void Esquecer()
        {
            _primeira = (_primeira + 1) % _amostras.Length;
            _quantas--;
        }
    }
}
