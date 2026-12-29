using System;
using System.Collections.Generic;

namespace SegueEmAnexo
{
    /// <summary>O que aconteceu com uma janela, no Valor de <see cref="Aconteceu.JanelaMudou"/>.</summary>
    public enum GestoDeJanela { Nenhum, Minimizou, Maximizou, Restaurou, Fechou, NaoFechou, Voltou }

    public enum ControleDaJanela { Nenhum, Minimizar, Maximizar, Fechar }

    /// <summary>Os lados de uma janela por onde se muda o tamanho dela. Um canto são dois.</summary>
    [Flags]
    public enum Borda { Nenhuma = 0, Esquerda = 1, Direita = 2, Cima = 4, Baixo = 8 }

    /// <summary>Um botão da barra de baixo. Janelas do mesmo tipo dividem um, como os avisos da impressora.</summary>
    public sealed class BotaoDaBarra
    {
        internal BotaoDaBarra(ModeloDeJanela modelo, JanelaDaMesa[] janelas)
        {
            Modelo = modelo;
            Janelas = janelas;
        }

        public ModeloDeJanela Modelo { get; }
        public string Id => Modelo.Id;
        public JanelaDaMesa[] Janelas { get; }
        /// <summary>As janelas de sempre têm botão até fechadas; as de um caos, enquanto ele estiver aberto.</summary>
        public bool Aparece { get; internal set; }
        public Area Area { get; internal set; }
        /// <summary>Com o ícone na mão: uma janela dele resolve um caos, mas está guardada ou toda coberta.</summary>
        public bool Destino { get; internal set; }

        /// <summary>Há alguma na tela.</summary>
        public bool NaTela
        {
            get
            {
                foreach (var janela in Janelas)
                    if (janela.NaTela) return true;
                return false;
            }
        }
    }

    // As janelas como num computador: pilha, foco, tamanho, minimizar, maximizar, fechar e os botões da barra.
    public sealed partial class Mesa
    {
        private const float PedacoDoTitulo = 120, LarguraDaBorda = 16, Canto = 28, FirmezaDoToque = 8, Degrau = 40;
        private const double EsperaDoFogo = 1; // guardada, a janela em chamas volta depois disto

        private Area _doca, _mostrar;
        private BotaoDaBarra[] _barra;
        private readonly List<JanelaDaMesa> _recolhidas = new List<JanelaDaMesa>();
        private JanelaDaMesa _ativaRecolhida;
        private long _frente;
        private float _escalaDoTexto = 1;

        // O gesto de agora.
        private Borda _borda;
        private Area _tamanhoDeAntes;
        private float _deX, _deY;
        private ControleDaJanela _controle;
        private JanelaDaMesa _doControle, _tocada;
        private double _tocadaAs;
        private float _tocadaX, _tocadaY;

        // O ícone parado em cima de um botão da barra.
        private BotaoDaBarra _espera;
        private double _esperaDesde;
        private bool _abriuPelaMao;

        private void MontarAsJanelas()
        {
            var m = _numeros.Mesa;
            _doca = new Area(m.Doca[0], m.Doca[1], m.Doca[2], m.Doca[3]);
            var mostrar = _numeros.Barra.Mostrar;
            _mostrar = new Area(mostrar[0], mostrar[1], mostrar[2], mostrar[3]);
            // O dia começa com o e-mail escolhido; as outras esperam a vez, para uma assumir quando a ativa sair.
            foreach (var janela in _ordem)
                if (janela.NaTela && janela.Modelo.Comum) janela.Foco = janela.Frente;
            var botoes = new List<BotaoDaBarra>();
            foreach (var comum in new[] { true, false })
                foreach (var modelo in _numeros.Janelas)
                    if (!modelo.Fixa && modelo.Comum == comum) botoes.Add(new BotaoDaBarra(modelo, Array.FindAll(_janelas, j => j.Modelo == modelo)));
            _barra = botoes.ToArray();
            ArrumarABarra();
        }

        // ---------------------------------------------------------------- a pilha

