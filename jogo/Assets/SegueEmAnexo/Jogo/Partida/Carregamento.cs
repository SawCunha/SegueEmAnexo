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

    /// <summary>Lê de Resources, sem travar a tela, o que a partida usa.</summary>
    public sealed class CarregamentoDaPartida : ICarregamento
    {
        // PROVISÓRIO: a partida acrescenta aqui os finais, os personagens e os sons dela.
        public static readonly string[] Caminhos = { "Partida/cadeira-7" };

        private readonly List<ResourceRequest> _pedidos = new List<ResourceRequest>();

        public CarregamentoDaPartida(params string[] caminhos)
        {
            foreach (var caminho in caminhos) _pedidos.Add(Resources.LoadAsync<Object>(caminho));
        }

        public float Andamento
        {
            get
            {
                var soma = 0f;
                var prontos = 0;
                foreach (var pedido in _pedidos)
                {
                    soma += pedido.progress;
                    if (pedido.isDone) prontos++;
                }
                return prontos == _pedidos.Count ? 1f : Mathf.Min(0.99f, soma / _pedidos.Count);
            }
        }

        public bool Falhou => _pedidos.Exists(p => p.isDone && p.asset == null);
    }
}
