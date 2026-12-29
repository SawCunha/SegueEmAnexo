namespace SegueEmAnexo
{
    /// <summary>Uma chuva que cai em cima do texto do e-mail, com a placa que diz o que é. Dois finais têm a sua, e as duas podem cair ao mesmo tempo.</summary>
    internal sealed class ChuvaNoEmail
    {
        private readonly Figurinhas _caindo;
        private readonly JanelaNaMesa _email;
        private readonly UnityEngine.UIElements.VisualElement _placa;
        private Caos _caos;
        private bool _aparece = true;
        private UnityEngine.Vector4 _onde;

        /// <param name="placas">A camada das placas, no canto da janela e por cima de tudo que cai.</param>
        public ChuvaNoEmail(PecasDaMesa pecas, JanelaNaMesa email, UnityEngine.UIElements.VisualElement placas, DadosDoCaos dados, TabelaDeTextos textos)
        {
            Id = dados.Id;
            _email = email;
            var santinhos = dados.Id == "santinhos"; // maiores e em menor número do que as figurinhas
            var (lado, alto) = santinhos ? (190f, 100f) : (112f, 120f);
            var onde = new Area(lado, alto, email.Modelo.Largura - 2f * lado, email.Modelo.Altura - (santinhos ? 220f : 170f));
            _caindo = santinhos ? new Figurinhas(pecas, "santinhos", "santinho_", 4, Figurinhas.Espalhar(dados.Teto, onde))
                : new Figurinhas(pecas, "figurinhas", "figurinha_", 6, Figurinhas.Espalhar(dados.Teto, onde));
            email.Corpo.Add(_caindo);
            _placa = Montagem.Placa(pecas, placas, dados, textos, comSelo: true);
            Mostrar(false);
        }

        public string Id { get; }

        public void Ligar(Caos caos)
        {
            _caos = caos;
            _caindo.Limpar();
        }

        /// <param name="email">Onde a janela está: a placa é filha dela e anda junto.</param>
        public void Desenhar(Sexta sexta, in Area email, float dt)
        {
            _caindo.Esticar(_email.Janela.Largura / _email.Modelo.Largura, _email.Janela.Altura / _email.Modelo.Altura);
            _caindo.Mostrar(_caos.Quantidade, _caos.Aberto, dt);
            if (_caos.Aberto != _aparece) Mostrar(_caos.Aberto);
            if (!_aparece) return;
            var area = sexta.PlacaDe(_caos);
            Montagem.Encaixar(_placa, new Area(area.X - email.X, area.Y - email.Y, area.Largura, area.Altura), ref _onde);
        }

        private void Mostrar(bool sim) => _placa.Mostrar(_aparece = sim);
    }
}
