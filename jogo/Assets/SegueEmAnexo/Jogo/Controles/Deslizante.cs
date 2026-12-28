using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>Um número de zero a dez, arrastando ou com as setas.</summary>
    [UxmlElement]
    public partial class Deslizante : LinhaDeOpcao
    {
        private readonly VisualElement _pista = new VisualElement(), _cheio = new VisualElement(), _botao = new VisualElement();
        private readonly Label _valor = new Label();
        private string _rotulo;

        /// <summary>A cada passo, mesmo no meio do arrasto.</summary>
        public event Action<int> Mudou;
        /// <summary>A pessoa largou o botão ou apertou uma seta: hora da amostra.</summary>
        public event Action Soltou;

        public int Valor { get; private set; }

        [UxmlAttribute]
        public string Rotulo { get => _rotulo; set => LerAtributos(_rotulo = value, null); }

        /// <summary>Onde o mouse arrasta.</summary>
        public VisualElement Pista => _pista;

        public Deslizante()
        {
            AddToClassList("deslizante");
            _pista.AddToClassList("deslizante-pista");
            var trilho = new VisualElement { pickingMode = PickingMode.Ignore };
            trilho.AddToClassList("deslizante-trilho");
            _cheio.AddToClassList("deslizante-cheio");
            _botao.AddToClassList("deslizante-botao");
            _cheio.pickingMode = _botao.pickingMode = PickingMode.Ignore;
            _valor.AddToClassList("deslizante-valor");
            _pista.Add(trilho);
            _pista.Add(_cheio);
            _pista.Add(_botao);
            Lado.Add(_pista);
            Lado.Add(_valor);

            _pista.RegisterCallback<PointerDownEvent>(e =>
            {
                if (e.button != 0) return;
                _pista.CapturePointer(e.pointerId);
                Mudar(NoPonto(e.localPosition.x));
            });
            _pista.RegisterCallback<PointerMoveEvent>(e =>
            {
                if (_pista.HasPointerCapture(e.pointerId)) Mudar(NoPonto(e.localPosition.x));
            });
            _pista.RegisterCallback<PointerUpEvent>(e => _pista.ReleasePointer(e.pointerId));
            _pista.RegisterCallback<PointerCaptureOutEvent>(_ => Soltou?.Invoke());
            MudarComAsSetas(passo =>
            {
                if (Mudar(Valor + passo)) Soltou?.Invoke();
            });
            Definir(0);
        }

        /// <summary>Sem avisar <see cref="Mudou"/>.</summary>
        public void Definir(int valor)
        {
            Valor = Mathf.Clamp(valor, 0, Opcoes.VolumeMaximo);
            var parte = Length.Percent(100f * Valor / Opcoes.VolumeMaximo);
            _cheio.style.width = parte;
            _cheio.style.visibility = Valor == 0 ? Visibility.Hidden : StyleKeyword.Null; // mais estreito que as pontas, deformaria
            _botao.style.left = parte;
            _valor.text = Valor.ToString();
        }

        private bool Mudar(int valor)
        {
            valor = Mathf.Clamp(valor, 0, Opcoes.VolumeMaximo);
            if (valor == Valor) return false;
            Definir(valor);
            Mudou?.Invoke(Valor);
            return true;
        }

        private int NoPonto(float x) => Mathf.RoundToInt(x / Mathf.Max(1f, _pista.resolvedStyle.width) * Opcoes.VolumeMaximo);
    }
}
