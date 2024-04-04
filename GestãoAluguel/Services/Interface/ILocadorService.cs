using GestãoAluguel.DTO;
using GestãoAluguel.ViewModel;

namespace GestãoAluguel.Services.Interface
{
    public interface ILocadorService
    {
        public ResponseDtoWithData<LocadorViewModel> GetAllLocador();
    }
}
