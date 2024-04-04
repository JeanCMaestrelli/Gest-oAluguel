using GestãoAluguel.DTO;

namespace GestãoAluguel.Repository.Interface
{
    public interface IMoedaRepository
    {
        public ResponseDtoWithData<MoedaDto> GetAllMoeda();
    }
}
