using System;
using System.Collections.Generic;

namespace SegueEmAnexo
{
    /// <summary>O que pode acontecer numa sexta. Entre parênteses, os campos que vêm preenchidos além da hora.</summary>
    public enum Aconteceu
    {
        // A mão e os ícones.
        /// <summary>(Icone, X, Y)</summary>
        Pegou,
        /// <summary>Solto com calma, sem resolver nada. (Icone, X, Y e Alvo, se caiu em algum)</summary>
        NaoServiu,
        /// <summary>(Icone, X, Y)</summary>
        Arremessou,
        /// <summary>(Icone, X, Y)</summary>
        Quicou,
        /// <summary>Arremessado, bateu em quem reage. Valor 1 se foi de tabela. (Icone, Alvo, Valor, X, Y)</summary>
        Acertou,
        /// <summary>O voo acabou sem bater em nada que reaja. (Icone, X, Y)</summary>
        Errou,

        // Os caos.
        /// <summary>(Caos)</summary>
        CaosAbriu,
        /// <summary>Um uso certo: some um caos, ou o fogo de uma janela. (Icone, Alvo, Caos, X, Y)</summary>
        Resolveu,
        /// <summary>Mais um aviso. (Alvo, Caos, X, Y)</summary>
        JanelaAbriu,
        /// <summary>Clicou para fechar, e já não cabe mais aviso. (Alvo, X, Y)</summary>
        CliqueInutil,
        /// <summary>Clicou em "Fechar" num aviso que volta: ver <see cref="Sexta.FechouEmVao"/>. Valor 1 se já estavam todos abertos. (Alvo, Caos, Valor, X, Y)</summary>
        FechouEmVao,
        /// <summary>(Alvo, X, Y)</summary>
        PegouFogo,
        /// <summary>(Alvo, X, Y)</summary>
        ApagouFogo,
        /// <summary>A barra passou deste número, subindo. (Valor)</summary>
        TravamentoSubiu,
        /// <summary>A ala parou para ver o jogo. (Icone, X, Y)</summary>
        Distraiu,
        /// <summary>Alguém passou a escrever em maiúsculas. (Alvo: a pessoa)</summary>
        Gritou,
        /// <summary>Uma janela foi minimizada, maximizada, fechada ou trazida de volta. (Alvo, Valor: um <see cref="GestoDeJanela"/>, X, Y do ponteiro)</summary>
        JanelaMudou,

        // O e-mail.
        /// <summary>Entrou uma letra. Qual tecla foi, ninguém sabe.</summary>
        Escreveu,
        /// <summary>A tecla não valeu: o texto está coberto, ou já está todo escrito.</summary>
        NaoEscreveu,
        /// <summary>(Valor: a palavra, X, Y)</summary>
        PalavraQueimou,

        /// <summary>A figurinha pôs uma palavra queimada de volta. (Icone, Alvo, Valor: a palavra, X, Y)</summary>
        Colou,

        // Combinação e peça.
        /// <summary>A combinação de um final se completou. (Icone, Alvo, Valor: o final, X, Y)</summary>
        Combinou,
        /// <summary>A combinação está certa, mas passou do minuto 8. (Icone, Alvo, Valor: o final, X, Y)</summary>
        TardeDemais,
        /// <summary>Déjà vu: a peça sai carimbada e se desfaz. (Icone, Alvo: a peça, Valor: o final, X, Y)</summary>
        Reprise,
        /// <summary>Uma pista de um final que falta. (Icone: o que pisca, Valor: o final)</summary>
        DeuPista,
        /// <summary>(Alvo: a peça, X, Y)</summary>
        PecaSaiu,
        /// <summary>A peça entrou no e-mail. (Icone: "sozinha" se foi sem a mão, ou null; Alvo: a peça, X, Y)</summary>
        PecaNoEmail,
        /// <summary>Uma receita trouxe para a frente a peça que já estava no e-mail. (Alvo: a peça, Valor: o final, X, Y)</summary>
        AssuntoMudou,
        /// <summary>Valor: quantos segundos faltavam para o chefe levar. (Alvo: a peça, Caos, Valor)</summary>
        PecaPresa,
        /// <summary>O chefe levou, ou queimou. (Alvo: a peça, X, Y)</summary>
        PecaPerdida,
        /// <summary>O chefe puxou até o fim e largou: a peça fica presa. (Alvo: a peça, Caos)</summary>
        ChefeDesistiu,
        /// <summary>A ajuda da tarde subiu um degrau. (Icone: o que pisca; Alvo: onde jogar, a partir do degrau 2; Valor: o degrau)</summary>
        AjudaSubiu,
        /// <summary>Na última ajuda, um arremesso qualquer serviu; o <see cref="Combinou"/> vem em seguida. (Icone, Alvo, Valor: o final, X, Y)</summary>
        RedeAgiu,

