using System;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json;

namespace SegueEmAnexo
{
    public enum EstadoDoSave
    {
        Vazio,
        Bom,
        /// <summary>O arquivo principal falhou; os dados vieram da cópia anterior.</summary>
        Recuperado,
        /// <summary>Nada legível, nem a cópia.</summary>
        Danificado,
        /// <summary>De um jogo mais novo. Não pode ser sobrescrito.</summary>
        MaisNovo,
        /// <summary>O disco não deixou ler. Não pode ser sobrescrito.</summary>
        Ilegivel
    }

    public sealed class CargaDoSave
    {
        internal CargaDoSave(EstadoDoSave estado, DadosDoSave dados = null, string erro = null)
        {
            Estado = estado;
            Dados = dados ?? new DadosDoSave();
            Erro = erro;
        }

        public EstadoDoSave Estado { get; }
        public DadosDoSave Dados { get; }
        public string Erro { get; }
        public bool TemDados => Estado == EstadoDoSave.Bom || Estado == EstadoDoSave.Recuperado;
        public bool PodeGravar => Estado != EstadoDoSave.MaisNovo && Estado != EstadoDoSave.Ilegivel;
    }

    /// <summary>O que a lista de saves mostra de um deles.</summary>
    public sealed class ResumoDoSave
    {
        public int Numero { get; internal set; }
        public EstadoDoSave Estado { get; internal set; }
        public int Finais { get; internal set; }
        public int Conquistas { get; internal set; }
        /// <summary>Última gravação, em UTC, ou nada se não há save legível.</summary>
        public DateTime? SalvoEm { get; internal set; }
    }

    /// <summary>Lê e grava os três saves, sem nunca escrever direto em cima do arquivo bom.</summary>
    public sealed class RepositorioDeSaves
    {
        public const int Quantidade = 3;

        private enum Leitura { Ausente, Boa, Ruim, MaisNova, Erro }

        private readonly string _pasta;

        public RepositorioDeSaves(string pasta)
        {
            if (string.IsNullOrWhiteSpace(pasta)) throw new ArgumentException("Pasta de save vazia.", nameof(pasta));
            _pasta = pasta;
        }

        public string Caminho(int numero)
        {
            if (numero < 1 || numero > Quantidade) throw new ArgumentOutOfRangeException(nameof(numero));
            return Path.Combine(_pasta, $"save_{numero}.json");
        }

        /// <summary>Olha o save sem mexer em nenhum arquivo, nem nos danificados.</summary>
        public ResumoDoSave Resumir(int numero)
        {
            var carga = Carregar(numero, false);
            var resumo = new ResumoDoSave { Numero = numero, Estado = carga.Estado };
            if (!carga.TemDados) return resumo;
            resumo.Finais = carga.Dados.Molduras.Values.Sum(m => m.Count);
            resumo.Conquistas = carga.Dados.Conquistas.Count;
            resumo.SalvoEm = File.GetLastWriteTimeUtc(Caminho(numero) + (carga.Estado == EstadoDoSave.Recuperado ? ".bak" : ""));
            return resumo;
        }

        /// <summary>Abre para jogar. Os arquivos ruins são guardados à parte, com o final ".corrompido-*".</summary>
        public CargaDoSave Carregar(int numero) => Carregar(numero, true);

