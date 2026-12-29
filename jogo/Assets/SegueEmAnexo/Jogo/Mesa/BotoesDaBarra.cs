using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>
    /// Os botões das janelas na barra de baixo e o canto que mostra a área de trabalho. Lugar, clique e estado são do núcleo; aqui só se desenha.
    /// Caos em janela à vista: selo com a quantidade. Em janela escondida: o botão inteiro vermelho, com triângulo.
    /// </summary>
    internal sealed class BotoesDaBarra
    {
        private sealed class Botao
        {
            public VisualElement Raiz, Perigo, Foco;
            public Label Quantos;
            public string Estado;
            public bool EmPerigo, Marcado;
            public int Quantidade = -1;
        }

        private readonly Botao[] _botoes;
        private readonly string[] _numeros = new string[301];
        private readonly VisualElement _mostrar;
        private readonly float _alturaDeUmaLinha;
        private int _versao;
        private bool _sobMostrar;
        private Botao _sob;

        public BotoesDaBarra(VisualElement pai, Numeros numeros)
        {
            _alturaDeUmaLinha = numeros.Barra.Botoes[3];
            var janelas = numeros.Janelas.FindAll(j => !j.Fixa);
            _botoes = janelas.ConvertAll(j => Montar(pai, j.Id)).ToArray();
            _mostrar = Montagem.Novo("mostrar-area", pai);
            _mostrar.name = "mostrar-area";
        }

        private static Botao Montar(VisualElement pai, string id)
        {
            var raiz = Montagem.Novo("botao-da-barra", pai, true);
            raiz.name = "barra-" + id;
            var botao = new Botao { Raiz = raiz, Perigo = Montagem.Novo("botao-da-barra-perigo", raiz) };
            Montagem.Escrito("botao-da-barra-nome", raiz, Textos.De("mesa.barra.janela." + id));
            botao.Quantos = Montagem.Escrito("botao-da-barra-quantos", raiz);
            botao.Perigo.Mostrar(false);
            botao.Quantos.Mostrar(false);
            botao.Foco = Montagem.Novo("alvo-foco", raiz);
            botao.Foco.Aparecer(false);
            return botao;
        }

        public void Desenhar(Sexta sexta, Vector2 ponteiro)
        {
            var mesa = sexta.Mesa;
            if (mesa.VersaoDaBarra != _versao) Arrumar(mesa);
            var ativa = mesa.Ativa;
            Botao sob = null;
            // Por índice: foreach numa IReadOnlyList cria um enumerador a cada quadro.
            for (var i = 0; i < mesa.Barra.Count; i++)
            {
                var dado = mesa.Barra[i];
                if (!dado.Aparece) continue;
                var botao = Achar(dado.Id);
                if (dado.Area.Contem(ponteiro.x, ponteiro.y)) sob = botao;
                Vestir(botao, ativa != null && ativa.Id == dado.Id ? "ativa" : dado.NaTela ? "aberta" : dado.Janelas[0].Aberta ? "minimizada" : "fechada");
                if (dado.Destino != botao.Marcado) botao.Foco.Aparecer(botao.Marcado = dado.Destino);
                var quantidade = Quantos(sexta, dado);
                var perigo = quantidade > 0 && !dado.NaTela;
                if (perigo != botao.EmPerigo)
                {
                    botao.EmPerigo = perigo;
                    botao.Perigo.Mostrar(perigo);
                    botao.Raiz.EnableInClassList("botao-da-barra--perigo", perigo);
                }
                if (quantidade == botao.Quantidade) continue;
                botao.Quantidade = quantidade;
                botao.Quantos.Mostrar(quantidade > 0);
                if (quantidade > 0) botao.Quantos.text = _numeros[quantidade] ??= quantidade.ToString();
            }
            if (sob != _sob)
            {
                _sob?.Raiz.RemoveFromClassList("botao-da-barra--sob");
                (_sob = sob)?.Raiz.AddToClassList("botao-da-barra--sob");
            }
            var sobMostrar = mesa.MostrarAreaDeTrabalho.Contem(ponteiro.x, ponteiro.y);
            if (sobMostrar != _sobMostrar) _mostrar.EnableInClassList("mostrar-area--sob", _sobMostrar = sobMostrar);
        }

        private void Arrumar(Mesa mesa)
        {
            _versao = mesa.VersaoDaBarra;
            foreach (var dado in mesa.Barra)
            {
                var raiz = Achar(dado.Id).Raiz;
                raiz.Mostrar(dado.Aparece);
                if (!dado.Aparece) continue;
                raiz.Mover(dado.Area.X, dado.Area.Y);
                raiz.EnableInClassList("botao-da-barra--baixo", dado.Area.Altura < _alturaDeUmaLinha);
                raiz.style.width = dado.Area.Largura;
                raiz.style.height = dado.Area.Altura;
            }
            var canto = mesa.MostrarAreaDeTrabalho;
            _mostrar.Mover(canto.X, canto.Y);
            _mostrar.style.width = canto.Largura;
            _mostrar.style.height = canto.Altura;
        }

        // O que há de errado nesta janela: cada uma em chamas, mais o que cada caos dela juntou (avisos, figurinhas), ou um.
        private static int Quantos(Sexta sexta, BotaoDaBarra dado)
        {
            var quantos = 0;
            foreach (var janela in dado.Janelas)
                if (janela.EmChamas) quantos++;
            for (var i = 0; i < sexta.TodosOsCaos.Count; i++)
            {
                var caos = sexta.TodosOsCaos[i];
                if (caos.Aberto && caos.Dados.Familia != "fogo" && caos.Dados.Janela == dado.Id) quantos += Mathf.Max(1, caos.Quantidade);
            }
            return Mathf.Min(quantos, 300);
        }

        private static void Vestir(Botao botao, string estado)
        {
            if (ReferenceEquals(estado, botao.Estado)) return;
            if (botao.Estado != null) botao.Raiz.RemoveFromClassList(Classe(botao.Estado));
            botao.Raiz.AddToClassList(Classe(botao.Estado = estado));
        }

        private static string Classe(string estado) => estado switch
        {
            "ativa" => "botao-da-barra--ativa",
            "aberta" => "botao-da-barra--aberta",
            "minimizada" => "botao-da-barra--minimizada",
            _ => "botao-da-barra--fechada"
        };

        private Botao Achar(string id)
        {
            foreach (var botao in _botoes)
                if (botao.Raiz.name.Length == id.Length + 6 && botao.Raiz.name.EndsWith(id, System.StringComparison.Ordinal)) return botao;
            throw new System.ArgumentException($"Janela sem botão: \"{id}\".", nameof(id));
        }
    }
}
