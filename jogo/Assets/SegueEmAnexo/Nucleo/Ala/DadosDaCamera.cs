using System;
using System.Collections.Generic;
using System.Linq;

namespace SegueEmAnexo
{
    /// <summary>Dados/camera.json: tempos, quem aparece, reações e poses. Mudar número ou pose não pede código.</summary>
    public sealed class DadosDaCamera
    {
        public TemposDaCamera Tempos { get; set; }
        public Dictionary<Pessoa, FichaDaPessoa> Pessoas { get; set; }
        /// <summary>Lugares da cena de 1220x540 para onde se olha.</summary>
        public Dictionary<string, float[]> Pontos { get; set; }
        /// <summary>O que fazem quando nada acontece, um por vez.</summary>
        public List<GestoDaAla> Gestos { get; set; }
        /// <summary>As viradas da cadeira 7, quando ninguém espera.</summary>
        public List<GestoDaAla> Viradas { get; set; }
        public List<ReacaoDaAla> Reacoes { get; set; }
        public MolaDaAla Mola { get; set; }
        public Dictionary<Pessoa, Dictionary<string, PoseDaAla>> Poses { get; set; }

        public static DadosDaCamera Ler(string json)
        {
            var dados = Json.Ler<DadosDaCamera>(json) ?? throw new FormatException("camera.json está vazio.");
            dados.Conferir();
            return dados;
        }

        /// <summary>Erro de digitação aparece ao abrir, e não no meio da sexta.</summary>
        public void Conferir()
        {
            if (Tempos == null || Pessoas == null || Pontos == null || Gestos == null || Viradas == null || Reacoes == null || Mola == null || Poses == null)
                throw new FormatException("camera.json: falta uma parte.");
            foreach (Pessoa quem in Enum.GetValues(typeof(Pessoa)))
            {
                if (!Pessoas.TryGetValue(quem, out var ficha) || ficha.Olhos?.Length != 2 || ficha.Alcance?.Length != 2) throw new FormatException($"camera.json: falta a ficha de {quem}.");
                if (!Poses.TryGetValue(quem, out var poses) || !poses.ContainsKey(Ala.Parado)) throw new FormatException($"camera.json: falta a pose \"{Ala.Parado}\" de {quem}.");
                foreach (var pose in poses) ConferirOlhar(pose.Value.Olhar, $"{quem}, {pose.Key}");
            }
            foreach (var ponto in Pontos)
                if (ponto.Value?.Length != 2) throw new FormatException($"camera.json: o ponto \"{ponto.Key}\" precisa de x e y.");
            foreach (var gesto in Gestos.Concat(Viradas)) ConferirPose(gesto.Quem, gesto.Pose, "gesto");
            foreach (MotivoDaAla motivo in Enum.GetValues(typeof(MotivoDaAla)))
            {
                var quantas = Reacoes.Count(r => r.Quando == motivo);
                // A pergunta do final 24 só dá o passo para trás: não tem pose própria.
                if (quantas != (motivo == MotivoDaAla.Perguntou ? 0 : 1)) throw new FormatException($"camera.json: {quantas} reações para {motivo}.");
            }
            foreach (var reacao in Reacoes) Conferir(reacao);
        }

        private void Conferir(ReacaoDaAla reacao)
        {
            var onde = reacao.Quando.ToString();
            if (reacao.Fases == null || reacao.Fases.Count == 0) throw new FormatException($"camera.json: {onde} não tem fase.");
            foreach (var fase in reacao.Fases)
            {
                ConferirOlhar(fase.Olhar, onde);
                ConferirOlhar(fase.OlharDeQuemPuxa, onde);
                if (fase.Poses != null)
                    foreach (var par in fase.Poses) ConferirPose(par.Key, par.Value, onde);
                if (fase.Puxa != null)
                {
                    if (!reacao.PuxaOPior && (reacao.Puxa == null || reacao.Puxa.Count == 0)) throw new FormatException($"camera.json: {onde} não diz quem puxa.");
                    foreach (var quem in reacao.QuemPodePuxar()) ConferirPose(quem, fase.Puxa, onde);
                }
                if (fase.Outros == null) continue;
                foreach (var ficha in Pessoas)
                {
                    var temOutra = fase.Poses != null && fase.Poses.ContainsKey(ficha.Key) || fase.Puxa != null && reacao.Puxa != null && reacao.Puxa.Contains(ficha.Key);
                    if (!ficha.Value.Indiferente && !temOutra) ConferirPose(ficha.Key, fase.Outros, onde);
                }
            }
            // Só a última fase pode ficar "enquanto durar", e só no que dura.
            for (var i = 0; i < reacao.Fases.Count; i++)
                if (reacao.Fases[i].Dura <= 0f && (i < reacao.Fases.Count - 1 || reacao.Repete || reacao.Curta)) throw new FormatException($"camera.json: fase {i + 1} de {onde} sem duração.");
        }

