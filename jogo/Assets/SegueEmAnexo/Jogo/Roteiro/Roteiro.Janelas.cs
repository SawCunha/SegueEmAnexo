using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    // Com "-janelas": mexe nas janelas como num computador, a 100% e a 150% de texto, confere e fotografa cada situação.
    public sealed partial class Roteiro
    {
        private bool _janelas;

        private IEnumerator AsJanelas()
        {
            Tela.Semente = () => 1;
            foreach (var tamanho in new[] { 100, 150 }) yield return Janelas(tamanho);
            foreach (var tamanho in new[] { 100, 150 }) yield return OndeSoltar(tamanho);
            // Por último: enche a barra mexendo na agenda, que as sextas seguintes também usariam.
            foreach (var tamanho in new[] { 100, 150 }) yield return BarraCheia(tamanho);
        }

        private IEnumerator BarraCheia(int tamanho)
        {
            var p = $"barra{tamanho}-";
            ServicoDeSaves.Apagar(3);
            ServicoDeSaves.Abrir(3);
            Opcoes.TamanhoDoTexto = tamanho;
            Opcoes.MenosMovimento = true;
            foreach (var parte in Tela.Preparo()) parte();
            var agenda = Tela.Dados.Numeros.Sexta.Agenda;
            agenda.Primeiro = agenda.PrimeiroDaEstreia = agenda.DeManha = agenda.DeTarde = new[] { 0.3f, 0.3f };
            agenda.Aperto = 100;
            agenda.Folga = agenda.Respiro = agenda.SemReagir = 0f;
            yield return _entrada.Clicar(Achar(_jogo.Menu, "jogar"));
            yield return Ate(() => _jogo.Pilha.Topo == Tela, 10f, "a sexta abre");
            yield return Ate(() => NaBarraHa() == 10, 30f, "a barra enche");
            yield return Capturar(p + "1-cheia");
            NomesInteiros(p + "cheia");
            yield return Clicar(Meio(Sexta.Mesa.MostrarAreaDeTrabalho));
            yield return Passar(0.3f);
            yield return Capturar(p + "2-em-perigo");
            NomesInteiros(p + "em perigo");
            yield return Passar(5.2f);
            Conferir("o boleto volta sozinho", Sexta.Mesa.Janela("boleto").NaTela);
            yield return Capturar(p + "3-boleto-voltou");
            yield return SairDaPartida();
            Opcoes.TamanhoDoTexto = 100;
            Opcoes.MenosMovimento = false;
        }

        private int NaBarraHa()
        {
            var quantos = 0;
            foreach (var botao in Sexta.Mesa.Barra)
                if (botao.Aparece) quantos++;
            return quantos;
        }

        private void NomesInteiros(string onde)
        {
            foreach (var botao in Sexta.Mesa.Barra)
            {
                if (!botao.Aparece) continue;
                var nome = Achar(Tela, "barra-" + botao.Id).Q<Label>(className: "botao-da-barra-nome");
                var cabe = nome.MeasureTextSize(nome.text, 0f, VisualElement.MeasureMode.Undefined, 0f, VisualElement.MeasureMode.Undefined).x;
                Conferir($"{onde}: \"{nome.text}\" inteiro ({cabe:0} em {nome.layout.width:0})", cabe <= nome.layout.width + 0.5f);
            }
        }

        // Um efeito de menu devolve o tamanho ao acabar: a janela guardada tem de continuar sem aparecer.
        private IEnumerator EfeitoNoGuardado(string id)
        {
            var botoes = Tela.Botoes;
            Opcoes.MenosMovimento = false;
            // A sexta espera: uma janela pegando fogo volta sozinha, e aqui só os efeitos podem mexer nela.
            var passadas = Tela.Passadas;
            Tela.Passadas = 0;
            var quantos = 0;
            foreach (var botao in botoes.Dados.Botoes)
                foreach (var resposta in DadosDosBotoes.Todas(botao))
                {
                    if (resposta.Efeito?.Em != "#" + id) continue;
                    quantos++;
                    botoes.Mostrar(botao.Id, resposta);
                    yield return Esperar(0.15f);
                }
            yield return Esperar(3.2f);
            botoes.Limpar();
            Opcoes.MenosMovimento = true;
            Tela.Passadas = passadas;
            Conferir($"{id} guardado segue sem aparecer depois de {quantos} efeitos", quantos > 0 && Achar(Tela, id).resolvedStyle.visibility == Visibility.Hidden);
        }

        private bool Inteira(string id)
        {
            var janela = Achar(Tela, id);
            return janela.resolvedStyle.visibility == Visibility.Visible && Mathf.Abs(janela.resolvedStyle.scale.value.x - 1f) < 0.001f;
        }

        private IEnumerator Janelas(int tamanho)
        {
            var p = $"janelas{tamanho}-";
            ServicoDeSaves.Apagar(3);
            ServicoDeSaves.Abrir(3); // um save novo: a primeira sexta dele
            Opcoes.TamanhoDoTexto = tamanho;
            Opcoes.MenosMovimento = true; // sem a valsa, os gestos acertam onde miram
            yield return _entrada.Clicar(Achar(_jogo.Menu, "jogar"));
            yield return Ate(() => _jogo.Pilha.Topo == Tela, 10f, "a sexta abre");
            var mesa = Sexta.Mesa;
            Conferir("a primeira sexta abre só com o e-mail e o chat", !mesa.Janela("camera").Aberta && !mesa.Janela("terminal").NaTela);
            yield return FotoParada(p + "1-abertura");
            yield return Escrever();

            yield return NaBarra("camera");
            yield return NaBarra("terminal");
            yield return ArrastarJanela("chat", new Vector2(-520f, 260f));
            yield return ArrastarJanela("camera", new Vector2(-330f, -260f));
            yield return ArrastarJanela("terminal", new Vector2(520f, -180f));
            yield return FotoParada(p + "2-sobrepostas");

            yield return NaBarra("chat");
            yield return NoControle("chat", ControleDaJanela.Maximizar);
            Conferir("o botão maximiza", mesa.Janela("chat").Maximizada);
            yield return FotoParada(p + "3-maximizada");
            yield return NoControle("chat", ControleDaJanela.Maximizar);
            Conferir("e de novo volta", !mesa.Janela("chat").Maximizada);

            yield return Clicar(Meio(mesa.MostrarAreaDeTrabalho));
            Conferir("o canto mostra a área de trabalho", mesa.DaFrente == null);
            yield return FotoParada(p + "4-tudo-minimizado");
            yield return Clicar(Meio(mesa.MostrarAreaDeTrabalho));
            Conferir("e devolve", mesa.Janela("email").NaTela && mesa.Janela("chat").NaTela);

            // Todas no menor tamanho, puxadas pelo canto.
            foreach (var id in new[] { "email", "chat", "camera", "terminal" })
            {
                yield return NaBarraSeCoberta(id);
                var a = mesa.Janela(id).Area;
                yield return Arrastar(new Vector2(a.X + a.Largura - 5f, a.Y + a.Altura - 5f), new Vector2(a.X, a.Y));
                var janela = mesa.Janela(id);
                Conferir($"{id} para no mínimo ({janela.Largura:0}x{janela.Altura:0})", janela.Largura >= janela.Modelo.Minimo[0] - 1f && janela.Altura >= janela.Modelo.Minimo[1] - 1f);
            }
            yield return FotoParada(p + "5-minimos");

            yield return Arremessar("sache", "teclado"); // santinhos no e-mail
            yield return Passar(4);
            yield return NaBarraSeCoberta("email");
            yield return NoControle("email", ControleDaJanela.Minimizar);
            Conferir("caos em janela guardada: o botão fica vermelho", Achar(Tela, "barra-email").ClassListContains("botao-da-barra--perigo"));
            yield return FotoParada(p + "6-caos-escondido");
            NomesInteiros(p + "caos escondido");
            yield return EfeitoNoGuardado("email");

            yield return NaBarra("email");
            yield return Passar(0.3f);
            Conferir("e de volta ele é o de sempre", Inteira("email"));
            yield return Arremessar("calculadora", "impressora");
            foreach (var final in new[] { 6, 1, 4 })
            {
                var receita = Peca(final).Final.Combinacao[0];
                yield return Arremessar(receita.Icone, receita.Alvo);
                yield return Passar(1);
            }
            yield return Passar(6);
            yield return FotoParada(p + "7-cheia");
            foreach (var id in new[] { "chat", "camera" })
            {
                yield return NaBarraSeCoberta(id);
                yield return NoControle(id, ControleDaJanela.Fechar);
                yield return EfeitoNoGuardado(id);
                yield return FotoParada(p + "8-fechada-" + id);
                yield return NaBarra(id);
                yield return Passar(0.5f);
                Conferir($"{id} reaberto é o de sempre", Inteira(id));
            }
            yield return SairDaPartida();
            Opcoes.TamanhoDoTexto = 100;
            Opcoes.MenosMovimento = false;
        }

        // O chat com a resposta em três tamanhos, e o ícone na mão com a placa à vista, o alvo coberto e o alvo guardado.
        private IEnumerator OndeSoltar(int tamanho)
        {
            var p = $"soltar{tamanho}-";
            ServicoDeSaves.Apagar(3);
            ServicoDeSaves.Abrir(3);
            Opcoes.TamanhoDoTexto = tamanho;
            Opcoes.MenosMovimento = true;
            yield return _entrada.Clicar(Achar(_jogo.Menu, "jogar"));
            yield return Ate(() => _jogo.Pilha.Topo == Tela, 10f, "a sexta abre");
            var mesa = Sexta.Mesa;

            yield return Tamanho("chat", mesa.Janela("chat").Modelo.Minimo[0], mesa.Janela("chat").Modelo.Minimo[1]);
            for (var i = 0; i < 60 && !Tela.Volta.Chat.PodeResponder; i++) yield return Passar(2);
            yield return Quadro();
            yield return _entrada.Clicar(Achar(Tela, "chat-responder"));
            yield return Passar(2);
            yield return FotoParada(p + "1-chat-minimo");
            yield return NoControle("chat", ControleDaJanela.Maximizar);
            yield return FotoParada(p + "2-chat-maximizado");
            yield return NoControle("chat", ControleDaJanela.Maximizar);
            yield return Tamanho("chat", 640f, 620f);
            yield return FotoParada(p + "3-chat-redimensionado");
            yield return Tamanho("chat", 640f, 440f);

            yield return Escrever();
            var receita = Peca(3).Final.Combinacao[0];
            yield return Arremessar(receita.Icone, receita.Alvo);
            yield return Passar(4);
            var santinhos = CaosAberto("santinhos");
            var placa = Meio(Sexta.PlacaDe(santinhos));
            var papel = new Vector2(1500f, 840f);

            yield return Pegar(Casa("cooler"));
            yield return Levar(papel, 0.3f);
            yield return Passar(0.5);
            Conferir("placa à vista: a mira diz e-mail, sem moldura na barra", Levaria("email") && !NaBarraMarcado("email"));
            yield return FotoParada(p + "4-placa-a-vista");
            yield return SoltarEmCasa("cooler");

            // O e-mail no menor tamanho e o chat por cima dele.
            yield return Tamanho("email", mesa.Janela("email").Modelo.Minimo[0], mesa.Janela("email").Modelo.Minimo[1]);
            var (email, chat) = (mesa.Janela("email").Area, mesa.Janela("chat").Area);
            placa = Meio(Sexta.PlacaDe(santinhos));
            yield return ArrastarJanela("chat", new Vector2(email.X - chat.X, email.Y - chat.Y));
            yield return Tamanho("chat", email.Largura, email.Altura); // com texto grande, o mínimo do e-mail passa o tamanho do chat
            yield return Pegar(Casa("cooler"));
            yield return Levar(papel, 0.3f);
            yield return Passar(0.5);
            Conferir("alvo coberto: moldura no botão da barra", Levaria("email") && NaBarraMarcado("email"));
            yield return FotoParada(p + "5-alvo-coberto");
            yield return Levar(placa, 0.3f);
            yield return Passar(0.5);
            Por(placa, false);
            yield return Ate("cooler", EstadoDoIcone.EmCasa);
            Conferir("soltar onde a placa está coberta não resolve", santinhos.Aberto);

            yield return NaBarraSeCoberta("email");
            yield return NaBarra("email"); // o ativo: guarda
            Conferir("e-mail guardado: a placa sai junto", !mesa.Janela("email").NaTela && Sexta.PlacaDe(santinhos).Largura == 0f);
            yield return Pegar(Casa("cooler"));
            yield return Levar(papel, 0.3f);
            yield return Passar(0.5);
            Conferir("alvo guardado: moldura no botão da barra", Levaria("email") && NaBarraMarcado("email"));
            yield return FotoParada(p + "6-alvo-guardado");
            yield return Levar(Meio(BotaoDe("email").Area), 0.3f);
            yield return Passar(1);
            Conferir("parado no botão, a janela abre", mesa.Janela("email").NaTela);
            placa = Meio(Sexta.PlacaDe(santinhos));
            yield return Levar(placa, 0.3f);
            yield return Passar(0.5);
            yield return FotoParada(p + "7-na-placa");
            Por(placa, false);
            yield return Ate("cooler", EstadoDoIcone.EmCasa);
            Conferir("solto na placa, resolve", !santinhos.Aberto);

            // O selo do Bombeirim no fogo.
            yield return Arremessar("player", "gravador");
            receita = Peca(7).Final.Combinacao[0];
            yield return Arremessar(receita.Icone, receita.Alvo);
            yield return Passar(12);
            yield return NaBarra("chat"); // guarda ou traz: os selos não dependem dele
            yield return FotoParada(p + "8-selos-de-fogo");

            yield return SairDaPartida();
            Opcoes.TamanhoDoTexto = 100;
            Opcoes.MenosMovimento = false;
        }

        private BotaoDaBarra BotaoDe(string id)
        {
            foreach (var botao in Sexta.Mesa.Barra)
                if (botao.Id == id) return botao;
            return null;
        }

        private bool NaBarraMarcado(string id) => BotaoDe(id).Destino;

        private bool Levaria(string id)
        {
            foreach (var destino in Sexta.Mesa.LevarPara)
                if (destino == id) return true;
            return false;
        }

        private IEnumerator SoltarEmCasa(string icone)
        {
            // Casa() diz onde o ícone está, e ele está na mão: o que vale é o lugar dele na área de trabalho.
            var casa = new Vector2(Sexta.Mesa.Icone(icone).CasaX, Sexta.Mesa.Icone(icone).CasaY);
            yield return Levar(casa, 0.3f);
            for (var fim = Sexta.Hora + 0.5; Sexta.Hora < fim && Jogando;) yield return Quadro(); // parada, senão é arremesso
            Por(casa, false);
            yield return Ate(icone, EstadoDoIcone.EmCasa);
        }

        // Puxa o canto de baixo até a janela ter este tamanho.
        private IEnumerator Tamanho(string id, float largura, float altura)
        {
            yield return NaBarraSeCoberta(id);
            var a = Sexta.Mesa.Janela(id).Area;
            var canto = new Vector2(a.X + a.Largura - 5f, a.Y + a.Altura - 5f);
            yield return Arrastar(canto, canto + new Vector2(largura - a.Largura, altura - a.Altura));
        }

        private static Vector2 Meio(in Area area) => new Vector2(area.CentroX, area.CentroY);

        private IEnumerator NaBarra(string id)
        {
            foreach (var botao in Sexta.Mesa.Barra)
                if (botao.Id == id && botao.Aparece)
                {
                    yield return Clicar(Meio(botao.Area));
                    yield break;
                }
        }

        // Na frente, sem guardar a que já é a ativa. Antes de mirar numa janela: coberta, ela não recebe nada.
        private IEnumerator NaBarraSeCoberta(string id)
        {
            if (Sexta.Mesa.Ativa?.Id != id) yield return NaBarra(id);
        }

        private IEnumerator ArrastarJanela(string id, Vector2 quanto)
        {
            yield return NaBarraSeCoberta(id);
            var janela = Sexta.Mesa.Janela(id);
            var a = janela.Area;
            var y = a.Y + Mathf.Max(20f, janela.Modelo.Titulo / 2f);
            for (var x = a.X + 40f; x < a.X + a.Largura - 40f; x += 20f)
            {
                if (Sexta.Mesa.TituloEm(x, y) != janela || Sexta.Mesa.TituloEm(x + 20f, y) != janela) continue;
                yield return Arrastar(new Vector2(x, y), new Vector2(x, y) + quanto);
                yield break;
            }
            Conferir("há título para pegar em " + id, false);
        }

        private IEnumerator NoControle(string id, ControleDaJanela qual)
        {
            var janela = Sexta.Mesa.Janela(id);
            var a = janela.Area;
            for (var y = a.Y + 2f; y < a.Y + 60f; y += 2f)
                for (var x = a.X + 2f; x < a.X + a.Largura; x += 2f)
                    if (Mesa.ControleEm(janela, x, y) == qual && Mesa.ControleEm(janela, x + 8f, y + 8f) == qual)
                    {
                        yield return Clicar(new Vector2(x + 8f, y + 8f));
                        yield break;
                    }
            Conferir($"{id} tem o botão {qual}", false);
        }
    }
}