        private CargaDoSave Carregar(int numero, bool isolar)
        {
            var principal = Caminho(numero);
            var copia = principal + ".bak";

            var a = Ler(principal, out var dados, out var erro);
            if (a == Leitura.Boa) return new CargaDoSave(EstadoDoSave.Bom, dados);
            if (Bloqueio(a, erro) is CargaDoSave presa) return presa;

            var b = Ler(copia, out dados, out var erroDaCopia);
            if (Bloqueio(b, erroDaCopia) is CargaDoSave copiaPresa) return copiaPresa;

            // Tira os arquivos ruins do caminho; senão a próxima gravação trocaria a cópia boa pelo principal ruim.
            try
            {
                if (isolar && a == Leitura.Ruim) Isolar(principal);
                if (isolar && b == Leitura.Ruim) Isolar(copia);
            }
            catch (Exception e) when (ErroDeDisco(e))
            {
                return new CargaDoSave(EstadoDoSave.Ilegivel, null, e.Message);
            }

            if (b == Leitura.Boa) return new CargaDoSave(EstadoDoSave.Recuperado, dados, erro);
            return a == Leitura.Ausente && b == Leitura.Ausente ? new CargaDoSave(EstadoDoSave.Vazio) : new CargaDoSave(EstadoDoSave.Danificado, null, erro ?? erroDaCopia);
        }

        /// <summary>Monta o texto do arquivo. Fica separado para a tela não esperar o disco: ver <see cref="FilaDeGravacao"/>.</summary>
        public static string Escrever(DadosDoSave dados) => Json.Escrever(dados);

        /// <summary>Se falhar, devolve o erro, e o save anterior continua valendo. Sem erro, devolve null.</summary>
        public string Gravar(int numero, string texto)
        {
            var principal = Caminho(numero);
            var temporario = principal + ".tmp";
            try
            {
                Directory.CreateDirectory(_pasta);
                var bytes = new UTF8Encoding(false).GetBytes(texto);
                using (var arquivo = new FileStream(temporario, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    arquivo.Write(bytes, 0, bytes.Length);
                    arquivo.Flush(true);
                }
                if (File.Exists(principal)) File.Replace(temporario, principal, principal + ".bak");
                else File.Move(temporario, principal);
                return null;
            }
            catch (Exception e) when (ErroDeDisco(e))
            {
                return e.Message;
            }
        }

        /// <summary>Apaga o save e a cópia dele. Sem erro, devolve null.</summary>
        public string Apagar(int numero)
        {
            var principal = Caminho(numero);
            try
            {
                // A cópia vai primeiro: se a luz cair no meio, o save continua inteiro em vez de voltar velho.
                foreach (var arquivo in new[] { principal + ".tmp", principal + ".bak", principal })
                    if (File.Exists(arquivo)) File.Delete(arquivo);
                return null;
            }
            catch (Exception e) when (ErroDeDisco(e))
            {
                return e.Message;
            }
        }

        private static Leitura Ler(string caminho, out DadosDoSave dados, out string erro)
        {
            dados = null;
            erro = null;
            try
            {
                dados = Json.Converter<DadosDoSave>(Migracoes.Atualizar(Json.LerArvore(File.ReadAllText(caminho))));
                dados.Normalizar();
                return Leitura.Boa;
            }
            catch (Exception e) when (e is FileNotFoundException || e is DirectoryNotFoundException)
            {
                return Leitura.Ausente;
            }
            catch (VersaoMaisNovaException e)
            {
                erro = e.Message;
                return Leitura.MaisNova;
            }
            catch (Exception e) when (ErroDeDisco(e))
            {
                erro = e.Message;
                return Leitura.Erro;
            }
            catch (Exception e) when (e is JsonException || e is FormatException || e is OverflowException || e is ArgumentException || e is InvalidCastException)
            {
                erro = e.Message;
                return Leitura.Ruim;
            }
        }

        private static CargaDoSave Bloqueio(Leitura leitura, string erro) =>
            leitura == Leitura.MaisNova ? new CargaDoSave(EstadoDoSave.MaisNovo, null, erro)
            : leitura == Leitura.Erro ? new CargaDoSave(EstadoDoSave.Ilegivel, null, erro)
            : null;

        private static void Isolar(string caminho) => File.Move(caminho, $"{caminho}.corrompido-{Guid.NewGuid():N}");

        private static bool ErroDeDisco(Exception e) => e is IOException || e is UnauthorizedAccessException;
    }
}
