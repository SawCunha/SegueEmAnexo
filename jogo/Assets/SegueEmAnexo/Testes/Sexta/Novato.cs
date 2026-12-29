using System;
using System.Collections.Generic;

namespace SegueEmAnexo.Testes
{
    internal enum PerfilDoNovato { AoAcaso, Cuidadoso, Curioso }

    /// <summary>
    /// Joga como quem nunca viu o jogo: só usa o que a tela mostra (ícones, janelas à vista, "Solte aqui", a peça, o que pisca e a
    /// pista da moldura). Janela coberta ou guardada ele não mira: mira no pedaço que aparece, como qualquer um.
    /// Não lê a combinação de final nenhum. Os números abaixo são palpites sobre uma pessoa, não medidas.
    /// </summary>
    internal static class Novato
    {
        private const double AgeDe = 4, AgeAte = 9; // segundos entre uma ação e outra
        private const double LevaAPeca = 0.5; // das peças que aparecem
        private const double Insiste = 0.5; // em cada ação, enquanto a que quer levar está solta
        private const double Resolve = 0.25, ResolveOCuidadoso = 0.9;
        private const double ArremessaOCuidadoso = 0.25; // quando não resolveu nada
        private const double Escrever = 0.2; // de vez em quando, até a próxima ação
        private const float LetrasPorSegundo = 3;
        private const double ErroDeMira = 100; // pixels, para cada lado
        private const double RapidezDe = 2000, RapidezAte = 3500;

        /// <param name="pistas">O ícone da moldura de cada final com pista. Só o curioso olha.</param>
        /// <param name="resolve">Em quantas das ações o "ao acaso" e o "curioso" vão ao "Solte aqui". É o palpite que mais pesa.</param>
        public static void Jogar(Jogador j, PerfilDoNovato perfil, IReadOnlyDictionary<int, string> pistas, double resolve = Resolve)
        {
            if (perfil == PerfilDoNovato.Cuidadoso) resolve = ResolveOCuidadoso;
            var querLevar = new Dictionary<Peca, bool>(); // sorteado uma vez a cada peça que aparece
            var sorteio = new Sorteio(j.Sexta.Contexto.Semente * 6151 + (ulong)perfil);
            var proxima = sorteio.Entre(AgeDe, AgeAte);
            ArremessoCerto dica = null;
            while (!j.Sexta.Acabou)
            {
                j.PassarAte(proxima);
                j.Escreve = 0;
                if (j.Sexta.Atualizacao != null && j.Sexta.Atualizacao.Aberta)
                {
                    j.Tecla(); // na senha é uma tentativa; na espera, nada
                    proxima = j.Sexta.Hora + 1;
                    continue;
                }
                proxima = j.Sexta.Hora + sorteio.Entre(AgeDe, AgeAte);
                if (j.Sexta.Dica != null) dica = j.Sexta.Dica; // quem viu piscar lembra, e insiste até acertar
                if (dica != null && j.Diario.Exists(a => a.Tipo == Aconteceu.Acertou && a.Icone == dica.Icone && a.Alvo == dica.Alvo)) dica = null;
                try
                {
                    Agir(j, perfil, sorteio, dica, pistas, resolve, querLevar);
                }
                catch (TimeoutException) { } // a sexta acabou, ou a mesa ficou bloqueada, no meio do gesto
                if (sorteio.Fracao() < Escrever) j.Escreve = LetrasPorSegundo;
            }
        }

        private static void Agir(Jogador j, PerfilDoNovato perfil, Sorteio sorteio, ArremessoCerto dica, IReadOnlyDictionary<int, string> pistas, double resolve,
            Dictionary<Peca, bool> querLevar)
        {
            var soltas = new List<Peca>();
            foreach (var peca in j.Sexta.Mesa.Pecas)
            {
                if (peca.Estado == EstadoDaPeca.Nenhuma) querLevar.Remove(peca);
                if (peca.Estado != EstadoDaPeca.Solta || peca.Enterrada) continue;
                if (!querLevar.TryGetValue(peca, out var quer)) querLevar[peca] = quer = sorteio.Fracao() < LevaAPeca;
                if (quer) soltas.Add(peca);
            }
            if (soltas.Count > 0 && sorteio.Fracao() < Insiste)
            {
                LevarAoEmail(j, Um(soltas, sorteio));
                return;
            }
            if (sorteio.Fracao() < resolve && ResolverPeloSelo(j, sorteio)) return;
            if (perfil == PerfilDoNovato.Cuidadoso && sorteio.Fracao() >= ArremessaOCuidadoso) return;
            Arremessar(j, perfil, sorteio, dica, pistas);
        }

