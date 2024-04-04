namespace GestãoAluguel.DTO
{
    public class CLocadorDto : BaseDto
    {
        public string CodCfo { get; set; }
        public string CodColCfo { get; set; }
        public string Percentual { get; set; }        
        public string NumeroVagas { get; set; }
        public string CodColigada { get; set; }
        public long IdContrato { get; set; }
        public string NomeFantasia { get; set; }
    }
}
