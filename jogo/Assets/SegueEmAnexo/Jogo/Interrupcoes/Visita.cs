using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>O Zé sai do ícone dele na doca, dá um palpite num balão e desce. Clicado, leva um susto e mergulha.</summary>
    internal sealed class Visita : Desenho
    {
        private const float K = 0.48f;                  // das peças grandes para estas; ver Ferramentas/arte_das_interrupcoes.py
        private const float EsquerdaDaCaixa = 984f, AltoDaCaixa = 690f, Largura = 280f, Doca = 903f;
        private const float Meio = 136f, Escondido = 500f, DePe = 284f, Gesto = 0.75f;

        private readonly VisualElement _caixa, _ze, _cabeca, _olhos, _fechados, _bracoE, _bracoD, _naDoca, _balao;
        private readonly VisualElement[] _bocas;
        private readonly Label _palpite;
        private readonly Baralho _falas;
        private float _altura, _alturaNoClique;
        private int _boca;

        public Visita(DesenhoDaInterrupcao dados, Palco palco)
        {
            var quem = dados.Pecas[0];
            _falas = new Baralho(dados.Falas, palco.Sorteio);
            _naDoca = palco.Raiz.Q("doca-" + quem + "_normal");
            _caixa = Montagem.Novo("interrupcao-caixa", palco.Frente);
            _caixa.name = "visita";
            _caixa.style.left = EsquerdaDaCaixa;
            _caixa.style.top = AltoDaCaixa;
            _caixa.style.width = Largura;
            _caixa.style.height = Doca - AltoDaCaixa;
            _ze = PecasDasInterrupcoes.No(_caixa);
            _bracoE = Preso("_braco_seis", -62f, -240f);
            _bracoD = Preso("_braco", 62f, -240f);
            palco.Pecas.Imagem(quem + "_tronco", _ze);
            _cabeca = Preso("_cabeca", 0f, -285f);
            var rosto = _cabeca[0];
            _olhos = palco.Pecas.Imagem(quem + "_olhos", rosto);
            _fechados = palco.Pecas.Imagem(quem + "_olhos_fechados", rosto);
            _bocas = new[] { palco.Pecas.Imagem(quem + "_boca_0", rosto), palco.Pecas.Imagem(quem + "_boca_2", rosto), palco.Pecas.Imagem(quem + "_boca_3", rosto) };
            // O balão é uma caixa em volta do texto: um Label com filho deixa de medir a própria letra, e as palavras saem empilhadas.
            _balao = Montagem.Novo("interrupcao-fala", palco.Frente, true);
            _balao.name = "balao-do-palpite";
            _palpite = Montagem.Escrito("balao interrupcao-balao", _balao, "", true);
            _palpite.name = "palpite";
            palco.Pecas.Imagem("balao_ponta", Montagem.Novo("interrupcao-ponta", _balao));

            // A peça tem o pivô entre os pés; aqui ela passa a girar no ombro ou no pescoço.
            VisualElement Preso(string nome, float x, float y)
            {
                var no = PecasDasInterrupcoes.No(PecasDasInterrupcoes.No(_ze, x * K, y * K));
                palco.Pecas.Imagem(quem + nome, PecasDasInterrupcoes.No(no, -x * K, -y * K));
                return no;
            }
        }

        public override Rect Alvo
        {
            get
            {
                var ze = Rect.MinMaxRect(EsquerdaDaCaixa + 20f, Mathf.Max(AltoDaCaixa, AltoDaCaixa + _altura - 275f), EsquerdaDaCaixa + Largura - 20f, Doca);
                if (_balao.resolvedStyle.scale.value.x < 0.5f) return ze;
                var balao = _balao.layout;
                return Rect.MinMaxRect(balao.xMin, Mathf.Min(balao.yMin, ze.yMin), ze.xMax, ze.yMax);
            }
        }

        public override void Comecar(Sexta sexta, Interrupcao qual)
        {
            _palpite.text = _falas.Tirar();
            _caixa.Aparecer(true);
            _balao.Aparecer(false);
            _naDoca.Aparecer(false);
            Olhar(true);
            Falar(0);
        }

        public override void Desenhar(float t, float dt)
        {
            var calma = Opcoes.MenosMovimento;
            var sai = Dura - 0.4f;
            Subir(Mathf.LerpUnclamped(Escondido, DePe, Presenca(t, 0.1f, 0.5f, sai)));
            var balao = Presenca(t, 0.7f, 0.3f, sai - 0.35f) * (Sob ? 1.03f : 1f);
            _balao.Escalar(balao, balao);
            var falando = t > 0.75f && t < 2.6f;
            Falar(falando && !calma ? (int)(t * 8f) % 3 == 0 ? 0 : 1 : falando ? 1 : 0);
            Olhar(t % 2.3f < 2.15f);
            var aceno = calma ? 0f : (falando ? 13f : 4f) * Mathf.Sin(t * (falando ? 11f : 3f));
            _bracoE.Girar(aceno);
            _bracoD.Girar(-aceno * 0.7f);
            _cabeca.Girar(calma ? 0f : 3.5f * Mathf.Sin(t * 3.1f));
            _ze.Escalar(Realce, Realce);
            if (t > Dura - 0.15f) _naDoca.Escalar(1f, Animacao.Salto(Animacao.Parte(t, Dura - 0.15f, 0.15f)));
        }

        public override float Clicar()
        {
            _alturaNoClique = _altura;
            Olhar(true);
            Falar(2);
            return Gesto;
        }

        public override void Despedir(float t)
        {
            var calma = Opcoes.MenosMovimento;
            var balao = calma ? 0f : t < 0.07f ? 1f + 2.4f * t : Mathf.Max(0f, 1.17f * (1f - (t - 0.07f) / 0.09f));
            _balao.Escalar(balao, balao);
            // Pula de susto, com os braços para cima, e some de uma vez.
            var pulo = calma ? 0f : 24f * Mathf.Sin(Mathf.PI * 0.5f * Animacao.Parte(t, 0f, 0.16f));
            var mergulha = calma ? 1f : Animacao.EntradaSuave(Animacao.Parte(t, 0.26f, 0.2f));
            Subir(Mathf.Lerp(_alturaNoClique - pulo, Escondido, mergulha));
            _bracoE.Girar(calma ? 0f : 26f);
            _bracoD.Girar(calma ? 0f : -26f);
            _cabeca.Girar(0f);
            _ze.Escalar(1f - 0.06f * Animacao.Parte(t, 0f, 0.16f), 1f + 0.08f * Animacao.Parte(t, 0f, 0.16f));
            // O ícone volta para a doca com um soquinho.
            var volta = Animacao.Salto(Animacao.Parte(t, 0.46f, 0.25f));
            if (volta <= 0f) return;
            var soco = 0.2f * Mathf.Sin(Mathf.PI * volta);
            _naDoca.Escalar(1f + soco, 1f - soco);
        }

        private void Subir(float altura) => _ze.Mover(Meio, _altura = altura);

        private void Olhar(bool abertos)
        {
            _olhos.Aparecer(abertos);
            _fechados.Aparecer(!abertos);
        }

        private void Falar(int boca)
        {
            _boca = boca;
            for (var i = 0; i < _bocas.Length; i++) _bocas[i].Aparecer(i == _boca);
        }

        public override void Sumir()
        {
            _caixa.Aparecer(false);
            _balao.Aparecer(false);
            _naDoca.Aparecer(true);
        }
    }
}
