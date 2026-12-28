using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;

namespace SegueEmAnexo
{
    /// <summary>Configuração única de JSON. Sem nomes de tipo no arquivo: um save nunca cria objetos arbitrários.</summary>
    internal static class Json
    {
        // Reutilizado: guarda em cache a estrutura das classes. As chaves de dicionário (ids) ficam como estão.
        private static readonly DefaultContractResolver Nomes = new DefaultContractResolver
        {
            NamingStrategy = new CamelCaseNamingStrategy(processDictionaryKeys: false, overrideSpecifiedNames: true)
        };

        private static JsonSerializerSettings Opcoes() => new JsonSerializerSettings
        {
            Formatting = Formatting.Indented,
            DateParseHandling = DateParseHandling.None,
            DateTimeZoneHandling = DateTimeZoneHandling.Utc,
            TypeNameHandling = TypeNameHandling.None,
            CheckAdditionalContent = true,
            ContractResolver = Nomes,
            Converters = new List<JsonConverter> { new StringEnumConverter { NamingStrategy = new CamelCaseNamingStrategy(), AllowIntegerValues = false } }
        };

        public static string Escrever(object valor) => JsonConvert.SerializeObject(valor, Opcoes());

        public static T Ler<T>(string texto) => JsonConvert.DeserializeObject<T>(texto, Opcoes());

        /// <summary>Para os dados do jogo: um campo que ninguém conhece é erro de digitação.</summary>
        public static T LerSemSobras<T>(string texto)
        {
            var opcoes = Opcoes();
            opcoes.MissingMemberHandling = MissingMemberHandling.Error;
            return JsonConvert.DeserializeObject<T>(texto, opcoes);
        }

        public static JObject LerArvore(string texto) => JsonConvert.DeserializeObject<JObject>(texto, Opcoes());

        public static T Converter<T>(JObject arvore) => arvore.ToObject<T>(JsonSerializer.Create(Opcoes()));
    }
}
