using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UIElements;
using MouseButton = UnityEngine.InputSystem.LowLevel.MouseButton;

namespace SegueEmAnexo
{
    /// <summary>
    /// Teclado e mouse que não existem, para o roteiro e os testes. Os eventos passam pelo Input System, como os de verdade,
    /// e valem com a janela sem foco.
    /// </summary>
    public sealed class EntradaDeMentira : IDisposable
    {
        private readonly InputSettings.BackgroundBehavior _semFoco = InputSystem.settings.backgroundBehavior;
        private readonly Keyboard _teclado;
        private readonly Mouse _mouse;
        private Vector2 _ponto;
#if UNITY_EDITOR
        private readonly InputSettings.EditorInputBehaviorInPlayMode _noEditor = InputSystem.settings.editorInputBehaviorInPlayMode;
#endif

        public EntradaDeMentira()
        {
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
#if UNITY_EDITOR
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
#endif
            _teclado = InputSystem.AddDevice<Keyboard>();
            _mouse = InputSystem.AddDevice<Mouse>();
        }

        public void Dispose()
        {
            InputSystem.RemoveDevice(_teclado);
            InputSystem.RemoveDevice(_mouse);
            InputSystem.settings.backgroundBehavior = _semFoco;
#if UNITY_EDITOR
            InputSystem.settings.editorInputBehaviorInPlayMode = _noEditor;
#endif
        }

        public IEnumerator Teclar(Key tecla)
        {
            InputSystem.QueueStateEvent(_teclado, new KeyboardState(tecla));
            yield return null;
            yield return null;
            InputSystem.QueueStateEvent(_teclado, new KeyboardState());
            yield return null;
            yield return null;
        }

        /// <summary>Leva o mouse até o meio do elemento.</summary>
        public IEnumerator Apontar(VisualElement alvo) => Mover(NaTela(alvo, alvo.worldBound.center));

        public IEnumerator Clicar(VisualElement alvo) => ClicarEm(alvo, alvo.worldBound.center);

        /// <param name="ponto">No painel do elemento.</param>
        public IEnumerator ClicarEm(VisualElement alvo, Vector2 ponto)
        {
            yield return Mover(NaTela(alvo, ponto));
            yield return Apertar(true);
            yield return Apertar(false);
        }

        /// <summary>Aperta, leva e solta. Os pontos são do painel do elemento.</summary>
        public IEnumerator Arrastar(VisualElement alvo, Vector2 de, Vector2 ate)
        {
            yield return Mover(NaTela(alvo, de));
            yield return Apertar(true);
            yield return Mover(NaTela(alvo, (de + ate) / 2f), true);
            yield return Mover(NaTela(alvo, ate), true);
            yield return Apertar(false);
        }

        /// <summary>Põe o mouse num ponto do painel do elemento, sem esperar. Quem chama solta um quadro por vez: é assim que se faz um gesto rápido.</summary>
        public void Por(VisualElement alvo, Vector2 ponto, bool apertado)
        {
            var antes = _ponto;
            _ponto = NaTela(alvo, ponto);
            InputSystem.QueueStateEvent(_mouse, new MouseState { position = _ponto, delta = _ponto - antes }.WithButton(MouseButton.Left, apertado));
        }

        /// <summary>As teclas que estão embaixo a partir de agora, sem esperar. Nenhuma: solta todas.</summary>
        public void Digitar(params Key[] teclas) => InputSystem.QueueStateEvent(_teclado, new KeyboardState(teclas));

        private IEnumerator Mover(Vector2 ponto, bool apertado = false)
        {
            var antes = _ponto;
            _ponto = ponto;
            InputSystem.QueueStateEvent(_mouse, new MouseState { position = ponto, delta = ponto - antes }.WithButton(MouseButton.Left, apertado));
            yield return null;
            yield return null;
        }

        private IEnumerator Apertar(bool apertado)
        {
            InputSystem.QueueStateEvent(_mouse, new MouseState { position = _ponto }.WithButton(MouseButton.Left, apertado));
            yield return null;
            yield return null;
        }

        // O painel conta de cima, em unidades de 1920x1080; o mouse, de baixo, em pixels.
        private static Vector2 NaTela(VisualElement alvo, Vector2 ponto)
        {
            var painel = alvo.panel.visualTree.worldBound;
            return new Vector2(ponto.x / painel.width * Screen.width, Screen.height - ponto.y / painel.height * Screen.height);
        }
    }
}