        /// <summary>A janela ou o alvo da doca que se vê neste ponto, ou null: o papel de parede, a bandeja da doca, o menu de cima ou a barra.</summary>
        public JanelaDaMesa JanelaEm(float x, float y)
        {
            for (var i = _ordem.Count - 1; i >= 0; i--)
            {
                var janela = _ordem[i];
                if (!janela.NaTela || !janela.Area.Contem(x, y)) continue;
                return janela.Modelo.Fixa || !AcimaDasJanelas(x, y) ? janela : null;
            }
            return null;
        }

        /// <summary>Algum pedaço dela se vê? Amostra de 20 em 20 px: um fio mais fino que isso não serve de alvo.</summary>
        public bool AVista(JanelaDaMesa janela)
        {
            if (!janela.NaTela) return false;
            if (janela.Modelo.Fixa) return true; // a doca está sempre na frente
            const float passo = 20;
            var a = janela.Area;
            for (var y = a.Y + passo / 2; y < a.Y + a.Altura; y += passo)
                for (var x = a.X + passo / 2; x < a.X + a.Largura; x += passo)
                    if (JanelaEm(x, y) == janela) return true;
            return false;
        }

        /// <summary>Aqui fica o que está sempre na frente das janelas: o menu de cima, a doca, a barra de baixo e os botões das janelas.</summary>
        public bool AcimaDasJanelas(float x, float y) => y < _numeros.Mesa.JanelaDeY || y >= _numeros.Mesa.Chao || _doca.Contem(x, y) || BotaoDaBarraEm(x, y) != null;

        /// <summary>A janela da frente. Null com tudo guardado.</summary>
        public JanelaDaMesa DaFrente
        {
            get
            {
                for (var i = _ordem.Count - 1; i >= 0; i--)
                    if (_ordem[i].NaTela && !_ordem[i].Modelo.Fixa) return _ordem[i];
                return null;
            }
        }

        /// <summary>
        /// A janela ativa: a última que a pessoa escolheu e que continua na tela. Aviso de caos nasce na frente e não toma o lugar dela.
        /// Null depois de um clique na área de trabalho ou numa janela que só a tela conhece. O teclado não depende disto.
        /// </summary>
        public JanelaDaMesa Ativa
        {
            get
            {
                if (SemFoco) return null;
                JanelaDaMesa ativa = null;
                foreach (var janela in _janelas)
                    if (janela.NaTela && !janela.Modelo.Fixa && janela.Foco > (ativa?.Foco ?? 0)) ativa = janela;
                return ativa != null && FrenteDeFora > ativa.Foco ? null : ativa;
            }
        }

        /// <summary>O último clique foi na área de trabalho: nenhuma janela está ativa.</summary>
        public bool SemFoco { get; private set; }

        /// <summary>O lugar da mais da frente entre as janelas que só a tela conhece, ou zero.</summary>
        public long FrenteDeFora { get; set; }

        /// <summary>Um lugar na frente de todas, para uma janela que só a tela conhece, e que a pessoa acabou de escolher. Não muda nenhuma regra: a mesa só conta a vez.</summary>
        public long NovaFrente()
        {
            SemFoco = false;
            return ++_frente;
        }

        private void TrazerParaFrente(JanelaDaMesa janela)
        {
            janela.Frente = ++_frente;
            _ordem.Remove(janela);
            var i = _ordem.Count;
            while (i > 0 && _ordem[i - 1].Modelo.Fixa) i--;
            _ordem.Insert(i, janela);
            VersaoDaOrdem++;
        }

        // A pessoa escolheu: vem para a frente e vira a ativa.
        private void Escolher(JanelaDaMesa janela)
        {
            TrazerParaFrente(janela);
            janela.Foco = janela.Frente;
            SemFoco = false;
        }

        /// <summary>Abre na frente, sem virar a ativa: quem chama é um caos, ou o botão da barra, que a escolhe em seguida.</summary>
        internal void Abrir(JanelaDaMesa janela)
        {
            if (!janela.Aberta)
            {
                janela.EmpurraoX = janela.EmpurraoY = 0;
                if (!janela.Modelo.Comum && janela.Modelo.Copias == 1) Desviar(janela);
            }
            janela.Aberta = true;
            janela.Minimizada = false;
            Caber(janela);
            TrazerParaFrente(janela);
            ArrumarABarra();
        }

