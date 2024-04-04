using GestãoAluguel.DTO;

namespace GestãoAluguel.Repository.Interface
{
    public interface IFilialRepository
    {
        public ResponseDtoWithData<FilialDto> GetAllFilialByColigada(int codColigada);
    }
}
