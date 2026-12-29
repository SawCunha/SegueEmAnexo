using System;

namespace SegueEmAnexo
{
    // Onde fica a placa ou o selo "Solte aqui" que a mesa desenha fora das janelas, e o que soltar nele quer dizer. A tela se posiciona
    // pela mesma conta. Os selos que moram dentro de uma janela não passam por aqui: já caem no alvo.
    public sealed partial class Sexta
    {
        // Os das chuvas ficam dentro do e-mail, contados do canto dele: empilhados à direita; o dos crachás, à esquerda.
        private const float Borda = 14, AbaixoDoTitulo = 72, EntrePlacas = 8, AbaixoDoCampo = 62;

        /// <summary>Largura 0: este caos não tem placa fora das janelas, ou está fechado.</summary>
        public Area PlacaDe(Caos caos) => AlvoDaPlaca(caos, out var area).Existe ? area : default;

        private Alvo AlvoDaPlaca(Caos caos, out Area area)
        {
            area = default;
            if (caos?.Aberto != true || caos.Dados.Placa == null) return default;
            float largura = caos.Dados.Placa[0], altura = caos.Dados.Placa[1];
            var mesa = _numeros.Mesa;
            switch (caos)
            {
                case CaosDeChuva _:
                {
                    var email = Mesa.Janela(Alvo.Email);
                    var onde = email.Area;
                    // O dos crachás não anda para fora da tela, nem quando os navios levam o e-mail.
                    if (caos.Dados.Efeito == CaosDeChuva.EscondePeca) area = NaTela(onde.X + Borda, onde.Y + AbaixoDoCampo, largura, altura);
                    else area = new Area(onde.X + onde.Largura - Borda - largura, onde.Y + AbaixoDoTitulo + AcimaDe(caos), largura, altura);
                    return new Alvo(email, caos: caos);
                }
                case CaosQueEmpurra _:
                {
                    // À direita da origem, onde a câmera já foi empurrada: em cima dela nasce a peça.
                    var origem = Mesa.Janela(caos.Dados.Janela);
                    area = NaTela(origem.Area.X + origem.Area.Largura + 10, mesa.Chao - EntrePlacas - altura, largura, altura);
                    return new Alvo(origem, caos: caos);
                }
                case CaosDeMidia _:
                {
                    var janela = Mesa.Janela(caos.Dados.Janela);
                    area = NaTela(janela.Area.CentroX - largura / 2, janela.Area.Y - altura - 4, largura, altura);
                    return new Alvo(janela, caos: caos);
                }
                case CaosDeFogo _:
                {
                    var janela = EmChamas(caos.Dados.Foco);
                    if (janela == null) return default;
                    var onde = janela.Area;
                    // Na doca, em cima do objeto, deixando livre a faixa onde o anexo nasce; numa janela, dentro dela, ao pé.
                    var acima = onde.Y - mesa.PecaAltura - altura - 2 * EntrePlacas;
                    area = NaTela(onde.CentroX - largura / 2, janela.Modelo.Fixa ? acima : onde.Y + onde.Altura - altura - 6, largura, altura);
                    return new Alvo(janela, caos: caos);
                }
                case CaosDoChefe _:
                {
                    foreach (var peca in _pecas)
                    {
                        if (peca.Final != caos.Final) continue;
                        if (peca.Estado == EstadoDaPeca.Solta)
                        {
                            // Em cima e à direita dela, onde o cursor chega. Sem espaço em cima, embaixo.
                            var y = peca.Y - altura - EntrePlacas;
                            area = NaTela(peca.X + mesa.PecaLargura, y < mesa.JanelaDeY ? peca.Y + mesa.PecaAltura + EntrePlacas : y, largura, altura);
                            return new Alvo(null, peca, caos);
                        }
                        if (peca.Estado != EstadoDaPeca.NoEmail) break;
                        var email = Mesa.Janela(Alvo.Email);
                        area = NaTela(email.Area.CentroX - largura / 2, email.Area.Y + email.Area.Altura - altura - 90, largura, altura);
                        return new Alvo(email, peca, caos);
                    }
                    return default;
                }
                default: return default;
            }
        }

        // Fora da faixa dos ícones e da barra de tarefas.
        private Area NaTela(float x, float y, float largura, float altura)
        {
            var mesa = _numeros.Mesa;
            return new Area(Math.Max(mesa.JanelaDeX, Math.Min(x, mesa.Largura - largura)), Math.Max(mesa.JanelaDeY, Math.Min(y, mesa.Chao - altura)), largura, altura);
        }

        // A altura das placas de chuva que vêm antes desta, na pilha do e-mail.
        private float AcimaDe(Caos caos)
        {
            var altura = 0f;
            foreach (var outro in _caos)
            {
                if (outro == caos) break;
                if (outro.Aberto && outro is CaosDeChuva && outro.Dados.Placa != null && outro.Dados.Efeito != CaosDeChuva.EscondePeca) altura += outro.Dados.Placa[1] + EntrePlacas;
            }
            return altura;
        }

        private JanelaDaMesa EmChamas(string preferida)
        {
            var foco = Mesa.Janela(preferida);
            if (foco.EmChamas) return foco;
            foreach (var janela in Mesa.TodasAsJanelas)
                if (janela.EmChamas) return janela;
            return null;
        }
    }
}
