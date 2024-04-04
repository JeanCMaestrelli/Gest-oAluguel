using GestãoAluguel.DTO;
using GestãoAluguel.ViewModel;

namespace GestãoAluguel.Services.Interface
{
    public interface IFilialService
    {
        public ResponseDtoWithData<FilialViewModel> GetAllFilialByColigada(int codColigada);
    }
}
