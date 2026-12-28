using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

namespace SegueEmAnexo.Demonstracao
{
    /// <summary>
    /// Usa a demonstração com teclado e mouse de mentira. "-sozinha" repete sem parar. "-roteiro PASTA" passa uma vez por tudo, confere e salva
    /// capturas, inteiro ou "-parte 2 de 6"; com "-memoria", em vez disso, mede a memória criada por quadro. O código de saída é o número de falhas.
    /// </summary>
    internal sealed class Robo : MonoBehaviour
    {
        private Demonstracao _demo;
        private EntradaDeMentira _entrada;
        private string _pasta;
        private bool _memoria;
        private int _falhas, _conferidas, _erros, _capturas;
        private string _nome;
        private int _parte = 1, _de = 1;

        public static void ChamarSePedido(Demonstracao demo)
        {
            if (Application.isEditor) return;
            var argumentos = Environment.GetCommandLineArgs();
            var i = Array.IndexOf(argumentos, "-roteiro");
            if (i < 0 && Array.IndexOf(argumentos, "-sozinha") < 0) return;
            var robo = demo.gameObject.AddComponent<Robo>();
            robo._demo = demo;
            robo._pasta = i >= 0 ? Path.GetFullPath(argumentos[i + 1]) : null;
            robo._memoria = Array.IndexOf(argumentos, "-memoria") >= 0;
            var p = Array.IndexOf(argumentos, "-parte");
            if (p >= 0) (robo._parte, robo._de) = (int.Parse(argumentos[p + 1]), int.Parse(argumentos[p + 3]));
            demo.EmFila = false;
            Application.runInBackground = true;
            Application.logMessageReceived += robo.Contar;
            robo.StartCoroutine(robo.Rodar());
        }

        private void OnDestroy()
        {
            Application.logMessageReceived -= Contar;
            _entrada?.Dispose();
        }

        private void Contar(string mensagem, string pilha, LogType tipo)
        {
            if (tipo == LogType.Exception || tipo == LogType.Error || tipo == LogType.Assert) _erros++;
        }

        private IEnumerator Rodar()
        {
            _entrada = new EntradaDeMentira();
            while (_demo.Raiz == null) yield return null;
            Debug.Log($"ROTEIRO em {SystemInfo.graphicsDeviceType} {Screen.width}x{Screen.height}, {SystemInfo.graphicsDeviceName}");
            Conferir("só Vulkan", SystemInfo.graphicsDeviceType == GraphicsDeviceType.Vulkan);
            var partes = Partes();
            do
            {
                // "-parte 2 de 6" faz só a sexta parte do roteiro que começa na segunda: as seis podem rodar ao mesmo tempo.
                for (var i = _parte - 1; i < partes.Count; i += _de) yield return partes[i]();
            } while (_pasta == null);
            Conferir("nenhum erro no log", _erros == 0);
            Debug.Log($"ROTEIRO terminou: {_conferidas} conferidas, {_falhas} falhas, {_erros} erros, {_capturas} capturas");
            Application.Quit(_falhas);
        }

        private List<Func<IEnumerator>> Partes()
        {
            var partes = new List<Func<IEnumerator>>();
            for (var i = 0; i < Demonstracao.Versoes.Length; i++)
            {
                var versao = i;
                partes.Add(() => Versao(versao, null, versao + 1 + ""));
            }
            partes.Add(() => Versao(6, FormaDaAtualizacao.Senha, "7-senha"));
            if (_pasta == null || _memoria) return partes;
            partes.Add(Pausa);
            partes.Add(IconeNaMao);
            for (var i = 0; i < Demonstracao.Versoes.Length; i++)
            {
                var versao = i;
                partes.Add(() => Grande(versao, null));
            }
            partes.Add(() => Grande(6, FormaDaAtualizacao.Senha));
            partes.Add(() => VersaoCurta(1));
            partes.Add(() => VersaoCurta(4));
            return partes;
        }

