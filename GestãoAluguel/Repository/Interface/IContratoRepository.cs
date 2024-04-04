using GestãoAluguel.DTO;

namespace GestãoAluguel.Repository.Interface
{
    public interface IContratoRepository
    {
        public ResponseDtoWithData<ContratoDto> GetContrato();
        public ResponseDtoWithData<ContratoDto> AddContrato(ContratoDto contrato);
        public ResponseDtoWithData<ContratoDto> DeleteContrato(string idContrato);
        public ResponseDto UpdateContrato(ContratoDto contrato);
        public ResponseDtoWithData<int> GetMaxIdContract();
    }
}
