using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UIElements;

namespace Desempenho
{
    /// <summary>Uma pessoa ou bicho por peças. Todas as poses já estão carregadas; trocar é ligar e desligar.</summary>
    public sealed class Personagem
    {
        private sealed class Lugar
        {
            public int Pai;
            public Vector2 Pos;
            public VisualElement[] Opcoes;
            public Vector2[] Pivos;
            public int Escolhida;
            public float Giro;
            public Vector2 Ponto; // onde o pivô está agora
        }

        // Dois jeitos de esconder a pose que não está em uso: visibility ou tamanho zero.
        private static readonly bool PorEscala = Argumentos.De("esconder", "visibility") == "escala";
        private static readonly Scale Inteiro = new(Vector2.one), Sumido = new(Vector2.zero);

        private readonly List<Lugar> _lugares = new();
        private readonly int[] _ordem; // pai antes de filho; o desenho segue a ordem da lista
        private readonly float _fase;
        private int _pose;
        public Vector2 Pes;

        public Personagem(Pecas pecas, VisualElement onde, string quem, string[] linhas, Vector2 pes, float fase)
        {
            (Pes, _fase) = (pes, fase);
            var nomes = new List<string>();
            var pais = new List<string>();
            foreach (var linha in linhas)
            {
                var c = linha.Split(' ');
                var l = new Lugar { Pos = new Vector2(N(c[3]), N(c[4])), Opcoes = new VisualElement[c.Length - 5], Pivos = new Vector2[c.Length - 5] };
                nomes.Add(c[1]);
                pais.Add(c[2]);
                for (var i = 5; i < c.Length; i++)
                {
                    var o = c[i].Split(':');
                    var pivo = new Vector2(N(o[1]), N(o[2]));
                    var e = pecas.Imagem(quem + "/" + o[0]);
                    e.usageHints = UsageHints.DynamicTransform;
                    e.style.transformOrigin = new TransformOrigin(pivo.x, pivo.y);
                    if (PorEscala) e.style.scale = i == 5 ? Inteiro : Sumido;
                    else e.style.visibility = i == 5 ? Visibility.Visible : Visibility.Hidden;
                    onde.Add(e);
                    l.Opcoes[i - 5] = e;
                    l.Pivos[i - 5] = pivo;
                }
                _lugares.Add(l);
            }
            var ordem = new List<int>();
            for (var i = 0; i < _lugares.Count; i++) _lugares[i].Pai = nomes.IndexOf(pais[i]);
            while (ordem.Count < _lugares.Count)
                for (var i = 0; i < _lugares.Count; i++)
                    if (!ordem.Contains(i) && (_lugares[i].Pai < 0 || ordem.Contains(_lugares[i].Pai))) ordem.Add(i);
            _ordem = ordem.ToArray();
        }

        private static float N(string s) => float.Parse(s, CultureInfo.InvariantCulture);

        public int Elementos { get { var n = 0; foreach (var l in _lugares) n += l.Opcoes.Length; return n; } }

