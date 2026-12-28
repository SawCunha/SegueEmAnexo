using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace SegueEmAnexo.Demonstracao
{
    /// <summary>
    /// Mostra a atualização do sistema sem a partida. As seis versões e a rara vêm em fila; F1 a F7 escolhem, F8 liga a versão curta e Esc pausa.
    /// "-sozinha": um robô puxa a barra e digita a senha. "-roteiro PASTA": o robô também confere, salva capturas e fecha.
    /// </summary>
    [RequireComponent(typeof(PanelRenderer))]
    public sealed class Demonstracao : MonoBehaviour
    {
        internal static readonly (SistemaDoPc sistema, FormaDaAtualizacao forma, bool rara)[] Versoes =
        {
            (SistemaDoPc.Uaindows, FormaDaAtualizacao.Espera, false), (SistemaDoPc.Queijintosh, FormaDaAtualizacao.Espera, false), (SistemaDoPc.Trenux, FormaDaAtualizacao.Espera, false),
            (SistemaDoPc.Uaindows, FormaDaAtualizacao.Senha, false), (SistemaDoPc.Queijintosh, FormaDaAtualizacao.Senha, false), (SistemaDoPc.Trenux, FormaDaAtualizacao.Senha, false),
            (SistemaDoPc.Uaindows, FormaDaAtualizacao.Espera, true)
        };

        [SerializeField] private Texture2D[] _quadrosDoFogo;

        private DadosDaAtualizacao _dados;
        private MemoriaDaAtualizacao _memoria = new MemoriaDaAtualizacao();
        private PanelRenderer _painel;
        private VisualElement _fogo, _calculadora, _travamento, _falas, _veu;
        private Label _carta, _porcento, _relogio;
        private int _versao, _minuto = -1, _cento = -1, _letras = -1, _quadro = -1, _versaoDaInterface;
        private ulong _semente = 1;
        private Vector2 _pegou;

        internal MesaDeMentira Mesa { get; private set; }
        internal AtualizacaoDoSistema Atualizacao { get; private set; }
        internal JanelaDaAtualizacao Janela { get; private set; }
        internal VisualElement Raiz { get; private set; }
        /// <summary>Com o robô, a próxima só vem quando ele pede.</summary>
        internal bool EmFila { get; set; } = true;
        internal bool Curta { get; set; }

        private void Awake()
        {
            Opcoes.Armario = new ArmarioNaMemoria(); // não toca nas opções da pessoa
            Application.targetFrameRate = 60;
            _dados = DadosDaAtualizacao.Ler(Resources.Load<TextAsset>("Dados/atualizacao").text);
            Mesa = new MesaDeMentira();
            _painel = GetComponent<PanelRenderer>();
            _painel.RegisterUIReloadCallback(AoCriarInterface);
            Robo.ChamarSePedido(this);
        }

        private void OnDestroy()
        {
            _painel.UnregisterUIReloadCallback(AoCriarInterface);
            Janela?.Dispose();
        }

        private void AoCriarInterface(PanelRenderer painel, VisualElement raiz, int versao)
        {
            if (versao == _versaoDaInterface) return;
            _versaoDaInterface = versao;
            Raiz = raiz.Q("tela");
            _fogo = Raiz.Q("fogo");
            _calculadora = Raiz.Q("calculadora");
            _travamento = Raiz.Q("travamento");
            _falas = Raiz.Q("falas");
            _veu = Raiz.Q("veu");
            _carta = Raiz.Q<Label>("carta");
            _porcento = Raiz.Q<Label>("porcento");
            _relogio = Raiz.Q<Label>("relogio");
            Raiz.Q<Label>("ajuda").text = "DEMONSTRAÇÃO    F1 a F3: barra    F4 a F6: senha    F7: os três    F8: versão curta    Esc: pausa    Teste digitar e arrastar a calculadora";
            Raiz.Q("pausa").RegisterCallback<PointerDownEvent>(_ => Pausar());
            _calculadora.RegisterCallback<PointerDownEvent>(e =>
            {
                if (!Atualizacao.Aceita(ComandoDaMesa.Pegar)) return;
                _pegou = e.position;
                Mesa.IconeNaMaoOuNoAr = true;
                _calculadora.AddToClassList("de-calculadora--mao");
                _calculadora.CapturePointer(e.pointerId);
            });
            _calculadora.RegisterCallback<PointerMoveEvent>(e =>
            {
                if (_calculadora.HasPointerCapture(e.pointerId)) _calculadora.style.translate = new Translate(e.position.x - _pegou.x, e.position.y - _pegou.y);
            });
            _calculadora.RegisterCallback<PointerUpEvent>(e => _calculadora.ReleasePointer(e.pointerId));
            _calculadora.RegisterCallback<PointerCaptureOutEvent>(_ =>
            {
                Mesa.IconeNaMaoOuNoAr = false;
                _calculadora.RemoveFromClassList("de-calculadora--mao");
                _calculadora.style.translate = new Translate(0f, 0f);
            });
            Janela?.Dispose();
            Janela = new JanelaDaAtualizacao(Raiz.Q("camada"), Raiz);
            if (Atualizacao == null) Mostrar(0);
            else Janela.Ligar(Atualizacao);
        }

        /// <summary>Marca uma versão para daqui a 5 s: 2 s de mesa, 3 s de aviso.</summary>
        internal void Mostrar(int versao, FormaDaAtualizacao? forma = null)
        {
            _versao = versao;
            var v = Versoes[versao];
            var marcada = new AtualizacaoMarcada { Sistema = v.sistema, Forma = forma ?? v.forma, Rara = v.rara, Hora = Mesa.Hora + 5, Prazo = Mesa.Hora + 120, Sorte = 0.5 };
            if (Curta)
            {
                _memoria.Vistas = new List<string> { "1", "2", "3", "4", "5", "6" }; // como quem já viu as seis
                _memoria.SenhaJaPedida = true;
            }
            Atualizacao = new AtualizacaoDoSistema(_dados, _memoria, Mesa, new[] { marcada }, _semente++);
            Mesa.Atualizacao = Atualizacao;
            Janela.Ligar(Atualizacao);
            _veu.style.display = DisplayStyle.None;
        }

        internal void Pausar()
        {
            Atualizacao.Pausada = !Atualizacao.Pausada;
            _veu.style.display = Atualizacao.Pausada ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private void Update()
        {
            if (Raiz == null) return;
            Teclas();
            Janela.LerEntrada();
            Mesa.Andar(Time.unscaledDeltaTime);
            Janela.Atualizar(Time.unscaledDeltaTime);
            while (Atualizacao.TentarLer(out var a))
            {
                if (a.Tipo == TipoDeAcontecimento.FalouNoChat) Falar(a.Fala);
                if (a.Tipo == TipoDeAcontecimento.Fechou && EmFila) _proximaEm = 4f;
            }
            if (_proximaEm > 0f && !Atualizacao.Pausada && (_proximaEm -= Time.unscaledDeltaTime) <= 0f) Mostrar((_versao + 1) % Versoes.Length);
            Desenhar();
        }

        private float _proximaEm;

        private void Teclas()
        {
            var teclado = Keyboard.current;
            if (teclado == null) return;
            if (teclado.escapeKey.wasPressedThisFrame) Pausar();
            else if (teclado.f8Key.wasPressedThisFrame) Curta = true;
            else if (teclado.anyKey.wasPressedThisFrame) Mesa.Escrever();
            if (Atualizacao.Aberta) return; // com a janela aberta, F1 a F7 são só "uma tecla"
            for (var i = 0; i < Versoes.Length; i++)
            {
                if (!teclado[Key.F1 + i].wasPressedThisFrame) continue;
                _proximaEm = 0f;
                Mostrar(i);
            }
        }

        private void Falar(TextoDaAtualizacao fala)
        {
            _falas.Add(new Label(fala.Quem + ": " + fala.Texto) { pickingMode = PickingMode.Ignore });
            if (_falas.childCount > 4) _falas.RemoveAt(0);
        }

        // Texto e imagem só mudam quando o valor muda: assim a medida de memória é da janela, e não da mesa de mentira.
        private void Desenhar()
        {
            var minuto = (int)(Mesa.Hora * 540 / 600);
            if (minuto != _minuto)
            {
                _minuto = minuto;
                _relogio.text = $"SEXTA  {9 + minuto / 60:00}:{minuto % 60:00}";
            }
            var cento = (int)Mesa.Travamento;
            if (cento != _cento)
            {
                _cento = cento;
                _porcento.text = cento + "%";
                _travamento.style.translate = new Translate(Length.Percent(cento - 100), 0f);
            }
            if (Mesa.Letras != _letras)
            {
                _letras = Mesa.Letras;
                _carta.text = MesaDeMentira.Carta.Substring(0, _letras) + "|";
            }
            var quadro = (int)(Mesa.Fogo * 10) % _quadrosDoFogo.Length;
            if (quadro == _quadro) return;
            _quadro = quadro;
            _fogo.style.backgroundImage = _quadrosDoFogo[quadro];
        }

#if UNITY_EDITOR
        public void Montar(Texture2D[] fogo) => _quadrosDoFogo = fogo;
#endif
    }
}
