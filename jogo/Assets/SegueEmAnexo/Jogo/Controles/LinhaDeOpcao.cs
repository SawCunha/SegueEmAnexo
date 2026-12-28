using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>Uma linha das Opções: nome à esquerda, com uma explicação embaixo, e o controle à direita. A seleção fica na linha inteira.</summary>
    public abstract class LinhaDeOpcao : VisualElement
    {
        private readonly Label _rotulo = new Label(), _explicacao = new Label();
        protected readonly VisualElement Lado = new VisualElement();

        protected LinhaDeOpcao()
        {
            focusable = true;
            AddToClassList("linha");
            var nomes = new VisualElement();
            nomes.AddToClassList("linha-nomes");
            _rotulo.AddToClassList("linha-rotulo");
            _explicacao.AddToClassList("linha-explicacao");
            _explicacao.style.display = DisplayStyle.None;
            nomes.Add(_rotulo);
            nomes.Add(_explicacao);
            Lado.AddToClassList("linha-lado");
            Add(nomes);
            Add(Lado);
        }

        protected void LerAtributos(string rotulo, string explicacao)
        {
            _rotulo.text = rotulo;
            _explicacao.text = explicacao;
            _explicacao.style.display = string.IsNullOrEmpty(explicacao) ? DisplayStyle.None : DisplayStyle.Flex;
        }

        /// <summary>Esquerda e direita mudam o valor; a seleção fica nesta linha.</summary>
        protected void MudarComAsSetas(System.Action<int> mudar) => RegisterCallback<NavigationMoveEvent>(e =>
        {
            var passo = e.direction == NavigationMoveEvent.Direction.Left ? -1 : e.direction == NavigationMoveEvent.Direction.Right ? 1 : 0;
            if (passo == 0) return;
            mudar(passo);
            e.StopPropagation();
            focusController.IgnoreEvent(e);
        });
    }
}