        // Janela nova não tampa a que está em uso, quando há espaço: à direita, à esquerda, embaixo ou em cima dela. Sem espaço, nasce no lugar de sempre.
        private void Desviar(JanelaDaMesa nova)
        {
            var usada = Ativa;
            if (usada == null || usada == nova) return;
            var u = usada.Area;
            if (!u.Toca(new Area(nova.X, nova.Y, nova.Largura, nova.Altura))) return;
            float largura = nova.Largura, altura = nova.Altura, cima = _numeros.Mesa.JanelaDeY, baixo = _doca.Y;
            var y = Entre(nova.Y, cima, baixo - altura);
            if (Cabe(u.X + u.Largura + 16, y) || Cabe(u.X - largura - 16, y) || Cabe(nova.X, u.Y + u.Altura + 8) || Cabe(nova.X, u.Y - altura - 8)) return;

            bool Cabe(float x, float de)
            {
                if (x < 0 || x + largura > _numeros.Mesa.Largura || de < cima || de + altura > baixo) return false;
                // Em cascata: o título da que já está ali continua à vista.
                while (NoMesmoLugar(nova, x, de) && x + Degrau + largura <= _numeros.Mesa.Largura && de + Degrau + altura <= baixo) (x, de) = (x + Degrau, de + Degrau);
                (nova.X, nova.Y) = (x, de);
                return true;
            }
        }

        private bool NoMesmoLugar(JanelaDaMesa nova, float x, float y)
        {
            foreach (var janela in _janelas)
                if (janela != nova && janela.NaTela && Math.Abs(janela.X - x) < Degrau && Math.Abs(janela.Y - y) < Degrau) return true;
            return false;
        }

        internal void Fechar(JanelaDaMesa janela)
        {
            janela.Foco = 0;
            janela.Aberta = janela.Minimizada = false;
            if (_janela == janela) LargarNoLugar();
            ArrumarABarra();
        }

        /// <summary>Um caos começou nesta janela: guardada, ela volta para a frente.</summary>
        internal void Reabrir(string id)
        {
            var janela = id == null ? null : Janela(id);
            if (janela != null && janela.Modelo.Comum && !janela.NaTela) Voltar(janela);
        }

        private void Voltar(JanelaDaMesa janela)
        {
            Abrir(janela);
            _regras.Mexeu(janela, GestoDeJanela.Voltou);
        }

        // Ninguém esquece um incêndio nem um boleto na barra: a janela volta sozinha, e guardar só adia.
        private void PassarGuardadas(float dt)
        {
            foreach (var janela in _janelas)
            {
                var espera = janela.EmChamas ? EsperaDoFogo : janela.VoltaSozinha;
                if (espera <= 0 || janela.NaTela) janela.GuardadaHa = 0;
                else if ((janela.GuardadaHa += dt) >= espera) Voltar(janela);
            }
        }

        // ---------------------------------------------------------------- minimizar, maximizar e fechar

        /// <summary>A área livre, entre o menu de cima e a barra: é a que uma janela maximizada ocupa. A doca continua por cima dela.</summary>
        public Area Livre => new Area(0, _numeros.Mesa.JanelaDeY, _numeros.Mesa.Largura, _numeros.Mesa.Chao - _numeros.Mesa.JanelaDeY);

        /// <summary>O botão desta janela que está neste ponto dela. Não confere se há outra na frente.</summary>
        public static ControleDaJanela ControleEm(JanelaDaMesa janela, float x, float y)
        {
            var c = janela.Modelo.Controles;
            if (c == null) return ControleDaJanela.Nenhum;
            if (AreaDo(janela, c.Minimizar).Contem(x, y)) return ControleDaJanela.Minimizar;
            if (AreaDo(janela, c.Maximizar).Contem(x, y)) return ControleDaJanela.Maximizar;
            return AreaDo(janela, c.Fechar).Contem(x, y) ? ControleDaJanela.Fechar : ControleDaJanela.Nenhum;
        }

        private static Area AreaDo(JanelaDaMesa janela, float[] c)
        {
            var a = janela.Area;
            return new Area((c[0] < 0 ? a.X + a.Largura : a.X) + c[0], a.Y + c[1], c[2], c[3]);
        }

