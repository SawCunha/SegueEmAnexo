using System;
using System.Collections.Generic;

namespace SegueEmAnexo
{
    /// <summary>
    /// A câmera da ala: decide onde cada um está e o que mostra. Regras em docs/design/camera-e-atualizacao.md, seção 1; números em camera.json.
    /// Cada pessoa tem uma base, que sai do que está durando, e no máximo uma reação curta por cima. Quem perde é descartado, e não espera a vez.
    /// </summary>
    public sealed partial class Ala
    {
        public const int Quantos = 7;
        public const string Parado = "parado", RepeteOUltimo = "repete", OlharCoisa = "coisa", OlharTela = "tela";

        private static readonly string[] Ids = { "seu-tiao", "toezim", "minino", "cidinha", "mimosa", "seu-geraldao", "cadeira-7" };
        private static readonly PontoDaAla ParaATela = new PontoDaAla(0f, 0.1f);

        /// <summary>Uma reação que dura, e desde quando.</summary>
        private sealed class Causa
        {
            public ReacaoDaAla Reacao;
            public bool Ativa, JaHouve;
            public double Inicio, Fim;
            public PontoDaAla Onde;
        }

        private readonly DadosDaCamera _dados;
        private readonly SorteioDoEnfeite _sorteio;
        private readonly PessoaNaAla[] _pessoas = new PessoaNaAla[Quantos];
        private readonly Causa[] _causas;
        private readonly ReacaoDaAla[] _curtas = new ReacaoDaAla[(int)MotivoDaAla.FimDaTarde + 1];
        private readonly double[] _ultimaVez = new double[(int)MotivoDaAla.FimDaTarde + 1];
        private readonly ReacaoDaAla[] _gestos, _viradas;
        private readonly float _maiorAtraso;

        private double _agora, _fimDaCorrente, _fimDaFumaca, _proximoGesto, _proximaVirada, _inicioDoFeriado;
        private ReacaoDaAla _corrente;
        private Pessoa _pior = Pessoa.Minino;
        private int _ultimoGesto = -1;
        private bool _comecou, _tvLigada, _juntouAsCoisas, _queimava, _feriado;

        public Ala(DadosDaCamera dados, SorteioDoEnfeite sorteio)
        {
            _dados = dados;
            _sorteio = sorteio;
            for (var i = 0; i < Quantos; i++)
            {
                _pessoas[i] = new PessoaNaAla((Pessoa)i, dados.Pessoas[(Pessoa)i]);
                _maiorAtraso = Math.Max(_maiorAtraso, _pessoas[i].Ficha.Atraso);
            }
            var causas = new List<Causa>();
            foreach (var reacao in dados.Reacoes)
                if (reacao.Curta) _curtas[(int)reacao.Quando] = reacao;
                else causas.Add(new Causa { Reacao = reacao });
            _causas = causas.ToArray();
            for (var i = 0; i < _ultimaVez.Length; i++) _ultimaVez[i] = double.NegativeInfinity;
            _gestos = ComoReacoes(dados.Gestos);
            _viradas = ComoReacoes(dados.Viradas);
        }

        public PessoaNaAla this[Pessoa quem] => _pessoas[(int)quem];

        // A sala.
        public CeuDaAla Ceu { get; private set; }
        public ArDaAla Ar { get; private set; }
        /// <summary>A sombra nos cantos, de 0 a 1.</summary>
        public float Escuro { get; private set; }
        /// <summary>Final 8: só os olhos aparecem.</summary>
        public bool Apagada { get; private set; }
        public bool PegandoFogo { get; private set; }
        /// <summary>A chama para no ar: atualização ou final 21.</summary>
        public bool ChamasPresas { get; private set; }
        /// <summary>Final 21: a chama se inclina para ouvir.</summary>
        public bool ChamasOuvindo { get; private set; }
        public bool PortaAberta { get; private set; }
        public bool TvLigada => _tvLigada;
        public bool Fumaca { get; private set; }
        public int DiasDoTiao { get; private set; }
        /// <summary>Depois do final 23, com ele fora: cadeira vazia e pratinho de bolo.</summary>
        public bool CadeiraVazia { get; private set; }
        /// <summary>Sobe a cada vez que o quadro da parede leva um tranco.</summary>
        public int Balancos { get; private set; }

        public static string IdDe(Pessoa quem) => Ids[(int)quem];

        internal static bool TentarPessoa(string id, out Pessoa quem)
        {
            var i = Array.IndexOf(Ids, id);
            quem = (Pessoa)Math.Max(i, 0);
            return i >= 0;
        }

