using System;

namespace SegueEmAnexo
{
    /// <summary>O fogo da sexta: as janelas que queimam, a passagem para a vizinha e as palavras que ele come.</summary>
    internal sealed class Fogo
    {
        private readonly NumerosDoFogo _numeros;
        private readonly Mesa _mesa;
        private readonly Email _email;
        private readonly JanelaDaMesa _janelaDoEmail;
        private readonly Sorteio _sorteio;
        private readonly Diario _diario;
        private float _passa, _come;

        public Fogo(NumerosDoFogo numeros, Mesa mesa, Email email, Sorteio sorteio, Diario diario)
        {
            _numeros = numeros;
            _mesa = mesa;
            _email = email;
            _janelaDoEmail = mesa.Janela(Alvo.Email);
            _sorteio = sorteio;
            _diario = diario;
        }

        public int Quantas { get; private set; }
        public bool Aceso => Quantas > 0;

        public void Incendiar(JanelaDaMesa janela)
        {
            if (janela.EmChamas || !janela.NaTela) return;
            if (!Aceso) _passa = 0;
            if (janela == _janelaDoEmail) _come = 0;
            janela.EmChamas = true;
            Quantas++;
            _diario.Contar(Aconteceu.PegouFogo, alvo: janela.Id, x: janela.Area.CentroX, y: janela.Area.CentroY);
        }

        public void Apagar(JanelaDaMesa janela)
        {
            if (!janela.EmChamas) return;
            janela.EmChamas = false;
            Quantas--;
            _passa = 0; // quem apaga ganha fôlego: a próxima vizinha só pega depois de um intervalo inteiro
            _diario.Contar(Aconteceu.ApagouFogo, alvo: janela.Id, x: janela.Area.CentroX, y: janela.Area.CentroY);
        }

        /// <summary>O cooler soprou: todas as vizinhas pegam.</summary>
        public void Espalhar(JanelaDaMesa janela)
        {
            foreach (var vizinha in janela.Modelo.Vizinhas) Incendiar(_mesa.Janela(vizinha));
        }

        public void Passar(float dt)
        {
            if (!Aceso) return;
            _passa += dt;
            if (_passa >= _numeros.PassaEm)
            {
                _passa = 0;
                PassarParaAVizinha();
            }
            if (!_janelaDoEmail.EmChamas || !_janelaDoEmail.NaTela) return;
            _come += dt;
            if (_come < _numeros.PorPalavra) return;
            _come = 0;
            ComerPalavras(1);
        }

        /// <returns>Quantas sumiram de verdade.</returns>
        public int ComerPalavras(int quantas)
        {
            for (var i = 0; i < quantas; i++)
            {
                var palavra = _email.Queimar(_sorteio);
                if (palavra < 0) return i;
                _diario.Contar(Aconteceu.PalavraQueimou, valor: palavra, x: _janelaDoEmail.Area.CentroX, y: _janelaDoEmail.Area.CentroY);
            }
            return quantas;
        }

        private void PassarParaAVizinha()
        {
            foreach (var janela in _mesa.TodasAsJanelas)
            {
                if (!janela.EmChamas || !janela.NaTela) continue;
                foreach (var id in janela.Modelo.Vizinhas)
                {
                    var vizinha = _mesa.Janela(id);
                    if (vizinha.EmChamas || !vizinha.NaTela) continue;
                    Incendiar(vizinha);
                    return;
                }
            }
        }
    }

    /// <summary>A barra de travamento. Só esta classe mexe nela.</summary>
    internal sealed class Travamento
    {
        private readonly NumerosDoTravamento _numeros;
        private readonly Diario _diario;

        public Travamento(NumerosDoTravamento numeros, Diario diario)
        {
            _numeros = numeros;
            _diario = diario;
        }

        /// <summary>De 0 a 100.</summary>
        public float Valor { get; private set; }
        public float Pico { get; private set; }
        public bool Cheio => Valor >= 100;

        /// <param name="abafado">Há barulho demais: os avisos se perdem.</param>
        public void Subir(int abertos, float dt, bool abafado)
        {
            var antes = Valor;
            Valor = Math.Min(100, Valor + abertos * dt / _numeros.SegundosPorPonto);
            Pico = Math.Max(Pico, Valor);
            if (abafado) return;
            foreach (var aviso in _numeros.Avisos)
                if (antes < aviso && Valor >= aviso) _diario.Contar(Aconteceu.TravamentoSubiu, valor: aviso);
        }

        public void Aliviar() => Valor = Math.Max(0, Valor - _numeros.Alivio);
    }
}
