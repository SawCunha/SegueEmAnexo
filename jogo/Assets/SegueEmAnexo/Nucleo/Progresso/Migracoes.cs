using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace SegueEmAnexo
{
    public sealed class VersaoMaisNovaException : Exception
    {
        public VersaoMaisNovaException(long versao) : base($"O save é da versão {versao}, mais nova que este jogo.") { }
    }

    /// <summary>Leva um save antigo até a versão atual, um passo por vez. Nunca apague uma migração.</summary>
    internal static class Migracoes
    {
        /// <summary>Chave N: transforma a versão N na N+1. Cada passo pede um save antigo de exemplo nos testes.</summary>
        private static readonly IReadOnlyDictionary<int, Func<JObject, JObject>> Passos = new Dictionary<int, Func<JObject, JObject>>();

        public static JObject Atualizar(JObject save) => Atualizar(save, DadosDoSave.VersaoAtual, Passos);

        public static JObject Atualizar(JObject save, int versaoAtual, IReadOnlyDictionary<int, Func<JObject, JObject>> passos)
        {
            var campo = save?["versao"];
            if (campo == null || campo.Type != JTokenType.Integer) throw new JsonException("Save sem versão.");

            var lida = (long)campo;
            if (lida > versaoAtual) throw new VersaoMaisNovaException(lida);
            if (lida < 1) throw new JsonException($"Versão de save inválida: {lida}.");

            for (var v = (int)lida; v < versaoAtual; v++)
            {
                save = passos[v](save);
                save["versao"] = v + 1;
            }
            return save;
        }
    }
}
