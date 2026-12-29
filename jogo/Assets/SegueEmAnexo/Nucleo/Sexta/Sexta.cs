using System;
using System.Collections.Generic;

namespace SegueEmAnexo
{
    /// <summary>
    /// Uma sexta, das 9h às 18h. A tela manda comandos, chama <see cref="Passar"/> uma vez por quadro, e depois lê o estado e os
    /// <see cref="Acontecimentos"/>. Os mesmos comandos nas mesmas horas, com a mesma semente, dão a mesma sexta. Ver LEIA.md.
    /// </summary>
    public sealed partial class Sexta : IRegrasDaMesa, ISituacaoDaSexta
    {
        public const int PassosPorSegundo = 120;
        public const float Passo = 1f / PassosPorSegundo;
        /// <summary>Um quadro mais longo que isto é cortado: a sexta prefere atrasar a pular.</summary>
        public const float MaiorQuadro = 0.1f;
        private const double Sobra = 1e-6; // somar quadros não dá segundos exatos

        private enum Comando { Ponteiro, Tecla, Dispensar }

        private readonly struct Entrada
        {
            public readonly Comando Comando;
            public readonly double Tempo;
            public readonly float X, Y;
            public readonly bool Apertado;

            public Entrada(Comando comando, double tempo, float x, float y, bool apertado)
            {
                Comando = comando;
                Tempo = tempo;
                X = x;
                Y = y;
                Apertado = apertado;
            }
        }

        private readonly Numeros _numeros;
        private readonly ContextoDaSexta _contexto;
        private readonly Sorteio _sorteio, _enfeite;
        private readonly Diario _diario = new Diario();
        private readonly Queue<Entrada> _entrada = new Queue<Entrada>(256);
        private readonly Caos[] _caos;
        private readonly Peca[] _pecas;
        private readonly Fogo _fogo;
        private readonly Travamento _travamento;
        private double _pedido, _ultimoAcerto = double.NegativeInfinity;
        private long _passos;
        private readonly AgendaDoCaos _agenda;
        private readonly Diretor _diretor;
        private int _avisosDeHora;
        private float _distracao, _intervalo;
        private double _proximaPergunta, _fimDaFalha;
        private bool _perguntaNoAr, _saiu, _voltou, _cameraPorAbrir;

        public Sexta(DadosDaPartida dados, ContextoDaSexta contexto)
        {
            Dados = dados;
            _numeros = dados.Numeros;
            _contexto = contexto;
            _sorteio = new Sorteio(contexto.Semente);
            _enfeite = new Sorteio(~contexto.Semente);
            var finais = dados.Finais.Todos;
            _pecas = new Peca[finais.Count];
            _feitos = new bool[finais.Count][];
            _receitas = new ArremessoCerto[finais.Count];
            _aprontou = new bool[finais.Count];
            for (var i = 0; i < finais.Count; i++)
            {
                _pecas[i] = new Peca(finais[i], i);
                _feitos[i] = new bool[finais[i].Combinacao.Count];
            }
            Email = new Email(contexto.Texto, _pecas.Length);
            Mesa = new Mesa(_numeros, contexto.Mao ?? new Mao(_numeros.Mao), _pecas, this);
            _fogo = new Fogo(_numeros.Fogo, Mesa, Email, _sorteio, _diario);
            _travamento = new Travamento(_numeros.Travamento, _diario);
            var bancada = new Bancada
            {
                Numeros = _numeros, Mesa = Mesa, Email = Email, Fogo = _fogo, Sorteio = _sorteio, Diario = _diario, Pecas = _pecas, Perder = PuxarAteOFim
            };
            var caos = new List<Caos>();
            foreach (var final in finais)
                foreach (var dado in final.CaosNo(contexto.Modo)) caos.Add(Familias.Criar(dado, final, bancada));
            _caos = caos.ToArray();
            _proximaPergunta = _numeros.Sexta.PrimeiraPergunta;

            if (dados.Atualizacao != null)
            {
                // As regras dela saem do mesmo sorteio da sexta; a semente só serve aos textos e às bolinhas.
                var agenda = AgendaDaAtualizacao.Sortear(dados.Atualizacao, contexto.Memoria, contexto.Numero, _sorteio);
                Atualizacao = new AtualizacaoDoSistema(dados.Atualizacao, contexto.Memoria, this, agenda, contexto.Semente);
            }
            _agenda = new AgendaDoCaos(_numeros.Sexta.Agenda, _sorteio, contexto.Numero == 1);
            _diretor = new Diretor(_numeros, Mesa, _sorteio, _enfeite, _diario);
            if (contexto.Numero == 1) _dica = SortearUmQueFalta()?.Combinacao[0];
            // Na primeira sexta do save, só o e-mail e o chat: a câmera chega depois.
            if (contexto.Numero == 1 && Mesa.Janela(Alvo.Camera) is JanelaDaMesa camera)
            {
                Mesa.Fechar(camera);
                _cameraPorAbrir = true;
            }
            MontarAla();
        }