        private void Acionar(JanelaDaMesa janela, ControleDaJanela controle)
        {
            switch (controle)
            {
                case ControleDaJanela.Minimizar:
                    Minimizar(janela);
                    break;
                case ControleDaJanela.Maximizar:
                    AlternarTamanho(janela);
                    break;
                case ControleDaJanela.Fechar when janela.Modelo.Fecha:
                    _regras.Mexeu(janela, GestoDeJanela.Fechou);
                    Fechar(janela);
                    break;
                case ControleDaJanela.Fechar:
                    _regras.Mexeu(janela, GestoDeJanela.NaoFechou);
                    break;
            }
        }

        private void Minimizar(JanelaDaMesa janela)
        {
            _regras.Mexeu(janela, GestoDeJanela.Minimizou);
            Guardar(janela);
        }

        private static void Guardar(JanelaDaMesa janela)
        {
            janela.Minimizada = true;
            janela.Foco = 0;
            janela.EmpurraoX = janela.EmpurraoY = 0; // o que a empurrou fica para trás: ela volta para dentro da tela
        }

        private void AlternarTamanho(JanelaDaMesa janela)
        {
            if (janela.Maximizada) Restaurar(janela);
            else
            {
                janela.Antes = new Area(janela.X, janela.Y, janela.Largura, janela.Altura);
                janela.Maximizada = true;
                var livre = Livre;
                janela.Por(livre);
                janela.BalancoX = janela.BalancoY = janela.Embalo = 0;
            }
            _regras.Mexeu(janela, janela.Maximizada ? GestoDeJanela.Maximizou : GestoDeJanela.Restaurou);
        }

        private void Restaurar(JanelaDaMesa janela)
        {
            janela.Maximizada = false;
            janela.Por(janela.Antes);
            Caber(janela);
        }

        // ---------------------------------------------------------------- lugar e tamanho

        /// <summary>De 1 a 1,5: com letra maior, a menor janela é maior.</summary>
        public float EscalaDoTexto
        {
            get => _escalaDoTexto;
            set
            {
                if (value == _escalaDoTexto) return;
                _escalaDoTexto = value;
                foreach (var janela in _janelas)
                {
                    if (!janela.Modelo.Comum || janela.Maximizada) continue;
                    var (largura, altura) = MenorTamanho(janela);
                    janela.Largura = Math.Max(janela.Largura, largura);
                    janela.Altura = Math.Max(janela.Altura, altura);
                }
            }
        }

        internal (float largura, float altura) MenorTamanho(JanelaDaMesa janela)
        {
            var (m, parte) = (janela.Modelo, Entre((_escalaDoTexto - 1) * 2, 0, 1));
            return (m.Minimo[0] + (m.Minimo150[0] - m.Minimo[0]) * parte, m.Minimo[1] + (m.Minimo150[1] - m.Minimo[1]) * parte);
        }

        /// <summary>Por onde se puxaria o tamanho da janela apertando neste ponto dela. Não confere se há outra na frente.</summary>
        public static Borda BordaEm(JanelaDaMesa janela, float x, float y)
        {
            if (!janela.Modelo.Comum || janela.Maximizada) return Borda.Nenhuma;
            var a = janela.Area;
            float esquerda = x - a.X, direita = a.X + a.Largura - x, cima = y - a.Y, baixo = a.Y + a.Altura - y;
            var borda = Borda.Nenhuma;
            var lado = esquerda < LarguraDaBorda || direita < LarguraDaBorda;
            var ponta = cima < LarguraDaBorda || baixo < LarguraDaBorda;
            if (!lado && !ponta) return borda;
            // Perto da quina, a zona é maior e puxa os dois lados.
            if (esquerda < (ponta ? Canto : LarguraDaBorda)) borda |= Borda.Esquerda;
            else if (direita < (ponta ? Canto : LarguraDaBorda)) borda |= Borda.Direita;
            if (cima < (lado ? Canto : LarguraDaBorda)) borda |= Borda.Cima;
            else if (baixo < (lado ? Canto : LarguraDaBorda)) borda |= Borda.Baixo;
            return borda;
        }

        /// <summary>A borda que está na mão, ou nenhuma.</summary>
        public Borda BordaNaMao => _janela != null ? _borda : Borda.Nenhuma;

