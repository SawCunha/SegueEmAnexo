using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using Unity.Scripting.LifecycleManagement;

namespace SegueEmAnexo.Testes
{
    [NoAutoStaticsCleanup]
    public class MigracoesTestes
    {
        // Ainda não há migração de verdade: estas provam que o caminho funciona quando a primeira vier.
        private static readonly IReadOnlyDictionary<int, Func<JObject, JObject>> Passos = new Dictionary<int, Func<JObject, JObject>>
        {
            [1] = s => { s["b"] = (int)s["a"] * 2; s.Remove("a"); return s; },
            [2] = s => { s["c"] = (int)s["b"] + 1; return s; }
        };

        [Test]
        public void PassaPorTodasAsVersoes_NaOrdem()
        {
            var save = Migracoes.Atualizar(JObject.Parse("{ \"versao\": 1, \"a\": 5 }"), 3, Passos);
            Assert.AreEqual(3, (int)save["versao"]);
            Assert.AreEqual(11, (int)save["c"]);
            Assert.IsNull(save["a"]);
        }

        [Test]
        public void VersaoAtual_NaoMuda() => Assert.AreEqual(7, (int)Migracoes.Atualizar(JObject.Parse("{ \"versao\": 3, \"b\": 7 }"), 3, Passos)["b"]);

        [Test]
        public void VersaoMaisNova_TemErroProprio() => Assert.Throws<VersaoMaisNovaException>(() => Migracoes.Atualizar(JObject.Parse("{ \"versao\": 4 }"), 3, Passos));

        [Test]
        public void SemVersao_EhErro() => Assert.Throws<JsonException>(() => Migracoes.Atualizar(new JObject(), 3, Passos));
    }
}
