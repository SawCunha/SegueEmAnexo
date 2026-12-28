using System;
using System.Collections.Generic;
using System.Linq;
using Arremesso.Regras;
using UnityEngine;
using UnityEngine.UIElements;

namespace Arremesso.Tela
{
    /// <summary>O verbo: segurar, arrastar, soltar com calma ou arremessar.</summary>
    public sealed partial class TelaDoComputador
    {
        enum Estado { EmCasa, NaMao, Voando, Ricochete, Voltando, Caindo }

        sealed class Objeto
        {
            public Icone Tipo;
            public string Nome;
            public VisualElement Elemento, Glifo;
            public Label Rotulo;
            public Vector2 Casa, Pos, Velocidade, VoltaDe;
            public Estado Estado;
            public float Tempo, Giro;
            public bool Quicou;
            // Arremesso ainda sem linha no log: o alvo só se sabe quando o voo acaba.
            public bool FaltaRegistrar;
            public float SoltoEm, SoltoA;
        }

        const float MetadeDaLargura = 70f, CentroDoGlifo = 39f;

        readonly List<Objeto> _objetos = new();
        readonly List<(float quando, Vector2 onde)> _rastro = new();
        Mira _mira;
        Label _miraRotulo;
        Vector2 _ponteiro, _pega;
        float _ultimaVelocidade;
        int _idDoPonteiro = -1;
        // O que está na mão: no máximo um dos três.
        Objeto _iconeNaMao;
        Janela _janelaNaMao;
        bool _pecaNaMao;

        void LigarPonteiro()
        {
            // No roteiro, o mouse de verdade não atrapalha.
            _palco.RegisterCallback<PointerDownEvent>(Filtrar, TrickleDown.TrickleDown);
            _palco.RegisterCallback<PointerUpEvent>(Filtrar, TrickleDown.TrickleDown);
            _palco.RegisterCallback<PointerMoveEvent>(Filtrar, TrickleDown.TrickleDown);
            // No palco, e não na raiz: com o ponteiro capturado, só quem capturou recebe o movimento.
            _palco.RegisterCallback<PointerMoveEvent>(e => Mover(e.position), TrickleDown.TrickleDown);
            _palco.RegisterCallback<PointerUpEvent>(AoSoltar);
            _palco.RegisterCallback<PointerCaptureOutEvent>(_ => LargarTudo());
        }

        void Filtrar(EventBase e)
        {
            if (_roteiro && !_eventoDoRoteiro) e.StopImmediatePropagation();
        }

        void MontarIcones()
        {
            _objetos.Clear();
            NovoIcone(Icone.Bombeirim, "Bombeirim", "ANTI\nVÍRUS", new Color(0.78f, 0.16f, 0.14f));
            NovoIcone(Icone.Cooler, "Cooler", "COOL", new Color(0.12f, 0.5f, 0.66f));
            NovoIcone(Icone.Clipe, "Clipe", "CLIPE", new Color(0.42f, 0.44f, 0.5f));
            NovoIcone(Icone.Mudo, "Botão Mudo", "MUDO", new Color(0.36f, 0.24f, 0.56f));
            NovoIcone(Icone.Calculadora, "Calculadora", "1+1=3", new Color(0.24f, 0.28f, 0.34f));
            NovoIcone(Icone.Player, "Jogo ao vivo", "HEXA", new Color(0.1f, 0.5f, 0.24f));
            NovoIcone(Icone.Cafe, "cafe.exe", "CAFÉ", new Color(0.42f, 0.25f, 0.12f));
            NovoIcone(Icone.Temperatura, "Temperatura", "EL/LA", new Color(0.8f, 0.42f, 0.08f));
        }

        void NovoIcone(Icone tipo, string nome, string glifo, Color cor)
        {
            var o = new Objeto { Tipo = tipo, Nome = nome, Casa = new Vector2(76f, 52f + _objetos.Count * 122f) };
            o.Pos = o.Casa;
            o.Elemento = new VisualElement { name = "icone-" + tipo };
            o.Elemento.AddToClassList("icone");
            o.Glifo = new VisualElement { pickingMode = PickingMode.Ignore };
            o.Glifo.AddToClassList("glifo");
            o.Glifo.style.backgroundColor = cor;
            var texto = new Label(glifo) { pickingMode = PickingMode.Ignore };
            texto.style.unityTextAlign = TextAnchor.MiddleCenter;
            o.Glifo.Add(texto);
            o.Elemento.Add(o.Glifo);
            o.Elemento.Add(o.Rotulo = Texto(nome, "icone-nome"));
            o.Elemento.RegisterCallback<PointerDownEvent>(e => PegarIcone(o, e));
            _objetos.Add(o);
            _camadaDeIcones.Add(o.Elemento);
            Desenhar(o);
        }

