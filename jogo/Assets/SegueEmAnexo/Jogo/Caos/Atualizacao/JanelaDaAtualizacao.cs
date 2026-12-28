using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>
    /// Desenha a atualização do sistema e leva a ela o cursor e "apertou". Não decide nada: tudo vem de <see cref="AtualizacaoDoSistema"/>.
    /// A cada quadro: <see cref="LerEntrada"/>, os passos da partida e <see cref="Atualizar"/>.
    /// </summary>
    public sealed class JanelaDaAtualizacao : IDisposable
    {
        private const float SegundosDaEntrada = 0.16f, SegundosDoTranco = 0.3f;
        private const float TituloAVista = 200f, AlturaDaBarra = 72f;

        private readonly VisualElement _tela, _balao, _tampa;
        private readonly Label _aviso;
        private readonly Sistema[] _sistemas = new Sistema[3];
        private AtualizacaoDoSistema _nucleo;
        private AtualizacaoMarcada _mostrada;
        private Sistema _dono;
        private string _noBalao;
        private readonly float _esquerda;
        private float _desdeQueAbriu;

        /// <param name="camada">A instância de Atualizacao.uxml.</param>
        /// <param name="tela">O elemento que contém tudo: com a janela aberta, nenhuma tecla passa dele para baixo.</param>
        /// <param name="esquerda">Até onde uma janela arrastada pode ir: antes disso é a faixa dos ícones.</param>
        public JanelaDaAtualizacao(VisualElement camada, VisualElement tela, float esquerda = 0f)
        {
            _esquerda = esquerda;
            _tela = tela;
            camada = camada.Q("atualizacao");
            _balao = camada.Q("balao");
            _aviso = _balao.Q<Label>("aviso");
            _tampa = camada.Q("tampa");
            foreach (SistemaDoPc qual in Enum.GetValues(typeof(SistemaDoPc))) _sistemas[(int)qual] = new Sistema(this, qual, camada.Q(qual.ToString().ToLowerInvariant()));
            _tela.RegisterCallback<KeyDownEvent>(Barrar, TrickleDown.TrickleDown);
            _tela.RegisterCallback<KeyUpEvent>(Barrar, TrickleDown.TrickleDown);
            _tela.RegisterCallback<NavigationMoveEvent>(Barrar, TrickleDown.TrickleDown);
            _tela.RegisterCallback<NavigationSubmitEvent>(Barrar, TrickleDown.TrickleDown);
        }

        public void Dispose()
        {
            _tela.UnregisterCallback<KeyDownEvent>(Barrar, TrickleDown.TrickleDown);
            _tela.UnregisterCallback<KeyUpEvent>(Barrar, TrickleDown.TrickleDown);
            _tela.UnregisterCallback<NavigationMoveEvent>(Barrar, TrickleDown.TrickleDown);
            _tela.UnregisterCallback<NavigationSubmitEvent>(Barrar, TrickleDown.TrickleDown);
        }

        /// <summary>A janela do dono da barra ou da senha. Null com tudo fechado.</summary>
        public VisualElement Dono => _dono?.Raiz;

        /// <summary>Uma sexta nova tem um núcleo novo.</summary>
        public void Ligar(AtualizacaoDoSistema nucleo)
        {
            _nucleo = nucleo;
            Fechar();
        }

        // Nem lê o evento: só não o deixa chegar a um botão, ao e-mail ou à navegação. Esc vem em outro evento, e passa.
        private void Barrar(EventBase evento)
        {
            if (_nucleo == null || !_nucleo.Aberta || _nucleo.Pausada) return;
            evento.StopImmediatePropagation();
            _tela.focusController?.IgnoreEvent(evento);
        }

        public void LerEntrada()
        {
            if (_nucleo.Aberta && TeclaQualquer.Apertou()) _nucleo.Apertar();
        }

        public void Atualizar(float segundos)
        {
            MostrarBalao();
            var atual = _nucleo.Aberta ? _nucleo.Atual : null;
            if (atual != _mostrada)
            {
                Fechar();
                if (atual != null) Abrir(atual);
            }
            if (atual == null || _nucleo.Pausada) return;

            _desdeQueAbriu += segundos;
            var entrada = Animacao.Salto(Animacao.Parte(_desdeQueAbriu, 0f, SegundosDaEntrada));
            foreach (var sistema in _sistemas)
            {
                if (sistema.NaTela) sistema.Atualizar(segundos, entrada);
            }
        }

        private void MostrarBalao()
        {
            string texto = null;
            if (_nucleo.Fase == FaseDaAtualizacao.Aviso) texto = _nucleo.Atual.Rara ? _nucleo.Dados.AvisoDaRara : _nucleo.Dados.Sistemas[_nucleo.Atual.Sistema].Aviso;
            else if (!_nucleo.Aberta) texto = _nucleo.Despedida;
            if (texto == _noBalao) return;
            _noBalao = texto;
            _balao.Mostrar(texto != null);
            if (texto != null) _aviso.text = texto;
        }

        private void Abrir(AtualizacaoMarcada atual)
        {
            _mostrada = atual;
            _desdeQueAbriu = 0f;
            (_tela.focusController?.focusedElement as VisualElement)?.Blur(); // a tecla da senha não pode apertar um botão de trás
            _dono = _sistemas[(int)atual.Sistema];
            _tampa.EnableInClassList("at-rara", atual.Rara);
            _tampa.Mostrar(true);
            var lado = "at--esquerda";
            foreach (var sistema in _sistemas)
            {
                var dono = sistema == _dono;
                if (!dono && !atual.Rara) continue;
                sistema.Abrir(dono, !atual.Rara ? null : dono ? "at--dono" : lado);
                if (!dono) lado = "at--direita";
            }
            _dono.Raiz.BringToFront();
        }

        private void Fechar()
        {
            _mostrada = null;
            _dono = null;
            _tampa.Mostrar(false);
            foreach (var sistema in _sistemas) sistema.Fechar();
        }

        /// <summary>A janela de um dos três.</summary>
        private sealed class Sistema
        {
            private const int LetrasDoTrenux = 40;

            private readonly JanelaDaAtualizacao _janela;
            private readonly SistemaDoPc _qual;
            private readonly VisualElement _corpo, _espera, _barra, _cheio, _carro, _senha, _campo, _selo, _chave;
            private readonly Label _titulo, _recado, _dicaDaBarra, _rotulo, _embaixo, _resposta, _preco;
            private readonly VisualElement[] _frases, _bolinhas;
            private string _classe;
            private bool _dono;
            private readonly VisualElement _pega;
            private Vector2 _desvio, _pegou;
            private int _frasesNaTela, _bolinhasNaTela;
            private EstadoDaSenha _senhaNaTela;
            private float _barraNaTela, _tranco;

            public Sistema(JanelaDaAtualizacao janela, SistemaDoPc qual, VisualElement raiz)
            {
                _janela = janela;
                _qual = qual;
                Raiz = raiz;
                _corpo = raiz.Q("janela");
                _titulo = raiz.Q<Label>("titulo");
                _frases = raiz.Query(className: "at-frase").ToList().ToArray();
                _espera = raiz.Q("espera");
                _barra = raiz.Q("barra");
                _cheio = raiz.Q("cheio");
                _carro = raiz.Q("carro");
                _recado = raiz.Q<Label>("recado");
                _dicaDaBarra = raiz.Q<Label>("dica-da-barra");
                _senha = raiz.Q("senha");
                _campo = raiz.Q("campo");
                _rotulo = raiz.Q<Label>("rotulo");
                _embaixo = raiz.Q<Label>("embaixo");
                _selo = raiz.Q("selo");
                _chave = raiz.Q("chave");
                _resposta = raiz.Q<Label>("resposta");
                _preco = raiz.Q<Label>("preco");
                var bolinhas = raiz.Q("bolinhas");
                _bolinhas = new VisualElement[12];
                for (var i = 0; i < _bolinhas.Length; i++)
                {
                    bolinhas.Add(_bolinhas[i] = new VisualElement { pickingMode = PickingMode.Ignore });
                    _bolinhas[i].AddToClassList("at-bolinha");
                }
                _pega = raiz.Q("pega");
                _pega.RegisterCallback<PointerDownEvent>(e =>
                {
                    if (e.button != 0) return;
                    Raiz.BringToFront(); // na rara, a de trás vem para a frente
                    _pegou = _desvio - NoPai(e.position);
                    _pega.AddToClassList("at-pega--na-mao");
                    _pega.CapturePointer(e.pointerId);
                });
                _pega.RegisterCallback<PointerMoveEvent>(e =>
                {
                    if (_pega.HasPointerCapture(e.pointerId)) Arrastar(_pegou + NoPai(e.position));
                });
                _pega.RegisterCallback<PointerUpEvent>(e =>
                {
                    if (e.button == 0) _pega.ReleasePointer(e.pointerId);
                });
                _pega.RegisterCallback<PointerCaptureOutEvent>(_ => _pega.RemoveFromClassList("at-pega--na-mao"));
                _campo.RegisterCallback<PointerDownEvent>(_ => _janela._nucleo.Apertar());
                _barra.RegisterCallback<PointerDownEvent>(e =>
                {
                    _barra.CapturePointer(e.pointerId);
                    Puxar(e.position);
                });
                _barra.RegisterCallback<PointerMoveEvent>(e =>
                {
                    if (_barra.HasPointerCapture(e.pointerId)) Puxar(e.position);
                });
                _barra.RegisterCallback<PointerUpEvent>(e => _barra.ReleasePointer(e.pointerId));
                _barra.RegisterCallback<PointerCaptureOutEvent>(_ => _janela._nucleo.SoltarBarra());
                raiz.Mostrar(false);
            }

            public VisualElement Raiz { get; }
            public bool NaTela { get; private set; }

            private Vector2 NoPai(Vector2 ponto) => Raiz.parent.WorldToLocal(ponto);

            // Só desenho: a mesa continua coberta e bloqueada em qualquer posição. O título nunca sai da tela.
            private void Arrastar(Vector2 desvio)
            {
                var casa = Raiz.layout;
                var tela = Raiz.parent.layout;
                _desvio.x = Mathf.Clamp(desvio.x, _janela._esquerda - casa.x, tela.width - TituloAVista - casa.x);
                _desvio.y = Mathf.Clamp(desvio.y, -casa.y, tela.height - AlturaDaBarra - _pega.layout.yMax - casa.y);
                Raiz.Mover(_desvio.x, _desvio.y);
            }

            private void Puxar(Vector2 ponto) => _janela._nucleo.Puxar((_barra.WorldToLocal(ponto).x - _carro.layout.x) / _carro.layout.width);

            public void Abrir(bool dono, string classe)
            {
                var nucleo = _janela._nucleo;
                var dados = nucleo.Dados;
                var textos = dados.Sistemas[_qual];
                var espera = nucleo.Atual.Forma == FormaDaAtualizacao.Espera;
                _dono = dono;
                _classe = classe;
                if (classe != null) Raiz.AddToClassList(classe);
                _desvio = Vector2.zero; // cada uma abre no lugar dela
                Raiz.Mover(0f, 0f);
                _titulo.text = espera ? textos.Titulo : textos.TituloDaSenha;
                _preco.text = textos.Etiqueta ?? "";
                foreach (var frase in _frases) frase.Mostrar(false);
                _espera.Mostrar(dono && espera);
                _senha.Mostrar(dono && !espera);
                _recado.text = nucleo.Recado ?? "";
                _recado.Mostrar(nucleo.Recado != null);
                _dicaDaBarra.text = textos.DicaDaBarra;
                _rotulo.text = dados.CampoDaSenha;
                _embaixo.text = dados.EmbaixoDaSenha;
                _resposta.text = dados.DicaDaSenha;
                _chave.Mostrar(true);
                foreach (var bolinha in _bolinhas) bolinha.visible = false;
                _selo.visible = false;
                _frasesNaTela = _bolinhasNaTela = 0;
                _senhaNaTela = EstadoDaSenha.Esperando;
                _barraNaTela = -1f;
                _tranco = SegundosDoTranco;
                NaTela = true;
                Raiz.Mostrar(true);
            }

            public void Fechar()
            {
                if (!NaTela) return;
                NaTela = false;
                if (_classe != null) Raiz.RemoveFromClassList(_classe);
                Raiz.Mostrar(false); // esconder já solta o cursor
            }

            public void Atualizar(float segundos, float entrada)
            {
                var nucleo = _janela._nucleo;
                if (nucleo.Atual.Forma == FormaDaAtualizacao.Espera)
                {
                    MostrarFrases(nucleo);
                    if (_dono) MoverBarra((float)nucleo.Andamento);
                }
                else MostrarSenha(nucleo);

                if (entrada < 1f || _tranco < SegundosDoTranco)
                {
                    _tranco += segundos;
                    var tranco = Opcoes.MenosMovimento ? 0f : 0.03f * Mathf.Sin(Mathf.PI * Animacao.Parte(_tranco, 0f, SegundosDoTranco));
                    var tamanho = 0.92f + 0.08f * Animacao.SaidaSuave(entrada) + tranco;
                    _corpo.Escalar(tamanho, tamanho);
                }
                else if (_tranco < float.MaxValue)
                {
                    _tranco = float.MaxValue;
                    _corpo.Escalar(1f, 1f);
                }
            }

            private void MostrarFrases(AtualizacaoDoSistema nucleo)
            {
                for (; _frasesNaTela < nucleo.FrasesNaTela; _frasesNaTela++)
                {
                    var frase = nucleo.Frases[_frasesNaTela];
                    if (!nucleo.Atual.Rara) MostrarFrase(_frasesNaTela, frase);
                    else if (frase.Quem == _qual)
                    {
                        MostrarFrase(0, frase);
                        _tranco = 0f; // quem fala se mexe
                    }
                }
            }

            private void MostrarFrase(int linha, FraseNaJanela frase)
            {
                _frases[linha].Q<Label>(className: "at-quem").text = _janela._nucleo.Dados.Sistemas[frase.Quem].Nome;
                _frases[linha].Q<Label>(className: "at-texto").text = frase.Texto;
                _frases[linha].Mostrar(true);
            }

            private void MoverBarra(float andamento)
            {
                if (_qual == SistemaDoPc.Trenux) andamento = Mathf.Floor(andamento * LetrasDoTrenux) / LetrasDoTrenux; // uma letra por vez
                if (andamento == _barraNaTela) return;
                _barraNaTela = andamento;
                _cheio.style.translate = new Translate(Length.Percent((andamento - 1f) * 100f), 0f);
                _carro.style.translate = new Translate(Length.Percent(andamento * 100f), 0f);
            }

            private void MostrarSenha(AtualizacaoDoSistema nucleo)
            {
                for (; _dono && _bolinhasNaTela < nucleo.Bolinhas; _bolinhasNaTela++) _bolinhas[_bolinhasNaTela].visible = true;
                for (; _dono && _bolinhasNaTela > nucleo.Bolinhas; _bolinhasNaTela--) _bolinhas[_bolinhasNaTela - 1].visible = false;
                if (_senhaNaTela == nucleo.Senha) return;
                _senhaNaTela = nucleo.Senha;
                var recusada = _senhaNaTela == EstadoDaSenha.Recusada;
                var respondeu = recusada || _senhaNaTela == EstadoDaSenha.Aceita;
                _selo.visible = _dono && respondeu;
                _selo.EnableInClassList("at-selo--recusada", recusada);
                _selo.EnableInClassList("at-selo--aceita", !recusada);
                if (!respondeu || nucleo.Resposta.Quem != _qual) return;
                if (_dono)
                {
                    _chave.Mostrar(false);
                    _resposta.text = nucleo.Resposta.Texto;
                }
                else MostrarFrase(0, nucleo.Resposta);
                if (nucleo.Atual.Rara) _tranco = 0f;
            }
        }
    }

    internal static class Visibilidade
    {
        public static void Mostrar(this VisualElement alvo, bool sim) => alvo.style.display = sim ? DisplayStyle.Flex : DisplayStyle.None;
    }
}
