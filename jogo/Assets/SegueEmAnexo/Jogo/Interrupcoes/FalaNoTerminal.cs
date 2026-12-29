using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>
    /// O terminal limpa a tela, digita um comando sozinho e responde. No fim, volta ao que estava escrito. O comando já está inteiro no lugar: uma
    /// tampa da cor do fundo é que anda, de letra em letra, para não criar texto por quadro.
    /// </summary>
    internal sealed class FalaNoTerminal : Desenho
    {
        private const float Limpa = 0.15f, Digita = 0.5f, Digitando = 1.1f, Responde = 2.1f, EntreLinhas = 0.3f;

        private readonly VisualElement _raiz, _tampa, _cursor;
        private readonly Label _comando, _resposta;
        private readonly Baralho _falas;
        private int _letras;
        private float _larguraDaLetra;

        public FalaNoTerminal(DesenhoDaInterrupcao dados, Palco palco)
        {
            _falas = new Baralho(dados.Falas, palco.Sorteio);
            _raiz = Montagem.Novo("terminal-falando", palco.Raiz.Q("terminal").Q(className: "corpo-da-janela"));
            _raiz.name = "terminal-falando";
            var linha = Montagem.Novo("terminal-comando", _raiz);
            _comando = Montagem.Escrito("terminal-linha", linha);
            _tampa = Montagem.Novo("terminal-tampa", linha, true);
            _cursor = Montagem.Novo("terminal-cursor", _tampa);
            _resposta = Montagem.Escrito("terminal-linha terminal-resposta", _raiz);
        }

        public override void Comecar(Sexta sexta, Interrupcao qual)
        {
            var fala = _falas.Tirar();
            var quebra = fala.IndexOf('\n');
            _comando.text = "$ " + fala.Substring(0, quebra);
            _resposta.text = fala.Substring(quebra + 1);
            _letras = quebra;
            _larguraDaLetra = _comando.MeasureTextSize("0000000000", 0f, VisualElement.MeasureMode.Undefined, 0f, VisualElement.MeasureMode.Undefined).x / 10f;
            _resposta.Aparecer(false);
            _raiz.Aparecer(true);
        }

        public override void Desenhar(float t, float dt)
        {
            var escritas = Opcoes.MenosMovimento ? _letras : Mathf.Clamp((int)((t - Digita) / Digitando * _letras), 0, _letras);
            _tampa.Mover((2 + escritas) * _larguraDaLetra, 0f);
            // O cursor respira enquanto pensa; não pisca.
            var pensa = escritas == _letras && t < Responde && !Opcoes.MenosMovimento;
            _cursor.Escalar(1f, pensa ? 0.75f + 0.25f * Mathf.Cos((t - Digita) * 9f) : 1f);
            var linhas = Animacao.Salto(Animacao.Parte(t, Responde, EntreLinhas));
            _resposta.Escalar(t < Responde ? 0f : 1f, t < Responde ? 0f : Animacao.SaidaSuave(linhas));
            // Limpar a tela é a tampa inteira descendo; no fim, ela sobe.
            var limpa = Animacao.Salto(Animacao.Parte(t, 0f, Limpa)) - (t > Dura - Limpa ? Animacao.Parte(t, Dura - Limpa, Limpa) : 0f);
            _raiz.Escalar(1f, limpa);
        }

        public override void Sumir() => _raiz.Aparecer(false);
    }
}
