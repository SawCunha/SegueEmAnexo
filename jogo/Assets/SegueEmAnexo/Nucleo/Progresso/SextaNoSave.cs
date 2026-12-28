using System.Collections.Generic;
using System.Threading.Tasks;

namespace SegueEmAnexo
{
    /// <summary>
    /// Liga uma sexta a um save: monta a sexta com o que o save lembra, dá as conquistas na hora em que saem e, só quando ela termina,
    /// guarda moldura, pista e contadores. Uma sexta abandonada deixa apenas as conquistas já ganhas.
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
        private int _impressoras;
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
            for (var i = 0; i < acontecimentos.Count; i++)
            {
                var a = acontecimentos[i];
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
            if (Sexta.Acabou) Guardar();
            if (_novas.Count > 0 || _guardada) Gravacao = _progresso.Gravar();
            return _novas;
        }

        private void Guardar()
        {
            _guardada = true;
            var s = Sexta;
            var modo = s.Contexto.Modo;
            _progresso.TerminarSexta();
            _progresso.GuardarMemoria(s.Contexto.Memoria);
            _progresso.GuardarFalas(Falas);
            Juntar(_progresso.Contar(ToezimIgnorado, s.ToezimIgnorado));
            Juntar(_progresso.Contar(ImpressorasQueimadas, _impressoras));
            Juntar(_progresso.Definir(DejaVusSeguidos, s.TeveReprise ? _progresso.Contador(DejaVusSeguidos) + 1 : 0));
            if (s.PistaDe != null) _progresso.GuardarPista(s.PistaDe.Id, modo, new Pista { Icone = s.PistaDe.Combinacao[0].Icone });
            if (s.Desfecho == Desfecho.Derrota)
            {
                Juntar(_progresso.Contar(Derrotas));
                Juntar(_progresso.Registrar("travou"));
            }
            else if (s.Email.Vivas == 1 && s.Email.PorEscrever == 0 && !s.Email.Poupou) Juntar(_progresso.Registrar("uma-palavra"));
            if (s.Desfecho == Desfecho.Empate) Juntar(_progresso.Contar(RespostasOk));
            if (s.Arremessos >= _numeros.ArremessosDaPontaria && s.Acertos == s.Arremessos) Juntar(_progresso.Registrar("pontaria"));
            if (s.Desfecho != Desfecho.Final) return;
            // Um final já visto não sai de novo: a peça dele é reprise. Então este é sempre novo.
            Juntar(_progresso.GuardarFinal(s.Final.Id, modo));
            if (s.TeveReprise) Juntar(_progresso.Registrar("virou-o-jogo"));
            if (s.Travamento >= _numeros.BarraPorUmFio) Juntar(_progresso.Registrar("por-um-fio"));
            if (s.PicoDoTravamento <= _numeros.BarraGelada) Juntar(_progresso.Registrar("gelado"));
        }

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
