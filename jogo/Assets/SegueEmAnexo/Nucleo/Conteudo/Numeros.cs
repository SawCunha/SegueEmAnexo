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
            Exigir(Sexta.Duracao > 0 && Sexta.LimiteDaCombinacao <= Sexta.Duracao && Sexta.HorasDoCaos != null && Sexta.AvisosDeHora != null, "confira \"sexta\"");
            Exigir(Travamento.SegundosPorPonto > 0 && Travamento.Avisos != null, "confira \"travamento\"");
            Exigir(Fogo.PassaEm > 0 && Fogo.PorPalavra > 0, "confira \"fogo\"");
            Exigir(Mao.Janela > 0 && Mao.Limiar > 0, "confira \"mao\"");
            Exigir(Mao.Calmo > 0 && Mao.Calmo < Mao.Limiar && Mao.Limiar <= Mao.Claro && Mao.Acalma > 0 && Mao.Firmeza > 0, "confira \"mao\": calmo < limiar <= claro");
            Exigir(Mesa.VoltaDoEmpurrao > 0 && Mesa.Doca?.Length == 4 && Mesa.Grade?.Length == 4 && Mesa.Grade[2] > 0 && Mesa.Grade[3] > 0, "confira \"mesa\"");
            Exigir(Barra?.Primeiro?.Length == 4 && Barra.Passo?.Length == 2 && Barra.PorLinha > 0 && Barra.Mostrar?.Length == 4 && Barra.Espera > 0, "confira \"barra\"");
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
                Exigir(!janela.Comum || janela.Minimo.Length == 2 && janela.Copias == 1 && !janela.Fixa && janela.Controles?.Minimizar?.Length == 4 && janela.Controles.Maximizar?.Length == 4 && janela.Controles.Fechar?.Length == 4, $"janela \"{janela.Id}\": confira \"minimo\" e \"controles\"");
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

    public sealed class NumerosDaSexta
    {
        /// <summary>Em segundos de partida, das 9h às 18h.</summary>
        public float Duracao { get; set; }
        public float Abre { get; set; }
        public float Fecha { get; set; }
        public float LimiteDaCombinacao { get; set; }
        public List<float> HorasDoCaos { get; set; }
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
        /// <summary>x, y, largura e altura.</summary>
        public float[] Primeiro { get; set; }
        /// <summary>Quanto anda até o próximo da linha, e até a próxima linha.</summary>
        public float[] Passo { get; set; }
        public int PorLinha { get; set; }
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
