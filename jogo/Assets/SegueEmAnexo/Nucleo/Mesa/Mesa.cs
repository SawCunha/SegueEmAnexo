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
        /// <summary>O ícone está em cima da placa de um caos que ele resolve? O alvo é o que a placa representa.</summary>
        bool NaPlaca(Icone icone, out Alvo alvo);
        /// <summary>Solto aqui, resolve um caos aberto?</summary>
        bool Resolve(Icone icone, in Alvo alvo);
        /// <summary>Onde ele tem uso agora sem depender de caos, ou null.</summary>
        string UsoProprio(Icone icone);
        void Pegou(Icone icone);
        void Usou(Icone icone, in Alvo alvo, bool serve);
        void Arremessou(Icone icone);
        void Quicou(Icone icone);
        void Bateu(Icone icone, in Alvo alvo);
        void Errou(Icone icone);
        void Clicou(JanelaDaMesa janela);
        void SoltouPeca(Peca peca, bool noEmail);
        /// <summary>A pessoa, ou um caos, mudou o tamanho ou o estado dela.</summary>
        void Mexeu(JanelaDaMesa janela, GestoDeJanela gesto);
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
        private readonly List<string> _levarPara = new List<string>(16);
        private Alvo _emCima; // onde está o ícone na mão, e desde quando sem correr
        private double _emCimaDesde;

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
            _email = Janela(Alvo.Email);
            _ordem = new List<JanelaDaMesa>(_janelas.Length);
            foreach (var janela in _janelas)
                if (!janela.Modelo.Fixa) TrazerParaFrente(janela);
            TrazerParaFrente(_email); // o dia começa nele
            foreach (var janela in _janelas)
                if (janela.Modelo.Fixa) _ordem.Add(janela);
            MontarAsJanelas();
            _freio = (float)Math.Exp(-numeros.Voo.Atrito * Sexta.Passo);
        }

        public IReadOnlyList<Icone> Icones => _icones;
        internal Icone[] TodosOsIcones => _icones;
        internal bool MaoOcupada => _icone != null || _janela != null || _peca != null;
        /// <summary>Todas, abertas ou não, sempre na mesma ordem.</summary>
        public IReadOnlyList<JanelaDaMesa> Janelas => _janelas;
        internal JanelaDaMesa[] TodasAsJanelas => _janelas; // percorrer uma lista só de leitura cria memória
        public IReadOnlyList<Peca> Pecas => _pecas;
        /// <summary>De trás para a frente: as janelas, numa pilha só, e por último os alvos da doca, que nunca ficam atrás de nenhuma.</summary>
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
        /// <summary>O ícone descansou em cima de um alvo que serve: só agora a tela o destaca. Quem só passa por cima não acende nada.</summary>
        public bool MiraDescansa { get; private set; }
        /// <summary>Com o ícone na mão, aonde levá-lo: ids de janela, "peca" ou "qualquer-janela". Vazio: agora ele não tem uso.</summary>
        public IReadOnlyList<string> LevarPara => _levarPara;

        /// <summary>A janela que se arrastaria apertando aqui, ou null: o que está na frente do título vem antes.</summary>
        public JanelaDaMesa TituloEm(float x, float y)
        {
            foreach (var peca in _pecas)
                if (peca.Estado == EstadoDaPeca.Solta && AreaDa(peca).Contem(x, y)) return null;
            var janela = JanelaEm(x, y);
            return janela != null && !janela.Modelo.Fixa && !janela.NoBotao(x, y) && janela.NoTitulo(x, y) && ControleEm(janela, x, y) == ControleDaJanela.Nenhum && BordaEm(janela, x, y) == Borda.Nenhuma ? janela : null;
        }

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
            if (PegarIcone(tempo, x, y, noAr: true)) return; // no ar, ele passa por cima de tudo
            for (var i = _pecas.Length - 1; i >= 0; i--)
            {
                var peca = _pecas[i];
                if (peca.Estado != EstadoDaPeca.Solta || peca.Enterrada || !AreaDa(peca).Contem(x, y)) continue;
                _peca = peca;
                _pegaX = peca.X - x;
                _pegaY = peca.Y - y;
                peca.NaMao = true;
                return;
            }
            if (ApertarABarra(x, y)) return;
            var janela = JanelaEm(x, y);
            if (janela == null)
            {
                if (AcimaDasJanelas(x, y)) return;
                SemFoco = true;
                PegarIcone(tempo, x, y, noAr: false);
                return;
            }
            if (!janela.Modelo.Fixa) PegarJanela(janela, tempo, x, y);
        }

        private bool PegarIcone(double tempo, float x, float y, bool noAr)
        {
            for (var i = _icones.Length - 1; i >= 0; i--)
            {
                var icone = _icones[i];
                float dx = icone.X - x, dy = icone.Y - y, raio = _numeros.Mao.RaioDePegar;
                if (noAr == (icone.Estado == EstadoDoIcone.EmCasa) || dx * dx + dy * dy > raio * raio) continue;
                _icone = icone;
                _pegaX = dx;
                _pegaY = dy;
                icone.Estado = EstadoDoIcone.NaMao;
                _mao.Pegar(tempo, x, y);
                _regras.Pegou(icone);
                return true;
            }
            return false;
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
            else if (_janela != null) LevarJanela(x, y);
        }

        private void Soltar()
        {
            var icone = _icone;
            var peca = _peca;
            var janela = _janela;
            LargarNoLugar();
            if (janela != null) Caber(janela); // esticada pela borda, o título pode ter passado do alcance
            SoltarControle();
            if (icone != null)
            {
                var soltura = _mao.Avaliar();
                // Acontece o que a tela mostrava. Só o puxão claro, de um gesto só, pode ser mais rápido que o aviso.
                if (soltura.Arremessa && (Mira.Arremessa || soltura.Clara)) Arremessar(icone, soltura);
                else
                {
                    var serve = AlvoDoUso(icone, out var alvo);
                    if (!serve && !alvo.Existe && PapelDeParede(icone.X, icone.Y)) Acomodar(icone);
                    Voltar(icone);
                    _regras.Usou(icone, alvo, serve);
                }
            }
            else if (peca != null)
            {
                var area = AreaDa(peca);
                var noEmail = JanelaEm(PonteiroX, PonteiroY) == _email || JanelaEm(area.CentroX, area.CentroY) == _email;
                Pousar(peca, area.X, area.Y);
                _regras.SoltouPeca(peca, noEmail);
            }
        }

        /// <summary>A mão abre sem decidir nada: o ícone volta ao lugar, sem contar como arremesso; janela e peça ficam onde estavam.</summary>
        internal void PerderAMao()
        {
            if (_icone != null) Voltar(_icone);
            if (_peca != null) Pousar(_peca, _peca.X, _peca.Y);
            _doControle = null;
            LargarNoLugar(); // o botão continua apertado: só pega de novo depois de soltar
        }

        private void LargarNoLugar()
        {
            if (_peca != null) _peca.NaMao = false;
            _icone = null;
            _janela = null;
            _borda = Borda.Nenhuma;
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

        /// <summary>
        /// O que se vê embaixo do ícone. De todas as janelas, só vale a que aparece ali: a coberta não recebe nada, nem que resolvesse.
        /// Uma peça solta é um papel em cima dela: se nela o ícone não faz nada, vale a janela.
        /// </summary>
        /// <returns>Se resolve.</returns>
        private bool AlvoDoUso(Icone icone, out Alvo alvo)
        {
            // A placa vale antes das janelas, mesmo coberta: as de chuva ficam por baixo das outras, e soltar atravessa.
            if (_regras.NaPlaca(icone, out alvo)) return true;
            foreach (var peca in _pecas)
                if (peca.Estado == EstadoDaPeca.Solta && AreaDa(peca).Contem(icone.X, icone.Y) && Tentar(icone, new Alvo(null, peca), ref alvo)) return true;
            var janela = JanelaEm(icone.X, icone.Y);
            if (janela != null && !janela.Modelo.Enfeite)
            {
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

        // Só o que resolve com calma: nunca o que o arremesso ou a combinação fazem.
        private void MarcarDestinos()
        {
            _levarPara.Clear();
            foreach (var janela in _janelas)
            {
                janela.Destino = _icone != null && janela.Aberta && !janela.Modelo.Enfeite && _regras.Resolve(_icone, new Alvo(janela));
                if (janela.Destino) Levar(janela.Id);
            }
            foreach (var peca in _pecas)
            {
                var noEmail = peca.Estado == EstadoDaPeca.NoEmail;
                peca.Destino = _icone != null && (noEmail || peca.Estado == EstadoDaPeca.Solta) && _regras.Resolve(_icone, new Alvo(noEmail ? _email : null, peca));
                if (!peca.Destino) continue;
                if (noEmail) _email.Destino = true;
                Levar(noEmail ? Alvo.Email : Alvo.DaPeca);
            }
            if (_icone != null && _regras.UsoProprio(_icone) is string em) Levar(em);
            // Janela que ninguém vê é marcada no botão dela, na barra.
            foreach (var botao in _barra)
            {
                bool resolve = false, aVista = false;
                foreach (var janela in botao.Janelas)
                {
                    if (!janela.Destino) continue;
                    resolve = true;
                    aVista = aVista || AVista(janela);
                }
                botao.Destino = resolve && !aVista;
            }

            void Levar(string id)
            {
                if (!_levarPara.Contains(id)) _levarPara.Add(id);
            }
        }

        internal void AtualizarMira(double agora)
        {
            EsperarNaBarra(agora);
            var descansava = MiraDescansa;
            Mira = default;
            AlvoDaMira = default;
            MiraServe = MiraDescansa = false;
            MarcarDestinos();
            if (_icone == null)
            {
                _emCima = default;
                return;
            }
            Mira = _mao.Avaliar();
            var serve = AlvoDoUso(_icone, out var alvo);
            var mesmo = alvo.Janela == _emCima.Janela && alvo.Lugar == _emCima.Lugar && alvo.Peca == _emCima.Peca;
            // Depois de aceso, só apaga ao sair do alvo ou ao virar arremesso.
            if (!mesmo || !descansava && Mira.DaMao >= _numeros.Mao.Calmo) _emCimaDesde = agora;
            _emCima = alvo;
            if (Mira.Arremessa) return;
            MiraServe = serve;
            AlvoDaMira = alvo;
            MiraDescansa = serve && agora - _emCimaDesde >= _numeros.Mao.Repouso;
        }

        private static float Entre(float valor, float de, float ate) => Math.Max(de, Math.Min(ate, valor));
    }
}
