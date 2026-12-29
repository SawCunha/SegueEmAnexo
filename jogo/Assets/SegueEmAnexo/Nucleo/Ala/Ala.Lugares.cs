using System;

namespace SegueEmAnexo
{
    // Onde cada um está, para onde olha e como fica a sala.
    public sealed partial class Ala
    {
        // Quanto passa da borda, para sair inteiro.
        private const float Folga = 160f;
        private const float LarguraDaCena = 1220f;

        private static readonly Pessoa[] QuemRecua = { Pessoa.Minino, Pessoa.Toezim, Pessoa.Cidinha, Pessoa.Mimosa, Pessoa.SeuTiao };

        private ReacaoDaAla FinalEmCena()
        {
            foreach (var causa in _causas)
                if (causa.Ativa && causa.Reacao.Quando >= MotivoDaAla.Final9) return causa.Reacao;
            return null;
        }

        private LugarDaPessoa Destino(Pessoa quem, SituacaoDaAla s, ReacaoDaAla final)
        {
            if (s.NaMesa(quem) || final?.NaMesa != null && final.NaMesa.Contains(quem)) return LugarDaPessoa.NaMesa;
            bool aparece;
            if (final?.Presentes != null) aparece = final.Presentes.Contains(quem);
            else if (final?.Saem != null && final.Saem.Contains(quem)) aparece = false;
            else aparece = quem switch
            {
                Pessoa.SeuTiao => !s.TiaoFoiEmbora,
                Pessoa.Cidinha => s.Modo == Modo.ComRh,
                Pessoa.Mimosa => !s.MimosaPasseando && (s.SamambaiaChamou || s.Hora >= _dados.Tempos.HoraDaMimosa),
                Pessoa.SeuGeraldao => s.ChefePuxando,
                _ => true
            };
            return aparece ? LugarDaPessoa.NaCamera : LugarDaPessoa.Fora;
        }

        private void Levar(PessoaNaAla p, SituacaoDaAla s, float dt)
        {
            var final = FinalEmCena();
            var feriado = final?.Quando == MotivoDaAla.Final9;
            if (feriado && !_feriado) _inicioDoFeriado = _comecou ? _agora : _agora - _dados.Tempos.Feriado;
            _feriado = feriado;
            var tempo = feriado ? (float)(_agora - _inicioDoFeriado) : 0f;

            var destino = Destino(p.Quem, s, final);
            if (!_comecou)
            {
                p.Lugar = destino; // a sexta abre com todos já no lugar
                p.Caminho = 0f;
            }
            else if (destino == LugarDaPessoa.NaCamera)
            {
                if (p.Lugar != LugarDaPessoa.NaCamera)
                {
                    p.Lugar = LugarDaPessoa.NaCamera;
                    p.Saida = DistanciaDaBorda(p, p.Ficha.Borda);
                    p.Caminho = p.Ficha.NaoAnda ? 0f : 1f;
                }
                else p.Caminho = Math.Max(0f, p.Caminho - dt / _dados.Tempos.Andar);
            }
            else if (p.Lugar != LugarDaPessoa.NaCamera || p.Ficha.NaoAnda) p.Lugar = destino;
            else if (!feriado || tempo >= EsperaNaFila(final, p))
            {
                // No feriado todos saem para o mesmo lado, e o último passa pela borda no fim do tempo.
                if (p.Caminho <= 0f) p.Saida = DistanciaDaBorda(p, feriado ? BordaDaCamera.Esquerda : p.Ficha.Borda);
                p.Caminho += dt / (feriado ? _dados.Tempos.Feriado - UltimaEspera(final) : _dados.Tempos.Andar);
                if (p.Caminho >= 0.9999f)
                {
                    p.Caminho = 0f;
                    p.Lugar = destino;
                }
            }
            p.Andando = p.Lugar == LugarDaPessoa.NaCamera && p.Caminho > 0f;
            if (final?.Quando != MotivoDaAla.Final24) p.PassosAtras = 0;
            var y = 0f;
            var x = p.Andando ? p.Saida * p.Caminho : 0f;
            if (feriado && p.Quem == Pessoa.Cadeira7 && p.Lugar == LugarDaPessoa.NaCamera)
            {
                var inicio = UltimaEspera(final);
                var parte = Math.Min(1f, Math.Max(0f, (tempo - inicio) / (_dados.Tempos.Feriado - inicio)));
                parte = parte * parte * (3f - 2f * parte);
                x = _dados.Tempos.Encosta[0] * parte;
                y = _dados.Tempos.Encosta[1] * parte;
            }
            p.Desvio = new PontoDaAla(x, y);
        }

