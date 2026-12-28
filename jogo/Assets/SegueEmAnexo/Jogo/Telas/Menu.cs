using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>A área de trabalho às 8h59. Começa igual ao último quadro do vídeo do logo.</summary>
    public sealed class Menu : Tela
    {
        private const float Entrada = 0.35f;

        private readonly VisualElement _botoes, _barra;
        private readonly Button _jogar, _achados;
        private readonly Label _conquistas, _save;
        private float _relogio;

        public Menu(JogoEmCena jogo, VisualElement raiz) : base(jogo, raiz)
        {
            _botoes = raiz.Q("botoes");
            _barra = raiz.Q("barra-itens");
            _botoes.usageHints = UsageHints.DynamicTransform;
            _jogar = raiz.Q<Button>("jogar");
            _achados = raiz.Q<Button>("achados");
            _conquistas = raiz.Q<Label>("conquistas-contagem");
            _save = raiz.Q<Label>("save-atual");
            _jogar.clicked += () => jogo.Jogar(false);
            _achados.clicked += AbrirAchados;
            raiz.Q<Button>("conquistas").clicked += () => jogo.Pilha.Abrir(jogo.JanelaDeConquistas);
            raiz.Q<Button>("opcoes").clicked += () => jogo.Pilha.Abrir(jogo.JanelaDeOpcoes);
            raiz.Q<Button>("sair").clicked += jogo.Sair;
            raiz.Q<Button>("trocar-save").clicked += () => jogo.Pilha.Abrir(jogo.JanelaDeSaves);
            raiz.Q<Button>("creditos").clicked += () => jogo.Pilha.Abrir(jogo.JanelaDeCreditos);
        }

        public override VisualElement Primeiro => _jogar;
        public override Tema? Musica => Tema.Menu;

        public override void AoAbrir()
        {
            _relogio = 0f;
            Mostrar();
            Atualizar(0f);
        }

        public override void AoVoltar() => Mostrar();

        /// <summary>Num menu, Esc não fecha o jogo: seria fácil sair sem querer.</summary>
        public override void AoCancelar() { }

        public override void Atualizar(float passo)
        {
            // Escondidos durante a abertura: o último quadro do vídeo não tem botões.
            var parado = Jogo.Pilha.Tem(Jogo.TelaDaAbertura);
            _relogio = parado ? 0f : _relogio + passo;
            var p = Animacao.Salto(Animacao.Parte(_relogio, 0f, Entrada));
            _botoes.style.opacity = _barra.style.opacity = p;
            _botoes.Mover(0f, 40f * (1f - Animacao.SaidaSuave(p)));
        }

        /// <summary>Conta de novo o que vem do save.</summary>
        public void Mostrar()
        {
            var save = ServicoDeSaves.Atual;
            _save.text = Textos.De(save == null ? "menu.save.ruim" : "menu.save", Opcoes.UltimoSave);
            _conquistas.text = save == null ? "" : Textos.De("menu.contagem", save.ConquistasGanhas, save.ConquistasTotal);
            // A gaveta só existe depois do primeiro achado: antes disso, nada diz que há o que achar.
            _achados.style.display = save != null && save.Achados.Count > 0 ? DisplayStyle.Flex : DisplayStyle.None;
        }

        // Ponto de entrada da gaveta de docs/design/easter-eggs.md. A tela dela vem com os easter eggs.
        private void AbrirAchados() { }
    }
}
