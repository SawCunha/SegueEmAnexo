using System;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>
    /// O miolo da janela do chat: preenche quem o recebe. As linhas são criadas uma vez e reusadas: a mais velha vira a mais nova.
    /// Nada aqui recebe a seleção, porque na partida as teclas só escrevem o e-mail.
    /// </summary>
    public sealed class Conversa : VisualElement
    {
        private const int Linhas = 8; // com o texto em 100%, cabem sete
        private const float Entrada = 0.18f;

        private sealed class Linha
        {
            public VisualElement Raiz, Retrato;
            public Label Nome, Texto;
            public string Quem;
            public bool Pergunta;
        }

        private readonly Chat _chat;
        private readonly VisualElement _lista;
        private readonly Button _responder;
        private readonly Linha[] _linhas = new Linha[Linhas];
        private int _versao, _nova = -1, _ultima = -1;
        private float _entrou;
        private int _vista = -1; // a última versão que já acertou o destaque
        private bool _podia;

        /// <param name="aoResponder">Depois de a resposta valer: é a hora do som.</param>
        public Conversa(Chat chat, Action aoResponder = null)
        {
            _chat = chat;
            name = "conversa";
            AddToClassList("conversa");
            pickingMode = PickingMode.Ignore;
            _lista = new VisualElement { name = "conversa-lista", pickingMode = PickingMode.Ignore };
            _lista.AddToClassList("conversa-lista");
            Add(_lista);
            for (var i = 0; i < Linhas; i++) _lista.Add((_linhas[i] = Criar()).Raiz);
            _responder = new Button { name = "chat-responder", text = Textos.De("chat.responder"), focusable = false };
            _responder.AddToClassList("botao");
            _responder.AddToClassList("chat-responder");
            _responder.style.display = DisplayStyle.None;
            _responder.clicked += () =>
            {
                if (!_chat.PodeResponder) return;
                _chat.Responder();
                Atualizar(0f); // a mensagem do jogador aparece no mesmo quadro do clique
                aoResponder?.Invoke();
            };
            Add(_responder);
        }

        private static Linha Criar()
        {
            var linha = new Linha { Raiz = new VisualElement(), Retrato = new VisualElement(), Nome = new Label(), Texto = new Label() };
            var balao = new VisualElement();
            linha.Raiz.AddToClassList("fala");
            linha.Raiz.style.display = DisplayStyle.None;
            linha.Raiz.usageHints = UsageHints.DynamicTransform;
            linha.Retrato.AddToClassList("fala-retrato");
            balao.AddToClassList("fala-balao");
            linha.Nome.AddToClassList("fala-nome");
            linha.Texto.AddToClassList("fala-texto");
            balao.Add(linha.Nome);
            balao.Add(linha.Texto);
            linha.Raiz.Add(linha.Retrato);
            linha.Raiz.Add(balao);
            linha.Raiz.RegisterCallback<GeometryChangedEvent>(e => EsconderSeCortada(linha.Raiz, e.newRect));
            foreach (var parte in new[] { linha.Raiz, linha.Retrato, balao, linha.Nome, linha.Texto }) parte.pickingMode = PickingMode.Ignore;
            return linha;
        }

        /// <summary>Uma vez por quadro. Só mexe no que mudou.</summary>
        public void Atualizar(float passo)
        {
            if (_versao != _chat.Versao)
            {
                for (var i = Math.Max(0, _chat.Mensagens.Count - Math.Min(Linhas, _chat.Versao - _versao)); i < _chat.Mensagens.Count; i++) Escrever(_chat.Mensagens[i]);
                _versao = _chat.Versao;
            }
            if (_podia != _chat.PodeResponder || _vista != _versao)
            {
                _podia = _chat.PodeResponder;
                _vista = _versao;
                _responder.style.display = _podia ? DisplayStyle.Flex : DisplayStyle.None;
                Destacar();
            }
            if (_nova < 0) return;
            _entrou += passo;
            var p = Animacao.Salto(Animacao.Parte(_entrou, 0f, Entrada));
            _linhas[_nova].Raiz.Mover(0f, 24f * (1f - Animacao.SaidaSuave(p)));
            if (p >= 1f) _nova = -1;
        }

        // Só a pergunta que o botão responde agora.
        private void Destacar()
        {
            var achou = !_podia;
            for (var i = 0; i < Linhas; i++)
            {
                var linha = _linhas[(_ultima + Linhas - i + Linhas) % Linhas];
                linha.Raiz.EnableInClassList("fala--pergunta", !achou && linha.Pergunta);
                achou |= linha.Pergunta;
            }
        }

        private void Escrever(Mensagem mensagem)
        {
            if (_nova >= 0) _linhas[_nova].Raiz.Mover(0f, 0f);
            _nova = _ultima = (_ultima + 1) % Linhas;
            _entrou = 0f;
            var linha = _linhas[_nova];
            if (linha.Quem != null) linha.Retrato.RemoveFromClassList("fala-retrato--" + linha.Quem);
            linha.Quem = mensagem.Quem.Id;
            linha.Retrato.AddToClassList("fala-retrato--" + linha.Quem);
            linha.Pergunta = mensagem.Pergunta;
            linha.Raiz.EnableInClassList("fala--chefe", linha.Quem == "seu-geraldao");
            linha.Raiz.EnableInClassList("fala--sua", linha.Quem == "jogador");
            linha.Nome.text = mensagem.Quem.Nome;
            linha.Texto.text = mensagem.Texto.Replace("e-mail", "<nobr>e-mail</nobr>").Replace("E-MAIL", "<nobr>E-MAIL</nobr>"); // senão quebra no hífen
            linha.Raiz.style.display = DisplayStyle.Flex;
            linha.Raiz.BringToFront();
        }

        // Uma fala pela metade no alto da janela parece defeito.
        private static void EsconderSeCortada(VisualElement linha, UnityEngine.Rect lugar)
        {
            var escala = lugar.yMin < -1f ? 0f : 1f;
            linha.Escalar(escala, escala);
        }
    }
}
