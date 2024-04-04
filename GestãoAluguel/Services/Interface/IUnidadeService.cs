using GestãoAluguel.DTO;
using GestãoAluguel.ViewModel;

namespace GestãoAluguel.Services.Interface
{
    public interface IUnidadeService
    {
        public ResponseDtoWithData<UnidadeViewModel> GetAllUnidade(string codColigada);
    }
}
