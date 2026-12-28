using System;
using System.Collections.Generic;

namespace SegueEmAnexo
{
    public enum FaseDaAtualizacao { Nada, Aviso, Aberta }

    public enum EstadoDaSenha { Esperando, Enviando, Recusada, Aceita }

    public enum TipoDeAcontecimento { Avisou, AvisoSumiu, Abriu, Tentou, Recusou, Aceitou, Fechou, FalouNoChat }

    /// <summary>O que aconteceu, para a câmera, o chat e o som. Nunca diz o que foi digitado, porque ninguém aqui sabe.</summary>
    public readonly struct AcontecimentoDaAtualizacao
    {
        public readonly TipoDeAcontecimento Tipo;
        public readonly AtualizacaoMarcada Qual;
        /// <summary>Só em <see cref="TipoDeAcontecimento.FalouNoChat"/>.</summary>
        public readonly TextoDaAtualizacao Fala;

        public AcontecimentoDaAtualizacao(TipoDeAcontecimento tipo, AtualizacaoMarcada qual, TextoDaAtualizacao fala)
        {
            Tipo = tipo;
            Qual = qual;
            Fala = fala;
        }
    }

    /// <summary>Uma frase da janela e o sistema que a diz.</summary>
    public readonly struct FraseNaJanela
    {
        public readonly SistemaDoPc Quem;
        public readonly string Texto;

        public FraseNaJanela(SistemaDoPc quem, string texto)
        {
            Quem = quem;
            Texto = texto;
        }
    }

    /// <summary>
    /// A atualização do sistema durante uma sexta: avisa, abre, espera a barra ou a senha, e fecha. Enquanto está aberta, tudo para, menos o relógio.
    /// A partida chama <see cref="Passo"/> no passo fixo dela, pergunta <see cref="Para"/> antes de andar cada parte e <see cref="Aceita"/> antes de
    /// cada comando da mesa.
    /// </summary>
    public sealed class AtualizacaoDoSistema
    {
        private const double Sobra = 1e-9; // somar passos de 1/120 não dá segundos exatos

        private readonly DadosDaAtualizacao _dados;
        private readonly MemoriaDaAtualizacao _memoria;
        private readonly ISituacaoDaSexta _situacao;
        private readonly IReadOnlyList<AtualizacaoMarcada> _agenda;
        private readonly SorteioDaAtualizacao _enfeite; // textos e bolinhas: nunca muda regra
        private readonly Queue<AcontecimentoDaAtualizacao> _acontecimentos = new Queue<AcontecimentoDaAtualizacao>(32);
        private readonly List<FraseNaJanela> _frases = new List<FraseNaJanela>(3);
        private int _proxima;
        private double _tempo, _desdeAFase, _teclaMorta, _duracao, _despedida;
        private bool _barraNaMao, _outraTentativa;
        private double _cursor;
        private TextoDaAtualizacao _fala;

        /// <param name="numeroDaSexta">1 é a primeira do save.</param>
        public AtualizacaoDoSistema(DadosDaAtualizacao dados, MemoriaDaAtualizacao memoria, ISituacaoDaSexta situacao, int numeroDaSexta, ulong semente)
            : this(dados, memoria, situacao, AgendaDaAtualizacao.Sortear(dados, memoria, numeroDaSexta, new SorteioDaAtualizacao(semente)), semente) { }

        /// <summary>Com a agenda já escolhida, para a demonstração e os testes.</summary>
        public AtualizacaoDoSistema(DadosDaAtualizacao dados, MemoriaDaAtualizacao memoria, ISituacaoDaSexta situacao, IReadOnlyList<AtualizacaoMarcada> agenda, ulong semente)
        {
            _dados = dados;
            _memoria = memoria;
            _situacao = situacao;
            _agenda = agenda;
            _enfeite = new SorteioDaAtualizacao(~semente);
        }

