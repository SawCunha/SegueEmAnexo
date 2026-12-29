using System;
using System.Collections.Generic;

namespace SegueEmAnexo
{
    /// <summary>Quando a ala fala, em segundos de partida, fora o que é dito em contrário.</summary>
    public sealed class NumerosDoChat
    {
        /// <summary>A primeira fala do dia.</summary>
        public float Comeca { get; set; }
        /// <summary>O silêncio depois de cada fala: um tanto fixo e mais um pouco por letra, para dar tempo de ler.</summary>
        public float Respiro { get; set; }
        public float PorLetra { get; set; }
        /// <summary>A pausa de quem digita, entre a resposta do jogador e a reação do Tõezim.</summary>
        public float Digitando { get; set; }
        /// <summary>Quantas mensagens a janela lembra.</summary>
        public int Guarda { get; set; }
        /// <summary>Um caos aberto há tanto tempo vira assunto, e volta a ser depois.</summary>
        public float Ignorado { get; set; }
        public float OutraVezIgnorado { get; set; }
        /// <summary>De 0 a 100.</summary>
        public float TravamentoAlto { get; set; }
        public float OutraVezTravamento { get; set; }
        /// <summary>A partir de quantos no dia a ala comenta a quantidade.</summary>
        public int MuitosArremessos { get; set; }
        /// <summary>As horas do relógio em que alguém lembra das 18h, e a hora em que todos se calam.</summary>
        public List<float> FimDoDia { get; set; }
        public float CalaNoFim { get; set; }
    }

    public sealed class PessoaDoChat
    {
        public string Id { get; set; }
        public string Nome { get; set; }
    }

    /// <summary>Uma frase aprovada em texts.md, com o id de lá.</summary>
    public sealed class Fala
    {
        public string Id { get; set; }
        public string Quem { get; set; }
        public string Texto { get; set; }
    }

    /// <summary>Um grupo de falas para a mesma hora. Nenhuma se repete antes de saírem todas.</summary>
    public sealed class BaralhoDeFalas
    {
        public string Id { get; set; }
        /// <summary>Quando mais de um grupo quer falar, o maior fala primeiro.</summary>
        public int Prioridade { get; set; }
        /// <summary>Quantos segundos a fala espera a vez. Passou disso, não sai mais: comentário atrasado não tem graça.</summary>
        public float Validade { get; set; }
        /// <summary>De 0 a 1: nem todo arremesso merece comentário.</summary>
        public float Chance { get; set; } = 1;
        /// <summary>Segundos até o grupo poder falar de novo.</summary>
        public float Descanso { get; set; }
        /// <summary>A fala de estreia do save, por id. As outras são sorteadas.</summary>
        public string Primeira { get; set; }
        /// <summary>Saem na ordem escrita. Quando acabam, recomeçam em <see cref="VoltaEm"/>.</summary>
        public bool EmOrdem { get; set; }
        public string VoltaEm { get; set; }
        /// <summary>Só vale para este ícone, arremessado neste alvo.</summary>
        public string Icone { get; set; }
        public string Alvo { get; set; }
        /// <summary>Nos de caos ignorado, em quantos segundos ele vira assunto e de quanto em quanto volta a ser. Zero: os de <see cref="NumerosDoChat"/>.</summary>
        public float Ignorado { get; set; }
        public float OutraVez { get; set; }
        public List<Fala> Falas { get; set; }
    }

    /// <summary>Resources/Dados/chat.json: as pessoas, as falas e o ritmo delas.</summary>
    public sealed class DadosDoChat
    {
        public NumerosDoChat Numeros { get; set; }
        public List<PessoaDoChat> Pessoas { get; set; }
        public List<BaralhoDeFalas> Baralhos { get; set; }

        public BaralhoDeFalas Baralho(string id) => Baralhos.Find(b => b.Id == id);
        /// <summary>Pelo id ou pelo nome: os textos da atualização dizem o nome.</summary>
        public PessoaDoChat Pessoa(string quem) => Pessoas.Find(p => p.Id == quem || p.Nome == quem);

        public static DadosDoChat Ler(string json)
        {
            var dados = Json.LerSemSobras<DadosDoChat>(json) ?? throw new FormatException("chat.json está vazio.");
            dados.Conferir();
            return dados;
        }

        private void Conferir()
        {
            Exigir(Numeros?.FimDoDia != null && Numeros.Respiro > 0 && Numeros.Digitando > 0 && Numeros.Guarda > 0, "confira os números");
            Exigir(Pessoas?.Count > 0 && Baralhos?.Count > 0, "faltam pessoas ou baralhos");
            var ids = new HashSet<string>();
            foreach (var baralho in Baralhos)
            {
                Exigir(!string.IsNullOrEmpty(baralho.Id) && ids.Add(baralho.Id), $"baralho sem id ou repetido: \"{baralho.Id}\"");
                Exigir(baralho.Falas?.Count > 0 && baralho.Validade > 0, $"\"{baralho.Id}\": faltam falas ou validade");
                foreach (var fala in baralho.Falas)
                {
                    Exigir(!string.IsNullOrEmpty(fala.Id) && ids.Add(fala.Id), $"fala sem id ou repetida: \"{fala.Id}\"");
                    Exigir(Pessoas.Exists(p => p.Id == fala.Quem) && !string.IsNullOrEmpty(fala.Texto), $"\"{fala.Id}\": confira quem fala e o texto");
                    Exigir((fala.Quem == Chat.Jogador) == (baralho.Id == Chat.Responde), $"\"{fala.Id}\": o jogador só fala em \"{Chat.Responde}\", e só ele");
                }
                foreach (var id in new[] { baralho.Primeira, baralho.VoltaEm }) Exigir(id == null || baralho.Falas.Exists(f => f.Id == id), $"\"{baralho.Id}\": a fala \"{id}\" não existe");
            }
            foreach (var id in Chat.Precisa) Exigir(Baralho(id) != null, $"falta o baralho \"{id}\"");
        }

        private static void Exigir(bool certo, string recado)
        {
            if (!certo) throw new FormatException($"chat.json: {recado}.");
        }
    }
}