        // ---------------------------------------------------------------- estado

        public DadosDaPartida Dados { get; }
        public ContextoDaSexta Contexto => _contexto;
        public Mesa Mesa { get; }
        public Email Email { get; }
        /// <summary>Null, se os dados vieram sem ela.</summary>
        public AtualizacaoDoSistema Atualizacao { get; }
        /// <summary>Todos os caos dos finais, abertos ou não, sempre na mesma ordem.</summary>
        public IReadOnlyList<Caos> TodosOsCaos => _caos;
        public int CaosAbertos { get; private set; }
        /// <summary>A interrupção leve de agora, ou null. O objeto é reusado: não o guarde.</summary>
        public Interrupcao Interrupcao => _diretor.Atual;

        /// <summary>Segundos de partida: 0 é 9h, 600 é 18h.</summary>
        public double Hora { get; private set; }
        /// <summary>O relógio da barra: 9 é 9h, 17,5 é 17h30.</summary>
        public float Relogio => _numeros.Sexta.Abre + (float)(Hora / _numeros.Sexta.Duracao) * (_numeros.Sexta.Fecha - _numeros.Sexta.Abre);
        /// <summary>A hora de um comando dado agora. Não é a <see cref="Hora"/>: conta também o pedaço de passo que ainda não andou.</summary>
        public double Agora => _pedido;
        /// <summary>Quanto do próximo passo já passou, de 0 a 1: a tela desenha o ícone que voa entre a posição de antes e a de agora.</summary>
        public float Fracao => (float)Math.Max(0, Math.Min(1, _pedido * PassosPorSegundo - _passos));

        /// <summary>De 0 a 100.</summary>
        public float Travamento => _travamento.Valor;
        public float PicoDoTravamento => _travamento.Pico;
        public Desfecho Desfecho { get; private set; }
        public bool Acabou => Desfecho != Desfecho.EmAndamento;
        /// <summary>O final das 18h, ou o da peça que estava no e-mail quando o computador travou. Null sem final.</summary>
        public DadosDoFinal Final { get; private set; }
        /// <summary>A barra encheu com uma peça: o e-mail saiu assim mesmo.</summary>
        public bool TravouEnviando { get; private set; }
        /// <summary>O arremesso com que a pessoa pôs no e-mail a peça do <see cref="Final"/>. Null sem final.</summary>
        public ArremessoCerto ReceitaDoFinal { get; private set; }
        /// <summary>"chefe", se ele levou uma peça hoje. Null se não se perdeu nenhuma.</summary>
        public string PecaPerdidaPor { get; private set; }
        public bool Pausada { get; private set; }

