using GestãoAluguel.DTO;
using GestãoAluguel.ViewModel;

namespace GestãoAluguel.Services.Interface
{
    public interface INaturezaFinanceiraService
    {
        public ResponseDtoWithData<NaturezaFinanceiraViewModel> GetAllNaturezaFinanceira();
    }
}
