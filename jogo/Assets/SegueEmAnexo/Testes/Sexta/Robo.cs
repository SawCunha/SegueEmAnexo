using System;

namespace SegueEmAnexo.Testes
{
    /// <summary>
    /// Joga sextas inteiras atrás de um final, cuidando de um problema por vez, a cada tantos segundos. É o mesmo tipo de robô de
    /// camera-e-atualizacao.md, seção "Simulação", mas aqui ele também escreve o e-mail e faz os gestos de verdade.
    /// </summary>
    internal static class Robo
    {
        public struct Placar
        {
            public int Sextas, Vitorias, Empates, Derrotas;
            public double Pico;
        }

        /// <param name="aCada">De quantos em quantos segundos ele age.</param>
        /// <param name="aoAcaso">Cuida de um caos qualquer, em vez de começar pelo fogo.</param>
        public static Placar Jogar(DadosDaPartida dados, string texto, int final, double aCada, int sextas, ulong semente, bool aoAcaso = false, int numeroDaSexta = 3)
        {
            var placar = new Placar { Sextas = sextas };
            for (var i = 0; i < sextas; i++)
            {
                var sexta = UmaSexta(dados, texto, final, aCada, semente + (ulong)i, aoAcaso, numeroDaSexta);
                if (sexta.Desfecho == Desfecho.Final) placar.Vitorias++;
                else if (sexta.Desfecho == Desfecho.Empate) placar.Empates++;
                else placar.Derrotas++;
                placar.Pico += sexta.PicoDoTravamento / sextas;
            }
            return placar;
        }

        public static Sexta UmaSexta(DadosDaPartida dados, string texto, int final, double aCada, ulong semente, bool aoAcaso, int numeroDaSexta) =>
            Jogando(dados, texto, final, aCada, semente, aoAcaso, numeroDaSexta).Sexta;

        public static Jogador Jogando(DadosDaPartida dados, string texto, int final, double aCada, ulong semente, bool aoAcaso, int numeroDaSexta)
        {
            var jogador = new Jogador(new Sexta(dados, new ContextoDaSexta { Semente = semente, Texto = texto, Numero = numeroDaSexta })) { Escreve = 5 };
            // A primeira ação cai em qualquer ponto do intervalo: senão todas as sextas teriam o mesmo compasso.
            var sorteio = new Sorteio(semente * 31);
            var proxima = 5 + sorteio.Fracao() * aCada;
            while (!jogador.Sexta.Acabou)
            {
                jogador.PassarAte(proxima);
                while (proxima <= jogador.Sexta.Hora) proxima += aCada;
                if (jogador.Sexta.Atualizacao != null && jogador.Sexta.Atualizacao.Aberta) continue;
                try
                {
                    Agir(jogador, final, aoAcaso ? sorteio : null);
                }
                catch (TimeoutException) { } // a sexta acabou, ou a mesa ficou bloqueada, no meio do gesto
            }
            return jogador;
        }

        private static Caos Chefe(Jogador j, int final)
        {
            foreach (var caos in j.Sexta.TodosOsCaos)
                if (caos.Aberto && caos.Final.Id == final && caos.Dados.Familia == "chefe" && (caos.Dados.Volta <= 0 || caos.Andamento > 0.4f)) return caos; // o que volta, ele só espanta quando aperta
            return null;
        }

        /// <summary>O que não deixa pegar a peça nem chegar ao e-mail: vem antes de tudo.</summary>
        private static Caos NoCaminho(Jogador j, Peca peca)
        {
            foreach (var caos in j.Sexta.TodosOsCaos)
                if (caos.Aberto && (caos.Dados.Familia == "empurra" && caos.Andamento > 0.5f || peca.Enterrada && caos.Dados.Efeito == "esconde-peca" && caos.Final == peca.Final)) return caos;
            return null;
        }

        private static void Agir(Jogador j, int final, Sorteio acaso)
        {
            var peca = j.Peca(final);
            if (NoCaminho(j, peca) is Caos antes)
            {
                j.Resolver(antes);
                return;
            }
            var origem = peca.Final.Peca.SaiDe;
            var receita = peca.Final.Combinacao[0];
            if (peca.Estado == EstadoDaPeca.Nenhuma && j.Sexta.Hora < 480) j.Arremessar(receita.Icone, receita.Alvo);
            else if (peca.Estado == EstadoDaPeca.Saindo && !j.Aberta(origem).EmChamas) j.Arremessar(receita.Icone, receita.Alvo);
            else if (peca.Estado == EstadoDaPeca.Solta && j.Sexta.Email.Buracos > 0) j.PorPecaNoEmail(final);
            else if (peca.Estado != EstadoDaPeca.Nenhuma && !peca.Presa && Chefe(j, final) is Caos chefe) j.Resolver(chefe);
            // A janela de onde a página sai fica queimando até ela sair.
            else if (j.ResolverUm(janela => janela.Id == origem && peca.Estado == EstadoDaPeca.Saindo, acaso)) return;
            else if (peca.Estado == EstadoDaPeca.Solta) j.Arremessar("antivirus", "email");
        }
    }
}
