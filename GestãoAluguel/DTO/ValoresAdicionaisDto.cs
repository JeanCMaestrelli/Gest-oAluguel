namespace GestãoAluguel.DTO
{
    public class ValoresAdicionaisDto : BaseDto
    { 
        public long CodColigada { get; set; }
        public long IdContrato { get; set; }
        public string CodDeducao { get; set; }
        public decimal Valor { get; set; }
        public string Obs { get; set; }
        public string Descricao { get; set; }
    }
}
