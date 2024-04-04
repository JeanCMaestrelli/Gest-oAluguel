using GestãoAluguel.DTO;

namespace GestãoAluguel.Repository.Interface
{
    public interface INaturezaFinanceiraRepository
    {
        public ResponseDtoWithData<NaturezaFinanceiraDto> GetAllNaturezaFinanceira();
    }
}
