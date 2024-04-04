using GestãoAluguel.DTO;

namespace GestãoAluguel.Repository.Interface
{
    public interface IUnidadeRepository
    {
        public ResponseDtoWithData<UnidadeDto> GetAllUnidade();
    }
}
