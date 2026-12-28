using System;
using System.Collections;
using System.IO;
using System.Linq;
using Arremesso.Regras;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UIElements;

namespace Arremesso.Tela
{
    /// <summary>
    /// "-roteiro PASTA": joga sozinho, mandando eventos de ponteiro para o painel, e salva capturas.
    /// Os eventos passam pelo mesmo caminho dos do mouse; nada aqui chama Usar, Lancar ou Bater.
    /// </summary>
    public sealed partial class TelaDoComputador
    {
        bool _roteiro, _eventoDoRoteiro;
        string _pasta;
        int _captura, _falhas;
        Setinha _setaDoRoteiro;
        Vector2 _dedo = new(960f, 500f);

        void PrepararRoteiro()
        {
            var argumentos = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(argumentos, "-roteiro");
            if (i < 0 || i + 1 >= argumentos.Length) return;
            _roteiro = true;
            _pasta = argumentos[i + 1];
            Directory.CreateDirectory(_pasta);
            _setaDoRoteiro = new Setinha(Color.black);
            // Só no roteiro: o mouse e o teclado simulados valem mesmo com a janela sem foco.
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
            StartCoroutine(Roteiro());
        }

        /// <summary>Sem "-parte", joga tudo. Com "-parte N", só aquele trecho: as partes podem rodar ao mesmo tempo.</summary>
        IEnumerator Roteiro()
        {
            Debug.Log($"ROTEIRO em {SystemInfo.graphicsDeviceType} {Screen.width}x{Screen.height}, {SystemInfo.graphicsDeviceName}");
            var argumentos = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(argumentos, "-parte");
            int parte = i >= 0 && i + 1 < argumentos.Length ? int.Parse(argumentos[i + 1]) : 0;
            yield return new WaitForSecondsRealtime(1f);
            if (parte is 0 or 1) yield return ParteDasCombinacoes();
            if (parte is 0 or 2) yield return ParteDoEscuro();
            if (parte is 0 or 3) yield return ParteDoFeriado();
            if (parte is 0 or 4) yield return ParteDoSistema();
            Debug.Log($"ROTEIRO terminou com {_falhas} falhas, {_naoVerificados} não verificados, {_captura} capturas, conquistas {_conquistas.Ganhas}/{_conquistas.Todas.Count}");
            _roteiro = false; // devolve as teclas de teste
            if (_falhas == 0 && (parte is 0 or 4)) yield return Teclar(Key.Escape);
            yield return new WaitForSecondsRealtime(1f);
            Application.Quit(_falhas);
        }

        IEnumerator ParteDasCombinacoes()
        {
            // 1. Churrasco, com o verbo mostrado passo a passo.
            yield return Capturar("comeco");
            yield return Usar(Icone.Cooler, Alvo.Email, "mira-de-uso");
            Conferir("uso sem efeito não é arremesso", _usosSemEfeito == 1 && _sexta.Arremessos == 0);
            yield return Lancar(Icone.Player, CentroDe(Alvo.Gravador), "mira-de-arremesso");
            Conferir("player no gravador solta o zip", _sexta.Peca == Peca.Zip);
            yield return Capturar("impacto");
            yield return new WaitForSecondsRealtime(3f);
            yield return Capturar("figurinhas-e-chefe");
            yield return UsarEm(Icone.Clipe, AreaDaPeca().Value.center);
            Conferir("clipe prende a peça", _sexta.PecaPresa);
            Conferir("a fumaça furou o e-mail", _sexta.Buracos > 0);
            yield return Usar(Icone.Cooler, Alvo.Email);
            yield return ArrastarPeca();
            Conferir("a peça entra no buraco", _sexta.PecaNoEmail);
            yield return new WaitForSecondsRealtime(0.8f);
            yield return Capturar("peca-no-email");
            yield return Cuidar(TempoAcelerado);
            yield return VerFim(Fim.Churrasco);

            // 2. Reprise com déjà vu e virada para a impressora, com avisos, valsa, F1 e janela arrastada.
            yield return Lancar(Icone.Player, CentroDe(Alvo.Gravador));
            Conferir("reprise dá déjà vu", _sexta.TeveReprise && _conquistas.Tem("deja-vu"));
            while (_filaDeConquistas.Count > 0 || _avisoDeConquista == null) yield return null;
            yield return new WaitForSecondsRealtime(0.8f);
            yield return Capturar("deja-vu-rara");
            yield return Arrastar(JanelaDe(Alvo.Camera).Area.position + new Vector2(200f, 20f), new Vector2(800f, 800f), 0.5f, 0.2f);
            Conferir("janela muda de lugar", JanelaDe(Alvo.Camera).Pos.x > 400f);
            yield return Lancar(Icone.Calculadora, CentroDe(Alvo.Impressora));
            AlternarPainel();
            for (int i = 0; i < 3 && _popups.Count > 0; i++)
            {
                yield return Clicar(AreaDoPopup(_popups[^1]).position + new Vector2(300f, 22f));
                yield return new WaitForSecondsRealtime(0.2f);
            }
            Conferir("cada X abre mais um aviso", _popups.Count == PopupsNoComeco + 3);
            yield return Capturar("sem-ciano-valsa-f1");
            AlternarPainel();
            yield return Usar(Icone.Clipe, Alvo.Impressora);
            Conferir("clipe recolhe os avisos", _popups.Count == 0);
            yield return Usar(Icone.Mudo, Alvo.Chat);
            if (_sexta.Buracos == 0)
            {
                yield return ArrastarPeca();
                Conferir("sem buraco a peça não entra", !_sexta.PecaNoEmail);
                yield return Lancar(Icone.Bombeirim, CentroDe(Alvo.Email));
                Conferir("Bombeirim abre buracos", _sexta.Buracos >= Sexta.PalavrasDoAntivirus);
            }
            yield return ArrastarPeca();
            Conferir("a última página entra", _sexta.PecaNoEmail);
            yield return Cuidar(TempoAcelerado);
            yield return VerFim(Fim.Impressora);
        }

