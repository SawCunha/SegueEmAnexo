using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace Desempenho
{
    /// <summary>
    /// Grava o que sai da Unity para conferir fora dela. "emendas": cada laço passando pela emenda, nos três tipos de carga.
    /// "camadas": as três da partida juntas por 95 s, com volume zero no começo, uma travada e uma pausa no caminho.
    /// </summary>
    public sealed class TesteDeSom : MonoBehaviour
    {
        private Rodada _rodada;
        private string _pasta;

        public void Comecar(Rodada rodada)
        {
            _rodada = rodada;
            _pasta = Argumentos.De("saida", "som");
            Directory.CreateDirectory(_pasta);
            StartCoroutine(Argumentos.De("som", "emendas") == "emendas" ? Emendas() : Camadas());
        }

        private static AudioClip[] Clipes(Pecas p, string carga) => carga switch
        {
            "NaMemoria" => p.naMemoria, "Descomprimido" => p.descomprimidos, _ => p.fluxo
        };

        private static (AudioSource, Gravador) Fonte(AudioClip clipe, float segundos)
        {
            var g = new GameObject(clipe.name);
            var fonte = g.AddComponent<AudioSource>();
            fonte.playOnAwake = false;
            fonte.clip = clipe;
            fonte.loop = true;
            var gravador = g.AddComponent<Gravador>();
            gravador.Reservar(segundos);
            return (fonte, gravador);
        }

        private static IEnumerator Carregar(AudioClip[] clipes)
        {
            foreach (var c in clipes) c.LoadAudioData();
            foreach (var c in clipes) while (c.loadState == AudioDataLoadState.Loading) yield return null;
        }

        private IEnumerator Emendas()
        {
            foreach (var carga in new[] { "NaMemoria", "Descomprimido", "Fluxo" })
            {
                var clipes = Clipes(_rodada.Pecas, carga);
                yield return Carregar(clipes);
                var fontes = new (AudioSource fonte, Gravador gravador)[clipes.Length];
                var hora = AudioSettings.dspTime + 1.0;
                for (var i = 0; i < clipes.Length; i++)
                {
                    fontes[i] = Fonte(clipes[i], 10f);
                    var c = clipes[i];
                    if (c.length > 8f) fontes[i].fonte.timeSamples = c.samples - 4 * c.frequency; // entra 4 s antes da emenda
                    fontes[i].fonte.PlayScheduled(hora);
                    fontes[i].gravador.Ligado = true;
                }
                yield return new WaitForSecondsRealtime(10.5f);
                foreach (var (fonte, gravador) in fontes)
                {
                    gravador.Gravar($"{_pasta}/{carga}-{fonte.clip.name}", FormattableString.Invariant($"{hora:F6} {fonte.clip.samples} {fonte.clip.frequency} {fonte.clip.loadType}"));
                    Destroy(fonte.gameObject);
                }
                yield return null;
            }
            Acabar();
        }

        private IEnumerator Camadas()
        {
            var carga = Argumentos.De("carga", "NaMemoria");
            var clipes = Array.FindAll(Clipes(_rodada.Pecas, carga), c => c.name.StartsWith("musica_partida", StringComparison.Ordinal));
            Array.Sort(clipes, (a, b) => string.CompareOrdinal(a.name, b.name));
            yield return Carregar(clipes);
            var fontes = new (AudioSource fonte, Gravador gravador)[3];
            var hora = AudioSettings.dspTime + 0.5;
            for (var i = 0; i < 3; i++)
            {
                fontes[i] = Fonte(clipes[i], 100f);
                fontes[i].fonte.volume = i == 0 ? 0.5f : 0f; // só a primeira se ouve no começo
                fontes[i].fonte.priority = 0;
                fontes[i].fonte.PlayScheduled(hora);
                fontes[i].gravador.Ligado = true;
            }
            var virtuais = "";
            yield return new WaitForSecondsRealtime(12f);
            foreach (var (f, _) in fontes) virtuais += f.isVirtual ? "v" : "r";
            for (var t = 0f; t < 2f; t += Time.unscaledDeltaTime) // as outras entram em 2 s
            {
                fontes[1].fonte.volume = fontes[2].fonte.volume = t / 4f;
                yield return null;
            }
            yield return new WaitForSecondsRealtime(16f);
            System.Threading.Thread.Sleep(500); // travada aos 30 s
            yield return new WaitForSecondsRealtime(9.5f);
            AudioListener.pause = true; // pausa aos 40 s
            yield return new WaitForSecondsRealtime(3f);
            AudioListener.pause = false;
            yield return new WaitForSecondsRealtime(52f); // passa pela emenda, aos 77 s de música
            for (var i = 0; i < 3; i++)
                fontes[i].gravador.Gravar($"{_pasta}/camadas-{carga}-{i + 1}", FormattableString.Invariant($"{hora:F6} {clipes[i].samples} {clipes[i].frequency} {clipes[i].loadType} {virtuais} {fontes[i].fonte.timeSamples}"));
            Acabar();
        }

        private static void Acabar()
        {
            Debug.Log("FIM DA RODADA");
            Application.Quit();
        }
    }
}
