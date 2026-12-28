namespace SegueEmAnexo
{
    /// <summary>Como uma pessoa está agora. A tela só lê.</summary>
    public sealed class PessoaNaAla
    {
        internal PessoaNaAla(Pessoa quem, FichaDaPessoa ficha)
        {
            Quem = quem;
            Ficha = ficha;
        }

        public Pessoa Quem { get; }
        public FichaDaPessoa Ficha { get; }
        public LugarDaPessoa Lugar { get; internal set; }
        /// <summary>O nome da pose em camera.json. Null fora da câmera.</summary>
        public string Pose { get; internal set; }
        /// <summary>A prioridade do que está fazendo. Zero é o parado.</summary>
        public int Prioridade { get; internal set; }
        /// <summary>Há quanto tempo está nesta pose, em segundos.</summary>
        public float TempoNaPose { get; internal set; }
        /// <summary>Para onde os olhos apontam: cada eixo de -1 a 1.</summary>
        public PontoDaAla Olhar { get; internal set; }
        /// <summary>Sem respirar nem balançar.</summary>
        public bool Imovel { get; internal set; }
        /// <summary>Saindo pela borda, ou voltando.</summary>
        public bool Andando { get; internal set; }
        /// <summary>A distância do lugar de costume, em unidades da cena.</summary>
        public PontoDaAla Desvio { get; internal set; }
        /// <summary>Quantos passos deu para trás no final 24.</summary>
        public int PassosAtras { get; internal set; }

        // A reação curta por cima da base, no máximo uma. Começa no futuro para quem é lento.
        internal ReacaoDaAla Reacao;
        internal bool Puxa;
        internal double Inicio;
        internal PontoDaAla Onde;
        internal string UltimoGesto = Ala.Parado;

        // De 0, no lugar, a 1, do lado de fora da borda.
        internal float Caminho;
        internal float Saida;
    }
}
