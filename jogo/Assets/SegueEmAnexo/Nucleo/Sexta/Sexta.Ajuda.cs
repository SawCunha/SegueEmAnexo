using System;

namespace SegueEmAnexo
{
    // A ajuda de quem ainda não teve peça hoje: o ícone que pisca, o alvo e, por último, a rede, em que quase qualquer arremesso serve.
    public sealed partial class Sexta
    {
        /// <summary>Onde a rede pega um arremesso: o que está sempre à mão.</summary>
        private static readonly string[] AlvosDaRede = { "email", "chat", "camera", "gravador", "impressora", "teclado", "estreito", "bateria", "relogio" };

        /// <summary>De 0 a 3. No 2, o alvo também pisca; no 3, a rede.</summary>
        public int DegrauDaAjuda { get; private set; }

        /// <summary>O ícone e o alvo da pista, do degrau 2 até a primeira peça do dia sair. Null fora disso.</summary>
        public ArremessoCerto PistaComAlvo => DegrauDaAjuda >= 2 && _saidas == 0 ? PistaDe.Combinacao[0] : null;

        private bool _pistaDaAjuda; // foi a ajuda que escolheu PistaDe
        // A da ajuda se cala quando uma peça sai; a da reprise, não.
        private bool PistaCalada => _pistaDaAjuda && _saidas > 0;

        // Com a peça da pista já a caminho, ou tarde para combinar, o arremesso passa como em qualquer dia.
        private bool RedeLigada => DegrauDaAjuda == 3 && _saidas == 0 && Hora <= _numeros.Sexta.Final.LimiteSemPeca && PecaDe(PistaDe).Estado == EstadoDaPeca.Nenhuma;

        private static bool AlvoDaRede(in Alvo alvo) => alvo.Peca == null && Array.IndexOf(AlvosDaRede, alvo.Id) >= 0;

        private void PassarAAjuda()
        {
            var horas = _numeros.Sexta.Final.Ajuda;
            if (horas == null || _saidas > 0) return;
            var devido = 0;
            foreach (var hora in horas)
                if (Hora >= hora) devido++;
            // A rede é só para quem viu poucos.
            if (_contexto.Vistos.Count >= _numeros.Sexta.Final.RedeAte) devido = Math.Min(devido, 2);
            if (DegrauDaAjuda < devido) Subir();
        }

        /// <summary>Um degrau antes da hora, até o 2: a rede não se adianta. Depois que uma peça saiu, nada.</summary>
        internal void SubirAjuda()
        {
            if (_saidas == 0 && DegrauDaAjuda < 2) Subir();
        }

        private void Subir()
        {
            if (PistaDe == null)
            {
                PistaDe = SortearUmQueFalta();
                if (PistaDe == null) return; // não falta nenhum
                _pistaDaAjuda = true;
            }
            DegrauDaAjuda++;
            var pista = PistaDe.Combinacao[0];
            _diario.Contar(Aconteceu.AjudaSubiu, pista.Icone, DegrauDaAjuda >= 2 ? pista.Alvo : null, valor: DegrauDaAjuda);
        }
    }
}