        bool Pegar(PointerDownEvent e)
        {
            if (e.button != 0 || _idDoPonteiro >= 0 || _sexta.Fim != Fim.EmAndamento) return false;
            _idDoPonteiro = e.pointerId;
            _palco.CapturePointer(e.pointerId);
            _ponteiro = _palco.WorldToLocal((Vector2)e.position);
            _rastro.Clear();
            Rastrear();
            e.StopPropagation();
            return true;
        }

        // Dá para pegar no ar também: um ícone voando ou voltando continua sendo um ícone.
        void PegarIcone(Objeto o, PointerDownEvent e)
        {
            if (!Pegar(e)) return;
            RegistrarVoo(o, Alvo.Nenhum); // pego no ar
            _iconeNaMao = o;
            _sexta.Segurar(o.Tipo);
            _pega = o.Pos - _ponteiro;
            o.Estado = Estado.NaMao;
            o.Giro = 0f;
            o.Elemento.RemoveFromClassList("voando");
            o.Elemento.AddToClassList("na-mao");
            o.Elemento.BringToFront();
            SegurarIcone();
        }

        void PegarJanela(Janela janela, PointerDownEvent e)
        {
            if (!Pegar(e)) return;
            _janelaNaMao = janela;
            _pega = janela.Pos - _ponteiro;
            // O e-mail fica sempre ao fundo.
            if (janela.Alvo == Alvo.Email) return;
            _janelas.Remove(janela);
            _janelas.Add(janela);
            janela.Elemento.BringToFront();
        }

        void PegarPeca(PointerDownEvent e)
        {
            if (!Pegar(e)) return;
            _pecaNaMao = true;
            _pega = _posDaPeca - _ponteiro;
        }

        void Mover(Vector2 noPainel)
        {
            _ponteiro = _palco.WorldToLocal(noPainel);
            // Registra na hora: com poucos quadros por segundo, esperar o Update faz a mão parada parecer em movimento.
            if (_idDoPonteiro >= 0) Rastrear();
            if (_iconeNaMao != null) SegurarIcone();
            if (_janelaNaMao != null)
            {
                var p = _ponteiro + _pega;
                _janelaNaMao.Pos = new Vector2(Mathf.Clamp(p.x, -200f, Tamanho.x - 200f), Mathf.Clamp(p.y, 74f, Tamanho.y - 110f));
            }
            if (_pecaNaMao) _posDaPeca = _ponteiro + _pega;
        }

        void AoSoltar(PointerUpEvent e)
        {
            if (e.pointerId != _idDoPonteiro) return;
            Mover(e.position);
            var (icone, peca) = (_iconeNaMao, _pecaNaMao);
            var velocidade = VelocidadeDaMao();
            LargarMao();
            if (icone != null)
            {
                _ultimaVelocidade = velocidade.magnitude;
                if (_ultimaVelocidade >= LimiarDoArremesso) Arremessar(icone, velocidade);
                else SoltarComCalma(icone);
            }
            else if (peca) SoltarPeca();
        }

        /// <summary>Solta a mão sem decidir nada sobre o que ela segurava.</summary>
        void LargarMao()
        {
            int id = _idDoPonteiro;
            _idDoPonteiro = -1;
            _iconeNaMao?.Elemento.RemoveFromClassList("na-mao");
            _iconeNaMao?.Elemento.RemoveFromClassList("mira-uso");
            _iconeNaMao?.Elemento.RemoveFromClassList("mira-arremesso");
            _iconeNaMao = null;
            _sexta?.Largar();
            _janelaNaMao = null;
            _pecaNaMao = false;
            _mira?.Esconder();
            if (_miraRotulo != null) _miraRotulo.style.display = DisplayStyle.None;
            MarcarAlvo(Alvo.Nenhum);
            if (id >= 0 && _palco.HasPointerCapture(id)) _palco.ReleasePointer(id);
        }

        /// <summary>A captura caiu no meio do caminho (fim da sexta, troca de janela): o ícone volta para casa.</summary>
        void LargarTudo()
        {
            if (_idDoPonteiro < 0) return;
            var icone = _iconeNaMao;
            LargarMao();
            if (icone != null) Voltar(icone);
        }

