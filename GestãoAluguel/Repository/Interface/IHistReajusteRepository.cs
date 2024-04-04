using GestãoAluguel.DTO;

namespace GestãoAluguel.Repository.Interface
{
    public interface IHistReajusteRepository
    {
        public ResponseDtoWithData<HistReajusteDto> GetHistReajuste(int idContrato);
        public ResponseDto AddHistReajuste(HistReajusteDto histReajusteDto);
        public ResponseDto DeleteHistReajuste(HistReajusteDto histReajusteDto);
    }
}
