using System.Collections.Generic;

namespace SegueEmAnexo
{
    /// <summary>O que muda de uma sexta para a outra. Vem do save; ver <see cref="SextaNoSave"/>.</summary>
    public sealed class ContextoDaSexta
    {
        public ulong Semente { get; set; }
        public Modo Modo { get; set; }
        /// <summary>1 é a primeira do save.</summary>
        public int Numero { get; set; } = 1;
        /// <summary>Os finais já vistos neste modo: refazê-los dá reprise.</summary>
        public HashSet<int> Vistos { get; set; } = new HashSet<int>();
        /// <summary>Os que já têm pista na moldura vazia: a próxima pista prefere os outros.</summary>
        public HashSet<int> ComPista { get; set; } = new HashSet<int>();
        /// <summary>A primeira derrota do save sorteia uma pista. Nas outras, só aparece a que a sexta já deu, pela reprise ou pela ajuda.</summary>
        public bool JaPerdeu { get; set; }
        /// <summary>O e-mail do dia, pronto.</summary>
        public string Texto { get; set; }
        /// <summary>Uma cópia: a sexta a muda, e o save só a aceita de volta no fim.</summary>
        public MemoriaDaAtualizacao Memoria { get; set; } = new MemoriaDaAtualizacao();
        /// <summary>O gesto. Null: o de sempre, <see cref="SegueEmAnexo.Mao"/>.</summary>
        public IMao Mao { get; set; }
    }

    public enum Desfecho { EmAndamento, Final, Empate, Derrota }
}
