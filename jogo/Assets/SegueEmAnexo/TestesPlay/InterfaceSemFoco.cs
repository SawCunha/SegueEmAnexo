using System;
using System.Reflection;
using NUnit.Framework;
using UnityEngine.UIElements;

namespace SegueEmAnexo.Testes
{
    /// <summary>
    /// No editor sem janela, Application.isFocused é sempre falso, e o UI Toolkit joga fora teclado e mouse. O caso "aparelho remoto ligado"
    /// é a única exceção que ele abre; é um campo interno da Unity (visto na 6000.7.1f1), e por isso só os testes o usam.
    /// </summary>
    internal sealed class InterfaceSemFoco : IDisposable
    {
        private readonly FieldInfo _campo;
        private readonly object _antes;

        public InterfaceSemFoco()
        {
            _campo = typeof(VisualElement).Assembly.GetType("UnityEngine.UIElements.DefaultEventSystem")?.GetField("IsEditorRemoteConnected", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            Assert.IsNotNull(_campo, "A Unity mudou por dentro: ache outro jeito de a interface aceitar comandos sem foco.");
            _antes = _campo.GetValue(null);
            _campo.SetValue(null, (Func<bool>)(() => true));
        }

        public void Dispose() => _campo.SetValue(null, _antes);
    }
}
