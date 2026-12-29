using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>
    /// A Mimosa atravessa a tela por baixo das janelas, da direita para a esquerda. No vão do meio ela para, olha para você, muge e segue.
    /// Enquanto passa, a regra a tira da câmera.
    /// </summary>
    internal sealed class Passa : Desenho
    {
        private const float K = 0.33f, Chao = 922f, Vao = 955f, Chega = 3.4f, Parte = 4.8f, PorPasso = 104f;
        private static readonly Vector2 Pes = new Vector2(560f, 740f);
        // Na ordem em que uma vaca anda: cada perna um quarto de passo depois.
        private static readonly (float x, bool frente, float fase)[] Pernas = { (456f, false, 0.25f), (756f, false, 0f), (376f, true, 0.75f), (828f, true, 0.5f) };

        private readonly VisualElement _raiz, _corpo, _cabeca, _rabo, _samambaia, _olhos, _fechados, _pupilas, _boca, _muuu;
        private readonly VisualElement[] _pernas = new VisualElement[4];

        public Passa(Palco palco)
        {
            _raiz = PecasDasInterrupcoes.No(palco.Atras);
            _raiz.name = "mimosa-passando";
            _corpo = PecasDasInterrupcoes.No(_raiz);
            _rabo = Por("mimosa_rabo", 862f, 300f, _corpo, Pes);
            for (var i = 0; i < 2; i++) _pernas[i] = Por("mimosa_perna_de_tras", Pernas[i].x, 560f, _corpo, Pes);
            Por("mimosa_corpo", 560f, 590f, _corpo, Pes);
            for (var i = 2; i < 4; i++) _pernas[i] = Por("mimosa_perna", Pernas[i].x, 556f, _corpo, Pes);
            var pescoco = new Vector2(320f, 340f);
            _cabeca = Por("mimosa_cabeca", pescoco.x, pescoco.y, _corpo, Pes);
            _olhos = Por("mimosa_olhos", 254f, 236f, _cabeca, pescoco);
            _pupilas = Por("mimosa_pupilas", 254f, 248f, _cabeca, pescoco);
            _fechados = Por("mimosa_olhos_fechados", 254f, 236f, _cabeca, pescoco);
            _boca = Por("mimosa_boca", 250f, 418f, _cabeca, pescoco);
            _muuu = Por("mimosa_boca_muuu", 250f, 418f, _cabeca, pescoco);
            _samambaia = Por("mimosa_samambaia", 196f, 420f, _cabeca, pescoco);

            // As coordenadas são as do original, arte/personagens/mimosa.svg.
            VisualElement Por(string peca, float x, float y, VisualElement pai, Vector2 doPai)
            {
                var no = PecasDasInterrupcoes.No(PecasDasInterrupcoes.No(pai, (x - doPai.x) * K, (y - doPai.y) * K));
                palco.Pecas.Imagem(peca, no);
                return no;
            }
        }

        public override void Comecar(Sexta sexta, Interrupcao qual)
        {
            _raiz.Aparecer(true);
            _samambaia.Aparecer(true);
        }

        public override void Desenhar(float t, float dt)
        {
            var calma = Opcoes.MenosMovimento;
            // Com "Menos movimento", ela só está lá, no vão.
            var x = calma ? Vao : t < Parte ? Mathf.Lerp(2120f, Vao, Freia(t / Chega)) : Mathf.Lerp(Vao, -230f, Arranca((t - Parte) / (Dura - Parte)));
            var andando = !calma && (t < Chega - 0.12f || t > Parte + 0.1f);
            var passo = (2120f - x) / PorPasso * Mathf.PI;
            for (var i = 0; i < 4; i++) _pernas[i].Girar(andando ? 21f * Mathf.Sin(passo + Pernas[i].fase * 2f * Mathf.PI) : 0f);
            // Antes de seguir, ela pega impulso para trás.
            var impulso = calma ? 0f : Mathf.Sin(Mathf.PI * Animacao.Parte(t, Parte - 0.3f, 0.4f));
            _raiz.Mover(x + 9f * impulso, Chao);
            _corpo.Mover(0f, andando ? -5f * Mathf.Abs(Mathf.Sin(passo)) : 0f);
            _corpo.Girar(andando ? 1.1f * Mathf.Sin(passo * 2f) : 2f * impulso);
            var muge = t > 3.8f && t < 4.55f;
            _boca.Aparecer(!muge);
            _muuu.Aparecer(muge);
            _cabeca.Girar(calma ? 0f : muge ? 9f * Mathf.Sin(Mathf.PI * (t - 3.8f) / 0.75f) : andando ? 3.5f * Mathf.Sin(passo * 2f + 0.8f) : 0f);
            _samambaia.Girar(calma ? 0f : 8f * Mathf.Sin(t * 5f));
            _rabo.Girar(calma ? 0f : 9f * Mathf.Sin(t * 3.4f));
            var pisca = t > 3.55f && t < 3.68f || t % 2.7f > 2.58f;
            _olhos.Aparecer(!pisca);
            _pupilas.Escalar(pisca ? 0f : 1f, pisca ? 0f : 1f);
            _fechados.Aparecer(pisca);
        }

        // Velocidade constante, menos no fim e no começo de cada trecho.
        private static float Freia(float p) => p >= 1f ? 1f : p < 0.85f ? p * 1.0811f : 1f - 0.0811f * Mathf.Pow((1f - p) / 0.15f, 2f);
        private static float Arranca(float p) => 1f - Freia(1f - Mathf.Clamp01(p));

        public override void Sumir() => _raiz.Aparecer(false);
    }
}
