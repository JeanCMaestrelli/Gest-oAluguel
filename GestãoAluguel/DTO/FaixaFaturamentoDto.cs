namespace GestãoAluguel.DTO
{
    public class FaixaFaturamentoDto : BaseDto
    {
        public long CodColigada { get; set; }
        public string Faixa { get; set; }
        public int IdFaixa { get; set; }
        public long IdContrato { get; set; }
        public decimal Inicial { get; set; }
        public decimal Final { get; set; }
        public double Percentual { get; set; }
    }
}
