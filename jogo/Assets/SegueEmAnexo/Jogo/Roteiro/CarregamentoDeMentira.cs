namespace SegueEmAnexo
{
    /// <summary>Um carregamento que anda só quando mandam, para o roteiro e os testes imitarem demora e falha.</summary>
    public sealed class CarregamentoDeMentira : ICarregamento
    {
        public float Andamento { get; set; }
        public bool Falhou { get; set; }
    }
}
