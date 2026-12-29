using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>
    /// A partida: leva o ponteiro e o teclado à sexta, anda o tempo e desenha. A regra é toda do núcleo; o desenho, de <see cref="MesaDaPartida"/>.
    /// O que cerca a mesa (chat, som, pausa e fim) é do <see cref="Acompanhamento"/>, um por sexta.
    /// </summary>
    public sealed class TelaDaPartida : Tela
    {
        private readonly VisualElement _mesa;
        private DadosDaPartida _dados;
        private TabelaDeTextos _textos;
        private MesaDaPartida _desenho;
        private JanelaDaAtualizacao _atualizacao;
        private BotoesNaMesa _botoes;
        private InterrupcoesNaMesa _interrupcoes;
        private SextaNoSave _partida;
        private Vector2 _ponteiro;
        private int _dono = -1; // o ponteiro que está apertado na mesa
        private bool _terminou;
        private DadosDoChat _falas;
        private Acompanhamento _volta;

        public TelaDaPartida(JogoEmCena jogo, VisualElement raiz) : base(jogo, raiz)
        {
            _mesa = raiz.Q("mesa");
            raiz.focusable = true; // sem botão selecionado: Enter e espaço só escrevem
            var pausa = raiz.Q<Button>("pausa");
            pausa.focusable = false;
            pausa.clicked += PedirPausa;
            _mesa.RegisterCallback<PointerDownEvent>(AoApertar);
            _mesa.RegisterCallback<PointerMoveEvent>(e => Mover(e.position));
            _mesa.RegisterCallback<PointerUpEvent>(AoSoltar);
            _mesa.RegisterCallback<PointerCaptureOutEvent>(_ => PerderPonteiro());
        }

        public override VisualElement Primeiro => Raiz;
        public override Tema? Musica => Tema.Silencio; // a da partida é do acompanhamento
        /// <summary>Chat, som, pausa e fim. Null antes da primeira sexta.</summary>
        public Acompanhamento Volta => _volta;

        /// <summary>A sexta que está na tela, ou a última. Null antes da primeira.</summary>
        public Sexta Sexta => _partida?.Sexta;
        public SextaNoSave Partida => _partida;
        /// <summary>A área de 1920x1080 onde o ponteiro vale.</summary>
        public VisualElement Mesa => _mesa;
        /// <summary>Onde entram as mensagens da janela do chat. Null antes de <see cref="Montar"/>.</summary>
        public VisualElement Conteudo => Raiz.Q("chat-conteudo");
        /// <summary>Os botões do sistema, que respondem sem mexer na sexta. Null antes de <see cref="Montar"/>.</summary>
        public BotoesNaMesa Botoes => _botoes;
        /// <summary>O desenho das interrupções leves. Null antes de <see cref="Montar"/>.</summary>
        public InterrupcoesNaMesa Interrupcoes => _interrupcoes;
        /// <summary>As regras e os números das próximas sextas, para os testes e o roteiro mexerem. Null antes de <see cref="Preparo"/>.</summary>
        public DadosDaPartida Dados => _dados;
        /// <summary>Uma vez por passada da sexta, com tudo que aconteceu nela. Os testes e o roteiro ouvem por aqui.</summary>
        public event Action<IReadOnlyList<Acontecimento>> AoAcontecer;
        /// <summary>De onde sai a semente de cada sexta. Os testes e o roteiro trocam.</summary>
        public Func<ulong> Semente { get; set; } = () => (ulong)DateTime.UtcNow.Ticks;
        /// <summary>Quantas passadas por quadro: 1 no jogo. O roteiro acelera as horas em que nada é feito.</summary>
        public int Passadas { get; set; } = 1;

        // ---------------------------------------------------------------- preparo

        /// <summary>O que a tela azul espera. São pedaços para a barra andar entre um e outro; repetir não faz nada.</summary>
        public IEnumerable<Action> Preparo()
        {
            yield return () =>
            {
                _dados ??= LeitorDaPartida.Ler();
                _falas ??= LeitorDaPartida.LerChat();
                _textos ??= TabelaDeTextos.Ler(Textos.LerArquivo("Dados/textos.pt-BR"));
            };
            yield return Montar;
        }

        private void Montar()
        {
            if (_desenho != null) return;
            _desenho = new MesaDaPartida(Raiz, _dados);
            _atualizacao = new JanelaDaAtualizacao(Raiz.Q("atualizacao-do-sistema"), Raiz);
            _interrupcoes = new InterrupcoesNaMesa(Raiz, _dados.Numeros); // antes dos botões: o clique nela é só dela
            _botoes = new BotoesNaMesa(Raiz, _dados.Numeros, Jogo.SonsDaInterface);
        }

        /// <summary>Uma sexta nova, das 9h. O relógio só anda quando esta tela for a de cima.</summary>
        public override void AoAbrir()
        {
            foreach (var parte in Preparo()) parte();
            var semente = Semente();
            _partida = new SextaNoSave(ServicoDeSaves.Atual, _dados, _textos, Modo.SemRh, semente); // PROVISÓRIO: falta a tela que escolhe o modo
            Debug.Log($"SEXTA {Sexta.Contexto.Numero}, semente {semente}");
            Jogo.Gravar();
            _terminou = false;
            _dono = -1;
            _desenho.Comecar(Sexta);
            _volta = new Acompanhamento(Jogo, _partida, _falas, Conteudo);
            _atualizacao.Ligar(Sexta.Atualizacao);
            _interrupcoes.Comecar(Sexta);
            _botoes.Comecar(Sexta);
            _desenho.Desenhar(_ponteiro, 0f, _botoes);
        }

        public override void AoFechar()
        {
            SoltarCaptura();
            _volta.Fechar();
            _desenho.Largar();
            _interrupcoes.Limpar();
            _botoes.Limpar();
        }

        // ---------------------------------------------------------------- ponteiro

        private void AoApertar(PointerDownEvent e)
        {
            if (e.button != 0 || _dono >= 0) return;
            _dono = e.pointerId;
            _mesa.CapturePointer(_dono);
            Mover(e.position);
        }

        private void AoSoltar(PointerUpEvent e)
        {
            if (e.pointerId != _dono || e.button != 0) return;
            var onde = e.position;
            SoltarCaptura();
            Mover(onde);
        }

        // Cada evento vira uma amostra, mesmo com vários no mesmo quadro: é delas que sai a velocidade da mão.
        private void Mover(Vector2 noPainel)
        {
            _ponteiro = _mesa.WorldToLocal(noPainel);
            Amostrar();
        }

        private void Amostrar() => Sexta?.Ponteiro(_ponteiro.x, _ponteiro.y, _dono >= 0);

        private void SoltarCaptura()
        {
            var dono = _dono;
            _dono = -1; // antes de soltar: assim a perda da captura não parece um acidente
            if (dono >= 0 && _mesa.HasPointerCapture(dono)) _mesa.ReleasePointer(dono);
        }

        /// <summary>A captura caiu, ou a janela do jogo perdeu o foco: o ícone volta ao lugar, e não conta como arremesso.</summary>
        public void PerderPonteiro()
        {
            if (_dono < 0) return;
            SoltarCaptura();
            Sexta?.PerderPonteiro();
        }

        // ---------------------------------------------------------------- tempo

        public override void Atualizar(float passo)
        {
            if (_terminou) _desenho.Desenhar(_ponteiro, passo, _botoes); // o dia acabou, mas o fogo e a ala seguem atrás da pergunta
            // Com uma tela por cima, a mesa fica como está: pausa ou a tela azul ainda saindo.
            if (_terminou || Jogo.Pilha.Topo != this) return;
            for (var teclas = TeclasDeTexto.Apertadas(); teclas > 0; teclas--) Sexta.Tecla();
            for (var i = 0; i < Passadas && !Sexta.Acabou; i++) Passar(Time.unscaledDeltaTime);
            _desenho.Desenhar(_ponteiro, passo, _botoes);
            _atualizacao.Atualizar(passo);
            _interrupcoes.Desenhar(_ponteiro, passo);
            _botoes.Desenhar(_ponteiro, passo);
            if (!Sexta.Acabou) return;
            _terminou = true;
            SoltarCaptura();
            AoTerminar(Sexta.Desfecho, Sexta.Final, Sexta.PistaDe);
        }

        private void Passar(float segundos)
        {
            Sexta.Mesa.SemDanca = Opcoes.MenosMovimento;
            Sexta.Mesa.EscalaDoTexto = Opcoes.TamanhoDoTexto / 100f;
            Amostrar(); // mão parada também conta: sem isso, parar e soltar viraria arremesso
            Sexta.Passar(segundos);
            var conquistas = _partida.Conferir();
            if (!Sexta.Acabou) // as das 18h aparecem na tela de fim
                for (var i = 0; i < conquistas.Count; i++) _desenho.Conquistou(conquistas[i]);
            _volta.Atualizar(conquistas, segundos);
            _desenho.Reagir(Sexta.Acontecimentos);
            _botoes.Reagir(Sexta.Acontecimentos);
            AoAcontecer?.Invoke(Sexta.Acontecimentos);
        }

        // ---------------------------------------------------------------- pausa e fim

        public override void AoCancelar() => PedirPausa();
        public override void AoPerderFoco() => PedirPausa();

        /// <summary>A única entrada da pausa: Esc e o botão ⏸ passam por aqui.</summary>
        public void PedirPausa()
        {
            if (_terminou || Jogo.Pilha.Topo != this) return;
            SoltarCaptura();
            Jogo.Pausa.Abrir(_volta);
        }

        /// <summary>
        /// Chamada uma vez, quando a sexta acaba. A mesa continua desenhada atrás. O save já foi pedido; o erro, se houver, sai de
        /// <see cref="SextaNoSave.Gravacao"/>.
        /// </summary>
        /// <param name="final">O final das 18h, ou null no empate e na derrota.</param>
        /// <param name="pista">O final de que a sexta deu pista, ou null.</param>
        private void AoTerminar(Desfecho desfecho, DadosDoFinal final, DadosDoFinal pista)
        {
            Debug.Log($"SEXTA acabou: {desfecho} {final?.Id}");
            _volta.Terminar();
        }
    }
}
