using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    internal enum TipoDeRecado { Sistema, Caos, Conquista }

    /// <summary>Os recados do sistema e as conquistas, um por vez, embaixo do e-mail. Não recebem clique: o que passa por cima vale para a mesa.</summary>
    internal sealed class Recados
    {
        private const float Dura = 5f, ComFila = 3.5f, Entrada = 0.2f, Atras = 0.3f;
        private const int Maximo = 3;

        private readonly struct Recado
        {
            public readonly string Titulo, Texto;
            public readonly TipoDeRecado Tipo;

            public Recado(string titulo, string texto, TipoDeRecado tipo)
            {
                Titulo = titulo;
                Texto = texto;
                Tipo = tipo;
            }
        }

        private readonly List<Recado> _fila = new List<Recado>(Maximo + 1);
        private readonly VisualElement _raiz, _triangulo;
        private readonly VisualElement[] _molduras;
        private readonly Label _titulo, _texto;
        private bool _aberto, _atras;
        private float _idade;

        public Recados(VisualElement pai)
        {
            _raiz = Montagem.Novo("recado", pai, true);
            _raiz.name = "recado";
            _molduras = new[] { Montagem.Novo("moldura moldura--serio", _raiz), Montagem.Novo("moldura moldura--caos", _raiz), Montagem.Novo("moldura moldura--conquista", _raiz) };
            _triangulo = Montagem.Novo("triangulo", _raiz);
            _titulo = Montagem.Escrito("recado-titulo", _raiz);
            _texto = Montagem.Escrito("recado-texto", _raiz);
            _raiz.Aparecer(false);
        }

        public void Dar(string titulo, string texto, TipoDeRecado tipo)
        {
            // Um recado atrasado não ajuda ninguém. Conquista nunca é descartada.
            if (_fila.Count >= Maximo)
            {
                var sai = _fila.FindIndex(r => r.Tipo != TipoDeRecado.Conquista);
                if (sai >= 0) _fila.RemoveAt(sai);
            }
            _fila.Add(new Recado(titulo, texto, tipo));
        }

        public void Limpar()
        {
            _fila.Clear();
            _raiz.Aparecer(_aberto = false);
        }

        /// <param name="mao">Onde está a mão que arrasta algo, no painel; ou null.</param>
        public void Desenhar(Vector2? mao, float dt)
        {
            // O que se arrasta por aqui precisa continuar à vista.
            var atras = _aberto && mao != null && _raiz.worldBound.Contains(mao.Value);
            if (atras != _atras) _raiz.style.opacity = (_atras = atras) ? Atras : 1f;
            if (_aberto)
            {
                _idade += dt;
                if (_idade > (_fila.Count > 0 ? ComFila : Dura)) _raiz.Aparecer(_aberto = false);
            }
            if (!_aberto)
            {
                if (_fila.Count == 0) return;
                Abrir(_fila[0]);
                _fila.RemoveAt(0);
            }
            if (_idade < Entrada + 0.1f) _raiz.Escalar(1f, 0.6f + 0.4f * Animacao.SaidaSuave(Animacao.Salto(Animacao.Parte(_idade, 0f, Entrada))));
        }

        private void Abrir(in Recado recado)
        {
            _aberto = true;
            _idade = 0f;
            _titulo.text = recado.Titulo;
            _texto.text = recado.Texto;
            for (var i = 0; i < _molduras.Length; i++) _molduras[i].Aparecer(i == (int)recado.Tipo);
            _triangulo.Aparecer(recado.Tipo == TipoDeRecado.Caos);
            _raiz.EnableInClassList("recado--conquista", recado.Tipo == TipoDeRecado.Conquista);
            _raiz.EnableInClassList("recado--caos", recado.Tipo == TipoDeRecado.Caos);
        }
    }
}
