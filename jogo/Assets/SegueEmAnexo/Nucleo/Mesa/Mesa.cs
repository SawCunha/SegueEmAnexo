using System;
using System.Collections.Generic;

namespace SegueEmAnexo
{
    /// <summary>O que a mesa pergunta e conta para quem conhece as regras.</summary>
    internal interface IRegrasDaMesa
    {
        /// <summary>Arremessado aqui, este ícone faz alguma coisa? Se não, passa por cima.</summary>
        bool Reage(Icone icone, in Alvo alvo);
        /// <summary>Solto com calma aqui, este ícone resolve alguma coisa agora?</summary>
        bool Serve(Icone icone, in Alvo alvo);
        void Pegou(Icone icone);
        void Usou(Icone icone, in Alvo alvo, bool serve);
        void Arremessou(Icone icone);
        void Quicou(Icone icone);
        void Bateu(Icone icone, in Alvo alvo);
        void Errou(Icone icone);
        void Clicou(JanelaDaMesa janela);
        void SoltouPeca(Peca peca, bool noEmail);
    }

    /// <summary>A área de trabalho em 1920x1080: onde está cada coisa, o que a mão segura, o voo e a batida.</summary>
    public sealed partial class Mesa
    {
        private readonly Numeros _numeros;
        private readonly IMao _mao;
        private readonly IRegrasDaMesa _regras;
        private readonly Icone[] _icones;
        private readonly JanelaDaMesa[] _janelas;
        private readonly Peca[] _pecas;
        private readonly List<JanelaDaMesa> _ordem;
        private readonly JanelaDaMesa _email;
        private Icone _icone;
        private JanelaDaMesa _janela;
        private Peca _peca;
        private float _pegaX, _pegaY;
        private bool _apertado;

        internal Mesa(Numeros numeros, IMao mao, Peca[] pecas, IRegrasDaMesa regras)
        {
            _numeros = numeros;
            _mao = mao;
            _pecas = pecas;
            _regras = regras;
            _icones = numeros.Icones.FindAll(i => i.NaMesa).ConvertAll(i => new Icone(i)).ToArray();
            var janelas = new List<JanelaDaMesa>();
            foreach (var modelo in numeros.Janelas)
                for (var i = 0; i < modelo.Copias; i++) janelas.Add(new JanelaDaMesa(modelo, i));
            _janelas = janelas.ToArray();
            _ordem = new List<JanelaDaMesa>(_janelas.Length);
            foreach (var janela in _janelas) _ordem.Insert(FimDaCamada(janela.Camada), janela);
            _email = Janela(Alvo.Email);
            _freio = (float)Math.Exp(-numeros.Voo.Atrito * Sexta.Passo);
        }

        public IReadOnlyList<Icone> Icones => _icones;
        /// <summary>Todas, abertas ou não, sempre na mesma ordem.</summary>
        public IReadOnlyList<JanelaDaMesa> Janelas => _janelas;
        internal JanelaDaMesa[] TodasAsJanelas => _janelas; // percorrer uma lista só de leitura cria memória
        public IReadOnlyList<Peca> Pecas => _pecas;
        /// <summary>De trás para a frente.</summary>
        public IReadOnlyList<JanelaDaMesa> Ordem => _ordem;
        /// <summary>Sobe quando a <see cref="Ordem"/> muda.</summary>
        public int VersaoDaOrdem { get; private set; }

        public Icone IconeNaMao => _icone;
        public JanelaDaMesa JanelaNaMao => _janela;
        public Peca PecaNaMao => _peca;
        public float PonteiroX { get; private set; }
        public float PonteiroY { get; private set; }

        /// <summary>O que acontece se soltar o ícone agora. Só vale com ícone na mão.</summary>
        public Soltura Mira { get; private set; }
        /// <summary>Onde seria usado, quando não é arremesso.</summary>
        public Alvo AlvoDaMira { get; private set; }
        /// <summary>Soltar aqui resolve alguma coisa.</summary>
        public bool MiraServe { get; private set; }

