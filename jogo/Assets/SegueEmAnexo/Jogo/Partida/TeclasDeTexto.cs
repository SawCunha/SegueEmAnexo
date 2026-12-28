using UnityEngine.InputSystem;

namespace SegueEmAnexo
{
    /// <summary>
    /// Quantas teclas que escrevem foram apertadas neste quadro: letras, números, sinais, espaço, Tab e Enter. Conta uma por uma, porque quem digita
    /// depressa aperta a segunda antes de soltar a primeira. Só o total sai daqui: qual tecla foi não vai para lugar nenhum.
    /// </summary>
    internal static class TeclasDeTexto
    {
        public static int Apertadas()
        {
            var teclado = Keyboard.current;
            if (teclado == null || !teclado.anyKey.isPressed) return 0;
            var quantas = 0;
            // No Input System, as que escrevem vêm juntas e primeiro: de Space a Digit0.
            for (var tecla = Key.Space; tecla <= Key.Digit0; tecla++)
                if (teclado[tecla].wasPressedThisFrame) quantas++;
            for (var tecla = Key.NumpadEnter; tecla <= Key.Numpad9; tecla++)
                if (teclado[tecla].wasPressedThisFrame) quantas++;
            for (var tecla = Key.OEM1; tecla <= Key.OEM5; tecla++)
                if (teclado[tecla].wasPressedThisFrame) quantas++;
            return quantas;
        }
    }
}
