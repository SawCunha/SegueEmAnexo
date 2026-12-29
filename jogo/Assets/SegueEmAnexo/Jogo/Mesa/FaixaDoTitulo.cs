using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>
    /// A faixa atrás do título, que diz qual janela está ativa: viva na ativa, apagada nas outras. Só troca de cor, sem animação.
    /// As cores de cada moldura estão em Partida.uss, em ".faixa".
    /// </summary>
    internal sealed class FaixaDoTitulo
    {
        private readonly VisualElement _faixa;
        private bool _apagada;

        /// <param name="moldura">O nome da moldura: cada uma tem a sua cor de apagada.</param>
        /// <param name="altura">A do título.</param>
        public FaixaDoTitulo(VisualElement janela, string moldura, float altura)
        {
            _faixa = Montagem.Novo("faixa faixa--" + moldura, janela);
            _faixa.style.height = altura - 4f; // por dentro do contorno
        }

        public void Acender(bool ativa, VisualElement titulo)
        {
            if (ativa == !_apagada) return;
            _apagada = !ativa;
            _faixa.EnableInClassList("faixa--apagada", _apagada);
            titulo.EnableInClassList("titulo--apagado", _apagada);
            titulo.parent.EnableInClassList("janela--apagada", _apagada); // os sinais dos botões dela mudam de cor junto
        }
    }
}
