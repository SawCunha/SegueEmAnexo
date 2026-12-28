using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>Refaz a cena da demonstração da câmera e gera um build só dela, fora do build do jogo.</summary>
    public static class MontadorDaDemonstracao
    {
        private const string Pasta = "Assets/Prototipos/Ala";
        private const string Cena = Pasta + "/Ala.unity";

        [MenuItem("Segue em Anexo/Refazer a cena da demonstração da ala")]
        public static void Montar()
        {
            var cena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camera = new GameObject("Camera").AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.orthographic = true;
            camera.cullingMask = 0;
            var tela = new GameObject("Demonstracao");
            var painel = tela.AddComponent<PanelRenderer>();
            painel.panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>("Assets/SegueEmAnexo/Jogo/Interface/Painel.asset");
            painel.visualTreeAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(Pasta + "/Ala.uxml");
            tela.AddComponent<DemonstracaoDaAla>();
            EditorSceneManager.SaveScene(cena, Cena);
        }

        /// <summary>Pela linha de comando: -executeMethod SegueEmAnexo.MontadorDaDemonstracao.Linux -destino ARQUIVO</summary>
        public static void Linux()
        {
            var argumentos = Environment.GetCommandLineArgs();
            var i = Array.IndexOf(argumentos, "-destino");
            if (i < 0 || i + 1 >= argumentos.Length) throw new ArgumentException("Falta -destino.");
            if (!File.Exists(Cena)) Montar();
            var relatorio = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { Cena }, target = BuildTarget.StandaloneLinux64, locationPathName = argumentos[i + 1], options = BuildOptions.Development
            });
            if (relatorio.summary.result != BuildResult.Succeeded) throw new InvalidOperationException($"Build da demonstração: {relatorio.summary.result}");
            Debug.Log("BUILD OK demonstração da ala");
        }
    }
}
