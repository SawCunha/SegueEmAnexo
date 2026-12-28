using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>Um pedaço de janelinha que se clica.</summary>
    internal sealed class Zona
    {
        public VisualElement Elemento;
        public Action Clicou;
        /// <summary>É o X: o som é o de voltar.</summary>
        public bool Fecha;
        /// <summary>O mouse chegou.</summary>
        public Action Chegou;
    }

    /// <summary>
    /// Uma janela de brincadeira: não existe para a sexta, não recebe foco e fecha com um clique. Quem lê o ponteiro é <see cref="BotoesNaMesa"/>.
    /// </summary>
    internal abstract class Janelinha
    {
        private const float Entrada = 0.14f, Folga = 8f, SempreNaTela = 160f, TituloNaTela = 60f;

        private readonly List<Zona> _zonas = new List<Zona>();
        private bool _posta;
        private float _idade;
        private Rect _botao, _limites;
        private Vector2? _canto;

        protected Janelinha(VisualElement pai, string classe, TipoDeResposta tipo)
        {
            Tipo = tipo;
            Raiz = Montagem.Novo("janelinha " + classe, pai, true);
            Raiz.name = "janelinha";
            Raiz.Aparecer(false);
        }

        public TipoDeResposta Tipo { get; }
        public VisualElement Raiz { get; }
        /// <summary>Por onde se arrasta. Null no menu, que se fecha sozinho.</summary>
        public VisualElement Titulo { get; private set; }
        public Vector2 Canto { get; private set; }
        /// <summary>O botão que a abriu, no palco.</summary>
        public Rect Botao => _botao;
        public bool Posta => _posta;
        protected Vector2 Tamanho => new Vector2(Raiz.layout.width, Raiz.layout.height);

        /// <summary>Com título e X.</summary>
        protected void Vestir(string titulo, MolduraDaJanelinha moldura, Action fechar)
        {
            var nome = moldura.ToString().ToLowerInvariant();
            Raiz.AddToClassList("janelinha--" + nome);
            Montagem.Novo("moldura moldura--" + nome, Raiz).SendToBack();
            Titulo = Montagem.Escrito("janelinha-titulo", Raiz, titulo);
            Clicavel(Montagem.Novo("janelinha-x", Raiz), fechar).Fecha = true;
        }

        protected Zona Clicavel(VisualElement elemento, Action clicou, Action chegou = null)
        {
            var zona = new Zona { Elemento = elemento, Clicou = clicou, Chegou = chegou };
            _zonas.Add(zona);
            return zona;
        }

        /// <param name="noPainel">O ponto, nas unidades do painel.</param>
        public bool Contem(Vector2 noPainel) => Raiz.worldBound.Contains(noPainel);

        /// <summary>Correndo pela tela: não se clica em nada dela.</summary>
        public virtual bool Correndo => false;

        public Zona ZonaEm(Vector2 noPainel)
        {
            if (Correndo) return null;
            for (var i = _zonas.Count - 1; i >= 0; i--)
                if (_zonas[i].Elemento.worldBound.Contains(noPainel)) return _zonas[i];
            return null;
        }

        /// <param name="canto">Onde abrir, no lugar de outra que fechou. Null: ao lado do botão.</param>
        /// <param name="limites">Onde ela pode ficar: fora da faixa dos ícones, do menu de cima e da barra.</param>
        public void Abrir(Rect botao, Vector2? canto, Rect limites)
        {
            _limites = limites;
            _botao = botao;
            _canto = canto;
        }

        public void Levar(Vector2 canto)
        {
            Por(new Vector2(Mathf.Clamp(canto.x, _limites.xMin, _limites.xMax - SempreNaTela), Mathf.Clamp(canto.y, _limites.yMin, _limites.yMax - TituloNaTela)));
        }

        protected void Por(Vector2 canto)
        {
            Canto = canto;
            Raiz.Mover(canto.x, canto.y);
        }

        /// <summary>Embaixo do botão, ou em cima dele se ele estiver na parte de baixo da tela.</summary>
        protected Vector2 AoLadoDe(Rect botao, bool alinhada)
        {
            var tamanho = Tamanho;
            var x = alinhada ? botao.x - Folga : botao.center.x - tamanho.x / 2f;
            var y = botao.center.y < _limites.center.y ? botao.yMax + Folga : botao.y - tamanho.y - Folga;
            return Caber(new Vector2(x, y));
        }

        private Vector2 Caber(Vector2 canto) =>
            new Vector2(Mathf.Clamp(canto.x, _limites.xMin, _limites.xMax - Tamanho.x), Mathf.Clamp(canto.y, _limites.yMin, _limites.yMax - Tamanho.y));

        /// <param name="outras">As abertas: a nova não cai exatamente em cima do X de nenhuma.</param>
        public void Desenhar(IReadOnlyList<Janelinha> outras, float dt)
        {
            if (!_posta)
            {
                if (!(Tamanho.y > 0f)) return; // o texto ainda não foi medido
                Colocar(outras);
                _posta = true;
            }
            if (_idade < Entrada * 2f)
            {
                _idade += dt;
                var p = Animacao.SaidaSuave(Animacao.Salto(Animacao.Parte(_idade, 0f, Entrada)));
                Raiz.Escalar(0.7f + 0.3f * p, 0.7f + 0.3f * p);
            }
            Passar(dt);
        }

        private void Colocar(IReadOnlyList<Janelinha> outras)
        {
            const float perto = 30f, desvio = 40f;
            var canto = _canto.HasValue ? Caber(_canto.Value) : AoLadoDe(_botao, Titulo == null);
            for (var vez = 0; vez < outras.Count; vez++)
                foreach (var outra in outras)
                    if (outra != this && outra._posta && (outra.Canto - canto).sqrMagnitude < perto * perto) canto = Caber(canto + new Vector2(canto.x > _limites.center.x ? -desvio : desvio, canto.y > _limites.center.y ? -desvio : desvio));
            Por(canto);
        }

        protected virtual void Passar(float dt) { }
    }
}
