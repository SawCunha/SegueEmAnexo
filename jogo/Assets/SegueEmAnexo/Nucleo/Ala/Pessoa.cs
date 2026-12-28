using System;
using System.Runtime.Serialization;

namespace SegueEmAnexo
{
    /// <summary>Quem pode aparecer na câmera da ala. A ordem é a da lista de presença, não a do desenho.</summary>
    public enum Pessoa
    {
        [EnumMember(Value = "seu-tiao")] SeuTiao,
        [EnumMember(Value = "toezim")] Toezim,
        [EnumMember(Value = "minino")] Minino,
        [EnumMember(Value = "cidinha")] Cidinha,
        [EnumMember(Value = "mimosa")] Mimosa,
        [EnumMember(Value = "seu-geraldao")] SeuGeraldao,
        [EnumMember(Value = "cadeira-7")] Cadeira7
    }

    /// <summary>Cada um está em um lugar só: é a mesma pessoa que muda, nunca uma cópia.</summary>
    public enum LugarDaPessoa { Fora, NaCamera, NaMesa }

    /// <summary>Um ponto, na tela de 1920x1080 ou na cena de 1220x540. Quem recebe diz qual.</summary>
    public readonly struct PontoDaAla
    {
        public readonly float X, Y;

        public PontoDaAla(float x, float y)
        {
            X = x;
            Y = y;
        }

        public static PontoDaAla operator -(PontoDaAla a, PontoDaAla b) => new PontoDaAla(a.X - b.X, a.Y - b.Y);

        /// <summary>A direção, com tamanho 1. Zero continua zero.</summary>
        public PontoDaAla Direcao()
        {
            var tamanho = (float)Math.Sqrt(X * X + Y * Y);
            return tamanho < 0.001f ? default : new PontoDaAla(X / tamanho, Y / tamanho);
        }
    }

    /// <summary>
    /// Sorteio do que é só enfeite: quem dá o gole, quando pisca. Nunca muda uma regra, por isso é separado do sorteio da sexta.
    /// </summary>
    public sealed class SorteioDoEnfeite
    {
        private uint _estado;

        public SorteioDoEnfeite(uint semente) => _estado = semente == 0 ? 1u : semente;

        /// <summary>De 0 até 1, sem chegar a 1.</summary>
        public float Proximo()
        {
            _estado ^= _estado << 13;
            _estado ^= _estado >> 17;
            _estado ^= _estado << 5;
            return (_estado >> 8) / 16777216f;
        }

        public float Entre(float de, float ate) => de + (ate - de) * Proximo();
        public int Ate(int quantos) => (int)(Proximo() * quantos);
    }
}
