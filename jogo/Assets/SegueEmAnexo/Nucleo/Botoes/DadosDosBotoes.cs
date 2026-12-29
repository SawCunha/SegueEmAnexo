using System;
using System.Collections.Generic;

namespace SegueEmAnexo
{
    public enum TipoDeResposta { Menu, Janela, Formulario, Barra, Efeito }
    public enum MolduraDaJanelinha { Serio, Email, Chat, Camera }
    public enum Movimento { Tremer, Pular, Girar, Virar, Encolher, Crescer, Magoar, Passear }

    /// <summary>Um elemento da tela que se mexe e volta ao lugar. É só desenho: a colisão não sai de onde está.</summary>
    public sealed class EfeitoDoBotao
    {
        public string Em { get; set; }
        public Movimento Como { get; set; }
    }

    /// <summary>Um texto fixo da tela que passa a ser outro.</summary>
    public sealed class TrocaDeTexto
    {
        public string Em { get; set; }
        public string Texto { get; set; }
    }

    /// <summary>Item de menu ou botão de janelinha: clicado, fecha a janelinha e faz uma coisa das duas.</summary>
    public sealed class ItemClicavel
    {
        public string Texto { get; set; }
        public RespostaDoBotao Faz { get; set; }
        /// <summary>O id de outro botão, como se ele tivesse sido clicado.</summary>
        public string Chama { get; set; }
        /// <summary>Quantas vezes foge do mouse antes de cansar. Só em botão de janelinha.</summary>
        public int Foge { get; set; }
    }

    /// <summary>Um campo de formulário. Não se escreve nele: cada clique mostra a opção seguinte.</summary>
    public sealed class CampoDoFormulario
    {
        public string Rotulo { get; set; }
        public List<string> Opcoes { get; set; }
    }

    public sealed class TrechoDaBarra
    {
        /// <summary>De 0 a 100.</summary>
        public float Ate { get; set; }
        public string Texto { get; set; }
    }

    /// <summary>O que um clique provoca. O tipo diz a peça principal; efeito, fala e troca acompanham qualquer tipo.</summary>
    public sealed class RespostaDoBotao
    {
        public TipoDeResposta Tipo { get; set; }
        public string Titulo { get; set; }
        public string Texto { get; set; }
        public MolduraDaJanelinha Moldura { get; set; }
        /// <summary>Uma imagem de Resources/Partida, na janela.</summary>
        public string Imagem { get; set; }
        /// <summary>Do menu ou da janela.</summary>
        public List<ItemClicavel> Itens { get; set; }
        /// <summary>Só no menu: os botões para onde ele corre, um por vez, quando o mouse chega.</summary>
        public List<string> Foge { get; set; }
        public List<CampoDoFormulario> Campos { get; set; }
        public string Enviar { get; set; }
        /// <summary>O que o formulário diz a cada envio. Depois da última, enviar fecha.</summary>
        public List<string> Recusas { get; set; }
        public List<TrechoDaBarra> Trechos { get; set; }

        public EfeitoDoBotao Efeito { get; set; }
        /// <summary>Um balão ao lado do botão, que some sozinho.</summary>
        public string Fala { get; set; }
        public TrocaDeTexto Troca { get; set; }
    }

    /// <summary>Uma resposta que só vem para quem já clicou em outro botão. Aparece uma vez, no lugar do passo.</summary>
    public sealed class ConversaDoBotao
    {
        public string DepoisDe { get; set; }
        public RespostaDoBotao Resposta { get; set; }
    }

    public sealed class BotaoDoSistema
    {
        public string Id { get; set; }
        /// <summary>
        /// Os elementos que formam o botão: "#nome" ou ".classe", com espaço para procurar dentro ("#chat .titulo-da-janela").
        /// Com "^" na frente, vale também tudo que está na mesma linha.
        /// </summary>
        public List<string> Onde { get; set; }
        /// <summary>Quanto o botão vale além do desenho, para os lados e para cima e baixo. Negativo onde a imagem tem margem vazia.</summary>
        public float[] Folga { get; set; } = { 8f, 3f };
        /// <summary>Um por clique; depois do último, começa de novo.</summary>
        public List<RespostaDoBotao> Passos { get; set; }
        public List<ConversaDoBotao> Conversas { get; set; } = new List<ConversaDoBotao>();
    }

    /// <summary>Resources/Dados/botoes.json: cada botão da área de trabalho e o que ele responde.</summary>
    public sealed class DadosDosBotoes
    {
        public const int MenosPassos = 3;

        /// <summary>Um clique anda no máximo isto, em pixels do palco, e dura no máximo aquilo, em segundos. Mais é arrasto.</summary>
        public float CliqueAnda { get; set; }
        public float CliqueDura { get; set; }
        public int JanelinhasAbertas { get; set; }
        /// <summary>Segundos do balão e de cada trecho de barra.</summary>
        public float Fala { get; set; }
        public float Trecho { get; set; }
        public List<BotaoDoSistema> Botoes { get; set; }
        /// <summary>O que se comenta quando a pessoa mexe numa janela, e a cada quantas vezes.</summary>
        public Dictionary<GestoDeJanela, List<string>> Gestos { get; set; } = new Dictionary<GestoDeJanela, List<string>>();
        public int GestosACada { get; set; } = 1;

