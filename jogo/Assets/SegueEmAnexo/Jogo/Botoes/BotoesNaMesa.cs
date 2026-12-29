using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>
    /// Os botões do sistema: acha o que foi clicado, abre a resposta e cuida das janelinhas. Da sexta só lê: nenhum comando sai daqui.
    /// Um clique num botão vale quando é curto e sem mover; o resto do gesto continua sendo da mesa. Em cima de uma janelinha, o gesto é dela,
    /// e a mesa nem fica sabendo. As janelinhas dividem a pilha com as janelas da mesa: a ordem é a de <see cref="Mesa.NovaFrente"/>.
    /// </summary>
    public sealed class BotoesNaMesa : IDonoDasJanelinhas
    {
        internal const string ClasseDaJanela = "janela-da-mesa";
        private const float Borda = 8f; // entre a janelinha e o fim da tela

        private sealed class Botao
        {
            public string Id;
            public VisualElement[] Elementos;
            /// <summary>A janela da mesa onde ele está. Null: menu de cima, doca ou barra, que ficam na frente de todas.</summary>
            public VisualElement Janela;
            /// <summary>Um botão que serve para alguma coisa, como o "Responder": sem piada.</summary>
            public Button DeVerdade;
            public float FolgaX, FolgaY;
            public Rect Area; // no palco
        }

        private readonly VisualElement _mesa, _raiz, _camada, _menus, _marcaNaJanela, _marcaNaFrente;
        private readonly DadosDosBotoes _dados;
        private readonly Numeros _numeros;
        private readonly SonsDaInterface _sons;
        private readonly Rect _limites, _doca;
        private readonly GestosDasJanelas _gestos;
        private readonly RespostasDosBotoes _respostas;
        private readonly Botao[] _botoes;
        private readonly List<Botao> _deVerdade = new List<Botao>();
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
            _limites = Rect.MinMaxRect(Borda, m.JanelaDeY, m.Largura - Borda, m.Chao - Borda);
            // A bandeja e o que sai dela para cima.
            _doca = new Rect(m.Doca[0], m.Doca[1], m.Doca[2], m.Doca[3]);
            foreach (var janela in numeros.Janelas)
                if (janela.Fixa) _doca.yMin = Mathf.Min(_doca.yMin, janela.Y);
            _raiz = raiz;
            _numeros = numeros;
            _dados = DadosDosBotoes.Ler(Textos.LerArquivo("Dados/botoes"));
            _respostas = new RespostasDosBotoes(_dados, new Sorteio((ulong)DateTime.UtcNow.Ticks));
            _mesa = raiz.Q("mesa");
            _camada = raiz.Q("janelas");
            _menus = raiz.Q("menus-abertos");
            var marcas = raiz.Q("marcas-dos-botoes");
            // A do botão de uma janela fica logo na frente dela, e atrás de quem a cobre.
            _marcaNaJanela = Montagem.Novo("marca-do-botao", _camada, true);
            _marcaNaFrente = Montagem.Novo("marca-do-botao", marcas, true);
            _marcaNaJanela.Aparecer(false);
            _marcaNaFrente.Aparecer(false);
            _balao = new BalaoDoBotao(marcas, _dados.Fala);
            _gestos = new GestosDasJanelas(_dados, _balao, sons);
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
        /// <summary>O lugar da janelinha da frente na pilha, ou zero.</summary>
        public long Frente
        {
            get
            {
                long maior = 0;
                foreach (var janelinha in _janelinhas) maior = Math.Max(maior, janelinha.Frente);
                return maior;
            }
        }
        /// <summary>Uma janelinha ou um menu aberto está na frente do que a mesa tem neste ponto.</summary>
        public bool Cobre(Vector2 onde) => _sexta != null && DaFrenteEm(onde) != null;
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
                if (pai.ClassListContains(ClasseDaJanela)) botao.Janela = pai;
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
            // Botão da interface recebe o clique mesmo coberto, e não deixa a janela dele subir. Aqui ele entra na fila dos outros.
            _deVerdade.Clear();
            _camada.Query<Button>().ForEach(b =>
            {
                b.pickingMode = PickingMode.Ignore;
                var janela = b.parent;
                while (!janela.ClassListContains(ClasseDaJanela)) janela = janela.parent;
                _deVerdade.Add(new Botao { Id = b.name, Elementos = new VisualElement[] { b }, Janela = janela, DeVerdade = b });
            });
        }

        /// <summary>Fecha tudo e devolve cada coisa ao lugar.</summary>
        public void Limpar()
        {
            Largar();
            while (_janelinhas.Count > 0) Fechar(_janelinhas[0]);
            if (_sexta != null) _sexta.Mesa.FrenteDeFora = 0;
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
            Empilhar();
            // Quem está se mexendo continua valendo onde estava.
            if (!_efeitos.Algum)
            {
                foreach (var botao in _botoes) botao.Area = ComFolga(botao);
                foreach (var botao in _deVerdade) botao.Area = botao.DeVerdade.resolvedStyle.display == DisplayStyle.None ? default : ComFolga(botao);
            }
            PorDeLado();
            Sobrevoar(ponteiro);
        }

        /// <summary>O que a pessoa fez com as janelas de verdade ganha som e, de vez em quando, um comentário.</summary>
        public void Reagir(IReadOnlyList<Acontecimento> acontecimentos) => _gestos.Reagir(acontecimentos);

        // Quem leva um ícone ou uma peça precisa ver o alvo atrás delas, e no lugar e no tamanho em que a colisão está.
        // Elas não contam para as regras: enquanto algo está na mão ou no ar, ficam translúcidas, e vale o que se vê através delas.
        private void PorDeLado()
        {
            var mesa = _sexta.Mesa;
            var deLado = mesa.PecaNaMao != null;
            for (var i = 0; i < mesa.Icones.Count && !deLado; i++) deLado = mesa.Icones[i].Estado == EstadoDoIcone.NaMao || mesa.Icones[i].Estado == EstadoDoIcone.Voando;
            if (deLado == _deLado) return;
            _deLado = deLado;
            foreach (var janelinha in _janelinhas) janelinha.Raiz.EnableInClassList("janelinha--de-lado", deLado);
            if (deLado) _efeitos.Limpar();
        }

        // A ordem de chegada, que diz qual sai primeiro quando há demais, é a da lista; a de cima, a da pilha.
        private void Empilhar()
        {
            foreach (var janelinha in _janelinhas) janelinha.Subir(_sexta.Mesa);
            var frente = _sexta.Mesa.FrenteDeFora = Frente;
            var ativa = !_sexta.Mesa.SemFoco && _sexta.Mesa.Ativa == null;
            foreach (var janelinha in _janelinhas) janelinha.MostrarAtiva(ativa && janelinha.Frente == frente);
        }

        // ---------------------------------------------------------------- ponteiro

        private void AoApertar(PointerDownEvent e)
        {
            if (e.button != 0 || !Pode) return;
            Largar(); // se o jogo perdeu o foco no meio de um arrasto, o "soltou" nunca veio
            var onde = _mesa.WorldToLocal((Vector2)e.position);
            var janelinha = DaFrenteEm(onde);
            FecharMenus(janelinha);
            if (janelinha == null && _sexta.Mesa.MostrarAreaDeTrabalho.Contem(onde.x, onde.y)) FecharTodas();
            _apertouEm = onde;
            _apertouAs = Time.unscaledTime;
            _moveu = false;
            if (janelinha == null)
            {
                // Pode virar clique num botão; até lá, o gesto é da mesa.
                _botao = BotaoEm(onde);
                if (_botao == null) return;
                _dedo = e.pointerId;
                if (_botao.Janela != null) return;
                // Menu, doca e barra estão na frente: a janela que passa por baixo não sente nada.
                _mesa.CapturePointer(_dedo);
                e.StopImmediatePropagation();
                return;
            }
            _dedo = e.pointerId;
            _janelinha = janelinha;
            _zona = janelinha.ZonaEm(e.position);
            _arrasta = _zona == null && janelinha.Titulo != null && janelinha.Titulo.worldBound.Contains(e.position);
            _pega = janelinha.Canto - onde;
            janelinha.PedirFrente();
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
            if (janelinha != null || botao.Janela == null)
            {
                if (_mesa.HasPointerCapture(dedo)) _mesa.ReleasePointer(dedo);
                e.StopImmediatePropagation();
            }
            if (janelinha != null)
            {
                if (zona == null || janelinha.ZonaEm(e.position) != zona || !Pode) return;
                if (zona.Fecha) _sons.Voltar();
                else _sons.Clicar();
                zona.Clicou();
            }
            else if (curto && Pode && botao.DeVerdade != null) Apertar(botao.DeVerdade);
            else if (curto && Pode)
            {
                _sons.Clicar();
                Clicar(botao);
            }
        }

        // O caminho do teclado: o botão faz o que faz, com o som dele.
        private static void Apertar(Button botao)
        {
            using var evento = NavigationSubmitEvent.GetPooled();
            evento.target = botao;
            botao.SendEvent(evento);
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

        // Peça solta e ícone no ar ficam na frente de tudo isto: quem clica neles quer pegar. O ícone parado fica atrás das janelas.
        private bool DaMesa(Vector2 onde) => IconeOuPecaEm(_sexta.Mesa, _numeros.Mao.RaioDePegar, onde);

        internal static bool IconeOuPecaEm(Mesa mesa, float raio, Vector2 onde)
        {
            for (var i = 0; i < mesa.Icones.Count; i++)
                if (mesa.Icones[i].Estado != EstadoDoIcone.EmCasa && (new Vector2(mesa.Icones[i].X, mesa.Icones[i].Y) - onde).sqrMagnitude <= raio * raio) return true;
            for (var i = 0; i < mesa.Pecas.Count; i++)
                if (mesa.Pecas[i].Estado == EstadoDaPeca.Solta && mesa.AreaDa(mesa.Pecas[i]).Contem(onde.x, onde.y)) return true;
            return false;
        }

        /// <summary>A janelinha que se vê neste ponto, ou null: nenhuma, ou ela está atrás de outra coisa.</summary>
        private Janelinha DaFrenteEm(Vector2 onde)
        {
            var noPainel = _mesa.LocalToWorld(onde);
            Janelinha daFrente = null;
            foreach (var janelinha in _janelinhas)
            {
                if (!janelinha.Posta || !janelinha.Contem(noPainel)) continue;
                if (janelinha.EhMenu) return janelinha;
                if (daFrente == null || janelinha.Frente > daFrente.Frente) daFrente = janelinha;
            }
            if (daFrente == null || DaMesa(onde) || NaFrenteDeTudo(onde)) return null;
            var daMesa = _sexta.Mesa.JanelaEm(onde.x, onde.y);
            return daMesa == null || daFrente.Frente > daMesa.Frente && !daMesa.Modelo.Fixa ? daFrente : null;
        }

        private bool NaFrenteDeTudo(Vector2 onde)
        {
            if (_sexta.Mesa.AcimaDasJanelas(onde.x, onde.y)) return true;
            foreach (var botao in _botoes)
                if (botao.Janela == null && botao.Area.Contains(onde)) return true;
            return false;
        }

        private Botao BotaoEm(Vector2 onde)
        {
            if (DaMesa(onde)) return null;
            foreach (var botao in _botoes)
                if (botao.Janela == null && botao.Area.Contains(onde)) return botao;
            var janela = _sexta.Mesa.JanelaEm(onde.x, onde.y)?.Id;
            if (janela == null) return null;
            foreach (var botao in _deVerdade)
                if (botao.Janela.name == janela && botao.Area.Contains(onde)) return botao;
            foreach (var botao in _botoes)
                if (botao.Janela != null && botao.Janela.name == janela && botao.Area.Contains(onde)) return botao;
            return null;
        }

        private void Sobrevoar(Vector2 ponteiro)
        {
            var mesa = _sexta.Mesa;
            var naMao = _dedo >= 0 && _moveu || mesa.IconeNaMao != null || mesa.PecaNaMao != null || mesa.JanelaNaMao != null;
            var noPainel = _mesa.LocalToWorld(ponteiro);
            var janelinha = naMao ? null : DaFrenteEm(ponteiro);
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
                _marcaNaJanela.Aparecer(NaPilha(botao));
                _marcaNaFrente.Aparecer(botao != null && !NaPilha(botao));
            }
            if (NaPilha(botao) && _camada.IndexOf(_marcaNaJanela) != _camada.IndexOf(botao.Janela) + 1) _marcaNaJanela.PlaceInFront(botao.Janela);
            if (botao == null || !mudou && botao.Area == _areaDaMarca) return;
            var marca = NaPilha(botao) ? _marcaNaJanela : _marcaNaFrente;
            if (mudou || botao.Area.size != _areaDaMarca.size)
            {
                marca.style.width = botao.Area.width;
                marca.style.height = botao.Area.height;
            }
            _areaDaMarca = botao.Area;
            marca.Mover(_areaDaMarca.x, _areaDaMarca.y);
        }

        // Os alvos da doca são janelas para as regras, mas ficam na frente das outras.
        private bool NaPilha(Botao botao) => botao?.Janela != null && botao.Janela.parent == _camada;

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
                janelinha.Abrir(area, canto, _limites, _doca);
                janelinha.Raiz.EnableInClassList("janelinha--de-lado", _deLado);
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
            TipoDeResposta.Menu => new JanelinhaDeMenu(_menus, resposta, this),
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
            else if (item.Faz != null) Responder(id, item.Faz, qual.Botao, !qual.EhMenu ? qual.Canto : (Vector2?)null);
        }

        void IDonoDasJanelinhas.Fechar(Janelinha qual) => Fechar(qual);

        private void Fechar(Janelinha qual)
        {
            if (_janelinha == qual) Largar();
            _janelinhas.Remove(qual);
            _deQuem.Remove(qual);
            qual.Raiz.RemoveFromHierarchy();
        }

        // Janelinha não tem botão na barra: quem pede a área de trabalho as dispensa.
        private void FecharTodas()
        {
            while (_janelinhas.Count > 0) Fechar(_janelinhas[0]);
            _sexta.Mesa.FrenteDeFora = 0;
        }

        private void FecharMenus(Janelinha menos)
        {
            for (var i = _janelinhas.Count - 1; i >= 0; i--)
                if (_janelinhas[i].EhMenu && _janelinhas[i] != menos) Fechar(_janelinhas[i]);
        }
    }
}
