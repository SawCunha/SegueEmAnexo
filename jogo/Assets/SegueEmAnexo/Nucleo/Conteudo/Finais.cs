using System;
using System.Runtime.Serialization;

namespace SegueEmAnexo
{
    public enum Modo { SemRh, ComRh }

    /// <summary>Onde a moldura de um final fica no álbum.</summary>
    public enum Album
    {
        [EnumMember(Value = "semRh")] SemRh,
        [EnumMember(Value = "comRh")] ComRh,
        [EnumMember(Value = "extras")] Extras
    }

    /// <summary>Os números dos finais, iguais aos do roteiro.</summary>
    public static class Finais
    {
        public const int PorModo = 10;
        public const int PrimeiroExtra = 21, UltimoExtra = 25;
        /// <summary>As molduras que a pessoa sabe que existem antes de a pasta "NÃO É NADA" aparecer.</summary>
        public const int MoldurasDosModos = PorModo * 2;
        public const int Molduras = MoldurasDosModos + UltimoExtra - PrimeiroExtra + 1;

        public static bool Existe(int final) => final >= 1 && final <= PorModo || EhExtra(final);
        public static bool EhExtra(int final) => final >= PrimeiroExtra && final <= UltimoExtra;

        /// <summary>Os extras têm uma moldura só, seja qual for o modo.</summary>
        public static Album AlbumDe(int final, Modo modo)
        {
            if (!Existe(final)) throw new ArgumentOutOfRangeException(nameof(final), final, "Final que não existe.");
            return EhExtra(final) ? Album.Extras : modo == Modo.SemRh ? Album.SemRh : Album.ComRh;
        }
    }
}
