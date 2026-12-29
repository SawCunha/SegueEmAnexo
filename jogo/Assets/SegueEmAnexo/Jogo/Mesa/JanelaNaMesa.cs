using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>O que toda janela tem: moldura, título, fogo, marca de alvo e tranco. A posição vem do núcleo e é a mesma da colisão.</summary>
    internal class JanelaNaMesa
    {
        private const float DuracaoDoTranco = 0.3f, DuracaoDoDestaque = 1.5f, DuracaoDoPulo = 0.35f;

        private readonly VisualElement _foco, _brasa, _pega, _borda, _alca;
        private readonly VisualElement[] _controles;
        private readonly Chama _chama;
        private readonly FaixaDoTitulo _faixa;
        private bool _aberta = true, _marcada, _brasaAcesa, _pegavel, _pegada;
        private VisualElement _selo;
        private float _destaque = DuracaoDoDestaque;
        private float _tranco = DuracaoDoTranco, _x = float.NaN, _y, _largura, _altura, _escala = 1f;
        private Borda _bordaMarcada;
        private ControleDaJanela _controleMarcado;
        private bool _maximizada;

        /// <summary>O que a doca, sempre na frente, cobre do pé de uma janela maximizada. Sai quando ela for para a barra (T016).</summary>
        public const float SobADoca = 102f;

        public JanelaNaMesa(PecasDaMesa pecas, VisualElement pai, ModeloDeJanela modelo, string moldura, string titulo, int fase)
        {
            Modelo = modelo;
            Raiz = Montagem.Novo("janela-da-mesa janela--" + modelo.Id, pai, true);
            Raiz.name = modelo.Id;
            Raiz.style.width = _largura = modelo.Largura;
            Raiz.style.height = _altura = modelo.Altura;
            if (moldura != null) Montagem.Novo("moldura moldura--" + moldura, Raiz);
            if (titulo != null) _faixa = new FaixaDoTitulo(Raiz, moldura, modelo.Titulo);
            if (!modelo.Fixa)
            {
                _pega = Montagem.Novo("pega", Raiz);
                _pega.style.height = modelo.Titulo;
                Montagem.Novo("pega-linhas", _pega);
                _pega.Aparecer(false);
            }
            if (titulo != null)
            {
                Titulo = Montagem.Escrito("titulo-da-janela titulo--" + moldura, Raiz, titulo);
                Titulo.style.height = modelo.Titulo;
            }
            Corpo = Montagem.Novo("corpo-da-janela", Raiz);
            _brasa = Montagem.Novo(modelo.Fixa ? "ponto" : "brasa", Raiz);
            _brasa.Aparecer(false);
            Raiz.Add(_chama = new Chama(pecas, modelo.Fixa ? TipoDeChama.Solta : TipoDeChama.Faixa, fase));
            if (modelo.Comum)
            {
                // O canto que se puxa, sempre à vista.
                _alca = Montagem.Novo("alca", Raiz);
                Montagem.Novo("alca-risco", _alca);
                Montagem.Novo("alca-risco alca-risco--curto", _alca);
                _borda = Montagem.Novo("borda-marcada", Raiz);
                _controles = new[] { null, Controle("minimizar", modelo.Controles.Minimizar), Controle("maximizar", modelo.Controles.Maximizar), Controle("fechar", modelo.Controles.Fechar) };
            }
            _foco = Montagem.Novo("alvo-foco", Raiz);
            _foco.Aparecer(false);
        }

        // O desenho de cada um está em Partida.uss, por janela; o lugar é o mesmo do clique.
        private VisualElement Controle(string nome, float[] onde)
        {
            var controle = Montagem.Novo("controle controle--" + nome, Raiz);
            controle.name = "controle-" + nome;
            if (onde[0] < 0) controle.style.right = -onde[0] - onde[2];
            else controle.style.left = onde[0];
            controle.style.top = onde[1];
            controle.style.width = onde[2];
            controle.style.height = onde[3];
            Montagem.Novo("controle-sinal", controle);
            return controle;
        }

        /// <summary>O que está embaixo do mouse nesta janela: um dos três botões, ou uma borda que muda o tamanho.</summary>
        public void Marcar(ControleDaJanela controle, Borda borda)
        {
            if (_controles == null) return;
            if (controle != _controleMarcado)
            {
                _controles[(int)_controleMarcado]?.RemoveFromClassList("controle--sob");
                _controles[(int)(_controleMarcado = controle)]?.AddToClassList("controle--sob");
            }
            if (borda == _bordaMarcada) return;
            _bordaMarcada = borda;
            _borda.style.borderLeftWidth = Lado(Borda.Esquerda);
            _borda.style.borderRightWidth = Lado(Borda.Direita);
            _borda.style.borderTopWidth = Lado(Borda.Cima);
            _borda.style.borderBottomWidth = Lado(Borda.Baixo);
        }

        private float Lado(Borda qual) => (_bordaMarcada & qual) != 0 ? 7f : 0f;

        public ModeloDeJanela Modelo { get; }
        public VisualElement Raiz { get; }
        public VisualElement Corpo { get; }
        public Label Titulo { get; }
        /// <summary>A da sexta de agora: cada sexta tem as suas.</summary>
        public JanelaDaMesa Janela { get; private set; }

        public void Ligar(JanelaDaMesa janela)
        {
            Janela = janela;
            _tranco = DuracaoDoTranco;
            if (_destaque < DuracaoDoDestaque) Destacando(DuracaoDoDestaque);
        }

        /// <summary>Chama o olho para o "Solte aqui" desta janela: cor e um pulo só, sem piscar.</summary>
        public void Destacar()
        {
            _selo ??= Raiz.Q(className: "selo");
            if (_selo == null) return;
            _selo.AddToClassList("selo--destaque");
            _destaque = 0f;
        }

        private void Destacando(float idade)
        {
            _destaque = idade;
            var pulo = Opcoes.MenosMovimento || idade >= DuracaoDoPulo ? 1f : 1f + 0.1f * Mathf.Sin(Mathf.PI * idade / DuracaoDoPulo);
            _selo.Escalar(pulo, pulo);
            if (idade >= DuracaoDoDestaque) _selo.RemoveFromClassList("selo--destaque");
        }

        /// <summary>Levou uma pancada, ou um conserto.</summary>
        public void Reagir() => _tranco = 0f;

        /// <summary>Viva na janela ativa, apagada nas outras.</summary>
        public void MostrarAtiva(bool sim) => _faixa?.Acender(sim, Titulo);

        /// <summary>O título clareia e mostra a pega: com o mouse em cima e, mais forte, enquanto a janela é arrastada.</summary>
        public void MostrarPega(bool sim, bool naMao)
        {
            if (_pega == null) return;
            if (sim != _pegavel) _pega.Aparecer(_pegavel = sim);
            if (naMao != _pegada) _pega.EnableInClassList("pega--na-mao", _pegada = naMao);
        }

        public virtual void Desenhar(int quadroDoFogo, bool marcada, float dt)
        {
            if (Janela.NaTela != _aberta)
            {
                _aberta = Janela.NaTela;
                _escala = _aberta ? 1f : 0f;
                Raiz.Aparecer(_aberta);
                // Os efeitos dos botões devolvem o tamanho ao acabar. Nisto eles não mexem: guardada, ela continua sem aparecer.
                Raiz.style.visibility = _aberta ? StyleKeyword.Null : Visibility.Hidden;
                if (_aberta && !Modelo.Aberta) Reagir();
            }
            if (!_aberta) return;
            if (_destaque < DuracaoDoDestaque) Destacando(_destaque + dt);
            _chama.Mostrar(Janela.EmChamas, quadroDoFogo, dt);
            if (Janela.EmChamas != _brasaAcesa) _brasa.Aparecer(_brasaAcesa = Janela.EmChamas);
            if (marcada != _marcada) _foco.Aparecer(_marcada = marcada);
            var area = Janela.Area;
            if (area.Largura != _largura || area.Altura != _altura)
            {
                Raiz.style.width = _largura = area.Largura;
                Raiz.style.height = _altura = area.Altura;
            }
            if (Janela.Maximizada != _maximizada)
            {
                _controles[(int)ControleDaJanela.Maximizar].EnableInClassList("controle--restaurar", _maximizada = Janela.Maximizada);
                _alca.Mostrar(!_maximizada);
                Raiz.EnableInClassList("janela--maximizada", _maximizada);
            }
            if (area.X != _x || area.Y != _y) Raiz.Mover(_x = area.X, _y = area.Y);
            Medir(Mathf.Round(area.Largura), Mathf.Round(area.Altura));
            if (_tranco >= DuracaoDoTranco && _escala == 1f) return;
            _tranco += dt;
            _escala = Opcoes.MenosMovimento || _tranco >= DuracaoDoTranco ? 1f : 1f + (Modelo.Fixa ? 0.16f : 0.025f) * Mathf.Sin(Mathf.PI * _tranco / DuracaoDoTranco);
            Raiz.Escalar(_escala, _escala);
        }

        // Só os caos que fazem uma janela crescer mudam o tamanho. Em pixels inteiros, o layout não é refeito a cada quadro.
        private void Medir(float largura, float altura)
        {
            if (largura != _largura) Raiz.style.width = _largura = largura;
            if (altura != _altura) Raiz.style.height = _altura = altura;
        }
    }

    /// <summary>Um alvo da doca: a imagem é a janela inteira, e queima em cima de si mesma.</summary>
    internal sealed class AlvoDaDoca : JanelaNaMesa
    {
        private readonly VisualElement _imagem;
        private readonly StyleBackground _normal, _chamas;
        private bool _queimando;

        public AlvoDaDoca(PecasDaMesa pecas, VisualElement pai, ModeloDeJanela modelo, int fase) : base(pecas, pai, modelo, null, null, fase)
        {
            _normal = pecas.Fundo(modelo.Id + "_normal");
            _chamas = pecas.Tem(modelo.Id + "_chamas") ? pecas.Fundo(modelo.Id + "_chamas") : _normal; // nem todo alvo pega fogo
            var meio = Montagem.Novo("ponto", Corpo);
            meio.Mover(modelo.Largura / 2f, modelo.Altura / 2f);
            _imagem = pecas.Imagem(modelo.Id + "_normal", meio);
        }

        public override void Desenhar(int quadroDoFogo, bool marcada, float dt)
        {
            if (Janela.EmChamas != _queimando) _imagem.style.backgroundImage = (_queimando = Janela.EmChamas) ? _chamas : _normal;
            base.Desenhar(quadroDoFogo, marcada, dt);
        }
    }

    /// <summary>Um aviso de "sem ciano". São doze, com nove textos que se revezam.</summary>
    internal sealed class AvisoDaImpressora : JanelaNaMesa
    {
        private const int TextosDiferentes = 9;

        public AvisoDaImpressora(PecasDaMesa pecas, VisualElement pai, ModeloDeJanela modelo, int copia, DadosDoCaos caos, TabelaDeTextos textos, int fase)
            : base(pecas, pai, modelo, "impressora", textos.De("janela.impressora.titulo"), fase)
        {
            var chave = "caos.sem-ciano." + (1 + copia % TextosDiferentes);
            Montagem.Novo("triangulo", Raiz);
            Montagem.Escrito("aviso-frase", Corpo, textos.De(chave + ".titulo"));
            Montagem.Escrito("aviso-texto", Corpo, textos.De(chave + ".texto"));
            Montagem.Selo(pecas, Corpo, caos).AddToClassList("aviso-selo");
            // Só o desenho: quem sabe que ele foi clicado é o núcleo, pela mesma área de numeros.json. A peça tem 10 px de folga em volta.
            var botao = Montagem.Escrito("aviso-botao", Corpo, textos.De(chave + ".botao"));
            botao.pickingMode = PickingMode.Position;
            botao.style.left = modelo.Botao[0] - 10f;
            botao.style.top = modelo.Botao[1] - 10f;
            botao.style.width = modelo.Botao[2] + 20f;
            botao.style.height = modelo.Botao[3] + 20f;
        }
    }
}
