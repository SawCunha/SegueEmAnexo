using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    // As interrupções leves no build: uma sexta para cada uma, quatro fotos do começo ao fim, o clique das que se clicam, texto grande e conforto.
    public sealed partial class Roteiro
    {
        private static readonly float[] Quando = { 0.1f, 0.36f, 0.62f, 0.9f };

        private IEnumerator AsInterrupcoes()
        {
            foreach (var parte in Tela.Preparo()) parte();
            var n = Tela.Dados.Numeros;
            var todas = new List<DadosDaInterrupcao>(n.Diretor.Interrupcoes);
            n.Sexta.Agenda.Primeiro = n.Sexta.Agenda.PrimeiroDaEstreia = new[] { 590f, 590f }; // sem caos do dia
            n.Sexta.FimDaDica = 0.5f;
            n.Diretor.MexeACada = 1;
            n.Sexta.CameraNaEstreia = 0f; // as da ala se veem pela câmera, fechada na primeira sexta
            Tela.Semente = () => 3;
            foreach (var qual in todas)
            {
                yield return Interromper(n, qual, "");
                if (qual.Clique) yield return Interromper(n, qual, "clique");
            }
            Opcoes.TamanhoDoTexto = 150;
            foreach (var qual in todas)
                if (qual.Id == "ze-palpite" || qual.Id == "telefone-toca" || qual.Id == "terminal-fala" || qual.Id == "janela-espirra")
                {
                    yield return Interromper(n, qual, "texto150");
                    if (qual.Id == "telefone-toca") yield return Interromper(n, qual, "texto150-clique");
                }
            Opcoes.TamanhoDoTexto = 100;
            Opcoes.MenosMovimento = Opcoes.MenosClarao = true;
            foreach (var qual in todas) yield return Interromper(n, qual, "calmo");
            Opcoes.MenosMovimento = Opcoes.MenosClarao = false;
        }

        private IEnumerator Interromper(Numeros n, DadosDaInterrupcao qual, string como)
        {
            n.Diretor.Quietude = new[] { 2f, 2f };
            n.Diretor.Interrupcoes.Clear();
            n.Diretor.Interrupcoes.Add(qual);
            _jogo.Jogar(true);
            yield return Ate(() => _jogo.Pilha.Topo == Tela && Sexta.Interrupcao == null, 10f, $"{qual.Id} {como}: a sexta abre");
            // A que acontece numa janela só vem com ela à vista, e o terminal começa guardado.
            if (qual.ComJanela != null) yield return NaBarra(qual.ComJanela);
            yield return Ate(() => Sexta.Interrupcao != null, 10f, $"{qual.Id} {como}: ela vem");
            var nome = como == "" ? qual.Id : qual.Id + "-" + como;
            if (como.EndsWith("clique"))
            {
                while (Sexta.Interrupcao != null && Sexta.Interrupcao.Andamento < 0.45f) yield return null;
                _entrada.Por(Tela.Mesa, Tela.Mesa.LocalToWorld(Tela.Interrupcoes.Alvo.center), false);
                yield return null;
                yield return Foto(nome);
                _entrada.Por(Tela.Mesa, Tela.Mesa.LocalToWorld(Tela.Interrupcoes.Alvo.center), true);
                yield return Ate(() => Sexta.Interrupcao == null, 2f, $"{nome}: o clique a manda embora");
                for (var i = 0; i < 3; i++)
                {
                    for (var ate = Time.time + (i == 0 ? 0.12f : qual.Id == "telefone-toca" ? 0.42f : 0.26f); Time.time < ate;) yield return null;
                    yield return Foto(nome);
                }
                _entrada.Por(Tela.Mesa, new Vector2(960f, 420f), false);
                yield return Ate(() => Tela.Interrupcoes.NaTela == null, 4f, $"{nome}: o gesto acaba");
            }
            else
            {
                foreach (var p in Quando)
                {
                    while (Sexta.Interrupcao != null && Sexta.Interrupcao.Andamento < p) yield return null;
                    yield return Foto(nome);
                }
                yield return Ate(() => Sexta.Interrupcao == null, 10f, $"{nome}: ela acaba");
                yield return null;
                Conferir($"{nome}: nada fica na tela", Tela.Interrupcoes.NaTela == null);
            }
            yield return _entrada.Teclar(Key.Escape);
            yield return _entrada.Clicar(Achar(_jogo.Pausa, "menu"));
            yield return _entrada.Clicar(Achar(_jogo.Pergunta, "outro"));
        }

        // Sem a espera de Capturar: aqui o momento é que importa. O jogo anda no máximo um passo curto por quadro.
        private IEnumerator Foto(string nome)
        {
            if (_semCapturas) yield break;
            yield return new WaitForEndOfFrame();
            var imagem = _textura != null ? LerTextura() : ScreenCapture.CaptureScreenshotAsTexture();
            System.IO.File.WriteAllBytes(System.IO.Path.Combine(_pasta, $"{++_capturas:000}-{nome}.png"), imagem.EncodeToPNG());
            Destroy(imagem);
            yield return null;
        }
    }
}
