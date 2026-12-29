using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Video;

namespace SegueEmAnexo
{
    /// <summary>
    /// Às 18h: a hora na tela, o vídeo do final e o resultado. Empate, reprise e derrota vão direto ao resultado de cada um. O final já está
    /// no save quando esta tela abre; o vídeo só decide se fica "visto". Se ele não tocar, vale a moldura e o texto.
    /// </summary>
    public sealed class TelaDeFim : Tela, IPausavel
    {
        public enum Parte { Nenhuma, Hora, Video, Resultado }

        private const float TempoDaHora = 2.2f; // o começo da badalada, antes do som do vídeo
        private const float EsperaDosBotoes = 0.7f; // quem ainda escrevia o e-mail não aperta "Outra sexta" sem querer
        private const float EsperaDePular = 0.25f;
        private const float EntradaDaMoldura = 0.6f, SomDaConquista = 1.4f;
        private const float Bocejo = 2.2f, Rebobina = 3f, BatidaDoCarimbo = 0.25f;

        private readonly VisualElement _janela, _passando, _video, _resultado, _textos, _moldura, _imagem, _pista, _pistaDaDerrota, _chefe, _figura, _ok, _derrota;
        private readonly Label _titulo, _hora, _travou, _pular, _numero, _nome, _molduraNova, _pistaTexto, _pistaDaDerrotaTexto, _carimbo;
        private readonly ScrollView _conquistas, _conquistasDaDerrota;
        private readonly Button _outra, _album, _outraDaDerrota;

        private SextaNoSave _partida;
        private Progresso _save;
        private IReadOnlyList<string> _ganhas;
        private TocadorDeVideo _tocador;
        private Task<string> _gravacao; // null depois de conferida
        private string _pasta, _versao;
        private int _final, _minuto;
        private Modo _modo;
        private float _tempo;
        private bool _pausado, _podePular, _reprise, _tocouConquista;

        public TelaDeFim(JogoEmCena jogo, VisualElement raiz) : base(jogo, raiz)
        {
            _janela = raiz.Q("janela");
            _passando = raiz.Q("passando");
            _video = raiz.Q("video");
            _resultado = raiz.Q("resultado");
            _textos = raiz.Q("textos");
            _moldura = raiz.Q("moldura");
            _imagem = raiz.Q("imagem");
            _pista = raiz.Q("pista");
            _chefe = raiz.Q("chefe");
            _figura = raiz.Q("figura");
            _derrota = raiz.Q("derrota");
            _titulo = raiz.Q<Label>("titulo");
            _hora = raiz.Q<Label>("hora");
            // Só o fim "travou enviando" a usa, embaixo do aviso grande. O tamanho da letra vem da tela e cresce com a opção de texto.
            _travou = Montagem.Escrito("fim-travou", _passando);
            _travou.name = "travou";
            _travou.style.position = Position.Absolute;
            _travou.style.left = _travou.style.right = 90f;
            _travou.style.bottom = 150f;
            _travou.style.unityTextAlign = TextAnchor.MiddleCenter;
            _travou.style.color = (Color)new Color32(255, 246, 224, 255); // o papel: o fundo desta parte é preto, nunca azul
            _pular = raiz.Q<Label>("pular");
            _numero = raiz.Q<Label>("numero");
            _nome = raiz.Q<Label>("nome");
            _molduraNova = raiz.Q<Label>("moldura-nova");
            _pistaTexto = raiz.Q<Label>("pista-texto");
            _pistaDaDerrota = raiz.Q("derrota-pista");
            _pistaDaDerrotaTexto = raiz.Q<Label>("derrota-pista-texto");
            _ok = raiz.Q("ok");
            _carimbo = raiz.Q<Label>("carimbo");
            _conquistas = raiz.Q<ScrollView>("conquistas");
            _conquistasDaDerrota = raiz.Q<ScrollView>("derrota-conquistas");
            _outra = raiz.Q<Button>("outra");
            _album = raiz.Q<Button>("album");
            _outraDaDerrota = raiz.Q<Button>("derrota-outra");
            _outra.clicked += OutraSexta;
            _outraDaDerrota.clicked += OutraSexta;
            _album.clicked += () => jogo.AbrirAlbum?.Invoke();
            raiz.Q<Button>("menu").clicked += IrAoMenu;
            raiz.Q<Button>("derrota-menu").clicked += IrAoMenu;
            foreach (var rolo in new[] { _conquistas, _conquistasDaDerrota }) rolo.focusable = rolo.verticalScroller.slider.focusable = false;
            foreach (var parte in new[] { _moldura, _carimbo, _ok, _figura }) parte.usageHints = UsageHints.DynamicTransform;
            raiz.focusable = true;
            raiz.RegisterCallback<PointerDownEvent>(_ => Pular());
        }

