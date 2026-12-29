using System;
using System.Collections.Generic;

namespace SegueEmAnexo
{
    /// <summary>
    /// Joga uma sexta mexendo só o ponteiro e o teclado, um quadro por vez, para as demonstrações e os testes. Cuida de um problema a cada
    /// tantos segundos, como o robô de camera-e-atualizacao.md. Não serve de jogador bom.
    /// </summary>
    public sealed class RoboDaSexta
    {
        private readonly struct Ponto
        {
            public readonly float X, Y;
            public readonly bool Apertado;

            public Ponto(float x, float y, bool apertado)
            {
                X = x;
                Y = y;
                Apertado = apertado;
            }
        }

        private readonly Sexta _sexta;
        private readonly Queue<Ponto> _gesto = new Queue<Ponto>();
        private float _x = 960, _y = 1000, _letra, _quadro;
        private double _proxima = 5;

        public RoboDaSexta(Sexta sexta) => _sexta = sexta;

        /// <summary>O final que ele procura. Zero: nenhum.</summary>
        public int Final { get; set; }
        /// <summary>Falso: deixa os caos abertos, e a barra enche.</summary>
        public bool Cuida { get; set; } = true;
        /// <summary>De quantos em quantos segundos ele age.</summary>
        public double ACada { get; set; } = 3;
        /// <summary>Letras por segundo.</summary>
        public float Escreve { get; set; } = 5;

        /// <summary>Manda os comandos deste quadro. Chame antes de cada <see cref="Sexta.Passar"/>, com o mesmo tempo.</summary>
        public void Quadro(float segundos)
        {
            if (_sexta.Pausada || _sexta.Acabou) return;
            _quadro = segundos;
            if (_gesto.Count == 0 && _sexta.Hora >= _proxima && (_sexta.Atualizacao == null || !_sexta.Atualizacao.Aberta))
            {
                _proxima = _sexta.Hora + ACada;
                Agir();
            }
            var apertado = false;
            if (_gesto.Count > 0)
            {
                var ponto = _gesto.Dequeue();
                (_x, _y, apertado) = (ponto.X, ponto.Y, ponto.Apertado);
            }
            _sexta.Ponteiro(_x, _y, apertado);
            _letra += Escreve * segundos;
            if (_letra < 1) return;
            _letra -= 1;
            if (_sexta.Email.PorEscrever > 0 || _sexta.Atualizacao != null && _sexta.Atualizacao.Aberta) _sexta.Tecla();
        }

        private void Agir()
        {
            if (Final > 0 && !_sexta.TeveReprise && BuscarOFinal()) return;
            if (Cuida) Resolver();
        }

        private bool BuscarOFinal()
        {
            Peca peca = null;
            foreach (var p in _sexta.Mesa.Pecas)
                if (p.Final.Id == Final) peca = p;
            var receita = peca.Final.Combinacao[0];
            switch (peca.Estado)
            {
                case EstadoDaPeca.Nenhuma when _sexta.Email.PorEscrever == 0 && _sexta.Hora < _sexta.Dados.Numeros.Sexta.LimiteDaCombinacao:
                case EstadoDaPeca.Saindo when !Janela(peca.Final.Peca.SaiDe).EmChamas:
                    Arremessar(receita.Icone, receita.Alvo);
                    return true;
                case EstadoDaPeca.Saindo:
                    return true; // a janela precisa continuar queimando até a peça sair
                case EstadoDaPeca.Solta when peca.Enterrada || NoCaminho() != null:
                    return false; // primeiro, o que não deixa pegar a peça nem chegar ao e-mail
                case EstadoDaPeca.Solta when _sexta.Email.Buracos == 0:
                    Arremessar("antivirus", "email");
                    return true;
                case EstadoDaPeca.Solta:
                    var daPeca = _sexta.Mesa.AreaDa(peca);
                    var email = Janela("email").Area;
                    Arrastar(daPeca.CentroX, daPeca.CentroY, email.CentroX, email.CentroY, 0.35f);
                    return true;
                default:
                    return false;
            }
        }

