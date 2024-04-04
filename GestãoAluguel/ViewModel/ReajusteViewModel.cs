namespace GestãoAluguel.ViewModel
{
    public class ReajusteViewModel
    {
        //public DateTime DtReajuste { get; set; }
        //public string Index { get; set; }
        //public int Percent { get; set; }
        //public string Obs { get; set; }
        //public int CodContrato { get; set; }
        public long CodColigada { get; set; }
        public long IdContrato { get; set; }
        public DateTime DataReajuste { get; set; }
        public string CodIndice { get; set; }
        public decimal ValorFixo { get; set; }
        public decimal ValorMinimo { get; set; }
        public decimal Percentual { get; set; }
        public string Obs { get; set; }
    }
}
