using System;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>
    /// A cena única do jogo. Monta as telas, cuida da pilha e liga uma à outra. O que é de uma tela só fica nela.
    /// </summary>
    [RequireComponent(typeof(PanelRenderer))]
    public sealed class JogoEmCena : MonoBehaviour
    {
        private PanelRenderer _painel;
        private int _versaoDaInterface;
        private bool _abriu, _semFoco;
        public SonsDaInterface SonsDaInterface { get; private set; }

        /// <summary>De onde vem o andamento da tela azul. Os testes e o roteiro trocam, para imitar demora e falha.</summary>
        public Func<ICarregamento> Carregar { get; set; }

        /// <summary>O jogo pediu para fechar. Os testes trocam.</summary>
        public Action Fechar { get; set; } = Application.Quit;

        /// <summary>Null até a interface carregar.</summary>
        public VisualElement Raiz { get; private set; }
        public Pilha Pilha { get; private set; }
        public Som Som { get; private set; }
        public Menu Menu { get; private set; }
        public TelaDaAbertura TelaDaAbertura { get; private set; }
        public JanelaDeSaves JanelaDeSaves { get; private set; }
        public JanelaDeConquistas JanelaDeConquistas { get; private set; }
        public JanelaDoAlbum JanelaDoAlbum { get; private set; }
        public JanelaDeOpcoes JanelaDeOpcoes { get; private set; }
        public JanelaDeCreditos JanelaDeCreditos { get; private set; }
        public Pergunta Pergunta { get; private set; }
        public TelaAzul TelaAzul { get; private set; }
        public TelaDaPartida TelaDaPartida { get; private set; }
        public Pausa Pausa { get; private set; }
        public TelaDeFim TelaDeFim { get; private set; }
        /// <summary>A mesma tela, só para o vídeo que o álbum pede: a do fim da sexta pode estar embaixo dele, esperando.</summary>
        public TelaDeFim TelaDeRever { get; private set; }
        /// <summary>A tela que "Jogar" abre depois da azul.</summary>
        public Tela Partida { get; set; }
        /// <summary>Abre o álbum, a partir da tela de fim, já na moldura da sexta que acabou. Null: o botão não aparece.</summary>
        public Action AbrirAlbum { get; set; }

        private void Awake()
        {
            Carregar ??= CarregarPartida;
            Roteiro.PrepararSePedido(this);
            TelaDoJogo.Abrir();
            Som = new Som(gameObject);
            var seta = Resources.Load<Texture2D>("Interface/cursor");
            UnityEngine.Cursor.SetCursor(seta, new Vector2(6f, 6f), CursorMode.Auto);
            if (ServicoDeSaves.AbrirUltimo()) _saveNovo = true;
            Opcoes.Mudaram += AplicarConforto;
            _painel = GetComponent<PanelRenderer>();
            _painel.RegisterUIReloadCallback(AoCriarInterface);
        }

        private bool _saveNovo;

        private void OnDestroy()
        {
            _painel.UnregisterUIReloadCallback(AoCriarInterface);
            Opcoes.Mudaram -= AplicarConforto;
            Som.Dispose();
            ServicoDeSaves.EsperarGravacao();
        }

        private void AoCriarInterface(PanelRenderer painel, VisualElement raiz, int versao)
        {
            if (versao == _versaoDaInterface) return;
            _versaoDaInterface = versao;
            Raiz = raiz.Q("tela");
            Textos.Preencher(Raiz);
            Pilha = new Pilha(Raiz);
            Menu = new Menu(this, Camada("menu"));
            TelaDaAbertura = new TelaDaAbertura(this, Camada("abertura"));
            JanelaDeSaves = new JanelaDeSaves(this, Camada("saves"));
            JanelaDeConquistas = new JanelaDeConquistas(this, Camada("conquistas"));
            JanelaDoAlbum = new JanelaDoAlbum(this, Camada("album"));
            JanelaDeOpcoes = new JanelaDeOpcoes(this, Camada("opcoes"));
            JanelaDeCreditos = new JanelaDeCreditos(this, Camada("creditos"));
            Pergunta = new Pergunta(this, Camada("pergunta"));
            TelaAzul = new TelaAzul(this, Camada("azul"));
            Partida = TelaDaPartida = new TelaDaPartida(this, Camada("partida"));
            TelaDeFim = new TelaDeFim(this, Camada("fim"));
            TelaDeRever = new TelaDeFim(this, Camada("rever"));
            AbrirAlbum = () => JanelaDoAlbum.Abrir(TelaDeFim.Moldura, TelaDeFim.Modo);
            Pausa = new Pausa(this, Camada("pausa"));
            SonsDaInterface = new SonsDaInterface(Raiz, Som.Tocar);
            AplicarConforto();
            Raiz.RegisterCallback<NavigationCancelEvent>(e =>
            {
                e.StopPropagation();
                if (Pilha.Topo is Janela || Pilha.Topo == Pergunta || Pilha.Topo == Pausa) SonsDaInterface.Voltar();
                Pilha.Topo?.AoCancelar();
            }, TrickleDown.TrickleDown);

            Pilha.Abrir(Menu);
            if (!_abriu) TelaDaAbertura.Comecar(!Opcoes.AberturaVista);
            _abriu = true;
            if (_saveNovo) Gravar(); // o primeiro save é criado sozinho
            _saveNovo = false;
        }

        // Cada tela é uma instância de UXML com este nome.
        private VisualElement Camada(string nome) => Raiz.Q<TemplateContainer>(nome) ?? throw new InvalidOperationException($"Falta a tela \"{nome}\" em Jogo.uxml.");

        private void Update()
        {
            TelaDoJogo.Atualizar();
            if (Raiz == null) return;
            var passo = RitmoDeQuadros.Passo;
            Som.Musica.Tema = Pilha.Tema;
            Som.Atualizar(passo);
            if (ApertouTecla()) Pilha.Topo?.AoTeclar();
            Pilha.Atualizar(passo);
        }

        private static bool ApertouTecla()
        {
            var teclado = Keyboard.current;
            return teclado != null && teclado.anyKey.wasPressedThisFrame && !teclado.escapeKey.isPressed;
        }

        private void OnApplicationFocus(bool comFoco)
        {
            if (comFoco) RitmoDeQuadros.TentarDeNovo();
            _semFoco = !comFoco && Opcoes.PausarSemFoco && !TelaDoJogo.SempreAndando;
            if (_semFoco) PausarPorFaltaDeFoco();
            else TelaDaPartida?.PerderPonteiro();
            AcertarPausaDoSom();
        }

        /// <summary>O que acontece na tela de cima quando a pessoa vai para outro programa. Os testes chamam direto.</summary>
        public void PausarPorFaltaDeFoco() => Pilha?.Topo?.AoPerderFoco();

        /// <summary>O único lugar que cala tudo: sem foco ou com a pausa aberta.</summary>
        internal void AcertarPausaDoSom() => AudioListener.pause = _semFoco || Pausa != null && Pausa.Aberta;

        private ICarregamento CarregarPartida()
        {
            var carregamento = new CarregamentoDaPartida(CarregamentoDaPartida.Caminhos().Concat(Som.Banco.Caminhos()), TelaDaPartida.Preparo());
            StartCoroutine(carregamento.Rodar());
            return carregamento;
        }

        /// <summary>Passa pela tela azul e abre uma sexta nova.</summary>
        /// <param name="rapida">"Outra sexta": a versão de 1 s.</param>
        public void Jogar(bool rapida)
        {
            var save = ServicoDeSaves.Atual;
            if (save == null)
            {
                Pilha.Abrir(JanelaDeSaves); // o save em uso não abre: a pessoa escolhe outro
                return;
            }
            TelaAzul.Comecar(rapida, !save.JaJogou, Carregar(), AbrirPartida, () => AvisarQueFalhou(rapida));
        }

        /// <summary>Volta às 9h, no mesmo modo, pela tela azul rápida. O que estava aberto só sai quando ela já cobriu tudo.</summary>
        public void OutraSexta() => Jogar(true);

        private void AbrirPartida()
        {
            Pilha.LimparEntre(Menu);
            Pilha.AbrirPorBaixo(Partida);
        }

        private void AvisarQueFalhou(bool rapida) =>
            Pergunta.Fazer(Textos.De("azul.falhou"), "", Textos.De("azul.voltar"), () => Pilha.VoltarPara(Menu), Textos.De("azul.denovo"), () => Jogar(rapida), fundo: true);

        /// <summary>Grava o save em uso sem parar o jogo. Se falhar, pergunta o que fazer.</summary>
        public void Gravar()
        {
            if (ServicoDeSaves.Atual != null) AvisarSeNaoGravar(ServicoDeSaves.Atual.Gravar());
        }

        /// <summary>Espera uma gravação já pedida e, se ela falhar, pergunta o que fazer.</summary>
        public async void AvisarSeNaoGravar(System.Threading.Tasks.Task<string> gravacao)
        {
            var erro = await gravacao;
            if (erro == null || this == null) return;
            Debug.LogWarning($"Save {ServicoDeSaves.Atual?.Numero} não gravado: {erro}");
            Pergunta.Fazer(Textos.De("gravar.titulo"), Textos.De("gravar.falhou"), Textos.De("gravar.semsalvar"), null, Textos.De("gravar.denovo"), Gravar);
        }

        public void ReverAbertura()
        {
            Pilha.VoltarPara(Menu);
            TelaDaAbertura.Comecar(true);
        }

        public void Sair()
        {
            Opcoes.Gravar();
            ServicoDeSaves.EsperarGravacao();
            Fechar();
        }

        private void AplicarConforto()
        {
            if (Raiz == null) return;
            Raiz.EnableInClassList("texto-125", Opcoes.TamanhoDoTexto == 125);
            Raiz.EnableInClassList("texto-150", Opcoes.TamanhoDoTexto == 150);
            Raiz.EnableInClassList("menos-clarao", Opcoes.MenosClarao);
        }
    }
}
