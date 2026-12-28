using System;
using System.Collections.Generic;
using System.Linq;

namespace Arremesso.Regras
{
    public enum Icone { Bombeirim, Cooler, Clipe, Mudo, Calculadora, Player, Cafe, Temperatura, Chama }
    public enum Alvo { Nenhum, Email, Chat, Gravador, Impressora, Camera, Bateria }
    public enum Caos { Figurinhas, SemCiano, Valsa, CursorDoChefe, TelaApagada, Fogo, IconesCaindo, ProvaDeGente, Webcam }
    public enum Peca { Nenhuma, Zip, UltimaPagina }
    public enum Fim { EmAndamento, Churrasco = 1, Impressora = 7, EmBranco = 8, Perfeito = 9, Ok = 100, Travou = 101 }

    /// <summary>Uma sexta-feira, das 9h às 18h. Protótipo: só os finais 1, 7, 8 e 9.</summary>
    public sealed partial class Sexta
    {
        // Números do documento, para ajustar no teste.
        public const float Duracao = 600f;
        public const float LimiteDaCombinacao = 480f;
        public const float HoraDoFeriado = 300f;
        // Com 4 s, quem não faz nada chega ao feriado do minuto 5 com 90%.
        public const float SegundosPorPontoDeTravamento = 4f;
        public const float AlivioAoResolver = 10f;
        public const float SegundosPorPalavra = 5f;
        // Números que o documento não dá.
        public const float SegundosParaOFogoPassar = 15f;
        public const float SegundosParaOChefePuxar = 45f;
        public const float SegundosDeDistracao = 10f;
        public const float EsperaDoJogoAoVivo = 30f; // conta depois dos segundos de distração
        public const float EsperaDaLaNina = 60f;
        public const int PalavrasDoAntivirus = 4;

        public const string Texto =
            "Prezado doutor Geraldão , conforme combinado , segue em anexo o relatório dos trem . " +
            "Qualquer dúvida , fico à disposição . Atenciosamente , o gerente da ala .";

        static readonly float[] HorasDoCaos = { 60f, 180f, 300f };

        static readonly Dictionary<Alvo, Alvo[]> Vizinhas = new()
        {
            [Alvo.Gravador] = new[] { Alvo.Impressora, Alvo.Email },
            [Alvo.Impressora] = new[] { Alvo.Gravador, Alvo.Email },
            [Alvo.Email] = new[] { Alvo.Chat, Alvo.Camera },
            [Alvo.Chat] = new[] { Alvo.Camera, Alvo.Email },
            [Alvo.Camera] = new[] { Alvo.Chat, Alvo.Email },
        };

        readonly Random _sorte;
        readonly HashSet<Fim> _vistos;
        readonly HashSet<Caos> _caos = new();
        readonly SortedSet<Alvo> _fogo = new();
        readonly bool[] _queimadas;
        int _proximoCaos;
        float _fogoPassa, _comePalavra, _distracao, _esperaLaNina, _esperaDoJogo;
        bool _elNino, _combinouEmBranco;

        public Sexta(int semente, IEnumerable<Fim> vistos = null)
        {
            _sorte = new Random(semente);
            _vistos = new HashSet<Fim>(vistos ?? Array.Empty<Fim>());
            Palavras = Texto.Split(' ');
            _queimadas = new bool[Palavras.Count];
        }

        public IReadOnlyList<string> Palavras { get; }
        public IReadOnlyCollection<Caos> CaosAbertos => _caos;
        public IReadOnlyCollection<Alvo> EmChamas => _fogo;
        public float Tempo { get; private set; }
        public float Travamento { get; private set; }
        public int Arremessos { get; private set; }
        public int Resolvidos { get; private set; }
        // O que as conquistas precisam saber da sexta.
        public int Acertos { get; private set; }
        public bool AcertouDeTabela { get; private set; }
        public bool TeveReprise { get; private set; }
        public float PicoDoTravamento { get; private set; }
        /// <summary>O fogo ia levar a última palavra, mas o jogo a protegeu: faltou a combinação do final 8, ou ele já foi visto.</summary>
        public bool PalavraPoupada { get; private set; }
        /// <summary>Segundos que faltavam para o chefe levar a peça quando ela foi presa.</summary>
        public float FolgaAoPrender { get; private set; } = float.PositiveInfinity;
        public Peca Peca { get; private set; }
        public bool PecaNoEmail { get; private set; }
        public bool PecaPresa { get; private set; }
        public float PuxaoDoChefe { get; private set; }
        public Fim Fim { get; private set; }
        public bool Feriado { get; private set; }
        /// <summary>O café derramou: a tela fica escura até as 18h, mesmo com o caos resolvido pela lanterna.</summary>
        public bool Escura { get; private set; }
        public bool LanternaAcesa { get; private set; }
        /// <summary>Quanto falta para o jogo ao vivo poder ser usado de novo. Arremessar vale sempre.</summary>
        public float EsperaDoPlayer => _esperaDoJogo;
        public int Buracos => _queimadas.Count(q => q);

