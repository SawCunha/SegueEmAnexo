using System;

namespace SegueEmAnexo
{
    // O que se mexe sozinho: ícones no ar e janelas dançando.
    public sealed partial class Mesa
    {
        private const float Respiro = 8; // entre a janela que dança e um alvo da doca
        private readonly float _freio;
        private bool _dancando;
        private double _compasso;

        /// <summary>Com "Menos movimento", a valsa toca e trava igual, mas as janelas ficam paradas.</summary>
        public bool SemDanca { get; set; }

        /// <summary>Quantos caos fazem as janelas dançar agora.</summary>
        internal int Dancas;

        private void Arremessar(Icone icone, in Soltura soltura)
        {
            var voo = _numeros.Voo;
            var vezes = voo.Impulso;
            var rapidez = soltura.Rapidez * vezes;
            if (rapidez > voo.VelocidadeMaxima) vezes *= voo.VelocidadeMaxima / rapidez;
            icone.VelocidadeX = soltura.VelocidadeX * vezes;
            icone.VelocidadeY = soltura.VelocidadeY * vezes;
            icone.Estado = EstadoDoIcone.Voando;
            icone.Tempo = 0;
            icone.Quicou = false;
            _regras.Arremessou(icone);
        }

        private static void Voltar(Icone icone)
        {
            icone.Estado = EstadoDoIcone.Voltando;
            icone.Tempo = 0;
            icone.DeX = icone.X;
            icone.DeY = icone.Y;
        }

        internal void PassarIcones(float dt)
        {
            PassarGuardadas(dt);
            foreach (var icone in _icones)
            {
                icone.XAntes = icone.X;
                icone.YAntes = icone.Y;
                switch (icone.Estado)
                {
                    case EstadoDoIcone.Voando:
                        Voar(icone, dt);
                        break;
                    case EstadoDoIcone.Ricochete:
                        icone.Por(icone.X + icone.VelocidadeX * dt, icone.Y + icone.VelocidadeY * dt);
                        if ((icone.Tempo += dt) >= _numeros.Voo.Ricochete) Voltar(icone);
                        break;
                    case EstadoDoIcone.Voltando:
                        icone.Tempo += dt;
                        var falta = 1 - Math.Min(1, icone.Tempo / _numeros.Voo.Volta);
                        falta *= falta;
                        icone.Por(icone.CasaX + (icone.DeX - icone.CasaX) * falta, icone.CasaY + (icone.DeY - icone.CasaY) * falta);
                        if (falta <= 0) icone.Estado = EstadoDoIcone.EmCasa;
                        break;
                }
            }
        }

        // Um passo na velocidade máxima anda 38 pixels, menos que o ícone: ele não atravessa nem a bateria.
        private void Voar(Icone icone, float dt)
        {
            var voo = _numeros.Voo;
            float x = icone.X + icone.VelocidadeX * dt, y = icone.Y + icone.VelocidadeY * dt;
            float vx = icone.VelocidadeX, vy = icone.VelocidadeY;
            var quicou = Quicar(ref x, ref vx, _numeros.Mesa.Largura) | Quicar(ref y, ref vy, _numeros.Mesa.Altura);
            icone.Por(x, y);
            icone.VelocidadeX = vx;
            icone.VelocidadeY = vy;
            if (quicou)
            {
                icone.Quicou = true;
                _regras.Quicou(icone);
            }
            if (PrimeiroQueReage(icone, out var alvo))
            {
                icone.VelocidadeX *= -voo.Rebate;
                icone.VelocidadeY *= -voo.Rebate;
                icone.Tempo = 0;
                icone.Estado = EstadoDoIcone.Ricochete;
                _regras.Bateu(icone, alvo);
                return;
            }
            icone.VelocidadeX *= _freio;
            icone.VelocidadeY *= _freio;
            icone.Tempo += dt;
            var rapidez2 = icone.VelocidadeX * icone.VelocidadeX + icone.VelocidadeY * icone.VelocidadeY;
            if (icone.Tempo < voo.DuracaoMaxima && rapidez2 > voo.VelocidadeMinima * voo.VelocidadeMinima) return;
            _regras.Errou(icone);
            Voltar(icone);
        }

        private bool Quicar(ref float pos, ref float velocidade, float limite)
        {
            var raio = _numeros.Voo.Raio;
            if (pos >= raio && pos <= limite - raio) return false;
            // Só é quique se ia para fora: o ícone pode ter saído da mão já na borda.
            var paraFora = pos < raio ? velocidade < 0 : velocidade > 0;
            pos = Entre(pos, raio, limite - raio);
            if (paraFora) velocidade *= -_numeros.Voo.Quique;
            return paraFora;
        }

        private bool PrimeiroQueReage(Icone icone, out Alvo alvo)
        {
            var raio = _numeros.Voo.Raio;
            foreach (var lugar in _numeros.Lugares)
            {
                alvo = new Alvo(lugar);
                if (lugar.Area.Encosta(icone.X, icone.Y, raio) && _regras.Reage(icone, alvo)) return true;
            }
            for (var i = _ordem.Count - 1; i >= 0; i--)
            {
                var janela = _ordem[i];
                alvo = new Alvo(janela);
                if (janela.NaTela && !janela.Modelo.Enfeite && janela.Area.Encosta(icone.X, icone.Y, raio) && _regras.Reage(icone, alvo) && AVista(janela, icone.X, icone.Y)) return true;
            }
            alvo = default;
            return false;
        }

        /// <summary>O ponto da janela mais perto do ícone aparece? Ela só leva a pancada onde se vê; coberta ali, o ícone segue voando.</summary>
        private bool AVista(JanelaDaMesa janela, float x, float y)
        {
            const float dentro = 0.01f; // a borda de lá já é o lado de fora
            var a = janela.Area;
            return JanelaEm(Entre(x, a.X, a.X + a.Largura - dentro), Entre(y, a.Y, a.Y + a.Altura - dentro)) == janela;
        }

