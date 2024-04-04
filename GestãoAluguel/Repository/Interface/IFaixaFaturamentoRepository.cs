using GestãoAluguel.DTO;

namespace GestãoAluguel.Repository.Interface
{
    public interface IFaixaFaturamentoRepository
    {
        public ResponseDtoWithData<FaixaFaturamentoDto> GetAllFaixaFaturamento();
        public ResponseDtoWithData<FaixaFaturamentoDto> AddFaixaFaturamento(FaixaFaturamentoDto faixaFaturamento);
        public ResponseDtoWithData<FaixaFaturamentoDto> GetAllCFaixaFaturamento();
        public ResponseDto UpdateFaixaFaturamento(FaixaFaturamentoDto faixaFaturamento);
        public ResponseDto DeleteFaixaFaturamento(FaixaFaturamentoDto faixaFaturamento);
    }
}
