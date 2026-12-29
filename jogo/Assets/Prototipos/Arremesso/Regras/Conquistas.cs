using System;
using System.Collections.Generic;
using System.Linq;

namespace Arremesso.Regras
{
    public enum Raridade { Comum, Incomum, Rara, MuitoRara }

    public sealed class Conquista
    {
        public readonly string Id, Nome, Como;
        public readonly Raridade Raridade;
        public readonly bool Secreta;

        public Conquista(string id, string nome, string como, Raridade raridade, bool secreta = false) =>
            (Id, Nome, Como, Raridade, Secreta) = (id, nome, como, raridade, secreta);
    }

    /// <summary>
    /// O que a sessão lembra entre uma sexta e outra: finais vistos e conquistas. Só em memória.
    /// A lista é a marcada com P em docs/design/achievements.md.
    /// </summary>
    public sealed class Conquistas
    {
        public const int ArremessosDaPontaria = 5;
        public const int ArremessosDaChuva = 30;
        public const int CaosDoBombeiro = 10;
        public const float BarraPorUmFio = 90f;
        public const float BarraGelada = 30f;
        public const float FolgaDoClipe = 5f;
        public const int OksDoChefe = 3;
        public const int SextasSeguidasComDejaVu = 3;

        readonly HashSet<Fim> _finais = new();
        readonly HashSet<string> _ganhas = new();
        Sexta _fechada;
        int _oks, _dejaVusSeguidos;

        public IReadOnlyList<Conquista> Todas { get; } = new[]
        {
            new Conquista("primeiro-final", "Segue em anexo", "Ver o primeiro final", Raridade.Comum),
            new Conquista("todos-os-finais", "Todos os finais", "Ver os 4 finais do protótipo", Raridade.Rara),
            new Conquista("churrasco", "Produto de Portugal", "Final 1", Raridade.Comum),
            new Conquista("impressora", "Todos magenta", "Final 7", Raridade.Comum),
            new Conquista("em-branco", "Enfim alguém objetivo", "Final 8", Raridade.Comum),
            new Conquista("perfeito", "Gente, sabor humano", "Final 9", Raridade.Incomum, true),
            new Conquista("deja-vu", "Déjà vu", "Refazer uma combinação já vista", Raridade.Rara),
            new Conquista("deja-vu-do-deja-vu", "Uai, de novo?", "Déjà vu em três sextas seguidas", Raridade.MuitoRara, true),
            new Conquista("virou-o-jogo", "Ainda dá tempo", "Déjà vu e final novo na mesma sexta", Raridade.Rara),
            new Conquista("primeiro-arremesso", "Foi sem querer", "Arremessar o primeiro ícone", Raridade.Comum),
            new Conquista("tabela", "De tabela", "Acertar uma janela depois de quicar na borda", Raridade.Incomum),
            new Conquista("pontaria", "Pontaria de firma", "Numa sexta com 5 arremessos ou mais, acertar todos", Raridade.Rara),
            new Conquista("chuva-de-icones", "Mudança de sala", "Fazer 30 arremessos numa sexta", Raridade.Incomum),
            new Conquista("bombeiro", "Brigada de incêndio", "Resolver 10 caos numa sexta", Raridade.Incomum),
            new Conquista("travou", "O computador pediu demissão", "Perder com a barra em 100%", Raridade.Comum),
            new Conquista("por-um-fio", "Só mais uma aba", "Final novo com a barra em 90% ou mais", Raridade.Rara),
            new Conquista("gelado", "La Niña", "Final novo sem a barra passar de 30%", Raridade.Rara),
            new Conquista("uma-palavra", "Prezado", "Chegar às 18h com uma única palavra viva", Raridade.MuitoRara, true),
            new Conquista("salvo", "Clipe amigo", "Prender a peça a menos de 5 segundos de o chefe levar", Raridade.Rara),
            new Conquista("ok", "Ok", "Receber três \"ok\" do Seu Geraldão", Raridade.Comum),
        };

        public IReadOnlyCollection<Fim> FinaisVistos => _finais;
        public int Ganhas => _ganhas.Count;
        public bool Tem(string id) => _ganhas.Contains(id);

        /// <summary>Dispara uma vez só por conquista.</summary>
        public event Action<Conquista> Ganhou;

        /// <summary>Chame depois de cada mudança na sexta. A sexta terminada só é contada uma vez.</summary>
        public void Conferir(Sexta s)
        {
            if (s == _fechada) return;
            Dar("primeiro-arremesso", s.Arremessos >= 1);
            Dar("tabela", s.AcertouDeTabela);
            Dar("chuva-de-icones", s.Arremessos >= ArremessosDaChuva);
            Dar("bombeiro", s.Resolvidos >= CaosDoBombeiro);
            Dar("salvo", s.FolgaAoPrender < FolgaDoClipe);
            Dar("deja-vu", s.TeveReprise);
            Dar("deja-vu-do-deja-vu", s.TeveReprise && _dejaVusSeguidos >= SextasSeguidasComDejaVu - 1);
            if (s.Fim != Fim.EmAndamento) Fechar(s);
        }

        void Fechar(Sexta s)
        {
            _fechada = s;
            _dejaVusSeguidos = s.TeveReprise ? _dejaVusSeguidos + 1 : 0;
            if (s.Fim == Fim.Ok) _oks++;
            // Ok e Travou não são finais.
            bool finalNovo = (s.Fim is Fim.Churrasco or Fim.Impressora or Fim.EmBranco or Fim.Perfeito) && _finais.Add(s.Fim);

            Dar("churrasco", s.Fim == Fim.Churrasco);
            Dar("impressora", s.Fim == Fim.Impressora);
            Dar("em-branco", s.Fim == Fim.EmBranco);
            Dar("perfeito", s.Fim == Fim.Perfeito);
            Dar("primeiro-final", finalNovo);
            Dar("todos-os-finais", _finais.Count == 4);
            Dar("virou-o-jogo", finalNovo && s.TeveReprise);
            Dar("por-um-fio", finalNovo && s.Travamento >= BarraPorUmFio);
            Dar("gelado", finalNovo && s.PicoDoTravamento <= BarraGelada);
            Dar("pontaria", s.Arremessos >= ArremessosDaPontaria && s.Acertos == s.Arremessos);
            Dar("uma-palavra", s.Fim != Fim.Travou && s.Buracos == s.Palavras.Count - 1 && !s.PalavraPoupada);
            Dar("travou", s.Fim == Fim.Travou);
            Dar("ok", _oks >= OksDoChefe);
        }

        void Dar(string id, bool merece)
        {
            if (merece && _ganhas.Add(id)) Ganhou?.Invoke(Todas.First(c => c.Id == id));
        }
    }
}
