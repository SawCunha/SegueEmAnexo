using System;

namespace SegueEmAnexo
{
    /// <summary>Um caos da sexta. Cada família é uma classe; os números e as janelas vêm do JSON do final.</summary>
    public abstract class Caos
    {
        private protected readonly Bancada B;

        private protected Caos(DadosDoCaos dados, DadosDoFinal final, Bancada bancada)
        {
            Dados = dados;
            Final = final;
            B = bancada;
        }

        public DadosDoCaos Dados { get; }
        /// <summary>O final de onde ele vem.</summary>
        public DadosDoFinal Final { get; }
        public string Id => Dados.Id;
        public bool Aberto { get; private set; }
        /// <summary>Segundos desde que abriu, sem contar a atualização do sistema.</summary>
        public float AbertoHa { get; private set; }
        /// <summary>Figurinhas na tela, avisos abertos. Zero em quem não conta nada.</summary>
        public virtual int Quantidade => 0;
        /// <summary>De 0 a 1, para quem tem prazo, como o puxão do chefe.</summary>
        public virtual float Andamento => 0;

        internal bool JaAbriu { get; private set; }
        internal virtual bool PodeAbrir => !Aberto;
        internal virtual bool ImpedeDeEscrever => false;
        /// <summary>Os colegas ficam offline.</summary>
        internal virtual bool DeixaAAlaOffline => false;
        /// <summary>Os avisos da barra não se ouvem.</summary>
        internal virtual bool AbafaOsAvisos => false;
        /// <summary>Resolver agora conta, e alivia a barra.</summary>
        internal virtual bool ValeAlivio => true;

        internal void Abrir()
        {
            if (!PodeAbrir) return;
            JaAbriu = true;
            if (!AoAbrir()) return;
            B.Mesa.Reabrir(Dados.Janela);
            Aberto = true;
            AbertoHa = 0;
            B.Diario.Contar(Aconteceu.CaosAbriu, caos: Id);
        }

        internal void Fechar()
        {
            if (!Aberto) return;
            Aberto = false;
            AoFechar();
        }

        internal void Passar(float dt)
        {
            AbertoHa += dt;
            AoPassar(dt);
        }

        /// <summary>Um passo com ele fechado.</summary>
        internal virtual void Esperar(float dt) { }

        internal virtual bool Serve(string icone, in Alvo alvo)
        {
            foreach (var uso in Dados.Resolve)
                if (uso.Icone == icone && alvo.Eh(uso.Em)) return true;
            return false;
        }

        /// <summary>O ícone certo foi solto no lugar certo.</summary>
        internal virtual void Resolver(in Alvo alvo) => Fechar();

        internal virtual void Clicou(JanelaDaMesa janela) { }

        /// <returns>Falso quando o efeito se junta a um caos igual que já está aberto, e não conta como outro.</returns>
        private protected virtual bool AoAbrir() => true;
        private protected virtual void AoPassar(float dt) { }
        private protected virtual void AoFechar() { }
    }

    /// <summary>O que um caos pode tocar.</summary>
    internal sealed class Bancada
    {
        public Numeros Numeros;
        public Mesa Mesa;
        public Email Email;
        public Fogo Fogo;
        public Sorteio Sorteio;
        public Diario Diario;
        public Peca[] Pecas;
        /// <summary>A peça se perdeu: sai da tela e do e-mail.</summary>
        public Action<Peca> Perder;

        public Peca PecaDo(DadosDoFinal final)
        {
            foreach (var peca in Pecas)
                if (peca.Final == final) return peca;
            return null;
        }
    }
}
