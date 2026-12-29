using System;
using System.Collections.Generic;

namespace SegueEmAnexo
{
    /// <summary>As famílias de desenho. Cada uma tem um arquivo em Jogo/Interrupcoes.</summary>
    public enum FamiliaDeDesenho { Nenhuma, Ala, Espia, Elevador, Luz, Visita, Toca, Passa, Voa, Vento, Terminal, Escorrega, Espirra }

    /// <summary>Um som da interrupção, contado do começo dela.</summary>
    public sealed class SomNaHora
    {
        public float Em { get; set; }
        /// <summary>O nome em sons.json.</summary>
        public string Som { get; set; }
    }

    /// <summary>Como uma interrupção aparece e o que ela toca. A regra e a duração ficam em numeros.json, "diretor".</summary>
    public sealed class DesenhoDaInterrupcao
    {
        public FamiliaDeDesenho Desenho { get; set; }
        /// <summary>As peças que a família pede: nomes de Resources/Interrupcoes ou, na porta, quem espia.</summary>
        public List<string> Pecas { get; set; } = new List<string>();
        /// <summary>Uma por vez, em baralho: só repete quando todas já saíram. No terminal, o comando, uma quebra de linha e a resposta.</summary>
        public List<string> Falas { get; set; } = new List<string>();
        public List<SomNaHora> Sons { get; set; } = new List<SomNaHora>();
        public string SomDoClique { get; set; }
    }

    /// <summary>Resources/Dados/interrupcoes.json: a tabela que liga o id de cada interrupção ao desenho dela.</summary>
    public sealed class DadosDasInterrupcoes
    {
        private Dictionary<string, DesenhoDaInterrupcao> _porId;

        public IReadOnlyDictionary<string, DesenhoDaInterrupcao> Todas => _porId;

        /// <summary>Null, se ninguém a desenhou ainda: ela acontece sem se mostrar.</summary>
        public DesenhoDaInterrupcao De(string id) => _porId.TryGetValue(id, out var desenho) ? desenho : null;

        public static DadosDasInterrupcoes Ler(string json)
        {
            var dados = new DadosDasInterrupcoes { _porId = Json.LerSemSobras<Dictionary<string, DesenhoDaInterrupcao>>(json) ?? throw new FormatException("interrupcoes.json está vazio.") };
            foreach (var par in dados._porId)
            {
                var d = par.Value;
                if (d.Desenho == FamiliaDeDesenho.Nenhuma) throw new FormatException($"interrupcoes.json: \"{par.Key}\" sem desenho.");
                var pedeFala = d.Desenho == FamiliaDeDesenho.Visita || d.Desenho == FamiliaDeDesenho.Toca || d.Desenho == FamiliaDeDesenho.Terminal || d.Desenho == FamiliaDeDesenho.Espirra;
                if (pedeFala && d.Falas.Count == 0) throw new FormatException($"interrupcoes.json: \"{par.Key}\" sem falas.");
                if (d.Desenho == FamiliaDeDesenho.Terminal && d.Falas.Exists(f => !f.Contains("\n"))) throw new FormatException($"interrupcoes.json: em \"{par.Key}\", toda fala é comando, quebra de linha e resposta.");
                for (var i = 0; i < d.Sons.Count; i++)
                    if (string.IsNullOrEmpty(d.Sons[i].Som) || i > 0 && d.Sons[i].Em < d.Sons[i - 1].Em) throw new FormatException($"interrupcoes.json: sons de \"{par.Key}\" sem nome ou fora de ordem.");
            }
            return dados;
        }
    }
}