        void Rastrear()
        {
            float agora = Time.unscaledTime;
            _rastro.Add((agora, _ponteiro));
            // Guarda uma amostra mais velha que a janela, para a média cobrir a janela inteira.
            while (_rastro.Count > 2 && agora - _rastro[1].quando >= JanelaDaVelocidade) _rastro.RemoveAt(0);
        }

        Vector2 VelocidadeDaMao()
        {
            if (_rastro.Count < 2) return Vector2.zero;
            var (inicio, de) = _rastro[0];
            var (fim, ate) = _rastro[^1];
            return (ate - de) / Mathf.Max(fim - inicio, 0.02f);
        }

        void AtualizarMao()
        {
            if (_idDoPonteiro < 0) return;
            if (_sexta.Fim != Fim.EmAndamento) { LargarTudo(); return; }
            Rastrear(); // mão parada também conta: a velocidade cai para zero
            if (_iconeNaMao == null) return;

            var velocidade = VelocidadeDaMao();
            bool arremesso = velocidade.magnitude >= LimiarDoArremesso;
            var alvo = arremesso ? Alvo.Nenhum : AlvoDoUso(_iconeNaMao);
            bool naPeca = !arremesso && _iconeNaMao.Tipo == Icone.Clipe && SobreAPeca(_iconeNaMao.Pos);
            _iconeNaMao.Elemento.EnableInClassList("mira-arremesso", arremesso);
            _iconeNaMao.Elemento.EnableInClassList("mira-uso", alvo != Alvo.Nenhum || naPeca);
            _iconeNaMao.Giro = arremesso ? Mathf.Clamp(velocidade.x * 0.012f, -28f, 28f) : 0f;
            _mira.Apontar(_iconeNaMao.Pos, velocidade, LimiarDoArremesso);
            _miraRotulo.style.display = DisplayStyle.Flex;
            _miraRotulo.EnableInClassList("arremesso", arremesso);
            _miraRotulo.text = arremesso ? "SOLTAR AGORA: ARREMESSA!"
                : naPeca ? "Soltar: usa na peça"
                : _iconeNaMao == _chama ? "Soltar: deixa a chama aqui"
                : alvo == Alvo.Nenhum || _sexta.Caindo.Contains(_iconeNaMao.Tipo) ? "Soltar: guarda o ícone"
                : "Soltar: usa em " + NomeDe(alvo);
            float y = _iconeNaMao.Pos.y > Tamanho.y - 180f ? -140f : 84f;
            _miraRotulo.style.translate = new Translate(Mathf.Clamp(_iconeNaMao.Pos.x - 220f, 8f, Tamanho.x - 448f), _iconeNaMao.Pos.y + y);
            MarcarAlvo(naPeca ? Alvo.Nenhum : alvo);
        }

        void SegurarIcone()
        {
            _iconeNaMao.Pos = _ponteiro + _pega;
            Desenhar(_iconeNaMao);
        }

        void MarcarAlvo(Alvo alvo)
        {
            foreach (var j in _janelas) j.Elemento.EnableInClassList("mira-uso", j.Alvo == alvo);
            _bateria?.EnableInClassList("mira-uso", alvo == Alvo.Bateria);
        }

        static string NomeDe(Alvo alvo) => alvo switch
        {
            Alvo.Email => "E-mail",
            Alvo.Chat => "Chat da ala",
            Alvo.Gravador => "Gravador de CD",
            Alvo.Impressora => "Impressora",
            Alvo.Camera => "Câmera da ala",
            Alvo.Bateria => "Bateria",
            _ => ""
        };

        static Rect Corpo(Vector2 centro) => new(centro.x - RaioDoIcone, centro.y - RaioDoIcone, RaioDoIcone * 2f, RaioDoIcone * 2f);

        static Rect AreaDaBateria => new(1400f, 1024f, 240f, 50f);

        /// <summary>A janela da frente sob o ícone. A bateria é pequena, então basta encostar nela.</summary>
        Alvo AlvoDoUso(Objeto o)
        {
            if (o == _chama) return Alvo.Nenhum; // fica onde for solta
            if (AreaDaBateria.Overlaps(Corpo(o.Pos))) return Alvo.Bateria;
            if (o.Tipo == Icone.Clipe && _popups.Any(p => AreaDoPopup(p).Contains(o.Pos))) return Alvo.Impressora;
            for (int i = _janelas.Count - 1; i >= 0; i--)
                if (_janelas[i].Area.Contains(o.Pos)) return _janelas[i].Alvo;
            return Alvo.Nenhum;
        }