        private void ConferirPose(Pessoa quem, string pose, string onde)
        {
            if (pose != Ala.RepeteOUltimo && !Poses[quem].ContainsKey(pose ?? "")) throw new FormatException($"camera.json: {quem} não tem a pose \"{pose}\", usada em {onde}.");
        }

        private void ConferirOlhar(string olhar, string onde)
        {
            if (olhar == null || olhar == Ala.OlharCoisa || olhar == Ala.OlharTela || Pontos.ContainsKey(olhar) || Ala.TentarPessoa(olhar, out _)) return;
            throw new FormatException($"camera.json: \"{olhar}\" não é lugar de olhar, em {onde}.");
        }
    }

    public sealed class TemposDaCamera
    {
        /// <summary>A mesma reação curta não recomeça antes disto, em segundos.</summary>
        public float Descanso { get; set; }
        public float GestoDe { get; set; }
        public float GestoAte { get; set; }
        public float ViradaDe { get; set; }
        public float ViradaAte { get; set; }
        /// <summary>Quanto o Minino ainda solta fumaça depois do fogo.</summary>
        public float Fumaca { get; set; }
        /// <summary>Quanto alguém leva para sair pela borda ou voltar.</summary>
        public float Andar { get; set; }
        /// <summary>O feriado inteiro, do primeiro que sai ao último, e a distância entre um e outro na fila.</summary>
        public float Feriado { get; set; }
        public float Fila { get; set; }
        /// <summary>O passo para trás a cada pergunta do final 24, em unidades da cena.</summary>
        public float PassoAtras { get; set; }
        public float Travou60 { get; set; }
        public float Travou85 { get; set; }
        public float HoraDaMimosa { get; set; }
        public float HoraDaTarde { get; set; }
        public float HoraDaNoite { get; set; }
        public float HoraDeJuntar { get; set; }
        public float HoraDeEncarar { get; set; }
        public float EscuroDaNoite { get; set; }
        public float EscuroDoFeriado { get; set; }
        /// <summary>Onde a cadeira 7 encosta no feriado, contado do lugar dela.</summary>
        public float[] Encosta { get; set; }
    }

    public enum BordaDaCamera { Esquerda, Direita }

    public sealed class FichaDaPessoa
    {
        /// <summary>Quanto demora a entender o que aconteceu, em segundos.</summary>
        public float Atraso { get; set; }
        /// <summary>Só reage quando a reação cita o nome.</summary>
        public bool Indiferente { get; set; }
        public BordaDaCamera Borda { get; set; }
        /// <summary>Some e aparece na hora: quem leva é a mão do jogador.</summary>
        public bool NaoAnda { get; set; }
        /// <summary>Onde ficam os olhos na cena de 1220x540.</summary>
        public float[] Olhos { get; set; }
        /// <summary>Quanto a pupila anda, em unidades da cena.</summary>
        public float[] Alcance { get; set; }
        /// <summary>Altura dos sinais acima do pé.</summary>
        public float Topo { get; set; }
    }

    public sealed class GestoDaAla
    {
        public Pessoa Quem { get; set; }
        public string Pose { get; set; }
        public float Dura { get; set; }
    }

