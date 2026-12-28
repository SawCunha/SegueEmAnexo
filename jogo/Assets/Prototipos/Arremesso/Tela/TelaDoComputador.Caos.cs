using System.Collections.Generic;
using System.Linq;
using Arremesso.Regras;
using UnityEngine;
using UnityEngine.UIElements;

namespace Arremesso.Tela
{
    /// <summary>O que se vê de cada caos, a peça, o e-mail e as conversas da ala.</summary>
    public sealed partial class TelaDoComputador
    {
        const int TetoDeFigurinhas = 60;
        const int TetoDePopups = 12;
        const int PopupsNoComeco = 3;
        const int MensagensNaTela = 9;
        const float AmplitudeDaValsa = 85f;
        const float VoltasDaValsa = 0.16f; // por segundo
        const float SegundosEntrePerguntas = 75f; // o Tõezim insiste

        static readonly Vector2 TamanhoDoPopup = new(330f, 130f);
        static readonly Vector2 TamanhoDaPeca = new(360f, 74f);

        readonly List<VisualElement> _figurinhas = new();
        readonly List<VisualElement> _popups = new();
        readonly List<Label> _palavras = new();
        VisualElement _figurinhasNoEmail, _peca, _chefe, _chat, _gente;
        Label _vazio;
        Escuro _escuro;
        Vector2 _posDaPeca, _posDoChefe;
        Peca _pecaNaTela;
        int _buracoDaPeca;
        Icone? _piscando;
        float _valsa, _proximaFigurinha, _proximaPergunta;
        bool _toezimGrita, _chefeCobrou, _mimosaFalou;

        void LimparCaos()
        {
            _figurinhas.Clear();
            _popups.Clear();
            _peca = null;
            _pecaNaTela = Peca.Nenhuma;
            _buracoDaPeca = -1;
            _piscando = null;
            _valsa = 0f;
            _proximaPergunta = 2f;
            _toezimGrita = _chefeCobrou = _mimosaFalou = false;
        }

        void MontarEmail(Janela email)
        {
            email.Corpo.Add(Texto("Para: doutor Geraldão", "cabecalho"));
            email.Corpo.Add(Texto("Assunto: relatório dos trem", "cabecalho"));
            var risco = new VisualElement { pickingMode = PickingMode.Ignore };
            risco.AddToClassList("risco");
            email.Corpo.Add(risco);
            var texto = new VisualElement { pickingMode = PickingMode.Ignore };
            texto.AddToClassList("texto");
            _palavras.Clear();
            foreach (var palavra in _sexta.Palavras)
            {
                var rotulo = Texto(palavra, "palavra");
                if (palavra is "," or ".") rotulo.AddToClassList("pontuacao");
                _palavras.Add(rotulo);
                texto.Add(rotulo);
            }
            email.Corpo.Add(texto);
            _figurinhasNoEmail = new VisualElement { pickingMode = PickingMode.Ignore };
            _figurinhasNoEmail.AddToClassList("camada");
            email.Corpo.Add(_figurinhasNoEmail);
        }

        void MontarCamera(Janela camera)
        {
            _gente = camera.Corpo;
            _gente.AddToClassList("gente");
            foreach (var nome in new[] { "Tõezim", "Minino", "Seu Tião", "Zé", "Cadeira 7", "Mimosa" })
            {
                var pessoa = new VisualElement { pickingMode = PickingMode.Ignore };
                pessoa.AddToClassList("pessoa");
                pessoa.Add(new Label(nome) { pickingMode = PickingMode.Ignore });
                _gente.Add(pessoa);
            }
            _vazio = Texto("Ninguém.\nA ala emendou o feriado.", "aparelho");
            _vazio.style.display = DisplayStyle.None;
            _gente.Add(_vazio);
        }

        static VisualElement NovoChefe()
        {
            var chefe = new VisualElement { pickingMode = PickingMode.Ignore };
            chefe.AddToClassList("chefe");
            chefe.Add(new Setinha(new Color(0.75f, 0.08f, 0.16f)));
            chefe.Add(Texto("Seu Geraldão", "chefe-nome"));
            chefe.style.display = DisplayStyle.None;
            return chefe;
        }

        void AtualizarCaos(float dt)
        {
            var caos = _sexta.CaosAbertos;
            Valsar(caos.Contains(Caos.Valsa), dt);
            foreach (var j in _janelas) j.Atualizar(dt, _sexta.EmChamas.Contains(j.Alvo));
            MostrarFigurinhas(caos.Contains(Caos.Figurinhas));
            MostrarPopups(caos.Contains(Caos.SemCiano));
            _escuro.Apagar(caos.Contains(Caos.TelaApagada), _ponteiro);
            MostrarPeca();
            MostrarEmail();
            MostrarChefe(caos.Contains(Caos.CursorDoChefe));
            foreach (var pessoa in _gente.Children())
                pessoa.style.display = (pessoa == _vazio) == _sexta.Feriado ? DisplayStyle.Flex : DisplayStyle.None;
        }

