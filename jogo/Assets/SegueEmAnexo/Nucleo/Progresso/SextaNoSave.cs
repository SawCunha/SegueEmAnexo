using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SegueEmAnexo
{
    /// <summary>
    /// Liga uma sexta a um save: monta a sexta com o que o save lembra, dá as conquistas na hora em que saem e, só quando ela termina,
    /// guarda moldura, pista e contadores. Uma sexta abandonada deixa apenas as conquistas já ganhas e a linha dela no histórico.
    /// </summary>
    public sealed class SextaNoSave
    {
        /// <summary>Contadores do save que a sexta alimenta.</summary>
        public const string DejaVusSeguidos = "deja-vus-seguidos", RespostasOk = "respostas-ok", ToezimIgnorado = "toezim-ignorado", Derrotas = "derrotas", ImpressorasQueimadas = "impressoras-queimadas";
        private const int Textos = 10;
        private const string Impressora = "impressora";

        private readonly Progresso _progresso;
        private readonly NumerosDasConquistas _numeros;
        private readonly List<string> _novas = new List<string>();
        private readonly RegistroDaSexta _registro;
        private int _impressoras;
        private string _alvoDaPista; // guardado quando a ajuda o mostra: depois de uma peça sair, a sexta já não o diz
        private bool _primeiroArremesso, _tabela, _chuva, _bombeiro, _dejaVu, _guardada;

        /// <param name="textos">Os da interface, onde ficam os e-mails do dia.</param>
        public SextaNoSave(Progresso progresso, DadosDaPartida dados, TabelaDeTextos textos, Modo modo, ulong semente, IMao mao = null)
        {
            _progresso = progresso;
            _numeros = dados.Numeros.Conquistas;
            var contexto = new ContextoDaSexta
            {
                Semente = semente,
                Modo = modo,
                Numero = progresso.Sextas + 1,
                JaPerdeu = progresso.Contador(Derrotas) > 0,
                Texto = textos.De(ChaveDoEmail(progresso.Sextas + 1)),
                Memoria = progresso.CopiaDaMemoria(),
                Mao = mao
            };
            foreach (var final in dados.Finais.Todos)
            {
                if (progresso.JaViu(final.Id, modo)) contexto.Vistos.Add(final.Id);
                if (progresso.PistaDe(final.Id, modo) != null) contexto.ComPista.Add(final.Id);
            }
            Falas = progresso.CopiaDasFalas();
            progresso.ComecarPartida(modo);
            Sexta = new Sexta(dados, contexto);
            _registro = new RegistroDaSexta { Sexta = contexto.Numero, Modo = modo };
            progresso.Anotar(_registro);
        }

        public Sexta Sexta { get; }
        public Progresso Save => _progresso;
        /// <summary>O que o <see cref="Chat"/> desta sexta gasta. Uma cópia: só volta para o save no fim.</summary>
        public MemoriaDoChat Falas { get; }
        /// <summary>A última gravação pedida. O resultado é o erro, ou null se gravou.</summary>
        public Task<string> Gravacao { get; private set; } = Task.FromResult<string>(null);

        /// <summary>O primeiro e-mail é o da primeira sexta; os outros nove se revezam depois.</summary>
        public static string ChaveDoEmail(int numeroDaSexta) => "email." + (numeroDaSexta <= 1 ? 1 : 2 + (numeroDaSexta - 2) % (Textos - 1));

        /// <summary>Chame depois de cada <see cref="SegueEmAnexo.Sexta.Passar"/>.</summary>
        /// <returns>As conquistas que saíram agora. A lista é reusada na próxima chamada.</returns>
        public IReadOnlyList<string> Conferir()
        {
            _novas.Clear();
            if (_guardada) return _novas;
            var acontecimentos = Sexta.Acontecimentos;
            var andou = false;
            for (var i = 0; i < acontecimentos.Count; i++)
            {
                var a = acontecimentos[i];
                andou |= Anotar(a);
                switch (a.Tipo)
                {
                    case Aconteceu.Arremessou:
                        Feito("primeiro-arremesso", true, ref _primeiroArremesso);
                        Feito("chuva-de-icones", Sexta.Arremessos >= _numeros.ArremessosDaChuva, ref _chuva);
                        break;
                    case Aconteceu.Acertou:
                        Feito("tabela", a.Valor > 0, ref _tabela);
                        break;
                    case Aconteceu.Resolveu:
                        Feito("bombeiro", Sexta.Resolvidos >= _numeros.CaosDoBombeiro, ref _bombeiro);
                        break;
                    case Aconteceu.PecaPresa:
                        if (a.Valor < _numeros.FolgaDoClipe) Juntar(_progresso.Registrar("salvo"));
                        break;
                    case Aconteceu.Reprise:
                        Feito("deja-vu", true, ref _dejaVu);
                        break;
                    case Aconteceu.PegouFogo:
                        if (a.Alvo == Impressora) _impressoras++;
                        break;
                }
            }
            _registro.Arremessos = Sexta.Arremessos;
            _registro.Acertos = Sexta.Acertos;
            _registro.Resolvidos = Sexta.Resolvidos;
            _registro.Ajuda = Sexta.DegrauDaAjuda;
            if (Sexta.Acabou) Guardar();
            // Nos marcos do histórico também grava: quem fecha o jogo no meio não passa por outra gravação.
            if (andou || _novas.Count > 0 || _guardada) Gravacao = _progresso.Gravar();
            return _novas;
        }

        /// <summary>Marca no histórico a primeira vez de cada coisa.</summary>
        /// <returns>Verdadeiro se a sexta chegou a um marco.</returns>
        private bool Anotar(in Acontecimento a)
        {
            var segundo = (int)a.Hora;
            switch (a.Tipo)
            {
                case Aconteceu.Combinou when _registro.Combinou == null:
                    _registro.Combinou = segundo;
                    return true;
                case Aconteceu.PecaSaiu when _registro.PecaSaiu == null:
                    _registro.PecaSaiu = segundo;
                    return true;
                case Aconteceu.PecaNoEmail when _registro.Anexou == null:
                    _registro.Anexou = segundo;
                    _registro.AnexouSozinha = a.Icone == "sozinha";
                    return true;
                case Aconteceu.PecaPerdida when _registro.Perdeu == null:
                    _registro.Perdeu = segundo;
                    _registro.PerdeuPor = Sexta.PecaPerdidaPor;
                    return true;
                case Aconteceu.AjudaSubiu:
                    _alvoDaPista ??= a.Alvo; // null no primeiro degrau
                    return true;
                default:
                    return false;
            }
        }

        private void Guardar()
        {
            _guardada = true;
            var s = Sexta;
            var modo = s.Contexto.Modo;
            _registro.Desfecho = s.Desfecho.ToString().ToLowerInvariant();
            _registro.Final = s.Final?.Id ?? 0;
            _registro.Acabou = (int)s.Hora;
            _registro.TravouEnviando = s.TravouEnviando;
            _progresso.TerminarSexta();
            _progresso.GuardarMemoria(s.Contexto.Memoria);
            _progresso.GuardarFalas(Falas);
            Juntar(_progresso.Contar(ToezimIgnorado, s.ToezimIgnorado));
            Juntar(_progresso.Contar(ImpressorasQueimadas, _impressoras));
            Juntar(_progresso.Definir(DejaVusSeguidos, s.TeveReprise ? _progresso.Contador(DejaVusSeguidos) + 1 : 0));
            if (s.PistaDe != null) _progresso.GuardarPista(s.PistaDe.Id, modo, new Pista { Icone = s.PistaDe.Combinacao[0].Icone, Alvo = _alvoDaPista });
            // O computador travou mesmo que o e-mail tenha saído. Aí há final, e não derrota.
            if (s.TravouEnviando) Juntar(_progresso.Registrar("travou"));
            if (s.Desfecho == Desfecho.Derrota)
            {
                Juntar(_progresso.Contar(Derrotas));
                Juntar(_progresso.Registrar("travou"));
            }
            else if (!s.TravouEnviando && s.Email.Vivas == 1 && s.Email.PorEscrever == 0 && !s.Email.Poupou) Juntar(_progresso.Registrar("uma-palavra"));
            if (s.Desfecho == Desfecho.Empate) Juntar(_progresso.Contar(RespostasOk));
            if (s.Arremessos >= _numeros.ArremessosDaPontaria && s.Acertos == s.Arremessos) Juntar(_progresso.Registrar("pontaria"));
            if (s.Desfecho != Desfecho.Final) return;
            // Um final já visto não sai de novo: a peça dele é reprise. Então este é sempre novo.
            Juntar(_progresso.GuardarFinal(s.Final.Id, modo, ReceitaQueRepete(s.Final, s.ReceitaDoFinal)));
            if (s.TeveReprise) Juntar(_progresso.Registrar("virou-o-jogo"));
            if (!s.TravouEnviando && s.Travamento >= _numeros.BarraPorUmFio) Juntar(_progresso.Registrar("por-um-fio"));
            if (s.PicoDoTravamento <= _numeros.BarraGelada) Juntar(_progresso.Registrar("gelado"));
        }

        // O álbum só guarda o que a pessoa consegue repetir. Pela rede, o arremesso que serviu não é receita deste final.
        private static ArremessoCerto ReceitaQueRepete(DadosDoFinal final, ArremessoCerto usado) =>
            final.Combinacao.Any(a => a.Icone == usado.Icone && a.Alvo == usado.Alvo) || final.Receitas.Any(r => r.Icone == usado.Icone && r.Alvo == usado.Alvo) ? usado : null;

        private void Feito(string qual, bool merece, ref bool jaFoi)
        {
            if (!merece || jaFoi) return;
            jaFoi = true;
            Juntar(_progresso.Registrar(qual));
        }

        private void Juntar(IReadOnlyList<string> novas)
        {
            for (var i = 0; i < novas.Count; i++) _novas.Add(novas[i]);
        }
    }
}