        public void Reagir(float agora)
        {
            var pose = (int)(agora * 1.6f + _fase); // uma pose nova a cada 0,6 s: mais do que o jogo pede
            var trocou = pose != _pose;
            _pose = pose;
            foreach (var i in _ordem)
            {
                var l = _lugares[i];
                if (trocou && l.Opcoes.Length > 1)
                {
                    if (PorEscala) l.Opcoes[l.Escolhida].style.scale = Sumido;
                    else l.Opcoes[l.Escolhida].style.visibility = Visibility.Hidden;
                    l.Escolhida = (pose + i) % l.Opcoes.Length;
                    if (PorEscala) l.Opcoes[l.Escolhida].style.scale = Inteiro;
                    else l.Opcoes[l.Escolhida].style.visibility = Visibility.Visible;
                }
                var meuGiro = Mathf.Sin(agora * (5f + i % 3) + i + _fase) * 5f;
                if (l.Pai < 0)
                {
                    l.Giro = meuGiro * 0.4f;
                    l.Ponto = Pes + l.Pos + new Vector2(0f, -Mathf.Abs(Mathf.Sin(agora * 7f + _fase)) * 10f);
                }
                else
                {
                    var pai = _lugares[l.Pai];
                    float r = pai.Giro * Mathf.Deg2Rad, c = Mathf.Cos(r), s = Mathf.Sin(r);
                    l.Giro = pai.Giro + meuGiro;
                    l.Ponto = pai.Ponto + new Vector2(l.Pos.x * c - l.Pos.y * s, l.Pos.x * s + l.Pos.y * c);
                }
                var e = l.Opcoes[l.Escolhida];
                var p = l.Ponto - l.Pivos[l.Escolhida];
                e.style.translate = new Translate(p.x, p.y);
                e.style.rotate = new Rotate(l.Giro);
            }
        }

        /// <summary>O elenco inteiro do arquivo: nome, pés e linhas de cada um.</summary>
        public static List<(string quem, Vector2 pes, string[] linhas)> Ler(string texto)
        {
            var todos = new List<(string, Vector2, string[])>();
            var linhas = texto.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            for (var i = 0; i < linhas.Length; i++)
            {
                if (linhas[i][0] != 'P') continue;
                var c = linhas[i].Split(' ');
                var suas = new List<string>();
                for (var j = i + 1; j < linhas.Length && linhas[j][0] == 'L'; j++) suas.Add(linhas[j]);
                todos.Add((c[1], new Vector2(N(c[2]), N(c[3])), suas.ToArray()));
            }
            return todos;
        }
    }

    /// <summary>A câmera da ala: a sala e as sete pessoas, num retângulo recortado.</summary>
    public sealed class Ala
    {
        private readonly List<Personagem> _todos = new();
        private readonly float _quadrosPorSegundo;
        private float _ultimo = -1f;

        public Ala(Pecas pecas, VisualElement recorte, float quadrosPorSegundo)
        {
            _quadrosPorSegundo = quadrosPorSegundo;
            var sala = new VisualElement { pickingMode = PickingMode.Ignore };
            sala.style.position = Position.Absolute;
            sala.style.width = 1220f;
            sala.style.height = 540f;
            sala.style.transformOrigin = new TransformOrigin(0f, 0f);
            sala.style.scale = new Scale(new Vector2(0.5f, 0.5f));
            recorte.style.overflow = Overflow.Hidden;
            recorte.Add(sala);
            void Peca(string linha)
            {
                var c = linha.Split(' ');
                float N(int i) => float.Parse(c[i], CultureInfo.InvariantCulture);
                var e = pecas.Imagem("cena/" + c[1]);
                e.style.left = N(2) - N(4);
                e.style.top = N(3) - N(5);
                if (c[1] == "luz_fogo") e.style.opacity = 0.6f;
                sala.Add(e);
            }
            var linhas = pecas.elenco.text.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            var depois = new HashSet<string> { "sua_mesa", "sua_caneca", "luz_fogo", "chamas_a" };
            foreach (var l in linhas) if (l[0] == 'C' && !depois.Contains(l.Split(' ')[1])) Peca(l);
            foreach (var (quem, pes, suas) in Personagem.Ler(pecas.elenco.text)) _todos.Add(new Personagem(pecas, sala, quem, suas, pes, _todos.Count * 1.3f));
            foreach (var l in linhas) if (l[0] == 'C' && depois.Contains(l.Split(' ')[1])) Peca(l);
        }

        public void Reagir(float agora)
        {
            if (_quadrosPorSegundo > 0f && agora - _ultimo < 1f / _quadrosPorSegundo) return;
            _ultimo = agora;
            for (var i = 0; i < _todos.Count; i++) _todos[i].Reagir(agora);
        }
    }
}
