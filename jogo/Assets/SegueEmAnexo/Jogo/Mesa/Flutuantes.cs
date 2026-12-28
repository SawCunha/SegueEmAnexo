using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    internal enum Tom { Neutro, Bom, Forte }

    /// <summary>As palavras que sobem de onde algo aconteceu: "PÁ!", "Resolvido!", "errou!". São poucas, criadas na carga e reusadas.</summary>
    internal sealed class Flutuantes
    {
        private const float Dura = 1.6f, Sobe = 40f, DaMao = 130f, Entre = 72f;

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
            // Acima do que aconteceu, para não tapar a mão. Sem espaço em cima, embaixo.
            var onde = new Vector2(Mathf.Clamp(x, 200f, 1720f), y - DaMao < 100f ? y + DaMao + Sobe : y - DaMao);
            // Uma palavra que ainda está na tela não é coberta pela nova.
            foreach (var outro in _todos)
                if (outro != um && outro.Idade < Dura && Mathf.Abs(outro.Onde.x - onde.x) < 300f && Mathf.Abs(outro.Onde.y - onde.y) < Entre) onde.y = outro.Onde.y + (outro.Onde.y > 200f ? -Entre : Entre);
            um.Onde = new Vector2(onde.x, Mathf.Clamp(onde.y, 100f, 960f));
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
