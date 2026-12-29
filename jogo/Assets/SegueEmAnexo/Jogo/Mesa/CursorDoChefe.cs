using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>O cursor do Seu Geraldão: entra pelo canto, agarra a peça e puxa. A barra mostra quanto falta para ele levar. O que volta sempre leva para a lixeira, e diz o que o espanta.</summary>
    internal sealed class CursorDoChefe
    {
        private const float Chegada = 1.2f;
        private static readonly Vector2 Porta = new Vector2(1960f, 20f);

        private readonly VisualElement _raiz, _puxao, _cheio;
        private readonly float _limite;
        private bool _aparece = true;
        private float _relogio, _cheioAntes = -1f, _recuo;

        public CursorDoChefe(PecasDaMesa pecas, VisualElement pai, DadosDoCaos dados, float larguraDaTela)
        {
            _raiz = Montagem.Novo("ponto", pai, true);
            _raiz.name = dados.Id;
            var espanta = dados.Volta > 0f;
            _limite = larguraDaTela - (espanta ? 400f : 200f);
            _puxao = Montagem.Novo("ponto", _raiz, true);
            if (espanta)
            {
                var lugar = Montagem.Novo("lixeira-lugar", _puxao);
                pecas.Imagem("lixeira", Montagem.Novo("ponto lixeira-ponto", lugar));
                Montagem.Selo(pecas, lugar, dados);
            }
            _cheio = Montagem.Novo("puxao-cheio", Montagem.Novo("puxao-dentro", Montagem.Novo("puxao", _puxao)), true);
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
            // Perto da borda, o que fica à direita do cursor passa para dentro da tela.
            var recuo = Mathf.Min(0f, _limite - onde.x);
            if (recuo != _recuo) _puxao.Mover(_recuo = recuo, 0f);
            if (Mathf.Abs(caos.Andamento - _cheioAntes) < 0.004f) return;
            _cheioAntes = caos.Andamento;
            _cheio.style.translate = new Translate(Length.Percent((_cheioAntes - 1f) * 100f), 0f);
        }
    }
}
