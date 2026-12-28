using System;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SegueEmAnexo
{
    /// <summary>A cena do jogo mais o componente da demonstração, e um build só dela, fora do build do jogo.</summary>
    public static class MontadorDoDezoito
    {
        private const string Cena = "Assets/Prototipos/Dezoito/Dezoito.unity";

        [MenuItem("Segue em Anexo/Refazer a cena da demonstração das 18h")]
        public static void Montar()
        {
            var cena = EditorSceneManager.OpenScene("Assets/SegueEmAnexo/Jogo/Jogo.unity", OpenSceneMode.Single);
            var jogo = UnityEngine.Object.FindAnyObjectByType<JogoEmCena>().gameObject;
            jogo.AddComponent<DemonstracaoDoDezoito>();
            EditorSceneManager.SaveScene(cena, Cena, true); // cópia: a cena do jogo fica como está
        }

        /// <summary>Pela linha de comando: -executeMethod SegueEmAnexo.MontadorDoDezoito.Linux -destino ARQUIVO</summary>
        public static void Linux()
        {
            var argumentos = Environment.GetCommandLineArgs();
            var i = Array.IndexOf(argumentos, "-destino");
            if (i < 0 || i + 1 >= argumentos.Length) throw new ArgumentException("Falta -destino.");
            Montar();
            var relatorio = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { Cena }, target = BuildTarget.StandaloneLinux64, locationPathName = argumentos[i + 1], options = BuildOptions.Development
            });
            if (relatorio.summary.result != BuildResult.Succeeded) throw new InvalidOperationException($"Build da demonstração: {relatorio.summary.result}");
            Debug.Log("BUILD OK demonstração das 18h");
        }
    }
}
