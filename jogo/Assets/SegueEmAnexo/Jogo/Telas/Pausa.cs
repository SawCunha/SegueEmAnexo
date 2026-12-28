using System;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>O que a pausa para: a sexta ou o vídeo das 18h.</summary>
    public interface IPausavel
    {
        void Pausar();
        void Continuar();
        /// <summary>A pessoa saiu pela pausa: não volta a andar.</summary>
        void Largar();
        /// <summary>Falso no vídeo: o final já está guardado, e não há sexta para recomeçar.</summary>
        bool PodeRecomecar { get; }
    }

    /// <summary>Para tudo, menos os botões. Não há save no meio da sexta: sair dela pergunta antes.</summary>
    public sealed class Pausa : Tela
    {
        private readonly Button _continuar, _outra;
        private IPausavel _parado;

        public Pausa(JogoEmCena jogo, VisualElement raiz) : base(jogo, raiz)
        {
            _continuar = raiz.Q<Button>("continuar");
            _outra = raiz.Q<Button>("outra");
            _continuar.clicked += AoCancelar;
            _outra.clicked += () => Perguntar("pausa.outra", jogo.OutraSexta);
            raiz.Q<Button>("opcoes").clicked += () => jogo.Pilha.Abrir(jogo.JanelaDeOpcoes);
            raiz.Q<Button>("menu").clicked += () =>
            {
                if (_parado.PodeRecomecar) Perguntar("pausa.menu", IrAoMenu);
                else Sair(IrAoMenu); // o final já está no save: não há o que perder
            };
        }

        public override VisualElement Primeiro => _continuar;
        public bool Aberta => _parado != null;

        /// <summary>Esc, o botão da barra de tarefas ou a falta de foco. Chamar de novo não faz nada.</summary>
        public void Abrir(IPausavel oQue)
        {
            if (Aberta) return;
            _parado = oQue;
            oQue.Pausar();
            _outra.style.display = oQue.PodeRecomecar ? DisplayStyle.Flex : DisplayStyle.None;
            Jogo.Pilha.Abrir(this);
            Jogo.AcertarPausaDoSom();
        }

        public override void AoFechar()
        {
            var parado = _parado;
            _parado = null;
            Jogo.AcertarPausaDoSom();
            parado?.Continuar();
        }

        private void Perguntar(string oQue, Action acao) =>
            Jogo.Pergunta.Fazer(Textos.De(oQue), Textos.De("pausa.perde"), Textos.De("pausa.jogando"), () => Jogo.Pilha.Fechar(this), Textos.De(oQue), () => Sair(acao), apaga: true);

        private void Sair(Action acao)
        {
            _parado.Largar();
            _parado = null;
            Jogo.Pilha.Fechar(this);
            acao();
        }

        private void IrAoMenu() => Jogo.Pilha.VoltarPara(Jogo.Menu);
    }
}
