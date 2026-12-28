using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace SegueEmAnexo
{
    /// <summary>
    /// A janela do jogo no sistema: aplica a resolução escolhida, vigia as trocas e decide se o jogo anda sem foco.
    /// Quem liga é <see cref="JogoEmCena"/>, e não um atributo da Unity, para o build do protótipo não ser afetado.
    /// </summary>
    [AutoStaticsCleanup]
    public static partial class TelaDoJogo
    {
        private static ControleDeTela _controle;

        /// <summary>No editor e nos testes, a tela é de mentira.</summary>
        public static ControleDeTela Controle
        {
            get => _controle ??= new ControleDeTela(new TelaSimulada(), default, _ => { }, RitmoDeQuadros.Recalcular);
            set => _controle = value;
        }

        /// <summary>O roteiro liga: a janela dele nunca tem foco.</summary>
        public static bool SempreAndando { get; set; }

        public static void Abrir()
        {
            if (!Application.isEditor && !Application.isBatchMode)
            {
                Controle = new ControleDeTela(new TelaDaUnity(), EscolhaDeTela.Ler(Opcoes.Tela), Guardar, RitmoDeQuadros.Recalcular);
                if (PediuPorComando()) Controle.AceitarComoEsta();
                else Controle.Abrir();
            }
            RitmoDeQuadros.Recalcular();
        }

        /// <summary>Uma vez por quadro. É o único lugar que escreve Application.runInBackground.</summary>
        public static void Atualizar()
        {
            // Sem foco, o jogo para; mas a contagem de 15 s precisa andar para desfazer a troca de tela.
            var andar = SempreAndando || !Opcoes.PausarSemFoco || Controle.EmTeste;
            if (Application.runInBackground != andar) Application.runInBackground = andar;
            Controle.Atualizar(Time.realtimeSinceStartupAsDouble);
            RitmoDeQuadros.Vigiar(Time.unscaledDeltaTime);
        }

        private static void Guardar(EscolhaDeTela escolha)
        {
            Opcoes.Tela = escolha.Escrever();
            Opcoes.Gravar();
        }

        // Os argumentos da Unity também servem de saída a quem ficou sem imagem.
        private static bool PediuPorComando() =>
            Array.Exists(Environment.GetCommandLineArgs(), a => a.StartsWith("-screen-", StringComparison.Ordinal) || a == "-window-mode");
    }
}
