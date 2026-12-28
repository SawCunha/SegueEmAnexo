using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>
    /// Um personagem em peças. Trocar de pose liga e desliga peças já carregadas; giro, posição e tamanho chegam com mola.
    /// Não decide nada: mostra o que <see cref="PessoaNaAla"/> diz.
    /// </summary>
    internal sealed class Boneco
    {
        private sealed class Lugar
        {
            public string Nome;
            public int Pai;
            public float X, Y;
            public VisualElement No;
            public VisualElement[] Pecas;
            public int Mostrada; // -1 é nenhuma
            public bool NaHora;  // olhos não usam mola
            public bool Fica;    // é da sala: continua quando a pessoa sai
            public Giro Valor, Velocidade, Desenhado;
            public Matriz Matriz;
        }

        private sealed class PosePronta
        {
            public PoseDaAla Dados;
            public int[] Pecas;
            public Giro[] Alvos;
            public VisualElement Sinal;
        }

        private const float PassoDaMola = 1f / 120f;

        private readonly Lugar[] _lugares;
        private readonly int[] _paisPrimeiro;
        private readonly Giro[] _alvos;
        private readonly Dictionary<string, PosePronta> _poses = new Dictionary<string, PosePronta>();
        private readonly MolaDaAla _mola;
        private readonly SorteioDoEnfeite _sorteio;
        private readonly float _x, _y, _topo, _passoAtras, _fase;
        private readonly bool _respira, _temRodas;
        private readonly int _corpo, _cabeca, _olhos, _pupilas, _boca, _bracoE, _bracoD, _pernas, _rabo, _fogo, _samambaia, _brilho, _encosto;

        private string _nomeDaPose;
        private PosePronta _pose;
        private Vector2 _olho;
        private float _relogio, _pisca, _recuo;
        private bool _presente = true, _primeiraVez = true;

        /// <summary>Onde este boneco desenha a pessoa: na janela da câmera ou andando na mesa. Fora dali, some.</summary>
        public LugarDaPessoa Onde { get; set; } = LugarDaPessoa.NaCamera;
        public VisualElement Raiz { get; }
        /// <summary>Os sinais ficam por cima da sala inteira.</summary>
        public VisualElement Sinais { get; }

        public Boneco(string id, PecasDaAla pecas, DadosDaCamera dados, Pessoa quem, params string[] ficam)
        {
            var esqueleto = pecas.Elenco[id];
            var ficha = dados.Pessoas[quem];
            _mola = dados.Mola;
            _topo = ficha.Topo;
            _passoAtras = dados.Tempos.PassoAtras;
            _respira = quem != Pessoa.Cadeira7;
            _temRodas = quem == Pessoa.SeuTiao || quem == Pessoa.Cadeira7;
            _x = esqueleto.Posicao[0];
            _y = esqueleto.Posicao[1];
            _sorteio = new SorteioDoEnfeite((uint)quem * 7919u + 17u);
            _fase = _sorteio.Entre(0f, 6f);
            _pisca = _sorteio.Entre(1f, 4f);
            Raiz = ImagemDaAla.No(id, false);
            Sinais = ImagemDaAla.No("sinais-" + id, true);

            var ordem = esqueleto.Ordem;
            _lugares = new Lugar[ordem.Count];
            _alvos = new Giro[ordem.Count];
            for (var i = 0; i < _lugares.Length; i++)
            {
                var l = ordem[i];
                var lugar = _lugares[i] = new Lugar
                {
                    Nome = l.Lugar, Pai = ordem.FindIndex(o => o.Lugar == l.Pai), X = l.Pos[0], Y = l.Pos[1], No = ImagemDaAla.No(l.Lugar, true),
                    Pecas = new VisualElement[l.Opcoes.Count], Mostrada = -1, NaHora = l.Lugar == "olhos" || l.Lugar == "pupilas",
                    Fica = Array.IndexOf(ficam, l.Lugar) >= 0, Valor = Giro.Parado
                };
                for (var k = 0; k < lugar.Pecas.Length; k++)
                {
                    lugar.Pecas[k] = ImagemDaAla.Peca(pecas, id, l.Opcoes[k]);
                    lugar.Pecas[k].Aparecer(false);
                    lugar.No.Add(lugar.Pecas[k]);
                }
                Raiz.Add(lugar.No);
            }
            _paisPrimeiro = PaisPrimeiro();
            _corpo = Achar("corpo");
            _cabeca = Achar("cabeca");
            _olhos = Achar("olhos");
            _pupilas = Achar("pupilas");
            _boca = Achar("boca");
            _bracoE = Achar("braco_E");
            _bracoD = Achar("braco_D");
            _pernas = Achar("pernas");
            _rabo = Achar("rabo");
            _fogo = Achar("fogo");
            _samambaia = Achar("samambaia");
            _brilho = Achar("brilho");
            _encosto = Achar("encosto");

            foreach (var par in dados.Poses[quem]) _poses.Add(par.Key, Preparar(par.Value, ordem, pecas));
        }

        public int Achar(string lugar) => Array.FindIndex(_lugares, l => l.Nome == lugar);

        /// <summary>As imagens que escurecem com a sala. Os olhos ficam de fora: no escuro, são eles que aparecem.</summary>
        public IEnumerable<VisualElement> QueEscurecem()
        {
            foreach (var lugar in _lugares)
                if (!lugar.NaHora)
                    foreach (var peca in lugar.Pecas) yield return peca;
            foreach (var sinal in Sinais.Children()) yield return sinal[0];
        }

        /// <summary>Troca a peça de um lugar por fora da pose: a plaquinha do dia, o prato de bolo.</summary>
        public void Trocar(int lugar, int peca) => Mostrar(_lugares[lugar], peca);

        /// <summary>O lugar passa a ser da sala, e continua lá sem a pessoa.</summary>
        public void Deixar(int lugar, bool fica)
        {
            if (_lugares[lugar].Fica == fica) return;
            _lugares[lugar].Fica = fica;
            AparecerOuNao();
        }

        public void Passar(PessoaNaAla p, float dt, bool menosMovimento)
        {
            var presente = p.Lugar == Onde;
            if (presente != _presente)
            {
                _presente = presente;
                AparecerOuNao();
                if (presente) _primeiraVez = true; // entrou agora: já chega na pose, sem mola
            }
            _relogio += dt;
            Posar(p.Pose ?? Ala.Parado);
            var agitado = menosMovimento || p.Imovel ? 0f : 1f;
            for (var i = 0; i < _alvos.Length; i++) _alvos[i] = _pose.Alvos[i];
            if (_pose.Dados.Vira && _cabeca >= 0) _alvos[_cabeca].R = Mathf.Abs(_alvos[_cabeca].R) * p.Olhar.X;
            Mover(p, agitado);
            Olhar(p, dt);
            var primeira = _primeiraVez;
            for (var i = 0; i < _lugares.Length; i++) ChegarPerto(_lugares[i], _alvos[i], dt, menosMovimento, primeira);
            _recuo = primeira ? p.PassosAtras : Mathf.MoveTowards(_recuo, p.PassosAtras, dt * 2f);
            _primeiraVez = false;
            Desenhar(p, menosMovimento);
            Sinalizar(p, menosMovimento);
        }

        // ---------------------------------------------------------------- pose

        private PosePronta Preparar(PoseDaAla pose, List<LugarDoCorpo> ordem, PecasDaAla pecas)
        {
            var pronta = new PosePronta { Dados = pose, Pecas = new int[ordem.Count], Alvos = new Giro[ordem.Count] };
            for (var i = 0; i < ordem.Count; i++)
            {
                var nome = ordem[i].Inicial;
                if (pose.Pecas != null && pose.Pecas.TryGetValue(ordem[i].Lugar, out var trocada)) nome = trocada;
                pronta.Pecas[i] = nome == null ? -1 : ordem[i].Opcoes.IndexOf(nome);
                pronta.Alvos[i] = pose.Giros != null && pose.Giros.TryGetValue(ordem[i].Lugar, out var giro) ? Giro.De(giro) : Giro.Parado;
            }
            if (pose.Sinal != null)
            {
                pronta.Sinal = ImagemDaAla.No("sinal", true);
                pronta.Sinal.Add(ImagemDaAla.Peca(pecas, PecasDaAla.Sala, pose.Sinal.Peca));
                pronta.Sinal.Aparecer(false);
                Sinais.Add(pronta.Sinal);
            }
            return pronta;
        }

        private void Posar(string nome)
        {
            if (ReferenceEquals(nome, _nomeDaPose)) return;
            _pose?.Sinal?.Aparecer(false);
            _nomeDaPose = nome;
            _pose = _poses[nome];
            var encosto = _encosto < 0 ? -1 : _lugares[_encosto].Mostrada;
            for (var i = 0; i < _lugares.Length; i++) Mostrar(_lugares[i], _pose.Pecas[i]);
            if (_encosto >= 0 && encosto >= 0 && encosto != _lugares[_encosto].Mostrada) _lugares[_encosto].Valor.Sx = 0.08f; // a cadeira gira: começa de perfil
        }

        private static void Mostrar(Lugar lugar, int peca)
        {
            if (lugar.Mostrada == peca) return;
            if (lugar.Mostrada >= 0) lugar.Pecas[lugar.Mostrada].Aparecer(false);
            if (peca >= 0) lugar.Pecas[peca].Aparecer(true);
            lugar.Mostrada = peca;
        }

        private void AparecerOuNao()
        {
            foreach (var lugar in _lugares)
            {
                lugar.No.Aparecer(_presente || lugar.Fica);
                lugar.Desenhado.Sx = float.MaxValue; // o tamanho da pose volta no próximo desenho
            }
            Sinais.Aparecer(_presente);
        }

        // ---------------------------------------------------------------- movimento

        // O que se repete por cima da pose. "f" é zero com "Menos movimento" ou quando a pessoa está imóvel.
        private void Mover(PessoaNaAla p, float f)
        {
            var t = p.TempoNaPose;
            var w = _relogio + _fase;
            if (_respira)
            {
                _alvos[_corpo].Sy += 0.008f * f * Mathf.Sin(w * 2.6f);
                _alvos[_cabeca].R += 1.2f * f * Mathf.Sin(w * 1.1f);
            }
            if (_rabo >= 0) _alvos[_rabo].R += 7f * f * Mathf.Sin(w * 1.7f);
            if (_fogo >= 0)
            {
                _alvos[_fogo].Sy *= 1f + 0.13f * f * Mathf.Sin(w * 11f);
                _alvos[_fogo].R += 4f * f * Mathf.Sin(w * 7f);
            }
            switch (_pose.Dados.Mov)
            {
                case MovimentoDaPose.Pula:
                    _alvos[_corpo].Y -= 16f * f * Mathf.Abs(Mathf.Sin(t * 7f));
                    _alvos[_cabeca].R += 3f * f * Mathf.Sin(t * 7f);
                    break;
                case MovimentoDaPose.Treme:
                    _alvos[_corpo >= 0 ? _corpo : _encosto].X += 2.2f * f * Mathf.Sin(_relogio * 34f);
                    break;
                case MovimentoDaPose.Corre:
                    var passo = 26f * f * Mathf.Sin(_relogio * 5.2f);
                    _alvos[_corpo].X += passo;
                    _alvos[_pernas].X += passo;
                    _alvos[_corpo].R += 7f * f * Mathf.Sin(_relogio * 5.2f + 1f);
                    _alvos[_corpo].Y -= 9f * f * Mathf.Abs(Mathf.Sin(_relogio * 10.4f));
                    break;
                case MovimentoDaPose.Cochila:
                    _alvos[_cabeca].R += 4f * f * Mathf.Sin(w * 1.6f);
                    _alvos[_cabeca].Y += 3f * f * Mathf.Sin(w * 1.6f);
                    break;
                case MovimentoDaPose.Mastiga:
                    _alvos[_boca].X += 3.5f * f * Mathf.Sin(w * 5f);
                    _alvos[_boca].R += 5f * f * Mathf.Sin(w * 5f);
                    _alvos[_samambaia].R += 7f * f * Mathf.Sin(w * 5f);
                    break;
                case MovimentoDaPose.Anota:
                    _alvos[_bracoE].R += 3f * f * Mathf.Sin(w * 6f);
                    break;
                case MovimentoDaPose.AnotaRapido:
                    _alvos[_bracoE].R += 6f * f * Mathf.Sin(w * 17f);
                    break;
                case MovimentoDaPose.Acena:
                    _alvos[_bracoE].R += 11f * f * Mathf.Sin(w * 9f);
                    break;
                case MovimentoDaPose.Mostra:
                    _alvos[_bracoE].R += 5f * f * Mathf.Sin(w * 4f);
                    _alvos[_brilho].Sx = _alvos[_brilho].Sy = 1f + 0.25f * f * Mathf.Sin(w * 8f);
                    break;
                case MovimentoDaPose.Puxa:
                    var forca = Mathf.Max(0f, Mathf.Sin(w * 3.4f));
                    _alvos[_bracoE].X += 26f * f * forca;
                    _alvos[_corpo].R += 6f * f * forca;
                    break;
                case MovimentoDaPose.Esquenta:
                    _alvos[_bracoD].R += 2f * f * Mathf.Sin(w * 2f);
                    break;
                case MovimentoDaPose.Concorda:
                    _alvos[_cabeca].Y += 7f * f * Mathf.Abs(Mathf.Sin(t * 7.8f));
                    _alvos[_cabeca].R += 3f * f * Mathf.Sin(t * 7.8f);
                    break;
                case MovimentoDaPose.Digita:
                    _alvos[_bracoE].R += 7f * f * Mathf.Sin(w * 14f);
                    _alvos[_bracoD].R += 4f * f * Mathf.Sin(w * 14f + 2f);
                    break;
            }
        }

        private void Olhar(PessoaNaAla p, float dt)
        {
            var alcance = p.Ficha.Alcance;
            var parte = _primeiraVez ? 1f : Mathf.Min(1f, dt * 16f);
            _olho.x += (p.Olhar.X * alcance[0] - _olho.x) * parte;
            _olho.y += (p.Olhar.Y * alcance[1] - _olho.y) * parte;
            _alvos[_pupilas].X += _olho.x;
            _alvos[_pupilas].Y += _olho.y;

            // Piscar leva 0,12 s. Quem está de olho arregalado, fechado ou imóvel não pisca.
            if (_relogio > _pisca + 0.12f) _pisca = _relogio + _sorteio.Entre(2f, 5.5f);
            var t = p.TempoNaPose;
            var fechado = _relogio >= _pisca && !p.Imovel;
            if (_pose.Dados.Mov == MovimentoDaPose.Pisca) fechado = t > 0.1f && t < 0.24f || t > 0.38f && t < 0.52f;
            var abertos = _pose.Pecas[_olhos] == 0; // a primeira opção é "olhos_base", conferida em teste
            if (!fechado || !abertos || !_respira) return;
            _alvos[_olhos].Sy = 0.12f;
            _alvos[_pupilas].Sy = 0.1f;
        }

        private void ChegarPerto(Lugar lugar, in Giro alvo, float dt, bool calma, bool primeira)
        {
            if (lugar.NaHora || primeira)
            {
                lugar.Valor = alvo;
                lugar.Velocidade = default;
                return;
            }
            var rigidez = calma ? _mola.RigidezCalma : _mola.Rigidez;
            var amortecimento = _mola.Amortecimento;
            var passos = Mathf.Max(1, Mathf.CeilToInt(dt / PassoDaMola));
            var h = dt / passos;
            ref var v = ref lugar.Valor;
            ref var w = ref lugar.Velocidade;
            for (var i = 0; i < passos; i++)
            {
                Mola(ref v.X, ref w.X, alvo.X, rigidez, amortecimento, h);
                Mola(ref v.Y, ref w.Y, alvo.Y, rigidez, amortecimento, h);
                Mola(ref v.R, ref w.R, alvo.R, rigidez, amortecimento, h);
                Mola(ref v.Sx, ref w.Sx, alvo.Sx, rigidez, amortecimento, h);
                Mola(ref v.Sy, ref w.Sy, alvo.Sy, rigidez, amortecimento, h);
            }
        }

        private static void Mola(ref float valor, ref float velocidade, float alvo, float rigidez, float amortecimento, float h)
        {
            velocidade += ((alvo - valor) * rigidez - velocidade * amortecimento) * h;
            valor += velocidade * h;
        }

        // ---------------------------------------------------------------- desenho

        private void Desenhar(PessoaNaAla p, bool menosMovimento)
        {
            var salto = p.Andando && !_temRodas && !menosMovimento ? Mathf.Sin(_relogio * 9f) : 0f;
            var tamanho = 1f - 0.04f * _recuo;
            var pes = Matriz.De(_x + p.Desvio.X, _y + p.Desvio.Y - _passoAtras * _recuo - 6f * Mathf.Abs(salto), 2f * salto, tamanho, tamanho);
            var daSala = Matriz.De(_x, _y, 0f, 1f, 1f);
            foreach (var i in _paisPrimeiro)
            {
                var lugar = _lugares[i];
                ref readonly var v = ref lugar.Valor;
                var local = Matriz.De(lugar.X + v.X, lugar.Y + v.Y, v.R, v.Sx, v.Sy);
                lugar.Matriz = lugar.Pai >= 0 ? _lugares[lugar.Pai].Matriz * local : lugar.Fica ? daSala * local : pes * local;
                if (lugar.Mostrada >= 0 && (_presente || lugar.Fica)) Aplicar(lugar);
            }
        }

        private static void Aplicar(Lugar lugar)
        {
            ref readonly var m = ref lugar.Matriz;
            // A Unity só sabe mover, girar e esticar: o pouco de inclinação que sobra da conta é desprezado.
            var sx = Mathf.Sqrt(m.A * m.A + m.B * m.B);
            var novo = new Giro { X = m.E, Y = m.F, R = Mathf.Atan2(m.B, m.A) * Mathf.Rad2Deg, Sx = sx, Sy = sx < 0.0001f ? 0f : (m.A * m.D - m.B * m.C) / sx };
            ref var antes = ref lugar.Desenhado;
            var no = lugar.No;
            if (Mathf.Abs(novo.X - antes.X) + Mathf.Abs(novo.Y - antes.Y) > 0.05f)
            {
                no.Mover(novo.X, novo.Y);
                antes.X = novo.X;
                antes.Y = novo.Y;
            }
            if (Mathf.Abs(novo.R - antes.R) > 0.03f)
            {
                no.Girar(novo.R);
                antes.R = novo.R;
            }
            if (Mathf.Abs(novo.Sx - antes.Sx) + Mathf.Abs(novo.Sy - antes.Sy) > 0.0005f)
            {
                no.Escalar(novo.Sx, novo.Sy);
                antes.Sx = novo.Sx;
                antes.Sy = novo.Sy;
            }
        }

        private void Sinalizar(PessoaNaAla p, bool menosMovimento)
        {
            var sinal = _pose.Dados.Sinal;
            if (sinal == null) return;
            var t = p.TempoNaPose - sinal.Espera;
            var aparece = _presente && t >= 0f && (sinal.Dura <= 0f || t < sinal.Dura);
            if (!aparece)
            {
                _pose.Sinal.Aparecer(false);
                return;
            }
            var tamanho = menosMovimento ? 1f : Mathf.Min(1f, t / 0.1f) * (sinal.Dura <= 0f && !p.Imovel ? 1f + 0.08f * Mathf.Sin(t * 5f) : 1f);
            _pose.Sinal.Mover(_x + p.Desvio.X + sinal.X, Mathf.Max(_y - _topo + sinal.Y, 62f));
            _pose.Sinal.Escalar(tamanho, tamanho);
        }

        // O filho pode vir antes do pai no desenho, como o cabelo de trás. Na conta, o pai vem sempre antes.
        private int[] PaisPrimeiro()
        {
            var ordem = new List<int>();
            while (ordem.Count < _lugares.Length)
            {
                var antes = ordem.Count;
                for (var i = 0; i < _lugares.Length; i++)
                    if (!ordem.Contains(i) && (_lugares[i].Pai < 0 || ordem.Contains(_lugares[i].Pai))) ordem.Add(i);
                if (ordem.Count == antes) throw new InvalidOperationException("Ala/pecas.json: um lugar é pai de si mesmo.");
            }
            return ordem.ToArray();
        }
    }
}
