using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>PROVISÓRIO: ocupa o lugar da partida até ela existir. "Outra sexta" passa pela tela azul rápida.</summary>
    public sealed class TelaProvisoria : Tela
    {
        private readonly Button _menu;
        private readonly VisualElement _figura;

        public TelaProvisoria(JogoEmCena jogo, VisualElement raiz) : base(jogo, raiz)
        {
            _menu = raiz.Q<Button>("menu");
            _figura = raiz.Q("figura");
            _menu.clicked += AoCancelar;
            raiz.Q<Button>("outra").clicked += () => jogo.Jogar(true);
        }

        public override VisualElement Primeiro => _menu;

        public override void AoAbrir() => _figura.style.backgroundImage = Resources.Load<Texture2D>("Partida/cadeira-7");
        public override void AoFechar() => _figura.style.backgroundImage = StyleKeyword.None;
    }
}