        public DadosDaAtualizacao Dados => _dados;
        public FaseDaAtualizacao Fase { get; private set; }
        public bool Aberta => Fase == FaseDaAtualizacao.Aberta;
        /// <summary>Com a partida em pausa, nada anda e nenhum comando vale.</summary>
        public bool Pausada { get; set; }
        /// <summary>A do aviso ou a da janela. Null quando não há.</summary>
        public AtualizacaoMarcada Atual { get; private set; }
        /// <summary>A versão rápida, de quem já viu as seis.</summary>
        public bool Curta { get; private set; }
        /// <summary>Segundos desde que a janela abriu.</summary>
        public double TempoAberta => Aberta ? _tempo : 0;

        /// <summary>A barra, de 0 a 1. Nunca volta.</summary>
        public double Andamento { get; private set; }
        public bool Puxando => Aberta && _barraNaMao && _cursor > Andamento;
        /// <summary>As frases da janela, na ordem. Só as <see cref="FrasesNaTela"/> primeiras já apareceram.</summary>
        public IReadOnlyList<FraseNaJanela> Frases => _frases;
        public int FrasesNaTela { get; private set; }
        /// <summary>Frase fixa ao lado da barra. Só o Queijintosh usa: as frases dele são a comparação de preços. Null nos outros.</summary>
        public string Recado { get; private set; }

        public EstadoDaSenha Senha { get; private set; }
        /// <summary>Quantas bolinhas desenhar: um sorteio, sem relação com o que se apertou.</summary>
        public int Bolinhas { get; private set; }
        public int Tentativas { get; private set; }
        /// <summary>A tentativa que vai ser aceita.</summary>
        public int AceitaNa { get; private set; }
        /// <summary>A última resposta à senha. O texto é null antes da primeira.</summary>
        public FraseNaJanela Resposta { get; private set; }

        /// <summary>A última frase, no balão da barra de tarefas, depois que a janela fechou. Null quando não há.</summary>
        public string Despedida { get; private set; }

        public bool TentarLer(out AcontecimentoDaAtualizacao acontecimento) => _acontecimentos.TryDequeue(out acontecimento);

        /// <summary>Esta parte da partida está parada agora?</summary>
        public bool Para(ParteDaPartida parte)
        {
            if (Pausada) return true;
            if (!Aberta) return false;
            switch (parte)
            {
                case ParteDaPartida.Relogio:
                case ParteDaPartida.Camera:
                case ParteDaPartida.Chat:
                case ParteDaPartida.BarraDeTarefas:
                    return false;
                default:
                    return true;
            }
        }

        /// <summary>A mesa pode obedecer a este comando agora? O e-mail ainda recusa letra por um instante depois de a janela fechar.</summary>
        public bool Aceita(ComandoDaMesa comando) => !Pausada && !Aberta && (comando != ComandoDaMesa.Escrever || _teclaMorta <= 0);

        /// <summary>O cursor segura a barra. Ela o segue, mas não passa de um certo ritmo.</summary>
        /// <param name="ate">Onde está o cursor, de 0 a 1 ao longo da barra.</param>
        public void Puxar(double ate)
        {
            if (Pausada || !Aberta || Atual.Forma != FormaDaAtualizacao.Espera) return;
            _barraNaMao = true;
            _cursor = ate;
        }

        public void SoltarBarra() => _barraNaMao = false;

        /// <summary>Apertou uma tecla, ou clicou no campo. Qual tecla foi não se pergunta nem se guarda.</summary>
        public void Apertar()
        {
            if (Pausada || !Aberta || Atual.Forma != FormaDaAtualizacao.Senha || _tempo < _dados.TeclaMortaAoAbrir - Sobra) return;
            if (Senha == EstadoDaSenha.Esperando) ComecarTentativa();
            else if (Senha == EstadoDaSenha.Recusada) _outraTentativa = true; // vale assim que a resposta sair
        }

        /// <summary>Um passo da partida. O relógio dela já deve ter andado.</summary>
        public void Passo(double dt)
        {
            if (Pausada) return;
            if (_teclaMorta > 0) _teclaMorta -= dt;
            if (Despedida != null && (_despedida -= dt) <= 0) Despedida = null;
            switch (Fase)
            {
                case FaseDaAtualizacao.Nada: Esperar(dt); break;
                case FaseDaAtualizacao.Aviso: Avisar(dt); break;
                default: Andar(dt); break;
            }
        }

