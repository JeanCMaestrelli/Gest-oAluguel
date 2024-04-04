using GestãoAluguel.DTO;

namespace GestãoAluguel.Repository.Interface
{
    public interface IColigadaRepository
    {
        public ResponseDtoWithData<ColigadaDto> GetAllColigada();
    }
}
