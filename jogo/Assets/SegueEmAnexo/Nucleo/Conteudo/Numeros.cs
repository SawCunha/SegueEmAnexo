using System;
using System.Collections.Generic;

namespace SegueEmAnexo
{
    /// <summary>Resources/Dados/numeros.json: tudo que se ajusta no equilíbrio da partida. O que é de um caos só fica no caos.</summary>
    public sealed class Numeros
    {
        public NumerosDaSexta Sexta { get; set; }
        public NumerosDoTravamento Travamento { get; set; }
        public NumerosDoFogo Fogo { get; set; }
        public NumerosDaMao Mao { get; set; }
        public NumerosDoVoo Voo { get; set; }
        public NumerosDaMesa Mesa { get; set; }
        public NumerosDaBarra Barra { get; set; }
        public NumerosDaDanca Danca { get; set; }
        public NumerosDoDiretor Diretor { get; set; }
        public NumerosDasConquistas Conquistas { get; set; }
        /// <summary>Todos os que algum final cita. Só os da mesa aparecem na partida.</summary>
        public List<ModeloDeIcone> Icones { get; set; }
        /// <summary>A ordem é a do fogo, quando há mais de uma queimando. A primeira fica ao fundo.</summary>
        public List<ModeloDeJanela> Janelas { get; set; }
        /// <summary>Alvos que não são janela, como a bateria.</summary>
        public List<LugarDaMesa> Lugares { get; set; }
        public CenaDaCamera Camera { get; set; }

        public static Numeros Ler(string json)
        {
            var numeros = Json.LerSemSobras<Numeros>(json) ?? throw new FormatException("numeros.json está vazio.");
            numeros.Conferir();
            return numeros;
        }

        public ModeloDeIcone Icone(string id) => Icones.Find(i => i.Id == id);
        public ModeloDeJanela Janela(string id) => Janelas.Find(j => j.Id == id);
        public bool TemLugar(string id) => Lugares.Exists(l => l.Id == id);

