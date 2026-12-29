using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>
    /// A câmera da ala na tela: a sala e os personagens, por peças. Recebe o estado de <see cref="Ala"/> e desenha; não decide nada.
    /// Quem a usa chama <see cref="Mostrar"/> uma vez por quadro e diz como estão "Menos movimento" e "Menos clarão".
    /// </summary>
    public sealed class CameraDaAla : VisualElement
    {
        private static readonly Color NoEscuro = new Color(0.05f, 0.04f, 0.09f);

        private readonly float _larguraDaCena;
        private readonly VisualElement _cena;
        private readonly Boneco[] _bonecos = new Boneco[Ala.Quantos];
        private readonly List<VisualElement> _escurecem = new List<VisualElement>();
        private readonly VisualElement[] _ceus, _ares;
        private readonly VisualElement _folhinha, _quadro, _tvApagada, _tvComJogo, _porta, _escuro, _luzDoFogo;
        private readonly VisualElement[] _chamasA, _chamasB;
        private readonly VisualElement[] _fumacas = new VisualElement[4];
        private readonly float[] _idadeDaFumaca = new float[4];
        private readonly float _xDaFumaca;
        private readonly int _plaquinha, _bolo, _cadeira;

        private float _relogio, _fogo, _sombra, _apagada, _escurecida, _abertura, _anguloDoQuadro = AnguloDoQuadro, _giroDoQuadro, _proximaFumaca;
        private int _balancos = -1, _ceu = -1, _ar = -1, _tv = -1;

        private const float AnguloDoQuadro = -7f;
        private const float VidaDaFumaca = 1.6f;
        // A arte mistura transparência em sRGB, e a Unity, em espaço linear: ali a luz pesa mais e a sombra, menos. Estas contas igualam a folha de poses.
        private const float LuzDoFogo = 0.55f;

        /// <summary>Tira pulo, tremor, corrida, balanço do quadro e chama mexendo. Caras, olhares e poses continuam.</summary>
        public bool MenosMovimento { get; set; }
        /// <summary>A luz do fogo entra em 1 s, e não em 0,3 s.</summary>
        public bool MenosClarao { get; set; }

        // Só para as interrupções leves, que são desenhadas por cima desta sala; ver Jogo/Interrupcoes/NaSala.cs.
        internal VisualElement Cena => _cena;
        internal bool PortaEspiada { get; set; }
        /// <summary>A luz falha: de 0 a 1, tudo escurece, menos os olhos.</summary>
        internal float Penumbra { get; set; }
        internal void Escurecer(VisualElement imagem) => _escurecem.Add(imagem);
        internal void BalancarOQuadro() => _giroDoQuadro += MenosMovimento ? 0f : 60f;

        /// <summary>Abre as peças de Resources/Ala. Crie na carga da partida, e não no meio dela.</summary>
        public CameraDaAla(DadosDaCamera dados, PecasDaAla pecas)
        {
            name = "camera-da-ala";
            pickingMode = PickingMode.Ignore;
            _larguraDaCena = pecas.Cena[0];
            style.width = pecas.Cena[0] / 2f;
            style.height = pecas.Cena[1] / 2f;
            style.overflow = Overflow.Hidden;
            _cena = ImagemDaAla.No("cena", false);
            _cena.usageHints = UsageHints.GroupTransform;
            _cena.Escalar(0.5f, 0.5f);
            Add(_cena);
            RegisterCallback<GeometryChangedEvent>(e =>
            {
                var escala = e.newRect.width / _larguraDaCena;
                _cena.Escalar(escala, escala);
            });

            VisualElement Da(string nome, bool move = false)
            {
                var no = ImagemDaAla.No(nome, move);
                var pos = pecas.Pecas[PecasDaAla.Sala][nome].Pos;
                no.Mover(pos[0], pos[1]);
                var imagem = ImagemDaAla.Peca(pecas, PecasDaAla.Sala, nome);
                no.Add(imagem);
                _escurecem.Add(imagem);
                _cena.Add(no);
                return no;
            }

            void Gente(Pessoa quem, params string[] ficam)
            {
                var boneco = _bonecos[(int)quem] = new Boneco(Ala.IdDe(quem), pecas, dados, quem, ficam);
                _escurecem.AddRange(boneco.QueEscurecem());
                _cena.Add(boneco.Raiz);
            }

            Da("parede");
            _ceus = new[] { Da("ceu_manha"), Da("ceu_tarde"), Da("ceu_noite") };
            Da("janela");
            _folhinha = Da("folhinha", true);
            Da("buraco");
            _quadro = Da("quadro", true);
            Da("tv");
            _tvApagada = Da("tv_apagada");
            _tvComJogo = Da("tv_jogo");
            Da("ar");
            _ares = new[] { null, Da("ar_el_nino"), Da("ar_la_nina") };
            Da("vao");
            _porta = Da("porta", true);
            Gente(Pessoa.Mimosa);
            Gente(Pessoa.Cidinha);
            Gente(Pessoa.SeuGeraldao);
            Gente(Pessoa.Toezim);
            Gente(Pessoa.Minino);
            Gente(Pessoa.Cadeira7);
            Da("sua_mesa");
            Da("sua_caneca");
            Gente(Pessoa.SeuTiao, "mesa", "plaquinha", "bolo");
            var tiao = _bonecos[(int)Pessoa.SeuTiao];
            _plaquinha = tiao.Achar("plaquinha");
            _bolo = tiao.Achar("bolo");
            _cadeira = tiao.Achar("cadeira");

            _xDaFumaca = pecas.Elenco[Ala.IdDe(Pessoa.Minino)].Posicao[0];
            for (var i = 0; i < _fumacas.Length; i++)
            {
                _fumacas[i] = ImagemDaAla.No("fumaca", true);
                _fumacas[i].Add(ImagemDaAla.Peca(pecas, PecasDaAla.Sala, "fumaca"));
                _fumacas[i].Aparecer(false);
                _idadeDaFumaca[i] = VidaDaFumaca;
                _cena.Add(_fumacas[i]);
            }
            _escuro = Da("escuro");
            _luzDoFogo = Da("luz_fogo");
            _escuro.usageHints = _luzDoFogo.usageHints = UsageHints.DynamicColor;
            _escuro.Aparecer(false);
            _luzDoFogo.Aparecer(false);
            _chamasA = Chamas(pecas, "chamas_a");
            _chamasB = Chamas(pecas, "chamas_b");
            foreach (var boneco in _bonecos) _cena.Add(boneco.Sinais);
        }

        /// <summary>Desenha o estado da ala neste quadro.</summary>
        /// <param name="dt">Segundos desde o quadro anterior.</param>
        public void Mostrar(Ala ala, float dt)
        {
            dt = Mathf.Clamp(dt, 0f, 0.05f);
            _relogio += dt;
            for (var i = 0; i < _bonecos.Length; i++) _bonecos[i].Passar(ala[(Pessoa)i], dt, MenosMovimento);
            MesaDoTiao(ala);
            Sala(ala, dt);
            Fogo(ala, dt);
            Fumaca(ala, dt);
            Apagar(ala, dt);
        }

        // ---------------------------------------------------------------- sala

        private void MesaDoTiao(Ala ala)
        {
            var tiao = _bonecos[(int)Pessoa.SeuTiao];
            var presente = ala[Pessoa.SeuTiao].Lugar == LugarDaPessoa.NaCamera;
            // As opções da plaquinha vão de 3 a 0. Em pé, com o bolo, ele a tira da mesa: isso é da pose.
            var emPe = presente && ala[Pessoa.SeuTiao].Pose == "emPe";
            if (!emPe)
            {
                tiao.Trocar(_plaquinha, 3 - ala.DiasDoTiao);
                tiao.Trocar(_bolo, ala.CadeiraVazia ? 0 : -1);
            }
            tiao.Deixar(_cadeira, ala.CadeiraVazia);
        }

        private void Sala(Ala ala, float dt)
        {
            Escolher(_ceus, ref _ceu, (int)ala.Ceu);
            Escolher(_ares, ref _ar, (int)ala.Ar);
            var tv = ala.TvLigada ? 1 : 0;
            if (tv != _tv)
            {
                _tv = tv;
                _tvApagada.Aparecer(tv == 0);
                _tvComJogo.Aparecer(tv == 1);
            }

            _folhinha.Girar(MenosMovimento ? 0f : 1.2f * Mathf.Sin(_relogio * 1.3f));
            if (_balancos >= 0 && ala.Balancos != _balancos && !MenosMovimento) _giroDoQuadro += 60f;
            _balancos = ala.Balancos;
            _giroDoQuadro += ((AnguloDoQuadro - _anguloDoQuadro) * 60f - _giroDoQuadro * 3f) * dt;
            _anguloDoQuadro += _giroDoQuadro * dt;
            _quadro.Girar(_anguloDoQuadro);

            _abertura = Mathf.MoveTowards(_abertura, ala.PortaAberta || PortaEspiada ? 1f : 0f, dt * 4f);
            _porta.Escalar(1f - 0.84f * Animacao.SaidaSuave(_abertura), 1f);

            var sombra = Mathf.MoveTowards(_sombra, ala.Escuro, dt * 0.5f);
            if (sombra == _sombra) return;
            _sombra = sombra;
            _escuro.Aparecer(sombra > 0f);
            _escuro.style.opacity = 1f - Mathf.Pow(1f - sombra, 2.2f);
        }

        private static void Escolher(VisualElement[] opcoes, ref int atual, int nova)
        {
            if (atual == nova) return;
            atual = nova;
            for (var i = 0; i < opcoes.Length; i++) opcoes[i]?.Aparecer(i == nova);
        }

        // ---------------------------------------------------------------- fogo

        // Cada lado da labareda é meia imagem, presa no canto de baixo: assim os dois se inclinam para o meio.
        private VisualElement[] Chamas(PecasDaAla pecas, string nome)
        {
            var peca = pecas.Pecas[PecasDaAla.Sala][nome];
            var textura = ImagemDaAla.Abrir(PecasDaAla.Sala, nome);
            var metade = peca.Tamanho[0] / 2f;
            var lados = new VisualElement[2];
            for (var i = 0; i < 2; i++)
            {
                var no = lados[i] = ImagemDaAla.No(nome, true);
                var imagem = new VisualElement { name = nome, pickingMode = PickingMode.Ignore };
                imagem.style.position = Position.Absolute;
                imagem.style.left = i == 0 ? 0f : -metade;
                imagem.style.top = -peca.Pivo[1];
                imagem.style.width = metade;
                imagem.style.height = peca.Tamanho[1];
                imagem.style.backgroundImage = Background.FromTexture2D(textura);
                imagem.style.backgroundSize = new BackgroundSize(peca.Tamanho[0], peca.Tamanho[1]);
                imagem.style.backgroundPositionX = new BackgroundPosition(i == 0 ? BackgroundPositionKeyword.Left : BackgroundPositionKeyword.Right);
                no.Mover(peca.Pos[0] + (i == 0 ? -peca.Pivo[0] : peca.Tamanho[0] - peca.Pivo[0]), peca.Pos[1]);
                no.Add(imagem);
                no.Aparecer(false);
                _cena.Add(no);
            }
            return lados;
        }

        private void Fogo(Ala ala, float dt)
        {
            var antes = _fogo;
            _fogo = Mathf.MoveTowards(_fogo, ala.PegandoFogo ? 1f : 0f, dt / (MenosClarao ? 1f : 0.3f));
            if (_fogo <= 0f && antes <= 0f) return;
            if (_fogo != antes)
            {
                _luzDoFogo.Aparecer(_fogo > 0f);
                _luzDoFogo.style.opacity = LuzDoFogo * _fogo;
            }
            var presas = ala.ChamasPresas || MenosMovimento;
            var segunda = !presas && (int)(_relogio * 7f) % 2 == 1;
            var altura = _fogo * (presas ? 1f : 1f + 0.05f * Mathf.Sin(_relogio * 9f));
            for (var i = 0; i < 2; i++)
            {
                _chamasA[i].Aparecer(_fogo > 0f && !segunda);
                _chamasB[i].Aparecer(_fogo > 0f && segunda);
                var chama = segunda ? _chamasB[i] : _chamasA[i];
                chama.Escalar(1f, altura);
                chama.Girar(ala.ChamasOuvindo ? (i == 0 ? 9f : -9f) : 0f);
            }
        }

        private void Fumaca(Ala ala, float dt)
        {
            _proximaFumaca -= dt;
            for (var i = 0; i < _fumacas.Length; i++)
            {
                var idade = _idadeDaFumaca[i];
                if (idade >= VidaDaFumaca)
                {
                    if (!ala.Fumaca || _proximaFumaca > 0f) continue;
                    _proximaFumaca = 0.5f;
                    idade = 0f;
                    _fumacas[i].Aparecer(true);
                }
                else idade += dt;
                _idadeDaFumaca[i] = idade;
                var k = Mathf.Clamp01(idade / VidaDaFumaca);
                _fumacas[i].Mover(_xDaFumaca + (MenosMovimento ? 0f : 14f * Mathf.Sin(k * 5f)), 200f - 90f * k);
                _fumacas[i].Girar(40f * k);
                _fumacas[i].Escalar(0.35f + 0.6f * k, 0.35f + 0.6f * k);
                _fumacas[i].style.opacity = 0.85f * (1f - k);
                if (k >= 1f) _fumacas[i].Aparecer(false);
            }
        }

        // Tela apagada: tudo escurece, menos os olhos.
        private void Apagar(Ala ala, float dt)
        {
            _apagada = Mathf.MoveTowards(_apagada, ala.Apagada ? 1f : 0f, dt * 4f);
            var escurecida = Mathf.Max(_apagada, Penumbra);
            if (escurecida == _escurecida) return;
            _escurecida = escurecida;
            var cor = Color.Lerp(Color.white, NoEscuro, escurecida);
            foreach (var imagem in _escurecem) imagem.style.unityBackgroundImageTintColor = cor;
        }
    }
}
