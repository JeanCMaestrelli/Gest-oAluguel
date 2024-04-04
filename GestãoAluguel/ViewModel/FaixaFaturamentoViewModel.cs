namespace GestãoAluguel.ViewModel
{
    public class FaixaFaturamentoViewModel
    {
        public string CodColigada { get; set; }
        public string Faixa { get; set; }
        public int Id { get; set; }
        public long IdContrato { get; set; }
        public decimal ValorInicial { get; set; }
        public decimal ValorFinal { get; set; }
        public decimal Porcentagem { get; set; }
    }
}
