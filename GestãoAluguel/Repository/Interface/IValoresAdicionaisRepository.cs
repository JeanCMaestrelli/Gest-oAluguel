using GestãoAluguel.DTO;

namespace GestãoAluguel.Repository.Interface
{
    public interface IValoresAdicionaisRepository
    {
        public ResponseDtoWithData<ValoresAdicionaisDto> GetAllValoresAdicionais();
        public ResponseDtoWithData<ValoresAdicionaisDto> GetAllCValoresAdicionais();
        public ResponseDtoWithData<ValoresAdicionaisDto> AddValoresAdicionais(ValoresAdicionaisDto valoresAdicionais);
        public ResponseDto UpdateValoresAdicionais(ValoresAdicionaisDto valoresAdicionais);
        public ResponseDto DeleteValoresAdicionais(ValoresAdicionaisDto valoresAdicionais);
    }
}
