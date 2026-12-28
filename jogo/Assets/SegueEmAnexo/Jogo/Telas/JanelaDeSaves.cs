using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>"Quem está usando este computador?" Escolher um save volta ao menu com ele em uso.</summary>
    public sealed class JanelaDeSaves : Janela
    {
        private readonly VisualElement _lista;
        private VisualElement _primeiro;

        public JanelaDeSaves(JogoEmCena jogo, VisualElement raiz) : base(jogo, raiz) => _lista = raiz.Q("lista");

        public override VisualElement Primeiro => _primeiro ?? Voltar;

        public override void AoAbrir() => Mostrar();

        private void Mostrar()
        {
            _lista.Clear();
            _primeiro = null;
            for (var numero = 1; numero <= RepositorioDeSaves.Quantidade; numero++) _lista.Add(CriarLinha(ServicoDeSaves.Resumir(numero)));
        }

        private VisualElement CriarLinha(ResumoDoSave resumo)
        {
            var numero = resumo.Numero;
            var emUso = ServicoDeSaves.Atual?.Numero == numero;
            var linha = Criar(new VisualElement(), "caixa", "save");
            var textos = Criar(new VisualElement(), "save-textos");
            linha.Add(textos);
            textos.Add(Criar(new Label(Textos.De("saves.nome", numero) + (emUso ? $" · {Textos.De("saves.emuso")}" : "")), "save-nome"));

            var (texto, botao) = resumo.Estado switch
            {
                EstadoDoSave.Vazio => (Textos.De("saves.vazio"), "saves.novo"),
                EstadoDoSave.Danificado => (Textos.De("saves.danificado"), "saves.comecar"),
                EstadoDoSave.MaisNovo => (Textos.De("saves.maisnova"), null),
                EstadoDoSave.Ilegivel => (Textos.De("saves.ilegivel"), null),
                _ => ($"{Textos.De("saves.contagem", resumo.Finais, resumo.Conquistas)}\n{Textos.De("saves.salvo", Textos.DataEHora(resumo.SalvoEm.Value))}", "saves.continuar")
            };
            textos.Add(Criar(new Label(texto), "save-detalhe"));

            if (botao != null)
            {
                var usar = Criar(new Button(() => Usar(resumo)) { name = $"usar-{numero}", text = Textos.De(botao) }, "botao", "botao--principal");
                linha.Add(usar);
                if (emUso || _primeiro == null) _primeiro = usar;
            }
            if (resumo.Estado != EstadoDoSave.Vazio && resumo.Estado != EstadoDoSave.Ilegivel)
                linha.Add(Criar(new Button(() => PerguntarSeApaga(numero)) { name = $"apagar-{numero}", text = Textos.De("saves.apagar") }, "botao", "botao--apagar"));
            return linha;
        }

        private void Usar(ResumoDoSave resumo)
        {
            ServicoDeSaves.Abrir(resumo.Numero);
            // Um save novo já aparece na lista; no danificado, abrir guardou o arquivo ruim à parte.
            if (resumo.Estado == EstadoDoSave.Vazio || resumo.Estado == EstadoDoSave.Danificado) Jogo.Gravar();
            Jogo.Pilha.VoltarPara(Jogo.Menu);
        }

        private void PerguntarSeApaga(int numero) =>
            Jogo.Pergunta.Fazer(Textos.De("saves.apagar.titulo"), Textos.De("saves.apagar.pergunta", numero), Textos.De("saves.manter"), null, Textos.De("saves.apagar"), () => Apagar(numero), apaga: true);

        private void Apagar(int numero)
        {
            var erro = ServicoDeSaves.Apagar(numero);
            Mostrar();
            if (erro == null) return;
            UnityEngine.Debug.LogWarning($"Save {numero} não apagado: {erro}");
            Jogo.Pergunta.Fazer(Textos.De("saves.apagar.titulo"), Textos.De("saves.apagar.falhou"), Textos.De("voltar"), null, Textos.De("gravar.denovo"), () => Apagar(numero));
        }

        internal static T Criar<T>(T elemento, params string[] classes) where T : VisualElement
        {
            foreach (var classe in classes) elemento.AddToClassList(classe);
            return elemento;
        }
    }
}
