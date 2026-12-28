using System;
using System.Threading;
using System.Threading.Tasks;

namespace SegueEmAnexo
{
    /// <summary>Uma gravação por vez, na ordem do pedido e fora da thread da tela, para o disco não engasgar um arremesso.</summary>
    public sealed class FilaDeGravacao
    {
        private readonly object _trava = new object();
        private Task _ultima = Task.CompletedTask;

        public Task<T> Pedir<T>(Func<T> trabalho)
        {
            lock (_trava)
            {
                var nova = _ultima.ContinueWith(_ => trabalho(), CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.Default);
                _ultima = nova;
                return nova;
            }
        }

        /// <summary>Espera tudo o que já foi pedido. Quem lê, apaga ou fecha o jogo chama antes.</summary>
        public void Esperar()
        {
            Task ultima;
            lock (_trava) ultima = _ultima;
            ((IAsyncResult)ultima).AsyncWaitHandle.WaitOne(); // sem relançar o erro: ele é de quem pediu
        }
    }
}
