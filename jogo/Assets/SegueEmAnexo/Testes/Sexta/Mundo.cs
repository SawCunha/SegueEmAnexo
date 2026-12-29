using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace SegueEmAnexo.Testes
{
    /// <summary>Os dados de verdade do jogo, lidos uma vez, e sextas prontas para testar.</summary>
    internal static class Mundo
    {
        public const string Texto = "Prezado doutor Geraldão, segue em anexo o relatório dos trem, conforme o senhor pediu sem dizer qual. Aguardo o seu ok. Atenciosamente, a Gerência.";

        /// <summary>O jogo só com os finais 1 e 7, e a mesa deles. Quem testa as regras do dia conta com esses dois; os outros têm os próprios testes.</summary>
        public static DadosDaPartida DoisFinais()
        {
            var tudo = LeitorDaPartida.Ler();
            tudo.Numeros.Icones.RemoveAll(i => System.Array.IndexOf(new[] { "cafe", "carimbo", "sache", "previsao", "cookie" }, i.Id) >= 0);
            tudo.Numeros.Icones.AddRange(new[] { new ModeloDeIcone { Id = "cafe", NaMesa = false }, new ModeloDeIcone { Id = "carimbo", NaMesa = false } });
            tudo.Numeros.Janelas.RemoveAll(j => j.Id == "teclado" || j.Id == "estreito");
            var pastas = new List<PastaDeFinal>();
            foreach (var nome in new[] { "01-churrasco", "07-impressora" })
            {
                var final = Json.LerArvore(Resources.Load<TextAsset>($"Finais/{nome}/final").text);
                // Nesta mesa não há cookie: a receita dele fica de fora.
                foreach (var receita in final["receitas"].Where(r => (string)r["icone"] == "cookie").ToList()) receita.Remove();
                pastas.Add(new PastaDeFinal(nome, final.ToString(), Resources.Load<TextAsset>($"Finais/{nome}/textos.pt-BR").text));
            }
            return RitmoFixo(new DadosDaPartida(tudo.Numeros, CatalogoDeFinais.Ler(tudo.Numeros, pastas), tudo.Atualizacao, tudo.Camera));
        }

        /// <summary>
        /// Três caos, nos minutos 1, 3 e 5, dez pontos de alívio e nenhuma interrupção: quem testa uma regra só precisa saber a hora de tudo.
        /// O ritmo de verdade está em RitmoDaSextaTestes. A peça também não vai sozinha ao e-mail, a segunda combinação não poupa caos e não
        /// há ajuda da tarde: essas regras estão em ReceitasTestes.
        /// </summary>
        public static DadosDaPartida RitmoFixo(DadosDaPartida dados)
        {
            var n = dados.Numeros;
            n.Travamento.Alivio = 10;
            n.Sexta.Final.AnexaEm = 0;
            n.Sexta.Final.CaosDemais = 99;
            n.Sexta.Final.Ajuda = null;
            n.Diretor.Interrupcoes.Clear();
            n.Sexta.Agenda = new NumerosDaAgenda
            {
                Primeiro = new[] { 60f, 60f }, PrimeiroDaEstreia = new[] { 60f, 60f }, Humor = new[] { 1f, 1f },
                DeManha = new[] { 120f, 120f }, DeTarde = new[] { 120f, 120f }, RitmoCheio = 600, Ultimo = 301, Aperto = 99
            };
            return dados;
        }

        /// <summary>Com câmera, sem atualização.</summary>
        public static DadosDaPartida Calmo() => SemAtualizacao(DoisFinais());

        public static DadosDaPartida SemAtualizacao(DadosDaPartida tudo)
        {
            return new DadosDaPartida(tudo.Numeros, tudo.Finais, null, tudo.Camera);
        }

        /// <summary>Sem atualização, na terceira sexta do save.</summary>
        public static Jogador Jogar(ulong semente = 1, int numero = 3, bool jaPerdeu = true, params int[] vistos) =>
            new Jogador(new Sexta(Calmo(), Contexto(semente, numero, jaPerdeu, vistos)));

        public static Jogador JogarComAtualizacao(ulong semente = 1, int numero = 3, params int[] vistos) =>
            new Jogador(new Sexta(DoisFinais(), Contexto(semente, numero, true, vistos)));

        /// <summary>O jogo como ele é, com atualização, todos os finais e o ritmo de verdade.</summary>
        public static Jogador JogarDeVerdade(ulong semente = 1, int numero = 3) => new Jogador(new Sexta(LeitorDaPartida.Ler(), Contexto(semente, numero, true)));

        public static ContextoDaSexta Contexto(ulong semente, int numero, bool jaPerdeu, params int[] vistos) =>
            new ContextoDaSexta { Semente = semente, Numero = numero, JaPerdeu = jaPerdeu, Texto = Texto, Vistos = new HashSet<int>(vistos) };

        /// <summary>Tudo que importa de uma sexta, em texto, para comparar duas.</summary>
        public static string Retrato(Sexta s, IEnumerable<Acontecimento> diario)
        {
            var texto = new StringBuilder();
            foreach (var a in diario) texto.Append(a).Append(' ').Append(a.X.ToString("R")).Append(' ').Append(a.Y.ToString("R")).Append(' ').Append(a.DaAtualizacao.Tipo).Append('\n');
            texto.Append(s.Desfecho).Append(' ').Append(s.Final?.Id).Append(' ').Append(s.Travamento.ToString("R")).Append(' ').Append(s.PicoDoTravamento.ToString("R"));
            texto.Append(' ').Append(s.Hora.ToString("R")).Append(' ').Append(s.Email.Vivas).Append(' ').Append(s.Email.Buracos).Append(' ').Append(s.PistaDe?.Id);
            return texto.ToString();
        }
    }
}
