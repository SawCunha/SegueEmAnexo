using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>
    /// A janela do e-mail: o texto, os buracos e a peça que entrou. O texto só é refeito quando <see cref="Email.Versao"/> muda.
    /// Numa janela pequena, o texto rola sozinho para o cursor ficar à vista.
    /// </summary>
    internal sealed class EmailNaMesa : JanelaNaMesa
    {
        private const float FogoNaPalavra = 5f;

        private sealed class PalavraNaTela
        {
            public VisualElement Raiz;
            public Chama Chama;
            public Label Viva;
            public string Texto;
            public int Letras = -1, Peca = -1;
            public bool Queimada, Cursor;
            public float Resta;
        }

        private readonly PecasDaMesa _pecas;
        private readonly VisualElement _texto;
        private readonly Label _anexo;
        private readonly List<PalavraNaTela> _palavras = new List<PalavraNaTela>();
        private readonly CartaoDaPeca[] _cartoes;
        private readonly bool[] _comCartao;
        private readonly string[] _anexos;
        private readonly string _semAnexo;
        private Email _email;
        private int _versao, _proxima;
        private float _rolagem;

        public EmailNaMesa(PecasDaMesa pecas, VisualElement pai, ModeloDeJanela modelo, CatalogoDeFinais finais, int fase)
            : base(pecas, pai, modelo, "email", Textos.De("mesa.email.titulo"), fase)
        {
            _pecas = pecas;
            // As três primeiras bolinhas são os botões da janela. Estas duas não fazem nada.
            var sobra = Montagem.Novo("bolinhas", Raiz);
            Montagem.Novo("bolinha", sobra);
            Montagem.Novo("bolinha", sobra);
            var para = Montagem.Novo("email-linha", Corpo);
            Montagem.Escrito("email-rotulo", para, Textos.De("mesa.email.para"));
            Montagem.Escrito("campo-email", para, Textos.De("mesa.email.chefe"));
            var assunto = Montagem.Novo("email-linha", Corpo);
            Montagem.Escrito("email-rotulo", assunto, Textos.De("mesa.email.assunto"));
            Montagem.Escrito("email-assunto", assunto, Textos.De("email.assunto"));
            Montagem.Novo("linha-divisoria", Corpo);
            _texto = Montagem.Novo("email-texto", Corpo);
            Montagem.Novo("linha-divisoria", Corpo);
            var pe = Montagem.Novo("email-pe", Corpo);
            _semAnexo = Textos.De("mesa.email.sem-anexo");
            _anexo = Montagem.Escrito("email-anexo", pe, _semAnexo);
            Montagem.Escrito("enviar", pe, Textos.De("mesa.email.enviar"));

            var todos = finais.Todos;
            _cartoes = new CartaoDaPeca[todos.Count];
            _comCartao = new bool[todos.Count];
            _anexos = new string[todos.Count];
            for (var i = 0; i < _cartoes.Length; i++)
            {
                var nome = finais.TextosDe(todos[i].Id).De("peca.nome");
                _cartoes[i] = new CartaoDaPeca(pecas, _texto, todos[i], nome, umaLinha: true);
                _cartoes[i].Raiz.Mostrar(false);
                _anexos[i] = Textos.De("mesa.email.anexo", nome);
            }
        }

        /// <summary>O cartão da peça que está no texto, ou null.</summary>
        public VisualElement CartaoDa(int peca) => _comCartao[peca] ? _cartoes[peca].Raiz : null;

        public void Comecar(Email email)
        {
            _email = email;
            Rolar(0f);
            foreach (var palavra in _palavras) palavra.Raiz.RemoveFromHierarchy();
            _palavras.Clear();
            for (var i = 0; i < email.Quantas; i++) _palavras.Add(NovaPalavra(email[i].Texto, i));
            Refazer();
        }

        private PalavraNaTela NovaPalavra(string texto, int fase)
        {
            var raiz = Montagem.Novo("palavra", _texto);
            // A palavra inteira, invisível, guarda o lugar: o texto não anda enquanto se escreve.
            Montagem.Escrito("palavra-inteira", raiz, texto);
            var palavra = new PalavraNaTela { Raiz = raiz, Texto = texto, Viva = Montagem.Escrito("palavra-viva", raiz), Chama = new Chama(_pecas, TipoDeChama.Palavra, fase) };
            raiz.Add(palavra.Chama);
            return palavra;
        }

        public void Desenhar(Mesa mesa, int quadroDoFogo, bool marcada, float dt)
        {
            Desenhar(quadroDoFogo, marcada, dt);
            if (_email.Versao != _versao) Refazer();
            foreach (var palavra in _palavras)
            {
                if (palavra.Resta > 0f) palavra.Resta -= dt;
                palavra.Chama.Mostrar(palavra.Queimada && palavra.Letras == 0 && (palavra.Resta > 0f || Janela.EmChamas), quadroDoFogo, dt);
            }
            for (var i = 0; i < _cartoes.Length; i++) _cartoes[i].Pintar(mesa.Pecas[i]);
            AcompanharOCursor();
        }

        private void AcompanharOCursor()
        {
            if (_palavras.Count == 0) return;
            var onde = _palavras[_proxima >= 0 ? _proxima : _palavras.Count - 1].Raiz;
            // A palavra que a peça tirou do texto não tem lugar; antes do primeiro layout, nenhuma tem.
            var fim = onde.layout.yMax;
            if (float.IsNaN(fim) || onde.layout.height <= 0f) return;
            Rolar(Mathf.Max(0f, Mathf.Ceil(fim - _texto.layout.height)));
        }

        private void Rolar(float quanto)
        {
            // Sem rolagem, nada é cortado: as chamas sobem acima da primeira linha.
            if (quanto == _rolagem || float.IsNaN(quanto)) return;
            _rolagem = quanto;
            _texto.style.overflow = quanto > 0f ? Overflow.Hidden : Overflow.Visible;
            for (var i = 0; i < _texto.childCount; i++) _texto[i].style.translate = new Translate(0f, -quanto);
        }

        private void Refazer()
        {
            _versao = _email.Versao;
            var proxima = _proxima = _email.Proxima;
            for (var i = 0; i < _palavras.Count; i++) Refazer(_palavras[i], _email[i], i == proxima);
            for (var peca = 0; peca < _cartoes.Length; peca++)
            {
                var primeira = _palavras.FindIndex(p => p.Peca == peca);
                if (_comCartao[peca] == primeira >= 0) continue;
                _comCartao[peca] = primeira >= 0;
                _cartoes[peca].Raiz.Mostrar(primeira >= 0);
                if (primeira >= 0) _cartoes[peca].Raiz.PlaceBehind(_palavras[primeira].Raiz);
            }
            var vencedora = _email.Vencedora();
            _anexo.text = vencedora >= 0 ? _anexos[vencedora] : _semAnexo;
        }

        private static void Refazer(PalavraNaTela tela, in Palavra palavra, bool cursor)
        {
            if (tela.Queimada != palavra.Queimada)
            {
                tela.Queimada = palavra.Queimada;
                if (palavra.Queimada) tela.Resta = FogoNaPalavra;
                var tamanho = tela.Texto.Length;
                tela.Raiz.EnableInClassList("palavra--queimada", palavra.Queimada);
                tela.Raiz.EnableInClassList(tamanho < 7 ? "queimada--curta" : tamanho < 11 ? "queimada--media" : "queimada--longa", palavra.Queimada);
            }
            if (tela.Peca != palavra.Peca)
            {
                tela.Peca = palavra.Peca;
                tela.Raiz.Mostrar(palavra.Peca < 0);
            }
            if (tela.Letras != palavra.Letras)
            {
                tela.Letras = palavra.Letras;
                tela.Viva.text = palavra.Letras == palavra.Texto.Length ? palavra.Texto : palavra.Texto.Substring(0, palavra.Letras);
            }
            if (tela.Cursor == cursor) return;
            tela.Cursor = cursor;
            tela.Viva.EnableInClassList("palavra-viva--cursor", cursor);
        }
    }
}