        void Registrar(Objeto o, string gesto, float tempo, float velocidade, string alvo) =>
            Debug.Log(FormattableString.Invariant($"SOLTOU sexta={_sextasJogadas} tempo={tempo:0.0} icone={o.Tipo} velocidade={velocidade:0} limiar={LimiarDoArremesso:0} gesto={gesto} alvo={alvo}"));

        static string NoLog(Alvo alvo) => alvo == Alvo.Nenhum ? "vazio" : alvo.ToString();

        void RegistrarVoo(Objeto o, Alvo alvo)
        {
            if (!o.FaltaRegistrar) return;
            o.FaltaRegistrar = false;
            Registrar(o, "arremesso", o.SoltoEm, o.SoltoA, NoLog(alvo));
        }

        void SoltarComCalma(Objeto o)
        {
            if (_sexta.Devolver(o.Tipo))
            {
                Registrar(o, "uso", _sexta.Tempo, _ultimaVelocidade, "Lugar");
                _usosCertos++;
                Flutuar("de volta", o.Pos, true);
                _conquistas.Conferir(_sexta);
                Voltar(o);
                return;
            }
            if (o == _chama)
            {
                Registrar(o, "uso", _sexta.Tempo, _ultimaVelocidade, "Tela");
                o.Casa = o.Pos = new Vector2(Mathf.Clamp(o.Pos.x, 60f, Tamanho.x - 60f), Mathf.Clamp(o.Pos.y, 110f, Tamanho.y - 120f));
                o.Estado = Estado.EmCasa;
                if (_sexta.AcenderLanterna()) { _usosCertos++; Flutuar("Resolvido!", o.Pos, true); }
                _conquistas.Conferir(_sexta);
                Desenhar(o);
                return;
            }
            bool certo = false, naPeca = o.Tipo == Icone.Clipe && SobreAPeca(o.Pos);
            var alvo = AlvoDoUso(o);
            Registrar(o, "uso", _sexta.Tempo, _ultimaVelocidade, naPeca ? "Peca" : NoLog(alvo));
            if (naPeca) certo = _sexta.PrenderPeca();
            if (!certo && alvo != Alvo.Nenhum) certo = _sexta.Usar(o.Tipo, alvo);
            if (certo)
            {
                _usosCertos++;
                Flutuar("Resolvido!", o.Pos, true);
                _janelas.FirstOrDefault(j => j.Alvo == alvo)?.Reagir(true);
            }
            else if (alvo != Alvo.Nenhum)
            {
                _usosSemEfeito++;
                Flutuar("nada...", o.Pos, null);
                AoAvisar($"{o.Nome} em {NomeDe(alvo)}: agora não faz nada.");
            }
            _conquistas.Conferir(_sexta);
            Voltar(o);
        }

        void Arremessar(Objeto o, Vector2 velocidade)
        {
            if (_sexta.Arremessos == 0) _primeiroArremesso = _sexta.Tempo;
            _sexta.Lancar(o.Tipo);
            _conquistas.Conferir(_sexta);
            o.Velocidade = Vector2.ClampMagnitude(velocidade * ImpulsoDoArremesso, VelocidadeMaxima);
            o.Estado = Estado.Voando;
            o.Tempo = 0f;
            o.Quicou = false;
            o.FaltaRegistrar = true;
            (o.SoltoEm, o.SoltoA) = (_sexta.Tempo, _ultimaVelocidade);
            o.Elemento.AddToClassList("voando");
        }

        void AtualizarIcones(float dt)
        {
            foreach (var o in _objetos)
            {
                if (o.Estado is not (Estado.NaMao or Estado.Caindo) && _sexta.Caindo.Contains(o.Tipo))
                {
                    o.Estado = Estado.Caindo;
                    o.Elemento.BringToFront(); // senão o clique pega o ícone que está no caminho
                }
                o.Elemento.EnableInClassList("caindo", o.Estado == Estado.Caindo);
                switch (o.Estado)
                {
                    case Estado.Caindo:
                        Cair(o);
                        break;
                    case Estado.Voando:
                        Voar(o, dt);
                        break;
                    case Estado.Ricochete:
                        o.Pos += o.Velocidade * dt;
                        o.Giro += 900f * dt;
                        if ((o.Tempo += dt) >= DuracaoDoRicochete) Voltar(o);
                        break;
                    case Estado.Voltando:
                        o.Tempo += dt;
                        float k = Mathf.Clamp01(o.Tempo / DuracaoDaVolta);
                        o.Pos = Vector2.Lerp(o.VoltaDe, o.Casa, 1f - (1f - k) * (1f - k));
                        if (k >= 1f) o.Estado = Estado.EmCasa;
                        break;
                    case Estado.EmCasa when _piscando != o.Tipo:
                        continue;
                }
                o.Elemento.EnableInClassList("piscando", _piscando == o.Tipo && Time.unscaledTime % 0.6f < 0.35f);
                Desenhar(o);
            }
        }

