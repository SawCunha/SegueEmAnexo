using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>A barra de tarefas: travamento, temperatura, bateria e relógio. Só lê a sexta; texto e imagem mudam quando o valor muda.</summary>
    internal sealed class BarraDaPartida
    {
        // Temperatura e bateria são só enfeite: uma acompanha o travamento, a outra, o dia.
        private const float Fria = 30f, GrausPorPonto = 0.29f;
        private const float DuracaoDoTranco = 0.3f;
        private const int Minutos = 60;

        private readonly Label _porcento, _graus, _carga, _hora;
        private readonly VisualElement _relogio;
        private readonly VisualElement _cheio, _cara, _termometro, _bateria;
        private readonly StyleBackground[] _caras, _termometros, _baterias;
        private readonly string[] _porcentos = new string[101];
        private readonly float _alto, _critico, _abre, _fecha;
        private int _travamento = -1, _nivel = -1, _minuto = -1, _temperatura = -1, _cargaAgora = -1, _calor = -1, _desenhoDaBateria = -1;
        private bool _abafada, _alvo;
        private float _tranco = DuracaoDoTranco;

        public BarraDaPartida(PecasDaMesa pecas, VisualElement raiz, Numeros numeros)
        {
            _alto = numeros.Travamento.Avisos[0];
            _critico = numeros.Travamento.Avisos[numeros.Travamento.Avisos.Count - 1];
            _abre = numeros.Sexta.Abre;
            _fecha = numeros.Sexta.Fecha;
            _porcento = raiz.Q<Label>("porcento");
            _graus = raiz.Q<Label>("graus");
            _carga = raiz.Q<Label>("carga");
            _hora = raiz.Q<Label>("hora");
            _relogio = raiz.Q("relogio");
            _cheio = raiz.Q("cheio");
            _cara = raiz.Q("cara");
            _termometro = raiz.Q("termometro");
            _bateria = raiz.Q("bateria");
            _caras = new[] { pecas.Fundo("travamento_cara_bem"), pecas.Fundo("travamento_cara_suando"), pecas.Fundo("travamento_cara_mal"), pecas.Fundo("travamento_cara_travado") };
            _termometros = new[] { pecas.Fundo("termometro_frio"), pecas.Fundo("termometro_normal"), pecas.Fundo("termometro_quente") };
            _baterias = new[] { pecas.Fundo("bateria_critica"), pecas.Fundo("bateria_baixa"), pecas.Fundo("bateria_meia"), pecas.Fundo("bateria_cheia") };
            for (var i = 0; i < _porcentos.Length; i++) _porcentos[i] = Textos.De("mesa.barra.porcento", i);
        }

        /// <summary>O relógio levou uma pancada.</summary>
        public void Reagir() => _tranco = 0f;

        /// <param name="alvo">O relógio é o alvo da dica: ganha a moldura de alvo.</param>
        public void Desenhar(Sexta sexta, bool alvo, float dt)
        {
            if (alvo != _alvo) _relogio.EnableInClassList("relogio--alvo", _alvo = alvo);
            if (_tranco < DuracaoDoTranco)
            {
                _tranco += dt;
                var escala = Opcoes.MenosMovimento || _tranco >= DuracaoDoTranco ? 1f : 1f + 0.1f * Mathf.Sin(Mathf.PI * _tranco / DuracaoDoTranco);
                _relogio.Escalar(escala, escala);
            }
            if (sexta.AvisosAbafados != _abafada)
            {
                _abafada = sexta.AvisosAbafados;
                _travamento = -1; // a cara e as cores mudam mesmo com o número parado
            }
            var travamento = Mathf.Clamp((int)sexta.Travamento, 0, 100);
            if (travamento != _travamento) Travar(travamento);
            var minuto = Mathf.FloorToInt(sexta.Relogio * Minutos + 0.001f);
            if (minuto == _minuto) return;
            _minuto = minuto;
            _hora.text = Textos.De("mesa.barra.hora", (minuto / Minutos).ToString("00"), (minuto % Minutos).ToString("00"));
            var carga = Mathf.Clamp(Mathf.RoundToInt(100f * (_fecha - sexta.Relogio) / (_fecha - _abre)), 1, 100);
            if (carga == _cargaAgora) return;
            _carga.text = _porcentos[_cargaAgora = carga];
            Trocar(_bateria, _baterias, ref _desenhoDaBateria, carga <= 10 ? 0 : carga <= 30 ? 1 : carga <= 70 ? 2 : 3);
        }

        // Com o áudio alto, o número continua certo, mas a barra não avisa de nada: nem cara, nem cor, nem calor.
        private void Travar(int travamento)
        {
            _travamento = travamento;
            _porcento.text = _porcentos[travamento];
            _cheio.style.translate = new Translate(Length.Percent(travamento - 100f), 0f);
            Trocar(_termometro, _termometros, ref _calor, _abafada ? 1 : travamento < 15 ? 0 : travamento < _alto ? 1 : 2);
            var graus = Mathf.RoundToInt(Fria + travamento * GrausPorPonto);
            if (graus != _temperatura) _graus.text = Textos.De("mesa.barra.graus", _temperatura = graus);
            if (!Trocar(_cara, _caras, ref _nivel, _abafada ? 0 : travamento >= 100 ? 3 : travamento >= _critico ? 2 : travamento >= _alto ? 1 : 0)) return;
            _cheio.EnableInClassList("cheio--alto", _nivel == 1);
            _cheio.EnableInClassList("cheio--critico", _nivel >= 2);
            _porcento.EnableInClassList("porcento--critico", _nivel >= 2);
        }

        private static bool Trocar(VisualElement onde, StyleBackground[] imagens, ref int atual, int nova)
        {
            if (atual == nova) return false;
            onde.style.backgroundImage = imagens[atual = nova];
            return true;
        }
    }
}
