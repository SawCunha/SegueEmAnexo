using System.Linq;
using Arremesso.Regras;

namespace Arremesso.Testes
{
    static class Ajuda
    {
        /// <summary>Uma ação com calma no caos do feriado. Diz se havia o que fazer.</summary>
        public static bool UmaDoFeriado(Sexta s)
        {
            if (s.Caindo.Any())
            {
                // O mais perto do chão primeiro.
                var icone = s.Caindo.OrderByDescending(s.Queda).First();
                s.Segurar(icone);
                s.Largar();
                return s.Devolver(icone);
            }
            if (s.CaosAbertos.Contains(Caos.ProvaDeGente))
            {
                for (int i = 0; i < Sexta.Prova.Count; i++)
                    if (Sexta.Prova[i] == Sexta.PaoDeQueijo) s.Marcar(i);
                return true;
            }
            return s.EnviarSelfie();
        }
    }
}
