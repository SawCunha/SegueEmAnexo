using System;

namespace SegueEmAnexo
{
    /// <summary>Uma palavra do texto, com a pontuação dela.</summary>
    public struct Palavra
    {
        public string Texto;
        /// <summary>Quantas letras já estão na tela. Numa queimada, as que já foram reescritas.</summary>
        public int Letras;
        /// <summary>É um buraco, até ser toda reescrita.</summary>
        public bool Queimada;
        /// <summary>O número da peça que está neste buraco, ou -1.</summary>
        public int Peca;

        public bool Viva => !Queimada && Letras == Texto.Length;
        public bool Livre => Queimada && Peca < 0;
    }

    /// <summary>
    /// O e-mail: um texto pronto que aparece letra por letra, queima, abre buraco e recebe peças.
    /// Quem escreve só diz "mais uma letra": nenhuma tecla chega aqui.
    /// </summary>
    public sealed class Email
    {
        /// <summary>A palavra que o fogo nunca leva.</summary>
        public const string Protegida = "ok";

        private readonly Palavra[] _palavras;
        private readonly int[] _entrada; // por peça: a ordem em que entrou, ou 0
        private readonly int _protegida;
        private int _ultimaEntrada;

        public Email(string texto, int pecas)
        {
            var partes = texto.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            _palavras = new Palavra[partes.Length];
            for (var i = 0; i < partes.Length; i++) _palavras[i] = new Palavra { Texto = partes[i], Peca = -1 };
            _protegida = Array.FindIndex(partes, p => p.TrimEnd('.', ',') == Protegida);
            _entrada = new int[pecas];
        }

        public int Quantas => _palavras.Length;
        public ref readonly Palavra this[int palavra] => ref _palavras[palavra];
        /// <summary>Sobe a cada mudança: a tela só refaz o texto quando este número muda.</summary>
        public int Versao { get; private set; }
        /// <summary>O fogo quis a última palavra, e o jogo a guardou.</summary>
        public bool Poupou { get; private set; }

        public int Vivas => Contar(p => p.Viva);
        /// <summary>Palavras queimadas onde ainda cabe uma peça.</summary>
        public int Buracos => Contar(p => p.Livre);
        public int PorEscrever => Contar(p => !p.Queimada && p.Letras < p.Texto.Length);

        /// <summary>Onde cai a próxima letra: primeiro o texto que falta, depois os buracos vazios. -1 quando não falta nada.</summary>
        public int Proxima
        {
            get
            {
                for (var i = 0; i < _palavras.Length; i++)
                    if (!_palavras[i].Queimada && _palavras[i].Letras < _palavras[i].Texto.Length) return i;
                for (var i = 0; i < _palavras.Length; i++)
                    if (_palavras[i].Livre) return i;
                return -1;
            }
        }

        /// <summary>Põe a próxima letra.</summary>
        /// <param name="completou">A palavra que ficou inteira com ela, ou -1.</param>
        internal bool Escrever(out int completou)
        {
            completou = -1;
            var i = Proxima;
            if (i < 0) return false;
            Versao++;
            if (++_palavras[i].Letras < _palavras[i].Texto.Length) return true;
            _palavras[i].Queimada = false;
            completou = i;
            return true;
        }

        /// <summary>Some uma palavra já escrita, sorteada.</summary>
        /// <returns>Qual, ou -1 se não havia.</returns>
        internal int Queimar(Sorteio sorteio)
        {
            var podem = 0;
            for (var i = 0; i < _palavras.Length; i++)
                if (i != _protegida && _palavras[i].Viva) podem++;
            if (podem == 0)
            {
                Poupou |= _protegida >= 0 && _palavras[_protegida].Viva;
                return -1;
            }
            var qual = sorteio.Inteiro(1, podem);
            for (var i = 0; i < _palavras.Length; i++)
            {
                if (i == _protegida || !_palavras[i].Viva || --qual > 0) continue;
                _palavras[i].Queimada = true;
                _palavras[i].Letras = 0;
                Versao++;
                return i;
            }
            return -1;
        }

        /// <summary>Cola de volta uma palavra queimada: a do primeiro buraco livre.</summary>
        /// <returns>Qual, ou -1 se não havia.</returns>
        internal int Colar()
        {
            for (var i = 0; i < _palavras.Length; i++)
            {
                if (!_palavras[i].Livre) continue;
                _palavras[i].Queimada = false;
                _palavras[i].Letras = _palavras[i].Texto.Length;
                Versao++;
                return i;
            }
            return -1;
        }

        /// <summary>A peça ocupa o maior buraco livre: palavras queimadas uma ao lado da outra. No empate, o primeiro.</summary>
        internal bool Por(int peca)
        {
            int melhor = 0, tamanho = 0;
            for (var i = 0; i < _palavras.Length; i++)
            {
                var n = 0;
                while (i + n < _palavras.Length && _palavras[i + n].Livre) n++;
                if (n > tamanho)
                {
                    melhor = i;
                    tamanho = n;
                }
                i += n;
            }
            if (tamanho == 0) return false;
            for (var i = melhor; i < melhor + tamanho; i++)
            {
                _palavras[i].Peca = peca;
                _palavras[i].Letras = 0;
            }
            _entrada[peca] = ++_ultimaEntrada;
            Versao++;
            return true;
        }

        /// <summary>A peça foi embora e deixou o buraco.</summary>
        internal void Tirar(int peca)
        {
            for (var i = 0; i < _palavras.Length; i++)
                if (_palavras[i].Peca == peca) _palavras[i].Peca = -1;
            _entrada[peca] = 0;
            Versao++;
        }

        /// <summary>Quantas palavras tem o buraco que a peça ocupa.</summary>
        public int EspacoDa(int peca)
        {
            var espaco = 0;
            foreach (var palavra in _palavras)
                if (palavra.Peca == peca) espaco++;
            return espaco;
        }

        /// <summary>O assunto do e-mail: a peça que ocupa mais espaço; no empate, a que entrou por último. -1 sem peça.</summary>
        public int Vencedora()
        {
            int vencedora = -1, maior = 0;
            for (var peca = 0; peca < _entrada.Length; peca++)
            {
                var espaco = EspacoDa(peca);
                if (espaco == 0 || espaco < maior || espaco == maior && _entrada[peca] < _entrada[vencedora]) continue;
                vencedora = peca;
                maior = espaco;
            }
            return vencedora;
        }

        private int Contar(Predicate<Palavra> qual)
        {
            var n = 0;
            foreach (var palavra in _palavras)
                if (qual(palavra)) n++;
            return n;
        }
    }
}