        private void Esticar(float x, float y)
        {
            var (menorLargura, menorAltura) = MenorTamanho(_janela);
            var de = _tamanhoDeAntes;
            // Em pixels inteiros: tamanho quebrado refaz o layout a cada tremida da mão.
            float dx = (float)Math.Round(x - _deX), dy = (float)Math.Round(y - _deY), esquerda = de.X, cima = de.Y, largura = de.Largura, altura = de.Altura;
            if ((_borda & Borda.Direita) != 0) largura = Math.Max(menorLargura, de.Largura + dx);
            if ((_borda & Borda.Baixo) != 0) altura = Math.Max(menorAltura, de.Altura + dy);
            if ((_borda & Borda.Esquerda) != 0)
            {
                largura = Math.Max(menorLargura, de.Largura - dx);
                esquerda = de.X + de.Largura - largura;
            }
            if ((_borda & Borda.Cima) != 0)
            {
                cima = Math.Max(_numeros.Mesa.JanelaDeY, Math.Min(de.Y + dy, de.Y + de.Altura - menorAltura));
                altura = de.Y + de.Altura - cima;
            }
            _janela.Por(new Area(esquerda, cima, largura, altura));
        }

        // Um pedaço do título fica sempre ao alcance: dentro da tela e fora de trás da doca.
        private void Caber(JanelaDaMesa janela)
        {
            if (janela.Maximizada) return;
            var m = _numeros.Mesa;
            // Os botões não contam como título: o pedaço que sobra é por onde ainda dá para arrastar.
            var (naEsquerda, naDireita) = (0f, 0f);
            if (janela.Modelo.Controles is ControlesDaJanela c)
            {
                Somar(c.Minimizar);
                Somar(c.Maximizar);
                Somar(c.Fechar);
            }
            janela.X = Entre(janela.X, PedacoDoTitulo + naDireita - janela.Largura, m.Largura - PedacoDoTitulo - naEsquerda);
            var sobraDoLado = janela.X + janela.Largura - (_doca.X + _doca.Largura) >= PedacoDoTitulo || _doca.X - janela.X >= PedacoDoTitulo;
            janela.Y = Entre(janela.Y, m.JanelaDeY, sobraDoLado ? m.JanelaAteY : Math.Min(m.JanelaAteY, _doca.Y - janela.Modelo.Titulo));

            void Somar(float[] botao)
            {
                if (botao[0] < 0) naDireita = Math.Max(naDireita, -botao[0]);
                else naEsquerda = Math.Max(naEsquerda, botao[0] + botao[2]);
            }
        }

        // ---------------------------------------------------------------- a mão numa janela

        private void PegarJanela(JanelaDaMesa janela, double tempo, float x, float y)
        {
            Escolher(janela); // já no apertar, e em qualquer parte dela
            _controle = ControleEm(janela, x, y);
            if (_controle != ControleDaJanela.Nenhum)
            {
                _doControle = janela; // vale ao soltar em cima dele
                return;
            }
            if (janela.NoBotao(x, y))
            {
                _regras.Clicou(janela);
                return;
            }
            var borda = BordaEm(janela, x, y);
            if (borda == Borda.Nenhuma && !janela.NoTitulo(x, y)) return;
            if (borda == Borda.Nenhuma && SegundoToque(janela, tempo, x, y))
            {
                AlternarTamanho(janela);
                return;
            }
            // Na mão ela não dança: fica onde estava e segue o ponteiro. O empurrão continua somado à parte.
            var area = janela.NoLugar;
            janela.X = area.X;
            janela.Y = area.Y;
            janela.BalancoX = janela.BalancoY = janela.Embalo = janela.SoproX = 0;
            _janela = janela;
            _borda = borda;
            _tamanhoDeAntes = new Area(janela.X, janela.Y, janela.Largura, janela.Altura);
            _deX = x;
            _deY = y;
            _pegaX = janela.X - x;
            _pegaY = janela.Y - y;
        }