        /// <summary>Quantos caos empurram janelas agora.</summary>
        internal int Empurroes;

        /// <summary>Sem ninguém empurrando, as janelas voltam para onde estavam.</summary>
        internal void Desempurrar(float dt)
        {
            if (Empurroes > 0) return;
            var anda = _numeros.Mesa.VoltaDoEmpurrao * dt;
            foreach (var janela in _janelas)
            {
                if (janela.EmpurraoX != 0) janela.EmpurraoX -= Entre(janela.EmpurraoX, -anda, anda);
                if (janela.EmpurraoY != 0) janela.EmpurraoY -= Entre(janela.EmpurraoY, -anda, anda);
            }
        }

        /// <summary>Tira um ícone guardado do lugar dele, só um pouco.</summary>
        internal static void ForaDeCasa(Icone icone, float x, float y)
        {
            if (icone.Estado == EstadoDoIcone.EmCasa) icone.Por(icone.CasaX + x, icone.CasaY + y);
        }

        internal void RecolherIcones()
        {
            foreach (var icone in _icones) ForaDeCasa(icone, 0, 0);
        }

        /// <summary>O vento leva tudo que está solto um pouco para a direita, longe da faixa dos ícones.</summary>
        internal void Soprar(float forca)
        {
            foreach (var janela in _janelas)
                if (!janela.Modelo.Fixa && janela.Modelo.Copias == 1 && !janela.Maximizada) janela.SoproX = forca;
        }

        /// <summary>O vento parou: cada janela fica onde está agora.</summary>
        internal void AssentarSopro()
        {
            foreach (var janela in _janelas)
            {
                if (janela.SoproX == 0) continue;
                janela.X += janela.SoproX;
                janela.SoproX = 0;
                Caber(janela);
            }
        }

        /// <summary>As janelas dançam em par: vizinhas de lista giram em sentidos opostos.</summary>
        internal void Dancar(float dt)
        {
            var d = _numeros.Danca;
            var toca = Dancas > 0 && !SemDanca;
            if (!toca && !_dancando) return;
            _dancando = false;
            _compasso += d.VoltasPorSegundo * dt * Math.PI * 2;
            float cos = (float)Math.Cos(_compasso), sen = (float)Math.Sin(_compasso);
            for (var i = 0; i < _janelas.Length; i++)
            {
                var janela = _janelas[i];
                if (janela.Modelo.Copias > 1 || janela.Modelo.Fixa || janela.Modelo.Enfeite || janela.Maximizada) continue;
                janela.Embalo = janela.NaTela ? Entre(janela.Embalo + (toca && janela != _janela ? dt : -dt) / d.Entrada, 0, 1) : 0;
                janela.BalancoX = janela.BalancoY = 0;
                if (janela.Embalo <= 0) continue;
                _dancando = true;
                var p = PercursoDa(janela);
                janela.BalancoX = janela.Embalo * (p.X + p.LadoX * cos - janela.X);
                janela.BalancoY = janela.Embalo * (p.Y + p.LadoY * (i % 2 == 0 ? sen : -sen) - janela.Y);
            }
        }

        private struct Percurso
        {
            /// <summary>O meio da volta, e quanto ela anda para cada lado.</summary>
            public float X, Y, LadoX, LadoY;
        }

        // A volta inteira cabe na área livre: perto da borda, o meio dela se afasta, e o passo só encolhe se não houver espaço.
        // Quem foi arrastada para fora da área não é puxada de volta.
        private Percurso PercursoDa(JanelaDaMesa janela)
        {
            var m = _numeros.Mesa;
            float x = janela.X, y = janela.Y, largura = janela.Largura, altura = janela.Altura;
            float deX = Math.Min(0, x), ateX = Math.Max(m.Largura - largura, x), deY = Math.Min(m.JanelaDeY, y), ateY = Math.Max(m.Chao - altura, y);
            var p = Encaixar(janela, deX, ateX, deY, ateY);
            foreach (var alvo in _janelas)
            {
                if (!alvo.Modelo.Fixa) continue;
                float esquerda = alvo.X - Respiro, direita = alvo.X + alvo.Modelo.Largura + Respiro, cima = alvo.Y - Respiro, baixo = alvo.Y + alvo.Modelo.Altura + Respiro;
                if (p.X + p.LadoX + largura <= esquerda || p.X - p.LadoX >= direita || p.Y + p.LadoY + altura <= cima || p.Y - p.LadoY >= baixo) continue;
                // Passaria por cima de um alvo da doca: a volta fica do lado em que a janela já está. Se já o cobre, foi a pessoa que quis.
                if (y + altura <= cima) ateY = Math.Min(ateY, cima - altura);
                else if (x >= direita) deX = Math.Max(deX, direita);
                else if (x + largura <= esquerda) ateX = Math.Min(ateX, esquerda - largura);
                else continue;
                p = Encaixar(janela, deX, ateX, deY, ateY);
            }
            return p;
        }

        private Percurso Encaixar(JanelaDaMesa janela, float deX, float ateX, float deY, float ateY)
        {
            var d = _numeros.Danca;
            var p = new Percurso { LadoX = Math.Min(d.Amplitude, (ateX - deX) / 2), LadoY = Math.Min(d.Amplitude * d.Achatada, (ateY - deY) / 2) };
            p.X = Entre(janela.X, deX + p.LadoX, ateX - p.LadoX);
            p.Y = Entre(janela.Y, deY + p.LadoY, ateY - p.LadoY);
            return p;
        }
    }
}
