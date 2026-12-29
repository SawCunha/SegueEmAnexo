using System;

namespace SegueEmAnexo
{
    public enum EstadoDoIcone { EmCasa, NaMao, Voando, Ricochete, Voltando }

    /// <summary>Um ícone da área de trabalho. A posição é a do centro.</summary>
    public sealed class Icone
    {
        internal Icone(ModeloDeIcone modelo)
        {
            Modelo = modelo;
            X = XAntes = modelo.Casa[0];
            Y = YAntes = modelo.Casa[1];
        }

        public ModeloDeIcone Modelo { get; }
        public string Id => Modelo.Id;
        public EstadoDoIcone Estado { get; internal set; }
        public float X { get; internal set; }
        public float Y { get; internal set; }
        /// <summary>Onde estava um passo atrás, para a tela desenhar o voo entre os dois.</summary>
        public float XAntes { get; internal set; }
        public float YAntes { get; internal set; }
        public float VelocidadeX { get; internal set; }
        public float VelocidadeY { get; internal set; }
        /// <summary>Já bateu na borda neste voo.</summary>
        public bool Quicou { get; internal set; }

        internal float Tempo, DeX, DeY;

        internal void Por(float x, float y)
        {
            X = x;
            Y = y;
        }
    }

    /// <summary>Uma janela. A mesma posição vale para o desenho e para a colisão.</summary>
    public sealed class JanelaDaMesa
    {
        internal JanelaDaMesa(ModeloDeJanela modelo, int copia)
        {
            Modelo = modelo;
            Copia = copia;
            X = modelo.X;
            Y = modelo.Y;
            Aberta = modelo.Aberta;
        }

        public ModeloDeJanela Modelo { get; }
        public string Id => Modelo.Id;
        /// <summary>De 0 em diante, nas que existem em várias.</summary>
        public int Copia { get; }
        public bool Aberta { get; internal set; }
        public bool EmChamas { get; internal set; }
        /// <summary>Com o ícone na mão: soltar aqui resolve um caos aberto.</summary>
        public bool Destino { get; internal set; }
        /// <summary>Onde foi deixada, sem a dança.</summary>
        public float X { get; internal set; }
        public float Y { get; internal set; }
        public float BalancoX { get; internal set; }
        public float BalancoY { get; internal set; }
        /// <summary>De 0 a 1: quanto já entrou na dança. Na mão, ela para de dançar.</summary>
        internal float Embalo;

        /// <summary>Quanto os caos já a empurraram. Volta a zero quando eles acabam.</summary>
        public float EmpurraoX { get; internal set; }
        public float EmpurraoY { get; internal set; }
        /// <summary>O vento do ventilador.</summary>
        internal float SoproX;

        /// <summary>Onde está e que tamanho tem agora.</summary>
        public Area Area => new Area(X + BalancoX + SoproX + EmpurraoX - _esquerda, Y + BalancoY + EmpurraoY - _cima, Modelo.Largura + _esquerda + _direita, Modelo.Altura + _cima + _baixo);
        /// <summary>Onde estaria sem empurrão e sem crescer.</summary>
        internal Area NoLugar => new Area(X + BalancoX + SoproX, Y + BalancoY, Modelo.Largura, Modelo.Altura);

        private float _esquerda, _cima, _direita, _baixo;

        /// <summary>Estica cada lado na direção deste retângulo. Quanto: 0 é o tamanho de sempre, 1 é o retângulo inteiro.</summary>
        internal void Crescer(in Area ate, float quanto)
        {
            float x = X + EmpurraoX, y = Y + EmpurraoY;
            _esquerda = Math.Max(0, x - ate.X) * quanto;
            _cima = Math.Max(0, y - ate.Y) * quanto;
            _direita = Math.Max(0, ate.X + ate.Largura - x - Modelo.Largura) * quanto;
            _baixo = Math.Max(0, ate.Y + ate.Altura - y - Modelo.Altura) * quanto;
        }

        internal int Camada => Modelo.AoFundo ? 0 : Modelo.Copias > 1 ? 2 : 1;
        internal bool NoTitulo(float x, float y) => new Area(Area.X, Area.Y, Area.Largura, Modelo.Titulo).Contem(x, y);

        internal bool NoBotao(float x, float y)
        {
            var b = Modelo.Botao;
            return b != null && new Area(Area.X + b[0], Area.Y + b[1], b[2], b[3]).Contem(x, y);
        }
    }

    public enum EstadoDaPeca { Nenhuma, Saindo, Solta, NoEmail }

    /// <summary>A peça de um final. Existe desde o começo da sexta, mas só aparece com a combinação.</summary>
    public sealed class Peca
    {
        internal Peca(DadosDoFinal final, int indice)
        {
            Final = final;
            Indice = indice;
        }

        public DadosDoFinal Final { get; }
        /// <summary>O número dela no e-mail; ver <see cref="Email"/>.</summary>
        public int Indice { get; }
        public string Id => Final.Peca.Id;
        public EstadoDaPeca Estado { get; internal set; }
        /// <summary>Presa com o clipe: o chefe não a leva mais.</summary>
        public bool Presa { get; internal set; }
        public bool NaMao { get; internal set; }
        /// <summary>Com o ícone na mão: soltar nela resolve um caos aberto. No e-mail, quem vale é a janela.</summary>
        public bool Destino { get; internal set; }
        /// <summary>Embaixo de uma pilha: não dá para pegar.</summary>
        public bool Enterrada { get; internal set; }
        /// <summary>O canto de cima, enquanto está solta.</summary>
        public float X { get; internal set; }
        public float Y { get; internal set; }
        /// <summary>De 0 a 1: quanto já saiu da janela.</summary>
        public float Andamento => Final.Peca.Demora <= 0 ? 1 : Math.Min(1, SaindoHa / Final.Peca.Demora);
        /// <summary>De 0 a 1: quanto já queimou, solta em cima do fogo.</summary>
        public float Chamuscada => Final.Peca.QueimaEm <= 0 ? 0 : Math.Min(1, NoFogoHa / Final.Peca.QueimaEm);

        internal float SaindoHa, NoFogoHa;
    }
}
