using Arremesso.Regras;
using UnityEngine;
using UnityEngine.UIElements;

namespace Arremesso.Tela
{
    /// <summary>Uma janela da área de trabalho. A mesma posição vale para o desenho e para a colisão.</summary>
    sealed class Janela
    {
        const float SegundosDoTremor = 0.4f;
        const float ForcaDoTremor = 22f;
        const float SegundosDoBrilho = 0.35f;

        public readonly Alvo Alvo;
        public readonly string Nome;
        public readonly VisualElement Elemento = new(), Titulo = new(), Corpo = new();
        readonly Chamas _chamas = new();
        readonly Vector2 _tamanho;
        public Vector2 Pos, Balanco;
        float _tremor, _brilho;

        public Janela(Alvo alvo, string nome, Rect lugar)
        {
            (Alvo, Nome, Pos, _tamanho) = (alvo, nome, lugar.position, lugar.size);
            Elemento.AddToClassList("janela");
            Elemento.style.width = _tamanho.x;
            Elemento.style.height = _tamanho.y;
            Titulo.AddToClassList("titulo");
            Titulo.Add(new Label(nome) { pickingMode = PickingMode.Ignore });
            Corpo.AddToClassList("corpo");
            Elemento.Add(Titulo);
            Elemento.Add(Corpo);
            Elemento.Add(_chamas);
        }

        public Rect Area => new(Pos + Balanco, _tamanho);

        public void Reagir(bool bom)
        {
            Elemento.EnableInClassList("resolveu", bom);
            Elemento.EnableInClassList("bateu", !bom);
            _brilho = SegundosDoBrilho;
            if (!bom) _tremor = SegundosDoTremor;
        }

        public void Atualizar(float dt, bool emChamas)
        {
            _tremor = Mathf.Max(0f, _tremor - dt);
            if (_brilho > 0f && (_brilho -= dt) <= 0f)
            {
                Elemento.RemoveFromClassList("bateu");
                Elemento.RemoveFromClassList("resolveu");
            }
            float agora = Time.unscaledTime;
            var tremor = new Vector2(Mathf.Sin(agora * 90f), Mathf.Cos(agora * 71f)) * (ForcaDoTremor * _tremor / SegundosDoTremor);
            var p = Pos + Balanco + tremor;
            Elemento.style.translate = new Translate(p.x, p.y);
            _chamas.Arder(emChamas, agora);
        }
    }
}