        public event Action<string> Avisou;

        public bool Queimada(int palavra) => _queimadas[palavra];

        /// <summary>O relógio da barra de tarefas.</summary>
        public string Relogio
        {
            get
            {
                int minutos = 9 * 60 + (int)(Math.Min(Tempo / Duracao, 1f) * 9 * 60);
                return $"{minutos / 60:00}:{minutos % 60:00}";
            }
        }

        public void Passar(float segundos)
        {
            // Passos curtos: o resultado não muda com a taxa de quadros nem com o tempo acelerado.
            while (segundos > 0f && Fim == Fim.EmAndamento)
            {
                float passo = Math.Min(segundos, 0.05f);
                segundos -= passo;
                Passo(passo);
            }
        }

        void Passo(float dt)
        {
            Tempo += dt;
            _distracao = Math.Max(0f, _distracao - dt);
            _esperaLaNina = Math.Max(0f, _esperaLaNina - dt);
            _esperaDoJogo = Math.Max(0f, _esperaDoJogo - dt);

            // Final 9 já visto: ninguém emenda o feriado.
            if (!Feriado && Arremessos == 0 && Tempo >= HoraDoFeriado && !_vistos.Contains(Fim.Perfeito))
            {
                Feriado = true;
                _caos.Clear();
                _fogo.Clear();
                Avisou?.Invoke("A ala emendou o feriado. Que silêncio.");
            }
            if (!Feriado && _proximoCaos < HorasDoCaos.Length && Tempo >= HorasDoCaos[_proximoCaos])
            {
                _proximoCaos++;
                AbrirCaosDoDia();
            }

            if (Feriado) PassarFeriado(dt);

            if (_distracao <= 0f)
                Travamento += _caos.Count * dt / SegundosPorPontoDeTravamento;
            PicoDoTravamento = Math.Max(PicoDoTravamento, Math.Min(Travamento, 100f));
            QueimarUmPouco(dt);
            ChefePuxar(dt);

            if (Travamento >= 100f) { Travamento = 100f; Fim = Fim.Travou; }
            else if (Tempo >= Duracao) Fim = Fechar();
        }

        void AbrirCaosDoDia()
        {
            var livres = new[] { Caos.Figurinhas, Caos.SemCiano, Caos.Valsa, Caos.Fogo }.Where(c => !_caos.Contains(c)).ToArray();
            if (livres.Length == 0) return;
            var caos = livres[_sorte.Next(livres.Length)];
            if (caos == Caos.Fogo) Incendiar(_sorte.Next(2) == 0 ? Alvo.Impressora : Alvo.Gravador);
            else _caos.Add(caos);
            Avisou?.Invoke(caos switch
            {
                Caos.Figurinhas => "O grupo da firma mandou 300 figurinhas.",
                Caos.SemCiano => "A impressora avisa: sem ciano.",
                Caos.Valsa => "Zé Eficiência pôs uma valsa.",
                _ => "Tem janela pegando fogo."
            });
        }

        void Incendiar(Alvo janela)
        {
            if (_fogo.Count == 0) _fogoPassa = 0f;
            _fogo.Add(janela);
            _caos.Add(Caos.Fogo);
        }

        void QueimarUmPouco(float dt)
        {
            if (_fogo.Count == 0) return;
            _fogoPassa += dt;
            if (_fogoPassa >= SegundosParaOFogoPassar)
            {
                _fogoPassa = 0f;
                var proxima = _fogo.SelectMany(j => Vizinhas[j]).FirstOrDefault(j => !_fogo.Contains(j));
                if (proxima != Alvo.Nenhum) _fogo.Add(proxima);
            }
            if (!_fogo.Contains(Alvo.Email)) { _comePalavra = 0f; return; }
            _comePalavra += dt;
            if (_comePalavra >= SegundosPorPalavra) { _comePalavra = 0f; Queimar(1, protegeUltima: !_combinouEmBranco); }
        }

        void Queimar(int quantas, bool protegeUltima = false)
        {
            for (; quantas > 0; quantas--)
            {
                var vivas = Enumerable.Range(0, _queimadas.Length).Where(i => !_queimadas[i]).ToArray();
                if (vivas.Length == 0) return;
                // Final 8 já visto, ou fogo sem a combinação dele: uma palavra sempre sobrevive.
                if (vivas.Length == 1 && (protegeUltima || _vistos.Contains(Fim.EmBranco))) { PalavraPoupada = true; return; }
                _queimadas[vivas[_sorte.Next(vivas.Length)]] = true;
            }
        }

