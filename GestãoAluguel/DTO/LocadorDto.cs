namespace GestãoAluguel.DTO
{
    public class LocadorDto : BaseDto
    { 
        public long CodColigada { get; set; }
        public string CodCfo { get; set; }
        public string NomeFantasia { get; set; }
        public string CgcCfo { get; set; }
        public long IdContrato { get; set; }
        public decimal Participacao { get; set; }
        public decimal NroVagas { get; set; }
        public string CodCCustoPessoal { get; set; }
    }
}
