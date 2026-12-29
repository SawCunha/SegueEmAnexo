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

        private readonly DadosDaPartida _dados;
        private readonly VisualElement _janelas, _alvosDaDoca, _treme;
        private readonly JanelaNaMesa[] _todas;
        private readonly EmailNaMesa _email;
        private readonly JanelaNaMesa _janelaDaCamera;
        private readonly CameraDaAla _camera;
        private readonly GenteNaMesa _gente;
        private readonly Figurinhas _figurinhas;
        private readonly VisualElement _placaDasFigurinhas;
        private readonly IconeNaMesa[] _icones;
        private readonly PecaNaMesa[] _pecas;
        private readonly MiraNaMesa _mira;
        private readonly CursorDoChefe _chefe;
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
        private Caos _caosDaChuva, _caosDoChefe;
        private int _pecaDoChefe, _versaoDaOrdem;
        private long _naFrente; // até que lugar da pilha a tela já desenhou
        private bool _alaFora, _comPlaca;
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

            var chuva = AcharChuva(out var textosDaChuva);
            var email = numeros.Janela(Alvo.Email);
            _figurinhas = new Figurinhas(pecas, chuva.Teto, new Area(112f, 120f, email.Largura - 224f, email.Altura - 170f));
            _email.Corpo.Add(_figurinhas);
            _placaDasFigurinhas = Montagem.Novo("placa-das-figurinhas", _email.Corpo);
            Montagem.Novo("triangulo", _placaDasFigurinhas);
            Montagem.Escrito("placa-titulo", _placaDasFigurinhas, textosDaChuva.De($"caos.{chuva.Id}.titulo"));
            Montagem.Escrito("placa-texto", _placaDasFigurinhas, textosDaChuva.De($"caos.{chuva.Id}.texto"));
            _placaDasFigurinhas.Aparecer(false);

            var finais = dados.Finais.Todos;
            var soltas = raiz.Q("pecas");
            _pecas = new PecaNaMesa[finais.Count];
            for (var i = 0; i < _pecas.Length; i++) _pecas[i] = new PecaNaMesa(pecas, soltas, raiz.Q("mao"), finais[i], dados.Finais.TextosDe(finais[i].Id).De("peca.nome"), numeros.Mesa);
            _chefe = new CursorDoChefe(pecas, raiz.Q("chefe"));
            _icones = numeros.Icones.FindAll(i => i.NaMesa).ConvertAll(i => new IconeNaMesa(pecas, raiz.Q("vagas"), raiz.Q("icones"), raiz.Q("mao"), i)).ToArray();
            _mira = new MiraNaMesa(raiz.Q("mira"), numeros);
            _flutuantes = new Flutuantes(raiz.Q("mira"));
            _falha = new FalhaDaTela(raiz.Q("falhas"), _treme);
            _barra = new BarraDaPartida(pecas, raiz.Q("barra-itens"), numeros);
            _botoesDaBarra = new BotoesDaBarra(raiz.Q("janelas-na-barra"), numeros);
            _recados = new Recados(raiz.Q("recados"));
        }

        private DadosDoCaos AcharChuva(out TabelaDeTextos textos)
        {
            foreach (var final in _dados.Finais.Todos)
                foreach (var caos in final.Caos)
                {
                    if (caos.Familia != "chuva") continue;
                    textos = _dados.Finais.TextosDe(final.Id);
                    return caos;
                }
            throw new InvalidOperationException("Nenhum final tem um caos da família \"chuva\".");
        }

        // Os alvos dos finais que ainda não existem ficam apagados, só para a doca não mudar de cara depois.
        private static void MontarDoca(VisualElement doca, PecasDaMesa pecas)
        {
            foreach (var (nome, x, y) in new[] { ("planilha_2_indisponivel", 500f, 946f), ("teclado_indisponivel", 616f, 938f), ("estreito_indisponivel", 940f, 936f), ("ze_normal", 1074f, 938f) })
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
                case "chat": return MontarChat(new JanelaNaMesa(pecas, _janelas, modelo, "chat", Textos.De("mesa.alvo.chat"), fase));
                case Alvo.Camera: return new JanelaNaMesa(pecas, _janelas, modelo, "camera", Textos.De("mesa.camera.titulo"), fase);
                case "assistente-ze": return MontarZe(new JanelaNaMesa(pecas, _janelas, modelo, "caos", _dados.Finais.TextosDe(7).De("caos.valsa.1.titulo"), fase));
                case "terminal":
                    var terminal = new JanelaNaMesa(pecas, _janelas, modelo, "terminal", Textos.De("mesa.menu.sistema"), fase);
                    Montagem.Escrito("terminal-texto", terminal.Corpo, Textos.De("mesa.terminal"));
                    return terminal;
                case "aviso-ciano": return new AvisoDaImpressora(pecas, _janelas, modelo, copia, _dados.Finais.TextosDe(7), fase);
                default: throw new InvalidOperationException($"A janela \"{modelo.Id}\" de numeros.json ainda não tem desenho.");
            }
        }

        // O que vai dentro de "chat-conteudo" é da janela do chat; aqui só entram a moldura e o anúncio.
        private static JanelaNaMesa MontarChat(JanelaNaMesa janela)
        {
            Montagem.Novo("chat-conteudo", janela.Corpo).name = "chat-conteudo";
            Montagem.Escrito("chat-anuncio", janela.Corpo, Textos.De("mesa.chat.anuncio"));
            return janela;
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
            _caosDaChuva = _caosDoChefe = null;
            foreach (var caos in sexta.TodosOsCaos)
            {
                if (caos.Dados.Familia == "chuva") _caosDaChuva = caos;
                if (caos.Dados.Familia != "chefe") continue;
                _caosDoChefe = caos;
                for (var i = 0; i < sexta.Mesa.Pecas.Count; i++)
                    if (sexta.Mesa.Pecas[i].Final == caos.Final) _pecaDoChefe = i;
            }
            _figurinhas.Limpar();
            _recados.Limpar();
            _flutuantes.Limpar();
            _versaoDaOrdem = -1;
            _naFrente = 0;
            _tremor = 0f;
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
            var dica = _sexta.Dica?.Alvo;
            var ativa = mesa.Ativa;
            foreach (var janela in _todas)
            {
                var alvo = janela.Janela == marcada && marcada != null || dica != null && janela.Modelo.Id == dica;
                janela.MostrarAtiva(janela.Janela == ativa);
                if (janela == _email) _email.Desenhar(mesa, _fogo.Quadro, alvo, dt);
                else janela.Desenhar(_fogo.Quadro, alvo, dt);
            }
            // Com um ícone ou uma peça na mão, o título embaixo não promete nada.
            var ocupada = parada || _sexta.Acabou || mesa.IconeNaMao != null || mesa.PecaNaMao != null;
            MostrarPega(mesa.JanelaNaMao ?? (ocupada || deFora.Cobre(ponteiro) ? null : mesa.TituloEm(ponteiro.x, ponteiro.y)), mesa.JanelaNaMao != null);
            Marcar(mesa, ponteiro, ocupada || deFora.Cobre(ponteiro));
            DesenharAla(dt);
            DesenharChuva(dt);
            foreach (var peca in _pecas) peca.Desenhar(dt);
            var pisca = _sexta.IconePiscando;
            foreach (var icone in _icones) icone.Desenhar(mesa, ponteiro, _sexta.Fracao, icone.Id == pisca, icone.Distrai && _sexta.EsperaDoJogo > 0f, dt);
            _mira.Desenhar(mesa, IconeNaMao(mesa));
            if (_caosDoChefe != null) _chefe.Desenhar(_caosDoChefe, CantoDaPeca(mesa), dt);
            _barra.Desenhar(_sexta);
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

        private void DesenharChuva(float dt)
        {
            if (_caosDaChuva == null) return;
            _figurinhas.Mostrar(_caosDaChuva.Quantidade, _caosDaChuva.Aberto, dt);
            if (_caosDaChuva.Aberto != _comPlaca) _placaDasFigurinhas.Aparecer(_comPlaca = _caosDaChuva.Aberto);
        }

        private Vector2 CantoDaPeca(Mesa mesa)
        {
            var peca = mesa.Pecas[_pecaDoChefe];
            if (_email.CartaoDa(_pecaDoChefe) is VisualElement cartao) return _janelas.WorldToLocal(new Vector2(cartao.worldBound.xMax, cartao.worldBound.yMin));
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
                    Soltar(a.Valor > 0f ? "mesa.pa.tabela" : "mesa.pa", a, Tom.Forte);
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
                    Soltar("mesa.nada", a, Tom.Neutro);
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
                case Aconteceu.CaosAbriu:
                    AvisarDoCaos(a.Caos);
                    break;
                case Aconteceu.Combinou:
                    Recado((int)a.Valor, "fila", TipoDeRecado.Sistema);
                    break;
                case Aconteceu.PecaSaiu:
                    _pecas[QualPeca(a.Alvo)].Saiu();
                    break;
                case Aconteceu.PecaNoEmail:
                    Soltar("mesa.encaixou", a, Tom.Bom);
                    _email.Reagir();
                    break;
                case Aconteceu.PecaPerdida:
                    Soltar("mesa.perdida", a, Tom.Forte);
                    Recado((int)a.Valor, "peca.perdida", TipoDeRecado.Caos);
                    break;
                case Aconteceu.FaltaBuraco:
                    _recados.Dar(Textos.De("mesa.sem-buraco.titulo"), Textos.De("mesa.sem-buraco.texto"), TipoDeRecado.Sistema);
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

        public void Conquistou(string id) => _recados.Dar(Textos.De("conquista." + id + ".nome"), Textos.De("conquista." + id + ".como"), TipoDeRecado.Conquista);

        private void Soltar(string chave, in Acontecimento a, Tom tom) => _flutuantes.Soltar(Textos.De(chave), a.X, a.Y, tom);
        private void Soltar(string chave, Vector2 onde, Tom tom) => _flutuantes.Soltar(Textos.De(chave), onde.x, onde.y, tom);

        private void Sacudir(string alvo)
        {
            foreach (var janela in _todas)
                if (janela.Modelo.Id == alvo && janela.Janela.NaTela) janela.Reagir();
        }

        // Quem digita com o texto coberto precisa saber por que nada aparece; uma vez a cada tanto, e não por tecla.
        private void Recusar()
        {
            if (_semRecusa > 0f || !_comPlaca) return;
            _semRecusa = EntreRecusas;
            var area = _email.Janela.Area;
            _flutuantes.Soltar(Textos.De("mesa.coberto"), area.CentroX, area.CentroY, Tom.Forte);
        }

        // Quem abre janela própria já se explica nela.
        private void AvisarDoCaos(string id)
        {
            foreach (var caos in _sexta.TodosOsCaos)
                if (caos.Id == id && (caos.Dados.Familia == "fogo" || caos.Dados.Familia == "chefe"))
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