        private void Esperar(double dt)
        {
            if (_proxima >= _agenda.Count) return;
            var marcada = _agenda[_proxima];
            var hora = _situacao.Hora;
            if (hora < marcada.Hora - _dados.Aviso - Sobra) return;
            if (hora - dt > marcada.Prazo - _dados.Aviso) _proxima++; // o horário passou: não vem mais
            else if (!_situacao.IconeNaMaoOuNoAr && PodeAparecer())
            {
                Atual = marcada;
                Fase = FaseDaAtualizacao.Aviso;
                _desdeAFase = 0;
                Despedida = null;
                Contar(TipoDeAcontecimento.Avisou);
            }
        }

        private void Avisar(double dt)
        {
            _desdeAFase += dt;
            // Ícone na mão só segura a janela, com o balão à vista. O resto tira o balão, e o aviso recomeça depois.
            var perdeu = _situacao.Hora - dt > Atual.Prazo;
            if (perdeu || !PodeAparecer())
            {
                Contar(TipoDeAcontecimento.AvisoSumiu);
                if (perdeu) _proxima++;
                Fase = FaseDaAtualizacao.Nada;
                Atual = null;
            }
            else if (_desdeAFase >= _dados.Aviso - Sobra && !_situacao.IconeNaMaoOuNoAr) Abrir();
        }

        private bool PodeAparecer()
        {
            var s = _situacao;
            return s.DesdeOAcerto >= _dados.DescansoDoAcerto && s.Travamento < _dados.TravamentoMaximo && !s.TelaApagada && !s.Video && !s.Feriado
                && (s.ArremessouAlgo || s.Hora < _dados.SilencioDesde) && !_dados.FinaisSem.Contains(s.FinalExtra);
        }

        private void Abrir()
        {
            _proxima++;
            Fase = FaseDaAtualizacao.Aberta;
            _tempo = _desdeAFase = _cursor = Andamento = 0;
            _barraNaMao = _outraTentativa = false;
            Bolinhas = Tentativas = FrasesNaTela = 0;
            Senha = EstadoDaSenha.Esperando;
            Resposta = default;
            _frases.Clear();
            _fala = null;
            Recado = null;

            Curta = _memoria.ViuAsSeis();
            if (Atual.Forma == FormaDaAtualizacao.Espera) PrepararEspera();
            else PrepararSenha();
            if (!Atual.Rara) _memoria.Marcar(Atual.Sistema, Atual.Forma); // a rara não é uma das seis nem gasta o rodízio
            Contar(TipoDeAcontecimento.Abriu);
        }

        private void PrepararEspera()
        {
            _duracao = Curta ? _dados.EsperaCurta : _dados.Espera;
            var sistema = Atual.Sistema;
            if (Atual.Rara || sistema == SistemaDoPc.Queijintosh)
            {
                var recurso = _memoria.Comprar("recursos", _dados.Recursos, r => r.Id, _enfeite);
                foreach (var quem in new[] { SistemaDoPc.Queijintosh, SistemaDoPc.Uaindows, SistemaDoPc.Trenux }) _frases.Add(new FraseNaJanela(quem, recurso.De(quem)));
            }
            else
            {
                for (var i = 0; i < 2; i++) _frases.Add(new FraseNaJanela(sistema, Comprar(sistema, "andamento", _dados.Sistemas[sistema].Andamento)));
            }
            if (sistema == SistemaDoPc.Queijintosh && !Atual.Rara)
            {
                Recado = Comprar(sistema, "andamento", _dados.Sistemas[sistema].Andamento);
                _fala = _memoria.Comprar("defesas", _dados.Defesas, d => d.Id, _enfeite);
            }
            FrasesNaTela = 1;
        }

        private void PrepararSenha()
        {
            var faixa = !_memoria.SenhaJaPedida ? _dados.TentativasNaEstreia : Curta ? _dados.TentativasCurta : _dados.Tentativas;
            AceitaNa = Math.Min(faixa.Ate, faixa.De + (int)(Atual.Sorte * (faixa.Ate - faixa.De + 1)));
            _memoria.SenhaJaPedida = true;
            _fala = _memoria.Comprar("palpites", _dados.Palpites, p => p.Id, _enfeite);
        }