    public sealed class ReacaoDaAla
    {
        public MotivoDaAla Quando { get; set; }
        public int Prioridade { get; set; }
        /// <summary>Os protagonistas.</summary>
        public List<Pessoa> Puxa { get; set; }
        /// <summary>Quem puxa quando nenhum protagonista está na câmera.</summary>
        public Pessoa? Reserva { get; set; }
        /// <summary>O protagonista é quem estava pior: o último que puxou algo que aflige.</summary>
        public bool PuxaOPior { get; set; }
        public bool Aflige { get; set; }
        /// <summary>O quadro da parede balança.</summary>
        public bool Balanca { get; set; }
        /// <summary>As fases recomeçam enquanto durar.</summary>
        public bool Repete { get; set; }
        /// <summary>Quanto ainda dura depois que o motivo acaba.</summary>
        public float Sobra { get; set; }
        /// <summary>Os outros reagem com esta distância entre eles.</summary>
        public float UmDeCadaVez { get; set; }
        public List<FaseDaReacao> Fases { get; set; }

        // Só nos finais: quem aparece, em vez da regra do modo.
        public List<Pessoa> Presentes { get; set; }
        public List<Pessoa> NaMesa { get; set; }
        /// <summary>Vão embora em fila, nesta ordem.</summary>
        public List<Pessoa> Saem { get; set; }

        /// <summary>Curta tem começo, meio e fim, e entra uma por vez. As outras duram o que o motivo durar.</summary>
        internal bool Curta => Quando <= MotivoDaAla.FimDaTarde;

        internal float Duracao()
        {
            var soma = 0f;
            foreach (var fase in Fases) soma += fase.Dura;
            return soma;
        }

        internal IEnumerable<Pessoa> QuemPodePuxar()
        {
            foreach (var quem in Puxa ?? new List<Pessoa>()) yield return quem;
            if (Reserva is { } reserva) yield return reserva;
            if (!PuxaOPior) yield break;
            yield return Pessoa.Minino;
            yield return Pessoa.Toezim;
        }
    }

    public sealed class FaseDaReacao
    {
        /// <summary>Em segundos. Zero é "enquanto durar".</summary>
        public float Dura { get; set; }
        /// <summary>A pose dos protagonistas.</summary>
        public string Puxa { get; set; }
        /// <summary>A pose do resto. Sem isto, o resto continua no que estava fazendo.</summary>
        public string Outros { get; set; }
        /// <summary>Quem foge à regra dos outros.</summary>
        public Dictionary<Pessoa, string> Poses { get; set; }
        /// <summary>Para onde olham, no lugar do olhar da pose.</summary>
        public string Olhar { get; set; }
        public string OlharDeQuemPuxa { get; set; }
        /// <summary>Nem respiram.</summary>
        public bool Imovel { get; set; }
    }

    public sealed class MolaDaAla
    {
        public float Rigidez { get; set; }
        public float Amortecimento { get; set; }
        /// <summary>Com "Menos movimento": chega devagar e não passa do ponto.</summary>
        public float RigidezCalma { get; set; }
    }

    public enum MovimentoDaPose { Nenhum, Pula, Treme, Corre, Cochila, Mastiga, Anota, AnotaRapido, Acena, Mostra, Puxa, Esquenta, Concorda, Digita, Pisca }

    public sealed class PoseDaAla
    {
        /// <summary>"coisa", "tela", um ponto da cena ou uma pessoa. Sem isto, vale <see cref="Direcao"/>.</summary>
        public string Olhar { get; set; }
        public float[] Direcao { get; set; }
        /// <summary>A cabeça vira para o lado do que olha.</summary>
        public bool Vira { get; set; }
        /// <summary>Mexe-se muito: no máximo dois assim por vez.</summary>
        public bool Grande { get; set; }
        public MovimentoDaPose Mov { get; set; }
        /// <summary>Lugar e peça. Null esconde.</summary>
        public Dictionary<string, string> Pecas { get; set; }
        public Dictionary<string, GiroDaPeca> Giros { get; set; }
        public SinalDaPose Sinal { get; set; }
    }

    /// <summary>Um lugar do corpo fora do padrão: posição em unidades da cena, giro em graus e tamanho.</summary>
    public sealed class GiroDaPeca
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float R { get; set; }
        public float Sx { get; set; } = 1f;
        public float Sy { get; set; } = 1f;
    }

    /// <summary>O susto, o suor e o "zzz" desenhados perto da cabeça.</summary>
    public sealed class SinalDaPose
    {
        public string Peca { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public float Espera { get; set; }
        /// <summary>Zero fica enquanto a pose durar.</summary>
        public float Dura { get; set; }
    }
}
