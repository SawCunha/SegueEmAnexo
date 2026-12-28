using System;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>Ligado ou desligado, dito também em palavra.</summary>
    [UxmlElement]
    public partial class Chave : LinhaDeOpcao
    {
        private readonly Label _estado = new Label();
        private string _rotulo, _explica;

        public event Action<bool> Mudou;

        public bool Ligada { get; private set; }

        [UxmlAttribute]
        public string Rotulo { get => _rotulo; set => LerAtributos(_rotulo = value, _explica); }

        [UxmlAttribute]
        public string Explica { get => _explica; set => LerAtributos(_rotulo, _explica = value); }

        public Chave()
        {
            AddToClassList("chave");
            var desenho = new VisualElement();
            desenho.AddToClassList("chave-desenho");
            _estado.AddToClassList("chave-estado");
            Lado.Add(desenho);
            Lado.Add(_estado);
            RegisterCallback<NavigationSubmitEvent>(_ => Trocar());
            Lado.RegisterCallback<ClickEvent>(_ => Trocar());
            MudarComAsSetas(passo =>
            {
                if (passo > 0 != Ligada) Trocar();
            });
        }

        public void Definir(bool ligada)
        {
            Ligada = ligada;
            EnableInClassList("chave--ligada", ligada);
            _estado.text = Textos.De(ligada ? "opcoes.ligado" : "opcoes.desligado");
        }

        private void Trocar()
        {
            Definir(!Ligada);
            Mudou?.Invoke(Ligada);
        }
    }
}