        IEnumerator ParteDoEscuro()
        {
            // 3. E-mail em branco: El Niño, café na bateria, lanterna e fogo no texto.
            _aceleracao = TempoAcelerado;
            while (_sexta.Tempo < 200f && _sexta.Fim == Fim.EmAndamento) yield return CuidarUmaVez(false);
            _aceleracao = 1f;
            yield return Lancar(Icone.Temperatura, CentroDe(Alvo.Camera));
            yield return Lancar(Icone.Cafe, AreaDaBateria.center);
            Conferir("café apaga a tela", _sexta.CaosAbertos.Contains(Caos.TelaApagada) && _chama.Elemento.style.display == DisplayStyle.Flex);
            yield return Mirar(CentroDe(Alvo.Email) + new Vector2(60f, -20f), 0.3f);
            yield return Capturar("tela-apagada-e-chama");
            int resolvidos = _sexta.Resolvidos;
            yield return Arrastar(_chama.Casa, new Vector2(1180f, 560f), 0.5f, 0.2f, "chama-na-mao");
            Conferir("chama solta com calma vira lanterna", _sexta.LanternaAcesa && _sexta.Resolvidos == resolvidos + 1 && !_sexta.CaosAbertos.Contains(Caos.TelaApagada));
            yield return Mirar(new Vector2(850f, 560f), 0.3f);
            yield return new WaitForSecondsRealtime(1.2f);
            yield return Capturar("lanterna-e-cursor");
            yield return Usar(Icone.Player, Alvo.Chat);
            Conferir("jogo ao vivo entra em espera", _sexta.EsperaDoPlayer > 30f);
            yield return Mirar(new Vector2(200f, 700f), 0.3f);
            yield return Capturar("jogo-ao-vivo-em-espera");
            while (_sexta.EmChamas.Contains(Alvo.Chat)) yield return Usar(Icone.Bombeirim, Alvo.Chat);
            yield return Lancar(Icone.Chama, CentroDe(Alvo.Chat));
            Conferir("chama arremessada põe fogo", _sexta.EmChamas.Count > 0 && _sexta.LanternaAcesa);
            yield return Cuidar(TempoAcelerado, deixarQueimarEmail: true);
            yield return VerFim(Fim.EmBranco);
        }

