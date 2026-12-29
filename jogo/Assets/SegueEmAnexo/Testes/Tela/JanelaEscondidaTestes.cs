using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo.Testes
{
    /// <summary>Os efeitos dos botões mexem no tamanho das janelas e devolvem 1 no fim: nada disso pode mostrar uma que está guardada.</summary>
    public class JanelaEscondidaTestes
    {
        private IArmarioDeOpcoes _armario;

        [SetUp]
        public void Comecar()
        {
            _armario = Opcoes.Armario;
            Opcoes.Armario = new ArmarioNaMemoria();
        }

        [TearDown]
        public void Acabar() => Opcoes.Armario = _armario;

        [Test]
        public void EfeitoDeBotao_NaoMostraJanelaGuardada_EAoVoltarElaENormal([Values] Movimento como, [Values] bool guardaNoMeio)
        {
            var janela = Mundo.Jogar().Sexta.Mesa.Janela("chat");
            var desenho = new JanelaNaMesa(new PecasDaMesa(), new VisualElement(), janela.Modelo, "chat", "Chat", 0);
            desenho.Raiz.AddToClassList(BotoesNaMesa.ClasseDaJanela);
            var efeitos = new EfeitosDosBotoes();
            desenho.Ligar(janela);
            void Quadro()
            {
                desenho.Desenhar(0, false, 0.05f);
                efeitos.Desenhar(0.05f);
            }

            if (!guardaNoMeio) janela.Minimizada = true;
            Quadro();
            efeitos.Comecar(desenho.Raiz, como, new Rect(janela.X, janela.Y, janela.Largura, janela.Altura));
            Quadro();
            janela.Minimizada = true;
            for (var i = 0; i < 60; i++) Quadro(); // 3 s: todo efeito já devolveu o que mexeu
            Assert.IsFalse(efeitos.Algum);
            Assert.AreEqual(Visibility.Hidden, desenho.Raiz.style.visibility.value);

            janela.Minimizada = false;
            Quadro();
            Assert.AreNotEqual(Visibility.Hidden, desenho.Raiz.style.visibility.value);
            Assert.AreEqual(Vector3.one, (Vector3)desenho.Raiz.style.scale.value.value);
            Assert.AreEqual(0f, desenho.Raiz.style.rotate.value.angle.value);
        }
    }
}