        void ChefePuxar(float dt)
        {
            if (!_caos.Contains(Caos.CursorDoChefe)) return;
            PuxaoDoChefe += dt / SegundosParaOChefePuxar;
            if (PuxaoDoChefe < 1f) return;
            Peca = Peca.Nenhuma;
            PecaNoEmail = false;
            _caos.Remove(Caos.CursorDoChefe);
            Avisou?.Invoke("Seu Geraldão jogou as fotos na lixeira.");
        }

        /// <summary>O arremesso deste ícone faz algo nesta janela? Se não faz, ele passa por cima.</summary>
        public bool Reage(Icone icone, Alvo alvo) => (icone, alvo) switch
        {
            (Icone.Player, Alvo.Gravador) => true,
            (Icone.Calculadora, Alvo.Impressora) => true,
            (Icone.Cafe, Alvo.Bateria) => !Escura,
            (Icone.Chama, _) => Escura && alvo != Alvo.Nenhum && alvo != Alvo.Bateria,
            (Icone.Bombeirim, Alvo.Email) => true,
            (Icone.Mudo, Alvo.Chat) => true,
            (Icone.Cooler, _) => _fogo.Contains(alvo),
            (Icone.Temperatura, _) => alvo != Alvo.Nenhum && alvo != Alvo.Bateria,
            _ => false
        };

