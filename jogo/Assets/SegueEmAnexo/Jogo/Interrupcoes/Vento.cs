using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>Uma rajada leva papéis pela tela. Um deles bate no vidro, escorrega e cai. As janelas nem se mexem.</summary>
    internal sealed class Vento : Desenho
    {
        private const int Quantos = 11, Rajadas = 4;
        private const float Bate = 1.75f, SoltaDoVidro = 3.3f, XDoVidro = 1010f, YDoVidro = 775f;

        private struct Papel
        {
            public VisualElement No;
            public float Sai, Leva, Y, Balanco, Voltas, Vira;
        }

        private readonly Papel[] _papeis = new Papel[Quantos];
        private readonly VisualElement[] _rajadas = new VisualElement[Rajadas];
        private readonly VisualElement _raiz, _noVidro;
        private readonly SorteioDoEnfeite _sorteio;

        public Vento(DesenhoDaInterrupcao dados, Palco palco)
        {
            _sorteio = new SorteioDoEnfeite((uint)palco.Sorteio.Inteiro(1, int.MaxValue - 1));
            _raiz = PecasDasInterrupcoes.No(palco.Frente);
            _raiz.name = "vento";
            for (var i = 0; i < Rajadas; i++) _rajadas[i] = palco.Pecas.Imagem("vento", PecasDasInterrupcoes.No(_raiz));
            for (var i = 0; i < Quantos; i++)
            {
                _papeis[i].No = PecasDasInterrupcoes.No(_raiz);
                palco.Pecas.Imagem(dados.Pecas[i % dados.Pecas.Count], _papeis[i].No);
            }
            _noVidro = PecasDasInterrupcoes.No(_raiz);
            palco.Pecas.Imagem(dados.Pecas[0], _noVidro);
        }

        public override void Comecar(Sexta sexta, Interrupcao qual)
        {
            _raiz.Aparecer(true);
            for (var i = 0; i < Quantos; i++)
            {
                ref var p = ref _papeis[i];
                // Espalhados de alto a baixo; o meio do e-mail, onde se escreve, recebe menos.
                var faixa = (i * 7 % Quantos + _sorteio.Entre(0.1f, 0.9f)) / Quantos;
                p.Y = faixa < 0.35f ? 70f + 400f * faixa : 640f + 460f * (faixa - 0.35f);
                p.Leva = _sorteio.Entre(0.95f, 1.45f);
                p.Sai = 0.3f + (Dura - 0.5f - 1.45f) * i / (Quantos - 1f);
                p.Balanco = _sorteio.Entre(30f, 85f);
                p.Voltas = _sorteio.Entre(200f, 520f) * (i % 2 == 0 ? 1f : -1f);
                p.Vira = _sorteio.Entre(5f, 10f);
            }
        }

        public override void Desenhar(float t, float dt)
        {
            var calma = Opcoes.MenosMovimento;
            for (var i = 0; i < Rajadas; i++)
            {
                var k = Animacao.Parte(t, 0.05f + i * (Dura - 1.4f) / Rajadas, 0.8f);
                var no = _rajadas[i].parent;
                var some = calma || k <= 0f || k >= 1f ? 0f : Mathf.Min(1f, 5f * Mathf.Min(k, 1f - k));
                no.Mover(-150f + 2250f * k, 150f + (i * 3 % 4) * 215f);
                no.Escalar(some, 0.4f + 0.6f * some);
                if (some <= 0f) no.Aparecer(false);
            }
            for (var i = 0; i < Quantos; i++)
            {
                ref var p = ref _papeis[i];
                var k = Animacao.Parte(t, p.Sai, p.Leva);
                if (calma || k <= 0f || k >= 1f)
                {
                    p.No.Aparecer(false);
                    continue;
                }
                p.No.Mover(-80f + 2080f * (0.35f * k + 0.65f * k * k), p.Y + p.Balanco * Mathf.Sin(k * 7f + i));
                p.No.Girar(p.Voltas * k);
                var vira = Mathf.Cos(t * p.Vira + i); // vira de frente e de lado, como folha solta
                p.No.Escalar(Mathf.Sign(vira) * Mathf.Max(0.22f, Mathf.Abs(vira)), 1f);
            }
            NoVidro(t, calma);
        }

        // Este vem na direção de quem joga: cresce, bate, achata, escorrega devagar e o vento leva.
        private void NoVidro(float t, bool calma)
        {
            if (t < Bate - 0.45f && !calma || calma && (t < 0.3f || t > Dura - 0.3f))
            {
                _noVidro.Aparecer(false);
                return;
            }
            if (calma)
            {
                _noVidro.Mover(XDoVidro, YDoVidro);
                _noVidro.Girar(-9f);
                _noVidro.Escalar(1.5f, 1.5f);
                return;
            }
            var vem = Animacao.Parte(t, Bate - 0.45f, 0.45f);
            var amassa = Mathf.Sin(Mathf.PI * Animacao.Parte(t, Bate, 0.22f));
            var desce = Animacao.EntradaSuave(Animacao.Parte(t, Bate + 0.35f, SoltaDoVidro - Bate - 0.35f));
            var vai = Animacao.EntradaSuave(Animacao.Parte(t, SoltaDoVidro, Dura - 0.05f - SoltaDoVidro));
            var tamanho = Mathf.Lerp(0.25f, 1.5f, Animacao.EntradaSuave(vem)) - 0.3f * vai;
            _noVidro.Mover(Mathf.Lerp(420f, XDoVidro, vem) + 1100f * vai, Mathf.Lerp(420f, YDoVidro, vem) + 42f * desce - 260f * vai);
            _noVidro.Girar(vem < 1f ? -380f * (1f - vem) - 9f : -9f + 5f * Mathf.Sin(t * 3.6f) * desce + 300f * vai);
            _noVidro.Escalar(tamanho * (1f + 0.22f * amassa), tamanho * (1f - 0.2f * amassa));
        }

        public override void Sumir() => _raiz.Aparecer(false);
    }
}
