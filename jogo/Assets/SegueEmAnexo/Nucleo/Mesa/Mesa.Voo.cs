using System;

namespace SegueEmAnexo
{
    // O que se mexe sozinho: ícones no ar e janelas dançando.
    public sealed partial class Mesa
    {
        private readonly float _freio;
        private float _danca;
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
                        var casa = icone.Modelo.Casa;
                        icone.Por(casa[0] + (icone.DeX - casa[0]) * falta, casa[1] + (icone.DeY - casa[1]) * falta);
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
                if (janela.Aberta && janela.Area.Encosta(icone.X, icone.Y, raio) && _regras.Reage(icone, alvo)) return true;
            }
            alvo = default;
            return false;
        }

        /// <summary>As janelas dançam em par: vizinhas de lista giram em sentidos opostos.</summary>
        internal void Dancar(float dt)
        {
            var d = _numeros.Danca;
            if (Dancas == 0 && _danca <= 0) return;
            _danca = Entre(_danca + (Dancas > 0 ? dt : -dt) / d.Entrada, 0, 1);
            _compasso += d.VoltasPorSegundo * dt * Math.PI * 2;
            var amplitude = SemDanca ? 0 : d.Amplitude * _danca;
            float x = (float)Math.Cos(_compasso) * amplitude, y = (float)Math.Sin(_compasso) * amplitude * d.Achatada;
            for (var i = 0; i < _janelas.Length; i++)
            {
                if (_janelas[i].Modelo.Copias > 1 || _janelas[i].Modelo.Fixa) continue;
                _janelas[i].BalancoX = x;
                _janelas[i].BalancoY = i % 2 == 0 ? y : -y;
            }
        }
    }
}
