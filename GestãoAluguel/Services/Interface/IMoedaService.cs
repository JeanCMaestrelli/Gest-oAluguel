using GestãoAluguel.DTO;
using GestãoAluguel.ViewModel;

namespace GestãoAluguel.Services.Interface
{
    public interface IMoedaService
    {
        public ResponseDtoWithData<MoedaViewModel> GetAllMoeda();
    }
}
