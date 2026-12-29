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
            X = XAntes = CasaX = modelo.Casa[0];
            Y = YAntes = CasaY = modelo.Casa[1];
        }

        public ModeloDeIcone Modelo { get; }
        public string Id => Modelo.Id;
        public EstadoDoIcone Estado { get; internal set; }
        public float X { get; internal set; }
        public float Y { get; internal set; }
        /// <summary>O lugar dele na grade do papel de parede. Muda quando é solto ali.</summary>
        public float CasaX { get; internal set; }
        public float CasaY { get; internal set; }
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
            Minimizada = modelo.Minimizada;
            Largura = modelo.Largura;
            Altura = modelo.Altura;
        }

        public ModeloDeJanela Modelo { get; }
        public string Id => Modelo.Id;
        /// <summary>De 0 em diante, nas que existem em várias.</summary>
        public int Copia { get; }
        /// <summary>Existe agora. Fechada ou de um caos que não abriu, é falso.</summary>
        public bool Aberta { get; internal set; }
        /// <summary>Guardada na barra de baixo.</summary>
        public bool Minimizada { get; internal set; }
        /// <summary>Aparece, e por isso é alvo, queima e recebe clique.</summary>
        public bool NaTela => Aberta && !Minimizada;
        public bool Maximizada { get; internal set; }
        /// <summary>O tamanho que a pessoa escolheu. Um caos pode somar a ele: ver <see cref="Area"/>.</summary>
        public float Largura { get; internal set; }
        public float Altura { get; internal set; }
        /// <summary>O lugar na vez em que a pessoa a escolheu pela última vez, ou zero: nunca escolheu, ou ela saiu da tela. Ver <see cref="Mesa.Ativa"/>.</summary>
        internal long Foco;
        /// <summary>Para onde volta quem está maximizada.</summary>
        internal Area Antes;
        internal double GuardadaHa;
        /// <summary>Segundos guardada até voltar, por causa de um caos aberto nela. Zero: fica.</summary>
        internal double VoltaSozinha;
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
        public Area Area => new Area(X + BalancoX + SoproX + EmpurraoX - _esquerda, Y + BalancoY + EmpurraoY - _cima, Largura + _esquerda + _direita, Altura + _cima + _baixo);
        /// <summary>Onde estaria sem empurrão e sem crescer.</summary>
        internal Area NoLugar => new Area(X + BalancoX + SoproX, Y + BalancoY, Largura, Altura);

        internal void Por(in Area onde)
        {
            X = onde.X;
            Y = onde.Y;
            Largura = onde.Largura;
            Altura = onde.Altura;
        }

        private float _esquerda, _cima, _direita, _baixo;

        /// <summary>Estica cada lado na direção deste retângulo. Quanto: 0 é o tamanho de sempre, 1 é o retângulo inteiro.</summary>
        internal void Crescer(in Area ate, float quanto)
        {
            float x = X + EmpurraoX, y = Y + EmpurraoY;
            _esquerda = Math.Max(0, x - ate.X) * quanto;
            _cima = Math.Max(0, y - ate.Y) * quanto;
            _direita = Math.Max(0, ate.X + ate.Largura - x - Largura) * quanto;
            _baixo = Math.Max(0, ate.Y + ate.Altura - y - Altura) * quanto;
        }

        /// <summary>Quem veio para a frente por último tem o maior número. As janelas que só a tela conhece usam a mesma contagem: ver <see cref="Mesa.NovaFrente"/>.</summary>
        public long Frente { get; internal set; }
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
        /// <summary>De 0 a 1: quanto falta para ir sozinha ao e-mail, parada e fora da mão.</summary>
        public float Anexando { get; internal set; }

        internal float SaindoHa, NoFogoHa;
        /// <summary>A ordem em que saiu hoje: a que saiu por último tem o maior número.</summary>
        internal int Saida;
    }
}
