using System;

namespace SegueEmAnexo
{
    // Onde fica a placa ou o selo "Solte aqui" que a mesa desenha fora das janelas, e o que soltar nele quer dizer. A tela se posiciona
    // pela mesma conta. Os selos que moram dentro de uma janela não passam por aqui: já caem no alvo.
    public sealed partial class Sexta
    {
        // Os das chuvas ficam dentro do e-mail, contados do canto dele: empilhados à direita; o dos crachás, à esquerda.
        private const float Borda = 14, AbaixoDoTitulo = 72, EntrePlacas = 8, AbaixoDoCampo = 62;

        /// <summary>Largura 0: este caos não tem placa fora das janelas, está fechado, ou a janela dela está guardada.</summary>
        public Area PlacaDe(Caos caos) => AlvoDaPlaca(caos, out var area).Existe ? area : default;

        private Alvo AlvoDaPlaca(Caos caos, out Area area)
        {
            var alvo = NoLugarDaPlaca(caos, out area);
            // Janela guardada leva a placa junto.
            if (alvo.Janela == null || alvo.Janela.NaTela) return alvo;
            area = default;
            return default;
        }

        // A placa que mora dentro do e-mail fica atrás de tudo que estiver na frente dele. As outras são desenhadas por cima.
        private bool Tampada(Caos caos, JanelaDaMesa dona, float x, float y)
        {
            if (!(caos is CaosDeChuva) || caos.Dados.Efeito == CaosDeChuva.EscondePeca) return false;
            if (Mesa.AcimaDasJanelas(x, y)) return true;
            var ali = Mesa.JanelaEm(x, y);
            return ali != null && ali != dona && (ali.Modelo.Fixa || ali.Frente > dona.Frente);
        }

        private Alvo NoLugarDaPlaca(Caos caos, out Area area)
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
                    // Numa janela, dentro dela, ao pé.
                    area = janela.Modelo.Fixa ? NaDoca(onde, caos.Final.Peca, largura, altura) : NaTela(onde.CentroX - largura / 2, onde.Y + onde.Altura - altura - 6, largura, altura);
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

        // O selo de um objeto da doca: o primeiro lugar sem janela embaixo, rente à bandeja ou logo acima do anexo, sem tampar onde ele
        // nasce. Se não houver, acima do objeto, por cima do que estiver lá.
        private Area NaDoca(in Area objeto, DadosDaPeca peca, float largura, float altura)
        {
            var mesa = _numeros.Mesa;
            var queima = peca.QueimaEm > 0; // as mesmas contas de quando ela sai
            var anexo = new Area(queima ? objeto.CentroX - mesa.PecaLargura / 2 : objeto.X,
                queima ? objeto.CentroY - mesa.PecaAltura / 2 : objeto.Y - mesa.PecaAltura - EntrePlacas, mesa.PecaLargura, mesa.PecaAltura);
            var centro = objeto.CentroX - largura / 2;
            for (var linha = 0; linha < 2; linha++)
                for (var coluna = 0; coluna < 3; coluna++)
                {
                    var lugar = NaTela(coluna == 0 ? centro : coluna == 1 ? anexo.X + anexo.Largura + EntrePlacas : anexo.X - EntrePlacas - largura,
                        (linha == 0 ? mesa.Doca[1] : anexo.Y) - altura - 2, largura, altura);
                    if (!lugar.Toca(anexo) && SemJanelaEmbaixo(lugar)) return lugar;
                }
            return NaTela(centro, objeto.Y - mesa.PecaAltura - altura - 2 * EntrePlacas, largura, altura);
        }

        private bool SemJanelaEmbaixo(in Area lugar)
        {
            foreach (var janela in Mesa.TodasAsJanelas)
                if (janela.NaTela && !janela.Modelo.Fixa && janela.Area.Toca(lugar)) return false;
            return true;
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
