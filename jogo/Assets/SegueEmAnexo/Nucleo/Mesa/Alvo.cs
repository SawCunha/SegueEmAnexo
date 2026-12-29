namespace SegueEmAnexo
{
    /// <summary>Um retângulo da tela de 1920x1080.</summary>
    public readonly struct Area
    {
        public readonly float X, Y, Largura, Altura;

        public Area(float x, float y, float largura, float altura)
        {
            X = x;
            Y = y;
            Largura = largura;
            Altura = altura;
        }

        public float CentroX => X + Largura / 2;
        public float CentroY => Y + Altura / 2;
        public bool Contem(float x, float y) => x >= X && x < X + Largura && y >= Y && y < Y + Altura;

        public bool Toca(in Area outra) => X < outra.X + outra.Largura && outra.X < X + Largura && Y < outra.Y + outra.Altura && outra.Y < Y + Altura;

        /// <summary>Um quadrado com este centro encosta aqui?</summary>
        public bool Encosta(float x, float y, float raio) => x + raio > X && x - raio < X + Largura && y + raio > Y && y - raio < Y + Altura;
    }

    /// <summary>Onde um ícone caiu: uma janela, um lugar fixo ou uma peça. A peça dentro do e-mail traz a janela junto.</summary>
    public readonly struct Alvo
    {
        // Os alvos que as regras conhecem pelo nome. Os outros só existem nos dados.
        public const string Email = "email", Camera = "camera";
        public const string QualquerJanela = "qualquer-janela", JanelaEmChamas = "janela-em-chamas", DaPeca = "peca";

        public readonly JanelaDaMesa Janela;
        public readonly LugarDaMesa Lugar;
        public readonly Peca Peca;
        /// <summary>O caos em cuja placa ou selo o ícone foi solto, ou null. Com dois abertos no mesmo alvo, é este que se resolve.</summary>
        public readonly Caos Caos;

        public Alvo(JanelaDaMesa janela, Peca peca = null, Caos caos = null)
        {
            Janela = janela;
            Lugar = null;
            Peca = peca;
            Caos = caos;
        }

        public Alvo(LugarDaMesa lugar)
        {
            Janela = null;
            Lugar = lugar;
            Peca = null;
            Caos = null;
        }

        public bool Existe => Janela != null || Lugar != null || Peca != null;
        public string Id => Peca != null ? Peca.Id : Janela != null ? Janela.Id : Lugar?.Id;

        /// <summary>Este alvo é o que os dados chamam de <paramref name="em"/>?</summary>
        public bool Eh(string em) => em switch
        {
            DaPeca => Peca != null,
            JanelaEmChamas => Peca == null && Janela != null && Janela.EmChamas,
            QualquerJanela => Peca == null && Janela != null,
            _ => Peca == null && Id == em
        };
    }
}