        public int Arremessos { get; private set; }
        public int Acertos { get; private set; }
        public int Resolvidos { get; private set; }
        public bool TeveReprise { get; private set; }
        /// <summary>Quantas perguntas do Tõezim ficaram sem resposta.</summary>
        public int ToezimIgnorado { get; private set; }
        /// <summary>A última pergunta dele ainda espera.</summary>
        public bool ToezimEspera => _perguntaNoAr;
        /// <summary>Quem está escrevendo em maiúsculas, ou null.</summary>
        public string QuemGrita { get; private set; }

        /// <summary>A ala parou para ver o jogo: a barra não sobe.</summary>
        public bool Distraida => _distracao > 0;
        /// <summary>Segundos até o jogo ao vivo poder distrair de novo. Arremessar vale sempre.</summary>
        public float EsperaDoJogo => _distracao + _intervalo;
        /// <summary>Entre 13h30 e 14h, para quem não arremessou nada.</summary>
        public bool AlaFora => _saiu && !_voltou;
        /// <summary>A tela falha, como fita repetida.</summary>
        public bool TelaFalhando => Hora < _fimDaFalha;

        /// <summary>O que aconteceu no último <see cref="Passar"/>. O próximo apaga a lista.</summary>
        public IReadOnlyList<Acontecimento> Acontecimentos => _diario.Lista;

        // ---------------------------------------------------------------- comandos

        /// <summary>Onde está o ponteiro e se o botão está apertado. Uma vez por quadro, mesmo parado, e a cada evento.</summary>
        public void Ponteiro(float x, float y, bool apertado) => Ponteiro(_pedido, x, y, apertado);

        /// <param name="tempo">No relógio de <see cref="Agora"/>, sem voltar atrás.</param>
        public void Ponteiro(double tempo, float x, float y, bool apertado) => Pedir(new Entrada(Comando.Ponteiro, tempo, x, y, apertado));

        /// <summary>Uma tecla de texto foi apertada. Qual foi não se pergunta.</summary>
        public void Tecla() => Tecla(_pedido);

        public void Tecla(double tempo) => Pedir(new Entrada(Comando.Tecla, tempo, 0, 0, false));

        /// <summary>Clicou na interrupção de agora. Só vale nas que pedem clique; ver <see cref="DadosDaInterrupcao.Clique"/>.</summary>
        public void Dispensar() => Dispensar(_pedido);

        public void Dispensar(double tempo) => Pedir(new Entrada(Comando.Dispensar, tempo, 0, 0, false));

        private void Pedir(in Entrada entrada)
        {
            if (!Pausada && !Acabou) _entrada.Enqueue(entrada);
        }

        /// <summary>O jogo perdeu o ponteiro: o ícone volta ao lugar, e não conta como arremesso.</summary>
        public void PerderPonteiro() => Mesa.PerderAMao();

        public void ResponderToezim() => _perguntaNoAr = false;

        public void Pausar()
        {
            if (Pausada) return;
            Pausada = true;
            _entrada.Clear();
            Mesa.PerderAMao();
            if (Atualizacao != null) Atualizacao.Pausada = true;
        }

        public void Continuar()
        {
            Pausada = false;
            if (Atualizacao != null) Atualizacao.Pausada = false;
        }

        /// <summary>Um quadro da tela. Só anda em passos inteiros; o resto fica para o próximo.</summary>
        public void Passar(float segundos)
        {
            _diario.Lista.Clear();
            if (Pausada || Acabou) return;
            _pedido += Math.Min(segundos, MaiorQuadro);
            for (var ate = (long)Math.Floor(_pedido * PassosPorSegundo + Sobra); _passos < ate && !Acabou;) UmPasso();
            Mesa.AtualizarMira(_pedido);
        }

        // ---------------------------------------------------------------- um passo

