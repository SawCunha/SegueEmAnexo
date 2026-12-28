using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>
    /// Uma sexta inteira jogada pelo robô, com retângulos no lugar das janelas: a mesa de verdade é da tela da partida. O que interessa aqui
    /// é como o <see cref="Acompanhamento"/> se liga a uma tela.
    /// </summary>
    internal sealed class MesaDeFaixas : Tela
    {
        public const float Passo = 1f / 60;

        private readonly DadosDaPartida _dados = LeitorDaPartida.Ler();
        private readonly DadosDoChat _falas = LeitorDaPartida.LerChat();
        private readonly TabelaDeTextos _textos = TabelaDeTextos.Ler(Resources.Load<TextAsset>("Dados/textos.pt-BR").text);
        private readonly VisualElement _palco = new VisualElement(), _conversa = new VisualElement();
        private readonly Label _relogio = new Label();
        private int _mostrado = -1;

        public MesaDeFaixas(JogoEmCena jogo, VisualElement raiz) : base(jogo, raiz)
        {
            raiz.focusable = true; // sem nada selecionado, Esc não chegaria aqui
            raiz.Add(_palco);
            _palco.AddToClassList("palco");
            _palco.style.backgroundColor = (Color)new Color32(60, 74, 112, 255);
            foreach (var janela in _dados.Numeros.Janelas)
                if (janela.Aberta && !janela.Fixa) _palco.Add(Janela(janela));
            _palco.Add(_relogio);
            _relogio.style.position = Position.Absolute;
            _relogio.style.left = 40;
            _relogio.style.bottom = 16;
            _relogio.style.color = Color.white;
        }

        public override VisualElement Primeiro => Raiz;
        public override Tema? Musica => Tema.Silencio;

        public SextaNoSave Partida { get; private set; }
        public Sexta Sexta => Partida.Sexta;
        public Acompanhamento Volta { get; private set; }
        public RoboDaSexta Robo { get; private set; }
        public ulong Semente { get; set; } = 1;
        /// <summary>Quantos passos de jogo por quadro. Zero: parada, para a fotografia.</summary>
        public int Pressa { get; set; } = 1;

        private VisualElement Janela(ModeloDeJanela modelo)
        {
            var janela = new VisualElement();
            janela.style.position = Position.Absolute;
            (janela.style.left, janela.style.top, janela.style.width, janela.style.height) = (modelo.X, modelo.Y, modelo.Largura, modelo.Altura);
            janela.style.backgroundColor = Color.white;
            var titulo = new Label(modelo.Id == "chat" ? "Chat da ala" : modelo.Id);
            titulo.style.height = modelo.Titulo;
            titulo.style.paddingLeft = 14;
            titulo.style.backgroundColor = (Color)new Color32(63, 120, 184, 255);
            titulo.style.color = Color.white;
            janela.Add(titulo);
            if (modelo.Id != "chat") return janela;
            _conversa.style.flexGrow = 1;
            janela.Add(_conversa);
            return janela;
        }

        public override void AoAbrir()
        {
            Partida = new SextaNoSave(ServicoDeSaves.Atual, _dados, _textos, Modo.SemRh, Semente);
            Volta = new Acompanhamento(Jogo, Partida, _falas, _conversa);
            Robo = new RoboDaSexta(Sexta);
        }

        public override void AoFechar() => Volta.Fechar();
        public override void AoCancelar() => Jogo.Pausa.Abrir(Volta);
        public override void AoPerderFoco() => Jogo.Pausa.Abrir(Volta);

        public override void Atualizar(float passo)
        {
            for (var i = 0; i < Pressa && !Sexta.Acabou; i++)
            {
                Robo.Quadro(Passo);
                Sexta.Passar(Passo);
                Volta.Atualizar(Partida.Conferir(), Passo);
            }
            if (Sexta.Acabou) Volta.Terminar();
            var minuto = (int)(Sexta.Relogio * 6);
            if (minuto == _mostrado) return;
            _mostrado = minuto;
            _relogio.text = $"{minuto / 6}h{minuto % 6}0   travamento {Sexta.Travamento:0}%";
        }
    }
}
