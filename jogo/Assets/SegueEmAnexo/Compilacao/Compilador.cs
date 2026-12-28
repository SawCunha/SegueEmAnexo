using System;
using System.IO;
using System.Linq;
using Arremesso.Tela;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

namespace SegueEmAnexo.Compilacao
{
    /// <summary>Configura o projeto e gera os builds, também pela linha de comando com -executeMethod.</summary>
    public static class Compilador
    {
        const string Pasta = "Assets/Prototipos/Arremesso/Tela";
        const string Cena = Pasta + "/Arremesso.unity";

        [MenuItem("Segue em Anexo/Configurar projeto")]
        public static void Configurar()
        {
            PlayerSettings.productName = "Segue em Anexo";
            PlayerSettings.companyName = "Segue em Anexo";
            foreach (var alvo in new[] { BuildTarget.StandaloneLinux64, BuildTarget.StandaloneWindows64 })
            {
                PlayerSettings.SetUseDefaultGraphicsAPIs(alvo, false);
                PlayerSettings.SetGraphicsAPIs(alvo, new[] { GraphicsDeviceType.Vulkan });
            }
            PlayerSettings.defaultScreenWidth = 1600;
            PlayerSettings.defaultScreenHeight = 900;
            PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
            PlayerSettings.resizableWindow = true;
            CriarCena();
            AssetDatabase.SaveAssets();
        }

        static void CriarCena()
        {
            const string tema = Pasta + "/Tema.tss", painel = Pasta + "/Painel.asset";
            if (!File.Exists(tema))
            {
                File.WriteAllText(tema, "@import url(\"unity-theme://default\");\n@import url(\"Tela.uss\");\n");
                AssetDatabase.ImportAsset(tema);
            }
            var ajustes = AssetDatabase.LoadAssetAtPath<PanelSettings>(painel);
            if (ajustes == null)
            {
                ajustes = ScriptableObject.CreateInstance<PanelSettings>();
                AssetDatabase.CreateAsset(ajustes, painel);
            }
            ajustes.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(tema);
            ajustes.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            ajustes.referenceResolution = new Vector2Int(1920, 1080);
            ajustes.screenMatchMode = PanelScreenMatchMode.Expand; // Shrink corta a tela fora de 16:9.
            EditorUtility.SetDirty(ajustes);

            var cena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camera = new GameObject("Camera").AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            camera.orthographic = true;
            camera.gameObject.AddComponent<AudioListener>();
            var tela = new GameObject("Tela");
            tela.AddComponent<UIDocument>().panelSettings = ajustes;
            tela.AddComponent<TelaDoComputador>();
            EditorSceneManager.SaveScene(cena, Cena);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Cena, true) };
        }

        public static void Linux() => Gerar(BuildTarget.StandaloneLinux64, "linux/SegueEmAnexo.x86_64");
        public static void Windows() => Gerar(BuildTarget.StandaloneWindows64, "windows/SegueEmAnexo.exe");

        static void Gerar(BuildTarget alvo, string destino)
        {
            var apis = PlayerSettings.GetGraphicsAPIs(alvo);
            if (apis.Length != 1 || apis[0] != GraphicsDeviceType.Vulkan)
                throw new InvalidOperationException($"{alvo} deveria usar só Vulkan. Rode Configurar.");
            var relatorio = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(c => c.enabled).Select(c => c.path).ToArray(),
                target = alvo,
                locationPathName = Path.GetFullPath(Path.Combine(Application.dataPath, "../../dist", destino))
            });
            if (relatorio.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException($"Build de {alvo}: {relatorio.summary.result}");
            Debug.Log($"BUILD OK {alvo} {relatorio.summary.totalSize / 1048576} MB");
        }
    }
}
