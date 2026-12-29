using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>O cartão de uma peça: desenho, nome, clipe quando está presa e o escuro de quem está queimando.</summary>
    internal sealed class CartaoDaPeca
    {
        private const int CabeNumaLinha = 20;
        private static readonly IReadOnlyDictionary<string, string> Desenhos = new Dictionary<string, string>
        {
            ["zip-do-churrasco"] = "item_zip", ["ultima-pagina"] = "item_pagina",
            ["audio-de-tres-horas"] = "item_audio", ["pop-up-do-estreito"] = "item_popup", ["cracha-do-geraldo-folhagem"] = "item_cracha"
        };

        private readonly VisualElement _clipe, _queimado;
        private bool _presa;
        private int _chamuscada;

        public CartaoDaPeca(PecasDaMesa pecas, VisualElement pai, DadosDoFinal final, string nome, bool umaLinha)
        {
            Raiz = Montagem.Novo(umaLinha ? "peca-cartao peca-cartao--no-email" : "peca-cartao", pai);
            var ponto = Montagem.Novo("ponto peca-ponto", Montagem.Novo("peca-desenho", Raiz));
            pecas.Imagem(Desenhos[final.Peca.Id] + "_normal", ponto);
            Montagem.Escrito("peca-nome", Raiz, umaLinha ? nome : EmDuasLinhas(nome));
            _queimado = Montagem.Novo("peca-queimado", Raiz);
            _queimado.style.opacity = 0f;
            _clipe = Montagem.Novo("ponto peca-clipe", Raiz);
            _clipe = pecas.Imagem("clipe_normal", _clipe);
            _clipe.Aparecer(false);
        }

        public VisualElement Raiz { get; }

        public void Pintar(Peca peca)
        {
            if (peca.Presa != _presa) _clipe.Aparecer(_presa = peca.Presa);
            var chamuscada = Mathf.CeilToInt(peca.Chamuscada * 20f);
            if (chamuscada != _chamuscada) _queimado.style.opacity = (_chamuscada = chamuscada) * 0.04f;
        }

        // Nome de arquivo não tem espaço, e a linha não quebra sozinha: corta no "_" mais perto do meio.
        private static string EmDuasLinhas(string nome)
        {
            if (nome.Length <= CabeNumaLinha) return nome;
            var meio = nome.Length / 2;
            var corte = -1;
            for (var i = 0; i < nome.Length; i++)
                if (nome[i] == '_' && (corte < 0 || Math.Abs(i - meio) < Math.Abs(corte - meio))) corte = i;
            return corte < 0 ? nome : nome.Substring(0, corte + 1) + "\n" + nome.Substring(corte + 1);
        }
    }

    /// <summary>A peça fora do e-mail: saindo da janela, solta, na mão ou se desfazendo na reprise.</summary>
    internal sealed class PecaNaMesa
    {
        private const float DuracaoDaReprise = 2.4f, ComecaASumir = 1.5f, SegundosDoSalto = 0.35f;

        private readonly CartaoDaPeca _cartao;
        private readonly VisualElement _raiz, _carimbo, _foco;
        private readonly float _largura, _altura, _direita;
        private readonly LugarDaMesa _lugar; // de onde sai, quando não é uma janela
        private Mesa _mesa;
        private Peca _peca;
        private bool _aparece = true, _carimbada = true, _marcada;
        private float _reprise = DuracaoDaReprise, _salto = SegundosDoSalto;

        public PecaNaMesa(PecasDaMesa pecas, VisualElement pai, DadosDoFinal final, string nome, Numeros numeros)
        {
            _largura = numeros.Mesa.PecaLargura;
            _altura = numeros.Mesa.PecaAltura;
            _direita = numeros.Mesa.Largura - _largura;
            _lugar = numeros.Lugares.Find(l => l.Id == final.Peca.SaiDe);
            _raiz = Montagem.Novo("peca-solta", pai, true);
            _raiz.name = final.Peca.Id;
            _raiz.style.width = _largura;
            _raiz.style.height = _altura;
            _cartao = new CartaoDaPeca(pecas, _raiz, final, nome, umaLinha: false);
            _carimbo = Montagem.Escrito("peca-carimbo", _raiz, Textos.De("mesa.reprise"));
            _foco = Montagem.Novo("alvo-foco", _raiz);
            _foco.Aparecer(false);
        }

        public void Ligar(Mesa mesa, Peca peca)
        {
            _mesa = mesa;
            _peca = peca;
            _reprise = DuracaoDaReprise;
            _salto = SegundosDoSalto;
        }

        public void Saiu() => _salto = 0f;

        /// <summary>O final já foi visto: a peça sai carimbada e se desfaz.</summary>
        public void Repetir() => _reprise = 0f;

        public void Desenhar(float dt)
        {
            var reprise = _reprise < DuracaoDaReprise;
            var aparece = reprise || _peca.Estado == EstadoDaPeca.Solta || _peca.Estado == EstadoDaPeca.Saindo && _peca.Andamento > 0f;
            if (reprise != _carimbada) _carimbo.Aparecer(_carimbada = reprise);
            if (!aparece)
            {
                if (_aparece) _raiz.Aparecer(_aparece = false);
                return;
            }
            _aparece = true;
            var marcada = _peca.Destino && _mesa.IconeNaMao != null;
            if (marcada != _marcada) _foco.Aparecer(_marcada = marcada);
            if (reprise) Desfazer(dt);
            else if (_peca.Estado == EstadoDaPeca.Saindo) Sair(_peca.Andamento);
            else
            {
                _cartao.Pintar(_peca);
                _salto += dt;
                var p = Animacao.Salto(Animacao.Parte(_salto, 0f, SegundosDoSalto));
                Por(_peca.X, _peca.Y, _peca.NaMao ? 1f : 0.6f + 0.4f * p + 0.15f * Mathf.Sin(p * Mathf.PI), 1f);
            }
        }

        private Area DeOndeSai => _lugar != null ? _lugar.Area : _mesa.Janela(_peca.Final.Peca.SaiDe).Area;

        // O papel sai aos poucos por cima da impressora.
        private void Sair(float andamento)
        {
            var janela = DeOndeSai;
            Por(Mathf.Min(janela.CentroX - _largura / 2f, _direita), janela.Y - 20f - 60f * andamento, 0.2f + 0.4f * andamento, 1f);
        }

        private void Desfazer(float dt)
        {
            _reprise += dt;
            var janela = DeOndeSai;
            var sobe = Animacao.Salto(Animacao.SaidaSuave(Animacao.Parte(_reprise, 0f, 0.4f)));
            Por(Mathf.Min(janela.CentroX - _largura / 2f, _direita), janela.Y - _altura - 60f * sobe, 0.5f + 0.5f * sobe, 1f - Animacao.Parte(_reprise, ComecaASumir, DuracaoDaReprise - ComecaASumir));
        }

        private void Por(float x, float y, float tamanho, float opacidade)
        {
            _raiz.Mover(x, y);
            _raiz.Escalar(tamanho, tamanho);
            _raiz.style.opacity = opacidade;
        }
    }
}
