namespace SegueEmAnexo
{
    // O que cada ícone faz em cada lugar, a combinação, a peça, o déjà vu e o sorteio do dia.
    public sealed partial class Sexta
    {
        private readonly bool[][] _feitos; // por final, os arremessos da combinação que já aconteceram
        private readonly ArremessoCerto _dica;
        private int _furos; // palavras que a fumaça ainda vai levar, quando houver texto

        /// <summary>O final de que a sexta deu pista, ou null. O que pisca é o ícone da combinação dele.</summary>
        public DadosDoFinal PistaDe { get; private set; }
        /// <summary>Na primeira sexta, até o minuto 1 ou o primeiro arremesso: o ícone e o alvo que piscam. Null no resto.</summary>
        public ArremessoCerto Dica => Arremessos == 0 && Hora < _numeros.Sexta.FimDaDica ? _dica : null;
        /// <summary>O ícone que pisca agora, pela dica ou pela pista. Null se nenhum.</summary>
        public string IconePiscando => PistaDe != null ? PistaDe.Combinacao[0].Icone : Dica?.Icone;

        /// <summary>Este ícone pisca e nenhum caos aberto o pede: é para arremessar, e a tela não fala em uso.</summary>
        public bool SoDaDica(string icone)
        {
            if (icone != IconePiscando) return false;
            foreach (var caos in _caos)
            {
                if (!caos.Aberto) continue;
                foreach (var uso in caos.Dados.Resolve)
                    if (uso.Icone == icone) return false;
            }
            return true;
        }

        // ---------------------------------------------------------------- a mesa pergunta e conta

        bool IRegrasDaMesa.Reage(Icone icone, in Alvo alvo)
        {
            foreach (var peca in _pecas)
                foreach (var arremesso in peca.Final.Combinacao)
                    if (arremesso.Icone == icone.Id && alvo.Eh(arremesso.Alvo)) return true;
            foreach (var efeito in icone.Modelo.Arremesso)
                if (alvo.Eh(efeito.Em)) return true;
            return false;
        }

        bool IRegrasDaMesa.Serve(Icone icone, in Alvo alvo) => QuemResolve(icone, alvo) != null || FazSozinho(icone, alvo);

        bool IRegrasDaMesa.NaPlaca(Icone icone, out Alvo alvo)
        {
            foreach (var caos in _caos)
            {
                var daPlaca = AlvoDaPlaca(caos, out var area);
                if (!daPlaca.Existe || !area.Contem(icone.X, icone.Y) || !caos.Serve(icone.Id, daPlaca)) continue;
                alvo = daPlaca;
                return true;
            }
            alvo = default;
            return false;
        }

        bool IRegrasDaMesa.Resolve(Icone icone, in Alvo alvo) => QuemResolve(icone, alvo) != null;

        string IRegrasDaMesa.UsoProprio(Icone icone) => UsoProprio(icone);

        void IRegrasDaMesa.Pegou(Icone icone) => Contar(Aconteceu.Pegou, icone);
        void IRegrasDaMesa.Quicou(Icone icone) => Contar(Aconteceu.Quicou, icone);
        void IRegrasDaMesa.Errou(Icone icone) => Contar(Aconteceu.Errou, icone);

        void IRegrasDaMesa.Usou(Icone icone, in Alvo alvo, bool serve)
        {
            if (!serve) Contar(Aconteceu.NaoServiu, icone, alvo);
            else if (QuemResolve(icone, alvo) is Caos caos)
            {
                caos.Resolver(alvo);
                Resolvidos++;
                _travamento.Aliviar();
                _diario.Contar(Aconteceu.Resolveu, icone.Id, alvo.Id, caos.Id, 0, icone.X, icone.Y);
            }
            else if (icone.Modelo.Uso.Efeito == EfeitoDoIcone.Cola) Colar(icone, alvo);
            else
            {
                _distracao = _numeros.Sexta.Distracao;
                _intervalo = _numeros.Sexta.Intervalo;
                Contar(Aconteceu.Distraiu, icone, alvo);
            }
        }

        void IRegrasDaMesa.Arremessou(Icone icone)
        {
            Arremessos++;
            Contar(Aconteceu.Arremessou, icone);
        }

        void IRegrasDaMesa.Bateu(Icone icone, in Alvo alvo)
        {
            Acertos++;
            _ultimoAcerto = Hora;
            Contar(Aconteceu.Acertou, icone, alvo, icone.Quicou ? 1 : 0);
            foreach (var peca in _pecas)
                for (var i = 0; i < peca.Final.Combinacao.Count; i++)
                {
                    var arremesso = peca.Final.Combinacao[i];
                    if (arremesso.Icone == icone.Id && alvo.Eh(arremesso.Alvo)) Combinar(peca, i, icone, alvo);
                }
            foreach (var efeito in icone.Modelo.Arremesso)
                if (alvo.Eh(efeito.Em)) Estragar(efeito, alvo);
        }

        /// <summary>A última janela em que se clicou para fechar sem resolver, para a tela responder nela.</summary>
        public JanelaDaMesa FechouEmVao { get; private set; }