        private void UmPasso()
        {
            var primeiro = _diario.Lista.Count;
            LerEntrada();
            Hora = _diario.Hora = ++_passos / (double)PassosPorSegundo;
            PassarAtualizacao();
            PassarODia();
            PassarAAjuda();
            if (_cameraPorAbrir)
            {
                var camera = Mesa.Janela(Alvo.Camera);
                // Quem já a abriu e fechou antes da hora não a vê reabrir sozinha.
                if (camera.Aberta || Hora >= _numeros.Sexta.CameraNaEstreia)
                {
                    _cameraPorAbrir = false;
                    if (!camera.Aberta) Mesa.Abrir(camera);
                }
            }
            if (Anda(ParteDaPartida.CaosComTempo))
            {
                Mesa.PassarIcones(Passo);
                Mesa.Dancar(Passo);
                Mesa.Desempurrar(Passo);
                PassarOFarelo();
                PassarADistracao();
                foreach (var caos in _caos)
                    if (caos.Aberto) caos.Passar(Passo);
                    else caos.Esperar(Passo);
                PassarPecas();
                _diretor.Passar(Passo, AlaFora, CaosAbertos, IconePiscando, CameraOcupada);
            }
            if (Anda(ParteDaPartida.Fogo)) _fogo.Passar(Passo);
            ContarOsAbertos();
            _agenda.Olhar(Hora, CaosAbertos);
            _diretor.Olhar(primeiro);
            if (Anda(ParteDaPartida.Travamento) && _distracao <= 0) _travamento.Subir(CaosAbertos, Passo, AvisosAbafados);
            if (_travamento.Cheio) FecharODia(travou: true);
            else if (Hora >= _numeros.Sexta.Duracao) FecharODia(travou: false);
            PassarAla(primeiro);
        }

        private bool Anda(ParteDaPartida parte) => Atualizacao == null || !Atualizacao.Para(parte);
        private bool Aceita(ComandoDaMesa comando) => Atualizacao == null || Atualizacao.Aceita(comando);

        private void LerEntrada()
        {
            // Tudo que foi pedido antes do fim deste passo: um comando dado agora vale já no próximo passo.
            var fim = (_passos + 1) / (double)PassosPorSegundo - Sobra;
            while (_entrada.Count > 0 && _entrada.Peek().Tempo < fim)
            {
                var entrada = _entrada.Dequeue();
                if (entrada.Comando == Comando.Tecla) Escrever();
                else if (entrada.Comando == Comando.Dispensar) _diretor.Dispensar();
                else Mesa.Ponteiro(entrada.Tempo, entrada.X, entrada.Y, entrada.Apertado, Aceita(ComandoDaMesa.Pegar));
            }
        }

        private void Escrever()
        {
            if (Atualizacao != null && Atualizacao.Aberta)
            {
                Atualizacao.Apertar(); // na senha, é uma tentativa; na espera, nada
                return;
            }
            if (Aceita(ComandoDaMesa.Escrever)) PorLetra();
        }

        /// <returns>Falso se não coube.</returns>
        private bool PorLetra()
        {
            foreach (var caos in _caos)
                if (caos.Aberto && caos.ImpedeDeEscrever)
                {
                    _diario.Contar(Aconteceu.NaoEscreveu);
                    return false;
                }
            if (!Email.Escrever(out var completou))
            {
                _diario.Contar(Aconteceu.NaoEscreveu);
                return false;
            }
            _diario.Contar(Aconteceu.Escreveu);
            if (completou >= 0) FurarOEmail();
            return true;
        }

        private void PassarAtualizacao()
        {
            if (Atualizacao == null) return;
            var aberta = Atualizacao.Aberta;
            Atualizacao.Passo(Passo);
            if (!aberta && Atualizacao.Aberta)
            {
                Mesa.PerderAMao(); // nunca há ícone na mão aqui: janela e peça ficam onde estavam
                _diretor.Largar();
            }
            while (Atualizacao.TentarLer(out var acontecimento)) _diario.Contar(acontecimento);
        }

