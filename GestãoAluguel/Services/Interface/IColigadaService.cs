using GestãoAluguel.DTO;
using GestãoAluguel.ViewModel;

namespace GestãoAluguel.Services.Interface
{
    public interface IColigadaService
    {
        public ResponseDtoWithData<ColigadaViewModel> GetAllColigada();
    }
}
