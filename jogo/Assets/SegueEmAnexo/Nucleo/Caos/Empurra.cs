using System;

namespace SegueEmAnexo
{
    /// <summary>Coisas saem de uma janela e empurram todas as outras para a direita, até fora da tela: à esquerda fica a faixa dos ícones. Resolvido, elas voltam.</summary>
    internal sealed class CaosQueEmpurra : Caos
    {
        private readonly JanelaDaMesa _origem, _email;

        public CaosQueEmpurra(DadosDoCaos dados, DadosDoFinal final, Bancada bancada) : base(dados, final, bancada)
        {
            _origem = bancada.Mesa.Janela(dados.Janela);
            _email = bancada.Mesa.Janela(Alvo.Email);
        }

        /// <summary>1: o e-mail já saiu da tela.</summary>
        public override float Andamento => Aberto ? Math.Max(0, Math.Min(1, _email.EmpurraoX / (B.Numeros.Mesa.Largura - _email.NoLugar.X))) : 0;

        private protected override bool AoAbrir()
        {
            B.Mesa.Empurroes++;
            return true;
        }

        // A origem fica: é nela que se resolve. A que está na mão, a pessoa segura.
        private protected override void AoPassar(float dt)
        {
            foreach (var janela in B.Mesa.TodasAsJanelas)
            {
                if (!janela.Aberta || janela == _origem || janela.Modelo.Fixa || janela.Modelo.Copias > 1 || janela == B.Mesa.JanelaNaMao) continue;
                if (janela.Area.X < B.Numeros.Mesa.Largura) janela.EmpurraoX += Dados.PorSegundo * dt;
            }
        }

        private protected override void AoFechar() => B.Mesa.Empurroes--;
    }
}