        private IEnumerator Versao(int versao, FormaDaAtualizacao? forma, string nome)
        {
            var v = Demonstracao.Versoes[versao];
            _nome = nome + "-" + v.sistema.ToString().ToLowerInvariant() + (v.rara ? "-rara" : "");
            _demo.Mostrar(versao, forma);
            var a = _demo.Atualizacao;
            var mesa = _demo.Mesa;
            yield return Ate(() => a.Fase == FaseDaAtualizacao.Aviso);
            yield return Esperar(0.3f);
            yield return Capturar("aviso");
            yield return Ate(() => a.Aberta);
            var (hora, travamento, fogo, letras) = (mesa.Hora, mesa.Travamento, mesa.Fogo, mesa.Letras);
            if (_memoria)
            {
                yield return Esperar(0.6f);
                yield return Medir(a);
            }
            else if (a.Atual.Forma == FormaDaAtualizacao.Espera) yield return PuxarABarra(a);
            else yield return DigitarASenha(a);
            var durou = mesa.Hora - hora;
            Conferir($"{_nome}: durou {durou:0.0} s, só o relógio andou", durou > 2 && Math.Abs(mesa.Travamento - travamento) < 0.1 && Math.Abs(mesa.Fogo - fogo) < 0.1);
            Conferir($"{_nome}: o e-mail não recebeu letra", mesa.Letras == letras);
            yield return Esperar(0.2f);
            if (a.Despedida != null) yield return Capturar("despedida");
            yield return Esperar(0.6f);
        }

        private IEnumerator PuxarABarra(AtualizacaoDoSistema a)
        {
            yield return Esperar(0.3f);
            ConferirLugar();
            yield return Ate(() => a.Andamento > 0.3);
            yield return Capturar("barra");
            var barra = _demo.Janela.Dono.Q("barra");
            var b = barra.worldBound;
            var antes = a.Andamento;
            var hora = _demo.Mesa.Hora;
            _segurar = true;
            StartCoroutine(Segurar(barra, new Vector2(b.x + b.width * (float)a.Andamento, b.center.y), new Vector2(b.xMax, b.center.y)));
            yield return Ate(() => a.Puxando || !a.Aberta);
            Conferir(_nome + ": o mouse puxa a barra", a.Puxando);
            yield return Ate(() => a.FrasesNaTela == a.Frases.Count && a.Andamento > 0.6);
            ConferirLugar();
            yield return Capturar("barra-no-fim");
            yield return Ate(() => !a.Aberta);
            _segurar = false;
            Debug.Log($"ROTEIRO {_nome}: de {antes:0.00} a 1 em {_demo.Mesa.Hora - hora:0.0} s");
        }

        private IEnumerator DigitarASenha(AtualizacaoDoSistema a)
        {
            yield return Esperar(0.6f);
            ConferirLugar();
            yield return Capturar("senha");
            var vez = 0;
            while (a.Aberta && a.Senha != EstadoDaSenha.Aceita)
            {
                if (vez++ % 2 == 0) yield return _entrada.Teclar(Key.Q);
                else if (a.Aberta) yield return _entrada.Clicar(_demo.Janela.Dono.Q("campo"));
                Conferir($"{_nome}: a tentativa {vez} começou, com {a.Bolinhas} bolinhas", a.Senha == EstadoDaSenha.Enviando && a.Bolinhas > 0);
                if (vez == 1) yield return Capturar("bolinhas");
                yield return Ate(() => a.Senha != EstadoDaSenha.Enviando);
                yield return Esperar(0.35f);
                ConferirLugar();
                yield return Capturar(a.Senha == EstadoDaSenha.Aceita ? "aceita" : "recusa-" + vez);
                yield return Ate(() => a.Senha != EstadoDaSenha.Recusada);
            }
            yield return Ate(() => !a.Aberta);
        }

