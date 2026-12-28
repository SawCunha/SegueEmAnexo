using System.Collections.Generic;
using System.Linq;
using Arremesso.Regras;
using UnityEngine;
using UnityEngine.UIElements;

namespace Arremesso.Tela
{
    /// <summary>A chama da tela apagada, o jogo ao vivo em espera e os três caos do feriado.</summary>
    public sealed partial class TelaDoComputador
    {
        const float LuzDoCursor = 190f, LuzDaLanterna = 250f, LuzDaChamaSolta = 80f;
        const float AlturaDoChao = 985f;
        static readonly Vector2 LugarDaChama = new(980f, 850f);

        Objeto _chama;
        VisualElement _prova, _webcam;
        readonly List<VisualElement> _figuras = new();
        int _quedasNaTela;

        void MontarFeriado()
        {
            _quedasNaTela = 0;
            NovoIcone(Icone.Chama, "Chama", "CHAMA", new Color(0.95f, 0.45f, 0.05f));
            _chama = _objetos[^1];
            _chama.Casa = _chama.Pos = LugarDaChama;
            _chama.Elemento.style.display = DisplayStyle.None;
            Desenhar(_chama);

            _figuras.Clear();
            _prova = NovoPedido("Verificação", new Rect(640f, 190f, 620f, 400f), "Prove que você é gente.\nClique nos pães de queijo.");
            var grade = new VisualElement();
            grade.AddToClassList("prova-grade");
            for (int i = 0; i < Sexta.Prova.Count; i++)
            {
                int figura = i;
                var quadro = new VisualElement();
                quadro.AddToClassList("prova-figura");
                quadro.Add(new Label(Sexta.Prova[i]) { pickingMode = PickingMode.Ignore });
                quadro.RegisterCallback<PointerDownEvent>(_ => { _sexta.Marcar(figura); _conquistas.Conferir(_sexta); });
                _figuras.Add(quadro);
                grade.Add(quadro);
            }
            _prova.Add(grade);

            _webcam = NovoPedido("Webcam", new Rect(860f, 420f, 520f, 420f), "Tire uma selfie.");
            var imagem = new VisualElement { pickingMode = PickingMode.Ignore };
            imagem.AddToClassList("webcam-imagem");
            var encosto = new VisualElement { pickingMode = PickingMode.Ignore };
            encosto.AddToClassList("cadeira-encosto");
            var assento = new VisualElement { pickingMode = PickingMode.Ignore };
            assento.AddToClassList("cadeira-assento");
            imagem.Add(encosto);
            imagem.Add(assento);
            _webcam.Add(imagem);
            var enviar = new Button(() => { _sexta.EnviarSelfie(); _conquistas.Conferir(_sexta); }) { name = "enviar", text = "Enviar" };
            enviar.AddToClassList("fim-botao");
            _webcam.Add(enviar);
        }

        VisualElement NovoPedido(string titulo, Rect lugar, string texto)
        {
            var pedido = new VisualElement();
            pedido.AddToClassList("pedido");
            (pedido.style.left, pedido.style.top) = (lugar.x, lugar.y);
            (pedido.style.width, pedido.style.height) = (lugar.width, lugar.height);
            pedido.Add(Texto(titulo, "pedido-titulo"));
            pedido.Add(Texto(texto, "pedido-texto"));
            pedido.style.display = DisplayStyle.None;
            _camadaDePopups.Add(pedido);
            return pedido;
        }

        void AtualizarFeriado()
        {
            var caos = _sexta.CaosAbertos;
            Mostrar(_prova, caos.Contains(Caos.ProvaDeGente));
            Mostrar(_webcam, caos.Contains(Caos.Webcam));
            for (int i = 0; i < _figuras.Count; i++) _figuras[i].EnableInClassList("marcada", _sexta.Marcados.Contains(i));

            Mostrar(_chama.Elemento, _sexta.Escura);
            var luz = _sexta.LanternaAcesa || _iconeNaMao == _chama ? LuzDaLanterna : LuzDaChamaSolta;
            _escuro.Apagar(_sexta.Escura, _ponteiro, LuzDoCursor, _chama.Pos, luz);

            var player = _objetos.First(o => o.Tipo == Icone.Player);
            bool espera = _sexta.EsperaDoPlayer > 0f;
            player.Elemento.EnableInClassList("em-espera", espera);
            player.Rotulo.text = espera ? $"volta em {Mathf.CeilToInt(_sexta.EsperaDoPlayer)} s" : player.Nome;

            if (_sexta.Quedas == _quedasNaTela) return;
            _quedasNaTela = _sexta.Quedas;
            foreach (var o in _objetos.Where(o => o.Estado == Estado.Caindo && !_sexta.Caindo.Contains(o.Tipo)))
            {
                Flutuar("caiu!", o.Pos, false);
                Voltar(o);
            }
        }

        static void Mostrar(VisualElement e, bool sim) => e.style.display = sim ? DisplayStyle.Flex : DisplayStyle.None;

        void Cair(Objeto o)
        {
            float queda = _sexta.Queda(o.Tipo);
            // Primeiro balança, depois despenca, saindo da coluna para não se esconder nos outros.
            o.Pos = new Vector2(o.Casa.x + 120f * Mathf.Sqrt(queda) + Mathf.Sin(queda * 40f) * 6f, Mathf.Lerp(o.Casa.y, AlturaDoChao, queda * queda));
            o.Giro = Mathf.Sin(queda * 40f) * 14f;
        }
    }
}