        private void Resolver()
        {
            if (NoCaminho() is Caos antes)
            {
                Resolver(antes);
                return;
            }
            foreach (var janela in _sexta.Mesa.Janelas)
            {
                if (!janela.EmChamas) continue;
                Usar("antivirus", janela.Area.CentroX, janela.Area.CentroY);
                return;
            }
            foreach (var caos in _sexta.TodosOsCaos)
            {
                if (!caos.Aberto || caos.Dados.Familia == "fogo") continue;
                Resolver(caos);
                return;
            }
        }

        private void Resolver(Caos caos)
        {
            var uso = caos.Dados.Resolve[0];
            var area = uso.Em != "peca" ? Janela(uso.Em).Area : AreaDaPeca(caos.Final);
            Usar(uso.Icone, area.CentroX, area.CentroY);
        }

        /// <summary>Os navios que levam o e-mail embora e os crachás em cima da peça, ou null: vêm antes de tudo.</summary>
        private Caos NoCaminho()
        {
            Caos achado = null;
            foreach (var caos in _sexta.TodosOsCaos)
                if (caos.Aberto && (caos.Dados.Familia == "empurra" || caos.Dados.Efeito == "esconde-peca")) achado ??= caos;
            return achado;
        }

        private Area AreaDaPeca(DadosDoFinal final)
        {
            foreach (var p in _sexta.Mesa.Pecas)
                if (p.Final == final && p.Estado == EstadoDaPeca.Solta) return _sexta.Mesa.AreaDa(p);
            return Janela("email").Area;
        }

        private JanelaDaMesa Janela(string id)
        {
            for (var i = _sexta.Mesa.Ordem.Count - 1; i >= 0; i--)
                if (_sexta.Mesa.Ordem[i].Aberta && _sexta.Mesa.Ordem[i].Id == id) return _sexta.Mesa.Ordem[i];
            throw new InvalidOperationException($"\"{id}\" não está aberta.");
        }

        /// <summary>Leva com calma, espera a mão parar e solta.</summary>
        private void Usar(string icone, float x, float y)
        {
            var i = _sexta.Mesa.Icone(icone);
            if (i.Estado == EstadoDoIcone.EmCasa) Arrastar(i.X, i.Y, x, y, 0.35f);
        }

        /// <summary>Um puxão rápido na direção do alvo, solto no meio do movimento.</summary>
        /// <param name="janela">Ou um lugar, como o relógio.</param>
        public void Arremessar(string icone, string janela)
        {
            var i = _sexta.Mesa.Icone(icone);
            if (i.Estado != EstadoDoIcone.EmCasa) return;
            var area = _sexta.Dados.Numeros.Lugares.Find(l => l.Id == janela)?.Area ?? Janela(janela).Area;
            float dx = area.CentroX - i.X, dy = area.CentroY - i.Y, anda = 250f / (float)Math.Sqrt(dx * dx + dy * dy);
            Arrastar(i.X, i.Y, i.X + dx * anda, i.Y + dy * anda, 0.1f, false);
        }

        private void Arrastar(float deX, float deY, float x, float y, float segundos, bool para = true)
        {
            _gesto.Enqueue(new Ponto(deX, deY, false));
            _gesto.Enqueue(new Ponto(deX, deY, true));
            var quadros = Math.Max(2, (int)Math.Round(segundos / Math.Max(_quadro, 0.001f)));
            for (var q = 1; q <= quadros; q++) _gesto.Enqueue(new Ponto(deX + (x - deX) * q / quadros, deY + (y - deY) * q / quadros, true));
            // 0,08 s da média e 0,25 s de calma, com folga: antes disso, soltar ainda arremessa.
            for (var q = para ? (int)Math.Ceiling(0.4f / _quadro) : 0; q > 0; q--) _gesto.Enqueue(new Ponto(x, y, true));
            _gesto.Enqueue(new Ponto(x, y, false));
        }
    }
}