        // Coberto ou guardado, a ação vai no botão dele na barra, que o traz. Empurrado para fora, a mão para na borda da tela.
        private static void LevarAoEmail(Jogador j, Peca peca)
        {
            var mesa = j.Sexta.Mesa;
            var email = mesa.Janela(Alvo.Email);
            if (email.NaTela && RoboDaSexta.PontoAVista(mesa, email, out var x, out var y)) j.LevarPeca(peca.Final.Id, x, y);
            else if (mesa.Ativa?.Modelo != email.Modelo && RoboDaSexta.BotaoDe(mesa, email) is BotaoDaBarra botao) j.Clicar(botao.Area.CentroX, botao.Area.CentroY);
            else j.LevarPeca(peca.Final.Id, Math.Min(email.Area.CentroX, 1900), Math.Min(email.Area.CentroY, 1060));
        }

        /// <summary>Solta com calma, num caos qualquer, o ícone que o "Solte aqui" dele nomeia.</summary>
        private static bool ResolverPeloSelo(Jogador j, Sorteio sorteio)
        {
            var selos = new List<(string icone, float x, float y)>();
            foreach (var caos in j.Sexta.TodosOsCaos)
            {
                if (!caos.Aberto) continue;
                // Sem placa própria, o selo está dentro da janela do caos, e só se vê se ela aparece.
                if (caos.Dados.Placa != null)
                {
                    var area = j.Sexta.PlacaDe(caos);
                    if (area.Largura > 0 && NaTela(area)) selos.Add((caos.Dados.Resolve[0].Icone, area.CentroX, area.CentroY));
                }
                else if (AVista(j, caos.Dados.Janela, out var px, out var py)) selos.Add((caos.Dados.Resolve[0].Icone, px, py));
            }
            if (selos.Count == 0) return false;
            var (icone, ondeX, ondeY) = Um(selos, sorteio);
            j.Usar(icone, ondeX, ondeY);
            return true;
        }

        private static void Arremessar(Jogador j, PerfilDoNovato perfil, Sorteio sorteio, ArremessoCerto dica, IReadOnlyDictionary<int, string> pistas)
        {
            var icones = j.Sexta.Mesa.Icones;
            var icone = icones[sorteio.Inteiro(0, icones.Count - 1)].Id;
            // Cada coisa à vista conta uma vez, mesmo que haja doze avisos iguais.
            var alvos = new List<string>();
            foreach (var janela in j.Sexta.Mesa.Ordem)
                if (!alvos.Contains(janela.Id) && j.Sexta.Mesa.AVista(janela)) alvos.Add(janela.Id);
            foreach (var lugar in j.Sexta.Dados.Numeros.Lugares) alvos.Add(lugar.Id);
            var alvo = Um(alvos, sorteio);

            if (perfil == PerfilDoNovato.Curioso)
            {
                if (dica != null)
                {
                    icone = dica.Icone;
                    if (AVista(j, dica.Alvo, out _, out _)) alvo = dica.Alvo;
                }
                else
                {
                    var piscam = new List<string>();
                    foreach (var pista in pistas)
                        if (!j.Diario.Exists(a => a.Tipo == Aconteceu.Combinou && (int)a.Valor == pista.Key)) piscam.Add(pista.Value);
                    if (j.Sexta.PistaDe != null) piscam.Add(j.Sexta.IconePiscando);
                    if (piscam.Count > 0) icone = Um(piscam, sorteio);
                }
            }

            AVista(j, alvo, out var meioX, out var meioY);
            float x = meioX + (float)sorteio.Entre(-ErroDeMira, ErroDeMira), y = meioY + (float)sorteio.Entre(-ErroDeMira, ErroDeMira);
            j.Arremessar(icone, x, y, (float)sorteio.Entre(RapidezDe, RapidezAte));
        }

        /// <summary>Onde mirar no lugar, ou na janela da frente com este id que aparece: o meio, ou o pedaço à vista mais perto dele.</summary>
        private static bool AVista(Jogador j, string id, out float x, out float y)
        {
            foreach (var lugar in j.Sexta.Dados.Numeros.Lugares)
            {
                if (lugar.Id != id) continue;
                (x, y) = (lugar.Area.CentroX, lugar.Area.CentroY);
                return true;
            }
            var mesa = j.Sexta.Mesa;
            for (var i = mesa.Ordem.Count - 1; i >= 0; i--)
                if (mesa.Ordem[i].Id == id && mesa.Ordem[i].NaTela && RoboDaSexta.PontoAVista(mesa, mesa.Ordem[i], out x, out y)) return true;
            x = y = 0;
            return false;
        }

        private static bool NaTela(in Area area) => area.CentroX >= 0 && area.CentroX <= 1920 && area.CentroY >= 0 && area.CentroY <= 1080;

        private static T Um<T>(List<T> lista, Sorteio sorteio) => lista[sorteio.Inteiro(0, lista.Count - 1)];
    }
}