        /// <summary>A hora em que o final já começa a aprontar, com a peça no e-mail; no 3, 17h58. (Alvo: a peça, Valor: o final)</summary>
        Consequencia,

        // O dia.
        /// <summary>O relógio da barra passou desta hora. (Valor: 16 é 16h, 17,5 é 17h30)</summary>
        DeuHora,
        /// <summary>A ala saiu para emendar.</summary>
        Feriado,
        /// <summary>A ala voltou: o feriado não vingou.</summary>
        FeriadoNaoVingou,
        /// <summary>Uma interrupção leve; ver <see cref="Sexta.Interrupcao"/>. (Alvo: o id dela, Icone: o que escorrega, Valor: segundos, X, Y)</summary>
        Interrompeu,
        /// <summary>(Alvo: o id dela, Icone, Valor: 1 se a pessoa a mandou embora)</summary>
        InterrupcaoAcabou,
        /// <summary>Tõezim quer saber se você está ocupado.</summary>
        ToezimPerguntou,
        /// <summary>Algo da atualização do sistema; ver <see cref="Acontecimento.DaAtualizacao"/>.</summary>
        Atualizacao,
        /// <summary>A sexta acabou; ver <see cref="Sexta.Desfecho"/>. (Valor: o final, ou 0)</summary>
        Acabou
    }

    public readonly struct Acontecimento
    {
        public readonly Aconteceu Tipo;
        /// <summary>Segundos de partida.</summary>
        public readonly double Hora;
        public readonly string Icone, Alvo, Caos;
        public readonly float Valor;
        /// <summary>Onde foi, na tela de 1920x1080.</summary>
        public readonly float X, Y;
        /// <summary>Só em <see cref="Aconteceu.Atualizacao"/>.</summary>
        public readonly AcontecimentoDaAtualizacao DaAtualizacao;

        internal Acontecimento(Aconteceu tipo, double hora, string icone, string alvo, string caos, float valor, float x, float y, AcontecimentoDaAtualizacao daAtualizacao)
        {
            Tipo = tipo;
            Hora = hora;
            Icone = icone;
            Alvo = alvo;
            Caos = caos;
            Valor = valor;
            X = x;
            Y = y;
            DaAtualizacao = daAtualizacao;
        }

        public override string ToString() => FormattableString.Invariant($"{Hora:0.000} {Tipo} {Icone} {Alvo} {Caos} {Valor:0.##}");
    }

    /// <summary>A fila de acontecimentos do quadro.</summary>
    internal sealed class Diario
    {
        public readonly List<Acontecimento> Lista = new List<Acontecimento>(256);
        public double Hora;

        public void Contar(Aconteceu tipo, string icone = null, string alvo = null, string caos = null, float valor = 0, float x = 0, float y = 0) =>
            Lista.Add(new Acontecimento(tipo, Hora, icone, alvo, caos, valor, x, y, default));

        public void Contar(in AcontecimentoDaAtualizacao daAtualizacao) =>
            Lista.Add(new Acontecimento(Aconteceu.Atualizacao, Hora, null, null, null, 0, 0, 0, daAtualizacao));
    }
}
