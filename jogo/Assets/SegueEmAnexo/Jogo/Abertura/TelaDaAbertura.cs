using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Video;

namespace SegueEmAnexo
{
    /// <summary>
    /// TremOS ligando, quatro avisos e o logo, que termina no mesmo quadro em que o menu começa. Um toque pula um quadro; Esc pula tudo.
    /// Da segunda vez em diante, só o logo.
    /// </summary>
    public sealed class TelaDaAbertura : Tela
    {
        public enum Parte { Nenhuma, Sistema, Avisos, Logo, Saindo }

        private const float EsperaEntrePulos = 0.25f; // o mesmo toque chega como tecla e como confirmação
        private const float Sumico = 0.25f;
        private const float EsperaDoAbrindo = 0.5f;
        private const float LogoParado = 1f; // com "Menos movimento"
        private const float Escuro = 0.2f;

        private readonly VisualElement _video, _escuro, _avisosRaiz;
        private readonly Label _abrindo, _pular;
        private TocadorDeVideo _tocador;
        private AvisosDaAbertura _avisos;
        private float _tempo, _sumiu, _clareando;
        private float _ultimoPulo;

        public TelaDaAbertura(JogoEmCena jogo, VisualElement raiz) : base(jogo, raiz)
        {
            _video = raiz.Q("video");
            _escuro = raiz.Q("escuro");
            _avisosRaiz = raiz.Q("avisos");
            _abrindo = raiz.Q<Label>("abrindo");
            _pular = raiz.Q<Label>("pular");
            raiz.focusable = true;
            raiz.RegisterCallback<PointerDownEvent>(_ => Pular());
        }

        public override VisualElement Primeiro => Raiz;
        public override Tema? Musica => Tema.Silencio;

        public Parte Agora { get; private set; }
        /// <summary>De 0 a 3, durante os avisos.</summary>
        public int Aviso => _avisos?.Atual ?? -1;
        /// <summary>Segundos do vídeo que está passando.</summary>
        public double HoraDoVideo => _tocador != null && _tocador.Tocando ? _tocador.Hora : -1;

        public void Comecar(bool inteira)
        {
            Raiz.style.opacity = 1f;
            _escuro.style.opacity = 0f;
            _avisosRaiz.style.display = DisplayStyle.None;
            _video.style.backgroundImage = StyleKeyword.None;
            _abrindo.style.visibility = Visibility.Hidden;
            _pular.style.visibility = Visibility.Visible;
            _sumiu = _tempo = 0f;
            _ultimoPulo = Time.unscaledTime;
            Jogo.Pilha.Abrir(this);
            if (inteira)
            {
                _avisos = new AvisosDaAbertura(_avisosRaiz, Jogo.Som.Plim);
                _avisos.Carregar();
                if (Opcoes.MenosMovimento) PassarAosAvisos();
                else TocarVideo(Parte.Sistema, "tremos");
            }
            else PassarAoLogo();
        }

        public override void AoFechar()
        {
            Agora = Parte.Nenhuma;
            _avisos?.Terminar();
            _avisos = null;
            _tocador?.Dispose();
            _tocador = null;
            _video.style.backgroundImage = StyleKeyword.None;
            Resources.UnloadUnusedAssets(); // as imagens dos avisos não voltam a aparecer
        }

        /// <summary>O jogo parou ou voltou a andar: o vídeo vai junto.</summary>
        public void Congelar(bool parar) => _tocador?.Congelar(parar);

        public override void AoTeclar() => Pular();
        public override void AoCancelar() => Terminar(true);

        public override void Atualizar(float passo)
        {
            _tempo += passo;
            _tocador?.Atualizar(passo);
            switch (Agora)
            {
                case Parte.Sistema:
                    // Se o primeiro vídeo demorar, a pessoa sabe que já está no jogo.
                    _abrindo.style.visibility = _tempo > EsperaDoAbrindo && !_tocador.Tocando ? Visibility.Visible : Visibility.Hidden;
                    break;
                case Parte.Avisos:
                    _clareando += passo;
                    _escuro.style.opacity = 1f - Animacao.Parte(_clareando, 0f, Escuro);
                    _avisos.Atualizar(passo);
                    if (_avisos.Terminou) PassarAoLogo();
                    break;
                case Parte.Logo:
                    if (_tocador == null && _tempo >= LogoParado) Terminar(false);
                    break;
                case Parte.Saindo:
                    _sumiu += passo;
                    Raiz.style.opacity = 1f - Mathf.Clamp01(_sumiu / Sumico);
                    // O menu só recebe comandos depois disto: o toque que pulou não aperta "Jogar".
                    if (_sumiu >= Sumico) Jogo.Pilha.Fechar(this);
                    break;
            }
        }

        /// <summary>Um toque: passa um quadro de aviso ou um vídeo.</summary>
        public void Pular()
        {
            if (Time.unscaledTime - _ultimoPulo < EsperaEntrePulos) return;
            _ultimoPulo = Time.unscaledTime;
            switch (Agora)
            {
                case Parte.Sistema: PassarAosAvisos(); break;
                case Parte.Avisos: _avisos.Avancar(); break;
                case Parte.Logo: Terminar(true); break;
            }
        }

        private void PassarAosAvisos()
        {
            Agora = Parte.Avisos;
            _tempo = _clareando = 0f;
            _tocador?.Parar();
            _abrindo.style.visibility = Visibility.Hidden;
            _video.style.backgroundImage = StyleKeyword.None;
            _avisos.Comecar();
            if (!Opcoes.MenosMovimento) PrepararVideo("logo"); // carrega enquanto os avisos passam
        }

        private void PassarAoLogo()
        {
            _escuro.style.opacity = 0f;
            if (!Opcoes.MenosMovimento)
            {
                TocarVideo(Parte.Logo, "logo");
                return;
            }
            // O logo pronto é o do menu, que já está atrás.
            Agora = Parte.Logo;
            _tempo = 0f;
            Raiz.style.opacity = 0f;
        }

        private string _preparado;

        private void PrepararVideo(string nome)
        {
            if (_tocador == null)
            {
                _tocador = new TocadorDeVideo(Jogo.gameObject, 1920, 1080);
                _tocador.Terminou += AoTerminarVideo;
            }
            _preparado = nome;
            _tocador.Preparar(Resources.Load<VideoClip>("Abertura/" + nome), Resources.Load<AudioClip>("Sons/" + nome));
        }

        private void TocarVideo(Parte parte, string nome)
        {
            Agora = parte;
            _tempo = 0f;
            if (_preparado != nome || _tocador == null) PrepararVideo(nome);
            _preparado = null;
            _video.style.backgroundImage = Background.FromRenderTexture((RenderTexture)_tocador.Textura);
            _tocador.Tocar();
        }

        private void AoTerminarVideo(bool tocou)
        {
            if (Agora == Parte.Sistema) PassarAosAvisos();
            else if (Agora == Parte.Logo) Terminar(!tocou);
        }

        private void Terminar(bool calar)
        {
            if (Agora == Parte.Saindo || Agora == Parte.Nenhuma) return;
            Agora = Parte.Saindo;
            _sumiu = 0f;
            _pular.style.visibility = Visibility.Hidden;
            // Sem calar, o acorde final do logo termina por cima do menu.
            if (calar)
            {
                _tocador?.Parar();
                Jogo.Som.CalarEfeitos();
            }
            Opcoes.AberturaVista = true;
            Opcoes.Gravar();
        }
    }
}