        private void Conferir()
        {
            Exigir(Sexta != null && Travamento != null && Fogo != null && Mao != null && Voo != null && Mesa != null && Danca != null && Conquistas != null && Camera != null, "falta uma parte");
            Exigir(Icones?.Count > 0 && Janelas?.Count > 0 && Lugares != null, "faltam ícones, janelas ou lugares");
            Exigir(Sexta.Duracao > 0 && Sexta.LimiteDaCombinacao <= Sexta.Duracao && Sexta.AvisosDeHora != null, "confira \"sexta\"");
            Exigir(Sexta.Agenda != null && Sexta.Agenda.Certa, "confira \"sexta.agenda\"");
            Exigir(Sexta.Final != null && Sexta.Final.Certo && Sexta.Final.LimiteSemPeca <= Sexta.Duracao, "confira \"sexta.final\"");
            Exigir(Diretor != null && Diretor.Certo, "confira \"diretor\"");
            Exigir(Travamento.SegundosPorPonto > 0 && Travamento.Avisos != null, "confira \"travamento\"");
            Exigir(Fogo.PassaEm > 0 && Fogo.PorPalavra > 0, "confira \"fogo\"");
            Exigir(Mao.Janela > 0 && Mao.Limiar > 0, "confira \"mao\"");
            Exigir(Mao.Calmo > 0 && Mao.Calmo < Mao.Limiar && Mao.Limiar <= Mao.Claro && Mao.Acalma > 0 && Mao.Firmeza > 0, "confira \"mao\": calmo < limiar <= claro");
            Exigir(Mesa.VoltaDoEmpurrao > 0 && Mesa.Doca?.Length == 4 && Mesa.Grade?.Length == 4 && Mesa.Grade[2] > 0 && Mesa.Grade[3] > 0, "confira \"mesa\"");
            Exigir(Barra?.Botoes?.Length == 4 && Barra.Largura > 0 && Barra.Vao?.Length == 2 && Barra.NumaLinha > 0 && Barra.Mostrar?.Length == 4 && Barra.Espera > 0, "confira \"barra\"");
            Exigir(Voo.Raio > 0 && Voo.Volta > 0 && Voo.DuracaoMaxima > 0, "confira \"voo\"");
            var ids = new HashSet<string>();
            foreach (var icone in Icones)
            {
                Exigir(!string.IsNullOrEmpty(icone.Id) && ids.Add(icone.Id), $"ícone sem id ou repetido: \"{icone.Id}\"");
                Exigir(!icone.NaMesa || icone.Casa?.Length == 2, $"ícone \"{icone.Id}\" sem casa");
            }
            ids.Clear();
            foreach (var janela in Janelas)
            {
                Exigir(!string.IsNullOrEmpty(janela.Id) && ids.Add(janela.Id), $"janela sem id ou repetida: \"{janela.Id}\"");
                Exigir(janela.Largura > 0 && janela.Altura > 0 && janela.Copias >= 1, $"janela \"{janela.Id}\" sem tamanho ou cópias");
                Exigir(!janela.Comum || janela.Minimo.Length == 2 && janela.Minimo150?.Length == 2 && janela.Copias == 1 && !janela.Fixa && janela.Controles?.Minimizar?.Length == 4 && janela.Controles.Maximizar?.Length == 4 && janela.Controles.Fechar?.Length == 4, $"janela \"{janela.Id}\": confira \"minimo\" e \"controles\"");
                Exigir(janela.Botao == null || janela.Botao.Length == 4, $"janela \"{janela.Id}\": o botão pede x, y, largura e altura");
            }
            foreach (var lugar in Lugares) Exigir(!string.IsNullOrEmpty(lugar.Id) && ids.Add(lugar.Id), $"lugar sem id ou repetido: \"{lugar.Id}\"");
            foreach (var janela in Janelas)
                foreach (var vizinha in janela.Vizinhas) Exigir(Janela(vizinha) != null, $"janela \"{janela.Id}\": a vizinha \"{vizinha}\" não existe");
            foreach (var icone in Icones)
            {
                if (icone.Uso != null) Conferir(icone, icone.Uso, EfeitoDoIcone.Distrai, EfeitoDoIcone.Cola);
                foreach (var efeito in icone.Arremesso) Conferir(icone, efeito, EfeitoDoIcone.ApagaPalavras, EfeitoDoIcone.EspalhaFogo, EfeitoDoIcone.Grita, EfeitoDoIcone.Digita);
            }
            foreach (var i in Diretor.Interrupcoes)
                foreach (var janela in new[] { i.SemJanela, i.ComJanela }) Exigir(janela == null || Janela(janela) != null, $"interrupção \"{i.Id}\": a janela \"{janela}\" não existe");
            Exigir(Janela(Alvo.Email) != null, "falta a janela do e-mail");
            Exigir(Janela(Alvo.Camera) != null, "falta a janela da câmera");
        }

        private void Conferir(ModeloDeIcone icone, EfeitoNoAlvo efeito, params EfeitoDoIcone[] podem)
        {
            Exigir(ExisteAlvo(efeito.Em), $"ícone \"{icone.Id}\": o alvo \"{efeito.Em}\" não existe");
            Exigir(Array.IndexOf(podem, efeito.Efeito) >= 0, $"ícone \"{icone.Id}\": {efeito.Efeito} não vale aqui");
            Exigir(efeito.Efeito != EfeitoDoIcone.Grita || efeito.Quem?.Count > 0, $"ícone \"{icone.Id}\": falta quem grita");
            Exigir(efeito.Efeito != EfeitoDoIcone.Digita || efeito.Quantas > 0 && efeito.PorSegundo > 0, $"ícone \"{icone.Id}\": confira \"quantas\" e \"porSegundo\"");
        }

        /// <summary>Uma janela, um lugar ou um dos alvos que mudam durante a sexta.</summary>
        public bool ExisteAlvo(string id) => id == Alvo.QualquerJanela || id == Alvo.JanelaEmChamas || id == Alvo.DaPeca || Janela(id) != null || TemLugar(id);

