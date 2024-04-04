namespace GestãoAluguel.DTO
{
    public class HistReajusteDto : BaseDto
    {
        public long CodColigada { get; set; }
        public long IdContrato { get; set; }
        public DateTime DataReajuste { get; set; }
        public string CodIndice { get; set; }
        public double ValorFixo { get; set; }
        public double ValorMinimo { get; set; }
        public double Percentual { get; set; }
        public string Obs { get; set; }

    }
}