        /// <summary>Anda um passo. A fila é a dos acontecimentos deste mesmo passo; pode ser null.</summary>
        public void Passar(float dt, SituacaoDaAla situacao, List<AcontecimentoDaAla> fila)
        {
            _agora += dt;
            AtualizarCausas(situacao);
            for (var i = 0; i < Quantos; i++) Levar(_pessoas[i], situacao, dt);
            if (!_comecou)
            {
                _tvLigada = situacao.TvLigada; // a sexta que já começa com o jogo na TV não vira a cabeça de ninguém
                _proximoGesto = _agora + _sorteio.Entre(_dados.Tempos.GestoDe, _dados.Tempos.GestoAte);
                _proximaVirada = _agora + _sorteio.Entre(_dados.Tempos.ViradaDe, _dados.Tempos.ViradaAte);
                _comecou = true;
            }
            if (fila != null)
                for (var i = 0; i < fila.Count; i++) Acontecer(fila[i]);
            if (situacao.TvLigada && !_tvLigada) Disparar(_curtas[(int)MotivoDaAla.JogoNaTv], default);
            _tvLigada = situacao.TvLigada;
            // Uma vez só, na primeira folga depois das 17h.
            if (!_juntouAsCoisas && situacao.Hora >= _dados.Tempos.HoraDeJuntar && situacao.Hora < _dados.Tempos.HoraDeEncarar && EstaCalma())
                _juntouAsCoisas = Disparar(_curtas[(int)MotivoDaAla.FimDaTarde], default);
            for (var i = 0; i < Quantos; i++) Resolver(_pessoas[i], dt);
            PassarOTempo();
            for (var i = 0; i < Quantos; i++) _pessoas[i].Olhar = ParaOndeOlha(_pessoas[i], situacao);
            ArrumarASala(situacao);
        }

        // ---------------------------------------------------------------- o que dura

        private void AtualizarCausas(SituacaoDaAla s)
        {
            foreach (var causa in _causas)
            {
                var vale = Vale(causa.Reacao.Quando, s);
                if (vale)
                {
                    if (!causa.Ativa)
                    {
                        // Se quem é lento ainda está vendo a anterior, para ele é a mesma.
                        if (!causa.JaHouve || _agora >= causa.Fim + _maiorAtraso) causa.Inicio = _comecou ? _agora : _agora - _maiorAtraso;
                        if (causa.Reacao.Aflige) GuardarOPior(causa.Reacao);
                    }
                    causa.JaHouve = true;
                    causa.Onde = causa.Reacao.Quando == MotivoDaAla.FogoPerto ? s.OndeQueima : s.OndeVoa;
                }
                else if (causa.Ativa) causa.Fim = _agora + causa.Reacao.Sobra;
                causa.Ativa = vale;
            }
        }

        private bool Vale(MotivoDaAla motivo, SituacaoDaAla s) => motivo switch
        {
            MotivoDaAla.Travou60 => s.Travamento >= _dados.Tempos.Travou60,
            MotivoDaAla.Travou85 => s.Travamento >= _dados.Tempos.Travou85,
            MotivoDaAla.DezParaAsSeis => s.Hora >= _dados.Tempos.HoraDeEncarar,
            MotivoDaAla.IconeNoAr => s.IconeNoAr,
            MotivoDaAla.ChefePuxa => s.ChefePuxando,
            MotivoDaAla.FogoPerto => s.Fogo != FogoDaAla.Longe,
            MotivoDaAla.TelaApagada => s.TelaApagada,
            MotivoDaAla.Uaindows => s.Atualizando == SistemaAtualizando.Uaindows,
            MotivoDaAla.Queijintosh => s.Atualizando == SistemaAtualizando.Queijintosh,
            MotivoDaAla.Trenux => s.Atualizando == SistemaAtualizando.Trenux,
            MotivoDaAla.Final9 => s.Final == 9,
            MotivoDaAla.Final21 => s.Final == 21,
            MotivoDaAla.Final22 => s.Final == 22,
            MotivoDaAla.Final23 => s.Final == 23,
            MotivoDaAla.Final24 => s.Final == 24 && s.NaMesa(Pessoa.Cadeira7),
            MotivoDaAla.Final25 => s.Final == 25,
            _ => false
        };

        /// <summary>A causa mais forte para esta pessoa, contando o atraso dela. No empate, a mais nova.</summary>
        private Causa BaseDe(PessoaNaAla p, out FaseDaReacao fase, out string pose)
        {
            Causa melhor = null;
            fase = null;
            pose = null;
            foreach (var causa in _causas)
            {
                var desde = causa.Inicio + p.Ficha.Atraso;
                if (!causa.JaHouve || _agora < desde || !causa.Ativa && _agora >= causa.Fim + p.Ficha.Atraso) continue;
                if (melhor != null && (causa.Reacao.Prioridade < melhor.Reacao.Prioridade || causa.Reacao.Prioridade == melhor.Reacao.Prioridade && causa.Inicio <= melhor.Inicio)) continue;
                var estaFase = FaseEm(causa.Reacao, (float)(_agora - desde));
                var papel = Papel(estaFase, p, PuxaAgora(causa.Reacao, p.Quem));
                if (papel == null) continue;
                melhor = causa;
                fase = estaFase;
                pose = papel;
            }
            return melhor;
        }

