using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>
    /// A partida: leva o ponteiro e o teclado à sexta, anda o tempo e desenha. A regra é toda do núcleo; o desenho, de <see cref="MesaDaPartida"/>.
    /// Ganchos para o resto do jogo: <see cref="AoAcontecer"/>, <see cref="Conteudo"/>, <see cref="PedirPausa"/> e <see cref="AoTerminar"/>.
    /// </summary>
    public sealed class TelaDaPartida : Tela
    {
        private readonly VisualElement _mesa;
        private DadosDaPartida _dados;
        private TabelaDeTextos _textos;
        private MesaDaPartida _desenho;
        private JanelaDaAtualizacao _atualizacao;
        private SextaNoSave _partida;
        private Vector2 _ponteiro;
        private int _dono = -1; // o ponteiro que está apertado na mesa
        private bool _terminou;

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

        /// <summary>A sexta que está na tela, ou a última. Null antes da primeira.</summary>
        public Sexta Sexta => _partida?.Sexta;
        public SextaNoSave Partida => _partida;
        /// <summary>A área de 1920x1080 onde o ponteiro vale.</summary>
        public VisualElement Mesa => _mesa;
        /// <summary>Onde entram as mensagens da janela do chat. Null antes de <see cref="Montar"/>.</summary>
        public VisualElement Conteudo => Raiz.Q("chat-conteudo");
        /// <summary>Uma vez por passada da sexta, com tudo que aconteceu nela. É por aqui que chat e som ouvem.</summary>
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
                _textos ??= TabelaDeTextos.Ler(Textos.LerArquivo("Dados/textos.pt-BR"));
            };
            yield return Montar;
        }

        private void Montar()
        {
            if (_desenho != null) return;
            _desenho = new MesaDaPartida(Raiz, _dados);
            _atualizacao = new JanelaDaAtualizacao(Raiz.Q("atualizacao-do-sistema"), Raiz, _dados.Numeros.Mesa.JanelaDeX);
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
            _atualizacao.Ligar(Sexta.Atualizacao);
            _desenho.Desenhar(_ponteiro, 0f);
        }

        public override void AoFechar()
        {
            SoltarCaptura();
            _desenho.Largar();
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
            if (_terminou) _desenho.Desenhar(_ponteiro, passo); // o dia acabou, mas o fogo e a ala seguem atrás da pergunta
            // Com uma tela por cima, a mesa fica como está: pausa ou a tela azul ainda saindo.
            if (_terminou || Jogo.Pilha.Topo != this) return;
            for (var teclas = TeclasDeTexto.Apertadas(); teclas > 0; teclas--) Sexta.Tecla();
            for (var i = 0; i < Passadas && !Sexta.Acabou; i++) Passar(Time.unscaledDeltaTime);
            _desenho.Desenhar(_ponteiro, passo);
            _atualizacao.Atualizar(passo);
            if (!Sexta.Acabou) return;
            _terminou = true;
            SoltarCaptura();
            AoTerminar(Sexta.Desfecho, Sexta.Final, Sexta.PistaDe);
        }

        private void Passar(float segundos)
        {
            Sexta.Mesa.SemDanca = Opcoes.MenosMovimento;
            Amostrar(); // mão parada também conta: sem isso, parar e soltar viraria arremesso
            Sexta.Passar(segundos);
            var conquistas = _partida.Conferir();
            for (var i = 0; i < conquistas.Count; i++) _desenho.Conquistou(conquistas[i]);
            _desenho.Reagir(Sexta.Acontecimentos);
            AoAcontecer?.Invoke(Sexta.Acontecimentos);
        }

        // ---------------------------------------------------------------- pausa e fim

        public override void AoCancelar() => PedirPausa();

        /// <summary>A única entrada da pausa: Esc e o botão ⏸ passam por aqui.</summary>
        public void PedirPausa()
        {
            if (_terminou || Jogo.Pilha.Topo != this) return;
            SoltarCaptura();
            Sexta.Pausar();
            // PROVISÓRIO: a T004 abre aqui a janela de pausa.
            Jogo.Pergunta.Fazer(Textos.De("mesa.pausa.titulo"), Textos.De("mesa.pausa.texto"), Textos.De("mesa.pausa.continuar"), Sexta.Continuar,
                Textos.De("mesa.pausa.sair"), () => Jogo.Pilha.VoltarPara(Jogo.Menu));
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
            // PROVISÓRIO: a T004 abre aqui o vídeo das 18h e as telas de fim.
            var titulo = desfecho == Desfecho.Final ? _dados.Finais.TextosDe(final.Id).De("nome") : Textos.De(desfecho == Desfecho.Derrota ? "mesa.fim.derrota" : "mesa.fim.empate");
            var texto = pista != null ? _dados.Finais.TextosDe(pista.Id).De("pista") : Textos.De(desfecho == Desfecho.Final ? "mesa.fim.final.texto" : "mesa.fim.texto");
            Jogo.Pergunta.Fazer(titulo, texto, Textos.De("mesa.fim.menu"), () => Jogo.Pilha.VoltarPara(Jogo.Menu), Textos.De("mesa.fim.outra"), () => Jogo.Jogar(true));
        }
    }
}
