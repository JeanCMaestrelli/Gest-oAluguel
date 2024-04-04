using GestãoAluguel.DTO;

namespace GestãoAluguel.Repository.Interface
{
    public interface IContaRepository
    {
        public ResponseDtoWithData<ContaDto> GetAllContas();
    }
}
