using System;
using System.Collections.Generic;

namespace SegueEmAnexo.Testes
{
    /// <summary>Joga como uma pessoa: só mexe o ponteiro e aperta teclas. Guarda tudo o que fez, para repetir em outra taxa de quadros.</summary>
    internal sealed class Jogador
    {
        public readonly struct Gesto
        {
            public readonly double Tempo;
            public readonly float X, Y;
            public readonly bool Apertado, Tecla;

            public Gesto(double tempo, float x, float y, bool apertado, bool tecla)
            {
                Tempo = tempo;
                X = x;
                Y = y;
                Apertado = apertado;
                Tecla = tecla;
            }
        }

        private const float Quadro = 1f / 120;
        public readonly Sexta Sexta;
        public readonly List<Acontecimento> Diario = new List<Acontecimento>();
        public readonly List<Gesto> Gestos = new List<Gesto>();
        /// <summary>Falso em quem joga milhares de sextas sem repetir nenhuma: os gestos não se guardam.</summary>
        public bool GuardaGestos = true;
        /// <summary>Letras por segundo, enquanto faltar texto. Zero: não escreve.</summary>
        public float Escreve;
        /// <summary>Continua apertando depois do texto pronto, o que reescreve os buracos.</summary>
        public bool Reescreve;
        public Action AoPassar;
        private float _letra, _x = 960, _y = 1000;
        private bool _apertado;

        public Jogador(Sexta sexta) => Sexta = sexta;

        public Icone Icone(string id) => Sexta.Mesa.Icone(id);
        public Peca Peca(int final) => PecaDe(Sexta, final);
        public Caos Caos(string id) => CaosDe(Sexta, id);

        public static Peca PecaDe(Sexta sexta, int final)
        {
            foreach (var peca in sexta.Mesa.Pecas)
                if (peca.Final.Id == final) return peca;
            return null;
        }

        public static Caos CaosDe(Sexta sexta, string id)
        {
            foreach (var caos in sexta.TodosOsCaos)
                if (caos.Id == id) return caos;
            return null;
        }

        public void UmQuadro()
        {
            Mandar(new Gesto(Sexta.Agora, _x, _y, _apertado, false));
            _letra += Escreve * Quadro;
            if (_letra >= 1)
            {
                _letra -= 1;
                if (Reescreve || Sexta.Email.PorEscrever > 0) Tecla();
            }
            Sexta.Passar(Quadro);
            Diario.AddRange(Sexta.Acontecimentos);
            AoPassar?.Invoke();
        }

        public void Tecla() => Mandar(new Gesto(Sexta.Agora, 0, 0, false, true));

        private void Mandar(Gesto gesto)
        {
            if (GuardaGestos) Gestos.Add(gesto);
            Enviar(Sexta, gesto);
        }

        public static void Enviar(Sexta sexta, Gesto gesto)
        {
            if (gesto.Tecla) sexta.Tecla(gesto.Tempo);
            else sexta.Ponteiro(gesto.Tempo, gesto.X, gesto.Y, gesto.Apertado);
        }

        public void Passar(double segundos)
        {
            for (var i = Math.Round(segundos / Quadro); i > 0 && !Sexta.Acabou; i--) UmQuadro();
        }

        public void PassarAte(double hora)
        {
            while (Sexta.Hora < hora && !Sexta.Acabou) UmQuadro();
        }

        public void PassarAte(Func<bool> pronto, double limite = 60)
        {
            for (var i = limite / Quadro; i > 0 && !pronto() && !Sexta.Acabou; i--) UmQuadro();
            if (!pronto()) throw new TimeoutException($"Não aconteceu em {limite} s.");
        }

        /// <summary>Escreve o texto todo, como quem sabe digitar.</summary>
        public void EscreverTudo()
        {
            Escreve = 20;
            PassarAte(() => Sexta.Email.PorEscrever == 0);
            Escreve = 0;
        }

        public void Apertar(float x, float y)
        {
            (_x, _y) = (x, y);
            UmQuadro();
            _apertado = true;
            UmQuadro();
        }

        public void Soltar()
        {
            _apertado = false;
            UmQuadro();
        }

        /// <summary>Leva o ponteiro em linha reta.</summary>
        public void Levar(float x, float y, float segundos)
        {
            var quadros = Math.Max(1, (int)Math.Round(segundos / Quadro));
            float dx = (x - _x) / quadros, dy = (y - _y) / quadros;
            for (var i = 0; i < quadros && !Sexta.Acabou; i++)
            {
                _x += dx;
                _y += dy;
                UmQuadro();
            }
        }

        public void Clicar(float x, float y)
        {
            Apertar(x, y);
            Soltar();
        }

        public void PegarIcone(string id)
        {
            var icone = Icone(id);
            PassarAte(() => icone.Estado == EstadoDoIcone.EmCasa);
            Apertar(icone.X, icone.Y);
        }

        /// <summary>Pega, leva com calma, espera a mão parar e solta.</summary>
        public void Usar(string icone, float x, float y)
        {
            PegarIcone(icone);
            Levar(x, y, 0.35f);
            Passar(0.4); // 0,08 s da média e 0,25 s de calma, com folga
            Soltar();
        }

        public void Usar(string icone, string janela)
        {
            var (x, y) = AVista(Aberta(janela));
            Usar(icone, x, y);
        }