        void IRegrasDaMesa.Clicou(JanelaDaMesa janela)
        {
            var antes = _diario.Lista.Count;
            Caos volta = null;
            foreach (var caos in _caos)
            {
                if (!caos.Aberto) continue;
                caos.Clicou(janela);
                if (caos is CaosQueMultiplica && caos.Dados.Janela == janela.Id) volta = caos;
            }
            var cheio = _diario.Lista.Count == antes;
            if (cheio) _diario.Contar(Aconteceu.CliqueInutil, alvo: janela.Id, x: Mesa.PonteiroX, y: Mesa.PonteiroY);
            if (volta == null) return;
            FechouEmVao = janela;
            _diario.Contar(Aconteceu.FechouEmVao, alvo: janela.Id, caos: volta.Id, valor: cheio ? 1 : 0, x: Mesa.PonteiroX, y: Mesa.PonteiroY);
        }

        void IRegrasDaMesa.SoltouPeca(Peca peca, bool noEmail)
        {
            if (!noEmail) return;
            if (!Email.Por(peca.Indice))
            {
                Contar(Aconteceu.FaltaBuraco, peca);
                return;
            }
            Contar(Aconteceu.PecaNoEmail, peca);
            peca.Estado = EstadoDaPeca.NoEmail;
        }

        private void Contar(Aconteceu tipo, Icone icone, in Alvo alvo = default, float valor = 0) => _diario.Contar(tipo, icone.Id, alvo.Id, null, valor, icone.X, icone.Y);

        private void Contar(Aconteceu tipo, Peca peca)
        {
            var area = peca.Estado == EstadoDaPeca.NoEmail ? Mesa.Janela(Alvo.Email).Area : Mesa.AreaDa(peca);
            _diario.Contar(tipo, alvo: peca.Id, valor: peca.Final.Id, x: area.CentroX, y: area.CentroY);
        }

        private Caos QuemResolve(Icone icone, in Alvo alvo)
        {
            // Solto na placa de um, é o dela, mesmo que outro aceite o mesmo ícone no mesmo alvo.
            if (alvo.Caos != null && alvo.Caos.Aberto && alvo.Caos.Serve(icone.Id, alvo)) return alvo.Caos;
            foreach (var caos in _caos)
                if (caos.Aberto && caos.Serve(icone.Id, alvo)) return caos;
            return null;
        }

        // O uso que não depende de caos nenhum.
        private bool FazSozinho(Icone icone, in Alvo alvo) => UsoProprio(icone) is string em && alvo.Eh(em);

        private string UsoProprio(Icone icone)
        {
            var uso = icone.Modelo.Uso;
            return uso != null && (uso.Efeito == EfeitoDoIcone.Cola ? Email.Buracos > 0 : EsperaDoJogo <= 0 && !AlaOffline) ? uso.Em : null;
        }

        private void Estragar(EfeitoNoAlvo efeito, in Alvo alvo)
        {
            switch (efeito.Efeito)
            {
                case EfeitoDoIcone.ApagaPalavras:
                    _fogo.ComerPalavras(efeito.Quantas);
                    break;
                case EfeitoDoIcone.EspalhaFogo:
                    _fogo.Espalhar(alvo.Janela);
                    break;
                case EfeitoDoIcone.Digita:
                    Esfarelar(efeito);
                    break;
                case EfeitoDoIcone.Grita:
                    QuemGrita = efeito.Quem[_enfeite.Inteiro(0, efeito.Quem.Count - 1)];
                    _diario.Contar(Aconteceu.Gritou, alvo: QuemGrita);
                    break;
            }
        }

        // ---------------------------------------------------------------- combinação e peça

        private void Combinar(Peca peca, int qual, Icone icone, in Alvo alvo)
        {
            // Com a peça a caminho, o arremesso só acende o fogo de novo, e isso vale a qualquer hora.
            if (peca.Estado == EstadoDaPeca.Saindo)
            {
                foreach (var caos in _caos)
                    if (caos.Final == peca.Final && caos.Dados.Foco == peca.Final.Peca.SaiDe) caos.Abrir();
                return;
            }
            if (peca.Estado != EstadoDaPeca.Nenhuma) return;
            var final = peca.Final;
            if (Hora > _numeros.Sexta.LimiteDaCombinacao)
            {
                _diario.Contar(Aconteceu.TardeDemais, icone.Id, alvo.Id, null, final.Id, icone.X, icone.Y);
                return;
            }
            var feitos = _feitos[peca.Indice];
            feitos[qual] = true;
            foreach (var feito in feitos)
                if (!feito) return;
            if (_contexto.Vistos.Contains(final.Id))
            {
                System.Array.Clear(feitos, 0, feitos.Length);
                TeveReprise = true;
                _fimDaFalha = Hora + _numeros.Sexta.Falha;
                _diario.Contar(Aconteceu.Reprise, icone.Id, peca.Id, null, final.Id, icone.X, icone.Y);
                DarPista();
                return;
            }
            peca.Estado = EstadoDaPeca.Saindo;
            peca.SaindoHa = peca.NoFogoHa = 0;
            peca.Presa = false;
            _diario.Contar(Aconteceu.Combinou, icone.Id, alvo.Id, null, final.Id, icone.X, icone.Y);
            foreach (var caos in _caos)
                if (caos.Final == final) caos.Abrir();
            _furos += final.FuraEmail;
            FurarOEmail();
            if (final.Peca.Demora <= 0) Sair(peca);
        }

