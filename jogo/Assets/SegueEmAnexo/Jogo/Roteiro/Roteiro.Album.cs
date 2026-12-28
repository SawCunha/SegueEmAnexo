using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    // O álbum do roteiro: vazio, com pista, com um final e com todos os que o jogo tem, e os vídeos revistos em sequência, para medir a memória.
    public sealed partial class Roteiro
    {
        private const int Revistos = 24;

        private JanelaDoAlbum Janela => _jogo.JanelaDoAlbum;

        private IEnumerator Album()
        {
            var antes = ServicoDeSaves.Atual.Numero;
            var finais = LeitorDaPartida.LerFinais();
            foreach (var tamanho in new[] { 100, 150 })
            {
                ServicoDeSaves.Apagar(3);
                ServicoDeSaves.Abrir(3); // um save sem finais vistos
                Opcoes.TamanhoDoTexto = tamanho;
                _jogo.Menu.Mostrar();
                var save = ServicoDeSaves.Atual;
                yield return AbrirAlbum();
                yield return Capturar($"album{tamanho}-vazio");
                yield return _entrada.Teclar(Key.Escape);

                var primeiro = finais.Todos[0];
                save.GuardarPista(primeiro.Id, Modo.SemRh, new Pista { Icone = primeiro.Combinacao[0].Icone });
                yield return AbrirAlbum();
                yield return Capturar($"album{tamanho}-com-pista");
                yield return _entrada.Teclar(Key.Escape);

                var ultimo = finais.Todos[finais.Todos.Count - 1];
                save.GuardarFinal(ultimo.Id, Modo.SemRh);
                _jogo.Menu.Mostrar();
                yield return AbrirAlbum();
                Conferir("o álbum abre na moldura nova", Selecionado("moldura-" + ultimo.Id));
                yield return Capturar($"album{tamanho}-um-final-novo");
                yield return _entrada.Teclar(Key.Escape);

                foreach (var final in finais.Todos)
                {
                    save.GuardarFinal(final.Id, Modo.SemRh);
                    if (final != ultimo) save.VerVideo(final.Id, Modo.SemRh);
                }
                _jogo.Menu.Mostrar();
                yield return AbrirAlbum();
                foreach (var final in finais.Todos)
                {
                    yield return _entrada.Clicar(Achar(Janela, "moldura-" + final.Id));
                    yield return Capturar($"album{tamanho}-final-{final.Id}");
                    yield return _entrada.Clicar(Achar(Janela, "detalhe"));
                    for (var i = 0; i < 40 && !Selecionado("rever"); i++) yield return _entrada.Teclar(Key.DownArrow);
                    Conferir("as setas rolam a história até o botão", Selecionado("rever"));
                    yield return Capturar($"album{tamanho}-final-{final.Id}-embaixo");
                }
                yield return _entrada.Teclar(Key.Escape);
                Conferir("Esc volta ao menu", _jogo.Pilha.Topo == _jogo.Menu && Selecionado("album"));
            }
            Opcoes.TamanhoDoTexto = 100;
            ServicoDeSaves.Abrir(antes);
            _jogo.Menu.Mostrar();
        }

        private IEnumerator AbrirAlbum()
        {
            yield return _entrada.Clicar(Achar(_jogo.Menu, "album"));
            Conferir("o menu abre o álbum", _jogo.Pilha.Topo == Janela);
        }

        /// <summary>Revê os vídeos um atrás do outro, sem sair do álbum. Se algum ficasse na memória, ela subiria a cada volta.</summary>
        private IEnumerator VideosEmSequencia()
        {
            var finais = LeitorDaPartida.LerFinais().Todos.Select(f => f.Id).ToArray();
            foreach (var final in finais)
            {
                ServicoDeSaves.Atual.GuardarFinal(final, Modo.SemRh);
                ServicoDeSaves.Atual.VerVideo(final, Modo.SemRh);
            }
            // Com uma sexta já aberta, o que ela carregou continua na memória: é o caso mais pesado.
            yield return _entrada.Clicar(Achar(_jogo.Menu, "jogar"));
            yield return Ate(() => _jogo.Pilha.Topo == _jogo.TelaDaPartida, 10f, "uma sexta abre antes do álbum");
            yield return SairDaPartida();
            yield return AbrirAlbum();
            for (var i = 0; i < Revistos; i++)
            {
                yield return _entrada.Clicar(Achar(Janela, "moldura-" + finais[i % finais.Length]));
                yield return _entrada.Clicar(Achar(Janela, "rever"));
                var segundos = i < finais.Length ? 20.0 : 4.0;
                var limite = Time.realtimeSinceStartup + 40f;
                while (!(_jogo.TelaDeRever.Tocador?.Hora >= segundos) && Time.realtimeSinceStartup < limite) yield return null;
                var aberto = Memoria();
                yield return _entrada.Teclar(Key.Space);
                Conferir($"vídeo {i + 1} volta ao álbum", _jogo.Pilha.Topo == Janela && Selecionado("rever"));
                yield return Esperar(0.5f);
                Debug.Log($"ROTEIRO revisto {i + 1}, final {finais[i % finais.Length]}: {aberto} MB com ele aberto, {Memoria()} MB depois");
            }
            yield return _entrada.Teclar(Key.Escape);
        }
    }
}