        // ---------------------------------------------------------------- o que acontece

        private void Acontecer(AcontecimentoDaAla fato)
        {
            if (fato.Motivo == MotivoDaAla.Perguntou) DarUmPassoAtras();
            else Disparar(_curtas[(int)fato.Motivo], fato.Onde);
        }

        /// <returns>Falso se a reação foi descartada: descanso, outra mais forte na câmera ou protagonista ocupado.</returns>
        private bool Disparar(ReacaoDaAla reacao, PontoDaAla onde)
        {
            var motivo = (int)reacao.Quando;
            if (_agora - _ultimaVez[motivo] < _dados.Tempos.Descanso) return false;
            if (_corrente != null && _agora < _fimDaCorrente && _corrente.Prioridade > reacao.Prioridade) return false;
            int protagonistas = 0, livres = 0;
            foreach (var p in _pessoas)
            {
                p.Puxa = PuxaAgora(reacao, p.Quem);
                if (!p.Puxa || p.Lugar != LugarDaPessoa.NaCamera) continue;
                protagonistas++;
                var causa = BaseDe(p, out _, out _);
                if (causa == null || causa.Reacao.Prioridade <= reacao.Prioridade) livres++;
            }
            if (protagonistas > 0 && livres == 0) return false;

            _ultimaVez[motivo] = _agora;
            _corrente = reacao;
            _fimDaCorrente = _agora + reacao.Duracao();
            if (reacao.Aflige) GuardarOPior(reacao);
            if (reacao.Balanca) Balancos++;
            var vez = 0;
            foreach (var p in _pessoas)
            {
                // Quem não entra nesta larga a anterior: a câmera tem uma reação por vez.
                p.Reacao = null;
                var pose = Papel(reacao.Fases[0], p, p.Puxa);
                var entra = pose != null && p.Lugar == LugarDaPessoa.NaCamera && !p.Andando;
                if (entra) Comecar(p, reacao, onde, p.Puxa ? 0f : reacao.UmDeCadaVez * ++vez);
                if (reacao.Quando != MotivoDaAla.DejaVu) p.UltimoGesto = entra ? pose : Parado;
            }
            return true;
        }

        private void Comecar(PessoaNaAla p, ReacaoDaAla reacao, PontoDaAla onde, float espera)
        {
            p.Reacao = reacao;
            p.Onde = onde;
            p.Inicio = _agora + p.Ficha.Atraso + espera;
        }

        private void Resolver(PessoaNaAla p, float dt)
        {
            if (p.Lugar != LugarDaPessoa.NaCamera || p.Andando)
            {
                p.Reacao = null;
                Por(p, p.Lugar == LugarDaPessoa.NaCamera ? Parado : null, 0, false, dt);
                return;
            }
            var causa = BaseDe(p, out var fase, out var pose);
            var prioridade = causa?.Reacao.Prioridade ?? 0;
            p.Puxa = causa != null && PuxaAgora(causa.Reacao, p.Quem);
            // Quem chega no meio de uma reação mais forte dos outros espera para fazer a sua cena.
            if (p.Reacao == null && _agora < _fimDaCorrente && prioridade < _corrente.Prioridade && pose != null && _dados.Poses[p.Quem][pose].Grande) pose = Parado;
            _faseDe[(int)p.Quem] = fase;
            _ondeDe[(int)p.Quem] = causa?.Onde ?? default;

            var tempo = p.Reacao == null ? -1f : (float)(_agora - p.Inicio);
            if (tempo >= 0f)
            {
                var curta = p.Reacao;
                var perdeu = causa != null && (prioridade > curta.Prioridade || prioridade == curta.Prioridade && causa.Inicio + p.Ficha.Atraso > p.Inicio);
                if (perdeu || tempo >= curta.Duracao()) p.Reacao = null; // descartada: não volta quando a outra acabar
                else
                {
                    var puxa = PuxaAgora(curta, p.Quem);
                    var faseCurta = FaseEm(curta, tempo);
                    var papel = Papel(faseCurta, p, puxa);
                    if (papel != null)
                    {
                        pose = papel == RepeteOUltimo ? p.UltimoGesto : papel;
                        prioridade = curta.Prioridade;
                        p.Puxa = puxa;
                        _faseDe[(int)p.Quem] = faseCurta;
                        _ondeDe[(int)p.Quem] = p.Onde;
                    }
                }
            }
            Por(p, pose ?? Parado, prioridade, _faseDe[(int)p.Quem]?.Imovel ?? false, dt);
        }

