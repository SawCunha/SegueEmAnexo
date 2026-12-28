using System;
using System.Collections.Generic;
using System.Linq;

namespace Arremesso.Regras
{
    /// <summary>
    /// Os três caos do final 9. Só existem depois que a ala emenda o feriado:
    /// silêncio, ícones que caem, a prova de que você é gente e a webcam.
    /// </summary>
    public sealed partial class Sexta
    {
        // Números que o documento não dá. O primeiro minuto do feriado é só silêncio.
        public const float HoraDosIcones = 360f;
        public const float HoraDaProva = 440f;
        public const float HoraDaWebcam = 520f;
        public const float SegundosEntreQuedas = 5f;
        public const float SegundosDaQueda = 8f;

        public const string PaoDeQueijo = "Pão de queijo";
        public static readonly IReadOnlyList<string> Prova = new[] { "Semáforo", PaoDeQueijo, "Tõezim", PaoDeQueijo, "Mimosa", PaoDeQueijo };

        static readonly Icone[] QueCaem = { Icone.Bombeirim, Icone.Cooler, Icone.Clipe, Icone.Mudo, Icone.Calculadora, Icone.Player, Icone.Cafe, Icone.Temperatura };

        readonly Dictionary<Icone, float> _caindo = new();
        readonly HashSet<int> _marcados = new();
        Queue<Icone> _vaoCair;
        Icone? _naMao;
        float _proximaQueda;
        bool _provaAberta, _webcamAberta;

        /// <summary>Ícones que chegaram ao chão. Para o final 9 valem como arremesso, mas não entram na conta de arremessos do jogador.</summary>
        public int Quedas { get; private set; }
        public IEnumerable<Icone> Caindo => _caindo.Keys;
        public IReadOnlyCollection<int> Marcados => _marcados;

        bool FaltaNoFeriado => _caos.Contains(Caos.IconesCaindo) || _caos.Contains(Caos.ProvaDeGente) || _caos.Contains(Caos.Webcam);

        /// <summary>De 0, no lugar, a 1, no chão.</summary>
        public float Queda(Icone icone) => _caindo.TryGetValue(icone, out float s) ? s / SegundosDaQueda : 0f;

        void PassarFeriado(float dt)
        {
            if (_vaoCair == null && Tempo >= HoraDosIcones)
            {
                _vaoCair = new Queue<Icone>(QueCaem.OrderBy(_ => _sorte.Next()));
                _proximaQueda = 0f;
                _caos.Add(Caos.IconesCaindo);
                Avisou?.Invoke("Os ícones estão se soltando.");
            }
            if (!_provaAberta && Tempo >= HoraDaProva)
            {
                _provaAberta = true;
                _caos.Add(Caos.ProvaDeGente);
                Avisou?.Invoke("Prove que você é gente.");
            }
            if (!_webcamAberta && Tempo >= HoraDaWebcam)
            {
                _webcamAberta = true;
                _caos.Add(Caos.Webcam);
                Avisou?.Invoke("A webcam abriu e pede uma selfie.");
            }
            if (!_caos.Contains(Caos.IconesCaindo)) return;

            _proximaQueda -= dt;
            if (_proximaQueda <= 0f && _vaoCair.Count > 0)
            {
                _proximaQueda = SegundosEntreQuedas;
                _caindo[_vaoCair.Dequeue()] = 0f;
            }
            foreach (var icone in _caindo.Keys.ToArray())
            {
                if (icone == _naMao) continue;
                _caindo[icone] += dt;
                if (_caindo[icone] < SegundosDaQueda) continue;
                Quedas++;
                Avisou?.Invoke("Um ícone caiu no chão.");
                TirarDaQueda(icone);
            }
        }

        /// <summary>Na mão, o ícone não cai.</summary>
        public void Segurar(Icone icone) => _naMao = icone;
        public void Largar() => _naMao = null;

        /// <summary>O ícone que caía foi solto com calma: volta ao lugar.</summary>
        public bool Devolver(Icone icone) => Fim == Fim.EmAndamento && TirarDaQueda(icone);

        bool TirarDaQueda(Icone icone)
        {
            if (!_caindo.Remove(icone)) return false;
            if (_caindo.Count > 0 || _vaoCair.Count > 0) return true;
            _caos.Remove(Caos.IconesCaindo);
            // Só alivia se nenhum caiu nem voou.
            if (Quedas == 0 && Arremessos == 0) Resolveu("Todos os ícones no lugar.");
            return true;
        }

        /// <summary>Clicou numa figura da prova. Errou: começa de novo.</summary>
        public void Marcar(int figura)
        {
            if (Fim != Fim.EmAndamento || !_caos.Contains(Caos.ProvaDeGente)) return;
            if (Prova[figura] != PaoDeQueijo) { _marcados.Clear(); return; }
            _marcados.Add(figura);
            if (_marcados.Count < Prova.Count(p => p == PaoDeQueijo)) return;
            _caos.Remove(Caos.ProvaDeGente);
            Resolveu("Aprovado como “gente, sabor humano”.");
        }

        /// <summary>A selfie só mostra uma cadeira vazia. Vai assim mesmo.</summary>
        public bool EnviarSelfie() =>
            Fim == Fim.EmAndamento && _caos.Remove(Caos.Webcam) && Resolveu("Selfie enviada.");
    }
}
