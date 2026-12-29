using UnityEngine.InputSystem;

namespace SegueEmAnexo
{
    /// <summary>
    /// Só responde se alguma tecla foi apertada neste quadro. "anyKey" é um controle único do teclado: o caractere não passa por aqui,
    /// e por isso não há o que guardar. Esc fica de fora, porque é a pausa, e F8, porque é o painel de anotações dos builds de teste.
    /// </summary>
    internal static class TeclaQualquer
    {
        public static bool Apertou()
        {
            var teclado = Keyboard.current;
            return teclado != null && teclado.anyKey.wasPressedThisFrame && !teclado.escapeKey.isPressed
                   && !teclado.f8Key.isPressed && !teclado.f8Key.wasPressedThisFrame;
        }
    }
}
