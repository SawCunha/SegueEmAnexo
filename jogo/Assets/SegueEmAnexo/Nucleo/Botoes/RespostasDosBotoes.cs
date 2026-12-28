using System.Collections.Generic;

namespace SegueEmAnexo
{
    /// <summary>
    /// Escolhe o que cada botão responde: um passo por clique, com uma conversa no meio quando outro botão já foi clicado.
    /// Não conhece a sexta, e por isso não tem como mudá-la. A insistência é lembrada de uma sexta para a outra.
    /// </summary>
    public sealed class RespostasDosBotoes
    {
        private const string Protocolo = "{protocolo}";

        private readonly DadosDosBotoes _dados;
        private readonly Dictionary<string, int> _cliques = new Dictionary<string, int>(), _passos = new Dictionary<string, int>();
        private readonly HashSet<ConversaDoBotao> _ditas = new HashSet<ConversaDoBotao>();
        private readonly string _protocolo;

        /// <param name="enfeite">Só para enfeite, nunca o das regras. Escolhe o número do protocolo.</param>
        public RespostasDosBotoes(DadosDosBotoes dados, Sorteio enfeite)
        {
            _dados = dados;
            _protocolo = enfeite.Inteiro(1000, 9999).ToString();
        }

        public int Cliques(string id) => _cliques.TryGetValue(id, out var vezes) ? vezes : 0;

        public RespostaDoBotao Clicar(string id)
        {
            var botao = _dados.Botao(id);
            _cliques[id] = Cliques(id) + 1;
            foreach (var conversa in botao.Conversas)
                if (Cliques(conversa.DepoisDe) > 0 && _ditas.Add(conversa)) return conversa.Resposta;
            _passos.TryGetValue(id, out var passo);
            _passos[id] = (passo + 1) % botao.Passos.Count;
            return botao.Passos[passo];
        }

        /// <summary>O texto como aparece na tela.</summary>
        public string Escrever(string texto) => texto?.Replace(Protocolo, _protocolo);
    }
}
