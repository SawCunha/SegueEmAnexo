using System.Linq;
using Arremesso.Regras;
using UnityEngine;
using UnityEngine.UIElements;

namespace Arremesso.Tela
{
    /// <summary>Fim da sexta: três passos por final, os dados do teste e as conquistas.</summary>
    public sealed partial class TelaDoComputador
    {
        VisualElement _telaDeFim;
        bool _fimAberto;
        int _passoDoFim;
        bool _dadosRegistrados;

        void MontarFim()
        {
            _fimAberto = false;
            _passoDoFim = 0;
            _telaDeFim = new VisualElement();
            _telaDeFim.AddToClassList("camada");
            _telaDeFim.AddToClassList("fundo-fim");
            _telaDeFim.style.display = DisplayStyle.None;
            _palco.Add(_telaDeFim);
        }

        void AbrirFim()
        {
            _fimAberto = true;
            LargarTudo();
            _telaDeFim.style.display = DisplayStyle.Flex;
            RegistrarDados();
            MostrarPasso();
        }

        /// <summary>Uma linha por sexta. Chamada também ao recomeçar e ao fechar: aí a sexta sai como interrompida.</summary>
        void RegistrarDados()
        {
            if (_sexta == null || _dadosRegistrados) return;
            _dadosRegistrados = true;
            foreach (var o in _objetos) RegistrarVoo(o, Alvo.Nenhum);
            Debug.Log($"DADOS sexta={_sextasJogadas} fim={(_sexta.Fim == Fim.EmAndamento ? "interrompida" : _sexta.Fim.ToString())} tempo={_sexta.Tempo:0} primeiroArremesso={_primeiroArremesso:0} " +
                $"arremessos={_sexta.Arremessos} acertos={_sexta.Acertos} quedas={_sexta.Quedas} usosCertos={_usosCertos} usosSemEfeito={_usosSemEfeito} " +
                $"travamento={_sexta.Travamento:0} conquistas={_conquistas.Ganhas}/{_conquistas.Todas.Count}");
        }

        void OnApplicationQuit() => RegistrarDados();

        void MostrarPasso()
        {
            var passos = Passos(_sexta.Fim);
            var (rotulo, titulo, texto) = passos[_passoDoFim];
            bool ultimo = _passoDoFim == passos.Length - 1;
            _telaDeFim.Clear();
            var caixa = new VisualElement();
            caixa.AddToClassList("fim");
            caixa.Add(Texto(rotulo, "fim-passo"));
            caixa.Add(Texto(titulo, "fim-titulo"));
            caixa.Add(Texto(texto, "fim-texto"));
            var vago = new VisualElement();
            vago.AddToClassList("vago");
            caixa.Add(vago);
            if (ultimo) MostrarDados(caixa);
            var botao = new Button(Continuar) { name = "continuar", text = ultimo ? "Voltar às 9h" : "Continuar" };
            botao.AddToClassList("fim-botao");
            caixa.Add(botao);
            _telaDeFim.Add(caixa);
        }

        void Continuar()
        {
            if (++_passoDoFim < Passos(_sexta.Fim).Length) MostrarPasso();
            else Recomecar();
        }

        void MostrarDados(VisualElement caixa)
        {
            var dados = Grade(caixa, "Dados do teste");
            void Dado(string texto) => dados.Add(Texto(texto, "fim-dado"));
            Dado("Primeiro arremesso: " + (_primeiroArremesso < 0f ? "nenhum" : $"{_primeiroArremesso:0} s"));
            Dado($"Arremessos: {_sexta.Arremessos}, com {_sexta.Acertos} acertos");
            Dado($"Usos certos: {_usosCertos}");
            Dado($"Usos sem efeito: {_usosSemEfeito}");
            Dado($"Sextas jogadas: {_sextasJogadas}");
            Dado($"Finais vistos: {_conquistas.FinaisVistos.Count} de 4");

            var lista = Grade(caixa, $"Conquistas: ganhas {_conquistas.Ganhas} de {_conquistas.Todas.Count}");
            foreach (var c in _conquistas.Todas)
            {
                bool tem = _conquistas.Tem(c.Id);
                var item = Texto(c.Secreta && !tem ? "???" : c.Nome, "conquista-item");
                item.EnableInClassList("rara", c.Raridade >= Raridade.Rara);
                item.EnableInClassList("falta", !tem);
                lista.Add(item);
            }
        }

