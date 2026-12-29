using System;
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using UnityEngine.Video;

namespace SegueEmAnexo.Testes
{
    /// <summary>
    /// O jogo parado de fora, como o painel do F8 faz: Time.timeScale em 0. Não depende do pacote; o teste com o painel de verdade é ignorado
    /// onde ele não abre. Nenhum teste salva uma anotação: ela iria para a pasta de quem roda.
    /// </summary>
    public class AnotacaoTestes
    {
        private JogoEmCena _jogo;
        private EntradaDeMentira _entrada;
        private InterfaceSemFoco _semFoco;
        private string _pasta;
        private float _volume;

        private TelaDaPartida Partida => _jogo.TelaDaPartida;
        private Sexta Sexta => Partida.Sexta;
        private int Letras => Enumerable.Range(0, Sexta.Email.Quantas).Sum(i => Sexta.Email[i].Letras);
        private GameObject _painel;

        [UnitySetUp]
        public IEnumerator Abrir()
        {
            _pasta = Path.Combine(Application.temporaryCachePath, "testes-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_pasta);
            _volume = AudioListener.volume;
            AudioListener.volume = 0f;
            Opcoes.Armario = new ArmarioNaMemoria();
            Opcoes.AberturaVista = true;
            ServicoDeSaves.Pasta = _pasta;
            TelaDoJogo.Controle = null;
            TelaDoJogo.SempreAndando = true;
            _entrada = new EntradaDeMentira();
            _semFoco = new InterfaceSemFoco();
#if UNITY_EDITOR
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/SegueEmAnexo/Jogo/Jogo.unity", new LoadSceneParameters(LoadSceneMode.Single));
#endif
            _jogo = UnityEngine.Object.FindAnyObjectByType<JogoEmCena>();
            yield return Ate(() => _jogo.Raiz != null, "a interface");
            yield return _entrada.Teclar(Key.Escape);
            yield return Ate(() => _jogo.Pilha.Topo == _jogo.Menu, "o menu");
            _painel = GameObject.Find("Playtest Notes"); // null sem o pacote
        }

        [UnityTearDown]
        public IEnumerator Fechar()
        {
            if (_painel != null) _painel.SetActive(true);
            Time.timeScale = 1f;
            _entrada.Dispose();
            _semFoco.Dispose();
            if (_jogo != null) UnityEngine.Object.Destroy(_jogo.gameObject);
            yield return null;
            ServicoDeSaves.Pasta = null;
            Opcoes.Armario = null;
            TelaDoJogo.Controle = null;
            TelaDoJogo.SempreAndando = false;
            AudioListener.volume = _volume;
            AudioListener.pause = false;
            Directory.Delete(_pasta, true);
        }

        private static IEnumerator Ate(Func<bool> pronto, string oque, float limite = 10f)
        {
            var fim = Time.realtimeSinceStartup + limite;
            while (!pronto() && Time.realtimeSinceStartup < fim) yield return null;
            Assert.IsTrue(pronto(), "Não chegou: " + oque);
        }

        private static IEnumerator Quadros(int quantos)
        {
            for (var i = 0; i < quantos; i++) yield return null;
        }

        private IEnumerator IrAPartida()
        {
            Partida.Semente = () => 1;
            _jogo.Jogar(true);
            yield return Ate(() => _jogo.Pilha.Topo == Partida, "a partida", 30f);
        }

        private IEnumerator Parar()
        {
            Time.timeScale = 0f;
            yield return Quadros(2);
            Assert.IsTrue(_jogo.Parado);
        }

        private IEnumerator Seguir()
        {
            Time.timeScale = 1f;
            yield return Quadros(6);
            Assert.IsFalse(_jogo.Parado);
        }

        private IEnumerator Escrever(int letras)
        {
            for (var i = 0; i < letras; i++)
            {
                _entrada.Digitar(i % 2 == 0 ? Key.J : Key.K);
                yield return null;
            }
            _entrada.Digitar();
            yield return Quadros(2);
        }

        private IEnumerator Apertar(Vector2 naMesa)
        {
            var noPainel = Partida.Mesa.LocalToWorld(naMesa);
            _entrada.Por(Partida.Mesa, noPainel, false);
            yield return Quadros(2);
            _entrada.Por(Partida.Mesa, noPainel, true);
            yield return Quadros(3);
        }

        private Vector2 Casa(string icone) => new Vector2(Sexta.Mesa.Icone(icone).X, Sexta.Mesa.Icone(icone).Y);
        private IEnumerator ClicarNaPausa() => _entrada.Clicar(Partida.Raiz.Q("pausa"));
        private VideoPlayer Video => _jogo.GetComponents<VideoPlayer>().Single(v => v.clip != null);

        [UnityTest]
        public IEnumerator Partida_ParadaDeFora_NadaAndaNemRecebe()
        {
            yield return IrAPartida();
            yield return Escrever(4);
            yield return Apertar(Casa("clipe"));
            Assert.AreEqual(EstadoDoIcone.NaMao, Sexta.Mesa.Icone("clipe").Estado);

            yield return Parar();
            Assert.AreNotEqual(EstadoDoIcone.NaMao, Sexta.Mesa.Icone("clipe").Estado, "O ícone ficou na mão.");
            Assert.IsTrue(AudioListener.pause, "O som continuou.");
            var (hora, letras) = (Sexta.Hora, Letras);
            _entrada.Por(Partida.Mesa, Partida.Mesa.LocalToWorld(Casa("clipe")), false);
            yield return Quadros(2);
            yield return Escrever(6);
            foreach (var tecla in new[] { Key.Escape, Key.Enter, Key.Space, Key.Tab, Key.Enter }) yield return _entrada.Teclar(tecla);
            yield return ClicarNaPausa();
            yield return Apertar(Casa("clipe"));
            Assert.AreNotEqual(EstadoDoIcone.NaMao, Sexta.Mesa.Icone("clipe").Estado, "O mouse chegou à mesa.");
            _entrada.Por(Partida.Mesa, Partida.Mesa.LocalToWorld(Casa("clipe")), false);
            yield return new WaitForSecondsRealtime(1.5f);
            Assert.AreEqual(hora, Sexta.Hora, "A sexta andou.");
            Assert.AreEqual(letras, Letras, "Entrou letra no e-mail.");
            Assert.AreSame(Partida, _jogo.Pilha.Topo, "A pausa abriu.");

            yield return Seguir();
            Assert.That(Sexta.Hora - hora, Is.GreaterThan(0).And.LessThan(0.5), "O tempo parado virou um salto, ou a sexta não voltou.");
            Assert.IsFalse(AudioListener.pause);
            yield return Escrever(4);
            Assert.AreEqual(letras + 4, Letras, "O teclado não voltou.");
        }

        // O Update do painel pode vir antes ou depois do nosso no quadro em que ele fecha.
        [UnityTest]
        public IEnumerator AoVoltar_ATeclaQueFechouNaoVaza([Values(Key.Enter, Key.Escape, Key.F8)] Key tecla, [Values(false, true)] bool painelDepois)
        {
            yield return IrAPartida();
            yield return Escrever(2);
            if (_painel != null) _painel.SetActive(false); // aqui o papel dele é do teste: o F8 não pode abrir o de verdade
            yield return Parar();
            var letras = Letras;

            _entrada.Digitar(tecla);
            if (painelDepois) yield return null; // o jogo viu a tecla ainda parado
            Time.timeScale = 1f; // sem isso, o quadro que vê a tecla já a vê com o tempo andando
            yield return Quadros(6);
            _entrada.Digitar();
            yield return Quadros(3);

            Assert.IsFalse(_jogo.Parado);
            Assert.AreSame(Partida, _jogo.Pilha.Topo, "A tecla abriu a pausa.");
            Assert.AreEqual(letras, Letras, "A tecla escreveu uma letra.");
        }

        [UnityTest]
        public IEnumerator F8_NaoEscreveNemPulaAAbertura()
        {
            _jogo.ReverAbertura();
            Assert.AreEqual(TelaDaAbertura.Parte.Sistema, _jogo.TelaDaAbertura.Agora);
            yield return new WaitForSecondsRealtime(0.3f);
            yield return F8EFecharOPainel();
            yield return new WaitForSecondsRealtime(0.3f);
            Assert.AreEqual(TelaDaAbertura.Parte.Sistema, _jogo.TelaDaAbertura.Agora, "F8 pulou o vídeo.");
            yield return _entrada.Teclar(Key.Escape);
            yield return Ate(() => _jogo.Pilha.Topo == _jogo.Menu, "o menu");

            yield return IrAPartida();
            var letras = Letras;
            yield return F8EFecharOPainel();
            Assert.AreEqual(letras, Letras, "F8 escreveu uma letra.");
            Assert.AreSame(Partida, _jogo.Pilha.Topo);
        }

        // Onde o painel existe, o primeiro F8 abre e o segundo fecha; num build final, nenhum dos dois faz nada.
        private IEnumerator F8EFecharOPainel()
        {
            yield return _entrada.Teclar(Key.F8);
            yield return Quadros(3);
            if (Time.timeScale == 0f) yield return _entrada.Teclar(Key.F8);
            yield return Quadros(6);
            Assert.AreEqual(1f, Time.timeScale);
        }

        [UnityTest]
        public IEnumerator PainelDeVerdade_ParaOJogoEDevolve([Values(Key.Escape, Key.F8)] Key fecha)
        {
            yield return IrAPartida();
            yield return Escrever(2);
            var letras = Letras;
            yield return _entrada.Teclar(Key.F8);
            yield return Quadros(3);
            if (Time.timeScale != 0f) Assert.Ignore("O painel de anotações não abre aqui.");

            Assert.IsTrue(_jogo.Parado);
            var hora = Sexta.Hora;
            yield return Escrever(6);
            foreach (var letra in "senha çã") InputSystem.QueueTextEvent(Keyboard.current, letra);
            yield return _entrada.Teclar(Key.Space);
            yield return ClicarNaPausa();
            yield return new WaitForSecondsRealtime(1f);
            Assert.AreEqual(hora, Sexta.Hora, "A sexta andou.");
            Assert.AreEqual(letras, Letras, "A anotação entrou no e-mail.");

            yield return _entrada.Teclar(fecha);
            yield return Quadros(3);
            Assert.AreEqual(1f, Time.timeScale);
            Assert.IsFalse(_jogo.Parado);
            Assert.AreSame(Partida, _jogo.Pilha.Topo, "A tecla que fechou abriu a pausa.");
            Assert.AreEqual(letras, Letras);
            Assert.That(Sexta.Hora - hora, Is.LessThan(0.5), "O tempo parado virou um salto.");
            yield return Escrever(4);
            Assert.AreEqual(letras + 4, Letras, "O teclado não voltou.");
        }

        // Aqui o Esc fecha a caixa em cima de um vídeo: se vazasse, pularia a abertura ou abriria a pausa do fim.
        [UnityTest]
        public IEnumerator PainelDeVerdade_NaAberturaENoVideoDas18h()
        {
            var abertura = _jogo.TelaDaAbertura;
            _jogo.ReverAbertura();
            yield return Ate(() => abertura.HoraDoVideo > 0.5, "o vídeo");
            yield return _entrada.Teclar(Key.F8);
            yield return Quadros(3);
            if (Time.timeScale != 0f) Assert.Ignore("O painel de anotações não abre aqui.");

            var hora = Video.time;
            yield return _entrada.Teclar(Key.Space);
            yield return new WaitForSecondsRealtime(1f);
            Assert.AreEqual(hora, Video.time, 0.05, "O vídeo da abertura continuou.");
            yield return _entrada.Teclar(Key.Escape);
            yield return Quadros(6);
            Assert.AreEqual(1f, Time.timeScale);
            Assert.AreEqual(TelaDaAbertura.Parte.Sistema, abertura.Agora, "O Esc que fechou a caixa pulou a abertura.");
            yield return Ate(() => abertura.HoraDoVideo > hora + 0.2, "a volta do vídeo");

            yield return _entrada.Teclar(Key.Escape);
            yield return Ate(() => _jogo.Pilha.Topo == _jogo.Menu, "o menu");
            var fim = _jogo.TelaDeRever;
            fim.Assistir("Finais/07-impressora", 7, Modo.SemRh);
            yield return Ate(() => fim.Agora == TelaDeFim.Parte.Video && fim.Tocador.Hora > 1, "o vídeo das 18h", 20f);
            yield return _entrada.Teclar(Key.F8);
            yield return Quadros(3);
            Assert.AreEqual(0f, Time.timeScale);
            var antes = fim.Tocador.Hora;
            yield return new WaitForSecondsRealtime(1f);
            Assert.AreEqual(antes, fim.Tocador.Hora, 0.05, "O vídeo das 18h continuou.");
            yield return _entrada.Teclar(Key.Escape);
            yield return Quadros(6);
            Assert.AreEqual(1f, Time.timeScale);
            Assert.AreSame(fim, _jogo.Pilha.Topo, "O Esc que fechou a caixa abriu a pausa.");
            yield return Ate(() => fim.Tocador.Tocando && fim.Tocador.Hora > antes + 0.2, "a volta do vídeo das 18h");
        }

        [UnityTest]
        public IEnumerator Abertura_ParadaCongelaOVideoEOsAvisos()
        {
            var abertura = _jogo.TelaDaAbertura;
            _jogo.ReverAbertura();
            yield return Ate(() => abertura.HoraDoVideo > 0.5, "o vídeo");

            yield return Parar();
            var hora = Video.time;
            yield return _entrada.Teclar(Key.Space);
            yield return _entrada.Clicar(abertura.Raiz);
            yield return _entrada.Teclar(Key.Escape);
            yield return new WaitForSecondsRealtime(1.5f);
            Assert.IsFalse(Video.isPlaying, "O vídeo continuou.");
            Assert.AreEqual(hora, Video.time, 0.05);
            Assert.AreEqual(TelaDaAbertura.Parte.Sistema, abertura.Agora);

            yield return Seguir();
            yield return Ate(() => abertura.HoraDoVideo > hora + 0.2, "a volta do vídeo");
            Assert.Less(abertura.HoraDoVideo, hora + 1.0, "O vídeo saltou.");

            yield return new WaitForSecondsRealtime(0.3f);
            yield return _entrada.Teclar(Key.Space); // vai aos avisos
            Assert.AreEqual(TelaDaAbertura.Parte.Avisos, abertura.Agora);
            yield return Parar(); // o vídeo do logo está carregando atrás
            var aviso = abertura.Aviso;
            yield return new WaitForSecondsRealtime(0.4f);
            yield return _entrada.Teclar(Key.Space);
            Assert.AreEqual(aviso, abertura.Aviso);
            yield return Seguir();
            for (var i = 0; i < 12; i++)
            {
                yield return new WaitForSecondsRealtime(0.3f);
                if (abertura.Agora != TelaDaAbertura.Parte.Avisos) break;
                yield return _entrada.Teclar(Key.Space);
            }
            Assert.AreEqual(TelaDaAbertura.Parte.Logo, abertura.Agora);
            yield return Ate(() => abertura.HoraDoVideo > 0.3, "o vídeo do logo");
        }

        [UnityTest]
        public IEnumerator VideoDas18h_ParadoNaHoraENoVideo_SemDesfazerAPausa()
        {
            var fim = _jogo.TelaDeRever;
            fim.Assistir("Finais/07-impressora", 7, Modo.SemRh);
            yield return Parar();
            yield return new WaitForSecondsRealtime(3f); // a badalada dura 2,2 s
            Assert.AreEqual(TelaDeFim.Parte.Hora, fim.Agora, "A hora andou.");
            yield return Seguir();
            yield return Ate(() => fim.Agora == TelaDeFim.Parte.Video && fim.Tocador.Hora > 1, "o vídeo", 20f);

            yield return Parar();
            var hora = fim.Tocador.Hora;
            yield return _entrada.Teclar(Key.Space);
            yield return _entrada.Clicar(fim.Raiz.Q("video"));
            yield return _entrada.Teclar(Key.Escape);
            yield return new WaitForSecondsRealtime(6f); // mais que o limite de carregar
            Assert.IsFalse(fim.Tocador.Tocando, "O vídeo continuou.");
            Assert.AreEqual(hora, fim.Tocador.Hora, 0.05);
            Assert.AreEqual(-1, fim.Tocador.HoraDoSom, "O som continuou.");
            Assert.AreSame(fim, _jogo.Pilha.Topo, "A pausa abriu.");
            yield return Seguir();
            yield return Ate(() => fim.Tocador.Tocando && fim.Tocador.Hora > hora + 0.2, "a volta do vídeo");
            Assert.Less(fim.Tocador.Hora, hora + 1.0, "O vídeo saltou.");

            yield return _entrada.Teclar(Key.Escape);
            Assert.AreSame(_jogo.Pausa, _jogo.Pilha.Topo);
            yield return Parar();
            yield return Seguir();
            Assert.IsFalse(fim.Tocador.Tocando, "Voltar do painel desfez a pausa.");
            Assert.IsTrue(AudioListener.pause);
        }
    }
}
