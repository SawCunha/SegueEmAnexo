using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SegueEmAnexo
{
    /// <summary>O que a tela azul acompanha.</summary>
    public interface ICarregamento
    {
        /// <summary>De 0 a 1. Chega a 1 só quando a partida pode abrir.</summary>
        float Andamento { get; }
        bool Falhou { get; }
    }

    /// <summary>
    /// Primeiro lê de Resources, sem travar a tela, as imagens e os sons da partida; depois lê os dados e monta a mesa, um pedaço por quadro.
    /// Quem cria chama <see cref="Rodar"/> como corrotina.
    /// </summary>
    public sealed class CarregamentoDaPartida : ICarregamento
    {
        private const float ParteDasImagens = 0.7f;

        private readonly List<ResourceRequest> _pedidos = new List<ResourceRequest>();
        private readonly List<Action> _partes;
        private int _feitas;

        public CarregamentoDaPartida(IEnumerable<string> caminhos, IEnumerable<Action> partes)
        {
            _partes = new List<Action>(partes);
            foreach (var caminho in caminhos) _pedidos.Add(Resources.LoadAsync<UnityEngine.Object>(caminho));
        }

        /// <summary>Tudo que a partida abre de Resources.</summary>
        public static IEnumerable<string> Caminhos()
        {
            foreach (var caminho in PecasDaMesa.Caminhos()) yield return caminho;
            foreach (var caminho in PecasDasInterrupcoes.Caminhos()) yield return caminho;
            foreach (var caminho in PecasDaAla.Ler(Textos.LerArquivo("Ala/pecas")).Caminhos()) yield return caminho;
        }

        public bool Falhou { get; private set; }

        public float Andamento
        {
            get
            {
                if (_feitas == _partes.Count) return 1f;
                var soma = 0f;
                foreach (var pedido in _pedidos) soma += pedido.progress;
                return Mathf.Min(0.99f, (_pedidos.Count == 0 ? 1f : soma / _pedidos.Count) * ParteDasImagens + (1f - ParteDasImagens) * _feitas / _partes.Count);
            }
        }

        public IEnumerator Rodar()
        {
            foreach (var pedido in _pedidos)
            {
                while (!pedido.isDone) yield return null;
                if (pedido.asset == null) Falhou = true;
            }
            foreach (var parte in _partes)
            {
                yield return null;
                if (Falhou) yield break;
                try
                {
                    parte();
                }
                catch (Exception erro)
                {
                    Debug.LogException(erro);
                    Falhou = true;
                    yield break;
                }
                _feitas++;
            }
        }
    }
}