        private readonly FaseDaReacao[] _faseDe = new FaseDaReacao[Quantos];
        private readonly PontoDaAla[] _ondeDe = new PontoDaAla[Quantos];

        private static void Por(PessoaNaAla p, string pose, int prioridade, bool imovel, float dt)
        {
            p.TempoNaPose = pose == p.Pose ? p.TempoNaPose + dt : 0f;
            p.Pose = pose;
            p.Prioridade = prioridade;
            p.Imovel = imovel;
        }

        // ---------------------------------------------------------------- quem faz o quê

        private static FaseDaReacao FaseEm(ReacaoDaAla reacao, float tempo)
        {
            var fases = reacao.Fases;
            if (reacao.Repete) tempo %= reacao.Duracao();
            for (var i = 0; i < fases.Count - 1; i++)
            {
                if (tempo < fases[i].Dura) return fases[i];
                tempo -= fases[i].Dura;
            }
            return fases[fases.Count - 1];
        }

        private static string Papel(FaseDaReacao fase, PessoaNaAla p, bool puxa)
        {
            if (fase.Poses != null && fase.Poses.TryGetValue(p.Quem, out var pose)) return pose;
            if (puxa && fase.Puxa != null) return fase.Puxa;
            return p.Ficha.Indiferente ? null : fase.Outros;
        }

        private bool PuxaAgora(ReacaoDaAla reacao, Pessoa quem)
        {
            if (reacao.PuxaOPior) return quem == OPior();
            if (reacao.Puxa == null) return false;
            foreach (var p in reacao.Puxa)
                if (p == quem) return true;
            if (reacao.Reserva != quem) return false;
            foreach (var p in reacao.Puxa)
                if (this[p].Lugar == LugarDaPessoa.NaCamera) return false;
            return true;
        }

        private void GuardarOPior(ReacaoDaAla reacao)
        {
            foreach (var p in _pessoas)
            {
                if (p.Lugar != LugarDaPessoa.NaCamera || !PuxaAgora(reacao, p.Quem)) continue;
                _pior = p.Quem;
                if (p.Quem == reacao.Puxa[0]) return;
            }
        }

        // O Minino e o Tõezim são os dois que se afligem; se um saiu da câmera, sobra o outro.
        private Pessoa OPior() => this[_pior].Lugar == LugarDaPessoa.NaCamera ? _pior : _pior == Pessoa.Minino ? Pessoa.Toezim : Pessoa.Minino;

        // ---------------------------------------------------------------- nada acontece

        private bool EstaCalma()
        {
            foreach (var p in _pessoas)
                if (p.Lugar == LugarDaPessoa.NaCamera && (p.Prioridade > 0 || p.Reacao != null || p.Andando)) return false;
            return true;
        }

        private void PassarOTempo()
        {
            if (_agora >= _proximoGesto)
            {
                _proximoGesto = _agora + _sorteio.Entre(_dados.Tempos.GestoDe, _dados.Tempos.GestoAte);
                if (EstaCalma()) FazerUmGesto(_gestos, true);
            }
            if (_agora >= _proximaVirada)
            {
                _proximaVirada = _agora + _sorteio.Entre(_dados.Tempos.ViradaDe, _dados.Tempos.ViradaAte);
                if (EstaCalma()) FazerUmGesto(_viradas, false);
            }
        }

        private void FazerUmGesto(ReacaoDaAla[] gestos, bool semRepetir)
        {
            // A partir de um sorteado, o primeiro que dá: a pessoa precisa estar na câmera, e não vale o mesmo gesto duas vezes seguidas.
            var primeiro = _sorteio.Ate(gestos.Length);
            for (var i = 0; i < gestos.Length; i++)
            {
                var qual = (primeiro + i) % gestos.Length;
                var p = this[gestos[qual].Puxa[0]];
                if (p.Lugar != LugarDaPessoa.NaCamera || semRepetir && qual == _ultimoGesto) continue;
                if (semRepetir) _ultimoGesto = qual;
                Comecar(p, gestos[qual], default, -p.Ficha.Atraso); // o gesto é dele: não há o que demorar a entender
                return;
            }
        }

        private static ReacaoDaAla[] ComoReacoes(List<GestoDaAla> gestos)
        {
            var reacoes = new ReacaoDaAla[gestos.Count];
            for (var i = 0; i < reacoes.Length; i++)
                reacoes[i] = new ReacaoDaAla
                {
                    Puxa = new List<Pessoa> { gestos[i].Quem },
                    Fases = new List<FaseDaReacao> { new FaseDaReacao { Dura = gestos[i].Dura, Puxa = gestos[i].Pose } }
                };
            return reacoes;
        }
    }
}