        private bool SegundoToque(JanelaDaMesa janela, double tempo, float x, float y)
        {
            var segundo = janela.Modelo.Comum && janela == _tocada && tempo - _tocadaAs <= _numeros.Mao.DoisCliques && Math.Abs(x - _tocadaX) + Math.Abs(y - _tocadaY) <= FirmezaDoToque;
            _tocada = segundo ? null : janela;
            (_tocadaAs, _tocadaX, _tocadaY) = (tempo, x, y);
            return segundo;
        }

        private void LevarJanela(float x, float y)
        {
            if (_borda != Borda.Nenhuma)
            {
                Esticar(x, y);
                return;
            }
            if (_janela.Maximizada)
            {
                if (Math.Abs(x - _deX) + Math.Abs(y - _deY) <= FirmezaDoToque) return;
                // Puxada pelo título, ela volta ao tamanho de antes embaixo da mão.
                var parte = (_deX - _janela.X) / _janela.Largura;
                Restaurar(_janela);
                _pegaX = -parte * _janela.Largura;
                _pegaY = -Math.Min(_deY - _numeros.Mesa.JanelaDeY, _janela.Modelo.Titulo / 2);
                _regras.Mexeu(_janela, GestoDeJanela.Restaurou);
            }
            _janela.X = x + _pegaX;
            _janela.Y = y + _pegaY;
            Caber(_janela);
        }

        private void SoltarControle()
        {
            var (janela, controle) = (_doControle, _controle);
            _doControle = null;
            _controle = ControleDaJanela.Nenhum;
            if (janela != null && janela.NaTela && JanelaEm(PonteiroX, PonteiroY) == janela && ControleEm(janela, PonteiroX, PonteiroY) == controle) Acionar(janela, controle);
        }

        // ---------------------------------------------------------------- a barra de baixo

        /// <summary>Os botões das janelas: primeiro as de sempre, depois as dos caos.</summary>
        public IReadOnlyList<BotaoDaBarra> Barra => _barra;
        /// <summary>Sobe quando um botão aparece, some ou muda de lugar.</summary>
        public int VersaoDaBarra { get; private set; }
        /// <summary>O canto que mostra a área de trabalho.</summary>
        public Area MostrarAreaDeTrabalho => _mostrar;

        public BotaoDaBarra BotaoDaBarraEm(float x, float y)
        {
            foreach (var botao in _barra)
                if (botao.Aparece && botao.Area.Contem(x, y)) return botao;
            return null;
        }

        // Dividem o espaço por igual, até a largura máxima.
        private void ArrumarABarra()
        {
            var b = _numeros.Barra;
            var quantos = 0;
            foreach (var botao in _barra)
                if (botao.Aparece = botao.Modelo.Comum || Aberta(botao)) quantos++;
            var linhas = quantos > b.NumaLinha ? 2 : 1;
            var porLinha = Math.Max(1, (quantos + linhas - 1) / linhas);
            var vao = b.Vao[linhas - 1];
            var largura = Math.Min(b.Largura, (b.Botoes[2] - vao * (porLinha - 1)) / porLinha);
            var altura = (b.Botoes[3] - vao * (linhas - 1)) / linhas;
            var vez = 0;
            foreach (var botao in _barra)
            {
                if (!botao.Aparece) continue;
                botao.Area = new Area(b.Botoes[0] + vez % porLinha * (largura + vao), b.Botoes[1] + vez / porLinha * (altura + vao), largura, altura);
                vez++;
            }
            VersaoDaBarra++;
        }

        private static bool Aberta(BotaoDaBarra botao)
        {
            foreach (var janela in botao.Janelas)
                if (janela.Aberta) return true;
            return false;
        }

        private bool ApertarABarra(float x, float y)
        {
            if (_mostrar.Contem(x, y))
            {
                AlternarAreaDeTrabalho();
                return true;
            }
            var botao = BotaoDaBarraEm(x, y);
            if (botao == null) return false;
            if (Ativa?.Modelo == botao.Modelo) Minimizar(botao);
            else Trazer(botao);
            return true;
        }

        // Os avisos do mesmo botão vão juntos; o sistema comenta uma vez.
        private void Minimizar(BotaoDaBarra botao)
        {
            _regras.Mexeu(Ativa, GestoDeJanela.Minimizou);
            foreach (var janela in botao.Janelas)
                if (janela.NaTela) Guardar(janela);
        }

