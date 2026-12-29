using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UIElements;

namespace Desempenho
{
    /// <summary>As imagens, fontes, sons e vídeo do teste. O Montador preenche; nada fica em Resources, para não ir no build do jogo.</summary>
    public sealed class Pecas : MonoBehaviour
    {
        public Texture2D fundo, icones, janelas, barra, atualizacao, fogo, camera, furo;
        public Texture2D[] soltas;
        public Material fogoEmMaterial;
        public Font fonte, fonteForte;
        public TextAsset recortes, elenco;
        public UnityEngine.Video.VideoClip video;
        public AudioClip somDoVideo;
        public AudioClip[] naMemoria, descomprimidos, fluxo;

        private readonly Dictionary<string, Sprite> _sprites = new();
        private readonly Dictionary<string, Rect> _uv = new();

        public void Recortar()
        {
            foreach (var linha in recortes.text.Split('\n', StringSplitOptions.RemoveEmptyEntries))
            {
                var c = linha.Split(' ');
                float N(int i) => float.Parse(c[i], CultureInfo.InvariantCulture);
                var folha = c[0] switch
                {
                    "icones" => icones, "janelas" => janelas, "barra" => barra, "atualizacao" => atualizacao, "fogo" => fogo, _ => camera
                };
                var area = new Rect(N(2), folha.height - N(3) - N(5), N(4), N(5)); // a Unity conta de baixo para cima
                _uv[c[1]] = new Rect(area.x / folha.width, area.y / folha.height, area.width / folha.width, area.height / folha.height);
                _sprites[c[1]] = UnityEngine.Sprite.Create(folha, area, new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(N(6), N(9), N(8), N(7)));
            }
            if (!Argumentos.Ligado("soltas", false)) return;
            foreach (var t in soltas) // as mesmas peças, cada uma em sua textura
                _sprites[t.name.Replace("__", "/")] = UnityEngine.Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }

        public Sprite Sprite(string nome) => _sprites[nome];
        public Rect Uv(string nome) => _uv[nome];

        /// <summary>Elemento com a imagem, no tamanho dela, que não recebe o ponteiro.</summary>
        public VisualElement Imagem(string nome, float escala = 1f)
        {
            var s = _sprites[nome];
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.style.position = Position.Absolute;
            e.style.width = s.rect.width * escala;
            e.style.height = s.rect.height * escala;
            e.style.backgroundImage = Background.FromSprite(s);
            return e;
        }
    }
}
