using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>Uma camada da pilha. A raiz dela já existe no UXML, escondida.</summary>
    public abstract class Tela
    {
        protected Tela(JogoEmCena jogo, VisualElement raiz)
        {
            Jogo = jogo;
            Raiz = raiz;
        }

        protected JogoEmCena Jogo { get; }
        public VisualElement Raiz { get; }

        /// <summary>Quem recebe a seleção ao abrir. Pode ser null numa tela sem botões.</summary>
        public abstract VisualElement Primeiro { get; }

        /// <summary>A música desta tela. Null: continua a da tela de baixo.</summary>
        public virtual Tema? Musica => null;

        /// <summary>Só chega à tela de cima.</summary>
        public virtual void AoAbrir() { }
        /// <summary>Saiu da pilha, por qualquer caminho.</summary>
        public virtual void AoFechar() { }
        /// <summary>A de cima fechou, e esta voltou a receber comandos.</summary>
        public virtual void AoVoltar() { }
        /// <summary>Uma vez por quadro enquanto está na pilha.</summary>
        public virtual void Atualizar(float passo) { }
        /// <summary>Qualquer tecla, menos Esc, ao ser apertada. Só chega à tela de cima, e nunca diz qual foi.</summary>
        public virtual void AoTeclar() { }
        /// <summary>A janela do jogo perdeu o foco, e a opção manda pausar. Só chega à tela de cima.</summary>
        public virtual void AoPerderFoco() { }
        /// <summary>Esc.</summary>
        public virtual void AoCancelar() => Jogo.Pilha.Fechar(this);
    }

    /// <summary>Uma janela, com Voltar embaixo à esquerda e o X da moldura fazendo o mesmo que Esc.</summary>
    public abstract class Janela : Tela
    {
        protected Janela(JogoEmCena jogo, VisualElement raiz) : base(jogo, raiz)
        {
            Voltar = raiz.Q<Button>("voltar");
            Voltar.clicked += AoCancelar;
            raiz.Q<Button>("fechar").clicked += AoCancelar;
        }

        protected Button Voltar { get; }
        public override VisualElement Primeiro => Voltar;
    }
}
