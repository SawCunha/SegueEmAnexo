using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>
    /// O desenho das interrupções leves. Lê <see cref="Sexta.Interrupcao"/>, acha o desenho dela em Dados/interrupcoes.json e o acompanha até o fim.
    /// Da regra, só usa <see cref="Sexta.Dispensar()"/>, quando clicam. Tudo é montado uma vez, na tela azul; ver <see cref="Criar"/> para ligar uma família nova.
    /// </summary>
    public sealed class InterrupcoesNaMesa
    {
        private readonly VisualElement _mesa, _camada;
        private readonly float _raioDoIcone;
        private readonly Dictionary<string, Desenho> _desenhos = new Dictionary<string, Desenho>();
        private Sexta _sexta;
        private Desenho _atual;
        private string _id;
        private float _andamento, _gesto, _duraOGesto;
        private bool _clicada, _deLado;

        /// <param name="raiz">A instância de Partida.uxml, já com as janelas e a câmera montadas.</param>
        public InterrupcoesNaMesa(VisualElement raiz, Numeros numeros)
        {
            _mesa = raiz.Q("mesa");
            _camada = raiz.Q("interrupcoes");
            _raioDoIcone = numeros.Mao.RaioDePegar;
            Dados = DadosDasInterrupcoes.Ler(Textos.LerArquivo("Dados/interrupcoes"));
            var palco = new Palco(raiz, new PecasDasInterrupcoes(), new Sorteio((ulong)DateTime.UtcNow.Ticks));
            foreach (var par in Dados.Todas)
            {
                var desenho = Criar(par.Value, palco);
                desenho.Sumir();
                _desenhos.Add(par.Key, desenho);
            }
            // Antes dos botões e da mesa: o clique nela para aqui.
            _mesa.RegisterCallback<PointerDownEvent>(AoApertar, TrickleDown.TrickleDown);
        }

        /// <summary>A tabela: cada família de interrupcoes.json e quem a desenha.</summary>
        private static Desenho Criar(DesenhoDaInterrupcao dados, Palco palco) => dados.Desenho switch
        {
            FamiliaDeDesenho.Ala => new SoAAla(),
            FamiliaDeDesenho.Espia => new EspiaNaPorta(dados, palco),
            FamiliaDeDesenho.Elevador => new ElevadorDaSala(palco),
            FamiliaDeDesenho.Luz => new LuzDaSala(palco),
            FamiliaDeDesenho.Visita => new Visita(dados, palco),
            FamiliaDeDesenho.Toca => new Toca(dados, palco),
            FamiliaDeDesenho.Passa => new Passa(palco),
            FamiliaDeDesenho.Voa => new Voa(dados, palco),
            FamiliaDeDesenho.Vento => new Vento(dados, palco),
            FamiliaDeDesenho.Terminal => new FalaNoTerminal(dados, palco),
            FamiliaDeDesenho.Escorrega => new Escorrega(palco),
            FamiliaDeDesenho.Espirra => new Espirra(dados, palco),
            _ => throw new InvalidOperationException($"interrupcoes.json: a família {dados.Desenho} não tem desenho.")
        };

        public DadosDasInterrupcoes Dados { get; }
        /// <summary>O id da que está na tela, contando o gesto de despedida, ou null.</summary>
        public string NaTela => _atual == null ? null : _id;
        /// <summary>Onde se clica nela, no palco. Vazio, se não se clica.</summary>
        public Rect Alvo => _atual == null || _clicada ? default : _atual.Alvo;

        public void Comecar(Sexta sexta)
        {
            Limpar();
            _sexta = sexta;
        }

        /// <summary>Nada dela fica na tela.</summary>
        public void Limpar()
        {
            _atual?.Sumir();
            _atual = null;
            _clicada = false;
        }

        private bool Pode => _sexta != null && !_sexta.Pausada && !_sexta.Acabou && (_sexta.Atualizacao == null || !_sexta.Atualizacao.Aberta);

        /// <summary>Uma vez por quadro, depois da mesa.</summary>
        /// <param name="ponteiro">No palco.</param>
        public void Desenhar(Vector2 ponteiro, float dt)
        {
            if (!Pode)
            {
                Limpar();
                return;
            }
            var agora = _sexta.Interrupcao;
            if (_clicada)
            {
                _gesto += dt;
                if (_gesto < _duraOGesto) _atual.Despedir(_gesto);
                else Limpar();
                if (_atual != null || agora != null && agora.Id == _id) return;
            }
            if (agora == null)
            {
                Limpar();
                return;
            }
            if (_atual == null || agora.Id != _id || agora.Andamento < _andamento) Abrir(agora);
            _andamento = agora.Andamento;
            if (_atual == null) return;
            PorDeLado();
            _atual.Sob = !_deLado && !OcupadaPelaMesa(ponteiro) && _atual.Alvo.Contains(ponteiro);
            _atual.Desenhar(agora.Andamento * agora.Dados.Duracao, dt);
        }

        private void Abrir(Interrupcao qual)
        {
            Limpar();
            _id = qual.Id;
            if (!_desenhos.TryGetValue(_id, out _atual)) return;
            _atual.Dura = qual.Dados.Duracao;
            _atual.Comecar(_sexta, qual);
        }

        // Quem leva um ícone ou uma peça precisa ver o alvo atrás dela.
        private void PorDeLado()
        {
            var deLado = _sexta.Mesa.IconeNaMao != null || _sexta.Mesa.PecaNaMao != null;
            if (deLado != _deLado) _camada.EnableInClassList("janelinhas--de-lado", _deLado = deLado);
        }

        // Ícone e peça ficam na frente: quem clica neles quer pegar.
        private bool OcupadaPelaMesa(Vector2 onde) => BotoesNaMesa.IconeOuPecaEm(_sexta.Mesa, _raioDoIcone, onde);

        private void AoApertar(PointerDownEvent e)
        {
            if (e.button != 0 || !Pode || _atual == null || _clicada) return;
            var agora = _sexta.Interrupcao;
            var onde = _mesa.WorldToLocal((Vector2)e.position);
            if (agora == null || agora.Id != _id || !agora.Dados.Clique || OcupadaPelaMesa(onde) || !_atual.Alvo.Contains(onde)) return;
            e.StopImmediatePropagation(); // nem arremesso, nem arrasto, nem piada de botão
            _clicada = true;
            _gesto = 0f;
            _duraOGesto = _atual.Clicar();
            _atual.Despedir(0f);
            _sexta.Dispensar();
        }
    }

    /// <summary>Uma família de desenho. O tempo é o da regra: quem pausa, para no meio e continua de onde estava.</summary>
    internal abstract class Desenho
    {
        /// <summary>Quanto esta dura, em segundos.</summary>
        public float Dura { get; set; }
        /// <summary>Com o mouse em cima.</summary>
        public bool Sob { get; set; }
        /// <summary>Onde o clique vale, no palco. Vazio: não se clica.</summary>
        public virtual Rect Alvo => default;

        /// <summary>Quanto o que se clica cresce com o mouse em cima.</summary>
        protected float Realce => Sob ? 1.07f : 1f;

        public abstract void Comecar(Sexta sexta, Interrupcao qual);
        /// <param name="t">Segundos desde o começo dela.</param>
        /// <param name="dt">Segundos desde o quadro anterior.</param>
        public abstract void Desenhar(float t, float dt);
        /// <summary>Clicaram. Devolve quanto dura o gesto de despedida.</summary>
        public virtual float Clicar() => 0f;
        /// <param name="t">Segundos desde o clique.</param>
        public virtual void Despedir(float t) { }
        /// <summary>Esconde tudo e devolve o que mexeu.</summary>
        public abstract void Sumir();

        /// <summary>Entra e sai com um salto que passa do ponto e volta: de 0 a 1, no começo e no fim.</summary>
        protected float Presenca(float t, float entra, float demora, float sai)
        {
            if (Opcoes.MenosMovimento) return t >= entra && t < sai ? 1f : 0f;
            return t < sai ? Mola.Em(Animacao.Parte(t, entra, demora)) : 1f - Animacao.EntradaSuave(Animacao.Parte(t, sai, demora));
        }

        private static readonly Chaves Mola = new Chaves((0f, 0f, Curva.Saida), (0.55f, 1.12f, Curva.VaiEVem), (0.8f, 0.97f, Curva.VaiEVem), (1f, 1f, Curva.Parada));
    }

    /// <summary>Tudo se passa na reação da ala, em camera.json.</summary>
    internal sealed class SoAAla : Desenho
    {
        public override void Comecar(Sexta sexta, Interrupcao qual) { }
        public override void Desenhar(float t, float dt) { }
        public override void Sumir() { }
    }

    /// <summary>O que os desenhos dividem: onde entram, as peças e o sorteio, que é só de enfeite.</summary>
    internal sealed class Palco
    {
        public Palco(VisualElement raiz, PecasDasInterrupcoes pecas, Sorteio sorteio)
        {
            Raiz = raiz;
            Frente = raiz.Q("interrupcoes");
            Atras = raiz.Q("interrupcoes-atras");
            Pecas = pecas;
            Sorteio = sorteio;
        }

        public VisualElement Raiz { get; }
        /// <summary>Por cima das janelas, atrás de peças, ícones e da placa da mira.</summary>
        public VisualElement Frente { get; }
        /// <summary>Por baixo das janelas e da doca.</summary>
        public VisualElement Atras { get; }
        public PecasDasInterrupcoes Pecas { get; }
        public Sorteio Sorteio { get; }
    }

    /// <summary>As imagens de Resources/Interrupcoes. Quem as faz é Ferramentas/arte_das_interrupcoes.py.</summary>
    internal sealed class PecasDasInterrupcoes
    {
        private const string Pasta = "Interrupcoes/";
        private readonly IReadOnlyDictionary<string, MedidaDaPeca> _medidas = LerLista();

        public static IEnumerable<string> Caminhos()
        {
            foreach (var peca in LerLista()) yield return Pasta + peca.Key;
        }

        private static IReadOnlyDictionary<string, MedidaDaPeca> LerLista() => MedidaDaPeca.Ler(Textos.LerArquivo(Pasta + "pecas"));

        /// <summary>A imagem com o pivô dela em cima do ponto do pai.</summary>
        public VisualElement Imagem(string nome, VisualElement pai)
        {
            if (!_medidas.TryGetValue(nome, out var medida)) throw new InvalidOperationException($"Falta a peça \"{nome}\" em Resources/{Pasta}pecas.json.");
            var textura = Resources.Load<Texture2D>(Pasta + nome);
            if (textura == null) throw new InvalidOperationException($"Falta a peça Resources/{Pasta}{nome}.png.");
            var imagem = Montagem.Novo("ponto", pai, true);
            imagem.name = nome;
            imagem.style.left = -medida.Pivo[0];
            imagem.style.top = -medida.Pivo[1];
            imagem.style.width = medida.Largura;
            imagem.style.height = medida.Altura;
            imagem.style.transformOrigin = new TransformOrigin(medida.Pivo[0], medida.Pivo[1]);
            imagem.style.backgroundImage = Background.FromTexture2D(textura);
            return imagem;
        }

        /// <summary>Um ponto em (x, y) que gira e estica em volta de si, para pendurar imagens.</summary>
        public static VisualElement No(VisualElement pai, float x = 0f, float y = 0f)
        {
            var no = ImagemDaAla.No("no", true);
            no.Mover(x, y);
            pai.Add(no);
            return no;
        }
    }

    /// <summary>Uma fala por vez, sem repetir enquanto houver nova; na volta, a primeira não é a última que saiu.</summary>
    internal sealed class Baralho
    {
        private readonly IReadOnlyList<string> _falas;
        private readonly int[] _ordem;
        private readonly Sorteio _sorteio;
        private int _vez;

        public Baralho(IReadOnlyList<string> falas, Sorteio sorteio)
        {
            _falas = falas;
            _sorteio = sorteio;
            _ordem = new int[falas.Count];
            for (var i = 0; i < _ordem.Length; i++) _ordem[i] = i;
            _vez = _ordem.Length;
        }

        public string Tirar()
        {
            if (_vez == _ordem.Length)
            {
                var ultima = _ordem[_ordem.Length - 1];
                for (var i = _ordem.Length - 1; i > 0; i--) Trocar(i, _sorteio.Inteiro(0, i));
                if (_ordem[0] == ultima) Trocar(0, _ordem.Length - 1);
                _vez = 0;
            }
            return _falas[_ordem[_vez++]];
        }

        private void Trocar(int a, int b) => (_ordem[a], _ordem[b]) = (_ordem[b], _ordem[a]);
    }
}
