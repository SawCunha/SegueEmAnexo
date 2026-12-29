using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>
    /// Os navios que empurram as janelas: o mar entra pela esquerda, atrás delas, na mesma medida em que elas vão para a direita. Uma fila
    /// pequena sai do estreito, e a placa em cima dele diz o que resolve. Resolvido, o mar recua junto com as janelas.
    /// </summary>
    internal sealed class Navios
    {
        private const float Largura = 1600f, Fila = 400f, PorSegundo = 60f, SaiDoEstreito = 980f, Vao = 190f;
        private const int Fileiras = 3, NaFila = 4, Pequenos = 5;

        private readonly VisualElement _mar, _faixa, _pequenos, _placa;
        private readonly VisualElement[] _fileiras = new VisualElement[Fileiras], _saindo = new VisualElement[Pequenos];
        private Caos _caos;
        private JanelaDaMesa _email;
        private bool _aparece = true, _aberto = true;
        private float _relogio, _entrou = -1f;

        /// <param name="mar">Atrás das janelas.</param>
        /// <param name="aviso">Na frente delas.</param>
        public Navios(PecasDaMesa pecas, VisualElement mar, VisualElement aviso, DadosDoCaos dados, TabelaDeTextos textos, ModeloDeJanela estreito)
        {
            _mar = Montagem.Novo("mar", mar);
            _mar.name = "mar";
            _faixa = Montagem.Novo("mar-faixa", _mar, true);
            Montagem.Novo("mar-espuma", _faixa).style.backgroundImage = pecas.Fundo("mar_espuma");
            var sorteio = new SorteioDoEnfeite(4);
            for (var i = 0; i < 48; i++)
            {
                var onda = Montagem.Novo("ponto", _faixa);
                onda.Mover(Largura - 60f - i * 32f, sorteio.Entre(20f, 830f));
                pecas.Imagem("mar_onda", onda);
            }
            for (var f = 0; f < Fileiras; f++)
            {
                _fileiras[f] = Montagem.Novo("ponto", _faixa, true);
                for (var i = 0; i < NaFila; i++)
                {
                    var navio = Montagem.Novo("ponto", _fileiras[f]);
                    navio.Mover(Largura - 170f - 70f * (f == 1 ? 1 : 0) - i * Fila, 160f + f * 270f);
                    pecas.Imagem("navio_" + "abc"[(f + i) % 3], navio);
                }
            }
            _pequenos = Montagem.Novo("ponto", mar);
            for (var i = 0; i < Pequenos; i++)
            {
                _saindo[i] = Montagem.Novo("ponto", _pequenos, true);
                pecas.Imagem("navio_" + "abc"[i % 3], _saindo[i]).Escalar(0.3f, 0.3f);
            }
            _placa = Montagem.Placa(pecas, aviso, dados, textos, comSelo: true);
            _placa.AddToClassList("placa-solta");
            _placa.AddToClassList("placa-do-estreito");
            _placa.Q(className: "placa-texto").RemoveFromHierarchy(); // quem fala é o navio
            Montagem.Escrito("balao navio-fala", _faixa, textos.De($"caos.{dados.Id}.texto"));
            // À direita do estreito, onde a câmera já foi empurrada: em cima dele nasce a peça.
            _placa.style.left = estreito.X + estreito.Largura + 10f;
            Mostrar(false);
            Avisar(false);
        }

        public void Ligar(Caos caos, JanelaDaMesa email)
        {
            _caos = caos;
            _email = email;
            Mostrar(false);
        }

        public void Desenhar(float dt)
        {
            if (_caos.Aberto != _aberto) Avisar(_caos.Aberto);
            var aparece = _caos.Aberto || _aparece && _email.EmpurraoX > 1f;
            if (aparece != _aparece) Mostrar(aparece);
            if (!aparece) return;
            _relogio += dt;
            var entrou = Mathf.Min(Largura, _email.EmpurraoX);
            if (entrou != _entrou) _faixa.Mover((_entrou = entrou) - Largura, 0f);
            for (var i = 0; i < Pequenos; i++)
            {
                var anda = (Opcoes.MenosMovimento ? 0f : _relogio * PorSegundo) + i * Vao;
                _saindo[i].Mover(SaiDoEstreito + anda % (Pequenos * Vao), 960f);
            }
            if (Opcoes.MenosMovimento) return;
            for (var f = 0; f < Fileiras; f++) _fileiras[f].Mover(0f, 6f * Mathf.Sin(_relogio * 2f + f * 2f));
        }

        private void Mostrar(bool sim)
        {
            _mar.Mostrar(_aparece = sim);
            _pequenos.Mostrar(sim);
            _relogio = 0f;
        }

        private void Avisar(bool sim) => _placa.Mostrar(_aberto = sim);
    }
}
