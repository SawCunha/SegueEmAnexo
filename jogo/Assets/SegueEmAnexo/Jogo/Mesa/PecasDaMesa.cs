using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>As imagens que trocam durante a partida, em Resources/Partida. As fixas são classes de PecasDaMesa.uss.</summary>
    internal sealed class PecasDaMesa
    {
        private const string Pasta = "Partida/";

        private readonly IReadOnlyDictionary<string, MedidaDaPeca> _medidas = LerLista();
        private readonly Dictionary<string, Texture2D> _abertas = new Dictionary<string, Texture2D>();

        public static IEnumerable<string> Caminhos()
        {
            foreach (var peca in LerLista())
                if (peca.Value.Folha == null) yield return Pasta + peca.Key;
        }

        private static IReadOnlyDictionary<string, MedidaDaPeca> LerLista() => MedidaDaPeca.Ler(Textos.LerArquivo(Pasta + "pecas"));

        public bool Tem(string nome) => _medidas.ContainsKey(nome);
        public MedidaDaPeca Medida(string nome) => _medidas[nome];

        public Texture2D Abrir(string nome)
        {
            if (_abertas.TryGetValue(nome, out var imagem)) return imagem;
            imagem = Resources.Load<Texture2D>(Pasta + nome);
            if (imagem == null) throw new InvalidOperationException($"Falta a peça Resources/{Pasta}{nome}.png.");
            return _abertas[nome] = imagem;
        }

        public StyleBackground Fundo(string nome) => new StyleBackground(Abrir(nome));

        /// <summary>A imagem com o pivô dela em cima do canto do pai.</summary>
        public VisualElement Imagem(string nome, VisualElement pai, bool move = false)
        {
            var medida = Medida(nome);
            var imagem = Montagem.Novo("ponto", pai, move);
            imagem.style.left = -medida.Pivo[0];
            imagem.style.top = -medida.Pivo[1];
            imagem.style.width = medida.Largura;
            imagem.style.height = medida.Altura;
            imagem.style.transformOrigin = new TransformOrigin(medida.Pivo[0], medida.Pivo[1]);
            imagem.style.backgroundImage = Fundo(nome);
            return imagem;
        }

        /// <summary>O pedaço da folha onde a peça está, de 0 a 1, contando de baixo como a Unity.</summary>
        public Rect Recorte(string nome)
        {
            var m = Medida(nome);
            var folha = Medida(m.Folha);
            return new Rect(m.X / folha.Largura, 1f - (m.Y + m.Altura) / folha.Altura, m.Largura / folha.Largura, m.Altura / folha.Altura);
        }
    }

    internal static class Montagem
    {
        /// <summary>Um elemento que não recebe o ponteiro. Quem se move precisa avisar a Unity antes de entrar no painel.</summary>
        public static VisualElement Novo(string classe, VisualElement pai, bool move = false) => Por(new VisualElement(), classe, pai, move);

        public static Label Escrito(string classe, VisualElement pai, string texto = "", bool move = false) => Por(new Label(texto), classe, pai, move);

        private static T Por<T>(T elemento, string classe, VisualElement pai, bool move) where T : VisualElement
        {
            elemento.pickingMode = PickingMode.Ignore;
            if (move) elemento.usageHints = UsageHints.DynamicTransform;
            foreach (var uma in classe.Split(' ')) elemento.AddToClassList(uma);
            pai.Add(elemento);
            return elemento;
        }

        /// <summary>O selo de todo caos novo: "Solte aqui", o desenho e o nome do ícone que resolve. Fica parado e não muda enquanto o caos durar.</summary>
        public static VisualElement Selo(PecasDaMesa pecas, VisualElement pai, DadosDoCaos caos)
        {
            var icone = caos.Resolve[0].Icone;
            var selo = Novo("selo", pai);
            Escrito("selo-texto", selo, Textos.De("mesa.solte-aqui"));
            pecas.Imagem(icone + "_normal", Novo("ponto selo-ponto", Novo("selo-desenho", selo)));
            Escrito("selo-texto", selo, Textos.De("mesa.icone." + icone));
            return selo;
        }

        /// <summary>A placa vermelha de um caos que não tem janela própria.</summary>
        public static VisualElement Placa(PecasDaMesa pecas, VisualElement pai, DadosDoCaos caos, TabelaDeTextos textos, bool comSelo)
        {
            var placa = Novo("placa-do-caos placa-solta", pai, true);
            placa.name = "placa-" + caos.Id;
            Novo("triangulo", placa);
            Escrito("placa-titulo", placa, textos.De($"caos.{caos.Id}.titulo"));
            if (textos.Tem($"caos.{caos.Id}.texto")) Escrito("placa-texto", placa, textos.De($"caos.{caos.Id}.texto"));
            if (comSelo) Selo(pecas, placa, caos);
            return placa;
        }

        /// <summary>Põe uma placa ou selo exatamente onde o núcleo aceita o ícone. Só mexe quando a área muda.</summary>
        public static void Encaixar(VisualElement placa, in Area area, ref Vector4 antes)
        {
            var agora = new Vector4(area.X, area.Y, area.Largura, area.Altura);
            if (agora == antes) return;
            antes = agora;
            placa.Mover(area.X, area.Y);
            placa.style.width = area.Largura;
            placa.style.height = area.Altura;
        }

        /// <summary>Um retângulo da malha, com os cantos em volta: cima-esquerda, cima-direita, baixo-direita, baixo-esquerda.</summary>
        public static void Retangulo(MeshWriteData malha, int qual, Vector2 a, Vector2 b, Vector2 c, Vector2 d, Rect uv)
        {
            Canto(malha, a, uv.xMin, uv.yMax);
            Canto(malha, b, uv.xMax, uv.yMax);
            Canto(malha, c, uv.xMax, uv.yMin);
            Canto(malha, d, uv.xMin, uv.yMin);
            var n = qual * 4;
            malha.SetNextIndex((ushort)n);
            malha.SetNextIndex((ushort)(n + 1));
            malha.SetNextIndex((ushort)(n + 2));
            malha.SetNextIndex((ushort)(n + 2));
            malha.SetNextIndex((ushort)(n + 3));
            malha.SetNextIndex((ushort)n);
        }

        private static void Canto(MeshWriteData malha, Vector2 onde, float u, float v) =>
            malha.SetNextVertex(new Vertex { position = new Vector3(onde.x, onde.y, Vertex.nearZ), tint = Color.white, uv = new Vector2(u, v) });
    }
}
