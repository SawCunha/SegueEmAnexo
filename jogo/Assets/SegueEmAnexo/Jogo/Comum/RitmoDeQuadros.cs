using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace SegueEmAnexo
{
    /// <summary>
    /// Os quadros por segundo do jogo. Com o VSync, uma fração da taxa do monitor perto da meta (<see cref="RitmoDoMonitor"/>);
    /// sem ele, ou sem conseguir ler a taxa, um limite fixo.
    /// </summary>
    [AutoStaticsCleanup]
    public static partial class RitmoDeQuadros
    {
        public const int QuadrosPorSegundo = 60;

        /// <summary>O maior passo de uma animação, em segundos.</summary>
        public const float MaiorPasso = 0.05f;

        private static VigiaDoVSync _vigia;
        private static bool _desistiu;

        /// <summary>O ritmo do VSync agora. Desligado quando vale o limite fixo.</summary>
        public static RitmoDoMonitor Atual { get; private set; }

        /// <summary>Quanto uma animação anda neste quadro. Uma travada no carregamento não pode pular a entrada de uma tela.</summary>
        public static float Passo => Mathf.Min(Time.unscaledDeltaTime, MaiorPasso);

        /// <summary>Ao abrir, quando a opção muda e depois de cada troca de resolução, de modo de tela ou de monitor.</summary>
        public static void Recalcular()
        {
            _desistiu = false;
            Usar();
        }

        /// <summary>Uma vez por quadro. Se o VSync não segura o jogo, volta ao limite fixo.</summary>
        public static void Vigiar(float segundos)
        {
            if (_vigia == null || !_vigia.Correu(segundos, Atual)) return;
            _desistiu = true;
            Usar();
        }

        /// <summary>O jogo voltou a ter foco. Escondido ou minimizado, o VSync pode ter deixado de segurar só por isso.</summary>
        public static void TentarDeNovo()
        {
            if (_desistiu) Recalcular();
        }

        private static void Usar()
        {
            Atual = RitmoDoMonitor.Calcular(Opcoes.VSync && !_desistiu ? TelaDoJogo.Controle.Hz : 0, QuadrosPorSegundo);
            (_vigia ??= new VigiaDoVSync()).Zerar();
            // Com VSync, a Unity ignora o targetFrameRate; ele fica pronto para quando o VSync sair.
            Application.targetFrameRate = QuadrosPorSegundo;
            QualitySettings.vSyncCount = Atual.Sincronias;
            OnDemandRendering.renderFrameInterval = Atual.Intervalo;
        }
    }
}
