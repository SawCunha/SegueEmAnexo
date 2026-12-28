using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>
    /// Modo, resolução e VSync. O modo troca na hora; a resolução espera "Aplicar", para dar para olhar a lista sem a tela mudar a cada passo.
    /// Os dois pedem confirmação em 15 s; sem resposta, a tela volta ao que era.
    /// </summary>
    internal sealed class OpcoesDeTela
    {
        private readonly JogoEmCena _jogo;
        private readonly Seletor _modo, _resolucao;
        private readonly Chave _vsync;
        private readonly Button _aplicar;
        private IReadOnlyList<Tamanho> _lista;
        private int _versao;

        public OpcoesDeTela(JogoEmCena jogo, VisualElement painel)
        {
            _jogo = jogo;
            _modo = painel.Q<Seletor>("modo");
            _resolucao = painel.Q<Seletor>("resolucao");
            _vsync = painel.Q<Chave>("vsync");
            _aplicar = painel.Q<Button>("aplicar");
            _modo.Mudou += i => Experimentar(Controle.Confirmada.ComModo(i == 1));
            _resolucao.Mudou += _ => MostrarAplicar();
            _vsync.Mudou += ligado =>
            {
                Opcoes.VSync = ligado;
                RitmoDeQuadros.Recalcular();
            };
            _aplicar.clicked += Aplicar;
            // Enter na linha aplica o que está nela, em vez de passar para a próxima.
            _resolucao.RegisterCallback<NavigationSubmitEvent>(e =>
            {
                if (!Falta) return;
                e.StopImmediatePropagation();
                Aplicar();
            }, TrickleDown.TrickleDown);
            Controle.Desfazer(); // a interface foi recriada no meio de um teste: não há mais onde confirmar
        }

        private static ControleDeTela Controle => TelaDoJogo.Controle;

        /// <summary>A resolução na linha ainda não é a da tela.</summary>
        private bool Falta => _lista[_resolucao.Indice] != Controle.Monitor.Efetivo(Controle.Atual);

        /// <summary>Percebe o que mudou por fora, como Alt+Enter ou outro monitor.</summary>
        public void Atualizar()
        {
            if (_versao != Controle.Versao) Mostrar();
        }

        /// <summary>Refaz as linhas pelo que está na tela. A resolução olhada e não aplicada é esquecida.</summary>
        public void Mostrar()
        {
            _versao = Controle.Versao;
            var (atual, monitor) = (Controle.Atual, Controle.Monitor);
            _lista = monitor.Resolucoes(atual.EmJanela);
            var recomendada = monitor.Recomendada(atual.EmJanela);
            _modo.Definir(new[] { Textos.De("opcoes.tela.cheia"), Textos.De("opcoes.tela.janela") }, atual.EmJanela ? 1 : 0);
            _resolucao.Definir(_lista.Select(t => t == recomendada ? Textos.De("opcoes.tela.recomendada", Nome(t)) : Nome(t)).ToArray(), Math.Max(0, _lista.ToList().IndexOf(monitor.Efetivo(atual))));
            _vsync.Definir(Opcoes.VSync);
            MostrarAplicar();
        }

        private void Aplicar()
        {
            var tamanho = _lista[_resolucao.Indice];
            // A recomendada fica guardada como "a do monitor": se ele mudar, ela muda junto.
            var recomendada = tamanho == Controle.Monitor.Recomendada(Controle.Atual.EmJanela);
            Experimentar(Controle.Confirmada.ComTamanho(recomendada ? default : tamanho));
        }

        // A seleção começa em Desfazer: com a tela preta, apertar qualquer coisa volta ao que era.
        private void Experimentar(EscolhaDeTela nova)
        {
            var mudou = Controle.Experimentar(nova);
            Mostrar();
            if (!mudou) return;
            _jogo.Pergunta.Fazer(Textos.De("opcoes.tela.titulo"), Contagem(), Textos.De("opcoes.tela.desfazer"), Controle.Desfazer, Textos.De("opcoes.tela.bom"), Controle.Confirmar);
            _jogo.Pergunta.Contar(() => Controle.EmTeste ? Contagem() : null);
        }

        // Botão desligado perde a seleção: ela passa para a linha.
        private void MostrarAplicar()
        {
            if (!Falta && _aplicar.focusController?.focusedElement == _aplicar) _resolucao.Focus();
            _aplicar.SetEnabled(Falta);
            _aplicar.EnableInClassList("botao--desligado", !Falta);
        }

        private static string Contagem() => Textos.De("opcoes.tela.ficou", Controle.Faltam);
        private static string Nome(Tamanho tamanho) => $"{tamanho.Largura} × {tamanho.Altura}";
    }
}