        void Valsar(bool tocando, float dt)
        {
            _valsa = Mathf.MoveTowards(_valsa, tocando ? 1f : 0f, dt * 1.5f);
            for (int i = 0; i < _janelas.Count; i++)
            {
                // Dançam em par: vizinhas giram em sentidos opostos.
                float giro = Time.unscaledTime * VoltasDaValsa * Mathf.PI * 2f * ((int)_janelas[i].Alvo % 2 == 0 ? 1f : -1f);
                _janelas[i].Balanco = new Vector2(Mathf.Cos(giro), Mathf.Sin(giro) * 0.6f) * (AmplitudeDaValsa * _valsa);
            }
        }

        void MostrarFigurinhas(bool caindo)
        {
            if (caindo && _figurinhas.Count < TetoDeFigurinhas && Time.unscaledTime >= _proximaFigurinha)
            {
                _proximaFigurinha = Time.unscaledTime + 0.05f;
                var nomes = new[] { "HEXA?", "BRA 10", "NOR 9", "BRILHA", "BOM DIA", "REPET." };
                var f = new VisualElement { pickingMode = PickingMode.Ignore };
                f.AddToClassList("figurinha");
                f.style.left = _sorte.Next(-20, 710);
                f.style.top = _sorte.Next(0, 510);
                f.style.rotate = new Rotate(_sorte.Next(-22, 23));
                f.style.backgroundColor = Color.HSVToRGB((float)_sorte.NextDouble(), 0.65f, 0.62f);
                f.Add(new Label(nomes[_sorte.Next(nomes.Length)]) { pickingMode = PickingMode.Ignore });
                _figurinhas.Add(f);
                _figurinhasNoEmail.Add(f);
            }
            if (caindo || _figurinhas.Count == 0) return;
            foreach (var f in _figurinhas)
            {
                f.style.translate = new Translate(900f, _sorte.Next(-300, 300));
                f.style.opacity = 0f;
                f.schedule.Execute(f.RemoveFromHierarchy).StartingIn(700);
            }
            _figurinhas.Clear();
        }

        void MostrarPopups(bool semCiano)
        {
            if (semCiano && _popups.Count == 0)
                for (int i = 0; i < PopupsNoComeco; i++) NovoPopup();
            if (semCiano || _popups.Count == 0) return;
            foreach (var p in _popups) p.RemoveFromHierarchy();
            _popups.Clear();
        }

        void NovoPopup()
        {
            var email = JanelaDe(Alvo.Email).Area;
            var popup = new VisualElement();
            popup.AddToClassList("popup");
            popup.style.left = Mathf.Clamp(email.x + _sorte.Next(-60, (int)email.width - 260), 160f, Tamanho.x - 340f);
            popup.style.top = Mathf.Clamp(email.y + _sorte.Next(50, (int)email.height - 130), 90f, Tamanho.y - 210f);
            var topo = new VisualElement();
            topo.AddToClassList("popup-topo");
            topo.Add(new Label("Impressora"));
            var x = new VisualElement { name = "x" };
            x.AddToClassList("popup-x");
            x.Add(new Label("X") { pickingMode = PickingMode.Ignore });
            // Clicar no X não fecha: abre mais um.
            x.RegisterCallback<PointerDownEvent>(e =>
            {
                e.StopPropagation();
                if (_popups.Count < TetoDePopups) NovoPopup();
                else Flutuar("SEM CIANO!", _ponteiro, false);
            });
            topo.Add(x);
            popup.Add(topo);
            popup.Add(Texto("Sem ciano", "popup-texto"));
            _popups.Add(popup);
            _camadaDePopups.Add(popup);
        }

        static Rect AreaDoPopup(VisualElement popup) =>
            new(new Vector2(popup.style.left.value.value, popup.style.top.value.value), TamanhoDoPopup);

        static string NomeDaPeca(Peca peca) => peca == Peca.Zip ? "NAO_ABRIR_churrasco_hexa_FINAL_2.zip" : "A última página da impressora";

        void MostrarPeca()
        {
            if (_pecaNaTela != _sexta.Peca)
            {
                _pecaNaTela = _sexta.Peca;
                _buracoDaPeca = -1;
                if (_pecaNaMao) LargarMao();
                _peca?.RemoveFromHierarchy();
                _peca = null;
                if (_pecaNaTela == Peca.Nenhuma) return;
                var origem = JanelaDe(_pecaNaTela == Peca.Zip ? Alvo.Gravador : Alvo.Impressora).Area;
                _posDaPeca = new Vector2(
                    Mathf.Clamp(origem.x + 14f, 150f, Tamanho.x - TamanhoDaPeca.x),
                    Mathf.Clamp(origem.y + 60f, 80f, Tamanho.y - 150f));
                _peca = new VisualElement();
                _peca.AddToClassList("peca");
                _peca.Add(Texto(NomeDaPeca(_pecaNaTela).Replace("hexa_", "hexa_\n"), "peca-nome"));
                _peca.RegisterCallback<PointerDownEvent>(PegarPeca);
                _camadaDePecas.Insert(0, _peca);
            }
            if (_peca == null) return;
            if (_sexta.PecaNoEmail && _buracoDaPeca < 0) _buracoDaPeca = Enumerable.Range(0, _palavras.Count).First(_sexta.Queimada);
            _peca.style.display = _sexta.PecaNoEmail ? DisplayStyle.None : DisplayStyle.Flex;
            _peca.EnableInClassList("presa", _sexta.PecaPresa);
            _peca.style.translate = new Translate(_posDaPeca.x, _posDaPeca.y);
        }

