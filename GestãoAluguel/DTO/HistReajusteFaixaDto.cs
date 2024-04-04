namespace GestãoAluguel.DTO
{
    public class HistReajusteFaixaDto : BaseDto
    {
        public long CodColigada { get; set; }
        public long IdContrato { get; set; }
        public DateTime DataReajuste { get; set; }
        public int IdFaixa { get; set; }
        public double Inicial { get; set; }
        public double Final { get; set; }
        public double Percentual { get; set; }

    }
}
