using System;
using System.Collections.Generic;

namespace SegueEmAnexo
{
    /// <summary>Uma interrupção leve acontecendo agora. Não é caos: não trava o computador, não conta e acaba sozinha.</summary>
    public sealed class Interrupcao
    {
        public DadosDaInterrupcao Dados { get; internal set; }
        public string Id => Dados.Id;
        /// <summary>De 0 a 1.</summary>
        public float Andamento => Math.Min(1, Passou / Dados.Duracao);
        /// <summary>O ícone que escorrega, ou null.</summary>
        public Icone Icone { get; internal set; }
        /// <summary>A janela que espirra, ou null.</summary>
        public JanelaDaMesa Janela { get; internal set; }

        internal float Passou, DeX, DeY, ParaX, ParaY;
    }

    /// <summary>
    /// Não deixa a sexta parar: se nada visível acontece há um tempo, escolhe uma interrupção que ainda não apareceu. Com caos demais, só entra
    /// no limite, e sem tocar na mesa. As que tocam na mesa usam o sorteio das regras; as outras, o do enfeite.
    /// </summary>
    internal sealed class Diretor
    {
        private const int Tentativas = 8;

        private readonly NumerosDoDiretor _n;
        private readonly NumerosDaMesa _daMesa;
        private readonly Mesa _mesa;
        private readonly Sorteio _regras, _enfeite;
        private readonly Diario _diario;
        private readonly Interrupcao _agora = new Interrupcao();
        private readonly bool[] _usadas;
        private float _quieto, _espera;
        private int _vieram, _ultima = -1;
        private bool _cameraOcupada;

        public Diretor(Numeros numeros, Mesa mesa, Sorteio regras, Sorteio enfeite, Diario diario)
        {
            _n = numeros.Diretor;
            _daMesa = numeros.Mesa;
            _mesa = mesa;
            _regras = regras;
            _enfeite = enfeite;
            _diario = diario;
            _usadas = new bool[_n.Interrupcoes.Count];
            _espera = Esperar();
        }

        /// <summary>A de agora, ou null.</summary>
        public Interrupcao Atual { get; private set; }

