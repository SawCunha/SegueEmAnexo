using System.Collections.Generic;

namespace SegueEmAnexo
{
    // O que a câmera da ala vê da sexta. Ela só reage: nada daqui muda uma regra.
    public sealed partial class Sexta
    {
        private readonly List<AcontecimentoDaAla> _filaDaAla = new List<AcontecimentoDaAla>(32);
        private JanelaDaMesa _janelaDaCamera;

        /// <summary>As pessoas na câmera, já no passo de agora. Null, se os dados vieram sem ela.</summary>
        public Ala Ala { get; private set; }
        public SituacaoDaAla Situacao { get; } = new SituacaoDaAla();

        private void MontarAla()
        {
            Situacao.Modo = _contexto.Modo;
            Situacao.Escala = _numeros.Camera.Escala;
            _janelaDaCamera = Mesa.Janela(Alvo.Camera);
            if (Dados.Camera != null) Ala = new Ala(Dados.Camera, new SorteioDoEnfeite((uint)(_contexto.Semente ^ (_contexto.Semente >> 32))));
            AtualizarSituacao();
        }

        private void PassarAla(int primeiro)
        {
            AtualizarSituacao();
            if (Ala == null) return;
            _filaDaAla.Clear();
            for (var i = primeiro; i < _diario.Lista.Count; i++)
            {
                var a = _diario.Lista[i];
                if ((a.Tipo == Aconteceu.Interrompeu ? Interrupcao?.Dados.Ala : Motivo(a.Tipo)) is MotivoDaAla motivo) _filaDaAla.Add(new AcontecimentoDaAla(motivo, new PontoDaAla(a.X, a.Y)));
            }
            Ala.Passar(Passo, Situacao, _filaDaAla);
        }

        private static MotivoDaAla? Motivo(Aconteceu tipo) => tipo switch
        {
            Aconteceu.Errou => MotivoDaAla.Errou,
            Aconteceu.Acertou => MotivoDaAla.Acertou,
            Aconteceu.Resolveu => MotivoDaAla.Resolveu,
            Aconteceu.PecaNoEmail => MotivoDaAla.PecaNoEmail,
            Aconteceu.PegouFogo => MotivoDaAla.FogoNovo,
            Aconteceu.Reprise => MotivoDaAla.DejaVu,
            _ => null
        };

        private void AtualizarSituacao()
        {
            var s = Situacao;
            s.Hora = Relogio;
            s.Travamento = Travamento;
            var voando = Mesa.NoAr;
            s.IconeNoAr = voando != null;
            if (voando != null) s.OndeVoa = new PontoDaAla(voando.X, voando.Y);
            s.TvLigada = Distraida;
            s.ChefePuxando = false;
            foreach (var caos in _caos)
                if (caos.Aberto && caos is CaosDoChefe) s.ChefePuxando = true;
            s.MimosaPasseando = Interrupcao?.Id == "mimosa-passa";
            s.Atualizando = Atualizacao == null || !Atualizacao.Aberta ? SistemaAtualizando.Nenhum : (SistemaAtualizando)(1 + (int)Atualizacao.Atual.Sistema);
            s.Final = AlaFora ? 9 : 0; // no feriado que não vinga, a câmera vê a mesma saída; depois, a volta
            var area = _janelaDaCamera.Area;
            s.Janela = new PontoDaAla(area.X + _numeros.Camera.X, area.Y + _numeros.Camera.Y);
            OlharOFogo(s);
        }

        // Quem já corre, puxa ou vê o jogo não larga isso por causa de uma porta.
        private bool CameraOcupada => Situacao.Fogo != FogoDaAla.Longe || Situacao.ChefePuxando || Situacao.TvLigada;

        private void OlharOFogo(SituacaoDaAla s)
        {
            s.Fogo = FogoDaAla.Longe;
            if (_janelaDaCamera.EmChamas) Queima(FogoDaAla.NaCamera, _janelaDaCamera);
            else if (_fogo.Aceso)
                foreach (var id in _janelaDaCamera.Modelo.Vizinhas)
                {
                    var vizinha = Mesa.Janela(id);
                    if (!vizinha.EmChamas) continue;
                    Queima(FogoDaAla.NaVizinha, vizinha);
                    return;
                }

            void Queima(FogoDaAla onde, JanelaDaMesa janela)
            {
                s.Fogo = onde;
                s.OndeQueima = new PontoDaAla(janela.Area.CentroX, janela.Area.CentroY);
            }
        }
    }
}
