using System;
using System.Collections.Generic;

namespace SegueEmAnexo
{
    /// <summary>Um som para tocar agora, uma vez.</summary>
    public readonly struct PedidoDeSom
    {
        public readonly ModeloDeSom Som;
        public readonly string Arquivo;
        public readonly float Tom;

        public PedidoDeSom(ModeloDeSom som, string arquivo, float tom)
        {
            Som = som;
            Arquivo = arquivo;
            Tom = tom;
        }
    }

    /// <summary>Os sons que ficam ligados durante a sexta.</summary>
    public enum Laco { Expediente, Acumulo, Pane, Feriado, Ventoinha, Fogo, Alarme, Puxao, Uaindows, Queijintosh, Trenux }

    /// <summary>
    /// Decide o que a sexta toca: um pedido por acontecimento, com variação que não repete a última e sem rajada, e o nível de cada laço.
    /// Não sabe tocar: quem toca é a Unity. O sorteio é o do enfeite.
    /// </summary>
    public sealed class EscolhaDeSons
    {
        public static readonly int Lacos = Enum.GetValues(typeof(Laco)).Length;
        private static readonly string[] Nomes =
        {
            "musica_partida_1_expediente", "musica_partida_2_acumulo", "musica_partida_3_pane", "feriado_ambiente", "ventoinha", "fogo", "alarme_2", "puxao_laco",
            "uaindows_andamento", "queijintosh_andamento", "trenux_andamento"
        };
        private static readonly string[] Inicios = { "uaindows_inicio", "queijintosh_inicio", "trenux_inicio" };
        private static readonly string[] Recusas = { "uaindows_recusada", "queijintosh_recusada", "trenux_recusada" };
        private static readonly string[] Aceites = { "uaindows_aceita", "queijintosh_aceita", "trenux_aceita" };

        private sealed class Memoria
        {
            public ModeloDeSom Som;
            public int Ultima = -1;
            public float Entre, Tom;
            public double Desde = double.NegativeInfinity;
        }

        private readonly Mixagem _m;
        private readonly DadosDasInterrupcoes _interrupcoes;
        private readonly Sorteio _sorteio;
        private readonly Dictionary<string, Memoria> _memorias = new Dictionary<string, Memoria>();
        private readonly List<PedidoDeSom> _pedidos = new List<PedidoDeSom>(8);
        private readonly float[] _nivel = new float[Lacos], _alvo = new float[Lacos];
        private double _agora, _proximoAlarme, _proximaMuda;
        private int _figurinhas, _somDaInterrupcao;
        private bool _desligando, _senhaAceita;

        /// <summary>Sem os dados das interrupções leves, elas ficam mudas.</summary>
        public EscolhaDeSons(CatalogoDeSons sons, Mixagem mixagem, ulong semente, DadosDasInterrupcoes interrupcoes = null)
        {
            _m = mixagem;
            _interrupcoes = interrupcoes;
            _sorteio = new Sorteio(~semente);
            foreach (var som in sons.Todos)
                _memorias.Add(som.Nome, new Memoria
                {
                    Som = som,
                    Entre = mixagem.EntreIguais.TryGetValue(som.Nome, out var entre) ? entre : mixagem.EntreIguais[""],
                    Tom = mixagem.Tom.TryGetValue(som.Nome, out var tom) ? tom : 0
                });
        }

        /// <summary>O que começa neste quadro. O próximo <see cref="Passar"/> apaga a lista.</summary>
        public IReadOnlyList<PedidoDeSom> Pedidos => _pedidos;
        public static string NomeDo(Laco laco) => Nomes[(int)laco];
        /// <summary>De 0 a 1, antes do volume do som e das Opções.</summary>
        public float Nivel(Laco laco) => _nivel[(int)laco];
        public float TomDaVentoinha { get; private set; } = 1;
        /// <summary>Tudo parou e nada mais vai soar.</summary>
        public bool Calada
        {
            get
            {
                foreach (var nivel in _nivel)
                    if (nivel > 0) return false;
                return true;
            }
        }

        /// <summary>Uma vez depois de cada <see cref="Sexta.Passar"/>. Continue chamando depois do fim, até <see cref="Calada"/>: os laços saem aos poucos.</summary>
        public void Passar(Sexta sexta, float segundos)
        {
            _pedidos.Clear();
            if (sexta.Pausada) return;
            _agora += segundos;
            if (!sexta.Acabou || !_desligando)
            {
                var acontecimentos = sexta.Acontecimentos;
                for (var i = 0; i < acontecimentos.Count; i++) Ouvir(sexta, acontecimentos[i]);
            }
            if (sexta.Acabou) Desligar();
            else
            {
                ContarFigurinhas(sexta);
                AcompanharInterrupcao(sexta.Interrupcao);
                Mirar(sexta);
            }
            Andar(sexta, segundos);
        }