        private static void Exigir(bool certo, string recado)
        {
            if (!certo) throw new FormatException($"numeros.json: {recado}.");
        }
    }

    public sealed class NumerosDoFinal
    {
        /// <summary>Segundos que a peça aguenta solta até ir sozinha ao e-mail. Zero: não vai.</summary>
        public float AnexaEm { get; set; }
        /// <summary>Quantos desses segundos, no fim, são de voo até o e-mail.</summary>
        public float VooDaPeca { get; set; }
        /// <summary>Até quando vale a combinação de quem ainda não teve peça hoje.</summary>
        public float LimiteSemPeca { get; set; }
        /// <summary>Com tantos caos abertos, a segunda combinação do dia em diante não solta outro.</summary>
        public int CaosDemais { get; set; }
        /// <summary>A rede da última ajuda só vale para quem viu menos finais que isto.</summary>
        public int RedeAte { get; set; }
        /// <summary>Os segundos em que a ajuda sobe um degrau, do primeiro ao terceiro. Null: sem ajuda.</summary>
        public float[] Ajuda { get; set; }

        internal bool Certo => AnexaEm >= 0 && VooDaPeca >= 0 && CaosDemais > 0 && (Ajuda == null || Ajuda.Length == 3);
    }

    public sealed class NumerosDaSexta
    {
        /// <summary>Em segundos de partida, das 9h às 18h.</summary>
        public float Duracao { get; set; }
        public float Abre { get; set; }
        public float Fecha { get; set; }
        public float LimiteDaCombinacao { get; set; }
        /// <summary>Como se chega a um final: a peça, os caos da combinação e a ajuda.</summary>
        public NumerosDoFinal Final { get; set; }
        public NumerosDaAgenda Agenda { get; set; }
        /// <summary>Quando a ala sai, se ninguém arremessou nada, e quando volta se o feriado não vinga.</summary>
        public float Feriado { get; set; }
        public float VoltaDoFeriado { get; set; }
        /// <summary>Na primeira sexta, até quando o ícone e o alvo piscam.</summary>
        public float FimDaDica { get; set; }
        /// <summary>Quanto dura a falha na tela da reprise.</summary>
        public float Falha { get; set; }
        public float Distracao { get; set; }
        /// <summary>Quanto o jogo ao vivo demora a voltar, depois da distração.</summary>
        public float Intervalo { get; set; }
        public float PrimeiraPergunta { get; set; }
        public float EntrePerguntas { get; set; }
        /// <summary>Horas do relógio que viram acontecimento: a Mimosa sobe, o céu muda, a tarde acaba.</summary>
        public List<float> AvisosDeHora { get; set; }
        /// <summary>Na primeira sexta do save, a câmera só abre aos tantos segundos.</summary>
        public float CameraNaEstreia { get; set; }
    }

    /// <summary>O ritmo dos caos que abrem sozinhos, em segundos. Os pares são "de, até": sorteia-se entre os dois.</summary>
    public sealed class NumerosDaAgenda
    {
        public float[] Primeiro { get; set; }
        /// <summary>Na primeira sexta do save: depois da dica.</summary>
        public float[] PrimeiroDaEstreia { get; set; }
        /// <summary>Sorteado uma vez por sexta, multiplica todos os intervalos: há dias corridos e dias mansos.</summary>
        public float[] Humor { get; set; }
        /// <summary>O intervalo no começo do dia. Vai virando o de tarde aos poucos.</summary>
        public float[] DeManha { get; set; }
        public float[] DeTarde { get; set; }
        /// <summary>A partir desta hora, o intervalo já é o de tarde.</summary>
        public float RitmoCheio { get; set; }
        /// <summary>Depois desta hora, não abre mais nenhum.</summary>
        public float Ultimo { get; set; }
        /// <summary>Com tantos abertos, o próximo espera.</summary>
        public int Aperto { get; set; }
        /// <summary>O respiro depois de um aperto.</summary>
        public float Respiro { get; set; }
        /// <summary>O mínimo depois de qualquer caos abrir, também os de uma combinação.</summary>
        public float Folga { get; set; }
        /// <summary>O intervalo de quem ainda não arremessou nem resolveu nada.</summary>
        public float SemReagir { get; set; }