        /// <summary>Um ponto em que a janela aparece. Se está toda coberta, tira de cima quem a cobre, como uma pessoa faria.</summary>
        public (float x, float y) AVista(JanelaDaMesa janela)
        {
            for (var vez = 0; vez < 14; vez++)
            {
                if (RoboDaSexta.PontoAVista(Sexta.Mesa, janela, out var x, out var y)) return (x, y);
                // Primeiro o botão dela na barra, que a traz para a frente; depois, puxar de cima quem ainda cobrir.
                var botao = RoboDaSexta.BotaoDe(Sexta.Mesa, janela);
                if (botao != null && Sexta.Mesa.Ativa?.Modelo != janela.Modelo)
                {
                    Clicar(botao.Area.CentroX, botao.Area.CentroY);
                    continue;
                }
                if (!RoboDaSexta.PontoDoTitulo(Sexta.Mesa, janela, out var deX, out var deY, out var ateX, out var ateY)) break;
                Apertar(deX, deY);
                Levar(ateX, ateY, 0.2f);
                Soltar();
            }
            if (Sexta.Acabou || !janela.Aberta || Sexta.Atualizacao != null && Sexta.Atualizacao.Aberta) throw new TimeoutException($"\"{janela.Id}\" sumiu no meio do gesto.");
            throw new InvalidOperationException($"\"{janela.Id}\" continua coberta.");
        }

        /// <summary>Um puxão rápido na direção do ponto, e solta no meio do movimento.</summary>
        public void Arremessar(string icone, float x, float y, float rapidez = 2500)
        {
            PegarIcone(icone);
            float dx = x - _x, dy = y - _y, distancia = (float)Math.Sqrt(dx * dx + dy * dy), anda = rapidez * 0.1f / distancia;
            Levar(_x + dx * anda, _y + dy * anda, 0.1f);
            Soltar();
            var voando = Icone(icone);
            PassarAte(() => voando.Estado != EstadoDoIcone.Voando);
        }

        /// <param name="alvo">Uma janela aberta ou um lugar.</param>
        public void Arremessar(string icone, string alvo)
        {
            var lugar = Sexta.Dados.Numeros.Lugares.Find(l => l.Id == alvo);
            var (x, y) = lugar != null ? (lugar.Area.CentroX, lugar.Area.CentroY) : AVista(Aberta(alvo));
            Arremessar(icone, x, y);
        }

        public void LevarPeca(int final, float x, float y)
        {
            // Um ícone voltando para casa passa por cima de tudo, e a mão o pegaria no lugar da peça: espera passar.
            PassarAte(() => TodosEmCasa());
            var area = Sexta.Mesa.AreaDa(Peca(final));
            Apertar(area.CentroX, area.CentroY);
            Levar(x, y, 0.35f);
            Soltar();
        }

        private bool TodosEmCasa()
        {
            foreach (var icone in Sexta.Mesa.Icones)
                if (icone.Estado != EstadoDoIcone.EmCasa) return false;
            return true;
        }

        public void PorPecaNoEmail(int final)
        {
            var (x, y) = AVista(Aberta("email"));
            LevarPeca(final, x, y);
        }

        /// <summary>A da frente com este id.</summary>
        public JanelaDaMesa Aberta(string id)
        {
            for (var i = Sexta.Mesa.Ordem.Count - 1; i >= 0; i--)
                if (Sexta.Mesa.Ordem[i].NaTela && Sexta.Mesa.Ordem[i].Id == id) return Sexta.Mesa.Ordem[i];
            throw new InvalidOperationException($"\"{id}\" não está aberta.");
        }

        /// <summary>Resolve o que estiver aberto, um por vez, menos o fogo que se pedir para deixar.</summary>
        /// <returns>Falso se não havia nada a fazer.</returns>
        /// <param name="acaso">Se vier, escolhe um caos qualquer, em vez de começar pelo fogo.</param>
        public bool ResolverUm(Func<JanelaDaMesa, bool> deixaQueimar = null, Sorteio acaso = null)
        {
            if (acaso != null && Sexta.CaosAbertos > 0)
            {
                var qual = acaso.Inteiro(1, Sexta.CaosAbertos);
                foreach (var caos in Sexta.TodosOsCaos)
                {
                    if (!caos.Aberto || --qual > 0) continue;
                    if (caos.Dados.Familia == "fogo") break;
                    Resolver(caos);
                    return true;
                }
            }
            foreach (var janela in Sexta.Mesa.Janelas)
            {
                if (!janela.EmChamas || deixaQueimar != null && deixaQueimar(janela)) continue;
                var (x, y) = AVista(janela);
                Usar("antivirus", x, y);
                return true;
            }
            foreach (var caos in Sexta.TodosOsCaos)
            {
                if (!caos.Aberto || caos.Dados.Familia == "fogo") continue;
                Resolver(caos);
                return true;
            }
            return false;
        }

        /// <summary>Solta o ícone certo no lugar certo.</summary>
        public void Resolver(Caos caos)
        {
            var uso = caos.Dados.Resolve[0];
            if (uso.Em != Alvo.DaPeca) Usar(uso.Icone, uso.Em);
            else
            {
                var peca = Peca(caos.Final.Id);
                var area = Sexta.Mesa.AreaDa(peca);
                var (x, y) = peca.Estado == EstadoDaPeca.NoEmail ? AVista(Aberta("email")) : (area.CentroX, area.CentroY);
                Usar(uso.Icone, x, y);
            }
        }

        /// <summary>Cuida de tudo até esta hora, olhando a mesa uma vez por segundo.</summary>
        public void Cuidar(double ate)
        {
            while (Sexta.Hora < ate && !Sexta.Acabou)
                if (!ResolverUm()) Passar(1);
        }
    }
}
