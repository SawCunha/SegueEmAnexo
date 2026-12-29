using System;
using System.Collections.Generic;

namespace SegueEmAnexo
{
    /// <summary>O nome de cada família no JSON e a classe dela. Família nova entra aqui, à mão.</summary>
    internal static class Familias
    {
        private sealed class Familia
        {
            /// <summary>Null: prevista nos dados, ainda sem código.</summary>
            public Func<DadosDoCaos, DadosDoFinal, Bancada, Caos> Criar;
            /// <summary>O que falta nos dados para ela funcionar, ou null.</summary>
            public Func<DadosDoCaos, Numeros, string> Falta;
        }

        private static readonly IReadOnlyDictionary<string, Familia> Todas = new Dictionary<string, Familia>
        {
            ["fogo"] = new Familia
            {
                Criar = (d, f, b) => new CaosDeFogo(d, f, b),
                Falta = (d, n) => d.Foco == null ? "falta \"foco\"" : null
            },
            ["multiplica"] = new Familia
            {
                Criar = (d, f, b) => new CaosQueMultiplica(d, f, b),
                Falta = (d, n) => d.Janela == null || n.Janela(d.Janela) == null ? "falta \"janela\""
                    : d.Comeca < 1 || d.PorClique < 1 && d.Segundos <= 0 || d.Teto < d.Comeca ? "confira \"comeca\", \"porClique\", \"segundos\" e \"teto\""
                    : d.Teto > n.Janela(d.Janela).Copias ? $"o teto passa das cópias de \"{d.Janela}\""
                    : d.Espaco != null && d.Espaco.Length != 4 ? "\"espaco\" pede x, y, largura e altura" : EfeitoErrado(d, CaosQueMultiplica.Offline)
            },
            ["midia"] = new Familia
            {
                Criar = (d, f, b) => new CaosDeMidia(d, f, b),
                Falta = (d, n) => d.Janela == null ? "falta \"janela\"" : d.Som == null ? "falta \"som\"" : EfeitoErrado(d, CaosDeMidia.Danca, CaosDeMidia.Barulho)
            },
            ["chuva"] = new Familia
            {
                Criar = (d, f, b) => new CaosDeChuva(d, f, b),
                Falta = (d, n) => d.Teto < 1 || d.PorSegundo <= 0 ? "confira \"teto\" e \"porSegundo\"" : EfeitoErrado(d, CaosDeChuva.EscondePeca)
            },
            ["chefe"] = new Familia
            {
                Criar = (d, f, b) => new CaosDoChefe(d, f, b),
                Falta = (d, n) => d.Segundos <= 0 ? "falta \"segundos\"" : d.AbreODia ? "mexe na peça, então pede \"abreODia\": false" : null
            },
            ["cresce"] = new Familia
            {
                Criar = (d, f, b) => new CaosQueCresce(d, f, b),
                Falta = (d, n) => d.Janela == null ? "falta \"janela\"" : d.Segundos <= 0 ? "falta \"segundos\""
                    : d.Espaco?.Length != 4 ? "\"espaco\" pede x, y, largura e altura"
                    : d.Efeito == null ? "falta \"efeito\"" : EfeitoErrado(d, CaosQueCresce.Tampa, CaosQueCresce.Empurra)
            },
            ["empurra"] = new Familia
            {
                Criar = (d, f, b) => new CaosQueEmpurra(d, f, b),
                Falta = (d, n) => d.Janela == null ? "falta \"janela\"" : d.PorSegundo <= 0 ? "falta \"porSegundo\"" : null
            },
            // A ajuda da Cidinha, para o Com RH.
            ["briga"] = new Familia(),
            ["assina"] = new Familia()
        };

        private static string EfeitoErrado(DadosDoCaos dados, params string[] podem) =>
            dados.Efeito == null || Array.IndexOf(podem, dados.Efeito) >= 0 ? null : $"o efeito \"{dados.Efeito}\" não existe";

        public static bool Existe(string nome) => nome != null && Todas.ContainsKey(nome);
        public static bool Pronta(string nome) => Existe(nome) && Todas[nome].Criar != null;
        public static string OQueFalta(DadosDoCaos dados, Numeros numeros) => Todas[dados.Familia].Falta(dados, numeros);
        public static Caos Criar(DadosDoCaos dados, DadosDoFinal final, Bancada bancada) => Todas[dados.Familia].Criar(dados, final, bancada);
    }

