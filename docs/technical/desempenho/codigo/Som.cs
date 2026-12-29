using System;
using System.IO;
using UnityEngine;

namespace Desempenho
{
    /// <summary>Fica junto do AudioListener e zera a mistura final. Não usa volume zero, que faria a Unity parar de calcular as vozes.</summary>
    public sealed class Silenciador : MonoBehaviour
    {
        private void OnAudioFilterRead(float[] dados, int canais) => Array.Clear(dados, 0, dados.Length);
    }

    /// <summary>Copia o que sai de uma fonte, na linha do áudio, com a hora do primeiro bloco.</summary>
    public sealed class Gravador : MonoBehaviour
    {
        private float[] _tudo;
        private volatile int _n;
        private double _inicio = -1, _esperado;
        private int _taxa, _saltos;
        public volatile bool Ligado;

        public void Reservar(float segundos)
        {
            _taxa = AudioSettings.outputSampleRate;
            _tudo = new float[(int)(segundos * _taxa)];
        }

        private void OnAudioFilterRead(float[] dados, int canais)
        {
            if (!Ligado || _tudo == null) return;
            var agora = AudioSettings.dspTime;
            if (_inicio < 0) _inicio = _esperado = agora;
            if (Math.Abs(agora - _esperado) > 0.0005) _saltos++; // faltou ou sobrou bloco
            var quadros = dados.Length / canais;
            for (var i = 0; i < quadros && _n < _tudo.Length; i++) _tudo[_n++] = dados[i * canais];
            _esperado = agora + (double)quadros / _taxa;
        }

        /// <summary>float32, um canal. O texto ao lado guarda a taxa, a hora do primeiro bloco e quantos blocos fugiram da hora.</summary>
        public void Gravar(string arquivo, string extra)
        {
            Ligado = false;
            var bytes = new byte[_n * 4];
            Buffer.BlockCopy(_tudo, 0, bytes, 0, bytes.Length);
            File.WriteAllBytes(arquivo + ".f32", bytes);
            File.WriteAllText(arquivo + ".txt", FormattableString.Invariant($"{_taxa} {_inicio:F6} {_saltos} {extra}\n"));
        }
    }
}