        private void PassarODia()
        {
            var n = _numeros.Sexta;
            if (_agenda.Chegou(Hora, Arremessos > 0 || Resolvidos > 0))
            {
                _agenda.Marcar(Hora);
                SortearCaosDoDia()?.Abrir();
            }
            if (!_saiu && Arremessos == 0 && Hora >= n.Feriado)
            {
                // O final 9 ainda não existe: a ala sai e volta, e os caos ficam.
                _saiu = true;
                _diario.Contar(Aconteceu.Feriado);
            }
            if (AlaFora && Hora >= n.VoltaDoFeriado)
            {
                _voltou = true;
                _diario.Contar(Aconteceu.FeriadoNaoVingou);
            }
            if (_avisosDeHora < n.AvisosDeHora.Count && Relogio >= n.AvisosDeHora[_avisosDeHora]) _diario.Contar(Aconteceu.DeuHora, valor: n.AvisosDeHora[_avisosDeHora++]);
            ConferirConsequencias();
            if (Hora < _proximaPergunta || AlaFora || AlaOffline) return;
            if (_perguntaNoAr) ToezimIgnorado++;
            _perguntaNoAr = true;
            _proximaPergunta = Hora + n.EntrePerguntas;
            _diario.Contar(Aconteceu.ToezimPerguntou);
        }

        private void PassarADistracao()
        {
            if (_distracao > 0) _distracao -= Passo;
            else if (_intervalo > 0) _intervalo -= Passo;
        }

        private void ContarOsAbertos()
        {
            CaosAbertos = 0;
            AlaOffline = AvisosAbafados = false;
            foreach (var caos in _caos)
            {
                if (!caos.Aberto) continue;
                CaosAbertos++;
                AlaOffline |= caos.DeixaAAlaOffline;
                AvisosAbafados |= caos.AbafaOsAvisos;
            }
        }

        // ---------------------------------------------------------------- o fim

        // Com peça, há final: às 18h, ou antes, se o computador travar com ela lá.
        private void FecharODia(bool travou)
        {
            var vencedora = Vencedora();
            if (vencedora == null)
            {
                Acabar(travou ? Desfecho.Derrota : Desfecho.Empate);
                return;
            }
            Final = vencedora.Final;
            ReceitaDoFinal = _receitas[vencedora.Indice];
            TravouEnviando = travou;
            Acabar(Desfecho.Final);
        }

        // A do e-mail; sem ela, a que está solta ou na mão e saiu por último, que entra na hora. A que ainda está saindo não conta.
        private Peca Vencedora()
        {
            var noEmail = Email.Vencedora();
            if (noEmail >= 0) return _pecas[noEmail];
            Peca ultima = null;
            foreach (var peca in _pecas)
                if (peca.Estado == EstadoDaPeca.Solta && (ultima == null || peca.Saida > ultima.Saida)) ultima = peca;
            if (ultima != null) Anexar(ultima);
            return ultima;
        }

        private void Acabar(Desfecho desfecho)
        {
            Desfecho = desfecho;
            Mesa.PerderAMao();
            _entrada.Clear();
            if (_perguntaNoAr) ToezimIgnorado++;
            _perguntaNoAr = false;
            if (desfecho == Desfecho.Empate || desfecho == Desfecho.Derrota && !_contexto.JaPerdeu) DarPista();
            _diario.Contar(Aconteceu.Acabou, valor: Final?.Id ?? 0);
        }

        // ---------------------------------------------------------------- o que a atualização pergunta

        bool ISituacaoDaSexta.IconeNaMaoOuNoAr => Mesa.IconeNaMaoOuNoAr;
        double ISituacaoDaSexta.DesdeOAcerto => Hora - _ultimoAcerto;
        double ISituacaoDaSexta.Travamento => _travamento.Valor;
        bool ISituacaoDaSexta.TelaApagada => false;
        bool ISituacaoDaSexta.Video => false;
        bool ISituacaoDaSexta.ArremessouAlgo => Arremessos > 0;
        bool ISituacaoDaSexta.Feriado => AlaFora;
        int ISituacaoDaSexta.FinalExtra => 0;
    }
}
