using System;
using System.Collections.Generic;
using System.Linq;
using Arremesso.Regras;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Arremesso.Tela
{
    /// <summary>
    /// Protótipo descartável: a tela do computador, montada por código em 1920x1080.
    /// As regras ficam em <see cref="Sexta"/>. Aqui, só mão, desenho e aviso.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed partial class TelaDoComputador : MonoBehaviour
    {
        // Números de sensação, para ajustar no teste. Medidas em pixels da tela de referência.
        const float LimiarDoArremesso = 900f;      // px/s: abaixo é uso, acima é arremesso
        const float JanelaDaVelocidade = 0.08f;    // s: quanto do passado recente conta ao soltar
        const float ImpulsoDoArremesso = 1.15f;
        const float VelocidadeMaxima = 4500f;
        const float VelocidadeMinimaDoVoo = 160f;
        const float AtritoDoVoo = 1.3f;            // por segundo
        const float Quique = 0.7f;
        const float DuracaoMaximaDoVoo = 2.2f;
        const float RaioDoIcone = 34f;             // colisão, um pouco menor que o desenho
        const float DuracaoDaVolta = 0.3f;
        const float DuracaoDoRicochete = 0.22f;
        const float SegundosPorAviso = 2.2f;
        const float SegundosPorConquista = 3.5f;
        const float TempoAcelerado = 8f;

        static readonly Vector2 Tamanho = new(1920f, 1080f);

        // Memória da sessão.
        readonly Conquistas _conquistas = new();
        int _sextasJogadas;

        Sexta _sexta;
        VisualElement _raiz, _palco, _areaDeJanelas, _camadaDePopups, _camadaDePecas, _camadaDeIcones, _camadaDeEfeitos, _bateria, _trilhoCheio, _falha;
        Label _aviso, _relogio, _textoDaBateria, _porcentagem, _painel;
        readonly List<Janela> _janelas = new(); // a última está na frente
        readonly Queue<string> _filaDeAvisos = new();
        readonly Queue<Conquista> _filaDeConquistas = new();
        VisualElement _avisoDeConquista;
        float _avisoAte, _conquistaAte, _falhaAte, _aceleracao = 1f;
        System.Random _sorte;

        // Dados do teste, da sexta atual.
        float _primeiroArremesso;
        int _usosCertos, _usosSemEfeito;

        void OnEnable()
        {
            _raiz = GetComponent<UIDocument>().rootVisualElement;
            _raiz.AddToClassList("raiz");
            _palco = new VisualElement();
            _palco.AddToClassList("palco");
            _raiz.Add(_palco);
            LigarPonteiro();
            _conquistas.Ganhou += AoGanhar;
            PrepararRoteiro();
            Recomecar();
        }

        void OnDisable() => _conquistas.Ganhou -= AoGanhar;

        void AoGanhar(Conquista c)
        {
            Debug.Log($"CONQUISTA {c.Id}");
            // "Foi sem querer" só aparece na tela de fim: o nome influenciaria a resposta no teste com pessoas.
            if (c.Id != "primeiro-arremesso") _filaDeConquistas.Enqueue(c);
        }

        void Recomecar()
        {
            RegistrarDados();
            _dadosRegistrados = false;
            _sextasJogadas++;
            int semente = _roteiro ? _sextasJogadas : Environment.TickCount;
            _sorte = new System.Random(semente);
            _sexta = new Sexta(semente, _conquistas.FinaisVistos);
            _sexta.Avisou += AoAvisar;
            _primeiroArremesso = -1f;
            _usosCertos = _usosSemEfeito = 0;
            _filaDeAvisos.Clear();
            _avisoAte = 0f;
            Montar();
            AoAvisar("O e-mail para o Seu Geraldão sai às 18h.");
            Debug.Log($"SEXTA {_sextasJogadas} semente {semente}");
        }

        void Montar()
        {
            LargarTudo();
            _palco.Clear();
            _janelas.Clear();

            _palco.Add(new Label("Trem Bão Soluções Integradas Ltda.") { name = "papel", pickingMode = PickingMode.Ignore });
            _palco.Q("papel").AddToClassList("papel-de-parede");
            _areaDeJanelas = Camada();
            MontarJanelas();
            _camadaDePopups = Camada();
            MontarBarra();
            _camadaDePecas = Camada();
            _camadaDeIcones = Camada();
            MontarIcones();
            _camadaDePecas.Add(_chefe = NovoChefe());
            _palco.Add(_escuro = new Escuro());
            MontarAvisos();
            _camadaDeEfeitos = Camada();
            _camadaDeEfeitos.Add(_mira = new Mira());
            _miraRotulo = new Label { pickingMode = PickingMode.Ignore };
            _miraRotulo.AddToClassList("mira-rotulo");
            _miraRotulo.style.display = DisplayStyle.None;
            _camadaDeEfeitos.Add(_miraRotulo);
            _falha = Camada();
            _falha.AddToClassList("falha");
            _falha.style.display = DisplayStyle.None;
            _painel = new Label { pickingMode = PickingMode.Ignore };
            _painel.AddToClassList("painel");
            _painel.style.display = _painelAberto ? DisplayStyle.Flex : DisplayStyle.None;
            _palco.Add(_painel);
            LimparCaos();
            MontarFim();
            _camadaDeConquistas = Camada();
            _avisoDeConquista = null;
            if (_roteiro) _palco.Add(_setaDoRoteiro);
        }

        VisualElement _camadaDeConquistas;
        bool _painelAberto;

        VisualElement Camada()
        {
            var camada = new VisualElement { pickingMode = PickingMode.Ignore };
            camada.AddToClassList("camada");
            _palco.Add(camada);
            return camada;
        }

        void MontarJanelas()
        {
            MontarEmail(NovaJanela(Alvo.Email, "E-mail para o chefe", new Rect(580, 84, 810, 630)));
            var gravador = NovaJanela(Alvo.Gravador, "Gravador de CD", new Rect(160, 84, 390, 270));
            gravador.Corpo.Add(Texto("Gravador de CD.\nPronto para queimar.", "aparelho"));
            var impressora = NovaJanela(Alvo.Impressora, "Impressora", new Rect(160, 374, 390, 270));
            impressora.Corpo.Add(Texto("Fila de impressão:\n1 página.", "aparelho"));
            MontarCamera(NovaJanela(Alvo.Camera, "Câmera da ala", new Rect(160, 664, 390, 330)));
            var chat = NovaJanela(Alvo.Chat, "Chat da ala", new Rect(1420, 84, 480, 740));
            chat.Corpo.AddToClassList("conversa");
            _chat = chat.Corpo;
        }

        Janela NovaJanela(Alvo alvo, string nome, Rect lugar)
        {
            var janela = new Janela(alvo, nome, lugar);
            _janelas.Add(janela);
            _areaDeJanelas.Add(janela.Elemento);
            janela.Titulo.RegisterCallback<PointerDownEvent>(e => PegarJanela(janela, e));
            janela.Atualizar(0f, false);
            return janela;
        }

        Janela JanelaDe(Alvo alvo) => _janelas.First(j => j.Alvo == alvo);

        void MontarBarra()
        {
            var barra = new VisualElement();
            barra.AddToClassList("barra");
            barra.Add(new Label("Travamento"));
            var trilho = new VisualElement();
            trilho.AddToClassList("trilho");
            _trilhoCheio = new VisualElement();
            _trilhoCheio.AddToClassList("cheio");
            trilho.Add(_trilhoCheio);
            barra.Add(trilho);
            barra.Add(_porcentagem = new Label());
            var vago = new VisualElement();
            vago.AddToClassList("vago");
            barra.Add(vago);
            barra.Add(_relogio = new Label());
            _relogio.AddToClassList("relogio");
            _bateria = new VisualElement();
            _bateria.AddToClassList("bateria");
            _bateria.Add(_textoDaBateria = new Label());
            barra.Add(_bateria);
            _palco.Add(barra);
        }

        void MontarAvisos()
        {
            var linha = new VisualElement { pickingMode = PickingMode.Ignore };
            linha.AddToClassList("avisos");
            linha.Add(_aviso = Texto("", "aviso"));
            _palco.Add(linha);
        }

        static Label Texto(string texto, string classe)
        {
            var rotulo = new Label(texto) { pickingMode = PickingMode.Ignore };
            rotulo.AddToClassList(classe);
            return rotulo;
        }

        void AoAvisar(string aviso)
        {
            // Muita coisa de uma vez: os avisos velhos perdem a vez, para a linha não ficar atrasada.
            while (_filaDeAvisos.Count >= 3) _filaDeAvisos.Dequeue();
            _filaDeAvisos.Enqueue(aviso);
            ComentarAviso(aviso);
        }

        void Update()
        {
            LerTeclado();
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            if (_sexta.Fim == Fim.EmAndamento)
            {
                _sexta.Passar(dt * _aceleracao);
                _conquistas.Conferir(_sexta);
            }
            AtualizarMao();
            AtualizarIcones(dt);
            AtualizarCaos(dt);
            AtualizarConversa();
            AtualizarBarra();
            if (_sexta.Fim != Fim.EmAndamento && !_fimAberto) AbrirFim();
        }

        void AtualizarBarra()
        {
            float agora = Time.unscaledTime;
            _relogio.text = _sexta.Relogio;
            float t = _sexta.Travamento;
            _porcentagem.text = $"{t:0}%";
            _trilhoCheio.style.width = Length.Percent(t);
            _trilhoCheio.EnableInClassList("medio", t >= 40f && t < 75f);
            _trilhoCheio.EnableInClassList("alto", t >= 75f);
            bool apagada = _sexta.CaosAbertos.Contains(Caos.TelaApagada);
            _bateria.EnableInClassList("vazia", apagada);
            _textoDaBateria.text = apagada ? "Bateria: café" : "Bateria 100%";

            if (agora >= _avisoAte && _filaDeAvisos.Count > 0)
            {
                _aviso.text = _filaDeAvisos.Dequeue();
                _avisoAte = agora + SegundosPorAviso;
            }
            _falha.style.display = agora < _falhaAte && (int)(agora * 14f) % 2 == 0 ? DisplayStyle.Flex : DisplayStyle.None;
            MostrarConquista(agora);

            if (_painelAberto)
                _painel.text = $"velocidade agora {VelocidadeDaMao().magnitude:0}  ao soltar {_ultimaVelocidade:0}  limiar {LimiarDoArremesso:0} px/s\n" +
                    $"tempo {_sexta.Tempo:0}s de {Sexta.Duracao:0}  x{_aceleracao:0}  travamento {t:0.0}  pico {_sexta.PicoDoTravamento:0}\n" +
                    $"caos [{string.Join(", ", _sexta.CaosAbertos)}]  fogo [{string.Join(", ", _sexta.EmChamas)}]\n" +
                    $"arremessos {_sexta.Arremessos}  acertos {_sexta.Acertos}  buracos {_sexta.Buracos}/{_sexta.Palavras.Count}  chefe {_sexta.PuxaoDoChefe:P0}";
        }

        void MostrarConquista(float agora)
        {
            if (_avisoDeConquista != null && agora >= _conquistaAte)
            {
                var velho = _avisoDeConquista;
                _avisoDeConquista = null;
                velho.AddToClassList("fora");
                velho.schedule.Execute(velho.RemoveFromHierarchy).StartingIn(400);
                _conquistaAte = agora + 0.45f;
            }
            if (_avisoDeConquista != null || agora < _conquistaAte || _filaDeConquistas.Count == 0) return;
            var c = _filaDeConquistas.Dequeue();
            bool rara = c.Raridade >= Raridade.Rara;
            var cartao = new VisualElement { pickingMode = PickingMode.Ignore };
            cartao.AddToClassList("conquista");
            cartao.EnableInClassList("rara", rara);
            cartao.AddToClassList("fora");
            cartao.Add(Texto(c.Raridade switch
            {
                Raridade.MuitoRara => "*** CONQUISTA MUITO RARA ***",
                Raridade.Rara => "** CONQUISTA RARA **",
                _ => "Conquista"
            }, "conquista-selo"));
            cartao.Add(Texto(c.Nome, "conquista-nome"));
            cartao.Add(Texto(c.Como, "conquista-como"));
            _camadaDeConquistas.Add(cartao);
            cartao.schedule.Execute(() => cartao.RemoveFromClassList("fora")).StartingIn(30);
            _avisoDeConquista = cartao;
            _conquistaAte = agora + SegundosPorConquista;
        }

        void LerTeclado()
        {
            var teclado = Keyboard.current;
            if (teclado == null) return;
            if (teclado.f1Key.wasPressedThisFrame) AlternarPainel();
            if (teclado.f2Key.wasPressedThisFrame && !_roteiro) _aceleracao = _aceleracao > 1f ? 1f : TempoAcelerado;
            if (teclado.f5Key.wasPressedThisFrame && !_roteiro) Recomecar();
            if (teclado.escapeKey.wasPressedThisFrame) Application.Quit();
        }

        void AlternarPainel()
        {
            _painelAberto = !_painelAberto;
            _painel.style.display = _painelAberto ? DisplayStyle.Flex : DisplayStyle.None;
        }

        void Flutuar(string texto, Vector2 onde, bool? bom)
        {
            var rotulo = Texto(texto, "flutuante");
            if (bom.HasValue) rotulo.AddToClassList(bom.Value ? "bom" : "ruim");
            float x = Mathf.Clamp(onde.x - 300f, 0f, Tamanho.x - 600f), y = Mathf.Clamp(onde.y - 90f, 90f, Tamanho.y - 140f);
            float nasceu = Time.unscaledTime;
            rotulo.style.translate = new Translate(x, y);
            _camadaDeEfeitos.Add(rotulo);
            rotulo.schedule.Execute(() =>
            {
                float idade = Time.unscaledTime - nasceu;
                rotulo.style.translate = new Translate(x, y - 60f * idade);
                rotulo.style.opacity = Mathf.Clamp01(2.4f - 2f * idade);
                if (idade > 1.2f) rotulo.RemoveFromHierarchy();
            }).Every(16).Until(() => rotulo.parent == null);
        }
    }
}
