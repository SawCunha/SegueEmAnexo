using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>O que uma janelinha pede a quem a abriu.</summary>
    internal interface IDonoDasJanelinhas
    {
        string Escrever(string texto);
        void Fechar(Janelinha qual);
        /// <summary>Fecha e faz o que o item manda.</summary>
        void Escolher(Janelinha qual, ItemClicavel item);
        /// <summary>A área de outro botão, no palco.</summary>
        Rect AreaDe(string botao);
        PecasDaMesa Pecas { get; }
        DadosDosBotoes Dados { get; }
    }

    /// <summary>Um menu que abre de verdade. Se a resposta manda, os itens correm para outro título quando o mouse chega.</summary>
    internal sealed class JanelinhaDeMenu : Janelinha
    {
        private const float DuracaoDaFuga = 0.28f;

        private readonly IDonoDasJanelinhas _dono;
        private readonly List<string> _fugas;
        private int _fugiu;
        private float _corrida = DuracaoDaFuga;
        private Vector2 _de, _ate;

        public JanelinhaDeMenu(VisualElement pai, RespostaDoBotao resposta, IDonoDasJanelinhas dono) : base(pai, "janelinha--menu", TipoDeResposta.Menu)
        {
            _dono = dono;
            _fugas = resposta.Foge;
            foreach (var item in resposta.Itens) Clicavel(Montagem.Escrito("janelinha-item", Raiz, dono.Escrever(item.Texto)), () => dono.Escolher(this, item), Fugir);
        }

        public override bool Correndo => _corrida < DuracaoDaFuga;

        private void Fugir()
        {
            if (_fugas == null || _fugiu == _fugas.Count || Correndo) return;
            _de = Canto;
            _ate = AoLadoDe(_dono.AreaDe(_fugas[_fugiu++]), true);
            _corrida = 0f;
        }

        protected override void Passar(float dt)
        {
            if (!Correndo) return;
            _corrida += dt;
            Por(Vector2.Lerp(_de, _ate, Animacao.SaidaSuave(Animacao.Salto(Animacao.Parte(_corrida, 0f, DuracaoDaFuga)))));
        }
    }

    /// <summary>Título, texto, às vezes uma imagem, e até dois botões, que podem fugir.</summary>
    internal sealed class JanelinhaDeTexto : Janelinha
    {
        private readonly VisualElement _pe;

        public JanelinhaDeTexto(VisualElement pai, RespostaDoBotao resposta, IDonoDasJanelinhas dono) : base(pai, "janelinha--texto", TipoDeResposta.Janela)
        {
            Vestir(dono.Escrever(resposta.Titulo), resposta.Moldura, () => dono.Fechar(this));
            var corpo = Montagem.Novo("janelinha-corpo", Raiz);
            if (resposta.Imagem != null) Desenhar(dono.Pecas, resposta.Imagem, Montagem.Novo("janelinha-imagem", corpo));
            Montagem.Escrito("janelinha-texto", corpo, dono.Escrever(resposta.Texto));
            if (resposta.Itens == null) return;
            _pe = Montagem.Novo("janelinha-pe", Raiz);
            foreach (var item in resposta.Itens)
            {
                var botao = Montagem.Escrito("aviso-botao janelinha-botao", _pe, dono.Escrever(item.Texto), item.Foge > 0);
                var fugas = item.Foge;
                Clicavel(botao, () => dono.Escolher(this, item), () =>
                {
                    if (fugas == 0) return;
                    // De um canto a outro do rodapé. Cansa, e aí deixa clicar.
                    botao.Mover(fugas-- % 2 == item.Foge % 2 ? _pe.contentRect.xMin - botao.layout.x : 0f, 0f);
                });
            }
        }

        // A imagem vem do tamanho em que foi desenhada: aqui cabe na caixa, sem deformar.
        private static void Desenhar(PecasDaMesa pecas, string nome, VisualElement caixa)
        {
            const float lado = 114f, comMargem = 150f; // sem a borda
            var medida = pecas.Medida(nome);
            var ponto = Montagem.Novo("ponto", caixa);
            var maior = Mathf.Max(medida.Largura, medida.Altura);
            var escala = maior >= comMargem ? 0.95f : 0.8f * lado / maior; // os ícones trazem uma margem vazia em volta
            ponto.Mover(lado / 2f + (medida.Pivo[0] - medida.Largura / 2f) * escala, lado / 2f + (medida.Pivo[1] - medida.Altura / 2f) * escala);
            ponto.Escalar(escala, escala);
            pecas.Imagem(nome, ponto);
        }
    }

    /// <summary>Campos que só trocam de opção, e um envio que sempre volta com outra resposta. Nada se escreve nele.</summary>
    internal sealed class JanelinhaDeFormulario : Janelinha
    {
        public JanelinhaDeFormulario(VisualElement pai, RespostaDoBotao resposta, IDonoDasJanelinhas dono) : base(pai, "janelinha--formulario", TipoDeResposta.Formulario)
        {
            Vestir(dono.Escrever(resposta.Titulo), resposta.Moldura, () => dono.Fechar(this));
            foreach (var campo in resposta.Campos)
            {
                var linha = Montagem.Novo("janelinha-linha", Raiz);
                Montagem.Escrito("janelinha-rotulo", linha, dono.Escrever(campo.Rotulo));
                var valor = Montagem.Escrito("campo-email janelinha-campo", linha, dono.Escrever(campo.Opcoes[0]));
                var opcao = 0;
                Clicavel(valor, () => valor.text = dono.Escrever(campo.Opcoes[opcao = (opcao + 1) % campo.Opcoes.Count]));
            }
            var recado = Montagem.Escrito("janelinha-recado", Raiz, dono.Escrever(resposta.Texto));
            var enviar = Montagem.Escrito("aviso-botao janelinha-botao", Montagem.Novo("janelinha-pe", Raiz), dono.Escrever(resposta.Enviar));
            var vez = 0;
            Clicavel(enviar, () =>
            {
                if (vez == resposta.Recusas.Count) dono.Fechar(this);
                else recado.text = dono.Escrever(resposta.Recusas[vez++]);
            });
        }
    }

    /// <summary>Uma barra de andamento que não vai a lugar nenhum. Não abre nada quando acaba: ela para onde quiser.</summary>
    internal sealed class JanelinhaDeBarra : Janelinha
    {
        private const float Corrida = 0.55f;

        private readonly List<TrechoDaBarra> _trechos;
        private readonly string[] _textos;
        private readonly VisualElement _cheio;
        private readonly Label _texto;
        private readonly float _dura;
        private int _trecho;
        private float _idade, _de;

        public JanelinhaDeBarra(VisualElement pai, RespostaDoBotao resposta, IDonoDasJanelinhas dono) : base(pai, "janelinha--barra", TipoDeResposta.Barra)
        {
            Vestir(dono.Escrever(resposta.Titulo), resposta.Moldura, () => dono.Fechar(this));
            _trechos = resposta.Trechos;
            _dura = dono.Dados.Trecho;
            _textos = _trechos.ConvertAll(t => dono.Escrever(t.Texto)).ToArray();
            _texto = Montagem.Escrito("janelinha-recado", Raiz, _textos[0]);
            _cheio = Montagem.Novo("janelinha-cheio", Montagem.Novo("puxao-dentro", Montagem.Novo("janelinha-trilho", Raiz)), true);
            Encher(0f);
        }

        protected override void Passar(float dt)
        {
            if (_trecho == _trechos.Count) return;
            _idade += dt;
            Encher(Mathf.Lerp(_de, _trechos[_trecho].Ate, Animacao.VaiEVem(Animacao.Salto(Animacao.Parte(_idade, 0f, Corrida)))));
            if (_idade < _dura) return;
            _idade = 0f;
            _de = _trechos[_trecho].Ate;
            if (++_trecho < _trechos.Count) _texto.text = _textos[_trecho];
        }

        private void Encher(float ate) => _cheio.style.translate = new Translate(Length.Percent(ate - 100f), 0f);
    }
}
