using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>
    /// A área de trabalho desenhada. Lê o estado da sexta e não decide nada: acerto, lugar e tempo vêm do núcleo.
    /// É montada uma vez, na tela azul, e serve a todas as sextas; ver <see cref="Comecar"/>.
    /// </summary>
    internal sealed class MesaDaPartida
    {
        private const float DuracaoDoTremor = 0.13f, ForcaDoTremor = 8f, EntreRecusas = 1.5f;
        private const int TextosDeFolga = 4;

        private readonly DadosDaPartida _dados;
        private readonly VisualElement _janelas, _alvosDaDoca, _treme;
        private readonly JanelaNaMesa[] _todas;
        private readonly EmailNaMesa _email;
        private readonly JanelaNaMesa _janelaDaCamera;
        private readonly CameraDaAla _camera;
        private readonly GenteNaMesa _gente;
        private readonly List<ChuvaNoEmail> _chuvas = new List<ChuvaNoEmail>();
        private readonly List<(string Caos, CursorDoChefe Cursor)> _chefes = new List<(string, CursorDoChefe)>();
        private readonly Crachas _crachas; // null, se nenhum final tem
        private readonly Navios _navios;
        private readonly List<SeloSolto> _selos = new List<SeloSolto>();
        private readonly ChatNaMesa _chat;
        private readonly Boleto _boleto;
        private readonly LugarDaMesa _relogio;
        private readonly IconeNaMesa[] _icones;
        private readonly PecaNaMesa[] _pecas;
        private readonly MiraNaMesa _mira;
        private readonly BarraDaPartida _barra;
        private readonly BotoesDaBarra _botoesDaBarra;
        private readonly Recados _recados;
        private readonly Flutuantes _flutuantes;
        private readonly FalhaDaTela _falha;
        private readonly RelogioDoFogo _fogo = new RelogioDoFogo();
        private readonly string _aoVivo, _ninguem;
        private readonly float _larguraDaCena, _alturaDaCena;
        private Vector2 _tamanhoDaCamera;

        private Sexta _sexta;
        private readonly List<string> _avisados = new List<string>(); // o chefe que volta só se apresenta uma vez
        private int _versaoDaOrdem;
        private long _naFrente; // até que lugar da pilha a tela já desenhou
        private bool _alaFora, _veioDaRede;
        private float _tremor, _semRecusa;

        /// <param name="raiz">A instância de Partida.uxml.</param>
        public MesaDaPartida(VisualElement raiz, DadosDaPartida dados)
        {
            _dados = dados;
            var pecas = new PecasDaMesa();
            var numeros = dados.Numeros;
            _treme = raiz.Q("treme");
            _janelas = raiz.Q("janelas");
            _alvosDaDoca = raiz.Q("alvos-da-doca");
            MontarDoca(raiz.Q("doca"), pecas);

            var todas = new List<JanelaNaMesa>();
            foreach (var modelo in numeros.Janelas)
                for (var copia = 0; copia < modelo.Copias; copia++) todas.Add(MontarJanela(pecas, modelo, copia, todas.Count));
            _todas = todas.ToArray();
            _email = (EmailNaMesa)_todas[numeros.Janelas.FindIndex(j => j.Id == Alvo.Email)];
            _janelaDaCamera = todas.Find(j => j.Modelo.Id == Alvo.Camera);
            _chat = todas.Find(j => j is ChatNaMesa) as ChatNaMesa;
            _boleto = todas.Find(j => j is Boleto) as Boleto;
            _relogio = numeros.Lugares.Find(l => l.Id == "relogio");

            var ala = PecasDaAla.Ler(Textos.LerArquivo("Ala/pecas"));
            _camera = new CameraDaAla(dados.Camera, ala);
            _camera.style.position = Position.Absolute;
            _camera.style.left = numeros.Camera.X;
            _camera.style.top = numeros.Camera.Y;
            _camera.style.width = _larguraDaCena = ala.Cena[0] * numeros.Camera.Escala;
            _camera.style.height = _alturaDaCena = ala.Cena[1] * numeros.Camera.Escala;
            _tamanhoDaCamera = new Vector2(_janelaDaCamera.Modelo.Largura, _janelaDaCamera.Modelo.Altura);
            _janelaDaCamera.Corpo.Add(_camera);
            _aoVivo = _janelaDaCamera.Titulo.text;
            _ninguem = Textos.De("mesa.camera.vazia");
            _gente = new GenteNaMesa(ala, dados.Camera, raiz.Q("gente"));

            var finais = dados.Finais.Todos;
            var soltas = raiz.Q("pecas");
            _pecas = new PecaNaMesa[finais.Count];
            for (var i = 0; i < _pecas.Length; i++) _pecas[i] = new PecaNaMesa(pecas, soltas, raiz.Q("mao"), finais[i], dados.Finais.TextosDe(finais[i].Id).De("peca.nome"), numeros);
            // Atrás dos ícones, o mar; na frente das peças, os crachás; e por cima de tudo que não é mão, as placas.
            var mar = Camada("mar-atras", raiz.Q("vagas"), antes: true);
            var avisos = Camada("placas", soltas, antes: false);
            var monte = Camada("crachas", soltas, antes: false);
            var placas = Montagem.Novo("placas-do-email", _email.Raiz);
            placas.PlaceInFront(_email.Corpo);
            foreach (var final in finais)
                foreach (var caos in final.Caos)
                {
                    var textos = dados.Finais.TextosDe(final.Id);
                    if (caos.Familia == "chefe") _chefes.Add((caos.Id, new CursorDoChefe(pecas, raiz.Q("chefe"), caos, numeros.Mesa.Largura)));
                    else if (caos.Familia == "empurra") _navios = new Navios(pecas, mar, avisos, caos, textos);
                    else if (caos.Familia == "chuva" && caos.Janela == Alvo.Email) _chuvas.Add(new ChuvaNoEmail(pecas, _email, placas, caos, textos));
                    else if (caos.Familia == "chuva") _crachas = new Crachas(pecas, monte, avisos, caos, textos, numeros.Mesa);
                    if (caos.Placa != null && caos.Familia != "chuva" && caos.Familia != "empurra") _selos.Add(new SeloSolto(pecas, avisos, caos));
                }
            _icones = numeros.Icones.FindAll(i => i.NaMesa).ConvertAll(i => new IconeNaMesa(pecas, raiz.Q("vagas"), raiz.Q("icones"), raiz.Q("mao"), i)).ToArray();
            _mira = new MiraNaMesa(raiz.Q("mira"), numeros);
            _flutuantes = new Flutuantes(raiz.Q("mira"));
            _falha = new FalhaDaTela(raiz.Q("falhas"), _treme);
            _barra = new BarraDaPartida(pecas, raiz.Q("barra-itens"), numeros);
            _botoesDaBarra = new BotoesDaBarra(raiz.Q("janelas-na-barra"), numeros);
            _recados = new Recados(raiz.Q("recados"));
        }

        private static VisualElement Camada(string nome, VisualElement vizinha, bool antes)
        {
            var camada = Montagem.Novo("tudo", vizinha.parent);
            camada.name = nome;
            if (antes) camada.PlaceBehind(vizinha);
            else camada.PlaceInFront(vizinha);
            return camada;
        }

        /// <summary>O primeiro caos com este id nos finais, com os textos dele.</summary>
        private DadosDoCaos Achar(string id, out TabelaDeTextos textos)
        {
            foreach (var final in _dados.Finais.Todos)
                foreach (var caos in final.Caos)
                {
                    if (caos.Id != id) continue;
                    textos = _dados.Finais.TextosDe(final.Id);
                    return caos;
                }
            textos = null;
            return null;
        }

        // A segunda planilha é do final 2, que ainda não existe: fica apagada. O Zé é enfeite. Os outros da doca são janelas fixas.
        private static void MontarDoca(VisualElement doca, PecasDaMesa pecas)
        {
            foreach (var (nome, x, y) in new[] { ("planilha_2_indisponivel", 500f, 923f), ("ze_normal", 1074f, 915f) })
            {
                var ponto = Montagem.Novo("ponto", doca);
                ponto.Mover(x, y);
                pecas.Imagem(nome, ponto).name = "doca-" + nome; // é um botão de botoes.json
            }
        }

        private JanelaNaMesa MontarJanela(PecasDaMesa pecas, ModeloDeJanela modelo, int copia, int fase)
        {
            if (modelo.Fixa) return new AlvoDaDoca(pecas, _alvosDaDoca, modelo, fase);
            switch (modelo.Id)
            {
                case Alvo.Email: return new EmailNaMesa(pecas, _janelas, modelo, _dados.Finais, fase);
                case "chat": return new ChatNaMesa(pecas, _janelas, modelo, Achar("briga-da-ala", out var daBriga), daBriga, fase);
                case Alvo.Camera: return new JanelaNaMesa(pecas, _janelas, modelo, "camera", Textos.De("mesa.camera.titulo"), fase);
                case "assistente-ze": return MontarZe(new JanelaNaMesa(pecas, _janelas, modelo, "caos", _dados.Finais.TextosDe(7).De("caos.valsa.1.titulo"), fase));
                case "terminal":
                    var terminal = new JanelaNaMesa(pecas, _janelas, modelo, "terminal", Textos.De("mesa.menu.sistema"), fase);
                    Montagem.Escrito("terminal-texto", terminal.Corpo, Textos.De("mesa.terminal"));
                    return terminal;
                case "aviso-ciano": return new AvisoDaImpressora(pecas, _janelas, modelo, copia, Achar("sem-ciano", out var semCiano), semCiano, fase);
                case "player-do-audio": return new PlayerDoAudio(pecas, _janelas, modelo, Achar("audio-alto", out var doAudio), doAudio, fase);
                case "boleto": return new Boleto(pecas, _janelas, modelo, Achar("tarifa", out var daTarifa), daTarifa, fase);
                case "propaganda":
                    var propaganda = Achar("propagandas", out var textos);
                    return new AvisoDoCaos(pecas, _janelas, modelo, propaganda, Textos.De("mesa.alvo.propaganda"), textos.De($"caos.propagandas.{copia + 1}.titulo"), textos.De($"caos.propagandas.{copia + 1}.texto"), fase);
                case "folga":
                    var folga = Achar("folgas", out var daFolga);
                    return new AvisoDoCaos(pecas, _janelas, modelo, folga, daFolga.De("caos.folgas.titulo"), null, daFolga.De($"caos.folgas.{copia % TextosDeFolga + 1}.texto"), fase);
                default: throw new InvalidOperationException($"A janela \"{modelo.Id}\" de numeros.json ainda não tem desenho.");
            }
        }

        private JanelaNaMesa MontarZe(JanelaNaMesa janela)
        {
            Montagem.Novo("triangulo", janela.Raiz);
            Montagem.Novo("retrato-ze", janela.Corpo);
            Montagem.Escrito("ze-fala", janela.Corpo, _dados.Finais.TextosDe(7).De("caos.valsa.2.texto"));
            return janela;
        }

        // ---------------------------------------------------------------- a sexta

        public void Comecar(Sexta sexta)
        {
            _sexta = sexta;
            for (var i = 0; i < _todas.Length; i++) _todas[i].Ligar(sexta.Mesa.Janelas[i]);
            for (var i = 0; i < _icones.Length; i++) _icones[i].Ligar(sexta.Mesa.Icones[i]);
            for (var i = 0; i < _pecas.Length; i++) _pecas[i].Ligar(sexta.Mesa, sexta.Mesa.Pecas[i]);
            _email.Comecar(sexta.Email);
            foreach (var chuva in _chuvas) chuva.Ligar(CaosDe(chuva.Id));
            _crachas?.Ligar(CaosDe("crachas"), PecaDo(CaosDe("crachas")));
            _navios?.Ligar(CaosDe("navios"), sexta.Mesa.Janela(Alvo.Email));
            _chat.Comecar(sexta, CaosDe("briga-da-ala"));
            foreach (var selo in _selos) selo.Ligar(CaosDe(selo.Id));
            _boleto?.Comecar(CaosDe("tarifa"));
            _avisados.Clear();
            _recados.Limpar();
            _flutuantes.Limpar();
            _veioDaRede = false;
            _versaoDaOrdem = -1;
            _naFrente = 0;
            _tremor = 0f;
        }

        /// <summary>O caos desta sexta com este id, ou null. Procurar pela família não serve: pode haver dois da mesma abertos.</summary>
        private Caos CaosDe(string id)
        {
            for (var i = 0; i < _sexta.TodosOsCaos.Count; i++)
                if (_sexta.TodosOsCaos[i].Id == id) return _sexta.TodosOsCaos[i];
            return null;
        }

        private Peca PecaDo(Caos caos)
        {
            var pecas = _sexta.Mesa.Pecas;
            for (var i = 0; i < pecas.Count; i++) // foreach numa lista só de leitura cria memória
                if (pecas[i].Final == caos.Final) return pecas[i];
            return null;
        }

        /// <summary>A tela saiu: nenhum título fica marcado.</summary>
        public void Largar() => MostrarPega(null, false);

        /// <param name="ponteiro">Onde o ponteiro está agora, no palco.</param>
        /// <param name="deFora">As janelinhas dos botões, que dividem a pilha com as janelas da mesa.</param>
        public void Desenhar(Vector2 ponteiro, float dt, BotoesNaMesa deFora)
        {
            var mesa = _sexta.Mesa;
            var parada = _sexta.Atualizacao != null && _sexta.Atualizacao.Aberta;
            if (!parada) _fogo.Passar(dt);
            if (mesa.VersaoDaOrdem != _versaoDaOrdem) Ordenar(mesa);
            var marcada = mesa.MiraDescansa ? mesa.AlvoDaMira.Janela : null;
            var dica = _sexta.Dica?.Alvo ?? _sexta.PistaComAlvo?.Alvo;
            var comIcone = mesa.IconeNaMao != null;
            var ativa = mesa.Ativa;
            foreach (var janela in _todas)
            {
                var alvo = janela.Janela == marcada && marcada != null || dica != null && janela.Modelo.Id == dica || comIcone && janela.Janela.Destino;
                janela.MostrarAtiva(janela.Janela == ativa);
                if (janela == _email) _email.Desenhar(mesa, _fogo.Quadro, alvo, dt);
                else janela.Desenhar(_fogo.Quadro, alvo, dt);
            }
            // Com um ícone ou uma peça na mão, o título embaixo não promete nada.
            var ocupada = parada || _sexta.Acabou || mesa.IconeNaMao != null || mesa.PecaNaMao != null;
            MostrarPega(mesa.JanelaNaMao ?? (ocupada || deFora.Cobre(ponteiro) ? null : mesa.TituloEm(ponteiro.x, ponteiro.y)), mesa.JanelaNaMao != null);
            Marcar(mesa, ponteiro, ocupada || deFora.Cobre(ponteiro));
            DesenharAla(dt);
            foreach (var chuva in _chuvas) chuva.Desenhar(_sexta, _email.Janela.Area, dt);
            _navios?.Desenhar(_sexta, dt);
            foreach (var peca in _pecas) peca.Desenhar(dt);
            _crachas?.Desenhar(_sexta, dt);
            foreach (var selo in _selos) selo.Desenhar(_sexta);
            var pisca = _sexta.IconePiscando;
            foreach (var icone in _icones) icone.Desenhar(mesa, ponteiro, _sexta.Fracao, icone.Id == pisca, icone.Distrai && (_sexta.EsperaDoJogo > 0f || _sexta.AlaOffline), dt);
            _mira.Desenhar(mesa, IconeNaMao(mesa), mesa.IconeNaMao != null && _sexta.SoDaDica(mesa.IconeNaMao.Id));
            foreach (var chefe in _chefes) DesenharChefe(chefe.Cursor, CaosDe(chefe.Caos), dt);
            _barra.Desenhar(_sexta, _relogio != null && dica == _relogio.Id, dt);
            _botoesDaBarra.Desenhar(_sexta, ponteiro);
            _flutuantes.Desenhar(dt);
            var arrasta = mesa.IconeNaMao != null || mesa.PecaNaMao != null || mesa.JanelaNaMao != null;
            if (!parada) _recados.Desenhar(arrasta ? _janelas.LocalToWorld(ponteiro) : (Vector2?)null, dt);
            Tremer(dt);
            _falha.Desenhar(_sexta.TelaFalhando, dt);
            _semRecusa -= dt;
        }

        private Vector2 IconeNaMao(Mesa mesa)
        {
            for (var i = 0; i < _icones.Length; i++)
                if (mesa.Icones[i] == mesa.IconeNaMao) return _icones[i].Onde;
            return default;
        }

        private void Ordenar(Mesa mesa)
        {
            _versaoDaOrdem = mesa.VersaoDaOrdem;
            // As janelinhas dos botões estão no meio destas: só sobe quem veio para a frente depois da última vez, uma por uma.
            for (var i = 0; i < mesa.Ordem.Count; i++)
            {
                var subiu = mesa.Ordem[i];
                if (subiu.Modelo.Fixa || subiu.Frente <= _naFrente) continue;
                _naFrente = subiu.Frente;
                foreach (var janela in _todas)
                    if (janela.Janela == subiu) janela.Raiz.BringToFront();
            }
        }

        // Só a janela que se vê embaixo do mouse acende um botão ou uma borda. A borda na mão continua acesa.
        private void Marcar(Mesa mesa, Vector2 ponteiro, bool nada)
        {
            var naMao = mesa.JanelaNaMao;
            var sob = naMao ?? (nada ? null : mesa.JanelaEm(ponteiro.x, ponteiro.y));
            foreach (var janela in _todas)
            {
                var e = sob != null && janela.Janela == sob;
                var controle = e && naMao == null ? Mesa.ControleEm(sob, ponteiro.x, ponteiro.y) : ControleDaJanela.Nenhum;
                janela.Marcar(controle, !e || controle != ControleDaJanela.Nenhum ? Borda.Nenhuma : naMao != null ? mesa.BordaNaMao : Mesa.BordaEm(sob, ponteiro.x, ponteiro.y));
            }
        }

        // A cena cabe na janela, sem deformar.
        private void AjustarACamera(Area janela)
        {
            var moldura = _dados.Numeros.Camera;
            var original = _janelaDaCamera.Modelo;
            float sobraX = original.Largura - _larguraDaCena, sobraY = original.Altura - _alturaDaCena;
            if (_janelaDaCamera.Janela.Maximizada) sobraY += JanelaNaMesa.SobADoca;
            var vezes = Mathf.Min((janela.Largura - sobraX) / _larguraDaCena, (janela.Altura - sobraY) / _alturaDaCena);
            _camera.style.width = _larguraDaCena * vezes;
            _camera.style.height = _alturaDaCena * vezes;
            _camera.style.left = moldura.X + (janela.Largura - sobraX - _larguraDaCena * vezes) / 2f;
            _camera.style.top = moldura.Y + (janela.Altura - sobraY - _alturaDaCena * vezes) / 2f;
        }

        private void DesenharAla(float dt)
        {
            var area = _janelaDaCamera.Janela.Area;
            if (area.Largura != _tamanhoDaCamera.x || area.Altura != _tamanhoDaCamera.y)
            {
                _tamanhoDaCamera = new Vector2(area.Largura, area.Altura);
                AjustarACamera(area);
            }
            _camera.MenosMovimento = Opcoes.MenosMovimento;
            _camera.MenosClarao = Opcoes.MenosClarao;
            _camera.Mostrar(_sexta.Ala, dt);
            _gente.Desenhar(_sexta.Ala, _sexta.Situacao, dt);
            if (_sexta.AlaFora != _alaFora) _janelaDaCamera.Titulo.text = (_alaFora = _sexta.AlaFora) ? _ninguem : _aoVivo;
        }

        private void DesenharChefe(CursorDoChefe cursor, Caos caos, float dt) => cursor.Desenhar(caos, caos.Aberto ? CantoDaPeca(PecaDo(caos)) : default, dt);

        private Vector2 CantoDaPeca(Peca peca)
        {
            if (_email.CartaoDa(peca.Indice) is VisualElement cartao) return _janelas.WorldToLocal(new Vector2(cartao.worldBound.xMax, cartao.worldBound.yMin));
            return new Vector2(peca.X + _dados.Numeros.Mesa.PecaLargura, peca.Y);
        }

        private void Tremer(float dt)
        {
            if (_tremor <= 0f) return;
            _tremor -= dt;
            var forca = Opcoes.MenosMovimento || _tremor <= 0f ? 0f : ForcaDoTremor * _tremor / DuracaoDoTremor;
            _treme.Mover(forca * Mathf.Sin(_tremor * 190f), forca * Mathf.Cos(_tremor * 160f));
            if (forca == 0f) _treme.Mover(0f, 0f);
        }

        private void MostrarPega(JanelaDaMesa qual, bool naMao)
        {
            foreach (var janela in _todas) janela.MostrarPega(qual != null && janela.Janela == qual, naMao && janela.Janela == qual);
        }

        // ---------------------------------------------------------------- o que aconteceu

        /// <summary>Responde na tela a cada acontecimento do quadro.</summary>
        public void Reagir(IReadOnlyList<Acontecimento> acontecimentos)
        {
            for (var i = 0; i < acontecimentos.Count; i++) Reagir(acontecimentos[i]);
        }

        private void Reagir(in Acontecimento a)
        {
            switch (a.Tipo)
            {
                case Aconteceu.Acertou:
                    Bater(a);
                    Sacudir(a.Alvo);
                    _tremor = DuracaoDoTremor;
                    break;
                case Aconteceu.Errou:
                    Soltar("mesa.errou", a, Tom.Neutro);
                    break;
                case Aconteceu.Resolveu:
                    Soltar("mesa.resolvido", a, Tom.Bom);
                    Sacudir(a.Alvo);
                    break;
                case Aconteceu.NaoServiu:
                    if (a.Alvo != null) Soltar("mesa.nada", a, Tom.Neutro);
                    break;
                case Aconteceu.CliqueInutil:
                    if (_sexta.FechouEmVao?.Id != a.Alvo) Soltar("mesa.nada", a, Tom.Neutro);
                    break;
                case Aconteceu.FechouEmVao:
                    foreach (var janela in _todas)
                        if (janela.Janela == _sexta.FechouEmVao)
                        {
                            janela.Reagir();
                            janela.Destacar();
                        }
                    // Presa no meio: a frase é comprida e o aviso pode estar na borda.
                    _flutuantes.Soltar(Textos.De(a.Valor > 0 ? "mesa.fechar.cheio" : "mesa.fechar.veio-outro"), Mathf.Clamp(a.X, 420f, 1500f), a.Y, Tom.Neutro);
                    break;
                case Aconteceu.PecaPresa:
                    Soltar("mesa.presa", CentroDaPeca(a.Alvo), Tom.Bom);
                    break;
                case Aconteceu.NaoEscreveu:
                    Recusar();
                    break;
                case Aconteceu.Distraiu:
                    Recado(1, "icone.player", TipoDeRecado.Sistema);
                    break;
                case Aconteceu.Colou:
                    Soltar("mesa.colou", a, Tom.Bom);
                    break;
                case Aconteceu.Consequencia:
                    Aprontar((int)a.Valor, a.Alvo);
                    break;
                case Aconteceu.CaosAbriu:
                    AvisarDoCaos(a.Caos);
                    break;
                case Aconteceu.RedeAgiu:
                    _veioDaRede = true; // o Combinou dela vem em seguida
                    break;
                case Aconteceu.Combinou:
                    Explicar(a);
                    Recado((int)a.Valor, "fila", TipoDeRecado.Sistema);
                    break;
                case Aconteceu.AssuntoMudou:
                    NoEmail("mesa.trocou", a);
                    break;
                case Aconteceu.ChefeDesistiu:
                    _recados.Dar(Textos.De("mesa.chefe-desistiu.titulo"), Textos.De("mesa.chefe-desistiu.texto"), TipoDeRecado.Sistema);
                    break;
                case Aconteceu.AjudaSubiu:
                    Ajudar((int)a.Valor);
                    break;
                case Aconteceu.PecaSaiu:
                    _pecas[QualPeca(a.Alvo)].Saiu();
                    break;
                case Aconteceu.PecaNoEmail:
                    if (a.Icone == "sozinha") NoEmail("mesa.anexou", a);
                    else
                    {
                        Soltar("mesa.encaixou", a, Tom.Bom);
                        _email.Reagir();
                    }
                    break;
                case Aconteceu.PecaPerdida:
                    Soltar("mesa.perdida", a, Tom.Forte);
                    Recado((int)a.Valor, "peca.perdida", TipoDeRecado.Caos);
                    break;
                case Aconteceu.TardeDemais:
                    _recados.Dar(Textos.De("mesa.tarde.titulo"), Textos.De("mesa.tarde.texto"), TipoDeRecado.Sistema);
                    break;
                case Aconteceu.Reprise:
                    _pecas[QualPeca(a.Alvo)].Repetir();
                    break;
                case Aconteceu.DeuPista:
                    if (!_sexta.Acabou) _recados.Dar(Textos.De("mesa.pista"), _dados.Finais.TextosDe((int)a.Valor).De("pista"), TipoDeRecado.Sistema);
                    break;
            }
        }

        // O que o arremesso fez: o nome do alvo e a fala da receita. A rede aceita qualquer coisa, e tem as falas dela.
        private void Explicar(in Acontecimento a)
        {
            var fala = _veioDaRede ? Textos.De($"mesa.rede.{1 + (int)(_sexta.Contexto.Semente % 3)}") : _sexta.ReceitaDe(a.Icone, a.Alvo)?.Fala;
            _veioDaRede = false;
            if (!string.IsNullOrEmpty(fala)) _recados.Dar(Textos.De("mesa.alvo." + a.Alvo), fala, TipoDeRecado.Sistema);
        }

        // No segundo degrau, o texto é a pista do final.
        private void Ajudar(int degrau) => _recados.Dar(Textos.De($"mesa.ajuda.{degrau}.titulo"),
            degrau == 2 ? _dados.Finais.TextosDe(_sexta.PistaDe.Id).De("pista") : Textos.De($"mesa.ajuda.{degrau}.texto"), TipoDeRecado.Sistema);

        // A frase é comprida e o e-mail pode estar na borda: presa mais para o meio.
        private void NoEmail(string chave, in Acontecimento a)
        {
            _flutuantes.Soltar(Textos.De(chave), Mathf.Clamp(a.X, 420f, 1500f), a.Y, Tom.Bom);
            _email.Reagir();
        }

        public void Conquistou(string id) => _recados.Dar(Textos.De("conquista." + id + ".nome"), Textos.De("conquista." + id + ".como"), TipoDeRecado.Conquista);

        private void Soltar(string chave, in Acontecimento a, Tom tom) => _flutuantes.Soltar(Textos.De(chave), a.X, a.Y, tom);
        private void Soltar(string chave, Vector2 onde, Tom tom) => _flutuantes.Soltar(Textos.De(chave), onde.x, onde.y, tom);

        // O estreito leva o carimbo de verdade: TAXADO.
        private void Bater(in Acontecimento a)
        {
            var textos = a.Alvo == "estreito" && a.Icone == "carimbo" && Achar("navios", out var doEstreito) != null ? doEstreito : null;
            if (textos != null) _flutuantes.Soltar(textos.De("janela.estreito.carimbo"), a.X, a.Y, Tom.Forte);
            else Soltar(a.Valor > 0f ? "mesa.pa.tabela" : "mesa.pa", a, Tom.Forte);
        }

        // No final 3, às 17h58: a tecla Enter grudou, e o e-mail já foi para o país inteiro.
        private void Aprontar(int final, string peca)
        {
            var alvo = _sexta.Mesa.Pecas[QualPeca(peca)].Final.Peca.SaiDe;
            var textos = _dados.Finais.TextosDe(final);
            if (textos.Tem($"janela.{alvo}.grudado")) _recados.Dar(textos.De($"janela.{alvo}.titulo"), textos.De($"janela.{alvo}.grudado"), TipoDeRecado.Caos);
            Sacudir(alvo);
        }

        private void Sacudir(string alvo)
        {
            if (_relogio != null && alvo == _relogio.Id) _barra.Reagir();
            foreach (var janela in _todas)
                if (janela.Modelo.Id == alvo && janela.Janela.NaTela) janela.Reagir();
        }

        // Quem digita com o texto coberto precisa saber por que nada aparece; uma vez a cada tanto, e não por tecla.
        private void Recusar()
        {
            if (_semRecusa > 0f || _sexta.Email.PorEscrever == 0) return;
            _semRecusa = EntreRecusas;
            var area = _email.Janela.Area;
            _flutuantes.Soltar(Textos.De("mesa.coberto"), area.CentroX, area.CentroY, Tom.Forte);
        }

        // Quem abre janela própria já se explica nela.
        private void AvisarDoCaos(string id)
        {
            var caos = CaosDe(id);
            if (caos.Dados.Volta > 0f && _avisados.Contains(id)) return;
            _avisados.Add(id);
            if (caos.Dados.Familia == "fogo" || caos.Dados.Familia == "chefe")
                Recado(caos.Final.Id, caos.Dados.Familia == "fogo" ? $"caos.{id}.1" : "caos." + id, TipoDeRecado.Caos);
        }

        private void Recado(int final, string chave, TipoDeRecado tipo)
        {
            var textos = _dados.Finais.TextosDe(final);
            if (textos.Tem(chave + ".titulo")) _recados.Dar(textos.De(chave + ".titulo"), textos.De(chave + ".texto"), tipo);
        }

        private int QualPeca(string id)
        {
            for (var i = 0; i < _pecas.Length; i++)
                if (_sexta.Mesa.Pecas[i].Id == id) return i;
            throw new ArgumentException($"Peça desconhecida: \"{id}\".", nameof(id));
        }

        private Vector2 CentroDaPeca(string id)
        {
            var peca = _sexta.Mesa.Pecas[QualPeca(id)];
            var area = peca.Estado == EstadoDaPeca.NoEmail ? _email.Janela.Area : _sexta.Mesa.AreaDa(peca);
            return new Vector2(area.CentroX, area.CentroY);
        }
    }
}
