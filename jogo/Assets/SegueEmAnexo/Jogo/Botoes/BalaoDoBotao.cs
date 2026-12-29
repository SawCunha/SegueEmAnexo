using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>A fala de um botão, ao lado dele. É um só, não recebe clique e some sozinho.</summary>
    internal sealed class BalaoDoBotao
    {
        private const float Entrada = 0.15f, Folga = 10f, Borda = 8f;

        private readonly Label _raiz;
        private readonly float _dura;
        private Rect _botao;
        private float _idade;
        private bool _aberto;

        public BalaoDoBotao(VisualElement pai, float dura)
        {
            _dura = dura;
            _raiz = Montagem.Escrito("balao fala-do-botao", pai, "", true);
            _raiz.name = "fala-do-botao";
            _raiz.Aparecer(false);
        }

        /// <param name="botao">A área dele, no palco.</param>
        public void Dizer(string texto, Rect botao)
        {
            _raiz.text = texto;
            _botao = botao;
            _idade = 0f;
            _aberto = true;
            _raiz.Aparecer(false); // aparece no quadro seguinte, já com o tamanho do texto
        }

        public void Limpar()
        {
            _aberto = false;
            _raiz.Aparecer(false);
        }

        public void Desenhar(float dt)
        {
            if (!_aberto) return;
            var primeiro = _idade == 0f;
            _idade += dt;
            if (_idade > _dura) Limpar();
            if (primeiro || !_aberto || _idade > Entrada * 2f) return;
            var (largura, altura) = (_raiz.layout.width, _raiz.layout.height);
            var tela = _raiz.parent.layout;
            var y = _botao.center.y < tela.height / 2f ? _botao.yMax + Folga : _botao.y - altura - Folga;
            _raiz.Mover(Mathf.Clamp(_botao.center.x - largura / 2f, Borda, tela.width - largura - Borda), Mathf.Clamp(y, Borda, tela.height - altura - Borda));
            var tamanho = Animacao.SaidaSuave(Animacao.Salto(Animacao.Parte(_idade, 0f, Entrada)));
            _raiz.Escalar(tamanho, tamanho);
        }
    }
}