        public Parte Agora { get; private set; }
        /// <summary>De quem é a moldura que esta sexta encheu ou em que anotou uma pista. Null se não mexeu em nenhuma.</summary>
        public int? Moldura => (_partida?.Sexta.Final ?? _partida?.Sexta.PistaDe)?.Id;
        public Modo Modo => _modo;
        /// <summary>Null fora do vídeo.</summary>
        public TocadorDeVideo Tocador => _tocador;
        /// <summary>De onde vem o vídeo. Os testes trocam, para imitar um arquivo que falta.</summary>
        public Func<string, VideoClip> LerVideo { get; set; } = Resources.Load<VideoClip>;

        private bool Prontos => Agora == Parte.Resultado && _tempo >= EsperaDosBotoes;
        private bool Derrotada => _partida != null && _partida.Sexta.Desfecho == Desfecho.Derrota;
        public override VisualElement Primeiro => !Prontos ? Raiz : Derrotada ? _outraDaDerrota : _outra;
        public override Tema? Musica => Agora == Parte.Resultado && !Derrotada ? Tema.Fim : Tema.Silencio;

        /// <summary>O fim de uma sexta que acabou.</summary>
        /// <param name="conquistas">As que saíram às 18h. As outras já tiveram o aviso delas.</param>
        public void Comecar(SextaNoSave partida, IReadOnlyList<string> conquistas)
        {
            var sexta = partida.Sexta;
            _partida = partida;
            _save = partida.Save;
            _ganhas = conquistas;
            _gravacao = partida.Gravacao;
            _modo = sexta.Contexto.Modo;
            _reprise = sexta.Desfecho == Desfecho.Empate && sexta.TeveReprise;
            _pausado = false;
            Jogo.Pilha.Abrir(this);
            if (sexta.Desfecho == Desfecho.Final) Passar(sexta.Dados.Finais.PastaDe(sexta.Final.Id), sexta.Final.Id);
            else MostrarResultado();
        }

        /// <summary>Só o vídeo, para o "Assistir" e o "Rever" do álbum: no fim, volta para a tela de baixo.</summary>
        public void Assistir(string pasta, int final, Modo modo)
        {
            _partida = null;
            _gravacao = null;
            _save = ServicoDeSaves.Atual;
            _modo = modo;
            _pausado = false;
            Jogo.Pilha.Abrir(this);
            Passar(pasta, final);
        }

        /// <summary>O fim do nome dos arquivos de um modo: "video-sem-rh", "moldura-com-rh".</summary>
        internal static string Versao(Modo modo) => modo == Modo.ComRh ? "com-rh" : "sem-rh";

        // ---------------------------------------------------------------- a hora e o vídeo

        private void Passar(string pasta, int final)
        {
            _pasta = pasta;
            _final = final;
            _versao = Versao(_modo);
            _podePular = _save.ViuOVideo(final, _modo);
            Agora = Parte.Hora;
            _tempo = 0f;
            Ligar(_janela, true);
            Ligar(_passando, true);
            Ligar(_resultado, false);
            Ligar(_derrota, false);
            Ligar(_hora, true);
            Ligar(_pular, false);
            MostrarAHora();
            _tocador = new TocadorDeVideo(Jogo.gameObject, 1280, 720, Volume.Videos);
            _tocador.Terminou += AoTerminarOVideo;
            _tocador.Preparar(LerVideo(pasta + "/video-" + _versao), Resources.Load<AudioClip>(pasta + "/som-" + _versao)); // carrega durante a badalada
        }

