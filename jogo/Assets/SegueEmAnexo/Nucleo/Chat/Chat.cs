using System;
using System.Collections.Generic;

namespace SegueEmAnexo
{
    /// <summary>Uma linha do chat, já com o texto como aparece.</summary>
    public sealed class Mensagem
    {
        public string Id { get; internal set; }
        public PessoaDoChat Quem { get; internal set; }
        public string Texto { get; internal set; }
        /// <summary>O Tõezim perguntando: a janela a destaca.</summary>
        public bool Pergunta { get; internal set; }
    }

    /// <summary>
    /// A conversa da ala durante uma sexta. Ouve os acontecimentos e olha o estado; só a resposta ao Tõezim volta para a sexta. Uma fala por
    /// vez: quem quer falar espera a vez no próprio baralho, o mais importante sai primeiro, e o que passou da validade é descartado.
    /// A exceção é a resposta do jogador, que sai no clique, e a reação do Tõezim a ela, que ninguém passa na frente.
    /// O sorteio é o do enfeite, à parte: nada daqui muda uma regra.
    /// </summary>
    public sealed class Chat
    {
        private const string Primeira = "abertura.primeira", DoGeraldao = "abertura.geraldao", DaAla = "abertura.ala";
        private const string Pergunta = "toezim.primeira", Insiste = "toezim.insiste", Respondeu = "toezim.respondeu";
        /// <summary>O baralho do que o jogador diz, e quem o diz.</summary>
        internal const string Responde = "jogador.responde", Jogador = "jogador";
        private const string Errou = "errou", Acertou = "acertou", Tabela = "tabela", Muitos = "muitos", Grito = "grito.";
        private const string Ignorado = "ignorado.", Travando = "ignorado.travamento";
        private const string Saida = "feriado.saida", Volta = "feriado.volta", FimDoDia = "fim-do-dia", DejaVu = "deja-vu", DoTiao = "deja-vu.tiao";
        private const ulong Enfeite = 0x5E60_C4A7_18_00UL;

        /// <summary>Os baralhos que o código chama pelo nome.</summary>
        internal static readonly string[] Precisa = { Primeira, DoGeraldao, DaAla, Pergunta, Insiste, Responde, Respondeu, Errou, Acertou, Tabela, Muitos, Travando, Saida, Volta, FimDoDia, DejaVu, DoTiao };

        /// <summary>Um baralho nesta sexta: se quer falar, até quando espera, e desde quando pode de novo.</summary>
        private sealed class Vez
        {
            public BaralhoDeFalas Baralho;
            public double Ate, PodeDesde;
        }

        private readonly DadosDoChat _dados;
        private readonly NumerosDoChat _n;
        private readonly Sexta _sexta;
        private readonly MemoriaDoChat _memoria;
        private readonly Sorteio _sorteio;
        private readonly Vez[] _vezes;
        private readonly Vez[] _doCaos; // na ordem de Sexta.TodosOsCaos; null em quem não é assunto
        private readonly float[] _proximoDoCaos;
        private readonly Vez _travando, _tiao;
        private readonly List<Mensagem> _mensagens;
        private double _agora, _livre, _proximoTravamento;
        private double _reage = -1; // quando o Tõezim termina de digitar a reação; negativo: não há resposta sem reação
        private int _faltaAbrir, _doFim;
        private bool _abriu, _perguntou;
        private TextoDaAtualizacao _daAtualizacao;

        /// <param name="memoria">A do save: a sexta a muda, e ela só é guardada no fim. Ver <see cref="SextaNoSave.Falas"/>.</param>
        public Chat(DadosDoChat dados, Sexta sexta, MemoriaDoChat memoria)
        {
            _dados = dados;
            _n = dados.Numeros;
            _sexta = sexta;
            _memoria = memoria;
            _sorteio = new Sorteio(sexta.Contexto.Semente ^ Enfeite);
            _mensagens = new List<Mensagem>(_n.Guarda + 1);
            _vezes = new Vez[dados.Baralhos.Count];
            for (var i = 0; i < _vezes.Length; i++) _vezes[i] = new Vez { Baralho = dados.Baralhos[i] };
            _doCaos = new Vez[sexta.TodosOsCaos.Count];
            _proximoDoCaos = new float[_doCaos.Length];
            for (var i = 0; i < _doCaos.Length; i++)
            {
                var caos = sexta.TodosOsCaos[i];
                _doCaos[i] = Achar(Ignorado + caos.Id) ?? Achar(Ignorado + caos.Dados.Familia);
            }
            _travando = Achar(Travando);
            _tiao = Achar(DoTiao);
            _livre = _n.Comeca;
            _faltaAbrir = dados.Baralho(Primeira).Falas.Count;
        }