        /// <summary>A primeira com este id, ou null.</summary>
        public JanelaDaMesa Janela(string id)
        {
            foreach (var janela in _janelas)
                if (janela.Id == id) return janela;
            return null;
        }

        public Icone Icone(string id)
        {
            foreach (var icone in _icones)
                if (icone.Id == id) return icone;
            return null;
        }

        /// <summary>O lugar de uma peça solta.</summary>
        public Area AreaDa(Peca peca) => new Area(peca.X, peca.Y, _numeros.Mesa.PecaLargura, _numeros.Mesa.PecaAltura);

        internal bool IconeNaMaoOuNoAr
        {
            get
            {
                foreach (var icone in _icones)
                    if (icone.Estado == EstadoDoIcone.NaMao || icone.Estado == EstadoDoIcone.Voando) return true;
                return false;
            }
        }

        internal Icone NoAr
        {
            get
            {
                foreach (var icone in _icones)
                    if (icone.Estado == EstadoDoIcone.Voando) return icone;
                return null;
            }
        }

        // ---------------------------------------------------------------- ponteiro

        internal void Ponteiro(double tempo, float x, float y, bool apertado, bool podePegar)
        {
            PonteiroX = x;
            PonteiroY = y;
            if (apertado && !_apertado)
            {
                _apertado = true;
                if (podePegar) Pegar(tempo, x, y);
                return;
            }
            Mover(tempo, x, y);
            if (apertado || !_apertado) return;
            _apertado = false;
            Soltar();
        }

        private void Pegar(double tempo, float x, float y)
        {
            for (var i = _icones.Length - 1; i >= 0; i--)
            {
                // Dá para pegar no ar também.
                var icone = _icones[i];
                float dx = icone.X - x, dy = icone.Y - y, raio = _numeros.Mao.RaioDePegar;
                if (dx * dx + dy * dy > raio * raio) continue;
                _icone = icone;
                _pegaX = dx;
                _pegaY = dy;
                icone.Estado = EstadoDoIcone.NaMao;
                _mao.Pegar(tempo, x, y);
                _regras.Pegou(icone);
                return;
            }
            for (var i = _pecas.Length - 1; i >= 0; i--)
            {
                var peca = _pecas[i];
                if (peca.Estado != EstadoDaPeca.Solta || !AreaDa(peca).Contem(x, y)) continue;
                _peca = peca;
                _pegaX = peca.X - x;
                _pegaY = peca.Y - y;
                peca.NaMao = true;
                return;
            }
            for (var i = _ordem.Count - 1; i >= 0; i--)
            {
                var janela = _ordem[i];
                if (!janela.Aberta || !janela.Area.Contem(x, y)) continue;
                if (janela.NoBotao(x, y)) _regras.Clicou(janela);
                else if (!janela.Modelo.Fixa && janela.NoTitulo(x, y))
                {
                    _janela = janela;
                    _pegaX = janela.X - x;
                    _pegaY = janela.Y - y;
                    TrazerParaFrente(janela);
                }
                return;
            }
        }

        private void Mover(double tempo, float x, float y)
        {
            if (_icone != null)
            {
                _mao.Mover(tempo, x, y);
                _icone.Por(x + _pegaX, y + _pegaY);
            }
            else if (_peca != null)
            {
                _peca.X = x + _pegaX;
                _peca.Y = y + _pegaY;
            }
            else if (_janela != null)
            {
                var m = _numeros.Mesa;
                _janela.X = Entre(x + _pegaX, m.JanelaDeX, m.JanelaAteX);
                _janela.Y = Entre(y + _pegaY, m.JanelaDeY, m.JanelaAteY);
            }
        }

        private void Soltar()
        {
            var icone = _icone;
            var peca = _peca;
            LargarNoLugar();
            if (icone != null)
            {
                var soltura = _mao.Avaliar();
                if (soltura.Arremessa) Arremessar(icone, soltura);
                else
                {
                    var serve = AlvoDoUso(icone, out var alvo);
                    Voltar(icone);
                    _regras.Usou(icone, alvo, serve);
                }
            }
            else if (peca != null)
            {
                var area = AreaDa(peca);
                var email = _email.Area;
                var noEmail = email.Contem(PonteiroX, PonteiroY) || email.Contem(area.CentroX, area.CentroY);
                Pousar(peca, area.X, area.Y);
                _regras.SoltouPeca(peca, noEmail);
            }
        }

