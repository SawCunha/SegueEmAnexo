using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    // Os botões do sistema no build: clica em cada um até acabar o que ele responde, e fotografa todas as respostas.
    public sealed partial class Roteiro
    {
        private IEnumerator OsBotoes()
        {
            var respondeu = 0;
            Tela.Semente = () => 1;
            yield return _entrada.Clicar(Achar(_jogo.Menu, "jogar"));
            yield return Ate(() => _jogo.Pilha.Topo == Tela, 10f, "a sexta abre");
            var botoes = Tela.Botoes;
            botoes.AoResponder += (_, _) => respondeu++;
            yield return APilha(botoes);
            Tela.Passadas = 0; // as fotos demoram: a sexta espera
            foreach (var botao in botoes.Dados.Botoes)
                for (var i = 0; i < botao.Passos.Count + botao.Conversas.Count; i++)
                {
                    botoes.Limpar();
                    yield return null;
                    // O botão que é uma janela: guardada ou coberta, ela não recebe o clique; e dois cliques sem o tempo andar maximizam.
                    foreach (var dado in Sexta.Mesa.Barra)
                        if (dado.Id == botao.Id)
                        {
                            yield return Passar(0.6);
                            yield return NaBarraSeCoberta(botao.Id);
                            Tela.Passadas = 0;
                        }
                    var antes = respondeu;
                    yield return Clicar(botoes.AreaDe(botao.Id).center);
                    if (respondeu != antes + 1) Conferir($"{botao.Id}, clique {i + 1}, responde", false);
                    yield return Esperar(0.45f);
                    yield return Capturar($"{botao.Id}-{i + 1}");
                }
            Conferir($"cada clique teve uma resposta ({respondeu})", _falhas == 0);
            yield return PorDentro(botoes, "dentro", todas: true);

            botoes.Limpar();
            Opcoes.TamanhoDoTexto = 150;
            yield return PorDentro(botoes, "texto150", todas: false);
            Opcoes.TamanhoDoTexto = 100;

            // Três abertas, com um arremesso por cima, e o custo de tudo isso por quadro.
            botoes.Limpar();
            yield return null;
            Tela.Passadas = 1;
            // O terminal, aberto pelos cliques, fica em cima da calculadora: guardado, o ícone volta a ser alcançável.
            if (Sexta.Mesa.Janela("terminal").NaTela)
            {
                yield return NaBarraSeCoberta("terminal");
                yield return NaBarra("terminal");
            }
            yield return MedirMemoria("mesa sem janelinhas", 10f);
            foreach (var id in new[] { "termometro", "bolinhas", "camera" }) botoes.Mostrar(id, botoes.Dados.Botao(id).Passos.Find(p => p.Tipo != TipoDeResposta.Efeito));
            yield return Esperar(0.5f);
            Conferir("três janelinhas abertas", botoes.Abertas == 3);
            yield return Capturar("tres-abertas");
            yield return MedirMemoria("três janelinhas", 10f);
            Fotografar("arremesso-por-cima", () => Sexta.Mesa.Icone("calculadora").Estado == EstadoDoIcone.Voando && Sexta.Mesa.Icone("calculadora").X > 380f);
            yield return Arremessar("calculadora", "impressora");
            Conferir("o arremesso passa por cima e acerta", Sexta.Acertos == 1 && botoes.Abertas == 3);
            yield return Capturar("depois-do-arremesso");
            yield return SairDaPartida();
        }

        /// <summary>As janelas passando umas na frente das outras, e pela doca.</summary>
        private IEnumerator APilha(BotoesNaMesa botoes)
        {
            yield return Capturar("pilha-9h");
            yield return Arrastar(new Vector2(1500f, 180f), new Vector2(1050f, 250f));
            yield return Capturar("pilha-chat-na-frente");
            botoes.Mostrar("bolinhas", botoes.Dados.Botao("bolinhas").Passos[2]);
            yield return Esperar(0.5f);
            yield return Capturar("pilha-janelinha-na-frente");
            yield return Clicar(new Vector2(600f, 600f));
            yield return Capturar("pilha-email-na-frente");
            yield return Arrastar(new Vector2(900f, 90f), new Vector2(1000f, 420f));
            yield return Capturar("pilha-email-atras-da-doca");
            yield return Clicar(new Vector2(200f, 700f)); // papel de parede
            yield return Capturar("pilha-area-de-trabalho");
            yield return Arrastar(new Vector2(1050f, 250f), new Vector2(1500f, 180f));
            yield return Arrastar(new Vector2(1000f, 420f), new Vector2(900f, 90f));
            yield return Clicar(new Vector2(600f, 600f));
        }

        private IEnumerator Arrastar(Vector2 de, Vector2 ate)
        {
            yield return Pegar(de);
            yield return Levar(ate, 0.2f);
            yield return Quadro();
            Por(ate, false);
            yield return Quadro();
            yield return Quadro();
        }

        /// <summary>As respostas de dentro de menus e janelinhas; ou, com texto grande, a mais longa de cada tipo em cada botão.</summary>
        private IEnumerator PorDentro(BotoesNaMesa botoes, string nome, bool todas)
        {
            foreach (var botao in botoes.Dados.Botoes)
            {
                var maiores = new Dictionary<TipoDeResposta, RespostaDoBotao>();
                foreach (var resposta in DadosDosBotoes.Todas(botao))
                    if (!maiores.TryGetValue(resposta.Tipo, out var maior) || Letras(resposta) > Letras(maior)) maiores[resposta.Tipo] = resposta;
                var i = 0;
                foreach (var resposta in DadosDosBotoes.Todas(botao))
                {
                    if (todas ? botao.Passos.Contains(resposta) : maiores[resposta.Tipo] != resposta) continue;
                    botoes.Limpar();
                    yield return null;
                    yield return null;
                    botoes.Mostrar(botao.Id, resposta);
                    yield return Esperar(0.45f);
                    yield return Capturar($"{nome}-{botao.Id}-{++i}");
                }
            }
        }

        private static int Letras(RespostaDoBotao r)
        {
            var soma = (r.Titulo?.Length ?? 0) + (r.Texto?.Length ?? 0) + (r.Fala?.Length ?? 0) + (r.Imagem != null ? 40 : 0);
            if (r.Trechos != null) soma += r.Trechos[0].Texto.Length;
            if (r.Itens != null) foreach (var item in r.Itens) soma += item.Texto.Length;
            if (r.Campos != null) foreach (var campo in r.Campos) soma += campo.Rotulo.Length + campo.Opcoes[0].Length;
            return soma;
        }
    }
}
