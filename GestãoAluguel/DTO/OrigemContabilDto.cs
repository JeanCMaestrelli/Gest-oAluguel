namespace GestãoAluguel.DTO
{
    public class OrigemContabilDto : BaseDto
    { 
        public long CodColigada { get; set; }
        public long IdContrato { get; set; }
        public string CodColConta { get; set; }
        public string CodConta { get; set; }
        public int Tipo { get; set; }
        public int Reduzido { get; set; }
        public string Descricao { get; set; }
    }
}
