using System.Collections.Generic;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>
    /// O que cerca uma sexta: chat, som, pausa e a passagem para a tela de fim. A tela da partida cria um por sexta e
    /// chama <see cref="Atualizar"/> uma vez depois de cada <see cref="Sexta.Passar"/>.
    /// </summary>
    public sealed class Acompanhamento : IPausavel
    {
        private readonly JogoEmCena _jogo;
        private readonly SextaNoSave _partida;
        private readonly List<string> _doFim = new List<string>();
        private bool _entregou;

        /// <param name="falas">De <see cref="LeitorDaPartida.LerChat"/>, lidas uma vez na tela azul.</param>
        /// <param name="ondeConversa">O miolo da janela do chat.</param>
        public Acompanhamento(JogoEmCena jogo, SextaNoSave partida, DadosDoChat falas, VisualElement ondeConversa)
        {
            _jogo = jogo;
            _partida = partida;
            Chat = new Chat(falas, partida.Sexta, partida.Falas);
            Conversa = new Conversa(Chat, () => jogo.Som.Tocar("ui_clicar"));
            ondeConversa.Clear();
            ondeConversa.Add(Conversa);
            jogo.Som.Partida.Comecar(partida.Sexta.Contexto.Semente);
        }

        public Chat Chat { get; }
        public Conversa Conversa { get; }

        /// <param name="conquistas">O que <see cref="SextaNoSave.Conferir"/> devolveu agora.</param>
        /// <param name="segundos">O mesmo tempo dado a <see cref="Sexta.Passar"/>.</param>
        public void Atualizar(IReadOnlyList<string> conquistas, float segundos)
        {
            if (_partida.Sexta.Pausada) return;
            Chat.Passar(segundos);
            Conversa.Atualizar(segundos);
            _jogo.Som.Partida.Atualizar(_partida.Sexta, segundos);
            if (conquistas.Count > 0)
            {
                if (_partida.Sexta.Acabou) _doFim.AddRange(conquistas);
                else _jogo.Som.Conquista(_partida.Save, conquistas); // o aviso é da mesa
            }
        }

        /// <summary>A sexta acabou: abre a tela de fim. Só a primeira chamada vale.</summary>
        public void Terminar()
        {
            if (_entregou || !_partida.Sexta.Acabou) return;
            _entregou = true;
            _jogo.TelaDeFim.Comecar(_partida, _doFim);
        }

        /// <summary>A tela da partida fechou: solta o que pôs nela.</summary>
        public void Fechar()
        {
            Largar();
            Conversa.RemoveFromHierarchy();
        }

        public bool PodeRecomecar => true;
        public void Pausar() => _partida.Sexta.Pausar();
        public void Continuar() => _partida.Sexta.Continuar();
        public void Largar() => _jogo.Som.Partida.Encerrar();
    }
}