        // Sem nada escrito, a fumaça espera a primeira palavra.
        private void FurarOEmail()
        {
            while (_furos > 0 && _fogo.ComerPalavras(1) > 0) _furos--;
        }

        private void PassarPecas()
        {
            foreach (var peca in _pecas)
            {
                var dados = peca.Final.Peca;
                if (peca.Estado == EstadoDaPeca.Saindo)
                {
                    if (!Mesa.Janela(dados.SaiDe).EmChamas) continue; // apagou antes: ela para no meio do caminho
                    peca.SaindoHa += Passo;
                    if (peca.SaindoHa >= dados.Demora) Sair(peca);
                }
                else if (peca.Estado == EstadoDaPeca.Solta && dados.QueimaEm > 0 && !peca.NaMao && EmCimaDoFogo(peca))
                {
                    peca.NoFogoHa += Passo;
                    if (peca.NoFogoHa >= dados.QueimaEm) PerderPeca(peca);
                }
            }
        }

        private bool EmCimaDoFogo(Peca peca)
        {
            var area = Mesa.AreaDa(peca);
            foreach (var janela in Mesa.TodasAsJanelas)
                if (janela.EmChamas && janela.Area.Contem(area.CentroX, area.CentroY)) return true;
            return false;
        }

        private void Sair(Peca peca)
        {
            var janela = OndeFica(peca.Final.Peca.SaiDe);
            float largura = _numeros.Mesa.PecaLargura, altura = _numeros.Mesa.PecaAltura;
            // A que queima nasce no meio da janela, dentro do fogo. A outra, logo acima, sem tampar o alvo.
            if (peca.Final.Peca.QueimaEm > 0) Mesa.Pousar(peca, janela.CentroX - largura / 2, janela.CentroY - altura / 2);
            else Mesa.Pousar(peca, janela.X, janela.Y - altura - 8);
            peca.Estado = EstadoDaPeca.Solta;
            Contar(Aconteceu.PecaSaiu, peca);
        }

        // Até o minuto 8, refazer a combinação traz outra.
        private void PerderPeca(Peca peca)
        {
            Contar(Aconteceu.PecaPerdida, peca);
            Mesa.LargarPeca(peca);
            if (peca.Estado == EstadoDaPeca.NoEmail) Email.Tirar(peca.Indice);
            peca.Estado = EstadoDaPeca.Nenhuma;
            var feitos = _feitos[peca.Indice];
            System.Array.Clear(feitos, 0, feitos.Length);
            foreach (var caos in _caos)
                if (caos is CaosDoChefe && caos.Final == peca.Final) caos.Fechar();
        }

        // ---------------------------------------------------------------- pista e sorteio

        private void DarPista()
        {
            if (PistaDe != null) return; // uma por sexta
            PistaDe = SortearUmQueFalta();
            if (PistaDe != null) _diario.Contar(Aconteceu.DeuPista, PistaDe.Combinacao[0].Icone, valor: PistaDe.Id);
        }

        /// <summary>Um final ainda não visto, de preferência sem pista. Null se não falta nenhum.</summary>
        private DadosDoFinal SortearUmQueFalta()
        {
            for (var volta = 0; volta < 2; volta++)
            {
                var podem = 0;
                foreach (var peca in _pecas)
                    if (Falta(peca.Final, volta)) podem++;
                if (podem == 0) continue;
                var qual = _sorteio.Inteiro(1, podem);
                foreach (var peca in _pecas)
                    if (Falta(peca.Final, volta) && --qual == 0) return peca.Final;
            }
            return null;

            bool Falta(DadosDoFinal final, int volta) => !_contexto.Vistos.Contains(final.Id) && (volta == 1 || !_contexto.ComPista.Contains(final.Id));
        }

        /// <summary>Um caos dos finais que faltam e que ainda não apareceu hoje; depois, um dos já vistos; por último, qualquer um que esteja fechado.</summary>
        private Caos SortearCaosDoDia()
        {
            for (var volta = 0; volta < 3; volta++)
            {
                var podem = 0;
                foreach (var caos in _caos)
                    if (PodeAbrirODia(caos, volta)) podem++;
                if (podem == 0) continue;
                var qual = _sorteio.Inteiro(1, podem);
                foreach (var caos in _caos)
                    if (PodeAbrirODia(caos, volta) && --qual == 0) return caos;
            }
            return null;
        }

        private bool PodeAbrirODia(Caos caos, int volta)
        {
            if (!caos.Dados.AbreODia || !caos.PodeAbrir || caos is CaosDeFogo && _fogo.Aceso) return false;
            return volta == 2 || !caos.JaAbriu && _contexto.Vistos.Contains(caos.Final.Id) == (volta == 1);
        }
    }
}
