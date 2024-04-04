using GestãoAluguel.DTO;
using GestãoAluguel.ViewModel;

namespace GestãoAluguel.Services.Interface
{
    public interface IModeloContratoService
    {
        public ResponseDtoWithData<ModeloContratoViewModel> GetModeloContratos();
        public ResponseDtoWithData<ModeloContratoDto> AddContrato(ModeloContratoViewModel modeloContratoViewModel);
        public ResponseDtoWithData<ModeloContratoViewModel> DeleteContrato(string modContrato);
        public ResponseDtoWithData<ModeloContratoViewModel> UpdateContrato(ModeloContratoViewModel user);
    }
}
