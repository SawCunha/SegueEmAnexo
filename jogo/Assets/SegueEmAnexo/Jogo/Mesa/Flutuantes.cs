using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    internal enum Tom { Neutro, Bom, Forte }

    /// <summary>As palavras que sobem de onde algo aconteceu: "PÁ!", "Resolvido!", "errou!". São poucas, criadas na carga e reusadas.</summary>
    internal sealed class Flutuantes
    {
        private const float Dura = 1.1f, Sobe = 70f;

        private sealed class Um
        {
            public VisualElement Raiz;
            public Label Texto;
            public Vector2 Onde;
            public float Idade = Dura;
        }

        private readonly Um[] _todos = new Um[8];
        private int _vez;

        public Flutuantes(VisualElement pai)
        {
            for (var i = 0; i < _todos.Length; i++)
            {
                _todos[i] = new Um { Raiz = Montagem.Novo("flutuante", pai, true) };
                _todos[i].Texto = Montagem.Escrito("flutuante-texto", _todos[i].Raiz);
                _todos[i].Raiz.Aparecer(false);
            }
        }

        public void Soltar(string texto, float x, float y, Tom tom)
        {
            var um = _todos[_vez = (_vez + 1) % _todos.Length];
            um.Onde = new Vector2(Mathf.Clamp(x, 200f, 1720f), Mathf.Clamp(y - 50f, 110f, 960f));
            um.Idade = 0f;
            um.Texto.text = texto;
            um.Raiz.EnableInClassList("flutuante--bom", tom == Tom.Bom);
            um.Raiz.EnableInClassList("flutuante--forte", tom == Tom.Forte);
        }

        public void Limpar()
        {
            foreach (var um in _todos)
            {
                um.Idade = Dura;
                um.Raiz.Aparecer(false);
            }
        }

        public void Desenhar(float dt)
        {
            foreach (var um in _todos)
            {
                if (um.Idade >= Dura) continue;
                um.Idade += dt;
                if (um.Idade >= Dura)
                {
                    um.Raiz.Aparecer(false);
                    continue;
                }
                var p = um.Idade / Dura;
                var tamanho = Opcoes.MenosMovimento ? 1f : 1f + 0.35f * Mathf.Max(0f, 1f - um.Idade / 0.16f);
                um.Raiz.Mover(um.Onde.x, um.Onde.y - (Opcoes.MenosMovimento ? 0f : Sobe * Animacao.SaidaSuave(p)));
                um.Raiz.Escalar(tamanho, tamanho);
                um.Raiz.style.opacity = Mathf.Clamp01((1f - p) * 3f);
            }
        }
    }
}
