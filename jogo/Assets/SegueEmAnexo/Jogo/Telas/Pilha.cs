using System.Collections.Generic;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>As telas abertas. Só a de cima recebe comandos, e sempre há algo selecionado nela.</summary>
    public sealed class Pilha
    {
        private sealed class Andar
        {
            public Tela Tela;
            public VisualElement Selecao;
        }

        private readonly List<Andar> _andares = new List<Andar>();
        private readonly VisualElement _raiz;

        public Pilha(VisualElement raiz) => _raiz = raiz;

        public Tela Topo => _andares.Count == 0 ? null : _andares[_andares.Count - 1].Tela;

        // O menu pergunta a cada quadro: com Exists, cada pergunta criaria memória.
        public bool Tem(Tela tela)
        {
            foreach (var andar in _andares)
                if (andar.Tela == tela) return true;
            return false;
        }

        public void Abrir(Tela tela) => Por(tela, _andares.Count);

        /// <summary>Já mostra a tela, mas embaixo da de cima, que ainda está saindo.</summary>
        public void AbrirPorBaixo(Tela tela) => Por(tela, _andares.Count - 1);

        private void Por(Tela tela, int lugar)
        {
            if (Tem(tela)) return;
            _andares.Insert(lugar, new Andar { Tela = tela });
            tela.Raiz.style.display = DisplayStyle.Flex;
            foreach (var andar in _andares) andar.Tela.Raiz.BringToFront();
            tela.AoAbrir();
            Acertar();
        }

        /// <summary>Tira esta tela e as que estiverem em cima dela.</summary>
        public void Fechar(Tela tela)
        {
            var lugar = _andares.FindIndex(a => a.Tela == tela);
            if (lugar < 0) return;
            FecharAcima(lugar - 1);
        }

        /// <summary>A música que vale agora: a da tela mais de cima que tiver uma.</summary>
        public Tema Tema
        {
            get
            {
                for (var i = _andares.Count - 1; i >= 0; i--)
                    if (_andares[i].Tela.Musica is Tema tema) return tema;
                return Tema.Silencio;
            }
        }

        /// <summary>Tira as telas entre esta e a de cima, sem mexer em nenhuma das duas. Serve a quem troca o fundo por trás da tela azul.</summary>
        public void LimparEntre(Tela debaixo)
        {
            for (var i = _andares.FindIndex(a => a.Tela == debaixo) + 1; i > 0 && i < _andares.Count - 1;)
            {
                var tela = _andares[i].Tela;
                _andares.RemoveAt(i);
                tela.Raiz.style.display = DisplayStyle.None;
                tela.AoFechar();
            }
        }

        /// <summary>Fecha tudo que está em cima desta tela.</summary>
        public void VoltarPara(Tela tela)
        {
            var lugar = _andares.FindIndex(a => a.Tela == tela);
            if (lugar >= 0) FecharAcima(lugar);
        }

        private void FecharAcima(int lugar)
        {
            if (_andares.Count - 1 <= lugar) return;
            while (_andares.Count - 1 > lugar)
            {
                var tela = Topo;
                _andares.RemoveAt(_andares.Count - 1);
                tela.Raiz.style.display = DisplayStyle.None;
                tela.AoFechar();
            }
            Acertar();
            Topo?.AoVoltar();
        }

        // As de baixo ficam desligadas: nem Tab nem as setas chegam nelas.
        private void Acertar()
        {
            for (var i = 0; i < _andares.Count; i++) _andares[i].Tela.Raiz.SetEnabled(i == _andares.Count - 1);
            Selecionar();
        }

        public void Atualizar(float passo)
        {
            for (var i = _andares.Count - 1; i >= 0; i--)
                if (i < _andares.Count) _andares[i].Tela.Atualizar(passo);
            Selecionar();
        }

        // Clicar no vazio, desligar o botão selecionado ou fechar uma tela tira a seleção: ela volta para onde estava.
        private void Selecionar()
        {
            if (_andares.Count == 0) return;
            var andar = _andares[_andares.Count - 1];
            var atual = _raiz.focusController?.focusedElement as VisualElement;
            if (atual != null && andar.Tela.Raiz.Contains(atual) && atual.canGrabFocus)
            {
                andar.Selecao = atual;
                return;
            }
            var volta = andar.Selecao != null && andar.Selecao.panel != null && andar.Selecao.canGrabFocus ? andar.Selecao : andar.Tela.Primeiro;
            if (volta != null) volta.Focus();
            else atual?.Blur();
        }
    }
}
