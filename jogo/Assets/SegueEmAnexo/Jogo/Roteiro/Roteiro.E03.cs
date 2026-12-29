using System.Collections;
using UnityEngine;

namespace SegueEmAnexo
{
    // Com "-finais-novos": joga os finais 3, 4 e 6 até o vídeo e deixa cada caos crescer até o fim antes de resolver, para as fotos.
    public sealed partial class Roteiro
    {
        private bool _finaisNovos;

        private IEnumerator OsFinaisNovos()
        {
            var semente = 30ul;
            Tela.Semente = () => ++semente;
            yield return _entrada.Clicar(Achar(_jogo.Menu, "jogar"));
            yield return Ate(() => _jogo.Pilha.Topo == Tela, 10f, "a sexta abre");
            yield return Capturar("onze-icones");
            foreach (var final in new[] { 3, 4, 6 })
            {
                yield return FinalNovo(final);
                yield return OutraSexta();
            }
            Conferir("os três finais novos ficaram no save", ServicoDeSaves.Atual.JaViu(3, Modo.SemRh) && ServicoDeSaves.Atual.JaViu(4, Modo.SemRh) && ServicoDeSaves.Atual.JaViu(6, Modo.SemRh));
            yield return SairDaPartida();
            foreach (var tamanho in new[] { 100, 150 }) yield return TudoDosNovos(tamanho);
        }

        private IEnumerator FinalNovo(int final)
        {
            var peca = Peca(final);
            Fotografar("alvo-arremesso-" + final, () => Sexta.Mesa.Icone(peca.Final.Combinacao[0].Icone).Estado == EstadoDoIcone.Voando);
            Fotografar("solto-certo-" + final, () => Sexta.Mesa.MiraDescansa);
            Fotografar("peca-no-email-" + final, () => peca.Estado == EstadoDaPeca.NoEmail);
            yield return Escrever();
            yield return Arremessar(peca.Final.Combinacao[0].Icone, peca.Final.Combinacao[0].Alvo);
            Conferir($"a combinação do final {final} solta a peça", peca.Estado == EstadoDaPeca.Solta);
            foreach (var ate in new[] { 2, 9, 22, 47 })
            {
                yield return Passar(ate - CaosDoFinal(final).AbertoHa);
                yield return FotoParada($"final{final}-{ate:00}s");
            }
            if (final == 3)
            {
                Tela.Passadas = 1;
                _entrada.Digitar(UnityEngine.InputSystem.Key.J);
                yield return Quadro();
                _entrada.Digitar();
                yield return Quadro();
            }
            var conta = 0;
            while (Jogando)
            {
                if (Bloqueada) yield return Atualizar();
                else if (NoCaminho() is Caos antes) yield return Resolver(antes);
                else if (peca.Estado == EstadoDaPeca.Nenhuma && Sexta.Hora < 470) yield return Arremessar(peca.Final.Combinacao[0].Icone, peca.Final.Combinacao[0].Alvo);
                else if (ChefeAberto() is Caos chefe) yield return Resolver(chefe);
                else if (peca.Estado == EstadoDaPeca.Solta) yield return LevarPeca(peca);
                else yield return Resolver();
                if (++conta < 5) yield return FotoParada($"final{final}-depois-{conta}");
                yield return Passar(1.2);
            }
            yield return Fim($"final {final} às 18h", () => Sexta.Desfecho == Desfecho.Final && Sexta.Final.Id == final, "fim-" + final);
        }

        /// <summary>Os três de uma vez: a pior cena deles.</summary>
        private IEnumerator TudoDosNovos(int tamanho)
        {
            ServicoDeSaves.Apagar(3);
            ServicoDeSaves.Abrir(3); // um save sem finais vistos
            Opcoes.TamanhoDoTexto = tamanho;
            yield return _entrada.Clicar(Achar(_jogo.Menu, "jogar"));
            yield return Ate(() => _jogo.Pilha.Topo == Tela, 10f, "a sexta da pior cena abre");
            yield return Escrever();
            foreach (var final in new[] { 6, 3, 4 })
            {
                yield return Arremessar(Peca(final).Final.Combinacao[0].Icone, Peca(final).Final.Combinacao[0].Alvo);
                yield return Passar(2);
                yield return FotoParada($"texto{tamanho}-mais-{final}");
            }
            if (tamanho == 100) yield return MedirMemoria("pior cena dos finais novos, com a chuva caindo", 8f);
            yield return Passar(14);
            yield return FotoParada($"texto{tamanho}-tudo");
            if (tamanho == 100) yield return MedirMemoria("pior cena dos finais novos", 6f);
            yield return SairDaPartida();
            Opcoes.TamanhoDoTexto = 100;
        }

        private IEnumerator FotoParada(string nome)
        {
            var antes = Tela.Passadas;
            Tela.Passadas = 0;
            yield return Esperar(1.7f); // acelerada, a chuva acumula no ar: aqui o que caía termina de cair
            yield return Capturar(nome);
            Tela.Passadas = antes;
        }

        private Caos CaosDoFinal(int final)
        {
            foreach (var caos in Sexta.TodosOsCaos)
                if (caos.Aberto && caos.Final.Id == final) return caos;
            return null;
        }

        private Caos ChefeAberto()
        {
            foreach (var caos in Sexta.TodosOsCaos)
                if (caos.Aberto && caos.Dados.Familia == "chefe") return caos;
            return null;
        }

        /// <summary>Os navios que levam o e-mail embora e os crachás em cima da peça: vêm antes de tudo.</summary>
        private Caos NoCaminho()
        {
            foreach (var caos in Sexta.TodosOsCaos)
                if (caos.Aberto && (caos.Dados.Familia == "empurra" || caos.Dados.Efeito == "esconde-peca")) return caos;
            return null;
        }

        private IEnumerator Resolver(Caos caos)
        {
            var uso = caos.Dados.Resolve[0];
            yield return NaBarraSeCoberta(uso.Em == "peca" ? "email" : uso.Em);
            yield return Usar(uso.Icone, uso.Em == "peca" ? CentroDa(Peca(caos.Final.Id)) : OndeFica(uso.Em));
        }

        /// <summary>O meio de uma janela ou de um lugar, como o relógio.</summary>
        private Vector2 OndeFica(string alvo)
        {
            foreach (var lugar in Sexta.Dados.Numeros.Lugares)
                if (lugar.Id == alvo) return new Vector2(lugar.Area.CentroX, lugar.Area.CentroY);
            return Centro(DaFrente(alvo));
        }
    }
}