        private IEnumerator Pausa()
        {
            _nome = "pausa";
            _demo.Mostrar(3);
            var a = _demo.Atualizacao;
            yield return Ate(() => a.Aberta);
            yield return Esperar(0.7f);
            yield return _entrada.Teclar(Key.Escape);
            Conferir("Esc pausa por cima da senha, e não é tentativa", a.Pausada && a.Bolinhas == 0);
            var hora = _demo.Mesa.Hora;
            yield return _entrada.Teclar(Key.Q);
            yield return Esperar(0.5f);
            Conferir("em pausa nada anda", _demo.Mesa.Hora == hora && a.Bolinhas == 0);
            yield return Capturar("senha");
            yield return _entrada.Clicar(_demo.Raiz.Q("pausa"));
            Conferir("o botão de pausa funciona por cima", !a.Pausada && a.Aberta);
            yield return Ate(() => !a.Aberta);
        }

        private IEnumerator IconeNaMao()
        {
            _nome = "icone";
            _demo.Mostrar(0);
            var a = _demo.Atualizacao;
            var c = _demo.Raiz.Q("calculadora").worldBound.center;
            yield return Ate(() => a.Fase == FaseDaAtualizacao.Aviso);
            _segurar = true;
            StartCoroutine(Segurar(_demo.Raiz, c, c + new Vector2(500f, -120f)));
            yield return Esperar(4f);
            Conferir("com o ícone na mão a janela espera", a.Fase == FaseDaAtualizacao.Aviso && _demo.Mesa.IconeNaMaoOuNoAr);
            yield return Capturar("na-mao");
            _segurar = false;
            yield return Esperar(0.3f);
            Conferir("soltou, abriu", a.Aberta && !_demo.Mesa.IconeNaMaoOuNoAr);
            yield return _entrada.ClicarEm(_demo.Raiz, c);
            Conferir("com a janela aberta não se pega ícone", !_demo.Mesa.IconeNaMaoOuNoAr);
            yield return Ate(() => !a.Aberta);
        }

        private bool _segurar;

        // Arrasta aos poucos enquanto for preciso: os passos do arrasto são os da EntradaDeMentira.
        private IEnumerator Segurar(VisualElement alvo, Vector2 de, Vector2 ate)
        {
            var arrasto = _entrada.Arrastar(alvo, de, ate);
            for (var passo = 0; arrasto.MoveNext(); passo++)
            {
                var parte = (IEnumerator)arrasto.Current;
                if (passo == 4) yield return new WaitWhile(() => _segurar); // antes de soltar
                yield return parte;
            }
        }

        private IEnumerator Grande(int versao, FormaDaAtualizacao? forma)
        {
            _nome = $"texto-150-{versao + 1}{(forma == null ? "" : "-senha")}";
            _demo.Raiz.AddToClassList("texto-150");
            _demo.Mostrar(versao, forma);
            var a = _demo.Atualizacao;
            yield return Ate(() => a.Aberta);
            if (a.Atual.Forma == FormaDaAtualizacao.Senha)
            {
                yield return Esperar(0.6f);
                yield return _entrada.Teclar(Key.Q);
                yield return Ate(() => a.Senha == EstadoDaSenha.Recusada);
            }
            else yield return Ate(() => a.FrasesNaTela == a.Frases.Count);
            yield return Esperar(0.4f);
            ConferirLugar();
            yield return Capturar("janela");
            _demo.Raiz.RemoveFromClassList("texto-150");
        }

        private IEnumerator VersaoCurta(int versao)
        {
            _nome = "curta";
            _demo.Curta = true;
            _demo.Mostrar(versao);
            var a = _demo.Atualizacao;
            yield return Ate(() => a.Aberta);
            var hora = _demo.Mesa.Hora;
            var senha = a.Atual.Forma == FormaDaAtualizacao.Senha;
            if (senha) Conferir($"curta: aceita na {a.AceitaNa}ª", a.AceitaNa >= 2 && a.AceitaNa <= 4);
            yield return Ate(() => !a.Aberta);
            var durou = _demo.Mesa.Hora - hora;
            Conferir($"curta: {durou:0.0} s sem tocar", Math.Abs(durou - (senha ? 12 : 5)) < 0.1);
            _demo.Curta = false;
        }

