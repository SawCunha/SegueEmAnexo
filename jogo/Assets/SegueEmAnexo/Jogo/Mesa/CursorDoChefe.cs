using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>O cursor do Seu Geraldão: entra pelo canto, agarra a peça e puxa. A barra mostra quanto falta para ele levar.</summary>
    internal sealed class CursorDoChefe
    {
        private const float Chegada = 1.2f;
        private static readonly Vector2 Porta = new Vector2(1960f, 20f);

        private readonly VisualElement _raiz, _cheio;
        private bool _aparece = true;
        private float _relogio, _cheioAntes = -1f;

        public CursorDoChefe(PecasDaMesa pecas, VisualElement pai)
        {
            _raiz = Montagem.Novo("ponto", pai, true);
            _raiz.name = "cursor-do-chefe";
            _cheio = Montagem.Novo("puxao-cheio", Montagem.Novo("puxao-dentro", Montagem.Novo("puxao", _raiz)), true);
            pecas.Imagem("cursor_do_chefe", _raiz).Escalar(1.3f, 1.3f);
        }

        /// <param name="peca">O canto de cima, à direita, da peça que ele puxa.</param>
        public void Desenhar(Caos caos, Vector2 peca, float dt)
        {
            var aparece = caos != null && caos.Aberto;
            if (aparece != _aparece)
            {
                _raiz.Aparecer(_aparece = aparece);
                _relogio = 0f;
            }
            if (!aparece) return;
            _relogio += dt;
            var p = Animacao.Salto(Animacao.VaiEVem(Animacao.Parte(_relogio, 0f, Chegada)));
            // O puxão é só do desenho dele: a peça continua onde dá para pegá-la.
            var puxa = Opcoes.MenosMovimento || p < 1f ? 0f : 7f * Mathf.Abs(Mathf.Sin(_relogio * 3f));
            var onde = Vector2.Lerp(Porta, peca + new Vector2(-34f, 30f), p);
            _raiz.Mover(onde.x + puxa, onde.y - puxa);
            if (Mathf.Abs(caos.Andamento - _cheioAntes) < 0.004f) return;
            _cheioAntes = caos.Andamento;
            _cheio.style.translate = new Translate(Length.Percent((_cheioAntes - 1f) * 100f), 0f);
        }
    }
}