        internal bool Certa => Par(Primeiro) && Par(PrimeiroDaEstreia) && Par(Humor) && Par(DeManha) && Par(DeTarde) && RitmoCheio > 0 && Ultimo > 0 && Aperto > 0;
        internal static bool Par(float[] limites) => limites?.Length == 2 && limites[0] > 0 && limites[1] >= limites[0];
    }

    public enum EfeitoDaInterrupcao { Nenhum, Escorrega, Pula, Sopra }

    /// <summary>Uma coisa leve que acontece quando a sexta está parada. O desenho e o som são da tela.</summary>
    public sealed class DadosDaInterrupcao
    {
        public string Id { get; set; }
        public float Duracao { get; set; }
        /// <summary>O que ela faz na mesa.</summary>
        public EfeitoDaInterrupcao Efeito { get; set; }
        /// <summary>Quanto mexe, em pixels.</summary>
        public float Forca { get; set; }
        /// <summary>Um clique nela a manda embora. Não clicar não custa nada.</summary>
        public bool Clique { get; set; }
        /// <summary>Acontece na câmera, e a ala reage assim. Com a câmera ocupada, fica para depois.</summary>
        public MotivoDaAla? Ala { get; set; }
        /// <summary>Não vem com esta janela aberta: o lugar é dela.</summary>
        public string SemJanela { get; set; }
        /// <summary>Só vem com esta janela à vista: é nela que acontece.</summary>
        public string ComJanela { get; set; }
    }

    public sealed class NumerosDoDiretor
    {
        /// <summary>De, até: quanto tempo sem nada visível chama uma interrupção.</summary>
        public float[] Quietude { get; set; }
        /// <summary>Com caos demais, ela só vem aqui, e sem tocar na mesa.</summary>
        public float Limite { get; set; }
        public int CaosDemais { get; set; }
        /// <summary>Uma em cada tantas toca na mesa.</summary>
        public int MexeACada { get; set; }
        public List<DadosDaInterrupcao> Interrupcoes { get; set; }

        internal bool Certo
        {
            get
            {
                if (!NumerosDaAgenda.Par(Quietude) || Limite <= 0 || CaosDemais < 1 || MexeACada < 1 || Interrupcoes == null) return false;
                var ids = new HashSet<string>();
                foreach (var i in Interrupcoes)
                    if (string.IsNullOrEmpty(i.Id) || !ids.Add(i.Id) || i.Duracao <= 0 || i.Efeito != EfeitoDaInterrupcao.Nenhum && i.Forca <= 0 || i.Ala is MotivoDaAla ala && !AcontecimentoDaAla.EhAcontecimento(ala)) return false;
                return true;
            }
        }
    }

    public sealed class NumerosDoTravamento
    {
        public float SegundosPorPonto { get; set; }
        public float Alivio { get; set; }
        /// <summary>Em ordem: passar de cada um, subindo, vira acontecimento.</summary>
        public List<float> Avisos { get; set; }
    }

    public sealed class NumerosDoFogo
    {
        public float PassaEm { get; set; }
        public float PorPalavra { get; set; }
    }