        // "18h00"; ou, se o computador travou com a peça lá, o aviso e a que horas parou.
        private void MostrarAHora()
        {
            var sexta = _partida?.Sexta; // o álbum só revê o vídeo, sem sexta
            var travou = sexta != null && sexta.TravouEnviando;
            _titulo.text = _hora.text = Textos.De(travou ? "fim.travou.titulo" : "fim.titulo");
            // A frase é mais larga que a hora e divide a tela com a explicação.
            _hora.style.fontSize = travou ? 130f : new StyleLength(StyleKeyword.Null);
            _hora.style.paddingBottom = travou ? 220f : new StyleLength(StyleKeyword.Null);
            Ligar(_travou, travou);
            if (!travou) return;
            var minuto = Mathf.FloorToInt(sexta.Relogio * 60f + 0.001f);
            _travou.text = Textos.De("fim.travou.texto", $"{minuto / 60}h{minuto % 60:00}");
        }

        private void AoTerminarOVideo(bool tocou)
        {
            if (Agora != Parte.Video) return;
            if (tocou && _save.VerVideo(_final, _modo)) _gravacao = _save.Gravar();
            Encerrar();
        }

        /// <summary>Um clique ou uma tecla. Na primeira vez, o vídeo vai até o fim.</summary>
        private void Pular()
        {
            if (Agora == Parte.Video && _podePular && !_pausado && _tempo >= EsperaDePular) Encerrar();
        }

        private void Encerrar()
        {
            SoltarOVideo();
            if (_partida != null) MostrarResultado();
            else
            {
                Jogo.Pilha.Fechar(this);
                ConferirGravacao();
            }
        }

        private void ConferirGravacao()
        {
            if (_gravacao != null) Jogo.AvisarSeNaoGravar(_gravacao);
            _gravacao = null;
        }

        // O vídeo é o que mais pesa na memória: sai assim que deixa de aparecer.
        private void SoltarOVideo()
        {
            if (_tocador == null) return;
            _video.style.backgroundImage = StyleKeyword.None;
            _tocador.Parar();
            _tocador.Dispose();
            _tocador = null;
            Resources.UnloadUnusedAssets();
        }

        // ---------------------------------------------------------------- o resultado

        private void MostrarResultado()
        {
            var sexta = _partida.Sexta;
            Agora = Parte.Resultado;
            _tempo = 0f;
            _minuto = -1;
            _tocouConquista = _ganhas.Count == 0;
            Ligar(_janela, !Derrotada);
            Ligar(_derrota, Derrotada);
            Ligar(_passando, false);
            Ligar(_resultado, true);
            Listar(Derrotada ? _conquistasDaDerrota : _conquistas);
            var pista = sexta.PistaDe == null ? "" : sexta.Dados.Finais.TextosDe(sexta.PistaDe.Id).De("pista");
            if (Derrotada)
            {
                Ligar(_pistaDaDerrota, sexta.PistaDe != null); // a primeira derrota do save dá; as outras mostram a que a sexta já deu
                _pistaDaDerrotaTexto.text = pista;
                return;
            }

            var final = sexta.Desfecho == Desfecho.Final;
            // Sem pista nem conquista, não há o que ler: o "Ok." fica sozinho no meio.
            Ligar(_textos, final || sexta.PistaDe != null || _ganhas.Count > 0);
            Ligar(_numero, final);
            Ligar(_nome, final);
            Ligar(_molduraNova, final);
            Ligar(_moldura, final);
            Ligar(_chefe, !final);
            Ligar(_pista, !final && sexta.PistaDe != null);
            Ligar(_album, Jogo.AbrirAlbum != null);
            _titulo.text = Textos.De("fim.titulo");
            if (final)
            {
                _numero.text = Textos.De("fim.numero", _final);
                _nome.text = sexta.Dados.Finais.TextosDe(_final).De("nome");
                _molduraNova.text = Textos.De("fim.moldura", _save.Molduras, _save.MoldurasTotal);
                _moldura.EnableInClassList("fim-moldura--com-rh", _modo == Modo.ComRh);
                _moldura.EnableInClassList("fim-moldura--extra", Finais.EhExtra(_final));
                _imagem.style.backgroundImage = Resources.Load<Texture2D>(_pasta + "/moldura-" + _versao);
                Jogo.Som.Tocar("moldura_nova");
            }
            else
            {
                _pistaTexto.text = pista;
                _figura.style.backgroundImage = Resources.Load<Texture2D>(_reprise ? "Fim/geraldao-boceja" : "Fim/geraldao");
                Ligar(_carimbo, _reprise);
                Ligar(_ok, !_reprise);
            }
            Animar();
        }