        void Voar(Objeto o, float dt)
        {
            // Passos menores que o ícone: arremesso forte não atravessa janela nem a bateria.
            int passos = Mathf.Max(1, Mathf.CeilToInt(o.Velocidade.magnitude * dt / 16f));
            for (int i = 0; i < passos; i++)
            {
                o.Pos += o.Velocidade * (dt / passos);
                Quicar(o, 0, Tamanho.x);
                Quicar(o, 1, Tamanho.y);
                var alvo = PrimeiraQueReage(o);
                if (alvo == Alvo.Nenhum) continue;
                Acertar(o, alvo);
                return;
            }
            o.Velocidade *= Mathf.Exp(-AtritoDoVoo * dt);
            o.Giro += o.Velocidade.magnitude * 0.4f * dt * Mathf.Sign(o.Velocidade.x);
            o.Tempo += dt;
            if (o.Tempo < DuracaoMaximaDoVoo && o.Velocidade.magnitude > VelocidadeMinimaDoVoo) return;
            RegistrarVoo(o, Alvo.Nenhum);
            Flutuar("errou!", o.Pos, null);
            Voltar(o);
        }

        static void Quicar(Objeto o, int eixo, float limite)
        {
            if (o.Pos[eixo] >= RaioDoIcone && o.Pos[eixo] <= limite - RaioDoIcone) return;
            // Só conta como quique se ia para fora: o ícone pode ter saído da mão já na borda.
            bool paraFora = o.Pos[eixo] < RaioDoIcone ? o.Velocidade[eixo] < 0f : o.Velocidade[eixo] > 0f;
            o.Pos[eixo] = Mathf.Clamp(o.Pos[eixo], RaioDoIcone, limite - RaioDoIcone);
            if (!paraFora) return;
            o.Velocidade[eixo] *= -Quique;
            o.Quicou = true;
        }

        Alvo PrimeiraQueReage(Objeto o)
        {
            var corpo = Corpo(o.Pos);
            if (_sexta.Reage(o.Tipo, Alvo.Bateria) && AreaDaBateria.Overlaps(corpo)) return Alvo.Bateria;
            for (int i = _janelas.Count - 1; i >= 0; i--)
                if (_janelas[i].Area.Overlaps(corpo) && _sexta.Reage(o.Tipo, _janelas[i].Alvo)) return _janelas[i].Alvo;
            return Alvo.Nenhum;
        }

        void Acertar(Objeto o, Alvo alvo)
        {
            RegistrarVoo(o, alvo);
            _sexta.Bater(o.Tipo, alvo, o.Quicou);
            _conquistas.Conferir(_sexta);
            if (o.Tipo == Icone.Mudo) _toezimGrita = true;
            Flutuar(o.Quicou ? "PÁ! De tabela!" : "PÁ!", o.Pos, false);
            _janelas.FirstOrDefault(j => j.Alvo == alvo)?.Reagir(false);
            o.Velocidade *= -0.3f;
            o.Tempo = 0f;
            o.Estado = Estado.Ricochete;
        }

        static void Voltar(Objeto o)
        {
            o.VoltaDe = o.Pos;
            o.Tempo = 0f;
            o.Giro = 0f;
            o.Estado = Estado.Voltando;
            o.Elemento.RemoveFromClassList("voando");
        }

        static void Desenhar(Objeto o)
        {
            o.Elemento.style.translate = new Translate(o.Pos.x - MetadeDaLargura, o.Pos.y - CentroDoGlifo);
            o.Glifo.style.rotate = new Rotate(o.Giro);
            float escala = o.Estado is Estado.NaMao or Estado.Voando ? 1.15f : 1f;
            o.Glifo.style.scale = new Scale(new Vector3(escala, escala, 1f));
        }
    }
}