        /// <summary>Soltou o ícone com calma em cima de uma janela: usado direito, resolve.</summary>
        public bool Usar(Icone icone, Alvo alvo)
        {
            if (Fim != Fim.EmAndamento) return false;
            switch (icone)
            {
                case Icone.Bombeirim when _fogo.Remove(alvo):
                    if (_fogo.Count == 0) _caos.Remove(Caos.Fogo);
                    return Resolveu("Bombeirim apagou o fogo.");
                case Icone.Cooler when alvo == Alvo.Email && _caos.Remove(Caos.Figurinhas):
                    return Resolveu("As figurinhas voaram.");
                case Icone.Clipe when alvo == Alvo.Email && _caos.Contains(Caos.CursorDoChefe) && PecaNoEmail:
                    return PrenderPeca();
                case Icone.Clipe when alvo is Alvo.Email or Alvo.Impressora && _caos.Remove(Caos.SemCiano):
                    return Resolveu("Avisos empilhados e presos.");
                case Icone.Mudo when alvo != Alvo.Nenhum && _caos.Remove(Caos.Valsa):
                    return Resolveu("Silêncio. As janelas pararam de dançar.");
                case Icone.Player when alvo != Alvo.Nenhum && _esperaDoJogo <= 0f:
                    _distracao = SegundosDeDistracao;
                    _esperaDoJogo = SegundosDeDistracao + EsperaDoJogoAoVivo;
                    Avisou?.Invoke("A ala parou para ver o jogo. Dez segundos de paz.");
                    return true;
                case Icone.Temperatura when alvo != Alvo.Nenhum && _esperaLaNina <= 0f:
                    _esperaLaNina = EsperaDaLaNina;
                    Travamento = Math.Max(0f, Travamento - AlivioAoResolver);
                    Avisou?.Invoke("La Niña: o computador esfriou.");
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>Clipe solto em cima da peça, antes ou depois de ela entrar no e-mail.</summary>
        public bool PrenderPeca()
        {
            if (Peca == Peca.Nenhuma || PecaPresa) return false;
            PecaPresa = true;
            if (_caos.Contains(Caos.CursorDoChefe)) FolgaAoPrender = (1f - PuxaoDoChefe) * SegundosParaOChefePuxar;
            return _caos.Remove(Caos.CursorDoChefe) && Resolveu("Peça presa. O chefe puxou e desistiu.");
        }

        bool Resolveu(string aviso)
        {
            Resolvidos++;
            Travamento = Math.Max(0f, Travamento - AlivioAoResolver);
            Avisou?.Invoke(aviso);
            return true;
        }

        /// <summary>A chama solta com calma fica acesa onde caiu. A tela continua escura, mas o caos acaba.</summary>
        public bool AcenderLanterna()
        {
            if (Fim != Fim.EmAndamento || !_caos.Remove(Caos.TelaApagada)) return false;
            LanternaAcesa = true;
            return Resolveu("A chama ficou acesa. Dá para enxergar.");
        }

        /// <summary>O ícone saiu da mão voando. Conta mesmo que não acerte nada.</summary>
        public void Lancar(Icone? icone = null)
        {
            if (Fim != Fim.EmAndamento) return;
            Arremessos++;
            if (icone.HasValue) TirarDaQueda(icone.Value);
        }

        /// <summary>O ícone voador bateu numa janela que reage a ele: estraga.</summary>
        public void Bater(Icone icone, Alvo alvo, bool quicou = false)
        {
            if (Fim != Fim.EmAndamento || !Reage(icone, alvo)) return;
            Acertos++;
            AcertouDeTabela |= quicou;
            switch (icone)
            {
                case Icone.Player:
                    Combinar(Fim.Churrasco, Peca.Zip, Alvo.Gravador, "Queimou o jogo. Literalmente. Saiu um .zip, e a fumaça furou o e-mail.", Caos.Figurinhas, Caos.CursorDoChefe);
                    break;
                case Icone.Calculadora:
                    Combinar(Fim.Impressora, Peca.UltimaPagina, Alvo.Impressora, "A impressora soltou a última página e fez um bipe comprido.", Caos.SemCiano, Caos.Valsa);
                    break;
                case Icone.Cafe:
                    if (Tempo > LimiteDaCombinacao) { Avisou?.Invoke("Tarde demais para combinar."); break; }
                    _caos.Add(Caos.TelaApagada);
                    Escura = true;
                    _combinouEmBranco |= _elNino;
                    if (_fogo.Count > 0) Incendiar(Alvo.Email);
                    Avisou?.Invoke("Café na bateria. A tela apagou.");
                    break;
                case Icone.Temperatura:
                    Incendiar(alvo);
                    Incendiar(Vizinhas[alvo][0]);
                    _elNino = true;
                    if (Escura)
                    {
                        Incendiar(Alvo.Email);
                        _combinouEmBranco |= Tempo <= LimiteDaCombinacao;
                    }
                    Avisou?.Invoke("El Niño: as janelas estão fumegando.");
                    break;
                case Icone.Chama:
                    Incendiar(alvo);
                    Avisou?.Invoke("A chama pegou na janela.");
                    break;
                case Icone.Bombeirim:
                    Queimar(PalavrasDoAntivirus);
                    Avisou?.Invoke("Bombeirim apagou as palavras também.");
                    break;
                case Icone.Cooler:
                    foreach (var vizinha in Vizinhas[alvo]) Incendiar(vizinha);
                    Avisou?.Invoke("O cooler espalhou o fogo.");
                    break;
                case Icone.Mudo:
                    Avisou?.Invoke("TÕEZIM: CHEFE, CÊ TÁ OCUPADO?");
                    break;
            }
        }

        void Combinar(Fim final, Peca peca, Alvo janela, string aviso, params Caos[] caos)
        {
            if (Tempo > LimiteDaCombinacao) { Avisou?.Invoke("Tarde demais para combinar."); return; }
            if (_vistos.Contains(final))
            {
                TeveReprise = true;
                Avisou?.Invoke("REPRISE. Uai, isso já não aconteceu? " + Pista());
                return;
            }
            if (Peca == peca) return;
            Peca = peca;
            PecaNoEmail = PecaPresa = false;
            PuxaoDoChefe = 0f;
            _caos.Remove(Caos.CursorDoChefe);
            foreach (var c in caos) _caos.Add(c);
            Incendiar(janela);
            // Só no final 1: a fumaça fura o e-mail.
            if (final == Fim.Churrasco) Queimar(1);
            Avisou?.Invoke(aviso);
        }

        string Pista()
        {
            if (!_vistos.Contains(Fim.Impressora)) return "(A calculadora está piscando.)";
            if (!_vistos.Contains(Fim.Churrasco)) return "(O player ao vivo está piscando.)";
            if (!_vistos.Contains(Fim.EmBranco)) return "(O café está piscando.)";
            return _vistos.Contains(Fim.Perfeito) ? "" : "(Nada está piscando. Nada mesmo.)";
        }

        /// <summary>A peça só entra por um buraco queimado no texto.</summary>
        public bool PorPecaNoEmail()
        {
            if (Peca == Peca.Nenhuma || PecaNoEmail || Fim != Fim.EmAndamento) return false;
            if (Buracos == 0) { Avisou?.Invoke("O e-mail está inteiro. A peça precisa de um buraco queimado."); return false; }
            PecaNoEmail = true;
            Avisou?.Invoke("Segue em anexo.");
            return true;
        }

        Fim Fechar()
        {
            var fim = Fim.Ok;
            if (Buracos == _queimadas.Length) fim = Fim.EmBranco;
            else if (PecaNoEmail) fim = Peca == Peca.Zip ? Fim.Churrasco : Fim.Impressora;
            else if (Arremessos == 0 && Quedas == 0 && Buracos == 0 && !FaltaNoFeriado) fim = Fim.Perfeito;
            return _vistos.Contains(fim) ? Fim.Ok : fim;
        }
    }
}