        /// <summary>A mão abre sem decidir nada: o ícone volta ao lugar, sem contar como arremesso; janela e peça ficam onde estavam.</summary>
        internal void PerderAMao()
        {
            if (_icone != null) Voltar(_icone);
            if (_peca != null) Pousar(_peca, _peca.X, _peca.Y);
            LargarNoLugar(); // o botão continua apertado: só pega de novo depois de soltar
        }

        private void LargarNoLugar()
        {
            if (_peca != null) _peca.NaMao = false;
            _icone = null;
            _janela = null;
            _peca = null;
        }

        internal void LargarPeca(Peca peca)
        {
            if (_peca == peca) LargarNoLugar();
        }

        internal void Pousar(Peca peca, float x, float y)
        {
            var m = _numeros.Mesa;
            peca.X = Entre(x, 0, m.Largura - m.PecaLargura);
            peca.Y = Entre(y, m.PecaDeY, m.PecaAteY);
        }

        // ---------------------------------------------------------------- alvos

        /// <summary>O primeiro que resolve, da frente para trás. Se nenhum resolve, o que está na frente.</summary>
        /// <returns>Se resolve.</returns>
        private bool AlvoDoUso(Icone icone, out Alvo alvo)
        {
            alvo = default;
            foreach (var peca in _pecas)
                if (peca.Estado == EstadoDaPeca.Solta && AreaDa(peca).Contem(icone.X, icone.Y) && Tentar(icone, new Alvo(null, peca), ref alvo)) return true;
            for (var i = _ordem.Count - 1; i >= 0; i--)
            {
                var janela = _ordem[i];
                if (!janela.Aberta || !janela.Area.Contem(icone.X, icone.Y)) continue;
                // A mesa não sabe onde está cada palavra: o e-mail inteiro vale pela peça que está nele.
                if (janela == _email)
                    foreach (var peca in _pecas)
                        if (peca.Estado == EstadoDaPeca.NoEmail && _regras.Serve(icone, new Alvo(janela, peca)))
                        {
                            alvo = new Alvo(janela, peca);
                            return true;
                        }
                if (Tentar(icone, new Alvo(janela), ref alvo)) return true;
            }
            // Os lugares são pequenos: basta encostar.
            foreach (var lugar in _numeros.Lugares)
                if (lugar.Area.Encosta(icone.X, icone.Y, _numeros.Voo.Raio) && Tentar(icone, new Alvo(lugar), ref alvo)) return true;
            return false;
        }

        private bool Tentar(Icone icone, in Alvo candidato, ref Alvo alvo)
        {
            var serve = _regras.Serve(icone, candidato);
            if (serve || !alvo.Existe) alvo = candidato;
            return serve;
        }

        internal void AtualizarMira()
        {
            Mira = default;
            AlvoDaMira = default;
            MiraServe = false;
            if (_icone == null) return;
            Mira = _mao.Avaliar();
            if (Mira.Arremessa) return;
            MiraServe = AlvoDoUso(_icone, out var alvo);
            AlvoDaMira = alvo;
        }

        // ---------------------------------------------------------------- janelas

        internal void Abrir(JanelaDaMesa janela)
        {
            janela.Aberta = true;
            TrazerParaFrente(janela);
        }

        internal void Fechar(JanelaDaMesa janela)
        {
            janela.Aberta = false;
            if (_janela == janela) _janela = null;
        }

        private void TrazerParaFrente(JanelaDaMesa janela)
        {
            _ordem.Remove(janela);
            _ordem.Insert(FimDaCamada(janela.Camada), janela);
            VersaoDaOrdem++;
        }

        private int FimDaCamada(int camada)
        {
            var i = _ordem.Count;
            while (i > 0 && _ordem[i - 1].Camada > camada) i--;
            return i;
        }

        private static float Entre(float valor, float de, float ate) => Math.Max(de, Math.Min(ate, valor));
    }
}