    /// <summary>Uma janela pega fogo. O fogo é um só: aberto por outro final, ele só ganha mais um foco.</summary>
    internal sealed class CaosDeFogo : Caos
    {
        public CaosDeFogo(DadosDoCaos dados, DadosDoFinal final, Bancada bancada) : base(dados, final, bancada) { }

        public override int Quantidade => B.Fogo.Quantas;
        internal override bool Serve(string icone, in Alvo alvo) => alvo.Janela != null && alvo.Janela.EmChamas && base.Serve(icone, alvo);

        private protected override bool AoAbrir()
        {
            var novo = !B.Fogo.Aceso;
            B.Fogo.Incendiar(B.Mesa.Janela(Dados.Foco));
            return novo;
        }

        internal override void Resolver(in Alvo alvo)
        {
            B.Fogo.Apagar(alvo.Janela);
            if (!B.Fogo.Aceso) Fechar();
        }
    }

    /// <summary>Avisos que se multiplicam: clicar para fechar um abre outro. Com "segundos", cada um também abre mais um sozinho, de tempos em tempos.</summary>
    internal sealed class CaosQueMultiplica : Caos
    {
        /// <summary>Com todos na tela, os colegas ficam offline.</summary>
        public const string Offline = "offline";

        private int _abertas;
        private float _relogio;

        public CaosQueMultiplica(DadosDoCaos dados, DadosDoFinal final, Bancada bancada) : base(dados, final, bancada) { }

        public override int Quantidade => _abertas;
        internal override bool DeixaAAlaOffline => Dados.Efeito == Offline && _abertas >= Dados.Teto;

        private protected override void AoPassar(float dt)
        {
            if (Dados.Segundos <= 0 || (_relogio += dt) < Dados.Segundos) return;
            _relogio = 0;
            AbrirMais(_abertas);
        }

        private protected override bool AoAbrir()
        {
            _relogio = 0;
            AbrirMais(Dados.Comeca);
            return true;
        }

        internal override void Clicou(JanelaDaMesa janela)
        {
            if (janela.Id == Dados.Janela) AbrirMais(Dados.PorClique);
        }

        private void AbrirMais(int quantas)
        {
            var email = B.Mesa.Janela(Alvo.Email).NoLugar;
            var espaco = Dados.Espaco;
            foreach (var janela in B.Mesa.TodasAsJanelas)
            {
                if (quantas == 0 || _abertas >= Dados.Teto) return;
                if (janela.Id != Dados.Janela || janela.Aberta) continue;
                if (espaco != null)
                {
                    janela.X = (float)B.Sorteio.Entre(espaco[0], espaco[0] + espaco[2] - janela.Modelo.Largura);
                    janela.Y = (float)B.Sorteio.Entre(espaco[1], espaco[1] + espaco[3] - janela.Modelo.Altura);
                }
                else
                {
                    // Em volta e por cima do texto.
                    janela.X = (float)B.Sorteio.Entre(email.X - 60, email.X + email.Largura - 260);
                    janela.Y = (float)B.Sorteio.Entre(email.Y + 50, email.Y + email.Altura - janela.Modelo.Altura);
                    // O e-mail vai a qualquer lugar; o aviso, só até onde se clica nele, e fora da faixa dos ícones.
                    var mesa = B.Numeros.Mesa;
                    janela.X = Math.Max(mesa.JanelaDeX, Math.Min(mesa.Largura - janela.Modelo.Largura, janela.X));
                    janela.Y = Math.Max(mesa.JanelaDeY, Math.Min(mesa.Chao - janela.Modelo.Altura, janela.Y));
                }
                B.Mesa.Abrir(janela);
                B.Diario.Contar(Aconteceu.JanelaAbriu, alvo: janela.Id, caos: Id, x: janela.Area.CentroX, y: janela.Area.CentroY);
                _abertas++;
                quantas--;
            }
        }

        private protected override void AoFechar()
        {
            foreach (var janela in B.Mesa.TodasAsJanelas)
                if (janela.Id == Dados.Janela) B.Mesa.Fechar(janela);
            _abertas = 0;
        }
    }

