using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>O selo de um caos que não tem onde pô-lo: o fogo, o cursor do chefe e a valsa. O lugar dele vem do núcleo, que o aceita como alvo.</summary>
    internal sealed class SeloSolto
    {
        private readonly VisualElement _raiz;
        private Caos _caos;
        private bool _aparece;
        private Vector4 _onde;

        public SeloSolto(PecasDaMesa pecas, VisualElement pai, DadosDoCaos dados)
        {
            Id = dados.Id;
            _raiz = Montagem.Novo("selo-solto", pai, true);
            _raiz.name = "selo-" + dados.Id;
            Montagem.Selo(pecas, _raiz, dados);
            _raiz.Mostrar(false);
        }

        public string Id { get; }

        public void Ligar(Caos caos) => _caos = caos;

        public void Desenhar(Sexta sexta)
        {
            var area = sexta.PlacaDe(_caos);
            var aparece = area.Largura > 0f;
            if (aparece != _aparece) _raiz.Mostrar(_aparece = aparece);
            if (aparece) Montagem.Encaixar(_raiz, area, ref _onde);
        }
    }
}
