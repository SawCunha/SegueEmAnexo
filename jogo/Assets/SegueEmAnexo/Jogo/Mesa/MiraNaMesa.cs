using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>
    /// O que acontece se soltar agora: uma placa embaixo do ícone, com dois estados e texto fixo. No arremesso, uma seta mostra a direção.
    /// O nome do alvo só entra quando o ícone descansa em cima dele. Tudo vem do núcleo, que decide pela mesma conta.
    /// </summary>
    internal sealed class MiraNaMesa
    {
        private const float Embaixo = 64f, MeiaPlaca = 140f, AlturaDaPlaca = 92f, Margem = 6f;

        private readonly VisualElement _raiz, _seta, _placa;
        private readonly Label _acao, _alvo;
        private readonly Dictionary<string, string> _nomes = new Dictionary<string, string>();
        private readonly string _arremessa, _usa;
        private readonly float _largura, _altura;
        private bool _aparece = true, _arremessando, _descansa;
        private string _escrito;

        public MiraNaMesa(VisualElement pai, Numeros numeros)
        {
            _largura = numeros.Mesa.Largura;
            _altura = numeros.Mesa.Altura;
            _arremessa = Textos.De("mesa.mira.arremessa");
            _usa = Textos.De("mesa.mira.usa");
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
            _acao = Montagem.Escrito("mira-placa", _placa, _usa);
            _alvo = Montagem.Escrito("mira-alvo", _placa);
            _alvo.Aparecer(false);
        }

        /// <param name="onde">O centro do ícone na mão.</param>
        public void Desenhar(Mesa mesa, Vector2 onde)
        {
            var aparece = mesa.IconeNaMao != null;
            if (aparece != _aparece) _raiz.Aparecer(_aparece = aparece);
            if (!aparece) return;
            _raiz.Mover(onde.x, onde.y);
            // Sempre embaixo do ícone. Só encosta na borda da tela, aos poucos, em vez de trocar de lado.
            _placa.Mover(Mathf.Clamp(0f, MeiaPlaca + Margem - onde.x, _largura - MeiaPlaca - Margem - onde.x), Mathf.Min(Embaixo, _altura - AlturaDaPlaca - Margem - onde.y));

            if (mesa.Mira.Arremessa != _arremessando)
            {
                _arremessando = mesa.Mira.Arremessa;
                _raiz.EnableInClassList("mira--arremessa", _arremessando);
                _seta.Aparecer(_arremessando);
                _acao.text = _arremessando ? _arremessa : _usa;
            }
            if (_arremessando) _seta.Girar(Mathf.Atan2(mesa.Mira.VelocidadeY, mesa.Mira.VelocidadeX) * Mathf.Rad2Deg);
            if (mesa.MiraDescansa)
            {
                var alvo = mesa.AlvoDaMira;
                var nome = _nomes[alvo.Peca != null ? Alvo.DaPeca : alvo.Id];
                if (!ReferenceEquals(nome, _escrito)) _alvo.text = _escrito = nome;
            }
            if (mesa.MiraDescansa != _descansa) _alvo.Aparecer(_descansa = mesa.MiraDescansa);
        }
    }
}