        /// <summary>Da mais antiga para a mais nova.</summary>
        public IReadOnlyList<Mensagem> Mensagens => _mensagens;
        /// <summary>Quantas já saíram: muda a cada fala nova.</summary>
        public int Versao { get; private set; }
        /// <summary>A pergunta do Tõezim está na tela e ainda espera um clique.</summary>
        public bool PodeResponder => _perguntou && _sexta.ToezimEspera && !_sexta.AlaFora && !_sexta.AlaOffline;

        private bool PrimeiraSexta => _sexta.Contexto.Numero == 1;

        /// <summary>Clicou para responder ao Tõezim: a fala do jogador sai já, e a reação dele, depois de digitar. Ele esqueceu o que era.</summary>
        public void Responder()
        {
            if (!PodeResponder || _sexta.Pausada || _sexta.Acabou) return;
            _sexta.ResponderToezim();
            _perguntou = false;
            Comprar(Responde);
            _reage = _agora + _n.Digitando;
        }

        /// <summary>Uma vez depois de cada <see cref="Sexta.Passar"/>.</summary>
        public void Passar(float segundos)
        {
            if (_sexta.Pausada) return;
            if (_sexta.Acabou)
            {
                if (_reage >= 0 && !_sexta.AlaOffline) Reagir(); // o dia acabou com ele digitando: sai agora, ou nunca
                return;
            }
            _agora += Math.Min(segundos, Sexta.MaiorQuadro);
            Abrir();
            var acontecimentos = _sexta.Acontecimentos;
            for (var i = 0; i < acontecimentos.Count; i++) Ouvir(acontecimentos[i]);
            if (!_sexta.AlaFora) OlharEmVolta();
            if (_sexta.AlaOffline) Calar();
            else if (_reage < 0)
            {
                if (_agora >= _livre) Falar();
            }
            else if (_agora >= _reage) Reagir(); // nem o silêncio do fim do dia o cala: é a resposta ao clique
        }

        private void Reagir()
        {
            _reage = -1;
            Comprar(Respondeu);
        }

        private void Comprar(string baralho)
        {
            var fala = _memoria.Comprar(Achar(baralho).Baralho, _sorteio);
            Publicar(fala.Id, fala.Quem, fala.Texto, false);
        }

        private void Calar()
        {
            foreach (var vez in _vezes) vez.Ate = 0;
        }

        private Vez Achar(string id)
        {
            foreach (var vez in _vezes)
                if (vez.Baralho.Id == id) return vez;
            return null;
        }

        // ---------------------------------------------------------------- quem quer falar

        private void Abrir()
        {
            if (_abriu) return;
            _abriu = true;
            Pedir(Achar(PrimeiraSexta ? Primeira : DoGeraldao));
            if (!PrimeiraSexta) Pedir(Achar(DaAla));
        }

        private void Ouvir(in Acontecimento a)
        {
            switch (a.Tipo)
            {
                case Aconteceu.ToezimPerguntou:
                    var estreia = _sexta.Hora < _sexta.Dados.Numeros.Sexta.EntrePerguntas;
                    _perguntou = false;
                    Pedir(Achar(estreia ? Pergunta : Insiste));
                    break;
                case Aconteceu.Arremessou:
                    if (_sexta.Arremessos >= _n.MuitosArremessos) Pedir(Achar(Muitos));
                    break;
                case Aconteceu.Errou:
                    Pedir(Achar(Errou));
                    break;
                case Aconteceu.Acertou:
                    Pedir(DoArremesso(a) ?? Achar(a.Valor > 0 ? Tabela : Acertou));
                    break;
                case Aconteceu.Gritou:
                    Pedir(Achar(Grito + a.Alvo));
                    break;
                case Aconteceu.Reprise:
                    Pedir(Achar(DejaVu));
                    Pedir(_tiao);
                    break;
                case Aconteceu.Feriado:
                    Calar(); // quem ia falar já saiu pela porta
                    Pedir(Achar(Saida));
                    break;
                case Aconteceu.FeriadoNaoVingou:
                    Pedir(Achar(Volta));
                    break;
                case Aconteceu.Atualizacao:
                    if (a.DaAtualizacao.Tipo == TipoDeAcontecimento.FalouNoChat) _daAtualizacao = a.DaAtualizacao.Fala;
                    break;
            }
        }

