using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SegueEmAnexo
{
    /// <summary>O que a tela de conquistas pode mostrar de uma delas. Numa escondida, só o id e o grupo.</summary>
    public sealed class ConquistaNaTela
    {
        public string Id { get; internal set; }
        public string Grupo { get; internal set; }
        public string Simbolo { get; internal set; }
        public Raridade Raridade { get; internal set; }
        /// <summary>Secreta que ainda não saiu: nome, condição e raridade não aparecem.</summary>
        public bool Escondida { get; internal set; }
        /// <summary>A condição que não diz quantos finais existem.</summary>
        public bool SemMeta { get; internal set; }
        public DateTime? Data { get; internal set; }
        public bool Nova { get; internal set; }
        public long Feito { get; internal set; }
        public long Meta { get; internal set; }

        public bool Ganha => Data.HasValue;
        /// <summary>De várias etapas, e sem segredo sobre quantas.</summary>
        public bool TemAndamento => Meta > 1 && !Escondida && !SemMeta;
    }

    /// <summary>
    /// Um save aberto: molduras, contadores e conquistas. Tudo que pode dar conquista passa por aqui e devolve as que saíram.
    /// Não grava sozinho: quem muda chama <see cref="Gravar"/>.
    /// </summary>
    public sealed class Progresso
    {
        private readonly RepositorioDeSaves _saves;
        private readonly FilaDeGravacao _fila;
        private readonly CatalogoDeConquistas _catalogo;
        private readonly Func<DateTime> _agora;
        private readonly DadosDoSave _dados;

        private Progresso(RepositorioDeSaves saves, FilaDeGravacao fila, CatalogoDeConquistas catalogo, int numero, Func<DateTime> agora)
        {
            _saves = saves;
            _fila = fila;
            _catalogo = catalogo;
            _agora = agora;
            Numero = numero;
            var carga = saves.Carregar(numero);
            _dados = carga.Dados;
            Estado = carga.Estado;
            Erro = carga.Erro;
            PodeGravar = carga.PodeGravar;
        }

        public int Numero { get; }
        /// <summary>Como o arquivo estava ao abrir.</summary>
        public EstadoDoSave Estado { get; }
        public string Erro { get; }
        /// <summary>Falso para um save mais novo ou ilegível, que nunca é sobrescrito.</summary>
        public bool PodeGravar { get; }

        public int Molduras => _dados.Molduras.Values.Sum(m => m.Count);
        /// <summary>Quantas a pessoa sabe que existem. Os extras só entram na conta depois que a pasta deles aparece.</summary>
        public int MoldurasTotal => PastaAberta ? Finais.Molduras : Finais.MoldurasDosModos;
        public int MoldurasDe(Album album) => Metricas.Cheias(_dados, album);
        public int ConquistasGanhas => _catalogo.Todas.Count(c => _dados.Conquistas.ContainsKey(c.Id));
        public int ConquistasTotal => _catalogo.Todas.Count;
        public bool JaJogou => _dados.JaJogou;
        public Modo UltimoModo => _dados.UltimoModo;
        public bool PastaAberta => _dados.PastaAberta;
        public int Sextas => _dados.Sextas;
        public IReadOnlyDictionary<string, int> Achados => _dados.Achados;
        /// <summary>Até onde as últimas sextas chegaram, da mais velha para a mais nova.</summary>
        public IReadOnlyList<RegistroDaSexta> Historico => _dados.Historico;
        /// <summary>Número da sexta em que o pedido da padaria chega, ou nada.</summary>
        public int? PedidoDaPadaria
        {
            get => _dados.PedidoDaPadaria;
            set => _dados.PedidoDaPadaria = value;
        }

        public static Progresso Abrir(RepositorioDeSaves saves, FilaDeGravacao fila, CatalogoDeConquistas catalogo, int numero, Func<DateTime> agora)
        {
            fila.Esperar();
            return new Progresso(saves, fila, catalogo, numero, agora);
        }

        /// <summary>O texto é montado agora; o disco fica para a fila.</summary>
        /// <returns>O erro, ou null se gravou.</returns>
        public Task<string> Gravar()
        {
            if (!PodeGravar) return Task.FromResult(Erro ?? "Este save não pode ser sobrescrito.");
            var texto = RepositorioDeSaves.Escrever(_dados);
            return _fila.Pedir(() => _saves.Gravar(Numero, texto));
        }

        public void ComecarPartida(Modo modo)
        {
            _dados.UltimoModo = modo;
            _dados.JaJogou = true;
        }

        /// <summary>A sexta chegou ao fim, com ou sem final.</summary>
        public void TerminarSexta() => _dados.Sextas++;

        /// <summary>Põe uma sexta no histórico; a mais velha sai quando não cabe. O registro continua de quem chamou, que o completa.</summary>
        internal void Anotar(RegistroDaSexta registro)
        {
            _dados.Historico.Add(registro);
            while (_dados.Historico.Count > DadosDoSave.MaximoDoHistorico) _dados.Historico.RemoveAt(0);
        }

        /// <summary>Enche a moldura do final. Rever um final não muda a data nem a receita.</summary>
        public IReadOnlyList<string> GuardarFinal(int final, Modo modo, ArremessoCerto receita = null)
        {
            var album = Finais.AlbumDe(final, modo);
            if (!_dados.Molduras.TryGetValue(album, out var molduras)) _dados.Molduras[album] = molduras = new Dictionary<int, Moldura>();
            if (!molduras.ContainsKey(final)) molduras[final] = new Moldura { Data = _agora(), Nova = true, Icone = receita?.Icone, Alvo = receita?.Alvo };
            return Conceder();
        }

        /// <summary>O vídeo deste final já foi até o fim alguma vez? Só então dá para pular.</summary>
        public bool ViuOVideo(int final, Modo modo) => _dados.Molduras.TryGetValue(Finais.AlbumDe(final, modo), out var molduras) && molduras.TryGetValue(final, out var moldura) && moldura.VideoVisto;

        /// <summary>O vídeo foi até o fim. Devolve falso se nada mudou, e não é preciso gravar.</summary>
        public bool VerVideo(int final, Modo modo)
        {
            if (!JaViu(final, modo) || ViuOVideo(final, modo)) return false;
            return _dados.Molduras[Finais.AlbumDe(final, modo)][final].VideoVisto = true;
        }

        public bool JaViu(int final, Modo modo) => _dados.Molduras.TryGetValue(Finais.AlbumDe(final, modo), out var molduras) && molduras.ContainsKey(final);

        /// <summary>Null se está vazia.</summary>
        internal Moldura MolduraDe(int final, Modo modo) => _dados.Molduras.TryGetValue(Finais.AlbumDe(final, modo), out var molduras) && molduras.TryGetValue(final, out var moldura) ? moldura : null;

        /// <summary>A moldura foi aberta no álbum e deixa de ser nova. Devolve falso se nada mudou, e não é preciso gravar.</summary>
        public bool VerMoldura(int final, Modo modo)
        {
            var moldura = MolduraDe(final, modo);
            if (moldura == null || !moldura.Nova) return false;
            moldura.Nova = false;
            return true;
        }

        /// <summary>A pista anotada na moldura vazia, ou null.</summary>
        public Pista PistaDe(int final, Modo modo) => _dados.Pistas.TryGetValue(Finais.AlbumDe(final, modo), out var pistas) && pistas.TryGetValue(final, out var pista) ? pista : null;

        public void GuardarPista(int final, Modo modo, Pista pista)
        {
            var album = Finais.AlbumDe(final, modo);
            if (!_dados.Pistas.TryGetValue(album, out var pistas)) _dados.Pistas[album] = pistas = new Dictionary<int, Pista>();
            // Uma pista que já chegou ao alvo não volta a ser só o ícone.
            if (pista.Alvo == null && pistas.TryGetValue(final, out var antes) && antes.Alvo != null) return;
            pistas[final] = pista;
        }

        /// <summary>A sexta mexe numa cópia. Se for abandonada, o save continua como estava.</summary>
        internal MemoriaDaAtualizacao CopiaDaMemoria() => Json.Ler<MemoriaDaAtualizacao>(Json.Escrever(_dados.Atualizacao));

        internal void GuardarMemoria(MemoriaDaAtualizacao memoria) => _dados.Atualizacao = memoria;

        internal MemoriaDoChat CopiaDasFalas() => Json.Ler<MemoriaDoChat>(Json.Escrever(_dados.Chat));

        internal void GuardarFalas(MemoriaDoChat falas) => _dados.Chat = falas;

        public IReadOnlyList<string> AbrirPasta()
        {
            _dados.PastaAberta = true;
            return Conceder();
        }

        /// <summary>Um easter egg. Repetir não muda a sexta em que saiu.</summary>
        public IReadOnlyList<string> GuardarAchado(string id)
        {
            if (!_dados.Achados.ContainsKey(id)) _dados.Achados[id] = _dados.Sextas + 1;
            return Conceder();
        }

        public long Contador(string nome) => _dados.Contadores.TryGetValue(nome, out var valor) ? valor : 0;

        public IReadOnlyList<string> Contar(string nome, long quantos = 1) => Definir(nome, Contador(nome) + quantos);

        /// <summary>Para contagens que voltam a zero, como a de déjà vus seguidos.</summary>
        public IReadOnlyList<string> Definir(string nome, long valor)
        {
            _dados.Contadores[nome] = Math.Max(0, valor);
            return Conceder();
        }

        /// <summary>Algo que aconteceu agora e não fica contado, como acertar uma janela depois de quicar.</summary>
        public IReadOnlyList<string> Registrar(string feito) => Conceder(feito);

        /// <summary>Todas, na ordem dos dados. A tela agrupa por <see cref="ConquistaNaTela.Grupo"/>.</summary>
        public IReadOnlyList<ConquistaNaTela> Conquistas() => _catalogo.Todas.Select(c =>
        {
            var ganha = _dados.Conquistas.TryGetValue(c.Id, out var dados);
            return new ConquistaNaTela
            {
                Id = c.Id,
                Grupo = c.Secreta ? CatalogoDeConquistas.GrupoDasSecretas : c.Grupo,
                Simbolo = c.Simbolo,
                Raridade = c.Raridade,
                Escondida = c.Secreta && !ganha,
                SemMeta = c.EsperaAPasta && !_dados.PastaAberta && !ganha,
                Data = ganha ? dados.Data : (DateTime?)null,
                Nova = ganha && dados.Nova,
                Feito = ganha ? c.Meta : Math.Min(c.Meta, Metricas.Medir(c.Metrica, _dados)),
                Meta = c.Meta
            };
        }).ToList();

        /// <summary>A tela de conquistas foi vista. Devolve falso se não havia novas, e não é preciso gravar.</summary>
        public bool VerConquistas()
        {
            var havia = false;
            foreach (var ganha in _dados.Conquistas.Values)
            {
                havia |= ganha.Nova;
                ganha.Nova = false;
            }
            return havia;
        }

        private IReadOnlyList<string> Conceder(string feito = null)
        {
            List<string> novas = null;
            foreach (var c in _catalogo.Todas)
            {
                if (_dados.Conquistas.ContainsKey(c.Id)) continue;
                if (Metricas.Medir(c.Metrica, _dados) < c.Meta && !(feito != null && Metricas.EhFeito(c.Metrica, feito))) continue;
                _dados.Conquistas[c.Id] = new ConquistaGanha { Data = _agora(), Nova = true };
                (novas ??= new List<string>()).Add(c.Id);
            }
            return novas ?? (IReadOnlyList<string>)Array.Empty<string>();
        }
    }
}
