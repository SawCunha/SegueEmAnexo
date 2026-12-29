using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>
    /// O que acontece se soltar agora: uma placa embaixo do ícone. No arremesso, uma seta mostra a direção. Com calma, ela diz aonde
    /// levar o ícone, ou que agora ele não tem uso; descansando em cima de um alvo que serve, diz que soltar usa, e em quem.
    /// Tudo vem do núcleo, que decide pela mesma conta.
    /// </summary>
    internal sealed class MiraNaMesa
    {
        private const float Embaixo = 64f, MeiaPlaca = 140f, AlturaDaPlaca = 92f, Margem = 6f;

        private readonly VisualElement _raiz, _seta, _placa;
        private readonly Label _acao, _alvo;
        private const int Linhas = 3; // de nomes, em "Leve para"

        private readonly Dictionary<string, string> _nomes = new Dictionary<string, string>();
        private readonly Dictionary<string, string> _aonde = new Dictionary<string, string>();
        private readonly List<string> _levarPara = new List<string>(16);
        private readonly string _arremessa, _usa, _semUso;
        private readonly float _largura, _chao;
        private bool _aparece = true, _arremessando, _descansa, _calada;
        private string _escrito, _leve, _acaoEscrita;

        public MiraNaMesa(VisualElement pai, Numeros numeros)
        {
            _largura = numeros.Mesa.Largura;
            _chao = numeros.Mesa.Chao; // abaixo disso é a barra de tarefas, com a pausa por cima
            _arremessa = Textos.De("mesa.mira.arremessa");
            _usa = Textos.De("mesa.mira.usa");
            _semUso = _leve = Textos.De("mesa.mira.sem-uso");
            foreach (var janela in numeros.Janelas)
                if (!janela.Enfeite) _aonde[janela.Id] = Textos.De("mesa.alvo." + janela.Id);
            _aonde[Alvo.DaPeca] = Textos.De("mesa.alvo.peca");
            _aonde[Alvo.QualquerJanela] = Textos.De("mesa.alvo.qualquer-janela");
            foreach (var janela in numeros.Janelas)
                if (!janela.Enfeite) _nomes[janela.Id] = Textos.De("mesa.mira.em", Textos.De("mesa.alvo." + janela.Id));
            foreach (var lugar in numeros.Lugares) _nomes[lugar.Id] = Textos.De("mesa.mira.em", Textos.De("mesa.alvo." + lugar.Id));
            _nomes[Alvo.DaPeca] = Textos.De("mesa.mira.peca");

            _raiz = Montagem.Novo("ponto mira", pai, true);
            _raiz.name = "mira";
            _seta = Montagem.Novo("ponto", _raiz, true);
            Montagem.Novo("mira-linha", _seta);
            Montagem.Novo("mira-ponta", _seta);
            _seta.Aparecer(false);
            _placa = Montagem.Novo("mira-lugar", _raiz, true);
            _acao = Montagem.Escrito("mira-placa", _placa, _acaoEscrita = _semUso);
            _alvo = Montagem.Escrito("mira-alvo", _placa);
            _alvo.Aparecer(false);
        }

        /// <param name="onde">O centro do ícone na mão.</param>
        /// <param name="soDaDica">Ver <see cref="Sexta.SoDaDica"/>: a placa só aparece para arremessar ou usar.</param>
        public void Desenhar(Mesa mesa, Vector2 onde, bool soDaDica)
        {
            var aparece = mesa.IconeNaMao != null;
            if (aparece != _aparece) _raiz.Aparecer(_aparece = aparece);
            if (!aparece) return;
            _raiz.Mover(onde.x, onde.y);
            // Sempre embaixo do ícone. Só encosta na borda da tela ou na barra de tarefas, aos poucos, em vez de trocar de lado. A medida vem antes no Max: sem
            // layout ela é NaN, e sobra a constante.
            var meia = Mathf.Max(_acao.layout.width / 2f, MeiaPlaca);
            var alta = Mathf.Max(_placa.layout.height, AlturaDaPlaca);
            _placa.Mover(Mathf.Clamp(0f, meia + Margem - onde.x, _largura - meia - Margem - onde.x), Mathf.Min(Embaixo, _chao - alta - Margem - onde.y));

            if (mesa.Mira.Arremessa != _arremessando)
            {
                _arremessando = mesa.Mira.Arremessa;
                _raiz.EnableInClassList("mira--arremessa", _arremessando);
                _seta.Aparecer(_arremessando);
            }
            // "Sem uso" ou "Leve para" desanimaria o arremesso que a dica ensina.
            var calada = soDaDica && !_arremessando && !mesa.MiraDescansa;
            if (calada != _calada) _placa.Aparecer(!(_calada = calada));
            var acao = _arremessando ? _arremessa : mesa.MiraDescansa ? _usa : AondeLevar(mesa.LevarPara);
            if (!ReferenceEquals(acao, _acaoEscrita)) _acao.text = _acaoEscrita = acao;
            if (_arremessando) _seta.Girar(Mathf.Atan2(mesa.Mira.VelocidadeY, mesa.Mira.VelocidadeX) * Mathf.Rad2Deg);
            if (mesa.MiraDescansa)
            {
                var alvo = mesa.AlvoDaMira;
                var nome = _nomes[alvo.Peca != null ? Alvo.DaPeca : alvo.Id];
                if (!ReferenceEquals(nome, _escrito)) _alvo.text = _escrito = nome;
            }
            if (mesa.MiraDescansa != _descansa) _alvo.Aparecer(_descansa = mesa.MiraDescansa);
        }

        // O texto só é montado quando os destinos mudam: parado, não cria memória.
        private string AondeLevar(IReadOnlyList<string> destinos)
        {
            var mudou = destinos.Count != _levarPara.Count;
            for (var i = 0; !mudou && i < destinos.Count; i++) mudou = destinos[i] != _levarPara[i];
            if (!mudou) return _leve;
            _levarPara.Clear();
            for (var i = 0; i < destinos.Count; i++) _levarPara.Add(destinos[i]);
            if (destinos.Count == 0) return _leve = _semUso;
            var texto = Textos.De("mesa.mira.leve");
            var nomes = destinos.Count > Linhas ? Linhas - 1 : destinos.Count;
            for (var i = 0; i < nomes; i++) texto += "\n" + _aonde[destinos[i]];
            if (nomes < destinos.Count) texto += "\n" + Textos.De("mesa.mira.mais", (destinos.Count - nomes).ToString());
            return _leve = texto;
        }
    }
}