        IEnumerator ParteDoFeriado()
        {
            // 4. Só com calma: silêncio, ícones caindo, prova, webcam e o e-mail perfeito.
            _aceleracao = TempoAcelerado;
            while (!_sexta.Feriado && _sexta.Fim == Fim.EmAndamento) yield return CuidarUmaVez(false);
            _aceleracao = 1f;
            yield return new WaitForSecondsRealtime(3f);
            yield return Capturar("feriado-silencio");
            _aceleracao = TempoAcelerado;
            while (!_sexta.CaosAbertos.Contains(Caos.IconesCaindo)) yield return null;
            _aceleracao = 1f;
            while (!_sexta.Caindo.Any(i => _sexta.Queda(i) > 0.68f)) yield return null;
            yield return Capturar("icones-caindo");
            yield return Cuidar(TempoAcelerado, ate: Sexta.HoraDaProva);
            Conferir("todos os ícones devolvidos", _sexta.Quedas == 0 && !_sexta.CaosAbertos.Contains(Caos.IconesCaindo));
            while (!_sexta.CaosAbertos.Contains(Caos.ProvaDeGente)) yield return null;
            _aceleracao = 1f;
            yield return new WaitForSecondsRealtime(0.5f);
            yield return ClicarNaProva(1);
            yield return ClicarNaProva(3);
            Conferir("prova marca as figuras", _sexta.Marcados.Count == 2);
            yield return Capturar("prova-de-gente");
            yield return ClicarNaProva(0);
            Conferir("erro recomeça a prova", _sexta.Marcados.Count == 0 && _sexta.CaosAbertos.Contains(Caos.ProvaDeGente));
            yield return Cuidar(TempoAcelerado, ate: Sexta.HoraDaWebcam);
            while (!_sexta.CaosAbertos.Contains(Caos.Webcam)) yield return null;
            _aceleracao = 1f;
            yield return new WaitForSecondsRealtime(2.5f);
            yield return Capturar("webcam");
            yield return Cuidar(TempoAcelerado);
            yield return VerFim(Fim.Perfeito);

            // 5. Final 9 já visto: não há feriado, e a sexta acaba em "ok".
            yield return Cuidar(TempoAcelerado);
            Conferir("sem feriado no déjà vu do 9", !_sexta.Feriado && _sexta.Quedas == 0);
            yield return VerFim(Fim.Ok);
        }

        IEnumerator ParteDoSistema()
        {
            // 6. Largar tudo aceso: travar.
            yield return Lancar(Icone.Temperatura, CentroDe(Alvo.Camera));
            _aceleracao = 40f;
            while (_sexta.Fim == Fim.EmAndamento) yield return null;
            yield return VerFim(Fim.Travou);

            // 7. O mesmo gesto pelo mouse do Input System, do começo ao fim, e as teclas F5 e Esc.
            _eventoDoRoteiro = true; // solta o filtro
            var clipe = ObjetoDe(Icone.Clipe);
            yield return MouseDoSistema(clipe.Casa, CentroDe(Alvo.Chat), 0.4f, 0.25f);
            ConferirSistema($"parar e soltar é uso ({_ultimaVelocidade:0} px/s)", _usosSemEfeito == 1 && _sexta.Arremessos == 0);
            while (clipe.Estado != Estado.EmCasa) yield return null;
            var mudo = ObjetoDe(Icone.Mudo);
            yield return MouseDoSistema(mudo.Casa, mudo.Casa + new Vector2(500f, 0f), 0.2f, 0f);
            ConferirSistema($"soltar no embalo é arremesso ({_ultimaVelocidade:0} px/s)", _sexta.Arremessos == 1);
            _eventoDoRoteiro = false;
            int antes = _sextasJogadas;
            _roteiro = false;
            yield return Teclar(Key.F5);
            _roteiro = true;
            ConferirSistema("F5 recomeça", _sextasJogadas == antes + 1);
        }

        int _naoVerificados;

        /// <summary>Mouse e teclado do sistema: sem foco, o que não respondeu fica "não verificado". Com foco, é falha.</summary>
        void ConferirSistema(string oQue, bool certo)
        {
            oQue = $"sistema (foco {Application.isFocused}): {oQue}";
            if (certo || Application.isFocused) { Conferir(oQue, certo); return; }
            _naoVerificados++;
            Debug.Log("ROTEIRO NÃO VERIFICADO: " + oQue);
        }

        IEnumerator ClicarNaProva(int figura)
        {
            yield return Clicar(_palco.WorldToLocal(_figuras[figura].worldBound.center));
        }

        IEnumerator Teclar(Key tecla)
        {
            var teclado = Keyboard.current ?? InputSystem.AddDevice<Keyboard>();
            InputSystem.QueueStateEvent(teclado, new KeyboardState(tecla));
            yield return null;
            InputSystem.QueueStateEvent(teclado, new KeyboardState());
            for (int i = 0; i < 3; i++) yield return null;
        }