    /// <summary>O gesto. É o que o teste com pessoas mais deve mudar.</summary>
    public sealed class NumerosDaMao
    {
        /// <summary>Segundos entre dois cliques no título para maximizar.</summary>
        public float DoisCliques { get; set; }
        /// <summary>Em pixels por segundo: acima disto, por <see cref="Confirma"/> segundos, soltar passa a arremessar.</summary>
        public float Limiar { get; set; }
        /// <summary>Acima disto, arremessa na hora: é o puxão de um gesto só.</summary>
        public float Claro { get; set; }
        /// <summary>Abaixo disto, por <see cref="Acalma"/> segundos, soltar volta a usar.</summary>
        public float Calmo { get; set; }
        public float Confirma { get; set; }
        public float Acalma { get; set; }
        /// <summary>Quanto a direção do arremesso demora a seguir a mão, em segundos: sem isso, a seta treme.</summary>
        public float Firmeza { get; set; }
        /// <summary>Quanto o ícone descansa em cima do alvo até a tela dizer o nome dele.</summary>
        public float Repouso { get; set; }
        /// <summary>Quanto do passado recente conta ao soltar, em segundos.</summary>
        public float Janela { get; set; }
        /// <summary>A menor duração usada na conta, contra duas amostras quase juntas.</summary>
        public float Minimo { get; set; }
        /// <summary>A que distância do centro dá para pegar um ícone.</summary>
        public float RaioDePegar { get; set; }
    }

    public sealed class NumerosDoVoo
    {
        public float Impulso { get; set; }
        public float VelocidadeMaxima { get; set; }
        public float VelocidadeMinima { get; set; }
        public float Atrito { get; set; }
        public float Quique { get; set; }
        public float DuracaoMaxima { get; set; }
        /// <summary>Da colisão, um pouco menor que o desenho.</summary>
        public float Raio { get; set; }
        public float Volta { get; set; }
        public float Ricochete { get; set; }
        /// <summary>A parte da velocidade que sobra depois de bater.</summary>
        public float Rebate { get; set; }
    }

    public sealed class NumerosDaMesa
    {
        public float Largura { get; set; }
        public float Altura { get; set; }
        /// <summary>Onde começa a barra de tarefas.</summary>
        public float Chao { get; set; }
        /// <summary>A bandeja da doca: x, y, largura e altura. Fica por cima das janelas.</summary>
        public float[] Doca { get; set; }
        /// <summary>Onde acabam as duas colunas dos ícones. Caos, placa e selo não vão para cá; a pessoa arrasta janela para onde quiser.</summary>
        public float JanelaDeX { get; set; }
        /// <summary>Onde acaba o menu de cima.</summary>
        public float JanelaDeY { get; set; }
        public float JanelaAteY { get; set; }
        /// <summary>A grade dos ícones: o centro do primeiro lugar e o passo até o próximo, para o lado e para baixo.</summary>
        public float[] Grade { get; set; }
        public float PecaLargura { get; set; }
        public float PecaAltura { get; set; }
        public float PecaDeY { get; set; }
        public float PecaAteY { get; set; }
        /// <summary>Em pixels por segundo: a pressa das janelas de voltar ao lugar, quando ninguém mais as empurra.</summary>
        public float VoltaDoEmpurrao { get; set; }
    }

    /// <summary>Os botões das janelas na barra de baixo.</summary>
    public sealed class NumerosDaBarra
    {
        /// <summary>O espaço que eles dividem: x, y, largura e altura.</summary>
        public float[] Botoes { get; set; }
        /// <summary>A maior largura de um botão.</summary>
        public float Largura { get; set; }
        /// <summary>O vão entre eles: com uma linha, e com duas.</summary>
        public float[] Vao { get; set; }
        /// <summary>Até quantos botões cabem numa linha só. Acima disto são duas, para o nome caber.</summary>
        public int NumaLinha { get; set; }
        /// <summary>O canto que mostra a área de trabalho: x, y, largura e altura.</summary>
        public float[] Mostrar { get; set; }
        /// <summary>Segundos com um ícone na mão, parado em cima de um botão, até a janela dele vir.</summary>
        public float Espera { get; set; }
    }

    /// <summary>Os três botões de uma janela: x, y, largura e altura. Com x negativo, conta da borda direita.</summary>
    public sealed class ControlesDaJanela
    {
        public float[] Minimizar { get; set; }
        public float[] Maximizar { get; set; }
        public float[] Fechar { get; set; }
    }

