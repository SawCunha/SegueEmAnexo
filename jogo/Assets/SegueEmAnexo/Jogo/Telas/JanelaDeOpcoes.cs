using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>As quatro abas. Tudo vale na hora, menos a resolução, que espera "Aplicar".</summary>
    public sealed class JanelaDeOpcoes : Janela
    {
        private static readonly int[] Tamanhos = { 100, 125, 150 };

        private readonly Button[] _abas = new Button[4];
        private readonly VisualElement[] _paineis = new VisualElement[4];
        private readonly Deslizante[] _volumes = new Deslizante[4];
        private readonly OpcoesDeTela _tela;
        private readonly Chave _pausar, _movimento, _clarao;
        private readonly Seletor _texto;
        private readonly Label _erro;
        private AbaDeOpcoes _aba;

        public JanelaDeOpcoes(JogoEmCena jogo, VisualElement raiz) : base(jogo, raiz)
        {
            var nomes = new[] { "som", "tela", "jogo", "conforto" };
            for (var i = 0; i < nomes.Length; i++)
            {
                var aba = (AbaDeOpcoes)i;
                _abas[i] = raiz.Q<Button>("aba-" + nomes[i]);
                _paineis[i] = raiz.Q("painel-" + nomes[i]);
                _abas[i].clicked += () => Escolher(aba);
                Navegacao.BaixoVaiPara(_abas[i], () => PrimeiroDaAba);
            }

            var volumes = new[] { "geral", "musica", "efeitos", "videos" };
            for (var i = 0; i < volumes.Length; i++)
            {
                var canal = (Volume)i;
                _volumes[i] = raiz.Q<Deslizante>("volume-" + volumes[i]);
                _volumes[i].Mudou += valor => Opcoes.MudarVolume(canal, valor);
                _volumes[i].Soltou += () => jogo.Som.Amostra(canal);
            }

            _tela = new OpcoesDeTela(jogo, _paineis[(int)AbaDeOpcoes.Tela]);
            _pausar = raiz.Q<Chave>("pausar");
            _pausar.Mudou += ligada => Opcoes.PausarSemFoco = ligada;
            _movimento = raiz.Q<Chave>("menos-movimento");
            _movimento.Mudou += ligada => Opcoes.MenosMovimento = ligada;
            _clarao = raiz.Q<Chave>("menos-clarao");
            _clarao.Mudou += ligada => Opcoes.MenosClarao = ligada;
            _texto = raiz.Q<Seletor>("tamanho-do-texto");
            _texto.Mudou += i => Opcoes.TamanhoDoTexto = Tamanhos[i];
            _erro = raiz.Q<Label>("erro");
            raiz.Q<Button>("restaurar").clicked += () =>
            {
                Opcoes.Restaurar(_aba);
                Mostrar();
            };

            // A primeira linha de cada aba sobe para a aba dela, e não para a que estiver mais perto.
            for (var i = 0; i < _paineis.Length; i++)
            {
                var indice = i;
                if (Primeira(_paineis[i]) is VisualElement primeira) Navegacao.CimaVaiPara(primeira, () => _abas[indice]);
            }
        }

        public override VisualElement Primeiro => _abas[(int)_aba];

        private VisualElement PrimeiroDaAba => Primeira(_paineis[(int)_aba]) ?? Voltar;

        public override void AoAbrir()
        {
            _erro.style.display = DisplayStyle.None;
            Escolher(AbaDeOpcoes.Som);
        }

        public override void AoFechar() => Opcoes.Gravar();

        public override void AoCancelar()
        {
            // A janela só fica se a pessoa precisa saber que não gravou; na segunda vez, fecha.
            if (_erro.style.display == DisplayStyle.None && !Opcoes.Gravar()) _erro.style.display = DisplayStyle.Flex;
            else base.AoCancelar();
        }

        public override void Atualizar(float passo) => _tela.Atualizar();

        public void Escolher(AbaDeOpcoes aba)
        {
            _aba = aba;
            for (var i = 0; i < _abas.Length; i++)
            {
                _abas[i].EnableInClassList("aba--ativa", i == (int)aba);
                _paineis[i].style.display = i == (int)aba ? DisplayStyle.Flex : DisplayStyle.None;
            }
            Mostrar();
        }

        private void Mostrar()
        {
            for (var i = 0; i < _volumes.Length; i++) _volumes[i].Definir(Opcoes.VolumeDe((Volume)i));
            _tela.Mostrar();
            _pausar.Definir(Opcoes.PausarSemFoco);
            _movimento.Definir(Opcoes.MenosMovimento);
            _clarao.Definir(Opcoes.MenosClarao);
            _texto.Definir(Array.ConvertAll(Tamanhos, t => t + "%"), Array.IndexOf(Tamanhos, Opcoes.TamanhoDoTexto));
        }

        private static VisualElement Primeira(VisualElement painel) => painel.Query<LinhaDeOpcao>().First();
    }
}
