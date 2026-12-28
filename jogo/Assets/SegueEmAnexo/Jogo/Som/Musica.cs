using UnityEngine;

namespace SegueEmAnexo
{
    /// <summary>O que se ouve ao fundo em cada tela. A música da partida é de <see cref="SomDaPartida"/>.</summary>
    public enum Tema { Silencio, Menu, Fim }

    /// <summary>A música do menu e a do fim. Uma sai enquanto a outra entra.</summary>
    public sealed class Musica
    {
        private const float Troca = 0.8f; // s

        private readonly AudioSource[] _fontes = new AudioSource[2];
        private readonly float[] _volumes = new float[2], _forcas = new float[2];

        public Musica(GameObject dono, BancoDeSons banco)
        {
            var nomes = new[] { "musica_menu", "musica_fim" };
            for (var i = 0; i < nomes.Length; i++)
            {
                var som = banco.Catalogo.De(nomes[i]);
                _fontes[i] = Som.CriarFonte(dono);
                _fontes[i].loop = true;
                _fontes[i].clip = banco.Clipe(som.Arquivos[0]);
                _volumes[i] = som.Volume;
            }
        }

        public Tema Tema { get; set; }

        public bool Tocando(Tema tema) => tema != Tema.Silencio && _fontes[(int)tema - 1].isPlaying;

        public void Atualizar(float passo)
        {
            for (var i = 0; i < _fontes.Length; i++)
            {
                var alvo = (int)Tema == i + 1 ? 1f : 0f;
                if (_forcas[i] == 0f && alvo == 0f) continue;
                _forcas[i] = Mathf.MoveTowards(_forcas[i], alvo, passo / Troca);
                _fontes[i].volume = _volumes[i] * _forcas[i] * Som.Ganho(Volume.Musica);
                if (_forcas[i] == 0f) _fontes[i].Stop();
                else if (!_fontes[i].isPlaying && !AudioListener.pause) _fontes[i].Play();
            }
        }
    }
}
