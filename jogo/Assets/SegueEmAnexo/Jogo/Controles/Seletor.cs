using System;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>Escolhe um valor de uma lista, com as setas do teclado ou clicando nas da tela.</summary>
    [UxmlElement]
    public partial class Seletor : LinhaDeOpcao
    {
        private readonly Label _valor = new Label();
        private readonly VisualElement _foco = new VisualElement { pickingMode = PickingMode.Ignore };
        private string _rotulo, _explica;
        private string[] _valores = Array.Empty<string>();

        public event Action<int> Mudou;

        public int Indice { get; private set; }
        public string Valor => _valor.text;

        [UxmlAttribute]
        public string Rotulo { get => _rotulo; set => LerAtributos(_rotulo = value, _explica); }

        [UxmlAttribute]
        public string Explica { get => _explica; set => LerAtributos(_rotulo, _explica = value); }

        public Seletor()
        {
            AddToClassList("seletor");
            _valor.AddToClassList("seletor-valor");
            _foco.AddToClassList("foco");
            _valor.Add(_foco);
            Lado.Add(CriarSeta("seta-esquerda", -1));
            Lado.Add(_valor);
            Lado.Add(CriarSeta("seta-direita", 1));
            MudarComAsSetas(Avancar);
            RegisterCallback<NavigationSubmitEvent>(_ => Avancar(1));
            _valor.RegisterCallback<ClickEvent>(_ => Avancar(1));
        }

        /// <summary>Troca a lista e o valor sem avisar <see cref="Mudou"/>.</summary>
        public void Definir(string[] valores, int indice)
        {
            _valores = valores;
            Indice = indice;
            _valor.text = valores[indice];
        }

        private VisualElement CriarSeta(string classe, int passo)
        {
            var seta = new VisualElement();
            seta.AddToClassList("seta");
            seta.AddToClassList(classe);
            seta.RegisterCallback<ClickEvent>(_ => Avancar(passo));
            return seta;
        }

        private void Avancar(int passo)
        {
            if (_valores.Length < 2) return;
            Indice = (Indice + passo + _valores.Length) % _valores.Length;
            _valor.text = _valores[Indice];
            Mudou?.Invoke(Indice);
        }
    }
}
