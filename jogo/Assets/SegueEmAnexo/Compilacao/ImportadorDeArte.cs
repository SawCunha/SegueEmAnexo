using System;
using UnityEditor;
using UnityEngine;

namespace SegueEmAnexo.Compilacao
{
    /// <summary>Como as imagens e os sons do jogo entram na Unity. Só olha as pastas do jogo novo: o protótipo fica como está.</summary>
    public sealed class ImportadorDeArte : AssetPostprocessor
    {
        private const string Raiz = "Assets/SegueEmAnexo/";

        public override uint GetVersion() => 4;

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(Raiz, StringComparison.Ordinal)) return;
            var imagem = (TextureImporter)assetImporter;
            var cursor = assetPath.Contains("/Resources/Interface/cursor");
            // Peças de 9 fatias e o quadrado da tela azul: a compressão sujaria as bordas, e elas são pequenas.
            var nitida = cursor || assetPath.Contains("/Arte/Interface/") || assetPath.EndsWith("/quadrado.png", StringComparison.Ordinal);
            imagem.textureType = cursor ? TextureImporterType.Cursor : TextureImporterType.Default;
            imagem.npotScale = TextureImporterNPOTScale.None; // senão a Unity muda o tamanho, e as margens das fatias não batem
            imagem.mipmapEnabled = assetPath.Contains("/Resources/Finais/"); // no álbum, a moldura aparece com um quinto do tamanho
            imagem.isReadable = cursor;
            imagem.alphaIsTransparency = true;
            imagem.wrapMode = TextureWrapMode.Clamp;
            imagem.filterMode = assetPath.EndsWith("/quadrado.png", StringComparison.Ordinal) ? FilterMode.Point : FilterMode.Bilinear;
            imagem.maxTextureSize = 2048;
            imagem.textureCompression = nitida ? TextureImporterCompression.Uncompressed : TextureImporterCompression.CompressedHQ;
        }

        private void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith(Raiz, StringComparison.Ordinal)) return;
            var som = (AudioImporter)assetImporter;
            var ajuste = som.defaultSampleSettings;
            // Os sons dos vídeos são longos e tocam uma vez: ficam comprimidos na memória.
            var longo = assetPath.EndsWith("/tremos.wav", StringComparison.Ordinal) || assetPath.EndsWith("/logo.wav", StringComparison.Ordinal);
            ajuste.loadType = longo ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad;
            // Os vídeos das 18h e as músicas: lidos aos poucos do disco, porque a memória é o ponto apertado.
            if (assetPath.Contains("/Resources/Finais/") || assetPath.Contains("/Partida/musica_") || assetPath.EndsWith("/feriado_ambiente.ogg", StringComparison.Ordinal)) ajuste.loadType = AudioClipLoadType.Streaming;
            ajuste.compressionFormat = AudioCompressionFormat.Vorbis;
            ajuste.quality = 0.8f;
            som.defaultSampleSettings = ajuste;
        }
    }
}
