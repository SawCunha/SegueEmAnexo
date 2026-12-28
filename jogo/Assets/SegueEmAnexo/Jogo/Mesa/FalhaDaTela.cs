using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>O déjà vu: por um segundo, a tela falha como fita repetida. Faixas correm e a imagem escorrega; nada pisca.</summary>
    internal sealed class FalhaDaTela
    {
        private const int Faixas = 7;
        private const float Escorregao = 9f, TrocasPorSegundo = 9f;

        private readonly VisualElement _raiz, _treme;
        private readonly VisualElement[] _faixas = new VisualElement[Faixas];
        private readonly SorteioDoEnfeite _sorteio = new SorteioDoEnfeite(87);
        private float _forca, _troca;
        private bool _aparece;

        /// <param name="treme">O que escorrega. Não pode ser quem recebe o ponteiro.</param>
        public FalhaDaTela(VisualElement pai, VisualElement treme)
        {
            _treme = treme;
            _raiz = Montagem.Novo("falha", pai);
            for (var i = 0; i < Faixas; i++)
            {
                _faixas[i] = Montagem.Novo(i % 3 == 0 ? "falha-faixa falha-faixa--clara" : "falha-faixa", _raiz, true);
                _faixas[i].Mover(0f, 90f + i * 140f);
            }
            Montagem.Escrito("falha-rebobina", _raiz, Textos.De("mesa.reprise"));
            _raiz.Aparecer(false);
        }

        public void Desenhar(bool falhando, float dt)
        {
            // Com "Menos clarão", entra e sai devagar, e mais fraca.
            _forca = Mathf.MoveTowards(_forca, falhando ? 1f : 0f, dt / (Opcoes.MenosClarao ? 0.4f : 0.1f));
            var aparece = _forca > 0f;
            if (aparece != _aparece)
            {
                _raiz.Aparecer(_aparece = aparece);
                if (!aparece) _treme.Mover(0f, 0f);
            }
            if (!aparece) return;
            _raiz.style.opacity = _forca * (Opcoes.MenosClarao ? 0.6f : 1f);
            if (Opcoes.MenosMovimento || (_troca -= dt) > 0f) return;
            _troca = 1f / TrocasPorSegundo;
            _treme.Mover(_sorteio.Entre(-Escorregao, Escorregao), 0f);
            foreach (var faixa in _faixas)
            {
                faixa.Mover(_sorteio.Entre(-120f, 120f), _sorteio.Entre(0f, 1000f));
                faixa.Escalar(1f, _sorteio.Entre(0.3f, 1.6f));
            }
        }
    }
}
