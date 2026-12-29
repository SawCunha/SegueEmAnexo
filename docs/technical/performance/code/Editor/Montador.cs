using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UIElements;
using UnityEngine.Video;

namespace Desempenho
{
    /// <summary>Monta a cena do teste e gera os builds: -executeMethod Desempenho.Montador.Linux -destino pasta/arquivo [-solto 1].</summary>
    public static class Montador
    {
        private const string Pasta = "Assets/Prototipos/Desempenho";
        private const string Cena = Pasta + "/Desempenho.unity";

        [MenuItem("Segue em Anexo/Teste de desempenho/Refazer a cena")]
        public static void Montar()
        {
            const string caminhoDoPainel = Pasta + "/PainelDoTeste.asset", caminhoDoMaterial = Pasta + "/FogoEmMaterial.mat";
            var painel = AssetDatabase.LoadAssetAtPath<PanelSettings>(caminhoDoPainel);
            if (painel == null)
            {
                painel = ScriptableObject.CreateInstance<PanelSettings>();
                AssetDatabase.CreateAsset(painel, caminhoDoPainel);
            }
            painel.themeStyleSheet = Achar<ThemeStyleSheet>("Tema.tss");
            painel.scaleMode = PanelScaleMode.ScaleWithScreenSize; // igual ao painel do jogo
            painel.referenceResolution = new Vector2Int(1920, 1080);
            painel.screenMatchMode = PanelScreenMatchMode.Expand;
            EditorUtility.SetDirty(painel);

            var sombreador = Achar<Shader>("FogoEmMaterial.shadergraph");
            var material = AssetDatabase.LoadAssetAtPath<Material>(caminhoDoMaterial);
            if (material == null) AssetDatabase.CreateAsset(material = new Material(sombreador), caminhoDoMaterial);
            material.shader = sombreador;
            material.SetTexture("_Faixa", Achar<Texture2D>("Arte/fogo.png"));
            EditorUtility.SetDirty(material);

            var cena = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camera = new GameObject("Camera").AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            camera.orthographic = true;
            camera.cullingMask = 0;
            camera.gameObject.AddComponent<AudioListener>();
            camera.gameObject.AddComponent<Silenciador>();

            var teste = new GameObject("Teste");
            var tela = teste.AddComponent<PanelRenderer>();
            tela.panelSettings = painel;
            tela.visualTreeAsset = Achar<VisualTreeAsset>("Cena.uxml");
            var p = teste.AddComponent<Pecas>();
            Texture2D Arte(string nome) => Achar<Texture2D>("Arte/" + nome + ".png");
            (p.fundo, p.icones, p.janelas, p.barra) = (Arte("fundo"), Arte("icones"), Arte("janelas"), Arte("barra"));
            (p.atualizacao, p.fogo, p.camera, p.furo) = (Arte("atualizacao"), Arte("fogo"), Arte("camera"), Arte("furo"));
            p.soltas = Todos<Texture2D>("Arte/Soltas", "t:Texture2D");
            p.fogoEmMaterial = material;
            const string fontes = "Assets/SegueEmAnexo/Jogo/Fontes/";
            p.fonte = AssetDatabase.LoadAssetAtPath<Font>(fontes + "IBMPlexSans-Medium.ttf");
            p.fonteForte = AssetDatabase.LoadAssetAtPath<Font>(fontes + "IBMPlexSans-SemiBold.ttf");
            p.recortes = Achar<TextAsset>("Arte/recortes.txt");
            p.elenco = Achar<TextAsset>("Arte/elenco.txt");
            p.video = Achar<VideoClip>("Video/final-07.webm");
            p.somDoVideo = Achar<AudioClip>("Video/final-07-som.ogg");
            p.naMemoria = Todos<AudioClip>("Som/NaMemoria", "t:AudioClip");
            p.descomprimidos = Todos<AudioClip>("Som/Descomprimido", "t:AudioClip");
            p.fluxo = Todos<AudioClip>("Som/Fluxo", "t:AudioClip");
            teste.AddComponent<Rodada>();
            EditorSceneManager.SaveScene(cena, Cena);
            AssetDatabase.SaveAssets();
        }

        private static T Achar<T>(string nome) where T : UnityEngine.Object
        {
            var achado = AssetDatabase.LoadAssetAtPath<T>(Pasta + "/" + nome);
            return achado != null ? achado : throw new InvalidOperationException("Não abriu: " + nome);
        }

        private static T[] Todos<T>(string pasta, string filtro) where T : UnityEngine.Object =>
            AssetDatabase.FindAssets(filtro, new[] { Pasta + "/" + pasta }).Select(AssetDatabase.GUIDToAssetPath).OrderBy(c => c, StringComparer.Ordinal)
                .Select(AssetDatabase.LoadAssetAtPath<T>).ToArray();

        public static void Linux() => Gerar(BuildTarget.StandaloneLinux64);
        public static void Windows() => Gerar(BuildTarget.StandaloneWindows64);

        private static void Gerar(BuildTarget alvo)
        {
            Montar();
            var destino = Path.GetFullPath(Argumentos.De("destino", ""));
            PlayerSettings.SetUseDefaultGraphicsAPIs(alvo, false);
            PlayerSettings.SetGraphicsAPIs(alvo, new[] { GraphicsDeviceType.Vulkan });
            var relatorio = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { Cena },
                target = alvo,
                locationPathName = destino,
                options = Argumentos.Ligado("solto", false) ? BuildOptions.None : BuildOptions.Development
            });
            if (relatorio.summary.result != BuildResult.Succeeded) throw new InvalidOperationException("Build: " + relatorio.summary.result);
            Debug.Log($"BUILD OK {alvo} {relatorio.summary.totalSize / 1048576} MB");
        }
    }

    /// <summary>Entrada das imagens e dos sons do teste. O tipo de carga do som é o nome da pasta.</summary>
    public sealed class ImportadorDoTeste : AssetPostprocessor
    {
        private const string Raiz = "Assets/Prototipos/Desempenho/";

        public override uint GetVersion() => 1;

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(Raiz, StringComparison.Ordinal)) return;
            var i = (TextureImporter)assetImporter;
            i.textureType = TextureImporterType.Default;
            i.npotScale = TextureImporterNPOTScale.None;
            i.mipmapEnabled = false;
            i.alphaIsTransparency = true;
            i.wrapMode = TextureWrapMode.Clamp;
            i.maxTextureSize = 2048;
            i.textureCompression = TextureImporterCompression.CompressedHQ;
        }

        private void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith(Raiz, StringComparison.Ordinal)) return;
            var som = (AudioImporter)assetImporter;
            var a = som.defaultSampleSettings;
            a.loadType = assetPath.Contains("/Fluxo/") ? AudioClipLoadType.Streaming
                : assetPath.Contains("/Descomprimido/") ? AudioClipLoadType.DecompressOnLoad : AudioClipLoadType.CompressedInMemory;
            a.compressionFormat = AudioCompressionFormat.Vorbis;
            a.quality = 0.8f;
            a.preloadAudioData = false; // o teste carrega só o que vai tocar
            som.defaultSampleSettings = a;
        }
    }
}