        private static float DistanciaDaBorda(PessoaNaAla p, BordaDaCamera borda) =>
            borda == BordaDaCamera.Esquerda ? -(p.Ficha.Olhos[0] + Folga) : LarguraDaCena - p.Ficha.Olhos[0] + Folga;

        private float EsperaNaFila(ReacaoDaAla final, PessoaNaAla p) => Math.Max(final.Saem.IndexOf(p.Quem) * _dados.Tempos.Fila, p.Ficha.Atraso);

        private float UltimaEspera(ReacaoDaAla final) => EsperaNaFila(final, this[final.Saem[final.Saem.Count - 1]]);

        /// <summary>A cada pergunta do final 24, recua quem recuou menos.</summary>
        private void DarUmPassoAtras()
        {
            if (FinalEmCena()?.Quando != MotivoDaAla.Final24) return;
            PessoaNaAla escolhido = null;
            foreach (var quem in QuemRecua)
                if (this[quem].Lugar == LugarDaPessoa.NaCamera && (escolhido == null || this[quem].PassosAtras < escolhido.PassosAtras)) escolhido = this[quem];
            if (escolhido != null) escolhido.PassosAtras++;
        }

        // ---------------------------------------------------------------- olhos

        private PontoDaAla ParaOndeOlha(PessoaNaAla p, SituacaoDaAla s)
        {
            if (p.Lugar != LugarDaPessoa.NaCamera) return default;
            if (p.Andando)
            {
                var saindo = Destino(p.Quem, s, FinalEmCena()) != LugarDaPessoa.NaCamera;
                return new PontoDaAla(p.Saida > 0f == saindo ? 1f : -1f, 0f);
            }
            var pose = _dados.Poses[p.Quem][p.Pose];
            var fase = _faseDe[(int)p.Quem];
            var olhar = (p.Puxa ? fase?.OlharDeQuemPuxa : fase?.Olhar) ?? pose.Olhar;
            if (olhar == null) return pose.Direcao == null ? default : new PontoDaAla(pose.Direcao[0], pose.Direcao[1]);
            if (olhar == OlharTela) return ParaATela;
            var olhos = OlhosNaCena(p);
            if (olhar == OlharCoisa) return (_ondeDe[(int)p.Quem] - NaTela(olhos, s)).Direcao();
            if (TentarPessoa(olhar, out var quem))
            {
                var outro = this[quem];
                if (outro.Lugar == LugarDaPessoa.NaMesa) return (s.OndeNaMesa(quem) - NaTela(olhos, s)).Direcao();
                return outro.Lugar == LugarDaPessoa.NaCamera && outro != p ? (OlhosNaCena(outro) - olhos).Direcao() : ParaATela;
            }
            var ponto = _dados.Pontos[olhar];
            return (new PontoDaAla(ponto[0], ponto[1]) - olhos).Direcao();
        }

        private static PontoDaAla OlhosNaCena(PessoaNaAla p) => new PontoDaAla(p.Ficha.Olhos[0] + p.Desvio.X, p.Ficha.Olhos[1] + p.Desvio.Y);

        private static PontoDaAla NaTela(PontoDaAla cena, SituacaoDaAla s) => new PontoDaAla(s.Janela.X + cena.X * s.Escala, s.Janela.Y + cena.Y * s.Escala);

        // ---------------------------------------------------------------- sala

        private void ArrumarASala(SituacaoDaAla s)
        {
            var tempos = _dados.Tempos;
            Ceu = s.Hora >= tempos.HoraDaNoite ? CeuDaAla.Noite : s.Hora >= tempos.HoraDaTarde ? CeuDaAla.Tarde : CeuDaAla.Manha;
            Ar = s.Ar;
            Escuro = Math.Max(Ceu == CeuDaAla.Noite ? tempos.EscuroDaNoite : 0f, s.Final == 9 ? tempos.EscuroDoFeriado : 0f);
            Apagada = s.TelaApagada;
            PegandoFogo = s.Fogo == FogoDaAla.NaCamera;
            ChamasOuvindo = s.Final == 21;
            ChamasPresas = ChamasOuvindo || s.Atualizando != SistemaAtualizando.Nenhum;
            PortaAberta = this[Pessoa.SeuGeraldao].Lugar == LugarDaPessoa.NaCamera;
            DiasDoTiao = Math.Min(3, Math.Max(0, s.DiasDoTiao));
            CadeiraVazia = s.TiaoFoiEmbora;
            var queima = s.Fogo != FogoDaAla.Longe;
            if (_queimava && !queima) _fimDaFumaca = _agora + tempos.Fumaca;
            _queimava = queima;
            Fumaca = !queima && _agora < _fimDaFumaca && this[Pessoa.Minino].Lugar == LugarDaPessoa.NaCamera;
        }
    }
}
