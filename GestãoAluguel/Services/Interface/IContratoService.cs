using GestãoAluguel.DTO;
using GestãoAluguel.ViewModel;

namespace GestãoAluguel.Services.Interface
{
    public interface IContratoService
    {
        public ResponseDto AddContrato(ContratoViewModel contratoViewModel);
        public ResponseDtoWithData<ContratoViewModel> DeleteContrato(string codUsuario);
        public ResponseDto UpdateContrato(ContratoViewModel contratoViewModel);
        public ResponseDtoWithData<ContratoViewModel> GetContrato(int idContrato);
        public ResponseDtoWithData<CLocadorViewModel> GetLocadorContrato(int idContrato);
        public ResponseDtoWithData<ValoresAdicionaisViewModel> GetValoresAdicionaisContrato(int idContrato);
        public ResponseDtoWithData<OrigemContabilViewModel> GetOrigemContabilContrato(int idContrato);
        public ResponseDtoWithData<FaixaFaturamentoViewModel> GetFaixaFaturamentoContrato(int idContrato);
        public ResponseDtoWithData<int> GetMaxIdContract();
    }
}
