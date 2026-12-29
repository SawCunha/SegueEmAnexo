using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    // As sextas do roteiro: joga de verdade, pelo mouse e pelo teclado, até os finais 7 e 1, e fotografa cada situação uma vez.
    public sealed partial class Roteiro
    {
        private const int Acelerado = 30;

        private readonly Dictionary<string, Func<bool>> _fotos = new Dictionary<string, Func<bool>>();
        private readonly List<string> _tiradas = new List<string>();
        private Vector2 _mao;

        private TelaDaPartida Tela => _jogo.TelaDaPartida;
        private Sexta Sexta => Tela.Sexta;
        private bool Jogando => _jogo.Pilha.Topo == Tela && !Sexta.Acabou;
        private bool Bloqueada => Sexta.Atualizacao.Aberta;

        private IEnumerator PularAbertura()
        {
            yield return _entrada.Teclar(Key.Escape);
            yield return Ate(() => _jogo.Pilha.Topo == _jogo.Menu, 10f, "Esc pula a abertura");
        }

        private IEnumerator SairDaPartida()
        {
            yield return _entrada.Teclar(Key.Escape);
            Conferir("Esc pausa a partida", _jogo.Pilha.Topo == _jogo.Pausa && Sexta.Pausada);
            yield return _entrada.Clicar(Achar(_jogo.Pausa, "menu"));
            yield return _entrada.Clicar(Achar(_jogo.Pergunta, "outro"));
            Conferir("da pausa se volta ao menu", _jogo.Pilha.Topo == _jogo.Menu);
        }

        private IEnumerator AsSextas()
        {
            var semente = 0ul;
            Tela.Semente = () => ++semente;
            yield return MedirMemoria("menu", 3f);
            yield return _entrada.Clicar(Achar(_jogo.Menu, "jogar"));
            yield return Ate(() => _jogo.Pilha.Topo == Tela, 10f, "a sexta abre");
            yield return MedirMemoria("mesa calma", 3f);
            Conferir("a primeira sexta dá a dica", Sexta.Dica != null);
            yield return Esperar(0.5f);
            yield return Capturar("sexta-9h-com-dica");
            yield return Pausar();
            yield return Final(1);
            yield return OutraSexta();
            yield return Final(7);
            Conferir("os dois finais ficaram no save", ServicoDeSaves.Atual.JaViu(1, Modo.SemRh) && ServicoDeSaves.Atual.JaViu(7, Modo.SemRh));
            yield return OutraSexta();
            yield return DejaVu();
            yield return OutraSexta();
            yield return SemFazerNada();
            yield return Conforto();
            yield return PiorCena();
            Tela.Passadas = 1;
        }

        private IEnumerator OutraSexta()
        {
            yield return _entrada.Clicar(NoFim("outra"));
            yield return Ate(() => _jogo.Pilha.Topo == Tela, 5f, "outra sexta");
        }

        // A tela da derrota tem os botões dela.
        private VisualElement NoFim(string botao) => Achar(_jogo.TelaDeFim, Sexta.Desfecho == Desfecho.Derrota ? "derrota-" + botao : botao);

        private IEnumerator Pausar()
        {
            var hora = Sexta.Hora;
            yield return _entrada.Clicar(Achar(Tela, "pausa"));
            Conferir("o botão ⏸ pausa", _jogo.Pilha.Topo == _jogo.Pausa && Sexta.Pausada);
            yield return Capturar("pausa");
            yield return _entrada.Teclar(Key.Escape);
            Conferir($"Esc continua de onde parou ({Sexta.Hora - hora:0.00} s a mais)", Jogando && Sexta.Hora - hora < 1); // o clique e a tecla levam uns oito quadros
        }

        // ---------------------------------------------------------------- as sextas

        private IEnumerator Final(int final)
        {
            Fotografar("mira-de-uso", () => Sexta.Mesa.MiraDescansa);
            Fotografar("mira-de-arremesso", () => Sexta.Mesa.Mira.Arremessa);
            Fotografar("voo", () => Sexta.Mesa.Icone(Peca(final).Final.Combinacao[0].Icone).Estado == EstadoDoIcone.Voando);
            Fotografar("fogo", () => Queimando() > 0);
            Fotografar("fogo-no-email", () => Sexta.Mesa.Janela("email").EmChamas);
            Fotografar("figurinhas-caindo", () => CaosAberto("figurinhas") is Caos c && c.Quantidade > 60);
            Fotografar("figurinhas-300", () => CaosAberto("figurinhas") is Caos c && c.Quantidade >= 300);
            Fotografar("chefe-puxando", () => CaosAberto("cursor-do-chefe") is Caos c && c.AbertoHa > 2f);
            Fotografar("avisos-e-valsa", () => CaosAberto("sem-ciano") != null && CaosAberto("valsa") is Caos c && c.AbertoHa > 1f);
            Fotografar("papel-saindo", () => Peca(7).Estado == EstadoDaPeca.Saindo && Peca(7).Andamento > 0.5f);
            Fotografar("peca-solta-" + final, () => Peca(final).Estado == EstadoDaPeca.Solta && !Peca(final).NaMao);
            Fotografar("peca-no-email-" + final, () => Peca(final).Estado == EstadoDaPeca.NoEmail && Sexta.CaosAbertos == 0);
            Fotografar("atualizacao-espera", () => Bloqueada && Sexta.Atualizacao.Atual.Forma == FormaDaAtualizacao.Espera && Sexta.Atualizacao.FrasesNaTela > 1);
            Fotografar("atualizacao-senha", () => Bloqueada && Sexta.Atualizacao.Atual.Forma == FormaDaAtualizacao.Senha && Sexta.Atualizacao.Bolinhas > 0);
            yield return Escrever();
            Conferir("o texto foi todo escrito, uma letra por tecla", Sexta.Email.PorEscrever == 0);
            yield return Capturar("email-escrito-" + final);
            while (Sexta.Hora < 12 && Jogando) yield return Passar(1);
            while (Jogando)
            {
                if (Bloqueada) yield return Atualizar();
                else yield return Agir(final);
                yield return Passar(1.2);
            }
            yield return Fim($"final {final} às 18h", () => Sexta.Desfecho == Desfecho.Final && Sexta.Final.Id == final, "fim-" + final);
        }

        private IEnumerator Agir(int final)
        {
            var peca = Peca(final);
            var receita = peca.Final.Combinacao[0];
            if (peca.Estado == EstadoDaPeca.Nenhuma) yield return Arremessar(receita.Icone, receita.Alvo);
            // Deixa a chuva encher e o chefe aparecer uma vez, para a foto.
            else if (CaosAberto("figurinhas") is Caos chuva && chuva.Quantidade < 300 && !_tiradas.Contains("figurinhas-300")) yield break;
            else if (CaosAberto("cursor-do-chefe") is Caos chefe && chefe.AbertoHa < 3f) yield break;
            else if (CaosAberto("cursor-do-chefe") != null) yield return Usar("clipe", CentroDa(peca));
            else if (peca.Estado == EstadoDaPeca.Solta) yield return LevarPeca(peca);
            else yield return Resolver();
        }

        private IEnumerator Resolver()
        {
            if (NoCaminho() is Caos antes)
            {
                yield return Resolver(antes);
                yield break;
            }
            foreach (var janela in Sexta.Mesa.Janelas)
            {
                if (!janela.EmChamas) continue;
                yield return NaBarraSeCoberta(janela.Id);
                yield return Usar("antivirus", Centro(janela));
                yield break;
            }
            foreach (var caos in Sexta.TodosOsCaos)
            {
                if (!caos.Aberto || caos.Dados.Familia == "fogo" || caos.Dados.Familia == "chefe") continue;
                yield return NaBarraSeCoberta(caos.Dados.Resolve[0].Em);
                yield return Usar(caos.Dados.Resolve[0].Icone, Centro(DaFrente(caos.Dados.Resolve[0].Em)));
                yield break;
            }
        }

        private IEnumerator DejaVu()
        {
            Fotografar("reprise", () => Sexta.TelaFalhando && Sexta.TeveReprise);
            yield return Passar(3);
            yield return Arremessar("calculadora", "impressora");
            Conferir("refazer um final dá reprise", Sexta.TeveReprise && Peca(7).Estado == EstadoDaPeca.Nenhuma);
            yield return Passar(1.3);
            yield return Capturar("reprise-carimbada");
            while (Jogando)
            {
                if (Bloqueada) yield return Atualizar();
                else yield return Resolver();
                yield return Passar(2);
            }
            yield return Fim("sem peça nova, empate", () => Sexta.Desfecho == Desfecho.Empate, "fim-empate");
        }

        private IEnumerator SemFazerNada()
        {
            Fotografar("feriado", () => Sexta.AlaFora && Sexta.Hora > 310);
            Fotografar("travamento-60", () => Sexta.Travamento >= 62);
            while (Jogando)
            {
                if (Bloqueada) yield return Atualizar();
                // Só cuida do bastante para o dia chegar ao feriado.
                else if (Sexta.Travamento > 70 && Sexta.Hora < 340) yield return Resolver();
                yield return Passar(3);
            }
            yield return Fim("quem não arremessa vê o feriado e fica sem final", () => Sexta.Arremessos == 0 && Sexta.Desfecho != Desfecho.Final, "fim-sem-fazer-nada");
        }

        private IEnumerator Fim(string oque, Func<bool> certo, string foto)
        {
            Tela.Passadas = 1;
            yield return null;
            Conferir($"{oque} ({Sexta.Desfecho} {Sexta.Final?.Id}, travamento {Sexta.Travamento:0}, pico {Sexta.PicoDoTravamento:0})", certo());
            Conferir("a sexta acabou e abriu a tela de fim", _jogo.Pilha.Topo == _jogo.TelaDeFim);
            if (Sexta.Desfecho == Desfecho.Final)
            {
                if (Sexta.TravouEnviando) yield return TravouEnviando(foto);
                yield return Ate(() => _jogo.TelaDeFim.Tocador?.Hora > 6, 12f, "o vídeo das 18h toca");
                yield return Capturar(foto + "-video");
                yield return AcompanharOVideo();
                Conferir("o vídeo ficou como visto no save", ServicoDeSaves.Atual.ViuOVideo(Sexta.Final.Id, Modo.SemRh));
            }
            yield return Esperar(1.5f); // a moldura entra, e os botões esperam quem ainda digitava
            yield return Capturar(foto);
        }

        // A tela da hora, antes do vídeo, diz que travou e a que horas parou.
        private IEnumerator TravouEnviando(string foto)
        {
            var aviso = (Label)Achar(_jogo.TelaDeFim, "hora");
            var explica = (Label)Achar(_jogo.TelaDeFim, "travou");
            var hora = Mathf.FloorToInt(Sexta.Relogio);
            Conferir($"a tela da hora diz que travou enviando: \"{aviso.text}\", \"{explica.text}\"", _jogo.TelaDeFim.Agora == TelaDeFim.Parte.Hora
                && aviso.text == Textos.De("fim.travou.titulo") && explica.resolvedStyle.display == DisplayStyle.Flex && explica.text.Contains(hora + "h"));
            yield return Capturar(foto + "-travou");
        }

        private IEnumerator AcompanharOVideo()
        {
            var tocador = _jogo.TelaDeFim.Tocador;
            double pior = 0;
            long memoria = 0;
            var quadros = 0;
            for (var limite = Time.realtimeSinceStartup + 45f; _jogo.TelaDeFim.Agora == TelaDeFim.Parte.Video && Time.realtimeSinceStartup < limite; quadros++)
            {
                if (tocador.Tocando && tocador.HoraDoSom >= 0) pior = Math.Max(pior, Math.Abs(tocador.Hora - tocador.HoraDoSom));
                if (quadros % 30 == 0) memoria = Math.Max(memoria, Memoria());
                yield return null;
            }
            Conferir("o vídeo acaba e sai da memória", _jogo.TelaDeFim.Agora == TelaDeFim.Parte.Resultado && _jogo.TelaDeFim.Tocador == null);
            Debug.Log($"ROTEIRO vídeo: som a até {pior * 1000:0} ms da imagem, {tocador.Acertos} acertos; {memoria} MB com ele aberto");
        }

        // ---------------------------------------------------------------- conforto e custo

        private IEnumerator Conforto()
        {
            yield return _entrada.Clicar(NoFim("menu"));
            ServicoDeSaves.Apagar(3);
            ServicoDeSaves.Abrir(3); // um save sem finais vistos
            Opcoes.TamanhoDoTexto = 150;
            Opcoes.MenosClarao = Opcoes.MenosMovimento = true;
            yield return _entrada.Clicar(Achar(_jogo.Menu, "jogar"));
            yield return Ate(() => _jogo.Pilha.Topo == Tela, 10f, "a sexta abre com texto grande");
            yield return Escrever();
            yield return Capturar("texto150-escrito");
            yield return Arremessar("player", "gravador");
            Fotografar("texto150-mira", () => Sexta.Mesa.MiraDescansa);
            yield return Passar(4);
            yield return Capturar("texto150-chefe-e-chuva");
            yield return Usar("clipe", CentroDa(Peca(1)));
            yield return LevarPeca(Peca(1));
            yield return Arremessar("calculadora", "impressora");
            yield return Passar(5);
            // A combinação solta um caos só: a valsa vem pela agenda do dia.
            while (CaosAberto("valsa") == null && Jogando)
            {
                if (Bloqueada) yield return Atualizar();
                else if (Sexta.Travamento > 40) yield return Resolver();
                yield return Passar(3);
            }
            var antes = Sexta.Mesa.Janela("chat").Area;
            yield return Capturar("texto150-avisos-e-valsa");
            Conferir("com menos movimento, a valsa não anda", CaosAberto("valsa") != null && Sexta.Mesa.Janela("chat").Area.X == antes.X && Sexta.Mesa.Janela("chat").BalancoX == 0f);
            yield return SairDaPartida();
            Opcoes.TamanhoDoTexto = 100;
            Opcoes.MenosClarao = Opcoes.MenosMovimento = false;
        }

        /// <summary>Os caos que as combinações dos dois finais soltam, na velocidade do jogo, por 10 s.</summary>
        private IEnumerator PiorCena()
        {
            yield return _entrada.Clicar(Achar(_jogo.Menu, "jogar"));
            yield return Ate(() => _jogo.Pilha.Topo == Tela, 10f, "a sexta da pior cena abre");
            yield return Escrever();
            yield return Arremessar("player", "gravador");
            yield return Arremessar("calculadora", "impressora");
            for (var i = 0; i < 9; i++)
            {
                var aviso = DaFrente("aviso-ciano");
                yield return Clicar(new Vector2(aviso.Area.X + aviso.Modelo.Botao[0] + 20f, aviso.Area.Y + aviso.Modelo.Botao[1] + 20f));
            }
            yield return Arremessar("cooler", "gravador");
            yield return Passar(1);
            Conferir($"a pior cena tem 3 caos, 12 avisos e fogo em {Queimando()} janelas", Sexta.CaosAbertos == 3 && Queimando() >= 3 && CaosAberto("sem-ciano").Quantidade == 12);
            Tela.Passadas = 1;
            yield return Capturar("pior-cena");
            yield return MedirMemoria("pior cena", 10f);
            Fotografar("travamento-85", () => Sexta.Travamento >= 87);
            while (Jogando) yield return Passar(5);
            yield return Fim("com peça no e-mail, a barra enche e sai o final dela", () => Sexta.Desfecho == Desfecho.Final && Sexta.TravouEnviando, "fim-travou");
            yield return _entrada.Clicar(NoFim("menu"));
            yield return SemPecaEAteTravar();
        }

        private IEnumerator SemPecaEAteTravar()
        {
            yield return _entrada.Clicar(Achar(_jogo.Menu, "jogar"));
            yield return Ate(() => _jogo.Pilha.Topo == Tela, 10f, "a sexta sem arremesso abre");
            while (Jogando) yield return Passar(5);
            yield return Fim("sem peça, a barra enche e o computador trava", () => Sexta.Desfecho == Desfecho.Derrota, "fim-derrota");
            yield return _entrada.Clicar(NoFim("menu"));
        }

        /// <summary>Quanto cada quadro demora e cria de memória. A memória só aparece em build com "-desenvolvimento".</summary>
        private static IEnumerator MedirMemoria(string onde, float segundos)
        {
            var tempos = new List<float>(4096);
            GC.Collect();
            yield return Esperar(1f); // o que a troca de tela criou não conta
            using (var memoria = new ProfilerRecorder(ProfilerCategory.Memory, "GC Allocated In Frame", 1, ProfilerRecorderOptions.StartImmediately | ProfilerRecorderOptions.WrapAroundWhenCapacityReached | ProfilerRecorderOptions.SumAllSamplesInFrame))
            {
                var (quadros, comMemoria, bytes, maior) = (0, 0, 0L, 0L);
                for (var fim = Time.realtimeSinceStartup + segundos; Time.realtimeSinceStartup < fim; quadros++)
                {
                    yield return null;
                    var criou = memoria.LastValue;
                    tempos.Add(Time.unscaledDeltaTime * 1000f);
                    if (criou <= 0) continue;
                    comMemoria++;
                    bytes += criou;
                    maior = Math.Max(maior, criou);
                }
                tempos.Sort();
                Debug.Log(FormattableString.Invariant($"ROTEIRO medida, {onde}: {quadros} quadros, mediana {tempos[quadros / 2]:0.0} ms, 99% {tempos[quadros * 99 / 100]:0.0} ms; medida de memória {(memoria.Valid ? "ligada" : "indisponível")}: {comMemoria} quadros criaram, {bytes} bytes ao todo, {maior} no maior"));
            }
        }

        // ---------------------------------------------------------------- gestos

        private Vector2 NoPainel(Vector2 naMesa) => Tela.Mesa.LocalToWorld(naMesa);
        private void Por(Vector2 naMesa, bool apertado) => _entrada.Por(Tela.Mesa, NoPainel(_mao = naMesa), apertado);

        private IEnumerator Quadro()
        {
            yield return null;
            foreach (var foto in _fotos)
            {
                if (_tiradas.Contains(foto.Key) || Sexta.Acabou || !foto.Value()) continue;
                _tiradas.Add(foto.Key);
                var antes = Tela.Passadas;
                Tela.Passadas = 0; // a foto demora: a sexta espera
                yield return Capturar(foto.Key);
                Tela.Passadas = antes;
            }
        }

        private void Fotografar(string nome, Func<bool> quando) => _fotos[nome] = quando;

        /// <summary>Deixa a sexta andar, acelerada.</summary>
        private IEnumerator Passar(double segundos)
        {
            var ate = Sexta.Hora + segundos;
            Tela.Passadas = segundos > 1 ? Acelerado : 1;
            while (Sexta.Hora < ate && Jogando) yield return Quadro();
            Tela.Passadas = 1;
        }

        private IEnumerator Escrever()
        {
            for (var i = 0; Sexta.Email.PorEscrever > 0 && Jogando && i < 2000; i++)
            {
                _entrada.Digitar(i % 2 == 0 ? Key.J : Key.K);
                yield return Quadro();
            }
            _entrada.Digitar();
            yield return Quadro();
        }

        private IEnumerator Atualizar()
        {
            for (var i = 0; Bloqueada && Jogando; i++)
            {
                if (i % 2 == 1) _entrada.Digitar();
                else if (Sexta.Atualizacao.Atual.Forma == FormaDaAtualizacao.Senha) _entrada.Digitar(Key.A);
                yield return Passar(0.5);
            }
            _entrada.Digitar();
            yield return Quadro();
        }

        private IEnumerator Pegar(Vector2 onde)
        {
            Por(onde, false);
            yield return Quadro();
            Por(onde, true);
            yield return Quadro();
            yield return Quadro();
        }

        private IEnumerator Levar(Vector2 ate, float segundos)
        {
            var (de, inicio) = (_mao, Time.realtimeSinceStartup);
            for (var p = 0f; p < 1f;)
            {
                p = Mathf.Clamp01((Time.realtimeSinceStartup - inicio) / segundos);
                Por(Vector2.Lerp(de, ate, p), true);
                yield return Quadro();
            }
        }

        private IEnumerator Clicar(Vector2 onde)
        {
            yield return Pegar(onde);
            Por(onde, false);
            yield return Quadro();
            yield return Quadro();
        }

        private IEnumerator Usar(string icone, Vector2 onde)
        {
            yield return Pegar(Casa(icone));
            yield return Levar(onde, 0.3f);
            for (var fim = Sexta.Hora + 0.5; Sexta.Hora < fim && Jogando;) yield return Quadro(); // a mão para
            Por(onde, false);
            yield return Ate(icone, EstadoDoIcone.EmCasa);
        }

        private IEnumerator Arremessar(string icone, string janela)
        {
            yield return NaBarraSeCoberta(janela);
            var casa = Casa(icone);
            var rumo = (OndeFica(janela) - casa).normalized;
            yield return Pegar(casa);
            const float rapidez = 2600f;
            // Até dezoito centésimos de puxão, e o botão sobe com a mão ainda andando, antes de chegar: há alvo a um palmo da casa do ícone.
            var dura = Mathf.Min(0.18f, Vector2.Distance(casa, OndeFica(janela)) * 0.6f / rapidez);
            float inicio = Time.realtimeSinceStartup, tempo;
            do
            {
                yield return Quadro();
                tempo = Mathf.Min(0.25f, Time.realtimeSinceStartup - inicio);
                Por(casa + rumo * (rapidez * Mathf.Min(tempo, dura + 0.02f)), tempo < dura);
            } while (tempo < dura);
            yield return Quadro();
            yield return Ate(icone, EstadoDoIcone.EmCasa);
        }

        private IEnumerator Ate(string icone, EstadoDoIcone estado)
        {
            for (var fim = Sexta.Hora + 5; Sexta.Mesa.Icone(icone).Estado != estado && Sexta.Hora < fim && Jogando;) yield return Quadro();
        }

        private IEnumerator LevarPeca(Peca peca)
        {
            yield return NaBarraSeCoberta("email");
            yield return Pegar(CentroDa(peca));
            var email = Centro(Sexta.Mesa.Janela("email"));
            yield return Levar(email, 0.3f);
            Por(email, false);
            yield return Quadro();
            yield return Quadro();
        }

        // ---------------------------------------------------------------- o que se vê

        private Vector2 Casa(string icone) => new Vector2(Sexta.Mesa.Icone(icone).X, Sexta.Mesa.Icone(icone).Y);
        // O meio dela, ou o ponto mais perto dele que aparece.
        private Vector2 Centro(JanelaDaMesa janela)
        {
            RoboDaSexta.PontoAVista(Sexta.Mesa, janela, out var x, out var y);
            return new Vector2(x, y);
        }

        private Vector2 CentroDa(Peca peca)
        {
            if (peca.Estado == EstadoDaPeca.NoEmail) return Centro(Sexta.Mesa.Janela("email"));
            var area = Sexta.Mesa.AreaDa(peca);
            return new Vector2(area.CentroX, area.CentroY);
        }

        private JanelaDaMesa DaFrente(string id)
        {
            for (var i = Sexta.Mesa.Ordem.Count - 1; i >= 0; i--)
                if (Sexta.Mesa.Ordem[i].NaTela && Sexta.Mesa.Ordem[i].Id == id) return Sexta.Mesa.Ordem[i];
            return Sexta.Mesa.Janela(id);
        }

        private Peca Peca(int final)
        {
            foreach (var peca in Sexta.Mesa.Pecas)
                if (peca.Final.Id == final) return peca;
            return null;
        }

        private Caos CaosAberto(string id)
        {
            foreach (var caos in Sexta.TodosOsCaos)
                if (caos.Id == id && caos.Aberto) return caos;
            return null;
        }

        private int Queimando()
        {
            var n = 0;
            foreach (var janela in Sexta.Mesa.Janelas)
                if (janela.EmChamas) n++;
            return n;
        }

        // ---------------------------------------------------------------- textura

        // Numa tela virtual, copiar uma janela de 1920x1080 leva uns 70 ms e esconde o tempo do jogo.
        private void DesenharEmTextura()
        {
            Screen.SetResolution(320, 180, FullScreenMode.Windowed);
            _textura = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            var painel = _jogo.GetComponent<PanelRenderer>().panelSettings;
            painel.targetTexture = _textura;
            painel.clearColor = true;
            painel.SetScreenToPanelSpaceFunction(p => new Vector2(p.x * 1920f / Screen.width, p.y * 1080f / Screen.height));
        }

        private Texture2D LerTextura()
        {
            var antes = RenderTexture.active;
            RenderTexture.active = _textura;
            var copia = new Texture2D(_textura.width, _textura.height, TextureFormat.RGB24, false);
            copia.ReadPixels(new Rect(0, 0, _textura.width, _textura.height), 0, 0);
            RenderTexture.active = antes;
            return copia;
        }
    }
}