        /// <summary>O que a pessoa vê o jogo fazer. O que é só do gesto dela, só do chat ou só da barra não conta.</summary>
        public static bool Visivel(Aconteceu tipo)
        {
            switch (tipo)
            {
                case Aconteceu.CaosAbriu:
                case Aconteceu.Resolveu:
                case Aconteceu.Acertou:
                case Aconteceu.JanelaAbriu:
                case Aconteceu.PegouFogo:
                case Aconteceu.ApagouFogo:
                case Aconteceu.PalavraQueimou:
                case Aconteceu.Distraiu:
                case Aconteceu.Combinou:
                case Aconteceu.Reprise:
                case Aconteceu.DeuPista:
                case Aconteceu.PecaSaiu:
                case Aconteceu.PecaNoEmail:
                case Aconteceu.PecaPresa:
                case Aconteceu.PecaPerdida:
                case Aconteceu.Consequencia:
                case Aconteceu.AssuntoMudou:
                case Aconteceu.ChefeDesistiu:
                case Aconteceu.AjudaSubiu:
                case Aconteceu.RedeAgiu:
                case Aconteceu.Feriado:
                case Aconteceu.FeriadoNaoVingou:
                case Aconteceu.Atualizacao:
                case Aconteceu.Interrompeu:
                case Aconteceu.Acabou:
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>O que aconteceu neste passo, a partir de <paramref name="primeiro"/>.</summary>
        public void Olhar(int primeiro)
        {
            for (var i = primeiro; i < _diario.Lista.Count; i++)
                if (Visivel(_diario.Lista[i].Tipo)) _quieto = 0;
        }

        /// <param name="calado">A cena é de outro, como o feriado.</param>
        /// <param name="piscando">O ícone que não pode sair do lugar, ou null.</param>
        /// <param name="cameraOcupada">A ala já está às voltas com algo maior: o que é da câmera fica para depois.</param>
        public void Passar(float dt, bool calado, int abertos, string piscando, bool cameraOcupada)
        {
            _cameraOcupada = cameraOcupada;
            _quieto = calado ? 0 : _quieto + dt;
            if (Atual != null)
            {
                Atual.Passou += dt;
                if (calado || Atual.Passou >= Atual.Dados.Duracao || Atual.Dados.Efeito != EfeitoDaInterrupcao.Nenhum && _mesa.MaoOcupada) Acabar(false);
                else Mexer(Atual);
                return;
            }
            var demais = abertos >= _n.CaosDemais;
            if (_quieto < (demais ? _n.Limite : _espera)) return;
            Comecar(!demais && !_mesa.MaoOcupada && !_mesa.IconeNaMaoOuNoAr && _mesa.Dancas == 0 && _mesa.Empurroes == 0, piscando);
        }

        /// <summary>A pessoa clicou nela.</summary>
        public void Dispensar()
        {
            if (Atual != null && Atual.Dados.Clique) Acabar(true);
        }

        /// <summary>Algo maior tomou a tela: a de agora sai de cena.</summary>
        public void Largar()
        {
            if (Atual != null) Acabar(false);
        }

        private void Comecar(bool podeMexer, string piscando)
        {
            var qual = podeMexer && _vieram % _n.MexeACada == _n.MexeACada - 1 ? Escolher(true, _regras) : -1;
            if (qual < 0) qual = Escolher(false, _enfeite);
            if (qual < 0) return;
            _vieram++;
            _usadas[_ultima = qual] = true;
            _espera = Esperar();
            var dados = _n.Interrupcoes[qual];
            Atual = _agora;
            Atual.Dados = dados;
            Atual.Passou = 0;
            Atual.Icone = null;
            Atual.Janela = null;
            float x = 0, y = 0;
            if (dados.Efeito == EfeitoDaInterrupcao.Escorrega && SortearIcone(piscando) is Icone icone)
            {
                Atual.Icone = icone;
                (x, y) = (icone.X, icone.Y);
            }
            if (dados.Efeito == EfeitoDaInterrupcao.Pula && SortearJanela() is JanelaDaMesa janela)
            {
                Atual.Janela = janela;
                (x, y) = (janela.Area.CentroX, janela.Area.CentroY);
                SortearDestino(Atual);
            }
            _diario.Contar(Aconteceu.Interrompeu, Atual.Icone?.Id, dados.Id, valor: dados.Duracao, x: x, y: y);
        }

        // Uma que ainda não apareceu. Quando não sobra nenhuma nova que caiba agora, o baralho recomeça, sem repetir a última: a que só
        // vem com a janela à vista não o segura.
        private int Escolher(bool mexe, Sorteio sorteio)
        {
            var podem = Contar();
            if (podem == 0)
            {
                for (var i = 0; i < _usadas.Length; i++)
                    if (Mexe(i) == mexe) _usadas[i] = i == _ultima;
                podem = Contar();
                if (podem == 0) return -1;
            }
            var qual = sorteio.Inteiro(1, podem);
            for (var i = 0; i < _usadas.Length; i++)
                if (Serve(i) && --qual == 0) return i;
            return -1;

            bool Serve(int i) => !_usadas[i] && Mexe(i) == mexe && Cabe(i);

            int Contar()
            {
                var quantas = 0;
                for (var i = 0; i < _usadas.Length; i++)
                    if (Serve(i)) quantas++;
                return quantas;
            }
        }

        private bool Cabe(int i)
        {
            var dados = _n.Interrupcoes[i];
            // As da ala só se veem pela câmera: ocupada, guardada ou toda coberta, ficam para depois.
            if (dados.Ala != null && (_cameraOcupada || !_mesa.AVista(_mesa.Janela(Alvo.Camera)))) return false;
            if (dados.ComJanela != null && !_mesa.AVista(_mesa.Janela(dados.ComJanela))) return false;
            return dados.SemJanela == null || !_mesa.Janela(dados.SemJanela).Aberta;
        }

        private bool Mexe(int i) => _n.Interrupcoes[i].Efeito != EfeitoDaInterrupcao.Nenhum;
        private float Esperar() => (float)_enfeite.Entre(_n.Quietude[0], _n.Quietude[1]);

        private void Acabar(bool dispensada)
        {
            var qual = Atual;
            Atual = null;
            // Janela fica onde a mão a encontrou: nada dá salto. Os ícones voltam para casa.
            if (qual.Dados.Efeito == EfeitoDaInterrupcao.Sopra) _mesa.AssentarSopro();
            if (qual.Dados.Efeito != EfeitoDaInterrupcao.Nenhum) _mesa.RecolherIcones();
            _diario.Contar(Aconteceu.InterrupcaoAcabou, qual.Icone?.Id, qual.Id, valor: dispensada ? 1 : 0);
        }

        // ---------------------------------------------------------------- na mesa

        private void Mexer(Interrupcao i)
        {
            if (_mesa.SemDanca) return;
            var onda = (float)Math.Sin(Math.PI * i.Andamento) * i.Dados.Forca;
            switch (i.Dados.Efeito)
            {
                case EfeitoDaInterrupcao.Escorrega when i.Icone != null:
                    Mesa.ForaDeCasa(i.Icone, 0, onda);
                    break;
                case EfeitoDaInterrupcao.Pula when i.Janela != null:
                    var t = i.Andamento * i.Andamento * (3 - 2 * i.Andamento);
                    i.Janela.X = i.DeX + (i.ParaX - i.DeX) * t;
                    i.Janela.Y = i.DeY + (i.ParaY - i.DeY) * t;
                    break;
                case EfeitoDaInterrupcao.Sopra:
                    _mesa.Soprar(onda);
                    break;
            }
        }

        private Icone SortearIcone(string piscando)
        {
            var podem = 0;
            foreach (var icone in _mesa.TodosOsIcones)
                if (Pode(icone)) podem++;
            if (podem == 0) return null;
            var qual = _regras.Inteiro(1, podem);
            foreach (var icone in _mesa.TodosOsIcones)
                if (Pode(icone) && --qual == 0) return icone;
            return null;

            // Atrás de uma janela ninguém vê escorregar, e os riscos apareceriam em cima dela.
            bool Pode(Icone icone) => icone.Estado == EstadoDoIcone.EmCasa && icone.Id != piscando && _mesa.JanelaEm(icone.X, icone.Y) == null;
        }

        // O e-mail nunca: é nele que a pessoa está escrevendo.
        private JanelaDaMesa SortearJanela()
        {
            var podem = 0;
            foreach (var janela in _mesa.TodasAsJanelas)
                if (Pode(janela)) podem++;
            if (podem == 0) return null;
            var qual = _regras.Inteiro(1, podem);
            foreach (var janela in _mesa.TodasAsJanelas)
                if (Pode(janela) && --qual == 0) return janela;
            return null;

            bool Pode(JanelaDaMesa janela) => janela.NaTela && !janela.Maximizada && !janela.Modelo.Fixa && !janela.Modelo.AoFundo && janela.Modelo.Copias == 1;
        }

        // Perto, inteira na tela, fora da faixa dos ícones e sem tampar o texto nem a doca. Se não couber, ela só espirra.
        private void SortearDestino(Interrupcao i)
        {
            var janela = i.Janela;
            var forca = i.Dados.Forca;
            i.DeX = i.ParaX = janela.X;
            i.DeY = i.ParaY = janela.Y;
            float largura = janela.Largura, altura = janela.Altura;
            // Quem a pessoa levou para cima dos ícones pode espirrar ali, mas não ir além.
            var esquerda = Math.Min(_daMesa.JanelaDeX, i.DeX);
            for (var vez = 0; vez < Tentativas; vez++)
            {
                var x = (float)_regras.Entre(Math.Max(esquerda, i.DeX - forca), Math.Min(_daMesa.Largura - largura, i.DeX + forca));
                var y = (float)_regras.Entre(Math.Max(_daMesa.JanelaDeY, i.DeY - forca), Math.Min(_daMesa.Chao - altura, i.DeY + forca));
                if (Math.Abs(x - i.DeX) + Math.Abs(y - i.DeY) < forca * 0.4f || Tampa(janela, new Area(x, y, largura, altura))) continue;
                i.ParaX = x;
                i.ParaY = y;
                return;
            }
        }

        private bool Tampa(JanelaDaMesa janela, in Area destino)
        {
            foreach (var outra in _mesa.TodasAsJanelas)
                if ((outra.Modelo.Fixa || outra.Modelo.AoFundo) && outra != janela && destino.Toca(outra.Area) && !janela.Area.Toca(outra.Area)) return true;
            return false;
        }
    }
}
