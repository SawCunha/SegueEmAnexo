using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>
    /// Os botões do sistema: acha o que foi clicado, abre a resposta e cuida das janelinhas. Da sexta só lê: nenhum comando sai daqui.
    /// Um clique num botão vale quando é curto e sem mover; o resto do gesto continua sendo da mesa. Em cima de uma janelinha, o gesto é dela,
    /// e a mesa nem fica sabendo.
    /// </summary>
    public sealed class BotoesNaMesa : IDonoDasJanelinhas
    {
        internal const string ClasseDaJanela = "janela-da-mesa";
        private const string Barra = "barra-itens";
        private const float Borda = 8f; // entre a janelinha e o fim da tela

        private sealed class Botao
        {
            public string Id;
            public VisualElement[] Elementos;
            /// <summary>A janela da mesa onde ele está. Null: menu de cima, terminal, doca ou barra.</summary>
            public string Janela;
            public bool NaBarra;
            public float FolgaX, FolgaY;
            public Rect Area; // no palco
        }

        private readonly VisualElement _mesa, _raiz, _camada, _marcaNaMesa, _marcaNaBarra;
        private readonly DadosDosBotoes _dados;
        private readonly Numeros _numeros;
        private readonly SonsDaInterface _sons;
        private readonly Rect _limites;
        private readonly RespostasDosBotoes _respostas;
        private readonly Botao[] _botoes;
        private readonly Dictionary<string, VisualElement[]> _achados = new Dictionary<string, VisualElement[]>();
        private readonly EfeitosDosBotoes _efeitos = new EfeitosDosBotoes();
        private readonly BalaoDoBotao _balao;
        private readonly PecasDaMesa _pecas = new PecasDaMesa();
        private readonly List<Janelinha> _janelinhas = new List<Janelinha>();
        private readonly Dictionary<Janelinha, string> _deQuem = new Dictionary<Janelinha, string>();
        private Sexta _sexta;
        private bool _deLado;

        // O gesto de agora.
        private int _dedo = -1;
        private Vector2 _apertouEm;
        private float _apertouAs;
        private bool _moveu;
        private Botao _botao;
        private Janelinha _janelinha;
        private Zona _zona;
        private bool _arrasta;
        private Vector2 _pega;

        // O que está embaixo do mouse.
        private Zona _zonaSob;
        private Botao _botaoSob;
        private Rect _areaDaMarca;

        /// <param name="raiz">A instância de Partida.uxml, já com as janelas montadas.</param>
        public BotoesNaMesa(VisualElement raiz, Numeros numeros, SonsDaInterface sons)
        {
            _sons = sons;
            var m = numeros.Mesa;
            _limites = Rect.MinMaxRect(m.JanelaDeX, m.JanelaDeY, m.Largura - Borda, m.Chao - Borda);
            _raiz = raiz;
            _numeros = numeros;
            _dados = DadosDosBotoes.Ler(Textos.LerArquivo("Dados/botoes"));
            _respostas = new RespostasDosBotoes(_dados, new Sorteio((ulong)DateTime.UtcNow.Ticks));
            _mesa = raiz.Q("mesa");
            _camada = raiz.Q("janelinhas");
            var marcas = raiz.Q("marcas-dos-botoes");
            // Na mesa, a marca fica atrás das janelinhas; na barra, na frente dela.
            _marcaNaMesa = Montagem.Novo("marca-do-botao", _camada.parent, true);
            _marcaNaMesa.PlaceBehind(_camada);
            _marcaNaBarra = Montagem.Novo("marca-do-botao", marcas, true);
            _marcaNaMesa.Aparecer(false);
            _marcaNaBarra.Aparecer(false);
            _balao = new BalaoDoBotao(marcas, _dados.Fala, m.JanelaDeX);
            _botoes = _dados.Botoes.ConvertAll(Montar).ToArray();
            foreach (var botao in _dados.Botoes)
                foreach (var resposta in DadosDosBotoes.Todas(botao))
                {
                    if (resposta.Efeito != null) Achar(resposta.Efeito.Em);
                    if (resposta.Troca != null) Achar(resposta.Troca.Em);
                }
            // Antes da mesa: o que é de uma janelinha para aqui.
            _mesa.RegisterCallback<PointerDownEvent>(AoApertar, TrickleDown.TrickleDown);
            _mesa.RegisterCallback<PointerMoveEvent>(AoMover, TrickleDown.TrickleDown);
            _mesa.RegisterCallback<PointerUpEvent>(AoSoltar, TrickleDown.TrickleDown);
            _mesa.RegisterCallback<PointerCaptureOutEvent>(_ => Largar());
        }

        /// <summary>Uma vez por resposta: o id do botão, em botoes.json, e o tipo dela. Para os testes, o roteiro e os sons próprios que vierem.</summary>
        public event Action<string, TipoDeResposta> AoResponder;
        public DadosDosBotoes Dados => _dados;
        /// <summary>Quantas janelinhas estão abertas, contando o menu.</summary>
        public int Abertas => _janelinhas.Count;
        PecasDaMesa IDonoDasJanelinhas.Pecas => _pecas;

        /// <summary>Quantas vezes já se clicou neste botão desde que o jogo abriu.</summary>
        public int Cliques(string id) => _respostas.Cliques(id);

        /// <summary>Onde o botão está agora, no palco.</summary>
        public Rect AreaDe(string id) => ComFolga(Procurar(id));

        string IDonoDasJanelinhas.Escrever(string texto) => _respostas.Escrever(texto);

        // ---------------------------------------------------------------- preparo

        private Botao Montar(BotaoDoSistema dado)
        {
            var elementos = new List<VisualElement>();
            foreach (var onde in dado.Onde) elementos.AddRange(Achar(onde));
            var botao = new Botao { Id = dado.Id, Elementos = elementos.ToArray(), FolgaX = dado.Folga[0], FolgaY = dado.Folga[1] };
            for (var pai = elementos[0]; pai != null; pai = pai.parent)
            {
                if (pai.ClassListContains(ClasseDaJanela)) botao.Janela = pai.name;
                if (pai.name == Barra) botao.NaBarra = true;
            }
            return botao;
        }

        private VisualElement[] Achar(string onde)
        {
            if (_achados.TryGetValue(onde, out var achados)) return achados;
            var linha = onde[0] == '^';
            var elemento = _raiz;
            foreach (var parte in (linha ? onde.Substring(1) : onde).Split(' '))
            {
                elemento = parte[0] == '#' ? elemento.Q(parte.Substring(1)) : elemento.Q(className: parte.Substring(1));
                if (elemento == null) throw new InvalidOperationException($"botoes.json: \"{onde}\" não existe na tela.");
            }
            return _achados[onde] = linha ? new List<VisualElement>(elemento.parent.Children()).ToArray() : new[] { elemento };
        }

        private Botao Procurar(string id)
        {
            foreach (var botao in _botoes)
                if (botao.Id == id) return botao;
            throw new ArgumentException($"Botão desconhecido: \"{id}\".", nameof(id));
        }

        // ---------------------------------------------------------------- a sexta

        public void Comecar(Sexta sexta)
        {
            Limpar();
            _sexta = sexta;
        }

        /// <summary>Fecha tudo e devolve cada coisa ao lugar.</summary>
        public void Limpar()
        {
            Largar();
            while (_janelinhas.Count > 0) Fechar(_janelinhas[0]);
            _efeitos.Limpar();
            _balao.Limpar();
            Apontar(null, null);
        }

        private bool Pode => _sexta != null && !_sexta.Pausada && !_sexta.Acabou && (_sexta.Atualizacao == null || !_sexta.Atualizacao.Aberta);

        /// <summary>Uma vez por quadro. Na atualização do sistema, tudo espera.</summary>
        /// <param name="ponteiro">No palco.</param>
        public void Desenhar(Vector2 ponteiro, float dt)
        {
            if (!Pode)
            {
                Largar();
                Apontar(null, null);
                return;
            }
            _efeitos.Desenhar(dt);
            _balao.Desenhar(dt);
            for (var i = _janelinhas.Count - 1; i >= 0; i--) _janelinhas[i].Desenhar(_janelinhas, dt);
            // Quem está se mexendo continua valendo onde estava.
            if (!_efeitos.Algum)
                foreach (var botao in _botoes) botao.Area = ComFolga(botao);
            PorDeLado();
            Sobrevoar(ponteiro);
        }

        // Quem leva um ícone ou uma peça precisa ver o alvo atrás delas, e no lugar e no tamanho em que a colisão está.
        private void PorDeLado()
        {
            var deLado = _sexta.Mesa.IconeNaMao != null || _sexta.Mesa.PecaNaMao != null;
            if (deLado == _deLado) return;
            _camada.EnableInClassList("janelinhas--de-lado", _deLado = deLado);
            if (deLado) _efeitos.Limpar();
        }

        // ---------------------------------------------------------------- ponteiro

        private void AoApertar(PointerDownEvent e)
        {
            if (e.button != 0 || !Pode) return;
            Largar(); // se o jogo perdeu o foco no meio de um arrasto, o "soltou" nunca veio
            var onde = _mesa.WorldToLocal((Vector2)e.position);
            var janelinha = DaMesa(onde) ? null : JanelinhaEm(e.position);
            FecharMenus(janelinha);
            _apertouEm = onde;
            _apertouAs = Time.unscaledTime;
            _moveu = false;
            if (janelinha == null)
            {
                // Pode virar clique num botão; até lá, o gesto é da mesa.
                _botao = BotaoEm(onde);
                if (_botao != null) _dedo = e.pointerId;
                return;
            }
            _dedo = e.pointerId;
            _janelinha = janelinha;
            _zona = janelinha.ZonaEm(e.position);
            _arrasta = _zona == null && janelinha.Titulo != null && janelinha.Titulo.worldBound.Contains(e.position);
            _pega = janelinha.Canto - onde;
            TrazerParaFrente(janelinha);
            _mesa.CapturePointer(_dedo);
            e.StopImmediatePropagation();
        }

        private void AoMover(PointerMoveEvent e)
        {
            if (e.pointerId != _dedo) return;
            if ((e.pressedButtons & 1) == 0)
            {
                Largar();
                return;
            }
            var onde = _mesa.WorldToLocal((Vector2)e.position);
            if ((onde - _apertouEm).sqrMagnitude > _dados.CliqueAnda * _dados.CliqueAnda) _moveu = true;
            if (_arrasta) _janelinha.Levar(onde + _pega);
        }

        private void AoSoltar(PointerUpEvent e)
        {
            if (e.pointerId != _dedo || e.button != 0) return;
            var onde = _mesa.WorldToLocal((Vector2)e.position);
            var (botao, janelinha, zona) = (_botao, _janelinha, _zona);
            var curto = !_moveu && (onde - _apertouEm).sqrMagnitude <= _dados.CliqueAnda * _dados.CliqueAnda && Time.unscaledTime - _apertouAs <= _dados.CliqueDura;
            var dedo = _dedo;
            Largar();
            if (janelinha != null)
            {
                if (_mesa.HasPointerCapture(dedo)) _mesa.ReleasePointer(dedo);
                e.StopImmediatePropagation();
                if (zona == null || janelinha.ZonaEm(e.position) != zona || !Pode) return;
                if (zona.Fecha) _sons.Voltar();
                else _sons.Clicar();
                zona.Clicou();
            }
            else if (curto && Pode)
            {
                _sons.Clicar();
                Clicar(botao);
            }
        }

        private void Largar()
        {
            _dedo = -1;
            _botao = null;
            _janelinha = null;
            _zona = null;
            _arrasta = false;
        }

        // ---------------------------------------------------------------- o que está embaixo do ponteiro

        // Ícone e peça ficam na frente de tudo isto: quem clica neles quer pegar.
        private bool DaMesa(Vector2 onde) => IconeOuPecaEm(_sexta.Mesa, _numeros.Mao.RaioDePegar, onde);

        internal static bool IconeOuPecaEm(Mesa mesa, float raio, Vector2 onde)
        {
            for (var i = 0; i < mesa.Icones.Count; i++)
                if ((new Vector2(mesa.Icones[i].X, mesa.Icones[i].Y) - onde).sqrMagnitude <= raio * raio) return true;
            for (var i = 0; i < mesa.Pecas.Count; i++)
                if (mesa.Pecas[i].Estado == EstadoDaPeca.Solta && mesa.AreaDa(mesa.Pecas[i]).Contem(onde.x, onde.y)) return true;
            return false;
        }

        private Janelinha JanelinhaEm(Vector2 noPainel)
        {
            Janelinha daFrente = null;
            foreach (var janelinha in _janelinhas)
                if (janelinha.Posta && janelinha.Contem(noPainel) && (daFrente == null || _camada.IndexOf(janelinha.Raiz) > _camada.IndexOf(daFrente.Raiz))) daFrente = janelinha;
            return daFrente;
        }

        private Botao BotaoEm(Vector2 onde)
        {
            if (DaMesa(onde)) return null;
            string janela = null;
            var ordem = _sexta.Mesa.Ordem;
            for (var i = ordem.Count - 1; i >= 0 && janela == null; i--)
                if (ordem[i].Aberta && ordem[i].Area.Contem(onde.x, onde.y)) janela = ordem[i].Id;
            foreach (var botao in _botoes)
                if (botao.Area.Contains(onde) && (botao.NaBarra || botao.Janela == janela)) return botao;
            return null;
        }

        private void Sobrevoar(Vector2 ponteiro)
        {
            var mesa = _sexta.Mesa;
            var naMao = _dedo >= 0 && _moveu || mesa.IconeNaMao != null || mesa.PecaNaMao != null || mesa.JanelaNaMao != null;
            var noPainel = _mesa.LocalToWorld(ponteiro);
            var janelinha = naMao || DaMesa(ponteiro) ? null : JanelinhaEm(noPainel);
            Apontar(janelinha?.ZonaEm(noPainel), naMao || janelinha != null || _efeitos.Algum ? null : BotaoEm(ponteiro));
        }

        // O sinal de que se clica: uma moldura clara no botão, ou o item aceso na janelinha.
        private void Apontar(Zona zona, Botao botao)
        {
            if (zona != _zonaSob)
            {
                _zonaSob?.Elemento.RemoveFromClassList("sob-o-mouse");
                _zonaSob = zona;
                if (zona != null)
                {
                    zona.Elemento.AddToClassList("sob-o-mouse");
                    _sons.Passar(); // só nas janelinhas: na mesa o mouse passa por botões o tempo todo
                    zona.Chegou?.Invoke();
                }
            }
            var mudou = botao != _botaoSob;
            if (mudou)
            {
                _botaoSob = botao;
                _marcaNaMesa.Aparecer(botao != null && !botao.NaBarra);
                _marcaNaBarra.Aparecer(botao != null && botao.NaBarra);
            }
            if (botao == null || !mudou && botao.Area == _areaDaMarca) return;
            var marca = botao.NaBarra ? _marcaNaBarra : _marcaNaMesa;
            if (mudou || botao.Area.size != _areaDaMarca.size)
            {
                marca.style.width = botao.Area.width;
                marca.style.height = botao.Area.height;
            }
            _areaDaMarca = botao.Area;
            marca.Mover(_areaDaMarca.x, _areaDaMarca.y);
        }

        private Rect ComFolga(Botao botao)
        {
            var area = NoPalco(botao.Elementos);
            return Rect.MinMaxRect(area.xMin - botao.FolgaX, area.yMin - botao.FolgaY, area.xMax + botao.FolgaX, area.yMax + botao.FolgaY);
        }

        private Rect NoPalco(VisualElement[] elementos)
        {
            var area = elementos[0].worldBound;
            for (var i = 1; i < elementos.Length; i++)
            {
                var outra = elementos[i].worldBound;
                area = Rect.MinMaxRect(Mathf.Min(area.xMin, outra.xMin), Mathf.Min(area.yMin, outra.yMin), Mathf.Max(area.xMax, outra.xMax), Mathf.Max(area.yMax, outra.yMax));
            }
            area.position = _mesa.WorldToLocal(area.position);
            return area;
        }

        // ---------------------------------------------------------------- respostas

        private void Clicar(Botao botao) => Responder(botao.Id, _respostas.Clicar(botao.Id), botao.Area, null);

        private void Responder(string id, RespostaDoBotao resposta, Rect area, Vector2? canto)
        {
            if (resposta.Troca != null) ((TextElement)Achar(resposta.Troca.Em)[0]).text = _respostas.Escrever(resposta.Troca.Texto);
            if (resposta.Efeito != null)
            {
                var alvos = Achar(resposta.Efeito.Em);
                foreach (var alvo in alvos) _efeitos.Comecar(alvo, resposta.Efeito.Como, NoPalco(alvos));
            }
            if (resposta.Fala != null) _balao.Dizer(_respostas.Escrever(resposta.Fala), area);
            var janelinha = Criar(resposta);
            if (janelinha != null)
            {
                janelinha.Abrir(area, canto, _limites);
                _janelinhas.Add(janelinha);
                _deQuem[janelinha] = id;
                if (_janelinhas.Count > _dados.JanelinhasAbertas) Fechar(_janelinhas[0]);
            }
            AoResponder?.Invoke(id, resposta.Tipo);
        }

        /// <summary>Mostra uma resposta sem passar pelo clique nem pela insistência, para o roteiro fotografar todas.</summary>
        internal void Mostrar(string id, RespostaDoBotao resposta) => Responder(id, resposta, AreaDe(id), null);

        private Janelinha Criar(RespostaDoBotao resposta) => resposta.Tipo switch
        {
            TipoDeResposta.Menu => new JanelinhaDeMenu(_camada, resposta, this),
            TipoDeResposta.Janela => new JanelinhaDeTexto(_camada, resposta, this),
            TipoDeResposta.Formulario => new JanelinhaDeFormulario(_camada, resposta, this),
            TipoDeResposta.Barra => new JanelinhaDeBarra(_camada, resposta, this),
            _ => null
        };

        void IDonoDasJanelinhas.Escolher(Janelinha qual, ItemClicavel item)
        {
            var id = _deQuem[qual];
            Fechar(qual);
            if (item.Chama != null) Clicar(Procurar(item.Chama));
            else if (item.Faz != null) Responder(id, item.Faz, qual.Botao, qual.Titulo != null ? qual.Canto : (Vector2?)null);
        }

        void IDonoDasJanelinhas.Fechar(Janelinha qual) => Fechar(qual);

        private void Fechar(Janelinha qual)
        {
            if (_janelinha == qual) Largar();
            _janelinhas.Remove(qual);
            _deQuem.Remove(qual);
            qual.Raiz.RemoveFromHierarchy();
        }

        private void FecharMenus(Janelinha menos)
        {
            for (var i = _janelinhas.Count - 1; i >= 0; i--)
                if (_janelinhas[i].Titulo == null && _janelinhas[i] != menos) Fechar(_janelinhas[i]);
        }

        // Só o desenho e o clique: a ordem de chegada, que diz qual sai primeiro, é a da lista.
        private void TrazerParaFrente(Janelinha janelinha) => janelinha.Raiz.BringToFront();
    }
}
