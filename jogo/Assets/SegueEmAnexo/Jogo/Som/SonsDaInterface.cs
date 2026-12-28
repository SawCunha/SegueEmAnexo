using System;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>Passar, clicar e voltar, iguais em todas as telas: ouve a raiz, e nenhuma tela precisa se lembrar disto.</summary>
    public sealed class SonsDaInterface
    {
        private static readonly string[] QueVoltam = { "voltar", "fechar", "seguro", "continuar" };
        private readonly Action<string> _tocar;
        private Button _embaixo;
        private bool _navegou;

        public SonsDaInterface(VisualElement raiz, Action<string> tocar)
        {
            _tocar = tocar;
            raiz.RegisterCallback<PointerOverEvent>(e =>
            {
                var botao = Botao(e.target);
                if (botao != null && botao != _embaixo && botao.enabledInHierarchy) _tocar("ui_passar");
                _embaixo = botao;
            }, TrickleDown.TrickleDown);
            // A seleção também muda sozinha, ao abrir uma tela: só a que a pessoa moveu faz som.
            raiz.RegisterCallback<NavigationMoveEvent>(_ => _navegou = true, TrickleDown.TrickleDown);
            raiz.RegisterCallback<FocusInEvent>(_ =>
            {
                if (_navegou) _tocar("ui_passar");
                _navegou = false;
            }, TrickleDown.TrickleDown);
            raiz.RegisterCallback<ClickEvent>(e => Confirmar(Botao(e.target)), TrickleDown.TrickleDown);
            raiz.RegisterCallback<NavigationSubmitEvent>(e => Confirmar(Botao(e.target)), TrickleDown.TrickleDown);
        }

        public void Voltar() => _tocar("ui_voltar");
        // Os botões da mesa não são Button: quem os clica avisa aqui.
        public void Clicar() => _tocar("ui_clicar");
        public void Passar() => _tocar("ui_passar");

        private void Confirmar(Button botao)
        {
            if (botao == null || !botao.enabledInHierarchy) return;
            if (Array.IndexOf(QueVoltam, botao.name) >= 0) Voltar();
            else Clicar();
        }

        private static Button Botao(IEventHandler alvo) => alvo as Button ?? (alvo as VisualElement)?.GetFirstAncestorOfType<Button>();
    }
}