        void SoltarPeca()
        {
            var centro = _posDaPeca + TamanhoDaPeca / 2f;
            _posDaPeca = new Vector2(
                Mathf.Clamp(_posDaPeca.x, 0f, Tamanho.x - TamanhoDaPeca.x), Mathf.Clamp(_posDaPeca.y, 74f, Tamanho.y - 140f));
            var email = JanelaDe(Alvo.Email).Area;
            if (!email.Contains(_ponteiro) && !email.Contains(centro)) return;
            bool entrou = _sexta.PorPecaNoEmail();
            Flutuar(entrou ? "Segue em anexo!" : "falta um buraco", centro, entrou);
        }

        /// <summary>Onde a peça está agora, solta na tela ou já no buraco do e-mail.</summary>
        Rect? AreaDaPeca()
        {
            if (_sexta.Peca == Peca.Nenhuma || _peca == null) return null;
            if (!_sexta.PecaNoEmail) return new Rect(_posDaPeca, TamanhoDaPeca);
            if (_buracoDaPeca < 0) return null;
            var area = _palavras[_buracoDaPeca].worldBound;
            var canto = _palco.WorldToLocal(area.min);
            return new Rect(canto, _palco.WorldToLocal(area.max) - canto);
        }

        bool SobreAPeca(Vector2 p) => AreaDaPeca() is { } area && area.Contains(p);

        void MostrarEmail()
        {
            for (int i = 0; i < _palavras.Count; i++)
            {
                bool peca = i == _buracoDaPeca;
                _palavras[i].EnableInClassList("queimada", _sexta.Queimada(i) && !peca);
                _palavras[i].EnableInClassList("palavra-peca", peca);
                _palavras[i].text = peca ? NomeDaPeca(_sexta.Peca) + (_sexta.PecaPresa ? " (presa)" : "") : _sexta.Palavras[i];
            }
        }

        void MostrarChefe(bool ativo)
        {
            var alvo = ativo ? AreaDaPeca() : null;
            _chefe.style.display = alvo.HasValue ? DisplayStyle.Flex : DisplayStyle.None;
            if (!alvo.HasValue) return;
            _posDoChefe = Vector2.Lerp(new Vector2(1700f, 90f), alvo.Value.center, _sexta.PuxaoDoChefe);
            _chefe.style.translate = new Translate(_posDoChefe.x, _posDoChefe.y);
        }

        // Conversas da ala: só frases do documento.

        void AtualizarConversa()
        {
            if (_sexta.Fim != Fim.EmAndamento || _sexta.Feriado) return;
            float t = _sexta.Tempo;
            if (t >= _proximaPergunta)
            {
                _proximaPergunta = t + SegundosEntrePerguntas;
                Dizer("Tõezim", "Chefe, cê tá ocupado?");
            }
            if (!_chefeCobrou && t >= 8f)
            {
                _chefeCobrou = true;
                Dizer("Seu Geraldão", "Me manda por e-mail, sô.");
                if (_sextasJogadas > 1) Dizer("Seu Tião Sossego", "Uai, eu já vi pior na outra sexta.");
            }
            if (!_mimosaFalou && t >= 240f)
            {
                _mimosaFalou = true;
                Dizer("Mimosa", "Muuu.");
            }
        }

        void ComentarAviso(string aviso)
        {
            if (aviso.StartsWith("REPRISE"))
            {
                Dizer("Tõezim", "Uai, isso já não aconteceu?");
                _falhaAte = Time.unscaledTime + 1f;
                _piscando = aviso.Contains("calculadora") ? Icone.Calculadora
                    : aviso.Contains("player") ? Icone.Player
                    : aviso.Contains("café") ? Icone.Cafe : null;
            }
            else if (aviso.Contains(".zip")) Dizer("Seu Geraldão", "Ocê abriu?");
            else if (aviso.StartsWith("El Niño")) Dizer("Seu Tião Sossego", "Uai, eu já vi pior em 87.");
            else if (aviso.StartsWith("Tem janela")) Dizer("Minino", "Eu tô pegando fogo. Conta como hora extra?");
            else if (aviso.StartsWith("TÕEZIM")) Dizer("Tõezim", "CHEFE, CÊ TÁ OCUPADO?");
        }

        void Dizer(string quem, string fala)
        {
            if (_chat == null) return;
            if (quem == "Tõezim" && _toezimGrita) fala = fala.ToUpperInvariant();
            var mensagem = new VisualElement { pickingMode = PickingMode.Ignore };
            mensagem.AddToClassList("mensagem");
            mensagem.Add(Texto(quem, "quem"));
            mensagem.Add(Texto(fala, "fala"));
            _chat.Add(mensagem);
            while (_chat.childCount > MensagensNaTela) _chat.RemoveAt(0);
        }
    }
}
