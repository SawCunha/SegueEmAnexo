using System;
using System.IO;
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
        const string PastaDoJogo = "Assets/SegueEmAnexo/Jogo";
        const string CenaDoJogo = PastaDoJogo + "/Jogo.unity";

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

        /// <summary>Cria de novo a cena única do jogo e o painel dela. A cena só tem a câmera e a interface.</summary>
        [MenuItem("Segue em Anexo/Refazer a cena do jogo")]
        public static void ConfigurarJogo()
        {
            const string painel = PastaDoJogo + "/Interface/Painel.asset";
            var ajustes = AssetDatabase.LoadAssetAtPath<PanelSettings>(painel);
            if (ajustes == null)
            {
                ajustes = ScriptableObject.CreateInstance<PanelSettings>();
                AssetDatabase.CreateAsset(ajustes, painel);
            }
            ajustes.themeStyleSheet = Achar<ThemeStyleSheet>(PastaDoJogo + "/Interface/Tema.tss");
            ajustes.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            ajustes.referenceResolution = new Vector2Int(1920, 1080);
            ajustes.screenMatchMode = PanelScreenMatchMode.Expand;
            EditorUtility.SetDirty(ajustes);

            var cena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camera = new GameObject("Camera").AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color32(42, 23, 38, 255);
            camera.orthographic = true;
            camera.cullingMask = 0;
            camera.gameObject.AddComponent<AudioListener>();
            var jogo = new GameObject("Jogo");
            var tela = jogo.AddComponent<PanelRenderer>();
            tela.panelSettings = ajustes;
            tela.visualTreeAsset = Achar<VisualTreeAsset>(PastaDoJogo + "/Interface/Jogo.uxml");
            jogo.AddComponent<JogoEmCena>();
            EditorSceneManager.SaveScene(cena, CenaDoJogo);
            AssetDatabase.SaveAssets();
        }

        static T Achar<T>(string caminho) where T : UnityEngine.Object
        {
            var achado = AssetDatabase.LoadAssetAtPath<T>(caminho);
            return achado != null ? achado : throw new InvalidOperationException($"Não abriu: {caminho}");
        }

        // O protótipo do arremesso.
        public static void Linux() => Gerar(BuildTarget.StandaloneLinux64, Cena, "linux/SegueEmAnexo.x86_64");
        public static void Windows() => Gerar(BuildTarget.StandaloneWindows64, Cena, "windows/SegueEmAnexo.exe");

        // O jogo.
        public static void JogoLinux() => GerarJogo(BuildTarget.StandaloneLinux64, "jogo-linux/SegueEmAnexo.x86_64");
        public static void JogoWindows() => GerarJogo(BuildTarget.StandaloneWindows64, "jogo-windows/SegueEmAnexo.exe");

        static void GerarJogo(BuildTarget alvo, string destino)
        {
            Gerar(alvo, CenaDoJogo, destino);
            File.Copy("Assets/SegueEmAnexo/Licencas/LICENCAS.txt", Path.Combine(Path.GetDirectoryName(Destino(destino)), "LICENCAS.txt"), true);
        }

        /// <summary>Em dist/, ou na pasta de "-destino PASTA", para provar um build sem trocar o que já está lá.</summary>
        static string Destino(string destino)
        {
            var argumentos = Environment.GetCommandLineArgs();
            var i = Array.IndexOf(argumentos, "-destino");
            var pasta = i >= 0 && i + 1 < argumentos.Length ? argumentos[i + 1] : Path.Combine(Application.dataPath, "../../dist");
            return Path.GetFullPath(Path.Combine(pasta, destino));
        }

        static void Gerar(BuildTarget alvo, string cena, string destino)
        {
            var apis = PlayerSettings.GetGraphicsAPIs(alvo);
            if (apis.Length != 1 || apis[0] != GraphicsDeviceType.Vulkan)
                throw new InvalidOperationException($"{alvo} deveria usar só Vulkan. Rode Configurar.");
            var relatorio = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { cena },
                target = alvo,
                options = Array.IndexOf(Environment.GetCommandLineArgs(), "-desenvolvimento") >= 0 ? BuildOptions.Development : BuildOptions.None, // para medir
                // O painel F8 só compila com este símbolo. No build normal ele entra sem marca d'água, console de erro nem o peso do de desenvolvimento.
                extraScriptingDefines = Array.IndexOf(Environment.GetCommandLineArgs(), "-painel") >= 0 ? new[] { "DEVELOPMENT_BUILD" } : null,
                locationPathName = Destino(destino)
            });
            if (relatorio.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException($"Build de {alvo}: {relatorio.summary.result}");
            Debug.Log($"BUILD OK {alvo} {relatorio.summary.totalSize / 1048576} MB");
        }
    }
}
