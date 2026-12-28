using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace SegueEmAnexo
{
    /// <summary>
    /// O que acontece se soltar agora. O anel em volta do ícone enche com a velocidade da mão: cheio, é arremesso, e a seta mostra para onde.
    /// A conta é a do núcleo, a mesma que decide.
    /// </summary>
    internal sealed class MiraNaMesa
    {
        private const int Tracos = 24;
        private const float Raio = 74f, SetaMaxima = 280f, MeiaPlaca = 260f;

        private readonly VisualElement _raiz, _seta, _linha, _ponta;
        private readonly VisualElement[] _tracos = new VisualElement[Tracos];
        private readonly Label _placa;
        private readonly Dictionary<string, string> _usos = new Dictionary<string, string>();
        private readonly string _arremessa, _guarda;
        private readonly float _limiar, _largura, _altura;
        private int _acesos;
        private bool _aparece = true, _arremessando, _serve;
        private string _escrito;

        public MiraNaMesa(VisualElement pai, Numeros numeros)
        {
            _limiar = numeros.Mao.Limiar;
            _largura = numeros.Mesa.Largura;
            _altura = numeros.Mesa.Altura;
            _arremessa = Textos.De("mesa.mira.arremessa");
            _guarda = Textos.De("mesa.mira.guarda");
            foreach (var janela in numeros.Janelas) _usos[janela.Id] = Textos.De("mesa.mira.usa", Textos.De("mesa.alvo." + janela.Id));
            foreach (var lugar in numeros.Lugares) _usos[lugar.Id] = Textos.De("mesa.mira.usa", Textos.De("mesa.alvo." + lugar.Id));
            _usos[Alvo.DaPeca] = Textos.De("mesa.mira.peca");

            _raiz = Montagem.Novo("ponto mira", pai, true);
            _seta = Montagem.Novo("ponto", _raiz, true);
            _linha = Montagem.Novo("mira-linha", _seta, true);
            _ponta = Montagem.Novo("mira-ponta", _seta, true);
            _seta.Aparecer(false);
            for (var i = 0; i < Tracos; i++)
            {
                var angulo = i * 360f / Tracos - 90f;
                var traco = _tracos[i] = Montagem.Novo("mira-traco", _raiz);
                traco.Mover(Raio * Mathf.Cos(angulo * Mathf.Deg2Rad), Raio * Mathf.Sin(angulo * Mathf.Deg2Rad));
                traco.Girar(angulo + 90f);
                traco.Aparecer(false);
            }
            _placa = Montagem.Escrito("mira-placa", _raiz, "", true);
        }

        /// <param name="onde">O centro do ícone na mão.</param>
        public void Desenhar(Mesa mesa, Vector2 onde)
        {
            var aparece = mesa.IconeNaMao != null;
            if (aparece != _aparece) _raiz.Aparecer(_aparece = aparece);
            if (!aparece) return;
            _raiz.Mover(onde.x, onde.y);

            var mira = mesa.Mira;
            var acesos = mira.Arremessa ? Tracos : Mathf.Min(Tracos - 1, (int)(Tracos * mira.Rapidez / _limiar));
            for (; _acesos < acesos; _acesos++) _tracos[_acesos].Aparecer(true);
            for (; _acesos > acesos; _acesos--) _tracos[_acesos - 1].Aparecer(false);
            if (mira.Arremessa != _arremessando)
            {
                _arremessando = mira.Arremessa;
                _raiz.EnableInClassList("mira--arremessa", _arremessando);
                _seta.Aparecer(_arremessando);
            }
            if (mesa.MiraServe != _serve) _raiz.EnableInClassList("mira--serve", _serve = mesa.MiraServe);
            if (_arremessando)
            {
                _seta.Girar(Mathf.Atan2(mira.VelocidadeY, mira.VelocidadeX) * Mathf.Rad2Deg);
                var comprimento = Mathf.Min(mira.Rapidez * 0.1f, SetaMaxima);
                _linha.Escalar(comprimento / 100f, 1f);
                _ponta.Mover(Raio + 10f + comprimento, 0f);
            }
            var alvo = mesa.AlvoDaMira;
            Escrever(_arremessando ? _arremessa : !_serve ? _guarda : _usos[alvo.Peca != null ? Alvo.DaPeca : alvo.Id]);
            // Embaixo do ícone; perto da barra, ou com a seta para baixo, em cima. Sem sair pelos lados.
            _placa.Mover(Mathf.Max(MeiaPlaca + 8f - onde.x, Mathf.Min(0f, _largura - 8f - MeiaPlaca - onde.x)), onde.y > _altura - 200f || _arremessando && mira.VelocidadeY > 0f && onde.y > 180f ? -150f : 96f);
        }

        private void Escrever(string texto)
        {
            if (!ReferenceEquals(texto, _escrito)) _placa.text = _escrito = texto;
        }
    }
}
