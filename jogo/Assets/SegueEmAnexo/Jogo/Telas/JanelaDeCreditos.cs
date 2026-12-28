using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>Os de verdade. Não rolam sozinhos: a roda, a barra ou as setas para cima e para baixo rolam.</summary>
    public sealed class JanelaDeCreditos : Janela
    {
        private const float Passo = 120f;

        private readonly ScrollView _rolo;

        public JanelaDeCreditos(JogoEmCena jogo, VisualElement raiz) : base(jogo, raiz)
        {
            _rolo = raiz.Q<ScrollView>("rolo");
            _rolo.verticalScroller.slider.focusable = false;
            _rolo.focusable = false;
            raiz.Q<Button>("rever").clicked += jogo.ReverAbertura;
            raiz.RegisterCallback<NavigationMoveEvent>(e =>
            {
                var sentido = e.direction == NavigationMoveEvent.Direction.Up ? -1f : e.direction == NavigationMoveEvent.Direction.Down ? 1f : 0f;
                if (sentido == 0f) return;
                _rolo.scrollOffset += new Vector2(0f, sentido * Passo);
                e.StopPropagation();
                raiz.focusController.IgnoreEvent(e);
            }, TrickleDown.TrickleDown);
        }

        public override void AoAbrir() => _rolo.scrollOffset = Vector2.zero;
    }
}
