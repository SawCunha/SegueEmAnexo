using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>As medalhas do save em uso, por grupo, e os detalhes da que está selecionada.</summary>
    public sealed class JanelaDeConquistas : Janela
    {
        internal const int Colunas = 6; // cabem na largura de Jogo.uss

        private readonly ScrollView _rolo;
        private readonly Label _contagem, _nome, _raridade, _como, _data, _andamentoTexto;
        private readonly VisualElement _andamento, _cheio;
        private readonly List<List<VisualElement>> _fileiras = new List<List<VisualElement>>();
        private VisualElement _primeira, _ultima;

        public JanelaDeConquistas(JogoEmCena jogo, VisualElement raiz) : base(jogo, raiz)
        {
            _rolo = raiz.Q<ScrollView>("rolo");
            _rolo.verticalScroller.slider.focusable = false; // quem rola é a seleção ou o mouse
            _rolo.focusable = false;
            _contagem = raiz.Q<Label>("contagem");
            _nome = raiz.Q<Label>("nome");
            _raridade = raiz.Q<Label>("raridade");
            _como = raiz.Q<Label>("como");
            _data = raiz.Q<Label>("data");
            _andamento = raiz.Q("andamento");
            _cheio = raiz.Q("andamento-cheio");
            _andamentoTexto = raiz.Q<Label>("andamento-texto");
            Navegacao.Guiar(Voltar, d => d == NavigationMoveEvent.Direction.Up || d == NavigationMoveEvent.Direction.Right ? _ultima : null);
        }

        public override VisualElement Primeiro => _primeira ?? Voltar;

        public override void AoAbrir()
        {
            _rolo.Clear();
            _fileiras.Clear();
            _primeira = _ultima = null;
            _rolo.scrollOffset = Vector2.zero;
            var save = ServicoDeSaves.Atual;
            if (save == null) return; // o menu manda escolher um save antes
            _contagem.text = Textos.De("menu.contagem", save.ConquistasGanhas, save.ConquistasTotal);

            var conquistas = save.Conquistas();
            foreach (var grupo in CatalogoDeConquistas.Grupos)
            {
                var doGrupo = conquistas.Where(c => c.Grupo == grupo).ToList();
                if (doGrupo.Count == 0) continue;
                _rolo.Add(JanelaDeSaves.Criar(new Label(Textos.De("conquistas.grupo." + grupo)), "grupo"));
                VisualElement fileira = null;
                for (var i = 0; i < doGrupo.Count; i++)
                {
                    if (i % Colunas == 0)
                    {
                        _rolo.Add(fileira = JanelaDeSaves.Criar(new VisualElement(), "fileira"));
                        _fileiras.Add(new List<VisualElement>());
                    }
                    var medalha = CriarMedalha(doGrupo[i], _fileiras.Count - 1, i % Colunas);
                    fileira.Add(medalha);
                    _fileiras[_fileiras.Count - 1].Add(medalha);
                }
            }
            _primeira = _fileiras[0][0];
            Mostrar(conquistas.First(c => (ConquistaNaTela)_primeira.userData == c), _primeira);
            if (save.VerConquistas()) Jogo.Gravar();
        }

        private VisualElement CriarMedalha(ConquistaNaTela c, int fileira, int coluna)
        {
            var medalha = JanelaDeSaves.Criar(new VisualElement { focusable = true, name = "medalha-" + c.Id, userData = c }, "medalha");
            if (c.Escondida) medalha.AddToClassList("medalha--secreta");
            else
            {
                medalha.AddToClassList($"medalha--{Desenho(c.Raridade)}{(c.Ganha ? "" : "-apagada")}");
                var texto = c.SemMeta ? "…" : c.Simbolo; // o símbolo de "Todos os finais" é o número deles
                var simbolo = JanelaDeSaves.Criar(new Label(texto) { pickingMode = PickingMode.Ignore }, "medalha-simbolo");
                simbolo.EnableInClassList("medalha-simbolo--longo", texto.Length > 2);
                simbolo.EnableInClassList("medalha-simbolo--apagado", !c.Ganha);
                medalha.Add(simbolo);
            }
            if (c.Nova) medalha.Add(JanelaDeSaves.Criar(new Label(Textos.De("conquistas.nova")) { pickingMode = PickingMode.Ignore }, "etiqueta-nova"));
            medalha.Add(JanelaDeSaves.Criar(new VisualElement { pickingMode = PickingMode.Ignore }, "foco"));
            medalha.RegisterCallback<FocusEvent>(_ => Mostrar(c, medalha));
            Navegacao.Guiar(medalha, direcao => Vizinha(fileira, coluna, direcao));
            return medalha;
        }

        // A busca automática da Unity só acha quem está na mesma coluna, e as fileiras têm tamanhos diferentes.
        private Focusable Vizinha(int fileira, int coluna, NavigationMoveEvent.Direction direcao)
        {
            switch (direcao)
            {
                case NavigationMoveEvent.Direction.Left: return coluna > 0 ? _fileiras[fileira][coluna - 1] : null;
                case NavigationMoveEvent.Direction.Right: return coluna + 1 < _fileiras[fileira].Count ? _fileiras[fileira][coluna + 1] : null;
                case NavigationMoveEvent.Direction.Up when fileira > 0: return Perto(fileira - 1, coluna);
                case NavigationMoveEvent.Direction.Down: return fileira + 1 < _fileiras.Count ? Perto(fileira + 1, coluna) : Voltar;
                default: return null;
            }
        }

        private VisualElement Perto(int fileira, int coluna) => _fileiras[fileira][Mathf.Min(coluna, _fileiras[fileira].Count - 1)];

        private void Mostrar(ConquistaNaTela c, VisualElement medalha)
        {
            _ultima = medalha;
            _rolo.ScrollTo(medalha);
            _nome.text = Textos.De(c.Escondida ? "conquistas.escondida" : $"conquista.{c.Id}.nome");
            _raridade.text = c.Escondida ? "" : Textos.De("conquistas.raridade." + Nome(c.Raridade));
            _como.text = Textos.De(c.Escondida ? "conquistas.escondida.como" : $"conquista.{c.Id}.como{(c.SemMeta ? "-antes" : "")}");
            _data.text = c.Ganha ? Textos.De("conquistas.ganha", Textos.Data(c.Data.Value)) : Textos.De("conquistas.falta");
            _andamento.style.display = _andamentoTexto.style.display = c.TemAndamento && !c.Ganha ? DisplayStyle.Flex : DisplayStyle.None;
            _andamentoTexto.text = Textos.De("menu.contagem", c.Feito, c.Meta);
            _cheio.style.width = Length.Percent(100f * c.Feito / c.Meta);
            _cheio.style.visibility = c.Feito == 0 ? Visibility.Hidden : StyleKeyword.Null;
        }

        private static string Nome(Raridade raridade) => raridade switch { Raridade.Comum => "comum", Raridade.Incomum => "incomum", Raridade.Rara => "rara", _ => "muitoRara" };
        private static string Desenho(Raridade raridade) => raridade == Raridade.MuitoRara ? "muito_rara" : Nome(raridade);
    }
}
