using GestãoAluguel.DTO;

namespace GestãoAluguel.Repository.Interface
{
    public interface IHistReajusteFaixaRepository
    {
        public ResponseDtoWithData<HistReajusteFaixaDto> GetHistReajuste(int idContrato);
        public ResponseDto AddHistReajuste(HistReajusteFaixaDto histReajusteFaixaDto);
        public ResponseDto DeleteHistReajuste(HistReajusteFaixaDto histReajusteFaixaDto);
    }
}
