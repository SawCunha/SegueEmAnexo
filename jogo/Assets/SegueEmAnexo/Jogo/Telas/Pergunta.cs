using System;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>Uma pergunta séria, com dois botões. A seleção começa no que não perde nada, e Esc faz o mesmo que ele.</summary>
    public sealed class Pergunta : Tela
    {
        private readonly Label _titulo, _texto;
        private readonly Button _seguro, _outro;
        private Action _aoSeguro, _aoOutro;
        private Func<string> _textoVivo;

        public Pergunta(JogoEmCena jogo, VisualElement raiz) : base(jogo, raiz)
        {
            _titulo = raiz.Q<Label>("titulo");
            _texto = raiz.Q<Label>("texto");
            _seguro = raiz.Q<Button>("seguro");
            _outro = raiz.Q<Button>("outro");
            _seguro.clicked += AoCancelar;
            _outro.clicked += () => Responder(_aoOutro);
        }

        public override VisualElement Primeiro => _seguro;

        /// <param name="apaga">O outro botão perde alguma coisa: fica na cor de apagar.</param>
        /// <param name="fundo">Escuro por inteiro, para quando não há nada atrás.</param>
        public void Fazer(string titulo, string texto, string seguro, Action aoSeguro, string outro, Action aoOutro, bool apaga = false, bool fundo = false)
        {
            Jogo.Pilha.Fechar(this);
            _titulo.text = titulo;
            _texto.text = texto;
            _seguro.text = seguro;
            _outro.text = outro;
            _aoSeguro = aoSeguro;
            _aoOutro = aoOutro;
            _textoVivo = null;
            _outro.EnableInClassList("botao--apagar", apaga);
            Raiz.EnableInClassList("sem-fundo", fundo);
            Raiz.Q("janela").EnableInClassList("sem-texto", texto.Length == 0);
            Jogo.Pilha.Abrir(this);
        }

        /// <summary>O texto muda enquanto a pergunta está aberta, como numa contagem. Null fecha, como se fosse Esc.</summary>
        public void Contar(Func<string> texto) => _textoVivo = texto;

        public override void AoCancelar() => Responder(_aoSeguro);

        public override void Atualizar(float passo)
        {
            if (_textoVivo == null) return;
            var texto = _textoVivo();
            if (texto == null) AoCancelar();
            else if (_texto.text != texto) _texto.text = texto;
        }

        private void Responder(Action acao)
        {
            _textoVivo = null;
            Jogo.Pilha.Fechar(this);
            acao?.Invoke();
        }
    }
}
