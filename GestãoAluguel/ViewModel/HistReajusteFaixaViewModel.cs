namespace GestãoAluguel.ViewModel
{
    public class HistReajusteFaixaViewModel : BaseViewModel
    {
        public long CodColigada { get; set; }
        public long IdContrato { get; set; }
        public DateTime DataReajuste { get; set; }
        public int IdFaixa { get; set; }
        public decimal Inicial { get; set; }
        public decimal Final { get; set; }
        public double Percentual { get; set; }
    }
}
