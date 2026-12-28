using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

namespace SegueEmAnexo.Demonstracao
{
    /// <summary>Cria a cena da demonstração e gera o programa dela, fora do jogo. Pela linha de comando: -executeMethod SegueEmAnexo.Demonstracao.MontarDemonstracao.Linux -destino ARQUIVO.</summary>
    public static class MontarDemonstracao
    {
        const string Pasta = "Assets/Prototipos/Atualizacao/";
        const string Cena = Pasta + "Atualizacao.unity";

        [MenuItem("Segue em Anexo/Demonstração da atualização/Refazer a cena")]
        public static void CriarCena()
        {
            var cena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camera = new GameObject("Camera").AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color32(42, 23, 38, 255);
            camera.cullingMask = 0;
            var demonstracao = new GameObject("Demonstracao");
            var painel = demonstracao.AddComponent<PanelRenderer>();
            painel.panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>("Assets/SegueEmAnexo/Jogo/Interface/Painel.asset");
            painel.visualTreeAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(Pasta + "Demonstracao.uxml");
            if (painel.panelSettings == null || painel.visualTreeAsset == null) throw new InvalidOperationException("Falta o painel ou o UXML da demonstração.");
            var fogo = new Texture2D[8];
            for (var i = 0; i < fogo.Length; i++) fogo[i] = AssetDatabase.LoadAssetAtPath<Texture2D>($"{Pasta}Arte/fogo_faixa_{i}.png");
            demonstracao.AddComponent<Demonstracao>().Montar(fogo);
            EditorSceneManager.SaveScene(cena, Cena);
        }

        public static void Linux()
        {
            var argumentos = Environment.GetCommandLineArgs();
            var i = Array.IndexOf(argumentos, "-destino");
            var destino = i >= 0 ? argumentos[i + 1] : Path.GetFullPath("Temp/demonstracao/Atualizacao.x86_64");
            var apis = PlayerSettings.GetGraphicsAPIs(BuildTarget.StandaloneLinux64);
            if (apis.Length != 1 || apis[0] != GraphicsDeviceType.Vulkan) throw new InvalidOperationException("A demonstração deveria usar só Vulkan.");
            CriarCena();
            var relatorio = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { Cena },
                target = BuildTarget.StandaloneLinux64,
                locationPathName = destino,
                options = Array.IndexOf(argumentos, "-medir") >= 0 ? BuildOptions.Development : BuildOptions.None // o contador de memória por quadro só existe no de desenvolvimento
            });
            if (relatorio.summary.result != BuildResult.Succeeded) throw new InvalidOperationException($"Build da demonstração: {relatorio.summary.result}");
            Debug.Log($"BUILD OK demonstração {relatorio.summary.totalSize / 1048576} MB");
        }
    }

    internal sealed class ImagensDaDemonstracao : AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Prototipos/Atualizacao/", StringComparison.Ordinal)) return;
            var imagem = (TextureImporter)assetImporter;
            imagem.textureType = TextureImporterType.Default;
            imagem.npotScale = TextureImporterNPOTScale.None;
            imagem.mipmapEnabled = false;
            imagem.alphaIsTransparency = true;
            imagem.wrapMode = TextureWrapMode.Clamp;
            imagem.textureCompression = TextureImporterCompression.Uncompressed;
        }
    }
}