    public sealed class NumerosDaDanca
    {
        public float Amplitude { get; set; }
        /// <summary>A altura do passo, como parte da amplitude.</summary>
        public float Achatada { get; set; }
        public float VoltasPorSegundo { get; set; }
        /// <summary>Quanto demora para a dança pegar, e para parar.</summary>
        public float Entrada { get; set; }
    }

    public sealed class NumerosDasConquistas
    {
        public int ArremessosDaPontaria { get; set; }
        public int ArremessosDaChuva { get; set; }
        public int CaosDoBombeiro { get; set; }
        public float BarraPorUmFio { get; set; }
        public float BarraGelada { get; set; }
        public float FolgaDoClipe { get; set; }
    }

    public sealed class CenaDaCamera
    {
        /// <summary>O canto da cena, a partir do canto da janela da câmera, e quanto ela encolhe.</summary>
        public float X { get; set; }
        public float Y { get; set; }
        public float Escala { get; set; }
    }

    public enum EfeitoDoIcone { Nenhum, Distrai, ApagaPalavras, EspalhaFogo, Grita, Cola, Digita }

    /// <summary>O que um ícone faz num alvo, fora das combinações e dos caos.</summary>
    public sealed class EfeitoNoAlvo
    {
        public string Em { get; set; }
        public EfeitoDoIcone Efeito { get; set; }
        public int Quantas { get; set; }
        public float PorSegundo { get; set; }
        /// <summary>Quem pode começar a gritar no chat.</summary>
        public List<string> Quem { get; set; }
    }

    public sealed class ModeloDeIcone
    {
        public string Id { get; set; }
        /// <summary>Falso: já é citado nos dados, mas ainda não aparece.</summary>
        public bool NaMesa { get; set; } = true;
        /// <summary>O centro do desenho, quando está guardado.</summary>
        public float[] Casa { get; set; }
        public EfeitoNoAlvo Uso { get; set; }
        public List<EfeitoNoAlvo> Arremesso { get; set; } = new List<EfeitoNoAlvo>();
    }

    public sealed class ModeloDeJanela
    {
        public string Id { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public float Largura { get; set; }
        public float Altura { get; set; }
        /// <summary>A faixa de cima, por onde se arrasta.</summary>
        public float Titulo { get; set; }
        /// <summary>Quantas iguais podem existir. As de várias cópias não dançam.</summary>
        public int Copias { get; set; } = 1;
        /// <summary>Falso: só aparece com o caos dela.</summary>
        public bool Aberta { get; set; } = true;
        /// <summary>Mora na doca: não se arrasta nem dança.</summary>
        public bool Fixa { get; set; }
        /// <summary>Cenário: arrasta-se como as outras, mas não é alvo, não queima e não dança.</summary>
        public bool Enfeite { get; set; }
        /// <summary>Para onde o fogo passa, em ordem de preferência.</summary>
        public List<string> Vizinhas { get; set; } = new List<string>();
        /// <summary>O diretor da sexta não a espirra nem deixa outra cair em cima dela. Só o e-mail.</summary>
        public bool AoFundo { get; set; }
        /// <summary>Começa guardada na barra.</summary>
        public bool Minimizada { get; set; }
        /// <summary>A menor largura e altura, com o texto a 150%.</summary>
        public float[] Minimo150 { get; set; }
        /// <summary>A menor largura e altura, com o texto a 100%. Quem tem isto é uma janela de sempre: muda de tamanho, minimiza e maximiza.</summary>
        public float[] Minimo { get; set; }
        public bool Comum => Minimo != null;
        /// <summary>Fecha de verdade, e reabre pela barra.</summary>
        public bool Fecha { get; set; }
        public ControlesDaJanela Controles { get; set; }
        /// <summary>O botão de fechar de um aviso: x, y, largura e altura, a partir do canto da janela.</summary>
        public float[] Botao { get; set; }
    }

    public sealed class LugarDaMesa
    {
        public string Id { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public float Largura { get; set; }
        public float Altura { get; set; }
        public Area Area => new Area(X, Y, Largura, Altura);
    }
}
