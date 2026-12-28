using UnityEngine;

namespace SegueEmAnexo
{
    internal enum Seta { Comum, MaoAberta, MaoFechada }

    /// <summary>A seta do sistema com os nossos desenhos: mão aberta em cima do que se pega, fechada com algo na mão.</summary>
    internal sealed class SetaDoMouse
    {
        private static readonly Vector2 PontaDaSeta = new Vector2(6f, 6f), MeioDaMao = new Vector2(32f, 32f);

        private readonly Texture2D[] _imagens = { Resources.Load<Texture2D>("Interface/cursor"), Resources.Load<Texture2D>("Interface/cursor_mao_aberta"), Resources.Load<Texture2D>("Interface/cursor_mao_fechada") };
        private Seta _agora;

        public void Usar(Seta qual)
        {
            if (qual == _agora) return;
            _agora = qual;
            UnityEngine.Cursor.SetCursor(_imagens[(int)qual], qual == Seta.Comum ? PontaDaSeta : MeioDaMao, CursorMode.Auto);
        }
    }
}
