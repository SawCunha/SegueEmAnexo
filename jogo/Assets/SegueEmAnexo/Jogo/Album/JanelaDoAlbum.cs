using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>
    /// As molduras do save em uso e, ao lado, a que está selecionada: imagem, receita, data e história, ou a pista, se ela ainda estiver vazia.
    /// Só mostra o que <see cref="AlbumNaTela"/> entrega.
    /// </summary>
    public sealed class JanelaDoAlbum : Janela
    {
        private const int Colunas = 5;
        private const float PassoDaRolagem = 120f;

        private readonly VisualElement _abas, _grade, _detalhe, _cheia, _vazia, _imagem, _receita, _historia, _pista;
        private readonly Label _contagem, _modoTexto, _nome, _receitaTexto, _data, _comeco, _meio, _fim, _chefe, _pistaTexto;
        private readonly Button _abaSemRh, _abaComRh, _rever;
        private readonly ScrollView _rolo;
        private readonly List<VisualElement> _pecas = new List<VisualElement>();

        private CatalogoDeFinais _finais;
        private HistoriasDosFinais _historias;
        private Modo _modo;
        private int? _pedida;
        private VisualElement _atual;

        public JanelaDoAlbum(JogoEmCena jogo, VisualElement raiz) : base(jogo, raiz)
        {
            _abas = raiz.Q("abas");
            _grade = raiz.Q("grade");
            _detalhe = raiz.Q("detalhe");
            _cheia = raiz.Q("cheia");
            _vazia = raiz.Q("vazia");
            _imagem = raiz.Q("imagem");
            _receita = raiz.Q("receita");
            _historia = raiz.Q("historia");
            _pista = raiz.Q("pista");
            _contagem = raiz.Q<Label>("contagem");
            _modoTexto = raiz.Q<Label>("modo");
            _nome = raiz.Q<Label>("nome");
            _receitaTexto = raiz.Q<Label>("receita-texto");
            _data = raiz.Q<Label>("data");
            _comeco = raiz.Q<Label>("comeco");
            _meio = raiz.Q<Label>("meio");
            _fim = raiz.Q<Label>("fim");
            _chefe = raiz.Q<Label>("chefe");
            _pistaTexto = raiz.Q<Label>("pista-texto");
            _abaSemRh = raiz.Q<Button>("aba-sem-rh");
            _abaComRh = raiz.Q<Button>("aba-com-rh");
            _rever = raiz.Q<Button>("rever");
            _rolo = raiz.Q<ScrollView>("rolo");
            _rolo.focusable = _rolo.verticalScroller.slider.focusable = false; // quem recebe a seleção é o painel inteiro

            _abaSemRh.clicked += () => Montar(Modo.SemRh, null);
            _abaComRh.clicked += () => Montar(Modo.ComRh, null);
            _rever.clicked += Rever;
            foreach (var aba in new[] { _abaSemRh, _abaComRh }) Navegacao.BaixoVaiPara(aba, () => _atual);
            Navegacao.Guiar(_detalhe, AndarNoPainel);
            Navegacao.Guiar(Voltar, d => d == NavigationMoveEvent.Direction.Up ? _atual : d == NavigationMoveEvent.Direction.Right && TemVideo ? _rever : null);
            Navegacao.Guiar(_rever, d => d == NavigationMoveEvent.Direction.Up ? _detalhe : d == NavigationMoveEvent.Direction.Left ? Voltar : null);
        }

        public override VisualElement Primeiro => _atual ?? Voltar;

        /// <summary>As histórias escritas. Um modo sem nenhuma não ganha aba. Os testes trocam.</summary>
        public HistoriasDosFinais Historias
        {
            get => _historias ??= HistoriasDosFinais.Ler(Textos.LerArquivo("Dados/historias.pt-BR"));
            set => _historias = value;
        }

        private static MolduraNaTela Moldura(VisualElement peca) => (MolduraNaTela)peca.userData;
        private bool TemVideo => _atual != null && Moldura(_atual).Pasta != null;
        private bool TemComRh => Historias.TemAlguma(Album.ComRh);

        /// <param name="final">A moldura que já abre selecionada. Null: a primeira nova ou, sem nova, a primeira cheia.</param>
        public void Abrir(int? final, Modo modo)
        {
            _pedida = final;
            _modo = modo;
            Jogo.Pilha.Abrir(this);
        }

        public override void AoAbrir()
        {
            _finais ??= LeitorDaPartida.LerFinais();
            _atual = null;
            Montar(_modo, _pedida);
        }

        /// <summary>O vídeo acabou: "Assistir" pode ter virado "Rever". A seleção fica onde estava.</summary>
        public override void AoVoltar() => Montar(_modo, Moldura(_atual).Final);

        // Só as imagens pesam. Elas saem da memória junto com a janela.
        public override void AoFechar()
        {
            _grade.Clear();
            _pecas.Clear();
            _receita.Clear();
            _imagem.style.backgroundImage = StyleKeyword.None;
            Resources.UnloadUnusedAssets();
        }

        // ---------------------------------------------------------------- a grade

        private void Montar(Modo modo, int? escolhida)
        {
            var save = ServicoDeSaves.Atual;
            _modo = TemComRh ? modo : Modo.SemRh;
            _contagem.text = Textos.De("menu.contagem", save.Molduras, save.MoldurasTotal);
            _modoTexto.text = _abaSemRh.text = Textos.De("album.sem-rh", save.MoldurasDe(Album.SemRh), Finais.PorModo);
            _abaComRh.text = Textos.De("album.com-rh", save.MoldurasDe(Album.ComRh), Finais.PorModo);
            Ligar(_abas, TemComRh);
            Ligar(_modoTexto, !TemComRh); // uma aba sozinha pareceria um botão que não faz nada
            _abaSemRh.EnableInClassList("aba--ativa", _modo == Modo.SemRh);
            _abaComRh.EnableInClassList("aba--ativa", _modo == Modo.ComRh);

            _grade.Clear();
            _pecas.Clear();
            VisualElement fileira = null;
            foreach (var moldura in AlbumNaTela.Montar(save, _finais, Historias, _modo))
            {
                if (_pecas.Count % Colunas == 0) _grade.Add(fileira = JanelaDeSaves.Criar(new VisualElement(), "album-fileira"));
                var peca = CriarPeca(moldura, _pecas.Count);
                _pecas.Add(peca);
                fileira.Add(peca);
            }
            _atual = null;
            Mostrar(_pecas.Find(p => Moldura(p).Final == escolhida) ?? _pecas.Find(p => Moldura(p).Nova) ?? _pecas.Find(p => Moldura(p).Cheia) ?? _pecas[0]);
        }

        private VisualElement CriarPeca(MolduraNaTela m, int lugar)
        {
            var peca = JanelaDeSaves.Criar(new VisualElement { focusable = true, name = "moldura-" + m.Final, userData = m }, "album-peca");
            var moldura = Por(peca, "album-moldura", m.Cheia ? "fim-moldura" : "album-moldura--vazia");
            if (m.Cheia)
            {
                moldura.EnableInClassList("fim-moldura--com-rh", m.Modo == Modo.ComRh);
                Por(moldura, "album-miniatura").style.backgroundImage = Imagem(m);
                if (!m.VideoVisto) Por(moldura, "album-assistir");
            }
            else if (m.IconeDaPista != null)
            {
                Por(moldura, "album-icone-da-pista").style.backgroundImage = Fundo(Peca(m.IconeDaPista));
                Por(moldura, "fim-pista-desenho", "album-lupa");
            }
            else Por(moldura, "album-interrogacao");
            peca.Add(JanelaDeSaves.Criar(new Label(m.Final.ToString()) { pickingMode = PickingMode.Ignore }, "album-numero"));
            if (m.Nova) peca.Add(JanelaDeSaves.Criar(new Label(Textos.De("conquistas.nova")) { pickingMode = PickingMode.Ignore }, "etiqueta-nova"));
            Por(peca, "foco");
            peca.RegisterCallback<FocusEvent>(_ => Mostrar(peca));
            peca.RegisterCallback<NavigationSubmitEvent>(e =>
            {
                if (TemVideo) _rever.Focus();
                e.StopPropagation();
            });
            Navegacao.Guiar(peca, direcao => Vizinha(lugar, direcao));
            return peca;
        }

        private Focusable Vizinha(int lugar, NavigationMoveEvent.Direction direcao)
        {
            var coluna = lugar % Colunas;
            switch (direcao)
            {
                case NavigationMoveEvent.Direction.Left: return coluna > 0 ? _pecas[lugar - 1] : null;
                case NavigationMoveEvent.Direction.Right: return coluna + 1 < Colunas ? _pecas[lugar + 1] : _detalhe;
                case NavigationMoveEvent.Direction.Up: return lugar >= Colunas ? _pecas[lugar - Colunas] : !TemComRh ? null : _modo == Modo.SemRh ? _abaSemRh : _abaComRh;
                case NavigationMoveEvent.Direction.Down: return lugar + Colunas < _pecas.Count ? _pecas[lugar + Colunas] : Voltar;
                default: return null;
            }
        }

        // ---------------------------------------------------------------- o painel

        private void Mostrar(VisualElement peca)
        {
            if (peca == _atual) return;
            // A moldura aberta já não é nova no save, mas a etiqueta dela só sai quando a seleção vai para outra: senão ninguém a veria.
            _atual?.Q(className: "etiqueta-nova")?.RemoveFromHierarchy();
            _atual = peca;
            var m = Moldura(peca);
            _rolo.scrollOffset = Vector2.zero;
            _nome.text = Textos.De("album.nome", m.Final, m.Nome ?? Textos.De("album.escondido"));
            Ligar(_cheia, m.Cheia);
            Ligar(_vazia, !m.Cheia);
            Ligar(_rever, m.Pasta != null);
            if (m.Cheia) MostrarCheia(m);
            else
            {
                Ligar(_pista, m.Pista != null);
                _pistaTexto.text = m.Pista ?? "";
                foreach (var texto in new[] { _receitaTexto, _data, _comeco, _meio, _fim, _chefe }) texto.text = ""; // nada da última cheia fica para trás
                _receita.Clear();
                _imagem.style.backgroundImage = StyleKeyword.None;
            }
        }

        private void MostrarCheia(MolduraNaTela m)
        {
            _imagem.style.backgroundImage = Imagem(m);
            _data.text = Textos.De("album.data", Textos.Data(m.Data.Value));
            _rever.text = m.VideoVisto ? Textos.De("album.rever") : Textos.De("album.assistir");
            _receita.Clear();
            var passos = m.Receita ?? new ArremessoCerto[0];
            foreach (var passo in passos)
            {
                var linha = Por(_receita, "album-passo");
                Por(linha, "album-ingrediente").style.backgroundImage = Fundo(Peca(passo.Icone));
                var alvo = Peca(passo.Alvo);
                if (alvo == null) continue; // uma janela, por exemplo, não tem desenho próprio: fica só no texto
                linha.Add(JanelaDeSaves.Criar(new Label("→") { pickingMode = PickingMode.Ignore }, "album-seta"));
                Por(linha, "album-ingrediente").style.backgroundImage = Fundo(alvo);
            }
            _receitaTexto.text = string.Join("\n", passos.Select(p => Textos.De("album.receita", Textos.De("mesa.icone." + p.Icone), Textos.De("mesa.alvo." + p.Alvo))));
            Ligar(_historia, m.Historia != null);
            _comeco.text = m.Historia?.Comeco;
            _meio.text = m.Historia?.Meio;
            _fim.text = m.Historia?.Fim;
            _chefe.text = m.Historia?.Chefe;
            if (ServicoDeSaves.Atual.VerMoldura(m.Final, m.Modo)) Jogo.Gravar();
        }

        // As setas rolam o texto; no fim dele, descem para o botão.
        private Focusable AndarNoPainel(NavigationMoveEvent.Direction direcao)
        {
            var (agora, fim) = (_rolo.scrollOffset.y, _rolo.verticalScroller.highValue);
            switch (direcao)
            {
                case NavigationMoveEvent.Direction.Left: return _atual;
                case NavigationMoveEvent.Direction.Up when agora > 0f:
                    _rolo.scrollOffset = new Vector2(0f, Mathf.Max(0f, agora - PassoDaRolagem));
                    return null;
                case NavigationMoveEvent.Direction.Down when agora < fim - 1f:
                    _rolo.scrollOffset = new Vector2(0f, Mathf.Min(fim, agora + PassoDaRolagem));
                    return null;
                case NavigationMoveEvent.Direction.Down: return TemVideo ? _rever : Voltar;
                default: return null;
            }
        }

        private void Rever()
        {
            var m = Moldura(_atual);
            Jogo.TelaDeRever.Assistir(m.Pasta, m.Final, m.Modo);
        }

        // ---------------------------------------------------------------- miudezas

        private static StyleBackground Imagem(MolduraNaTela m) => Fundo(m.Pasta == null ? null : Resources.Load<Texture2D>($"{m.Pasta}/moldura-{TelaDeFim.Versao(m.Modo)}"));
        private static Texture2D Peca(string id) => Resources.Load<Texture2D>($"Partida/{id}_normal");
        private static StyleBackground Fundo(Texture2D imagem) => imagem == null ? StyleKeyword.None : new StyleBackground(imagem);

        private static VisualElement Por(VisualElement pai, params string[] classes)
        {
            var elemento = JanelaDeSaves.Criar(new VisualElement { pickingMode = PickingMode.Ignore }, classes);
            pai.Add(elemento);
            return elemento;
        }

        private static void Ligar(VisualElement parte, bool ligada) => parte.style.display = ligada ? DisplayStyle.Flex : DisplayStyle.None;
    }
}
