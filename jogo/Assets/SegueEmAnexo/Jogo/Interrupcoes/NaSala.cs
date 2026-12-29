using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    // As que se veem na câmera da ala, em unidades da cena de 1220x540. A reação das pessoas é regra da ala, em camera.json.

    /// <summary>A porta abre, alguém põe a cabeça para dentro, olha e fecha. Se quem espia já está na sala, a regra nem a chama.</summary>
    internal sealed class EspiaNaPorta : Desenho
    {
        private const float Abre = 0.3f, Entra = 0.55f, Fora = -118f, Dentro = 58f;
        private static readonly Chaves
            // Para os lados e, por fim, para você.
            OlharX = new Chaves((0f, 0f, Curva.Parada), (1.1f, 0f, Curva.VaiEVem), (1.25f, -1f, Curva.Parada), (1.8f, -1f, Curva.VaiEVem), (2f, 1f, Curva.Parada), (2.5f, 1f, Curva.VaiEVem), (2.65f, 0f, Curva.Parada)),
            Cabeca = new Chaves((0f, 0f, Curva.Parada), (1.1f, 0f, Curva.VaiEVem), (1.3f, -7f, Curva.Parada), (1.8f, -7f, Curva.VaiEVem), (2.05f, 6f, Curva.Parada), (2.5f, 6f, Curva.VaiEVem), (2.7f, 0f, Curva.Parada), (2.95f, 0f, Curva.Saida), (3.1f, 8f, Curva.VaiEVem), (3.35f, 0f, Curva.Parada));

        private readonly CameraDaAla _camera;
        private readonly VisualElement _vao, _pessoa, _cabeca, _pupilas;
        private readonly Vector2 _lugarDasPupilas;
        private bool _fechou;

        public EspiaNaPorta(DesenhoDaInterrupcao dados, Palco palco)
        {
            _camera = palco.Raiz.Q<CameraDaAla>();
            var fundo = _camera.Cena.Q("vao");
            _vao = ImagemDaAla.No("espia", false);
            _vao.style.left = 1072f;
            _vao.style.top = 86f;
            _vao.style.width = 126f;
            _vao.style.height = 312f;
            _vao.style.overflow = Overflow.Hidden;
            _camera.Cena.Add(_vao);
            _vao.PlaceInFront(fundo);
            _pessoa = PecasDasInterrupcoes.No(_vao);
            var pecas = PecasDaAla.Ler(Textos.LerArquivo("Ala/pecas"));
            var quem = dados.Pecas[0];
            Montar(pecas, DadosDaCamera.Ler(Textos.LerArquivo("Dados/camera")).Poses[Pessoa(quem)]["tela"], quem);
            _cabeca = _pessoa.Q("cabeca");
            _pupilas = _pessoa.Q("pupilas");
            foreach (var lugar in pecas.Elenco[quem].Ordem)
                if (lugar.Lugar == "pupilas") _lugarDasPupilas = new Vector2(lugar.Pos[0], lugar.Pos[1]);
        }

        private static Pessoa Pessoa(string id)
        {
            for (var i = 0; i < Ala.Quantos; i++)
                if (Ala.IdDe((Pessoa)i) == id) return (Pessoa)i;
            throw new InvalidOperationException($"interrupcoes.json: ninguém se chama \"{id}\".");
        }

        // Parado numa pose só: cada peça entra dentro do pai dela, e a cabeça leva o rosto junto. Serve a quem tem o pai antes dos filhos na ordem.
        private void Montar(PecasDaAla pecas, PoseDaAla pose, string quem)
        {
            foreach (var lugar in pecas.Elenco[quem].Ordem)
            {
                var nome = pose.Pecas != null && pose.Pecas.TryGetValue(lugar.Lugar, out var trocada) ? trocada : lugar.Inicial;
                var no = ImagemDaAla.No(lugar.Lugar, true);
                no.Mover(lugar.Pos[0], lugar.Pos[1]);
                (lugar.Pai == null ? _pessoa : _pessoa.Q(lugar.Pai)).Add(no);
                if (nome == null) continue;
                var imagem = ImagemDaAla.Peca(pecas, quem, nome);
                no.Add(imagem);
                if (lugar.Lugar != "olhos" && lugar.Lugar != "pupilas") _camera.Escurecer(imagem);
            }
        }

        public override void Comecar(Sexta sexta, Interrupcao qual)
        {
            _fechou = false;
            _vao.Aparecer(true);
        }

        public override void Desenhar(float t, float dt)
        {
            var sai = Dura - 1.25f;
            var fecha = Dura - 0.75f;
            _camera.PortaEspiada = t >= Abre && t < fecha;
            if (t >= fecha + 0.22f && !_fechou)
            {
                _fechou = true;
                _camera.BalancarOQuadro();
            }
            var dentro = Presenca(t, Entra, 0.45f, sai);
            _pessoa.Mover(Mathf.LerpUnclamped(Fora, Dentro, dentro), 366f);
            _pessoa.Girar(Opcoes.MenosMovimento ? 5f : 5f + 9f * (1f - Mathf.Clamp01(dentro)));
            _cabeca.Girar(Opcoes.MenosMovimento ? 0f : Cabeca.Em(t));
            _pupilas.Mover(_lugarDasPupilas.x + 7f * OlharX.Em(t), _lugarDasPupilas.y);
        }

        public override void Sumir()
        {
            _camera.PortaEspiada = false;
            _vao.Aparecer(false);
        }
    }

    /// <summary>A luz do elevador acende, a porta abre, não sai ninguém. O elevador fica na sala o tempo todo.</summary>
    internal sealed class ElevadorDaSala : Desenho
    {
        private const float X = 890f, Chao = 398f, Tamanho = 0.92f;
        private readonly VisualElement _luz, _esquerda, _direita;

        public ElevadorDaSala(Palco palco)
        {
            var camera = palco.Raiz.Q<CameraDaAla>();
            var raiz = PecasDasInterrupcoes.No(camera.Cena, X, Chao);
            raiz.name = "elevador";
            raiz.Escalar(Tamanho, Tamanho);
            raiz.PlaceBehind(camera.Cena.Q("vao"));
            camera.Escurecer(palco.Pecas.Imagem("elevador_vao", raiz));
            _esquerda = Folha(-1f);
            _direita = Folha(1f);
            var placa = PecasDasInterrupcoes.No(raiz, 0f, -284f);
            camera.Escurecer(palco.Pecas.Imagem("elevador_placa", placa));
            _luz = PecasDasInterrupcoes.No(placa);
            palco.Pecas.Imagem("elevador_luz", _luz); // esta não escurece: é luz

            // Presa pelo lado de fora: encolher é abrir.
            VisualElement Folha(float lado)
            {
                var folha = PecasDasInterrupcoes.No(raiz, 60f * lado);
                folha.Escalar(lado, 1f);
                camera.Escurecer(palco.Pecas.Imagem("elevador_folha", PecasDasInterrupcoes.No(folha, -60f)));
                return folha;
            }
        }

        public override void Comecar(Sexta sexta, Interrupcao qual) { }

        public override void Desenhar(float t, float dt)
        {
            var luz = Presenca(t, 0.2f, 0.3f, Dura - 0.6f);
            _luz.Escalar(luz, luz);
            // Emperra um pouco antes de abrir.
            var abre = Animacao.VaiEVem(Animacao.Salto(Animacao.Parte(t, 1.05f, 0.45f))) + (t < 1.05f && !Opcoes.MenosMovimento ? 0.07f * Mathf.Sin(Mathf.PI * Animacao.Parte(t, 0.8f, 0.2f)) : 0f);
            var fecha = Animacao.VaiEVem(Animacao.Salto(Animacao.Parte(t, Dura - 1.45f, 0.45f)));
            Abrir(t < 1.05f && Opcoes.MenosMovimento ? 0f : abre - (t < Dura - 1.45f ? 0f : fecha));
        }

        private void Abrir(float quanto)
        {
            var largura = 1f - 0.86f * Mathf.Clamp01(quanto);
            _esquerda.Escalar(-largura, 1f);
            _direita.Escalar(largura, 1f);
        }

        public override void Sumir()
        {
            Abrir(0f);
            _luz.Aparecer(false);
        }
    }

    /// <summary>A luz da sala falha duas vezes. Cai de repente e volta devagar, para não piscar; com "Menos clarão", só fica mais escuro um instante.</summary>
    internal sealed class LuzDaSala : Desenho
    {
        private static readonly Chaves
            Falha = new Chaves((0f, 0f, Curva.Saida), (0.1f, 0.86f, Curva.Parada), (0.35f, 0.86f, Curva.VaiEVem), (0.8f, 0.12f, Curva.Parada), (1.05f, 0.12f, Curva.Saida), (1.15f, 0.93f, Curva.Parada), (1.45f, 0.93f, Curva.VaiEVem), (1.95f, 0f, Curva.Parada)),
            Mansa = new Chaves((0f, 0f, Curva.VaiEVem), (0.7f, 0.42f, Curva.Parada), (1.2f, 0.42f, Curva.VaiEVem), (1.95f, 0f, Curva.Parada));

        private readonly CameraDaAla _camera;

        public LuzDaSala(Palco palco) => _camera = palco.Raiz.Q<CameraDaAla>();

        public override void Comecar(Sexta sexta, Interrupcao qual) { }
        public override void Desenhar(float t, float dt) => _camera.Penumbra = (Opcoes.MenosClarao ? Mansa : Falha).Em(t * 2f / Dura);
        public override void Sumir() => _camera.Penumbra = 0f;
    }
}
