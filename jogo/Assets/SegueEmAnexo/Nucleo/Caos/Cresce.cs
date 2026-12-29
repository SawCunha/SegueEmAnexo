using System;

namespace SegueEmAnexo
{
    /// <summary>
    /// Uma janela cresce até tomar o espaço dela. Com "tampa", cheia ela não deixa escrever; com "empurra", leva junto as janelas em que encosta.
    /// </summary>
    internal sealed class CaosQueCresce : Caos
    {
        public const string Tampa = "tampa", Empurra = "empurra";

        private readonly JanelaDaMesa _janela;
        private readonly Area _espaco;
        private float _quanto;

        public CaosQueCresce(DadosDoCaos dados, DadosDoFinal final, Bancada bancada) : base(dados, final, bancada)
        {
            _janela = bancada.Mesa.Janela(dados.Janela);
            _espaco = new Area(dados.Espaco[0], dados.Espaco[1], dados.Espaco[2], dados.Espaco[3]);
        }

        public override float Andamento => _quanto;
        // Guardada, ela não tampa nem empurra nada: não está na tela.
        internal override bool ImpedeDeEscrever => Dados.Efeito == Tampa && _quanto >= 1 && _janela.NaTela;

        private protected override bool AoAbrir()
        {
            _quanto = 0;
            B.Mesa.Abrir(_janela);
            _janela.VoltaSozinha = Dados.VoltaGuardada;
            if (Dados.Efeito == Empurra) B.Mesa.Empurroes++;
            return true;
        }

        private protected override void AoPassar(float dt)
        {
            var antes = _janela.Area;
            _quanto = Math.Min(1, _quanto + dt / Dados.Segundos);
            _janela.Crescer(_espaco, _quanto);
            if (Dados.Efeito == Empurra && _janela.NaTela) Empurrar(antes, _janela.Area);
        }

        // Cada uma vai para o lado por onde encostou, no mesmo tanto que a borda andou. À esquerda, param na faixa dos ícones.
        private void Empurrar(in Area antes, in Area agora)
        {
            float fimX = agora.X + agora.Largura, fimY = agora.Y + agora.Altura;
            var direita = Math.Max(0, fimX - antes.X - antes.Largura);
            var baixo = Math.Max(0, fimY - antes.Y - antes.Altura);
            var esquerda = Math.Max(0, antes.X - agora.X);
            var cima = Math.Max(0, antes.Y - agora.Y);
            foreach (var janela in B.Mesa.TodasAsJanelas)
            {
                if (!janela.NaTela || janela == _janela || janela.Modelo.Fixa || janela.Modelo.Copias > 1 || janela == B.Mesa.JanelaNaMao) continue;
                var area = janela.Area;
                if (!area.Toca(agora)) continue;
                var naLargura = Math.Min(area.X + area.Largura, fimX) - Math.Max(area.X, agora.X);
                var naAltura = Math.Min(area.Y + area.Altura, fimY) - Math.Max(area.Y, agora.Y);
                // Para cima, o título não passa para trás do menu; é por ele que se arrasta.
                if (naLargura >= naAltura) janela.EmpurraoY += area.CentroY < agora.CentroY ? -Math.Min(cima, Math.Max(0, area.Y - B.Numeros.Mesa.JanelaDeY)) : baixo;
                else if (area.CentroX >= agora.CentroX) janela.EmpurraoX += direita;
                else janela.EmpurraoX -= Math.Min(esquerda, Math.Max(0, area.X - B.Numeros.Mesa.JanelaDeX));
            }
        }

        private protected override void AoFechar()
        {
            _quanto = 0;
            _janela.VoltaSozinha = 0;
            _janela.Crescer(_espaco, 0);
            if (Dados.Efeito == Empurra) B.Mesa.Empurroes--;
            if (!_janela.Modelo.Aberta) B.Mesa.Fechar(_janela);
        }
    }
}
