using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace SegueEmAnexo
{
    public enum Volume { Geral, Musica, Efeitos, Videos }

    public enum AbaDeOpcoes { Som, Tela, Jogo, Conforto }

    /// <summary>Opções deste computador. Ficam fora do save: valem para os três. Mudam na hora e avisam por <see cref="Mudaram"/>.</summary>
    [AutoStaticsCleanup]
    public static partial class Opcoes
    {
        /// <summary>Volumes vão de 0 (mudo) até este valor.</summary>
        public const int VolumeMaximo = 10;

        private static readonly string[] ChavesDeVolume = { "volume.geral", "volume.musica", "volume.efeitos", "volume.videos" };
        private static readonly int[] VolumesPadrao = { 8, 5, 7, 7 };
        private static readonly int[] TamanhosDoTexto = { 100, 125, 150 };

        private static IArmarioDeOpcoes _armario;
        private static int[] _volumes;
        private static bool _menosMovimento, _menosClarao, _vsync, _pausar, _lidas;
        private static int _texto;

        public static event Action Mudaram;

        /// <summary>Os testes e o roteiro trocam.</summary>
        public static IArmarioDeOpcoes Armario
        {
            get => _armario ??= new ArmarioDoComputador();
            set
            {
                _armario = value;
                _lidas = false;
                Mudaram?.Invoke();
            }
        }

        public static int VolumeDe(Volume qual)
        {
            Ler();
            return _volumes[(int)qual];
        }

        public static void MudarVolume(Volume qual, int valor)
        {
            Ler();
            _volumes[(int)qual] = Mathf.Clamp(valor, 0, VolumeMaximo);
            Guardar(ChavesDeVolume[(int)qual], _volumes[(int)qual]);
        }

        /// <summary>Quem anima consulta a cada quadro.</summary>
        public static bool MenosMovimento
        {
            get { Ler(); return _menosMovimento; }
            set { Ler(); Guardar("conforto.menos-movimento", _menosMovimento = value); }
        }

        /// <summary>Quem muda o brilho da tela consulta a cada quadro.</summary>
        public static bool MenosClarao
        {
            get { Ler(); return _menosClarao; }
            set { Ler(); Guardar("conforto.menos-clarao", _menosClarao = value); }
        }

        /// <summary>100, 125 ou 150.</summary>
        public static int TamanhoDoTexto
        {
            get { Ler(); return _texto; }
            set { Ler(); Guardar("conforto.texto", _texto = Array.IndexOf(TamanhosDoTexto, value) >= 0 ? value : 100); }
        }

        public static bool VSync
        {
            get { Ler(); return _vsync; }
            set { Ler(); Guardar("tela.vsync", _vsync = value); }
        }

        /// <summary>O jogo e o som param quando a janela perde o foco.</summary>
        public static bool PausarSemFoco
        {
            get { Ler(); return _pausar; }
            set { Ler(); Guardar("jogo.pausar-sem-foco", _pausar = value); }
        }

        /// <summary>Modo e resolução, ou vazio para o padrão. Quem lê e escreve é <see cref="TelaDoJogo"/>.</summary>
        public static string Tela
        {
            get => Armario.Ler("tela", "");
            set => Armario.Guardar("tela", value);
        }

        /// <summary>Número do último save usado; o primeiro, se nenhum foi.</summary>
        public static int UltimoSave
        {
            get => Mathf.Clamp(Armario.Ler("ultimo-save", 1), 1, RepositorioDeSaves.Quantidade);
            set => Armario.Guardar("ultimo-save", value);
        }

        /// <summary>A abertura completa só passa na primeira vez.</summary>
        public static bool AberturaVista
        {
            get => Armario.Ler("abertura-vista", 0) == 1;
            set => Armario.Guardar("abertura-vista", value ? 1 : 0);
        }

        /// <summary>Volta uma aba ao padrão. Modo e resolução ficam: eles pedem confirmação.</summary>
        public static void Restaurar(AbaDeOpcoes aba)
        {
            switch (aba)
            {
                case AbaDeOpcoes.Som:
                    for (var i = 0; i < VolumesPadrao.Length; i++) MudarVolume((Volume)i, VolumesPadrao[i]);
                    break;
                case AbaDeOpcoes.Tela:
                    VSync = true;
                    break;
                case AbaDeOpcoes.Jogo:
                    PausarSemFoco = true;
                    break;
                case AbaDeOpcoes.Conforto:
                    MenosMovimento = MenosClarao = false;
                    TamanhoDoTexto = 100;
                    break;
            }
        }

        /// <returns>Falso se o disco não deixou.</returns>
        public static bool Gravar()
        {
            try
            {
                Armario.Gravar();
                return true;
            }
            catch (Exception e)
            {
                Debug.LogWarning("Opções não gravadas: " + e.Message);
                return false;
            }
        }

        /// <summary>Volume para um AudioSource. Ao quadrado, porque o ouvido não percebe amplitude de forma linear.</summary>
        public static float Ganho(Volume qual)
        {
            var parte = (float)VolumeDe(qual) / VolumeMaximo;
            return parte * parte;
        }

        private static void Ler()
        {
            if (_lidas) return;
            _lidas = true;
            _volumes = new int[VolumesPadrao.Length];
            for (var i = 0; i < _volumes.Length; i++) _volumes[i] = Mathf.Clamp(Armario.Ler(ChavesDeVolume[i], VolumesPadrao[i]), 0, VolumeMaximo);
            _menosMovimento = Armario.Ler("conforto.menos-movimento", 0) == 1;
            _menosClarao = Armario.Ler("conforto.menos-clarao", 0) == 1;
            _texto = Armario.Ler("conforto.texto", 100);
            if (Array.IndexOf(TamanhosDoTexto, _texto) < 0) _texto = 100;
            _vsync = Armario.Ler("tela.vsync", 1) == 1;
            _pausar = Armario.Ler("jogo.pausar-sem-foco", 1) == 1;
        }

        private static void Guardar(string chave, bool valor) => Guardar(chave, valor ? 1 : 0);

        private static void Guardar(string chave, int valor)
        {
            Armario.Guardar(chave, valor);
            Mudaram?.Invoke();
        }
    }
}