        /// <summary>A partida foi largada: tudo sai aos poucos.</summary>
        public void Encerrar(float segundos)
        {
            _pedidos.Clear();
            Array.Clear(_alvo, 0, _alvo.Length);
            for (var i = 0; i < _nivel.Length; i++) _nivel[i] = Ir(_nivel[i], 0, segundos / _m.EntradaDoLaco);
        }

        // ---------------------------------------------------------------- um som por acontecimento

        private void Ouvir(Sexta sexta, in Acontecimento a)
        {
            switch (a.Tipo)
            {
                case Aconteceu.Pegou: Pedir("pegar"); break;
                case Aconteceu.NaoServiu: Pedir("soltar"); break;
                case Aconteceu.Distraiu: Pedir("soltar"); break;
                case Aconteceu.Arremessou: Pedir("arremessar"); break;
                case Aconteceu.Quicou: Pedir("quicar"); break;
                case Aconteceu.Acertou: Pedir("acertar"); break;
                case Aconteceu.Errou: Pedir("errar"); break;
                case Aconteceu.CaosAbriu: Pedir(EhDoChefe(sexta, a.Caos) ? "puxao_comeca" : "aviso"); break;
                case Aconteceu.JanelaAbriu: Pedir("aviso"); break;
                case Aconteceu.Resolveu: Pedir("caos_resolvido"); break;
                case Aconteceu.Escreveu: Pedir("tecla"); break;
                case Aconteceu.CliqueInutil:
                case Aconteceu.TardeDemais: Pedir("ui_erro"); break;
                case Aconteceu.NaoEscreveu:
                    if (sexta.Email.PorEscrever == 0 || _agora < _proximaMuda) break; // com o texto pronto, continuar teclando não é erro
                    _proximaMuda = _agora + _m.EntreTeclasMudas;
                    Pedir("ui_erro");
                    break;
                case Aconteceu.Colou: Pedir("figurinha"); break;
                case Aconteceu.Consequencia: Pedir("aviso"); break;
                case Aconteceu.Reprise: Pedir("deja_vu"); break;
                case Aconteceu.PecaSaiu: Pedir("aviso"); break;
                case Aconteceu.PecaNoEmail:
                case Aconteceu.AssuntoMudou: Pedir("peca_encaixa"); break;
                case Aconteceu.AjudaSubiu: Pedir("aviso"); break;
                case Aconteceu.ChefeDesistiu: Pedir("chefe_resmunga"); break;
                case Aconteceu.PecaPerdida: Pedir("errar"); break;
                case Aconteceu.Atualizacao: Ouvir(a.DaAtualizacao); break;
                case Aconteceu.Interrompeu: _somDaInterrupcao = 0; break;
                case Aconteceu.InterrupcaoAcabou:
                    if (a.Valor > 0 && _interrupcoes?.De(a.Alvo)?.SomDoClique is string clique) Pedir(clique);
                    break;
                case Aconteceu.Acabou:
                    if (!Desligou(sexta)) Pedir("hora_18h");
                    break;
            }
        }

        private void Ouvir(in AcontecimentoDaAtualizacao a)
        {
            switch (a.Tipo)
            {
                case TipoDeAcontecimento.Avisou: Pedir("aviso"); break;
                case TipoDeAcontecimento.Abriu:
                    _senhaAceita = false;
                    Pedir(Inicios[(int)a.Qual.Sistema]);
                    break;
                case TipoDeAcontecimento.Recusou: Pedir(Recusas[(int)a.Qual.Sistema]); break;
                case TipoDeAcontecimento.Aceitou:
                    _senhaAceita = true;
                    Pedir(Aceites[(int)a.Qual.Sistema]);
                    break;
                case TipoDeAcontecimento.Fechou:
                    if (!_senhaAceita) Pedir(Aceites[(int)a.Qual.Sistema]); // a barra encheu
                    break;
            }
        }

        private static bool EhDoChefe(Sexta sexta, string id)
        {
            foreach (var caos in sexta.TodosOsCaos)
                if (caos.Id == id) return caos is CaosDoChefe;
            return false;
        }

        // As figurinhas não viram acontecimento, de tantas: aqui só interessa que chegou mais. Numa chuva grossa, uma em cada tantas soa.
        private void ContarFigurinhas(Sexta sexta)
        {
            var quantas = 0;
            for (var i = 0; i < sexta.TodosOsCaos.Count; i++) // percorrer com foreach criaria memória
                if (sexta.TodosOsCaos[i] is CaosDeChuva { Aberto: true } chuva) quantas += (int)(chuva.Quantidade / Math.Max(1, chuva.Dados.PorSegundo / _m.CaemPorSegundo));
            if (quantas > _figurinhas) Pedir("figurinha");
            _figurinhas = quantas;
        }

