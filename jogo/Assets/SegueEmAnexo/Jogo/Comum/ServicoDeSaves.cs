using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace SegueEmAnexo
{
    /// <summary>Liga os saves do núcleo à Unity: a pasta do usuário, o catálogo e qual dos três está em uso.</summary>
    [AutoStaticsCleanup]
    public static partial class ServicoDeSaves
    {
        private static string _pasta;
        private static CatalogoDeConquistas _catalogo;
        private static FilaDeGravacao _fila;

        /// <summary>O save em uso, ou null se o último usado não abre: aí a pessoa precisa escolher outro.</summary>
        public static Progresso Atual { get; private set; }

        /// <summary>Onde ficam os saves. Só os testes e o roteiro trocam; por padrão, a pasta de dados do usuário.</summary>
        public static string Pasta
        {
            get => _pasta ?? Application.persistentDataPath;
            set
            {
                Fila.Esperar();
                _pasta = value;
                Atual = null;
            }
        }

        private static FilaDeGravacao Fila => _fila ??= new FilaDeGravacao();
        private static RepositorioDeSaves Repositorio => new RepositorioDeSaves(Pasta);
        private static CatalogoDeConquistas Catalogo => _catalogo ??= CatalogoDeConquistas.Ler(Textos.LerArquivo("Dados/conquistas"));

        /// <summary>Ao abrir o jogo. Um save danificado não é aberto nem trocado: quem decide é a pessoa, na lista.</summary>
        /// <returns>Verdadeiro se é um save novo, que ainda não está no disco.</returns>
        public static bool AbrirUltimo()
        {
            var estado = Resumir(Opcoes.UltimoSave).Estado;
            if (estado != EstadoDoSave.Vazio && estado != EstadoDoSave.Bom && estado != EstadoDoSave.Recuperado)
            {
                Atual = null;
                Debug.LogWarning($"Save {Opcoes.UltimoSave}: {estado}.");
                return false;
            }
            Abrir(Opcoes.UltimoSave);
            return estado == EstadoDoSave.Vazio;
        }

        public static Progresso Abrir(int numero)
        {
            Atual = Progresso.Abrir(Repositorio, Fila, Catalogo, numero, () => DateTime.UtcNow);
            if (Atual.Erro != null) Debug.LogWarning($"Save {numero}: {Atual.Estado}. {Atual.Erro}");
            Opcoes.UltimoSave = numero;
            Opcoes.Gravar();
            return Atual;
        }

        public static ResumoDoSave Resumir(int numero)
        {
            Fila.Esperar();
            return Repositorio.Resumir(numero);
        }

        /// <returns>O erro, ou null se apagou.</returns>
        public static string Apagar(int numero)
        {
            Fila.Esperar();
            var erro = Repositorio.Apagar(numero);
            // Senão a próxima gravação traria o save apagado de volta.
            if (erro == null && Opcoes.UltimoSave == numero) Abrir(numero);
            return erro;
        }

        /// <summary>Antes de fechar o jogo.</summary>
        public static void EsperarGravacao() => Fila.Esperar();
    }
}