    /// <summary>Alguém toca por cima de tudo, numa janela própria. Pode fazer as outras dançar.</summary>
    internal sealed class CaosDeMidia : Caos
    {
        /// <summary>Barulho: os avisos de perigo se perdem nele.</summary>
        public const string Danca = "danca", Barulho = "barulho";

        public CaosDeMidia(DadosDoCaos dados, DadosDoFinal final, Bancada bancada) : base(dados, final, bancada) { }

        internal override bool AbafaOsAvisos => Dados.Efeito == Barulho;

        private protected override bool AoAbrir()
        {
            B.Mesa.Abrir(B.Mesa.Janela(Dados.Janela));
            if (Dados.Efeito == Danca) B.Mesa.Dancas++;
            return true;
        }

        private protected override void AoFechar()
        {
            B.Mesa.Fechar(B.Mesa.Janela(Dados.Janela));
            if (Dados.Efeito == Danca) B.Mesa.Dancas--;
        }
    }

    /// <summary>Coisas caem em cima do texto. Com a pilha cheia, não dá mais para escrever; ou, com "esconde-peca", não dá para pegar a peça.</summary>
    internal sealed class CaosDeChuva : Caos
    {
        public const string EscondePeca = "esconde-peca";

        private readonly Peca _peca; // a que ele esconde, ou null
        private float _caidas;

        public CaosDeChuva(DadosDoCaos dados, DadosDoFinal final, Bancada bancada) : base(dados, final, bancada)
        {
            if (dados.Efeito == EscondePeca) _peca = bancada.PecaDo(final);
        }

        public override int Quantidade => (int)_caidas;
        public override float Andamento => _caidas / Dados.Teto;
        internal override bool ImpedeDeEscrever => _peca == null && _caidas >= Dados.Teto;

        private protected override bool AoAbrir()
        {
            _caidas = 0;
            return true;
        }

        private protected override void AoPassar(float dt)
        {
            _caidas = Math.Min(Dados.Teto, _caidas + Dados.PorSegundo * dt);
            if (_peca != null) _peca.Enterrada = _caidas >= Dados.Teto;
        }

        private protected override void AoFechar()
        {
            if (_peca != null) _peca.Enterrada = false;
        }
    }

    /// <summary>O cursor do chefe puxa a peça, esteja ela solta ou já no e-mail, até alguém prendê-la. Com "volta", ela não fica presa: ele só se afasta, por esse tempo na primeira vez e pelo dobro a cada outra.</summary>
    internal sealed class CaosDoChefe : Caos
    {
        private readonly Peca _peca;
        private float _puxao, _longe;
        private int _afastado; // quantas vezes

        public CaosDoChefe(DadosDoCaos dados, DadosDoFinal final, Bancada bancada) : base(dados, final, bancada) => _peca = bancada.PecaDo(final);

        public override float Andamento => _puxao;
        internal override bool PodeAbrir => base.PodeAbrir && !_peca.Presa;
        internal override bool Serve(string icone, in Alvo alvo) => alvo.Peca == _peca && base.Serve(icone, alvo);

        private protected override bool AoAbrir()
        {
            _puxao = _longe = 0;
            return true;
        }

        internal override void Esperar(float dt)
        {
            if (_longe <= 0 || (_longe -= dt) > 0) return;
            if (_peca.Estado == EstadoDaPeca.Solta || _peca.Estado == EstadoDaPeca.NoEmail) Abrir();
        }

        private protected override void AoPassar(float dt)
        {
            if (_peca.Estado == EstadoDaPeca.Saindo) return;
            _puxao += dt / Dados.Segundos;
            if (_puxao >= 1) B.Perder(_peca);
        }

        internal override void Resolver(in Alvo alvo)
        {
            if (Dados.Volta > 0)
            {
                Fechar();
                // Cada vez mais longe: ficar espantando o chefe não serve para baixar a barra.
                _longe = Dados.Volta * (1 << Math.Min(_afastado++, 6));
                return;
            }
            _peca.Presa = true;
            // O que faltava para ele levar.
            B.Diario.Contar(Aconteceu.PecaPresa, alvo: _peca.Id, caos: Id, valor: (1 - _puxao) * Dados.Segundos);
            Fechar();
        }
    }
}
