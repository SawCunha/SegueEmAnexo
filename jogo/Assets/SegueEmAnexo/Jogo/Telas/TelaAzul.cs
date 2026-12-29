using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>O carregamento da partida, com cara de erro do sistema. Ver a seção 3.1 de docs/design/screens.md.</summary>
    public sealed class TelaAzul : Tela
    {
        private const float Transicao = 0.25f;
        private const int Codigos = 5;

        private readonly Label _carinha, _frase, _porcento, _miudo, _codigo, _pular;
        private readonly VisualElement _quadrado;
        private readonly Button _voltar;

        private ContaDaTelaAzul _conta;
        private ICarregamento _carregamento;
        private Action _aoAbrirPartida, _aoFalhar;
        private bool _rapida, _saindo;
        private float _entrou, _saiu, _transicao;
        private int _mostrado, _pontos;

        public TelaAzul(JogoEmCena jogo, VisualElement raiz) : base(jogo, raiz)
        {
            _carinha = raiz.Q<Label>("carinha");
            _frase = raiz.Q<Label>("frase");
            _porcento = raiz.Q<Label>("porcento");
            _quadrado = raiz.Q("quadrado");
            _miudo = raiz.Q<Label>("miudo");
            _codigo = raiz.Q<Label>("codigo");
            _pular = raiz.Q<Label>("pular");
            _voltar = raiz.Q<Button>("voltar");
            _voltar.clicked += () => jogo.Pilha.VoltarPara(jogo.Menu);
            raiz.focusable = true; // sem nada selecionado, as teclas não chegariam aqui
            raiz.RegisterCallback<PointerDownEvent>(e =>
            {
                if (e.target != _voltar) Pular();
            });
        }

        // Sem botões até os 20 s: a tela de verdade também não tem.
        public override VisualElement Primeiro => Raiz;
        public override Tema? Musica => Tema.Silencio;

        public ContaDaTelaAzul Conta => _conta;

        /// <param name="aoAbrirPartida">A tela começou a sair: a partida já pode aparecer por baixo, sem receber comandos.</param>
        public void Comecar(bool rapida, bool primeiraVez, ICarregamento carregamento, Action aoAbrirPartida, Action aoFalhar)
        {
            _rapida = rapida;
            _carregamento = carregamento;
            _aoAbrirPartida = aoAbrirPartida;
            _aoFalhar = aoFalhar;
            // Na rápida, a transição não dobra: ela já é quase todo o tempo da tela.
            _transicao = Opcoes.MenosClarao && !rapida ? Transicao * 2f : Transicao;
            _conta = new ContaDaTelaAzul(rapida ? ContaDaTelaAzul.Rapida : primeiraVez ? ContaDaTelaAzul.PrimeiraVez : ContaDaTelaAzul.OutrasVezes, _transicao);
            _entrou = _saiu = 0f;
            _saindo = false;
            _mostrado = _pontos = -1;

            _frase.text = Textos.De(rapida ? "azul.rapida" : primeiraVez ? "azul.primeira" : "azul.outras");
            _miudo.text = Textos.De("azul.miudo");
            _codigo.text = Textos.De("azul.codigo", Textos.De("azul.codigo." + UnityEngine.Random.Range(0, Codigos)));
            _carinha.text = Textos.De("azul.carinha");
            _miudo.style.display = _quadrado.style.display = rapida ? DisplayStyle.None : DisplayStyle.Flex;
            _pular.style.visibility = Visibility.Hidden;
            _voltar.style.display = DisplayStyle.None;
            Raiz.style.opacity = 0f;
            Jogo.Pilha.Abrir(this);
            Jogo.Som.Ventilador(true);
        }

        public override void AoFechar()
        {
            _conta = null;
            _carregamento = null;
            Jogo.Som.Ventilador(false);
        }

        public override void AoCancelar() => Pular();

        public override void AoTeclar()
        {
            if (Raiz.focusController.focusedElement != _voltar) Pular();
        }

        /// <summary>Só depois de carregar. Quem pulou não chega à partida: esta tela continua por cima até sumir.</summary>
        public void Pular()
        {
            if (_conta != null && !_saindo && _entrou >= _transicao) _conta.Pular();
        }

        public override void Atualizar(float passo)
        {
            if (_conta == null) return;
            if (_saindo)
            {
                _saiu += passo;
                Raiz.style.opacity = 1f - Mathf.Clamp01(_saiu / _transicao);
                if (_saiu >= _transicao) Jogo.Pilha.Fechar(this);
                return;
            }
            _entrou += passo;
            Raiz.style.opacity = Mathf.Clamp01(_entrou / _transicao);
            if (_carregamento.Falhou)
            {
                var aoFalhar = _aoFalhar;
                Jogo.Pilha.Fechar(this); // erro de verdade não usa a tela da piada
                aoFalhar();
                return;
            }
            _conta.Passar(passo, Time.unscaledDeltaTime, _carregamento.Andamento);
            Mostrar();
            if (!_conta.Terminou) return;
            _saindo = true;
            Jogo.Som.Ventilador(false);
            _aoAbrirPartida();
        }

        private void Mostrar()
        {
            if (_conta.Porcento != _mostrado)
            {
                _mostrado = _conta.Porcento;
                _porcento.text = Textos.De("azul.porcento", _mostrado);
                if (_mostrado == 100)
                {
                    _carinha.text = Textos.De("azul.carinha.feliz");
                    Jogo.Som.Plim();
                }
            }
            _pular.style.visibility = _conta.PodePular && !_rapida ? Visibility.Visible : Visibility.Hidden;
            if (_conta.Demora == DemoraDaTelaAzul.Nenhuma) return;
            _miudo.style.display = DisplayStyle.Flex;
            var pontos = (int)(Time.unscaledTime * 2f) % 4;
            if (pontos != _pontos) _miudo.text = Textos.De("azul.demora") + new string('.', _pontos = pontos);
            if (_conta.Demora != DemoraDaTelaAzul.OfereceVoltar || _voltar.style.display == DisplayStyle.Flex) return;
            _voltar.style.display = DisplayStyle.Flex;
            _voltar.Focus();
        }
    }
}