        private string Comprar(SistemaDoPc sistema, string grupo, List<TextoDaAtualizacao> textos) =>
            _memoria.Comprar(sistema.ToString().ToLowerInvariant() + "." + grupo, textos, t => t.Id, null).Texto;

        private void Andar(double dt)
        {
            _tempo += dt;
            if (_fala != null && _tempo >= _dados.FalaDoChat)
            {
                _acontecimentos.Enqueue(new AcontecimentoDaAtualizacao(TipoDeAcontecimento.FalouNoChat, Atual, _fala));
                _fala = null;
            }
            if (Atual.Forma == FormaDaAtualizacao.Espera) AndarBarra(dt);
            else AndarSenha(dt);
        }

        private void AndarBarra(double dt)
        {
            Andamento += dt / _duracao * (Puxando ? _dados.VezesPuxando : 1);
            FrasesNaTela = Math.Min(_frases.Count, Andamento >= _dados.TerceiraFrase ? 3 : Andamento >= _dados.SegundaFrase ? 2 : 1);
            if (Andamento < 1 - Sobra) return;
            Andamento = 1;
            Fechar(_dados.Sistemas[Atual.Sistema].Fim);
        }

        private void AndarSenha(double dt)
        {
            _desdeAFase += dt;
            if (_tempo >= _dados.SenhaAceitaSozinha - Sobra)
            {
                if (Senha != EstadoDaSenha.Aceita) AceitarSenha();
                Fechar(Resposta.Texto); // a janela já vai embora: a resposta se lê no balão
                return;
            }
            switch (Senha)
            {
                case EstadoDaSenha.Enviando when _desdeAFase >= _dados.EnvioDaSenha - Sobra:
                    Tentativas++;
                    Contar(TipoDeAcontecimento.Tentou);
                    if (Tentativas >= AceitaNa) AceitarSenha();
                    else Recusar();
                    break;
                case EstadoDaSenha.Recusada when _desdeAFase >= _dados.RespostaDaSenha - Sobra:
                    Senha = EstadoDaSenha.Esperando;
                    Bolinhas = 0;
                    if (_outraTentativa) ComecarTentativa();
                    break;
                case EstadoDaSenha.Aceita when _desdeAFase >= _dados.RespostaDaSenha - Sobra:
                    Fechar(null);
                    break;
            }
        }

        private void ComecarTentativa()
        {
            Senha = EstadoDaSenha.Enviando;
            _desdeAFase = 0;
            _outraTentativa = false;
            Bolinhas = _enfeite.Inteiro(_dados.Bolinhas.De, _dados.Bolinhas.Ate);
        }

        private void Recusar()
        {
            // Na rara, cada recusa vem de um dos três.
            var quem = Atual.Rara ? (SistemaDoPc)(((int)Atual.Sistema + Tentativas - 1) % 3) : Atual.Sistema;
            Senha = EstadoDaSenha.Recusada;
            _desdeAFase = 0;
            Resposta = new FraseNaJanela(quem, Comprar(quem, "recusas", _dados.Sistemas[quem].Recusas));
            Contar(TipoDeAcontecimento.Recusou);
        }

        private void AceitarSenha()
        {
            Senha = EstadoDaSenha.Aceita;
            _desdeAFase = 0;
            Resposta = new FraseNaJanela(Atual.Sistema, _dados.Sistemas[Atual.Sistema].Aceitacao);
            Contar(TipoDeAcontecimento.Aceitou);
        }

        private void Fechar(string despedida)
        {
            Contar(TipoDeAcontecimento.Fechou);
            Fase = FaseDaAtualizacao.Nada;
            Atual = null;
            _barraNaMao = false;
            _teclaMorta = _dados.TeclaMortaAoFechar;
            Despedida = despedida;
            _despedida = _dados.Despedida;
        }

        private void Contar(TipoDeAcontecimento tipo) => _acontecimentos.Enqueue(new AcontecimentoDaAtualizacao(tipo, Atual, null));
    }
}