        private Vez DoArremesso(in Acontecimento a)
        {
            foreach (var vez in _vezes)
            {
                var b = vez.Baralho;
                if (b.Icone == null || b.Icone != a.Icone) continue;
                if (b.Alvo == a.Alvo || b.Alvo == Alvo.JanelaEmChamas && EmChamas(a.Alvo)) return vez;
            }
            return null;
        }

        private bool EmChamas(string id)
        {
            foreach (var janela in _sexta.Mesa.TodasAsJanelas)
                if (janela.EmChamas && janela.Id == id) return true;
            return false;
        }

        private void OlharEmVolta()
        {
            for (var i = 0; i < _doCaos.Length; i++)
            {
                var caos = _sexta.TodosOsCaos[i];
                var baralho = _doCaos[i]?.Baralho;
                if (!caos.Aberto) _proximoDoCaos[i] = baralho?.Ignorado > 0 ? baralho.Ignorado : _n.Ignorado;
                else if (caos.AbertoHa >= _proximoDoCaos[i])
                {
                    _proximoDoCaos[i] += baralho?.OutraVez > 0 ? baralho.OutraVez : _n.OutraVezIgnorado;
                    if (_doCaos[i] != null) Pedir(_doCaos[i]);
                }
            }
            if (_sexta.Travamento >= _n.TravamentoAlto && _agora >= _proximoTravamento)
            {
                _proximoTravamento = _agora + _n.OutraVezTravamento;
                Pedir(_travando);
            }
            if (_doFim >= _n.FimDoDia.Count || _sexta.Relogio < _n.FimDoDia[_doFim]) return;
            _doFim++;
            Pedir(Achar(FimDoDia));
        }

        private void Pedir(Vez vez)
        {
            if (vez == null || _agora < vez.PodeDesde) return;
            var b = vez.Baralho;
            if (_sexta.AlaFora && b.Id != Saida) return;
            if (b.Chance < 1 && _sorteio.Fracao() >= b.Chance) return;
            vez.Ate = _agora + b.Validade;
        }

        // ---------------------------------------------------------------- a fala

        private void Falar()
        {
            if (_sexta.Relogio >= _n.CalaNoFim) return;
            if (_daAtualizacao != null)
            {
                Publicar(_daAtualizacao.Id, _daAtualizacao.Quem, _daAtualizacao.Texto, false);
                _daAtualizacao = null;
                return;
            }
            Vez melhor = null;
            foreach (var vez in _vezes)
                if (vez.Ate > _agora && (melhor == null || vez.Baralho.Prioridade > melhor.Baralho.Prioridade)) melhor = vez;
            if (melhor == null) return;
            var b = melhor.Baralho;
            melhor.Ate = 0;
            melhor.PodeDesde = _agora + b.Descanso;
            var fala = _memoria.Comprar(b, _sorteio);
            var pergunta = b.Id == Pergunta || b.Id == Insiste;
            if (pergunta) _perguntou = true;
            Publicar(fala.Id, fala.Quem, fala.Texto, pergunta);
            if (b.Id == Primeira && --_faltaAbrir > 0) Pedir(melhor);
        }

        private void Publicar(string id, string quem, string texto, bool pergunta)
        {
            var pessoa = _dados.Pessoa(quem) ?? new PessoaDoChat { Id = quem, Nome = quem };
            if (pessoa.Id == _sexta.QuemGrita) texto = texto.ToUpperInvariant();
            _mensagens.Add(new Mensagem { Id = id, Quem = pessoa, Texto = texto, Pergunta = pergunta });
            if (_mensagens.Count > _n.Guarda) _mensagens.RemoveAt(0);
            _livre = _agora + _n.Respiro + texto.Length * _n.PorLetra;
            Versao++;
        }
    }
}
