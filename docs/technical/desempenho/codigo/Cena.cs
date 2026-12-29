using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Desempenho
{
    /// <summary>A pior cena de docs/technical/architecture.md: 25 janelas dançando em chamas, 300 figurinhas, 15 ícones (3 voando),
    /// 4 bichos andando, a câmera com 7 personagens, a tela apagada com lanterna e, se pedida, a atualização por cima.</summary>
    public sealed class Cena
    {
        private readonly Janela[] _janelas = new Janela[25];
        private readonly MalhaDeFogo _malhaDeFogo;
        private readonly Figurinhas _figurinhas;
        private readonly VisualElement[] _voando = new VisualElement[3];
        private readonly Personagem[] _bichos = new Personagem[4];
        private readonly VisualElement[] _lugarDosBichos = new VisualElement[4];
        private readonly Ala _ala;
        private readonly VisualElement _lanterna, _travamento, _andamento;
        private readonly EscuroPintado _escuroPintado;
        private readonly Label _relogio, _porcento;
        private readonly bool _danca;
        private int _minuto = -1;

        public VisualElement JanelaDoVideo { get; }
        public Vector2 Cursor { get; private set; }

        public Cena(VisualElement tela, Pecas p)
        {
            var fogo = (TipoDeFogo)System.Enum.Parse(typeof(TipoDeFogo), Argumentos.De("fogo", "Textura"));
            var chuva = Argumentos.De("figurinhas", "elementos");
            _danca = Argumentos.Ligado("danca", true);
            tela.style.unityFontDefinition = FontDefinition.FromFont(p.fonte);

            var fundo = Camada(tela);
            fundo.style.backgroundImage = Background.FromTexture2D(p.fundo);

            var mesa = Camada(tela);
            MontarJanelas(p, fogo);
            for (var i = 0; i < 25; i++) mesa.Add(_janelas[(i + 3) % 25].Elemento); // e-mail, chat e câmera na frente
            if (Argumentos.Ligado("camera", true))
            {
                var recorte = new VisualElement { pickingMode = PickingMode.Ignore };
                recorte.style.width = 610f;
                recorte.style.height = 270f;
                _janelas[2].Corpo.style.left = 18f;
                _janelas[2].Corpo.style.top = 50f;
                _janelas[2].Corpo.Add(recorte);
                _ala = new Ala(p, recorte, Argumentos.Numero("camerafps", 0f));
            }
            if (fogo == TipoDeFogo.Malha) mesa.Add(_malhaDeFogo = new MalhaDeFogo(p, _janelas));

            MontarBichos(p, Camada(tela));
            if (chuva != "nenhuma") tela.Add(_figurinhas = new Figurinhas(p, (int)Argumentos.Numero("quantas", 300f), chuva == "malha"));
            MontarIcones(p, Camada(tela));

            var luz = Argumentos.De("lanterna", "textura");
            if (luz == "painter") tela.Add(_escuroPintado = new EscuroPintado());
            if (luz == "textura") tela.Add(_lanterna = Lanterna(p));

            var barra = new VisualElement();
            barra.AddToClassList("barra");
            barra.style.backgroundImage = Background.FromSprite(p.Sprite("barra_tarefas"));
            barra.Add(new Label("Começar"));
            barra.Add(new Label("Atualizando 1 de 1.987"));
            barra.Add(new Label("TRAVAMENTO"));
            var trilho = new VisualElement();
            trilho.AddToClassList("trilho");
            trilho.style.backgroundImage = Background.FromSprite(p.Sprite("travamento_trilho"));
            _travamento = new VisualElement { usageHints = UsageHints.DynamicTransform };
            _travamento.AddToClassList("cheio");
            _travamento.style.backgroundImage = Background.FromSprite(p.Sprite("travamento_cheio_normal"));
            _travamento.style.transformOrigin = new TransformOrigin(0f, 0f);
            trilho.Add(_travamento);
            barra.Add(trilho);
            barra.Add(_porcento = new Label("0%"));
            barra.Add(new Label("41 °C"));
            barra.Add(new Label("23%"));
            barra.Add(_relogio = new Label("SEXTA 16:02"));
            tela.Add(barra);

            if (Argumentos.Ligado("atualizacao", false)) _andamento = MontarAtualizacao(p, tela);
            if (Argumentos.De("teste", "cena") == "video")
            {
                var j = new Janela(p, "janela_camera", "sexta-1802.webm", false, new Rect(440f, 150f, 1040f, 640f), 99, TipoDeFogo.Nenhum);
                j.Elemento.style.translate = new Translate(440f, 150f);
                JanelaDoVideo = new VisualElement();
                JanelaDoVideo.style.width = 1000f;
                JanelaDoVideo.style.height = 562f;
                j.Corpo.style.left = 18f;
                j.Corpo.style.top = 50f;
                j.Corpo.Add(JanelaDoVideo);
                tela.Add(j.Elemento);
            }
        }

        private static VisualElement Camada(VisualElement tela)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.AddToClassList("camada");
            tela.Add(e);
            return e;
        }

        private void MontarJanelas(Pecas p, TipoDeFogo fogo)
        {
            var email = _janelas[0] = new Janela(p, "janela_email", "E-mail para o chefe", false, new Rect(330f, 60f, 915f, 640f), 0, fogo);
            email.Linha("Para: Doutor Geraldão (não é)");
            email.Linha("Assunto: Segue em anexo");
            var palavras = new VisualElement { pickingMode = PickingMode.Ignore };
            palavras.AddToClassList("palavras");
            const string texto = "Prezado doutor Geraldão, conforme combinado, segue em anexo o relatório final da impressora, que Deus a tenha. " +
                                 "Qualquer coisa, é só chamar. Hoje não. Desde já agradeço a compreensão de todos os envolvidos, menos do ciano.";
            foreach (var s in texto.Split(' '))
            {
                var l = new Label(s);
                l.AddToClassList("palavra");
                palavras.Add(l);
            }
            email.Corpo.Add(palavras);

            var chat = _janelas[1] = new Janela(p, "janela_chat", "Chat da ala", true, new Rect(1270f, 60f, 630f, 590f), 1, fogo);
            var falas = new[]
            {
                ("toezim", "Tõezim\nChefe, cê tá ocupado?"), ("cidinha", "Cidinha, do RH\nDe 0 a 10, quanto esse fogo\nte representa, meu bem?"),
                ("seu_tiao", "Seu Tião\nUai, eu já vi pior em 87."), ("minino", "Minino\nEu tô pegando fogo.\nConta como hora extra?"),
                ("seu_geraldao", "Seu Geraldão\nMe manda por e-mail, sô.")
            };
            foreach (var (quem, fala) in falas)
            {
                var m = new VisualElement { pickingMode = PickingMode.Ignore };
                m.AddToClassList("mensagem");
                var retrato = p.Imagem("retrato_" + quem);
                retrato.style.position = UnityEngine.UIElements.Position.Relative;
                m.Add(retrato);
                var bolha = new Label(fala) { pickingMode = PickingMode.Ignore };
                bolha.AddToClassList("bolha");
                bolha.style.backgroundImage = Background.FromSprite(p.Sprite("bolha_dos_outros"));
                m.Add(bolha);
                chat.Corpo.Add(m);
            }
            _janelas[2] = new Janela(p, "janela_camera", "camera-da-ala v0.9 (não mexer)", false, new Rect(1260f, 670f, 646f, 340f), 2, fogo);
            _janelas[3] = new Janela(p, "janela_gravador", "Assistente Zé", false, new Rect(330f, 700f, 420f, 230f), 3, fogo);
            _janelas[3].Linha("Já ajudei! Posso ajudar de novo?");
            _janelas[4] = new Janela(p, "janela_impressora", "Impressora", false, new Rect(780f, 720f, 420f, 240f), 4, fogo);
            _janelas[4].Linha("Fila: 1.987 páginas");
            for (var i = 5; i < 25; i++) // os avisos que se multiplicam
            {
                var n = i - 5;
                var lugar = new Rect(40f + n % 5 * 370f + n / 5 * 24f, 70f + n / 5 * 220f + n % 5 * 12f, 390f, 210f);
                var j = _janelas[i] = new Janela(p, i % 2 == 0 ? "aviso_caos" : "aviso_serio", "IMPRESSORA", true, lugar, i, fogo);
                j.Linha("Sem ciano. (" + i + ")");
                j.Linha("Para imprimir em preto.");
            }
        }

        private void MontarBichos(Pecas p, VisualElement camada)
        {
            foreach (var (quem, _, linhas) in Personagem.Ler(p.elenco.text))
            {
                if (quem != "mimosa") continue;
                for (var i = 0; i < 4; i++)
                {
                    var lugar = _lugarDosBichos[i] = new VisualElement { pickingMode = PickingMode.Ignore, usageHints = UsageHints.DynamicTransform };
                    lugar.style.position = UnityEngine.UIElements.Position.Absolute;
                    camada.Add(lugar);
                    _bichos[i] = new Personagem(p, lugar, quem, linhas, Vector2.zero, i * 1.9f);
                }
            }
        }

        private void MontarIcones(Pecas p, VisualElement camada)
        {
            var nomes = new[] { "antivirus", "cooler", "clipe", "carimbo", "mudo", "cafe", "cookie", "previsao", "samambaia", "player", "sache", "temperatura", "calculadora", "planilha", "cadeira_7" };
            for (var i = 0; i < nomes.Length; i++)
            {
                var e = new VisualElement { usageHints = UsageHints.DynamicTransform };
                e.AddToClassList("icone");
                var glifo = p.Imagem(nomes[i] + "_normal", 0.6f);
                glifo.style.position = UnityEngine.UIElements.Position.Relative;
                e.Add(glifo);
                if (i < 12)
                {
                    var l = new Label(nomes[i] + ".exe") { pickingMode = PickingMode.Ignore };
                    l.AddToClassList("etiqueta");
                    l.style.backgroundImage = Background.FromSprite(p.Sprite("etiqueta_icone_normal"));
                    e.Add(l);
                    e.style.translate = new Translate(10f + i % 2 * 150f, 60f + i / 2 * 150f);
                }
                else _voando[i - 12] = e;
                camada.Add(e);
            }
        }

        // Um retângulo enorme com o furo no meio; fora dele, a borda da textura se estica. Tiras separadas deixam riscos claros nas emendas.
        private static VisualElement Lanterna(Pecas p)
        {
            const float furo = 640f, resto = 2200f, sobra = (resto * 2f / furo - 1f) / 2f;
            var tudo = new VisualElement { pickingMode = PickingMode.Ignore, usageHints = UsageHints.DynamicTransform };
            tudo.style.position = UnityEngine.UIElements.Position.Absolute;
            tudo.style.width = tudo.style.height = resto * 2f;
            tudo.style.left = tudo.style.top = -resto;
            tudo.generateVisualContent += c => Fogo.Quad(c.Allocate(4, 6, p.furo), 0, Vector2.zero, new Vector2(resto * 2f, 0f), new Vector2(resto * 2f, resto * 2f), new Vector2(0f, resto * 2f),
                new Rect(-sobra, -sobra, 1f + sobra * 2f, 1f + sobra * 2f), new Color32(255, 255, 255, 255));
            return tudo;
        }

        private static VisualElement MontarAtualizacao(Pecas p, VisualElement tela)
        {
            var veu = new VisualElement();
            veu.AddToClassList("camada");
            veu.AddToClassList("veu");
            tela.Add(veu);
            var j = new Janela(p, "uaindows_janela", "Uaindows", false, new Rect(460f, 220f, 1000f, 560f), 98, TipoDeFogo.Nenhum);
            j.Elemento.style.translate = new Translate(460f, 220f);
            j.Corpo.style.top = 130f;
            j.Corpo.style.left = 60f;
            j.Linha("Instalando a atualização 1 de 1.987.");
            j.Linha("Não desligue o computador, nem a esperança.");
            var trilho = new VisualElement();
            trilho.AddToClassList("trilho");
            trilho.style.width = 820f;
            trilho.style.marginTop = 60f;
            trilho.style.backgroundImage = Background.FromSprite(p.Sprite("uaindows_trilho"));
            var cheio = new VisualElement { usageHints = UsageHints.DynamicTransform };
            cheio.AddToClassList("cheio");
            cheio.style.width = 808f;
            cheio.style.transformOrigin = new TransformOrigin(0f, 0f);
            cheio.style.backgroundImage = Background.FromSprite(p.Sprite("uaindows_cheio"));
            trilho.Add(cheio);
            j.Corpo.Add(trilho);
            veu.Add(j.Elemento);
            return cheio;
        }

        public void Passar(float agora, float dt)
        {
            Cursor = new Vector2(960f + Mathf.Sin(agora * 0.9f) * 620f, 500f + Mathf.Sin(agora * 1.3f) * 330f);
            if (_danca) for (var i = 0; i < _janelas.Length; i++) _janelas[i].Dancar(agora);
            _malhaDeFogo?.Arder(agora);
            _ala?.Reagir(agora);
            for (var i = 0; i < 4; i++)
            {
                _lugarDosBichos[i].style.translate = new Translate(Mathf.Repeat(agora * (90f + i * 25f) + i * 520f, 2300f) - 200f, 420f + i * 170f);
                _bichos[i].Reagir(agora);
            }
            _figurinhas?.Cair(dt);
            for (var i = 0; i < 3; i++)
            {
                var t = Mathf.Repeat(agora * 0.8f + i * 0.33f, 1f);
                _voando[i].style.translate = new Translate(t * 1900f, 700f - i * 120f - Mathf.Sin(t * Mathf.PI) * 420f);
                _voando[i].style.rotate = new Rotate(agora * 500f);
            }
            if (_lanterna != null) _lanterna.style.translate = new Translate(Cursor.x, Cursor.y);
            _escuroPintado?.Mover(Cursor);
            _travamento.style.scale = new Scale(new Vector2(Mathf.Repeat(agora * 0.05f, 1f), 1f));
            if (_andamento != null) _andamento.style.scale = new Scale(new Vector2(Mathf.Repeat(agora * 0.12f, 1f), 1f));
            var minuto = (int)(agora / 1.11f); // 600 s de partida são 540 minutos de expediente
            if (minuto == _minuto) return;
            _minuto = minuto; // texto novo: a única memória que a cena pode criar
            _relogio.text = $"SEXTA {9 + minuto / 60 % 9:00}:{minuto % 60:00}";
            _porcento.text = minuto % 100 + "%";
        }

        public static int Contar(VisualElement e)
        {
            var n = 1;
            foreach (var f in e.Children()) n += Contar(f);
            return n;
        }
    }

    /// <summary>A tela apagada como no protótipo: três camadas de Painter2D com furo, refeitas a cada quadro.</summary>
    public sealed class EscuroPintado : VisualElement
    {
        private Vector2 _centro;

        public EscuroPintado()
        {
            pickingMode = PickingMode.Ignore;
            this.StretchToParentSize();
            generateVisualContent += Desenhar;
        }

        public void Mover(Vector2 centro) { _centro = centro; MarkDirtyRepaint(); }

        private void Desenhar(MeshGenerationContext contexto)
        {
            var p = contexto.painter2D;
            p.fillColor = new Color(0f, 0f, 0f, 0.6f);
            for (var i = 0; i < 3; i++)
            {
                var raio = 200f * (1f + i * 0.13f);
                p.BeginPath();
                p.MoveTo(new Vector2(-400f, -400f));
                p.LineTo(new Vector2(2320f, -400f));
                p.LineTo(new Vector2(2320f, 1480f));
                p.LineTo(new Vector2(-400f, 1480f));
                p.ClosePath();
                p.MoveTo(_centro + new Vector2(raio, 0f));
                p.Arc(_centro, raio, 0f, 360f);
                p.ClosePath();
                p.Fill(FillRule.OddEven);
            }
        }
    }
}