        /// <summary>A janela não cobre o chat, a câmera nem a barra de tarefas, e nenhum texto sai dela ou passa por cima de outro.</summary>
        private void ConferirLugar()
        {
            foreach (var janela in _demo.Raiz.Query("janela").ToList())
            {
                if (janela.resolvedStyle.width <= 0 || !NaTela(janela)) continue;
                var limite = janela.worldBound;
                Conferir($"{_nome}: a janela deixa à vista o chat, a câmera e a barra ({limite})", limite.xMax < 1268 && limite.yMax < 1008 && limite.xMin >= 0 && limite.yMin >= 40);
                var textos = new List<(Rect area, string texto)>();
                foreach (var label in janela.Query<Label>().ToList())
                {
                    if (string.IsNullOrEmpty(label.text) || !NaTela(label)) continue;
                    var r = label.worldBound;
                    if (r.xMin < limite.xMin + 20 || r.xMax > limite.xMax - 16 || r.yMin < limite.yMin || r.yMax > limite.yMax - 24) Conferir($"{_nome}: \"{label.text}\" sai da janela {r} {limite}", false);
                    foreach (var outro in textos)
                    {
                        if (Pisa(outro.area, r)) Conferir($"{_nome}: \"{label.text}\" por cima de \"{outro.texto}\"", false);
                    }
                    textos.Add((r, label.text));
                }
                foreach (var nome in new[] { "barra", "campo" })
                {
                    var peca = janela.Q(nome);
                    if (!NaTela(peca)) continue;
                    foreach (var texto in textos) if (Pisa(texto.area, peca.worldBound)) Conferir($"{_nome}: \"{texto.texto}\" por cima de {nome}", false);
                }
            }
        }

        // Encostar pode: só conta mais de 1 px de invasão.
        private static bool Pisa(Rect a, Rect b) => Mathf.Min(a.xMax, b.xMax) - Mathf.Max(a.xMin, b.xMin) > 1f && Mathf.Min(a.yMax, b.yMax) - Mathf.Max(a.yMin, b.yMin) > 1f;

        private static bool NaTela(VisualElement e)
        {
            for (; e != null; e = e.parent) if (e.resolvedStyle.display == DisplayStyle.None) return false;
            return true;
        }

        // Compara a mesa sozinha com a janela aberta. O que não mudou de texto não pode criar nada.
        private IEnumerator Medir(AtualizacaoDoSistema a)
        {
            using var contador = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
            Conferir("o contador de memória existe", contador.Valid);
            long total = 0, maior = 0;
            int quadros = 0, zerados = 0;
            yield return null;
            yield return null;
            while (a.Aberta)
            {
                var v = contador.LastValue;
                quadros++;
                total += v;
                if (v == 0) zerados++;
                if (v > maior) maior = v;
                yield return null;
            }
            Debug.Log($"ROTEIRO memória {_nome}: {quadros} quadros, {zerados} com 0 B, média {total / Math.Max(1, quadros)} B, maior {maior} B");
        }

        private IEnumerator Ate(Func<bool> pronto)
        {
            for (var t = 0f; !pronto(); t += Time.unscaledDeltaTime)
            {
                if (t > 30f)
                {
                    Conferir(_nome + ": esperou demais", false);
                    yield break;
                }
                yield return null;
            }
        }

        private static IEnumerator Esperar(float segundos)
        {
            for (var t = 0f; t < segundos; t += Time.unscaledDeltaTime) yield return null;
        }

        private void Conferir(string oque, bool certo)
        {
            _conferidas++;
            if (!certo) _falhas++;
            Debug.Log($"ROTEIRO {(certo ? "ok" : "FALHOU")}: {oque}");
        }

        private IEnumerator Capturar(string parte)
        {
            if (_pasta == null || _memoria) yield break;
            yield return new WaitForEndOfFrame();
            var imagem = ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(Path.Combine(_pasta, $"{++_capturas:00}-{_nome}-{parte}.png"), imagem.EncodeToPNG());
            Destroy(imagem);
            yield return null;
        }
    }
}