        IEnumerator MouseDoSistema(Vector2 de, Vector2 ate, float duracao, float pausa)
        {
            var mouse = Mouse.current ?? InputSystem.AddDevice<Mouse>();
            void Por(Vector2 noPalco, bool apertado)
            {
                var p = _palco.LocalToWorld(noPalco) * (Screen.width / _raiz.panel.visualTree.layout.width);
                var estado = new MouseState { position = new Vector2(p.x, Screen.height - p.y) };
                InputSystem.QueueStateEvent(mouse, apertado ? estado.WithButton(UnityEngine.InputSystem.LowLevel.MouseButton.Left) : estado);
            }
            Por(de, false);
            for (int i = 0; i < 3; i++) yield return null;
            Por(de, true);
            var onde = de;
            for (float t = 0f; t < duracao;)
            {
                yield return null;
                t += Time.unscaledDeltaTime;
                Por(onde = Vector2.Lerp(de, ate, t / duracao), true);
            }
            if (pausa > 0f) yield return new WaitForSecondsRealtime(pausa);
            Por(onde, false);
            for (int i = 0; i < 3; i++) yield return null;
        }

        void Conferir(string oQue, bool certo)
        {
            if (!certo) _falhas++;
            Debug.Log($"ROTEIRO {(certo ? "ok" : "FALHOU")}: {oQue}");
        }

        Vector2 CentroDe(Alvo alvo) => JanelaDe(alvo).Area.center;
        Objeto ObjetoDe(Icone tipo) => _objetos.First(o => o.Tipo == tipo);

        IEnumerator Cuidar(float velocidade, bool deixarQueimarEmail = false, float ate = 9999f)
        {
            while (_sexta.Fim == Fim.EmAndamento && _sexta.Tempo < ate)
            {
                _aceleracao = _sexta.CaosAbertos.Contains(Caos.IconesCaindo) ? 1f : velocidade;
                yield return CuidarUmaVez(deixarQueimarEmail);
            }
            _aceleracao = 1f;
        }

        IEnumerator CuidarUmaVez(bool deixarQueimarEmail)
        {
            var caos = _sexta.CaosAbertos;
            var fogo = _sexta.EmChamas.Where(a => a != Alvo.Email || !deixarQueimarEmail).ToArray();
            if (_sexta.Caindo.Any())
            {
                var o = ObjetoDe(_sexta.Caindo.OrderByDescending(_sexta.Queda).First());
                if (o.Estado == Estado.Caindo) yield return Arrastar(o.Pos, o.Casa + new Vector2(30f, 0f), 0.25f, 0.14f);
            }
            else if (caos.Contains(Caos.ProvaDeGente))
            {
                for (int i = 0; i < Sexta.Prova.Count; i++)
                    if (Sexta.Prova[i] == Sexta.PaoDeQueijo) yield return ClicarNaProva(i);
            }
            else if (caos.Contains(Caos.Webcam)) yield return Clicar(_palco.WorldToLocal(_webcam.Q("enviar").worldBound.center));
            else if (fogo.Length > 0) yield return Usar(Icone.Bombeirim, fogo[0]);
            else if (caos.Contains(Caos.Figurinhas)) yield return Usar(Icone.Cooler, Alvo.Email);
            else if (caos.Contains(Caos.SemCiano)) yield return Usar(Icone.Clipe, Alvo.Impressora);
            else if (caos.Contains(Caos.Valsa)) yield return Usar(Icone.Mudo, Alvo.Chat);
            else if (_sexta.Travamento > 40f) yield return Usar(Icone.Temperatura, Alvo.Impressora);
            yield return new WaitForSecondsRealtime(0.15f);
        }

        IEnumerator VerFim(Fim esperado)
        {
            _aceleracao = 1f;
            while (!_fimAberto) yield return null;
            Conferir($"final esperado {esperado}, saiu {_sexta.Fim}", _sexta.Fim == esperado);
            Debug.Log($"ROTEIRO {Time.frameCount / Time.realtimeSinceStartup:0} quadros/s em média, foco {Application.isFocused}");
            int passos = Passos(_sexta.Fim).Length, sexta = _sextasJogadas;
            for (int i = 1; i <= passos; i++)
            {
                yield return new WaitForSecondsRealtime(0.7f);
                yield return Capturar($"fim-{_sexta.Fim}-{i}");
                yield return Clicar(_palco.WorldToLocal(_telaDeFim.Q("continuar").worldBound.center));
            }
            yield return null;
            Conferir("voltou às 9h", _sextasJogadas == sexta + 1 && _sexta.Tempo < 5f);
            yield return new WaitForSecondsRealtime(0.5f);
        }

        IEnumerator Usar(Icone tipo, Alvo alvo, string captura = null) =>
            UsarEm(tipo, JanelaDe(alvo).Area.center + new Vector2(0f, 60f), captura);