        private void Listar(ScrollView onde)
        {
            onde.Clear();
            onde.scrollOffset = Vector2.zero;
            foreach (var id in _ganhas)
            {
                var linha = new Label(Textos.De("fim.conquista", Textos.De($"conquista.{id}.nome")));
                linha.AddToClassList("fim-conquista");
                onde.Add(linha);
            }
            Ligar(onde, _ganhas.Count > 0);
        }

        private void Animar()
        {
            var p = Animacao.SaidaSuave(Animacao.Salto(Animacao.Parte(_tempo, 0f, EntradaDaMoldura)));
            // Sai do tamanho e do lugar do vídeo e encolhe até a moldura.
            _moldura.Escalar(1.6f - 0.6f * p, 1.6f - 0.6f * p);
            _moldura.Mover(-300f * (1f - p), 0f);
            if (!_reprise) return;
            var batida = Animacao.Salto(Animacao.Parte(_tempo, 0f, BatidaDoCarimbo));
            _carimbo.Escalar(2f - batida, 2f - batida);
            if (_tempo >= Bocejo && _ok.style.display == DisplayStyle.None)
            {
                _figura.style.backgroundImage = Resources.Load<Texture2D>("Fim/geraldao");
                Ligar(_ok, true);
            }
            // O relógio da janela volta para as 9h, de dez em dez minutos.
            var minuto = Mathf.RoundToInt(Mathf.Lerp(18 * 6, 9 * 6, Animacao.VaiEVem(Animacao.Salto(Animacao.Parte(_tempo, 0.4f, Rebobina))))) * 10;
            if (minuto == _minuto) return;
            _minuto = minuto;
            _titulo.text = $"{minuto / 60}h{minuto % 60:00}";
        }

        // ---------------------------------------------------------------- a pilha

        public override void Atualizar(float passo)
        {
            if (_pausado || Agora == Parte.Nenhuma) return;
            _tempo += passo;
            switch (Agora)
            {
                case Parte.Hora when _tempo >= TempoDaHora:
                    Agora = Parte.Video;
                    _tempo = 0f;
                    _video.style.backgroundImage = Background.FromRenderTexture((RenderTexture)_tocador.Textura);
                    Ligar(_hora, false);
                    Ligar(_travou, false);
                    _titulo.text = Textos.De("fim.titulo"); // o e-mail chegou às 18h
                    Ligar(_pular, _podePular);
                    _tocador.Tocar();
                    break;
                case Parte.Video:
                    _tocador.Atualizar(passo);
                    break;
                case Parte.Resultado:
                    if (!Derrotada) Animar();
                    if (Prontos) ConferirGravacao(); // antes disso, uma tecla do e-mail responderia à pergunta
                    if (!_tocouConquista && _tempo >= SomDaConquista)
                    {
                        _tocouConquista = true;
                        Jogo.Som.Conquista(_save, _ganhas);
                    }
                    break;
            }
        }

        public override void AoTeclar() => Pular();

        public override void AoCancelar()
        {
            if (Agora == Parte.Hora || Agora == Parte.Video) Jogo.Pausa.Abrir(this);
            else IrAoMenu();
        }

        public override void AoPerderFoco()
        {
            if (Agora == Parte.Hora || Agora == Parte.Video) Jogo.Pausa.Abrir(this);
        }

        public override void AoFechar()
        {
            SoltarOVideo();
            Agora = Parte.Nenhuma;
            _partida = null;
            _imagem.style.backgroundImage = _figura.style.backgroundImage = StyleKeyword.None;
        }

        public bool PodeRecomecar => false;

        public void Pausar()
        {
            _pausado = true;
            _tocador?.Pausar();
        }

        public void Continuar()
        {
            _pausado = false;
            _tocador?.Continuar();
        }

        public void Largar() => SoltarOVideo();

        /// <summary>O jogo parou ou voltou a andar: o vídeo vai junto. A pausa aberta continua valendo.</summary>
        public void Congelar(bool parar) => _tocador?.Congelar(parar);

        private void OutraSexta()
        {
            if (Prontos) Jogo.OutraSexta();
        }

        private void IrAoMenu()
        {
            if (Prontos) Jogo.Pilha.VoltarPara(Jogo.Menu);
        }

        private static void Ligar(VisualElement parte, bool ligada) => parte.style.display = ligada ? DisplayStyle.Flex : DisplayStyle.None;
    }
}
