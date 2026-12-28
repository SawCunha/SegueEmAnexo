using System;
using System.Collections.Generic;

namespace SegueEmAnexo
{
    public enum Raridade { Comum, Incomum, Rara, MuitoRara }

    /// <summary>Uma linha de conquistas.json. O nome e a condição ficam nos textos: "conquista.ID.nome" e "conquista.ID.como".</summary>
    public sealed class Conquista
    {
        public string Id { get; set; }
        public string Grupo { get; set; }
        public Raridade Raridade { get; set; }
        /// <summary>Esconde nome, condição e raridade até ganhar.</summary>
        public bool Secreta { get; set; }
        /// <summary>O que se mede; ver <see cref="Metricas"/>.</summary>
        public string Metrica { get; set; }
        public long Meta { get; set; }
        /// <summary>De uma a quatro letras, no lugar do desenho.</summary>
        public string Simbolo { get; set; }
        /// <summary>Até a pasta "NÃO É NADA" aparecer, a meta entregaria quantos finais existem.</summary>
        public bool EsperaAPasta { get; set; }
    }

    public sealed class CatalogoDeConquistas
    {
        /// <summary>Na ordem da tela. As secretas vão para um grupo próprio, mesmo depois de ganhas.</summary>
        public static readonly IReadOnlyList<string> Grupos = Array.AsReadOnly(new[] { "finais", "deja-vu", "cursor", "computador", "ala", "achados", GrupoDasSecretas });
        public const string GrupoDasSecretas = "secretas";

        private readonly Dictionary<string, Conquista> _porId = new Dictionary<string, Conquista>();

        private CatalogoDeConquistas(IReadOnlyList<Conquista> todas)
        {
            Todas = todas;
            foreach (var conquista in todas)
            {
                if (string.IsNullOrWhiteSpace(conquista?.Id)) throw new FormatException("Conquista sem id.");
                if (_porId.ContainsKey(conquista.Id)) throw new FormatException($"Conquista repetida: {conquista.Id}.");
                if (conquista.Grupo == GrupoDasSecretas || !Contem(Grupos, conquista.Grupo)) throw new FormatException($"Conquista {conquista.Id}: grupo \"{conquista.Grupo}\" não existe.");
                if (!Metricas.Existe(conquista.Metrica)) throw new FormatException($"Conquista {conquista.Id}: métrica \"{conquista.Metrica}\" não existe.");
                if (conquista.Meta < 1) throw new FormatException($"Conquista {conquista.Id}: meta {conquista.Meta}.");
                _porId.Add(conquista.Id, conquista);
            }
        }

        public IReadOnlyList<Conquista> Todas { get; }

        /// <summary>Lê e confere: id repetido, grupo ou métrica que não exista é erro.</summary>
        public static CatalogoDeConquistas Ler(string json) => new CatalogoDeConquistas(Json.Ler<List<Conquista>>(json) ?? new List<Conquista>());

        public bool Tem(string id) => _porId.ContainsKey(id);

        private static bool Contem(IReadOnlyList<string> lista, string valor)
        {
            foreach (var item in lista)
                if (item == valor) return true;
            return false;
        }
    }
}