        /// <summary>Todas as deste botão vêm para a frente, na ordem em que estavam, e as guardadas voltam. A de cima vira a ativa.</summary>
        private void Trazer(BotaoDaBarra botao)
        {
            if (botao.Modelo.Comum && !botao.Janelas[0].NaTela) Voltar(botao.Janelas[0]);
            JanelaDaMesa ultima = null;
            for (var ate = _frente; ;)
            {
                JanelaDaMesa proxima = null;
                foreach (var janela in botao.Janelas)
                    if (janela.Aberta && janela.Frente <= ate && (proxima == null || janela.Frente < proxima.Frente)) proxima = janela;
                if (proxima == null) break;
                proxima.Minimizada = false;
                TrazerParaFrente(ultima = proxima);
            }
            // A comum que acabou de voltar já está na frente, fora do laço.
            if (botao.Modelo.Comum) ultima = botao.Janelas[0];
            if (ultima != null) Escolher(ultima);
        }

        // Recolhe tudo, até os avisos: o botão deles na barra continua dizendo quantos são. De novo, devolve.
        private void AlternarAreaDeTrabalho()
        {
            if (DaFrente != null)
            {
                // Se um caos abriu alguma depois de recolher, as de antes continuam na lista.
                _recolhidas.RemoveAll(j => !j.Minimizada);
                _ativaRecolhida = Ativa ?? _ativaRecolhida;
                foreach (var janela in _ordem)
                {
                    if (!janela.NaTela || janela.Modelo.Fixa) continue;
                    _recolhidas.Add(janela);
                    Guardar(janela);
                }
                SemFoco = true;
                return;
            }
            foreach (var janela in _recolhidas)
            {
                if (!janela.Aberta || !janela.Minimizada) continue;
                janela.Minimizada = false;
                TrazerParaFrente(janela);
                if (janela.Modelo.Comum) janela.Foco = janela.Frente;
            }
            if (_ativaRecolhida != null && _ativaRecolhida.NaTela) Escolher(_ativaRecolhida);
            SemFoco = false;
            _recolhidas.Clear();
            _ativaRecolhida = null;
        }

        // Parar com um ícone na mão em cima de um botão traz aquela janela, e dá para soltar nela.
        private void EsperarNaBarra(double agora)
        {
            var botao = _icone == null ? null : BotaoDaBarraEm(PonteiroX, PonteiroY);
            if (botao != _espera)
            {
                _espera = botao;
                _esperaDesde = agora;
                _abriuPelaMao = false;
            }
            if (botao == null || _abriuPelaMao || agora - _esperaDesde < _numeros.Barra.Espera) return;
            _abriuPelaMao = true;
            Trazer(botao);
        }

        // ---------------------------------------------------------------- ícones no papel de parede

        private bool PapelDeParede(float x, float y) => JanelaEm(x, y) == null && !AcimaDasJanelas(x, y);

        /// <summary>A casa do ícone passa a ser o lugar livre da grade mais perto dele.</summary>
        private void Acomodar(Icone icone)
        {
            var g = _numeros.Mesa.Grade;
            var livre = Livre;
            var perto = float.MaxValue;
            for (var x = g[0]; x + g[0] <= livre.Largura; x += g[2])
                for (var y = g[1]; y + g[1] <= livre.Y + livre.Altura; y += g[3])
                {
                    float dx = x - icone.X, dy = y - icone.Y, longe = dx * dx + dy * dy;
                    var sobADoca = x + g[2] / 2 > _doca.X && x - g[2] / 2 < _doca.X + _doca.Largura && y + g[3] / 2 > _doca.Y;
                    if (longe >= perto || sobADoca || Ocupada(icone, x, y)) continue;
                    perto = longe;
                    icone.CasaX = x;
                    icone.CasaY = y;
                }
        }

        private bool Ocupada(Icone quem, float x, float y)
        {
            foreach (var icone in _icones)
                if (icone != quem && Math.Abs(icone.CasaX - x) < _numeros.Mesa.Grade[2] / 2 && Math.Abs(icone.CasaY - y) < _numeros.Mesa.Grade[3] / 2) return true;
            return false;
        }
    }
}