        // Os sons de uma interrupção seguem o relógio dela: na pausa, esperam; se ela acaba antes, os que faltam não vêm.
        private void AcompanharInterrupcao(Interrupcao agora)
        {
            var sons = agora == null ? null : _interrupcoes?.De(agora.Id)?.Sons;
            if (sons == null) return;
            for (; _somDaInterrupcao < sons.Count && sons[_somDaInterrupcao].Em <= agora.Passou; _somDaInterrupcao++) Pedir(sons[_somDaInterrupcao].Som);
        }

        private void Pedir(string nome)
        {
            if (_pedidos.Count >= _m.PorQuadro || !_memorias.TryGetValue(nome, out var memoria) || _agora - memoria.Desde < memoria.Entre) return;
            memoria.Desde = _agora;
            var arquivos = memoria.Som.Arquivos;
            var qual = 0;
            if (arquivos.Count > 1)
            {
                qual = _sorteio.Inteiro(0, arquivos.Count - (memoria.Ultima < 0 ? 1 : 2));
                if (memoria.Ultima >= 0 && qual >= memoria.Ultima) qual++;
            }
            memoria.Ultima = qual;
            _pedidos.Add(new PedidoDeSom(memoria.Som, arquivos[qual], memoria.Tom <= 0 ? 1 : (float)_sorteio.Entre(1 - memoria.Tom, 1 + memoria.Tom)));
        }

        // ---------------------------------------------------------------- os laços

        private void Mirar(Sexta sexta)
        {
            var travamento = sexta.Travamento;
            var atualizacao = sexta.Atualizacao;
            var aberta = atualizacao != null && atualizacao.Aberta;
            var musica = sexta.AlaFora ? 0 : aberta ? _m.MusicaNaAtualizacao : sexta.AvisosAbafados ? _m.MusicaComBarulho : 1;
            Alvo(Laco.Expediente, musica);
            Alvo(Laco.Acumulo, musica * Parte(travamento, _m.Camada2));
            Alvo(Laco.Pane, musica * Parte(travamento, _m.Camada3));
            Alvo(Laco.Feriado, sexta.AlaFora ? 1 : 0);
            Alvo(Laco.Ventoinha, 1);
            TomDaVentoinha = _m.TomDaVentoinha[0] + (_m.TomDaVentoinha[1] - _m.TomDaVentoinha[0]) * travamento / 100;

            var chamas = 0;
            foreach (var janela in sexta.Mesa.TodasAsJanelas)
                if (janela.EmChamas) chamas++;
            var puxando = false;
            for (var i = 0; i < sexta.TodosOsCaos.Count; i++)
                if (sexta.TodosOsCaos[i] is CaosDoChefe { Aberto: true }) puxando = true;
            Alvo(Laco.Fogo, aberta || chamas == 0 ? 0 : Math.Min(1, _m.Fogo + _m.PorJanela * (chamas - 1)));
            Alvo(Laco.Puxao, aberta || !puxando ? 0 : 1);
            Alvo(Laco.Alarme, aberta || sexta.AvisosAbafados || travamento < _m.Alarme2 ? 0 : 1);
            for (var i = 0; i < Inicios.Length; i++) Alvo(Laco.Uaindows + i, aberta && (int)atualizacao.Atual.Sistema == i ? 1 : 0);

            if (aberta || sexta.AvisosAbafados || travamento < _m.Alarme1 || travamento >= _m.Alarme2 || _agora < _proximoAlarme) return;
            _proximoAlarme = _agora + _m.EntreAlarmes;
            Pedir("alarme_1");
        }

        private void Desligar()
        {
            _desligando = true;
            Array.Clear(_alvo, 0, _alvo.Length);
        }

        private void Andar(Sexta sexta, float segundos)
        {
            for (var i = 0; i < _nivel.Length; i++)
            {
                var laco = (Laco)i;
                var derrota = laco == Laco.Ventoinha && Desligou(sexta);
                var demora = derrota ? _m.Desligar
                    : _desligando || laco > Laco.Feriado ? _m.EntradaDoLaco
                    : sexta.AlaFora || _nivel[(int)Laco.Feriado] > 0 ? _m.TrocaDoFeriado : _m.SubidaDaCamada;
                _nivel[i] = Ir(_nivel[i], _alvo[i], segundos / demora);
                if (derrota) TomDaVentoinha = 0.2f + 0.8f * _nivel[i]; // o computador desligando
            }
        }

        // O computador travou, com peça ou sem: o som é o da derrota, ele desligando.
        private static bool Desligou(Sexta sexta) => sexta.Desfecho == Desfecho.Derrota || sexta.TravouEnviando;

        private void Alvo(Laco laco, float nivel) => _alvo[(int)laco] = nivel;
        private static float Parte(float valor, float[] faixa) => Math.Max(0, Math.Min(1, (valor - faixa[0]) / (faixa[1] - faixa[0])));
        private static float Ir(float de, float ate, float passo) => de < ate ? Math.Min(ate, de + passo) : Math.Max(ate, de - passo);
    }
}
