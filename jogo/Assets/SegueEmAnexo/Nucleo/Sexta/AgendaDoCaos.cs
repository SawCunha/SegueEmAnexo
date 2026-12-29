using System;

namespace SegueEmAnexo
{
    /// <summary>
    /// Quando o próximo caos do dia pode vir. Os intervalos são sorteados e encolhem ao longo do dia; quem está apertado espera, e depois
    /// do aperto há um respiro. Quem ainda não reagiu a nada recebe devagar: chega ao feriado do minuto 5 com a barra perto de 90%.
    /// </summary>
    internal sealed class AgendaDoCaos
    {
        private readonly NumerosDaAgenda _n;
        private readonly Sorteio _sorteio;
        private readonly double _humor; // há sextas mais corridas e mais mansas
        private double _proximo, _ultimo = double.NegativeInfinity, _abriu = double.NegativeInfinity, _aliviou = double.NegativeInfinity;
        private int _abertos;

        public AgendaDoCaos(NumerosDaAgenda numeros, Sorteio sorteio, bool estreia)
        {
            _n = numeros;
            _sorteio = sorteio;
            _humor = Entre(numeros.Humor);
            _proximo = Entre(estreia ? numeros.PrimeiroDaEstreia : numeros.Primeiro);
        }

        /// <summary>A cada passo, com quantos caos estão abertos, venham de onde vierem.</summary>
        public void Olhar(double hora, int abertos)
        {
            if (abertos > _abertos) _abriu = hora;
            if (_abertos >= _n.Aperto && abertos < _n.Aperto) _aliviou = hora;
            _abertos = abertos;
        }

        public bool Chegou(double hora, bool reagiu) =>
            hora >= _proximo && hora <= _n.Ultimo && _abertos < _n.Aperto && hora >= _abriu + _n.Folga && hora >= _aliviou + _n.Respiro
            && (reagiu || hora >= _ultimo + _n.SemReagir);

        public void Marcar(double hora)
        {
            _ultimo = hora;
            var parte = Math.Min(1, hora / _n.RitmoCheio);
            _proximo = hora + _humor * (Entre(_n.DeManha) * (1 - parte) + Entre(_n.DeTarde) * parte);
        }

        private double Entre(float[] limites) => _sorteio.Entre(limites[0], limites[1]);
    }
}