        IEnumerator UsarEm(Icone tipo, Vector2 onde, string captura = null)
        {
            while (ObjetoDe(tipo).Estado != Estado.EmCasa) yield return null;
            yield return Arrastar(ObjetoDe(tipo).Casa, onde, 0.3f, 0.14f, captura);
        }

        /// <summary>Puxa o ícone rumo ao alvo e solta no embalo, sem parar a mão.</summary>
        IEnumerator Lancar(Icone tipo, Vector2 alvo, string captura = null)
        {
            var o = ObjetoDe(tipo);
            while (o.Estado != Estado.EmCasa) yield return null;
            int acertos = _sexta.Acertos;
            var rumo = (alvo - o.Casa).normalized;
            float distancia = (alvo - o.Casa).magnitude;
            float velocidade = Mathf.Clamp(distancia * 2.2f, 1500f, 3600f);
            yield return Arrastar(o.Casa, o.Casa + rumo * Mathf.Clamp(distancia * 0.3f, 150f, 420f), 0f, 0f, captura, velocidade);
            Conferir($"{tipo} saiu voando a {_ultimaVelocidade:0} px/s", o.Estado != Estado.EmCasa && _ultimaVelocidade >= LimiarDoArremesso);
            while (o.Estado == Estado.Voando) yield return null;
            Conferir($"{tipo} acertou", _sexta.Acertos == acertos + 1);
        }

        IEnumerator ArrastarPeca()
        {
            if (AreaDaPeca() is not { } area) { Conferir("há peça para arrastar", false); yield break; }
            yield return Arrastar(area.center, CentroDe(Alvo.Email), 0.4f, 0.15f);
        }

        IEnumerator Arrastar(Vector2 de, Vector2 ate, float duracao, float pausa, string captura = null, float velocidade = 0f)
        {
            yield return Mirar(de, 0.08f);
            Mandar(EventType.MouseDown, de);
            float total = velocidade > 0f ? (ate - de).magnitude / velocidade : duracao;
            for (float t = 0f; t < total;)
            {
                yield return null;
                t += Time.unscaledDeltaTime;
                // Com pausa, a mão freia ao chegar; sem pausa, segue reta e solta no embalo.
                float k = t / total;
                Mandar(EventType.MouseDrag, pausa > 0f ? Vector2.Lerp(de, ate, Mathf.SmoothStep(0f, 1f, k)) : Vector2.LerpUnclamped(de, ate, k));
                if (captura != null && velocidade > 0f && k > 0.75f) { yield return Capturar(captura); captura = null; t += Time.unscaledDeltaTime; }
            }
            if (pausa > 0f) yield return new WaitForSecondsRealtime(pausa);
            if (captura != null) yield return Capturar(captura);
            Mandar(EventType.MouseUp, _dedo);
            yield return null;
        }

        IEnumerator Clicar(Vector2 onde)
        {
            yield return Mirar(onde, 0.08f);
            Mandar(EventType.MouseDown, onde);
            yield return null;
            Mandar(EventType.MouseUp, onde);
            yield return null;
        }

        IEnumerator Mirar(Vector2 onde, float duracao)
        {
            var de = _dedo;
            for (float t = 0f; t < duracao;)
            {
                yield return null;
                t += Time.unscaledDeltaTime;
                Mandar(EventType.MouseMove, Vector2.Lerp(de, onde, t / duracao));
            }
        }

        void Mandar(EventType tipo, Vector2 noPalco)
        {
            _dedo = noPalco;
            _setaDoRoteiro.style.translate = new Translate(noPalco.x, noPalco.y);
            _setaDoRoteiro.BringToFront();
            var bruto = new Event { type = tipo, mousePosition = _palco.LocalToWorld(noPalco), button = 0, clickCount = 1 };
            using EventBase e = tipo switch
            {
                EventType.MouseDown => PointerDownEvent.GetPooled(bruto),
                EventType.MouseUp => PointerUpEvent.GetPooled(bruto),
                _ => PointerMoveEvent.GetPooled(bruto)
            };
            _eventoDoRoteiro = true;
            _raiz.panel.visualTree.SendEvent(e);
            _eventoDoRoteiro = false;
        }

        IEnumerator Capturar(string nome)
        {
            yield return new WaitForEndOfFrame();
            var foto = ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(Path.Combine(_pasta, $"{++_captura:00}-{nome}.png"), foto.EncodeToPNG());
            Destroy(foto);
        }
    }
}
