namespace SegueEmAnexo
{
    // O que os ícones e os caos dos finais 3, 4 e 6 trouxeram para o dia.
    public sealed partial class Sexta
    {
        private readonly bool[] _aprontou; // por final, a consequência já veio
        private int _farelo; // letras que ainda vão sair sozinhas
        private float _ritmoDoFarelo, _letraDoFarelo;

        /// <summary>Os colegas estão offline: ninguém escreve no chat, e o jogo ao vivo não distrai.</summary>
        public bool AlaOffline { get; private set; }
        /// <summary>O áudio de três horas toca alto: os avisos de perigo se perdem no barulho.</summary>
        public bool AvisosAbafados { get; private set; }
        /// <summary>O farelo do cookie está digitando sozinho.</summary>
        public bool Esfarelado => _farelo > 0;

        // ---------------------------------------------------------------- figurinha e cookie

        private void Colar(Icone icone, in Alvo alvo)
        {
            Contar(Aconteceu.Colou, icone, alvo, Email.Colar());
            FurarOEmail();
        }

        private void Esfarelar(EfeitoNoAlvo efeito)
        {
            _farelo = efeito.Quantas;
            _ritmoDoFarelo = efeito.PorSegundo;
            _letraDoFarelo = 0;
        }

        private void PassarOFarelo()
        {
            if (_farelo <= 0) return;
            _letraDoFarelo += _ritmoDoFarelo * Passo;
            if (_letraDoFarelo < 1) return;
            _letraDoFarelo -= 1;
            _farelo = PorLetra() ? _farelo - 1 : 0;
        }

        // ---------------------------------------------------------------- a peça

        private Area OndeFica(string id)
        {
            foreach (var lugar in _numeros.Lugares)
                if (lugar.Id == id) return lugar.Area;
            return Mesa.Janela(id).Area;
        }

        // Quem põe a peça depois da hora vê a consequência ali mesmo.
        private void ConferirConsequencias()
        {
            foreach (var peca in _pecas)
            {
                var hora = peca.Final.Consequencia;
                if (hora <= 0 || Relogio < hora || peca.Estado != EstadoDaPeca.NoEmail || _aprontou[peca.Indice]) continue;
                _aprontou[peca.Indice] = true;
                Contar(Aconteceu.Consequencia, peca);
            }
        }
    }
}