        public static DadosDosBotoes Ler(string json)
        {
            var dados = Json.LerSemSobras<DadosDosBotoes>(json);
            dados.Conferir();
            return dados;
        }

        public BotaoDoSistema Botao(string id) => Botoes.Find(b => b.Id == id);

        /// <summary>Todas as respostas de um botão, inclusive as que estão dentro de menus e janelinhas.</summary>
        public static IEnumerable<RespostaDoBotao> Todas(BotaoDoSistema botao)
        {
            foreach (var passo in botao.Passos)
                foreach (var resposta in DaquiParaDentro(passo)) yield return resposta;
            foreach (var conversa in botao.Conversas)
                foreach (var resposta in DaquiParaDentro(conversa.Resposta)) yield return resposta;
        }

        private static IEnumerable<RespostaDoBotao> DaquiParaDentro(RespostaDoBotao resposta)
        {
            yield return resposta;
            if (resposta.Itens == null) yield break;
            foreach (var item in resposta.Itens)
                if (item.Faz != null)
                    foreach (var outra in DaquiParaDentro(item.Faz)) yield return outra;
        }

        // ---------------------------------------------------------------- conferência

        private void Conferir()
        {
            Exigir(CliqueAnda > 0 && CliqueDura > 0 && JanelinhasAbertas > 0 && Fala > 0 && Trecho > 0, "os números do começo");
            Exigir(Botoes?.Count > 0, "botoes");
            Exigir(GestosACada > 0, "gestosACada");
            foreach (var gesto in Gestos) Exigir(gesto.Value?.Count > 0 && gesto.Value.TrueForAll(Tem), $"gestos: {gesto.Key}");
            var ids = new HashSet<string>();
            foreach (var botao in Botoes) Exigir(!string.IsNullOrWhiteSpace(botao.Id) && ids.Add(botao.Id), $"id vazio ou repetido: \"{botao.Id}\"");
            foreach (var botao in Botoes)
            {
                Exigir(botao.Onde?.Count > 0, botao.Id + ": onde");
                Exigir(botao.Folga?.Length == 2, botao.Id + ": folga");
                Exigir(botao.Passos?.Count >= MenosPassos, $"{botao.Id}: menos de {MenosPassos} passos");
                foreach (var conversa in botao.Conversas) Exigir(conversa.Resposta != null && conversa.DepoisDe != botao.Id && ids.Contains(conversa.DepoisDe), $"{botao.Id}: conversa depois de \"{conversa.DepoisDe}\"");
                foreach (var resposta in Todas(botao)) Conferir(botao.Id, resposta, ids);
            }
        }

        private static void Conferir(string id, RespostaDoBotao r, HashSet<string> ids)
        {
            var onde = $"{id}: {r.Tipo} \"{r.Titulo ?? r.Fala}\"";
            Exigir(r.Tipo == TipoDeResposta.Menu || r.Tipo == TipoDeResposta.Efeito || Tem(r.Titulo), onde + " sem título");
            Exigir(r.Efeito == null || Tem(r.Efeito.Em), onde + ", efeito");
            Exigir(r.Troca == null || Tem(r.Troca.Em) && Tem(r.Troca.Texto), onde + ", troca");
            foreach (var item in r.Itens ?? new List<ItemClicavel>()) Exigir(Tem(item.Texto) && (item.Chama == null || item.Faz == null && ids.Contains(item.Chama)), $"{onde}, item \"{item.Texto}\"");
            switch (r.Tipo)
            {
                case TipoDeResposta.Menu:
                    Exigir(r.Itens?.Count >= 3 && r.Itens.Count <= 6, onde + ": um menu tem de 3 a 6 itens");
                    Exigir(r.Itens.TrueForAll(i => i.Faz != null || i.Chama != null), onde + ": item que não faz nada");
                    Exigir(r.Foge == null || r.Foge.TrueForAll(ids.Contains), onde + ", foge");
                    break;
                case TipoDeResposta.Janela:
                    Exigir(Tem(r.Texto) && (r.Itens == null || r.Itens.Count <= 2), onde + ": texto, ou mais de 2 botões");
                    break;
                case TipoDeResposta.Formulario:
                    Exigir(r.Campos?.Count > 0 && r.Campos.TrueForAll(c => Tem(c.Rotulo) && c.Opcoes?.Count >= 2 && c.Opcoes.TrueForAll(Tem)), onde + ", campos");
                    Exigir(Tem(r.Texto), onde + " sem texto");
                    Exigir(Tem(r.Enviar) && r.Recusas?.Count > 0 && r.Recusas.TrueForAll(Tem), onde + ", enviar ou recusas");
                    break;
                case TipoDeResposta.Barra:
                    Exigir(r.Trechos?.Count >= 2 && r.Trechos.TrueForAll(t => Tem(t.Texto) && t.Ate >= 0 && t.Ate <= 100), onde + ", trechos");
                    break;
                case TipoDeResposta.Efeito:
                    // Com "Menos movimento" nada se mexe: a fala ou a troca é o que sobra.
                    Exigir(Tem(r.Fala) || r.Troca != null, onde + ": efeito sem fala nem troca");
                    break;
            }
        }

        private static bool Tem(string texto) => !string.IsNullOrWhiteSpace(texto);

        private static void Exigir(bool certo, string oque)
        {
            if (!certo) throw new FormatException("botoes.json: " + oque + ".");
        }
    }
}
