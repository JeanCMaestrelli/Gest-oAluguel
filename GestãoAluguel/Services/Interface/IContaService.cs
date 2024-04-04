using GestãoAluguel.DTO;
using GestãoAluguel.ViewModel;

namespace GestãoAluguel.Services.Interface
{
    public interface IContaService
    {
        public ResponseDtoWithData<ContaViewModel> GetAllConta();
    }
}
