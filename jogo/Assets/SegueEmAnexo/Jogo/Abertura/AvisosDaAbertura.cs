using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>
    /// Os quatro quadros antes do logo: um personagem de um lado e a placa do outro. Ficam na interface, e não no vídeo, para o texto ser
    /// corrigido sem animar de novo. Os tempos vêm de arte/abertura/monta_avisos.py, em quadros de 1/60 s.
    /// </summary>
    [NoAutoStaticsCleanup] // só tabelas, que nunca mudam
    internal sealed class AvisosDaAbertura
    {
        private const float Quadro = 1f / 60f;
        private const float Saida = 16f, EntradaDaPlaca = 14f, ComecoDaFala = 26f, TrocaDeBoca = 5f;
        private const int Fumacas = 4;

        private static readonly int[] Fala = { 1, 2, 0, 2, 1, 3, 0, 1, 2, 1, 0, 3, 2, 1, 2, 0, 1, 3, 1 };
        private static readonly float[] LugarDaFumaca = { -34f, 22f, -8f, 40f };

        private static readonly (string quem, bool naEsquerda, float segundos, float x, float pe)[] Quadros =
        {
            ("cidinha", true, 5f, 360f, 1012f),
            ("ze", false, 6f, 1505f, 990f),
            ("minino", true, 5f, 370f, 1010f),
            ("geraldao", false, 4f, 1500f, 1012f)
        };

        // Peças que sobem e descem com a cabeça quando a pessoa fala.
        private static readonly HashSet<string> DaCabeca = new HashSet<string> { "atras", "cabeca", "olhos", "olhos_fechados", "oculos", "boca_0", "boca_1", "boca_2", "boca_3", "bigode", "sobrancelhas", "torrado", "microfone" };

        private static readonly Chaves CorpoY = new Chaves((0, 1150, Curva.Saida), (13, -46, Curva.VaiEVem), (20, 10, Curva.VaiEVem), (27, 0, Curva.Parada));
        private static readonly Chaves CorpoX = new Chaves((0, .94f, Curva.Saida), (13, .95f, Curva.VaiEVem), (20, 1.06f, Curva.VaiEVem), (27, .985f, Curva.VaiEVem), (33, 1, Curva.Parada));
        private static readonly Chaves CorpoAlto = new Chaves((0, 1.08f, Curva.Saida), (13, 1.08f, Curva.VaiEVem), (20, .93f, Curva.VaiEVem), (27, 1.02f, Curva.VaiEVem), (33, 1, Curva.Parada));
        private static readonly Chaves PlacaY = new Chaves((-10, -920, Curva.Entrada), (0, 20, Curva.Saida), (8, -22, Curva.VaiEVem), (16, 6, Curva.VaiEVem), (24, 0, Curva.Parada));
        private static readonly Chaves PlacaGiro = new Chaves((-10, 3, Curva.Entrada), (0, -1.6f, Curva.Saida), (8, .9f, Curva.VaiEVem), (16, -.4f, Curva.VaiEVem), (24, 0, Curva.Parada));
        private static readonly Chaves PlacaX = new Chaves((-10, 1, Curva.Entrada), (0, 1.03f, Curva.Saida), (8, .99f, Curva.VaiEVem), (16, 1.006f, Curva.VaiEVem), (24, 1, Curva.Parada));
        private static readonly Chaves PlacaAlto = new Chaves((-10, 1, Curva.Entrada), (0, .95f, Curva.Saida), (8, 1.02f, Curva.VaiEVem), (16, .992f, Curva.VaiEVem), (24, 1, Curva.Parada));

        private readonly VisualElement _raiz, _figura, _placa;
        private readonly Label _titulo, _texto;
        private readonly Action _aoMostrar;
        private readonly IReadOnlyDictionary<string, PecasDoAviso> _dados;
        private readonly Dictionary<string, VisualElement> _pecas = new Dictionary<string, VisualElement>();
        private readonly VisualElement[] _fumacas = new VisualElement[Fumacas];
        private readonly VisualElement[] _bocas = new VisualElement[4];
        private readonly List<ResourceRequest> _pedidos = new List<ResourceRequest>();

        private int _atual = -1;
        private float _t, _saida = -1f; // em quadros; _saida negativa: o quadro ainda está em cena
        private bool _tocou;

        /// <param name="aoMostrar">Quando a placa entra, para o som.</param>
        public AvisosDaAbertura(VisualElement raiz, Action aoMostrar)
        {
            _raiz = raiz;
            _aoMostrar = aoMostrar;
            _figura = raiz.Q("aviso-figura");
            _placa = raiz.Q("aviso-placa");
            _titulo = raiz.Q<Label>("aviso-titulo");
            _texto = raiz.Q<Label>("aviso-texto");
            _figura.usageHints = _placa.usageHints = UsageHints.DynamicTransform;
            _dados = PecasDoAviso.Ler(Textos.LerArquivo("Avisos/pecas"));
        }

        /// <summary>De 0 a 3, ou -1 antes de começar.</summary>
        public int Atual => _atual;
        public bool Terminou { get; private set; }

        /// <summary>Lê as imagens enquanto o vídeo de antes toca.</summary>
        public void Carregar()
        {
            _pedidos.Add(Resources.LoadAsync<Texture2D>("Avisos/fundo"));
            _pedidos.Add(Resources.LoadAsync<Texture2D>("Avisos/placa"));
            foreach (var par in _dados)
                foreach (var peca in par.Value.Pecas) _pedidos.Add(Resources.LoadAsync<Texture2D>($"Avisos/{par.Key}/{peca.Nome}"));
        }

        public void Comecar()
        {
            _raiz.style.display = DisplayStyle.Flex;
            _raiz.Q("aviso-fundo").style.backgroundImage = Resources.Load<Texture2D>("Avisos/fundo");
            _placa.style.backgroundImage = Resources.Load<Texture2D>("Avisos/placa");
            Mostrar(0);
        }

        public void Atualizar(float segundos)
        {
            if (Terminou || _atual < 0) return;
            _t += segundos / Quadro;
            var fim = Quadros[_atual].segundos / Quadro - Saida;
            if (_saida < 0f && _t >= fim) _saida = 0f;
            else if (_saida >= 0f) _saida += segundos / Quadro;
            if (_saida >= (Opcoes.MenosMovimento ? 0f : Saida))
            {
                if (_atual + 1 < Quadros.Length) Mostrar(_atual + 1);
                else Terminar();
                return;
            }
            if (!_tocou && _t >= EntradaDaPlaca)
            {
                _tocou = true;
                _aoMostrar();
            }
            Animar();
        }

        /// <summary>Tira o quadro atual de cena; o seguinte entra logo depois.</summary>
        public void Avancar()
        {
            if (!Terminou && _atual >= 0 && _saida < 0f) _saida = 0f;
        }

        /// <summary>Some e solta as imagens.</summary>
        public void Terminar()
        {
            Terminou = true;
            _raiz.style.display = DisplayStyle.None;
            _figura.Clear();
            _pecas.Clear();
            _pedidos.Clear();
            _placa.style.backgroundImage = StyleKeyword.None;
            _raiz.Q("aviso-fundo").style.backgroundImage = StyleKeyword.None;
        }

        private void Mostrar(int indice)
        {
            _atual = indice;
            _t = 0f;
            _saida = -1f;
            _tocou = false;
            var (quem, naEsquerda, _, x, pe) = Quadros[indice];
            _titulo.text = Textos.De($"aviso.{quem}.titulo");
            _texto.text = Textos.De($"aviso.{quem}.texto");
            _placa.style.left = (naEsquerda ? 1270f : 604f) - 530f;
            Montar(quem);
            _figura.style.left = x;
            _figura.style.top = pe;
            Animar();
        }

        private void Montar(string quem)
        {
            _figura.Clear();
            _pecas.Clear();
            Array.Clear(_fumacas, 0, Fumacas);
            foreach (var peca in _dados[quem].Pecas)
            {
                if (peca.Nome == "fumaca")
                    for (var i = 0; i < Fumacas; i++) _figura.Add(_fumacas[i] = CriarPeca(quem, peca));
                else _figura.Add(_pecas[peca.Nome] = CriarPeca(quem, peca));
            }
            for (var i = 0; i < _bocas.Length; i++) _bocas[i] = _pecas["boca_" + i];
        }

        private static VisualElement CriarPeca(string quem, PecaDoAviso peca)
        {
            var imagem = new VisualElement { name = peca.Nome, pickingMode = PickingMode.Ignore, usageHints = UsageHints.DynamicTransform };
            imagem.style.position = Position.Absolute;
            imagem.style.left = peca.X;
            imagem.style.top = peca.Y;
            imagem.style.width = peca.Largura;
            imagem.style.height = peca.Altura;
            imagem.style.backgroundImage = Resources.Load<Texture2D>($"Avisos/{quem}/{peca.Nome}");
            // Gira e cresce em volta do ponto entre os pés, como no original.
            imagem.style.transformOrigin = new TransformOrigin(-peca.X, -peca.Y);
            return imagem;
        }

        private void Animar()
        {
            var quem = Quadros[_atual].quem;
            var escala = _dados[quem].Escala;
            var parado = Opcoes.MenosMovimento;
            var t = parado ? 100000f : _t;
            var ze = quem == "ze";

            float y = CorpoY.Em(t), sx = CorpoX.Em(t), sy = CorpoAlto.Em(t);
            var fim = Quadros[_atual].segundos / Quadro - Saida;
            if (!parado && _t > 63f && _t < fim - 6f)
            {
                // Respira a cada 36 quadros; o Zé, que não aguenta de alegria, pula.
                var ciclo = (_t - 63f) % 72f / 36f;
                var alto = Animacao.Onda(ciclo < 1f ? ciclo : 2f - ciclo);
                sy = 1f + 0.012f * alto;
                if (ze) y = -26f * alto;
            }
            float placaY = PlacaY.Em(t - EntradaDaPlaca), placaGiro = PlacaGiro.Em(t - EntradaDaPlaca);
            if (_saida >= 0f)
            {
                var p = Animacao.EntradaSuave(Mathf.Clamp01(_saida / Saida));
                y = Mathf.Lerp(y, 1150f, p);
                sx = Mathf.Lerp(1.05f, 0.95f, p);
                sy = Mathf.Lerp(0.93f, 1.06f, p);
                placaY = Mathf.Lerp(placaY, -920f, p);
                placaGiro = -3f * p;
            }
            _figura.Mover(0f, y);
            _figura.Escalar(escala * sx, escala * sy);
            _placa.Mover(0f, placaY);
            _placa.Girar(placaGiro);
            _placa.Escalar(PlacaX.Em(t - EntradaDaPlaca), PlacaAlto.Em(t - EntradaDaPlaca));

            var fala = parado ? -1f : (_t - ComecoDaFala) / TrocaDeBoca;
            var falando = fala >= 0f && fala < Fala.Length;
            var boca = falando ? Fala[(int)fala] : 0;
            for (var i = 0; i < _bocas.Length; i++) _bocas[i].style.visibility = i == boca ? Visibility.Visible : Visibility.Hidden;
            var cabeca = falando ? -2.5f - 4.5f * Mathf.Cos(fala * Mathf.PI) : 0f;
            var piscando = !parado && _t >= 140f && (_t - 140f) % 118f < 7f;

            foreach (var par in _pecas)
            {
                if (DaCabeca.Contains(par.Key)) par.Value.Mover(0f, cabeca);
                switch (par.Key)
                {
                    case "olhos": par.Value.style.visibility = piscando ? Visibility.Hidden : Visibility.Visible; break;
                    case "olhos_fechados": par.Value.style.visibility = piscando ? Visibility.Visible : Visibility.Hidden; break;
                    // A sombra do Zé fica no chão enquanto ele pula.
                    case "corpo" when ze: par.Value.Mover(0f, _saida >= 0f ? 0f : -y / escala / Mathf.Max(0.01f, sy)); break;
                    case "braco" when !parado: par.Value.Mover(0f, Aceno(_t)); break;
                    case "braco_seis" when !parado: par.Value.Mover(0f, -Aceno(_t)); break;
                }
            }
            if (_fumacas[0] != null) AnimarFumaca(parado);
        }

        private static float Aceno(float t) => t < 30f ? 0f : -2f + 10f * Mathf.Cos((t - 30f) / 22f * Mathf.PI) * -1f;

        // Bolinhas que saem do cabelo a cada 20 quadros, sobem e somem.
        private void AnimarFumaca(bool parado)
        {
            for (var i = 0; i < Fumacas; i++)
            {
                var desde = _t - 22f - i * 20f;
                var volta = Mathf.Floor(desde / (Fumacas * 20f));
                var vida = desde - volta * Fumacas * 20f;
                var p = vida / 66f;
                var bolinha = _fumacas[i];
                var some = parado || desde < 0f || p >= 1f || _saida >= 0f;
                bolinha.style.visibility = some ? Visibility.Hidden : Visibility.Visible;
                if (some) continue;
                var lado = i % 2 == 0 ? -1f : 1f;
                bolinha.Mover(LugarDaFumaca[i] + 14f * lado * Mathf.Sin(p * Mathf.PI * 1.6f), -650f - 160f * Animacao.SaidaSuave(p));
                var tamanho = 0.25f + 0.6f * Animacao.SaidaSuave(p);
                bolinha.Escalar(tamanho, tamanho);
                bolinha.Girar(70f * p);
                bolinha.style.opacity = 0.9f * (1f - Mathf.InverseLerp(0.4f, 1f, p));
            }
        }
    }
}