        static VisualElement Grade(VisualElement caixa, string secao)
        {
            var grade = new VisualElement();
            grade.AddToClassList("fim-grade");
            grade.Add(Texto(secao, "fim-secao"));
            caixa.Add(grade);
            return grade;
        }

        const string NoEmail = "18h. O QUE FOI NO E-MAIL";
        const string Revelacao = "A REVELAÇÃO";
        const string Cara = "A CARA DO CHEFE";

        static (string rotulo, string titulo, string texto)[] Passos(Fim fim) => fim switch
        {
            Fim.Churrasco => new[]
            {
                (NoEmail, "NAO_ABRIR_churrasco_hexa_FINAL_2.zip", "Seu Geraldão liga na hora, com a voz fina: “Ocê abriu?”"),
                (Revelacao, "As fotos do churrasco do hexa",
                    "A primeira foto é um borrão. A segunda é um dedão. A terceira mostra a laje inteira chorando na hora do pênalti. " +
                    "Ao fundo, agachado atrás do freezer, Seu Geraldão come bacalhau da Noruega.\n\n" +
                    "Croissant no dia da França. Chocolate no dia da Bélgica. Desde 2002, a seleção da comida que ele come elimina o Brasil."),
                (Cara, "Para de mastigar. Tarde demais.",
                    "O Brasil chega à final. Seu Geraldão pega uma azeitona, olha o vidro e lê em voz alta: “Produto de Portugal.” O adversário era Portugal."),
            },
            Fim.Impressora => new[]
            {
                (NoEmail, "O obituário da impressora, com foto dela jovem",
                    "A impressora solta uma última folha, faz um bipe comprido e se apaga. Tõezim tira o boné."),
                (Revelacao, "Quem matou a impressora?",
                    "A última página é um convite de casamento. Em vez de comprar o toner, Zé Eficiência celebrou a união da impressora com o micro-ondas da copa. " +
                    "O casal teve uma filha. A polícia mostra a foto da menina. É a calculadora.\n\n" +
                    "No enterro, aos 40 segundos do minuto de silêncio, a impressora atola. Ela estava viva. Só faltava desligar e ligar de novo."),
                (Cara, "Choro de soluçar. Ele era padrinho.", "Nessa hora, chega o caminhão do Zé Eficiência: 1 bilhão de toners. Todos magenta."),
            },
            Fim.EmBranco => new[]
            {
                (NoEmail, "Nada. O fogo levou tudo.", "Às 18h, sai uma página em branco. Ninguém manda um e-mail em branco às 18h em ponto. Só pode ser código."),
                (Revelacao, "O e-mail em branco",
                    "O Minino, passando com o café, vira a folha. No verso, há um número: 67. " +
                    "Para economizar papel, a ala imprime no verso das senhas da padaria.\n\n" +
                    "Então a mensagem é clara: o pão está pronto. Oito bilhões de pessoas correm para Santo Antônio do Logo Ali. O painel apita: 68. Estava todo mundo filmando."),
                (Cara, "Emocionado. “Enfim alguém objetivo.”", "Da Lua, chega uma voz pelo rádio: “Que senha que tá?”"),
            },
            Fim.Perfeito => new[]
            {
                (NoEmail, "O texto original, inteiro", "Sem uma vírgula fora do lugar. Em 2026, ninguém acredita em texto bem escrito."),
                (Revelacao, "O e-mail perfeito",
                    "Seu Geraldão manda puxar a câmera e mostrar o autor. As imagens trazem a sua mesa, a sua caneca de “Melhor Gerente” e a sua cadeira, vazia há seis anos.\n\n" +
                    "Na tela do computador, sozinha, uma setinha se mexe. Ela para. Vira devagar para a câmera. Você sempre foi só o cursor."),
                (Cara, "Ele fecha o notebook com muita educação.", "Em todas as casas do Brasil, as setinhas param ao mesmo tempo e também se viram."),
            },
            Fim.Travou => new[] { ("TRAVOU", "O computador pediu demissão.", "A barra de travamento chegou a 100% antes das 18h.") },
            _ => new[] { ("18h. REPRISE", "Seu Geraldão boceja e responde: “ok”.", "Nada de novo no e-mail. O relógio volta para as 9h.") },
        };
    }
}
